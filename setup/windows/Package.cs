using System;
using System.IO;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Management;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Diagnostics;

namespace OneShot {
internal static class Package {
    internal const string Bundle="oneshot-skill.zip";
    internal static byte[] Bytes(){
        using(var f=Assembly.GetExecutingAssembly().GetManifestResourceStream(Bundle))
        using(var b=new MemoryStream()){f.CopyTo(b);return b.ToArray();}
    }
    internal static string Export(){
        var dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "OneShot-Setup","0.2.5",Guid.NewGuid().ToString("N"));
        Store.NoLinks(dir);
        Directory.CreateDirectory(dir);
        var path=Path.Combine(dir,Bundle);
        using(var f=File.Open(path,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
            var data=Bytes();f.Write(data,0,data.Length);
        }
        return path;
    }
    // The original v0.2.1–v0.2.3 bundle differs only in these two documents.
    // Accept either complete set, never a mix of releases.
    static string PreviousDigest(string entry){
        if(entry=="oneshot/SKILL.md")return "9B9B4A51A1CED0BB46FDE1277BF8958DFDD6B548620276CD38A5ADE635A97F03";
        if(entry=="oneshot/references/workbuddy.md")return "75158200F4A964880C457BCECA33124657BC3AACA32D6C02C1EF0EE874EA817D";
        return null;
    }
    internal static bool Installed(string cfg){
        var root=Path.Combine(cfg,"skills","oneshot");
        Store.NoLinks(root);
        if(!Directory.Exists(root))return false;
        using(var z=new ZipArchive(new MemoryStream(Bytes()),ZipArchiveMode.Read)){
            int previous=0;bool v024=false;
            foreach(var e in z.Entries){
                if(!Regex.IsMatch(e.FullName,@"\Aoneshot/(SKILL\.md|references/[a-z0-9.-]+\.(md|json))\z"))
                    throw new Stop("内置包目录异常，请重新从发布者获取。");
                var p=Path.Combine(cfg,"skills",e.FullName);
                Store.NoLinks(p);
                var expected=PreviousDigest(e.FullName);
                if(!File.Exists(p))return false;
                long length=new FileInfo(p).Length;
                if(length!=e.Length&&(expected==null||length>65536))return false;
                var actual=File.ReadAllBytes(p);
                using(var input=e.Open())using(var mem=new MemoryStream()){
                    input.CopyTo(mem);
                    if(mem.ToArray().SequenceEqual(actual))continue;
                }
                if(expected==null)return false;
                using(var hash=System.Security.Cryptography.SHA256.Create()){
                    var digest=BitConverter.ToString(hash.ComputeHash(actual)).Replace("-","");
                    if(e.FullName=="oneshot/references/workbuddy.md"&&
                       digest=="341004462FAC58A0EF930CE2C142730D7F875FC90E5734A7DFB706D52089E4E6"){
                        v024=true;continue;
                    }
                    if(digest!=expected)return false;
                }
                previous++;
            }
            return z.Entries.Count==59&&(previous==0||(!v024&&previous==2));
        }
    }
    internal static string DefaultDir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),".workbuddy");
    internal static void VerifyDir(string dir){
        var local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if(!Path.IsPathRooted(dir)||dir.StartsWith(@"\\")||Path.GetFullPath(dir)!=dir||
          Path.GetFileName(dir)!=".workbuddy"||(!(dir.Equals(DefaultDir,StringComparison.OrdinalIgnoreCase))&&
          !dir.StartsWith(local+@"\",StringComparison.OrdinalIgnoreCase))||
          !Directory.Exists(Path.Combine(dir,"app","session")))
            throw new Stop("未识别到个人目录。先启动 WorkBuddy，确认账号与配置位置。项目目录和共享盘不能使用。");
        Store.NoLinks(dir);
        Store.NoLinks(Path.Combine(dir,"app","session"));
        // Marketplace installs may have no local ZIP directory. Never use it to select an MCP path.
        Store.NoLinks(Path.Combine(dir,"skills"));
    }
    internal static List<string> Profiles(){
        var dirs=new List<string>();
        Action<string> add=delegate(string p){
            try{VerifyDir(p);if(!dirs.Contains(p,StringComparer.OrdinalIgnoreCase))dirs.Add(p);}catch{}
        };
        add(DefaultDir);
        try{
            using(var search=new ManagementObjectSearcher(
                "SELECT CommandLine FROM Win32_Process WHERE Name='WorkBuddy-app.exe' OR Name='WorkBuddy.exe'"))
            using(var list=search.Get()){
                foreach(ManagementObject obj in list){
                    using(obj){
                        var m=Regex.Match(Convert.ToString(obj["CommandLine"]),
                            @"--user-data-dir=(?:""([^""]+)""|(\S+))",RegexOptions.IgnoreCase);
                        if(!m.Success)continue;
                        var p=m.Groups[1].Value+m.Groups[2].Value;
                        if(!Regex.IsMatch(p,@"^[A-Za-z]:\\")||Path.GetFileName(p)!="app")continue;
                        add(Path.GetDirectoryName(p));
                    }
                }
            }
        }catch{}
        return dirs;
    }
}
}
