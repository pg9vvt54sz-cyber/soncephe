// Sesli konuşmanın sınaması: gerçek geliştirme sunucusu jetonları üretir (sunucu/sesoda.js), odayı aşağıdaki sahte LiveKit odası oynar. Gerçek LiveKit sunucusu ve SDK burada YOKTUR.
//   ag_testi.sh ses
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using SonCephe.Web;
using SonCephe.Web.Ag;
using UnityEngine;
using static T;

/// <summary>Bellekte bir LiveKit: aynı odadakiler birbirinin yayınını görür. Jeton gerçek sunucunun imzasıyla doğrulanır.</summary>
sealed class SahteOda : ISesOda
{
    public static readonly List<SahteOda> hepsi = new List<SahteOda>(); public static bool Kapali; public static int Deneme;
    public string Oda, Kim; public bool Bag, Sustu; public SesKanali? Yayin; public int YayinN, SusN; public JsonDeger Video; readonly List<SesYayini> l = new List<SesYayini>(); public readonly Dictionary<string, float> Duzey = new Dictionary<string, float>();
    public bool Bagli => Bag; public event Action<SesOdaSonu> Kapandi; public IReadOnlyList<SesYayini> Yayinlar { get { Esle(); return l; } }
    void Esle()
    {
        var o = hepsi.Where(x => x != this && x.Bag && x.Oda == Oda && x.Yayin != null).ToList(); l.RemoveAll(y => !o.Any(x => x.Kim == y.Gid && x.Yayin == y.Kanal));
        foreach (var x in o) { var y = l.Find(q => q.Gid == x.Kim); if (y == null) l.Add(y = new SesYayini { Gid = x.Kim, Kanal = x.Yayin.Value }); y.Sessiz = x.Sustu; }
    }
    static byte[] B64(string s) { s = s.Replace('-', '+').Replace('_', '/'); return Convert.FromBase64String(s.PadRight((s.Length + 3) / 4 * 4, '=')); }
    public async Task Baglan(string adres, string jeton)
    {
        Deneme++; await Task.Yield(); if (Kapali) throw new Exception("sınama: LiveKit kapalı"); var p = jeton.Split('.'); using var h = new HMACSHA256(Encoding.UTF8.GetBytes("sinama-gizli-anahtar-0123456789abcdef"));
        if (!h.ComputeHash(Encoding.UTF8.GetBytes(p[0] + "." + p[1])).SequenceEqual(B64(p[2]))) throw new Exception("jeton imzası yanlış"); var j = JsonBelge.Coz(Encoding.UTF8.GetString(B64(p[1]))).Kok; if (j["exp"].Uzun() < DateTimeOffset.UtcNow.ToUnixTimeSeconds()) throw new Exception("jeton eski");
        Kim = j["sub"].Metin(); Oda = j["video"]["room"].Metin(); Video = j["video"]; Bag = true; hepsi.Add(this);
    }
    public void Kapat() { Bag = false; Yayin = null; hepsi.Remove(this); }
    public void Bitir(SesOdaSonu s) { Bag = false; Yayin = null; hepsi.Remove(this); Kapandi?.Invoke(s); }
    public void Dinle(SesYayini y, bool abone, float duzey) { y.Abone = abone; Duzey[y.Gid] = abone ? duzey : 0; }
    public Task Yayinla(SesKanali? k, float d) { Yayin = k; YayinN++; return Task.CompletedTask; }
    public void Sus(bool b) { if (Sustu != b) SusN++; Sustu = b; }
    public void Konusanlar(HashSet<string> s) { foreach (var x in hepsi) if (x.Bag && x.Oda == Oda && x.Yayin != null && !x.Sustu) s.Add(x.Kim); }
    public static SahteOda Bul(string gid, char tur) => hepsi.Find(x => x.Kim == gid && x.Bag && (tur == 't' ? x.Oda[0] == 'p' || x.Oda.Contains("-t") : x.Oda[0] == 'm' && !x.Oda.Contains("-t")));
}

