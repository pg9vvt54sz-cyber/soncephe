// Lobinin 3B sahnesinin motor bağımsız kısmı: kişilerin yeri kameraya yansıtılınca web'deki ekran yerine düşüyor mu, Fatih girişinin yolu ve kuralı, hareket kliplerinin varlığı.
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Text; using System.Threading.Tasks; using SonCephe.Web.Arayuz.Sahneler;

static partial class ArayuzTesti
{
    static Task Bolum_sahne()
    {
        foreach (var (W, H) in new[] { (844f, 390f), (667f, 375f), (1024f, 768f), (932f, 430f) }) for (int n = 1; n <= 4; n++)
            {
                var d = new LobiDuzen { W = W, H = H, Kisi = n }; var b = d.Lobi; var k = d.KameraYeri(b); d.Yansit(k, 0, 0, 0, out float ax, out float ay); d.Yansit(k, 0, d.Boy, 0, out _, out float by); bool ok = Math.Abs(ax / W - b.cx) < .002 && Math.Abs(ay / H - b.alt) < .002 && Math.Abs(by / H - b.ust) < .002;
                float once = -1; for (int i = 0; i < n; i++) { var y = d.Diz(i); d.Yansit(k, y.x, d.Boy, y.z, out float ex, out float ey); ok &= ex > W * .1f && ex < W * .95f && ex > once && ey > 0; once = ex; } D($"{W}×{H}, {n} kişi: ayak ve baş yerinde, sıra soldan sağa", ok, $"{ax / W:0.000} {ay / H:0.000} {by / H:0.000} / {b.cx:0.000} {b.alt:0.000} {b.ust:0.000}");
            }
        FatihYolu.Yer(0, .3f, 1, .2f, out float x, out float z, out _); D("giriş 7 m geriden başlar", Math.Abs(z - (1 - FatihYolu.Uzak)) < .001f, z); FatihYolu.Yer(FatihYolu.Son, .3f, 1, .2f, out x, out z, out float yon); D("giriş yerinde biter", Math.Abs(x - .3f) < .001f && Math.Abs(z - 1) < .001f && Math.Abs(yon - .2f) < .001f, x + " " + z + " " + yon);
        float ox = 0, oz = 0, en = 0; for (float t = 0; t <= FatihYolu.Son; t += 1 / 60f) { FatihYolu.Yer(t, .3f, 1, 0, out x, out z, out _); if (t > 0) en = Math.Max(en, (float)Math.Sqrt((x - ox) * (x - ox) + (z - oz) * (z - oz))); ox = x; oz = z; } D("yolda sıçrama yok", en < .15f, en);
        var F = new FatihKurali(); var var_ = new HashSet<string>(); F.Liste("oda", true, 5, var_.Contains, 100); D("sonradan gelen Fatih gösterilir", F.Geldi("a", 100, false, true, 105)); D("ikinci kez gösterilmez", !F.Geldi("a", 100, false, true, 106)); D("Fatih olmayan gösterilmez", !F.Geldi("b", 9, false, true, 106)); D("yeniden bağlanan gösterilmez", !F.Geldi("c", 100, true, true, 106));
        D("kendi girişim bir kez", F.Kendim(100, true) && !F.Kendim(100, true)); var G = new FatihKurali(); G.Liste("oda", false, 5, var_.Contains, 100); D("ben girdiğimde orada olan gösterilmez", !G.Geldi("a", 100, false, false, 101) && G.Geldi("d", 100, false, false, 110));
        var eksik = new List<string>(); foreach (var q in LobiKlipleri.Durumlar) { string f = kok + "/Assets/SonCephe/Art/Web/Klip/" + q[1] + ".glb"; if (!File.Exists(f)) { eksik.Add(q[1]); continue; } var u = File.ReadAllBytes(f); string j = Encoding.UTF8.GetString(u, 20, BitConverter.ToInt32(u, 12)); if (!j.Contains("\"name\":\"" + q[2] + "\"")) eksik.Add(q[1] + "[" + q[2] + "]"); } D("lobi kliplerinin hepsi dosyalarda", eksik.Count == 0, string.Join(", ", eksik));
        D("jestler bilinen klipler", Enumerable.Range(0, 13).All(i => !LobiKlipleri.Jest(i, out string ad, out _) || LobiKlipleri.Durumlar.Any(q => q[0] == ad))); return Task.CompletedTask;
    }
}
