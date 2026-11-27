# LabAPI 学习指南（4 章）

> 配套插件：`LabAcademy.dll`（安装后进服输入 `learn` 即可在游戏内查看同样的内容）
> 适用：SCP:SL 14.2.9 · LabAPI 1.1.7 · .NET Framework 4.8
> 语言：中文 / English / Русский

---

## 写在前面：这四章分别在讲什么

| 章节 | 一句话 | 类比 |
| --- | --- | --- |
| 第 1 章 插件骨架 | 你的 DLL 怎么被服务器认出来、怎么读配置、怎么打日志 | 一张工牌 |
| 第 2 章 事件系统 | 游戏里发生了什么，你怎么被通知 | 门铃 |
| 第 3 章 核心 API | 你能对玩家、回合、服务器、地图做什么 | 四个遥控器 |
| 第 4 章 命令系统 | 管理员和玩家怎么调用你的功能 | 对讲机的三个频道 |

**组合起来像什么**：工牌（第 1 章）让你进场；门铃（第 2 章）告诉你有人来了；
遥控器（第 3 章）让你处理事情；对讲机（第 4 章）让别人能叫你。
四章合起来，就是一个能被人使用、也会自己干活的插件。

---

## 第 1 章 · 插件骨架（总览与插件结构）

### 1.1 它是什么

插件就是一个继承 `Plugin` 的类。LabAPI 在服务器启动时扫描插件目录里的 DLL，
找到这个类、检查版本、读配置、调用 `Enable()`，你的代码就开始工作了。

### 1.2 目录结构

| 路径 | 作用 |
| --- | --- |
| `%APPDATA%\SCP Secret Laboratory\LabAPI\plugins\global\` | 全局插件，所有端口都加载 |
| `...\plugins\<端口>\` | 只对指定端口生效 |
| `...\plugins\global\bin\` | 插件自带的第三方 DLL（0Harmony 除外） |
| `...\configs\<端口>\<插件名>\config.yml` | 插件配置 |
| `...\configs\<端口>\<插件名>\properties.yml` | 启用开关（IsEnabled） |
| `...\dependencies\global\` | 框架级依赖（例如 Exiled.API） |

### 1.3 基类关键成员

| 成员 | 含义 |
| --- | --- |
| `Name` / `Description` / `Author` | 插件身份，`labapi list` 里显示 |
| `Version` | 默认取程序集版本 |
| `RequiredApiVersion` | 要求的 LabAPI 版本；主版本不符默认拒载 |
| `Priority` | 加载顺序：Highest(64) → High(96) → Medium(128) → Low(160) → Lowest(192) |
| `Enable()` | 订阅事件、启动计时器、初始化 |
| `Disable()` | **对称退订**、销毁计时器、释放资源 |

### 1.4 生命周期（时序）

```
扫描 plugins 目录
  → 读 properties.yml（IsEnabled）
  → 校验 RequiredApiVersion
  → 按 Priority 排序实例化
  → LoadConfigs() 读 config.yml
  → 全部 Enable()
  → 触发 ServerEvents.PluginsEnabled
换图 / 重开局不重载插件；控制台 labapi reload <插件名> 可热重载
```

### 1.5 配置系统

继承 `Plugin<TConfig>` 后，`Config` 属性会自动从
`configs/<端口>/<插件名>/config.yml` 读取；改完调用 `SaveConfig()` 写回。
配置类就是普通 POCO，属性上加 `[Description("说明")]` 会变成 YAML 注释。

### 1.6 权限与日志

- 权限：`player.HasPermission("myplugin.cmd")`；`permissions.yml` 的 UserGroup 里写权限字符串。
- 日志：`Logger.Info / Warn / Error / Debug`；
  同时 `using UnityEngine` 时会二义性，用 `using Logger = LabApi.Features.Console.Logger;`。

### 1.7 类比：工牌

| 工牌 | 插件 |
| --- | --- |
| 姓名 / 部门 | `Name` / `Author` |
| 有效期 | `RequiredApiVersion`（版本不符进不来） |
| 上下班打卡 | `Enable()` / `Disable()` |
| 背面的参数页 | `Config` |
| 排队顺序 | `Priority` |

### 1.8 组合起来像什么

**工牌 + 参数页 = 一个能被服务器识别的插件**。
只有工牌没有参数页，插件能跑但不能调；只有参数页没有工牌，服务器根本不认。

### 1.9 最小可编译模板

```csharp
using System;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;

