using System;
using System.Collections.Generic;

namespace LabAcademy;

/// <summary>一章学习内容。</summary>
internal sealed class Chapter
{
    internal string Title = string.Empty;

    internal string Analogy = string.Empty;

    internal string[] Points = Array.Empty<string>();

    internal string Snippet = string.Empty;
}

/// <summary>
/// <b>学习模块内容</b>：四章 LabAPI 入门，中 / 英 / 俄三语。
/// 每章按「它是什么 → 类比成什么 → 组合起来像什么」组织，并附最小可用代码片段。
/// </summary>
internal static class AcademyContent
{
    internal static readonly string[] Languages = { "zh", "en", "ru" };

    internal static bool IsLanguage(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return false;
        }
        for (int i = 0; i < Languages.Length; i++)
        {
            if (Languages[i].Equals(code, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }
        return false;
    }

    internal static string Normalize(string? code)
    {
        return IsLanguage(code) ? code!.ToLowerInvariant() : "zh";
    }

    internal static Chapter[] Get(string language)
    {
        switch (Normalize(language))
        {
            case "en":
                return English;
            case "ru":
                return Russian;
            default:
                return Chinese;
        }
    }

    internal static string Label(string language)
    {
        switch (Normalize(language))
        {
            case "en": return "EN";
            case "ru": return "RU";
            default: return "中文";
        }
    }

    // ───────────────────────── 中文 ─────────────────────────

    private static readonly Chapter[] Chinese =
    {
        new Chapter
        {
            Title = "第 1 章 · 插件骨架（总览与插件结构）",
            Analogy = "插件就像一张工牌：Name/Author 是抬头，Enable/Disable 是上下班打卡，Config 是背面的参数页，Priority 决定你排队进场的位置。",
            Points = new[]
            {
                "目录：plugins/global 对所有端口生效；单个端口放 plugins/<端口>；第三方 DLL 放 plugins/global/bin。",
                "基类：Plugin 要求 Name / Description / Author / RequiredApiVersion；Priority 越小越先加载（Highest=64 … Lowest=192）。",
                "生命周期：扫描 DLL → 校验 RequiredApiVersion → LoadConfigs → Enable；卸载或 labapi reload 时调用 Disable。",
                "配置：继承 Plugin<TConfig> 自动读写 configs/<端口>/<插件名>/config.yml；属性加 [Description] 会写成 YAML 注释。",
                "日志：Logger.Info / Warn / Error；同时 using UnityEngine 时用 using Logger = LabApi.Features.Console.Logger 消除二义性。"
            },
            Snippet = "public class MyPlugin : Plugin<MyPlugin.Config>\n{\n    public override string Name => \"MyPlugin\";\n    public override string Description => \"示例\";\n    public override string Author => \"Me\";\n    public override Version RequiredApiVersion => LabApiProperties.CurrentVersion;\n    public class Config { public string Welcome { get; set; } = \"欢迎!\"; }\n    public override void Enable() { }\n    public override void Disable() { }\n}"
        },
        new Chapter
        {
            Title = "第 2 章 · 事件系统",
            Analogy = "事件像门铃：-ing 是门铃响后由你决定开不开门（IsAllowed=false 就是不开），-ed 是客人已经进门后做记录；ev.Player 就是按门铃的人。",
            Points = new[]
            {
                "三种写法：静态事件 +=（最常用）、继承 CustomEventsHandler、LabAPI 没覆盖时用 Harmony 补丁。",
                "命名规律：Xxx-ing 是动作前（通常可取消），Xxx-ed 是动作后（已发生）。",
                "可取消事件实现 ICancellableEvent：在 -ing 里 ev.IsAllowed = false 即可阻止本次动作。",
                "常用事件：Joined / Left、Hurting / Hurt、Death、PickingUpItem / DroppedItem、SendingVoiceMessage。",
                "退订必须与订阅对称写在 Disable 里，否则 labapi reload 后会重复触发。"
            },
            Snippet = "PlayerEvents.Death += OnDeath;\nprivate void OnDeath(PlayerDeathEventArgs ev)\n{\n    ev.Attacker?.SendHint($\"击杀 {ev.Player.Nickname}\", 3f);\n}\n// Disable: PlayerEvents.Death -= OnDeath;"
        },
        new Chapter
        {
            Title = "第 3 章 · 核心 API",
            Analogy = "Player / Round / Server / Map 像四个遥控器：Player 管人，Round 管这一局的时钟，Server 管机房总闸，Map 管地图里的一切。",
            Points = new[]
            {
                "Player：List / ReadyList / Get(...)；Role / Team / Health / Position；AddItem / DropItem；SendHint / SendBroadcast / SendConsoleMessage；Ban / Kick。",
                "Round：IsRoundStarted、Start()、Restart()、End()、Duration、IsLocked。",
                "Server：Port、PlayerCount、RunCommand()、Shutdown()、Restart()、BanPlayer()、SendBroadcast()。",
                "Map：Rooms、Doors、GetRandomRoom()、TurnOffLights()、Pickups、Ragdolls。",
                "生成类：Pickup.Create()、Ragdoll.SpawnRagdoll()、Warhead.Start() / Detonate()。"
            },
            Snippet = "foreach (Player p in Player.ReadyList)\n    p.SendHint(\"回合开始!\", 5f);\n\nPlayer d = Player.Get(\"7656119...@steam\");\nd.AddItem(ItemType.Radio);\nMap.TurnOffLights(10f, FacilityZone.HeavyContainment);"
        },
        new Chapter
        {
            Title = "第 4 章 · 命令系统",
            Analogy = "命令像对讲机的三个频道：RA 面板、服务器控制台、客户端 ~ 控制台。同一个 ICommand 类挂多个 [CommandHandler]，等于同时守在三个频道上。",
            Points = new[]
            {
                "自动注册：实现 CommandSystem.ICommand 并挂 [CommandHandler(typeof(...))]，LabAPI 在 Enable 时自动扫描注册。",
                "三个命令池：RemoteAdminCommandHandler（RA）、GameConsoleCommandHandler（服务器控制台）、ClientCommandHandler（客户端 ~）。",
                "Execute 返回 true 显示绿色成功、false 显示红色失败；response 支持 <color> 富文本。",
                "参数：arguments.Count、arguments.At(i)、arguments.Skip(1)；想显示用法就再实现 IUsageProvider。",
                "父子命令：继承 ParentCommand，构造里 RegisterCommand，子命令挂 [CommandHandler(typeof(父命令类型))]。"
            },
            Snippet = "[CommandHandler(typeof(RemoteAdminCommandHandler))]\n[CommandHandler(typeof(GameConsoleCommandHandler))]\npublic class HealCommand : ICommand\n{\n    public string Command => \"heal\";\n    public string[] Aliases => new[] { \"治疗\" };\n    public string Description => \"治疗玩家\";\n    public bool Execute(ArraySegment<string> a, ICommandSender s, out string r)\n    {\n        foreach (Player p in Player.ReadyList) p.Heal(p.MaxHealth);\n        r = \"已治疗所有玩家\"; return true;\n    }\n}"
        }
    };

    // ───────────────────────── English ─────────────────────────

    private static readonly Chapter[] English =
    {
        new Chapter
        {
            Title = "Chapter 1 - Plugin Skeleton (structure & lifecycle)",
            Analogy = "A plugin is a badge: Name/Author is the header, Enable/Disable is clocking in and out, Config is the back page, and Priority decides where you queue to enter.",
            Points = new[]
            {
                "Folders: plugins/global applies to every port; plugins/<port> only to that port; third-party DLLs go to plugins/global/bin.",
                "Base class: Plugin requires Name / Description / Author / RequiredApiVersion; lower Priority loads earlier (Highest=64 ... Lowest=192).",
                "Lifecycle: scan DLL -> check RequiredApiVersion -> LoadConfigs -> Enable; Disable runs on unload or labapi reload.",
                "Config: Plugin<TConfig> reads/writes configs/<port>/<plugin>/config.yml; [Description] becomes YAML comments.",
                "Logging: Logger.Info / Warn / Error; alias LabApi Logger when UnityEngine is also imported."
            },
            Snippet = "public class MyPlugin : Plugin<MyPlugin.Config>\n{\n    public override string Name => \"MyPlugin\";\n    public override string Description => \"demo\";\n    public override string Author => \"Me\";\n    public override Version RequiredApiVersion => LabApiProperties.CurrentVersion;\n    public class Config { public string Welcome { get; set; } = \"hi\"; }\n    public override void Enable() { }\n    public override void Disable() { }\n}"
        },
        new Chapter
        {
            Title = "Chapter 2 - Events",
            Analogy = "Events are doorbells: -ing is deciding whether to open the door (IsAllowed=false keeps it shut); -ed is writing down who already came in; ev.Player is the visitor.",
            Points = new[]
            {
                "Three ways: static event += (most common), CustomEventsHandler, or Harmony patches when LabAPI has no event.",
                "Naming: Xxx-ing = before (usually cancellable), Xxx-ed = after (already happened).",
                "Cancellable events implement ICancellableEvent: set ev.IsAllowed = false inside an -ing handler.",
                "Common: Joined / Left, Hurting / Hurt, Death, PickingUpItem / DroppedItem, SendingVoiceMessage.",
                "Always unsubscribe in Disable; otherwise labapi reload doubles every handler."
            },
            Snippet = "PlayerEvents.Death += OnDeath;\nprivate void OnDeath(PlayerDeathEventArgs ev)\n{\n    ev.Attacker?.SendHint($\"killed {ev.Player.Nickname}\", 3f);\n}\n// Disable: PlayerEvents.Death -= OnDeath;"
        },
        new Chapter
        {
            Title = "Chapter 3 - Core API",
            Analogy = "Player / Round / Server / Map are four remotes: Player handles people, Round the match clock, Server the master switch, Map everything inside the facility.",
            Points = new[]
            {
                "Player: List / ReadyList / Get(...); Role / Team / Health / Position; AddItem / DropItem; SendHint / SendBroadcast / SendConsoleMessage; Ban / Kick.",
                "Round: IsRoundStarted, Start(), Restart(), End(), Duration, IsLocked.",
                "Server: Port, PlayerCount, RunCommand(), Shutdown(), Restart(), BanPlayer(), SendBroadcast().",
                "Map: Rooms, Doors, GetRandomRoom(), TurnOffLights(), Pickups, Ragdolls.",
                "Spawning: Pickup.Create(), Ragdoll.SpawnRagdoll(), Warhead.Start() / Detonate()."
            },
            Snippet = "foreach (Player p in Player.ReadyList)\n    p.SendHint(\"Round started!\", 5f);\n\nPlayer d = Player.Get(\"7656119...@steam\");\nd.AddItem(ItemType.Radio);\nMap.TurnOffLights(10f, FacilityZone.HeavyContainment);"
        },
        new Chapter
        {
            Title = "Chapter 4 - Commands",
            Analogy = "Commands are three radio channels: the RA panel, the server console, and the in-game client console (~). One ICommand class can listen on all three via multiple [CommandHandler] attributes.",
            Points = new[]
            {
                "Auto-registration: implement CommandSystem.ICommand with [CommandHandler(typeof(...))]; LabAPI scans on Enable.",
                "Three pools: RemoteAdminCommandHandler (RA), GameConsoleCommandHandler (server console), ClientCommandHandler (client ~).",
                "Execute returns true for green success and false for red failure; response supports <color> rich text.",
                "Arguments: arguments.Count, arguments.At(i), arguments.Skip(1); implement IUsageProvider for usage hints.",
                "Sub-commands: extend ParentCommand, RegisterCommand in the constructor, and annotate children with [CommandHandler(typeof(ParentType))]."
            },
            Snippet = "[CommandHandler(typeof(RemoteAdminCommandHandler))]\npublic class HealCommand : ICommand\n{\n    public string Command => \"heal\";\n    public string[] Aliases => Array.Empty<string>();\n    public string Description => \"heal players\";\n    public bool Execute(ArraySegment<string> a, ICommandSender s, out string r)\n    {\n        foreach (Player p in Player.ReadyList) p.Heal(p.MaxHealth);\n        r = \"healed\"; return true;\n    }\n}"
        }
    };

    // ───────────────────────── Русский ─────────────────────────

    private static readonly Chapter[] Russian =
    {
        new Chapter
        {
            Title = "Глава 1 - Каркас плагина (структура и жизненный цикл)",
            Analogy = "Плагин - это пропуск: Name/Author - шапка, Enable/Disable - вход и выход со смены, Config - обратная сторона, Priority - место в очереди на загрузку.",
            Points = new[]
            {
                "Папки: plugins/global действует для всех портов; plugins/<порт> - только для порта; сторонние DLL - в plugins/global/bin.",
                "Базовый класс: Plugin требует Name / Description / Author / RequiredApiVersion; меньший Priority загружается раньше (Highest=64 ... Lowest=192).",
                "Жизненный цикл: сканирование DLL -> проверка RequiredApiVersion -> LoadConfigs -> Enable; Disable при выгрузке или labapi reload.",
                "Конфиг: Plugin<TConfig> читает/пишет configs/<порт>/<плагин>/config.yml; [Description] превращается в комментарии YAML.",
                "Логи: Logger.Info / Warn / Error; при импорте UnityEngine используйте псевдоним LabApi Logger."
            },
            Snippet = "public class MyPlugin : Plugin<MyPlugin.Config>\n{\n    public override string Name => \"MyPlugin\";\n    public override string Description => \"demo\";\n    public override string Author => \"Me\";\n    public override Version RequiredApiVersion => LabApiProperties.CurrentVersion;\n    public class Config { public string Welcome { get; set; } = \"hi\"; }\n    public override void Enable() { }\n    public override void Disable() { }\n}"
        },
        new Chapter
        {
            Title = "Глава 2 - События",
            Analogy = "События - это дверной звонок: -ing - решаете, открывать ли дверь (IsAllowed=false = не открывать); -ed - запись о том, кто уже вошёл; ev.Player - гость.",
            Points = new[]
            {
                "Три способа: статическое событие +=, CustomEventsHandler, Harmony-патч, если события нет в LabAPI.",
                "Именование: Xxx-ing - до действия (обычно отменяемо), Xxx-ed - после (уже произошло).",
                "Отменяемые события реализуют ICancellableEvent: ev.IsAllowed = false в -ing отменяет действие.",
                "Частые: Joined / Left, Hurting / Hurt, Death, PickingUpItem / DroppedItem, SendingVoiceMessage.",
                "Отписывайтесь в Disable, иначе labapi reload удвоит обработчики."
            },
            Snippet = "PlayerEvents.Death += OnDeath;\nprivate void OnDeath(PlayerDeathEventArgs ev)\n{\n    ev.Attacker?.SendHint($\"убит {ev.Player.Nickname}\", 3f);\n}\n// Disable: PlayerEvents.Death -= OnDeath;"
        },
        new Chapter
        {
            Title = "Глава 3 - Основной API",
            Analogy = "Player / Round / Server / Map - четыре пульта: Player управляет людьми, Round - таймером раунда, Server - главным рубильником, Map - всем внутри комплекса.",
            Points = new[]
            {
                "Player: List / ReadyList / Get(...); Role / Team / Health / Position; AddItem / DropItem; SendHint / SendBroadcast / SendConsoleMessage; Ban / Kick.",
                "Round: IsRoundStarted, Start(), Restart(), End(), Duration, IsLocked.",
                "Server: Port, PlayerCount, RunCommand(), Shutdown(), Restart(), BanPlayer(), SendBroadcast().",
                "Map: Rooms, Doors, GetRandomRoom(), TurnOffLights(), Pickups, Ragdolls.",
                "Создание: Pickup.Create(), Ragdoll.SpawnRagdoll(), Warhead.Start() / Detonate()."
            },
            Snippet = "foreach (Player p in Player.ReadyList)\n    p.SendHint(\"Раунд начался!\", 5f);\n\nPlayer d = Player.Get(\"7656119...@steam\");\nd.AddItem(ItemType.Radio);\nMap.TurnOffLights(10f, FacilityZone.HeavyContainment);"
        },
        new Chapter
        {
            Title = "Глава 4 - Команды",
            Analogy = "Команды - три радиоканала: панель RA, консоль сервера и клиентская консоль (~). Один класс ICommand может слушать все три через несколько [CommandHandler].",
            Points = new[]
            {
                "Авторегистрация: реализуйте CommandSystem.ICommand и добавьте [CommandHandler(typeof(...))]; LabAPI сканирует при Enable.",
                "Три пула: RemoteAdminCommandHandler (RA), GameConsoleCommandHandler (консоль сервера), ClientCommandHandler (клиент ~).",
                "Execute возвращает true - зелёный успех, false - красный отказ; response поддерживает <color>.",
                "Аргументы: arguments.Count, arguments.At(i), arguments.Skip(1); для подсказок реализуйте IUsageProvider.",
                "Подкоманды: наследуйте ParentCommand, RegisterCommand в конструкторе, дочерние помечайте [CommandHandler(typeof(Родитель))]."
            },
            Snippet = "[CommandHandler(typeof(RemoteAdminCommandHandler))]\npublic class HealCommand : ICommand\n{\n    public string Command => \"heal\";\n    public string[] Aliases => Array.Empty<string>();\n    public string Description => \"heal players\";\n    public bool Execute(ArraySegment<string> a, ICommandSender s, out string r)\n    {\n        foreach (Player p in Player.ReadyList) p.Heal(p.MaxHealth);\n        r = \"healed\"; return true;\n    }\n}"
        }
    };
}
