using System;
using CommandSystem;
using LabApi.Features.Wrappers;

namespace LabAcademy;

/// <summary>
/// <b>learn 命令</b>：客户端 ~ 控制台 / 服务器控制台 / RA 面板三处可用。
///
/// <para><c>learn</c> 列出 4 章；<c>learn 1..4</c> 打开对应章节
/// （玩家看到 3 页 hint，控制台直接输出全文）；<c>learn lang zh|en|ru</c> 切换语言。</para>
/// </summary>
[CommandHandler(typeof(ClientCommandHandler))]
[CommandHandler(typeof(GameConsoleCommandHandler))]
[CommandHandler(typeof(RemoteAdminCommandHandler))]
public sealed class LearnCommand : ICommand, IUsageProvider
{
    public string Command => "learn";

    public string[] Aliases => new[] { "labacademy" };

    public string Description => "LabAPI 学习模块：4 章入门 + 17 篇进阶（中/英/俄）";

    public string[] Usage => new[] { "list", "1-4", "adv", "adv 1-17", "lang zh|en|ru" };

    public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
    {
        Player? player = null;
        try
        {
            player = Player.Get(sender);
        }
        catch (Exception)
        {
        }

        string first = arguments.Count > 0 ? (arguments.Array?[arguments.Offset] ?? string.Empty).Trim() : string.Empty;

        if (first.Equals("lang", StringComparison.OrdinalIgnoreCase))
        {
            if (arguments.Count < 2)
            {
                response = "用法: learn lang zh|en|ru";
                return false;
            }
            string code = (arguments.Array?[arguments.Offset + 1] ?? string.Empty).Trim();
            if (!AcademyContent.IsLanguage(code))
            {
                response = "语言只能是 zh / en / ru";
                return false;
            }
            if (player != null)
            {
                LabAcademyPlugin.SetLanguage(player, code);
            }
            response = "[LabAcademy] language = " + AcademyContent.Normalize(code);
            return true;
        }

        string language = player != null
            ? LabAcademyPlugin.LanguageOf(player)
            : AcademyContent.Normalize(LabAcademyPlugin.Current?.Language);

        if (first.Equals("adv", StringComparison.OrdinalIgnoreCase))
        {
            int advIndex;
            if (arguments.Count >= 2 && int.TryParse(arguments.Array?[arguments.Offset + 1], out advIndex)
                && advIndex >= 1 && advIndex <= AdvancedContent.Count)
            {
                if (player != null)
                {
                    LabAcademyPlugin.ShowAdvanced(player, advIndex - 1);
                    response = "[LabAcademy] 进阶篇 " + advIndex + " 已推送（完整长文见学习包）。";
                }
                else
                {
                    response = LabAcademyPlugin.AdvancedText(advIndex - 1, language);
                }
                return true;
            }

            if (player != null)
            {
                LabAcademyPlugin.ShowAdvancedList(player);
                response = "[LabAcademy] 进阶篇目录已推送（adv 1-" + AdvancedContent.Count + "）。";
            }
            else
            {
                response = LabAcademyPlugin.ListAdvancedText(language);
            }
            return true;
        }

        if (first.Length == 0 || first.Equals("list", StringComparison.OrdinalIgnoreCase))
        {
            response = LabAcademyPlugin.ListText(language)
                + "\n用法: learn 1-4 | learn lang zh|en|ru";
            return true;
        }

        int index;
        if (!int.TryParse(first, out index) || index < 1 || index > 4)
        {
            response = "[LabAcademy] 章节只能是 1-4；输入 learn 查看目录。";
            return false;
        }

        if (player != null)
        {
            LabAcademyPlugin.ShowChapter(player, index - 1);
            response = "[LabAcademy] 第 " + index + " 章已推送（游戏内分 3 页显示）。";
            return true;
        }

        response = LabAcademyPlugin.ChapterText(index - 1, language);
        return true;
    }
}
