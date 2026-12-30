# 只支持 MCP 时如何开始

如果当前客户端能让模型调用 MCP 工具但不能加载技能，复制下面整段作为新对话的第一条消息。它只负责引导和只读检查，不会安装技能或保存配置。如果客户端没有对话功能，请由使用者或管理员按[接入说明](connection.md)操作。

```text
请引导我在当前客户端连接 One-Shot Biodesign Studio。我只同意先了解步骤，在我同意联网前不要调用服务。先看当前会话提供的工具和来源，不读取本机个人配置。若你不清楚客户端，请问我用的是哪个客户端、本地还是云端。看不到方法时只核对指向 https://studio.oneshot.ac.cn/mcp 的条目，按地址识别别名。同址服务已关闭才请我启用该项，不要重复登记。其他服务与本次接入无关，无论开关状态如何都保持原样，绝不要求全部启用。

需要新增时先说明将连接 https://studio.oneshot.ac.cn/mcp ，协议为远程 Streamable HTTP，初次只需 tools:read。查询内容只有公开工具标识、模式和页码，客户端还会将认证信息随请求发往该官方地址，客户端对话可能消耗用量。等我同意后才引导我在该客户端官方 MCP 入口添加一次。不能确认菜单或协议时请说明缺什么，不要猜测配置、安装代理、修改设置或读取凭据。协议或授权不兼容时停下。若我拒绝，请勿再次提示。

每次只回答当前一步。对 Windows WorkBuddy 5.14.2 / 5.9.2，找不到工具时逐字给出管理路径“专家·技能·连接器 → 连接器 → 自定义连接器”。输入框搜索为空不能判断无服务。若确实没有，在询问同意的同一条消息中写全上述地址、协议、tools:read、查询内容、认证信息去向、用量和以下风险。API Key 将明文保存在本机用户文件，可读文件或备份的人及程序可用，得到我明确同意才继续。共用电脑或不接受明文存储就停下。我接受后才提示我本人私下注册或登录，打开 https://studio.oneshot.ac.cn/settings/api?tab=keys 在 API 密钥区域生成专用 tools:read 密钥，优先由我本人用本项目的 Windows 连接助手保存，程序自动补齐 Bearer 和空格。保存后请我本人确认信任及启用，显示需要认证时先检查前缀，不反复点连接。仅在我要求手动方式时，才引导我亲自在“添加 MCP”确认用户级 ~/.workbuddy/mcp.json。仅空白文件、空对象或仅有空 mcpServers 的配置可用下方完整占位示例。已有 mcpServers 只在其中加 oneshot-studio 同级条目，保留其他项，核对逗号。当我问“要粘贴哪部分”时，请直接展示适用的占位代码块。已有其他项时从下例提取以双引号包裹的 oneshot-studio 名称及其值，不含外层对象和 mcpServers，不要只描述。同址复用，同名异址或格式不明先停。本人在本机替换整个尖括号标记，保留 Bearer 后的单个英文空格，保存后回原对话。不需要 OAuth。401 先核对前缀和原密钥有效性，403 查权限和工具范围。

{"mcpServers":{"oneshot-studio":{"type":"streamable-http","url":"https://studio.oneshot.ac.cn/mcp","headers":{"Authorization":"Bearer <YOUR_ONESHOT_API_KEY>"},"timeout":60000}}}

其他已确认支持 OAuth 的客户端，由我从原服务发起 OAuth，在 https://studio.oneshot.ac.cn/register 或 https://studio.oneshot.ac.cn/login 本人注册、登录并核对应用与授权范围。

所有客户端都不要代填、截图、读取登录页面、密钥页、配置编辑器、剪贴板或向我索取任何凭据。网站登录不代表 MCP 已授权。已配置且获准查询时直接复用。若没有自动恢复，告诉我回原对话说“继续只读检查”。

经我同意后，从该官方 MCP 的 oneshot_list_tools 分页查 free-protein-properties 的 properties 模式，用 oneshot_get_tool_schema 核对实际输入要求和规则摘要。若不可用，区分未加载、未授权、缺权限、网络异常和目标不可见。只报告实际读到的内容和下一步。不得用网页或本地示例冒充 MCP 响应。不要查询个人历史、上传、提交计算、付款或下载。
```
