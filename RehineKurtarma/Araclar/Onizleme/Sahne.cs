using System; using System.Collections.Generic; using System.Globalization; using System.IO; using System.Text;
namespace Rehine.Sunucu
{
    /// <summary>Gerçek bir maçı botlarla oynatır, seçilen andaki sahneyi (kişiler, helikopter, kamera, sayaçlar) yazar. Kamera hesabı Oyun/Sahne.cs ile aynıdır.</summary>
    static class Sahne
    {
        static string F(float v) => v.ToString("0.####", CultureInfo.InvariantCulture); static string P(V3 v) => $"[{F(v.x)},{F(v.y)},{F(v.z)}]";
        static V3 Don(float yaw, float pit, V3 l) { V3 y = Mat.Yon(yaw, pit), s = Mat.Yon(yaw + 90, 0), u = new V3(y.y * s.z - y.z * s.y, y.z * s.x - y.x * s.z, y.x * s.y - y.y * s.x); return s * l.x + u * l.y + y * l.z; }
        static V3 Cek(Harita h, V3 piv, float yaw, float pit, float yan, float geri)
        {
            if (Math.Abs(yan) > .02f) { V3 y = Don(yaw, pit, new V3(Math.Sign(yan), 0, 0)); var i = h.Isin(piv, y, Math.Abs(yan) + .22f); piv += y * (i.var ? Math.Max(0, i.t - .22f) : Math.Abs(yan)); }
            V3 a = Don(yaw, pit, new V3(0, 0, -1)); var j = h.Isin(piv, a, geri + .2f); return piv + a * (j.var ? Math.Max(.15f, j.t - .2f) : geri);
        }
        sealed class Kare { public string ad; public Func<Mac, Kisi, bool> uygun; public bool birinci, gozluk, sonBak; public float bekle, geri = -1, donus, egim; }
        public static int Yaz(string[] a, Iskelet I, string K, StringBuilder o, Action<string, string, int, V3, float, AskerDurus, SilahNo, int> kisiYaz)
        {
            var h = Harita.Oku(File.ReadAllBytes(K + "/Resources/Carpisma.bytes")); var g = new Gezinme(h, Kural.BASLANGIC); string cik = a[2]; string hangi = a[1]; int tohum = a.Length > 3 ? int.Parse(a[3]) : 7; int atla = a.Length > 4 ? int.Parse(a[4]) : 0; Directory.CreateDirectory(cik);
            var m = new Mac(h, g, new[] { "Kartal", "Bozkurt", "Yıldırım", "Şahin" }, 1, tohum); if (hangi.StartsWith("gunduz")) m.an = (uint)(660 / Kural.DT); if (hangi.StartsWith("gunduz")) for (int i = 0; i < m.ucus.Count; i++) { var u = m.ucus[i]; u.bas = 660; m.ucus[i] = u; }
            var bot = new List<Deneme.Bot>(); foreach (var k in m.asker) bot.Add(new Deneme.Bot(m, k, k.no + tohum)); var du = new Dictionary<Kisi, AskerDurus>(); var ts = new Dictionary<Kisi, float>(); var ates = new List<(V3, V3, float)>(); var ben = m.asker[0]; float bas = m.an * Kural.DT; int sayac = 0; V3 kp = default; float ky = 0, kt = 0, fov = 58; bool bir = true, nis = false; bool bulundu = false;
            while (!m.bitti && m.sure < bas + 420)
            {
                foreach (var b in bot) b.k.kuyruk.Enqueue(Paket.Yuvarla(b.Karar(Kural.DT))); m.Adim(); foreach (var e in m.olay) if (e.tur == OlayTur.Ates) { ates.Add((e.p, e.q, m.sure)); ts[m.hepsi[e.kim]] = 1; } ates.RemoveAll(x => m.sure - x.Item3 > .1f);
                foreach (var k in m.hepsi)
                {
                    if (V3.Uzaklik(k.h.p, ben.h.p) > 70 || k.hal == Hal.Kurtuldu) continue; if (!du.TryGetValue(k, out var d)) du[k] = d = new AskerDurus(I, Model(k) == "Gurbet" ? 1 : 0); ts.TryGetValue(k, out float tp); ts[k] = Math.Max(0, tp - Kural.DT * 11); float cs = Mat.Cos(k.h.yaw * Mat.DER), sn = Mat.Sin(k.h.yaw * Mat.DER);
                    var r = new DurusIstek { hal = k.hal, durus = k.h.durus, pitch = k.h.pitch, yana = k.h.yana, kosuyor = k.h.kosuyor, yerde = k.h.yerde, silah = k.silah, sivil = k.tur == Tur.Rehine, tepme = tp, hx = k.h.v.x * cs - k.h.v.z * sn, hz = k.h.v.x * sn + k.h.v.z * cs, nisan = k.tur == Tur.Asker ? (bir && k == ben) || (k.son.tus & (Tus.Nisan | Tus.Ates)) != 0 : k.farkinda >= 1 }; if (k.hal == Hal.Iniste) { r.halat = true; r.yerde = false; r.hx = r.hz = 0; } if (k.etkilesim > 0) { r.ust = Ust.Etkiles; r.ustSure = k.etkilesim; } d.Hesapla(r, Kural.DT);
                }
                float t = m.sure - bas; V3 goz = Hareket.Goz(ben.h); bool u2 = false; ky = ben.h.yaw; kt = ben.h.pitch; nis = (ben.son.tus & Tus.Nisan) != 0;
                if (hangi.StartsWith("heli")) { u2 = t > (hangi == "heli1" ? Ucus.VARIS - 2.2f : Ucus.VARIS + 1.7f); var u = m.ucus[0]; ky = u.yaw + (hangi == "heli1" ? 62 : 20); kt = hangi == "heli1" ? -14 : -22; ben.h.yaw = ky; fov = 58; kp = goz; }
                else
                {
                    Kisi hd = null; float en = 34; foreach (var x in m.terorist) if (x.hal == Hal.Saglam) { float uz = V3.Uzaklik(x.h.p, ben.h.p); if (uz < en && uz > 5 && Math.Abs(Mat.AciFark(ky, Mat.YawBul(x.h.p - goz))) < 12 && h.Gorur(goz, x.h.p + new V3(0, 1.2f, 0))) { en = uz; hd = x; } }
                    if (hangi.Contains("rehine")) { foreach (var x in m.rehine) if (x.hal == Hal.Bagli && V3.Uzaklik(x.h.p, ben.h.p) < 2.2f && ben.etkilesim > .8f) { hd = x; ky = Mat.YawBul(x.h.p - ben.h.p) + 12; kt = -10; } else if (hd != null && hd.tur != Tur.Rehine) hd = null; }
                    if (hangi.Contains("bel")) { hd = ben.h.kosuyor || nis || h.Isin(goz, Mat.Yon(ky, kt), 60) is var i2 && i2.var && i2.t < 7 ? null : ben; } if (hangi.Contains("nis") && !nis) hd = null;
                    if (hangi.EndsWith("ic") && !h.Isin(goz, new V3(0, 1, 0), 9).var) hd = null; if (hangi.Contains("tim")) { hd = null; int y = 0; foreach (var x in m.asker) if (x != ben && V3.Uzaklik(x.h.p, ben.h.p) < 13 && Math.Abs(Mat.AciFark(ky, Mat.YawBul(x.h.p - goz))) < 26 && x.hal == Hal.Saglam) y++; if (y > 1 && ben.hal == Hal.Saglam && ben.h.p.y < 1) hd = ben; }
                    float boy = ben.h.durus == Durus.Ayakta ? 1.72f : 1.18f; kp = bir ? goz : Cek(h, ben.h.p + new V3(0, boy, 0), ky, kt, nis ? .46f : .52f, ben.h.kosuyor ? 3 : nis ? 1.25f : 2.6f); fov = nis ? 2 * (float)Math.Atan(Math.Tan(29 * Mat.DER) / 1.2) / Mat.DER : 58;
                    if (hd != null && ben.hal == Hal.Saglam && !hangi.Contains("rehine")) { var on = h.Isin(kp, Mat.Yon(ky, kt), 60); if ((on.var && on.t < 9 && !bir) || (!bir && V3.Uzaklik(kp, ben.h.p + new V3(0, boy, 0)) < (nis ? 1.1f : 2)) || (hd != ben && !h.Gorur(kp, hd.h.p + new V3(0, 1.1f, 0)))) hd = null; }
                    if (hd != null && ben.hal == Hal.Saglam) sayac++; if (sayac > atla + 9 && hd != null) u2 = true;
                }
                if (u2) { bulundu = true; break; }
            }
            Console.WriteLine($"{hangi}: {(bulundu ? "bulundu" : "BULUNAMADI")} t={m.sure:0.0}"); if (!bulundu) return 1;
            if (bir) { var d = du[ben]; V3 b = d.KemikP(6); float cs = Mat.Cos(ben.h.yaw * Mat.DER), sn = Mat.Sin(ben.h.yaw * Mat.DER); V3 D(V3 v) => ben.h.p + new V3(v.x * cs + v.z * sn, v.y, -v.x * sn + v.z * cs); kp = D(b) + Don(ky, kt, new V3(0, .075f, .115f)); if (!ben.h.kosuyor && ben.hal == Hal.Saglam) { if (nis) d.silahQ = new Q4(-Mat.Sin(kt * Mat.DER / 2), 0, 0, Mat.Cos(kt * Mat.DER / 2)); V3 l = d.silahQ * (nis ? new V3(0, .214f, -.06f) : new V3(-.10f, .275f, -.16f)); kp = D(d.silahP + l); } }
            o.Append("{\"kisi\":["); foreach (var k in m.hepsi) if (du.ContainsKey(k) && k.hal != Hal.Aracta && k.hal != Hal.Kurtuldu && V3.Uzaklik(k.h.p, ben.h.p) < 70) { string md = Model(k), dk = k.tur == Tur.Terorist ? (k.gorunus == 0 ? "Terorist1" : "Terorist2") : k.tur == Tur.Rehine ? (k.gorunus == 0 ? "Rehine1" : "Rehine2") : md; kisiYaz(md, dk, md == "Gurbet" ? 1 : 0, k.h.p, k.h.yaw, du[k], k.silah, I.Say); } o.Append("],\"heli\":[");
            bool ilk = true; foreach (var u in m.ucus) if (m.sure < u.Sonu) { V3 p = u.Yer(m.sure, out float eg); float ge = m.sure - u.bas; if (!ilk) o.Append(','); ilk = false; o.Append($"{{\"p\":{P(p)},\"egim\":{F(eg)},\"yaw\":{F(u.yaw)},\"nokta\":{P(u.nokta)},\"zemin\":{F(h.ZeminY(u.nokta.x, u.nokta.z, 1.2f))},\"ip\":{(ge > Ucus.VARIS - .8f && m.sure < u.Bitis + .5f ? 1 : 0)}}}"); }
            o.Append("],\"ates\":["); ilk = true; foreach (var e in ates) { if (!ilk) o.Append(','); ilk = false; o.Append($"[{P(e.Item1)},{P(e.Item2)}]"); } o.Append("],\"yangin\":["); ilk = true; foreach (var n in h.noktalar) if (n.tur == 2) { if (!ilk) o.Append(','); ilk = false; o.Append(P(n.p)); }
            o.Append("],\"takim\":["); ilk = true; foreach (var k in m.asker) { if (!ilk) o.Append(','); ilk = false; o.Append($"{{\"ad\":\"{k.ad}\",\"p\":{P(k.h.p)},\"yaw\":{F(k.h.yaw)},\"can\":{F(k.can)},\"hal\":{(int)k.hal},\"boy\":{F(Kural.Boy(k.h.durus))}}}"); }
            o.Append($"],\"kam\":{{\"p\":{P(kp)},\"yaw\":{F(ky)},\"pitch\":{F(kt)},\"fov\":{F(fov)}}},\"arac\":{{\"p\":{P(m.arac.p)},\"yaw\":{F(m.arac.yaw)}}},\"kurtarma\":{P(m.kurtarma)},\"sure\":{F(m.sure)},\"dusman\":{m.Dusman},\"kurtulan\":{m.Kurtulan},\"oldurme\":{ben.oldurme},\"mermi\":{ben.mermi[0]},\"can\":{F(ben.can)},\"kask\":{F(ben.kask)},\"yelek\":{F(ben.yelek)},\"etki\":{F(ben.etkilesim)},\"nisan\":{(nis ? 1 : 0)},\"birinci\":{(bir ? 1 : 0)},\"bomba\":[{ben.bomba[0]},{ben.bomba[1]},{ben.bomba[2]}],\"hal\":{(int)ben.hal},\"durus\":{(int)ben.h.durus}}}"); File.WriteAllText(cik + "/" + hangi + ".json", o.ToString()); return 0;
        }
        static string Model(Kisi k) => k.tur == Tur.Terorist ? "Terorist" : k.tur == Tur.Rehine ? (k.gorunus == 0 ? "Gurbet" : "Ali") : k.gorunus == 0 ? "Ali" : "Gurbet";
    }
}
