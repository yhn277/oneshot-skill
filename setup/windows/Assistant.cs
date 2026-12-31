using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Generic;
using System.Reflection;

[assembly: AssemblyTitle("One Shot MCP's Pass")]
[assembly: AssemblyProduct("One Shot MCP's Pass")]
[assembly: AssemblyVersion("0.2.6.0")]
namespace OneShot {
internal sealed partial class Assistant:Form {
    readonly Color ink=Color.FromArgb(23,47,63),accent=Color.FromArgb(0,107,93);
    readonly Panel body=new Panel();
    readonly Font normal=new Font("Microsoft YaHei UI",10.5f);
    readonly Font bold=new Font("Microsoft YaHei UI",11f,FontStyle.Bold);
    readonly Label[] steps=new Label[3];
    readonly List<string> dirs;
    string target,path,zip,previous,installed;
    Plan plan;
    bool connectionOnly;
    TextBox secret;
    int current;
    internal const string KeysUrl="https://studio.oneshot.ac.cn/settings/api?tab=keys";
    void OpenGuide(){
        try{using(var guide=new Guide(current))guide.ShowDialog(this);}
        catch{MessageBox.Show(this,"图示暂时无法打开。请查看随附安装说明，当前输入已保留。");}
    }
    Label status;
    internal Assistant():this(Package.Profiles()){}
    private Assistant(List<string> profiles){
        dirs=profiles;
        Text="One Shot MCP's Pass  ·  WorkBuddy";
        Font=normal; ForeColor=ink; BackColor=Color.White;
        AutoScaleMode=AutoScaleMode.None;
        AutoScroll=true; ClientSize=new Size(690,632);
        FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
        StartPosition=FormStartPosition.CenterScreen;
        var head=new Panel{Bounds=new Rectangle(0,0,690,82),BackColor=ink};
        Controls.Add(head);
        head.Controls.Add(new Label{Text="One Shot MCP's Pass",Font=new Font(normal.FontFamily,17,FontStyle.Bold),
            ForeColor=Color.White,Bounds=new Rectangle(29,22,480,43)});
        head.Controls.Add(new Label{Text="Windows    0.2.6",Font=normal,ForeColor=Color.LightCyan,Bounds=new Rectangle(526,31,155,28)});
        for(int i=0;i<3;i++){
            steps[i]=new Label{Bounds=new Rectangle(30+i*210,99,208,39),Font=bold,
                Text=new[]{"  1   选择安装方式","  2   连接 One-Shot 账号","  3   检查是否连接成功"}[i],TextAlign=ContentAlignment.MiddleLeft};
            Controls.Add(steps[i]);
        }
        body.Bounds=new Rectangle(30,148,630,440);Controls.Add(body);
        var help=new Button{Text="仍然不懂？查看图示",Bounds=new Rectangle(456,587,205,36),
            FlatStyle=FlatStyle.Flat,BackColor=Color.White,ForeColor=accent,
            TextAlign=ContentAlignment.MiddleRight,Padding=new Padding(0,0,4,0),AccessibleName="仍然不懂？查看图示"};
        help.FlatAppearance.BorderSize=0;
        help.Paint+=delegate(object sender,PaintEventArgs e){
            e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using(var pen=new Pen(accent,1.6f))e.Graphics.DrawEllipse(pen,15,7,21,21);
            TextRenderer.DrawText(e.Graphics,"?",bold,new Rectangle(14,6,24,23),accent,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
        };
        help.Click+=delegate{OpenGuide();};Controls.Add(help);
        StartPage();
        Shown+=delegate{PerformLayout();};
    }
    void Page(int step){
        current=step;
        if(secret!=null&&!secret.IsDisposed)secret.Clear();
        while(body.Controls.Count>0)body.Controls[0].Dispose();
        status=null;
        for(int i=0;i<3;i++){
            steps[i].BackColor=step==i?accent:Color.FromArgb(238,245,245);
            steps[i].ForeColor=step==i?Color.White:ink;
        }
    }
    Label Note(string text,int y,int h,bool strong=false){
        var l=new Label{Bounds=new Rectangle(0,y,628,h),Text=text,UseMnemonic=false,Font=strong?bold:normal};
        body.Controls.Add(l);return l;
    }
    Button Btn(string text,int x,int y,int w,Action run,bool primary=false){
        var b=new Button{Text=text,Bounds=new Rectangle(x,y,w,39),FlatStyle=FlatStyle.Flat,
            BackColor=primary?accent:Color.FromArgb(234,243,243),ForeColor=primary?Color.White:ink,Font=normal};
        b.FlatAppearance.BorderSize=0;
        b.Click+=delegate{Try(run);};body.Controls.Add(b);return b;
    }
    void Try(Action work){
        try{work();}
        catch(Stop e){Problem(e.Message);}
        catch{Problem("无法完成操作。请关闭配置编辑页，检查目录权限并重新检查。请勿发送个人文件。");}
    }
    void Problem(string text){
#if OFFLINE_TESTS
        throw new Stop(text);
#else
        if(secret!=null&&!secret.IsDisposed)secret.Clear();
        MessageBox.Show(this,text,"One Shot MCP's Pass  ·  需要检查",MessageBoxButtons.OK,MessageBoxIcon.Warning);
#endif
    }
    bool Confirm(string text){
#if OFFLINE_TESTS
        return testConsent;
#else
        return MessageBox.Show(this,text,"请确认",MessageBoxButtons.YesNo,MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2)==DialogResult.Yes;
#endif
    }
    void StartPage(){
        Page(0);plan=null;connectionOnly=false;
        Note("选中你正在使用的 WorkBuddy",7,27,true);
        Note("有多个窗口时，对照「自定义连接器 → 添加 MCP」顶部的文件路径。看完点取消。",39,48);
        var box=new ComboBox{Bounds=new Rectangle(0,84,626,32),DropDownStyle=ComboBoxStyle.DropDownList,
            DropDownWidth=790,IntegralHeight=true};
        body.Controls.Add(box);
        foreach(var d in dirs)box.Items.Add((d==Package.DefaultDir?"日常使用    ":"独立环境    ")+d);
        var selected=Note("",121,51);
        box.SelectedIndexChanged+=delegate{
            if(box.SelectedIndex<0)return;
            target=dirs[box.SelectedIndex];path=Path.Combine(target,"mcp.json");
            selected.Text=path;
        };
        if(dirs.Count==1)box.SelectedIndex=0;
        else if(dirs.Contains(target))box.SelectedIndex=dirs.IndexOf(target);
        else selected.Text=dirs.Count==0?"请先打开并登录 WorkBuddy，再重新打开助手。":"请从上方列表选择。助手不会自动改动任一窗口。";
        Note("已从 WorkBuddy 市场安装 One Shot？",173,28,true).Width=369;
        Note("保留市场版，只设置连接，无需导入 ZIP。",204,40).Width=369;
        Btn("市场已安装，只配连接",374,178,253,delegate{
            if(box.SelectedIndex<0)throw new Stop("请先选中要设置的 WorkBuddy。");
            connectionOnly=true;
            Review();
        },true);
        Note("使用 GitHub 技能包",247,27,true);
        Note("点「复制技能包路径」。在 WorkBuddy 中点「专家·技能·连接器 → 技能 → 添加技能 → 上传技能」，选择 ZIP，粘贴路径并安装。装好后点下方检查按钮。",275,58);
        Btn("显示技能包",0,335,150,ShowPackage);
        Btn("复制技能包路径",160,335,202,delegate{
            if(zip==null||!File.Exists(zip))zip=Package.Export();
            try{Clipboard.SetText(zip);}
            catch{throw new Stop("无法复制路径。请点「显示技能包」定位文件。");}
            status.Text="路径已复制。在「选择 ZIP 文件」中按 Ctrl+V，点「打开」。安装后回到此处。";
        });
        Btn("已安装，检查并继续",383,335,244,delegate{
            connectionOnly=false;
            if(box.SelectedIndex<0)throw new Stop("请先选中要设置的 WorkBuddy。");
            Package.VerifyDir(target);
            if(!Package.Installed(target))
                throw new Stop("未找到完整的 GitHub 版技能。市场用户请直接点「市场已安装，只配连接」，无需卸载。使用 ZIP 的用户请核对目录和安装状态。");
            Review();
        },true);
        status=Note("助手仅在本机检查设置。复制技能包路径会替换剪贴板内容，请先安装，再获取密钥。",383,56);
    }
    void ShowPackage(){
        if(zip==null||!File.Exists(zip))zip=Package.Export();
        Process.Start(new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe"),
            "/select,\""+zip+"\""){UseShellExecute=false});
        status.Text="技能包已定位。也可以点「复制技能包路径」，这会替换剪贴板内容。\r\n"+zip;
    }
    void Review(){
        Package.VerifyDir(target);
        plan=new Plan(Store.Load(path));
        Page(1);
        if(plan.Exists){
            Note("已找到 One-Shot，不会再添加一份",12,40,true);
            Note(path,55,62);
            Note(plan.Disabled?"这个连接被关闭了。请到 WorkBuddy 查看是否需要启用。":
                plan.Ready?"本机密钥格式符合要求。它是否有效，需要回到 WorkBuddy 实际查询。":
                "密钥格式需要检查。可重新粘贴官网密钥，助手将自动添加正确的前缀。",128,70);
            Btn("返回",0,235,100,StartPage);
            if(!plan.Disabled)Btn("重新填写密钥",122,235,180,EnterKey);
            Btn("复用原连接，去验证",399,235,225,Finish,true);
            Note("如果只想使用已有连接，直接去验证。不要为了排查重复创建服务或密钥。",310,72);
        }else EnterKey();
    }
    void EnterKey(){
        Page(1);
        Note(plan.Exists?"只更新已选 One-Shot 的密钥":connectionOnly?"只配置连接，粘贴一次密钥即可":"粘贴一次密钥即可",2,29,true);
        Note(path,34,52);
        Btn("去官网获取密钥",0,92,185,delegate{
            Process.Start(new ProcessStartInfo(KeysUrl){UseShellExecute=true});
        });
        var info=Note("登录后创建专用密钥。只查询时仅选「查看工具与参数」(tools:read)。",99,46);
        info.Left=198;info.Width=429;
        Note("API Key    只粘贴官网给出的值，助手自动补齐前缀",150,26,true);
        secret=new TextBox{Bounds=new Rectangle(0,182,625,34),Font=new Font(normal.FontFamily,13),
            UseSystemPasswordChar=true,MaxLength=8192,ShortcutsEnabled=true,AllowDrop=false};
        body.Controls.Add(secret);
        Note("你的电脑会明文保存密钥。能读取配置或备份的人和程序也能使用它。请勿在共享电脑上使用，不要把密钥发给 AI。调用时仅应发往 "+Plan.Endpoint,229,75);
        var ok=new CheckBox{Text="已核对位置和其他工作区，没有重复连接。我同意在本机明文保存。",Bounds=new Rectangle(0,310,628,43)};
        body.Controls.Add(ok);
        Btn("返回",0,376,98,StartPage);
        var apply=Btn(plan.Exists?"确认更新密钥":"保存 One-Shot 连接",370,376,255,Save,true);
        apply.Enabled=false;
        ok.CheckedChanged+=delegate{apply.Enabled=ok.Checked&&secret.TextLength>0;};
        secret.TextChanged+=delegate{apply.Enabled=ok.Checked&&secret.TextLength>0;};
    }
    void Save(){
        if(secret.TextLength>=secret.MaxLength)throw new Stop("输入太长，请检查后重试。");
        string next=plan.Compose(secret.Text);
        secret.Clear();secret.ClearUndo();
        if(next==plan.Original){Finish();return;}
        if(!Confirm((connectionOnly?"仅配置 One-Shot 官方连接，保留已安装技能。\r\n":"")+(plan.Exists?"更新原有 One-Shot 的密钥":"新增一个 One-Shot 连接")+
            "，保留其他 "+plan.Other+" 个服务。\r\n\r\n"+path+
            "\r\n\r\n请先关闭配置编辑器。保存后 WorkBuddy 可能立即连接官方服务。继续吗？"))return;
        Package.VerifyDir(target);
        if(!connectionOnly&&!Package.Installed(target))throw new Stop("安装状态已变化，请返回重新检查。");
        Store.Change(path,plan.Original,next);
        previous=plan.Original;installed=next;
        Finish();
        ShowSavedNotice();
    }
    void ShowSavedNotice(){
        using(var notice=new Form{
            Text="One Shot MCP's Pass  ·  设置已保存",ShowInTaskbar=false,ShowIcon=false,
            FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,
            StartPosition=FormStartPosition.CenterParent,BackColor=Color.White,ForeColor=ink,
            Font=normal,AutoScaleMode=AutoScaleMode.None,ClientSize=new Size(470,215)}){
            notice.Controls.Add(new Label{Text="请重启 WorkBuddy",Font=bold,ForeColor=accent,
                Bounds=new Rectangle(24,20,422,32)});
            notice.Controls.Add(new Label{Text="请先保存工作，等任务结束后，完全退出并重新打开刚才配置的 WorkBuddy。只关窗口可能仍在后台。\r\n\r\n重新打开后，按提示确认信任。无需再次填写密钥。",
                Bounds=new Rectangle(24,55,422,98)});
            var ok=new Button{Text="知道了",DialogResult=DialogResult.OK,
                FlatStyle=FlatStyle.Flat,BackColor=accent,ForeColor=Color.White,
                Bounds=new Rectangle(318,159,128,38)};
            ok.FlatAppearance.BorderSize=0;
            notice.Controls.Add(ok);notice.AcceptButton=ok;notice.CancelButton=ok;
#if OFFLINE_TESTS
            InspectNotice(notice,ok);
#endif
            notice.ShowDialog(this);
        }
    }
    void Finish(){
        Page(2);plan=null;
        Note(installed==null?"继续使用现有连接":"重启 WorkBuddy 后，检查连接",6,36,true);
        Note("1   去「专家·技能·连接器 → 连接器 → 自定义连接器」。若列表为空，请确认刚才配置的 WorkBuddy 已完全退出并重新打开。请勿重复添加。",49,73);
        Note("2   只信任本人刚添加的 One-Shot 官方服务。确认已启用并显示工具数量后，回原对话发送下面这句。",124,60);
        var ask=new TextBox{ReadOnly=true,Multiline=true,Bounds=new Rectangle(0,192,625,62),BackColor=Color.FromArgb(236,247,244),
            Text="请用 One-Shot 只查 Protein Properties 的输入要求，仅查工具目录和规则，不上传、不提交计算、不支付。"};
        body.Controls.Add(ask);
        Note("3   查到实时目录和输入规则才算成功。若原对话看不到工具，新建任务重试。若需认证，核对密钥有效期和只读权限，不重复添加。",273,70);
        Btn("关闭助手",457,375,168,Close,true);
        if(installed!=null)Btn("撤销这次保存",0,375,179,delegate{
            if(!Confirm("只恢复本次保存前的设置。若文件后来有改动，会停止恢复。继续吗？"))return;
            Package.VerifyDir(target);Store.Change(path,installed,previous);
            previous=null;installed=null;
            StartPage();status.Text="已撤销本次设置。官网密钥仍由你本人管理，技能仍然保留。";
        });
        else Btn("重新检查",0,375,146,StartPage);
    }
    [STAThread] static void Main(){
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        Application.ThreadException+=delegate{MessageBox.Show("请关闭并重新打开助手。不要提供密钥或个人配置。");};
        try{Application.Run(new Assistant());}catch{MessageBox.Show("无法启动，请检查 Windows 运行环境。");}
    }
}
}
