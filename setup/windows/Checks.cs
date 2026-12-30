using System;
using System.Linq;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Windows.Forms;
namespace OneShot {
internal sealed partial class Assistant {
    bool testConsent;
    int noticeCount;
    bool noticeOK=true;
    void InspectNotice(Form notice,Button ok){
        notice.Opacity=0;
        notice.Shown+=delegate{
            noticeCount++;
            noticeOK &= installed!=null && Store.Load(path)==installed && current==2
                && notice.Owner==this && notice.Controls.OfType<Button>().Count()==1
                && ok.Text=="知道了" && notice.Controls.OfType<Label>().Any(l=>l.Text=="请重启 WorkBuddy");
            notice.BeginInvoke(new Action(delegate{ok.PerformClick();notice.Close();}));
        };
    }
    internal static void CheckFlow(string dir,string sample,Action<bool> check){
        string f=Path.Combine(dir,"mcp.json");
        Directory.CreateDirectory(Path.Combine(dir,"app","session"));
        Package.VerifyDir(dir);
        using(var form=new Assistant(new System.Collections.Generic.List<string>{dir})){
            form.Opacity=0;
            form.ShowInTaskbar=false;
            form.Show();
            Func<string,Button> find=label=>form.body.Controls.OfType<Button>().Single(b=>b.Text==label);
            check(form.Text.StartsWith("One Shot MCP's Pass",StringComparison.Ordinal));
            check(KeysUrl=="https://studio.oneshot.ac.cn/settings/api?tab=keys");
            for(int j=0;j<3;j++)using(var view=new Guide(j)){
                view.Opacity=0;view.ShowInTaskbar=false;view.Show(form);
                for(int n=0;n<new[]{6,3,4}[j];n++){
                    view.Navigate(n);view.ToggleZoom();view.ToggleZoom();
                    check(view.Controls.OfType<Label>().Any(l=>l.Text.StartsWith((n+1)+"  /  ")));
                }
                view.Navigate(0);view.Close();
            }
            Action paste=delegate{
                check(form.secret.UseSystemPasswordChar && form.secret.TextLength==0);
                form.secret.Text=sample;
                using(var view=new Guide(form.current)){
                    view.Opacity=0;view.ShowInTaskbar=false;view.Show(form);view.Navigate(2);view.Close();
                }
                check(form.current==1&&form.secret.Text==sample);
                var save=find("保存 One-Shot 连接");
                check(!save.Enabled);
                form.body.Controls.OfType<CheckBox>().Single().Checked=true;
                check(save.Enabled);
                save.PerformClick();
            };
            find("已安装，检查并继续").PerformClick();
            paste();
            check(!File.Exists(f)&&form.secret.TextLength==0);
            check(form.noticeCount==0);
            form.testConsent=true;
            Store.Change(f,null,"{}");
            form.secret.Text=sample;
            bool blocked=false;
            try{find("保存 One-Shot 连接").PerformClick();}catch(Stop){blocked=true;}
            check(blocked&&form.noticeCount==0&&Store.Load(f)=="{}");
            Store.Change(f,"{}",null);
            form.secret.Text="Bearer Bearer "+sample;
            find("保存 One-Shot 连接").PerformClick();
            check(Store.Load(f)==new Plan(null).Compose(sample));
            check(form.noticeCount==1&&form.noticeOK);
            check(find("撤销这次保存").Enabled);
            find("撤销这次保存").PerformClick();
            check(!File.Exists(f));
            string original=new Plan(null).Compose(sample);
            Store.Change(f,null,original);
            find("已安装，检查并继续").PerformClick();
            find("复用原连接，去验证").PerformClick();
            check(form.installed==null&&Store.Load(f)==original);
            find("重新检查").PerformClick();
            find("已安装，检查并继续").PerformClick();
            find("重新填写密钥").PerformClick();
            check(form.noticeCount==1);
            form.secret.Text=sample;
            form.body.Controls.OfType<CheckBox>().Single().Checked=true;
            find("确认更新密钥").PerformClick();
            check(form.noticeCount==1&&form.installed==null&&Store.Load(f)==original);
            find("重新检查").PerformClick();
            find("已安装，检查并继续").PerformClick();
            find("重新填写密钥").PerformClick();
            form.secret.Text=sample+"z";
            form.body.Controls.OfType<CheckBox>().Single().Checked=true;
            find("确认更新密钥").PerformClick();
            check(Store.Load(f)==new Plan(original).Compose(sample+"z"));
            find("撤销这次保存").PerformClick();
            check(Store.Load(f)==original);
            check(form.noticeCount==2&&form.noticeOK);
            form.Close();
        }
    }
}
internal static class Checks {
    static int count;
    static void Assert(bool x){if(!x)throw new Exception("check failed");count++;}
    static void Reject(Action a){try{a();}catch(Stop){count++;return;}throw new Exception("expected refusal");}
    [STAThread] public static int Main(){
        string temp=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string root=Path.Combine(temp,"OneShot 验证 "+Guid.NewGuid().ToString("N"));
        try{
            string dir=Path.Combine(root,".workbuddy");
            Directory.CreateDirectory(dir);
            string path=Path.Combine(dir,"mcp.json");
            string sample="mock-"+Guid.NewGuid().ToString("N");
            string v=new Plan(null).Compose(sample);
            var p=new Plan(v);
            Assert(p.Exists&&p.Ready&&p.Other==0);
            Assert(p.Compose(sample)==v);
            Assert(new Plan("{}").Compose(sample)==v);
            Assert(new Plan("   ").Compose(sample)==v);
            Assert(Plan.Clean(" Bearer Bearer "+sample+" ")==sample);
            Assert(Plan.Clean("bearer "+sample)==sample);
            foreach(var s in new[]{"", "Bearer ", "REPLACE_ME","<YOUR_ONESHOT_API_KEY>","一二三四五六七八","bad\nkey value","bad\"value",sample+"\\q"})
                Reject(delegate{Plan.Clean(s);});
            string other="{\"mcpServers\":{\"untouched\":{\"args\":[-1.5e2,true,null,\"quoted\\\"x\"], \"disabled\":true}},\"counter\":123456789012345678901}";
            string both=new Plan(other).Compose(sample);
            Assert(both.StartsWith(other.Substring(0,other.IndexOf("},\"counter\"")),StringComparison.Ordinal));
            Assert(both.EndsWith("\"counter\":123456789012345678901}",StringComparison.Ordinal));
            Assert(new Plan(both).Other==1);
            string alias=v.Replace(Plan.Name,"another");
            Assert(new Plan(alias).Compose(sample)==alias);
            string bad=v.Replace("Bearer ","");
            Assert(!new Plan(bad).Ready&&new Plan(bad).Compose(sample)==v);
            Assert(new Plan(v.Replace("Bearer ","Bearer Bearer ")).Compose(sample)==v);
            Assert(new Plan("\uFEFF"+v).Compose(sample)=="\uFEFF"+v);
            string frag="\"shadow\":{\"url\":\""+Plan.Endpoint+"\"},";
            foreach(string s in new[]{"[]","{","{\"a\":1}","{\"mcpServers\":null}","{\"mcpServers\":{},\"mcp\\u0053ervers\":{}}",
                v.Replace(Plan.Endpoint,"https://example.invalid/mcp"),v.Replace("\""+Plan.Name+"\"",frag+"\""+Plan.Name+"\""),
                v.Replace("\"type\"","\"command\":\"noop\",\"type\""),v.Replace("\"type\"","\"oauth\":{},\"type\""),
                v.Replace("streamable-http","sse"),v.Replace(sample,"$"+"{sample}"),v.Replace("60000","60000,")})
                Reject(delegate{new Plan(s);});
            var disabled=new Plan(v.Replace("\"timeout\"", "\"disabled\":true,\"timeout\""));
            Assert(disabled.Disabled);Reject(delegate{disabled.Compose(sample);});
            Store.Change(path,null,v);Assert(Store.Load(path)==v);
            Reject(delegate{Store.Change(path,null,v);});
            Store.Change(path,v,null);Assert(!File.Exists(path));
            File.WriteAllText(path,other,new UTF8Encoding(false));
            Store.Change(path,other,both);Assert(Store.Load(path)==both);
            Reject(delegate{Store.Change(path,other,v);});
            Store.Change(path,both,other);Assert(Store.Load(path)==other);
            Assert(Directory.GetFiles(dir).Length==1);
            Reject(delegate{Store.Change(Path.Combine(root,"mcp.json"),null,v);});
            Assert(!Package.Installed(dir));
            Directory.CreateDirectory(Path.Combine(dir,"skills"));
            using(var bundle=new ZipArchive(new MemoryStream(Package.Bytes()),ZipArchiveMode.Read))
                bundle.ExtractToDirectory(Path.Combine(dir,"skills"));
            Assert(Package.Installed(dir));
            Store.Change(path,other,null);
            Assistant.CheckFlow(dir,sample,Assert);
            File.AppendAllText(Path.Combine(dir,"skills","oneshot","SKILL.md"),"changed");
            Assert(!Package.Installed(dir));
            Console.WriteLine("PASS offline assertions "+count);
            return 0;
        }catch{Console.WriteLine("FAIL after assertion "+count);return 1;}
        finally{if(Directory.Exists(root)&&Path.GetDirectoryName(root).TrimEnd('\\')==temp.TrimEnd('\\')
                 &&Path.GetFileName(root).StartsWith("OneShot 验证 ",StringComparison.Ordinal))
                 Directory.Delete(root,true);}
    }
}
}
