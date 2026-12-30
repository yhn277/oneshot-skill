using System;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;

namespace OneShot {
internal sealed class Guide:Form {
    sealed class Step {
        internal string Title,Detail;
        internal int Id;
        internal Step(int id,string title,string detail){Id=id;Title=title;Detail=detail;}
    }
    static readonly Step[][] Chapters={
        new[]{
            new Step(1,"确认使用哪个窗口","只有一个 WorkBuddy 且位置正确，可跳到第 3 张。多个窗口时，在目标窗口点「专家·技能·连接器 → 连接器 → 自定义连接器」。"),
            new Step(2,"只核对位置，不手填设置","点「添加 MCP」，只看顶部文件位置，点「取消」。在助手选同一位置。不要分享配置内容，找不到相同位置就先停止。"),
            new Step(3,"找到「添加技能」","在 WorkBuddy 左侧选择「专家·技能·连接器」，点上方「技能」，再点右上方「添加技能」。已装本版可直接回助手检查。"),
            new Step(4,"选择「上传技能」","点击「上传技能」。这是 WorkBuddy 导入本地技能的入口。如果已经有同名版本，请先核对归属并保留旧包。"),
            new Step(5,"回助手复制技能包路径","推荐点中间的「复制技能包路径」，它会替换剪贴板内容。也可点左侧「显示技能包」定位文件。请先安装，再获取密钥。"),
            new Step(6,"选择 ZIP，等待检测","点左下角「选择 ZIP 文件」，在文件名框按 Ctrl+V，点「打开」。等待安全检测，通过后确认安装。回助手点「已安装，检查并继续」。")
        },new[]{
            new Step(7,"本人打开官网","有现成连接时先复用，不用再创建密钥。首次连接点「去官网获取密钥」，本人登录。若未跳到密钥页，请再次点击或进入「API 与 MCP 接入 → API 密钥」。"),
            new Step(8,"只勾选「查看工具与参数」","为本次查询取一个好认的名称，选较短有效期。取消上传、提交计算、读取结果和余额等其他权限。确认只读后本人创建，私下复制一次密钥。"),
            new Step(9,"粘贴到本机助手的输入框","核对账号、位置及项目中没有重复连接。密钥将明文保存在个人配置。接受后粘贴原值，勾选同意并确认保存。不要把密钥发到聊天，不要截图。")
        },new[]{
            new Step(10,"打开「自定义连接器」","回到原 WorkBuddy 窗口，点左侧「专家·技能·连接器」，选择上方「连接器」。再点右上角「自定义连接器」。若列表为空，保存工作，完全退出并重开同一实例。"),
            new Step(11,"核对服务后，由本人确认信任","只对你本人刚添加的 One-Shot 官方服务点「信任」。核对地址 https://studio.oneshot.ac.cn/mcp 。不确定时先停下。看到「闲置能力管理」请勿一键关闭。"),
            new Step(12,"检查是否有可用工具","绿色开关表示已启用。图中显示 4/4 个工具，实际数量随权限而变。若显示「需要认证」，先检查原项和密钥是否过期，无需重复添加。"),
            new Step(13,"用公开问题验证","把助手第 3 页的只读示例发到原对话。暂时看不到工具时，重新打开连接器面板，再新建任务试一次。看到当前目录和输入规则才算成功。")
        }
    };
    readonly Color ink=Color.FromArgb(23,47,63),teal=Color.FromArgb(0,107,93);
    readonly Label title=new Label(),detail=new Label(),count=new Label();
    readonly Button prev=new Button(),next=new Button(),zoom=new Button();
    readonly Panel canvas=new Panel();
    readonly PictureBox picture=new PictureBox();
    readonly Step[] pages;
    int index;
    bool large;
    internal Guide(int chapter){
        pages=Chapters[chapter];
        Text="One Shot MCP's Pass  ·  "+new[]{"安装技能","连接 One-Shot 账号","检查是否连接成功"}[chapter]+"  ·  操作图示";
        StartPosition=FormStartPosition.CenterParent;BackColor=Color.White;ForeColor=ink;
        Font=new Font("Microsoft YaHei UI",10.5f);AutoScaleMode=AutoScaleMode.None;
        MinimumSize=new Size(570,460);ClientSize=new Size(824,540);
        title.Font=new Font(Font.FontFamily,15,FontStyle.Bold);
        count.TextAlign=ContentAlignment.MiddleRight;count.ForeColor=teal;
        detail.AutoEllipsis=true;
        canvas.BackColor=Color.FromArgb(241,246,247);canvas.AutoScroll=true;
        picture.SizeMode=PictureBoxSizeMode.Zoom;picture.Cursor=Cursors.Hand;
        canvas.Controls.Add(picture);
        Controls.AddRange(new Control[]{title,count,detail,canvas,prev,next,zoom});
        foreach(var b in new[]{prev,next,zoom}){
            b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;
            b.BackColor=Color.FromArgb(228,242,241);b.ForeColor=teal;
        }
        next.BackColor=teal;next.ForeColor=Color.White;
        prev.Text="上一步";
        prev.Click+=delegate{Navigate(index-1);};
        next.Click+=delegate{if(index==pages.Length-1)Close();else Navigate(index+1);};
        zoom.Click+=delegate{ToggleZoom();};
        picture.Click+=delegate{ToggleZoom();};
        KeyPreview=true;
        KeyDown+=delegate(object sender,KeyEventArgs e){
            if(e.KeyCode==Keys.Escape){if(large)ToggleZoom();else Close();e.Handled=true;}
            else if(e.KeyCode==Keys.Right||e.KeyCode==Keys.Left){
                Navigate(index+(e.KeyCode==Keys.Right?1:-1));e.Handled=true;
            }
        };
        Resize+=delegate{Arrange();};Navigate(0);
    }
    internal static Image Illustration(int id){
        if(id<=12){
            using(var f=Assembly.GetExecutingAssembly().GetManifestResourceStream("step"+id+".png"))
            using(var bitmap=Image.FromStream(f))return new Bitmap(bitmap);
        }
        // Local teaching cards contain no host, account or session data.
        var card=new Bitmap(1080,346);
        using(var g=Graphics.FromImage(card))
        using(var head=new Font("Microsoft YaHei UI",19,FontStyle.Bold))
        using(var body=new Font("Microsoft YaHei UI",16))
        using(var accent=new SolidBrush(Color.FromArgb(0,107,93)))
        using(var inkBrush=new SolidBrush(Color.FromArgb(23,47,63))){
            g.Clear(Color.White);
            g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            var lines=new[]{"只读验证示意","请用 One-Shot 只查 Protein Properties 的输入要求。",
                "只查工具目录和规则，不上传、不提交计算、不支付。","核对回复中的必填字段与大小上限，以当前服务返回为准。"};
            for(int j=0;j<4;j++)g.DrawString(lines[j],j==0?head:body,j==0||j==3?accent:inkBrush,42,36+76*j);
        }
        return card;
    }
    internal void Navigate(int n){
        if(n<0||n>=pages.Length)return;
        index=n;large=false;
        var page=pages[index];title.Text=page.Title;detail.Text=page.Detail;
        count.Text=(index+1)+"  /  "+pages.Length;
        prev.Enabled=index>0;next.Text=index==pages.Length-1?"看懂了，返回":"下一步";
        var old=picture.Image;picture.Image=Illustration(page.Id);
        if(old!=null)old.Dispose();
        picture.AccessibleName=page.Title+"，点击可放大或还原";
        Arrange();
    }
    internal void ToggleZoom(){large=!large;Arrange();}
    void Arrange(){
        int w=ClientSize.Width,h=ClientSize.Height;
        title.SetBounds(24,16,w-140,39);count.SetBounds(w-112,16,88,39);
        detail.SetBounds(26,62,w-52,85);
        canvas.SetBounds(24,148,w-48,h-222);
        prev.SetBounds(w-316,h-56,130,38);next.SetBounds(w-172,h-56,148,38);
        zoom.SetBounds(24,h-56,162,38);zoom.Text=large?"还原图片":"放大图片";
        canvas.AutoScrollPosition=Point.Empty;
        if(picture.Image!=null){
            int cw=canvas.Width-8,ch=canvas.Height-8;
            double fit=Math.Min((double)cw/picture.Image.Width,(double)ch/picture.Image.Height);
            double scale=large?Math.Max(1.0,fit*1.7):fit;
            int x=(int)(picture.Image.Width*scale),y=(int)(picture.Image.Height*scale);
            picture.SetBounds(Math.Max(0,(cw-x)/2),Math.Max(0,(ch-y)/2),x,y);
        }
    }
    protected override void Dispose(bool disposing){
        if(disposing&&picture.Image!=null){picture.Image.Dispose();picture.Image=null;}
        base.Dispose(disposing);
    }
}
}
