# 选择你正在使用的客户端

只展示匹配当前客户端的一条路径。请本人确认主机、当前账号和工作区。以下入口依据 2026-12-29 查阅的官方资料，具体选项以本人版本为准。安装技能与授权远程服务分开处理。优先复用来源已经核准的连接。

## WorkBuddy 桌面端

Windows WorkBuddy 用户首次点名 One Shot，先按[首答模板](../SKILL.md)给官网登录和 GitHub EXE 直链。仅在后续排错时，5.14.2 / 5.9.2 查看「专家·技能·连接器 → 连接器 → 自定义连接器」，输入框找不到不能判定缺少服务。按[首次连接与 API Key 模板](workbuddy.md)操作。本人接受本机明文保存后，才引导在官网生成专用只读密钥并由本人使用连接助手，无法使用时按手动说明操作。能用原服务就跳过新增。不要求再走 OAuth。其他版本须先确认界面和认证方式。

本人可尝试右栏「+ → 打开浏览器」，无法确保操作私密时用本人系统浏览器。不可代看登录、密钥或配置编辑页面。若已有其他类型授权，沿用原项，不擅自转换。重连可能重试上一步，写入回执不明时先停止。见[连接器](https://www.codebuddy.cn/docs/workbuddy/From-Beginner-to-Expert-Guide/Function-Description/Connector)、[MCP](https://www.codebuddy.cn/docs/workbuddy/From-Beginner-to-Expert-Guide/Function-Description/MCP-Guide)、[内置浏览器](https://www.codebuddy.cn/docs/workbuddy/From-Beginner-to-Expert-Guide/Function-Description/Right-Sidebar)。

## Codex 本地主机

输入 `/mcp` 查看当前服务。桌面端在 Settings → MCP servers 检查条目。缺少时本人参照[One-Shot 接入页](https://studio.oneshot.ac.cn/api-docs)对应 Codex 类型完成登记，保留其他配置。只请求工具读取权限，不照抄额外权限。已有条目需要登录时由本人选择 Authenticate 或按[Codex 文档](https://developers.openai.com/codex/mcp/)完成授权。不要把该登记用于其他客户端。

## Claude Code 本地

在 `/mcp` 查看服务和认证状态。仅当未注册、用户同意且已核实版本及本地作用域时，用户可按[官方 HTTP 添加说明](https://code.claude.com/docs/en/mcp)自行在终端执行 `claude mcp add --transport http oneshot https://studio.oneshot.ac.cn/mcp`。这会新增本地服务记录。授权仍由本人在客户端完成，若登记或权限范围不匹配则停止。不要把凭据放进命令或对话。

## VS Code 的 Copilot 会话

在 Chat: Open Customizations 中查看 MCP Servers，确认当前使用的代理及配置范围。未添加时，本人可在命令面板选择 `MCP: Add Server`，选择 HTTP，填写[接入参数](connection.md)并审阅信任提示。见[微软文档](https://code.visualstudio.com/docs/copilot/customization/mcp-servers)。VS Code 中的其他代理可能有自己的服务器列表。

## 其他客户端或无界面的运行环境

只描述通用步骤。让用户通过本客户端官方的 MCP 管理界面确认远程 Streamable HTTP、OAuth、工具开关和授权范围。没有依据时不要编造按钮、字段、命令或回调。无本地登录入口时由管理员确认受支持的远端授权方式，禁止把回调链接发到聊天。纯 MCP 程序缺少模型或对话层时，需要使用者自己操作服务管理界面。
