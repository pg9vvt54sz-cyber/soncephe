using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Profil sayfası (web/profil50.js): denize bakan garaj; dört silah, üç araç ve karakter. Silaha ya da araca dokununca altta seçim şeridi açılır. Beğeni, vitrin ve görünürlük sunucudadır;
    /// başka oyuncunun profilinde aynı sayfa düzenleme düğmeleri olmadan açılır.
    /// </summary>
    public sealed partial class ProfilEkrani : OyunEkrani
    {
        /// <summary>null: kendi profilim.</summary>
        public OyuncuProfili baska;
        SalonBilgisi ben; SalonGorunumu bas; string pn = "", pnDeger; char secTur; int secYer; string secAlet = "M416"; GarajDuzen G; float kay; Vitrin kaydedilecek; bool kaydediyor;
        static readonly HashSet<string> AracVar = new HashSet<string> { "Uaz", "UazKabak", "UazUzay", "Toros", "TorosAlev", "TorosBuz", "TorosAy", "TorosGalaksi", "UstuAcikBuz", "Hatchback", "HiperAraba", "HiperAltin", "HiperLav", "HiperNeon", "UstuAcikGun", "SporAraba", "Taksi", "TaksiKlasik", "TaksiSpor", "TaksiLuks", "Motosiklet", "MotoSpor", "MotoKafe", "MotoKros", "ZirhliArac", "TankCol", "TankKutup", "TankKizil" };
        static readonly string[] Siniflar = { "sedan", "jip", "spor", "taksi", "motor", "zirh" }, YerS = { "Sol üst", "Sol alt", "Sağ alt", "Sağ üst" }, YerA = { "Ön", "Alt rampa", "Üst rampa" };
        public override Konu Konular => Konu.Hesap | Konu.Arkadas | Konu.Rutbe;
        HesapYonetimi yonet; IGarajSahne S3 => O.Garaj; Dolap D => O.Dolap; Profil P => A.Profil; bool Bagli => A.Baglanti.Bagli;
        int Kd => baska != null ? baska.Kademe : P.Kademe; string Ad => baska != null ? baska.Ad : P.Ad; int Sv => Math.Max(1, baska != null ? baska.Seviye : P.Seviye); string Gid => baska != null ? baska.Gid : O.Ben;
        string HamS(string k) => baska != null ? baska.Ham.TryGetValue(k, out var v) ? v as string ?? "" : "" : P.Metin(k);
        /// <summary>Seçili profil arka planı; hakkı yoksa boş (başkasınınkini sunucu denetler).</summary>
        string ArkaGor { get { string a = baska != null ? baska.Arkaplan : P.Metin("pa"); return !string.IsNullOrEmpty(a) && RpArka.ContainsKey(a) && (baska != null || P.HakVar("g." + a)) ? a : ""; } }
        string UnvanGor { get { string u = baska != null ? baska.Unvan : P.Metin("un"); return !string.IsNullOrEmpty(u) && EsyaResim.UnvanAdi(u).Length > 0 && (baska != null || P.HakVar("u." + u)) ? u : ""; } }
        internal static readonly Dictionary<string, string> RpArka = new Dictionary<string, string> { ["gul"] = "Gül Kristali", ["inci"] = "İnci Beyazı", ["lavanta"] = "Lavanta Gecesi", ["saray"] = "Kristal Saray", ["kralice"] = "Pembe Kraliçe", ["tomurcuk"] = "Pembe Tomurcuk" };

        // ---------------------------------------------------------------- açılış ve veriler
        public override void Acildi() { if (S3 == null) G = new GarajDuzen(Y.En, Y.Boy); Diz(); Cek(); }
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
        float KartX { get { float o = Y.En / Y.Boy; var g = new GarajDuzen(Y.En, Y.Boy); return Y.En - Y.GR - 406 * g.U; } }
        void Diz() { if (S3 != null) S3.Diz(Raflar().ToArray(), Araclar(), BicakTuru, baska, KartX); }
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
            if (cevir) { bool orta = cx > Y.En * .36f && cx < Y.En * .62f; if (dx > Math.Max(70, Y.En * .11f) && Math.Abs(c.y - cy) < dx * .55f && !(orta && Y.Zaman - ct > .45)) Kapat(); return; } if (Y.Zaman - ct > .5) return;
            char t = '\0'; int n = 0; bool yok = false; if (S3 != null) { if (!S3.Dokun(c.x, c.y, out t, out n, out yok)) t = '\0'; }
            else { float en = 1e9f; var R = Raflar(); var C = Araclar(); for (int q = 0; q < 7; q++) { char k = q < 4 ? 's' : 'a'; int i = q < 4 ? q : q - 4; if (k == 's' ? i >= R.Count : C[i].Length == 0) continue; G.Alan(k, i, kay, out float x, out float y, out float w, out float h); if (c.x < x || c.x > x + w || c.y < y || c.y > y + h) continue; float m = (float)Math.Sqrt(Kare_((c.x - x - w / 2) / w) + Kare_((c.y - y - h / 2) / h)) + (k == 'a' ? .15f : 0); if (m < en) { en = m; t = k; n = i; } } }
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
        float u;
        public override Dugum Ciz()
        {
            if (A == null || A.Hesap.Bilgi == null) return new Dugum(); G = new GarajDuzen(Y.En, Y.Boy); u = G.U; G.Kart(KartX); var K = new Dugum().Dolu(); if (S3 == null) Resim(K); K.Ekle(new Dugum().Dolu().Cek(Sahne).Ad("sahne")); if (pn == "foto") return K.Ekle(FotoCubugu()); if (pn == "fotoGor") return K.Ekle(FotoPencere());
            Kimlik(K); Kart(K); if (pn == "sec") { } /* seçim şeridi altta durur, düğmeler altından görünmesin */ else if (baska != null) Dip(K); else AltDugmeler(K); Unvan(K); if (pn == "sec") K.Ekle(Serit()); else if (pn.Length > 0) K.Ekle(Pencereler()); return K;
        }
        /// <summary>3B sahne yokken: çizilmiş garaj ve küçük resimler aynı yerlerde.</summary>
        void Resim(Dugum K)
        {
            float y0 = G.YKaydir(kay); K.Ekle(Dugum.Res("Arayuz/Kart/garaj66", Sigdir.Doldur).En(GarajDuzen.ResEn * u).Boy(GarajDuzen.ResBoy * u).Mutlak((GarajDuzen.ResY - y0) * u, float.NaN, float.NaN, (GarajDuzen.ResX - G.X) * u)); var C = Araclar(); var R = Raflar();
            for (int i = 2; i >= 0; i--) if (C[i].Length > 0) { var a = GarajDuzen.Araclar[i]; K.Ekle(Dugum.Res("Arayuz/Esya/arac_" + C[i], Sigdir.Icer).En(a.En * u).Boy(a.Boy * 1.15f * u).Mutlak((a.Y - a.Boy * 1.08f - y0) * u, float.NaN, float.NaN, (a.X - a.En / 2 - G.X) * u)); }
            if (baska == null || baska.Karakter != null) { float kb = 640 * u; K.Ekle(Dugum.Res("Arayuz/Esya/kar_" + (EsyaKatalogu.Bul("c:" + (baska != null ? baska.Karakter : P.Karakter))?.Bolum ?? "asker"), Sigdir.Icer).En(kb * .6f).Boy(kb).Mutlak((GarajDuzen.KarY - y0) * u - kb, float.NaN, float.NaN, (G.KarakterX - G.X) * u - kb * .3f)); }
            for (int i = 0; i < R.Count && i < 4; i++) { var s = GarajDuzen.Silahlar[i]; float w = s.En * G.SilahKat * u; K.Ekle(RafResim(R[i]).En(w).Boy(w * .42f).Mutlak((s.Y - y0) * u - w * .21f, float.NaN, float.NaN, (G.SilahX(i) - G.X) * u - w / 2).Don(s.Yon > 0 ? -s.Egim : s.Egim)); }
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
        void Kimlik(Dugum K)
        {
            float x0 = Y.GS; string ark = ArkaGor, un = UnvanGor; string ulke = baska != null ? baska.Ulke : A.Hesap.Bilgi.Ulke; Action ac = baska != null ? () => O.KartAc(baska.Gid) : (Action)(() => Ac("duzen"));
            if (ark.Length > 0)
            {   // süs yalnız çerçeveyi, adı ve numarayı kaplar; sağı solarak biter
                float ay = Math.Max(15, 38 * u), sy = Math.Max(12, 29 * u), iy = Math.Max(11.5f, 27 * u), ad = YaziOlcu.En(Ad, Tip.C7, ay) + YaziOlcu.En("Sv. " + Sv, Tip.C7, sy) + 80 * u, no = YaziOlcu.En("ID " + Gid + "Çevrim dışı", Tip.C6, iy) + 24 * u, sus = Math.Min(134 * u + Math.Max(ad, no) + 60 * u, 640 * u);
                K.Ekle(new Dugum().En(sus).Boy(112 * u).Mutlak(11 * u, float.NaN, float.NaN, x0 + 16 * u).Cizim(SusCiz, "Arayuz/Rp/ar_" + ark));
            }
            else K.Ekle(new Dugum().En(x0 + 560 * u).Boy(190 * u).Mutlak(0, float.NaN, float.NaN, 0).Zemin("radial-gradient(100% 100% at 0 0,rgba(6,8,12,.62),rgba(6,8,12,.28) 55%,transparent 78%)"));
            K.Ekle(new Dugum().En(102 * u).Boy(106 * u).Mutlak(14 * u, float.NaN, float.NaN, x0 + 22 * u).Ekle(Dugum.Sim("pf_cerceve", 106 * u).Mutlak(0, float.NaN, float.NaN, 0), Dugum.Satir(Oge.Rozet(Kd, 66 * u)).Ortala().Yer(new Olcu(0, 18), new Olcu(0, 16), new Olcu(0, 17), new Olcu(0, 16))).Tikla(ac).Ad("rozet"));
            float ab = Math.Max(15, 38 * u); var by = Oge.Bayrak(ulke, Math.Max(11, 25 * u)); if (by != null && baska == null) by.Tikla(() => Ac("bayrak")).Ad("bayrak");
            K.Ekle(Dugum.Satir(by, Dugum.Yaz(Ad, ab, Tip.C7, "#fff").Lh(1.15f).Tek().YGolge("0 1px 3px rgba(0,0,0,.85)").Kucul(1), new Dugum().En(1).Boy(24 * u).Dis(0, 5 * u).Kucul(0).Zemin("rgba(255,255,255,.65)"), Dugum.Yaz("Sv. " + Sv, Math.Max(12, 29 * u), Tip.C7, "#ffc845").Italik().Lh(1.1f).Tek().Kucul(0).Ic(0, 6 * u, 0, 0).YGolge("0 1px 3px rgba(0,0,0,.85)")).Diz(Hiza.Orta).Bosluk(11 * u).Boy(46 * u).EnCok(520 * u).Mutlak(20 * u, float.NaN, float.NaN, x0 + 134 * u)
                .Ekle(new Dugum().Boy(1).Mutlak(float.NaN, 0, -3 * u, 0).Zemin("linear-gradient(90deg,rgba(255,255,255,.45),rgba(255,255,255,.12))")).Tikla(ac).Ad("kimlik"));
            float ib = Math.Max(11.5f, 27 * u); var id = Dugum.Satir(Dugum.Yaz("ID", ib * .76f, Tip.C6, "#fff").Lh(1).Tek(), Dugum.Yaz(Gid, ib, Tip.C6, "#fff").Lh(1).Tek().YGolge("0 1px 3px rgba(0,0,0,.9)")).Diz(Hiza.Orta).Bosluk(6 * u).Boy(34 * u).Mutlak(72 * u, float.NaN, float.NaN, x0 + 134 * u).Tikla(() => { Y.Cihaz.PanoYaz(Gid); Y.Uyari("Oyuncu numarası kopyalandı"); }).Ad("kopya");
            if (baska != null) id.Ekle(Dugum.Yaz(baska.Cevrimici == 1 ? "Lobide" : baska.Cevrimici == 2 ? "Maçta" : "Çevrim dışı", ib * .86f, Tip.C6, baska.Cevrimici == 1 ? "#7de08a" : baska.Cevrimici == 2 ? "#ffb45a" : "#9aa3b5").Lh(1).Tek().Dis(0, 0, 0, 8 * u)); K.Ekle(id);
            if (un.Length > 0 && Kd >= 40) K.Ekle(Dugum.Yaz(EsyaResim.UnvanAdi(un), Math.Max(11, 24 * u), Tip.C7, "#fff").Lh(1.4f).Ara(.4f).Tek().Ic(0, 14 * u).Zemin("linear-gradient(90deg,#c23a86,#8b3c9c 70%,rgba(139,60,156,.1))").KenarS(2, "#f3bba0").Mutlak(114 * u, float.NaN, float.NaN, x0 + 134 * u));
            float eb = Math.Max(20, 46 * u); K.Ekle(Dugum.Satir(Dugum.Sim("ev", eb, "#fff").Saydam(.72f)).Ortala().En(eb + 28).Boy(eb + 22).Mutlak(134 * u - 6, float.NaN, float.NaN, x0 + 50 * u - 14).Tikla(Kapat).Ad("geri"));
        }
        static readonly float Egim = (float)Math.Tan(9.3 * Math.PI / 180);
        /// <summary>Sağ üstteki eğik rütbe kartı: maç, galibiyet, K/D; dokununca maç geçmişi.</summary>
        void Kart(Dugum K)
        {
            float w = 386 * u, h = 224 * u, sk = w * Egim; bool giz = baska != null && baska.Gizli; int mac = baska != null ? baska.Mac : P.Mac, win = baska != null ? baska.Galibiyet : P.Galibiyet, kill = baska != null ? baska.Oldurme : P.Oldurme, olum = baska != null ? baska.Olum : P.Olum;
            Dugum Eg(string z, float ic) => new Dugum().Mutlak(ic - sk / 2, ic, ic - sk / 2, ic).Zemin(z).Cokgen((a, b) => { float e = a * Egim, k = Math.Min(18 * u, b * .2f), q = k * .3f; float Yy(float x) => (a - x) * Egim; return new[] { 0, Yy(0) + k, q, Yy(q) + q, k, Yy(k), a - k, Yy(a - k), a - q, Yy(a - q) + q, a, k, a, b - e - k, a - q, b - e + Yy(a - q) - q, a - k, b - e + Yy(a - k), k, b - e + Yy(k), q, b - e + Yy(q) - q, 0, b - k }; });
            var d = new Dugum().En(w).Boy(h).Mutlak(40 * u, Y.GR + 20 * u).Tikla(() => Y.Ac(new MacGecmisiEkrani { baska = baska })).Ad("gec").Ekle(Eg("#c39a45", 0), Eg("linear-gradient(150deg,#1a2230,#0c111b 45%,#080c14)", Math.Max(1.2f, 2.2f * u)));
            float K_(float x) => (w / 2 - x) * Egim; float rb = 150 * u; d.Ekle(Oge.Rozet(Kd, rb).Mutlak(h / 2 - rb / 2 + K_(86 * u), float.NaN, float.NaN, 86 * u - rb / 2), new Dugum().En(1).Boy(182 * u).Mutlak(21 * u + K_(172 * u), float.NaN, float.NaN, 172 * u).Zemin("rgba(214,176,92,.75)"));
            float sh = 182 * u / 3, xs = 188 * u, sw = 176 * u; string[] ad = { "Maç", "Galibiyet", "K/D" }, v = { Kit.Sayi(mac), Kit.Sayi(win), (kill / (double)Math.Max(1, olum)).ToString("0.00", Kit.Tr) };
            for (int i = 0; i < 3; i++) d.Ekle(Dugum.Satir(Dugum.Yaz(ad[i], Math.Max(11, 31 * u), Tip.C6, "#fff").Lh(1).Tek(), new Dugum().Esne(), giz ? Dugum.Sim("kilit", 28 * u, "#fff") : Dugum.Yaz(v[i], Math.Max(12, 37 * u), Tip.C7, "#fff").Lh(1).Tek()).Diz(Hiza.Orta).En(sw).Boy(sh).KenarU(i > 0 ? 1 : 0, "rgba(214,176,92,.5)").Mutlak(21 * u + i * sh + K_(xs + sw / 2), float.NaN, float.NaN, xs).Don(-9.3f)); K.Ekle(d);
        }
        float AltY => Math.Max(16 * u, Y.GA + 2); float SolX => Y.GS + Math.Max(8, 24 * u);
        void AltDugmeler(Dugum K)
        {
            Dugum B(string ad, string sim, Action a, string k) => Dugum.Satir(Dugum.Sim(sim, 17, "#e2b856"), Dugum.Yaz(ad, 14, Tip.C6, "#f1f4f9").Lh(1).Tek()).Diz(Hiza.Orta).Bosluk(7).Boy(36).Ic(0, 12, 0, 9).Kose(6).Zemin("linear-gradient(rgba(24,31,44,.88),rgba(9,12,19,.9))").Kenar(1, "rgba(214,176,92,.6)").Tikla(a).Ad(k);
            K.Ekle(Dugum.Satir(B("Sezon ve rütbe", "pf_puan", () => O.Sayfa("rutbe"), "kad"), B("Karakter", "pf_ark", () => O.Sayfa("karakter"), "kar"), B("Seviye", "pf_pop", () => Ac("seviye"), "seviye")).Bosluk(6).Mutlak(float.NaN, float.NaN, AltY, SolX));
        }
        bool GelenIstek { get { gelen.Clear(); A.Arkadaslar.GelenIstekler(gelen); foreach (var k in gelen) if (k.Gid == baska.Gid) return true; return false; } }
        readonly List<LobiKisi> gelen = new List<LobiKisi>();
        /// <summary>Başkasının profilinde alttaki simgeler.</summary>
        void Dip(Dugum K)
        {
            string g = baska.Gid, ad = baska.Ad; var fr = A.Arkadaslar; bool ark = fr.Arkadas(g), git = fr.IstekGitti(g), gel = !ark && !git && GelenIstek, begendim = bas != null && bas.BugunBegendim; var d = Dugum.Satir().Diz(Hiza.Orta).Bosluk(8).Mutlak(float.NaN, float.NaN, AltY, SolX);
            void B(string k, string sim, Action a, bool on = false, string say = null) => d.Ekle(Dugum.Satir(Dugum.Sim(sim, 17, on ? "#ffc845" : "#eef2f8")).Ortala().Kare(32).Kose(8).Kucul(0).Zemin("rgba(10,13,20,.66)").Kenar(1, on ? "#c39a45" : "rgba(255,255,255,.22)").Ekle(say != null ? Dugum.Yaz(say, 11, Tip.C7, "#150f02").Lh(1.36f).Tek().YOrta().Ic(0, 3).EnAz(15).Kose(8).Zemin("#c39a45").Mutlak(-6, -5) : null).Tikla(a).Ad(k));
            B("begen", "pf_beg", Begen, begendim, bas != null && bas.Begeni > 0 ? Kisa(bas.Begeni) : null); B("yaz", "pf_msj", () => { if (!fr.Arkadas(g)) { Y.Uyari("Özel mesaj yalnız arkadaşlara gider. Önce arkadaş ekle."); return; } Kapat(); O.SohbetAc(g); });
            if (ark) B("arkadas", "pf_ark", () => Y.Uyari(ad + " arkadaşın")); else if (git) B("arkadas", "pf_bek", () => Y.Uyari("Arkadaşlık isteğin gitti, yanıt bekleniyor")); else B("ekle", "pf_ekle", () => { if (gel) fr.Kabul(g); else fr.IstekYolla(g, ad); Yenile(); });
            B("dav", "pf_dav", Davet); B("bildir", "pf_bil", () => Ac("bildir")); if (A.Hesap.Bilgi.Yonetici) B("yonet", "pf_yon", () => { yonet = new HesapYonetimi(this, g); Ac("yonet"); }); if (bas != null && bas.VitrinGizli) d.Ekle(Dugum.Satir(Dugum.Sim("kilit", 13, "#dfe5ee"), Dugum.Yaz("Vitrin gizli", 13, Tip.C6, "#dfe5ee").Lh(1.2f).Tek().YGolge("0 1px 3px #000")).Diz(Hiza.Orta).Bosluk(5)); K.Ekle(d);
        }
        void Begen() { if (bas != null && bas.BugunBegendim) { Y.Uyari("Bu oyuncuyu bugün beğendin, yarın yine beğenebilirsin"); return; } Is(async () => { int n = await A.Istatistik.Begen(baska.Gid); if (bas == null) bas = new SalonGorunumu(); bas.Begeni = n; bas.BugunBegendim = true; Y.Uyari(baska.Ad + " beğenildi"); }); }
        void Davet()
        {
            string g = baska.Gid; foreach (var m in A.Lobi.Uyeler) if (m.Gid == g) { Y.Uyari("Bu oyuncu zaten takımında"); return; } if (baska.Cevrimici != 1) { Y.Uyari(baska.Cevrimici == 2 ? "Oyuncu şu an maçta, bitince davet edebilirsin" : "Oyuncu çevrim dışı, davet gönderilemez"); return; }
            Is(async () => { await A.Lobi.DavetEt(g); O.davetli[g] = Y.Zaman; Y.Uyari("Takım daveti gönderildi"); });
        }
        /// <summary>Fatih, As Hâkimi ya da RP ünvanı: karakterin başının üstünde.</summary>
        void Unvan(Dugum K)
        {
            bool f = Kd >= 100, h = Kd >= 40 && !f; string un = f || h ? "" : UnvanGor; if (!f && !h && un.Length == 0) return; float x, y; if (S3 != null) { if (!S3.Kafa(out x, out y)) return; } else G.Kafa(1.8f, kay, out x, out y);
            string z = un.Length > 0 ? "linear-gradient(90deg,#8e2f8a,#e0569f 45%,#8e2f8a)" : h ? "linear-gradient(90deg,#1c0c2c,#5a1a34 45%,#2a0d1c)" : "linear-gradient(90deg,#5d060b,#b3141c 45%,#7d0a10)", c = un.Length > 0 ? "linear-gradient(90deg,#c98a72,#ffe3d4 50%,#c98a72)" : "linear-gradient(90deg,#a8762a,#ffe7a0 50%,#a8762a)"; int s = A.Rutbe.SezonNo;
            Func<float, float, float[]> ck = (a, b) => new[] { 0, 0, a, 0, a - 11, b / 2, a, b, 0, b, 8, b / 2 }; var ic = Dugum.Satir(un.Length > 0 ? Dugum.Res("Arayuz/Rp/kelebek_tam", Sigdir.Icer).En(36).Boy(28).Dis(0, 0, 0, 10) : Oge.Rozet(Kd, 30, false).Dis(0, 0, 0, 8), Dugum.Yaz(un.Length > 0 ? EsyaResim.UnvanAdi(un) : f ? "FATİH" : "AS HÂKİMİ", 20, Tip.C7, un.Length > 0 ? "#fff" : "#ffe08a").Lh(1).Ara(1.2f).Tek().YGolge("0 1px 2px rgba(60,10,10,.8)"), f && s > 0 ? Dugum.Yaz(s + ". SEZON", 12, Tip.C6, "#ffe2a0").Lh(1).Tek() : null).Diz(Hiza.Orta).Bosluk(5).Boy(34).Ic(0, 20, 0, 6);
            K.Ekle(ic.Basa(new Dugum().Dolu().Zemin(c).Cokgen(ck).Ekle(new Dugum().Mutlak(1.5f, 0, 1.5f, 0).Zemin(z).Cokgen(ck))).Mutlak(Math.Max(38, y), float.NaN, float.NaN, x).Otele(-50, -100));
        }
        Dugum Serit()
        {
            var R = Raflar(); var C = Araclar(); bool s = secTur == 's'; var kutu = Dugum.Satir().Bosluk(5).Kaydir("gDs", 2).Boy(60).Dis(s ? 6 : 0, 0, 0, 0);
            void K(string k, Dugum resim, string ad, int n) { bool on = n == secYer; kutu.Ekle(Dugum.Sutun(Dugum.Satir(resim.En(88).Boy(42)).Ortala().Esne(), Dugum.Yaz(ad, 12, Tip.C6, "#e6eaf1").Lh(1.16f).Tek().EnCok(92).YOrta()).Diz(Hiza.Orta).En(98).Boy(60).Kucul(0).Kose(6).Kirp().Zemin(on ? "rgba(255,200,69,.14)" : "rgba(255,255,255,.07)").Kenar(1.5f, on ? "#ffc845" : "transparent").Ekle(n >= 0 && !on ? Dugum.Yaz(s ? YerS[n] : YerA[n], 10.5f, Tip.C6, "#ffc845").Lh(1.33f).Tek().Ic(0, 4).Kose(3).Zemin("rgba(0,0,0,.72)").Mutlak(2, 2) : null).Tikla(() => Sec(k)).Ad("sr:" + k)); }
            Dugum al = null; if (s) { al = Dugum.Satir().Bosluk(5).Kaydir("gSl", 2).Boy(28); foreach (var x in Aletler()) { string a = x; bool on = a == secAlet; al.Ekle(Dugum.Yaz(AletAdi(a), 14, Tip.C6, on ? "#160f02" : "#c3cbd8").Lh(1).Tek().YOrta().Boy(28).Ic(7, 11).Kose(5).Kucul(0).Zemin(on ? "#d9ad4e" : "rgba(255,255,255,.07)").Tikla(() => { secAlet = a; kayma["gDs"] = 0; Sec(a + "|" + D.Desen(a)); Yenile(); }).Ad("sg:" + a)); } foreach (var (id, ad) in Desenleri(secAlet)) K(secAlet + "|" + id, RafResim(secAlet + "|" + id), ad, R.IndexOf(secAlet + "|" + id)); }
            else foreach (var a in AracListe()) K(a, Dugum.Res("Arayuz/Esya/arac_" + a, Sigdir.Icer), EsyaResim.AracAdi(a), Array.IndexOf(C, a));
            return Dugum.Sutun(al, kutu).Mutlak(float.NaN, 0, 0, 0).Ic(6, Y.GR + 52, Math.Max(6, Y.GA), Y.GS + 10).Zemin("linear-gradient(rgba(9,12,19,.80),rgba(9,12,19,.95))").KenarU(1, "rgba(214,176,92,.7)").Tikla(() => { }, true).Ekle(Kit.Carpi(Kapa, 44).Mutlak(2, Y.GR + 4).Ad("seritkapat"));
        }
    }
}
