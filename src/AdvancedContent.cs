using System;

namespace LabAcademy;

/// <summary>进阶篇条目：对应学习包 docs/zh/advanced 下的原始长文档。</summary>
internal sealed class AdvancedEntry
{
    internal string Title = string.Empty;

    internal string Summary = string.Empty;
}

/// <summary>
/// <b>进阶篇目录</b>：17 个专题（中 / 英 / 俄），游戏内只给标题与一句话摘要，
/// 完整长文放在学习包的 docs/zh/advanced 目录。
/// </summary>
internal static class AdvancedContent
{
    internal static AdvancedEntry[] Get(string language)
    {
        switch (AcademyContent.Normalize(language))
        {
            case "en": return English;
            case "ru": return Russian;
            default: return Chinese;
        }
    }

    internal static int Count => Chinese.Length;

    private static AdvancedEntry E(string title, string summary)
    {
        return new AdvancedEntry { Title = title, Summary = summary };
    }

    private static readonly AdvancedEntry[] Chinese =
    {
        E("01 · RA 面板与 CommandSystem", "RA 界面逻辑、三类命令池与自定义面板扩展点。"),
        E("02 · 游戏本体关键系统速查", "31 个角色命名空间与关键系统地图，按功能分组。"),
        E("03 · 完整示例插件源码", "覆盖第 1–4 章全部写法、实测可编译的完整插件。"),
        E("04 · 官方源码与官方示例", "LabAPI-master 目录结构、示例清单与版本对照。"),
        E("05 · 架构与命名详解", "ID 系统、命名规律、属性语义、枚举词典。"),
        E("06 · 自定义 UI 全攻略", "ServerSpecificSettings 四条服务端 UI 路线。"),
        E("07 · 显示系统全攻略", "地图生成 / 广播 / 屏幕文字 / 动态挂载四大通道。"),
        E("08 · 全量能力清单", "游戏本体约 170 个原生事件全表与能力矩阵。"),
        E("09 · 光源·物体·人物系统", "灯光、系统名称、物体、人物刷新、装备与设置。"),
        E("10 · 更多机制详解", "成就、帧循环等零散但有用的机制合集。"),
        E("11 · 核心机制详解", "扣血加血、隔离区、穿透判断、096 锁定。"),
        E("12 · UI 系统 FullModSquad 实战", "TextToy 3D 独立面板方案与四代路线取舍。"),
        E("13 · 物品与钥匙卡系统", "门权限位、配装、武器配件、护甲计算。"),
        E("14 · 物品生成规则", "ItemSpawnpointBase 生成机制与社区插件对照。"),
        E("15 · UI 系统权威参考", "以源码行号为准的 UI 核对基准，冲突以它为准。"),
        E("16 · 完整性校验报告", "第 1 批：对 12/13/17 三份 UI 文档逐条源码核对。"),
        E("17 · Harmony 补丁全攻略", "0Harmony 2.2.2 补丁写法、优先级与卸载。")
    };

    private static readonly AdvancedEntry[] English =
    {
        E("01 · RA panel & CommandSystem", "RA UI logic, three command pools and custom panel extension points."),
        E("02 · Core game systems map", "31 role namespaces plus a functional map of key systems."),
        E("03 · Full example plugin", "A compilable plugin covering every pattern from chapters 1-4."),
        E("04 · Official source & samples", "LabAPI-master layout, sample index and version matching."),
        E("05 · Architecture & naming", "ID system, naming rules, attribute semantics, enum dictionary."),
        E("06 · Custom UI guide", "Four server-side UI routes built on ServerSpecificSettings."),
        E("07 · Display system guide", "Map gen / broadcast / screen text / dynamic attachment."),
        E("08 · Full capability list", "About 170 native game events and a capability matrix."),
        E("09 · Light, object & character", "Lights, names, objects, respawn, equipment and settings."),
        E("10 · More mechanics", "Achievements, frame loop and other small but useful mechanics."),
        E("11 · Core mechanics", "Damage/heal, containment, penetration checks, SCP-096 lock."),
        E("12 · UI in FullModSquad", "TextToy 3D panel approach and trade-offs across four generations."),
        E("13 · Items & keycards", "Door permission flags, loadouts, attachments, armor math."),
        E("14 · Item spawn rules", "ItemSpawnpointBase spawning and comparison with community plugins."),
        E("15 · UI authority reference", "Source-line verified UI reference; wins any conflict."),
        E("16 · Integrity report", "Batch 1: source-verified review of UI docs 12/13/17."),
        E("17 · Harmony patching", "0Harmony 2.2.2 patching, priority and unpatching.")
    };

    private static readonly AdvancedEntry[] Russian =
    {
        E("01 · Панель RA и CommandSystem", "Логика интерфейса RA, три пула команд и точки расширения панелей."),
        E("02 · Карта ключевых систем", "31 пространство имён ролей и карта ключевых систем по функциям."),
        E("03 · Полный пример плагина", "Компилируемый плагин, покрывающий все приёмы глав 1-4."),
        E("04 · Официальный код и примеры", "Структура LabAPI-master, список примеров и сверка версий."),
        E("05 · Архитектура и имена", "Система ID, правила имён, семантика атрибутов, словарь перечислений."),
        E("06 · Гайд по своему UI", "Четыре серверных маршрута UI на ServerSpecificSettings."),
        E("07 · Система отображения", "Генерация карты / broadcast / текст на экране / динамическое крепление."),
        E("08 · Полный список возможностей", "Около 170 нативных событий игры и матрица возможностей."),
        E("09 · Свет, объекты, персонажи", "Свет, имена, объекты, респавн, снаряжение и настройки."),
        E("10 · Другие механики", "Достижения, цикл кадров и прочие мелкие полезные механики."),
        E("11 · Ключевые механики", "Урон/лечение, изоляция, проверка пробития, блокировка SCP-096."),
        E("12 · UI в FullModSquad", "Подход TextToy 3D и компромиссы четырёх поколений."),
        E("13 · Предметы и ключ-карты", "Флаги доступа дверей, снаряжение, обвесы, расчёт брони."),
        E("14 · Правила спавна предметов", "Спавн через ItemSpawnpointBase и сравнение с плагинами сообщества."),
        E("15 · Эталонный справочник UI", "Проверенный по строкам исходников UI-справочник; при конфликте главный."),
        E("16 · Отчёт целостности", "Партия 1: построчная сверка UI-документов 12/13/17 с исходниками."),
        E("17 · Harmony-патчи", "Патчи 0Harmony 2.2.2, приоритеты и снятие.")
    };
}
