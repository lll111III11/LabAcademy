# Курс LabAPI (4 главы)

> Плагин-компаньон: `LabAcademy.dll` — установите и введите `learn` в игре.
> Цель: SCP:SL 14.2.9 · LabAPI 1.1.7 · .NET Framework 4.8

---

## О чём эти четыре главы

| Глава | Одной фразой | Аналогия |
| --- | --- | --- |
| 1. Каркас плагина | Как сервер узнаёт вашу DLL, читает конфиг и пишет логи | Пропуск |
| 2. События | Как вы узнаёте, что что-то произошло | Дверной звонок |
| 3. Основной API | Что можно сделать с игроками, раундом, сервером и картой | Четыре пульта |
| 4. Команды | Как админы и игроки вызывают ваши функции | Три радиоканала |

**Вместе**: пропуск (гл.1) пускает внутрь; звонок (гл.2) сообщает о госте;
пульты (гл.3) позволяют действовать; рация (гл.4) позволяет другим позвать вас.
Так получается плагин, которым пользуются и который работает сам.

---

## Глава 1 - Каркас плагина

### Что это

Плагин — класс, наследующий `Plugin`. При запуске LabAPI сканирует папки плагинов,
находит класс, проверяет версию, читает конфиг и вызывает `Enable()`.

### Папки

| Путь | Назначение |
| --- | --- |
| `...\LabAPI\plugins\global\` | глобальные плагины (все порты) |
| `...\plugins\<порт>\` | только этот порт |
| `...\plugins\global\bin\` | сторонние DLL плагина |
| `...\configs\<порт>\<плагин>\config.yml` | конфиг |
| `...\configs\<порт>\<плагин>\properties.yml` | переключатель IsEnabled |
| `...\dependencies\global\` | зависимости уровня фреймворка |

### Базовый класс

| Член | Значение |
| --- | --- |
| `Name` / `Description` / `Author` | идентичность для `labapi list` |
| `Version` | по умолчанию версия сборки |
| `RequiredApiVersion` | требуемая версия LabAPI |
| `Priority` | порядок загрузки: Highest(64) → Lowest(192) |
| `Enable()` | подписка на события, запуск таймеров |
| `Disable()` | **симметричная отписка**, освобождение ресурсов |

### Жизненный цикл

```
сканирование -> properties.yml -> проверка RequiredApiVersion
-> сортировка по Priority -> LoadConfigs() -> Enable() -> PluginsEnabled
labapi reload <имя> повторяет LoadConfigs + Disable/Enable
```

### Конфиг

`Plugin<TConfig>` автоматически читает `Config` из `configs/<порт>/<плагин>/config.yml`;
после изменений вызывайте `SaveConfig()`. Атрибут `[Description]` становится комментарием YAML.

### Логи

`Logger.Info / Warn / Error`; при импорте `UnityEngine` используйте псевдоним:
`using Logger = LabApi.Features.Console.Logger;`

### Аналогия: пропуск

| Пропуск | Плагин |
| --- | --- |
| имя / отдел | `Name` / `Author` |
| срок действия | `RequiredApiVersion` |
| вход / выход | `Enable()` / `Disable()` |
| страница параметров | `Config` |
| место в очереди | `Priority` |

### Вместе

**Пропуск + страница параметров = плагин, который узнаёт сервер.**
Без пропуска сервер не загрузит; без параметров плагин работает, но его нельзя настроить.

### Минимальный шаблон

```csharp
public class MyPlugin : Plugin<MyPlugin.Config>
{
    public override string Name => "MyPlugin";
    public override string Description => "demo";
    public override string Author => "Me";
    public override Version RequiredApiVersion => LabApiProperties.CurrentVersion;

    public class Config { public string Welcome { get; set; } = "hi"; }

    public override void Enable() { }
    public override void Disable() { }
}
```

---

## Глава 2 - События

### Что это

Каждое действие в игре (вход, урон, смерть, подбор, голос) поднимает событие.
Подпишитесь — и ваш код выполнится в момент события.

### Три способа

```csharp
// 1) статические события (чаще всего)
PlayerEvents.Death += OnDeath;     // Enable
PlayerEvents.Death -= OnDeath;     // Disable (симметрично!)

