# OneShot · NetSolP

[OneShot 工具页](https://studio.oneshot.ac.cn/apps/free/netsolp) · `free-netsolp` · 开源工具，登录和调用权限另核。

## 辨认任务

“溶解度”需区分可溶性预测和实测浓度。“可用性”是另一输出。多条记录也可出现在联合模式，不能单凭 FASTA 行数判为自定义批量。以 predictions.csv 实有列为准，分数不能当作实验浓度。

每项第二行按文件角色、参数字段排列。字段仅供核对，当前限制以账号返回的 Schema 和服务端校验为准。

- `14-netsolp-solubility-usability`　可溶性和可用性联合预测
  - `fastaFile`（fasta/fa/faa） ｜ 无参数字段
- `14-netsolp-solubility`　可溶性预测
  - `fastaFile`（fasta/fa/faa） ｜ 无参数字段
- `14-netsolp-usability`　可用性预测
  - `fastaFile`（fasta/fa/faa） ｜ 无参数字段
- `14-netsolp-user-batch`　自定义多行FASTA批量双目标预测
  - `fastaFile`（fasta/fa/faa） ｜ 无参数字段

## 在线核对

核对账号权限时按本页工具 ID 查目录。接入先看[连接指南](connection.md)。仅在符合条件时按[执行与跟踪](execute.md)处理，文件见[输入检查](upload.md)。仅咨询不创建文件或任务。旧任务优先按原编号查询。
