# 只支持 MCP 时如何开始

如果当前客户端能让模型调用 MCP 工具但不能加载技能，复制下面整段作为新对话的第一条消息。它只负责引导和只读检查，不会安装技能或保存配置。如果客户端没有对话功能，请由使用者或管理员按[接入说明](connection.md)操作。

```text
请引导我使用 One Shot。只有在 Windows WorkBuddy 中已导入 GitHub 技能包并需首次连接时，首次答复才以这两行开始，作为可点击的 Markdown 链接原样给出，不要用代码块。不要先问我是否配置过。

1. [登录 One Shot 官网](https://studio.oneshot.ac.cn/sign-in)，已登录可跳过。
2. [下载 Windows 连接助手 One-Shot-MCPs-Pass.exe](https://github.com/yhn277/oneshot-skill/releases/download/v0.2.6/One-Shot-MCPs-Pass.exe)，打开后点「已安装，检查并继续」。

已从市场安装时改点「市场已安装，只配连接」。其他客户端或操作系统不运行此 EXE，按自身支持的 MCP 设置引导。如已配置则直接复用。我只同意先了解步骤。你不代我打开链接、下载、启动、登录或配置。只在本人接受后才进行在线只读验证。使用 Windows 助手时由我核对来源与校验值，助手未签名，遇到拦截不绕过保护。核对所选 WorkBuddy 后，已有连接直接复用。只有我确认缺少服务才新增。

保存前提醒我，查询工具要求使用 tools:read。官方地址是 https://studio.oneshot.ac.cn/mcp ，密钥会经认证头发送到该地址。对话可能消耗用量。由我本人在 https://studio.oneshot.ac.cn/settings/api?tab=keys 取得专用密钥，只在个人电脑且接受本机明文保存时粘贴到助手，其他服务保持原样。提示重启后由我本人重启 WorkBuddy 并确认信任。401 核对原项与有效期，403 核对权限。仅在我明确选择手动配置且个人配置为空时展示下方占位示例，不覆盖已有配置，保留 Bearer 后的空格。

{"mcpServers":{"oneshot-studio":{"type":"streamable-http","url":"https://studio.oneshot.ac.cn/mcp","headers":{"Authorization":"Bearer <YOUR_ONESHOT_API_KEY>"},"timeout":60000}}}

其他已确认支持 OAuth 的客户端，由我从原服务发起 OAuth，在 https://studio.oneshot.ac.cn/register 或 https://studio.oneshot.ac.cn/sign-in 本人注册、登录并核对应用与授权范围。

所有客户端都不要代填、截图、读取登录页面、密钥页、配置编辑器、剪贴板或向我索取任何凭据。网站登录不代表 MCP 已授权。已配置且获准查询时直接复用。若没有自动恢复，告诉我回原对话说“继续只读检查”。

经我同意后，从该官方 MCP 的 oneshot_list_tools 分页查 free-protein-properties 的 properties 模式，用 oneshot_get_tool_schema 核对实际输入要求和规则摘要。若不可用，区分未加载、未授权、缺权限、网络异常和目标不可见。只报告实际读到的内容和下一步。不得用网页或本地示例冒充 MCP 响应。不要查询个人历史、上传、提交计算、付款或下载。
```
