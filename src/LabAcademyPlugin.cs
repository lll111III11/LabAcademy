using System;
using System.Collections.Generic;
using System.ComponentModel;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Handlers;
using LabApi.Features;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using LabApi.Loader.Features.Plugins;
using LabApi.Loader.Features.Plugins.Enums;
using MEC;
using UnityEngine;
using Logger = LabApi.Features.Console.Logger;

namespace LabAcademy;

/// <summary>
/// <b>LabAcademy —— LabAPI 学习插件</b>。
///
/// <para>安装后：玩家进服会收到「输入 learn 打开学习模块」的提示；
/// 在客户端 ~ 控制台、服务器控制台或 RA 面板输入 <c>learn</c>，
/// 即可按章查看 4 章 LabAPI 入门（中 / 英 / 俄）。</para>
///
/// <para>每章用「它是什么 → 类比成什么 → 组合起来像什么」讲解，并附最小可编译代码片段；
/// 游戏内使用原生 hint 富文本（字号 / 对齐 / 垂直偏移），不依赖任何 Hint 框架。</para>
/// </summary>
public sealed class LabAcademyPlugin : Plugin<LabAcademyPlugin.AcademyConfig>
{
    public class AcademyConfig
    {
        [Description("学习模块语言: auto / zh / en / ru（auto=中文）")]
        public string Language { get; set; } = "auto";

        [Description("玩家进服时提示学习模块入口")]
        public bool ShowOnJoin { get; set; } = true;

        [Description("章节标题 UI 字号(原生 hint, 可写 26 或 1.6em)")]
        public string UiSize { get; set; } = "26";

        [Description("章节 UI 对齐: left / center / right")]
        public string UiAlign { get; set; } = "right";

        [Description("章节 UI 垂直偏移(原生 hint, 如 6em)")]
        public string UiVOffset { get; set; } = "6em";

        [Description("标题/类比页显示时长(秒)")]
        public float PageDuration { get; set; } = 6f;

        [Description("要点页显示时长(秒)")]
        public float PointsDuration { get; set; } = 10f;

        [Description("代码页显示时长(秒)")]
        public float SnippetDuration { get; set; } = 12f;

        [Description("是否显示代码片段页")]
        public bool ShowSnippet { get; set; } = true;
    }

    private static LabAcademyPlugin? _instance;

    private static readonly Dictionary<ReferenceHub, string> PlayerLanguages = new Dictionary<ReferenceHub, string>();

    public override string Name => "LabAcademy";

    public override string Description => "LabAPI 学习插件：4 章入门，中/英/俄，游戏内直接查看";

    public override string Author => "LabAPI-Docs";

    public override Version RequiredApiVersion => LabApiProperties.CurrentVersion;

    public override LoadPriority Priority => LoadPriority.Lowest;

    internal static AcademyConfig? Current { get; private set; }

    public override void Enable()
    {
        _instance = this;
        Current = base.Config;
        PlayerEvents.Joined += OnPlayerJoined;
        PlayerEvents.Left += OnPlayerLeft;
        Logger.Info("[LabAcademy] 学习模块已加载 | learn 查看 4 章 | languages = zh/en/ru");
        Logger.Info("[LabAcademy] 玩家入口: 客户端 ~ 控制台输入 learn；管理入口: RA / 服务器控制台 learn");
    }

    public override void Disable()
    {
        PlayerEvents.Joined -= OnPlayerJoined;
        PlayerEvents.Left -= OnPlayerLeft;
        PlayerLanguages.Clear();
        Current = null;
        _instance = null;
    }

    private void OnPlayerJoined(PlayerJoinedEventArgs ev)
    {
        if (base.Config.ShowOnJoin && ev.Player != null)
        {
            string lang = LanguageOf(ev.Player);
            string text = "<size=22><align=right><voffset=5em><color=#8fd6ff>[LabAcademy]</color> 输入 <color=#ffd479>learn</color> 打开 LabAPI 学习模块（4 章）</voffset></align></size>";
            if (lang == "en")
            {
                text = "<size=22><align=right><voffset=5em><color=#8fd6ff>[LabAcademy]</color> type <color=#ffd479>learn</color> to open the LabAPI course (4 chapters)</voffset></align></size>";
            }
            else if (lang == "ru")
            {
                text = "<size=22><align=right><voffset=5em><color=#8fd6ff>[LabAcademy]</color> введите <color=#ffd479>learn</color>, чтобы открыть курс LabAPI (4 главы)</voffset></align></size>";
            }
            ev.Player.SendHint(text, 8f);
        }
    }

