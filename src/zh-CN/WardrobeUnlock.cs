using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
class WardrobeUnlock {
    static readonly byte[] Prefix = Convert.FromBase64String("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");
    static readonly byte[] ArrayTag = Convert.FromBase64String("EgAAAFVubG9ja2VkQ29zbWV0aWNzAA4AAABBcnJheVByb3BlcnR5AAEAAAAMAAAAU3RyUHJvcGVydHkAAAAAAA==");
    static readonly byte[] MapTag = Convert.FromBase64String("FQAAAFVubG9ja2VkQ29zbWV0aWNzTWFwAAwAAABNYXBQcm9wZXJ0eQACAAAADAAAAFN0clByb3BlcnR5AAAAAAANAAAAQnl0ZVByb3BlcnR5AAEAAAAPAAAAZV9Db3NtZXRpY1R5cGUAAQAAACQAAAAvR2FtZS9CUC9FbnVtZXJhdG9ycy9lX0Nvc21ldGljVHlwZQAAAAAA");
    static readonly byte[] End = Convert.FromBase64String("BQAAAE5vbmUAAAAAAA==");
    static readonly string[] CanonicalIds = "skin_default|skin_brown|wave|dance1|handslap|body_normal|hat_hardhat_01|hat_fedora_01|hat_viking_01|hat_sodadrinker_01|hat_unicorn_01|hat_trafficcone_01|hat_cowboy_01|hat_flamingo_01|hat_bunny_01|hat_chef_01|hat_police_01|hat_detective_01|hat_leprechaun_01|hat_sailor_01|hat_flowerpot_01|hat_nurse_01|hat_jester_01|hat_captain_01|hat_dinosaur_01|hat_witch_01|hat_pirate_01|hat_winter_01|hat_safari_01|hat_gladiator_01|hat_crown_01|hat_crown_02|hat_graduation_01|hat_santa_01|hat_umbrella_01|hat_firefighter_01|skin_blonde|skin_albino|skin_redpanda|skin_unicorn|skin_bluepanda|skin_radioactive|skin_pandacoon|skin_inverted|skin_melanistic|skin_tiger|skin_golden|clap|handsup|scheming|sleep1|sleep2|Roll|scratchear|tpose|goodjob|noway|celebrate|yawnstretch|pointforward|body_chunky|body_kit|body_jimothy".Split('|');
    static readonly string[] CanonicalKeys = "skin_default|skin_brown|Wave|dance1|handslap|body_normal|hat_hardhat_01|hat_fedora_01|hat_viking_01|hat_sodadrinker_01|hat_unicorn_01|hat_trafficcone_01|hat_cowboy_01|hat_flamingo_01|hat_bunny_01|hat_chef_01|hat_police_01|hat_detective_01|hat_leprechaun_01|hat_sailor_01|hat_flowerpot_01|hat_nurse_01|hat_jester_01|hat_captain_01|hat_dinosaur_01|hat_witch_01|hat_pirate_01|hat_winter_01|hat_safari_01|hat_gladiator_01|hat_crown_01|hat_crown_02|hat_graduation_01|hat_santa_01|hat_umbrella_01|hat_firefighter_01|skin_blonde|skin_albino|skin_redpanda|skin_unicorn|skin_bluepanda|skin_radioactive|skin_pandacoon|skin_inverted|skin_melanistic|skin_tiger|skin_golden|clap|handsup|scheming|sleep1|sleep2|Roll|scratchear|tpose|goodjob|noway|celebrate|yawnstretch|pointforward|body_chunky|body_kit|body_jimothy".Split('|');
    static readonly int[] CanonicalTypes = "1|1|2|2|2|6|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|0|1|1|1|1|1|1|1|1|1|1|1|2|2|2|2|2|2|2|2|2|2|2|2|2|6|6|6".Split('|').Select(int.Parse).ToArray();
    const string EnumPrefix = "e_CosmeticType::NewEnumerator";
    static readonly StringComparer CI=StringComparer.OrdinalIgnoreCase;
    class Save {
        public List<string> Ids=new List<string>();
        public List<KeyValuePair<string,string>> Map=new List<KeyValuePair<string,string>>();
        public byte[] Tail=End;
    }
    static void Require(bool value,string message) { if (!value) throw new InvalidDataException(message); }
    static bool Match(byte[] b,int pos,byte[] a) {
        return pos>=0 && pos<=b.Length-a.Length && a.SequenceEqual(b.Skip(pos).Take(a.Length));
    }
    static int ReadInt(byte[] b,ref int p) { Require(p>=0 && p<=b.Length-4,"存档数据不完整：整数被截断。"); int v=BitConverter.ToInt32(b,p); p+=4; return v; }
    static string ReadString(byte[] b,ref int p) {
        int n=ReadInt(b,ref p);
        Require(n>0 && n<4096 && p<=b.Length-n && b[p+n-1]==0,"不支持该存档字符串编码。");
        for(int i=p;i<p+n-1;i++) Require(b[i]>=32 && b[i]<127,"发现不兼容的装扮标识。");
        string s=Encoding.ASCII.GetString(b,p,n-1); p+=n; return s;
    }
    static void WriteString(BinaryWriter w,string s) {
        byte[] a=Encoding.ASCII.GetBytes(s); w.Write(a.Length+1); w.Write(a); w.Write((byte)0);
    }
    static string PeekName(byte[] b,int p) { return ReadString(b,ref p); }
    static int BeginPayload(byte[] b,ref int p,byte[] tag) {
        Require(Match(b,p,tag),"存档字段格式不兼容，未修改任何内容。");
        p+=tag.Length; int size=ReadInt(b,ref p); Require(p<b.Length && b[p++]==0 && size>=0 && size<=b.Length-p,"存档字段长度异常。");
        return p+size;
    }
    static Save Parse(byte[] b) {
        Require(b.Length<=16*1024*1024 && Match(b,0,Prefix),"不支持该存档版本或游戏版本。");
        var result=new Save(); int p=Prefix.Length; bool seenA=false,seenM=false;
        while(p<b.Length) {
            string n=PeekName(b,p);
            if(n=="UnlockedCosmetics") {
                Require(!seenA,"发现重复的装扮列表。"); seenA=true;
                int e=BeginPayload(b,ref p,ArrayTag); int count=ReadInt(b,ref p);
                Require(count>=0&&count<=10000,"装扮数量异常。");
                for(int i=0;i<count;i++) result.Ids.Add(ReadString(b,ref p));
                Require(p==e,"装扮列表数据长度不匹配。");
            } else if(n=="UnlockedCosmeticsMap") {
                Require(!seenM,"发现重复的装扮映射表。"); seenM=true;
                int e=BeginPayload(b,ref p,MapTag);
                Require(ReadInt(b,ref p)==0,"不支持包含删除记录的装扮映射表。");
                int count=ReadInt(b,ref p); Require(count>=0&&count<=10000,"装扮映射数量异常。");
                for(int i=0;i<count;i++){
                    string k=ReadString(b,ref p),v=ReadString(b,ref p);
                    Require(Regex.IsMatch(v,@"^e_CosmeticType::NewEnumerator[0-6]$"),"发现未知装扮类型。");
                    result.Map.Add(new KeyValuePair<string,string>(k,v));
                }
                Require(p==e,"装扮映射数据长度不匹配。");
            } else {
                Require(n=="None" || n=="PlacedFurniture","发现未知存档字段，未修改任何内容。");
                result.Tail=b.Skip(p).ToArray();
                Require(result.Tail.Length>=End.Length && Match(result.Tail,result.Tail.Length-End.Length,End),"存档结束标记异常。");
                if(n=="None") Require(result.Tail.SequenceEqual(End),"存档结束标记之后存在异常数据。");
                if(n=="PlacedFurniture") {
                   // Preserve the remaining serialized properties literally; only known cosmetic tags may be replaced.
                   string t=Encoding.ASCII.GetString(result.Tail);
                   Require(!t.Contains("UnlockedCosmetics"),"存档末尾发现重复装扮字段。");
                }
                Require(result.Ids.Distinct(CI).Count()==result.Ids.Count && result.Map.Select(x=>x.Key).Distinct(CI).Count()==result.Map.Count,"发现重复装扮编号。");
                return result;
            }
        }
        throw new InvalidDataException("缺少存档结束标记。");
    }
    static byte[] Payload(Action<BinaryWriter> f) {
        using(var s=new MemoryStream()) using(var w=new BinaryWriter(s)){ f(w);w.Flush();return s.ToArray(); }
    }
    static byte[] Compose(Save s) {
        byte[] a=Payload(w=>{w.Write(s.Ids.Count);foreach(var x in s.Ids)WriteString(w,x);});
        byte[] m=Payload(w=>{w.Write(0);w.Write(s.Map.Count);foreach(var x in s.Map){WriteString(w,x.Key);WriteString(w,x.Value);}});
        return Payload(w=>{w.Write(Prefix);w.Write(ArrayTag);w.Write(a.Length);w.Write((byte)0);w.Write(a);w.Write(MapTag);w.Write(m.Length);w.Write((byte)0);w.Write(m);w.Write(s.Tail);});
    }
    static Save Merge(Save s) {
        var ids=new HashSet<string>(s.Ids,CI);
        var m=s.Map.ToDictionary(x=>x.Key,x=>x.Value,CI);
        for(int i=0;i<CanonicalIds.Length;i++) {
            string id=CanonicalIds[i],key=CanonicalKeys[i],v=EnumPrefix+CanonicalTypes[i];
            VerifyPair(key,id);
            string old;
            if(m.TryGetValue(key,out old)) Require(old==v,"装扮类型不匹配："+id);
            else {s.Map.Add(new KeyValuePair<string,string>(key,v));m.Add(key,v);}
            if(ids.Add(id))s.Ids.Add(id);
        }
        return s;
    }
    static void VerifyPair(string key,string id){Require(CI.Equals(key,id),"装扮目录信息不匹配。");}
    static bool All(Save s) {
        var ids=new HashSet<string>(s.Ids,CI);var m=s.Map.ToDictionary(x=>x.Key,x=>x.Value,CI);
        for(int i=0;i<CanonicalIds.Length;i++){string v;if(!ids.Contains(CanonicalIds[i])||!m.TryGetValue(CanonicalKeys[i],out v)||v!=EnumPrefix+CanonicalTypes[i])return false;}
        return true;
    }
    static void SelfTest(){
        var fresh=Compose(Merge(new Save()));
        Require(All(Parse(fresh)) && Parse(fresh).Ids.Count==63 && Parse(fresh).Map.Count==63,"新存档生成测试失败。");
        var sha=BitConverter.ToString(SHA256.Create().ComputeHash(fresh)).Replace("-","").ToLowerInvariant();
        Require(sha=="9b132f5e6da1082e6225263c26c8f703234df1c0ff1dbee09487a5ba00c6b9b0","生成存档与原生存档校验值不一致。");
        var part=new Save();
        part.Ids.Add(CanonicalIds[0]);part.Map.Add(new KeyValuePair<string,string>(CanonicalKeys[0],EnumPrefix+CanonicalTypes[0]));
        // Unknown entries and unknown tail must survive.
        part.Ids.Add("custom_local_item");part.Map.Add(new KeyValuePair<string,string>("custom_local_item",EnumPrefix+"0"));
        part.Tail=Payload(w=>{WriteString(w,"PlacedFurniture");w.Write(new byte[]{1,2,3,4});w.Write(End);});
        var originalTail=part.Tail;
        var merged=Parse(Compose(Merge(Parse(Compose(part)))));
        Require(All(merged)&&merged.Ids.Count==64&&merged.Map.Count==64&&merged.Tail.SequenceEqual(originalTail),"装扮合并或原有数据保留测试失败。");
        Require(Compose(Merge(merged)).SequenceEqual(Compose(merged)),"重复运行测试失败。");
        var wrong=(byte[])fresh.Clone();wrong[0]=0;bool rejected=false;
        try{Parse(wrong);}catch(InvalidDataException){rejected=true;}
        Require(rejected,"异常存档头拒绝测试失败。");
        Console.WriteLine("自检通过：63 项装扮、原生存档校验一致、部分装扮合并、保留原有数据、重复运行及拒绝异常存档。");
    }
    static void Closed(){Require(Process.GetProcessesByName("RaccoonGame-Win64-Shipping").Length==0 && Process.GetProcessesByName("RaccoonGame").Length==0,"请先关闭《Dumpster Gang》，然后重新运行修改器。");}
    static bool RegularProfile(string p){return Regex.IsMatch(Path.GetFileName(p),@"^\d{17}$")&&(File.Exists(Path.Combine(p,"CosmeticsData_i.sav"))||File.Exists(Path.Combine(p,"Equipped_i.sav"))||File.Exists(Path.Combine(p,"Milestones_i.sav")));}
    static void Run(){
        Closed();
        string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"RaccoonGame\Saved\SaveGames");
        Require(Directory.Exists(root),"未找到本地存档。请先启动一次正式版游戏，再关闭游戏。");
        string[] profiles=Directory.GetDirectories(root).Where(RegularProfile).OrderBy(x=>x).ToArray();
        Require(profiles.Length>0,"未找到正式版 Steam 玩家存档。请先进入游戏一次，再关闭游戏。");
        int ix=0;
        if(profiles.Length>1){Console.WriteLine("检测到多个 Steam 玩家存档，请输入对应序号：");for(int i=0;i<profiles.Length;i++)Console.WriteLine((i+1)+". "+Path.GetFileName(profiles[i]));int n;Require(int.TryParse(Console.ReadLine(),out n)&&n>=1&&n<=profiles.Length,"输入的序号无效。");ix=n-1;}
        string p=profiles[ix];Require((File.GetAttributes(p)&FileAttributes.ReparsePoint)==0,"不支持通过链接访问的存档目录。");
        string file=Path.Combine(p,"CosmeticsData_i.sav");bool exists=File.Exists(file);
        if(exists)Require((File.GetAttributes(file)&FileAttributes.ReparsePoint)==0,"不支持通过链接访问的存档文件。");
        byte[] old=exists?File.ReadAllBytes(file):null;
        var data=exists?Parse(old):new Save();
        if(All(data)){Console.WriteLine("当前 63 项装扮已经全部解锁，无需修改。");return;}
        int before=data.Ids.Count;
        byte[] output=Compose(Merge(data));var checkedSave=Parse(output);Require(All(checkedSave),"生成的存档校验未通过，未写入。");
        Console.WriteLine("玩家存档："+Path.GetFileName(p));
        Console.WriteLine("装扮数量："+before+" -> "+checkedSave.Ids.Count+"。不会修改其他存档文件。");
        Console.Write("是否确认全解锁？输入 Y 后按回车，输入其他内容则取消：");
        if(!string.Equals(Console.ReadLine(),"Y",StringComparison.OrdinalIgnoreCase)){Console.WriteLine("已取消操作。");return;}
        Closed();
        if(exists)Require(File.Exists(file)&&old.SequenceEqual(File.ReadAllBytes(file)),"确认期间存档已发生变化，未进行修改。");
        else Require(!File.Exists(file),"确认期间游戏生成了存档，未进行修改。");
        string tmp=Path.Combine(p,".wardrobe-unlock-"+Guid.NewGuid().ToString("N")+".tmp");
        try {
            using(var fs=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){fs.Write(output,0,output.Length);fs.Flush(true);}
            if(exists) {
                string backups=Path.Combine(Path.GetDirectoryName(root),"WardrobeUnlockBackups");
                Directory.CreateDirectory(backups);
                string backup=Path.Combine(backups,Path.GetFileName(p)+"_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+"_"+Guid.NewGuid().ToString("N").Substring(0,8)+".sav");
                File.Replace(tmp,file,backup,true);
                Console.WriteLine("原存档已备份至："+backup);
            } else File.Move(tmp,file);
            Require(output.SequenceEqual(File.ReadAllBytes(file))&&All(Parse(File.ReadAllBytes(file))),"写入后的存档校验失败，请保留备份。");
            Console.WriteLine("解锁成功！请正常启动游戏，无需安装模组。现在可以删除本修改器。");
        } finally {if(File.Exists(tmp))File.Delete(tmp);}
    }
    static int Main(string[] args){
        Console.OutputEncoding=Encoding.UTF8;
        bool test=args.Length==1&&args[0]=="--self-test";
        Console.WriteLine("《Dumpster Gang》衣柜全装扮解锁器 中文版 v1.0｜适配 Steam 构建版本 27465015");
        try{if(test)SelfTest();else Run();if(!test){Console.WriteLine("按回车键退出。");Console.ReadLine();}return 0;}
        catch(Exception e){Console.WriteLine("操作终止："+(e is InvalidDataException ? e.Message : e is UnauthorizedAccessException ? "无法访问存档，请检查文件权限。" : e is IOException ? "读写存档时发生错误，请检查游戏是否已关闭、磁盘空间和存档目录。" : "程序发生异常，未能继续操作。")+"（错误代码："+e.HResult.ToString("X8")+"）");if(!test){Console.WriteLine("按回车键退出。");Console.ReadLine();}return 1;}
    }
}
