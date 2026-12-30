# OneShot · Protein Properties

[OneShot 工具页](https://studio.oneshot.ac.cn/apps/free/protein-properties) · `free-protein-properties` · 开源工具，登录和调用权限另核。

## 辨认任务

按序列标识核对每行结果及单位，不按文件排序猜测对应关系。理论性质与 NetSolP 的可溶性分数分开表述。

每项第二行按文件角色、参数字段排列。字段仅供核对，当前限制以账号返回的 Schema 和服务端校验为准。

- `properties`　多序列理化性质计算
  - `fastaFile`（fasta/fa/faa） ｜ 无参数字段

[官方教程第一节](https://studio.oneshot.ac.cn/docs/tutorials)的静态示例可按标识核对长度（aa）和分子量（Da）。这说明示例中有此输出，当前任务仍须实际读取结果才能报告数值。

## 在线核对

核对账号权限时按本页工具 ID 查目录。接入先看[连接指南](connection.md)。仅在符合条件时按[执行与跟踪](execute.md)处理，文件见[输入检查](upload.md)。仅咨询不创建文件或任务。旧任务优先按原编号查询。
