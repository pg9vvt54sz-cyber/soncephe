using System;
using System.Threading.Tasks;
using SonCephe.Web.Hareket;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Bir gövdenin taşıdıkları (web/kavrama.js sirtPozu, sarjorParca, gecis): eldeki ve sırttaki silahlar, kılıftaki tabanca, bıçak, bomba; şarjör değiştirirken şarjör sol ele geçer. Yerel oyuncu, uzak oyuncu ve kukla aynı sınıfı kullanır.
    /// Silah elden sırta (ve geri) yumuşak gider; nesneler bir kez kurulur, gösterilip gizlenir.
    /// </summary>
    public sealed class SilahTasiyici
    {
        const float GecisSn = .34f;
        sealed class Tas { public string id, desen = "", durbun = "", ek = ""; public bool yan; public SilahGorunum g; public int surum; public bool elde, yerlesti; public float gec = 1f; public Vector3 hp, bp; public Quaternion hq = Quaternion.identity, bq = Quaternion.identity; public int sarjor; public Transform sol0; public Vector3 solYer; }
        readonly Tas[] _t = { new Tas(), new Tas(), new Tas() }; string _kar = ""; Transform _sag, _sol, _sirt, _kilif; HareketIK _ik; float _sirtZ, _ck; bool _kuruldu, _gizli; int _el = -1;
        EldeGorunum _bicak, _bomba; string _bicakId, _bicakDesen, _bombaDesen; int _bicakS, _bombaS; bool _bicakVar, _bombaVar, _sis; Transform _ikNamlu;
        /// <summary>Sırttaki çantanın kalınlığı (KarakterGorunum.SirtEk); değişince silahlar yeniden yerleşir.</summary>
        public Func<float> SirtEk;
        /// <summary>Eldeki yuva; -1: hepsi sırtta.</summary>
        public int Eldeki => _el;
        public string Karakter => _kar;

        /// <summary>İskelete bağlanır. kemik: web kemik adıyla dönüşüm (KarakterGorunum.Kemik).</summary>
        public void Kur(string karakter, Func<string, Transform> kemik, HareketIK ik)
        {
            Ayir(); _kar = karakter ?? ""; _ik = ik; _kemik = kemik; _sag = kemik("Right_Hand"); _sol = kemik("Left_Hand"); var o = TutusVeri.Olcu(_kar) ?? TutusVeri.Olcu("Erkek"); var c = kemik("UpperChest"); var u = kemik("Right_UpperLeg"); if (_sag == null || c == null || u == null || o == null) { _kuruldu = false; return; }
            if (_ik != null) _ik.TutusKur(_kar, kemik); _sirtZ = o.sirt.z; _sirt = Yuva("SilahSirt", c, o.cepDonus, Vector3.zero); _kilif = Yuva("SilahKilif", u, o.kalcaDonus, o.kalca + new Vector3(.018f, 0f, .01f)); _kuruldu = true;
            for (int i = 0; i < 3; i++) if (_t[i].g != null) Yerlestir(_t[i], i, false); BicakYerlestir(); BombaYerlestir();
        }
        // kemiğin altında, bağlama duruşunda karakterin eksenlerinde duran yer
        static Transform Yuva(string ad, Transform kemik, Quaternion bag, Vector3 yer) { var t = new GameObject(ad).transform; t.SetParent(kemik, false); var q = Quaternion.Inverse(bag); t.localRotation = q; t.localPosition = q * yer / Mathf.Max(1e-4f, kemik.lossyScale.x); return t; }
        /// <summary>İskelet değişecek ya da gidecek: taşınanlar bırakılmadan çözülür.</summary>
        public void Ayir()
        {
            for (int i = 0; i < 3; i++) if (_t[i].g != null) { SarjorTak(_t[i]); _t[i].g.transform.SetParent(null, false); _t[i].g.gameObject.SetActive(false); _t[i].yerlesti = false; }
            if (_bicak != null) { _bicak.transform.SetParent(null, false); _bicak.gameObject.SetActive(false); } if (_bomba != null) { _bomba.transform.SetParent(null, false); _bomba.gameObject.SetActive(false); }
            Esya(null); if (_sirt != null) UnityEngine.Object.Destroy(_sirt.gameObject); if (_kilif != null) UnityEngine.Object.Destroy(_kilif.gameObject); _sirt = _kilif = null; if (_ik != null && _ikNamlu != null) _ik.SilahKoy(null, null); _ikNamlu = null; _kuruldu = false;
        }
        public void Kapat()
        {
            Ayir(); for (int i = 0; i < 3; i++) { _t[i].surum++; if (_t[i].g != null) UnityEngine.Object.Destroy(_t[i].g.gameObject); _t[i].g = null; _t[i].id = null; } _bicakS++; _bombaS++; if (_bicak != null) UnityEngine.Object.Destroy(_bicak.gameObject); if (_bomba != null) UnityEngine.Object.Destroy(_bomba.gameObject); _bicak = _bomba = null; _bicakId = null; _bombaVar = _bicakVar = false; _el = -1;
        }

        /// <summary>Yuvadaki silah (0, 1 uzun, 2 tabanca); id null: boş. Değişmediyse iş yapmaz.</summary>
        public void Yaz(int yuva, string id, string desen = "", string durbun = "", bool yan = false, string ek = "")
        {
            var t = _t[yuva]; desen = desen ?? ""; durbun = durbun ?? ""; ek = ek ?? "";
            if (t.id != id) { t.id = id; t.surum++; t.yerlesti = false; t.gec = 1f; if (t.g != null) { SarjorTak(t); if (_ikNamlu == t.g.Namlu) { _ik.SilahKoy(null, null); _ikNamlu = null; } UnityEngine.Object.Destroy(t.g.gameObject); t.g = null; } t.desen = desen; t.durbun = durbun; t.yan = yan; t.ek = ek; if (id != null) _ = Al(t, yuva); return; }
            if (id == null || t.desen == desen && t.durbun == durbun && t.yan == yan && t.ek == ek) return; bool d = t.desen != desen, u = t.durbun != durbun || t.yan != yan, e = t.ek != ek; t.desen = desen; t.durbun = durbun; t.yan = yan; t.ek = ek; if (t.g == null) return; if (d) _ = t.g.DesenKoy(desen); if (u) _ = t.g.DurbunTak(durbun, yan ? "yan" : ""); if (e) _ = t.g.NamluTak(ek);
        }
        async Task Al(Tas t, int yuva)
        {
            int s = t.surum; string d = t.desen, u = t.durbun, e = t.ek; bool y = t.yan; var g = await SilahGorunum.Olustur(t.id, null, d, u, y ? "yan" : "", e); if (g == null) return; if (s != t.surum) { UnityEngine.Object.Destroy(g.gameObject); return; }
            t.g = g; if (t.desen != d) _ = g.DesenKoy(t.desen); if (t.durbun != u || t.yan != y) _ = g.DurbunTak(t.durbun, t.yan ? "yan" : ""); if (t.ek != e) _ = g.NamluTak(t.ek); t.yerlesti = false; t.sarjor = 0; if (_kuruldu) Yerlestir(t, yuva, false); else g.gameObject.SetActive(false);
        }

        /// <summary>Eldeki ve sırttaki silahlar çizilebilir durumda mı; bozulan yeniden kurulur (lobi arada bir çağırır).</summary>
        public void Onar() { if (_gizli || !_kuruldu) return; for (int i = 0; i < 3; i++) { var t = _t[i]; if (t.g == null || t.id == null) continue; if (!t.g.gameObject.activeSelf) t.g.gameObject.SetActive(true); if (t.g.Onar()) continue; string id = t.id; t.id = null; Debug.LogWarning("[SonCephe] silah yeniden kuruluyor: " + id); Yaz(i, id, t.desen, t.durbun, t.yan, t.ek); } }

        /// <summary>Bu yuva ele gelir (-1: hepsi sırta). hizli: yerden alınan silah doğrudan eldedir.</summary>
        public void Ele(int yuva, bool hizli = false) { if (_el == yuva) return; int o = _el; _el = yuva; if (!_kuruldu) return; if (o >= 0) Yerlestir(_t[o], o, true); if (yuva >= 0) Yerlestir(_t[yuva], yuva, !hizli); }

        void Yerlestir(Tas t, int yuva, bool yumusak)
        {
            if (t.g == null || !_kuruldu) return; var n = t.g.transform; bool ilk = !t.yerlesti || !yumusak; Vector3 w = n.position; Quaternion q = n.rotation; t.elde = yuva == _el; t.g.gameObject.SetActive(!_gizli); if (t.sarjor != 0) SarjorTak(t);
            if (t.elde) { t.g.EleTak(_sag, _kar); if (_ik != null) { _ik.SilahKoy(t.g.Namlu, t.g.SolEl, t.g.Bilgi); _ikNamlu = t.g.Namlu; } }
            else { if (_ikNamlu == t.g.Namlu && _ik != null) { _ik.SilahKoy(null, null); _ikNamlu = null; } SirtaTak(t, yuva); }
            t.hp = n.localPosition; t.hq = n.localRotation; if (t.elde && _ik != null) _ik.SilahKok(n); t.yerlesti = true; t.gec = 1f; if (ilk) return; var e = n.parent; t.bp = e.InverseTransformPoint(w); t.bq = Quaternion.Inverse(e.rotation) * q; t.gec = 0f; n.SetPositionAndRotation(w, q);
        }

        /// <summary>
        /// Sırttaki yer (web: sirtPozu): tabanca sağ kalçada kılıfta, namlu aşağı; uzun silah çanta varsa çantanın kendi yanında, yoksa sırtta çapraz; şarjör dışa bakar. İlk yuva bir, ikinci yuva öbür yanda.
        /// </summary>
        void SirtaTak(Tas t, int yuva)
        {
            var b = t.g.Bilgi; var n = t.g.transform; if (b.Tabanca) { n.SetParent(_kilif, false); var k = Quaternion.AngleAxis(90f - .08f * Mathf.Rad2Deg, Vector3.right); n.localRotation = k; n.localPosition = -(k * b.kabza); return; }
            Poz(b, yuva == 1 && _t[0].id != null ? 1 : 0, yuva == 1 && _t[0].id != null && _el != 0, out var p, out var q); n.SetParent(_sirt, false); n.localPosition = p; n.localRotation = q;
        }
        // web'in kök ekseninde kurulur, sonra x çevrilir
        void Poz(SilahBilgi b, int kat, bool ust, out Vector3 p, out Quaternion q)
        {
            float sag = kat == 1 ? 1f : -1f, x0 = sag < 0f ? b.kutu.max.x : -b.kutu.min.x;   // web: sag<0 → −kutu[0].x, sag>0 → kutu[1].x; Unity kutusunda x çevrilidir
            var f = new Vector3(sag * (_ck > 0f ? .1f : -.42f), -.95f, 0f).normalized; var e = new Vector3(0f, 0f, sag); var ileri = WebKoordinat.Nokta(f); var x = -WebKoordinat.Nokta(e); q = Quaternion.LookRotation(ileri, Vector3.Cross(ileri, x));
            float L = b.kutu.max.z - b.kutu.min.z, orta = (b.kutu.min.z + b.kutu.max.z) * .5f; var o = WebKoordinat.Nokta(new Vector3(_ck > 0f ? sag * (_ck + .068f) : 0f, -.13f - (L > 1f ? .04f : 0f), _sirtZ - (_ck > 0f ? .055f : 0f) - x0 - .012f - (_ck > 0f ? 0f : ust ? .055f : 0f)));
            p = o - q * new Vector3(0f, (b.dipcikVar ? b.dipcik.y : b.kabza.y) + .02f, orta);
        }

        public void Bicak(bool var_, string tur = null, string desen = "")
        {
            _bicakVar = var_; if (var_ && tur != null && (_bicakId != tur || _bicakDesen != desen)) { bool yeni = _bicakId != tur; _bicakId = tur; _bicakDesen = desen; if (yeni || _bicak == null) _ = BicakAl(); else _ = _bicak.DesenKoy(desen); } if (_bicak != null) _bicak.gameObject.SetActive(var_ && !_gizli && _kuruldu); Kavrat();
        }
        async Task BicakAl() { int s = ++_bicakS; var g = await EldeGorunum.Bicak(_bicakId, null, _bicakDesen); if (g == null) return; if (s != _bicakS) { UnityEngine.Object.Destroy(g.gameObject); return; } if (_bicak != null) UnityEngine.Object.Destroy(_bicak.gameObject); _bicak = g; BicakYerlestir(); }
        void BicakYerlestir() { if (_bicak == null) return; var t = TutusVeri.Bicak(_kar, _bicakId) ?? TutusVeri.Bicak("Erkek", _bicakId); Ele(_bicak, t, _bicakVar); _bicTut = t; if (_ik != null) _ik.BicakKoy(t, _bicakId == "karambit"); Kavrat(); }
        // parmaklar elde görüneni kavrar
        ElTutus _bicTut, _bomTut; void Kavrat() { if (_ik != null) _ik.Kavra(_esya != null ? TutusVeri.Bul(_kar, "ElBombasi")?.sag : _bicakVar && _bicak != null ? _bicTut : _bombaVar && _bomba != null ? _bomTut : null); }
        void Ele(EldeGorunum g, ElTutus t, bool acik) { if (!_kuruldu) { g.gameObject.SetActive(false); return; } g.transform.SetParent(_sag, false); if (t != null) { var q = Quaternion.Inverse(t.donus); g.transform.localRotation = q; g.transform.localPosition = q * -t.yer; } g.gameObject.SetActive(acik && !_gizli); }
        /// <summary>Eldeki bomba; elden çıkınca var_ false yazılır.</summary>
        public void Bomba(bool var_, bool sis = false, string desen = "")
        {
            _bombaVar = var_; if (var_ && (_bomba == null || _sis != sis || _bombaDesen != desen)) { _sis = sis; _bombaDesen = desen; _ = BombaAl(); } if (_bomba != null) _bomba.gameObject.SetActive(var_ && !_gizli && _kuruldu); Kavrat();
        }
        async Task BombaAl() { int s = ++_bombaS; var g = await EldeGorunum.Bomba(_sis, null, _bombaDesen); if (g == null) return; if (s != _bombaS) { UnityEngine.Object.Destroy(g.gameObject); return; } if (_bomba != null) UnityEngine.Object.Destroy(_bomba.gameObject); _bomba = g; BombaYerlestir(); }
        void BombaYerlestir() { if (_bomba == null) return; var t = TutusVeri.Bul(_kar, "ElBombasi"); _bomTut = t != null ? t.sag : null; Ele(_bomba, _bomTut, _bombaVar); Kavrat(); }

        // ------------------------------------------------------------ iyileşirken sağ avuçta duran sargı ya da kutu (HareketIK söyler)
        string _esya; GameObject _esyaG; int _esyaS; Func<string, Transform> _kemik;
        void Esya(string t) { if (_esya == t) return; if (_esyaG != null) { UnityEngine.Object.Destroy(_esyaG); _esyaG = null; Icerik.Birak<GameObject>("Esya/" + _esya); } _esya = t; _esyaS++; if (t != null) _ = EsyaAl(t); Kavrat(); }
        async Task EsyaAl(string t)
        {
            int s = _esyaS; var p = await Icerik.Al<GameObject>("Esya/" + t); if (p == null) return; bool kutu = t == "enerji"; float r = kutu ? Hareket.ElIsleri.KutuR : Hareket.ElIsleri.RuloR;
            if (s != _esyaS || _sag == null || !_kuruldu || !Hareket.ElIsleri.Avuc(_sag, _kemik("Right_MiddleProximal"), _kemik("Right_IndexProximal"), _kemik("Right_PinkyProximal"), r, !kutu, out var y, out var q)) { Icerik.Birak<GameObject>("Esya/" + t); if (s == _esyaS) _esya = null; return; }
            float e = 1f / Mathf.Max(1e-4f, _sag.lossyScale.x), o = kutu ? .40f : .32f; _esyaG = UnityEngine.Object.Instantiate(p, _sag, false); var n = _esyaG.transform; n.localRotation = q; n.localScale = Vector3.one * (o * e); n.localPosition = (y - q * new Vector3(0f, (kutu ? .139f : .0575f) * o, 0f)) * e; _esyaG.SetActive(!_gizli);
        }

        /// <summary>Birinci şahısta, dürbünde ya da kapalı araçta hiçbiri çizilmez.</summary>
        public void Gizle(bool g) { if (_gizli == g) return; _gizli = g; if (_esyaG != null) _esyaG.SetActive(!g); for (int i = 0; i < 3; i++) if (_t[i].g != null) _t[i].g.gameObject.SetActive(!g && _kuruldu); if (_bicak != null) _bicak.gameObject.SetActive(_bicakVar && !g && _kuruldu); if (_bomba != null) _bomba.gameObject.SetActive(_bombaVar && !g && _kuruldu); }

        /// <summary>Tek tek dolan silahta bu dolumda girecek fişek (0: dolu takım).</summary>
        public int fisek;
        /// <summary>Her karede (animasyondan önce de olur): elden sırta geçiş, şarjör ve pompa. dolum: 0–1, sürmüyorsa −1 · atisGecen: son atıştan bu yana sn.</summary>
        public void Kare(float dt, float dolum, float atisGecen)
        {
            if (!_kuruldu) return; Esya(_ik != null ? _ik.EldeEsya : null); float ck = SirtEk != null ? SirtEk() : 0f; if (Mathf.Abs(ck - _ck) > .002f) { _ck = ck; for (int i = 0; i < 3; i++) if (_t[i].g != null && !_t[i].elde) Yerlestir(_t[i], i, false); } if (_gizli) return;
            for (int i = 0; i < 3; i++)
            {
                var t = _t[i]; if (t.g == null) continue; if (t.gec < 1f) { t.gec = Mathf.Min(1f, t.gec + dt / GecisSn); float k = t.gec * t.gec * (3f - 2f * t.gec); var n = t.g.transform; n.localPosition = Vector3.Lerp(t.bp, t.hp, k); n.localRotation = Quaternion.Slerp(t.bq, t.hq, k); if (_ik != null) _ik.SilahYer(n); }
                if (!t.elde) continue; int s = 0; if (dolum >= 0f && dolum < 1f) { var e = DolumEgrisi.Al(t.g.Bilgi, dolum, fisek); s = t.g.Bilgi.ustenDolum || t.g.Bilgi.parca > 1 ? e.fisek ? 1 : 0 : e.tak ? 0 : e.gor ? 1 : 2; }
                if (s != t.sarjor) { if (s == 0) SarjorTak(t); else { t.sarjor = s; t.g.SarjorCikar(s == 1 ? _sol : null, _kar); } } if (t.g.Bilgi.parca > 1 && atisGecen < 1.2f) t.g.PompaKoy(atisGecen);
            }
        }
        static void SarjorTak(Tas t) { t.sarjor = 0; t.g.SarjorTak(); }

        /// <summary>Eldeki silahın namlu ucu (dünya); silah görünmüyorsa false.</summary>
        public bool Namlu(out Vector3 yer) { yer = default; if (_el < 0 || _gizli || _t[_el].g == null || !_kuruldu) return false; yer = _t[_el].g.Namlu.position; return true; }
        public SilahGorunum Gorunum(int yuva) => yuva < 0 ? null : _t[yuva].g;
        /// <summary>Ölen kişinin silahı: gövdeden ayrılıp çağırana verilir (düşen silah).</summary>
        public SilahGorunum Kopar(int yuva)
        {
            if (yuva < 0) return null; var t = _t[yuva]; var g = t.g; if (g == null) return null; if (t.sarjor != 0) SarjorTak(t); g.transform.SetParent(null, true); if (_ikNamlu == g.Namlu && _ik != null) { _ik.SilahKoy(null, null); _ikNamlu = null; } t.g = null; t.id = null; t.surum++; t.yerlesti = false; if (_el == yuva) _el = -1; return g;
        }
    }
}
