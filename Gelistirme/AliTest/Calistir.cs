using System; using System.Linq; using System.Reflection; using NUnit.Framework;
static class Calistir
{
    static int Main()
    {
        int ok = 0, bad = 0;
        foreach (var t in typeof(AliCharacter.Tests.AliLogicTests).Assembly.GetTypes()) foreach (var m in t.GetMethods().Where(m => m.GetCustomAttribute<TestAttribute>() != null))
            try { m.Invoke(Activator.CreateInstance(t), null); ok++; } catch (Exception e) { bad++; Console.WriteLine("KALDI " + m.Name + ": " + (e.InnerException ?? e).Message.Trim()); }
        Console.WriteLine($"{ok} geçti, {bad} kaldı"); return bad;
    }
}