public class MyPlugin : Plugin<MyPlugin.Config>
{
    public override string Name => "MyPlugin";
    public override string Description => "示例插件";
    public override string Author => "Me";
    public override Version RequiredApiVersion => LabApiProperties.CurrentVersion;

    public class Config
    {
        [System.ComponentModel.Description("欢迎语")]
        public string Welcome { get; set; } = "欢迎!";
    }

    public override void Enable() { }
    public override void Disable() { }
}
```

编译：目标框架 `net48`，引用 `LabApi.dll` + `Assembly-CSharp.dll`（都在服务器 `SCPSL_Data\Managed`）。

---

## 第 2 章 · 事件系统

### 2.1 它是什么

游戏里每发生一件事（玩家进服、受伤、死亡、捡东西、说话），LabAPI 都会发出一个“事件”。
你订阅它，就能在事情发生时执行自己的代码。

### 2.2 三种写法

**写法一：静态事件（最常用）**

```csharp
using LabApi.Events.Handlers;
using LabApi.Events.Arguments.PlayerEvents;

PlayerEvents.Death += OnDeath;          // Enable 里
PlayerEvents.Death -= OnDeath;          // Disable 里，必须对称

private void OnDeath(PlayerDeathEventArgs ev)
{
    ev.Attacker?.SendHint($"击杀 {ev.Player.Nickname}", 3f);
}
```

**写法二：继承 CustomEventsHandler（事件多时更清爽）**

```csharp
public class MyHandler : CustomEventsHandler
{
    public override void OnPlayerDeath(PlayerDeathEventArgs ev) { }
    public override void OnServerRoundStarted() { }
}

// Enable: CustomHandlersManager.RegisterEventsHandler(handler);
// Disable: CustomHandlersManager.UnregisterEventsHandler(handler);
```

**写法三：Harmony 补丁（LabAPI 没覆盖时才用）**

```csharp
Harmony harmony = new Harmony("com.me.myplugin");
harmony.PatchAll();                 // Enable
harmony.UnpatchAll("com.me.myplugin"); // Disable
```

### 2.3 命名规律（记住这一条就够）

| 后缀 | 含义 | 能否取消 |
| --- | --- | --- |
| `-ing` | 动作发生**前** | 通常可以（`ev.IsAllowed = false`） |
| `-ed` | 动作发生**后** | 不能，只能做记录 |

例：`Hurting`（伤前，可取消）→ `Hurt`（已受伤）；`ChangingRole` → `ChangedRole`。

### 2.4 事件参数通用字段

| 接口 / 字段 | 含义 |
| --- | --- |
| `IPlayerEvent.Player` | 主语玩家 |
| `ICancellableEvent.IsAllowed` | 设 false 取消本次动作 |
| `Attacker` / `Target` / `Victim` | 相关玩家 |
| `DamageHandler` | 伤害句柄，可改数值/类型 |
| `Item` / `Pickup` / `Room` | 相关物品 / 掉落物 / 房间 |

### 2.5 常用事件速查

| 场景 | 事件 |
| --- | --- |
| 玩家进出 | `PlayerEvents.Joined` / `Left` |
| 受伤 / 死亡 | `Hurting` / `Hurt`、`Dying` / `Death` |
| 捡起 / 丢弃 | `PickingUpItem` / `PickedUpItem`、`DroppingItem` / `DroppedItem` |
| 语音 | `SendingVoiceMessage` / `ReceivingVoiceMessage` |
| 回合 | `ServerEvents.RoundStarting` / `RoundEnded` |
| 命令 | `ServerEvents.CommandExecuting` / `CommandExecuted` |

### 2.6 类比：门铃

- 有人按门铃 → 你收到通知（事件触发）
- `-ing`：门还没开，你可以决定开不开（`IsAllowed = false` 就是不开）
- `-ed`：人已经进来了，你只能记录
- `ev.Player`：按门铃的那个人

### 2.7 组合起来像什么

**事件 + API = 自动反应**。
“玩家死亡（事件）→ 给凶手发提示（API）”就是一个完整的自动反应；
不需要轮询、不需要计时器，游戏帮你盯着。

---

## 第 3 章 · 核心 API

### 3.1 它是什么

`LabApi.Features.Wrappers` 下的包装类，把游戏底层的复杂对象包成好用的属性/方法。
最常用的四个：`Player`、`Round`、`Server`、`Map`。

### 3.2 Player（人）

| 分类 | 常用成员 |
| --- | --- |
| 获取 | `Player.List`、`ReadyList`、`Get(...)`、`GetByNickname` |
| 身份 | `Nickname`、`UserId`、`Role`、`Team`、`IsSCP`、`IsNTF`、`IsHuman` |
| 生命 | `Health`、`MaxHealth`、`ArtificialHealth`、`Heal()`、`Damage()`、`Kill()` |
| 位置 | `Position`、`Rotation`、`Room`、`Zone`、`Move()` |
| 背包 | `Items`、`CurrentItem`、`AddItem()`、`RemoveItem()`、`DropItem()` |
| 消息 | `SendHint()`、`SendBroadcast()`、`SendConsoleMessage()`、`SendHitMarker()` |
| 管理 | `Ban()`、`Kick()`、`Mute()`、`Reconnect()`、`RedirectToServer()` |
| 语音 | `VoiceChannel`、`IsMuted`、`IsSpeaking`、`IsUsingRadio` |

### 3.3 Round / Server / Map

| 类 | 常用成员 |
| --- | --- |
| `Round` | `IsRoundStarted`、`Start()`、`Restart()`、`End()`、`Duration`、`IsLocked` |
| `Server` | `Port`、`PlayerCount`、`RunCommand()`、`Shutdown()`、`Restart()`、`BanPlayer()`、`SendBroadcast()` |
| `Map` | `Rooms`、`Doors`、`GetRandomRoom()`、`TurnOffLights()`、`Pickups`、`Ragdolls` |

### 3.4 生成类

```csharp
Pickup p = Pickup.Create(ItemType.Medkit, position);   // 地上物品
p.Spawn();
Ragdoll.SpawnRagdoll(player, damageHandler);           // 尸体
Warhead.Start();                                        // 核弹倒计时
Warhead.Detonate();                                     // 立即爆炸
```

### 3.5 常用配方（复制即用）

```csharp
// 给全服发提示
foreach (Player p in Player.ReadyList) p.SendHint("回合开始!", 5f);

