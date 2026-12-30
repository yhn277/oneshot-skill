# OneShot · scMaize · Expression Imputation

[OneShot 工具页](https://studio.oneshot.ac.cn/apps/vip/scmaize-imputation) · `vip-scmaize-imputation` · 会员工具，登录状态与会员资格分别核对。

## 辨认任务

核对输入列数、匹配列数和丢弃列数。估计值只覆盖匹配列，不能说已经补齐全部未测基因。

每项第二行按文件角色、参数字段排列。字段仅供核对，当前限制以账号返回的 Schema 和服务端校验为准。

- `impute`　表达估计
  - `scmaizeQuery`（h5ad） ｜ `model`、`device`、`nNeighbors`、`seed`

## 在线核对

核对账号权限时按本页工具 ID 查目录。接入先看[连接指南](connection.md)。仅在符合条件时按[执行与跟踪](execute.md)处理，文件见[输入检查](upload.md)。仅咨询不创建文件或任务。旧任务优先按原编号查询。
