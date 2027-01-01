using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>Birinci şahıs görünümünün bir karedeki girdisi; OyuncuSavas doldurur.</summary>
    public struct GozGirdi
    {
        public bool gorunur; public string silah, desen, durbun, namluEki; /// <summary>Yan nişangâh takılı · onunla nişan alınıyor.</summary>
        public bool yanVar, yanAcik;
        public bool kinda, bicakta, iyilesiyor; public string bicakTur, bicakDesen; /// <summary>Yakın dövüş: sag, sol, agir, cek, bak (null yok) ve evresi 0–1.</summary>
        public string su; public float suT;
        public bool yumruk; public float gard; public bool yumrukVar;
        public BombaHali bomba; public bool sis, bombaCikti; public string bombaDesen;
        /// <summary>Optiğin nişan payı 0–1 · dolumun evresi (−1 yok) · son atıştan bu yana (sn) · incelemenin süresi (−1 yok).</summary>
        public float nisan, dolum, atisGecen, incele; public int fisek; public bool bosDolum, sarjorBos, tetik, demir, hizliAl;
        public float kosu, depar; /// <summary>rahat: ateş, nişan, dolum yok.</summary>
        public bool rahat, yerde, hareketli; public float hiz, vy, yan, adim;
    }

    /// <summary>
    /// Birinci şahıs silahı, bıçağı, bombası ve elleri (web/game.js vmGun, vmUpdate, vmNisan, vmShot, vmBicak, vmBomba). Web ayrı bir sahnede 50→36 derecelik kamerayla çizer; burada görünüm kameranın önünde küçültülür ve görüş açısı farkı ölçeğe yazılır:
    /// ekranda aynı yer ve boy, ek kamera yok, duvara girmez.
    /// </summary>
    public sealed class GozSilahi
    {
        const float K = .3f, KEN = .17f; static readonly Vector3 MIL = new Vector3(0f, -.12f, .38f);
        sealed class Eldeki { public string id; public SilahGorunum g; public Transform h; public readonly List<Transform> surgu = new List<Transform>(); public readonly List<float> sz = new List<float>(); public bool yukleniyor; public string desen, durbun, ek; public bool yan; public int son; }
        readonly Dictionary<string, Eldeki> _s = new Dictionary<string, Eldeki>(); Eldeki _e; readonly GozKollari _kol = new GozKollari(); public GozKollari Kollar => _kol;
        EldeGorunum _bicak, _bomba; string _bicakIs = "", _bombaIs = ""; readonly List<Transform> _bk = new List<Transform>(); readonly List<Quaternion> _bq = new List<Quaternion>(); GameObject _kolKok;
        float _run, _spr, _iy, _ph, _kick, _ky, _slide, _cek, _yan, _hvy, _hava, _inis, _alc, _bcK, _rk, _bomU, _an, _yur, _kosF, _faz, _gard, _ince, _inceT, _hp = 1f; bool _sarjorCikti, _fisek, _uzun; int _kare; string _kar = "Erkek";
        public Transform Kok { get; private set; }
        /// <summary>Silahın gerçek boyutunun kaçta kaçı çiziliyor.</summary>
        public float Olcek { get; private set; } = K;
        /// <summary>Silah incelenirken üst kolun da çizilmesi gerekir (KarakterGorunum.GorusSec(BirinciUzunKol)).</summary>
        public System.Action<bool> UzunKol;

        public GozSilahi() { Kok = new GameObject("GozSilahi").transform; Kok.gameObject.SetActive(false); }
        public static async Task Hazirla() { await GozVeri.Yukle(); await TutusVeri.Yukle(); await SilahVeri.Yukle(); }
        /// <summary>Kol görünümü: kök GozSilahi'nin altına alınır. govde: oyuncunun asıl karakteri.</summary>
        public void KolKoy(GameObject kol, Animator an, Transform govde, Animator gan, string karakter)
        {
            KolBirak(); _kar = karakter; if (kol == null) return; _kolKok = kol; kol.transform.SetParent(Kok, false); kol.transform.localPosition = Vector3.zero; if (!_kol.Kur(kol.transform, an, govde, gan, karakter)) Debug.LogWarning("Birinci şahıs kolunun kemikleri bulunamadı: " + karakter);
        }
        public void KolBirak() { _kol.Birak(); if (_kolKok != null) { _kolKok.transform.SetParent(null, false); _kolKok = null; } }

        // ------------------------------------------------------------------ yükleme
        async void Yukle(Eldeki e, GozGirdi g)
        {
            e.yukleniyor = true;
            if (e.g == null) { var s = await SilahGorunum.Olustur(e.id, e.h, g.desen, g.durbun, g.yanVar ? "yan" : "", g.namluEki); if (e.h == null) { if (s != null) Object.Destroy(s.gameObject); return; } e.g = s; if (s != null) { s.SolElAyarla(_kar); foreach (var r in s.GetComponentsInChildren<Transform>(true)) if (r.name.StartsWith("Surgu") && !r.parent.name.StartsWith("Surgu")) { e.surgu.Add(r); e.sz.Add(r.localPosition.z); } } }
            else { await e.g.DesenKoy(g.desen); if (e.g != null) await e.g.DurbunTak(g.durbun, g.yanVar ? "yan" : ""); if (e.g != null) await e.g.NamluTak(g.namluEki); }
            e.desen = g.desen; e.durbun = g.durbun; e.yan = g.yanVar; e.ek = g.namluEki; e.yukleniyor = false; if (e.g != null) e.g.Golge(false);
        }
        void SilahSec(in GozGirdi g)
        {
            if (g.silah == null) { if (_e != null) { _e.h.gameObject.SetActive(false); _e = null; } return; }
            if (_e == null || _e.id != g.silah)
            {
                SarjorGeri(); if (_e != null) _e.h.gameObject.SetActive(false); if (!_s.TryGetValue(g.silah, out var e)) { e = new Eldeki { id = g.silah, h = new GameObject("El_" + g.silah).transform }; e.h.SetParent(Kok, false); _s[g.silah] = e; if (_s.Count > 4) Eskiyi(e); } _e = e; _e.h.gameObject.SetActive(true); _cek = 1f;
            }
            _e.son = _kare; if (!_e.yukleniyor && (_e.g == null ? _e.desen == null : _e.desen != g.desen || _e.durbun != g.durbun || _e.yan != g.yanVar || _e.ek != g.namluEki)) Yukle(_e, g);
        }
        void Eskiyi(Eldeki haric) { Eldeki en = null; foreach (var kv in _s) if (kv.Value != haric && !kv.Value.yukleniyor && (en == null || kv.Value.son < en.son)) en = kv.Value; if (en == null) return; _s.Remove(en.id); Object.Destroy(en.h.gameObject); }
        async void BicakYukle(string tur, string desen)
        {
            string ad = tur + "|" + desen; if (_bicakIs == ad) return; _bicakIs = ad; var b = await EldeGorunum.Bicak(tur, Kok, desen); if (_bicakIs != ad || Kok == null) { if (b != null) Object.Destroy(b.gameObject); return; } if (_bicak != null) Object.Destroy(_bicak.gameObject); _bicak = b; _bk.Clear(); _bq.Clear(); if (b == null) return; GolgeKapat(b);
            foreach (var n in new[] { "kol_ust", "kol_alt" }) { var t = WebTablo.Bul(b.transform, n); if (t != null) { _bk.Add(t); _bq.Add(t.localRotation); } }
        }
        async void BombaYukle(bool sis, string desen) { string ad = sis + "|" + desen; if (_bombaIs == ad) return; _bombaIs = ad; var b = await EldeGorunum.Bomba(sis, Kok, desen); if (_bombaIs != ad || Kok == null) { if (b != null) Object.Destroy(b.gameObject); return; } if (_bomba != null) Object.Destroy(_bomba.gameObject); _bomba = b; if (b != null) GolgeKapat(b); }
        static void GolgeKapat(Component c) { foreach (var r in c.GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }

        // ------------------------------------------------------------------ olaylar
        /// <summary>Atış: silah geri gider ve hafif savrulur. tepme: silahın itmesi × eklenti payı.</summary>
        public void Atis(float tepme) { _slide = 1f; _kick = Mathf.Min(_kick + .03f * tepme, .045f + .022f * tepme); _ky = (Random.value - .5f) * Mathf.Min(.05f, .026f * tepme); }
        /// <summary>Füze: yalnız geri itme.</summary>
        public void Itme(float k) => _kick += k;
        /// <summary>Namlu ucu (dünya) ve silahın yönü; silah çizilmiyorsa false.</summary>
        public bool Namlu(out Vector3 yer) { yer = default; if (!Kok.gameObject.activeSelf || _e == null || _e.g == null || !_e.g.gameObject.activeInHierarchy) return false; yer = _e.g.Namlu.position; return true; }
        /// <summary>Kovanın çıkacağı yer, silah görünümü uzayında.</summary>
        public Vector3 NamluGoz => _e != null && _e.g != null ? Kok.InverseTransformPoint(_e.g.Namlu.position) : new Vector3(0f, -.1f, .8f);

        // ------------------------------------------------------------------ kare
        static float Pay(float dt, float k) => 1f - Mathf.Exp(-dt * k);
        /// <summary>Kameradan sonra, karede bir kez.</summary>
        /// <remarks>Görünüm küçültülerek çizildiğinden nişangâh göze 3–5 cm yaklaşır; haritanın yakın kırpması (10 cm) onu keserdi. Silah görünürken kamera o kadar yakını da çizer, kaldırılınca eskisine döner.</remarks>
        public void Kare(in GozGirdi g, Camera kam, float dt)
        {
            _kare++; if (Kok == null) return; if (!g.gorunur || kam == null || !GozVeri.Hazir) { YakinBirak(); if (Kok.gameObject.activeSelf) { SarjorGeri(); Kok.gameObject.SetActive(false); } _kick *= Mathf.Exp(-dt * 13f); return; }
            if (Kok.parent != kam.transform) { Kok.SetParent(kam.transform, false); } if (!Kok.gameObject.activeSelf) Kok.gameObject.SetActive(true); Kok.localPosition = Vector3.zero; Kok.localRotation = Quaternion.identity; Kok.localScale = Vector3.one;
            _an += dt; _bcK += ((g.bicakta ? 1f : 0f) - _bcK) * Pay(dt, 16f); SilahSec(g); bool silah = _bcK < .85f && g.silah != null && !g.kinda; if (_e != null && _e.h.gameObject.activeSelf != silah) _e.h.gameObject.SetActive(silah);
            _cek = Mathf.Max(0f, _cek - dt / (g.hizliAl ? .15f : .34f)); _kick *= Mathf.Exp(-dt * 13f); _ky *= Mathf.Exp(-dt * 12f); float hp = _hp = 1f - g.nisan; _run += ((g.rahat ? g.kosu : 0f) - _run) * Pay(dt, 8f); _spr += ((g.rahat ? g.depar : 0f) - _spr) * Pay(dt, g.rahat ? 8f : 24f); _iy += ((g.iyilesiyor ? 1f : 0f) - _iy) * Pay(dt, 9f);
            float mv = g.hareketli ? 1f : 0f, sw = (hp * 2.2f + 1f) * mv, bx = 1f + _run * 2.5f + _spr * 5f; _ph = g.hareketli && g.adim >= 0f ? g.adim * 2f * Mathf.PI : _ph + dt * (7f + _run * 3f + _spr * 4f);
            float v = g.yerde ? g.hiz : 0f, e8 = Pay(dt, 8f); _yur += ((v > .3f ? 1f : 0f) - _yur) * e8; _kosF += ((v > 5.2f ? 1f : 0f) - _kosF) * e8; _faz += dt * (5f + v * 1.1f); _gard = Mathf.Clamp01(_gard + (g.gard > .3f ? dt / .09f : -dt / .3f));

            // silah: kendi yeri, sonra nişan hattı gözün önüne
            var b = _e != null ? SilahVeri.Bul(_e.id) : null; float vf = 50f; bool dip = false, pis = false;
            if (b != null)
            {
                pis = b.Tabanca; dip = b.dipcikVar; Vector3 G = b.fuze ? new Vector3(.07f, -.27f, .7f) : pis ? new Vector3(0f, .001f - b.kutu.max.y, .37f - b.kutu.min.z) : new Vector3(0f, -.04f - b.kutu.max.y * .92f, dip ? .1f - b.kutu.min.z : .37f - b.kabza.z); float en = g.nisan * g.nisan * (3f - 2f * g.nisan); vf = 50f + ((g.demir ? 42f : 36f) - 50f) * en;
                if (_e.g != null) { _e.g.GozAyarla(g.yanAcik); _e.g.transform.localPosition = G; _e.g.transform.localRotation = Quaternion.identity; var ters = Quaternion.Inverse(_e.g.Goz.localRotation); _e.h.localRotation = Quaternion.Slerp(Quaternion.identity, ters, en); _e.h.localPosition = (new Vector3(0f, 0f, _e.g.GozUzakligi) - ters * (G + _e.g.Goz.localPosition)) * en; }
            }
            float rl = g.dolum; _rk += ((rl >= 0f ? Mathf.Min(1f, Mathf.Sin(rl * Mathf.PI) * 1.8f) : 0f) - _rk) * Pay(dt, 14f); float kk = _kick * (.34f + .66f * hp);
            var q = GozVeri.Don(kk * 1.1f - _spr * .3f - _run * .05f + _rk * .16f, hp * .09f + _spr * .72f + _run * .08f + _ky * (.3f + .7f * hp), _spr * .3f - _rk * .38f + _ky * 1.6f * (.35f + .65f * hp));
            _yan += (Mathf.Clamp(g.yan, -1f, 1f) * mv * Mathf.Min(1f, g.hiz / 4f) - _yan) * Pay(dt, 7f); _hvy += ((g.yerde ? 0f : Mathf.Clamp(g.vy, -7f, 5f)) - _hvy) * Pay(dt, 10f); if (g.yerde && _hava > .12f) _inis = Mathf.Min(1f, _hava * 1.6f); _hava = g.yerde ? 0f : _hava + dt; _inis *= Mathf.Exp(-dt * 9f);
            q *= GozVeri.Don(_hvy * .012f * hp - _inis * .07f * hp, -_yan * .035f * hp, -_yan * .085f * hp); var p = MIL - q * MIL;
            p += GozVeri.Yer(Mathf.Sin(_ph) * .0012f * sw * bx + hp * .105f - _spr * .03f + _yan * .014f * hp, Mathf.Abs(Mathf.Cos(_ph)) * -.0014f * sw * bx - kk * .25f - hp * .005f - (_hvy * .0045f + _inis * .03f + Mathf.Abs(_yan) * .004f) * hp, _kick * (.65f + .35f * hp) - hp * .2f - _spr * .02f);
            if (dip) p += GozVeri.Yer(hp * .01f, -hp * .02f, hp * .13f);
            if (pis) { p += GozVeri.Yer(-hp * .03f, -hp * .045f, hp * .08f); _slide = g.sarjorBos && !(rl > .8f) ? 1f : _slide * Mathf.Exp(-dt * 22f); if (_e != null) for (int i = 0; i < _e.surgu.Count; i++) { var s = _e.surgu[i]; if (s != null) { var l = s.localPosition; l.z = _e.sz[i] - _slide * .036f; s.localPosition = l; } } }

            // sağ elde bıçak ya da bomba
            bool bic = g.bicakta || g.su != null, bom = g.bomba != BombaHali.Yok, ozel = bic || bom; Vector3 oy = default; Quaternion oq = Quaternion.identity; float ac = 0f; _alc += ((ozel ? 1f : 0f) - _alc) * Pay(dt, 14f); float c = _cek * _cek * (3f - 2f * _cek); p += new Vector3(-_alc * .05f, -(c * .34f + _alc * .13f + _bcK * .4f + _iy * .11f), 0f); q *= GozVeri.Don(-c * .7f - _alc * .18f - _iy * .34f, _alc * .25f, 0f);
            if (g.incele >= 0f) _inceT = g.incele; float hd = g.incele >= 0f ? Mathf.Min(DolumEgrisi.Yum(0f, .3f, _inceT), 1f - DolumEgrisi.Yum(GozVeri.InceSure - .35f, GozVeri.InceSure, _inceT)) : 0f; _ince += (hd - _ince) * Pay(dt, g.incele >= 0f ? 12f : 22f); if (_ince < .003f) _ince = 0f; else GozVeri.Incele(_inceT, _ince, MIL, ref p, ref q); bool uz = _ince > .02f; if (uz != _uzun) { _uzun = uz; if (UzunKol != null) UzunKol(uz); }
            if (_e != null) { var hR = _e.h.localRotation; _e.h.localPosition = p + q * _e.h.localPosition; _e.h.localRotation = q * hR; }
            if (bic)
            {
                string tur = string.IsNullOrEmpty(g.bicakTur) ? "komando" : g.bicakTur; BicakYukle(tur, g.bicakDesen ?? ""); GozVeri.Bicak(tur == "karambit", g.su, g.suT, _yur, _kosF, _faz, _an, out oy, out oq); Vector3 by = oy; Quaternion bq = oq; ac = GozVeri.Oyna(tur, g.su, g.suT, ref by, ref bq, out float kol);
                if (_bicak != null) { _bicak.transform.localPosition = by; _bicak.transform.localRotation = bq; if (_bk.Count > 0 && _bk[0] != null) _bk[0].localRotation = _bq[0] * Quaternion.Euler(kol, 0f, 0f); }
            }
            else if (bom)
            {
                BombaYukle(g.sis, g.bombaDesen ?? ""); float he = g.bomba == BombaHali.Tut ? .2f : g.bomba == BombaHali.Ger ? .45f : 1f; _bomU = g.bomba == BombaHali.At ? Mathf.Min(1f, Mathf.Max(_bomU, .2f) + dt * 1.15f) : Mathf.MoveTowards(_bomU, he, dt * 1.1f); GozVeri.Bomba(_bomU, out oy, out oq); if (_bomba != null) { _bomba.transform.localPosition = oy; _bomba.transform.localRotation = oq; }
            }
            if (!bom) _bomU = 0f; Ac(_bicak, bic); Ac(_bomba, bom && !g.bombaCikti);
            if (_e != null && _e.g != null && b != null) _e.g.PompaKoy(g.atisGecen); Eller(g, b, silah, bic, bom, oy, oq, ac, pis);

            // görüş açısı farkı ve küçültme; namlu duvara değecekse daha da küçülür
            float uc = _e != null && _e.g != null && silah ? Kok.InverseTransformPoint(_e.g.Namlu.position).z : .6f, r = Mathf.Tan(kam.fieldOfView * .5f * Mathf.Deg2Rad) / Mathf.Tan(vf * .5f * Mathf.Deg2Rad), on = SavasDunyasi.Isin(kam.transform.position, kam.transform.forward, .6f); float k = Mathf.Clamp((on - .015f) / Mathf.Max(.3f, uc), KEN, K); Olcek = k < Olcek ? k : Mathf.MoveTowards(Olcek, k, dt);
            Kok.localScale = new Vector3(Olcek * r, Olcek * r, Olcek);
            if (_yk != kam) { YakinBirak(); _yk = kam; _y0 = kam.nearClipPlane; } kam.nearClipPlane = Mathf.Min(_y0, Olcek * YAKIN);
        }
        /// <summary>Yakın kırpma, silahın kendi ölçüsünde (m): en yakın nişangâh gözden 12 cm önde durur.</summary>
        const float YAKIN = .09f; Camera _yk; float _y0;
        void YakinBirak() { if (_yk != null) _yk.nearClipPlane = _y0; _yk = null; }
        static void Ac(Component c, bool a) { if (c != null && c.gameObject.activeSelf != a) c.gameObject.SetActive(a); }

        void Eller(in GozGirdi g, SilahBilgi b, bool silah, bool bic, bool bom, Vector3 oy, Quaternion oq, float ac, bool pis)
        {
            if (!_kol.Hazir) { if (g.dolum < 0f) SarjorGeri(); return; }
            if (g.yumruk && !bic && !bom)
            {   // yumruk: gövdenin o anki vuruş ve gard pozu; baş kameranın yanında
                SarjorGeri(); _kol.PozAl(true, false); float v = -.42f * (1f - DolumEgrisi.Yum(0f, 1f, _gard)) + Mathf.Sin(_an * 1.6f) * .003f - Mathf.Abs(Mathf.Cos(_faz)) * (.008f * _yur + .016f * _kosF); _kol.Yerlestir(Kok.TransformPoint(GozVeri.YumrukBas + new Vector3(Mathf.Sin(_faz) * (.006f * _yur + .014f * _kosF), v, 0f)), Kok.rotation, true); return;
            }
            _kol.PozAl(false, silah && g.rahat && !g.hareketli && g.dolum < 0f && g.incele < 0f); var gg = pis ? GozVeri.Yer(_hp * .04f, -.5f, -.1f - _hp * .06f) : GozVeri.Yer(_hp * .05f - .02f, -.43f, .02f - _hp * .24f); _kol.Yerlestir(Kok.TransformPoint(gg), Kok.rotation * Quaternion.Euler(0f, .5f * Mathf.Rad2Deg, 0f), false);
            var t = b != null ? TutusVeri.Bul(_kar, b.id) : TutusVeri.Bul(_kar, "M416"); if (t == null || t.sag == null) t = TutusVeri.Bul("Erkek", b != null ? b.id : "M416"); var kok = _e != null && _e.g != null ? _e.g.transform : Kok; Vector3 w = kok.position; Quaternion wq = kok.rotation;
            if (bic || bom) { var h = bic ? TutusVeri.Bicak(_kar, string.IsNullOrEmpty(g.bicakTur) ? "komando" : g.bicakTur) ?? TutusVeri.Bicak("Erkek", string.IsNullOrEmpty(g.bicakTur) ? "komando" : g.bicakTur) : TutusVeri.Bul(_kar, "ElBombasi")?.sag; if (h != null) { var oW = Kok.TransformPoint(oy); var oR = Kok.rotation * oq; _kol.El(true, oW + oR * h.yer, oR * h.donus, h, null, 0f, false, ac); } }
            else if (b != null && t != null && t.sag != null) { bool sr = false; var ek = Vector3.zero; if (g.dolum < 0f) sr = DolumEgrisi.Surgu(b, g.atisGecen, out ek); _kol.El(true, w + wq * (t.sag.yer + ek), wq * t.sag.donus, t.sag, null, 0f, !(g.tetik && !sr)); }
            if (t == null || t.sol == null) return;
            // sol el: kundak → şarjör → kemer
            var y = t.sol.yer; var d = t.sol.donus; float a = 0f; var E = default(DolumEgrisi); bool dol = g.dolum >= 0f && t.sarjor != null && b != null; if (b != null && b.parca > 1) y.z -= SilahHareket.Pompa(g.atisGecen);
            if (dol) { E = DolumEgrisi.Al(b, g.dolum, g.fisek); a = E.a; y = Vector3.Lerp(y, t.sarjor.yer + DolumEgrisi.Cekme(b, E.d), a); d = Quaternion.Slerp(d, t.sarjor.donus, a); } Vector3 W = w + wq * y; var Q = wq * d; if (dol && E.k > 0f) W = Vector3.Lerp(W, Kok.TransformPoint(GozVeri.Yer(-.16f, -.52f, -.22f)), E.k);
            float ic = Mathf.Max(_bcK, g.kinda ? 1f : 0f); if (ic > .01f) W = Vector3.Lerp(W, Kok.TransformPoint(GozVeri.Yer(-.2f, -.62f, -.16f)), DolumEgrisi.Yum(0f, 1f, ic)); if (dol) { float kw = DolumEgrisi.Kurma(b, g.bosDolum, g.dolum, out var ky); if (kw > 0f) { W = Vector3.Lerp(W, w + wq * ky, kw); Q = Quaternion.Slerp(Q, _kol.KurmaDon(wq, pis), kw); } }
            _kol.El(false, W, Q, t.sol, t.sarjor, a, false); if (dol) SarjorYaz(E, _kol.SolEl); else SarjorGeri();
        }

        void SarjorYaz(in DolumEgrisi E, Transform el)
        {
            if (_e == null || _e.g == null || _e.g.Bilgi == null) return; var b = _e.g.Bilgi; if (b.ustenDolum || b.parca > 1) { if (E.fisek == _fisek) return; _fisek = E.fisek; if (_fisek) _e.g.SarjorCikar(el, _kar); else _e.g.SarjorTak(); return; }
            if (E.tak) { SarjorGeri(); return; } int hal = E.gor ? 1 : 2; if (!_sarjorCikti || hal != _sHal) { _sarjorCikti = true; _sHal = hal; _e.g.SarjorCikar(hal == 1 ? el : null, _kar); }
        }
        int _sHal;
        void SarjorGeri() { if (!_sarjorCikti && !_fisek) return; _sarjorCikti = _fisek = false; _sHal = 0; if (_e != null && _e.g != null) _e.g.SarjorTak(); }

        public void Temizle() { SarjorGeri(); foreach (var kv in _s) if (kv.Value.h != null) Object.Destroy(kv.Value.h.gameObject); _s.Clear(); _e = null; if (_bicak != null) Object.Destroy(_bicak.gameObject); if (_bomba != null) Object.Destroy(_bomba.gameObject); _bicak = _bomba = null; _bicakIs = _bombaIs = ""; if (Kok != null) Kok.gameObject.SetActive(false); }
        public void Kapat() { Temizle(); KolBirak(); if (Kok != null) Object.Destroy(Kok.gameObject); Kok = null; }
    }
}
