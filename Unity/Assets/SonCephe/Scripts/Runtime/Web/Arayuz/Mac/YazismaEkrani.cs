using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Maç içi yazışmanın verisi (web/oyunyaz.js): takım yazıları, bu maçtan önceki özel iletilerin gizlenmesi, okunmamış sayısı, beni izleyen arkadaşlar.</summary>
    public sealed class MacYazismasi
    {
        public struct Satir { public int kisi, no; public string ad, metin; }
        public readonly List<Satir> takim = new List<Satir>(); public int yeni; public string[] izleyen = Array.Empty<string>(); long onceki = -1; readonly Dictionary<string, long> gorulen = new Dictionary<string, long>(); static readonly List<SohbetIletisi> Bos = new List<SohbetIletisi>(); readonly AgIstemci a; public int surum;
        public MacYazismasi(AgIstemci istemci) { a = istemci; onceki = Hepsi(); }
        static long Son(List<SohbetIletisi> l) { long t = 0; foreach (var m in l) if (m.No > t) t = m.No; return t; }
        long Hepsi() { if (a == null || !a.Sohbet.Hazir) return -1; long t = 0; foreach (var o in a.Sohbet.Ozel.Values) t = Math.Max(t, Son(o.Iletiler)); return t; }
        /// <summary>Bu maçta gelen özel iletiler.</summary>
        public List<SohbetIletisi> Macta(string gid) { if (onceki < 0) onceki = Hepsi(); if (a == null || onceki < 0 || !a.Sohbet.Ozel.TryGetValue(gid, out var o)) return Bos; return o.Iletiler.FindAll(m => m.No > onceki); }
        public int Okunmadi(string gid) { if (a == null || !a.Sohbet.Ozel.TryGetValue(gid, out var o) || o.Okunmamis == 0) return 0; gorulen.TryGetValue(gid, out long g); int n = 0; foreach (var m in Macta(gid)) if (m.Gonderen == gid && m.No > g) n++; return Math.Min(o.Okunmamis, n); }
        public int OzelYeni() { int t = 0; if (a != null) foreach (var g in a.Sohbet.Ozel.Keys) if (a.Arkadaslar.Arkadas(g)) t += Okunmadi(g); return t; }
        public void Okundu(string gid) { int n = Okunmadi(gid); if (a != null && a.Sohbet.Ozel.TryGetValue(gid, out var o) && n == o.Okunmamis) { a.Sohbet.KanalAc(gid); a.Sohbet.KanalKapat(); } gorulen[gid] = Son(Macta(gid)); }
        /// <summary>Bu maçta özelden yazışılan arkadaşlar: okunmamışlar önce, sonra en yeni.</summary>
        public List<string> Ozeller(string acik)
        {
            var L = new List<string>(); if (a == null) return L; foreach (var g in a.Arkadaslar.Liste.Keys) if (g == acik || Macta(g).Count > 0) L.Add(g); double Z(string g) { var m = Macta(g); return m.Count > 0 ? m[m.Count - 1].Zaman : 0; }
            L.Sort((x, y) => { int k = (Okunmadi(y) > 0 ? 1 : 0) - (Okunmadi(x) > 0 ? 1 : 0); return k != 0 ? k : Z(y).CompareTo(Z(x)); }); if (L.Count > 12) L.RemoveRange(12, L.Count - 12); return L;
        }
        public string Ad(string gid) { if (a == null) return "Oyuncu"; var k = a.Arkadaslar.Kisi(gid); if (k != null && k.Ad.Length > 0) return k.Ad; return a.Arkadaslar.Liste.TryGetValue(gid, out var s) && !string.IsNullOrEmpty(s) ? s : "Oyuncu"; }
        public List<string> Izleyenler() { var L = new List<string>(); if (a != null) foreach (var g in izleyen) if (a.Arkadaslar.Arkadas(g)) L.Add(g); return L; }
        public void Gelen(Satir s, bool benden, bool gorunuyor) { takim.Add(s); if (takim.Count > 50) takim.RemoveAt(0); if (!benden && !gorunuyor) yeni++; surum++; }
    }

    /// <summary>Yazışma penceresi (#yazP): takım, özel iletiler, beni izleyenler. Klavye yalnız yazı satırına dokununca açılır.</summary>
    public sealed class YazismaEkrani : HudEkrani
    {
        public override int Kat => -3; int sek; string kanal; string yazi = ""; public MacYazismasi V => H.Yazisma; string kartGid; OyuncuKarti kart; string kartHata; int surum = -1;
        /* hazir: hazır sözler açık · kisa: düğme basılı tutularak açıldı, söz seçilince kapanır */ public bool hazir, kisa; public YazismaEkrani() { } public YazismaEkrani(string gid) { sek = 1; kanal = gid; }
        public bool TakimGorunuyor => sek == 0;
        public override void Acildi() { if (H.Istemci != null) H.Istemci.Sohbet.Degisti += Yenile; } public override void Kapandi() { if (H.Istemci != null) H.Istemci.Sohbet.Degisti -= Yenile; }
        public override void Geri() { if (kanal != null) Gec(1, null); else Kapat(); }
        void Gec(int s, string k) { sek = s; kanal = k; kartGid = null; yazi = ""; Yenile(); }
        static int Sayi(string g) { int t = 0; int b = Math.Max(0, g.Length - 4); for (int i = b; i < g.Length; i++) if (g[i] >= '0' && g[i] <= '9') t = t * 10 + g[i] - '0'; return t; }
        /// <summary>Kişinin renkli baş harfi (hsl(numara·47, 42%, 40%)).</summary>
        public static Dugum Simge(string gid, string ad, float b = 26)
        {
            float h = Sayi(gid) * 47 % 360 / 60f, l = .4f, c = (1 - Math.Abs(2 * l - 1)) * .42f, x = c * (1 - Math.Abs(h % 2 - 1)), m = l - c / 2, r = 0, g = 0, bb = 0; if (h < 1) { r = c; g = x; } else if (h < 2) { r = x; g = c; } else if (h < 3) { g = c; bb = x; } else if (h < 4) { g = x; bb = c; } else if (h < 5) { r = x; bb = c; } else { r = c; bb = x; } int K(float v) => (int)Math.Round((v + m) * 255);
            string hf = string.IsNullOrEmpty(ad) ? "?" : Kit.Buyuk(ad.Substring(0, 1)); return Dugum.Satir(Dugum.Yaz(hf, b * .54f, Tip.C7, "#fff").Lh(1)).Ortala().Kare(b).Kucul(0).Kose(b / 2).Zemin("rgb(" + K(r) + "," + K(g) + "," + K(bb) + ")").Golge("inset 0 0 0 1.5px rgba(255,255,255,.4)");
        }
        static Dugum Rozet(int n) => n <= 0 ? null : Dugum.Yaz(Sayilar.Al(Math.Min(99, n)), 11, Tip.C7, "#fff").Tek().YOrta().Lh(15 / 11f).EnAz(15).Ic(0, 3).Kose(8).Zemin("#e2483a");
        static Dugum Bos(string t) => Dugum.Yaz(t, 14, Tip.C6, "#a9b5be").Ic(12);
        static Dugum Cizgi(Dugum d) => d.KenarU(1, "rgba(255,255,255,.07)");

        public override Dugum Ciz()
        {
            surum = V.surum; if (sek == 0) V.yeni = 0; else if (sek == 1 && kanal != null) V.Okundu(kanal); float w = 252, h = Math.Min(264, H.Y.Boy - 12); var p = new Dugum().Mutlak(6 + H.Y.GU, 160 + H.Y.GR).En(w).Boy(h).Zemin("rgba(18,25,33,.93)").Tikla(() => { }, true);
            var nav = Dugum.Sutun().Mutlak(0, float.NaN, 38, 0).En(46).Zemin("rgba(40,52,64,.55)"); int[] say = { V.yeni, V.OzelYeni(), V.Izleyenler().Count }; for (int i = 0; i < 3; i++) { int s = i; bool on = sek == i; nav.Ekle(Dugum.Satir(Dugum.Sim("yz_s" + i, 25, on ? "#14181c" : "#8fa0ad")).Ortala().Esne().Zemin(on ? "linear-gradient(90deg,#fffaf0 0px,#fffaf0 4px,#efd596 4px,#c99d4c)" : null).Tikla(() => Gec(s, null)).Ad("yzSek" + i).Ekle(Rozet(say[i])?.Mutlak(6, 4))); }
            bool hz = hazir && sek == 0; float hb = hz ? 4 * 31 + 9 : 0; var L = Dugum.Sutun().Mutlak(0, 0, 38 + hb, 46).Kaydir("yz" + sek + kanal); Govde(L); if (sek == 0 || kanal != null) kayma["yz" + sek + kanal] = 1e6f;
            bool oz = sek == 1, kapali = oz && kanal == null; var f = Dugum.Satir(Dugum.Satir(Dugum.Yaz(oz ? "Özel" : "Takım", 14, Tip.C7, "#f1f4f6").Tek()).Ortala().En(46).Kucul(0).Zemin("rgba(255,255,255,.09)"), kapali ? Dugum.Yaz("Önce bir kişi seç", 16, Tip.C6, "#8c98a2").Tek().Esne().Ic(9, 10) : Kit.Alan("yazi", yazi, "Yazmak için dokun", v => { bool on = v.Trim().Length > 0; bool eski = yazi.Trim().Length > 0; yazi = v; if (on != eski) Yenile(); }, 120, GirisTuru.Yazi, _ => Gonder()).Esne().Zemin(null).Kenar(0, "#000").Ic(0, 10),
                yazi.Trim().Length > 0 ? Dugum.Satir(Dugum.Sim("yz_yolla", 21, "#ffcf57")).Ortala().En(42).Kucul(0).Tikla(Gonder).Ad("yzY") : sek == 0 ? Dugum.Satir(Dugum.Yaz("Hazır", 13, Tip.C7, hazir ? "#14181c" : "#ffcf57").Tek()).Ortala().En(46).Kucul(0).Zemin(hazir ? "#e5bd6c" : "rgba(255,207,87,.12)").Tikla(() => { hazir = !hazir; Yenile(); }).Ad("yzHz") : null).Mutlak(float.NaN, 0, 0, 0).Boy(38).Zemin("rgba(9,13,17,.75)");
            p.Ekle(nav, L, hz ? Hazirlar(hb) : null, f, Dugum.Satir(Dugum.Sim("carpi", 18)).Ortala().Mutlak(92, float.NaN, float.NaN, w + 8).Kare(40).Kose(20).Zemin("rgba(20,26,32,.82)").Tikla(Kapat).Ad("yzX")); if (sek == 2 && kartGid != null) p.Ekle(KisiKarti.Ciz(kart, kartHata).Mutlak(140, float.NaN, float.NaN, w + 8).Tikla(() => { kartGid = null; Yenile(); })); return Yuzey(p);
        }
        Dugum Hazirlar(float b)
        {
            var g = new Dugum().Izgara(2).Bosluk(4).Mutlak(float.NaN, 0, 38, 46).Boy(b).Ic(5, 6).Zemin("rgba(9,13,17,.55)").KenarU(1, "rgba(255,255,255,.1)"); var S = MacHud.HazirSozler;
            for (int i = 0; i < S.Length; i++) { int n = i; g.Ekle(Dugum.Satir(Dugum.Yaz(S[i], 14, Tip.C7, "#f1f4f6").Tek()).Ortala().Boy(27).Kose(2).Zemin("rgba(255,255,255,.1)").Tikla(() => { if (H.HazirYolla(n) && kisa) Kapat(); }).Ad("yzH" + i)); } return g;
        }
        void Govde(Dugum L)
        {
            if (sek == 0) { if (V.takim.Count == 0) L.Ekle(Bos("Bu maçta henüz yazılan yok. Yazdığını yalnız takım arkadaşların görür.")); for (int i = 0; i < V.takim.Count; i++) { var m = V.takim[i]; var d = Dugum.Yaz(15, Tip.C6, "#f1f4f6", new Parca { yazi = "(" + (m.no > 0 ? m.no + " · " : "") + m.ad + ") ", renkli = true, renk = m.no > 0 ? HaritaCizimi.TakimRengi(m.no) : (Renk)"#ffd777", tipli = true, tip = Tip.C7 }, Dugum.P(m.metin)).Ic(8, 12); L.Ekle(i > 0 ? Cizgi(d) : d); } return; }
            if (sek == 2) { var I = V.Izleyenler(); if (I.Count == 0) L.Ekle(Bos("Şu an seni izleyen arkadaşın yok.")); foreach (var g in I) { string gid = g; var k = H.Istemci.Arkadaslar.Kisi(g); L.Ekle(Kisi(Oge.Avatar(34, "", g, V.Ad(g), k != null ? k.Cerceve : ""), V.Ad(g), "Seni izliyor", 0).Tikla(() => KartAc(gid))); } return; }
            if (kanal == null) { var O = V.Ozeller(null); if (O.Count == 0) L.Ekle(Bos("Bu maçta özelden yazan arkadaşın yok.")); foreach (var g in O) { string gid = g; var M = V.Macta(g); string son = M.Count == 0 ? "" : (M[M.Count - 1].Gonderen != g ? "Sen: " : "") + M[M.Count - 1].Metin; L.Ekle(Kisi(Simge(g, V.Ad(g)), V.Ad(g), son, V.Okunmadi(g)).Tikla(() => Gec(1, gid))); } return; }
            L.Ekle(Dugum.Satir(Dugum.Sim("ok_sag", 16, "#f1f4f6").Don(180), Simge(kanal, V.Ad(kanal)), Dugum.Yaz(V.Ad(kanal), 15, Tip.C7, "#f1f4f6").Tek().Esne()).Diz(Hiza.Orta).Bosluk(9).Boy(38).Kucul(0).Ic(0, 11, 0, 7).Zemin("#1d2832").Tikla(() => Gec(1, null)).Ad("yzG")); var T = V.Macta(kanal); if (T.Count == 0) L.Ekle(Bos("Bu yazışmayı yalnız ikiniz görürsünüz."));
            for (int i = Math.Max(0, T.Count - 40); i < T.Count; i++) L.Ekle(Cizgi(Dugum.Yaz(15, Tip.C6, "#f1f4f6", Dugum.P("(" + (T[i].Gonderen != kanal ? "Sen" : V.Ad(kanal)) + ") ", "#e3b8ff", 0, Tip.C7), Dugum.P(T[i].Metin)).Ic(8, 12)));
        }
        static Dugum Kisi(Dugum simge, string ad, string alt, int n) => Dugum.Satir(simge, Dugum.Sutun(Dugum.Yaz(ad, 15, Tip.C7, "#f1f4f6").Tek().Lh(1.2f), string.IsNullOrEmpty(alt) ? null : Dugum.Yaz(alt, 13, Tip.C6, "#a9b5be").Tek().Lh(1.2f)).Esne().EnAz(0), Rozet(n)).Diz(Hiza.Orta).Bosluk(9).BoyAz(46).Kucul(0).Ic(4, 8, 4, 11).KenarA(1, "rgba(255,255,255,.07)");
        void KartAc(string g) { if (kartGid == g) { kartGid = null; Yenile(); return; } kartGid = g; kart = null; kartHata = null; Yenile(); Is(async () => { var k = await H.Istemci.Istatistik.Kart(g); if (kartGid == g) { kart = k; Yenile(); } }, h => { if (kartGid == g) { kartHata = h; Yenile(); } }); }
        void Gonder()
        {
            string t = string.Join(" ", yazi.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)); if (t.Length == 0) return; if (sek == 1) { if (kanal == null) return; string g = kanal, m = t; yazi = ""; Yenile(); Is(() => H.Istemci.Sohbet.OzelYaz(g, m), h => { H.Y.Uyari(h); if (yazi.Length == 0) { yazi = m; Yenile(); } }); return; }
            if (!H.TakimaYazilir) { H.Mesaj("Takım mesajı maçta çalışır", 1.8f); return; } H.M.YaziYaz(t); yazi = ""; if (sek != 0) sek = 0; Yenile();
        }
        public override void Kare(float dt) { if (H.MacBitti) { Kapat(); return; } if (surum != V.surum) { surum = V.surum; Yenile(); } }
    }

    /// <summary>Küçük kare oyuncu kartı (.kkK, web/rutbe.js oyunKarti): ad, kademe, K/D ve maçlar.</summary>
    public static class KisiKarti
    {
        public static Dugum Ciz(OyuncuKarti k, string hata)
        {
            var d = Dugum.Sutun().Kare(150).Ic(8, 9).Kose(4).Kenar(1, "rgba(255,207,87,.45)").Zemin("linear-gradient(160deg,rgba(38,45,52,.97),rgba(12,15,18,.97))").Dagit(Dagit.Arasi).Kirp().Ad("kkK"); if (k == null) return d.Ekle(Dugum.Yaz(hata ?? "Kart açılıyor…", 12, Tip.C6, "#aeb6bd"));
            Dugum I(string ad, string v) => Dugum.Sutun(Dugum.Yaz(ad, 11, Tip.C6, "#aeb6bd").Tek().Lh(13 / 11f), Dugum.Yaz(v, 15, Tip.C7, "#f1f4f6").Tek().Lh(16 / 15f)); var i = new Dugum().Izgara(2).Bosluk(8, 4).Ic(5, 0, 0, 0).KenarU(1, "rgba(255,255,255,.12)");
            if (k.Gizli) i.Ekle(I("İstatistik", "Gizli")); else i.Ekle(I("K/D", k.Kd.ToString("0.00", Kit.Tr)), I("Maç", Kit.Sayi(k.Mac)), I("Galibiyet", Kit.Sayi(k.Galibiyet)), I("Etkisiz", Kit.Sayi(k.Oldurme)));
            return d.Ekle(Dugum.Satir(Oge.Avatar(34, "", k.Kisi.Gid, k.Kisi.Ad, k.Kisi.Cerceve), Dugum.Sutun(Dugum.Satir(Oge.Bayrak(k.Kisi.Ulke, 9), Dugum.Yaz(k.Kisi.Ad, 14, Tip.C7, "#f1f4f6").Tek().Lh(17 / 14f).Esne().EnAz(0)).Diz(Hiza.Orta).Bosluk(4), Dugum.Yaz("Seviye " + k.Kisi.Seviye, 11, Tip.C6, "#aeb6bd").Tek().Lh(13 / 11f)).Esne().EnAz(0), Oge.Rozet(k.Kademe, 30, false)).Diz(Hiza.Orta).Bosluk(6), Dugum.Yaz(Kademe.Ad(k.Kademe), 14, Tip.C7, "#ffcf57").Tek().Lh(16 / 14f), i);
        }
    }
}
