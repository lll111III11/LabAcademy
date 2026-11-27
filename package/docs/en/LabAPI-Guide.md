# LabAPI Course (4 Chapters)

> Companion plugin: `LabAcademy.dll` — install it, then type `learn` in game.
> Target: SCP:SL 14.2.9 · LabAPI 1.1.7 · .NET Framework 4.8

---

## What the four chapters are about

| Chapter | In one sentence | Analogy |
| --- | --- | --- |
| 1. Plugin skeleton | How the server recognises your DLL, reads config and writes logs | A badge |
| 2. Events | How you get notified when something happens | A doorbell |
| 3. Core API | What you can do to players, rounds, server and map | Four remotes |
| 4. Commands | How admins and players call your features | Three radio channels |

**Put together**: the badge (ch.1) gets you in; the doorbell (ch.2) tells you someone arrived;
the remotes (ch.3) let you act; the radio (ch.4) lets others call you.
Together they form a plugin people can use and that also acts on its own.

---

## Chapter 1 - Plugin skeleton

### What it is

A plugin is a class deriving from `Plugin`. On startup LabAPI scans the plugin folders,
finds the class, checks the version, loads config and calls `Enable()`.

### Folders

| Path | Purpose |
| --- | --- |
| `...\LabAPI\plugins\global\` | global plugins (all ports) |
| `...\plugins\<port>\` | only that port |
| `...\plugins\global\bin\` | third-party DLLs used by plugins |
| `...\configs\<port>\<plugin>\config.yml` | plugin config |
| `...\configs\<port>\<plugin>\properties.yml` | enable switch |
| `...\dependencies\global\` | framework-level dependencies |

### Base class

| Member | Meaning |
| --- | --- |
| `Name` / `Description` / `Author` | identity shown by `labapi list` |
| `Version` | defaults to assembly version |
| `RequiredApiVersion` | required LabAPI version |
| `Priority` | load order: Highest(64) → Lowest(192) |
| `Enable()` | subscribe events, start timers |
| `Disable()` | **unsubscribe symmetrically**, dispose |

### Lifecycle

```
scan folder -> read properties.yml -> check RequiredApiVersion
-> sort by Priority -> LoadConfigs() -> Enable() -> PluginsEnabled
labapi reload <name> re-runs LoadConfigs + Disable/Enable
```

### Config

`Plugin<TConfig>` auto-loads `Config` from `configs/<port>/<plugin>/config.yml`;
call `SaveConfig()` after changes. `[Description]` attributes become YAML comments.

### Logging

`Logger.Info / Warn / Error`; alias LabAPI's Logger when `UnityEngine` is imported:
`using Logger = LabApi.Features.Console.Logger;`

### Analogy: a badge

| Badge | Plugin |
| --- | --- |
| name / department | `Name` / `Author` |
| expiry | `RequiredApiVersion` |
| clock in / out | `Enable()` / `Disable()` |
| parameter page | `Config` |
| queue position | `Priority` |

### Put together

**Badge + parameter page = a plugin the server recognises.**
No badge: the server never loads you. No parameter page: it runs but cannot be tuned.

### Minimal template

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

## Chapter 2 - Events

### What it is

Every action in the game (join, hurt, death, pickup, voice) raises an event.
Subscribe and your code runs when it happens.

### Three ways

```csharp
// 1) static events (most common)
PlayerEvents.Death += OnDeath;     // Enable
PlayerEvents.Death -= OnDeath;     // Disable (must be symmetric)

