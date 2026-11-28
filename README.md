# LabAcademy — LabAPI 学习插件 / LabAPI Learning Plugin

> SCP:SL 14.2.9 · LabAPI 1.1.7 · .NET Framework 4.8

一个装进服务器就能在游戏里学 LabAPI 的插件：4 章入门 + 17 篇进阶专题，中 / 英 / 俄三语，
配套 TXT / Markdown 文档与三语 AI 配音讲解视频。

A plugin that teaches LabAPI in game: 4 chapters + 17 advanced topics,
Chinese / English / Russian, with TXT / Markdown docs and AI-narrated videos.

---

## 安装 / Install

1. 下载 `LabAcademy.dll`（Release 资产或插件包内）。
2. 放到 `%APPDATA%\SCP Secret Laboratory\LabAPI\plugins\global\`。
3. 重启服务器，或控制台执行 `labapi reload LabAcademy`。

## 使用 / Usage

| 命令 | 作用 |
| --- | --- |
| `learn` | 列出 4 章目录 |
| `learn 1` … `learn 4` | 打开对应章节（游戏内 3 页 hint，控制台输出全文） |
| `learn adv` | 进阶篇目录（17 个专题，游戏内分 2 页） |
| `learn adv 1` … `learn adv 17` | 查看单篇摘要 |
| `learn lang zh\|en\|ru` | 切换自己的语言 |

三个入口：客户端 `~` 控制台 / 服务器控制台 / RA 面板。

## 四章 / Chapters

1. **插件骨架**（工牌）：目录、基类、生命周期、配置、权限、日志
2. **事件系统**（门铃）：三种写法、-ing / -ed、可取消事件
3. **核心 API**（四个遥控器）：Player / Round / Server / Map
4. **命令系统**（对讲机三频道）：ICommand、ParentCommand 子命令

## 进阶篇 / Advanced（17 专题）

docs/zh/advanced/ 下收录 17 篇长文，游戏内 `learn adv` 查看目录：

RA 面板与 CommandSystem、游戏本体关键系统、完整示例插件、官方源码与示例、
架构与命名、自定义 UI、显示系统、全量能力清单、光源/物体/人物、更多机制、
核心机制、UI in FullModSquad、物品与钥匙卡、物品生成规则、UI 权威参考、
完整性校验报告、Harmony 补丁全攻略。

英文 / 俄文提供 `advanced-index.txt` 目录与一句话摘要。

## 学习包 / Package

Release 里的 `LabAcademy-Package-1.1.0.zip` 含：

- `LabAcademy.dll`
- `docs/zh|en|ru`：每语 5 个 TXT（总览 + 4 章）+ 完整 MD
- `docs/zh/advanced`：17 篇进阶长文（约 260 KB）
- `docs/{zh,en,ru}/advanced-index.txt`：三语进阶目录
- `video/LabAcademy-zh|en|ru.mp4`：三语配音讲解视频（1080p）

## 视频 / Videos

**教学视频（包内）** `video/LabAcademy-zh|en|ru.mp4`

- 24 段：总览 + 4 章 + 四章合体 + 进阶导览 + 17 篇进阶，随配音自动翻页
- 配音：Microsoft Edge 神经语音（zh-CN-Yunjian / en-US-Guy / ru-RU-Dmitry），磁性男声、语速略慢
- 画面：PowerPoint 生成，石墨黑底 + 钢青细线，1080p 30fps

**大合集 Mega（Release 独立资产，不在 zip 内）** `LabAcademy-Mega-zh|en|ru.mp4`

- 40 段，约 11 分钟：把 `C:\Users\35762\Desktop\LabAPI API调用` 的 23 份文档（00–23）串成一条链
- 8 个部分：基础 → 索引 → RA/UI → 显示/能力 → 世界/机制 → 物品 → 工程化 → 收束
- 含 14 个「哎呀，这代码怎么写」纠错镜头：错误写法（红）→ 为什么错 → 正确写法（青）
- 配音：zh-CN-Xiaoxiao / en-US-Aria / ru-RU-Svetlana（温和女声）；画面同款石墨黑底，代码段用 Consolas

配音稿与分镜：`package/video/scripts.json`、`slides.json`（教学版）；`scripts-mega.json`、`slides-mega.json`（合集）。

## 依赖 / Requirements

- SCP:SL Dedicated Server 14.2.9
- LabAPI 1.1.7
- .NET Framework 4.8

不依赖 HintChorus / HintServiceMeow / RueI；显示使用原生 hint 富文本（size / align / voffset）。
