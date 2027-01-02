using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// HareketDurumu'nu Animator'a çevirir (HareketKurulumu'nun kurduğu WebHareket denetleyicisi). Yerel oyuncu, uzak oyuncu ve bot aynı kodu kullanır.
    /// Gidişin zamanı saatten değil gövdenin yolundan gelir (YurumeEvresi): ayak kaymaz. Zıplama gövdenin gerçek düşey hareketine, tırmanma ve yatma motorun evresine bağlıdır.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HareketAnimator : MonoBehaviour
    {
        [SerializeField] Animator m_Anim; public Animator Anim => m_Anim; public HareketIK ik;
        public readonly YurumeEvresi adim = new YurumeEvresi(); public readonly DonusTakibi donus = new DonusTakibi(); public readonly ZiplamaEvresi zipla = new ZiplamaEvresi(); public readonly UstGovde ust = new UstGovde();
        /// <summary>IK katmanının payları (aliKatman.js): ayak yalnız yerde, el silahtayken.</summary>
        public float AyakPay { get; private set; } public float ElPay { get; private set; } public HareketDurumu Son { get; private set; } public float SilahPay { get; private set; } public float NisanPay { get; private set; }
        /// <summary>Yumuşatılmış gidiş hızı (m/sn) ve yönü (rad, 0 ileri), depar payı, süren kol eyleminin payı.</summary>
        public float GidisHizi => (float)_hiz; public float GidisYonu => _hiz > .05 ? (float)Math.Atan2(_sag, _ileri) : 0f; public float DeparPay { get; private set; } public float EylemPay => _eyAg; /// <summary>Silahı tutan ellerin eyleme ayrılan payı: sol elle alırken sağ el silahta kalır, yerden alınan silahı eller doğrulurken kavrar.</summary>
        public float ElPayi(bool sag) => _e == "Al_Sol" ? sag ? 0f : _eyAg : _e == "Al_Silah" ? _eyAg * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.46f, .7f, EylemEvresi))) : _eyAg;
        /// <summary>Animator'ın bastığı ayak: 1 sol, 2 sağ (uzak oyuncunun adım sesi).</summary>
        public event Action<int> AyakBasti; public event Action<string> IsBitti;

        static readonly Dictionary<string, int> s_Ad = new Dictionary<string, int>(128); static int[] s_P; static readonly int s_Bos = Animator.StringToHash(HareketAdlari.Bos);
        static int H(string s) { if (!s_Ad.TryGetValue(s, out int h)) s_Ad[s] = h = Animator.StringToHash(s); return h; }
        static readonly int pSag = Animator.StringToHash(HareketAdlari.Sag), pIleri = Animator.StringToHash(HareketAdlari.Ileri), pHiz = Animator.StringToHash(HareketAdlari.Hiz), pCom = Animator.StringToHash(HareketAdlari.Com), pEvre = Animator.StringToHash(HareketAdlari.Evre), pNisan = Animator.StringToHash(HareketAdlari.Nisan), pYat = Animator.StringToHash(HareketAdlari.YatT), pYar = Animator.StringToHash(HareketAdlari.YarT), pKalk = Animator.StringToHash(HareketAdlari.KalkT),
            pZip = Animator.StringToHash(HareketAdlari.ZipT), pZipK = Animator.StringToHash(HareketAdlari.ZipK), pZX = Animator.StringToHash(HareketAdlari.ZipX), pZY = Animator.StringToHash(HareketAdlari.ZipY), pInis = Animator.StringToHash(HareketAdlari.InisT), pTir = Animator.StringToHash(HareketAdlari.TirT), pMer = Animator.StringToHash(HareketAdlari.MerT), pDon = Animator.StringToHash(HareketAdlari.DonT),
            pYuz = Animator.StringToHash(HareketAdlari.YuzT), pYG = Animator.StringToHash(HareketAdlari.YuzGit), pYD = Animator.StringToHash(HareketAdlari.YuzDal), pYK = Animator.StringToHash(HareketAdlari.YuzDik), pHX = Animator.StringToHash(HareketAdlari.HavaX), pHY = Animator.StringToHash(HareketAdlari.HavaY), pSil = Animator.StringToHash(HareketAdlari.SilT), pEyl = Animator.StringToHash(HareketAdlari.EylemT);
        static readonly string[] s_DonS = { "DonS45", "DonS90", "DonS135", "DonS180" }, s_DonL = { "DonL45", "DonL90", "DonL135", "DonL180" }, s_ComS = { "ComDonS45", "ComDonS90", "ComDonS135" }, s_ComL = { "ComDonL45", "ComDonL90", "ComDonL135" };
        static readonly string[] s_Yer = Ekle(HareketAdlari.SilahAile, HareketAdlari.SilahYat); static readonly string[] s_Zip = { "Yuru_S", "Yuru_L", "Kos_S", "Kos_L", "Depar_S", "Depar_L" }, s_ZK = Ekle(s_Zip, "_K"), s_ZU = Ekle(s_Zip, "_U"); static readonly string[][] s_Is = Isler();
        static string[] Ekle(string[] a, string e) { var b = new string[a.Length]; for (int i = 0; i < a.Length; i++) b[i] = a[i] + e; return b; }
        static string[][] Isler() { var b = new string[HareketAdlari.SilahIs.Length][]; for (int i = 0; i < b.Length; i++) b[i] = Ekle(HareketAdlari.SilahAile, "_" + HareketAdlari.SilahIs[i]); return b; }

        string _g = "", _s = "", _e = "", _jest = "", _olum = "Olum_Diz", _arac = "Vehicle_Driver"; int _donNo, _is = -1; float _isT, _isS, _eyT, _eyS, _eyAg, _jestT, _parAc; bool _eyTut, _olu, _jestYer; double _sag, _ileri, _hiz; bool _ilk = true;

        public void Kur(Animator a, HareketIK k) { m_Anim = a; ik = k; if (k != null) k.Kur(this); a.applyRootMotion = false; Sifirla(); }
        public void Sifirla() { _ilk = true; _g = _s = _e = _jest = ""; _is = -1; _eyS = 0f; _olu = false; zipla.Sifirla(); ust.Sifirla(); adim.evre = 0; SilahPay = NisanPay = 0f; if (ik != null) ik.Sifirla(); }

        // ---- dışarıdan istenen işler
        /// <summary>Doldur, Cek, Koy, Incele: verilen sürede baştan sona oynar.</summary>
        public bool SilahIsi(string ad, float sure) { int i = Array.IndexOf(HareketAdlari.SilahIs, ad); if (i < 0 || sure <= 0f || Son.el != ElHali.Silah || Son.sinif == SilahSinifi.Fuze && ad == "Incele") return false; _is = i; _isT = 0f; _isS = sure; _s = ""; return true; }
        /// <summary>Tek tek dolan silahta bu dolumda girecek fişek (0: dolu takım).</summary>
        public int dolumFisek;
        /// <summary>Uzaktaki oyuncunun dolumu: süresi bilinmez, evresi ağdan gelir. Eksi: dolum bitti ya da kesildi.</summary>
        public void DolumEvresi(float e) { if (_is < 0 || HareketAdlari.SilahIs[_is] != "Doldur") return; if (e < 0f) SilahIsiBirak(); else _isT = Mathf.Min(e, .995f) * _isS; }
        public void SilahIsiBirak() { if (_is >= 0) { _is = -1; _s = ""; } }
        public bool SilahIsinde => _is >= 0; /// <summary>Süren silah işi ("" yok) ve evresi 0–1.</summary>
        public string SilahIsAdi => _is < 0 ? "" : HareketAdlari.SilahIs[_is];
        public float SilahIsEvresi => _is < 0 ? 1f : _isT / _isS;
        /// <summary>Kol ve gövde eylemi (Bomba_Ger, Bomba_At, Knife_Attack, Punch_Jab, Heal_Use, Al, Kask_Tak…). tut: sonunda bekler, EylemBirak'a kadar kalır. Üç bıçak vuruşu aynı klibi kullanır, kolun yolu BicakYolu'ndadır.</summary>
        public void Eylem(string ad, float sure, bool tut = false) { if (m_Anim == null) return; _bic = BicakYolu.No(ad); if (_bic > 0) ad = BicakYolu.Klip; if (ad == "Al" && Son.el == ElHali.Silah) ad = "Al_Sol"; _ardi = ""; if (ad == "Bomba_Ger" && _e == "Bomba_Tut") { ad = "Bomba_Ac"; _ardi = "Bomba_Ger"; } else if (ad == "Sandik_Ac") _ardi = "Sandik_Sec"; if (!HareketAdlari.EylemVar(ad)) return; EylemBasla(ad, sure, tut); }
        void EylemBasla(string ad, float sure, bool tut) { _tamAd = HareketAdlari.TamGovde(ad); _e = ad; _eyT = 0f; _eyS = Mathf.Max(.05f, sure); _eyTut = tut; _eyTur = HareketAdlari.EylemTuru(ad); Gec(HareketAdlari.Eylem, ad, .06f); }
        public void EylemBirak() { _eyS = 0f; _ardi = ""; } string _ardi = ""; bool _tamAd; /// <summary>Eylem bütün gövdeyle oynuyor (ayakta durarak); payı 0–1.</summary>
        public bool Tam { get; private set; } public float TamPay { get; private set; }
        /// <summary>Sandığın başında: diz çöker, kapağı açar, içine bakar. Bırakınca aldığını keseye koyup kalkar; yürürse hemen bırakır.</summary>
        public void Sandik(bool ac) { if (ac) { if (Son.hal == GovdeHali.Yer && Son.hiz < .3 && Son.yerdelik <= 0) Eylem("Sandik_Ac", .8f, true); } else if (_e.Length > 0 && _eyS > 0f && _e.StartsWith("Sandik_", StringComparison.Ordinal) && _e != "Sandik_Koy") Eylem("Sandik_Koy", .7f); }
        /// <summary>Sandığın başında diz çökmüş (ağda "Loot_Open").</summary>
        public bool SandikVar => _eyS > 0f && (_e == "Sandik_Ac" || _e == "Sandik_Sec");
        /// <summary>Yaralıyı biri kaldırıyor: emeklemeden diz üstüne, oradan ayağa kalkar.</summary>
        public bool kaldiriliyor; int _bic; float _eyTur;
        /// <summary>İki el de meşgul: silah elde değil sırtta çizilir (sosyal hareket, merdiven, tırmanma, iyileşme, kaldırma, kask).</summary>
        /// <summary>Araca binerken ve inerken silah sırttadır.</summary>
        public bool sirtta;
        public bool IkiEl => sirtta || Son.yarali || _jest.Length > 0 || Son.hal == GovdeHali.Merdiven || Son.hal == GovdeHali.Tirman && HareketAdlari.IkiElliTirman(Son.tirKayit) || _e.Length > 0 && _eyS > 0f && (_eyTut || _eyT < _eyS) && HareketAdlari.IkiElli(_e);
        /// <summary>Engelin üstünden silahla atlıyor: silah göğüste tutulur, sol el engele dayanır.</summary>
        public bool AtlaSilahla => Son.hal == GovdeHali.Tirman && Son.el == ElHali.Silah && !HareketAdlari.IkiElliTirman(Son.tirKayit);
        /// <summary>Süren bıçak vuruşu (BicakYolu.No; 0: yok) ve evresi 0–1.</summary>
        public int BicakVurusu => _bic > 0 && _e.Length > 0 && _eyS > 0f && _eyT < _eyS ? _bic : 0; public float EylemEvresi => _eyS > 0f ? Mathf.Clamp01(_eyT / _eyS) : 1f;
        /// <summary>Ellerin elle yaptığı iş (ElIsleri) ve süresi; icecek: iyileşme eşyası içecek.</summary>
        public ElIs ElIsi => _e.Length == 0 || _eyAg <= 0f ? ElIs.Yok : _e == "Heal_Use" ? icecek ? ElIs.Icecek : ElIs.Sargi : _e == "Kask_Tak" || _e == "Kask_Cikar" ? ElIs.Kask : ElIs.Yok; public float EylemSuresi => _eyT; public bool icecek;
        /// <summary>Selam, dans: durunca oynar, yürüyünce, ateşte ya da zıplayınca kesilir.</summary>
        public bool Jest(string ad) { if (!HareketAdlari.Sosyal(ad) || Son.hal != GovdeHali.Yer || Son.hiz > .3 || Son.com > .1 || !Son.yerde || _olu) return false; _jest = ad; _jestT = 0f; _jestYer = false; return true; }
        public void JestBirak() => _jest = ""; public bool JestVar => _jest.Length > 0;
        /// <summary>Araç oturuşu: "Vehicle_Driver", binerken "Seat_Enter", inerken "Seat_Exit".</summary>
        public void AracPozu(string ad) => _arac = ad;
        /// <summary>Kurşunun geldiği yön: gövde sarsılır.</summary>
        public void Vurul(VurusYonu y, float hasar) => ust.Vurul(y, hasar);
        /// <summary>aliOlum.js olumSec: vuruşun yönüne, patlamaya ve hıza göre düşüş.</summary>
        public void OlumSec(VurusYonu y, bool patlama) => _olum = Son.yerdelik > .5 || Son.yarali ? "Olum_Yat" : patlama ? "Olum_Arka" : Son.hiz > 3.6 && y != VurusYonu.On ? "Olum_Diz" : y == VurusYonu.On ? "Olum_Arka" : y == VurusYonu.Sol ? "Olum_Sag" : y == VurusYonu.Sag ? "Olum_Sol" : "Olum_Diz";

        /// <summary>
        /// Başlama, durma ve ters yöne dönmede bacaklar ara hızların kliplerinden geçmez: hedef hıza hemen geçilir, son çizilen pozdan yenisine PozAtalet akıtır. Ayak adım ortasındaki evreden başlar. Küçük hız ve yön değişiklikleri yayla izlenir.
        /// </summary>
        void Gidis(in HareketDurumu d, float dt)
        {
            double hs = d.sag, hi = d.ileri, h = HM.Boy(hs, hi), hedef = d.hedefHiz; bool yer = (d.hal == GovdeHali.Yer || d.hal == GovdeHali.Yat) && d.yerde && zipla.hal == ZiplaHali.Yok && ik != null && PozAtalet.Acik; _basT -= dt;
            if (yer && !double.IsNaN(hedef))
            {
                bool basla = hedef > .6 && h > .05 && _hiz < .25 * hedef, dur = hedef < .1 && _hiz > .6, ters = !basla && hedef > 1.5 && h > .4 && _hiz > 1.2 && hs * _sag + hi * _ileri < -.2 * h * _hiz;
                if (basla || ters) { _sag = hs / h * hedef; _ileri = hi / h * hedef; _vSag = _vIl = 0; _basT = .12; if (basla && d.hal == GovdeHali.Yer) { double e = d.com > .5 ? adim.evre : hedef < 2.6 ? .3 : _ileri < -.5 * hedef ? .2 : .13, o = adim.evre - e; o -= Math.Floor(o); if (o > .25 && o < .75) e += .5; adim.evre = e; } ik.Gecis(); return; }
                if (dur) { _sag = _ileri = _vSag = _vIl = 0; _basT = 0; _durT = .12; ik.Gecis(); return; }
                if (_basT > 0 && h > .05) { hs *= hedef / h; hi *= hedef / h; } else if (hedef < .1 && (_durT -= dt) > 0) { hs = hi = 0; }
            }
            double w = d.ben ? HareketHizi.AnimBen : HareketHizi.AnimUzak; Yay(ref _sag, ref _vSag, hs, w, dt); Yay(ref _ileri, ref _vIl, hi, w, dt);
        }
        double _vSag, _vIl, _basT, _durT; static void Yay(ref double x, ref double v, double hedef, double w, double dt) { double o = x - hedef, j = v + o * w, e = Math.Exp(-w * dt); x = hedef + e * (o + j * dt); v = e * (v - j * w * dt); } // kritik sönümlü yay
        void Gec(int katman, string durum, float sure) { m_Anim.CrossFadeInFixedTime(H(durum), sure, katman, 0f); }
        void Govde(string durum, float sure) { if (_g == durum) return; _g = durum; if (_ilk) m_Anim.Play(H(durum), 0, 0f); else if (ik != null && PozAtalet.Acik) { Gec(HareketAdlari.Govde, durum, 0f); ik.Gecis(); } else Gec(HareketAdlari.Govde, durum, sure); }

        public void Kare(in HareketDurumu d, float dt)
        {
            if (m_Anim == null || m_Anim.runtimeAnimatorController == null) return; Son = d; var A = m_Anim; bool yerHal = d.hal == GovdeHali.Yer;
            // gidiş: gövdeye göre hız. Bacaklar koşuya, duruşa ve yeni yöne aşmadan, ivmesi sıçramadan geçer; gövdenin kendi hızı beklemez
            if (_ilk) { _sag = d.sag; _ileri = d.ileri; _vSag = _vIl = 0; } else Gidis(d, dt); _hiz = HM.Boy(_sag, _ileri); if (_hiz < .02 && d.hiz < .02) _sag = _ileri = _hiz = _vSag = _vIl = 0; double yon = _hiz > .05 ? Math.Atan2(_sag, _ileri) : 0;

            // zıplama ve iniş
            if (yerHal) { zipla.Kare(dt, transform.position.y, double.NaN, _hiz, yon, adim.evre, d.yerde, d.hazir, d.dikeyHiz, d.hedefHiz, d.com > .02); if (!double.IsNaN(zipla.yeniEvre)) adim.evre = zipla.yeniEvre; } else zipla.Sifirla();
            bool ucus = yerHal && (zipla.hal == ZiplaHali.Ucus || zipla.hal == ZiplaHali.Cokus);
            // tam gövdeli eylem: yalnız ayakta dururken; diz üstü işler yürüyünce, zıplayınca ya da ateşte biter
            bool suruyor = _e.Length > 0 && _eyS > 0f && (_eyTut || _eyT < _eyS), dur = yerHal && d.yerde && _hiz < .3 && zipla.hal == ZiplaHali.Yok && !(d.hazir > 0) && d.yerdelik <= 0; Tam = suruyor && _tamAd && dur && (HareketAdlari.DizUstu(_e) || d.com < .3 && !d.nisan && !d.atis);
            if (suruyor && !Tam && _eyT > .25f && _e != "Kaldir" && HareketAdlari.DizUstu(_e) || suruyor && (d.atis || d.nisan) && (_e.StartsWith("Sandik_", StringComparison.Ordinal) || _e.StartsWith("Al", StringComparison.Ordinal))) EylemBirak(); TamPay = Mathf.MoveTowards(TamPay, Tam ? 1f : 0f, dt / .14f);
            // yerinde dönüş
            if (yerHal && d.yerde) donus.Kare(dt, d.kok, _hiz <= .3 && zipla.hal == ZiplaHali.Yok && _jest.Length == 0 && !Tam, d.com > .5); else donus.Sifirla(d.kok);
            if (d.yarali) { adim.evre += _hiz > .05 ? (_ileri < -.05 ? -1 : 1) * _hiz / YaraliAdim * dt : dt / 3; adim.evre -= Math.Floor(adim.evre); } else _yarT = -1f;
            int bas = d.yarali ? 0 : adim.Kare(dt, _hiz, yon, d.com, d.hal == GovdeHali.Yat, ucus); if (bas != 0 && (yerHal || d.hal == GovdeHali.Yat) && AyakBasti != null) AyakBasti(bas);

            A.SetFloat(pSag, (float)_sag); A.SetFloat(pIleri, (float)_ileri); A.SetFloat(pHiz, (float)_hiz); A.SetFloat(pCom, (float)d.com); A.SetFloat(pEvre, (float)adim.evre);
            if (d.hal != GovdeHali.Olu) _olu = false; if (_jest.Length > 0 && (!yerHal || _hiz > .3 || d.nisan || d.atis || !d.yerde || d.hazir > 0 || d.com > .1)) _jest = "";
            switch (d.hal)
            {
                case GovdeHali.Olu: if (!_olu) { _olu = true; Govde(_olum, .12f); } break;
                case GovdeHali.Arac: Govde(_arac, .2f); break;
                case GovdeHali.Tirman: A.SetFloat(pTir, (float)HM.Kis(d.tirEvre, 0, 1)); Govde(d.tirKayit, .09f); break;
                case GovdeHali.Merdiven: A.SetFloat(pMer, (float)d.merEvre); Govde(HareketAdlari.Merdiven, .18f); break;
                case GovdeHali.Yuzme: A.SetFloat(pYuz, (float)d.yuzEvre); A.SetFloat(pYG, (float)d.yuzHiz); A.SetFloat(pYD, (float)d.yuzDal); A.SetFloat(pYK, (float)d.yuzDik); Govde(HareketAdlari.Yuzme, .3f); break;
                case GovdeHali.Dusus: Hava(d); Govde(HareketAdlari.Dusus, .35f); _parAc = 0f; break;
                case GovdeHali.Parasut: Hava(d); if (_g != "Parasut_Acilis" && _g != HareketAdlari.Parasut) Govde(d.kanatSure < 1 ? "Parasut_Acilis" : HareketAdlari.Parasut, .12f); else if ((_parAc += dt) > .7f) Govde(HareketAdlari.Parasut, .45f); break;
                case GovdeHali.Yat:
                    if (d.yarali) { Yarali(d, dt); break; }
                    if (d.yat == YatHali.Yatiyor) { A.SetFloat(pYat, (float)d.yatEvre); Govde(d.yatKayit == YatKaydi.YatDik ? "YatDik" : "YatCom", .08f); }
                    else if (d.yat == YatHali.Kalkiyor) { A.SetFloat(pKalk, (float)d.yatEvre); Govde(d.yatKayit == YatKaydi.KalkDik ? "KalkDik" : "KalkCom", .08f); }
                    else Govde(HareketAdlari.Surun, .14f); break;
                default: Yerde(d, dt); break;
            }
            Kollar(d, dt); _ilk = false;
        }

        void Hava(in HareketDurumu d) { m_Anim.SetFloat(pHX, (float)d.havaYan); double y = d.havaIl - d.havaFr; m_Anim.SetFloat(pHY, (float)(d.hal == GovdeHali.Parasut ? -d.havaFr : y + (2 - y) * d.havaDal)); }

        // yaralı: denge kaybı, dizlere düşüş, yere kapanma, sonra dirsek ve diz üstünde sürünme; kaldırılırken diz üstüne, oradan ayağa
        const double YaraliAdim = .8; const float BayilSn = 1.25f, KalkSn = 4f; float _yarT = -1f, _yarK;
        void Yarali(in HareketDurumu d, float dt)
        {
            if (_yarT < 0f) { _yarT = _ilk ? BayilSn : d.yerdelik > .5 ? BayilSn * .66f : d.com > .5 ? BayilSn * .3f : 0f; _yarK = 0f; } else _yarT += dt;
            if (kaldiriliyor) { _yarK = Mathf.Min(1f, _yarK + dt / KalkSn); m_Anim.SetFloat(pYar, _yarK); Govde("Yarali_Kalk", .2f); return; } _yarK = 0f;
            if (_yarT < BayilSn) { m_Anim.SetFloat(pYar, _yarT / BayilSn); Govde("Bayil", .1f); } else Govde(HareketAdlari.Yarali, .16f);
        }

        void Yerde(in HareketDurumu d, float dt)
        {
            var A = m_Anim; var Z = zipla;
            if (Z.hal == ZiplaHali.Cokus || Z.hal == ZiplaHali.Ucus)
            {
                A.SetFloat(pZip, (float)Z.p); A.SetFloat(pZipK, (float)Z.CokusEvre(d.hazir)); A.SetFloat(pZX, (float)((Z.yanS ? 1 : -1) * Z.w[2])); A.SetFloat(pZY, (float)(Z.w[1] - Z.w[3]));
                int n = (Z.ad == "Yuru" ? 0 : Z.ad == "Kos" ? 2 : 4) + (Z.ayak == 'S' ? 0 : 1);
                if (Z.hal == ZiplaHali.Cokus) Govde(Z.tekAyak ? s_ZK[n] : HareketAdlari.ZipCokus, .07f); else if (Z.dus > .5) Govde(HareketAdlari.Dusme, .16f); else Govde(Z.tekAyak ? s_ZU[n] : HareketAdlari.ZipUcus, _g == HareketAdlari.Dusme ? .16f : Z.kf < 1 ? .13f : .1f); return;
            }
            if (Z.hal == ZiplaHali.Inis)
            {
                double u = HM.Kis(Z.inisT / Z.inisSure, 0, 1); A.SetFloat(pInis, (float)u); bool git = Z.giden && Z.inis != "In_Sert";
                if (u < (git ? .12 : .55) && Z.inisW > .9) { Govde(Z.inis, .05f); return; } Govde(HareketAdlari.Yer, Mathf.Clamp((float)((1 - u) * Z.inisSure), .1f, .4f)); return;
            }
            if (Tam) { Govde(_e, .12f); return; }
            if (_jest.Length > 0)
            {
                Govde(_jest, .18f); _jestT += dt; var b = A.GetCurrentAnimatorStateInfo(0); if (b.shortNameHash == H(_jest)) { _jestYer = true; if (!b.loop && b.normalizedTime > .93f) _jest = ""; } else if (_jestYer || _jestT > 1f) _jest = ""; if (_jest.Length > 0) return;
            }
            if (donus.Var)
            {
                var L = donus.Com ? donus.Sola ? s_ComL : s_ComS : donus.Sola ? s_DonL : s_DonS; A.SetFloat(pDon, (float)donus.Evre); if (_donNo != donus.sayac) { _donNo = donus.sayac; string y = L[Math.Min(donus.Sinif, L.Length - 1)]; if (_g == y) _g = ""; Govde(y, .08f); return; }
                if (donus.Agirlik > .1 || donus.Evre < .5) return;
            }
            Govde(HareketAdlari.Yer, _g.StartsWith("Kalk", StringComparison.Ordinal) ? .12f : .15f);
        }

        float _kat; void Kollar(in HareketDurumu d, float dt)
        {
            var A = m_Anim; bool yer = d.hal == GovdeHali.Yer || d.hal == GovdeHali.Yat; bool atla = AtlaSilahla, sil = d.el == ElHali.Silah && (yer || atla) && _jest.Length == 0 && !d.yarali;
            float n = d.nisan && sil ? 1f : 0f; NisanPay = _ilk ? n : Mathf.MoveTowards(NisanPay, n, dt / (n > NisanPay ? HareketHizi.Omuzla : .18f)); A.SetFloat(pNisan, Mathf.SmoothStep(0f, 1f, NisanPay));
            SilahPay = _ilk ? sil ? 1f : 0f : Mathf.MoveTowards(SilahPay, sil ? 1f : 0f, dt / (sil ? .16f : .12f)); _kat = _ilk ? SilahPay : atla ? Mathf.MoveTowards(_kat, 0f, dt / .1f) : Mathf.Min(SilahPay, _kat + dt / .16f); A.SetLayerWeight(HareketAdlari.Silah, Mathf.SmoothStep(0f, 1f, _kat)); // engelden atlarken gövdeyi klip büker, silahı HareketIK tutar
            if (d.el == ElHali.Silah)
            {
                int s = (int)d.sinif; string h; if (_is >= 0) { _isT += dt; if (_isT >= _isS || !yer) { string b = HareketAdlari.SilahIs[_is]; _is = -1; if (IsBitti != null) IsBitti(b); } }
                if (_is >= 0) { h = s_Is[_is][s]; A.SetFloat(pSil, Mathf.Clamp01(_isT / _isS)); } else h = d.yerdelik > .5 ? s_Yer[s] : HareketAdlari.SilahAile[s];
                if (_s != h) { bool ilk = _s.Length == 0 && SilahPay < .02f; _s = h; if (ilk) A.Play(H(h), HareketAdlari.Silah, 0f); else Gec(HareketAdlari.Silah, h, _is >= 0 ? .10f : .18f); }
            }
            else { _is = -1; if (_s.Length > 0 && SilahPay <= 0f) { _s = ""; A.Play(s_Bos, HareketAdlari.Silah, 0f); } }
            if (_e.Length > 0) { _eyT += dt; if (_eyTur > 0f) A.SetFloat(pEyl, _eyT % _eyTur / _eyTur); else A.SetFloat(pEyl, _eyS > 0f ? Mathf.Clamp01(_eyT / _eyS) : 1f); }
            if (_ardi.Length > 0 && _eyS > 0f && _eyT >= _eyS) { string y = _ardi; _ardi = ""; EylemBasla(y, _eyS, true); }
            bool ey = _e.Length > 0 && _eyS > 0f && yer && (_eyTut || _eyT < _eyS); _eyAg = Mathf.MoveTowards(_eyAg, ey ? _bic > 0 ? .4f : 1f : 0f, dt / (ey ? HareketAdlari.IkiElli(_e) ? .2f : .08f : HareketAdlari.IkiElli(_e) ? .22f : .16f)); A.SetLayerWeight(HareketAdlari.Eylem, _eyAg); if (!ey && _eyAg <= 0f && _e.Length > 0) { string b = _e; _e = ""; A.Play(s_Bos, HareketAdlari.Eylem, 0f); if (IsBitti != null) IsBitti(b); }

            bool ucus = zipla.hal == ZiplaHali.Ucus; AyakPay = Mathf.MoveTowards(AyakPay, d.hal == GovdeHali.Yer && d.yerde && !ucus && _jest.Length == 0 && !(Tam && HareketAdlari.DizUstu(_e)) ? 1f : 0f, dt / (d.yerde && !ucus ? .10f : .045f));
            ElPay = Mathf.MoveTowards(ElPay, sil && _is < 0 && _eyAg <= 0f ? 1f : 0f, dt / (sil && _is < 0 ? .10f : .045f)); // şarjör değiştirirken, çekerken ve bomba atarken kolu klip sürer
            DeparPay = (float)(HM.Yum(YuruyusHareketi.Kosu + .05, YuruyusHareketi.HizliKosu, _hiz) * (1 - d.com)); var g = new UstGovde.Girdi { pitch = d.pitch, egil = d.egil, nis = Mathf.SmoothStep(0f, 1f, NisanPay), el = SilahPay, yat = d.yerdelik, dep = DeparPay, com = d.com, ads = d.ads, kapali = !yer || _jest.Length > 0 || d.yarali, ben = d.ben, atis = d.atis, sag = yer ? _sag * (1 - d.com * .5) : 0, sinif = d.sinif }; ust.Kare(dt, g);
        }
    }
}
