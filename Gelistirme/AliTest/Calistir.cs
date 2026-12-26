using System; using System.Linq; using System.Reflection; using NUnit.Framework;
static class Calistir
{
    static int Main()
    {
        int ok = 0, bad = 0;
        void Run(Type t, MethodInfo m, object[] a) { string n = m.Name + (a == null ? "" : "(" + string.Join(", ", a) + ")"); try { m.Invoke(Activator.CreateInstance(t), a); ok++; } catch (Exception e) { bad++; Console.WriteLine("KALDI " + n + ": " + (e.InnerException ?? e).Message.Trim()); } }
        foreach (var t in typeof(AliCharacter.Tests.AliLogicTests).Assembly.GetTypes()) foreach (var m in t.GetMethods())
        {
            if (m.GetCustomAttribute<TestAttribute>() != null) Run(t, m, null);
            foreach (var c in m.GetCustomAttributes<TestCaseAttribute>()) Run(t, m, c.Arguments);
        }
        // Animator'ın istediği her klip klipler.json'da var mı
        string kok = Environment.GetEnvironmentVariable("ALI_ROOT"); if (!string.IsNullOrEmpty(kok)) { string j = System.IO.File.ReadAllText(kok + "/Animations/klipler.json"); var hepsi = AliCharacter.AliAnimTable.AllClips().Distinct().ToList(); var yok = hepsi.Where(c => !j.Contains("\"" + c + "\"")).ToList(); if (yok.Count == 0) ok++; else { bad++; Console.WriteLine("KLİP YOK: " + string.Join(", ", yok)); } Console.WriteLine(hepsi.Count + " klip isteniyor"); foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(j, "\"ad\"\\s*:\\s*\"(\\w+)\"")) if (!hepsi.Contains(m.Groups[1].Value)) Console.WriteLine("kullanılmayan klip: " + m.Groups[1].Value); }
        // Ses tablosundaki her dosya var mı, lisansı yazılı mı, fazlası var mı
        if (!string.IsNullOrEmpty(kok))
        {
            string d = kok + "/Audio/", lis = System.IO.File.ReadAllText(d + "LISANS.md"); var ist = AliCharacter.AliSoundTable.All.SelectMany(e => e.Files.Select(x => x + (e.Loop ? ".ogg" : ".mp3"))).Distinct().ToList(); var var_ = System.IO.Directory.GetFiles(d).Select(System.IO.Path.GetFileName).Where(x => x.EndsWith(".mp3") || x.EndsWith(".ogg")).ToList();
            var sorun = ist.Except(var_).Select(x => "yok: " + x).Concat(var_.Except(ist).Select(x => "fazla: " + x)).Concat(ist.Where(x => !lis.Contains("| " + System.IO.Path.GetFileNameWithoutExtension(x) + " |")).Select(x => "lisanssız: " + x)).ToList(); if (sorun.Count == 0) { ok++; Console.WriteLine($"ses: {ist.Count} dosya tam"); } else { bad++; Console.WriteLine("KALDI ses: " + string.Join(", ", sorun)); }
        }
        Console.WriteLine($"{ok} geçti, {bad} kaldı"); return bad;
    }
}