private void OnDeath(PlayerDeathEventArgs ev)
{
    ev.Attacker?.SendHint($"убит {ev.Player.Nickname}", 3f);
}
```

```csharp
// 2) CustomEventsHandler (удобно при множестве событий)
public class MyHandler : CustomEventsHandler
{
    public override void OnPlayerDeath(PlayerDeathEventArgs ev) { }
}
// Enable: CustomHandlersManager.RegisterEventsHandler(handler);
// Disable: CustomHandlersManager.UnregisterEventsHandler(handler);
```

```csharp
// 3) Harmony (только если события нет в LabAPI)
Harmony harmony = new Harmony("com.me.myplugin");
harmony.PatchAll();
// Disable: harmony.UnpatchAll("com.me.myplugin");
```

### Правило имён

| Суффикс | Значение | Отменяемо |
| --- | --- | --- |
| `-ing` | до действия | обычно да (`ev.IsAllowed = false`) |
| `-ed` | после действия | нет |

### Общие поля

| Поле | Значение |
| --- | --- |
| `Player` | субъект |
| `IsAllowed` | false отменяет действие |
| `Attacker` / `Target` / `Victim` | связанные игроки |
| `DamageHandler` | урон, можно менять |
| `Item` / `Pickup` / `Room` | связанные объекты |

### Частые события

| Сценарий | Событие |
| --- | --- |
| вход / выход | `PlayerEvents.Joined` / `Left` |
| урон / смерть | `Hurting` / `Hurt`, `Dying` / `Death` |
| подбор / выброс | `PickingUpItem` / `DroppedItem` |
| голос | `SendingVoiceMessage` / `ReceivingVoiceMessage` |
| раунд | `ServerEvents.RoundStarting` / `RoundEnded` |

### Аналогия: дверной звонок

`-ing` = дверь ещё закрыта, вы решаете открывать ли; `-ed` = гость уже вошёл, вы записываете;
`ev.Player` — гость.

### Вместе

**Событие + API = автоматическая реакция**: «игрок умер (событие) → сообщить убийце (API)».
Без опроса и таймеров — игра следит за вас.

---

## Глава 3 - Основной API

### Что это

Классы-обёртки в `LabApi.Features.Wrappers`. Четыре главных: `Player`, `Round`, `Server`, `Map`.

### Player

| Область | Члены |
| --- | --- |
| получение | `Player.List`, `ReadyList`, `Get(...)` |
| личность | `Nickname`, `UserId`, `Role`, `Team`, `IsSCP`, `IsNTF` |
| здоровье | `Health`, `MaxHealth`, `Heal()`, `Damage()`, `Kill()` |
| позиция | `Position`, `Rotation`, `Room`, `Zone` |
| инвентарь | `Items`, `AddItem()`, `RemoveItem()`, `DropItem()` |
| сообщения | `SendHint()`, `SendBroadcast()`, `SendConsoleMessage()` |
| админ | `Ban()`, `Kick()`, `Mute()`, `Reconnect()` |
| голос | `VoiceChannel`, `IsMuted`, `IsSpeaking` |

### Round / Server / Map

| Класс | Члены |
| --- | --- |
| `Round` | `IsRoundStarted`, `Start()`, `Restart()`, `End()` |
| `Server` | `Port`, `PlayerCount`, `RunCommand()`, `Shutdown()` |
| `Map` | `Rooms`, `Doors`, `GetRandomRoom()`, `TurnOffLights()` |

### Рецепты

```csharp
foreach (Player p in Player.ReadyList) p.SendHint("Раунд начался!", 5f);
player.AddItem(ItemType.Radio);
Map.TurnOffLights(10f, FacilityZone.HeavyContainment);
Pickup p = Pickup.Create(ItemType.Medkit, position); p.Spawn();
Warhead.Start();
```

### Аналогия: четыре пульта

`Player` — люди; `Round` — часы матча; `Server` — главный рубильник; `Map` — комплекс.

### Вместе

**Событие + Player API = автосервис** (вход → подсказка, предмет, лечение).
**Round + Map = управление сценой** (старт раунда → свет выключен, двери закрыты).

---

## Глава 4 - Команды

### Что это

Реализуйте `CommandSystem.ICommand` с `[CommandHandler(typeof(...))]`;
LabAPI сам сканирует и регистрирует при `Enable()`.

### Три пула

| Атрибут | Вход | Кто |
| --- | --- | --- |
| `RemoteAdminCommandHandler` | панель RA | админы |
| `GameConsoleCommandHandler` | консоль сервера | владелец |
| `ClientCommandHandler` | клиентская `~` | игроки |

Один класс может нести несколько атрибутов и отвечать везде.

### Шаблон

```csharp
[CommandHandler(typeof(RemoteAdminCommandHandler))]
[CommandHandler(typeof(GameConsoleCommandHandler))]
public class HealCommand : ICommand
{
    public string Command => "heal";
    public string[] Aliases => Array.Empty<string>();
    public string Description => "heal players";

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        foreach (Player p in Player.ReadyList) p.Heal(p.MaxHealth);
        response = "healed";
        return true;   // true = зелёный успех, false = красная ошибка
    }
}
```

### Подкоманды

`ParentCommand` + `RegisterCommand(new SubA())` в конструкторе; дочерние помечайте
`[CommandHandler(typeof(MyToolsCommand))]`.

### Встроенные команды

`labapi` / `lab`, `labapi list`, `labapi reload <имя|all>`, `labapi reloadcommands`.

### Аналогия: три радиоканала

RA — канал админов; консоль сервера — канал эксплуатации; клиентская `~` — полевой канал.
`[CommandHandler]` выбирает, какой канал вы слушаете.

### Вместе

**Команда + API = админ-инструмент**: `heal Alice` → найти игрока, лечить (API) → зелёный успех.

---

## Все четыре вместе

```csharp
public class HelloPlugin : Plugin<HelloPlugin.Config>
{
    public override string Name => "HelloPlugin";
    public override string Description => "combined demo";
    public override string Author => "Me";
    public override Version RequiredApiVersion => LabApiProperties.CurrentVersion;

    public class Config { public string Welcome { get; set; } = "Добро пожаловать!"; }

    public override void Enable() => PlayerEvents.Joined += OnJoined;
    public override void Disable() => PlayerEvents.Joined -= OnJoined;

    private void OnJoined(PlayerJoinedEventArgs ev)
    {
        ev.Player.SendHint(Config.Welcome, 5f);
        ev.Player.AddItem(ItemType.Radio);
    }
}

[CommandHandler(typeof(GameConsoleCommandHandler))]
public class WelcomeCommand : ICommand
{
    public string Command => "welcome";
    public string[] Aliases => Array.Empty<string>();
    public string Description => "welcome everyone";
    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        foreach (Player p in Player.ReadyList) p.SendHint("Добро пожаловать!", 5f);
        response = "sent";
        return true;
    }
}
```

Пропуск (гл.1) + звонок (гл.2) + пульты (гл.3) + рация (гл.4).
