using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace SonCephe.Web.Silah
{
    /// <summary>
    /// Ölen oyuncunun ganimet sandığı: desene göre özel gövde, hareketi ve amblemiyle (kutu50.js); desensiz oyuncuda tunç heykel. Boşalınca iner, amblemi söner, hareketi durur.
    /// </summary>
    [DisallowMultipleComponent]
    public class KutuGorunum : MonoBehaviour, IGorunumKare
    {
        /// <summary>Bu uzaklıktan sonra (metre) sandık oynatılmaz; duruşu kalır.</summary>
        const float OYNAT = 70f;
        /// <summary>Lobide ve önizlemede: kameranın uzaklığına bakmadan oynar.</summary>
        public bool Vitrin;
        public string Id { get; private set; } = "";
        public bool Bos { get; private set; }
        KutuBilgi _b; Transform _g, _kapak, _ek, _amblem; Vector3 _mil; float _t; string _adres; bool _kral, _bitti, _heykel; const string HEYKEL = "Esya/Heykel";

        /// <summary>id: DesenVeri.Sandik ya da silahın deseni; sandığı olmayan ya da boş id'de heykel kurulur.</summary>
        public static async Task<KutuGorunum> Olustur(string id, Transform ebeveyn)
        {
            await KutuVeri.Yukle(); await DesenVeri.Yukle();
            var g = new GameObject("Sandik"); if (ebeveyn != null) g.transform.SetParent(ebeveyn, false);
            var k = g.AddComponent<KutuGorunum>();
            if (await k.Kur(id)) return k;
            if (g != null) Destroy(g);
            return null;
        }

        async Task<bool> Kur(string id)
        {
            var b = KutuVeri.Bul(id);
            // Kelebek Kraliçesi ve Pembe Cabrio: gövde yerine kelebekli sandık (kutu50.js rpKutu)
            bool kral = id == "M416.6" || id == "a.PembeCabrio";
            string adres = kral ? "Desen/Kutu_kelebek" : b != null ? b.model : "Esya/Ganimet_Sandigi";
            var p = await Icerik.Al<GameObject>(adres);
            if (p == null) return false;
            if (_bitti || this == null) { Icerik.Birak<GameObject>(adres); return false; }
            _adres = adres; _kral = kral; _b = b; Id = b != null ? id : "";
            var o = Instantiate(p, transform, false);
            if (b == null && !kral)
            {   // desensiz: askerî sandık, kapağının üstünde tunç asker heykeli (sandik.js heykelKoy)
                var h = await Icerik.Al<GameObject>(HEYKEL);
                if (h == null) return true;
                if (_bitti || this == null) { Icerik.Birak<GameObject>(HEYKEL); return false; }
                _heykel = true; _acilir = WebTablo.Bul(o.transform, "Kapak"); var mf = _acilir != null ? _acilir.GetComponent<MeshFilter>() : o.GetComponentInChildren<MeshFilter>(); float ust = 0f;
                if (mf != null && mf.sharedMesh != null) { var k0 = mf.sharedMesh.bounds; ust = o.transform.InverseTransformPoint(mf.transform.TransformPoint(new Vector3(k0.center.x, k0.max.y, k0.center.z))).y; }
                var hy = Instantiate(h, o.transform, false).transform; hy.localPosition = new Vector3(0f, ust, 0f); if (_acilir != null) hy.SetParent(_acilir, true); // heykel kapakla birlikte devrilir
                return true;
            }
            if (kral) { _g = o.transform; GorunumKaresi.Ekle(this); return true; }
            _g = new GameObject("Hareketli").transform; _g.SetParent(o.transform, false);
            foreach (string ad in new[] { "Govde", "Kapak", "Ek" }) { var t = o.transform.Find(ad); if (t == null) t = WebTablo.Bul(o.transform, ad); if (t == null) continue; t.SetParent(_g, false); if (ad == "Kapak") { _kapak = t; _mil = WebKoordinat.Nokta(t.localPosition); } else if (ad == "Ek") _ek = t; }
            _amblem = WebTablo.Bul(o.transform, "Amblem");
            if (DesenVeri.Sinir("Kutu", out var k))
            {
                var bilgi = DesenVeri.Bul(id);
                foreach (var r in o.GetComponentsInChildren<Renderer>(true))
                {
                    if (r.sharedMaterial == null || !r.sharedMaterial.name.StartsWith("Desen_Yuzey")) continue;
                    var m = await DesenUygula.Al(r.sharedMaterial, bilgi != null ? bilgi.id : "", k, true, true);
                    if (this == null) return false;
                    if (r != null) r.sharedMaterial = m;
                }
            }
            _t = Random.value * 20f; Yerlestir(); GorunumKaresi.Ekle(this);
            return true;
        }

        // askerî sandığın kapağı: başında biri diz çökünce kalkar, kimse kalmayınca iner
        Transform _acilir; float _acik; const float ACIK_ACI = 100f, AC_SN = .45f;
        public void KapakKare(float dt, bool ac)
        {
            if (_acilir == null || _acik == (ac ? 1f : 0f)) return; _acik = Mathf.MoveTowards(_acik, ac ? 1f : 0f, dt / AC_SN); _acilir.localRotation = Quaternion.Euler(0f, 0f, -ACIK_ACI * Mathf.SmoothStep(0f, 1f, _acik)); // web +z dönüşü Unity'de −z
        }

        /// <summary>Sandık boşaldı: hareket durur, amblem söner.</summary>
        public void Bosalt()
        {
            if (Bos) return;
            Bos = true;
            if (_g == null) return;
            _g.localPosition = Vector3.zero; _g.localRotation = Quaternion.identity; _g.localScale = Vector3.one;
            if (_kapak != null) { _kapak.localPosition = WebKoordinat.Nokta(_mil); _kapak.localRotation = Quaternion.identity; _kapak.localScale = Vector3.one; }
            if (_ek != null) { _ek.localPosition = Vector3.zero; _ek.localRotation = Quaternion.identity; _ek.localScale = Vector3.one; }
            if (_amblem != null) _amblem.gameObject.SetActive(false);
        }

        bool IGorunumKare.Kare(float dt, Vector3 kamera)
        {
            if (Bos || _bitti) return false;
            _t += dt;
            if (!isActiveAndEnabled || !Vitrin && (kamera - transform.position).sqrMagnitude > OYNAT * OYNAT) return true;
            Yerlestir();
            return true;
        }

        void Yerlestir()
        {
            if (_kral) { _g.localPosition = new Vector3(0f, .05f + .035f * Mathf.Sin(_t * 1.8f), 0f); _g.localRotation = Quaternion.Euler(0f, WebKoordinat.Yon(.05f * Mathf.Sin(_t * .9f)), 0f); return; }
            KutuHareket.Kare(_b.hareket, _t, _b.ust, _mil.x, _mil.y, _mil.z, _b.eksen, out var g, out var k, out var e, out var a);
            Koy(_g, g); Koy(_kapak, k); Koy(_ek, e); Koy(_amblem, a);
        }

        static void Koy(Transform t, in KutuParca p)
        {
            if (t == null) return;
            const float D = Mathf.Rad2Deg;
            // three.js XYZ sırası: q = qx · qy · qz
            var q = Quaternion.AngleAxis(p.rx * D, Vector3.right) * Quaternion.AngleAxis(p.ry * D, Vector3.up) * Quaternion.AngleAxis(p.rz * D, Vector3.forward);
            t.localPosition = WebKoordinat.Nokta(p.x, p.y, p.z); t.localRotation = WebKoordinat.Donus(q); t.localScale = new Vector3(p.sx, p.sy, p.sz);
        }

        void OnDestroy() { _bitti = true; if (_heykel) { _heykel = false; Icerik.Birak<GameObject>(HEYKEL); } if (_adres != null) { Icerik.Birak<GameObject>(_adres); _adres = null; } }
    }
}
