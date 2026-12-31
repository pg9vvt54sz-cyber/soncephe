using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace SonCephe.Web.Silah
{
    /// <summary>
    /// Bir silahın görünümü: model, desen, vitrin parçaları, dürbünler, namlu ucu eklentisi, şarjör. Kök silah uzayıdır: +Z namlu, +Y yukarı, kabza orijinde, metre.
    /// Ele takmak için kök, elin altına TutusVeri'deki sağ el pozunun tersiyle konur (EleTak). Update kullanmaz.
    /// </summary>
    [DisallowMultipleComponent]
    public class SilahGorunum : MonoBehaviour
    {
        /// <summary>Silahın değerleri (SilahVeri). Kur bitene kadar null.</summary>
        public SilahBilgi Bilgi { get; private set; }
        public string Desen { get; private set; } = "";
        public string DurbunId { get; private set; } = "";
        public string YanId { get; private set; } = "";
        public string NamluEki { get; private set; } = "";
        /// <summary>Namlu ucu (susturucu takılıyken onun ucu), kovan çıkışı, dipçik, nişan alan gözün hizalandığı nokta (ileri yönü nişan hattıdır).</summary>
        public Transform Namlu { get; private set; }
        public Transform Kovan { get; private set; }
        public Transform Dipcik { get; private set; }
        public Transform Goz { get; private set; }
        /// <summary>Sol elin yeri; karakter değişince SolElAyarla ile güncellenir.</summary>
        public Transform SolEl { get; private set; }
        /// <summary>Ana dürbünün ve yan nişangâhın takıldığı yer.</summary>
        public Transform DurbunYeri { get; private set; }
        public Transform YanYeri { get; private set; }
        public bool SarjorTakili { get; private set; } = true;

        GameObject _model, _kral, _ek, _namluModel; readonly GameObject[] _durbun = new GameObject[2];
        Transform _sarjor, _kralSarjor, _pompa, _fisek; GameObject _kat, _kapak, _rayTak;
        readonly List<Renderer> _govde = new List<Renderer>(); readonly List<Material[]> _asil = new List<Material[]>();
        readonly List<string> _adres = new List<string>(); int _sira; bool _bitti;

        /// <summary>Silahı kurar. Yüklenemezse null döner. desen, durbun, yan boş olabilir.</summary>
        public static async Task<SilahGorunum> Olustur(string silah, Transform ebeveyn, string desen = "", string durbun = "", string yan = "", string namluEki = "")
        {
            await SilahVeri.Yukle(); await TutusVeri.Yukle();
            if (SilahVeri.Bul(silah) == null) return null;
            var g = new GameObject(silah);
            if (ebeveyn != null) g.transform.SetParent(ebeveyn, false);
            var s = g.AddComponent<SilahGorunum>();
            if (!await s.Kur(silah)) { if (g != null) Destroy(g); return null; }
            await s.DesenKoy(desen); await s.DurbunTak(durbun, yan); await s.NamluTak(namluEki);
            return s;
        }

        async Task<bool> Kur(string silah)
        {
            var b = SilahVeri.Bul(silah);
            _model = await Koy(b.Model, transform);
            if (_model == null) return false;
            Bilgi = b;
            var t = _model.transform;
            _sarjor = WebTablo.Bul(t, "Sarjor"); _pompa = WebTablo.Bul(t, "Pompa"); _fisek = WebTablo.Bul(t, "Fisek");
            _kat = Nesne(t, "Drb_Kat"); _kapak = Nesne(t, "Drb_Kapak"); _rayTak = Nesne(t, "Drb_RayTak");
            if (_fisek != null) _fisek.gameObject.SetActive(false);   // yalnız üstten doldururken elde görünür
            foreach (var r in _model.GetComponentsInChildren<Renderer>(true)) { if (_fisek != null && r.transform.IsChildOf(_fisek)) continue; _govde.Add(r); _asil.Add(r.sharedMaterials); }
            Namlu = Yer("Namlu", b.namlu); Dipcik = Yer("Dipcik", b.dipcikVar ? b.dipcik : b.kabza); Kovan = Yer("Kovan", b.kovanVar ? b.kovan : new Vector3(0f, b.gez * .7f, 0f));
            Goz = Yer("Goz", Vector3.zero); SolEl = Yer("SolEl", b.kabza);
            var r0 = b.ray;
            DurbunYeri = Yer("Durbun", r0 != null ? new Vector3(0f, r0.y - .0003f, r0.zc) : Vector3.zero); YanYeri = Yer("Yan", DurbunYeri.localPosition);
            RayGoster(); GozAyarla(); SolElAyarla("Erkek");
            return true;
        }

        static GameObject Nesne(Transform kok, string ad) { var t = WebTablo.Bul(kok, ad); return t != null ? t.gameObject : null; }
        Transform Yer(string ad, Vector3 p) { var t = new GameObject("Nokta_" + ad).transform; t.SetParent(transform, false); t.localPosition = p; return t; }

        /// <summary>Modeli yükleyip ekler. Beklerken silah yok edildiyse null döner ve içeriği bırakır.</summary>
        async Task<GameObject> Koy(string adres, Transform ust)
        {
            var p = await Icerik.Al<GameObject>(adres);
            if (p == null) return null;
            if (_bitti || this == null || ust == null) { Icerik.Birak<GameObject>(adres); return null; }
            _adres.Add(adres);
            var g = Instantiate(p, ust, false); g.name = p.name;
            if (gameObject.layer != 0) Katman(g.transform, gameObject.layer);
            return g;
        }

        void Kaldir(ref GameObject g, string adres) { if (g != null) { Destroy(g); g = null; if (_adres.Remove(adres)) Icerik.Birak<GameObject>(adres); } }
        static void Katman(Transform t, int k) { t.gameObject.layer = k; for (int i = 0; i < t.childCount; i++) Katman(t.GetChild(i), k); }
        /// <summary>Bütün parçaların katmanını değiştirir (FPP kamerası, vitrin).</summary>
        public void KatmanKoy(int katman) => Katman(transform, katman);

        /// <summary>Deseni giydirir; "" standart görünüm. Kelebek M416 (M416.6) silahın bütün modelini, vitrin desenleri ek parçalarını getirir.</summary>
        public async Task DesenKoy(string desen)
        {
            desen = desen ?? "";
            if (Bilgi == null || desen == Desen) return;
            int sira = ++_sira; Desen = desen;
            await DesenVeri.Yukle(); if (sira != _sira || this == null) return;
            var b = DesenVeri.Bul(desen); if (b == null) Desen = desen = "";
            // önce her parça hazırlanır, sonra hepsi birden takılır: arada kesilen yükleme silahı yarım ya da gövdesiz bırakmaz
            string kralA = "Desen/Silah_M416_6", ekA = System.Array.IndexOf(Vitrin, desen) >= 0 ? "Desen/Ek_" + desen.Replace('.', '_') : null; GameObject kral = null, ek = null;
            if (desen == "M416.6") { kral = await Koy(kralA, transform); if (sira != _sira || this == null) { if (kral != null) Kaldir(ref kral, kralA); return; } if (kral != null) kral.SetActive(false); }
            Vector4 k = default; bool sinirVar = kral == null && b != null && DesenVeri.Sinir(Bilgi.id, out k); var yeni = new Material[_asil.Count][];
            for (int i = 0; i < yeni.Length; i++)
            {
                yeni[i] = (Material[])_asil[i].Clone(); if (!sinirVar) continue;
                for (int j = 0; j < yeni[i].Length; j++) { var m = await DesenUygula.Al(yeni[i][j], desen, k); if (m != null) yeni[i][j] = m; if (sira != _sira || this == null) { if (kral != null) Kaldir(ref kral, kralA); return; } }
            }
            if (ekA != null) { ek = await Koy(ekA, transform); if (sira != _sira || this == null) { if (ek != null) Kaldir(ref ek, ekA); if (kral != null) Kaldir(ref kral, kralA); return; } }
            if (_kral != null) Kaldir(ref _kral, kralA); if (_ek != null) Kaldir(ref _ek, _ekAdres); _kralSarjor = null;
            if (kral != null) { kral.SetActive(true); _kral = kral; _kralSarjor = WebTablo.Bul(kral.transform, "Sarjor"); }
            if (ek != null) { _ek = ek; _ekAdres = ekA; }
            _giyilen = yeni; for (int i = 0; i < _govde.Count; i++) if (_govde[i] != null) { _govde[i].sharedMaterials = yeni[i]; _govde[i].enabled = _kral == null; }
        }
        Material[][] _giyilen;
        static readonly List<Renderer> s_r = new List<Renderer>();
        // uçakta ya da araçta gizliyken bırakılan silah bir sonraki kullanımda görünmez kalmasın (şarjör ve dürbün dahil)
        void OnDisable() { GetComponentsInChildren(true, s_r); for (int i = 0; i < s_r.Count; i++) if (s_r[i].forceRenderingOff) s_r[i].forceRenderingOff = false; s_r.Clear(); }

        /// <summary>
        /// Silahın gövdesi çizilebilir durumda mı bakar, değilse düzeltir (lobi yarım saniyede bir çağırır). false: ağ ya da malzeme kaybolmuş, silah yeniden kurulmalı.
        /// </summary>
        public bool Onar()
        {
            if (Bilgi == null || _model == null) return Bilgi == null; if (!_model.activeSelf) _model.SetActive(true);
            for (int i = 0; i < _govde.Count; i++)
            {
                var r = _govde[i]; if (r == null) return false; bool ac = _kral == null; if (r.enabled != ac) r.enabled = ac; if (r.forceRenderingOff) r.forceRenderingOff = false; if (!ac) continue;
                if (r is MeshRenderer) { var f = r.GetComponent<MeshFilter>(); if (f == null || f.sharedMesh == null) return false; }
                var m = r.sharedMaterials; for (int j = 0; j < m.Length; j++) if (m[j] == null) { if (_giyilen == null || i >= _giyilen.Length || j >= _giyilen[i].Length || _giyilen[i][j] == null) return false; r.sharedMaterials = _giyilen[i]; break; }
            }
            return true;
        }
        string _ekAdres;
        /// <summary>Silahın üstünde gerçek 3B parçaları ve öldürme sahnesi olan desenler (desenek50.js, vitrin50.js).</summary>
        public static readonly string[] Vitrin = { "M416.1", "AKM.5", "M416.5" };

        /// <summary>Ana dürbünü ve yan nişangâhı takar; "" çıkarır. Işını olmayan silaha (Fuzeatar) takılmaz.</summary>
        public async Task DurbunTak(string ana, string yan = "")
        {
            if (Bilgi == null || Bilgi.ray == null) return;
            ana = SilahVeri.Durbun(ana) != null && ana != "yan" ? ana : ""; yan = yan == "yan" ? "yan" : "";
            if (ana == DurbunId && yan == YanId) return;
            int sira = ++_dSira;
            if (_durbun[0] != null && ana != DurbunId) Kaldir(ref _durbun[0], "Silah/Durbun_" + DurbunId);
            if (_durbun[1] != null && yan != YanId) Kaldir(ref _durbun[1], "Silah/Durbun_yan");
            DurbunId = ana; YanId = yan;
            var A = SilahVeri.Durbun(ana);
            YanYeri.localPosition = DurbunYeri.localPosition + new Vector3(0f, 0f, A != null ? A.yz : 0f);
            RayGoster(); GozAyarla();
            for (int i = 0; i < 2; i++)
            {
                string id = i == 0 ? ana : yan;
                if (id.Length == 0 || _durbun[i] != null) continue;
                string adres = "Silah/Durbun_" + id; var g = await Koy(adres, i == 0 ? DurbunYeri : YanYeri);
                if (this == null || sira != _dSira && (i == 0 ? DurbunId : YanId) != id || _durbun[i] != null) { if (g != null) Kaldir(ref g, adres); if (this == null) return; continue; }
                if (g == null) continue;
                _durbun[i] = g; Uzaklik(g);
            }
        }
        int _dSira;

        // durbun.js: 7 m'ye kadar yakın, 160 m'ye kadar uzak model
        static void Uzaklik(GameObject g)
        {
            var y = Nesne(g.transform, "Yakin"); var u = Nesne(g.transform, "Uzak");
            if (y == null || u == null) return;
            var yk = new List<Renderer>();
            foreach (var r in g.GetComponentsInChildren<Renderer>(true)) if (!r.transform.IsChildOf(u.transform)) yk.Add(r);
            var l = g.AddComponent<LODGroup>(); l.fadeMode = LODFadeMode.None;
            var uz = u.GetComponentsInChildren<Renderer>(true); l.SetLODs(new[] { new LOD(.5f, yk.ToArray()), new LOD(.01f, uz) }); l.RecalculateBounds();
            // ekran oranı = boy / (2 · uzaklık · tan(fov/2)); oyunun 60 derecelik düşey görüşüne göre
            float b = l.size, t = 2f * Mathf.Tan(30f * Mathf.Deg2Rad);
            l.SetLODs(new[] { new LOD(Mathf.Clamp(b / (7f * t), .012f, .95f), yk.ToArray()), new LOD(Mathf.Min(.011f, b / (160f * t)), uz) });
        }

        void RayGoster()
        {
            bool d = DurbunId.Length + YanId.Length > 0;
            if (_kat != null) _kat.SetActive(!d);
            if (_kapak != null) _kapak.SetActive(d);
            if (_rayTak != null) _rayTak.SetActive(d && Bilgi.ray != null && !Bilgi.ray.sabit);
        }

        /// <summary>Nişan hattını günceller. yan: yan nişangâhla nişan alınıyor.</summary>
        public void GozAyarla(bool yan = false)
        {
            if (!SilahVeri.Hat(Bilgi.id, DurbunId, yan && YanId.Length > 0, out var p, out float egim, out float yatis, out float uzak)) { p = new Vector3(0f, Bilgi.gez, 0f); egim = yatis = 0f; uzak = .2f; }
            Goz.localPosition = p; Goz.localRotation = Quaternion.Euler(-egim, 0f, yatis); GozUzakligi = uzak;
        }
        /// <summary>Nişan alırken gözün Goz noktasının ne kadar gerisinde duracağı (metre).</summary>
        public float GozUzakligi { get; private set; }

        /// <summary>
        /// Namlu ucu parçasını takar: susturucu, telafi, alev; "" çıkarır. Web'de eklentiler silahın üstünde çizilmez; parça burada namlu ucuna oturtulur ve Namlu noktası ucuna taşınır.
        /// </summary>
        public async Task NamluTak(string ek)
        {
            ek = ek ?? ""; var e = SilahVeri.Eklenti(ek);
            if (Bilgi == null || e != null && e.yuva != "namlu") return;
            if (e == null || System.Array.IndexOf(Bilgi.yuvalar, "namlu") < 0) ek = "";
            if (ek == NamluEki) return;
            if (_namluModel != null) Kaldir(ref _namluModel, "Silah/Ek_" + NamluEki);
            NamluEki = ek; Namlu.localPosition = Bilgi.namlu;
            if (ek.Length == 0) return;
            var g = await Koy(e.Model, transform);
            if (this == null || NamluEki != ek || _namluModel != null) { if (g != null) Kaldir(ref g, e.Model); return; }
            if (g == null) return;
            _namluModel = g;
            var k = Sinir(g, transform);   // parçanın arkası namlu ucuna, ekseni namlu eksenine
            g.transform.localPosition = Bilgi.namlu - new Vector3(k.center.x, k.center.y, k.min.z + .012f);
            Namlu.localPosition = Bilgi.namlu + new Vector3(0f, 0f, k.size.z - .012f);
        }

        static Bounds Sinir(GameObject g, Transform kok)
        {
            var b = new Bounds(); bool ilk = true;
            foreach (var f in g.GetComponentsInChildren<MeshFilter>(true))
            {
                if (f.sharedMesh == null) continue;
                var m = kok.worldToLocalMatrix * f.transform.localToWorldMatrix; var q = f.sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var p = m.MultiplyPoint3x4(q.center + Vector3.Scale(q.extents, new Vector3((i & 1) * 2 - 1, (i >> 1 & 1) * 2 - 1, (i >> 2 & 1) * 2 - 1)));
                    if (ilk) { b = new Bounds(p, Vector3.zero); ilk = false; } else b.Encapsulate(p);
                }
            }
            return b;
        }

        /// <summary>Silahı karakterin sağ eline takar. el: sağ el kemiği (web iskeletiyle aynı eksenler).</summary>
        public void EleTak(Transform el, string karakter)
        {
            transform.SetParent(el, false);
            var t = Bilgi != null ? TutusVeri.Bul(karakter, Bilgi.id) : null;
            if (t != null && t.sag != null) TersYerlestir(transform, t.sag);
            SolElAyarla(karakter);
        }

        /// <summary>Sol el noktasını karakterin kundak tutuşuna getirir.</summary>
        public void SolElAyarla(string karakter)
        {
            var t = TutusVeri.Bul(karakter, Bilgi.id);
            if (t == null || t.sol == null) return;
            SolEl.localPosition = t.sol.yer; SolEl.localRotation = t.sol.donus;
        }

        // elin silah uzayındaki pozu verilmişken nesnenin el uzayındaki yeri
        static void TersYerlestir(Transform n, ElTutus e) { var q = Quaternion.Inverse(e.donus); n.localRotation = q; n.localPosition = q * -e.yer; }

        /// <summary>Şarjörü sol ele verir (şarjör değiştirme); üstten dolan silahta fişek ele gelir. solEl null ise yalnız gizler.</summary>
        public void SarjorCikar(Transform solEl, string karakter)
        {
            var t = TutusVeri.Bul(karakter, Bilgi.id);
            if (Bilgi.ustenDolum || Bilgi.parca > 1)
            {
                if (_fisek == null) return;
                bool ver = solEl != null && t != null && t.sarjor != null; _fisek.gameObject.SetActive(ver);
                if (!ver) return;
                _fisek.SetParent(solEl, false); var q = Quaternion.Inverse(t.sarjor.donus); _fisek.localRotation = q; _fisek.localPosition = q * (Bilgi.kovan - t.sarjor.yer);
                return;
            }
            SarjorTakili = false;
            for (int i = 0; i < 2; i++)
            {
                var s = i == 0 ? _sarjor : _kralSarjor;
                if (s == null) continue;
                if (solEl == null || t == null || t.sarjor == null) { s.gameObject.SetActive(false); continue; }
                s.SetParent(solEl, false); TersYerlestir(s, t.sarjor); s.gameObject.SetActive(true);
            }
        }

        /// <summary>Şarjörü yuvasına takar.</summary>
        public void SarjorTak()
        {
            if (_fisek != null) { _fisek.SetParent(_model.transform, false); _fisek.localPosition = Bilgi.kovan; _fisek.localRotation = Quaternion.identity; _fisek.gameObject.SetActive(false); }
            SarjorTakili = true;
            for (int i = 0; i < 2; i++)
            {
                var s = i == 0 ? _sarjor : _kralSarjor; var ust = i == 0 ? _model : _kral;
                if (s == null || ust == null) continue;
                s.SetParent(ust.transform, false); s.localPosition = Vector3.zero; s.localRotation = Quaternion.identity; s.gameObject.SetActive(true);
            }
        }

        /// <summary>Pompalı tüfeğin kundağı; t: son atıştan bu yana geçen süre (sn). Sol el noktası da gider.</summary>
        public void PompaKoy(float t)
        {
            if (_pompa == null) return;
            float z = -SilahHareket.Pompa(t), once = _pompa.localPosition.z;
            _pompa.localPosition = new Vector3(0f, 0f, z); SolEl.localPosition += new Vector3(0f, 0f, z - once);
        }

        /// <summary>Gölge düşürmeyi açar ya da kapatır (FPP'de eldeki silah, uzaktaki oyuncu).</summary>
        public void Golge(bool ac)
        {
            foreach (var r in GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = ac ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        void OnDestroy()
        {
            _bitti = true;
            if (!SarjorTakili) { if (_sarjor != null) Destroy(_sarjor.gameObject); if (_kralSarjor != null) Destroy(_kralSarjor.gameObject); }   // elde kalan parça
            if (_fisek != null && !_fisek.IsChildOf(transform)) Destroy(_fisek.gameObject);
            foreach (var a in _adres) Icerik.Birak<GameObject>(a);
            _adres.Clear();
        }
    }
}
