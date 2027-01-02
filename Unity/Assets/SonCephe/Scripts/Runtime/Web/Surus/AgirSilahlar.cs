using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;
using SonCephe.Web.Hareket;
using SonCephe.Web.Harita;
using SonCephe.Web.Oyun;
using SonCephe.Web.Ses;
using SonCephe.Web.Silah;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SonCephe.Web.Surus
{
    /// <summary>Yere kurulu ağır silahın ortak yanı: yeri, namlusunun yönü ve parçaları. Yerel eksen x sola, z namluya (web); sonuçlar Unity'dedir.</summary>
    public abstract class AgirSilah
    {
        public int i, n, l = 2; public double x, y, z, yaw, a, ca, ce; public float t = 99f, uz = 9999f; public bool elVar; public Vector3 elYer; public Quaternion elDon; internal Transform kok; internal Transform[] yakin, uzak;
        public Vector3 Yer => new Vector3(-(float)x, (float)y, (float)z);
        public Vector3 Yerel(double X, double Y, double Z) { double s = Math.Sin(yaw), c = Math.Cos(yaw); return new Vector3(-(float)(x + X * c + Z * s), (float)(y + Y), (float)(z - X * s + Z * c)); }
        public Vector3 Eksen { get { double w = yaw + ca, c = Math.Cos(ce); return new Vector3(-(float)(Math.Sin(w) * c), (float)Math.Sin(ce), (float)(Math.Cos(w) * c)); } }
        protected static Quaternion Yx(double yon, double x) => Quaternion.AngleAxis(-(float)yon * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis((float)x * Mathf.Rad2Deg, Vector3.right);
        internal abstract void Ciz(Transform[] p);
        internal void Goster() { bool g = l < 2; if (kok.gameObject.activeSelf != g) kok.gameObject.SetActive(g); for (int k = 0; k < yakin.Length; k++) { if (yakin[k] != null) yakin[k].gameObject.SetActive(l == 0); if (uzak[k] != null) uzak[k].gameObject.SetActive(l == 1); } }
    }
    /// <summary>Siper havanı. s: nişancının durduğu yan, d: hedef uzaklığı.</summary>
    public sealed class Havan : AgirSilah
    {
        public int s, b = -1, dol = 1; public double d = 160, sx, sz; public float tep;
        public Vector3 Agiz(double k) => Yerel(0, .115, -.30) + Eksen * (float)(1 + k);
        internal override void Ciz(Transform[] p)
        {
            double se = Math.Sin(ce), c = Math.Cos(ce); var q = Yx(ca, 0); var dip = new Vector3(0f, 0f, -.30f); if (p[1] != null) { p[1].localRotation = Yx(ca, Math.PI / 2 - ce); p[1].localPosition = dip + new Vector3(0f, .115f, 0f) + p[1].localRotation * new Vector3(0f, -tep * .045f, 0f); }
            double cy = .115 + .60 * se, cb = HM.Kis(cy / .80, -1, 1); if (p[2] != null) { p[2].localRotation = Yx(ca, -Math.Acos(cb)); p[2].localPosition = dip + q * new Vector3(0f, (float)cy, (float)(.60 * c)); } if (p[3] != null) p[3].localPosition = new Vector3(s * .62f, 0f, .40f);
        }
    }
    /// <summary>Topçu obüsü. b nişancı, g doldurucu, dol: 0 boş, 1 dolu, 2 dolduruluyor (kim), km kama açıklığı, tep geri tepme.</summary>
    public sealed class Obus : AgirSilah
    {
        public int b = -1, g = -1, dol, kim = -1, kn = -1; public bool tek; public double e; public float km, tep, at = 99f; public double[] kasa; internal Transform[] kY, kU;
        internal float[] Evre => tek ? s_Tek : s_Iki; static readonly float[] s_Tek = F(ObusHesap.Tek), s_Iki = F(ObusHesap.Iki); static float[] F(double[] d) { var f = new float[d.Length]; for (int i = 0; i < f.Length; i++) f[i] = (float)d[i]; return f; }
        /// <summary>Namluyla dönen nokta.</summary>
        public Vector3 Don(double X, double Y, double Z) { double s = Math.Sin(ca), c = Math.Cos(ca); return Yerel(X * c + Z * s, Y, Z * c - X * s); }
        /// <summary>Beşikte (namluyla yükselen) nokta.</summary>
        public Vector3 Ns(double X, double Y, double Z) { double s = Math.Sin(ce), c = Math.Cos(ce); return Don(X, ObusHesap.EksenY + Y * c + Z * s, Z * c - Y * s); }
        internal override void Ciz(Transform[] p)
        {
            var q = Yx(ca, -ce); var h = new Vector3(0f, (float)ObusHesap.EksenY, 0f); if (p[1] != null) { p[1].localRotation = q; p[1].localPosition = h + q * new Vector3(0f, 0f, -tep * .85f); } if (p[2] != null) { p[2].localRotation = q; p[2].localPosition = h + q * new Vector3(-km * .27f, 0f, -tep * .85f); } if (p[3] != null) p[3].localRotation = Yx(ca, 0); if (p[4] != null) { p[4].localRotation = q; p[4].localPosition = h; }
        }
        internal int KasaSay() => Mathf.Clamp(Mathf.CeilToInt((n - (dol == 1 || dol == 2 && t >= Evre[1] - .4f ? 1 : 0)) / 2f), 0, 20);
        // iki alt kat 4×2, üst kat arka sıra; kapıya bakan ön sıra önce eksilir
        internal Vector3 KasaYer(int k) { int kt = k < 8 ? 0 : k < 16 ? 1 : 2, j = k % 8; double A = kt < 2 && j > 3 ? .275 : -.275, B = (j % 4 - 1.5) * .86; if (kasa == null || kasa.Length < 4) return Yerel(-3.3 + A, kt * .30, -.5 + B); double s = Math.Sin(kasa[3]), c = Math.Cos(kasa[3]); return new Vector3(-(float)(kasa[0] + B * c + A * s), (float)(y + kt * .30), (float)(kasa[1] - B * s + A * c)); }
        internal Quaternion KasaDon => Quaternion.AngleAxis(-(float)(kasa != null && kasa.Length >= 4 ? kasa[3] : yaw + Math.PI / 2) * Mathf.Rad2Deg, Vector3.up);
    }

    /// <summary>
    /// Siper havanı ve topçu obüsü (kurulu56.js, havan56.js, obus56.js): yaklaşma, yerleşme, nişan, atış, elle doldurma, kamera, uçan mermiler, harita işaretleri. Kim kullanıyor, dolum, uçuş ve hasar sunucudadır.
    /// Kullanırken silah sırtta olmalıdır: sirtla(true) Savaş kolundan istenir, bırakınca sirtla(false).
    /// </summary>
    public sealed class AgirSilahlar
    {
        public const string EylemAdi = "agir_silah"; static readonly string[] HP = { "Duran", "Namlu", "Ayak", "Sandik" }, OP = { "Duran", "Namlu", "Kama", "Kundak", "Besik" };
        readonly AracYonetici Y; Mac M => Y.mac; OyuncuHareket O => Y.oyuncu; public readonly List<Havan> havanlar = new List<Havan>(); public readonly List<Obus> obusler = new List<Obus>(); readonly List<AgirMermi> _uh = new List<AgirMermi>(), _uo = new List<AgirMermi>();
        /// <summary>Başında olunan silah; yoksa null.</summary>
        public Havan havan { get; private set; } public Obus obus { get; private set; } /// <summary>Obüste 0 nişancı, 1 doldurucu.</summary>
        public int Rol { get; private set; } public bool Var => havan != null || obus != null; public bool Obuste => obus != null; public bool Durbunde { get; private set; }
        /// <summary>Silahı sırta alır (true) ya da eski silahı geri verir (Savaş kolu). sirtta: silah sırtta ya da eller boş.</summary>
        public Action<bool> sirtla; public Func<bool> sirtta; /// <summary>Haritanın mermi kasası yerleri: i. obüs → [x, z, ?, yön] (web OBUS_KASA) ya da null.</summary>
        public Func<int, double[]> kasaYeri; /// <summary>Yalnız birinci şahıs maçı (web BAK.k): omuz yerine askerin gözünden bakılır.</summary>
        public bool yalnizFpp;
        GameObject _kH, _kO, _kK, _kMH, _kMO; bool _silindi, _yukleniyor, _eskiSirt; readonly Transform[] _mh = new Transform[40], _mo = new Transform[20]; AgirNisan _nisan; readonly Nokta _p = new Nokta(), _q = new Nokta(); readonly AgirMermi _s = new AgirMermi(); bool _sVar;
        double _otoDol = -1, _t0, _cikT = -1e9, _basT = -1e9, _sonYaw, _sonP, _x0, _z0, _A, _D, _ha, _he, _gA, _gD, _gT, _atT, _sonC, _cev, _or, _hz, _yn; bool _basili, _ilkYn; int _iste = -1; bool _isteObus; float _sonL, _zs, _es, _son = 1f, _fov, _ty; double _cy, _cp; bool _cyVar, _kpVar, _dd; Vector3 _kb, _kp; static double[][] s_Tab; double _hx, _hz2, _gh, _gH = 2.6, _cp2; float _gT2; bool _hxVar, _ghVar; Nisan15 N => Y.nisan; /* havanda 1x'ten sonra gözcü dürbünü açılır */ bool Gozcu => havan != null && N.Var && N.hb > 1.25;
        struct Ses { public float t; public Vector3 p; public float d; } readonly List<Ses> _ses = new List<Ses>();
        double Simdi => Y.simdi / 1000; static Vector3 U(Nokta p) => new Vector3(-(float)p.x, (float)p.y, (float)p.z); static double Zem(ISurusDunyasi d, Vector3 p, double ek) => d.Zemin(-p.x, p.z, p.y + ek);

        /// <summary>Havadaki havan ya da obüs mermisinin düşeceği yer (asker sesleri).</summary>
        public bool MermiHedefi(string kimlik, out Vector3 yer) { for (int k = 0; k < 2; k++) { var l = k == 0 ? _uh : _uo; for (int i = l.Count - 1; i >= 0; i--) if (l[i].kimlik == kimlik) { yer = new Vector3(-(float)l[i].tx, (float)l[i].ty, (float)l[i].tz); return true; } } yer = default; return false; }

        internal AgirSilahlar(AracYonetici y)
        {
            Y = y; if (M == null) return; M.SavasBasladi += Savas; M.HavanDegisti += Hvn; M.HavanNisani += HvnN; M.HavanAtti += HvnA; M.HavanDolduruluyor += HvnD; M.HavanPatladi += HvnP; M.ObusDegisti += Obs; M.ObusNisanDegisti += ObsN; M.ObusDolduruluyor += ObsD; M.ObusAtti += ObsA; M.ObusPatladi += ObsP; M.GeriDonuldu += Dondu; if (M.Baslangic != null && M.Baslangic.Savas != null) Savas(M.Baslangic.Savas);
        }
        internal void Sil()
        {
            if (M != null) { M.SavasBasladi -= Savas; M.HavanDegisti -= Hvn; M.HavanNisani -= HvnN; M.HavanAtti -= HvnA; M.HavanDolduruluyor -= HvnD; M.HavanPatladi -= HvnP; M.ObusDegisti -= Obs; M.ObusNisanDegisti -= ObsN; M.ObusDolduruluyor -= ObsD; M.ObusAtti -= ObsA; M.ObusPatladi -= ObsP; M.GeriDonuldu -= Dondu; }
            Temizle(); _silindi = true; if (_nisan != null) _nisan.Sil(); foreach (var t in _mh) if (t != null) UnityEngine.Object.Destroy(t.gameObject); foreach (var t in _mo) if (t != null) UnityEngine.Object.Destroy(t.gameObject); if (_kH != null) Icerik.Birak<GameObject>("Agir/Havan"); if (_kO != null) Icerik.Birak<GameObject>("Agir/Obus"); if (_kK != null) Icerik.Birak<GameObject>("Agir/Obus_Kasa"); if (_kMH != null) Icerik.Birak<GameObject>("Agir/Havan_Mermi"); if (_kMO != null) Icerik.Birak<GameObject>("Agir/Obus_Mermi");
        }

        // ---- kurulum
        void Dondu(MacBaslangic b) { if (b.Savas != null) Savas(b.Savas); }
        void Temizle()
        {
            if (Var) Kapa(false); foreach (var m in havanlar) if (m.kok != null) UnityEngine.Object.Destroy(m.kok.gameObject); foreach (var m in obusler) { if (m.kok != null) UnityEngine.Object.Destroy(m.kok.gameObject); if (m.kY != null) for (int i = 0; i < 20; i++) UnityEngine.Object.Destroy(m.kY[i].parent.gameObject); } havanlar.Clear(); obusler.Clear(); _uh.Clear(); _uo.Clear(); _ses.Clear(); _iste = -1; _sVar = false;
        }
        void Savas(SavasBilgisi s)
        {
            Temizle(); int ben = Y.BenNo; foreach (var h in s.Havanlar) { var m = new Havan { i = h.No, s = h.Yan == 0 ? 1 : h.Yan, n = h.Mermi, b = h.Kullanan, a = WebKoordinat.WebYon(h.NisanYonu), d = h.Uzaklik > 0 ? h.Uzaklik : 160, dol = h.Dolu }; Koy(m, h.Konum, h.Yon); m.ca = m.a; m.ce = HavanHesap.Yukselis(m.d); double sn = Math.Sin(m.yaw), c = Math.Cos(m.yaw), X = -m.s * .5; m.sx = m.x + X * c - .24 * sn; m.sz = m.z - X * sn - .24 * c; if (m.b == ben) { M.HavandanCik(); m.b = -1; } havanlar.Add(m); }
            foreach (var h in s.Obusler) { var m = new Obus { i = h.No, n = h.Mermi, b = h.Nisanci, g = h.Doldurucu, dol = h.Dolu, kim = h.SonDolduran, tek = h.TekDolduruyor, a = WebKoordinat.WebYon(h.NisanYonu), e = h.NisanEgimi * Mathf.Deg2Rad, t = h.Dolu == 2 ? h.DolmaSn : 99f }; Koy(m, h.Konum, h.Yon); m.ca = m.a; m.ce = m.e; m.kasa = kasaYeri != null ? kasaYeri(m.i) : null; if (m.b == ben || m.g == ben) { M.ObustenCik(); if (m.b == ben) m.b = -1; else m.g = -1; } obusler.Add(m); }
            _sonL = 0f; if ((havanlar.Count > 0 || obusler.Count > 0) && !_yukleniyor) { _yukleniyor = true; _ = Yukle(); } else if (_kMO != null) ModelKoy();
        }
        static void Koy(AgirSilah m, Vector3 y, float yon) { m.x = -y.x; m.y = y.y; m.z = y.z; m.yaw = WebKoordinat.WebYon(yon); }
        async Task Yukle() { _kH = await Icerik.Al<GameObject>("Agir/Havan"); _kO = await Icerik.Al<GameObject>("Agir/Obus"); _kK = await Icerik.Al<GameObject>("Agir/Obus_Kasa"); _kMH = await Icerik.Al<GameObject>("Agir/Havan_Mermi"); _kMO = await Icerik.Al<GameObject>("Agir/Obus_Mermi"); if (!_silindi) ModelKoy(); }
        void ModelKoy() { foreach (var m in havanlar) Model(m, _kH, HP); foreach (var m in obusler) { Model(m, _kO, OP); if (_kK == null || m.kY != null) continue; m.kY = new Transform[20]; m.kU = new Transform[20]; for (int i = 0; i < 20; i++) { var t = UnityEngine.Object.Instantiate(_kK, m.KasaYer(i), m.KasaDon, Y.transform).transform; m.kY[i] = WebTablo.Bul(t, "Kasa"); m.kU[i] = WebTablo.Bul(t, "Uzak_Kasa"); t.gameObject.SetActive(false); } m.kn = -1; } _sonL = 0f; }
        void Model(AgirSilah m, GameObject k, string[] ad) { if (k == null || m.kok != null) return; m.kok = UnityEngine.Object.Instantiate(k, m.Yer, Quaternion.AngleAxis(-(float)m.yaw * Mathf.Rad2Deg, Vector3.up), Y.transform).transform; m.yakin = new Transform[ad.Length]; m.uzak = new Transform[ad.Length]; for (int i = 0; i < ad.Length; i++) { m.yakin[i] = WebTablo.Bul(m.kok, ad[i]); m.uzak[i] = WebTablo.Bul(m.kok, "Uzak_" + ad[i]); } m.l = 2; m.kok.gameObject.SetActive(false); m.Ciz(m.yakin); m.Ciz(m.uzak); }

        // ---- sunucudan gelenler: havan
        Havan H(int i) => i >= 0 && i < havanlar.Count ? havanlar[i] : null; Obus B(int i) => i >= 0 && i < obusler.Count ? obusler[i] : null; void Yazi(string s, float t) { if (Y.durum != null) Y.durum.DuyuruYaz(s, t); }
        void Hvn(HavanDurumu m)
        {
            var h = H(m.No); if (h == null) return; h.n = m.Mermi; if (m.Dolu >= 0 && m.Dolu != h.dol) { h.dol = m.Dolu; if (h.dol == 1) { h.t = 99f; if (h == havan) Yazi("Havan dolu – ateşe hazır", 1.2f); } } int e = h.b; h.b = m.Kullanan; if (h != havan) { h.a = WebKoordinat.WebYon(m.NisanYonu); h.d = m.Uzaklik; } if (e != h.b && h.b >= 0) h.t = h.dol == 1 ? 99f : HavanHesap.Bos; int ben = Y.BenNo;
            if (h.b == ben) { if (havan == h) return; if (Simdi - _cikT < 1.2 || !Uygun()) { M.HavandanCik(); return; } HavanaGir(h); } else if (havan == h) Ayril(h.b >= 0 ? "Havanı başkası aldı" : h.n <= 0 ? "Havanın mermisi bitti" : "Havandan ayrıldın", true); else if (!_isteObus && _iste == m.No) { _iste = -1; Yazi(h.n <= 0 ? "Bu havanın mermisi bitti" : h.b >= 0 ? "Havanı başkası kullanıyor" : "Havan kullanılamadı", 1.6f); }
        }
        void HvnN(HavanDurumu m) { var h = H(m.No); if (h != null && h != havan) { h.a = WebKoordinat.WebYon(m.NisanYonu); h.d = m.Uzaklik; } }
        // dolum başladı: sandığa uzanma evresi (.85 → Al) burada çalışır
        void HvnD(int no) { var h = H(no); if (h == null) return; h.dol = 2; h.t = HavanHesap.Bos + .01f; if (h.uz < 60f) SesCalar.Cal("ekipman_1", h.Yerel(-h.s * .62f, .3f, .42f), .6f, .9f, 40f, 4f); }
        void HvnA(HavanAtisi m) { var h = H(m.No); if (h == null) return; h.n = m.Mermi; h.dol = 0; double a = WebKoordinat.WebYon(m.NisanYonu); if (h != havan) { h.a = a; h.d = m.Uzaklik; } if (h != havan || h.t > .5f) h.t = 0f; var s = new AgirMermi { kimlik = m.MermiNo }; HavanHesap.At(s, h.x, h.y, h.z, h.yaw, a, m.Uzaklik, m.HedefY); if (_uh.Count > 40) _uh.RemoveAt(0); _uh.Add(s); }
        void HvnP(MermiPatladi m) => Dustu(_uh, m, false); void ObsP(MermiPatladi m) => Dustu(_uo, m, true);
        // ---- obüs
        void Obs(ObusDurumu m)
        {
            var h = B(m.No); if (h == null) return; int ed = h.dol; h.b = m.Nisanci; h.g = m.Doldurucu; h.n = m.Mermi; if (m.Dolu != h.dol) { h.dol = m.Dolu; if (m.Dolu == 1 && h.t < 90f) SesCalar.Cal("obus_kama", h.Ns(0, 0, -1), .5f, 1.25f, 60f, 5f); if (m.Dolu != 2) h.t = 99f; } int ben = Y.BenNo, r = m.Nisanci == ben ? 0 : m.Doldurucu == ben ? 1 : -1;
            if (r >= 0) { if (obus != h) { if (Simdi - _cikT < 1.2 || !Uygun()) { M.ObustenCik(); return; } ObuseGir(h, r); } else if (r != Rol) { Rol = r; if (r == 0) N.Ac(3, 8); else N.Kapat(); _ha = _A = h.a; _he = _D = h.e; _t0 = Simdi; Yazi("Nişancı sensin", 1.8f); } else if (ed == 2 && m.Dolu == 1) Yazi(r == 1 ? "Mermi sürüldü" : "Top dolu – ateşe hazır", 1.4f); }
            else if (obus == h) Ayril(m.Mermi <= 0 ? "Topun mermisi bitti" : "Toptan ayrıldın", true); else if (_isteObus && _iste == m.No) { _iste = -1; Yazi(h.n <= 0 ? "Bu topun mermisi bitti" : h.b >= 0 ? "Topu başkası kullanıyor" : "Top kullanılamadı", 1.6f); }
        }
        void ObsN(ObusNisani m) { var h = B(m.No); if (h != null && !(h == obus && Rol == 0)) { h.a = WebKoordinat.WebYon(m.Yon); h.e = m.Egim * Mathf.Deg2Rad; } }
        void ObsD(int i, int kim, bool tek) { var h = B(i); if (h == null) return; h.dol = 2; h.t = 0f; h.kim = kim; h.tek = tek; }
        void ObsA(ObusAtisi m) { var h = B(m.No); if (h == null) return; h.n = m.Mermi; h.dol = 0; h.t = 99f; double a = WebKoordinat.WebYon(m.Yon), e = m.Egim * Mathf.Deg2Rad; if (!(h == obus && Rol == 0)) { h.a = a; h.e = e; } h.at = 0f; h.tep = 1f; var s = new AgirMermi { kimlik = m.MermiNo, bol = 40, perde = .72 }; ObusHesap.Yol(Y.dunya, s, h.x, h.y, h.z, h.yaw, a, e); if (_uo.Count > 30) _uo.RemoveAt(0); _uo.Add(s); ObusAtis(h, s); if (h == obus && Rol == 0) { _gT = 0; _otoDol = Simdi + 1.1; } }

        // ---- kullanma
        bool Uygun() { var p = O.Govde; return !Y.gemi.Var && !Y.roket.Var && p.yasiyor && !p.yarali && !Y.surucu.Aracta && O.Mantik.hal == HareketHali.Yer && O.Mantik.yuruyus.tir == null && !p.suda; }
        /// <summary>Yakındaki kullanılabilir silahın düğme yazısı; yoksa null. Başındayken "BIRAK".</summary>
        public string DugmeYazisi()
        {
            if (Var) return "BIRAK"; if (!Uygun()) return null; var p = O.Govde.pos; var h = YakinHavan(p); if (h != null) return "HAVANI KULLAN"; var o = YakinObus(p); return o == null ? null : o.b < 0 ? "TOPU KULLAN" : "MERMİ DOLDUR";
        }
        Havan YakinHavan(Nokta p) { Havan en = null; double ed = HavanHesap.Yakin * HavanHesap.Yakin; for (int i = 0; i < havanlar.Count; i++) { var m = havanlar[i]; double dx = m.x - p.x, dz = m.z - p.z, d = dx * dx + dz * dz; if (d < ed && Math.Abs(m.y - p.y) < 1.3) { ed = d; en = m; } } return en != null && en.b < 0 && en.n > 0 ? en : null; }
        Obus YakinObus(Nokta p) { for (int i = 0; i < obusler.Count; i++) { var m = obusler[i]; double dx = m.x - p.x, dz = m.z - p.z; if (dx * dx + dz * dz < ObusHesap.Yakin * ObusHesap.Yakin && Math.Abs(m.y - p.y) < 1.4 && m.n > 0 && (m.b < 0 || m.g < 0 && !M.Dusman(m.b))) return m; } return null; }
        /// <summary>Etkileşim düğmesi: başına geçer ya da bırakır.</summary>
        public void Kullan() { if (Var) { Cik(); return; } if (Simdi - _basT < .5 || !Uygun()) return; var p = O.Govde.pos; var h = YakinHavan(p); if (h != null) { _basT = Simdi; _iste = h.i; _isteObus = false; M.HavanaGec(h.i); return; } var o = YakinObus(p); if (o != null) { _basT = Simdi; _iste = o.i; _isteObus = true; M.ObuseGec(o.i); } }
        public void Cik() => Ayril("", false);
        void Gir() { _iste = -1; _otoDol = -1; _t0 = Simdi; _basili = O.Kontrol.Ates; _gT = 0; _sonC = 0; _cyVar = false; _sVar = false; var p = O.Govde; _eskiSirt = sirtta != null && sirtta(); if (!_eskiSirt && sirtla != null) sirtla(true); O.Kontrol.Birakti(); _x0 = p.pos.x; _z0 = p.pos.z; _fov = O.kamera != null ? O.kamera.Fov : 60f; _kb = SurusEfekt.KameraYeri; if (O.kamera != null) O.kamera.disKamera = true; if (_nisan == null) _nisan = new AgirNisan(Y.transform); O.tutulu = Tut; Y.gostergeT = 0f; SesCalar.Cal("ekipman_1", .5f); }
        double _bk; // doldurma isteğinden sonra aynı basışla ateş edilmesin
        void HavanaGir(Havan m) { Gir(); havan = m; N.Ac(1, 8); _hxVar = _ghVar = false; _gT2 = 0f; _A = 0; _D = m.d = 160; m.a = 0; m.t = 99f; _gA = _gD = 9e9; _atT = 0; _sonYaw = O.Govde.yaw; _sonP = O.Govde.pitch; _son = 1f; _zs = 0f; Yazi(Application.isMobilePlatform ? "Sürükle: yön ve uzaklık · Ateş et, sonra Doldur" : "Fare: yön ve uzaklık · Sol tık: ateş et / doldur · F: ayrıl", 3.2f); }
        void ObuseGir(Obus m, int r) { Gir(); obus = m; Rol = r; if (r == 0) N.Ac(3, 8); _ha = _A = m.ca = m.a; _he = _D = m.ce = m.e; _cp = m.e; _gA = _gD = 9; _atT = 0; _sonYaw = O.Govde.yaw; O.Govde.pitch = 0; _or = 0; _hz = 0; _kpVar = _dd = false; _ilkYn = true; _es = 0f; Yazi(r == 1 ? "Doldurucusun · Ateş: mermiyi al ve sür" : Application.isMobilePlatform ? "Sürükle: namluyu çevir · Ateş: at / doldur" : "Fare: namluyu çevir · Sol tık: at / doldur · F: ayrıl", 3.4f); }
        void Kapa(bool geri) { havan = null; obus = null; Durbunde = false; N.Kapat(); if (_nisan != null) _nisan.Gizle(); O.tutulu = null; if (O.kamera != null) O.kamera.disKamera = false; Y.surucu.oturus.BasGizle(false); O.KameraM.Sifirla(); if (geri && !_eskiSirt && sirtla != null) sirtla(false); if (Y.durum != null) Y.durum.havan = default; Y.gostergeT = 0f; }
        void Ayril(string yazi, bool sunucudan)
        {
            if (!Var) return; int ben = Y.BenNo; var p = O.Govde; double yon; bool h = havan != null; _cikT = Simdi; if (h) { yon = havan.yaw + _A; if (havan.b == ben) havan.b = -1; if (!sunucudan) M.HavandanCik(); } else { yon = obus.yaw + obus.ca; if (obus.b == ben) obus.b = -1; if (obus.g == ben) obus.g = -1; if (!sunucudan) M.ObustenCik(); }
            bool ayakta = p.yasiyor && !p.yarali && !Y.surucu.Aracta; Kapa(ayakta); if (ayakta) { if (h && p.durus == 1) p.durus = 0; p.yaw = yon + HM.PI; p.pitch = 0; } if (yazi.Length > 0) Yazi(yazi, 1.8f);
        }

        // ---- yerel oyuncunun karesi (OyuncuHareket.tutulu): yürüme ve silah işlenmez
        HareketDurumu Tut(float dt, HareketDurumu d)
        {
            var p = O.Govde; var G = O.Girdi; double L = Math.Min(1, HM.Boy(G.cubukX + G.tusX, G.cubukY + G.tusY)); if (!Uygun() || p.vy > 1.5 || sirtta != null && Simdi - _t0 > .5 && !sirtta()) { Ayril("", false); return d; } _sonC = L > .5 ? _sonC + dt : 0; if (_sonC > (havan != null ? .22 : .35)) { Ayril("", false); return d; }
            d = havan != null ? HavanKare(dt, d) : ObusKare(dt, d); d.hal = GovdeHali.Yer; d.yerde = true; d.dikeyHiz = 0; d.el = ElHali.Bos; p.vy = 0; return d;
        }
        void Yerlestir(double x, double z) { var p = O.Govde.pos; p.x = x; p.z = z; p.y = Y.dunya.Zemin(x, z, p.y + .3); }
        HareketDurumu HavanKare(float dt, HareketDurumu d)
        {
            var m = havan; var p = O.Govde; double du = Gozcu ? N.Duy : 1, n = Simdi, dy = HM.Sar(p.yaw - _sonYaw) * du, dp = (p.pitch - _sonP) * du; _A = HM.Kis(_A + HM.Kis(dy, -.6, .6) * .6, -HavanHesap.Aci, HavanHesap.Aci); _D = HM.Kis(_D + HM.Kis(dp, -.6, .6) * (80 + _D * .75), HavanHesap.Az, HavanHesap.En); p.yaw = _sonYaw = m.yaw + _A + HM.PI; p.pitch = _sonP = 0; m.a = _A; m.d = _D;
            if (n - _gT > .16 && (Math.Abs(_A - _gA) > .004 || Math.Abs(_D - _gD) > .6)) { _gT = n; _gA = _A; _gD = _D; M.HavanNisanla(WebKoordinat.Yon((float)_A), (float)_D); }
            double k = HM.Yum(0, .38, n - _t0); Yerlestir(_x0 + (m.sx - _x0) * k, _z0 + (m.sz - _z0) * k); p.durus = 1; p.kok = m.yaw + _A; p.hiz = 0; d.HizYaz(0, 0); d.kok = p.kok; d.yaw = p.yaw; d.pitch = 0; d.com = Math.Max(d.com, k);
            bool bas = O.Kontrol.Ates; if (!bas) _basili = false; if (bas && !_basili && n - _t0 > .85 && n > _bk)
            {
                if (m.dol == 0 && m.n > 0) { if (m.t >= HavanHesap.Bos) { _basili = true; _bk = n + .5; M.HavanDoldur(); } }
                else if (m.dol == 2) { _basili = true; Yazi("Mermi alınıyor", .8f); }
                else if (m.n > 0) { if (m.t >= HavanHesap.Ara) { _basili = true; m.t = 0f; m.dol = 0; M.HavanAt(WebKoordinat.Yon((float)_A), (float)_D); } }
                else { _basili = true; SesCalar.Cal("bos_tetik", .5f); Yazi("Havanın mermisi bitti", 1.4f); }
            }
            return d;
        }
        bool Yurur => obus != null && obus.dol == 2 && obus.kim == Y.BenNo; bool DurbunVar => obus != null && Rol == 0 && !Yurur && Simdi - _t0 > .35;
        HareketDurumu ObusKare(float dt, HareketDurumu d)
        {
            var m = obus; var p = O.Govde; double n = Simdi, dy = HM.Sar(p.yaw - _sonYaw), dp = p.pitch; bool dur = DurbunVar, bn = Yurur; if (Rol == 0)
            {
                if (dur) { double du = .92 * N.Duy; _ha = HM.Kis(_ha + HM.Kis(dy, -.6, .6) * du, -ObusHesap.Aci, ObusHesap.Aci); _he = HM.Kis(_he + HM.Kis(dp, -.6, .6) * du, ObusHesap.Az, ObusHesap.En); } double en = ObusHesap.Don * dt, k6 = 1 - Math.Exp(-dt * 6), ea = _A, ee = _D; if (!bn) { _A += HM.Kis((_ha - _A) * k6, -en, en); _D += HM.Kis((_he - _D) * k6, -en, en); } m.a = _A; m.e = _D;
                _cev += Math.Abs(_A - ea) + Math.Abs(_D - ee); if (_cev > .055) { _cev = 0; SesCalar.Cal("bos_tetik", .10f, .62f); } if (n - _gT > .12 && (Math.Abs(_A - _gA) > .0008 || Math.Abs(_D - _gD) > .0008)) { _gT = n; _gA = _A; _gD = _D; M.ObusNisanla(WebKoordinat.Yon((float)_A), (float)_D * Mathf.Rad2Deg); }
            }
            if (!dur) _or = HM.Kis(_or + HM.Kis(dy, -.6, .6), -1.5, 1.5); Vector3 h; if (bn) { ObusHesap.DolumYeri(m.t, m.tek, Rol == 1, m.ca, out double X, out double Z); h = m.Yerel(X, 0, Z); } else { var e = ObusHesap.Yerler[Rol]; h = m.Don(e[0], 0, e[1]); }
            double ddx = -h.x - p.pos.x, ddz = h.z - p.pos.z, dd = HM.Boy(ddx, ddz), ad = Math.Min(dd, (bn ? 6 : 3.4) * dt); double nx = p.pos.x, nz = p.pos.z; if (dd > 1e-4) { nx += ddx / dd * ad; nz += ddz / dd * ad; } _hz += (ad / Math.Max(dt, .001) - _hz) * (1 - Math.Exp(-dt * 10)); Yerlestir(nx, nz); p.durus = 0;
            double yon = m.yaw + m.ca; if (bn) { var E = m.Evre; if (m.t >= E[0] - .15f && m.t < E[1]) yon = m.yaw - HM.PI / 2; else if (_hz > .7) yon = Math.Atan2(ddx, ddz); else if (m.t >= E[2] - .2f && m.t < E[5]) { var b = m.Ns(0, 0, -1); yon = Math.Atan2(-b.x - p.pos.x, b.z - p.pos.z); } } else if (Rol == 0) yon -= .16;
            _yn = _ilkYn || n - _t0 < .1 ? yon : _yn + HM.Sar(yon - _yn) * (1 - Math.Exp(-dt * 10)); _ilkYn = false; p.yaw = _sonYaw = _yn + HM.PI; p.pitch = 0; p.kok = _yn; p.hiz = _hz; d.kok = _yn; d.yaw = p.yaw; d.pitch = 0; d.com = d.yerdelik = 0; double v = _hz > .5 ? _hz : 0; d.HizYaz(Math.Sin(_yn) * v, Math.Cos(_yn) * v); d.hedefHiz = v;
            // tek kişiyken atıştan sonra yeni mermi kendiliğinden sürülür: ikinci kez ateşe basmak gerekmez
            if (Rol == 0 && _otoDol > 0 && n > _otoDol) { _otoDol = -1; if (m.dol == 0 && m.n > 0 && m.g < 0) { _atT = n + .8; M.ObusDoldur(); } }
            bool bas = O.Kontrol.Ates; if (!bas) _basili = false; if (bas && !_basili && n - _t0 > .6)
            {
                _basili = true; if (n > _atT) { if (Rol == 0 && m.dol == 1) { _atT = n + 1; M.ObusAt(WebKoordinat.Yon((float)_A), (float)_D * Mathf.Rad2Deg); } else if (m.dol == 0 && m.n > 0 && (Rol == 1 || m.g < 0)) { _atT = n + .8; M.ObusDoldur(); } else { SesCalar.Cal("bos_tetik", .5f); Yazi(m.n <= 0 ? "Topun mermisi bitti" : m.dol == 2 ? "Mermi sürülüyor" : m.dol == 1 ? "Top zaten dolu" : "Doldurucu mermiyi sürmeli", 1.2f); } }
            }
            return d;
        }

        // ---- her kare
        internal void Kare(float dt)
        {
            for (int i = _ses.Count - 1; i >= 0; i--) { var s = _ses[i]; s.t -= dt; if (s.t > 0f) _ses[i] = s; else { _ses.RemoveAt(i); ObusSes(s.p, s.d); } } if (havanlar.Count == 0 && obusler.Count == 0) return; var c = SurusEfekt.KameraYeri; bool sec = (_sonL -= dt) <= 0f; if (sec) _sonL = .25f;
            for (int i = 0; i < havanlar.Count; i++)
            {
                var m = havanlar[i]; bool deg = false; if (sec) { m.uz = Vector3.Distance(m.Yer, c); int l = m.uz < 42f ? 0 : m.uz < 320f ? 1 : 2; if (l != m.l && m.kok != null) { m.l = l; m.Goster(); deg = true; } } if (m.t < 9f) { float e = m.t; m.t += m.dol == 2 ? dt * HavanHesap.DolHiz : dt; if (m.dol == 0 && m.t > HavanHesap.Bos) m.t = HavanHesap.Bos; /* yeni mermi istenene kadar bekler */ if (e < HavanHesap.Birak && m.t >= HavanHesap.Birak) HavanAtis(m); } if (m.tep > 0f) { m.tep = Mathf.Max(0f, m.tep - dt * 5f); deg = true; }
                double te = HavanHesap.Yukselis(m.d); if (Math.Abs(m.a - m.ca) > .0005 || Math.Abs(te - m.ce) > .0005) { double k = 1 - Math.Exp(-dt * (m == havan ? 16 : 7)); m.ca += (m.a - m.ca) * k; m.ce += (te - m.ce) * k; deg = true; } if (deg && m.kok != null && m.l < 2) m.Ciz(m.l == 0 ? m.yakin : m.uzak);
            }
            for (int i = 0; i < obusler.Count; i++) ObusCiz(obusler[i], dt, c, sec);
        }
        void ObusCiz(Obus m, float dt, Vector3 c, bool sec)
        {
            bool deg = false; if (m.dol == 2)
            {
                var E = m.Evre; float e = m.t; m.t += dt; float ek = m.t > E[2] && m.t < E[5] ? SS(E[2], E[3], m.t) * (1f - SS(E[4], E[5], m.t)) : 0f; if (ek != m.km) { m.km = ek; deg = true; } bool Gec(float x) => e < x && m.t >= x;
                if (m.uz < 70f) { if (Gec(E[1])) SesCalar.Cal("ekipman_1", m.Yerel(-2.8, .7, -.9), .7f, .85f, 40f, 4f); if (Gec(E[2])) SesCalar.Cal("obus_kama", m.Ns(0, 0, -1), .8f, .95f, 80f, 6f); if (Gec(E[4] - .35f)) SesCalar.Cal("carpma_metal", m.Ns(0, 0, -1), .55f, .6f, 60f, 5f); } if (Gec(E[1] - .4f)) sec = true;
            }
            else if (m.km > 0f) { m.km = Mathf.Max(0f, m.km - dt * 4f); deg = true; }
            if (m.at < 9f) { m.at += dt; float t = m.at, v = t < .07f ? t / .07f : Mathf.Pow(1f - Mathf.Clamp01((t - .07f) / 1.5f), 2f); if (v != m.tep) { m.tep = v; deg = true; } } double he = m.dol == 2 ? HM.Kis(m.e, .02, .12) : m.e, k = 1 - Math.Exp(-dt * (m == obus && Rol == 0 && m.dol != 2 ? 30 : m.dol == 2 ? 3 : 7)); if (Math.Abs(m.a - m.ca) > .0002 || Math.Abs(he - m.ce) > .0002) { m.ca += (m.a - m.ca) * k; m.ce += (he - m.ce) * k; deg = true; }
            if (m.kok == null) return; if (sec) { m.uz = Vector3.Distance(m.Yer, c); int l = m.uz < 55f ? 0 : m.uz < 520f ? 1 : 2, kn = m.KasaSay(); if (l != m.l || kn != m.kn) { m.l = l; m.kn = kn; m.Goster(); deg = true; if (m.kY != null) for (int i = 0; i < 20; i++) { var t = m.kY[i].parent.gameObject; bool g = i < kn && l < 2; if (t.activeSelf != g) t.SetActive(g); if (g) { m.kY[i].gameObject.SetActive(l == 0); m.kU[i].gameObject.SetActive(l == 1); } } } } if (deg && m.l < 2) m.Ciz(m.l == 0 ? m.yakin : m.uzak);
        }
        static float SS(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3f - 2f * x); }

        /// <summary>LateUpdate, IK'dan sonra: bir gövdenin elleri. no: kişi numarası.</summary>
        internal void Eller(int no, ref AgirEller e, HareketAnimator a, string karakter, float dt)
        {
            Havan h = null; Obus o = null; int r = 0; for (int i = 0; i < havanlar.Count; i++) if (havanlar[i].b == no) h = havanlar[i]; for (int i = 0; i < obusler.Count; i++) { if (obusler[i].b == no) { o = obusler[i]; r = 0; } else if (obusler[i].g == no) { o = obusler[i]; r = 1; } } if (e == null) { if (h == null && o == null || a == null) return; e = new AgirEller(a, karakter); } if (h == null && o == null && e.Bos) return; float uz = no == Y.BenNo ? 0f : Vector3.Distance(e.kok.position, SurusEfekt.KameraYeri); e.HavanPoz(h, dt, uz); e.ObusPoz(o, r, no, dt, uz);
        }
        internal bool Bos => havanlar.Count == 0 && obusler.Count == 0;

        /// <summary>LateUpdate sonu: ellerdeki ve uçan mermiler, kamera, nişan.</summary>
        internal void KareSonu(float dt)
        {
            if (Bos) return; var H15 = HaritaDunyasi.Aktif != null ? HaritaDunyasi.Aktif.Akis : null; _p15 = H15 != null && H15.ParcaVar("HavanNamlu") ? H15 : null; if (_p15 != null) { float bu = Y.Buyutme; for (int i = 0; i < havanlar.Count; i++) HavanKoy(havanlar[i], bu); } int nh = 0, no = 0; for (int i = 0; i < havanlar.Count; i++) { var m = havanlar[i]; if (m.b >= 0 && m.l == 0 && nh < 12) { if (m.t < HavanHesap.Birak && m.t >= HavanHesap.El) { float k = (float)((m.t - HavanHesap.El) / (HavanHesap.Birak - HavanHesap.El)); Mermi(_mh, nh++, _kMH, m.Agiz(.10 - k * k * .85), Quaternion.FromToRotation(Vector3.up, m.Eksen), 1f); } else if (m.elVar && (m.t < HavanHesap.El || m.t > HavanHesap.Al)) Mermi(_mh, nh++, _kMH, m.elYer, m.elDon, 1f); } m.elVar = false; }
            for (int i = 0; i < obusler.Count; i++) { var m = obusler[i]; if (m.elVar) { Mermi(_mo, no++, _kMO, m.elYer, m.elDon, 1f); m.elVar = false; } } nh = Ucus(_uh, _mh, nh, _kMH, dt); no = Ucus(_uo, _mo, no, _kMO, dt); for (int i = _p15 != null ? 0 : nh; i < _mh.Length; i++) Kapat(_mh[i]); for (int i = no; i < _mo.Length; i++) Kapat(_mo[i]);
            if (!Var) return; Kamera(dt); if (havan != null) HavanNisan(dt); else ObusNisan(dt);
        }
        // Blender modeli (HavanTaban, HavanNamlu, HavanAyak, HavanSandik, HavanMermi): 1915 yapı takımı yüklüyse önceki modelin yerine geçer
        HaritaAkisi _p15; const double PY = .115, PZ = -.30, PBk = .60, PAy = .80, PSx = .62, PSz = .40;
        void HavanKoy(Havan m, float bu)
        {
            if (m.kok != null && m.kok.gameObject.activeSelf) m.kok.gameObject.SetActive(false); if (m.uz > 200f * bu) return; int d = m.uz < 16f * bu ? 0 : m.uz < 46f * bu ? 1 : 2; bool uz = d > 1; double s = Math.Sin(m.yaw), c = Math.Cos(m.yaw), w = m.yaw + m.ca, ge = m.tep * .05, ce = Math.Cos(m.ce), ex = Math.Sin(w) * ce, ey = Math.Sin(m.ce), ez = Math.Cos(w) * ce, x = m.x + PZ * s, z = m.z + PZ * c; _p15.ParcaKoy("HavanTaban", d, Donusum.Yxz(x, m.y, z, 0, m.yaw, 0).Parca(), uz);
            double nx = x - ex * ge, ny = m.y + PY - ey * ge, nz = z - ez * ge; _p15.ParcaKoy("HavanNamlu", d, Donusum.Yxz(nx, ny, nz, Math.PI / 2 - m.ce, w, 0).Parca(), uz); nx += ex * PBk; ny += ey * PBk; nz += ez * PBk; _p15.ParcaKoy("HavanAyak", d, Donusum.Yxz(nx, ny, nz, -Math.Acos(HM.Kis((ny - m.y) / PAy, .2, 1)), w, 0).Parca(), uz);
            if (m.n > 0) { double X = -m.s * PSx; _p15.ParcaKoy("HavanSandik", d, Donusum.Yxz(m.x + X * c + PSz * s, m.y, m.z - X * s + PSz * c, 0, m.yaw + (m.s > 0 ? Math.PI : 0), 0).Parca(), uz); }
        }
        static void Kapat(Transform t) { if (t != null && t.gameObject.activeSelf) t.gameObject.SetActive(false); }
        void Mermi(Transform[] D, int i, GameObject k, Vector3 p, Quaternion q, float b) { if (D == _mh && _p15 != null) { _p15.ParcaKoy("HavanMermi", 0, Matrix4x4.TRS(p, q, Vector3.one * b)); return; } if (i >= D.Length || k == null) return; if (D[i] == null) D[i] = UnityEngine.Object.Instantiate(k, Y.transform, false).transform; if (!D[i].gameObject.activeSelf) D[i].gameObject.SetActive(true); D[i].SetPositionAndRotation(p, q); D[i].localScale = Vector3.one * b; }
        /// <summary>Gemi topunun mermisi obüsünküdür.</summary>
        internal GameObject ObusMermisi => _kMO;
        internal int Ucus(List<AgirMermi> L, Transform[] D, int n, GameObject k, float dt)
        {
            var c = SurusEfekt.KameraYeri; for (int i = L.Count - 1; i >= 0; i--)
            {
                var s = L[i]; s.t += dt; if (s.t > s.T + 4.5) { L.RemoveAt(i); continue; } if (s.t < .02 || s.t > s.T + .9) continue; s.Yer(s.t, _p); s.Yer(s.t + .03, _q); Vector3 a = U(_p), y = (U(_q) - a).normalized; float u = Vector3.Distance(a, c); if (u < 1100f && n < D.Length) Mermi(D, n++, k, a, Quaternion.FromToRotation(Vector3.up, y), Mathf.Clamp(u / (float)s.bol, 1f, 9f));
                if (!s.islik && s.T - s.t < 2.3) { s.islik = true; var h = new Vector3(-(float)s.tx, (float)s.ty, (float)s.tz); if (Vector3.Distance(h, c) < 190f) SesCalar.Cal("bomba_islik", h, 1.1f, (float)s.perde + Random.value * .12f, 320f, 22f); }
            }
            return n;
        }
        internal void Dustu(List<AgirMermi> L, MermiPatladi m, bool buyuk)
        {
            for (int i = 0; i < L.Count; i++) if (L[i].kimlik == m.MermiNo) { L.RemoveAt(i); break; } var v = m.Konum; float d = Vector3.Distance(v, SurusEfekt.KameraYeri); var T = SurusEfekt.Toprak; if (T != null) { T(v); if (d < 260f) T(v + new Vector3(-1.2f, 0f, -.9f)); if (buyuk && d < 700f) { T(v + new Vector3(2f, 0f, 1.4f)); T(v + new Vector3(-.6f, 0f, 2.4f)); T(v + new Vector3(-1.8f, 0f, -2f)); } }
            v.y += .2f; if (d < (buyuk ? 1500f : 620f)) { var e = SurusEfekt.Al(); if (e != null) e.Patlama(v, d < (buyuk ? 160f : 110f) ? 3 : 0); } else SesCalar.Cal("patlama", v, 1f, .8f, 1400f, 50f);
        }
        void HavanAtis(Havan m)
        {
            m.tep = 1f; var a = m.Agiz(.08); float d = Vector3.Distance(a, SurusEfekt.KameraYeri); SesCalar.Cal("havan_tunk", a, 1.25f, .96f + Random.value * .08f, 520f, 26f); var e = SurusEfekt.Al(); if (d > 300f || e == null) return; var b = m.Eksen; e.Duman(SurusGoz.Alev, a, .55f, .09f, Color.white, 0f, 0f, 1f, true); int n = d < 90f ? 5 : 2; for (int i = 0; i < n; i++) e.Duman(SurusGoz.Duman, a + b * (i * .28f) + new Vector3(Random.Range(-.125f, .125f), 0f, Random.Range(-.125f, .125f)), .45f + i * .16f, Random.Range(1f, 1.8f), CDuman, 1.6f, .5f, .5f); if (m == havan && O.kamera != null) O.kamera.Sars(.10f, .22f);
        }
        static readonly Color CDuman = SurusEfekt.Hex(0xa9a297);
        void ObusSes(Vector3 p, float d) { SesCalar.Cal("obus_at", p, 1.5f, .96f + Random.value * .06f, 1600f, 70f); if (d < 60f && O.kamera != null) O.kamera.Sars(.42f * (1f - d / 75f), .55f); }
        void ObusAtis(Obus m, AgirMermi s)
        {
            var v = new Vector3(-(float)s.x0, (float)s.y0, (float)s.z0); float d = Vector3.Distance(v, SurusEfekt.KameraYeri); if (d > 25f) _ses.Add(new Ses { t = d / 340f, p = v, d = d }); else ObusSes(v, d); var E = SurusEfekt.Al(); if (d > 700f || E == null) return; var e = m.Eksen; bool cok = d < 160f; E.Duman(SurusGoz.Alev, v, 1.9f, .13f, Color.white, 0f, 0f, 1f, true); E.Duman(SurusGoz.Alev, v + e * .9f, 1.3f, .10f, Color.white, 0f, 0f, 1f, true);
            for (int i = 0; i < (cok ? 9 : 4); i++) E.Duman(SurusGoz.Duman, v + e * (.3f + i * .55f) + new Vector3(Random.Range(-.25f, .25f), Random.Range(-.12f, .28f), Random.Range(-.25f, .25f)), 1.1f + i * .22f, Random.Range(1.6f, 3.1f), CDuman, 1.6f, .5f, .62f); if (!cok) return;
            float yy = (float)Y.dunya.Zemin(s.x0, s.z0, m.y + 1.5) + .22f; for (int i = 0; i < 12; i++) { float a = i / 12f * 2f * Mathf.PI, r = Random.Range(1.4f, 2.5f); E.Duman(SurusGoz.Duman, new Vector3(v.x - Mathf.Sin(a) * r, yy, v.z + Mathf.Cos(a) * r), Random.Range(1f, 1.5f), Random.Range(1.2f, 2f), CDuman, 1.6f, .5f, .45f); }
        }

        // ---- kamera
        float Isin(Vector3 o, Vector3 d, float en) => (float)Math.Min(en, Y.dunya.Isin(-o.x, o.y, o.z, -d.x, d.y, d.z, en));
        void Goz(double yon, float eg, float dt) { var b = O.animator != null && O.animator.Anim != null ? O.animator.Anim.GetBoneTransform(HumanBodyBones.Head) : null; var a = (b != null ? b.position : O.transform.position + Vector3.up * 1.5f) + new Vector3(-(float)Math.Sin(yon) * .1f, .12f, (float)Math.Cos(yon) * .1f); _kp = _kpVar ? Vector3.Lerp(_kp, a, 1f - Mathf.Exp(-dt * 16f)) : a; _kpVar = true; Y.surucu.oturus.BasGizle(true); Koy(_kp, KameraKontrol.Bakis(yon + HM.PI, eg), 68f, dt); }
        void Koy(Vector3 p, Quaternion q, float fov, float dt, bool gizli = false) { var K = O.kamera; if (K == null) return; _fov = fov; K.Fov = fov; K.DisaridanYaz(p, q, p, q * Vector3.forward, gizli, dt); }
        void Kamera(float dt)
        {
            Durbunde = DurbunVar; if (havan != null)
            {
                var m = havan; double w = m.yaw + _A; float k = SS(0f, .45f, (float)(Simdi - _t0)); _cy = _cyVar ? _cy + HM.Sar(w - _cy) * (1 - Math.Exp(-dt * 14)) : w; _cyVar = true; double f15 = N.Kare(dt); if (Gozcu && _hxVar) { GozcuKam(m, f15, dt); return; } N.Cam(false); _ghVar = false; if (yalnizFpp) { Goz(_cy, -.30f, dt); return; } double fx = Math.Sin(_cy), fz = Math.Cos(_cy), yn = m.s * .9, ge = 1.75; float uz = Mathf.Clamp01((float)(_D - 60) / 360f);
                var a = new Vector3(-(float)(m.x - fx * ge + fz * yn), (float)m.y + 3f, (float)(m.z - fz * ge - fx * yn)); float y = (float)Zem(Y.dunya, a, 1.5) + .7f; if (a.y < y) a.y = y; var d = new Vector3(-(float)(m.x + fz * yn * .5), (float)m.y + 2.8f, (float)(m.z - fx * yn * .5)); var e = a - d; float L = e.magnitude; e /= L; float t = Isin(d, e, L); if (t < L) a = d + e * Mathf.Max(.45f, t - .2f);
                if (k < 1f) a = Vector3.Lerp(_kb, a, k); float f = Mathf.Lerp(66f, 56f, uz * uz); Koy(a, KameraKontrol.Bakis(_cy + HM.PI, Mathf.Lerp(-.38f, -.30f, uz)), k > .1f ? _fov + (f - _fov) * (1f - Mathf.Exp(-dt * 7f)) : f, dt); return;
            }
            var o = obus; N.Cam(Durbunde); if (Durbunde)
            {
                Y.surucu.oturus.BasGizle(false); var a = o.Don(.62, 2.12, .62); double h = _D; if (_sVar) h = N.Egim(_D, Math.Atan2(_s.ty - a.y, HM.Boy(_s.tx + a.x, _s.tz - a.z))); _cp = _dd ? _cp + (h - _cp) * (1 - Math.Exp(-dt * 9)) : h; float tp = o.at < .5f ? Mathf.Sin(o.at * 60f) * .006f * (1f - o.at * 2f) : 0f; _kpVar = false; _or = 0; _dd = true; Koy(a, KameraKontrol.Bakis(o.yaw + _A + HM.PI, _cp + tp), (float)N.Kare(dt), dt, true); return;
            }
            if (yalnizFpp) { _dd = false; Goz(O.Govde.kok + _or, -.28f, dt); return; }
            {
                double w = o.yaw + o.ca * .5, a = w + HM.PI - .62 + _or; var d = o.Yerel(-.7, 1.25, -1.1); var p = d + new Vector3(-(float)Math.Sin(a) * 4.5f, 1.55f, (float)Math.Cos(a) * 4.5f); float y = (float)Zem(Y.dunya, p, 1) + .5f; if (p.y < y) p.y = y; var e = p - d; float L = e.magnitude; e /= L; float t = Isin(d, e, L); if (t < L) p = d + e * Mathf.Max(1.4f, t - .25f);
                _kp = _kpVar ? Vector3.Lerp(_kp, p, 1f - Mathf.Exp(-dt * 7f)) : p; _kpVar = true; float f = _dd ? 62f : _fov + (62f - _fov) * (1f - Mathf.Exp(-dt * 8f)); _dd = false; Koy(_kp, Quaternion.LookRotation(d - _kp), f, dt);
            }
        }

        // gözcü dürbünü: sırıkla yükseltilmiş siper dürbünü gibi, hedefi gören en alçak yerden (en çok 32 m) düşüş noktasına bakar
        void GozcuKam(Havan m, double f, float dt)
        {
            double ty = Y.dunya.Zemin(_hx, _hz2, 400) + 1; if ((_gT2 -= dt) <= 0f) { _gT2 = .25f; double h = 2.6; for (; h < 32; h += h < 8 ? 1.4 : 3) { double oy = m.y + h, ex = _hx - m.x, ey = ty - oy, ez = _hz2 - m.z, L = Math.Sqrt(ex * ex + ey * ey + ez * ez); if (Y.dunya.Isin(m.x, oy, m.z, ex / L, ey / L, ez / L, L) >= L - 3) break; } _gH = h; }
            _gh = _ghVar ? _gh + (_gH - _gh) * (1 - Math.Exp(-dt * 4)) : _gH; _ghVar = true; var p = new Vector3(-(float)m.x, (float)(m.y + _gh), (float)m.z); double a = Math.Atan2(ty - p.y, HM.Boy(_hx - m.x, _hz2 - m.z)); _cp2 = N.Acik ? _cp2 + (a - _cp2) * (1 - Math.Exp(-dt * 10)) : a; N.Cam(true); Y.surucu.oturus.BasGizle(false); N.Ciz(_cy, _cp2, null, null); Koy(p, KameraKontrol.Bakis(_cy + HM.PI, _cp2), (float)f, dt, true);
        }

        // ---- nişan: yay, halka, yazılar
        void HavanNisan(float dt)
        {
            var m = havan; double w = m.yaw + _A, T = HavanHesap.Tepe(_D); _s.x0 = m.x + Math.Sin(w) * .2; _s.z0 = m.z + Math.Cos(w) * .2; _s.y0 = m.y + HavanHesap.AgizY; _s.tx = m.x + Math.Sin(w) * _D; _s.tz = m.z + Math.Cos(w) * _D; if ((_zs -= dt) <= 0f || !_sVar) { _sVar = true; _zs = .1f; _ty = (float)Y.dunya.Zemin(_s.tx, _s.tz, 400); _s.ty = _ty; _son = (float)HavanHesap.Kesme(Y.dunya, _s, T, _p, _q); } else { _ty = (float)Y.dunya.Zemin(_s.tx, _s.tz, 400); _s.ty = _ty; }
            var c = SurusEfekt.KameraYeri; bool yay = !Gozcu; /* dürbünde yalnız halka */ if (!yay) _nisan.YayGizle(); else for (int i = 0; i < AgirNisan.N; i++) { double k = i / (AgirNisan.N - 1.0) * _son; HavanHesap.Yay(_s, T, k, _p); HavanHesap.Yay(_s, T, k + .01, _q); var a = U(_p); _nisan.Nokta(i, a, U(_q) - a, c); } if (yay) _nisan.YayBitti(); HavanHesap.Yay(_s, T, _son, _p); _hx = _p.x; _hz2 = _p.z; _hxVar = true; var h = U(_p); h.y = _son < 1f ? h.y + .2f : _ty + .15f; float uz = _nisan.Halka(h, c, _fov, (float)HavanHesap.Yaricap, dt);
            if (Y.durum != null) Y.durum.havan = new HavanGostergesi { var = true, tur = AgirTuru.Havan, durbunde = N.Acik, mermi = m.n, enCok = HavanHesap.Mermi, hazir = m.dol == 1 && m.t >= HavanHesap.Ara, dolum = m.dol == 1 ? 1f : m.dol == 2 ? Mathf.Clamp01((m.t - HavanHesap.Bos) / ((float)HavanHesap.Ara - HavanHesap.Bos)) : 0f, uzaklik = _son < 1f ? (float)HM.Boy(-h.x - m.x, h.z - m.z) : (float)_D, yon = WebKoordinat.Yon((float)w), yukselis = (float)m.ce * Mathf.Rad2Deg, dugme = m.n <= 0 ? "BİTTİ" : m.dol == 1 ? "ATEŞ" : m.dol == 2 ? "DOLUYOR" : "DOLDUR", isaretVar = true, isaret = h + Vector3.up * (uz * .035f + 1f) };
        }
        void ObusNisan(float dt)
        {
            var m = obus; if (Rol == 0 && ((_es -= dt) <= 0f || !_sVar)) { _es = .08f; _sVar = true; ObusHesap.Yol(Y.dunya, _s, m.x, m.y, m.z, m.yaw, _A, _D); } bool g = Durbunde && _sVar; float uz = 0f; var h = default(Vector3); if (g)
            {   // çizim sınırının ötesindeki halka aynı doğrultuda sınırın içine alınır, ekranda aynı boydadır
                h = new Vector3(-(float)_s.tx, (float)_s.ty + .2f, (float)_s.tz); var c = SurusEfekt.KameraYeri; float u = Vector3.Distance(h, c), en = (O.kamera != null ? O.kamera.Kamera.farClipPlane : 1000f) * .82f, or = u > en ? en / u : 1f; h = c + (h - c) * or; uz = _nisan.Halka(h, c, _fov, (float)ObusHesap.Yaricap * or, dt);
            }
            else _nisan.HalkaGizle(); if (Durbunde) { if (s_Tab == null) s_Tab = Nisan15.MesafeTablosu(ObusHesap.Hiz, ObusHesap.G, 1400, 50, ObusHesap.EksenY); N.Ciz(m.yaw + _A, _cp, _D, s_Tab); } if (Y.durum == null) return; var E = m.Evre; float dl = m.dol == 1 ? 1f : m.dol == 2 ? Mathf.Clamp01(m.t / E[6]) : 0f;
            Y.durum.havan = new HavanGostergesi { var = true, obus = true, tur = AgirTuru.Obus, durbunde = Durbunde, rol = Rol, mermi = m.n, enCok = ObusHesap.Mermi, hazir = m.dol == 1, dolum = dl, uzaklik = Rol == 0 && _sVar ? Mathf.Round((float)HM.Boy(_s.tx - m.x, _s.tz - m.z)) : 0f, yukselis = (float)m.e * Mathf.Rad2Deg, yon = WebKoordinat.Yon((float)(m.yaw + m.ca)), isaretVar = g, isaret = h + Vector3.up * (uz * .012f + 1f), dugme = m.n <= 0 ? "BİTTİ" : m.dol == 1 ? Rol == 1 ? "DOLU" : "ATEŞ" : m.dol == 2 ? "DOLUYOR" : Rol == 1 || m.g < 0 ? "DOLDUR" : "BOŞ" };
        }

        /// <summary>Haritadaki havan, obüs ve nişan işaretleri.</summary>
        internal void Harita(List<HaritaNoktasi> L)
        {
            foreach (var m in havanlar) L.Add(new HaritaNoktasi { tur = "havan", konum = m.Yer, sonuk = m.n <= 0, benim = m == havan }); foreach (var m in obusler) L.Add(new HaritaNoktasi { tur = "obus", konum = m.Yer, yon = WebKoordinat.Yon((float)(m.yaw + m.ca)), sonuk = m.n <= 0, benim = m == obus });
            if (Var && _sVar && (havan != null || Rol == 0)) { Vector3 h; if (havan != null) { HavanHesap.Yay(_s, HavanHesap.Tepe(_D), _son, _p); h = U(_p); } else h = new Vector3(-(float)_s.tx, (float)_s.ty, (float)_s.tz); L.Add(new HaritaNoktasi { tur = "nisan", konum = h, yon = havan != null ? (float)HavanHesap.Yaricap : (float)ObusHesap.Yaricap }); }
        }

        /// <summary>Obüsün gövdesi, tekerlekleri ve kasa yığını oyuncuyu geçirmez (obus56.js it).</summary>
        internal void It(Nokta p)
        {
            if (Obuste) return; for (int i = 0; i < obusler.Count; i++)
            {
                var m = obusler[i]; double dx = p.x - m.x, dz = p.z - m.z; if (Math.Abs(dx) > 5 || Math.Abs(dz) > 5 || Math.Abs(p.y - m.y) > 1.5) continue; double s = Math.Sin(m.yaw), c = Math.Cos(m.yaw), x = dx * c - dz * s, z = dx * s + dz * c; bool v = false; { double k = HM.Kis(z, -1, .9), b = z - k, d = HM.Boy(x, b); if (d < .72 && d > .01) { x *= .72 / d; z = k + b * .72 / d; v = true; } }
                for (int w = 1; w >= -1; w -= 2) { double a = x - w, k = HM.Kis(z, -.45, .45), b = z - k, d = HM.Boy(a, b); if (d < .42 && d > .01) { x = w + a * .42 / d; z = k + b * .42 / d; v = true; } } if (m.kn > 0) { double a = x + 3.3, b = z + .5; if (Math.Abs(a) < .95 && Math.Abs(b) < 2.05) { double q = .95 - Math.Abs(a), e = 2.05 - Math.Abs(b); if (q < e) x += (a < 0 ? -1 : 1) * q; else z += (b < 0 ? -1 : 1) * e; v = true; } } if (v) { p.x = m.x + x * c + z * s; p.z = m.z + z * c - x * s; }
            }
        }
    }
}