    private void OnPlayerLeft(PlayerLeftEventArgs ev)
    {
        if (ev.Player != null)
        {
            PlayerLanguages.Remove(ev.Player.ReferenceHub);
        }
    }

    internal static string LanguageOf(Player player)
    {
        if (player != null && PlayerLanguages.TryGetValue(player.ReferenceHub, out string? lang) && AcademyContent.IsLanguage(lang))
        {
            return lang;
        }
        AcademyConfig? config = Current;
        return AcademyContent.Normalize(config?.Language);
    }

    internal static void SetLanguage(Player player, string code)
    {
        if (player == null)
        {
            return;
        }
        PlayerLanguages[player.ReferenceHub] = AcademyContent.Normalize(code);
    }

    /// <summary>把一章拆成标题 / 要点 / 代码三页，按顺序发给玩家。</summary>
    internal static void ShowChapter(Player player, int index)
    {
        AcademyConfig? config = Current;
        if (player == null || config == null)
        {
            return;
        }
        Chapter[] chapters = AcademyContent.Get(LanguageOf(player));
        if (index < 0 || index >= chapters.Length)
        {
            return;
        }
        Chapter chapter = chapters[index];
        Timing.RunCoroutine(ShowChapterRoutine(player, chapter, config), Segment.Update);
    }

    private static IEnumerator<float> ShowChapterRoutine(Player player, Chapter chapter, AcademyConfig config)
    {
        string title = "<size=" + config.UiSize + "><align=" + config.UiAlign + "><voffset=" + config.UiVOffset + ">"
            + "<color=#8fd6ff>" + Escape(chapter.Title) + "</color>\n\n"
            + "<color=#ffd479>" + Escape(chapter.Analogy) + "</color>"
            + "</voffset></align></size>";
        player.SendHint(title, config.PageDuration);
        yield return Timing.WaitForSeconds(config.PageDuration + 0.5f);

        System.Text.StringBuilder builder = new System.Text.StringBuilder();
        builder.Append("<size=").Append(config.UiSize).Append("><align=").Append(config.UiAlign).Append("><voffset=").Append(config.UiVOffset).Append('>');
        builder.Append("<color=#8fd6ff>").Append(Escape(chapter.Title)).Append("</color>\n");
        for (int i = 0; i < chapter.Points.Length; i++)
        {
            builder.Append("<color=#ffd479>•</color> ").Append(Escape(chapter.Points[i])).Append('\n');
        }
        builder.Append("</voffset></align></size>");
        player.SendHint(builder.ToString(), config.PointsDuration);
        yield return Timing.WaitForSeconds(config.PointsDuration + 0.5f);

        if (config.ShowSnippet && !string.IsNullOrEmpty(chapter.Snippet))
        {
            string code = "<size=18><align=" + config.UiAlign + "><voffset=" + config.UiVOffset + ">"
                + "<color=#8fd6ff>" + Escape(chapter.Title) + " · code</color>\n"
                + "<color=#c9ff8a>" + Escape(chapter.Snippet) + "</color>"
                + "</voffset></align></size>";
            player.SendHint(code, config.SnippetDuration);
        }
    }

    /// <summary>hint 富文本只允许已知标签，正文里的尖括号转义掉，避免注入。</summary>
    private static string Escape(string text)
    {
        return (text ?? string.Empty).Replace("<", "＜").Replace(">", "＞");
    }

    /// <summary>给服务器控制台/RA 返回整章的纯文本。</summary>
    internal static string ChapterText(int index, string language)
    {
        Chapter[] chapters = AcademyContent.Get(language);
        if (index < 0 || index >= chapters.Length)
        {
            return string.Empty;
        }
        Chapter chapter = chapters[index];
        System.Text.StringBuilder builder = new System.Text.StringBuilder();
        builder.AppendLine(chapter.Title);
        builder.AppendLine(chapter.Analogy);
        for (int i = 0; i < chapter.Points.Length; i++)
        {
            builder.Append("  - ").AppendLine(chapter.Points[i]);
        }
        if (!string.IsNullOrEmpty(chapter.Snippet))
        {
            builder.AppendLine("  --- code ---");
            builder.AppendLine(chapter.Snippet);
        }
        return builder.ToString();
    }

