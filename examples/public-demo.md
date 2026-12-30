# 演示：官方示例的长度与分子量

使用[官方教程第一节](https://studio.oneshot.ac.cn/docs/tutorials)的两条公开示例，不用个人样本。工具说明见[Protein Properties](https://studio.oneshot.ac.cn/docs/tools/protein-properties)。

## 先做只读检查

> 请用 One-Shot 检查官方 Protein Properties 示例能否计算每条记录的长度和分子量，告诉我缺什么。只查输入要求，不上传、不提交。

- 没有连接时，应说明目标和最小权限，等本人决定是否连接。Windows WorkBuddy 5.14.2 / 5.9.2 新增前还应说明明文保存的影响，见[本人操作步骤](../oneshot/references/workbuddy.md)。
- 完成授权后若未自动继续，请说“继续刚才的 One-Shot 只读检查，不提交”。
- 已连通时，应从实际目录找到 `free-protein-properties` 的 `properties`，核对当前规则。2026-12-29 公开契约要求 `inputs.fastaFile.assetId`，仅有本地文件名不够。实时变化以官方服务为准。
- 如果只拿到目录和输入要求，应明确说明没有计算。不要用下表替代新结果。

## 可选的实际核对

> 用 One-Shot 核对官方示例，按标识报告长度和分子量。先告诉我输入是否就绪、是否要消耗额度，等我确认后再提交一次。

只有本人确认、费用明确、权限足够、就绪输入与可靠防重条件齐备时才进入执行。若没有可复用资产，可以在[官方工作台](https://studio.oneshot.ac.cn/apps/free/protein-properties)由本人载入示例，检查费用后决定是否自行运行。网页人工执行和 MCP 执行分别记录。

以下为教程静态参照，按相同标识和相同输入对照 `properties.csv`，精度随展示方式而异。

| 标识 | 长度（aa） | 分子量（Da） |
|---|---:|---:|
| example_1 | 21 | 2526.9094 |
| example_2 | 10 | 1082.0767 |

检查原任务编号、完成状态、结果是否开放和实际文件内容。没有文件内容时只报告清单。再次使用时说“只检查 One-Shot 的当前输入要求”，验证是否复用已有连接。
