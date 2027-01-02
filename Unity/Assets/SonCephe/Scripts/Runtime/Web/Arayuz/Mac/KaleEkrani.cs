using System.Collections.Generic;
using SonCephe.Web.Ag;
using SonCephe.Web.Oyun;
using SonCephe.Web.Savas;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Çanakkale'nin ele geçirilen kalesi (web/kale56ui.js) ve revir (can55.js): pusulanın solundaki durum satırı, ele geçirme halkası, ortaklık ve destek düğmeleri, duyuru şeridi, roller, revirde iyileşme paneli.
    /// Haritadaki "kale" ve ortak noktalarını da buradan yazar (D.haritaNoktalari).
    /// </summary>
    public sealed class KaleEkrani : HudEkrani
    {
        const string Dost = "#62e57a", Rakip = "#ff6a55", Bos = "#ffd24a", Kalkan = "#7cc8ff"; const int Destek = 8; public override int Kat => -9;
        /// <summary>Kalenin ortası; haritadaki "kale" noktasından okunur, yoksa harita bilgisinden.</summary>
        public Vector3? Yer; KaleBilgisi k => H.M != null ? H.M.Kale : null; float acT, bitT = -1, gost = -99, bek = -9, istek = -9, uyT = -9, sozBit = -9, seritT = -9, seritBas, ucT, yt, desT = -99, halkaG; string soz = ""; bool sozUy; int uyKat; float uyYon; bool uyBek; KaleAlinma halka = new KaleAlinma { Takim = -1 }; KaleIstegi[] istekler = new KaleIstegi[0]; KaleDaveti? davet; float davetT; KaleCagrisi? cagri; string imza = "", altImza = "";
        struct Duyuru { public string bas, alt, renk; public float sn; } readonly List<Duyuru> kuyruk = new List<Duyuru>(); Duyuru? acik; Dugum kap, yazi, sayi, yay, yuzde, sozD, davSn, revCubuk, revYol; float sonYay = -1; int eskiSahip = -1; bool eskiBiz, basD;
        // revir
        public sealed class Yatan { public RevirKaydi r; public float t; } readonly Dictionary<int, Yatan> yatan = new Dictionary<int, Yatan>(); public int Hak = 1; public bool Kapali; float revirT = -1; readonly Dictionary<int, string> rol = new Dictionary<int, string>();
        static readonly Dictionary<string, string> RolAd = new Dictionary<string, string> { { "komutan", "Komutan" }, { "cavus", "Çavuş" }, { "asker", "Asker" }, { "tankci", "Tankçı" } };
        public string Rol(int no) => rol.TryGetValue(no, out var r) && RolAd.ContainsKey(r) ? r : null; public static string RolAdi(string r) => RolAd.TryGetValue(r, out var a) ? a : "";

        /// <summary>Kale satırının sağdan uzaklığı; oyuncu mini haritayı ortaya koyduysa satır onun soluna kayar.</summary>
        float KaleSag(float w)
        {
            float sag = H.Y.En / 2 + 30; if (!H.Gorunur("mm") || !H.YerBul("mm", out float x, out float y, out float s, out _)) return sag; float r = 52 * s, u = 34 + H.Y.GU; if (y - r > u + 62 || y + r < u) return sag; float bx = H.Y.En - sag; return bx > x - r - 6 && bx - w < x + r ? H.Y.En - (x - r - 6) : sag;
        }

        bool Biz(KaleBilgisi b) => b != null && b.Durum == KaleDurumu.Alindi && Tarafta(b, H.M.Baslangic.Takim); static bool Tarafta(KaleBilgisi b, int tk) => tk == b.Sahip || System.Array.IndexOf(b.Ortaklar, tk) >= 0;
        bool Komutanim(KaleBilgisi b) => b.Durum == KaleDurumu.Alindi && b.Komutan == H.M.Ben; int Taraf(KaleBilgisi b) => b.Durum == KaleDurumu.Alindi ? 1 + b.Ortaklar.Length : 0;
        string RenkAl(KaleBilgisi b) => b.Durum == KaleDurumu.Kilitli ? Kalkan : b.Durum == KaleDurumu.Acik ? Bos : Biz(b) ? Dost : Rakip;
        float Kalan() => k.Durum == KaleDurumu.Kilitli ? Mathf.Max(0, acT - H.Zaman) : 0; void Soz(string t, float sn = 3.2f, bool uy = false) { soz = t; sozUy = uy; sozBit = H.Zaman + sn; Yenile(); }
        void Duyur(string b, string alt, string renk, float sn = 5) { kuyruk.Add(new Duyuru { bas = b, alt = alt ?? "", renk = renk, sn = sn }); if (kuyruk.Count > 4) kuyruk.RemoveAt(0); }

        public override void Acildi()
        {
            var m = H.M; if (m == null) return; m.KaleDegisti += Kale; m.KaleAlinmasi += Alinma; m.KaleOrtaklikYaniti += Yanit; m.KaleDestekDaveti += Davet; m.KaleDestekCagrisi += Cagri; m.KaleIstekleri += Istekler; m.KaleYonuDegisti += Yon; m.SavasBasladi += Savas; m.KalanCan += CanSayi; m.RevireYatti += Yatti; m.RevirIptal += Iptal; m.YenidenDogdu += Dogdu; m.RevirdenKalktim += Kalktim; m.KisiselUcagaBindim += Ucaga;
            var s = m.Baslangic != null ? m.Baslangic.Savas : null; if (s != null) Savas(s);
        }
        public override void Kapandi()
        {
            var m = H.M; if (m == null) return; m.KaleDegisti -= Kale; m.KaleAlinmasi -= Alinma; m.KaleOrtaklikYaniti -= Yanit; m.KaleDestekDaveti -= Davet; m.KaleDestekCagrisi -= Cagri; m.KaleIstekleri -= Istekler; m.KaleYonuDegisti -= Yon; m.SavasBasladi -= Savas; m.KalanCan -= CanSayi; m.RevireYatti -= Yatti; m.RevirIptal -= Iptal; m.YenidenDogdu -= Dogdu; m.RevirdenKalktim -= Kalktim; m.KisiselUcagaBindim -= Ucaga;
        }
        void Savas(SavasBilgisi s)
        {
            if (s.Kale != null) { if (!basD && s.Kale.Durum == KaleDurumu.Acik && !(H.M.SavasSn > 90)) Duyur("Ortadaki kaleyi ele geçir!", "Kalede 15 saniye rakipsiz kalan takım alır", Bos, 6); basD = true; Sureler(s.Kale); eskiSahip = s.Kale.Sahip; eskiBiz = Biz(s.Kale); } if (s.Roller.Count > 0) { rol.Clear(); foreach (var r in s.Roller) rol[r.Key] = r.Value; if (rol.TryGetValue(H.M.Ben, out var b) && RolAd.ContainsKey(b)) H.Mesaj("Rolün: " + RolAd[b], 3.5f); } if (s.DogmaHakki > 0) Hak = s.DogmaHakki; foreach (var r in s.Revir) Yatti(r); Yenile();
        }
        void Sureler(KaleBilgisi b) { if (b.Durum == KaleDurumu.Kilitli) acT = H.Zaman + b.AcilisSn; bitT = b.SonSn >= 0 ? H.Zaman + b.SonSn : -1; }

        // ---------------------------------------------------------------- sunucudan gelenler
        void Kale(KaleBilgisi b)
        {
            bool bizdi = eskiBiz, biz = Biz(b); int sahip = eskiSahip; eskiBiz = biz; eskiSahip = b.Sahip; Sureler(b); if (b.Durum != KaleDurumu.Alindi || !Komutanim(b)) { istekler = new KaleIstegi[0]; cagri = null; } if (b.Durum != KaleDurumu.Alindi || biz) davet = null; if (b.Durum != KaleDurumu.Alindi || !biz) uyT = -9; if (b.Durum != KaleDurumu.Alindi || biz || b.Sahip != sahip) istek = -9; if (b.Durum == KaleDurumu.Alindi && b.Sahip != sahip) halka = new KaleAlinma { Takim = -1 };
            string ad = b.SahipAd; bool sizin = b.Sahip == H.M.Baslangic.Takim; if (b.Olay == "aldi" || b.Olay == "geri" || b.Olay == "ortak" || b.Olay == "dagildi" || b.Olay == "devir") gost = H.Zaman;
            switch (b.Olay)
            {
                case "k60": Duyur("Kalenin kalkanı 1 dakika sonra kalkıyor", "Haritanın ortası", Kalkan, 4); break; case "acildi": Duyur("Kalkan kalktı · kale açıldı", "Kaleyi ele geçiren takım savunur", Bos); break;
                case "aldi": case "geri": Duyur(ad + " komutanın takımı kaleyi ele geçirdi", sizin ? "Kale sizin: son kişiye kadar koruyun" : bizdi ? "Kaleyi kaybettiniz: geri alın" : b.EskiAd.Length > 0 ? b.EskiAd + " takımından aldı · saldır ya da ortak ol" : "Saldır ya da ortak ol", sizin ? Dost : Rakip, 6); break;
                case "ortak": { int n = 0; foreach (var (tk, a, _) in Yeni(b)) { if (n++ > 1) break; bool ben = tk == H.M.Baslangic.Takim; Duyur(a + " komutanın takımı " + ad + " komutanla ortak oldu", ben ? "Artık kaleyi birlikte koruyorsunuz" : biz ? b.TarafSayisi + " kişi kaleyi koruyor" : "", biz ? Dost : Rakip); } break; }
                case "destek": { var L = Yeni(b); bool ben = false; int kac = 0; foreach (var (tk, _, n) in L) { if (tk == H.M.Baslangic.Takim) ben = true; kac += n; } if (biz) gost = H.Zaman; if (ben) Duyur("Kaleye desteğe katıldın", ad + " komutanla birlikte koruyun", Dost); else if (biz) Soz("Destek geldi: " + (L.Count > 0 ? L[0].ad : "") + (kac > 1 ? " · " + kac + " kişi" : "") + " · " + b.Destek + "/" + Destek); else if (H.Zaman > desT) { desT = H.Zaman + 45; Duyur(ad + " komutana destek geliyor", "", Rakip, 3.5f); } break; }
                case "devir": Duyur("Kalenin komutası " + ad + " komutana geçti", "", biz ? Dost : Rakip); break; case "bos": Duyur("Kale sahipsiz kaldı", "Kaleyi ele geçir", Bos); break; case "son": Duyur("Geriye yalnız ortaklar kaldı", "Ortaklık " + Mathf.RoundToInt(b.SonSn > 0 ? b.SonSn : 20) + " sn sonra bitiyor", Bos); break; case "dagildi": Duyur("Ortaklık bitti", "Son takım kalana kadar savaş", Rakip); break;
            }
            Yenile();
        }
        static List<(int tk, string ad, int n)> Yeni(KaleBilgisi b) { var L = new List<(int, string, int)>(); if (b.YeniOrtaklar != null) foreach (var o in b.YeniOrtaklar) L.Add((o.Takim, o.Ad, o.Yasayan)); return L; }
        void Alinma(KaleAlinma a) { if (halka.Takim != a.Takim) halkaG = a.Oran; halka = a; Yenile(); }
        void Istekler(KaleIstegi[] L) { bool yeni = false; foreach (var q in L) { bool v = false; foreach (var o in istekler) if (o.Takim == q.Takim) v = true; if (!v) yeni = true; } istekler = L; if (yeni) gost = H.Zaman; Yenile(); }
        void Davet(KaleDaveti d)
        {
            bool v = davet.HasValue; if (d.Son.Length > 0) { davet = null; string t = d.Son == "sure" ? v ? "Destek davetinin süresi doldu" : null : d.Son == "gecti" ? "Davet artık geçerli değil" : d.Son == "dolu" ? "Kalenin desteği doldu" : d.Son == "dustu" ? v ? "Kale el değiştirdi, davet düştü" : null : d.Son == "kilit" && v ? "Artık ortak olunamaz" : null; if (t != null) Soz(t); } else if (!Biz(k)) { davet = d; davetT = H.Zaman + (d.Sn > 0 ? d.Sn : 12); } Yenile();
        }
        void Cagri(KaleCagrisi c) { bool bit = c.Bitis.Length > 0; cagri = bit ? (KaleCagrisi?)null : c; gost = H.Zaman; if (bit) Soz(c.Bitis == "dolu" ? "Destek tamam: " + c.Destek + " kişi geldi" : c.Sayi > 0 ? c.Sayi + " kişi geldi · çağrılacak başka kimse yok" : "Çağrıya katılan olmadı", 4); Yenile(); }
        void Yon(KaleYonu y) { if (!Biz(k) || !Canli_()) return; uyT = H.Zaman; uyKat = y.Kat; uyYon = y.Yon; uyBek = true; Soz("Düşman yaklaşıyor!", 3.2f, true); }
        void Yanit(KaleYaniti y)
        {
            istek = y.Neden == "gitti" ? H.Zaman + (y.Sn > 0 ? y.Sn : 20) : -9; string t = null; switch (y.Neden) { case "gitti": t = y.Ad + " komutana ortaklık isteği gitti"; break; case "red": t = y.Ad + " komutan ortaklığı kabul etmedi"; break; case "sure": t = "Ortaklık isteğine yanıt gelmedi"; break; case "dolu": t = "Kale dolu: daha fazla destek alınamaz"; break; case "kilit": t = "Artık ortak olunamaz"; break; case "bekle": t = "Biraz bekle"; break; case "erken": t = "Yeniden istemek için biraz bekle"; break; case "komutan": t = "Desteği yalnız kalenin komutanı çağırır"; break; case "cagsur": t = "Destek çağrısı sürüyor"; break; case "kimse": t = "Şu an çağrılacak kimse yok"; break; case "dustu": t = "Kale el değiştirdi, istek düştü"; break; } if (t != null) Soz(t, 3.4f); Yenile();
        }
        bool Canli_() => D.sag && !D.izliyor && !H.Revirde && !H.Ucus;

        // ---------------------------------------------------------------- revir ve haklar
        string HakYazi(int n) => Kapali ? "Son aşama: yeniden doğma kapandı" : n > 0 ? "Bir doğma hakkın daha var" : "Son canın: bir daha ölürsen elenirsin";
        void CanSayi(CanSayisi c) { Hak = c.Kalan; if (c.Kapandi && !Kapali) { Kapali = true; H.Mesaj("Son aşama: artık yeniden doğulmaz", 3.5f); } }
        void Yatti(RevirKaydi r) { yatan[r.Kisi] = new Yatan { r = r, t = H.Zaman - r.GecenSn }; if (r.Kisi == H.M.Ben) { Hak = r.KalanCan; H.Revirde = true; Yenile(); } }
        void Iptal(int i) { if (!yatan.Remove(i) || i != H.M.Ben) return; Yenile(); }
        void Dogdu(DogmaOlayi d) { yatan.Remove(d.Kisi); if (d.Kisi == H.M.Ben) return; if (H.M.Uye(d.Kisi) != null) H.Serit.Olay(H.KisiAdi(d.Kisi) + (d.Yerde ? " yeniden doğdu" : " revirden çıktı, yeniden atlıyor")); }
        void Kalktim(RevirdenCikis c) { Cik(c.KalanCan); string s = string.IsNullOrEmpty(c.Silah) || SilahVeri.Bul(c.Silah) == null ? null : SavasCantasi.EsyaAdi("w_" + c.Silah); H.Mesaj((Kapali || Hak > 0 ? HakYazi(Hak) : "Son canın!") + (s != null ? " Elinde " + s + " var" : " Silahını yakından topla"), 3.5f); }
        void Ucaga(int n, KisiselUcak u) { Cik(n); H.Mesaj(Kapali || Hak > 0 ? HakYazi(Hak) : "Son canın! Yeniden canlanma hakkın kalmadı", 3.5f); }
        void Cik(int n) { Hak = n; H.Revirde = false; revirT = -1; yatan.Remove(H.M.Ben); Yenile(); }
        /// <summary>Öldüm ama hakkım var: yeniden doğana kadar panel açık kalır (web can55 oldum; süreyi sunucu/can55.js DOG belirler, 6 sn).</summary>
        public void RevireGotur() { H.Revirde = true; revirT = H.Zaman; Yenile(); }

        // ---------------------------------------------------------------- çizim
        readonly Kalem kalem = new Kalem(); Renk halkaRenk; void HalkaCiz(Dugum d, SekilAgi a, float px) { kalem.Bas(a, 21, 21, 1, px); kalem.Cember(0, 0, 17.5f, 4.4f, "rgba(255,255,255,.22)"); if (halkaG > .002f) kalem.Yay(0, 0, 17.5f, -1.5708f, -1.5708f + 6.2832f * Mathf.Clamp01(halkaG), 4.4f, halkaRenk); }
        static string Dk(float sn) { int s = Mathf.CeilToInt(sn); return s / 60 + ":" + (s % 60).ToString("00"); }
        public override Dugum Ciz()
        {
            kap = yazi = sayi = yay = yuzde = sozD = davSn = revCubuk = null; sonYay = -1; var y = Yuzey(); if (H.M == null || H.MacBitti || H.Duzenleniyor) return y; if (H.Revirde) y.Ekle(Revir()); var b = k; bool oy = b != null && H.M.SavasSn >= 0; if (oy)
            {
                float w = Mathf.Max(128, Mathf.Min(184, H.Y.En * .5f - 244)); string r = RenkAl(b); var s = Dugum.Sutun().Diz(Hiza.Son).Bosluk(4).En(w).Mutlak(34 + H.Y.GU, KaleSag(w)); bool biz = Biz(b); int tf = Taraf(b); string ek = b.Durum == KaleDurumu.Kilitli ? Dk(Kalan()) : b.Durum == KaleDurumu.Acik ? "" : bitT > 0 ? "ortaklık " + Mathf.Max(0, Mathf.CeilToInt(bitT - H.Zaman)) + " sn" : biz ? b.TarafSayisi + "/" + b.Sinir : tf > 1 ? tf + " takım" : "";
                s.Ekle(kap = Dugum.Satir(Dugum.Sim(b.Durum == KaleDurumu.Kilitli ? "kalkan" : "kule", 13, r), yazi = Dugum.Yaz(b.Durum == KaleDurumu.Kilitli ? "KALKAN" : b.Durum == KaleDurumu.Acik ? "KALE BOŞ" : b.SahipAd, 13, Tip.C7, r).Tek().Ara(.39f).Lh(1.1f).EnAz(0), ek.Length > 0 ? sayi = Dugum.Yaz(ek, 13, Tip.C7, "#fff").Tek().Lh(1.1f) : null).Diz(Hiza.Orta).Bosluk(5).EnCok(w).Boy(21).Ic(0, 8, 0, 5).KenarS(3, r).Kose(2).Zemin("rgba(10,13,16,.62)"));
                if (HalkaVar(b, out bool bizim, out bool dr)) { string h = halka.Cekisme ? "#ffd24a" : dr ? Dost : Rakip; halkaRenk = h; yay = new Dugum().Kare(42).Cizim(HalkaCiz).Kose(21).Zemin("rgba(10,13,16,.6)"); s.Ekle(Dugum.Satir(Dugum.Yaz(halka.Cekisme ? "ÇEKİŞME VAR" : bizim ? "ELE GEÇİRİYORSUN" : biz ? "KALE ALINIYOR!" : "RAKİP ALIYOR", 13, Tip.C7, dr ? Dost : Rakip).Tek().Ara(.39f).Lh(1.1f).Ic(3, 7).Kose(2).Zemin("rgba(10,13,16,.62)"), yay.Ekle(Dugum.Satir(Dugum.Sim("kule", 17, dr ? Dost : Rakip)).Ortala().Dolu())).Diz(Hiza.Orta).Bosluk(7)); }
                if (sozBit > H.Zaman) s.Ekle(sozUy ? Dugum.Yaz(soz, 15, Tip.C7, "#ffd9d2").Tek().Lh(1.1f).Ic(4, 9).KenarS(3, Rakip).Kose(2).Zemin("rgba(70,14,8,.82)") : Dugum.Yaz(soz, 13, Tip.C6, "#fff").YSag().Lh(1.1f).Ic(3, 7).Kose(2).Zemin("rgba(10,13,16,.7)")); if (!H.Izle && !H.Revirde) Dugmeler(s, b, biz); y.Ekle(s);
            }
            if (acik.HasValue) { var a = acik.Value; float en = Mathf.Min(640, H.Y.En * .74f); bool kisa = H.Y.Boy <= 345; y.Ekle(Dugum.Satir(Dugum.Satir(Dugum.Sim("kule", kisa ? 24 : 30, a.renk), Dugum.Sutun(Dugum.Yaz(a.bas, kisa ? 18 : 21, Tip.C7, "#fff").Lh(1.08f), a.alt.Length > 0 ? Dugum.Yaz(a.alt, 14, Tip.C6, a.renk).Lh(1.1f).Dis(2, 0, 0, 0) : null).Kucul(1)).Diz(Hiza.Orta).Bosluk(11).EnCok(en).Ic(kisa ? 5 : 7, 34, kisa ? 5 : 8, 26).Zemin("linear-gradient(90deg,rgba(10,13,16,0),rgba(10,13,16,.86) 12%,rgba(10,13,16,.86) 88%,rgba(10,13,16,0))").KenarU(2, a.renk).KenarA(2, a.renk).Canlandir(Canli.SolukBelir, .2f)).Dagit(Dagit.Orta).Mutlak(103 + H.Y.GU, 0, float.NaN, 0)); }
            return y;
        }
        bool HalkaVar(KaleBilgisi b, out bool bizim, out bool dost) { bizim = halka.Takim == H.M.Baslangic.Takim; dost = bizim || b.Durum == KaleDurumu.Alindi && Biz(b) && Tarafta(b, halka.Takim); return halka.Takim >= 0 && b.Durum != KaleDurumu.Kilitli && (Uzak() < 130 || Biz(b)); }
        float Uzak() { if (!Yer.HasValue) return 1e9f; var p = H.GorusYeri - Yer.Value; return Mathf.Sqrt(p.x * p.x + p.z * p.z); }
        static Dugum Dg(string t, bool ok, System.Action a, bool sonuk = false) { var d = Dugum.Yaz(t, 14, Tip.C7, ok ? "#b9ffc6" : "#fff").Tek().YOrta().Ara(.42f).Lh(28 / 14f).EnAz(58).Ic(0, 8).Kose(4).Kenar(1.5f, ok ? "rgba(98,229,122,.85)" : "rgba(255,255,255,.4)").Zemin("rgba(13,16,20,.72)").Saydam(sonuk ? .5f : 1); if (a != null) d.Tikla(a); return d; }
        void Iste(System.Action a) { if (H.Zaman - bek < 1.2f) return; bek = H.Zaman; a(); Yenile(); }
        void Dugmeler(Dugum s, KaleBilgisi b, bool biz)
        {
            if (!Canli_()) return; var M = H.M; Dugum Satir(Dugum yz, System.Action e, System.Action h) => Dugum.Sutun(yz.YSag().Ic(3, 7).Kose(2).Zemin("rgba(10,13,16,.72)").Kendi(Hiza.Esnet), Dugum.Satir(Dg("KABUL", true, e), Dg("RET", false, h)).Bosluk(6)).Diz(Hiza.Son).Bosluk(4);
            if (davet.HasValue) { var d = davet.Value; davSn = Dugum.Yaz("", 13, Tip.C7, Bos).Tek(); s.Ekle(Satir(Dugum.Yaz(13, Tip.C6, "#fff", Dugum.P(d.Ad, "#ffe3a0", 13, Tip.C7), Dugum.P(" kaleye destek istiyor", "#fff", 13, Tip.C6)).Lh(1.1f), () => { davet = null; M.KaleDavetiYanitla(true); Soz("Kaleye desteğe gidiyorsun", 2.4f); }, () => { davet = null; M.KaleDavetiYanitla(false); Soz("Destek daveti geri çevrildi", 2.4f); }).Ekle(davSn)); return; }
            if (Komutanim(b) && istekler.Length > 0) { for (int i = 0; i < istekler.Length && i < 2; i++) { var q = istekler[i]; void C(bool e) { var L = new List<KaleIstegi>(istekler); L.RemoveAll(o => o.Takim == q.Takim); istekler = L.ToArray(); M.KaleIstegiYanitla(q.Takim, e); Yenile(); } s.Ekle(Satir(Dugum.Yaz(13, Tip.C6, "#fff", Dugum.P(q.Ad, "#ffe3a0", 13, Tip.C7), Dugum.P(" ortak olmak istiyor · " + q.Yasayan + " kişi", "#fff", 13, Tip.C6)).Lh(1.1f), () => C(true), () => C(false))); } return; }
            if (b.Durum != KaleDurumu.Alindi || b.OrtakKilitli || !(Uzak() < 260 || H.Zaman - gost < 25)) return; bool bk = H.Zaman - bek < 1.2f; if (!biz) { if (H.Zaman < istek) s.Ekle(Dg("YANIT BEKLENİYOR", true, null, true)); else s.Ekle(Dg("ORTAK OL", true, () => Iste(M.KaleOrtaklikIste), bk).Ad("kaleOrtak")); } else if (Komutanim(b) && cagri.HasValue) s.Ekle(Dg("DESTEK " + b.Destek + "/" + Destek + " · " + cagri.Value.Bekleyen + " DAVET", true, null, true)); else if (Komutanim(b) && b.TarafSayisi < b.Sinir && b.Destek < Destek) s.Ekle(Dg("DESTEK ÇAĞIR", true, () => Iste(M.KaleDestekCagir), bk).Ad("kaleDestek"));
        }
        Dugum Revir()
        {
            bool y = yatan.TryGetValue(H.M.Ben, out var h); float o = y ? (H.Zaman - h.t) / Mathf.Max(.1f, h.r.IyilesmeSn) : 0; string alt = y ? o < .3f ? "Doktor yanına geliyor" : "Doktor seni iyileştiriyor" : "Haritanın rasgele bir yerinde doğacaksın";
            return new Dugum().Dolu().Ekle(Dugum.Satir(Dugum.Sutun(Dugum.Yaz(y ? "REVİR" : "YENİDEN DOĞUYORSUN", 19, Tip.C7, "#f4f1e6").Tek().YOrta().Ara(.76f).Lh(1.1f), Dugum.Yaz(alt, 15, Tip.C6, "#f4f1e6").Tek().YOrta().Lh(1.25f).Dis(2, 0, 7, 0), revYol = new Dugum().Boy(5).Zemin("rgba(255,255,255,.18)").Ekle(revCubuk = new Dugum().Mutlak(0, float.NaN, 0, 0).En(238).Zemin("#7fd07a")), Dugum.Yaz(HakYazi(Hak), 13, Tip.C6, "#f0d79a").Tek().YOrta().Lh(1.25f).Dis(6, 0, 0, 0)).EnAz(270).Ic(9, 16, 10, 16).KenarU(3, "#c8372d").Zemin("rgba(16,18,16,.72)")).Dagit(Dagit.Orta).Mutlak(float.NaN, 0, Mathf.Max(16, H.Y.GA), 0),
                Dugum.Satir(Dugum.Sim("so_sol", 18), Dugum.Yaz("Lobi", 17, Tip.C7, "#fff").Tek().Lh(1)).Ortala().Bosluk(7).Boy(44).Ic(0, 20).Kose(5).Kenar(1, "rgba(255,207,87,.55)").Zemin("linear-gradient(rgba(33,38,43,.92),rgba(14,17,20,.92))").Mutlak(float.NaN, float.NaN, 26 + H.Y.GA, Mathf.Max(16, H.Y.GS + 6)).Tikla(H.Lobi).Ad("rvLobi"));
        }

        // ---------------------------------------------------------------- her kare
        int noktaT; static readonly string[] YonAd = { "önde", "sağda", "arkada", "solda" };
        public override void Kare(float dt)
        {
            if (H.M == null) return; if (dt > 0) { if (halka.Takim >= 0) halkaG += (halka.Oran - halkaG) * Mathf.Min(1, dt * 6); if (acik.HasValue && (H.Zaman > seritT || kuyruk.Count > 0 && H.Zaman > seritBas + 2.6f)) { acik = null; ucT = H.Zaman + .26f; Yenile(); } if (!acik.HasValue && kuyruk.Count > 0 && H.Zaman > ucT) { acik = kuyruk[0]; kuyruk.RemoveAt(0); seritBas = H.Zaman; seritT = H.Zaman + acik.Value.sn; Yenile(); } }
            if (yay != null && Mathf.Abs(halkaG - sonYay) > .004f) { sonYay = halkaG; yay.CizimYenile(); } if (revCubuk != null) { float o = yatan.TryGetValue(H.M.Ben, out var h) ? (H.Zaman - h.t) / Mathf.Max(.1f, h.r.IyilesmeSn) : Mathf.Min(1, (H.Zaman - revirT) / 6f); revCubuk.EnKoy(revYol.w * Mathf.Clamp01(o)); }
            if ((yt -= dt) > 0) return; yt = .12f; if (!Yer.HasValue) foreach (var n in D.haritaNoktalari) if (n.tur == "kale") { Yer = n.konum; break; } var b = k; if (b == null) return; if (davet.HasValue) { int sn = Mathf.CeilToInt(davetT - H.Zaman); if (sn <= 0) { davet = null; Yenile(); return; } if (davSn != null) davSn.YaziKoy(Sayilar.Al(sn) + " sn"); }
            // düşmanın yönü 1,5 sn sonra, oyuncunun o andaki bakışına göre söylenir
            if (uyBek && H.Zaman - uyT > 1.5f) { uyBek = false; if (uyKat != 0) Soz("Düşman " + (uyKat > 0 ? "yukarıda" : "aşağıda"), 2.6f, true); else { float f = Mathf.DeltaAngle(H.KameraYon, uyYon); int q = Mathf.RoundToInt(f / 90) & 3; Soz("Düşman " + YonAd[q], 2.6f, true); } }
            if (sayi != null) { if (b.Durum == KaleDurumu.Kilitli) { sayi.YaziKoy(Dk(Kalan())); bool acil = Kalan() <= 10; kap.SolmaKoy(acil && (int)(H.Zaman * 4) % 2 == 0 ? .55f : 1); } else if (bitT > 0) sayi.YaziKoy("ortaklık " + Mathf.Max(0, Mathf.CeilToInt(bitT - H.Zaman)) + " sn"); }
            HaritayaYaz(b); string i = (int)b.Durum + "|" + b.SahipAd + "|" + b.TarafSayisi + "|" + HalkaVar(b, out _, out _) + halka.Cekisme + "|" + (sozBit > H.Zaman) + "|" + H.Izle + H.Revirde + H.MacBitti + H.Duzenleniyor + Canli_() + "|" + (Uzak() < 260 || H.Zaman - gost < 25) + (H.Zaman - bek < 1.2f) + (H.Zaman < istek) + (H.M.SavasSn >= 0) + (H.Revirde && yatan.TryGetValue(H.M.Ben, out var v) ? H.Zaman - v.t < .3f * v.r.IyilesmeSn ? 1 : 2 : H.Zaman - revirT > 4.5f ? 3 : 4); if (i != imza) { bool ilk = imza.Length == 0; imza = i; if (dt > 0 || !ilk) Yenile(); }
        }
        void HaritayaYaz(KaleBilgisi b)
        {
            if (!Yer.HasValue) return; var L = D.haritaNoktalari; for (int i = L.Count - 1; i >= 0; i--) if (L[i].tur == "kale" || L[i].tur == "kalkan" || L[i].tur == "ortak") L.RemoveAt(i); if (b.Durum == KaleDurumu.Kilitli) L.Add(new HaritaNoktasi { tur = "kalkan", konum = Yer.Value, yon = 62 });
            if (Biz(b) && Taraf(b) > 1) foreach (var q in H.M.Kisiler) if (q != null && q.Sag && q.Takim != H.M.Baslangic.Takim && Tarafta(b, q.Takim) && H.KisiYeri(q.No, out var y, out _)) L.Add(new HaritaNoktasi { tur = "ortak", konum = y });
            L.Add(new HaritaNoktasi { tur = "kale", konum = Yer.Value, sonuk = b.Durum == KaleDurumu.Acik, benim = Biz(b), yon = b.Durum == KaleDurumu.Kilitli ? 1 : 0, yazi = b.Durum == KaleDurumu.Kilitli ? "" : b.Durum == KaleDurumu.Acik ? "KALE · sahipsiz" : "KALE · " + b.SahipAd });
        }
    }
}
