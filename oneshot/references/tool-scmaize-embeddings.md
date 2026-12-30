# OneShot · scMaize · Cell Embeddings

[OneShot 工具页](https://studio.oneshot.ac.cn/apps/vip/scmaize-embeddings) · `vip-scmaize-embeddings` · 会员工具，登录状态与会员资格分别核对。

## 辨认任务

区分标准和双流表示。核对细胞行数、实际输出维数和顺序，不能用界面请求维数代替矩阵形状。

每项第二行按文件角色、参数字段排列。字段仅供核对，当前限制以账号返回的 Schema 和服务端校验为准。

- `standard`　标准表示
  - `scmaizeQuery`（h5ad） ｜ `model`、`device`、`dim`、`seed`
- `dualStream`　双流表示
  - `scmaizeQuery`（h5ad） ｜ `model`、`device`、`dim`、`pcaDim`、`seed`

## 在线核对

核对账号权限时按本页工具 ID 查目录。接入先看[连接指南](connection.md)。仅在符合条件时按[执行与跟踪](execute.md)处理，文件见[输入检查](upload.md)。仅咨询不创建文件或任务。旧任务优先按原编号查询。
