# One Shot

**One Shot** 是一款科研 Skill。在 WorkBuddy 里用一句话查询 [One-Shot Biodesign Studio](https://studio.oneshot.ac.cn/app) 的工具、输入文件格式和大小限制。首次使用 Windows 版 WorkBuddy，下载连接助手 **One Shot MCP's Pass**，按提示安装技能、粘贴一次密钥，无需手写配置。

**v0.2.6 预览版** · Windows 11 x64 · 在 WorkBuddy 中首次使用时，先给出官网登录和连接助手下载两个入口。

| [**⬇ 下载 One Shot MCP's Pass**](https://github.com/yhn277/oneshot-skill/releases/download/v0.2.6/One-Shot-MCPs-Pass.exe) | [**⬇ 仅下载 One Shot Skill**](https://github.com/yhn277/oneshot-skill/releases/download/v0.2.6/oneshot-skill.zip) | [**📖 查看图文安装教程**](setup/README.md) |
| :---: | :---: | :---: |
| **Windows 首次使用推荐** · EXE 内含技能包 | 已有连接或使用其他客户端 · ZIP | 12 张操作截图 · 从安装到第一次查询 |

> Windows 助手已包含 GitHub 技能包。已有可用连接可以直接复用。程序尚未签名，请先核对 [SHA-256 校验值](https://github.com/yhn277/oneshot-skill/releases/download/v0.2.6/SHA256SUMS.txt)。[查看预览版说明](https://github.com/yhn277/oneshot-skill/releases/tag/v0.2.6)

## 在 WorkBuddy 中试用 One Shot

![WorkBuddy 市场版首次回复示例，用户选中 One Shot 科研助手后，收到官网登录和 Windows 连接助手两个链接](docs/workbuddy-first-reply.png)

上图展示的是**市场版**的首次回复。登录后，按你的安装方式选择助手里的按钮。

| 你使用的版本 | 接下来点哪里 |
| --- | --- |
| 已从 WorkBuddy 市场安装 | **市场已安装，只配连接**。保留市场技能，跳过 ZIP 导入。 |
| 已从 GitHub 导入 ZIP | **已安装，检查并继续**。助手会核对已安装的技能文件。 |
| 还没安装技能 | 下载上方 EXE，按下面第 1 步安装。 |

## 第一次使用 WorkBuddy

登录 WorkBuddy，打开 `One-Shot-MCPs-Pass.exe`，核对所选位置。若已有可用连接，直接使用即可。

1. **导入 GitHub 版技能**　已安装的用户可跳到第 2 步。首次安装时点「复制技能包路径」。在 WorkBuddy 依次点「专家·技能·连接器 → 技能 → 添加技能 → 上传技能 → 选择 ZIP 文件」，在文件名框粘贴路径。通过安全检测后确认安装，回助手点「已安装，检查并继续」。
2. **连接账号**　已有连接就选复用。首次接入点「去官网获取密钥」，只查询时仅勾选「查看工具与参数」。本人将密钥粘贴到助手遮罩框，核对后保存。看到重启提示，点「知道了」。保存工作并等任务结束后，完全退出并重新打开刚才配置的 WorkBuddy。
3. **确认信任**　在 WorkBuddy 打开「专家·技能·连接器 → 连接器 → 自定义连接器」。只信任本人刚添加的 One-Shot 官方服务。看到工具数量后，回到原对话发送下面的示例。

**点右上角的 × 后，WorkBuddy 可能仍在后台。** 需要帮助时看[图文教程](setup/README.md)第 2 步。助手不会自动关闭软件。

## 复制这句话，试一次只读查询

```text
请用 One-Shot 只查 Protein Properties 的输入要求，告诉我必填文件字段和大小上限。只查实时工具目录和输入规则，不上传、不提交计算、不支付。
```

v0.2.1 在 WorkBuddy 5.14.2 内置 DeepSeek-V4.1-Flash 的只读实测返回文件字段 `fastaFile`，大小上限 2 MiB。请以当前服务返回的规则为准。原对话若仍看不到工具，可新建任务重试。再次使用时会优先复用已有连接。

**安全提示**　助手尚未签名，请先核对来源和校验值。密钥会明文保存在本机 WorkBuddy 个人配置中，不要贴到聊天里或在共享电脑上使用。若单位不允许运行 EXE，可按[手动接入说明](oneshot/references/workbuddy.md)操作。若不允许明文存储，请停止配置。

## 已有连接或使用其他客户端

One Shot 在客户端中的技能标识为 `oneshot`。仅安装技能时选择 `oneshot-skill.zip`。WorkBuddy 可直接上传该 ZIP。使用其他客户端时，解压后按下表放置整个 `oneshot/` 目录，保留其中的 `references/`。GitHub 的源码压缩包包含额外目录，不能直接当作技能包上传。

| 使用环境 | 项目级安装位置或入口 |
|---|---|
| [WorkBuddy](https://www.codebuddy.cn/docs/workbuddy/From-Beginner-to-Expert-Guide/Function-Description/Skills-Market) | 上传安装包后，在「已安装」中启用 |
| [Codex](https://developers.openai.com/codex/skills/) | `.agents/skills/oneshot/SKILL.md` |
| [Claude Code](https://code.claude.com/docs/en/skills) | `.claude/skills/oneshot/SKILL.md` |
| [VS Code，Copilot 会话](https://code.visualstudio.com/docs/agents/reference/agent-skills-reference) | `.github/skills/oneshot/SKILL.md`，其他代理按其自身路径 |
| 其他支持技能的客户端 | 将整个技能目录放在官方指定位置或通过官方入口导入 |
| 仅支持 MCP 的聊天客户端 | 复制[引导词](oneshot/references/prompt.md)中的文字，每个新对话可能要重贴 |

其他客户端可按[接入指南](oneshot/references/clients.md)配置或复用 One-Shot 服务。客户端须支持对应的连接和授权方式。网页版登录成功后，仍需通过客户端实际查询确认连接。[查看详细安装步骤](docs/install.md)

## 更新与故障排查

v0.2.1 至 v0.2.5 的原版 GitHub 技能仍可使用。要看到新版首轮提示，请更新技能后新建对话。只更新 EXE 不会改动已安装的技能或已有连接。

- **提示同名技能已存在**　WorkBuddy 5.14.2 会拒绝直接覆盖。保留旧包，核对归属后仅卸载本人安装的旧版技能，再导入新版。保留原连接。
- **需要认证或连接失败**　按[状态排查表](oneshot/references/diagnostics.md)检查原有服务和权限。
- **需要撤销、升级或卸载**　查看[助手撤销方法](setup/README.md)及[恢复指南](docs/recovery.md)。

## 数据与费用

只读示例会向 One-Shot 官方服务发送公开工具标识、模式和页码。客户端对话可能消耗积分。若要提交计算，需要另行核对权限、输入和费用。请勿在聊天中粘贴敏感资料。

[公开示例与核验方法](examples/public-demo.md) · [维护者检查和打包](tests/README.md) · [技能入口](oneshot/SKILL.md)

本项目由个人整理用于测试。目录快照日期为 2026-12-16，实际可见性与限制以当前账号和服务规则为准。未指定开源许可证。