static class SesTesti
{
    static int Main(string[] a) => Kos(a, Hepsi, 100);
    static float Duyar(Oyuncu kim, Oyuncu kimi, char tur) { var o = SahteOda.Bul(kim.Gid, tur); return o != null && o.Duzey.TryGetValue(kimi.Gid, out float v) ? v : 0; }
    static readonly float[] ton = Enumerable.Range(0, SesKodek.Parca).Select(i => .4f * MathF.Sin(i * .25f)).ToArray();
    /// <summary>Aktarmadan konuşur; karşıya ulaşan örnek var mı.</summary>
    static async Task<bool> Aktar(SahteSes a, SahteSes b) { b.Kuyruk = null; for (int i = 0; i < 25; i++) { a.Parca?.Invoke((float[])ton.Clone()); await Uyu(40); } return b.Kuyruk != null; }

    static async Task Hepsi(string[] a)
    {
        SesKonusma.OdaKur = () => new SahteOda(); var A = await Kisi("SesA"); var B = await Kisi("SesB"); var C = await Kisi("SesC"); var D4 = await Kisi("SesD"); var L = new[] { A, B, C, D4 }; var s = new Dictionary<Oyuncu, SahteSes>(); foreach (var o in L) { s[o] = new SahteSes(); o.C.Ses.Aygit = s[o]; }
        var SA = A.C.Ses; var SB = B.C.Ses; var SC_ = C.C.Ses;

        bolum = "ses lobi/ "; await Uyu(800); D("tek başına: oda açılmaz", SahteOda.hepsi.Count == 0 && SA.Durum == SesDurumu.Kapali); s[A].Izin = false; D("izin verilmezse mikrofon açılmaz", !await SA.MikrofonAc() && !SA.MikrofonAcik && SA.Hata.Contains("izni"), SA.Hata); s[A].Izin = true;
        D("takımsızken açılan mikrofon bekler", await SA.MikrofonAc() && SA.MikrofonAcik && s[A].AcN == 0 && !SA.Konusabilir);
        await Takim(A, B, "canakkale", "ikili"); D("takım kurulunca iki istemci aynı takım odasında", await Bekle(() => SahteOda.Bul(A.Gid, 't') != null && SahteOda.Bul(B.Gid, 't') != null, 6000) && SahteOda.Bul(A.Gid, 't').Oda == SahteOda.Bul(B.Gid, 't').Oda, SahteOda.Bul(A.Gid, 't')?.Oda);
        var ot = SahteOda.Bul(A.Gid, 't'); if (ot == null) return; D("jeton yalnız mikrofon yayınına izin verir", ot.Video["roomJoin"].Evet && ot.Video["canPublish"].Evet && ot.Video["canPublishSources"][0].Metin() == "microphone" && !ot.Video["canPublishData"].Evet && ot.Kim == A.Gid);
        D("bekleyen mikrofon kendiliğinden yayımlanır, arkadaş duyar", await Bekle(() => ot.Yayin == SesKanali.Takim && Duyar(B, A, 't') == 1, 4000)); D("konuşan görünür", await Bekle(() => SB.Konusuyor(A.Gid), 2000));

        bolum = "ses ayar/ "; SB.Sustur(A.Gid, true); D("kişi susturma: abonelik biter", await Bekle(() => Duyar(B, A, 't') == 0, 2000) && SB.Susturuldu(A.Gid)); SB.Sustur(A.Gid, false); SB.KisiDuzeyi(A.Gid, .4f); SB.Duzey = .5f; D("kişi ve genel düzey çarpılır", await Bekle(() => Mathf.Abs(Duyar(B, A, 't') - .2f) < .001f, 2000), Duyar(B, A, 't')); SB.KisiDuzeyi(A.Gid, 1); SB.Duzey = 1;
        SB.Hoparlor = false; D("hoparlör kapalı: ses yok", await Bekle(() => Duyar(B, A, 't') == 0, 2000)); SB.Hoparlor = true; await Bekle(() => Duyar(B, A, 't') == 1, 2000);
        int yn = ot.YayinN; SA.MikrofonKapat(); D("sessize alma: yayın durur, mikrofon bırakılır", ot.Yayin == null); SA.BasKonusKipi = true; await SA.MikrofonAc(); D("bas-konuş: basılmadan susar", ot.Yayin == SesKanali.Takim && ot.Sustu && !SA.Konusabilir); yn = ot.YayinN; for (int i = 0; i < 3; i++) { SA.Bas(true); bool k = !ot.Sustu && SA.Konusabilir; SA.Bas(false); if (!k || !ot.Sustu) yn = -1; } D("bas-konuş: 3 basış, yayın yeniden açılmaz", yn == ot.YayinN); SA.BasKonusKipi = false; await SA.MikrofonAc();

        bolum = "ses arka/ "; A.C.Odak(false); D("arka planda mikrofon hemen bırakılır", ot.Yayin == null && SA.MikrofonAcik && ot.Bag); await Uyu(500); A.C.Odak(true); D("önce dönünce sürer", ot.Yayin == SesKanali.Takim);

        bolum = "ses kopma/ "; int dn = SahteOda.Deneme; ot.Bitir(SesOdaSonu.Koptu); double t0 = AgSaat.Ms; D("oda koptu: yeni jetonla yeniden bağlanır, yayın sürer", await Bekle(() => (ot = SahteOda.Bul(A.Gid, 't')) != null && ot.Yayin == SesKanali.Takim, 6000), $"{(AgSaat.Ms - t0) / 1000:0.0} sn");
        SahteOda.Kapali = true; ot.Bitir(SesOdaSonu.Koptu); SahteOda.Bul(B.Gid, 't').Bitir(SesOdaSonu.Koptu); await SB.MikrofonAc(); t0 = AgSaat.Ms; D("ses sunucusu yok: takım aktarmaya düşer", await Bekle(() => SA.Yedekte && SB.Yedekte, 45000) && SA.Durum == SesDurumu.Bagli && SA.Hata == "", $"{(AgSaat.Ms - t0) / 1000:0.0} sn, {SahteOda.Deneme - dn} deneme"); D("aktarmayla iki yönde ses", await Aktar(s[A], s[B]) && await Aktar(s[B], s[A]));
        SahteOda.Kapali = false; D("ses sunucusu gelince odaya döner, aktarma mikrofonu kapanır", await Bekle(() => !SA.Yedekte && !SB.Yedekte && SahteOda.Bul(A.Gid, 't')?.Yayin == SesKanali.Takim, 15000) && s[A].Parca == null);
        SB.MikrofonKapat(); SahteOda.Bul(B.Gid, 't').Bitir(SesOdaSonu.BaskaCihaz); D("başka cihazda açıldı: yeniden bağlanmaz, nedeni yazar", SB.Hata.Contains("başka bir cihazda") && !await Bekle(() => SahteOda.Bul(B.Gid, 't') != null, 3000), SB.Hata); SB.OdalariYenile(); SB.TakimAc(true); await Bekle(() => SahteOda.Bul(B.Gid, 't') != null, 5000);
        SesKonusma.OdaKur = null; D4.C.Ses.OdalariYenile();
        B.C.Lobi.TakimdanAyril(); D("takım dağılınca odalar kapanır, mikrofon beklemeye geçer", await Bekle(() => SahteOda.hepsi.Count == 0, 6000) && SA.MikrofonAcik);

        // maç: A + D4 takım 0 (D4'te LiveKit paketi yok), B + C takım 1
        bolum = "ses maç/ "; await OdaMaci("canakkale", "ikili", false, (A, 0), (D4, 0), (B, 1), (C, 1)); SesKonusma.OdaKur = null; await Dogdur(A, B, C, D4); await Uyu(100);
        // paketi olmayan istemci: önce hepsi paketsiz bağlanır, sonra A, B, C'ye paket verilir
        D("LiveKit paketi yok: hemen aktarmaya düşer", await Bekle(() => D4.C.Ses.Yedekte && SA.Yedekte, 8000) && SahteOda.hepsi.Count == 0); await D4.C.Ses.MikrofonAc(); D("paketsiz iki arkadaş aktarmayla konuşur", await Aktar(s[D4], s[A])); s[B].Kuyruk = null; await Aktar(s[D4], s[A]); D("aktarma karşı takıma gitmez", s[B].Kuyruk == null);
        SesKonusma.OdaKur = () => new SahteOda(); foreach (var o in new[] { A, B, C }) o.C.Ses.OdalariYenile(); D("maçta takım ve maç odası", await Bekle(() => new[] { A, B, C }.All(o => SahteOda.Bul(o.Gid, 't') != null && SahteOda.Bul(o.Gid, 'm') != null), 8000), string.Join(" ", SahteOda.hepsi.Select(x => x.Oda).Distinct())); if (SahteOda.Bul(A.Gid, 'm') == null) return;
        D("karşı takımın takım odası ayrı", SahteOda.Bul(A.Gid, 't').Oda != SahteOda.Bul(B.Gid, 't').Oda && SahteOda.Bul(B.Gid, 't').Oda == SahteOda.Bul(C.Gid, 't').Oda); await Aktar(s[D4], s[A]); D("LiveKit'teki arkadaş paketsiz olanı aktarmadan duyar", SA.Konusuyor(D4.Gid) && !SA.Yedekte);
        D("takım kanalı düşmana gitmez", await Bekle(() => SahteOda.Bul(A.Gid, 't').Yayin == SesKanali.Takim, 3000) && SahteOda.Bul(A.Gid, 'm').Yayin == null && Duyar(B, A, 'm') == 0); D("takım satırında mikrofon işareti", await Bekle(() => D4.C.Mac.Uye(A.C.Mac.Ben)?.Mikrofon == true, 4000));
        SA.Kanal = SesKanali.Tumu; D("herkes kanalı: düşman tam duyar, takım odasına yayın kesilir", await Bekle(() => Duyar(B, A, 'm') == 1 && Duyar(C, A, 'm') == 1, 3000) && SahteOda.Bul(A.Gid, 't').Yayin == null); SB.HerkesiDuy = false; D("yalnız takımı dinle: düşman duyulmaz", await Bekle(() => Duyar(B, A, 'm') == 0, 2000)); SB.HerkesiDuy = true;
        SA.Kanal = SesKanali.Yakin; var y = await Denetim.Mac("acik", A.C.Mac.Baslangic.MacNo, "\"r\":3,\"egim\":2"); double x = y["x"].Sayi(), z = y["z"].Sayi(); await A.Koy(x, z); int iyi = 0, n = 0; string ek = ""; foreach (double m in new[] { 0, 3, 5, 10, 20, 30, 45, 57, 59, 61, 80 })
        {
            var w = WebKoordinat.Nokta(A.Yer); await B.Koy(x + m, z); await Uyu(1100); double g = Vector3.Distance(A.Yer, B.Yer); float bek = g >= 60 ? 0 : g <= 5 ? 1 : (float)Math.Pow((60 - g) / 55, 2), al = Duyar(B, A, 'm'); n++; if (Mathf.Abs(bek - al) < .02f) iyi++; else ek += $" {g:0.0} m: {al:0.00}/{bek:0.00}";
        }
        D("yakın kanal: düzey uzaklığa göre", iyi == n, $"{iyi}/{n}{ek}"); await B.Koy(x + 30, z); await Uyu(900); float d30 = Duyar(B, A, 'm'); D("yakın kanalda uzaktaki duymaz", d30 > .2f && Duyar(C, A, 'm') == 0, d30);
        A.C.Mac.DurumGonder(A.Durum()); A.Durak = MacYeri.Ucak; bool uc = await Bekle(() => SA.Ucakta, 3000); SA.Kanal = SesKanali.Tumu; A.Durak = MacYeri.Yer; D("uçakta seçilen kanal atlayınca eski haline döner", uc && await Bekle(() => !SA.Ucakta && SA.Kanal == SesKanali.Yakin, 3000), SA.Kanal); SA.Kanal = SesKanali.Tumu;
        await B.Ayar("\"hp\":1000,\"kor\":-1"); SahteOda.Bul(A.Gid, 'm').Bitir(SesOdaSonu.Cikarildi); D("odadan çıkarılan yeniden girmez", !await Bekle(() => SahteOda.Bul(A.Gid, 'm') != null, 3000)); SA.OdalariYenile();
        A.C.Odak(false); Not("arka planda 62 sn bekleniyor"); for (int i = 0; i < 62; i++) { await Uyu(1000); adim = "arka " + i; } A.C.Odak(true); D("bir dakikadan uzun arka plan: dönüşte mikrofon kapalı, dinleme sürer", !SA.MikrofonAcik && await Bekle(() => SahteOda.Bul(A.Gid, 't') != null, 5000));
        await Bitir(A, B, C, D4); D("maç bitince maç odası kapanır", await Bekle(() => !SahteOda.hepsi.Any(o => o.Oda[0] == 'm'), 6000), string.Join(" ", SahteOda.hepsi.Select(o => o.Oda))); A.C.Cikis(); await Uyu(300); D("çıkışta her şey kapanır", SahteOda.hepsi.All(o => o.Kim != A.Gid) && SA.Durum == SesDurumu.Kapali);
    }
}
