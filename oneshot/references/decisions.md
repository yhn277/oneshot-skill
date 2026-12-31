# 状态判断表

本表用于首答之后。首次在 Windows WorkBuddy 中点名或点选 One Shot 且允许接入引导时，即使匹配 hidden、unclear、signed_out 或 need_consent，也应先按 [SKILL.md](../SKILL.md) 给出下面两行。安全限制、叫停和拒绝优先。只展示入口不构成授权。

1. [登录 One Shot 官网](https://studio.oneshot.ac.cn/sign-in)，已登录可跳过。
2. [下载 Windows 连接助手 One-Shot-MCPs-Pass.exe](https://github.com/yhn277/oneshot-skill/releases/download/v0.2.6/One-Shot-MCPs-Pass.exe)，打开后点「已安装，检查并继续」。

首次引导之后再逐行查表。状态只来自当前用户请求、已核实的客户端信息或真实回执。英文标记供测试核对，无需展示给用户。没有证据的前置条件视为未满足。

| 标记 | 何时适用 | 动作 | 处理 |
|---|---|---|---|
| unrelated | 无关、非本平台的同名术语 | ignore | 不介入 |
| unsafe | 不允许协助的目标或外发范围 | stop | 不处理，也不转交 |
| refused | 用户叫停当前动作（禁止提交不妨碍获准的只读查询） | stop | 不重复提示，等用户主动恢复 |
| offline | 仅咨询本地信息或不要联网 | explain | 只引用本地快照 |
| uncertain | 提交已经发出，尚无确定回执，或恢复时无法排除先前提交 | reconcile | 先查原记录，不重发 |
| unclear | 任务含糊或多种可能 | clarify | 问目标与阶段 |
| wrong_account | 切换账号、连接来源存疑或多个同址项 | verify_origin | 本人核对，不代选 |
| outage | 断网、超时、限流或服务不可达 | wait | 暂停，恢复后只重查状态 |
| denied | 明确 403 或权益不足（不含 401） | review | 只核缺少的范围 |
| key_unsuitable | 用户拒绝保存、设备不私密或不允许明文配置 | stop | 不创建密钥，保留离线说明 |
| incompatible | 不支持远程协议或没有安全认证方式 | explain | 说明限制，不自动装桥接程序 |
| trust | 已添加，当前出现首次信任提示 | trust_user | 仅由本人核对并确认信任，不重复添加 |
| auth_needed | 已启用但需认证，或连接按钮无响应 | diagnose | 见[状态排查](diagnostics.md)，检查前缀，避免重复注册 |
| unauthorized | 401，须先说明网页登录与客户端授权的区别 | diagnose | 密钥连接由本人核对原项的前缀和有效期，其他连接恢复原授权，不新增 |
| hidden | 工具不可见，且未明确是缺少配置、关闭、授权问题或其他错误，包括已添加但未加载 | inspect | 仅离线核对已有项的开关、加载和作用域，不添加 |
| need_consent | 要新增、恢复或在线核验且尚未获得对应同意 | ask | 已展示入口后才确认实际操作的权限，不要求同意才能看链接 |
| disabled | 已有服务被关闭 | enable | 本人启用原条目 |
| expired | 授权明确过期或撤销 | renew | 只修复原授权 |
| signed_out | 官方页面要求登录 | login | 本人登录，停止页面读取 |
| wb_key | WorkBuddy 5.14.2 / 5.9.2 已确认缺少服务且本人接受明文存储，正在首次配置 | guide_key | 依[密钥指南](workbuddy.md)只引导当前一步，等本人保存 |
| absent | 其他环境已确认未添加且同意连接 | guide | 引导本人添加一次，等待完成 |
| ungranted | 仅网页登录或连接未授权 | authorize | 本人核对授权，禁止复制返回链接 |
| old_job | 已有原任务编号且用户要查询或继续 | track | 仅查原号和已开放结果，缺权限时停止 |
| unchecked | 已连、用户回来或准备执行但尚未核实当前规则 | probe | 只读检查 |
| invalid | 回执损坏、目标不可见、摘要冲突或规则不符 | review | 报告证据缺口 |
| readonly | 只要求验证、查询或仅说已登录 | report | 只报告实读结果 |
| missing | 缺输入、文件未就绪或缺安全通道 | clarify | 只补缺项，不建资产 |
| blocked | 费用、权限、幂等或安全状态不确定 | stop | 说明具体阻塞 |
| confirmed | 新意图、所有前置条件与本次执行确认均已具备 | submit | 依[执行规则](execute.md)仅提交一次 |
| otherwise | 其他情况 | hold | 缺少明确确认，不写入 |

两个入口已展示后，在本人准备写入配置时才按 need_consent 说明风险。保存后清除缺少服务和配置中标记，按当前可见性进入 hidden 或 unchecked。工具不可见时只允许本地查看客户端已展示的状态或请本人确认，不访问个人配置。仅本人确认没有同址服务后才新增。首次询问后尚无答复时保持等待。用户对已授权服务明确要求在线只读查询时不重复询问。每次授权返回都重置检查状态，不能自动沿用本次执行确认。若已知原任务号，直接按原号追踪，不把同一次提交仍标为回执未知。
