# OneShot · USalign

[OneShot 工具页](https://studio.oneshot.ac.cn/apps/free/us-align) · `free-us-align` · 开源工具，登录和调用权限另核。

## 辨认任务

USalign 和 TM-align 都有单体比对。两份文件的移动与参考角色不可互换，保留输出标明的归一化对象。

每项第二行按文件角色、参数字段排列。字段仅供核对，当前限制以账号返回的 Schema 和服务端校验为准。

- `34-usalign-pair`　蛋白单体结构比对
  - `mobilePdb`（pdb/ent）、`referencePdb`（pdb/ent） ｜ 无参数字段
- `34-usalign-complex`　多链复合物结构比对
  - `mobilePdb`（pdb/ent）、`referencePdb`（pdb/ent） ｜ 无参数字段
- `34-usalign-nucleic`　核酸三维结构比对
  - `mobilePdb`（pdb/ent）、`referencePdb`（pdb/ent） ｜ 无参数字段

## 在线核对

核对账号权限时按本页工具 ID 查目录。接入先看[连接指南](connection.md)。仅在符合条件时按[执行与跟踪](execute.md)处理，文件见[输入检查](upload.md)。仅咨询不创建文件或任务。旧任务优先按原编号查询。
