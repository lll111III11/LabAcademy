================================================================================
LabAcademy 学习插件包 v1.1.0
SCP:SL 14.2.9 · LabAPI 1.1.7 · .NET Framework 4.8
================================================================================

【包里有什么 / Contents / Содержимое】

  LabAcademy.dll              学习插件（放进 plugins/global 即自动加载）
  docs/zh/*.txt, *.md         中文：4 章入门（TXT 分章 + 完整 MD）
  docs/zh/advanced/*.txt      中文：17 篇进阶长文（RA/UI/显示/物品/Harmony 等）
  docs/zh/advanced-index.txt  进阶篇目录（中文）
  docs/en/*.txt, *.md         English: 4 chapters + advanced index
  docs/ru/*.txt, *.md         Русский: 4 главы + каталог продвинутых тем
  video/LabAcademy-zh.mp4     中文 AI 配音讲解视频
  video/LabAcademy-en.mp4     English AI-narrated video
  video/LabAcademy-ru.mp4     Видео с русской озвучкой

--------------------------------------------------------------------------------
【安装 / Install / Установка】

  1. 把 LabAcademy.dll 复制到：
     %APPDATA%\SCP Secret Laboratory\LabAPI\plugins\global\
  2. 重启服务器（或 labapi reload LabAcademy）
  3. 进服后输入 learn 即可查看；配置文件生成在：
     %APPDATA%\SCP Secret Laboratory\LabAPI\configs\<端口>\LabAcademy\config.yml

--------------------------------------------------------------------------------
【使用 / Usage / Использование】

  learn                 列出 4 章目录
  learn 1 .. learn 4    打开对应章节（玩家分 3 页显示，控制台输出全文）
  learn adv             进阶篇目录（17 个专题，游戏内分 2 页）
  learn adv 1..17       查看单篇摘要
  learn lang zh|en|ru   切换自己的语言

  三个入口都可用：客户端 ~ 控制台 / 服务器控制台 / RA 面板
  （客户端入口不需要管理员权限）

--------------------------------------------------------------------------------
【四章内容 / Four chapters / Четыре главы】

  第 1 章 插件骨架      工牌：Name/Author、Enable/Disable、Config、Priority、生命周期
  第 2 章 事件系统      门铃：-ing 可取消 / -ed 已发生、三种订阅写法、常用事件
  第 3 章 核心 API      四个遥控器：Player / Round / Server / Map、常用配方
  第 4 章 命令系统      对讲机三频道：RA / 服务器控制台 / 客户端 ~、父子命令

  每章按「它是什么 → 类比成什么 → 组合起来像什么」组织，附最小可编译代码。

--------------------------------------------------------------------------------
【视频 / Video / Видео】

  画幅 1920x1080，24 段：总览 + 4 章 + 四章合体 + 进阶导览 + 17 篇进阶。
  配音：Microsoft Edge 神经语音（zh-CN-Yunjian / en-US-Guy / ru-RU-Dmitry），
        磁性男声、语速略慢，带自然语调起伏。
  画面：PowerPoint 生成（石墨黑底 + 钢青细线 + 进度条），随配音自动翻页。
  脚本与分镜：video/scripts.json、video/slides.json（可自行重录替换）。

  另有大合集 Mega（插件站 Release 的独立资产，不在本 zip 内）：
  LabAcademy-Mega-zh / -en / -ru.mp4，40 段约 11 分钟，
  把 23 份进阶文档（00–23）串讲，并含 14 个「哎呀，这代码怎么写」纠错镜头。
  配音：zh-CN-Xiaoxiao / en-US-Aria / ru-RU-Svetlana（温和女声）。
  脚本与分镜：video/scripts-mega.json、video/slides-mega.json。

--------------------------------------------------------------------------------
【依赖 / Requirements / Требования】

  - SCP:SL Dedicated Server 14.2.9
  - LabAPI 1.1.7（服务器自带）
  - .NET Framework 4.8
  本插件不依赖 HintChorus / HintServiceMeow / RueI；
  显示使用原生 hint 富文本（size / align / voffset），装了任何 Hint 框架也能正常显示。

--------------------------------------------------------------------------------
【排查 / Troubleshooting / Диагностика】

  - 输入 learn 没反应：确认 DLL 在 plugins\global，且实验室日志出现
    "Successfully enabled 'LabAcademy'"。
  - 语言没变：learn lang ru 只影响你自己的游戏内显示；控制台输出跟随当前客户端设置。
  - 提示被别的 UI 挡住：调整 config.yml 里的 ui_size / ui_align / ui_v_offset。

  GitHub: https://github.com/lll111III11/HintChorus 之外的独立学习包，反馈请到插件站。
================================================================================