    /// <summary>进阶篇对应的原始长文档文件名（学习包 docs/zh/advanced 下）。</summary>
    internal static readonly string[] AdvancedFiles =
    {
        "06_RA_CommandSystem.txt",
        "08_GameSystems.txt",
        "09_ExamplePlugin.txt",
        "10_OfficialSource.txt",
        "11_ArchitectureNaming.txt",
        "12_CustomUI.txt",
        "13_DisplaySystem.txt",
        "14_CapabilityList.txt",
        "15_LightObjectCharacter.txt",
        "16a_MoreMechanics.txt",
        "16b_CoreMechanics.txt",
        "17a_UI_FullModSquad.txt",
        "17b_ItemsKeycards.txt",
        "20_ItemSpawnRules.txt",
        "21_UI_Authority.txt",
        "22_IntegrityReport.txt",
        "23_Harmony.txt"
    };

    internal static string ListAdvancedText(string language)
    {
        AdvancedEntry[] entries = AdvancedContent.Get(language);
        System.Text.StringBuilder builder = new System.Text.StringBuilder();
        builder.AppendLine("[LabAcademy] advanced / 进阶篇 (" + AcademyContent.Label(language) + ")");
        for (int i = 0; i < entries.Length; i++)
        {
            builder.Append("  adv ").Append(i + 1).Append(". ").AppendLine(entries[i].Title);
        }
        return builder.ToString();
    }

    /// <summary>游戏内分两页展示进阶篇目录（9 + 8 条）。</summary>
    internal static void ShowAdvancedList(Player player)
    {
        AcademyConfig? config = Current;
        if (player == null || config == null)
        {
            return;
        }
        AdvancedEntry[] entries = AdvancedContent.Get(LanguageOf(player));
        Timing.RunCoroutine(ShowAdvancedListRoutine(player, entries, config), Segment.Update);
    }

    private static IEnumerator<float> ShowAdvancedListRoutine(Player player, AdvancedEntry[] entries, AcademyConfig config)
    {
        for (int page = 0; page < 2; page++)
        {
            System.Text.StringBuilder builder = new System.Text.StringBuilder();
            builder.Append("<size=").Append(config.UiSize).Append("><align=").Append(config.UiAlign).Append("><voffset=").Append(config.UiVOffset).Append('>');
            builder.Append("<color=#8fd6ff>adv · ").Append(page == 0 ? "1-9" : "10-17").Append("</color>\n");
            int start = page * 9;
            int end = Math.Min(start + 9, entries.Length);
            for (int i = start; i < end; i++)
            {
                builder.Append("<color=#ffd479>adv ").Append(i + 1).Append("</color> ").Append(Escape(entries[i].Title)).Append('\n');
            }
            builder.Append("</voffset></align></size>");
            player.SendHint(builder.ToString(), config.PointsDuration);
            if (page == 0)
            {
                yield return Timing.WaitForSeconds(config.PointsDuration + 0.5f);
            }
        }
    }

    internal static void ShowAdvanced(Player player, int index)
    {
        AcademyConfig? config = Current;
        if (player == null || config == null)
        {
            return;
        }
        AdvancedEntry[] entries = AdvancedContent.Get(LanguageOf(player));
        if (index < 0 || index >= entries.Length)
        {
            return;
        }
        AdvancedEntry entry = entries[index];
        string text = "<size=" + config.UiSize + "><align=" + config.UiAlign + "><voffset=" + config.UiVOffset + ">"
            + "<color=#8fd6ff>" + Escape(entry.Title) + "</color>\n\n"
            + Escape(entry.Summary) + "\n\n"
            + "<color=#9fb6d6>full doc: docs/zh/advanced/" + AdvancedFiles[index] + "</color>"
            + "</voffset></align></size>";
        player.SendHint(text, config.PointsDuration);
    }

    internal static string AdvancedText(int index, string language)
    {
        AdvancedEntry[] entries = AdvancedContent.Get(language);
        if (index < 0 || index >= entries.Length)
        {
            return string.Empty;
        }
        return entries[index].Title + "\n" + entries[index].Summary
            + "\n  doc: docs/zh/advanced/" + AdvancedFiles[index];
    }

    internal static string ListText(string language)
    {
        Chapter[] chapters = AcademyContent.Get(language);
        System.Text.StringBuilder builder = new System.Text.StringBuilder();
        builder.AppendLine("[LabAcademy] 4 chapters (" + AcademyContent.Label(language) + ")");
        for (int i = 0; i < chapters.Length; i++)
        {
            builder.Append("  ").Append(i + 1).Append(". ").AppendLine(chapters[i].Title);
        }
        return builder.ToString();
    }
}
