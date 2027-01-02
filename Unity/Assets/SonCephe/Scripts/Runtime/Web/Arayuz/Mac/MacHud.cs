using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using SonCephe.Web.Hareket;
using SonCephe.Web.Oyun;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Girişin çizilen hâli: MacArayuzu her karede KontrolMantigi ve DokunmaMotoru'ndan doldurur, HUD ekranları okur.</summary>
    public sealed class HudKontrol
    {
        /// <summary>Düğme şu an basılı mı (HudVeri kimliği).</summary>
        public Func<string, bool> basili = _ => false;
        public bool nisan, kos, fpp, goz, ates; public int durus, egil;
        /// <summary>Joystick: tutuk, itiliyor, depar, kilit · topuz: −1…1 · merkez: dairenin yer değiştirmesi (px).</summary>
        public bool tutuk, depar, kilit; public float topuzX, topuzY, merkezX, merkezY, yaricapOran = .4f;
    }

    /// <summary>Dünyadaki bir noktayı arayüz pikseline çevirir. false: arkada.</summary>
    public delegate bool EkranaCevir(Vector3 dunya, out float x, out float y);

    /// <summary>
    /// Maç içi arayüzün motordan bağımsız yöneticisi: okunan durumu (OyunDurumu, Mac, giriş) toplar, web'in body sınıflarına karşılık gelen kipleri çıkarır, maç ekranlarını açar ve karede bir kez günceller.
    /// Ekranlar değişme sıklığına göre ayrılmıştır; her birinin Canvas'ı kendinindir. Kare() yalnız değişen düğümü yazar, ağaç ancak kipi değişince yeniden kurulur.
    /// </summary>
    public sealed partial class MacHud
    {
        public readonly ArayuzYonetici Y; public readonly HudDuzeni Duzen; public readonly HudKontrol K = new HudKontrol(); public readonly MacYerel Yerel;
        public OyunDurumu D { get; private set; } public Mac M { get; private set; } public AgIstemci Istemci; public IOyunIslem Islem; public EkranaCevir Ekrana = (Vector3 v, out float x, out float y) => { x = y = 0; return false; };
        /// <summary>Kameranın yönü (Unity y açısı, derece), dikey görüş açısı ve yeri.</summary>
        public float KameraYon, KameraFov = 58; public Vector3 KameraYer;
        /// <summary>Maçın başından beri (sn).</summary>
        public float Zaman { get; private set; }
        readonly List<HudEkrani> L = new List<HudEkrani>(); public IReadOnlyList<HudEkrani> Ekranlar => L;
        /// <summary>Düğme düzenleyici açık.</summary>
        public bool Duzenleniyor { get; internal set; } /// <summary>Düzenleyicide yaya yerine araç düğmeleri var.</summary>
        public bool AracDuzenleniyor { get; internal set; } HudDuzeni _aracD; /// <summary>Araç düğmelerinin düzeni.</summary>
        public HudDuzeni AracDuzeni => Ayar != null ? Ayar.aracDuzen : _aracD ?? (_aracD = new HudDuzeni(AracOge.Ogeler, "arac"));
        /// <summary>Öldüm ya da ayrıldım: revir paneli, maç sonu, maç töreni açıkken HUD gizlenir.</summary>
        public bool Revirde, MacBitti;

        public MacHud(ArayuzYonetici y, HudDuzeni duzen) { Y = y; Duzen = duzen; Yerel = new MacYerel(y.Cihaz); }

        // ---------------------------------------------------------------- kipler (web: body.izle, ucus, aracta, a-sof, a-yol, havanda…)
        public bool Izle, Ucus, Ucakta, Aracta, Sofor, Yolcu, Hava, Jet, Kilitli, Siper, Top, Taramali, Havanda, Obuste, Arena, Ambar, Suda; public Elde Elindeki;
        public enum Elde : byte { Silah, Yumruk, Bicak, Bomba }

        public bool HaritaAcik { get; private set; }
        void KipBul()
        {
            HaritaAcik = Y.Bul<BuyukHaritaEkrani>() != null;
            var d = D; var a = d.arac; Izle = d.izliyor; Ucakta = d.atlayis.ucakta; Ucus = Ucakta || d.atlayis.dususte || d.atlayis.parasutte; Aracta = a.Acik; Sofor = Aracta && a.surucu; Yolcu = Aracta && !a.surucu; Hava = Aracta && a.hava; Jet = Aracta && a.jet;
            Kilitli = Aracta && a.kilitli; Siper = Aracta && a.siper; Top = d.top.var; Taramali = d.taramali.var; Havanda = d.havan.var; Obuste = d.havan.var && d.havan.obus; Suda = d.suda && !Aracta && !Ucus; Ambar = d.harita == "ambar"; Arena = Ambar || d.harita == "arena";
            Elindeki = d.secili == 4 || d.secili == 5 ? Elde.Bomba : d.secili == 3 ? Elde.Bicak : d.secili < 0 || !d.yuvalar[d.secili].Dolu ? Elde.Yumruk : Elde.Silah;
        }

        /// <summary>Düğme şu an görünür mü: index.html ve stillerdeki display kurallarının dokunmatik hâli. Oyuncunun gizlediği düğme burada sayılmaz (HudDuzeni).</summary>
        public bool Gorunur(string id)
        {
            if (AracDuzenleniyor) return id == "mm" || id == "compass"; if (Duzenleniyor) return id != "pick" && id != "bAct" && id != "bChute";
            if (MacBitti) return false; if (HaritaAcik && (id == "mm" || id == "compass" || id == "pauseBtn" || id == "bBil" || id == "pick")) return false; bool ust = id == "mm" || id == "pauseBtn" || id == "compass" || id == "bSpk" || id == "bMic";
            if (id == "compass") return !(D.nisan != null && D.nisan.Acik); if (ust) return true;
            if (id == "yazB" || id == "bBil") return !Ucus; if (Revirde || Izle) return false;
            if (id == "bChute") return !Arena && !Ucakta && Ucus && D.atlayis.acilabilir;
            if (id == "joy") return !Ucakta && (!Aracta || Sofor && (Hava || Surus != null && Surus.Bicim == Web.Surus.SurusBicimi.Cubuk)) && (!Havanda || !D.gemi.var || D.gemi.tur == 0) || Ucus && !Ucakta; if (Ucus) return false;
            if (id == "bIsr") return !Ambar && !Sofor && !Kilitli && !Havanda && D.sag && BakilanYer != null; if (id == "aGor") return Aracta && AracGorunumuVar; if (id == "bGoz") return !Havanda && !Aracta; if (id == "bElD") return !Aracta && !Havanda; if (id == "bAct") return EylemVar(true) != null; if (id == "bUse") return !Aracta && !Havanda && EylemVar(false) != null; if (id == "pick") return !Aracta && !Havanda && D.yakinda.Count > 0;
            if (Havanda) return id == "bFire" && !D.havan.AtesYok; bool tb = id[0] == 'b';
            if (id == "zmK") return D.buyutme.var && Elindeki == Elde.Silah; if (id == "bDur") return Ambar && Elindeki == Elde.Silah; if (id == "sMed") return !Arena;
            if (id == "bBag" && Arena && !Ambar) return false; if (id == "bAim" && Elindeki == Elde.Yumruk && !Top) return false;
            if (id == "bFire" && Top) return true; if (id == "bAim" && Top && Siper) return true;
            if (Sofor || Kilitli) return !(tb || id == "s1" || id == "s2" || id == "s3" || id == "sNade");
            if (Yolcu) { if (Taramali && id[0] == 's' && id.Length == 2) return false; return !(id == "bJump" || id == "bCrouch" || id == "bProne" || id == "bLeanL" || id == "bLeanR" || id == "bKnife" || id == "bCam" || id == "sNade" || id == "bKos"); }
            return true;
        }
        /// <summary>Alt çubuk (can, zırh, kask) görünür mü.</summary>
        public bool AltCubuk => !(Izle || Ucus || Havanda || Revirde || MacBitti);
        public bool AracGorunumuVar;

        /// <summary>kaldir: arkadaşı kaldır, topa geç gibi ortadaki düğme (bAct); öteki: kapı, bin (bUse).</summary>
        public EylemDugmesi? EylemVar(bool kaldir)
        {
            if (Havanda) { if (kaldir) for (int i = 0; i < D.eylemler.Count; i++) if (D.eylemler[i].id == Web.Surus.AgirSilahlar.EylemAdi) return D.eylemler[i]; return null; } // topun başında yalnız BIRAK
            for (int i = 0; i < D.eylemler.Count; i++) if (Bactmi(D.eylemler[i].id) == kaldir) return D.eylemler[i]; return null;
        }
        static bool Bactmi(string id) => !(id.StartsWith("kapi", StringComparison.Ordinal) || id.StartsWith("bin", StringComparison.Ordinal) || id == Web.Surus.AracYonetici.BinEylemi);

        /// <summary>Düğmenin ekrandaki ortası (px, y aşağı), ölçeği ve saydamlığı. Dönen: oyuncu gizlemedi.</summary>
        public bool YerBul(string id, out float x, out float y, out float s, out float a)
        {
            var e = new HudDuzeni.Kutu(0, 0, Y.En, Y.Boy); var g = new HudDuzeni.Kutu(Y.GS, Y.GU, Y.En - Y.GS - Y.GR, Y.Boy - Y.GU - Y.GA); bool v = Duzen.YerBul(id, e, g, out double dx, out double dy, out double ds, out double da); x = (float)dx; y = (float)dy; s = (float)ds; a = (float)da; return v;
        }

        // ---------------------------------------------------------------- akış
        /// <summary>Maç başladı: durumu bağlar, ekranları açar. m çevrim dışı eğitimde null olabilir.</summary>
        public void Basla(OyunDurumu d, Mac m, IOyunIslem islem)
        {
            Bitir(); D = d; M = m; Islem = islem; Zaman = 0; Revirde = MacBitti = false; KipBul(); YerBagla(); EkranlariKur(); foreach (var e in L) Y.Ac(e); OlaylariBagla();
        }
        public void Bitir() { if (D == null) return; YerCoz(); OlaylariCoz(); for (int i = L.Count - 1; i >= 0; i--) if (L[i].Acik) L[i].Kapat(); L.Clear(); PencereleriKapat(); D = null; M = null; Islem = null; Duzenleniyor = AracDuzenleniyor = false; }
        /// <summary>Karede bir kez, ArayuzYonetici.Guncelle'den önce.</summary>
        public void Guncelle(float dt)
        {
            if (D == null) return; Zaman += dt; KipBul(); Akis(dt); for (int i = 0; i < L.Count; i++) { var e = L[i]; if (e.Acik) e.Kare(dt); } for (int i = pencereler.Count - 1; i >= 0; i--) { if (i >= pencereler.Count) continue; var e = pencereler[i]; if (!e.Acik) pencereler.RemoveAt(i); else if (e.Kok != null) e.Kare(dt); }
        }
        public T Ekran<T>() where T : HudEkrani { for (int i = 0; i < L.Count; i++) if (L[i] is T t) return t; return null; }
        internal void HepsiniYenile() { for (int i = 0; i < L.Count; i++) if (L[i].Acik) L[i].Yenile(); }
        T Ekle<T>(T e) where T : HudEkrani { e.H = this; L.Add(e); return e; }
    }

    /// <summary>Maç üstü katman: altındakini örtmez, açılış canlandırması yoktur. Kare() canlı değerleri yazar; ağaç yeniden kurulunca da hemen çağrılır.</summary>
    public abstract class HudEkrani : Ekran
    {
        public MacHud H { get; internal set; }
        protected OyunDurumu D => H.D;
        public override bool Kaplar => false; public override Canli Giris => Canli.Yok;
        /// <summary>Geri tuşu bu pencereyi kapatır.</summary>
        public virtual bool GeriKapatir => true;
        public abstract void Kare(float dt);
        public override void Cizildi() { if (H != null && H.D != null) Kare(0); }
        public override void Geri() => H.GeriTusu();

        protected static Dugum Kutu(float x, float y, float w, float h) => new Dugum().Mutlak(y, float.NaN, float.NaN, x).En(w).Boy(h);
        /// <summary>Kenarları güvenli alana oturan boş katman.</summary>
        protected Dugum Yuzey(params Dugum[] c) => new Dugum().Ekle(c);
    }

    /// <summary>Oyuncunun cihazında kalan küçük maç seçimleri (web: settings.iyi, sesli konuşma kanalı, hazır iletiler).</summary>
    public sealed class MacYerel
    {
        readonly IArayuzCihaz c; public MacYerel(IArayuzCihaz cihaz) { c = cihaz; }
        public string Oku(string ad, string yoksa) => c.Oku("mac." + ad, yoksa); public void Yaz(string ad, string v) => c.Yaz("mac." + ad, v);
        public bool HaritaDoner => MacAyarlari.Acik("rotMap");
        public string Iyi { get => Oku("iyi", "bandaj"); set => Yaz("iyi", value); }
    }

    /// <summary>Sayaç yazıları: 0-999 bir kez üretilir, sonra bellek ayrılmaz.</summary>
    public static class Sayilar
    {
        static readonly string[] S = new string[1000], M = new string[1000];
        public static string Al(int v) { if (v < 0 || v > 999) return v.ToString(); return S[v] ?? (S[v] = v.ToString()); }
        /// <summary>"125 m"</summary>
        public static string Metre(int v) { if (v < 0 || v > 999) return v + " m"; return M[v] ?? (M[v] = v + " m"); }
        static readonly string[] B = new string[1000]; /// <summary>"125m"</summary>
        public static string MetreBitisik(int v) { if (v < 0 || v > 999) return v + "m"; return B[v] ?? (B[v] = v + "m"); }
        static readonly string[] D = new string[3600];
        /// <summary>sn → "4:05".</summary>
        public static string Sure(int sn) { if (sn < 0) sn = 0; if (sn >= 3600) return sn / 60 + ":" + (sn % 60).ToString("00"); return D[sn] ?? (D[sn] = sn / 60 + ":" + (sn % 60).ToString("00")); }
    }

    /// <summary>Eşya, silah ve mermi resimlerinin adresi (web/game.js kartAdi, esyaGorsel; canta.js mermiImg).</summary>
    public static class MacResim
    {
        static readonly Dictionary<string, string> silah = new Dictionary<string, string> { { "Fuzeatar", "agir_Fuzeatar" }, { "M249", "diger_M249" }, { "R870", "diger_R870" }, { "UMP", "diger_UMP" }, { "Uzi", "diger_Uzi" }, { "AWM", "keskin_AWM" }, { "Kar98", "keskin_Kar98" }, { "M24", "keskin_M24" }, { "M1911", "tabanca_M1911" } },
            kalibre = new Dictionary<string, string> { { "5.56 mm", "556" }, { "7.62 mm", "762" }, { ".300 Magnum", "300" }, { "9 mm", "9" }, { ".45 ACP", "45" }, { "12 kalibre", "12" }, { "Füze", "fuze" } }; static readonly Dictionary<string, string> yol = new Dictionary<string, string>();
        static string Y(string ad) { if (yol.TryGetValue(ad, out var y)) return y; return yol[ad] = "Arayuz/Esya/" + ad; }
        public static string Silah(string id) => string.IsNullOrEmpty(id) ? null : Y(silah.TryGetValue(id, out var a) ? a : "tufek_" + id);
        // silahın 384 × 192'lik resimdeki yeri (sol, üst, sağ, alt): dar yuvada boş pay kırpılır, silah yuvayı doldurur
        static readonly Dictionary<string, int[]> yer = new Dictionary<string, int[]> { { "M249", new[] { 14, 46, 371, 146 } }, { "R870", new[] { 33, 69, 357, 121 } }, { "UMP", new[] { 13, 18, 371, 176 } }, { "Uzi", new[] { 74, 8, 309, 184 } }, { "AWM", new[] { 5, 70, 380, 120 } }, { "Kar98", new[] { 14, 68, 371, 124 } }, { "M24", new[] { 14, 70, 371, 123 } }, { "M1911", new[] { 80, 15, 309, 175 } },
            { "AKM", new[] { 13, 44, 370, 148 } }, { "AUG", new[] { 13, 29, 371, 163 } }, { "Groza", new[] { 26, 9, 358, 182 } }, { "M16", new[] { 13, 44, 371, 146 } }, { "M416", new[] { 13, 40, 371, 153 } } };
        /// <summary>Boş payı kırpılmış silah resmi; kutuya sığdırılır.</summary>
        public static Dugum SilahKirpik(string id) { var d = Dugum.Res(Silah(id), Sigdir.Icer); if (id != null && yer.TryGetValue(id, out var q)) d.Kesit((q[0] - 2) / 384f, (q[1] - 2) / 192f, (q[2] - q[0] + 4) / 384f, (q[3] - q[1] + 4) / 192f); return d; }
        public static string Mermi(string kal) => Y("mermi_" + (kal != null && kalibre.TryGetValue(kal, out var a) ? a : "762"));
        public static string Arac(string gorunum) => Y("arac_" + gorunum);
        /// <summary>Çanta ve yer kimliği: w_ silah, m_ mermi (silah kimliğiyle), mermi:kalibre, kask, yelek, çanta, eklenti.</summary>
        public static string Esya(string id)
        {
            if (string.IsNullOrEmpty(id)) return null; if (id.StartsWith("w_", StringComparison.Ordinal)) return Silah(id.Substring(2)); if (id.StartsWith("mermi:", StringComparison.Ordinal)) return Mermi(id.Substring(6));
            if (id.StartsWith("m_", StringComparison.Ordinal)) { var s = Web.Silah.SilahVeri.Bul(id.Substring(2)); return Mermi(s != null ? s.kalibre : null); } if (id.StartsWith("kamo_", StringComparison.Ordinal)) return Y(id);
            switch (id) { case "ammo": return Y("diger_Mermi_Kutusu"); case "armor": return Y("ek_yelek"); case "armor3": return Y("ek_yelek3"); case "helmet1": return Y("kask_col"); case "helmet2": return Y("kask_orman"); case "helmet3": return Y("kask_gece"); case "canta2": return Y("canta_kucuk_siyah"); case "canta3": return Y("canta_buyuk_col"); }
            var e = Web.Esya.EsyaVeri.Bul(id); if (e != null && !string.IsNullOrEmpty(e.gorsel)) return Y(e.gorsel);
            switch (id) { case "bandaj": return Y("diger_Bandaj"); case "med": return Y("diger_Ilkyardim_Kutu"); case "enerji": return Y("diger_Enerji_Icecegi"); case "nade": return Y("bomba_ElBombasi"); case "sis": return Y("bomba_Sis"); }
            return Y(Web.Silah.SilahVeri.Durbunler.Exists(d => d.id == id) || Web.Silah.SilahVeri.Eklentiler.Exists(d => d.id == id) ? "ek_" + id : "diger_Mermi_Kutusu");
        }
    }
}
