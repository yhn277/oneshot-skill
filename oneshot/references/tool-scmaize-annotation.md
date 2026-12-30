# OneShot · scMaize · Cell Type Annotation

[OneShot 工具页](https://studio.oneshot.ac.cn/apps/vip/scmaize-annotation) · `vip-scmaize-annotation` · 会员工具，登录状态与会员资格分别核对。

## 辨认任务

区分内置图谱与自定义参考。特征数相同无法证明列身份与顺序一致。置信度表示近邻一致性，结果无细胞 ID 时仅在行序有依据时对应。

每项第二行按文件角色、参数字段排列。字段仅供核对，当前限制以账号返回的 Schema 和服务端校验为准。

- `atlas`　内置玉米参考
  - `scmaizeQuery`（h5ad） ｜ `nNeighbors`、`clsWeight`、`seed`、`tissue`
- `custom`　自定义参考
  - `scmaizeQuery`（h5ad）、`scmaizeReference`（h5ad） ｜ `nNeighbors`、`clsWeight`、`seed`、`tissue`

## 在线核对

核对账号权限时按本页工具 ID 查目录。接入先看[连接指南](connection.md)。仅在符合条件时按[执行与跟踪](execute.md)处理，文件见[输入检查](upload.md)。仅咨询不创建文件或任务。旧任务优先按原编号查询。