// 把所有 D 级传送到入口
foreach (Player p in Player.List)
    if (p.Role == RoleTypeId.ClassD)
        p.Position = Map.GetRandomRoom(FacilityZone.Entrance).Position + Vector3.up;

// 给玩家一把无线电
player.AddItem(ItemType.Radio);

// HCZ 断电 10 秒
Map.TurnOffLights(10f, FacilityZone.HeavyContainment);
```

### 3.6 类比：四个遥控器

| 遥控器 | 管什么 |
| --- | --- |
| `Player` | 人：血量、位置、背包、消息 |
| `Round` | 这一局的时钟：开始、结束、重开 |
| `Server` | 机房总闸：广播、踢人、关服 |
| `Map` | 地图布局：房间、门、灯、掉落物 |

### 3.7 组合起来像什么

**事件 + Player API = 自动服务**：
“玩家进服（事件）→ 发提示、发物品、加血（API）”。
**Round + Map = 场景控制**：“回合开始 → 关灯、封锁门、刷物品”。

---

## 第 4 章 · 命令系统

### 4.1 它是什么

实现 `CommandSystem.ICommand` 并挂上 `[CommandHandler(typeof(...))]`，
LabAPI 在插件 `Enable()` 时自动扫描注册，不需要手写注册代码。

### 4.2 三个命令池

| 特性 | 入口 | 谁用 |
| --- | --- | --- |
| `RemoteAdminCommandHandler` | RA 管理面板 | 管理员 |
| `GameConsoleCommandHandler` | 服务器控制台 | 服主 / 运维 |
| `ClientCommandHandler` | 客户端 `~` 控制台 | 玩家 |

同一个类可以同时挂多个特性，三处都生效。

### 4.3 最小模板

```csharp
using System;
using CommandSystem;
using LabApi.Features.Wrappers;

[CommandHandler(typeof(RemoteAdminCommandHandler))]
[CommandHandler(typeof(GameConsoleCommandHandler))]
public class HealCommand : ICommand, IUsageProvider
{
    public string Command => "heal";
    public string[] Aliases => new[] { "治疗" };
    public string Description => "治疗玩家";
    public string[] Usage => new[] { "玩家名(可省略)" };

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        if (arguments.Count == 0)
        {
            foreach (Player p in Player.ReadyList) p.Heal(p.MaxHealth);
            response = "已治疗所有玩家";
            return true;            // true = 绿色成功
        }

