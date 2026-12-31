[← 返回项目首页](../README.md)

# 用 One Shot MCP's Pass 在 WorkBuddy 中安装 One Shot

**Windows 图文教程 · v0.2.5**　跟着下面三步操作。连接助手内也有「仍然不懂？查看图示」，可放大翻页。示例使用 Windows 11 x64、.NET Framework 4.8 和 WorkBuddy 5.14.2。

**One Shot MCP's Pass** 是 Windows 连接助手。首次使用准备好 `One-Shot-MCPs-Pass.exe` 即可。它包含技能包，无需额外安装 Python，也不需要管理员权限。程序尚未签名，请先核对来源和校验值。若系统拦截，改用[手动方式](../oneshot/references/workbuddy.md)，不要关闭安全防护。

## 1　选择安装方式

**已从 WorkBuddy 市场安装 One Shot**　先确认已有连接能否使用。已有连接可直接去第 3 步。缺少连接的 Windows 用户可自行下载 [One Shot MCP's Pass](https://github.com/yhn277/oneshot-skill/releases/download/v0.2.5/One-Shot-MCPs-Pass.exe)，核对[校验值](https://github.com/yhn277/oneshot-skill/releases/download/v0.2.5/SHA256SUMS.txt)。启动后核对所选位置，点 **「市场已安装，只配连接」**，直接去第 2 步。无需卸载、导入 ZIP 或手改 JSON。这一入口不验证市场技能来源和安装状态，请本人先确认已安装并启用目标技能。助手只对选中的 WorkBuddy 个人连接配置进行检查和经你确认的更改。

**从 GitHub 导入技能**　下面的安装步骤及截图适用于 ZIP 版。

打开并登录 WorkBuddy，再双击助手。**只用一套 WorkBuddy** 时，核对助手选中的「日常使用」位置。已安装 One Shot（标识为 `oneshot`，含 v0.2.1 至 v0.2.4 原版）的用户可直接点「已安装，检查并继续」。

<details>
<summary><strong>同时使用多个 WorkBuddy？展开核对要设置的窗口</strong></summary>

在要使用的窗口打开「专家·技能·连接器 → 连接器 → 自定义连接器」。

![WorkBuddy 顶部的连接器标签和右上角自定义连接器按钮](guide/step1.png)

点「添加 MCP」，只看顶部的文件路径，随后点「取消」。在助手选中相同目录。不要分享配置内容或截图。若不确定哪个目录对应当前窗口，请停下核对。

![MCP 服务管理里的添加 MCP 和取消按钮](guide/step2.png)

</details>

**① 找到技能入口。** 在 WorkBuddy 左侧点「专家·技能·连接器」，选择上方「技能」，再点右上角「添加技能」。

![技能标签和添加技能按钮](guide/step3.png)

**② 点击「上传技能」。** 这是 WorkBuddy 的[本地技能导入入口](https://www.codebuddy.cn/docs/workbuddy/From-Beginner-to-Expert-Guide/Function-Description/Skills-Market)。

![添加技能菜单中的上传技能选项](guide/step4.png)

**③ 回到连接助手。** 推荐点中间的「复制技能包路径」。此操作会替换剪贴板内容，请在获取密钥之前完成。也可点左侧「显示技能包」，找到文件后手动选择。

![助手中的显示技能包、复制技能包路径和检查按钮](guide/step5.png)

**④ 选择安装包。** 在 WorkBuddy 点弹窗左下角「选择 ZIP 文件」，在「文件名」框按 Ctrl+V，再点「打开」。核对选中的是本次的 `oneshot-skill.zip`，等待安全检测通过后确认安装。

![导入技能弹窗左下角的选择 ZIP 文件入口](guide/step6.png)

**⑤ 回助手点「已安装，检查并继续」。** 助手会核对 59 个随包文件，并在本机检查选中的[个人连接配置](https://www.codebuddy.cn/docs/workbuddy/From-Beginner-to-Expert-Guide/Function-Description/MCP-Guide)。若找不到目录，完成安装后重新打开助手。遇到同名技能时，先保留旧包，再按[更新与回退说明](../docs/recovery.md)处理。

## 2　连接 One-Shot 账号

**已找到 One-Shot？** 点「复用原连接，去验证」，直接看第 3 步。无需重新创建密钥。第一次添加前也请确认当前项目中没有相同连接。

> **请先确认存储方式。** 密钥将明文保存在本机 WorkBuddy 个人配置中。能读取配置或备份的人和程序也可能使用它。共用电脑或单位不允许这样保存时，请停止操作。请勿向聊天发送密钥或填好的配置。

**① 打开官网。** 点「去官网获取密钥」，由本人在浏览器登录。若没有自动跳转，再次点击按钮或打开[官方密钥页面](https://studio.oneshot.ac.cn/settings/api?tab=keys)。

![助手里的去官网获取密钥按钮](guide/step7.png)

**② 为查询创建专用密钥。** 取一个好认的名称，选择满足测试需要的较短有效期。只勾选「查看工具与参数」即 `tools:read`。取消上传、计算、读取结果和查询余额等其他权限。若可限定工具，本示例只需要 `free-protein-properties`。

![创建密钥页面的名称、有效期和查看工具与参数选项](guide/step8.png)

**③ 私下粘贴到本机助手。** 关闭屏幕共享，复制官网给出的原始密钥，粘贴到下图的输入框。助手自动补齐前缀和空格。核对位置，关闭其他配置编辑器，接受明文保存后再勾选同意并确认保存。

![助手的空白 API Key 输入框和本机保存确认框](guide/step9.png)

助手只在本机检查格式，不会自行联网验证密钥。WorkBuddy 可能在保存后立即连接官方服务 `https://studio.oneshot.ac.cn/mcp`。助手不会自动清除剪贴板历史，请注意设备的同步和备份设置。

**④ 看到「请重启 WorkBuddy」后，点「知道了」。** 保存手头工作，等任务结束后，完全退出并重新打开刚才配置的 WorkBuddy。助手只提醒一次，不会自动重启。已有连接直接复用时跳过这一步。

只关窗口可能仍在后台。可在 Windows 任务栏右下角点「∧」，右键点 WorkBuddy 图标，选择退出，再按平时的方式打开。若有多个相同图标且分不清，先不要退出。无需再次填写密钥。

## 3　检查是否连接成功

**① 打开服务列表。** 回到同一 WorkBuddy 窗口，在「专家·技能·连接器」中点「连接器」，再点右上角「自定义连接器」。

![连接器页面右上角的自定义连接器入口](guide/step10.png)

> **仍显示「暂无 MCP 服务器」？** 先确认已重启刚才配置的 WorkBuddy，再重开管理面板。请勿重复添加服务。

**② 本人确认信任。** 确认是自己刚添加的 One-Shot 官方服务，再点蓝色「信任」。已经信任时可跳过。若出现「闲置能力管理」，不要一键关闭刚添加的服务。

![oneshot-studio 首次连接时的蓝色信任按钮](guide/step11.png)

**③ 查看开关和工具数量。** 下面的 4/4 来自一次只读测试。数量随账号和权限变化，看到其他数字时请按实际可用工具判断。

![已启用的 One-Shot 服务，显示绿色开关和本次测试的 4 个工具](guide/step12.png)

**④ 回原对话，发送下面这句话。** 若原对话仍找不到工具，新建任务重试一次。

```text
请用 One-Shot 只查 Protein Properties 的输入要求，告诉我必填文件字段和大小上限。只查实时工具目录和输入规则，不上传、不提交计算、不支付。
```

当回复引用当前服务返回的输入规则，并给出必填文件字段与大小上限时，说明只读查询已连通。客户端对话可能消耗积分。[查看示例核验方法](../examples/public-demo.md)

## 检测、恢复与清理

- 显示「需要认证」时先检查原项，避免反复点「连接」。助手只判断本机格式。格式无误仍不通时看[认证排查](../oneshot/references/diagnostics.md)。
- 助手只接受标准 UTF-8 JSON、支持的单一官方连接格式。其他地址同名、多个同址、动态凭据、链接目录、异常格式和并发改动要先由本人确认。程序按原文位置合并，保存前重读并在同目录替换。无法保证与其他程序同时编辑安全，请关闭其他编辑器。
- 关闭助手前，可点「撤销这次保存」。仅当文件仍与刚才保存的内容一致时，恢复本次保存前的内容。若是新建文件且无人改动，则仅删除该文件。原文和新内容只在本次程序内存中用于撤销，不保留额外明文备份。异常退出后无法使用此按钮。写入过程中若系统崩溃，目录可能留下仅本人可读的临时文件，切勿分享。
- 关闭后请通过 WorkBuddy 停用或移除本人新增的服务。更换密钥要在官网撤销不再使用的旧密钥。删除助手不会取消服务。导出包在本机 LocalAppData 的 OneShot-Setup 文件夹内，不含个人数据，可独立清理。更多见[卸载指南](../docs/recovery.md)。
- 若系统拦截程序或目录不支持，请改用[官方手动入口](../oneshot/references/workbuddy.md)，不要关闭安全软件。

## 从源码构建

本目录含 Windows 助手源码。发布者在 Windows 的 PowerShell 中先检查 `windows/Build.ps1`，从项目根运行 `.\setup\windows\Build.ps1`。需 Python 3.10+ 和 .NET Framework 4.8 x64 编译器。先构建并检查技能 ZIP，再运行无真实凭据的临时目录测试，最后把 ZIP 嵌入独立 EXE。默认输出到项目上一级，不覆盖已有 EXE。重新编译可能有不同的二进制摘要。测试报告和发布校验值应单独提供。
