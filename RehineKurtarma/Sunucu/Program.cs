using System;
using System.IO;
using System.Runtime;
using System.Threading.Tasks;

namespace Rehine.Sunucu
{
    static class Program
    {
        static int Main(string[] a)
        {
            var h = Harita.Oku(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "carpisma.bytes"))); var g = new Gezinme(h, Kural.BASLANGIC); string is_ = a.Length > 0 ? a[0] : "";
            if (is_ == "dene") return Deneme.Calistir(h, g, a.Length > 1 ? int.Parse(a[1]) : 6);
            if (is_ == "agdene") return AgDeneme.Calistir(h, g, a.Length > 1 ? int.Parse(a[1]) : 5, a.Length > 2 ? int.Parse(a[2]) : 20);
            int kapi = int.TryParse(Environment.GetEnvironmentVariable("REHINE_KAPI"), out int k) ? k : Kural.KAPI; GCSettings.LatencyMode = GCLatencyMode.SustainedLowLatency;
            string veri = Environment.GetEnvironmentVariable("REHINE_VERI") ?? Environment.GetEnvironmentVariable("STATE_DIRECTORY") ?? Path.Combine(AppContext.BaseDirectory, "veri"); var s = new Salon(h, g, veri: veri); AppDomain.CurrentDomain.ProcessExit += (_, __) => { s.dur = true; System.Threading.Thread.Sleep(150); s.Kaydet(); }; var d = s.Dinle(kapi); if (d.IsFaulted) { Console.WriteLine("kapı açılamadı: " + d.Exception.InnerException.Message); return 1; }
            Console.WriteLine($"Rehine Kurtarma sunucusu hazır. Kapı {kapi}, sesli sohbet {(SesJetonu.Acik ? "açık" : "kapalı")}."); s.Dongu(); return 0;
        }
    }
}
