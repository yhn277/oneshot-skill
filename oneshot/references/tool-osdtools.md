# OneShot · OSDtools

[OneShot 工具页](https://studio.oneshot.ac.cn/apps/vip/osdtools) · `vip-sfptools` · 会员工具，登录状态与会员资格分别核对。

## 辨认任务

历史 ID 为 vip-sfptools，网页使用 osdtools。编号重排、模型筛选、通用过滤和整理是不同操作。遇到编号或构象争议，分别核对 MODEL、TER、altLoc 和输入输出统计，不能仅凭成功状态确认语义正确。

### 模式清单

- `pdb2cif`　PDB → mmCIF
- `cif2pdb`　mmCIF → PDB
- `extract_cif`　AF3 输出解包
- `filter`　通用过滤（HETATM / altLoc / 元素）
- `tidy_pdb`　整理 PDB（补元素/清 altLoc）
- `sort_pdb`　排序（按链）
- `renumber`　残基/原子重新编号
- `filter_model`　模型选择 / 拆分（NMR 系综）
- `extract`　通用提取（链 / 残基 / 原子）
- `merge_pdb`　合并多个 PDB
- `pdb_stats`　结构统计
- `validate_pdb`　格式体检
- `fetch_pdb`　下载 PDB
- `pdb2fasta`　结构 → FASTA（每链一条）
- `structure2seq`　结构 → 序列（按肽段）
- `cds_translate`　CDS → 蛋白翻译
- `reverse_complement`　反向互补
- `distance_matrix`　CA 距离矩阵 / 接触图
- `neighbor_search`　邻接搜索（半径内残基对）
- `calc_sasa`　SASA 溶剂可及表面积
- `calc_dssp`　二级结构（DSSP）
- `msa_align`　两两序列比对
- `phylo_tree`　系统发生树（NJ）
- `dockQ`　DockQ（对接质量金标准）
- `pDockQ`　pDockQ（pLDDT 版）
- `pDockQ2`　pDockQ2（pLDDT × PAE）
- `ipae`　ipAE（界面 PAE）
- `ipSAE_min`　ipSAE_min
- `LIS`　LIS（局部相互作用分）
- `af3_make_input`　生成 AF3 输入 JSON
- `sdf2smiles`　SDF → SMILES

## 在线核对

核对账号权限时按本页工具 ID 查目录。接入先看[连接指南](connection.md)。仅在符合条件时按[执行与跟踪](execute.md)处理，文件见[输入检查](upload.md)。仅咨询不创建文件或任务。旧任务优先按原编号查询。