        string name = arguments.Array[arguments.Offset];
        if (!Player.TryGetPlayersByName(name, out var list))
        {
            response = $"找不到玩家 {name}";
            return false;           // false = 红色失败
        }
        foreach (Player p in list) p.Heal(p.MaxHealth);
        response = $"已治疗 {list.Count} 人";
        return true;
    }
}
```

### 4.4 父子命令

```csharp
[CommandHandler(typeof(RemoteAdminCommandHandler))]
public class MyToolsCommand : ParentCommand
{
    public override string Command => "mytools";
    public override string[] Aliases => new[] { "mt" };
    public override string Description => "我的工具箱";

    public MyToolsCommand()
    {
        RegisterCommand(new SubA());
    }

    public override void LoadGeneratedCommands() { }

    protected override bool ExecuteParent(ArraySegment<string> arguments,
        ICommandSender sender, out string response)
    {
        response = "用法: mytools a";
        return false;
    }
}

[CommandHandler(typeof(MyToolsCommand))]   // 挂到父命令 = 子命令
public class SubA : ICommand
{
    public string Command => "a";
    public string[] Aliases => Array.Empty<string>();
    public string Description => "子命令A";
    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        response = "A 执行了";
        return true;
    }
}
```

### 4.5 内置命令

| 命令 | 作用 |
| --- | --- |
| `labapi` / `lab` | 总入口 |
| `labapi list` | 列出已加载插件 |
| `labapi reload <插件名|all>` | 热重载 |
| `labapi reloadcommands` | 重新扫描命令 |

### 4.6 类比：对讲机三个频道

- RA 面板：管理员频道
- 服务器控制台：机房频道
- 客户端 `~`：现场频道

`[CommandHandler]` 就是“监听哪个频道”；一个类挂三个，等于三个频道都有人接。

### 4.7 组合起来像什么

**命令 + API = 管理员工具**：
“输入 `heal 张三`（命令）→ 找到玩家、加满血（API）→ 返回绿色成功（response）”。

---

## 四章合体：一个完整小插件

```csharp
using System;
using System.ComponentModel;
using CommandSystem;
using LabApi.Events.Handlers;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Features;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using LabApi.Loader.Features.Plugins;

public class HelloPlugin : Plugin<HelloPlugin.Config>
{
    public override string Name => "HelloPlugin";
    public override string Description => "四章合体示例";
    public override string Author => "Me";
    public override Version RequiredApiVersion => LabApiProperties.CurrentVersion;

    public class Config
    {
        [Description("进服欢迎语")]
        public string Welcome { get; set; } = "欢迎来到服务器!";
        [Description("是否发放无线电")]
        public bool GiveRadio { get; set; } = true;
    }

    public override void Enable()
    {
        PlayerEvents.Joined += OnJoined;   // 第 2 章：事件
    }

    public override void Disable()
    {
        PlayerEvents.Joined -= OnJoined;
    }

    private void OnJoined(PlayerJoinedEventArgs ev)   // 第 2 章
    {
        ev.Player.SendHint(Config.Welcome, 5f);       // 第 3 章：Player API
        if (Config.GiveRadio)
        {
            ev.Player.AddItem(ItemType.Radio);
        }
    }
}

[CommandHandler(typeof(GameConsoleCommandHandler))]   // 第 4 章：命令
public class WelcomeCommand : ICommand
{
    public string Command => "welcome";
    public string[] Aliases => Array.Empty<string>();
    public string Description => "给全服发欢迎语";
    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        foreach (Player p in Player.ReadyList)       // 第 3 章
        {
            p.SendHint("欢迎!", 5f);
        }
        response = "已发送";
        return true;
    }
}
```

这就是四章合起来的样子：
**第 1 章** 的工牌让它进场，**第 2 章** 的门铃让它知道有人来，
**第 3 章** 的遥控器让它做事，**第 4 章** 的对讲机让别人能叫它。

---

## 速查表

| 想做什么 | 去哪里看 |
| --- | --- |
| 插件怎么写 | 第 1 章 / `Plugin<TConfig>` |
| 有哪些事件 | 第 2 章 / `LabApi.Events.Handlers.*` |
| 怎么给玩家发东西 | 第 3 章 / `Player` |
| 怎么加命令 | 第 4 章 / `ICommand` + `[CommandHandler]` |
| 全部类成员 | 附录 `04_LabAPI全部类公开成员索引` |
| 游戏本体类 | 附录 `05_游戏本体命名空间与类总表` |
