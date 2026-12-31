using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Rehine.Sunucu
{
    /// <summary>Oyunun kendi duruş ve maç kodunu çalıştırıp Blender'ın çizeceği kareleri yazar. Unity gerekmez.</summary>
    static class Program
    {
        static readonly StringBuilder o = new StringBuilder(); static string F(float v) => v.ToString("0.####", CultureInfo.InvariantCulture); static string P(V3 v) => $"[{F(v.x)},{F(v.y)},{F(v.z)}]"; static string Q(Q4 v) => $"[{F(v.x)},{F(v.y)},{F(v.z)},{F(v.w)}]";
        static void Kisi(string model, string doku, int govde, V3 p, float yaw, AskerDurus d, SilahNo s, int kemik)
        {
            o.Append(o[o.Length - 1] == '[' ? "" : ",").Append($"{{\"model\":\"{model}\",\"doku\":\"{doku}\",\"govde\":{govde},\"p\":{P(p)},\"yaw\":{F(yaw)},\"silah\":\"{(d.silahVar ? s.ToString() : "")}\",\"sp\":{P(d.silahP)},\"sq\":{Q(d.silahQ)},\"kp\":["); for (int i = 0; i < kemik; i++) o.Append(i > 0 ? "," : "").Append(P(d.KemikP(i))); o.Append("],\"kq\":["); for (int i = 0; i < kemik; i++) o.Append(i > 0 ? "," : "").Append(Q(d.KemikQ(i))); o.Append("]}");
        }
        static int Main(string[] a)
        {
            string K = a[0]; var I = Iskelet.Oku(File.ReadAllBytes(K + "/Resources/Model/Iskelet.bytes"), File.ReadAllBytes(K + "/Resources/Model/Hareket.bytes"));
            if (a[1] == "poz")
            {
                var l = new List<(string, string, int, DurusIstek, float)>(); var t = new DurusIstek { yerde = true, hal = Hal.Saglam, nisan = true }; DurusIstek D(Action<Kutu> f) { var k = new Kutu { d = t }; f(k); return k.d; }
                l.Add(("Ali", "Ali", 0, D(k => { }), 1)); l.Add(("Gurbet", "Gurbet", 1, D(k => { k.d.nisan = false; }), 1)); l.Add(("Ali", "Ali", 0, D(k => { k.d.hz = 4.5f; k.d.nisan = false; }), 1.13f)); l.Add(("Ali", "Ali", 0, D(k => { k.d.hz = 6.7f; k.d.kosuyor = true; k.d.nisan = false; }), 1.1f)); l.Add(("Gurbet", "Gurbet", 1, D(k => { k.d.durus = Durus.Egik; }), 1)); l.Add(("Ali", "Ali", 0, D(k => { k.d.durus = Durus.Egik; k.d.hz = 2.3f; }), 1.2f));
                l.Add(("Ali", "Ali", 0, D(k => { k.d.durus = Durus.Yatik; }), 1)); l.Add(("Ali", "Ali", 0, D(k => { k.d.yana = 1; }), 1)); l.Add(("Ali", "Ali", 0, D(k => { k.d.yana = -1; }), 1)); l.Add(("Gurbet", "Gurbet", 1, D(k => { k.d.silah = SilahNo.Tabanca; }), 1)); l.Add(("Ali", "Ali", 0, D(k => { k.d.pitch = 45; }), 1)); l.Add(("Ali", "Ali", 0, D(k => { k.d.pitch = -40; }), 1));
                l.Add(("Ali", "Ali", 0, D(k => { k.d.ust = Ust.Sarjor; k.d.ustSure = .9f; }), 1)); l.Add(("Gurbet", "Gurbet", 1, D(k => { k.d.ust = Ust.Bomba; k.d.ustSure = .35f; }), 1)); l.Add(("Ali", "Ali", 0, D(k => { k.d.halat = true; k.d.yerde = false; }), 1)); l.Add(("Terorist", "Terorist1", 0, D(k => { k.d.hal = Hal.Olu; }), 3)); l.Add(("Ali", "Ali", 0, D(k => { k.d.yerde = false; }), .3f)); l.Add(("Terorist", "Terorist2", 0, D(k => { k.d.hx = 4; }), 1.1f)); l.Add(("Ali", "Rehine1", 0, D(k => { k.d.sivil = true; k.d.hz = 1.5f; }), 1.2f)); l.Add(("Gurbet", "Rehine2", 1, D(k => { k.d.sivil = true; k.d.hal = Hal.Bagli; }), 1.2f));
                o.Append("{\"kisi\":["); int n = 0; foreach (var (m, dk, g, ist, sure) in l) { var d = new AskerDurus(I, g); for (float s = 0; s < sure; s += 1 / 30f) d.Hesapla(ist, 1 / 30f); Kisi(m, dk, g, new V3(n % 7 * 1.45f, 0, -(n / 7) * 3f), 180, d, ist.silah, I.Say); n++; } o.Append("]}");
                // hız ölçümü
                var w = System.Diagnostics.Stopwatch.StartNew(); var dd = new AskerDurus(I, 0); for (int i = 0; i < 3000; i++) dd.Hesapla(l[2].Item4, 1 / 30f); Console.WriteLine($"duruş hesabı {w.Elapsed.TotalMilliseconds / 3000:0.000} ms/kişi");
            }
            else return Sahne.Yaz(a, I, K, o, Kisi);
            File.WriteAllText(a[2], o.ToString()); return 0;
        }
        sealed class Kutu { public DurusIstek d; }
    }
}
