using System;
using System.Threading.Tasks;
using SonCephe.Web.Ag;
using SonCephe.Web.Hareket;
using SonCephe.Web.Oyun;
using SonCephe.Web.Ses;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace SonCephe.Web.Surus
{
    /// <summary>Işın düşman bir kişiye değiyor mu (Savaş kolunun vuruş kutuları); arac: bu araçtakiler sayılmaz.</summary>
    public delegate bool KisiIsini(Vector3 o, Vector3 yon, float enCok, int arac, out float t, out int kisi);

    /// <summary>
    /// Tank topu, taret ve uçak makinelisi, savaş uçağının bombaları (top51.js, tarama83.js, arac56.js): nişan, ateş, görüntü ve ses. Çevrim içinde hasarı sunucu verir.
    /// </summary>
    public sealed class AracAtesi
    {
        readonly AracYonetici Y; public readonly AracSilah silah = new AracSilah(); public readonly BombaKamerasi bombaKamera = new BombaKamerasi(); public readonly YayliMermi[] bombalar = Dizi(12); readonly YayliMermi[] _top = Dizi(8); readonly Transform[] _topG = new Transform[8], _bomG = new Transform[12]; readonly float[] _iz = new float[12]; readonly bool[] _islik = new bool[12];
        double _sonB = -1e9, _sonBos = -1e9; bool _doldu; int _bomNo; readonly Nokta _uc = new Nokta(), _n = new Nokta(); GameObject _topK, _bomK; static readonly string[] s_Ses = { "ates_m249", "ates_m249_2", "ates_m249_3" };
        /// <summary>Topçu rolünün doldurma çarpanı (can55.js topKat); null: 1.</summary>
        public Func<float> doldurmaKati; public KisiIsini kisiIsin; /// <summary>Çevrim dışı Eğitim: mermi kişiye değdi (kişi, hasar, namlu).</summary>
        public Action<int, float, Vector3> kisiVur; /// <summary>Çevrim dışı patlama hasarı (yer, yarıçap, hasar).</summary>
        public Action<Vector3, float, float> patlamaHasari;
        static YayliMermi[] Dizi(int n) { var d = new YayliMermi[n]; for (int i = 0; i < n; i++) d[i] = new YayliMermi(); return d; }
        internal static Vector3 U(Nokta p) => new Vector3(-(float)p.x, (float)p.y, (float)p.z);

        internal AracAtesi(AracYonetici y) { Y = y; IzKur(); _ = Yukle(); }
        async Task Yukle() { _topK = await Icerik.Al<GameObject>("Agir/Tank_Mermi"); _bomK = await Icerik.Al<GameObject>("Agir/Ucak_Bombasi"); var m = await Icerik.Al<Material>("Malzeme/Surus_Nisan"); if (m == null || Y == null) return; _izM = new Material(m) { name = "Surus_Iz_Mermi" }; _izM.SetFloat("_ZTest", (float)CompareFunction.LessEqual); foreach (var l in _cizgi) if (l != null) l.sharedMaterial = _izM; }
        internal void Sil() { for (int i = 0; i < _topG.Length; i++) if (_topG[i] != null) UnityEngine.Object.Destroy(_topG[i].gameObject); for (int i = 0; i < _bomG.Length; i++) if (_bomG[i] != null) UnityEngine.Object.Destroy(_bomG[i].gameObject); if (_izM != null) UnityEngine.Object.Destroy(_izM); if (_topK != null) Icerik.Birak<GameObject>("Agir/Tank_Mermi"); if (_bomK != null) Icerik.Birak<GameObject>("Agir/Ucak_Bombasi"); Icerik.Birak<Material>("Malzeme/Surus_Nisan"); _topK = _bomK = null; }

        // ---- mermi izi (game.js tracer)
        const int NC = 8; readonly LineRenderer[] _cizgi = new LineRenderer[NC]; readonly float[] _cT = new float[NC]; int _cI; Material _izM; static readonly Color CIz = new Color(1f, .886f, .627f, .9f);
        void IzKur() { for (int i = 0; i < NC; i++) { var g = new GameObject("MermiCizgisi"); g.transform.SetParent(Y.transform, false); var l = _cizgi[i] = g.AddComponent<LineRenderer>(); l.positionCount = 2; l.useWorldSpace = true; l.startWidth = .012f; l.endWidth = .03f; l.shadowCastingMode = ShadowCastingMode.Off; l.receiveShadows = false; l.enabled = false; } }
        void Cizgi(Vector3 a, Vector3 b) { if (_izM == null) return; var l = _cizgi[_cI]; _cT[_cI] = .06f; _cI = (_cI + 1) % NC; l.SetPosition(0, Vector3.Lerp(a, b, .05f)); l.SetPosition(1, b); l.startColor = l.endColor = CIz; l.enabled = true; }

        // ---- top
        void TopGorunum(AracNesne v, Vector3 o, Vector3 d)
        {
            v.d.geri = 1; v.d.kT = Y.simdi; var e = SurusEfekt.Al(); if (e != null) { e.NamluAlevi(o, d, 2.6f); for (int i = 0; i < 5; i++) e.AtesDumani(o + d * (.4f + i * .55f), .8f + i * .35f, .7f + i * .12f); } SesCalar.Cal("patlama", o, .85f, 1.42f, 420f); SesCalar.Cal("carpma_metal", o, .4f, .55f, 60f);
            var k = Y.oyuncu.kamera; if (k == null) return; if (Y.surucu.arac == v) k.Sars(.42f, .38f); else { float u = Vector3.Distance(o, SurusEfekt.KameraYeri); if (u < 45f) k.Sars(.25f * (1f - u / 45f), .25f); }
        }
        void TopMermisi(Vector3 o, Vector3 d, bool ben)
        {
            int i = Bos(_top); var m = _top[i]; m.At(-o.x, o.y, o.z, -d.x * AracSilah.TopHiz, d.y * AracSilah.TopHiz, d.z * AracSilah.TopHiz, AracSilah.TopG, AracSilah.TopOmur); m.ben = ben; if (_topG[i] == null && _topK != null) _topG[i] = UnityEngine.Object.Instantiate(_topK, Y.transform, false).transform; if (_topG[i] != null) { _topG[i].gameObject.SetActive(true); _topG[i].SetPositionAndRotation(o, Quaternion.LookRotation(d)); }
        }
        static int Bos(YayliMermi[] L) { int en = 0; for (int i = 0; i < L.Length; i++) { if (!L[i].var_) return i; if (L[i].t > L[en].t) en = i; } return en; }
        internal void TopGeldi(AracAtisi a) { if (a.Atan == Y.BenNo) return; var v = Y.Bul(a.Arac); if (v != null) { TopGorunum(v, a.Konum, a.Yon); AracSilah.Tepme(v.d); } TopMermisi(a.Konum, a.Yon, false); }

        // ---- makineli
        void MgSes(Vector3 o, bool ben) => SesCalar.Cal(s_Ses[Random.Range(0, 3)], o, ben ? .55f : .8f, .86f + Random.value * .08f, 330f);
        internal void MakineliGeldi(AracAtisi a)
        {
            var v = Y.Bul(a.Arac); if (v != null && v == Y.surucu.arac && !v.d.Siper && Y.surucu.AracSilahi) return; if (a.Atan == Y.BenNo && Y.BenNo >= 0 || Vector3.Distance(a.Konum, SurusEfekt.KameraYeri) > 480f) return; float t = Isin(a.Konum, a.Yon, 200f); var s = a.Konum + a.Yon * t; var e = SurusEfekt.Al(); bool mg = v != null && v.d.bil.makineli;
            if (mg) v.d.geri = 1; if (e != null) { e.NamluAlevi(a.Konum, a.Yon, mg ? 3.1f : 1f); if (t < 200f && Random.value < .4f) e.Carpma(s, false); } Cizgi(a.Konum, s); MgSes(a.Konum, false);
        }
        float Isin(Vector3 o, Vector3 d, float en) => (float)Math.Min(en, Y.dunya.Isin(-o.x, o.y, o.z, -d.x, d.y, d.z, en));
        void Mermi(AracNesne v)
        {
            var o = U(silah.o); var d = U(silah.yon); d += new Vector3(Random.value - .5f, Random.value - .5f, Random.value - .5f) * .009f; d.Normalize(); float en = Isin(o, d, (float)AracSilah.MgMenzil); bool duvar = en < AracSilah.MgMenzil - .5; int kisi = -1; if (kisiIsin != null ? kisiIsin(o, d, en, v.No, out float t, out int k) : Y.KisiKapsul(o, d, en, v.No, out t, out k)) { en = t; kisi = k; }
            int ar = -1; if (Y.Isin(o, d, en, v.No, out float ta, out int ai, out _)) { en = ta; ar = ai; kisi = -1; } var son = o + d * en; bool mg = v.d.bil.makineli; if (mg) v.d.geri = 1; var e = SurusEfekt.Al(); if (e != null) { e.NamluAlevi(o, d, mg ? 3.1f : 1f); if (ar >= 0 || kisi < 0 && duvar) e.Carpma(son, ar >= 0); } Cizgi(o, son); MgSes(o, true); if (Y.oyuncu.kamera != null) Y.oyuncu.kamera.Sars(.035f, .08f);
            if (ar >= 0 && Y.durum != null) Y.durum.IsabetYaz(new IsabetBilgisi()); if (Y.Cevrimici) { Y.mac.MakineliAt(o, d, kisi, ar); return; } if (kisi >= 0) { if (kisiVur != null) kisiVur(kisi, 22f, o); } else if (ar >= 0) Y.CanYaz(Y.Bul(ar), Y.Bul(ar).d.can - 26, false);
        }

        // ---- uçak bombası
        /// <summary>Savaş uçağından bomba bırakır: sınırsız, iki bırakış arası 0,72 sn, en az 9 m yükseklikte.</summary>
        public void BombaBirak()
        {
            var v = Y.surucu.arac; if (v == null || !v.d.bil.jet || Y.surucu.koltuk > 0 || v.d.bozuk || Y.simdi - _sonB < 720) return; _sonB = Y.simdi; if (Y.hava.Yukseklik(v.d) < 9) { if (Y.durum != null) Y.durum.DuyuruYaz("Bomba için yüksel", 1.2f); return; } if (Y.Cevrimici) { Y.mac.HavadanBombaBirak(); return; }
            double yn = ((++_bomNo & 1) == 1 ? 1 : -1) * 2.3, s = Math.Sin(v.d.yaw), c = Math.Cos(v.d.yaw); BombaDus(v.d.pos.x + c * yn, v.d.pos.y + .4, v.d.pos.z - s * yn, s * v.d.speed, v.d.vy, c * v.d.speed, true);
        }
        internal void BombaGeldi(AracAtisi a) { var s = Y.surucu; BombaDus(-a.Konum.x, a.Konum.y, a.Konum.z, -a.Yon.x, a.Yon.y, a.Yon.z, s.arac != null && s.arac.No == a.Arac && s.koltuk <= 0); }
        void BombaDus(double x, double y, double z, double vx, double vy, double vz, bool ben)
        {
            int i = Bos(bombalar); var m = bombalar[i]; m.At(x, y, z, vx, vy, vz, BombaG, 14); m.ben = ben; _iz[i] = 0f; _islik[i] = false; if (_bomG[i] == null && _bomK != null) _bomG[i] = UnityEngine.Object.Instantiate(_bomK, Y.transform, false).transform; if (_bomG[i] != null) _bomG[i].gameObject.SetActive(true); SesCalar.Cal("surgu", U(m.x), .8f, .55f, 60f);
        }
        /// <summary>arac56.js dus: bombanın yer çekimi.</summary>
        public const double BombaG = 9.81;
        /// <summary>Sunucudaki uçak bombası ya da füze patladı: bomba kamerası orada kalır.</summary>
        public void Vurdu(Vector3 p) => bombaKamera.Vurdu(-p.x, p.y, p.z);

        // ---- kare
        internal void Kare(float dt)
        {
            var s = Y.surucu; var o = Y.oyuncu; bool kul = s.AracSilahi && o.Govde.yasiyor && !o.Govde.yarali; if (kul) Nisanci(s.arac, o, dt); for (int i = 0; i < NC; i++) if (_cT[i] > 0f && (_cT[i] -= dt) <= 0f) _cizgi[i].enabled = false;
            for (int i = 0; i < _top.Length; i++) { var m = _top[i]; if (m.var_) TopIlerle(i, m, dt); } for (int i = 0; i < bombalar.Length; i++) { var m = bombalar[i]; if (m.var_) BombaIlerle(i, m, dt); }
            if (s.arac != null && s.arac.d.bil.jet && s.koltuk <= 0) bombaKamera.Kare(Y.dunya, s.arac.d, dt, bombalar, true); else bombaKamera.Sifirla();
        }
        void Nisanci(AracNesne v, OyuncuHareket o, float dt)
        {
            var d = v.d; var k = o.kamera; Vector3 yr = k != null ? k.NisanYeri : U(o.Govde.pos), yn = k != null ? k.NisanYonu : OyuncuHareket.Yon(o.Govde.yaw, o.Govde.pitch); float en = d.olcu.kuleTop ? 620f : (float)AracSilah.MgMenzil, u = Hedef(yr, yn, en, v.No, U(o.Govde.pos)); var h = yr + yn * u; bool ates = o.Kontrol.Ates;
            var g = new NisanGirdi { hx = -h.x, hy = h.y, hz = h.z, yaw = o.Govde.yaw, pitch = o.Govde.pitch, ates = ates, nisan = d.bil.makineli && (o.Kontrol.nisanIstek || o.baglam.fpp) }; silah.Nisan(d, dt, g); if (d.dolum > Y.simdi) _doldu = true;
            if (ates && d.dolum <= Y.simdi && silah.Bos(d)) { if (Y.simdi - _sonBos > 700) { _sonBos = Y.simdi; SesCalar.Cal("bos_tetik", v.Konum, .7f); if (Y.durum != null) Y.durum.DuyuruYaz(d.olcu.kuleTop ? "Top mermisi bitti" : "Makineli mermisi bitti", 1.2f); } return; }
            if (d.olcu.kuleTop) { if (ates && silah.TopAt(d, Y.simdi, _uc, doldurmaKati != null ? doldurmaKati() : 1f)) { var p = U(_uc); var y = U(silah.yon); TopGorunum(v, p, y); TopMermisi(p, y, true); if (Y.Cevrimici) Y.mac.TopAt(y); } } else for (int n = silah.MakineliAt(d, dt, Y.simdi, ates); n > 0; n--) Mermi(v);
            if (_doldu && d.dolum <= Y.simdi) { _doldu = false; SesCalar.Cal("surgu", v.Konum, .7f, d.olcu.kuleTop ? .7f : .8f, 20f); }
        }
        // game.js crossPoint: nişangâhın değdiği yer
        float Hedef(Vector3 o, Vector3 d, float en, int haric, Vector3 ben) { float az = Vector3.Distance(o, ben) * .9f, t = Isin(o, d, en); if (Y.Isin(o, d, t, haric, out float ta, out _, out _) && ta > az) t = ta; return t < az ? az : t; }

        void TopIlerle(int i, YayliMermi m, float dt)
        {
            double h = Math.Sqrt(m.v.x * m.v.x + (m.v.y - m.g * dt) * (m.v.y - m.g * dt) + m.v.z * m.v.z), L = h * dt; var o = U(m.x); var d = new Vector3(-(float)m.v.x, (float)(m.v.y - m.g * dt), (float)m.v.z).normalized; AracNesne ar = null; int ben = Y.surucu.arac != null ? Y.surucu.arac.No : -1;
            if (Y.Isin(o, d, Isin(o, d, (float)L), ben, out float t, out int a, out _)) { ar = Y.Bul(a); var p = o + d * t; m.x.x = -p.x; m.x.y = p.y; m.x.z = p.z; m.var_ = false; m.vurdu = true; } else m.TopAdim(Y.dunya, dt); if (_topG[i] != null) { if (m.var_) _topG[i].SetPositionAndRotation(U(m.x), Quaternion.LookRotation(U(m.v))); else _topG[i].gameObject.SetActive(false); }
            if (m.var_ || !m.vurdu || !m.ben || Y.Cevrimici) return; var y = U(m.x); var e = SurusEfekt.Al(); if (e != null) e.Patlama(y); if (patlamaHasari != null) patlamaHasari(y, (float)AracSilah.TopYaricap, 150f); if (ar != null) Y.CanYaz(ar, ar.d.can - 900, false);
        }
        void BombaIlerle(int i, YayliMermi m, float dt)
        {
            m.BombaAdim(Y.dunya, dt); var p = U(m.x); var e = SurusEfekt.Al(); float uz = Vector3.Distance(p, SurusEfekt.KameraYeri), b = Mathf.Clamp(uz / 13f, 1f, 7f); if (_bomG[i] != null) { if (m.var_) { _bomG[i].SetPositionAndRotation(p, Quaternion.LookRotation(U(m.v))); _bomG[i].localScale = new Vector3(b, b, b); } else _bomG[i].gameObject.SetActive(false); }
            if (m.var_) { if ((_iz[i] -= dt) <= 0f && uz < 420f) { _iz[i] = .07f; if (e != null) e.Iz(p, .34f * b, .7f); } if (!_islik[i] && m.v.y < -18 && uz < 260f) { _islik[i] = true; SesCalar.Cal("bomba_islik", p, .7f, 1.15f, 260f); } return; }
            if (!m.vurdu || Y.Cevrimici) return; if (e != null) e.BombaPatlama(p); Vurdu(p); if (patlamaHasari != null) patlamaHasari(p, 13f, 230f); // çevrim içinde patlamayı sunucunun 'pat' iletisi çizer
        }

        // ---- gösterge
        internal void Gosterge(OyunDurumu D)
        {
            var s = Y.surucu; var g = default(TopGostergesi); var m = default(TaramaliGostergesi); if (s.AracSilahi)
            {
                var d = s.arac.d; float kal = Mathf.Max(0f, (float)(d.dolum - Y.simdi) / 1000f), dol = (float)silah.Dolum(d, Y.simdi); silah.Dusus(d, _n);
                if (d.bil.makineli) { m.var = true; m.nisanda = Y.oyuncu.Kontrol.nisanIstek || Y.oyuncu.baglam.fpp; m.mermi = AracSilah.Hak(d); m.dolum = kal > 0f ? dol : -1f; } g.var = true; g.top = d.olcu.kuleTop; g.mermi = AracSilah.Hak(d); g.kalanSn = kal; g.dolum = dol; g.donmez = silah.disarida; g.namlu = U(_n); g.hazir = g.top ? dol >= 1f && g.mermi > 0 && silah.sapma < .02 : !silah.disarida;
            }
            D.top = g; D.taramali = m;
        }
    }
}
