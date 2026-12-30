# OneShot · FoldMason

[OneShot 工具页](https://studio.oneshot.ac.cn/apps/free/foldmason) · `free-foldmason` · 开源工具，登录和调用权限另核。

## 辨认任务

区分新比对、质量评分、精修与逐列报告。核对 MSA 来源与结构集合对应，逐列分数和整体分数分别引用。

每项第二行按文件角色、参数字段排列。字段仅供核对，当前限制以账号返回的 Schema 和服务端校验为准。

- `36-foldmason-msa`　多结构序列比对
  - `structureZip`（zip） ｜ 无参数字段
- `36-foldmason-msa-quality`　结构多序列比对质量评分
  - `structureZip`（zip）、`msaFile`（fa/fasta/faa） ｜ 无参数字段
- `36-foldmason-refine`　基于结构的多序列比对精修
  - `structureZip`（zip）、`msaFile`（fa/fasta/faa） ｜ `iterations`
- `36-foldmason-report`　结构MSA逐列质量与交互报告
  - `structureZip`（zip）、`msaFile`（fa/fasta/faa） ｜ 无参数字段

## 在线核对

核对账号权限时按本页工具 ID 查目录。接入先看[连接指南](connection.md)。仅在符合条件时按[执行与跟踪](execute.md)处理，文件见[输入检查](upload.md)。仅咨询不创建文件或任务。旧任务优先按原编号查询。
