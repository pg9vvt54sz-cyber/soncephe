using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Esya;
using SonCephe.Web.Performans;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Boş kovan (kovan.js): her atışta silahın sağından pirinç kovan fırlar, döner, yere düşüp seker, 3,2 sn sonra kaybolur. Çap başına en çok 18 kovan; birinci şahısta 8 kovan silahla birlikte uçar.
    /// </summary>
    public sealed class KovanHavuzu
    {
        sealed class Kovan { public Transform o; public string cap; public Vector3 p, v, w; public Quaternion q; public float t, yer; public bool dur, goz, yerVar; }
        const float OMUR = 3.2f, OMUR_GOZ = 1.1f, OLCEK = 1.35f; const int EN = 18, EN_GOZ = 8;
        readonly List<Kovan> _l = new List<Kovan>(32); readonly Stack<Kovan> _bos = new Stack<Kovan>(); readonly Dictionary<string, GameObject> _m = new Dictionary<string, GameObject>();
        public int Sayi => _l.Count;

        public async Task Hazirla(IEnumerable<string> silahlar)
        {
            foreach (var g in silahlar) { var s = SilahVeri.Bul(g); if (s == null || s.fuze || _m.ContainsKey(s.kalibre)) continue; var y = EsyaVeri.Yer("mermi:" + s.kalibre); if (y == null || string.IsNullOrEmpty(y.kovan)) continue; _m[s.kalibre] = null; var m = await Icerik.Al<GameObject>(y.kovan); if (m == null) { _m.Remove(s.kalibre); continue; } _m[s.kalibre] = m; HavuzYonetici.Isit(m, 6, EN + EN_GOZ); }
        }
        static float R(float a, float b) => Random.Range(a, b);

        void Ekle(string cap, GameObject m, Vector3 p, Vector3 v, float bek, Transform goz)
        {
            bool g = goz != null; int n = 0, ilk = -1; for (int i = 0; i < _l.Count; i++) if (_l[i].cap == cap && _l[i].goz == g) { n++; if (ilk < 0) ilk = i; }
            if (n >= (g ? EN_GOZ : EN)) Birak(ilk);
            var o = HavuzYonetici.Al(m, g ? goz.TransformPoint(p) : p, Quaternion.identity, 0f, goz); if (o == null) return;
            var k = _bos.Count > 0 ? _bos.Pop() : new Kovan(); k.o = o.transform; k.cap = cap; k.p = p; k.v = v; k.q = Quaternion.FromToRotation(Vector3.up, new Vector3(R(-.3f, .3f), R(-.2f, .2f), g ? 1f : R(-1f, 1f)).normalized); k.w = new Vector3(R(-9f, 9f), R(-16f, 16f), R(12f, 26f)); k.t = -bek; k.dur = false; k.yerVar = false; k.goz = g;
            o.SetActive(bek <= 0f); _l.Add(k); if (bek <= 0f) Yerlestir(k);
        }

        /// <summary>namlu: namlu ucu (dünya), d: atış yönü.</summary>
        public void At(Vector3 namlu, Vector3 d, string silah, Vector3 kamera)
        {
            var s = SilahVeri.Bul(silah); if (s == null || (namlu - kamera).sqrMagnitude > 1600f || !_m.TryGetValue(s.kalibre, out var m) || m == null) return;
            var sag = Vector3.Cross(Vector3.up, d).normalized; var ust = Vector3.Cross(d, sag).normalized;
            Ekle(s.kalibre, m, namlu - d * Geri(s) + sag * .035f + ust * .02f, sag * R(1.5f, 2.3f) + ust * R(1.3f, 2f) + d * R(-.5f, .1f), s.kurma, null);
        }
        /// <summary>Birinci şahıs: n namlunun silah görünümü uzayındaki yeri (+Z ileri, +X sağ).</summary>
        public void Gozde(Vector3 n, string silah, Transform gozUzayi)
        {
            var s = SilahVeri.Bul(silah); if (s == null || gozUzayi == null || !_m.TryGetValue(s.kalibre, out var m) || m == null) return;
            Ekle(s.kalibre, m, new Vector3(n.x + .03f, n.y + .012f, Mathf.Max(n.z - Geri(s), .2f)), new Vector3(R(.75f, 1.1f), R(1.15f, 1.5f), R(-.05f, .25f)), s.kurma, gozUzayi);
        }
        static float Geri(SilahBilgi s) => Mathf.Max(.1f, s.namlu.z - s.kabza.z - .13f);

        void Yerlestir(Kovan k)
        {
            float s = (k.goz ? 1f : OLCEK) * Mathf.Min(1f, ((k.goz ? OMUR_GOZ : OMUR) - k.t) / .25f); if (s < .001f) s = .001f;
            if (k.goz) k.o.SetLocalPositionAndRotation(k.p, k.q); else k.o.SetPositionAndRotation(k.p, k.q); k.o.localScale = Vector3.one * s;
        }
        public void Kare(float dt)
        {
            for (int i = _l.Count - 1; i >= 0; i--)
            {
                var k = _l[i]; bool gizli = k.t < 0f; k.t += dt; if (k.o == null || k.t > (k.goz ? OMUR_GOZ : OMUR)) { Birak(i); continue; }
                if (k.t < 0f) continue; if (gizli) k.o.gameObject.SetActive(true);
                if (!k.dur)
                {
                    k.v.y -= 9.8f * dt; k.p += k.v * dt; float w = k.w.magnitude; if (w > .01f) k.q = Quaternion.AngleAxis(w * dt * Mathf.Rad2Deg, k.w / w) * k.q;
                    if (!k.goz)
                    {
                        if (!k.yerVar) { k.yer = SavasDunyasi.Aktif.Zemin(k.p.x, k.p.z, k.p.y); k.yerVar = true; }
                        if (k.p.y < k.yer + .008f) { k.p.y = k.yer + .008f; if (k.v.y < -.9f) { k.v = new Vector3(k.v.x * .55f, k.v.y * -.34f, k.v.z * .55f); k.w *= .5f; k.yer = SavasDunyasi.Aktif.Zemin(k.p.x, k.p.z, k.p.y + .3f); } else { k.dur = true; k.q = Quaternion.FromToRotation(Vector3.up, new Vector3(k.w.x == 0f ? 1f : k.w.x, 0f, k.w.y == 0f ? .3f : k.w.y).normalized); } }
                    }
                }
                else if (k.t < OMUR - .25f) continue;
                Yerlestir(k);
            }
        }
        void Birak(int i) { var k = _l[i]; _l.RemoveAt(i); if (k.o != null) HavuzYonetici.Birak(k.o.gameObject); k.o = null; _bos.Push(k); }
        public void Temizle() { for (int i = _l.Count - 1; i >= 0; i--) Birak(i); }
    }
}
