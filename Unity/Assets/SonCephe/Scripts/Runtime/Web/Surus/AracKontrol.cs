using System;
using System.Collections.Generic;
using SonCephe.Web.Hareket;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SonCephe.Web.Surus
{
    /// <summary>Kara aracının yönü neyle verilir. Web'de yalnız Dugme vardır; ötekiler Unity ekidir ve ayardan seçilir.</summary>
    public enum SurusBicimi { Dugme, Direksiyon, Cubuk, Jiroskop }

    /// <summary>
    /// Araç, uçak ve havan düğmeleri: yerleri (web CSS pikseli), görünürlüğü ve basılılığı. Dokunuş DokunmatikGiris.ekDugme ile buraya sorulur; arayüz Dugmeler listesinden çizer.
    /// Kaynak: web/index.html ve arac.css düğme yerleri, arac.js dokun, hava51.js, arac56.js.
    /// </summary>
    public sealed class AracKontrol
    {
        /// <summary>sag: x sağ kenardan ölçülür · y alttan (yukari: ekran ortasından yukarı) · en: çap · px.</summary>
        public sealed class Dugme { public string id, ad; public bool sag, yukari; public float x, y, en, ax, ay; public bool basili; /* basılı ya da açık (Otomatik, turbo) */ }
        /// <summary>Çizim sırasıyla bütün düğmeler. ax, ay: pilotun ve topçu şoförün yanında kayan yer (0: kaymaz).</summary>
        public static readonly Dugme[] Dugmeler =
        {
            D("aIleri", "İleri", false, 92, 117, 60), D("aGeri", "Geri", false, 92, 45, 60), D("aFren", "Fren", false, 32, 136, 46), D("aTurbo", "Turbo", false, 92, 197, 62), D("aKoltuk", "Koltuk", false, 187, 30, 40, 236, 110), D("aKam", "Kamera", false, 143, 30, 40, 239, 226),
            D("aSol", "Sol", true, 190, 62, 64), D("aSag", "Sağ", true, 104, 62, 64), D("aDir", "Direksiyon", true, 147, 78, 132), D("aOto", "Otomatik", true, 140, 136, 46), D("aKorna", "Korna", true, 36, 62, 46), D("aIn", "İn", true, 66, 140, 46, 236, 172),
            D("hvYuk", "Yüksel", true, 42, 188, 54), D("hvAl", "Alçal", true, 42, 128, 54), D("hvBom", "Bomba", true, 112, 170, 60), new Dugme { id = "bTar", ad = "Taramalı", sag = true, yukari = true, x = 158, y = 56, en = 52 },
            D("hCik", "Bırak", true, 66, 230, 46)
        };
        static Dugme D(string id, string ad, bool sag, float x, float y, float en, float ax = 0, float ay = 0) => new Dugme { id = id, ad = ad, sag = sag, x = x, y = y, en = en, ax = ax, ay = ay };
        public static Dugme Bul(string id) { foreach (var d in Dugmeler) if (d.id == id) return d; return null; }

        const string BicimAnahtari = "sc_surus_bicimi", DuyarAnahtari = "sc_arac_hassas"; SurusBicimi _bicim = (SurusBicimi)(-1);
        public SurusBicimi Bicim { get { if ((int)_bicim < 0) _bicim = (SurusBicimi)Mathf.Clamp(PlayerPrefs.GetInt(BicimAnahtari, 0), 0, 3); return _bicim; } set { _bicim = value; PlayerPrefs.SetInt(BicimAnahtari, (int)value); Birak(); } }
        float _duyar = -1f; /// <summary>Araçtayken bakışın hassasiyet çarpanı (0,3–2).</summary>
        public float Duyar { get { if (_duyar < 0f) _duyar = Mathf.Clamp(PlayerPrefs.GetFloat(DuyarAnahtari, 1f), .3f, 2f); return _duyar; } set { _duyar = Mathf.Clamp(value, .3f, 2f); PlayerPrefs.SetFloat(DuyarAnahtari, _duyar); } }

        // arac.js TU: her biri 0 ya da 1; oto: Otomatik düğmesi gazı basılı tutar
        public bool ileri, geri, sol, sag, fren, oto, yuksel, alcal, turbo; float _dir, _dirBas; bool _dirTut; float _egim0; bool _egimVar;
        /// <summary>Kipe göre görünen düğmeler; AracSurucu her karede yazar.</summary>
        internal Func<string, bool> gorunur; internal bool pilotDizilis; readonly DokunmaMotoru _m;
        public event Action<string> Bas;
        public AracKontrol(DokunmaMotoru m) { _m = m; }

        public bool Gorunur(string id) => gorunur != null && gorunur(id);
        static void Yer(Dugme d, bool pilot, HudDuzeni.Kutu g, out double x, out double y)
        {
            bool k = pilot && d.ax > 0; double q = k ? d.ax : d.x, a = k ? d.ay : d.y; // pilotta yer değiştirenler sağ kenardan ölçülür
             x = d.sag || k ? g.x + g.en - q : g.x + q; y = d.yukari ? g.y + g.boy * .5 - a : g.y + g.boy - a;
        }
        /// <summary>Düğmenin ekran pikselinde ortası (y yukarı) ve çapı. false: çizilmez.</summary>
        public bool YerBul(string id, out Vector2 orta, out float cap)
        {
            orta = default; cap = 0f; var d = Bul(id); if (d == null || !Gorunur(id)) return false; float o = DokunmatikGiris.Olcek; Yer(d, pilotDizilis, DokunmatikGiris.Guvenli, out double x, out double y); orta = new Vector2((float)x * o, Screen.height - (float)y * o); cap = d.en * o; return true;
        }
        internal string Vur(double x, double y, HudDuzeni.Kutu ekran, HudDuzeni.Kutu g)
        {
            string en = null; double ed = 1.12; for (int i = 0; i < Dugmeler.Length; i++) { var d = Dugmeler[i]; if (!Gorunur(d.id)) continue; Yer(d, pilotDizilis, g, out double X, out double Y); double u = HM.Boy(x - X, y - Y) / (d.en * .5); if (u < ed) { ed = u; en = d.id; } } return en;
        }

        internal void Basildi(string id) { switch (id) { case "aFren": fren = true; break; case "aTurbo": turbo = true; break; case "hvYuk": yuksel = true; break; case "hvAl": alcal = true; break; case "aIleri": case "aGeri": case "aSol": case "aSag": break; case "aDir": _dirTut = false; break; default: if (Bas != null && Bul(id) != null) Bas(id); break; } }
        internal void Birakildi(string id) { switch (id) { case "aFren": fren = false; break; case "aTurbo": turbo = false; break; case "hvYuk": yuksel = false; break; case "hvAl": alcal = false; break; case "aDir": _dirTut = false; break; } }
        /// <summary>Araçtan inerken, koltuk değişirken, menü açılınca.</summary>
        public void Birak() { ileri = geri = sol = sag = fren = oto = yuksel = alcal = turbo = _dirTut = _egimVar = false; _dir = 0f; foreach (var d in Dugmeler) d.basili = false; }

        // parmak kaldırılmadan bir oktan ötekine kayabilir: merkezi en yakın olan (0,95 en içinde) basılıdır
        static readonly string[] s_Gaz = { "aIleri", "aGeri" }, s_Yon = { "aSol", "aSag" };
        void Sec(string[] G, HudDuzeni.Kutu g, out bool a, out bool b)
        {
            a = b = false; for (int k = 0; k < 2; k++) for (int n = 0; _m.ParmakYeri(G[k], n, out double x, out double y); n++) { int en = -1; double ed = 1e9; for (int i = 0; i < 2; i++) { if (!Gorunur(G[i])) continue; var d = Bul(G[i]); Yer(d, pilotDizilis, g, out double X, out double Y); double u = HM.Boy(x - X, y - Y); if (u < d.en * .95 && u < ed) { ed = u; en = i; } } if (en == 0) a = true; else if (en == 1) b = true; }
        }

        /// <summary>Kara aracının girdisi. sofor: yerel oyuncu direksiyonda. g: çubuk ve klavye.</summary>
        internal SurusGirdi Kara(in OyuncuGirdi g, float dt, bool can)
        {
            var k = DokunmatikGiris.Guvenli; Sec(s_Gaz, k, out ileri, out geri); if (Bicim == SurusBicimi.Direksiyon || Bicim == SurusBicimi.Jiroskop) sol = sag = false; else Sec(s_Yon, k, out sol, out sag);
            bool bosluk = Tus(0); double mx = g.tusX, my = g.tusY; if (Bicim == SurusBicimi.Cubuk) { mx += g.cubukX; my += g.cubukY; }
            if (Bicim == SurusBicimi.Direksiyon) { if (_m.ParmakYeri("aDir", 0, out double x, out _)) { if (!_dirTut) { _dirTut = true; _dirBas = (float)x - _dir * 62f; } _dir = Mathf.Clamp(((float)x - _dirBas) / 62f, -1f, 1f); } else { _dirTut = false; _dir = Mathf.MoveTowards(_dir, 0f, dt * 5f); } mx += Mathf.Sign(_dir) * Mathf.Pow(Mathf.Abs(_dir), 1.25f); }
            else if (Bicim == SurusBicimi.Jiroskop) mx += Egim();
            if (oto && (geri || fren || bosluk || my < -.4 || !can)) oto = false; Isle(); return new SurusGirdi(HM.Kis(mx + (sag ? 1 : 0) - (sol ? 1 : 0), -1, 1), HM.Kis(my + (ileri ? 1 : 0) + (oto ? 1 : 0) - (geri ? 1 : 0), -1, 1), fren || bosluk);
        }
        internal SurusGirdi Hava(in OyuncuGirdi g) { bool y = yuksel || Tus(0), a = alcal || Tus(1) || Tus(2); Isle(); return new SurusGirdi(HM.Kis(g.cubukX + g.tusX, -1, 1), HM.Kis(g.cubukY + g.tusY, -1, 1), false, (y ? 1 : 0) - (a ? 1 : 0)); }
        void Isle() { foreach (var d in Dugmeler) d.basili = d.id == "aIleri" ? ileri : d.id == "aGeri" ? geri : d.id == "aSol" ? sol : d.id == "aSag" ? sag : d.id == "aFren" ? fren : d.id == "aOto" ? oto : d.id == "aTurbo" ? turbo : d.id == "hvYuk" ? yuksel : d.id == "hvAl" ? alcal : d.id == "aDir" ? _dirTut : _m.Basili(d.id); }
        /// <summary>Direksiyonun çizilecek dönüşü −1…1.</summary>
        public float DireksiyonYeri => _dir;

        // telefonun yana yatması: binerkenki tutuş sıfır sayılır, 26° tam direksiyondur
        float Egim()
        {
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            var s = GravitySensor.current; Vector3 v; if (s != null) { if (!s.enabled) InputSystem.EnableDevice(s); v = s.gravity.ReadValue(); } else { var a = Accelerometer.current; if (a == null) return 0f; if (!a.enabled) InputSystem.EnableDevice(a); v = a.acceleration.ReadValue(); }
            if (v.sqrMagnitude < .01f) return 0f; float e = Mathf.Atan2(v.x, Mathf.Sqrt(v.y * v.y + v.z * v.z)) * Mathf.Rad2Deg; if (!_egimVar) { _egimVar = true; _egim0 = Mathf.Clamp(e, -12f, 12f); } e -= _egim0; float o = Mathf.Abs(e); return o < 1.5f ? 0f : Mathf.Sign(e) * Mathf.Clamp01((o - 1.5f) / 24.5f);
#else
            return 0f;
#endif
        }
        /// <summary>0 Boşluk, 1 Shift, 2 C, 3 X, 4 B, 5 H.</summary>
        internal static bool Tus(int n, bool yeni = false)
        {
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            var t = Keyboard.current; if (t == null) return false; var k = n == 0 ? t.spaceKey : n == 1 ? t.leftShiftKey : n == 2 ? t.cKey : n == 3 ? t.xKey : n == 4 ? t.bKey : t.hKey; return yeni ? k.wasPressedThisFrame : k.isPressed;
#else
            return false;
#endif
        }
    }
}
