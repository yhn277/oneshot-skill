using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Security.Principal;

namespace OneShot {
internal class Stop : Exception { internal Stop(string message):base(message){} }

// Preserve unrelated configuration verbatim. Reject duplicate keys, even when escaped.
internal sealed class Json {
    internal class Item {
        internal int Start, End;
        internal string Text;
        internal Dictionary<string,Item> Fields;
        internal Item Get(string key) {
            Item val;
            return Fields!=null && Fields.TryGetValue(key,out val)?val:null;
        }
        internal string Str(string key) {var v=Get(key);return v==null?null:v.Text;}
    }
    readonly string body;
    int pos;
    internal Json(string s){body=s;}
    static Stop Bad(){return new Stop("无法识别当前设置。请在 WorkBuddy 核对文件格式与重复项，未覆盖。");}
    static readonly Regex Atom=new Regex(@"\G(?:true|false|null|-?(?:0|[1-9][0-9]*)(?:\.[0-9]+)?(?:[eE][-+]?[0-9]+)?)");
    void Skip(){while(pos<body.Length && " \r\n\t".IndexOf(body[pos])>=0)pos++;}
    bool Eat(char c){Skip();if(pos<body.Length&&body[pos]==c){pos++;return true;}return false;}
    string StringValue(){
        if(!Eat('"'))throw Bad();
        var b=new StringBuilder();
        while(pos<body.Length){
            char c=body[pos++];
            if(c=='"')return b.ToString();
            if(c<32)throw Bad();
            if(c=='\\'){
                if(pos>=body.Length)throw Bad();
                c=body[pos++];
                if(c=='u'){
                    if(pos+4>body.Length)throw Bad();
                    int number=0;
                    for(int k=0;k<4;k++){
                        int h="0123456789abcdef".IndexOf(char.ToLowerInvariant(body[pos++]));
                        if(h<0)throw Bad();
                        number=number*16+h;
                    }
                    c=(char)number;
                } else {
                    int i="\"\\/bfnrt".IndexOf(c);
                    if(i<0)throw Bad();
                    c="\"\\/\b\f\n\r\t"[i];
                }
            }
            b.Append(c);
        }
        throw Bad();
    }
    Item Read(int level){
        Skip();if(level>48||pos>=body.Length)throw Bad();
        var r=new Item{Start=pos};
        if(body[pos]=='"')r.Text=StringValue();
        else if(Eat('{')){
            r.Fields=new Dictionary<string,Item>(StringComparer.Ordinal);
            var keys=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if(!Eat('}')){
                do {
                    string key=StringValue();
                    if(!keys.Add(key)||!Eat(':'))throw Bad();
                    r.Fields.Add(key,Read(level+1));
                }while(Eat(','));
                if(!Eat('}'))throw Bad();
            }
        }else if(Eat('[')){
            if(!Eat(']')){
                do{Read(level+1);}while(Eat(','));
                if(!Eat(']'))throw Bad();
            }
        }else{
            Match m=Atom.Match(body,pos);if(!m.Success)throw Bad();
            pos+=m.Length;
        }
        r.End=pos;return r;
    }
    internal Item Root(){var r=Read(0);Skip();if(pos!=body.Length||r.Fields==null)throw Bad();return r;}
}

internal sealed class Plan {
    internal const string Endpoint="https://studio.oneshot.ac.cn/mcp";
    internal const string Name="oneshot-studio";
    internal bool Exists,Ready,Disabled;
    internal int Other;
    internal string Original;
    string source;
    Json.Item servers,auth;
    bool empty;
    static Stop Conflict(){return new Stop("有同名、同址或其他类型的连接。请在 WorkBuddy 核对原项，不重复添加。");}
    internal static string Clean(string raw){
        string k=raw.Trim();
        k=Regex.Replace(k,@"\A(?:Bearer[ \t]+)+","",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
        if(!Regex.IsMatch(k,@"\A[A-Za-z0-9._~+/\-]{8,4096}={0,2}\z") ||
           Regex.IsMatch(k,@"\A(?:YOUR_ONESHOT_API_KEY|REPLACE_ME|YOUR_API_KEY|undefined|Bearer)$",RegexOptions.IgnoreCase))
            throw new Stop("请粘贴官网生成的完整密钥，去掉引号、换行和占位文字。无需手打前缀。");
        return k;
    }
    internal Plan(string original){
        Original=original;
        source=original??"";
        if(source.StartsWith("\uFEFF",StringComparison.Ordinal))source=source.Substring(1);
        if(source.Trim(' ','\r','\n','\t').Length==0)source="{}";
        var root=new Json(source).Root();
        servers=root.Get("mcpServers");
        if(servers==null){
            if(root.Fields.Count!=0)throw Conflict();
            empty=true;servers=root;return;
        }
        if(servers.Fields==null)throw Conflict();
        Other=servers.Fields.Count;
        foreach(var pair in servers.Fields){
            var entry=pair.Value;
            if(entry.Fields==null)throw Conflict();
            string url=entry.Str("url")??"";
            Uri uri;
            bool official=Uri.TryCreate(url,UriKind.Absolute,out uri) &&
                uri.Host.TrimEnd('.').Equals("studio.oneshot.ac.cn",StringComparison.OrdinalIgnoreCase);
            bool named=pair.Key.Trim().Equals(Name,StringComparison.OrdinalIgnoreCase);
            if(!official&&!named)continue;
            if(Exists||url!=Endpoint||entry.Str("type")!="streamable-http")throw Conflict();
            foreach(string k in entry.Fields.Keys)
                if(!Array.Exists(new[]{"url","type","headers","timeout","disabled","enabled","disabledTools","autoApprove"},v=>v==k))
                    throw Conflict();
            Exists=true;Other--;
            var disabled=entry.Get("disabled");var enabled=entry.Get("enabled");
            Disabled=(disabled!=null&&source.Substring(disabled.Start,disabled.End-disabled.Start)!="false")||
                (enabled!=null&&source.Substring(enabled.Start,enabled.End-enabled.Start)!="true");
            var headers=entry.Get("headers");
            if(headers==null||headers.Fields==null||headers.Fields.Count!=1)throw Conflict();
            auth=headers.Get("Authorization");
            if(auth==null||auth.Text==null||auth.Text.Contains("$"+"{")||auth.Text.Contains("{{"))throw Conflict();
            try{Ready=auth.Text=="Bearer "+Clean(auth.Text);}catch(Stop){Ready=false;}
        }
    }
    internal string Compose(string raw){
        if(Disabled)throw new Stop("原连接已停用。请先确认是否需要在 WorkBuddy 中启用原项。");
        string value="\"Bearer "+Clean(raw)+"\"";
        string after;
        if(Exists)after=source.Substring(0,auth.Start)+value+source.Substring(auth.End);
        else {
            string item="\""+Name+"\":{\"type\":\"streamable-http\",\"url\":\""+Endpoint+
                "\",\"headers\":{\"Authorization\":"+value+"},\"timeout\":60000}";
            if(empty)item="\"mcpServers\":{"+item+"}";
            after=source.Insert(servers.End-1,(Other>0?",":"")+"\n    "+item+"\n");
        }
        var check=new Plan(after);
        if(!check.Ready||check.Other!=Other)throw Conflict();
        return Original!=null&&Original.StartsWith("\uFEFF",StringComparison.Ordinal)?"\uFEFF"+after:after;
    }
}

internal static class Store {
    static readonly UTF8Encoding Utf=new UTF8Encoding(false,true);
    internal static void NoLinks(string p){
        for(string name=Path.GetFullPath(p);!String.IsNullOrEmpty(name);name=Path.GetDirectoryName(name)){
            try{if((File.GetAttributes(name)&FileAttributes.ReparsePoint)!=0)
                throw new Stop("这个位置含有文件链接。请改用 WorkBuddy 官方入口。");}
            catch(FileNotFoundException){}catch(DirectoryNotFoundException){}
        }
    }
    static string Read(FileStream s){
        if(s.Length>2097152)throw new Stop("配置超过 2 MiB，未修改。");
        using(var r=new StreamReader(s,Utf,false,4096,true))return r.ReadToEnd();
    }
    internal static string Load(string path){
        NoLinks(path);
        try{using(var s=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read))return Read(s);}
        catch(FileNotFoundException){return null;}
    }
    static Stop Changed(){return new Stop("设置已被其他程序修改。请重新检查，保留最新版本。");}
    internal static void Change(string path,string original,string next){
        if(Path.GetFileName(path)!="mcp.json"||Path.GetFileName(Path.GetDirectoryName(path))!=".workbuddy")
            throw new Stop("目标不是 WorkBuddy 个人配置。");
        NoLinks(path);
        if(Load(path)!=original)throw Changed();
        if(original==next)return;
        if(next!=null&&Utf.GetByteCount(next)>2097152)throw new Stop("合并后超过 2 MiB，未保存。");
        string tmp=Path.Combine(Path.GetDirectoryName(path),".oneshot-"+Guid.NewGuid().ToString("N")+".tmp");
        bool created=false;
        try {
            if(next!=null){
                var acl=new FileSecurity();
                acl.SetAccessRuleProtection(true,false);
                acl.AddAccessRule(new FileSystemAccessRule(WindowsIdentity.GetCurrent().User,
                    FileSystemRights.FullControl,AccessControlType.Allow));
                using(var f=new FileStream(tmp,FileMode.CreateNew,FileSystemRights.Write,FileShare.None,4096,FileOptions.WriteThrough,acl)){
                    created=true;
                    var bytes=Utf.GetBytes(next);
                    try{f.Write(bytes,0,bytes.Length);f.Flush(true);}finally{Array.Clear(bytes,0,bytes.Length);}
                }
            }
            NoLinks(path);
            if(original==null){File.Move(tmp,path);created=false;}
            else using(var s=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read|FileShare.Delete)){
                if(Read(s)!=original)throw Changed();
                if(next==null)File.Delete(path);
                else {File.Replace(tmp,path,null);created=false;}
            }
        }finally{if(created)File.Delete(tmp);}
    }
}
}
