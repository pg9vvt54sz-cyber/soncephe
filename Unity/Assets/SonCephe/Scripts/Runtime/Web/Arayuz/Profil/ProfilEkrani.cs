using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Profil sayfası: solda dört silahlık vitrin, ortada karakter, sağda kimlik kartı ve kaide üstünde araç. Silaha ya da araca dokununca altta seçim şeridi açılır. Beğeni, vitrin ve görünürlük sunucudadır.
    /// Başka oyuncunun profilinde arkada ikinci aracı da durur; altta beğen, mesaj, arkadaş ekle, davet, bildir ve engelle vardır. Ölçüler GarajDuzen'dedir.
    /// </summary>
    public sealed partial class ProfilEkrani : OyunEkrani
    {
        /// <summary>null: kendi profilim.</summary>
        public OyuncuProfili baska;
        SalonBilgisi ben; SalonGorunumu bas; string pn = "", pnDeger; char secTur; int secYer; string secAlet = "M416"; GarajDuzen G; float kay; Vitrin kaydedilecek; bool kaydediyor;
        static readonly HashSet<string> AracVar = new HashSet<string> { "Uaz", "UazKabak", "UazUzay", "Toros", "TorosAlev", "TorosBuz", "TorosAy", "TorosGalaksi", "UstuAcikBuz", "Hatchback", "HiperAraba", "HiperAltin", "HiperLav", "HiperNeon", "UstuAcikGun", "SporAraba", "Taksi", "TaksiKlasik", "TaksiSpor", "TaksiLuks", "Motosiklet", "MotoSpor", "MotoKafe", "MotoKros", "ZirhliArac", "TankCol", "TankKutup", "TankKizil" };
        static readonly string[] Siniflar = { "sedan", "jip", "spor", "taksi", "motor", "zirh" }, YerS = { "1. raf", "2. raf", "3. raf", "4. raf" }, YerA = { "Öndeki", "Arkadaki", "Yedek" };
        public override Konu Konular => Konu.Hesap | Konu.Arkadas | Konu.Rutbe;
        HesapYonetimi yonet; IGarajSahne S3 => O.Garaj; Dolap D => O.Dolap; Profil P => A.Profil; bool Bagli => A.Baglanti.Bagli;
        int Kd => baska != null ? baska.Kademe : P.Kademe; string Ad => baska != null ? baska.Ad : P.Ad; int Sv => Math.Max(1, baska != null ? baska.Seviye : P.Seviye); string Gid => baska != null ? baska.Gid : O.Ben;
        string HamS(string k) => baska != null ? baska.Ham.TryGetValue(k, out var v) ? v as string ?? "" : "" : P.Metin(k);
        /// <summary>Seçili profil arka planı; hakkı yoksa boş (başkasınınkini sunucu denetler).</summary>
        string ArkaGor { get { string a = baska != null ? baska.Arkaplan : P.Metin("pa"); return !string.IsNullOrEmpty(a) && RpArka.ContainsKey(a) && (baska != null || P.HakVar("g." + a)) ? a : ""; } }
        string UnvanGor { get { string u = baska != null ? baska.Unvan : P.Metin("un"); return !string.IsNullOrEmpty(u) && EsyaResim.UnvanAdi(u).Length > 0 && (baska != null || P.HakVar("u." + u)) ? u : ""; } }
        internal static readonly Dictionary<string, string> RpArka = new Dictionary<string, string> { ["gul"] = "Gül Kristali", ["inci"] = "İnci Beyazı", ["lavanta"] = "Lavanta Gecesi", ["saray"] = "Kristal Saray", ["kralice"] = "Pembe Kraliçe", ["tomurcuk"] = "Pembe Tomurcuk" };

        // ---------------------------------------------------------------- açılış ve veriler
        public override void Acildi() { G = new GarajDuzen(Y, baska != null, Kademe.UnvanVar(Kd)); Diz(); Cek(); }
        public override void Dondu() { Diz(); Cek(); }
        public override void Kapandi() { if (S3 != null) S3.Kapat(); }
        public override void Geri() { if (pn == "duzen" && !AdYaz(false)) { AdYaz(true); return; } if (pn.Length > 0) { Kapa(); return; } Kapat(); }
        async void Cek()
        {
            if (!Bagli) return; try { if (baska != null) bas = await A.Istatistik.Salon(baska.Gid); else ben = await A.Istatistik.Salonum(); } catch (AgHata) { return; } if (Acik) { Diz(); Yenile(); }
        }
        /// <summary>Biri profili beğendi.</summary>
        public void Begenildi(int bg) { if (ben != null && baska == null) { ben.Begeni = bg; Yenile(); } }

        // ---------------------------------------------------------------- vitrin
        static bool AletVar(string a) => a == "Bicak" || EsyaKatalogu.Bul("s:" + a) != null;
        static bool Gecer(string r) { int n = r.IndexOf('|'); string a = n < 0 ? r : r.Substring(0, n), k = n < 0 ? "" : r.Substring(n + 1); return AletVar(a) && (k.Length == 0 || Dolap.DesenBul(a, k) != null); }
        string TakiliDesen(string a) { if (baska == null) return D.Desen(a); return baska.Desenler != null && baska.Desenler.TryGetValue(a, out var v) && v is string s && Dolap.DesenBul(a, s) != null ? s : ""; }
        Vitrin Vt => baska != null ? bas?.Vitrin : ben?.Vitrin; bool Gizli => baska != null && bas != null && bas.VitrinGizli;
        /// <summary>Vitrin seçilmediyse kuşanılan silahlar ve takılı desenler dizilir; eksik kalan onlarla dolar. Öğe: "silah|desen".</summary>
        public List<string> Raflar()
        {
            var L = new List<string>(); if (Gizli) return L; if (Vt != null) foreach (var r in Vt.Raf) if (Gecer(r) && L.Count < 4) L.Add(r); var A_ = new List<string>(); void E(string a) { if (!string.IsNullOrEmpty(a) && a != "Bicak" && !A_.Contains(a)) A_.Add(a); }
            E(baska != null ? baska.Silah : P.Silah); E(baska != null ? baska.Silah2 : P.Silah2); foreach (var a in EsyaKatalogu.Silahlar) if (TakiliDesen(a).Length > 0) E(a); E("M416"); E("M24"); E("AKM"); E("M16"); foreach (var a in EsyaKatalogu.Silahlar) E(a);
            foreach (var a in A_) { if (L.Count >= 4) break; bool v = false; foreach (var r in L) if (r.StartsWith(a + "|", StringComparison.Ordinal)) v = true; if (!v && AletVar(a)) L.Add(a + "|" + TakiliDesen(a)); } return L;
        }
        public string[] Araclar()
        {
            var L = new[] { "", "", "" }; if (Gizli) return L; var v = Vt?.Araclar; for (int i = 0; i < 3 && v != null && i < v.Length; i++) if (AracVar.Contains(v[i])) L[i] = v[i];
            string Al(string s)
            {
                string t; if (baska != null) t = baska.Kusam != null && baska.Kusam.TryGetValue(s, out var o) ? o as string ?? "" : ""; else t = D.Arac(s); if (t.Length > 0 && AracVar.Contains(t) && Array.IndexOf(L, t) < 0) return t;
                foreach (var e in EsyaKatalogu.Bolum("a:" + s)) if (AracVar.Contains(e.Id) && Array.IndexOf(L, e.Id) < 0 && (baska != null ? e.Hak.Length == 0 || e.Sn == 0 && e.Rp == 0 : D.Acik(e))) return e.Id; return "";
            }
            string[] ilk = { "spor", "sedan", "zirh" }; for (int i = 0; i < 3; i++) if (L[i].Length == 0) { string a = Al(ilk[i]); if (a.Length == 0) a = Al("sedan"); if (a.Length == 0) a = Al("taksi"); L[i] = a; } return L;
        }
        string BicakTuru { get { if (baska == null) return D.Bicak; string b = HamS("bm"); return EsyaKatalogu.Bul("b:" + b) != null ? b : "komando"; } }
        void Diz() { if (S3 != null) S3.Diz(Raflar().ToArray(), Araclar(), BicakTuru, baska); }
        void Ayir(string r, out string a, out string k) { int n = r.IndexOf('|'); a = n < 0 ? r : r.Substring(0, n); k = n < 0 ? "" : r.Substring(n + 1); }
        static string AletAdi(string a) { if (a == "Bicak") return "Bıçak"; var e = EsyaKatalogu.Bul("s:" + a); return e != null ? e.Ad : a; }
        Dugum RafResim(string r) { Ayir(r, out var a, out var k); return EsyaResim.Desen(a == "Bicak" ? "b_" + BicakTuru : a, k); }

        /// <summary>Dokunulan yerdeki silah ya da araç değişir; başka yerde duran seçilirse ikisi yer değiştirir. Hemen yerleşir ve sunucuya yazılır.</summary>
        void Sec(string x)
        {
            var R = Raflar(); var C = Araclar(); if (secTur == 's') { int n = R.IndexOf(x); if (n == secYer) return; while (R.Count <= secYer) R.Add("M416|"); if (n >= 0) R[n] = R[secYer]; R[secYer] = x; } else { int n = Array.IndexOf(C, x); if (n == secYer) return; if (n >= 0) C[n] = C[secYer]; C[secYer] = x; }
            var v = new Vitrin { Raf = R.ToArray(), Araclar = C }; if (ben == null) { Y.Uyari("Bunun için oyun sunucusuna bağlı olmalısın"); return; } ben.Vitrin = v; Diz(); Yenile(); Kaydet(v);
        }
        /// <summary>Art arda seçimde yalnız son durum yollanır; sunucu reddederse onun bildiği vitrin geri gelir.</summary>
        async void Kaydet(Vitrin v)
        {
            kaydedilecek = v; if (kaydediyor) return; kaydediyor = true;
            try { while (kaydedilecek != null) { var k = kaydedilecek; kaydedilecek = null; var r = await A.Istatistik.VitrinYaz(k.Raf, k.Araclar); if (kaydedilecek == null && ben != null) ben.Vitrin = r; } } catch (AgHata h) { kaydedilecek = null; Y.Uyari(Hata(h)); Cek(); } finally { kaydediyor = false; }
        }

        // ---------------------------------------------------------------- sahneye dokunma
        float cx, cy; double ct; bool cevir;
        void Sahne(Cekme c)
        {
            if (c.basladi) { cx = c.x; cy = c.y; ct = Y.Zaman; cevir = false; } if (Math.Abs(c.x - cx) + Math.Abs(c.y - cy) > 9) cevir = true; if (cevir && S3 != null && c.dx != 0) S3.Cevir(c.dx); if (!c.bitti) return; float dx = c.x - cx;
            if (cevir) { bool orta = Math.Abs(cx - (G.KarakterX - G.X) * G.U) < 190 * G.U; if (dx > Math.Max(70, Y.En * .11f) && Math.Abs(c.y - cy) < dx * .55f && !(orta && Y.Zaman - ct > .45)) Kapat(); return; } if (Y.Zaman - ct > .5) return;
            char t = '\0'; int n = 0; bool yok = false; if (S3 != null) { if (!S3.Dokun(c.x, c.y, out t, out n, out yok)) t = '\0'; }
            else { float en = 1e9f; var R = Raflar(); var C = Araclar(); for (int q = 0; q < 4 + G.Araclar.Length; q++) { char k = q < 4 ? 's' : 'a'; int i = q < 4 ? q : q - 4; if (k == 's' ? i >= R.Count : C[i].Length == 0) continue; G.Alan(k, i, kay, out float x, out float y, out float w, out float h); if (c.x < x || c.x > x + w || c.y < y || c.y > y + h) continue; float m = (float)Math.Sqrt(Kare_((c.x - x - w / 2) / w) + Kare_((c.y - y - h / 2) / h)) + (k == 'a' ? .15f : 0); if (m < en) { en = m; t = k; n = i; } } }
            if (t == '\0') { if (pn == "sec") Kapa(); return; } if (yok && baska == null) Y.Uyari("Bu görünüm telefonunda yok. Lobideki indirme simgesinden paketini indir."); SecAc(t, n);
        }
        static float Kare_(float v) => v * v;
        public void SecAc(char t, int i)
        {
            var R = Raflar(); var C = Araclar(); if (t == 's' ? i >= R.Count && baska != null : baska != null && C[i].Length == 0) return; if (baska != null) { Ac(t == 's' ? "incele" : "arac", t == 's' ? R[i] : C[i]); return; } secTur = t; secYer = i; if (t == 's' && i < R.Count) Ayir(R[i], out secAlet, out _); pn = "sec"; kay = GarajDuzen.SecimKaymasi(t, i); if (S3 != null) S3.Sec(t, i); Ortala_(); Yenile();
        }
        /// <summary>Seçili kutu şeridin ortasına gelir.</summary>
        void Ortala_()
        {
            float en = Y.En - 62 - Y.GS - Y.GR; if (secTur == 's') { var A_ = Aletler(); kayma["gSl"] = Math.Max(0, A_.IndexOf(secAlet) * 70 - en / 2 + 35); var S = Desenleri(secAlet); int n = 0; for (int i = 0; i < S.Count; i++) if (Raflar().IndexOf(secAlet + "|" + S[i].id) == secYer) n = i; kayma["gDs"] = Math.Max(0, n * 103 - en / 2 + 49); } else { var L = AracListe(); kayma["gDs"] = Math.Max(0, L.IndexOf(Araclar()[secYer]) * 103 - en / 2 + 49); }
        }
        static List<string> Aletler() { var L = new List<string>(); foreach (var a in EsyaKatalogu.Silahlar) if (AletVar(a)) L.Add(a); L.Add("Bicak"); return L; }
        List<(string id, string ad)> Desenleri(string a) { var L = new List<(string, string)> { ("", "Standart") }; foreach (var d in EsyaKatalogu.Desenler(a)) if (D.Acik(d)) L.Add((d.Id, d.Ad)); return L; }
        List<string> AracListe() { var L = new List<string>(); foreach (var s in Siniflar) foreach (var e in EsyaKatalogu.Bolum("a:" + s)) if (AracVar.Contains(e.Id) && D.Acik(e)) L.Add(e.Id); return L; }

        // ---------------------------------------------------------------- çizim
        static string Kisa(double v) => v >= 1e6 ? (v / 1e6).ToString("0.0", Kit.Tr) + " Mn" : v >= 1e5 ? Math.Round(v / 1000) + " B" : Kit.Sayi(v);
        float u; const string Krem = "#f3ead8", Turuncu = "#ff7a1a", Altin = "#c9a45c", Golge_ = "0 1px 3px rgba(0,0,0,.85)", Ic_ = "linear-gradient(rgba(13,22,31,.94),rgba(7,12,18,.95))";
        /// <summary>Tasarım pikselinin ekrandaki yeri; dolap sola, kart sağa dayalıdır.</summary>
        float Dx(float x, float kaydir) => (x + kaydir - G.X) * u; float Dy(float y) => (y - G.YKaydir(kay)) * u;
        static Func<float, float, float[]> Kesik(float a) => (w, h) => new[] { a, 0, w - a, 0, w, a, w, h - a, w - a, h, a, h, 0, h - a, 0, a };
        public override Dugum Ciz()
        {
            if (A == null || A.Hesap.Bilgi == null) return new Dugum(); G = new GarajDuzen(Y, baska != null, Kademe.UnvanVar(Kd)); u = G.U; var K = new Dugum().Dolu(); if (S3 == null) Resim(K); K.Ekle(new Dugum().Dolu().Cek(Sahne).Ad("sahne")); if (pn == "foto") return K.Ekle(FotoCubugu()); if (pn == "fotoGor") return K.Ekle(FotoPencere());
            UnvanKarti(K); Dolap_(K); Kimlik(K); Unvan(K); if (baska != null && pn != "sec") Dip(K); K.Ekle(UstCubuk()); if (pn == "sec") K.Ekle(Serit()); else if (pn.Length > 0) K.Ekle(Pencereler()); return K;
        }
        /// <summary>3B sahne yokken: aynı yerlerde resimler.</summary>
        void Resim(Dugum K)
        {
            Dugum Koy(Dugum d, float x, float y, float w, float h) => d.En(w * u).Boy(h * u).Mutlak(Dy(y), float.NaN, float.NaN, Dx(x, 0)); K.Ekle(Dugum.Res("Arayuz/Lobi/profil_hangar").Dolu(), Koy(Dugum.Res("Arayuz/Lobi/profil_dolap"), 40 + G.SolKay, 104, 508, 690)); var C = Araclar(); var R = Raflar();
            for (int i = G.Araclar.Length - 1; i >= 0; i--) { var a = G.Araclar[i]; K.Ekle(Koy(Dugum.Res("Arayuz/Lobi/profil_kaide"), a.Kx - 361 * a.Kk, a.Ky - 47 * a.Kk, 722 * a.Kk, 116 * a.Kk)); if (C[i].Length > 0) K.Ekle(Koy(Dugum.Res("Arayuz/Esya/arac_" + C[i], Sigdir.Icer), a.X - a.En / 2, a.Y - a.Boy, a.En, a.Boy * 1.08f)); }
            if (baska == null || baska.Karakter != null) K.Ekle(Koy(Dugum.Res("Arayuz/Esya/kar_" + (EsyaKatalogu.Bul("c:" + (baska != null ? baska.Karakter : P.Karakter))?.Bolum ?? "asker"), Sigdir.Icer), G.KarakterX - 200, G.KarY - G.KarBoy, 400, G.KarBoy));
            for (int i = 0; i < R.Count && i < 4; i++) { var s = GarajDuzen.Silahlar[i]; K.Ekle(Koy(RafResim(R[i]), G.SilahX - s.En / 2, s.Y - 62, s.En, 124)); }
        }
        // süs resmi (2:1) kutuyu doldurur, soldan hafif karartılır; son üçte biri saydamlaşır
        static void SusCiz(Dugum d, SekilAgi A, float px)
        {
            float w = d.w, h = d.h; if (w <= 0 || h <= 0) return; float dv = Math.Min(1, h / w * 2), du = Math.Min(1, w / h / 2), v0 = (1 - dv) * .42f, u0 = (1 - du) * .5f; int n = A.nokta.Count; const int N = 12;
            for (int i = 0; i <= N; i++)
            {
                float t = i / (float)N, k = .62f + .3f * Math.Min(1, t / .6f), a = t < .62f ? 1 : 1 - (t - .62f) / .38f; if (i == 0) a = 0; var c = new Renk((int)(255 * k), (int)(248 * k), (int)(255 * k)).Alfa(a); float x = i == 0 ? 0 : t * w;
                if (i == 1) { var s = c; int q = A.nokta.Count; A.N(px, 0, s, u0, v0); A.N(px, h, s, u0, v0 + dv); A.U(q - 2, q, q + 1); A.U(q - 2, q + 1, q - 1); }
                int b = A.nokta.Count; A.N(x, 0, c, u0 + du * t, v0); A.N(x, h, c, u0 + du * t, v0 + dv); if (i > 0) { A.U(b - 2, b, b + 1); A.U(b - 2, b + 1, b - 1); }
            }
        }
        // ---------------------------------------------------------------- üst çubuk
        Dugum UstCubuk()
        {
            float h = 72 * u; bool ben_ = baska == null; var o = new LobiOlcu(Y); Dugum C() => new Dugum().En(1).Boy(28 * u).Kucul(0).Zemin("rgba(243,234,216,.42)");
            Dugum S(string yazi, string k, Action a, bool acik = false) => Dugum.Satir(Dugum.Yaz(yazi, 29 * u, Tip.C7, acik ? "#fff" : Krem).Lh(1).Ara(.3f).Tek().YGolge(Golge_)).Ortala().Boy(h).Ic(0, 20 * u).Kucul(0).Buyu(ben_ ? 1 : 0, float.NaN).Tikla(a).Ad(k).Ekle(acik ? new Dugum().En(108 * u).Boy(Math.Max(2, 5 * u)).Zemin(Turuncu).Golge("0 0 6px rgba(255,122,26,.8)").Yer(default, default, 8 * u, new Olcu(0, 50)).Otele(-50, 0) : null);
            Dugum I(string sim, string k, Action a) => Dugum.Satir(Dugum.Sim(sim, 35 * u, Krem)).Ortala().En(Math.Max(36, 80 * u)).Boy(h).Kucul(0).Tikla(a).Ad(k);
            var geri = Dugum.Satir(Dugum.Sim("so_sol", 42 * u, Krem)).Ortala().En(Math.Max(38, 66 * u)).Boy(h).Kucul(0).Tikla(Kapat).Ad("geri");
            var d = Dugum.Satir(geri, C(), Dugum.Res("Arayuz/Lobi/lobi_logo", Sigdir.Icer).En(104 * u).Boy(60 * u).Kucul(0).Dis(0, 0, 0, 16 * u), Dugum.Yaz("SON CEPHE", 41 * u, Tip.C7, Krem).Italik().Lh(1).Ara(.2f).Tek().Kucul(0).Dis(0, 0, 0, 6 * u).YGolge(Golge_));
            if (ben_) d.Ekle(new Dugum().En(54 * u).Kucul(0), C(), Dugum.Satir(S("Profil", "sek_profil", () => { }, true), C(), S("Sezon ve Rütbe", "kad", () => O.Sayfa("rutbe")), C(), S("Karakter", "kar", () => O.Sayfa("karakter")), C(), S("Seviye", "seviye", () => Ac("seviye"))).Diz(Hiza.Orta).Esne(), C(), I("pr_paylas", "paylas", FotoAc), I("ayar", "ayarlar", () => O.Sayfa("ayarlar")));
            var k_ = new Dugum().Mutlak(0, 0, float.NaN, 0).Boy(Y.GU + h).Zemin("linear-gradient(rgba(10,13,19,.97),rgba(12,16,23,.93))").KenarA(1, "rgba(243,234,216,.14)").Ekle(d.Diz(Hiza.Orta).Boy(h).Mutlak(Y.GU, Math.Max(2, o.Sag - 10), float.NaN, Math.Max(2, o.Sol - 8)));
            if (!ben_) k_.Ekle(Dugum.Satir(S("Profil", "sek_profil", () => { }, true)).Mutlak(Y.GU, float.NaN, float.NaN, Y.En / 2).Otele(-50, 0)); return k_.Canlandir(Canli.YukaridanGel, .3f);
        }

        // ---------------------------------------------------------------- silah vitrini (raflar sahnededir)
        void Dolap_(Dugum K)
        {
            float x = Dx(44, G.SolKay), y = Dy(110), w = 499 * u; K.Ekle(Dugum.Satir(Dugum.Yaz("SİLAH VİTRİNİ", 28 * u, Tip.C7, Turuncu).Lh(1).Ara(8 * u).Tek().Esne()).Diz(Hiza.Orta).En(w).Boy(60 * u).Ic(12 * u, 0, 0, 50 * u).Mutlak(y, float.NaN, float.NaN, x));
            if (baska == null) K.Ekle(Dugum.Satir(Dugum.Sim("pr_kalem", 27 * u, Krem)).Ortala().En(Math.Max(36, 84 * u)).Boy(Math.Max(34, 76 * u)).Mutlak(y - 2 * u, float.NaN, float.NaN, x + w - Math.Max(36, 84 * u) - 8 * u).Tikla(() => SecAc('s', 0)).Ad("vkalem"));
            if (Gizli) K.Ekle(Dugum.Sutun(Dugum.Sim("kilit", 60 * u, "#dfe5ee"), Dugum.Yaz("Vitrin gizli", 28 * u, Tip.C6, "#dfe5ee").Lh(1.2f).Tek().YOrta().YGolge(Golge_)).Diz(Hiza.Orta).Bosluk(10 * u).En(w).Mutlak(Dy(400), float.NaN, float.NaN, x));
        }

        // ---------------------------------------------------------------- kimlik kartı: ad, numara, rütbe, maç, galibiyet, K/D
        void Kimlik(Dugum K)
        {
            float w = 536 * u, h = 362 * u; string ark = ArkaGor, ulke = baska != null ? baska.Ulke : A.Hesap.Bilgi.Ulke; Action ac = baska != null ? () => O.KartAc(baska.Gid) : (Action)(() => Ac("duzen")); bool ben_ = baska == null; int mac = ben_ ? P.Mac : baska.Mac, win = ben_ ? P.Galibiyet : baska.Galibiyet, kill = ben_ ? P.Oldurme : baska.Oldurme, olum = ben_ ? P.Olum : baska.Olum; bool giz = !ben_ && baska.Gizli;
            var kart = new Dugum().En(w).Boy(h).Mutlak(Dy(110), float.NaN, float.NaN, Dx(1240, G.SagKay)).Golge("0 6px 18px rgba(0,0,0,.5)"); Dugum Cz() => new Dugum().Boy(1).Zemin("rgba(222,190,128,.75)");
            // kazanılan profil arka planı kartın zeminidir
            kart.Ekle((ark.Length > 0 ? Dugum.Res("Arayuz/Rp/ar_" + ark).Dolu() : Dugum.Res("Arayuz/Lobi/profil_kart").Dolu()).Cokgen(Kesik(32 * u)), ark.Length > 0 ? new Dugum().Dolu().Zemin("linear-gradient(rgba(18,8,26,.62),rgba(12,8,22,.8))").Cokgen(Kesik(32 * u)) : null, new Dugum().Dolu().Kenar(Math.Max(1.2f, 3 * u), Altin).Cokgen(Kesik(32 * u)));
            var by = Oge.Bayrak(ulke, 37 * u); if (by != null && ben_) by.Tikla(() => Ac("bayrak")).Ad("bayrak"); float kb = Math.Max(36, 76 * u);
            kart.Ekle(Dugum.Satir(by, Dugum.Yaz(Ad, 56 * u, Tip.C7, "#fff").Lh(1.1f).Tek().YGolge(Golge_).Kucul(1), new Dugum().En(1).Boy(34 * u).Dis(0, 14 * u, 0, 16 * u).Kucul(0).Zemin("rgba(243,234,216,.6)"), Dugum.Yaz("Sv. " + Sv, 27 * u, Tip.C7, "#ffe3a8").Italik().Lh(1).Tek().YOrta().Ic(4 * u, 16 * u).Kucul(0).Zemin("linear-gradient(#4a3a1c,#241b0d)").Kenar(1.2f, Altin).Cokgen(Kesik(7 * u))).Diz(Hiza.Orta).Bosluk(18 * u).Boy(66 * u).EnCok(ben_ ? 362 * u : 456 * u).Mutlak(19 * u, float.NaN, float.NaN, 52 * u).Tikla(ac).Ad("kimlik"));
            if (ben_) kart.Ekle(Dugum.Satir(Dugum.Sim("pr_kalem", 31 * u, Krem)).Ortala().Kare(kb).Mutlak(52 * u - kb / 2, float.NaN, float.NaN, 441 * u - kb / 2).Tikla(() => Ac("duzen")).Ad("pkalem"));
            int du = ben_ ? 0 : baska.Cevrimici; string dr = du == 1 ? "#7de08a" : du == 2 ? "#ffb45a" : "#9aa3ad";
            kart.Ekle(Dugum.Satir(Dugum.Satir(Dugum.Yaz("ID " + Gid, 29 * u, Tip.C7, Krem).Lh(1).Ara(.2f).Tek().YGolge(Golge_), Dugum.Sim("pr_kopya", 30 * u, Krem)).Diz(Hiza.Orta).Bosluk(16 * u).Boy(new Olcu(0, 100)).Tikla(() => { Y.Cihaz.PanoYaz(Gid); Y.Uyari("Oyuncu numarası kopyalandı"); }).Ad("kopya"), ben_ ? null : Dugum.Satir(new Dugum().Kare(16 * u).Kose(8 * u).Zemin(dr), Dugum.Yaz(du == 1 ? "Lobide" : du == 2 ? "Maçta" : "Çevrim dışı", 27 * u, Tip.C6, dr).Lh(1).Tek()).Diz(Hiza.Orta).Bosluk(11 * u).Dis(0, 0, 0, 34 * u)).Diz(Hiza.Orta).Boy(46 * u).Mutlak(81 * u, float.NaN, float.NaN, 52 * u), Cz().Mutlak(134 * u, 32 * u, float.NaN, 28 * u));
            // rütbe: rozet, altında kurdelede rozetin adı ve basamağı
            string rad = Kademe.Ad(Kd); Func<float, float, float[]> ck = (a, b) => new[] { 0, 0, a, 0, a - b * .24f, b / 2, a, b, 0, b, b * .24f, b / 2 }; string kr = Oge.RutbeKurdele(Kd);
            kart.Ekle(Dugum.Satir(Oge.Rozet(Kd, 158 * u, false)).Ortala().En(190 * u).Boy(160 * u).Mutlak(143 * u, float.NaN, float.NaN, 18 * u).Tikla(ac).Ad("rozet"), Dugum.Satir(Dugum.Yaz(rad, Math.Min(28, 370f / rad.Length) * u, Tip.C7, "#ffedc8").Lh(1).Tek().YGolge("0 1px 2px rgba(0,0,0,.8)")).Ortala().En(198 * u).Boy(42 * u).Zemin($"linear-gradient(90deg,#10171b,{kr} 50%,#10171b)").Kenar(1, Altin).Cokgen(ck).Mutlak(294 * u, float.NaN, float.NaN, 14 * u).Ad("rutbeAdi"), new Dugum().En(1).Boy(170 * u).Mutlak(156 * u, float.NaN, float.NaN, 216 * u).Zemin("rgba(222,190,128,.6)"));
            string[] ad = { "Maç", "Galibiyet", "K/D" }, v = { Kit.Sayi(mac), Kit.Sayi(win), (kill / (double)Math.Max(1, olum)).ToString("0.00", Kit.Tr) }; var L = Dugum.Sutun().En(272 * u).Boy(186 * u).Mutlak(150 * u, float.NaN, float.NaN, 238 * u).Tikla(() => Y.Ac(new MacGecmisiEkrani { baska = baska })).Ad("gec");
            for (int i = 0; i < 3; i++) { if (i > 0) L.Ekle(Cz()); L.Ekle(Dugum.Satir(Dugum.Yaz(ad[i], 31 * u, Tip.C7, Krem).Lh(1).Tek(), new Dugum().Esne(), giz ? Dugum.Sim("kilit", 28 * u, "#fff") : Dugum.Yaz(v[i], 42 * u, Tip.C7, "#fff").Lh(1).Tek().YGolge(Golge_)).Diz(Hiza.Orta).Esne().Ic(0, 8 * u)); }
            K.Ekle(kart.Ekle(L));
        }
        bool GelenIstek { get { gelen.Clear(); A.Arkadaslar.GelenIstekler(gelen); foreach (var k in gelen) if (k.Gid == baska.Gid) return true; return false; } }
        readonly List<LobiKisi> gelen = new List<LobiKisi>();
        /// <summary>Başkasının profilinde alttaki düğmeler: beğen, mesaj, arkadaş ekle, takıma davet, bildir, engelle.</summary>
        void Dip(Dugum K)
        {
            string g = baska.Gid, ad = baska.Ad; var fr = A.Arkadaslar; bool ark = fr.Arkadas(g), git = fr.IstekGitti(g), gel = !ark && !git && GelenIstek, begendim = bas != null && bas.BugunBegendim; float h = Math.Max(30, 60 * u); var d = Dugum.Satir().Diz(Hiza.Orta).Bosluk(15 * u).Mutlak(float.NaN, Math.Max(new LobiOlcu(Y).Sag, 38 * u), Math.Max(33 * u, 4));
            void B(string k, string sim, string yazi, Action a, string renk = Krem, bool kirmizi = false, string say = null) => d.Ekle(Dugum.Satir(Dugum.Sim(sim, 32 * u, kirmizi ? "#fff" : renk), yazi != null ? Dugum.Yaz(yazi, (kirmizi ? 30 : 28) * u, Tip.C7, kirmizi ? "#fff" : Krem).Lh(1).Tek() : null).Ortala().Bosluk(14 * u).Boy(h).EnAz(yazi != null ? (kirmizi ? 278 : 152) * u : 74 * u).Ic(0, yazi != null ? 20 * u : 0).Kucul(0).Zemin(kirmizi ? "linear-gradient(#c81e12,#8e0f08)" : Ic_).Kenar(Math.Max(1.2f, 2.6f * u), kirmizi ? "#ff6a30" : Altin).Golge(kirmizi ? "0 0 12px rgba(255,70,20,.6)" : "0 2px 8px rgba(0,0,0,.5)").Cokgen(Kesik(10 * u)).Tikla(a).Ad(k).Ekle(say != null ? Dugum.Yaz(say, 11, Tip.C7, "#150f02").Lh(1.3f).Tek().YOrta().Ic(0, 4).Kose(7).Zemin("#ffc845").Mutlak(1, 1) : null));
            B("begen", "pf_beg", "Beğen", Begen, begendim ? "#ffc845" : Krem, false, bas != null && bas.Begeni > 0 ? Kisa(bas.Begeni) : null); B("yaz", "yazisma", "Mesaj", () => { if (!fr.Arkadas(g)) { Y.Uyari("Özel mesaj yalnız arkadaşlara gider. Önce arkadaş ekle."); return; } Kapat(); O.SohbetAc(g); });
            if (ark) B("arkadas", "pf_ark", "Arkadaşın", () => Y.Uyari(ad + " arkadaşın"), "#7de08a"); else if (git) B("arkadas", "pf_bek", "İstek gitti", () => Y.Uyari("Arkadaşlık isteğin gitti, yanıt bekleniyor")); else B("ekle", "pf_ekle", gel ? "İsteği Kabul Et" : "Arkadaş Ekle", () => { if (gel) fr.Kabul(g); else fr.IstekYolla(g, ad); Yenile(); }, Krem, true);
            B("dav", "pf_ark", null, Davet); B("bildir", "pr_bayrak", null, () => Ac("bildir")); B("engelle2", "pr_kalkan", null, Engelle); if (A.Hesap.Bilgi.Yonetici) B("yonet", "pf_yon", null, () => { yonet = new HesapYonetimi(this, g); Ac("yonet"); }); K.Ekle(d.Canlandir(Canli.AsagidanGel, .3f));
        }
        void Engelle() => Y.Onayla(baska.Ad + " engellensin mi? Arkadaşınsa listenden de çıkar.", "Engelle", async () => { await A.Sohbet.Engelle(baska.Gid); if (A.Arkadaslar.Arkadas(baska.Gid)) A.Arkadaslar.Cikar(baska.Gid); Y.Uyari("Engellendi"); Kapat(); });
        void Begen() { if (bas != null && bas.BugunBegendim) { Y.Uyari("Bu oyuncuyu bugün beğendin, yarın yine beğenebilirsin"); return; } Is(async () => { int n = await A.Istatistik.Begen(baska.Gid); if (bas == null) bas = new SalonGorunumu(); bas.Begeni = n; bas.BugunBegendim = true; Y.Uyari(baska.Ad + " beğenildi"); }); }
        void Davet()
        {
            string g = baska.Gid; foreach (var m in A.Lobi.Uyeler) if (m.Gid == g) { Y.Uyari("Bu oyuncu zaten takımında"); return; } if (baska.Cevrimici != 1) { Y.Uyari(baska.Cevrimici == 2 ? "Oyuncu şu an maçta, bitince davet edebilirsin" : "Oyuncu çevrim dışı, davet gönderilemez"); return; }
            Is(async () => { await A.Lobi.DavetEt(g); O.davetli[g] = Y.Zaman; Y.Uyari("Takım daveti gönderildi"); });
        }
        /// <summary>Fırtına Tacı ve üstünün kartı, karakterin başının üstünde.</summary>
        void UnvanKarti(Dugum K)
        {
            float en = GarajDuzen.UnvanEn * u; var d = Oge.UnvanKarti(Kd, en); if (d == null) return; if (S3 == null || !S3.Kafa(out float x, out float y)) G.Kafa(1.8f, kay, out x, out y);
            K.Ekle(d.Mutlak(y - en * Oge.UnvanOran * Oge.UnvanAlt, float.NaN, float.NaN, x - en / 2).Ad("unvanKarti").Canlandir(Canli.SolukBelir, .3f));
        }
        /// <summary>RP'den kazanılan ünvan: karakterin ayağının altında.</summary>
        void Unvan(Dugum K)
        {
            string un = UnvanGor; if (un.Length == 0) return; Func<float, float, float[]> ck = (a, b) => new[] { 0, 0, a, 0, a - b * .3f, b / 2, a, b, 0, b, b * .3f, b / 2 };
            K.Ekle(Dugum.Satir(Dugum.Yaz(EsyaResim.UnvanAdi(un), 26 * u, Tip.C7, "#fff").Lh(1).Ara(.4f).Tek().YGolge("0 1px 2px rgba(60,10,40,.8)")).Ortala().Boy(38 * u).Ic(0, 30 * u).Zemin("linear-gradient(90deg,#8e2f8a,#e0569f 50%,#8e2f8a)").Kenar(1, "#ffd9e8").Cokgen(ck).Mutlak(Dy(baska != null ? 708 : 782), float.NaN, float.NaN, (G.KarakterX - G.X) * u).Otele(-50, 0));
        }
        Dugum Serit()
        {
            var R = Raflar(); var C = Araclar(); bool s = secTur == 's'; var kutu = Dugum.Satir().Bosluk(5).Kaydir("gDs", 2).Boy(60).Dis(6, 0, 0, 0);
            void K(string k, Dugum resim, string ad, int n) { bool on = n == secYer; kutu.Ekle(Dugum.Sutun(Dugum.Satir(resim.En(88).Boy(42)).Ortala().Esne(), Dugum.Yaz(ad, 12, Tip.C6, "#e6eaf1").Lh(1.16f).Tek().EnCok(92).YOrta()).Diz(Hiza.Orta).En(98).Boy(60).Kucul(0).Kose(6).Kirp().Zemin(on ? "rgba(255,200,69,.14)" : "rgba(255,255,255,.07)").Kenar(1.5f, on ? "#ffc845" : "transparent").Ekle(n >= 0 && !on ? Dugum.Yaz(s ? YerS[n] : YerA[n], 10.5f, Tip.C6, "#ffc845").Lh(1.33f).Tek().Ic(0, 4).Kose(3).Zemin("rgba(0,0,0,.72)").Mutlak(2, 2) : null).Tikla(() => Sec(k)).Ad("sr:" + k)); }
            Dugum al = null; if (s) { al = Dugum.Satir().Bosluk(5).Kaydir("gSl", 2).Boy(28); foreach (var x in Aletler()) { string a = x; bool on = a == secAlet; al.Ekle(Dugum.Yaz(AletAdi(a), 14, Tip.C6, on ? "#160f02" : "#c3cbd8").Lh(1).Tek().YOrta().Boy(28).Ic(7, 11).Kose(5).Kucul(0).Zemin(on ? "#d9ad4e" : "rgba(255,255,255,.07)").Tikla(() => { secAlet = a; kayma["gDs"] = 0; Sec(a + "|" + D.Desen(a)); Yenile(); }).Ad("sg:" + a)); } foreach (var (id, ad) in Desenleri(secAlet)) K(secAlet + "|" + id, RafResim(secAlet + "|" + id), ad, R.IndexOf(secAlet + "|" + id)); }
            else
            {   // öndeki araç kendi profilimde, ikisi birden başkasının baktığı profilde görünür
                al = Dugum.Satir().Bosluk(5).Boy(28); string[] yz = { "Öndeki araç", "Arkadaki araç" }; for (int i = 0; i < 2; i++) { int q = i; bool on = q == secYer; al.Ekle(Dugum.Yaz(yz[i], 14, Tip.C6, on ? "#160f02" : "#c3cbd8").Lh(1).Tek().YOrta().Boy(28).Ic(7, 11).Kose(5).Kucul(0).Zemin(on ? "#d9ad4e" : "rgba(255,255,255,.07)").Tikla(() => { secYer = q; Ortala_(); Yenile(); }).Ad("sa:" + q)); } al.Ekle(Dugum.Yaz("Arkadaki aracı profiline bakanlar görür", 12, Tip.C6, "#9fa9b8").Lh(1).Tek().Kendi(Hiza.Orta).Dis(0, 0, 0, 8));
            }
            if (!s) foreach (var a in AracListe()) K(a, Dugum.Res("Arayuz/Esya/arac_" + a, Sigdir.Icer), EsyaResim.AracAdi(a), Array.IndexOf(C, a));
            return Dugum.Sutun(al, kutu).Mutlak(float.NaN, 0, 0, 0).Ic(6, Y.GR + 52, Math.Max(6, Y.GA), Y.GS + 10).Zemin("linear-gradient(rgba(9,12,19,.80),rgba(9,12,19,.95))").KenarU(1, "rgba(214,176,92,.7)").Tikla(() => { }, true).Ekle(Kit.Carpi(Kapa, 44).Mutlak(2, Y.GR + 4).Ad("seritkapat"));
        }
    }
}