private void OnDeath(PlayerDeathEventArgs ev)
{
    ev.Attacker?.SendHint($"killed {ev.Player.Nickname}", 3f);
}
```

```csharp
// 2) CustomEventsHandler (cleaner with many events)
public class MyHandler : CustomEventsHandler
{
    public override void OnPlayerDeath(PlayerDeathEventArgs ev) { }
}
// Enable: CustomHandlersManager.RegisterEventsHandler(handler);
// Disable: CustomHandlersManager.UnregisterEventsHandler(handler);
```

```csharp
// 3) Harmony (only when LabAPI has no event)
Harmony harmony = new Harmony("com.me.myplugin");
harmony.PatchAll();
// Disable: harmony.UnpatchAll("com.me.myplugin");
```

### Naming rule

| Suffix | Meaning | Cancellable |
| --- | --- | --- |
| `-ing` | before the action | usually yes (`ev.IsAllowed = false`) |
| `-ed` | after the action | no |

### Common event fields

| Field | Meaning |
| --- | --- |
| `Player` | subject player |
| `IsAllowed` | set false to cancel |
| `Attacker` / `Target` / `Victim` | related players |
| `DamageHandler` | damage handle, editable |
| `Item` / `Pickup` / `Room` | related objects |

### Common events

| Scenario | Event |
| --- | --- |
| join / leave | `PlayerEvents.Joined` / `Left` |
| hurt / death | `Hurting` / `Hurt`, `Dying` / `Death` |
| pickup / drop | `PickingUpItem` / `DroppedItem` |
| voice | `SendingVoiceMessage` / `ReceivingVoiceMessage` |
| round | `ServerEvents.RoundStarting` / `RoundEnded` |

### Analogy: a doorbell

`-ing` = the door is still closed, you decide whether to open (`IsAllowed = false`);
`-ed` = the guest already came in, you just write it down; `ev.Player` is the visitor.

### Put together

**Event + API = automatic reaction.** “Player died (event) → notify the killer (API)”.
No polling, no timers: the game watches for you.

---

## Chapter 3 - Core API

### What it is

Wrapper classes under `LabApi.Features.Wrappers`. The four you need most:
`Player`, `Round`, `Server`, `Map`.

### Player

| Area | Members |
| --- | --- |
| get | `Player.List`, `ReadyList`, `Get(...)`, `GetByNickname` |
| identity | `Nickname`, `UserId`, `Role`, `Team`, `IsSCP`, `IsNTF` |
| health | `Health`, `MaxHealth`, `Heal()`, `Damage()`, `Kill()` |
| position | `Position`, `Rotation`, `Room`, `Zone` |
| inventory | `Items`, `AddItem()`, `RemoveItem()`, `DropItem()` |
| messages | `SendHint()`, `SendBroadcast()`, `SendConsoleMessage()` |
| admin | `Ban()`, `Kick()`, `Mute()`, `Reconnect()` |
| voice | `VoiceChannel`, `IsMuted`, `IsSpeaking` |

### Round / Server / Map

| Class | Members |
| --- | --- |
| `Round` | `IsRoundStarted`, `Start()`, `Restart()`, `End()`, `Duration` |
| `Server` | `Port`, `PlayerCount`, `RunCommand()`, `Shutdown()`, `BanPlayer()` |
| `Map` | `Rooms`, `Doors`, `GetRandomRoom()`, `TurnOffLights()`, `Pickups` |

### Recipes

```csharp
foreach (Player p in Player.ReadyList) p.SendHint("Round started!", 5f);
player.AddItem(ItemType.Radio);
Map.TurnOffLights(10f, FacilityZone.HeavyContainment);
Pickup p = Pickup.Create(ItemType.Medkit, position); p.Spawn();
Warhead.Start();
```

### Analogy: four remotes

`Player` = people; `Round` = the match clock; `Server` = master switch; `Map` = the facility.

### Put together

**Event + Player API = automatic service** (join → hint, item, heal).
**Round + Map = scene control** (round start → lights off, doors locked, items spawned).

---

## Chapter 4 - Commands

### What it is

Implement `CommandSystem.ICommand` with `[CommandHandler(typeof(...))]`;
LabAPI scans and registers automatically on `Enable()`.

### Three pools

| Attribute | Entry | Who |
| --- | --- | --- |
| `RemoteAdminCommandHandler` | RA panel | admins |
| `GameConsoleCommandHandler` | server console | owner / ops |
| `ClientCommandHandler` | client `~` console | players |

One class can carry several attributes and answer in all three places.

### Template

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
        return true;   // true = green success, false = red failure
    }
}
```

### Sub-commands

`ParentCommand` + `RegisterCommand(new SubA())` in the constructor; annotate children with
`[CommandHandler(typeof(MyToolsCommand))]`.

### Built-in commands

`labapi` / `lab`, `labapi list`, `labapi reload <name|all>`, `labapi reloadcommands`.

### Analogy: three radio channels

RA = admin channel; server console = ops channel; client `~` = field channel.
`[CommandHandler]` chooses which channel you listen on.

### Put together

**Command + API = admin tool**: `heal Alice` → find player, heal (API) → green success.

---

## All four together

```csharp
public class HelloPlugin : Plugin<HelloPlugin.Config>
{
    public override string Name => "HelloPlugin";
    public override string Description => "combined demo";
    public override string Author => "Me";
    public override Version RequiredApiVersion => LabApiProperties.CurrentVersion;

    public class Config { public string Welcome { get; set; } = "Welcome!"; }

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
        foreach (Player p in Player.ReadyList) p.SendHint("Welcome!", 5f);
        response = "sent";
        return true;
    }
}
```

Badge (ch.1) + doorbell (ch.2) + remotes (ch.3) + radio (ch.4).
