# 安装、授权和第一次核验

本说明按 2026-12-30 可见的官方资料编写。版本更新后如界面不同，请按当前客户端帮助查找对应入口。仅安装技能时只需安装技能文件，无需安装 Python、Node、额外浏览器插件或本地服务器。

Windows 首选[连接助手](../setup/README.md)，它内含下面的安装包。其他环境只下载技能包。

## 选对下载文件

- **安装包**　在仓库的 Releases → 对应版本 → Assets 选择 `oneshot-skill.zip`。本地预览版使用同名文件。解压后第一层应为 `oneshot/`，其下有 `SKILL.md` 和 `references/`。可用 Windows PowerShell 的 `Get-FileHash .\oneshot-skill.zip -Algorithm SHA256` 在下载目录核对。
- **源码**　GitHub 的 Code → Download ZIP 包含整个项目和外层目录。解压后只复制项目内部的 `oneshot/`。若上传器要求 ZIP，使用预打包附件。不要把源码 ZIP 直接当安装包。
- 从共享仓库安装前核对来源、版本和文件。个人服务配置永远留在自己的客户端。项目中已存在同名目录时先辨认归属，不合并或覆盖其他人的文件。

## 加载技能

| 环境 | 本人操作 | 检查点 |
|---|---|---|
| WorkBuddy | 在「专家·技能·连接器 → 技能 → 添加技能 → 上传技能」导入，确认启用 | 在「已安装」看见 oneshot；关闭后新开对话复核 |
| Codex | 放入项目的 `.agents/skills/` 或本机个人的 `~/.agents/skills/`，只选一处 | 技能根在 `oneshot/`，可在新对话点名 One-Shot |
| Claude Code | 放入项目的 `.claude/skills/` 或个人的 `~/.claude/skills/` | 新会话检查 `/oneshot` 是否可用 |
| VS Code | Copilot 项目用 `.github/skills/`，使用其他代理时按其规则 | 确认当前工作区与所选代理 |
| 其他 | 用支持的技能目录或导入界面；无法加载时改用[独立引导词](../oneshot/references/prompt.md) | 不支持技能的客户端不会仅因下载而自动触发 |

完整的相对路径示例为 `.agents/skills/oneshot/SKILL.md`。不要出现两层 oneshot。客户端能看见技能仍需单独确认 MCP。官方入口见[项目首页](../README.md)。

## 接入服务

使用[当前客户端的步骤](../oneshot/references/clients.md)。先查看是否已配置同址项、是否在本会话启用，再决定是否新增。[服务接入文档](https://studio.oneshot.ac.cn/api-docs)中选择本人客户端。远程服务与授权资源均为 `https://studio.oneshot.ac.cn/mcp`，不要误填工作室首页或 API 根目录。

**Windows WorkBuddy 5.14.2 或 5.9.2**　本人按[密钥接入指南](../oneshot/references/workbuddy.md)检查已有项。无服务且同意本机明文保存后，本人私下生成专用密钥，在连接助手中填写一次，手动方案才在用户级编辑器保存。独立的用户配置可能供多个项目使用。共用电脑、无法确认隐私或单位禁止明文保存时请停下。不要把密钥写入仓库或技能包。保存后本人只对官方服务确认信任。

**其他客户端**　已确认支持 OAuth 时，本人从客户端发起，内置页不可用时跟随系统浏览器授权流程，不向 AI 转发回跳地址。不照搬 WorkBuddy 的 JSON。若考虑密钥，先核对该客户端的安全存储与注入机制。只读演示仅需 tools:read，无法限制权限时停下。

返回原对话使用[只读示例](../examples/public-demo.md)。如果换会话，请只重述公开目标、已完成阶段以及是否曾提交过，不要携带登录信息或原始样本。
