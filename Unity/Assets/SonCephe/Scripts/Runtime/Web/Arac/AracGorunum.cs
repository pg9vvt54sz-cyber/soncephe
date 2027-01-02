using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Arac
{
    /// <summary>
    /// Aracın görünümü: tekerler, direksiyon, gidon, kule, palet, pervane, camlar, iç mekân, boya, enkaz. Sürüş hesabı buraya yalnız sonuç verir (Surus, Kule, Ucus …).
    /// Kök +Z ileri, tekerlerin altı y = 0. Update kullanmaz; uzaklık işi GorunumKaresi'nden gelir.
    /// </summary>
    [DisallowMultipleComponent]
    public class AracGorunum : MonoBehaviour, IGorunumKare
    {
        public AracBilgi Bilgi { get; private set; }
        public bool Iceride { get; private set; }
        public bool Enkaz { get; private set; }
        /// <summary>Silkelenen gövde: oturanlar ve parçalar buna bağlanır.</summary>
        public Transform Kasa { get; private set; }
        public Transform KuleT { get; private set; }
        /// <summary>Namlunun mili (yukarı aşağı döner) ve ucu.</summary>
        public Transform NamluMil { get; private set; }
        public Transform NamluUcu { get; private set; }
        public Transform Direksiyon { get; private set; }
        /// <summary>Çevrilen direksiyon simidi, motosikletin gidonu ve yatan gövde (binenin elleri ve turbo izi bunlara bağlanır).</summary>
        public Transform Simit => _simit; public Transform Gidon => _gidon; public Transform Yatma => _yatma; public bool Yakin => _uzak == 0; public bool Uzak => _uzak >= 2;
        /// <summary>Oturma noktaları (Kasa altında, koltuk sırasıyla).</summary>
        public Transform[] Koltuk { get; private set; } = new Transform[0];

        struct Teker { public Transform kol, don; public float r, aci; public bool on; }
        Transform _yatma, _simit, _gidon, _rotor, _kuyruk, _pervane, _kokpitHava, _model, _namlu; readonly List<Transform> _kapak = new List<Transform>(3); /* her ayrıntı düzeyinde bir kapak */ Vector3 _gidonYer, _namluYer; Quaternion _gidonDon, _direkDon;
        Teker[] _teker = new Teker[0]; Transform[] _inis = new Transform[0]; Renderer _rotorDisk, _kuyrukDisk, _perDisk;
        readonly List<GameObject> _iceride = new List<GameObject>(), _disarida = new List<GameObject>(), _yakin = new List<GameObject>(), _tekerG = new List<GameObject>();
        readonly List<Renderer> _hepsi = new List<Renderer>(), _onCam = new List<Renderer>(), _govdeCam = new List<Renderer>(); readonly List<Material[]> _asil = new List<Material[]>();
        readonly List<KeyValuePair<Renderer, bool>> _palet = new List<KeyValuePair<Renderer, bool>>(); readonly List<KeyValuePair<Transform, bool>> _tankTeker = new List<KeyValuePair<Transform, bool>>();
        readonly AracSallanma _sal = new AracSallanma(); MaterialPropertyBlock _mpb;
        float _solYol, _sagYol, _simitAci, _rotorAci, _kuyrukAci, _perAci, _inisS; int _uzak = -1; string _adres, _boya = "", _boyaAdres; bool _bitti;

        static readonly int Kayma = Shader.PropertyToID("_Kayma"), Dis = Shader.PropertyToID("_Dis"), BaseMap = Shader.PropertyToID("_BaseMap"), BaseColor = Shader.PropertyToID("_BaseColor"), Yuzey = Shader.PropertyToID("_Surface");
        static readonly Dictionary<(int, string), Material> s_Boya = new Dictionary<(int, string), Material>();
        static readonly Dictionary<(int, string), Material> s_Kul = new Dictionary<(int, string), Material>();
        static Material s_KulM;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Boya.Clear(); s_Kul.Clear(); s_KulM = null; }

        /// <summary>Aracı kurar. id: AracVeri'deki ad; boya türevleri ("TorosBuz") ana modeli kendi dokusuyla kullanır. Modeli olmayan araçta null döner.</summary>
        public static async Task<AracGorunum> Olustur(string id, Transform ebeveyn)
        {
            await AracVeri.Yukle();
            var b = AracVeri.Bul(id);
            if (b == null || !b.Modeli) return null;
            var p = await Icerik.Al<GameObject>(b.model);
            if (p == null) return null;
            if (s_KulM == null) s_KulM = await Icerik.Al<Material>("Malzeme/Arac_Kul");
            var g = new GameObject(id); if (ebeveyn != null) g.transform.SetParent(ebeveyn, false);
            var a = g.AddComponent<AracGorunum>(); a._adres = b.model; a.Kur(b, Instantiate(p, g.transform, false).transform);
            await a.BoyaKoy(b.boya);
            return a;
        }

        void Kur(AracBilgi b, Transform m)
        {
            Bilgi = b; _mpb = new MaterialPropertyBlock();
            _yatma = WebTablo.Bul(m, "Yatma"); Kasa = WebTablo.Bul(m, "Kasa");
            if (_yatma == null) _yatma = m;
            if (Kasa == null) Kasa = _yatma;
            _model = Kasa.Find("Model"); _kokpitHava = Kasa.Find("Kokpit_Hava");
            foreach (var r in m.GetComponentsInChildren<Renderer>(true)) { _hepsi.Add(r); _asil.Add(r.sharedMaterials); }
            // tekerler (motosiklette ön teker gidona bağlıdır)
            var T = new List<Teker>();
            for (int i = 0; i < 8; i++)
            {
                var k = WebTablo.Bul(m, "Teker_" + i); if (k == null) break;
                var o = i < b.teker.Length ? b.teker[i] : new AracTeker { r = .35f };
                T.Add(new Teker { kol = k, don = k.Find("Tekerlek"), r = o.r, on = o.on }); _tekerG.Add(k.gameObject);
            }
            _teker = T.ToArray();
            KapiKur();
            Direksiyon = Kasa.Find("Direksiyon"); _simit = Direksiyon != null ? Direksiyon.Find("Simit") : null;
            _gidon = Kasa.Find("Gidon"); if (_gidon != null) { _gidonYer = _gidon.localPosition; _gidonDon = _gidon.localRotation; }
            KuleT = WebTablo.Bul(m, "Kule"); NamluMil = WebTablo.Bul(m, "Namlu_Mil"); _namlu = NamluMil != null ? NamluMil.Find("Namlu") : null; foreach (var t in m.GetComponentsInChildren<Transform>(true)) if (t.name == "Kapak") _kapak.Add(t);
            if (_namlu != null) _namluYer = _namlu.localPosition;
            var uc = b.kuleNamluUcu.Length > 0 ? b.kuleNamluUcu[0] : b.namluUclari.Length > 0 ? b.namluUclari[0] : Vector3.zero;
            NamluUcu = new GameObject("Nokta_Namlu").transform; NamluUcu.SetParent(_namlu != null ? _namlu : NamluMil != null ? NamluMil : Kasa, false); NamluUcu.localPosition = uc;
            _rotor = Kasa.Find("Rotor"); _kuyruk = Kasa.Find("Kuyruk_Rotor"); _pervane = WebTablo.Bul(m, "Pervane");
            _rotorDisk = Cizici(m, "Rotor_Disk"); _kuyrukDisk = Cizici(m, "Kuyruk_Disk"); _perDisk = Cizici(m, "Pervane_Disk");
            var n = new List<Transform>(); foreach (string s in new[] { "Inis_Sol", "Inis_Sag", "Inis_Kuyruk" }) { var t = WebTablo.Bul(m, s); if (t != null) n.Add(t); } _inis = n.ToArray();
            foreach (var r in _hepsi)
            {
                string ad = r.name, ml = r.sharedMaterial != null ? r.sharedMaterial.name : "", sh = r.sharedMaterial != null && r.sharedMaterial.shader != null ? r.sharedMaterial.shader.name : "";
                if (ml.StartsWith("OnArkaCam", StringComparison.Ordinal)) _onCam.Add(r);
                else if (ad == "Cam" || sh == "SonCephe/AracCam") _govdeCam.Add(r);
                else if (sh == "SonCephe/Palet") _palet.Add(new KeyValuePair<Renderer, bool>(r, ad.Contains("_sag")));
                else if (ad.StartsWith("teker_on", StringComparison.Ordinal) || ad.StartsWith("teker_arka", StringComparison.Ordinal)) _tankTeker.Add(new KeyValuePair<Transform, bool>(r.transform, ad.Contains("_sag")));
            }
            // iç görünüş parçaları (arac.js iceri): içerideyken görünenler ve gizlenenler
            IcGovde();
            Bol(Kasa.Find("Kabin"), _iceride); Bol(Kasa.Find("Gosterge"), _iceride); Bol(WebTablo.Bul(m, "Kokpit_Yakin"), _iceride); Bol(WebTablo.Bul(m, "Kokpit_Uzak"), _disarida); Bol(WebTablo.Bul(m, "Kule_Taban"), _disarida);
            if (b.kapali) { if (KuleT != null) Bol(KuleT, _disarida); if (Direksiyon != null) Bol(Direksiyon, _iceride); }
            if (!b.kapali && Direksiyon != null) _yakin.Add(Direksiyon.gameObject);
            Koltuk = new Transform[b.koltuk.Length];
            for (int i = 0; i < Koltuk.Length; i++) { var t = new GameObject("Koltuk_" + i).transform; t.SetParent(Kasa, false); t.localPosition = b.koltuk[i].yer; Koltuk[i] = t; }
            _camli = CamVar(); _direkDon = _simit != null ? _simit.localRotation : Quaternion.identity;
            Lod(m, b); Icine(false, true); if (_kokpitHava != null) _kokpitHava.gameObject.SetActive(false);
            if (b.hava > 0) Ucus(0f, 0f, 0f, 0f, 0f);
            GorunumKaresi.Ekle(this);
        }
        bool _camli;

        // Tools/Aktarim/arac_ic_kesim.py: ön ve arka cam arası (tavan, direkler, gövdeye boyalı camlar) kesilmiş gövde. İçeriden bakarken asıl gövde yalnız gölge düşürür.
        readonly List<KeyValuePair<Renderer, ShadowCastingMode>> _kesilen = new List<KeyValuePair<Renderer, ShadowCastingMode>>();
        void IcGovde()
        {
            var ic = Kasa.Find("Govde_Ic"); if (ic == null) return;
            _iceride.Add(ic.gameObject);
            foreach (Transform c in Kasa)
            {
                if (c == ic || Array.IndexOf(s_IcDisi, c.name) >= 0) continue;
                foreach (var r in c.GetComponentsInChildren<Renderer>(true))
                    if (r.sharedMaterial != null && !r.sharedMaterial.name.StartsWith("boya", StringComparison.Ordinal) && !_govdeCam.Contains(r) && !_onCam.Contains(r)) _kesilen.Add(new KeyValuePair<Renderer, ShadowCastingMode>(r, r.shadowCastingMode));
            }
        }
        static readonly string[] s_IcDisi = { "Onarkacam", "Kokpit", "Direksiyon", "Kabin", "Gosterge", "Kule", "Kule_Taban", "Oturak", "Nokta_Namlu" };

        static void Bol(Transform t, List<GameObject> l) { if (t != null) l.Add(t.gameObject); }
        static Renderer Cizici(Transform m, string ad) { var t = WebTablo.Bul(m, ad); return t != null ? t.GetComponentInChildren<Renderer>(true) : null; }
        bool CamVar() { foreach (var r in _hepsi) if (r.name == "Cam") return true; return false; }

        // tank52.js 27/118 m (taramalı 27/90), arac56.js jet 75/230 m
        static void Lod(Transform m, AracBilgi b)
        {
            var L = new List<Renderer>[3]; bool var = false;
            for (int i = 0; i < 3; i++) L[i] = new List<Renderer>();
            foreach (var r in m.GetComponentsInChildren<Renderer>(true))
            {
                string ad = null; for (var t = r.transform; t != null && t != m; t = t.parent) if (t.name.Contains("_LOD")) { ad = t.name; break; }
                if (ad == null) continue;
                int d = ad[ad.IndexOf("_LOD", StringComparison.Ordinal) + 4] - '0'; if (d < 0 || d > 2) continue;
                L[d].Add(r); var = true;
            }
            if (!var || L[0].Count == 0 || L[1].Count == 0) return; // tek düzeyli araç (helikopter, zırhlı, nakliye uçağı yalnız _LOD1 taşır) her uzaklıkta aynı ağla çizilir
            // yakın düzeyi olmayan parça yakında da, uzak düzeyi olmayan parça (namlu, palet) uzakta da eldeki düzeyiyle kalır
            foreach (var r in L[1])
            {
                string k = DuzeyAdi(r.transform, m); if (!L[0].Exists(q => DuzeyAdi(q.transform, m) == k)) L[0].Add(r); if (!L[2].Exists(q => DuzeyAdi(q.transform, m) == k)) L[2].Add(r);
            }
            float u0 = b.jet ? 75f : 30f, u1 = b.jet ? 230f : b.makineli ? 90f : 126f, t2 = 2f * Mathf.Tan(30f * Mathf.Deg2Rad);
            var g = m.gameObject.AddComponent<LODGroup>(); g.fadeMode = LODFadeMode.None;
            g.SetLODs(new[] { new LOD(.5f, L[0].ToArray()), new LOD(.2f, L[1].ToArray()), new LOD(.004f, L[2].ToArray()) }); g.RecalculateBounds();
            float s = g.size; g.SetLODs(new[] { new LOD(Mathf.Min(.95f, s / (u0 * t2)), L[0].ToArray()), new LOD(Mathf.Min(.9f, s / (u1 * t2)), L[1].ToArray()), new LOD(.002f, L[2].ToArray()) });
        }

        // parçanın düzeysiz adı: "namlu_LOD1" → "namlu"
        static string DuzeyAdi(Transform t, Transform kok) { for (; t != null && t != kok; t = t.parent) { int i = t.name.IndexOf("_LOD", StringComparison.Ordinal); if (i >= 0) return t.name.Substring(0, i); } return ""; }

        // ---- kapılar (Tools/Aktarim/is_arac_kapi.mjs): dururken hepsi tek ağdır (Kapilar), biri açılınca ayrı ayrı çizilir. Kapi_0 ön sol, 1 ön sağ, 2 arka sol, 3 arka sağ
        /// <summary>Kapının ölçüsü (Kasa içinde): menteşe, arka kenar, eşik ve üst kenar.</summary>
        public struct KapiBoy { public float mx, mz, za, ya, ust; }
        Transform _kapilar; readonly Transform[] _kapi = new Transform[4], _bosluk = new Transform[4]; readonly KapiBoy[] _kapiBoy = new KapiBoy[4]; bool _kapiAcik; public int KapiSayi { get; private set; }
        public KapiBoy KapiOlcu(int i) => _kapiBoy[i];
        void KapiKur()
        {
            var k = _kapilar = Kasa.Find("Kapilar"); if (k == null) return;
            for (int i = 0; i < 4; i++)
            {
                var t = Kasa.Find("Kapi_" + i); if (t == null) break; var p = t.localPosition; var o = new KapiBoy { mx = Mathf.Abs(p.x), mz = p.z, za = 1e3f, ya = 1e3f, ust = -1e3f };
                foreach (var f in t.GetComponentsInChildren<MeshFilter>(true)) { if (f.sharedMesh == null || Icinde(f.transform, "_Bosluk", t)) continue; var b = f.sharedMesh.bounds; o.za = Mathf.Min(o.za, p.z + b.min.z); o.ya = Mathf.Min(o.ya, b.min.y); o.ust = Mathf.Max(o.ust, b.max.y); }
                foreach (Transform c in t) if (c.name.Contains("_Bosluk")) { _bosluk[i] = c; break; } if (_bosluk[i] != null) { _bosluk[i].SetParent(Kasa, true); _bosluk[i].gameObject.SetActive(false); } // kasadaki boşluğun kenarı kapıyla dönmez
                _kapi[i] = t; _kapiBoy[i] = o; t.gameObject.SetActive(false); KapiSayi = i + 1;
            }
        }
        static bool Icinde(Transform t, string ad, Transform ust) { for (; t != null && t != ust; t = t.parent) if (t.name.Contains(ad)) return true; return false; }
        /// <summary>Kapıların açısı (radyan).</summary>
        public void KapiKoy(float[] a)
        {
            if (KapiSayi == 0) return; bool ac = false; if (!Enkaz) for (int i = 0; i < KapiSayi; i++) ac |= a[i] > .004f; if (!ac && !_kapiAcik) return; if (ac != _kapiAcik) { _kapiAcik = ac; _kapilar.gameObject.SetActive(!ac); for (int i = 0; i < KapiSayi; i++) _kapi[i].gameObject.SetActive(ac); }
            for (int i = 0; i < KapiSayi; i++) { bool b = ac && a[i] > .004f; if (_bosluk[i] != null && _bosluk[i].gameObject.activeSelf != b) _bosluk[i].gameObject.SetActive(b); _kapi[i].localRotation = Quaternion.Euler(0f, (i & 1) == 0 ? a[i] * Mathf.Rad2Deg : -a[i] * Mathf.Rad2Deg, 0f); }
        }

        // ---- boya ve enkaz
        /// <summary>Boya dokusunu değiştirir ("" özgün). Aynı boya bütün araçlarda tek malzemedir.</summary>
        public async Task BoyaKoy(string adres)
        {
            adres = adres ?? ""; if (adres == _boya || Bilgi == null) return;
            _boya = adres; Texture2D d = null;
            if (adres.Length > 0) { d = await Icerik.Al<Texture2D>(adres); if (d == null) return; if (_bitti || this == null || _boya != adres) { Icerik.Birak<Texture2D>(adres); return; } }
            if (_boyaAdres != null) Icerik.Birak<Texture2D>(_boyaAdres);
            _boyaAdres = d != null ? adres : null;
            if (!Enkaz) Giydir(d);
        }

        void Giydir(Texture2D d)
        {
            for (int i = 0; i < _hepsi.Count; i++)
            {
                if (_hepsi[i] == null) continue;
                var m = _asil[i];
                if (d != null)
                {
                    m = (Material[])m.Clone();
                    for (int j = 0; j < m.Length; j++)
                    {
                        if (m[j] == null || !m[j].name.StartsWith("govde", StringComparison.Ordinal) && !m[j].name.StartsWith("NakliyeUcagi_M", StringComparison.Ordinal) || m[j].name.StartsWith("govde_fitil", StringComparison.Ordinal) || m[j].name.StartsWith("govde_kamo", StringComparison.Ordinal)) continue;
                        var k = (m[j].GetInstanceID(), _boya);
                        if (!s_Boya.TryGetValue(k, out var y) || y == null) { y = new Material(m[j]) { name = m[j].name + "+" + d.name }; s_Boya[k] = y; }
                        y.SetTexture(BaseMap, d); if (y.name.StartsWith("govde_parlak", StringComparison.Ordinal) && y.HasProperty(BaseColor)) y.SetColor(BaseColor, Color.white);   // düz boyalı gövdede rengi desen dokusu verir
                        m[j] = y;
                    }
                }
                _hepsi[i].sharedMaterials = m;
            }
        }

        /// <summary>Patlayan araç: opak yüzeyler kül rengi olur (arac.js kul; tankta doku kararır), camlar ve dönen diskler gizlenir, kule düşer.</summary>
        public void EnkazYap()
        {
            if (Enkaz) return;
            Icine(false, true); Enkaz = true;
            bool karart = Bilgi.siper || Bilgi.hava > 0; float k = Bilgi.makineli ? .14f : Bilgi.siper ? .22f : .13f;
            for (int i = 0; i < _hepsi.Count; i++)
            {
                var r = _hepsi[i]; if (r == null) continue;
                var m = (Material[])_asil[i].Clone(); bool saydam = true;
                for (int j = 0; j < m.Length; j++)
                {
                    if (m[j] == null || m[j].HasProperty(Yuzey) && m[j].GetFloat(Yuzey) > .5f || m[j].shader.name == "SonCephe/AracCam") continue;
                    saydam = false; m[j] = Kul(m[j], karart ? k : 0f);
                }
                if (saydam) r.enabled = false; else r.sharedMaterials = m;
            }
            if (_rotorDisk != null) _rotorDisk.enabled = false; if (_kuyrukDisk != null) _kuyrukDisk.enabled = false; if (_perDisk != null) _perDisk.enabled = false;
            if (_rotor != null) _rotor.localRotation = WebDon(.10f, .6f, .07f);
            if (KuleT != null && Bilgi.siper) { KuleT.localRotation = WebDon(Bilgi.makineli ? 0f : .07f, 0f, Bilgi.makineli ? .07f : .11f); if (NamluMil != null) NamluMil.localRotation = WebDon(Bilgi.makineli ? .2f : .16f, 0f, 0f); }
        }

        // karart 0: dokusuz tek kül malzemesi (arac.js kul 0x595b5d, pürüz .98, metal .04); değilse kendi dokusu kararır
        static Material Kul(Material a, float karart)
        {
            if (karart <= 0f) return s_KulM != null ? s_KulM : a;
            var k = (a.GetInstanceID(), "karart");
            if (s_Kul.TryGetValue(k, out var m) && m != null) return m;
            m = new Material(a) { name = a.name + "+enkaz" };
            var c = a.HasProperty(BaseColor) ? a.GetColor(BaseColor) : Color.white; m.SetColor(BaseColor, (c.linear * karart).gamma);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0f);
            s_Kul[k] = m; return m;
        }

        /// <summary>Enkazı eski görünümüne döndürür (araç yeniden kullanılırken).</summary>
        public void Onar()
        {
            if (!Enkaz) return;
            Enkaz = false; foreach (var r in _hepsi) if (r != null) r.enabled = true;
            Giydir(_boyaAdres != null ? Icerik.Hazir<Texture2D>(_boyaAdres) : null);
            if (KuleT != null) KuleT.localRotation = Quaternion.identity; if (NamluMil != null) NamluMil.localRotation = Quaternion.identity;
            Icine(false, true); if (Bilgi.hava > 0) Ucus(0f, 0f, 0f, 0f, 0f);
        }

        // ---- iç görünüş
        /// <summary>Birinci şahıs iç görünüşünü açar ya da kapatır (arac.js iceri, hava51.js).</summary>
        public void Icine(bool ic, bool zorla = false)
        {
            if (Enkaz || !zorla && ic == Iceride) return;
            Iceride = ic;
            foreach (var g in _iceride) g.SetActive(ic);
            foreach (var g in _disarida) g.SetActive(!ic && !(g.name == "Kokpit_Uzak" && Bilgi.kapali));
            bool rp = Bilgi.icYariEn <= 0f || Bilgi.rp > 0;   // gerçek iç mekânı olan araçta tekerler gizlenmez
            foreach (var g in _tekerG) g.SetActive(!ic || rp || Bilgi.Motosiklet);
            foreach (var r in _onCam)
            {
                r.gameObject.SetActive(ic || !Bilgi.kapali && !_camli);
                r.GetPropertyBlock(_mpb); _mpb.SetFloat(Dis, ic ? 0f : 1f); r.SetPropertyBlock(_mpb); _mpb.Clear();
            }
            foreach (var k in _kesilen) if (k.Key != null) k.Key.shadowCastingMode = ic ? ShadowCastingMode.ShadowsOnly : k.Value;
            // içeriden bakarken gövdenin kendi (gökyüzünü yansıtan, renkli) camı çizilmez; ön ve arkada yalnız saydam cam kalır (arac.js iceri)
            bool onVar = _onCam.Count > 0 && Bilgi.rp <= 0;
            foreach (var r in _govdeCam)
            {
                if (r == null) continue; r.forceRenderingOff = ic && onVar;
                if (ic) { _mpb.SetFloat(Dis, 0f); r.SetPropertyBlock(_mpb); _mpb.Clear(); } else r.SetPropertyBlock(null);
            }
            if (_kokpitHava != null) { _kokpitHava.gameObject.SetActive(ic); if (_model != null) _model.gameObject.SetActive(!ic); }
            _uzak = -1;
        }

        /// <summary>Hava aracı kokpitini bakan koltuğun önüne koyar (hava51.js).</summary>
        public void KokpitYeri(int koltuk)
        {
            if (_kokpitHava == null || koltuk >= Bilgi.koltuk.Length) return;
            var k = Bilgi.koltuk[koltuk].yer;
            _kokpitHava.localPosition = Bilgi.hava == 1 ? (koltuk == 1 ? new Vector3(0f, 2.22f, 5.2f) : new Vector3(0f, 2.62f, 3.5f)) : new Vector3(0f, k.y + .82f, k.z + .10f);
        }

        // ---- sürüş sonucu
        /// <summary>
        /// Kara aracının karesi. hiz m/sn (ileri +), yawHizi rad/sn (web yönü: + sola), ivme m/sn², aci tekerin kırılması (rad, + sağa), simit −1..1, zemin eğimi (web x, z radyan).
        /// </summary>
        public void Surus(float dt, float hiz, float yawHizi, float ivme, float aci, float simit, float zeminX, float zeminZ, bool motor, bool dolu)
        {
            if (Enkaz || Bilgi == null) return;
            dt = Mathf.Min(dt, .05f); string tip = Bilgi.tip; bool sp = Bilgi.siper;
            _sal.Adim(tip, sp, dt, hiz, yawHizi, ivme);
            if (tip == "motor")
            {
                _yatma.localRotation = WebDon(zeminX + _sal.x, 0f, dolu ? _sal.z : .16f);
                if (_gidon != null)
                {
                    // gidon kendi mili çevresinde döner (web: −aci · 0,8)
                    var q = Quaternion.AngleAxis(aci * .8f * Mathf.Rad2Deg, Bilgi.gidonEksen); _gidon.localRotation = q * _gidonDon; _gidon.localPosition = _gidonYer;
                }
            }
            else
            {
                _yatma.localRotation = WebDon(zeminX, 0f, zeminZ);
                _sal.Kasa(tip, sp, Time.time, hiz, yawHizi, motor, out float ax, out float az, out float y);
                if (Kasa != _yatma) { Kasa.localRotation = WebDon(ax, 0f, az); Kasa.localPosition = new Vector3(0f, y, 0f); }
            }
            for (int i = 0; i < _teker.Length; i++)
            {
                ref var t = ref _teker[i]; t.aci = (t.aci + hiz / t.r * dt) % (Mathf.PI * 2f);
                if (_uzak == 2) continue;
                if (t.don != null) t.don.localRotation = Quaternion.Euler(t.aci * Mathf.Rad2Deg, 0f, 0f);
                if (t.on) t.kol.localRotation = Quaternion.Euler(0f, aci * Mathf.Rad2Deg, 0f);
            }
            if (_simit != null) { _simitAci += (simit * 1.9f - _simitAci) * Mathf.Min(1f, dt * 10f); if (_uzak <= 0) _simit.localRotation = _direkDon * Quaternion.Euler(0f, 0f, -_simitAci * Mathf.Rad2Deg); }
            if (sp || _palet.Count > 0) { AracSallanma.PaletHizi(hiz, yawHizi, sp ? 1.02f : 1.15f, out float a, out float b); if (Mathf.Abs(a) + Mathf.Abs(b) > .01f) { _solYol += a * dt; _sagYol += b * dt; PaletKoy(); } }
        }

        /// <summary>
        /// Sürüş çekirdeğinin hesapladığı pozu yazar (Surus kolu; Surus/Ucus/Kule yerine tek çağrı): gövde yatması, kasa yaylanması, asılı tekerler, patlak lastik, gidon, direksiyon, palet, kule ve hava aracı.
        /// </summary>
        public void Poz(SonCephe.Web.Surus.AracDurum v, float dt)
        {
            if (Enkaz || Bilgi == null || _uzak == 3) return;
            if (Bilgi.hava > 0) { Ucus(dt, (float)v.rot, (float)v.tkS, (float)v.pi, (float)v.ro, (float)v.yzS); return; }
            _yatma.localRotation = WebDon((float)v.yatRx, 0f, (float)v.yatRz);
            if (Kasa != _yatma) { Kasa.localRotation = WebDon((float)v.kasaRx, 0f, (float)v.kasaRz); Kasa.localPosition = new Vector3(0f, (float)v.kasaY, 0f); }
            if (_gidon != null) { _gidon.localRotation = Quaternion.AngleAxis((float)-v.gidonAci * Mathf.Rad2Deg, Bilgi.gidonEksen) * _gidonDon; _gidon.localPosition = _gidonYer; }
            if (_uzak < 2)
            {
                if (_tekerYer == null || _tekerYer.Length != _teker.Length) { _tekerYer = new Vector3[_teker.Length]; for (int i = 0; i < _teker.Length; i++) _tekerYer[i] = _teker[i].kol.localPosition; }
                float olcek = Bilgi.olcek > 0f ? Bilgi.olcek : 1f;
                for (int i = 0; i < _teker.Length && i < v.tekDon.Length; i++)
                {
                    ref var t = ref _teker[i]; bool patlak = (v.las >> i & 1) != 0; // patlak lastik ezilir ve %24 alçalır (arac.js lasGor)
                    t.kol.localPosition = _tekerYer[i] + new Vector3(0f, (float)v.tekSus[i] - (patlak ? t.r / olcek * .24f : 0f), 0f); var b = new Vector3(1f, patlak ? .74f : 1f, 1f); if (t.kol.localScale != b) t.kol.localScale = b;
                    if (t.don != null) t.don.localRotation = Quaternion.Euler((float)(v.tekDon[i] % (Math.PI * 2)) * Mathf.Rad2Deg, 0f, 0f); if (t.on) t.kol.localRotation = Quaternion.Euler(0f, (float)v.aci * Mathf.Rad2Deg, 0f);
                }
            }
            if (_simit != null && _uzak <= 0) _simit.localRotation = _direkDon * Quaternion.Euler(0f, 0f, -(float)v.simit * Mathf.Rad2Deg);
            if (Bilgi.siper && (_solYol != (float)v.palet[0] || _sagYol != (float)v.palet[1])) { _solYol = (float)v.palet[0]; _sagYol = (float)v.palet[1]; if (_uzak < 2) PaletKoy(); }
            else if (!Bilgi.siper && _palet.Count > 0)
            {   // paletli kara aracı (TankCol): sürüş çekirdeği palet yolu tutmaz, gövdenin hızından bulunur
                float h = (float)(v.vx * Math.Sin(v.yaw) + v.vz * Math.Cos(v.yaw)); AracSallanma.PaletHizi(h, (float)v.yawV, 1.15f, out float a, out float b); if (Mathf.Abs(a) + Mathf.Abs(b) > .01f) { _solYol += a * dt; _sagYol += b * dt; if (_uzak < 2) PaletKoy(); }
            }
            if (KuleT != null)
            {   // geri tepme: namlu hızla geri gider, yavaş döner (top51.js 0,42 m · tarama83.js 0,035 m)
                float g = (float)v.geri, a = Bilgi.makineli ? .7f : .72f; g = g > a ? (1f - g) / (1f - a) : g / a; Kule((float)v.ky, (float)(v.kp - v.olcu.kuleDin), g * (Bilgi.makineli ? .035f : .42f));
            }
        }
        Vector3[] _tekerYer;

        const float ADIM = 10.88f / 64f;   // tank52.js: bir baklanın boyu
        void PaletKoy()
        {
            for (int i = 0; i < _palet.Count; i++)
            {
                float s = _palet[i].Value ? _sagYol : _solYol, k = s / ADIM; _mpb.SetVector(Kayma, new Vector4(k - Mathf.Floor(k), Mathf.Repeat(k * .5f, 1f), s % 1000f, 0f)); _palet[i].Key.SetPropertyBlock(_mpb);
            }
            _mpb.Clear();
            for (int i = 0; i < _tankTeker.Count; i++) { var t = _tankTeker[i].Key; float s = _tankTeker[i].Value ? _sagYol : _solYol, r = t.name.StartsWith("teker_on", StringComparison.Ordinal) ? .49f : .38f; t.localRotation = Quaternion.Euler(s / r % (Mathf.PI * 2f) * Mathf.Rad2Deg, 0f, 0f); }
        }

        /// <summary>Kule: yon ve yukselis web radyanı (gövdeye göre; + sola, + yukarı). geri: namlunun geri tepmesi (metre).</summary>
        public void Kule(float yon, float yukselis, float geri = 0f)
        {
            if (Enkaz || KuleT == null) return;
            KuleT.localRotation = WebDon(0f, yon, 0f);
            if (NamluMil != null) NamluMil.localRotation = WebDon(-yukselis, 0f, 0f);
            if (_namlu != null) _namlu.localPosition = _namluYer - new Vector3(0f, 0f, geri);
        }

        /// <summary>Taramalı tankın kapağı: 0 kapalı, 1 açık (tarama83.js).</summary>
        public void KapakKoy(float a) { var q = WebDon(-3.02f * a * a * (3f - 2f * a), 0f, 0f); foreach (var t in _kapak) t.localRotation = q; }

        /// <summary>Hava aracının karesi: guc 0..1 pervane hızı, inis 0..1 takımın kapanması, burun (+ yukarı) ve yatış web radyanı. havada: 0 yerde, 1 uçuşta (jet yerdeyken tekerleri çevresinde yatar).</summary>
        public void Ucus(float dt, float guc, float inis, float burun, float yatis, float havada = 1f)
        {
            if (Enkaz || Bilgi == null) return;
            _yatma.localRotation = Quaternion.AngleAxis(-burun * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-yatis * Mathf.Rad2Deg, Vector3.forward);
            var am = new Vector3(0f, Bilgi.jet ? Bilgi.agirlikY * havada : Bilgi.agirlikY, 0f); _yatma.localPosition = am - _yatma.localRotation * am;   // ağırlık merkezi çevresinde döner
            float D = Mathf.Rad2Deg, r = guc;
            if (_rotor != null)
            {
                _rotorAci = (_rotorAci + r * r * 30f * dt) % (Mathf.PI * 2f); _kuyrukAci = (_kuyrukAci + r * r * 46f * dt) % (Mathf.PI * 2f);
                _rotor.localRotation = WebDon((1f - r) * .012f, _rotorAci, 0f);
                if (_kuyruk != null && _kuyruk.childCount > 0) _kuyruk.GetChild(0).localRotation = WebDon(0f, _kuyrukAci, 0f);
                Saydam(_rotorDisk, Mathf.Max(0f, r - .4f) * .20f); Saydam(_kuyrukDisk, Mathf.Max(0f, r - .4f) * .30f);
            }
            if (_pervane != null) { _perAci = (_perAci + r * 34f * dt) % (Mathf.PI * 2f); _pervane.localRotation = Quaternion.Euler(0f, 0f, -_perAci * D); Saydam(_perDisk, Mathf.Max(0f, r - .25f) * .34f); }
            if (_inis.Length > 0)
            {
                _inisS = Mathf.MoveTowards(_inisS, inis, dt * .9f);
                for (int i = 0; i < _inis.Length; i++)
                {
                    bool kuyruk = _inis[i].name == "Inis_Kuyruk"; bool gor = _inisS < (kuyruk ? .8f : .97f);
                    if (_inis[i].gameObject.activeSelf != gor) _inis[i].gameObject.SetActive(gor);
                    if (!kuyruk) _inis[i].localRotation = WebDon(0f, 0f, (_inis[i].name == "Inis_Sag" ? -1f : 1f) * _inisS * 1.72f);
                }
            }
        }

        void Saydam(Renderer r, float a)
        {
            if (r == null) return;
            bool g = a > .002f; if (r.enabled != g) r.enabled = g;
            if (!g) return;
            var c = r.sharedMaterial.GetColor(BaseColor); c.a = a; _mpb.SetColor(BaseColor, c); r.SetPropertyBlock(_mpb); _mpb.Clear();
        }

        // three.js XYZ sırası, x işareti çevrilmiş
        static Quaternion WebDon(float x, float y, float z) => WebKoordinat.Donus(Quaternion.AngleAxis(x * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(y * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(z * Mathf.Rad2Deg, Vector3.forward));

        /// <summary>Lobide, profil garajında ve önizlemede: araç maç kamerasının uzaklığına bakmadan tam ayrıntıyla çizilir (o sahneler dünyada yüzlerce metre ötede durur).</summary>
        public void Vitrin()
        {
            _vitrin = true; _uzak = -1; foreach (var g in GetComponentsInChildren<LODGroup>(true)) g.ForceLOD(0);
        }
        bool _vitrin;

        // ---- uzaklık: 70 m'den sonra direksiyon, 260 m'den sonra tekerler, 500 m'den sonra aracın tamamı çizilmez
        int _say;
        bool IGorunumKare.Kare(float dt, Vector3 kamera)
        {
            if (_bitti) return false;
            if (++_say % 12 != 0 && _uzak >= 0) return true;
            float m = (kamera - transform.position).sqrMagnitude; float p = _uzak < 0 ? 1f : 1.06f;   // sınırda gidip gelmesin
            int u = m < 70f * 70f * (_uzak == 0 ? p : 1f) ? 0 : m < 260f * 260f * (_uzak == 1 ? p : 1f) ? 1 : m < 500f * 500f * (_uzak == 2 ? p : 1f) ? 2 : 3;
            if (Bilgi.hava > 0 && u == 3) u = 2;   // hava araçları uzaktan da görünür
            if (_vitrin) u = 0;
            if (u == _uzak) return true;
            _uzak = u;
            if (_yatma.gameObject.activeSelf != u < 3) _yatma.gameObject.SetActive(u < 3);
            foreach (var g in _yakin) g.SetActive(u == 0);
            if (!Iceride) foreach (var g in _tekerG) g.SetActive(u < 2);
            return true;
        }

        void OnDestroy()
        {
            _bitti = true;
            if (_adres != null) { Icerik.Birak<GameObject>(_adres); _adres = null; }
            if (_boyaAdres != null) { Icerik.Birak<Texture2D>(_boyaAdres); _boyaAdres = null; }
        }
    }
}
