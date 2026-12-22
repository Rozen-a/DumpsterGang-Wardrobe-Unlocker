using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
class WardrobeUnlock {
    static readonly byte[] Prefix = Convert.FromBase64String("R1ZBUwMAAAAKAgAA+gMAAAUACAAAAAAAAAAEAAAAVUU1AAMAAABdAAAAItVUnL5PJqhGByGU0IK0YSwAAACjXJFi90uOHMcSDqP3nSHILAAAACQNQMx7Tungg6L5myfAwNwAAAAA5DLYsA1PiR+3fs+sokr9NgoAAAAoQ8bhU00sooaObKOMvRdkAAAAADzBXjf7SOQG8IQAtX5xKiYEAAAA7Wiw5OlClPQL2jGiQbtGLigAAAA/dPzPgESwQ98UkZNzIB0XJQAAALVJK7DpRCC7tzIEo2AD5FIDAAAAXBDkpLVJoVnEQMWn7t9+VAAAAADJMcg53EfmWhecRJp8jhw+AAAAADMb8HiYT+rr6oS0uaJaucwUAAAADzgxZuBDTS0nzwmAWqlWaQAAAACfi/gS/Ep1iAzZfKYpvTo4MQAAAEznWnsQTHDSmFdYqVoqIQsNAAAAGGkp191L1h2oZOKdhDjBPAMAAAB4UqHC/krnv/+QF2xV9x1TAQAAANSjrG7BTOxA7YuGt8WPQgkDAAAA3XXlKSdGo+B20hCd6twsIxEAAABdpkOvR0nTf44+c5gFu8HZDwAAAOxsJmuPS8ce2eQLowf8QgkBAAAAYT33DepHP6LpiSe3mklBDAEAAACGGB1ghE9krN7TFqrWx+oNDAEAAFssvI3gQ6dUu/xop2CQon0IAAAAtwZMW/hKYyRwv1uA3dD1zQ8AAABoYwjnWEwja3AbOYSRXiYWFAAAANa8/51YAU9JghIh4oiokjwLAAAArNCu8m9B/pp/qmSG/NYm+gEAAAALH08XpUXGtOguP7F9kfvQCgAAAINK+TVsQFji9QkYo3wkEJYpAAAAbsGPtuJCG4tcIVO0/kSIBQEAAAAGheGyws9zQrv0TqUHuot1AQAAADaJ9WS6Qhv9iXKWuk760NUBAAAAgdV9aatBT+bsUUqqKLa3vnsAAABCXpvYRk29JKisEoR5F2TfRAAAAFJd2llISTISeFl4uIvpuHAJAAAAJ9gOb5VICaaNmZGcpA4YkAIAAADji9UwgkLqlVmx46ZqsOvYAQAAAOeef3E6SbDpMpGziAeBOBsYAAAAqhwe4l5CR6/Uar+Ju6hETAAAAAB+FUoTo0ni1TyETo0xnv6YBQAAAPwJxGiGSZVw0qxjiYNRhsQDAAAALiATlXmyoeu65X/x8sOQqwUAAAAcG+O27BGf0oWffoXicJlvAQAAAEDrVkrcEfUQfjTTkudqybIDAAAA8hXC3NBMtGygopOWI21qvgIAAACKmReE7EPAuxnRs4EiJy0HEwAAAABKiteXRljotRmourRGfUgSAAAAhvh5VR9MOpN7CLqDL7lhYwIAAABSvi9hC0BT2pFPDZF8hbGfAQAAAAFT0nn4Qa9H5xDPrRZcQZcCAAAAdT9OgElLiHAGjNak3LZ+PAUAAAD0SNAeaEwuL6RT0IktEI/xAQAAAOq3YqQ6Tpn0H+zBmbLhJIIEAAAATzWdUC9J5vayhUmnHGM8BwAAAAC9/bUuEE2sAY/zNoHapZMzBQAAAHhWNBJ4VjQSeFY0EnhWNBIFAAAAjuGvI1hO4UxSwmGNt75TuQsAAAA+8KSV5EkLflbTQ7rZh/+UBwAAABlNDENwSVRxaZtph+WwkN8PAAAAvTL+qhRMlVMlXmq23dEyEAEAAADyCmj7o0vvWbUZqLo9RMhzAgAAAA63UJkXThq0DfrMu9Z/gVcBAAAATnzngqVDIzPFE2u08w0xlwAAAAD6evX8g0J2UFjmqbkyLaD/XQAAAKf70kDlTEhLdVo4sJ5JTogKAAAAKSOldrVFIwlB2K6Y2GovzwUAAAAHabxfrkDIVYTxZ44/8f9eAQAAAOejBGNZT1kAvSH8jE79IXcAAAAAm5VJ3OdNwFOI6laROV18XhkAAAD7DIKnWUOnIBQsVIxQzyOWKwAAABpciuYNysNCskEUsN3ywSghAAAAhdLztwheHEpxn2stFIoOxQYAAADzerskg09GVsItLx//lq1JBQAAAKrh7ZN1c8oQKIr5TaBXsUkOAAAAQ4xzkpxNiCm+mz2awJ//bgUAAAAxE+IoI0cfUGT6EIEe2hDqEwAAAN7wxGA0TCaLAXKTqswJ/10BAAAAqYzLi3xJK2RUmHWr4VyHRAEAAAAnwiZUskUxSx/tm5smsX8yAgAAAHi73/bkoFC7TbgYQCOvy2AOAAAARy6dtgNAqOKkGHe/mdjEkgIAAAD208ShjXouWzxLbp+yqOHXAAAAAC57HzqMbp17HZ8qTPHks4UBAAAAEgMnwR4Lc6tFxx4Lcw/HcYYAAACIROcEF4esS5SGsbvP8/g5AAAAAIhE5wQXh6xLlIaxu87z+DkAAAAADZJjJzlLeA+zS26YbWaNqBsAAADtCjERYU1VLqOaZ68sCKHFEQAAAJi9552yRdRnc50OjGfj4f0EAAAAmzVJ3OdNwFOI6iaROV0cXgAAAACWUZar/AjYRY0i17eeVq14AQAAAM2wisveS4znkxNiqGLv6RQAAAAANwAAAC9HYW1lL0JQL1NhdmVHYW1lL1Byb2dyZXNzL1NHX0Nvc21ldGljcy5TR19Db3NtZXRpY3NfQwAA");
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
    static int ReadInt(byte[] b,ref int p) { Require(p>=0 && p<=b.Length-4,"Truncated integer"); int v=BitConverter.ToInt32(b,p); p+=4; return v; }
    static string ReadString(byte[] b,ref int p) {
        int n=ReadInt(b,ref p);
        Require(n>0 && n<4096 && p<=b.Length-n && b[p+n-1]==0,"Unsupported string encoding");
        for(int i=p;i<p+n-1;i++) Require(b[i]>=32 && b[i]<127,"Non-ASCII identifier");
        string s=Encoding.ASCII.GetString(b,p,n-1); p+=n; return s;
    }
    static void WriteString(BinaryWriter w,string s) {
        byte[] a=Encoding.ASCII.GetBytes(s); w.Write(a.Length+1); w.Write(a); w.Write((byte)0);
    }
    static string PeekName(byte[] b,int p) { return ReadString(b,ref p); }
    static int BeginPayload(byte[] b,ref int p,byte[] tag) {
        Require(Match(b,p,tag),"Unknown property schema; no change");
        p+=tag.Length; int size=ReadInt(b,ref p); Require(p<b.Length && b[p++]==0 && size>=0 && size<=b.Length-p,"Invalid property size");
        return p+size;
    }
    static Save Parse(byte[] b) {
        Require(b.Length<=16*1024*1024 && Match(b,0,Prefix),"Unsupported save header/build");
        var result=new Save(); int p=Prefix.Length; bool seenA=false,seenM=false;
        while(p<b.Length) {
            string n=PeekName(b,p);
            if(n=="UnlockedCosmetics") {
                Require(!seenA,"Duplicate array"); seenA=true;
                int e=BeginPayload(b,ref p,ArrayTag); int count=ReadInt(b,ref p);
                Require(count>=0&&count<=10000,"Invalid count");
                for(int i=0;i<count;i++) result.Ids.Add(ReadString(b,ref p));
                Require(p==e,"Array payload size mismatch");
            } else if(n=="UnlockedCosmeticsMap") {
                Require(!seenM,"Duplicate map"); seenM=true;
                int e=BeginPayload(b,ref p,MapTag);
                Require(ReadInt(b,ref p)==0,"Map removal entries unsupported");
                int count=ReadInt(b,ref p); Require(count>=0&&count<=10000,"Invalid map count");
                for(int i=0;i<count;i++){
                    string k=ReadString(b,ref p),v=ReadString(b,ref p);
                    Require(Regex.IsMatch(v,@"^e_CosmeticType::NewEnumerator[0-6]$"),"Unexpected cosmetic type");
                    result.Map.Add(new KeyValuePair<string,string>(k,v));
                }
                Require(p==e,"Map payload size mismatch");
            } else {
                Require(n=="None" || n=="PlacedFurniture","Unexpected extra property; no change");
                result.Tail=b.Skip(p).ToArray();
                Require(result.Tail.Length>=End.Length && Match(result.Tail,result.Tail.Length-End.Length,End),"Invalid save terminator");
                if(n=="None") Require(result.Tail.SequenceEqual(End),"Unexpected bytes after terminator");
                if(n=="PlacedFurniture") {
                   // Preserve the remaining serialized properties literally; only known cosmetic tags may be replaced.
                   string t=Encoding.ASCII.GetString(result.Tail);
                   Require(!t.Contains("UnlockedCosmetics"),"Unexpected duplicate cosmetic field in tail");
                }
                Require(result.Ids.Distinct(CI).Count()==result.Ids.Count && result.Map.Select(x=>x.Key).Distinct(CI).Count()==result.Map.Count,"Duplicate ID");
                return result;
            }
        }
        throw new InvalidDataException("Missing save terminator");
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
            if(m.TryGetValue(key,out old)) Require(old==v,"Unexpected type for known cosmetic "+id);
            else {s.Map.Add(new KeyValuePair<string,string>(key,v));m.Add(key,v);}
            if(ids.Add(id))s.Ids.Add(id);
        }
        return s;
    }
    static void VerifyPair(string key,string id){Require(CI.Equals(key,id),"Catalog mismatch");}
    static bool All(Save s) {
        var ids=new HashSet<string>(s.Ids,CI);var m=s.Map.ToDictionary(x=>x.Key,x=>x.Value,CI);
        for(int i=0;i<CanonicalIds.Length;i++){string v;if(!ids.Contains(CanonicalIds[i])||!m.TryGetValue(CanonicalKeys[i],out v)||v!=EnumPrefix+CanonicalTypes[i])return false;}
        return true;
    }
    static void SelfTest(){
        var fresh=Compose(Merge(new Save()));
        Require(All(Parse(fresh)) && Parse(fresh).Ids.Count==63 && Parse(fresh).Map.Count==63,"Fresh test failed");
        var sha=BitConverter.ToString(SHA256.Create().ComputeHash(fresh)).Replace("-","").ToLowerInvariant();
        Require(sha=="9b132f5e6da1082e6225263c26c8f703234df1c0ff1dbee09487a5ba00c6b9b0","Generated save differs from native save");
        var part=new Save();
        part.Ids.Add(CanonicalIds[0]);part.Map.Add(new KeyValuePair<string,string>(CanonicalKeys[0],EnumPrefix+CanonicalTypes[0]));
        // Unknown entries and unknown tail must survive.
        part.Ids.Add("custom_local_item");part.Map.Add(new KeyValuePair<string,string>("custom_local_item",EnumPrefix+"0"));
        part.Tail=Payload(w=>{WriteString(w,"PlacedFurniture");w.Write(new byte[]{1,2,3,4});w.Write(End);});
        var originalTail=part.Tail;
        var merged=Parse(Compose(Merge(Parse(Compose(part)))));
        Require(All(merged)&&merged.Ids.Count==64&&merged.Map.Count==64&&merged.Tail.SequenceEqual(originalTail),"Merge/preserve failed");
        Require(Compose(Merge(merged)).SequenceEqual(Compose(merged)),"Not idempotent");
        var wrong=(byte[])fresh.Clone();wrong[0]=0;bool rejected=false;
        try{Parse(wrong);}catch(InvalidDataException){rejected=true;}
        Require(rejected,"Invalid header accepted");
        Console.WriteLine("SELFTEST PASS: 63 IDs; exact native SHA-256; partial merge; preserve custom and tail; idempotent; reject wrong header.");
    }
    static void Closed(){Require(Process.GetProcessesByName("RaccoonGame-Win64-Shipping").Length==0 && Process.GetProcessesByName("RaccoonGame").Length==0,"Close Dumpster Gang first.");}
    static bool RegularProfile(string p){return Regex.IsMatch(Path.GetFileName(p),@"^\d{17}$")&&(File.Exists(Path.Combine(p,"CosmeticsData_i.sav"))||File.Exists(Path.Combine(p,"Equipped_i.sav"))||File.Exists(Path.Combine(p,"Milestones_i.sav")));}
    static void Run(){
        Closed();
        string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"RaccoonGame\Saved\SaveGames");
        Require(Directory.Exists(root),"No local save. Start full game once first, then close.");
        string[] profiles=Directory.GetDirectories(root).Where(RegularProfile).OrderBy(x=>x).ToArray();
        Require(profiles.Length>0,"No full-game Steam profile. Start full game once and close.");
        int ix=0;
        if(profiles.Length>1){Console.WriteLine("Select Steam profile:");for(int i=0;i<profiles.Length;i++)Console.WriteLine((i+1)+". "+Path.GetFileName(profiles[i]));int n;Require(int.TryParse(Console.ReadLine(),out n)&&n>=1&&n<=profiles.Length,"Invalid selection");ix=n-1;}
        string p=profiles[ix];Require((File.GetAttributes(p)&FileAttributes.ReparsePoint)==0,"Linked profile directory unsupported");
        string file=Path.Combine(p,"CosmeticsData_i.sav");bool exists=File.Exists(file);
        if(exists)Require((File.GetAttributes(file)&FileAttributes.ReparsePoint)==0,"Linked save unsupported");
        byte[] old=exists?File.ReadAllBytes(file):null;
        var data=exists?Parse(old):new Save();
        if(All(data)){Console.WriteLine("Already unlocked: all 63 known wardrobe cosmetics. No changes.");return;}
        int before=data.Ids.Count;
        byte[] output=Compose(Merge(data));var checkedSave=Parse(output);Require(All(checkedSave),"Generated save validation failed");
        Console.WriteLine("Profile: "+Path.GetFileName(p));
        Console.WriteLine("Wardrobe items: "+before+" -> "+checkedSave.Ids.Count+". Other save files are not modified.");
        Console.Write("Apply? Type Y then Enter (anything else cancels): ");
        if(!string.Equals(Console.ReadLine(),"Y",StringComparison.OrdinalIgnoreCase)){Console.WriteLine("Cancelled.");return;}
        Closed();
        if(exists)Require(File.Exists(file)&&old.SequenceEqual(File.ReadAllBytes(file)),"Save changed while waiting; no change");
        else Require(!File.Exists(file),"Save created while waiting; no change");
        string tmp=Path.Combine(p,".wardrobe-unlock-"+Guid.NewGuid().ToString("N")+".tmp");
        try {
            using(var fs=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){fs.Write(output,0,output.Length);fs.Flush(true);}
            if(exists) {
                string backups=Path.Combine(Path.GetDirectoryName(root),"WardrobeUnlockBackups");
                Directory.CreateDirectory(backups);
                string backup=Path.Combine(backups,Path.GetFileName(p)+"_"+DateTime.Now.ToString("yyyyMMdd_HHmmss")+"_"+Guid.NewGuid().ToString("N").Substring(0,8)+".sav");
                File.Replace(tmp,file,backup,true);
                Console.WriteLine("Original saved to: "+backup);
            } else File.Move(tmp,file);
            Require(output.SequenceEqual(File.ReadAllBytes(file))&&All(Parse(File.ReadAllBytes(file))),"Post-write verification failed");
            Console.WriteLine("SUCCESS. Launch game normally; no Mod required. You may delete this EXE.");
        } finally {if(File.Exists(tmp))File.Delete(tmp);}
    }
    static int Main(string[] args){
        Console.OutputEncoding=Encoding.UTF8;
        bool test=args.Length==1&&args[0]=="--self-test";
        Console.WriteLine("Dumpster Gang Offline Wardrobe Unlock v1.0 | Steam build 27465015");
        try{if(test)SelfTest();else Run();if(!test){Console.WriteLine("Press Enter to exit.");Console.ReadLine();}return 0;}
        catch(Exception e){Console.WriteLine("STOP: "+e.Message);if(!test){Console.WriteLine("Press Enter to exit.");Console.ReadLine();}return 1;}
    }
}
