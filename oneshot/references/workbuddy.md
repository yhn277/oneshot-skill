# WorkBuddy 连接指南（GitHub 版）

## Windows WorkBuddy 首次使用或尚未给齐入口

直接发送以下内容，不要插入连接器检查或确认问题。两行链接在同一条回复，顺序不可替换。

1. [登录 One Shot 官网](https://studio.oneshot.ac.cn/sign-in)，已登录可跳过。
2. [下载 Windows 连接助手 One-Shot-MCPs-Pass.exe](https://github.com/yhn277/oneshot-skill/releases/download/v0.2.6/One-Shot-MCPs-Pass.exe)，打开后点「已安装，检查并继续」。

已有连接可跳过以上两步。首次使用请点「去官网获取密钥」，只在助手里粘贴，别发到聊天。助手未签名，密钥会明文保存在本机。完成后回这里说「继续」，无需发送文件。

## 入口已给出后，根据用户进度只答当前一步

- 本人点击登录。用户已登录时直接引导第 2 行。已装 GitHub 版不必再次导入。若用户明确已装市场版，应改点「市场已安装，只配连接」，跳过 ZIP 检查。遇到系统阻止或不愿下载时不要绕过保护，可按本人选择提供手动方式。
- 已下载并想使用助手：提示本人核对[发布者与校验值](https://github.com/yhn277/oneshot-skill/releases/tag/v0.2.6)，自行启动并核对目标窗口，点「已安装，检查并继续」。若看到已有服务，点「复用原连接，去验证」。出现冲突只核对原项，不重复新增。多窗口无法区分时先停。
- 准备配置、取密钥或要求新增：给出下面这一句提示。本人在助手中勾选同意并确认保存即可。展示链接本身无需提前征求同意。不要替本人作决定或在聊天中反复询问。

> 助手把密钥明文保存在本机 WorkBuddy 个人配置，能读取配置或备份的人也能使用。调用时密钥通过认证头发往 https://studio.oneshot.ac.cn/mcp 。查询工具与输入要求只选 tools:read，只发送公开工具标识、模式和页码，客户端可能消耗用量。只在私人设备且你接受时继续，不要把密钥发到聊天。

- 本人同意后，点「去官网获取密钥」。按下方说明操作。本人粘贴原值，助手补齐前缀。先确认个人和项目没有重复的官方地址，关闭配置编辑器，其他服务保持原样。本人确认目标与存储范围后点「保存 One-Shot 连接」。不要代用户操作登录页、授权页、剪贴板、下载或程序。
- 已保存：本人保存手头工作、等任务结束，完全退出再打开同一个 WorkBuddy。接着到第四步，不重复生成密钥。
- 已有连接、遇到报错或希望手动处理才查看「专家·技能·连接器 → 连接器 → 自定义连接器」。按地址复用原项，名称可以不同。搜索为空不能说明未配置。已配却未加载时按[排查表](diagnostics.md)处理。
- 用户拒绝、设备共享、无法确定目标、单位不允许明文存储时停止配置。

### 本人获取密钥

1. 停止屏幕共享、录屏和助手代操作。使用自己控制的浏览器[登录](https://studio.oneshot.ac.cn/sign-in)，首次使用先[注册](https://studio.oneshot.ac.cn/register)。客户端能安全打开官网时也可本人操作，无法确保私密时使用独立的系统浏览器。
2. 打开 [One-Shot 接入设置](https://studio.oneshot.ac.cn/settings/api?tab=keys)，在「API 与 MCP 接入」的「API 密钥」区域为 WorkBuddy 创建专用密钥。只读示例只选 `tools:read`。若可限制工具，示例只需 `free-protein-properties`。若可设置有效期，选择覆盖测试的短期限。无法限制到所需范围时先停下，勿默认接受更大权限。
3. 使用助手时只粘贴到本机助手遮罩框，手动方式只填入自己的 WorkBuddy 个人配置。不要发给助手、粘贴到聊天、写进技能文件或共享项目。助手不得查看页面、剪贴板、截图、日志或用户配置。网页登录只为生成密钥，这条路径无需再找 OAuth 授权按钮。

## 第三步　只在本人明确选择手动接入时展开

在「自定义连接器 → 添加 MCP」确认配置文件路径为个人的 `~/.workbuddy/mcp.json`。用户级设置可能供多个项目使用。若是共享项目、单条表单或看不清保存范围，先取消，不套用整份模板。

**空白文件、只有空对象或仅有空的 mcpServers 对象**才用下面的完整示例。若已有任何其他设置，跳到下一个示例。以下均为占位符，不可原样保存或联网测试。

```json
{
  "mcpServers": {
    "oneshot-studio": {
      "type": "streamable-http",
      "url": "https://studio.oneshot.ac.cn/mcp",
      "headers": {
        "Authorization": "Bearer <YOUR_ONESHOT_API_KEY>"
      },
      "timeout": 60000
    }
  }
}
```

**已有其他服务**时，保留原文件所有内容。在现有 `mcpServers` 的花括号里加入下面这一项，与其他服务同级。若已有最后一项，在它的结束花括号后加一个英文逗号，再粘贴片段。空的 `mcpServers` 不加逗号。不要再套一层 `mcpServers`。非空文件缺少该字段或格式不明时先取消，别覆盖。

```text
"oneshot-studio": {
  "type": "streamable-http",
  "url": "https://studio.oneshot.ac.cn/mcp",
  "headers": {
    "Authorization": "Bearer <YOUR_ONESHOT_API_KEY>"
  },
  "timeout": 60000
}
```

本人仅在本机编辑器中将 `<YOUR_ONESHOT_API_KEY>` 连同尖括号替换为密钥。保留英文双引号、一个 `Bearer` 和紧随其后的一个英文空格，不加换行。再次核对官方 HTTPS 地址、无重名或同址项、无多余逗号后点「保存」。认证信息将由客户端随请求发给该服务。不要用在线 JSON 校验器。不要把填好的配置发给任何人。助手要直接给出适用的占位代码块，已有其他项时只展示单条片段，绝不代填或代保存。

## 第四步　本人确认信任并回原对话验证

在「专家·技能·连接器 → 连接器 → 自定义连接器」展开刚添加的官方服务。若提示需要信任，只由本人检查地址后点「信任」。确认这一个服务已启用。出现「需要认证」先按[状态排查](diagnostics.md)，不要反复点连接。显示工具数后再回对话。

> 已在本机保存，继续刚才的 One-Shot 只读检查，不提交。

保存不保证自动回到对话。若原对话仍看不到方法，查看原服务的启用状态、作用域和工具开关，再开新对话说“请用 One-Shot 只查 Protein Properties 的输入要求，不上传、不提交”。不要添加第二次。

助手按[连接核验](connection.md)只使用官方 MCP 的 `oneshot_list_tools` 和 `oneshot_get_tool_schema`。示例需在实际目录中找到 `free-protein-properties` 的 `properties`，核对规则摘要一致，再报告真实输入要求。只查到目录就只报告目录可读。保存成功、网页已登录、工具亮绿灯都不足以证明查询通过。以后复用原连接。

## 遇到问题

- **401**　本人先核对原条目的地址、占位符是否已替换、前缀和空格，再去官网核对专用密钥是否过期或撤销。确需更换时本人只更新原项，不重复添加。重新登录网页不会自动更新密钥。
- **403 或目标不可见**　核对账号、`tools:read`、允许工具和权益。先排除目录未读完，不盲目扩大权限。断网或超时等恢复后只重试读取，不轮换密钥。
- **泄露或放弃安装**　若曾发到聊天、公开文件或截图，立即由本人在官网撤销泄露的密钥。放弃时只撤销本次新建且未被其他连接使用的专用密钥，只移除自己新增的服务。卸载技能不会替你撤销密钥。

## 依据与边界

2026-12-29 核对 [WorkBuddy 连接器](https://www.codebuddy.cn/docs/workbuddy/From-Beginner-to-Expert-Guide/Function-Description/Connector)、[MCP 配置范围](https://www.codebuddy.cn/docs/workbuddy/From-Beginner-to-Expert-Guide/Function-Description/MCP-Guide)、[One-Shot 接入说明](https://studio.oneshot.ac.cn/api-docs)和[服务元数据](https://studio.oneshot.ac.cn/.well-known/oauth-protected-resource/mcp)。入口来自 5.9.2 和 5.14.2 实机。示例按该版本可查询的用户级配置结构手工编写，服务名与 timeout 数值沿用观察值。没有确认它们是必填项。5.14.2 的独立本机配置已验证手动保存与只读复用，未观察官网密钥创建现场。
