using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Unity fiziği (araç, düşen eşya, bomba, ceset) için haritanın kutularını yalnız izlenen nesnelerin çevresinde açar. Oyuncu hareketi, mermi ve kamera HaritaCarpisma'yı doğrudan okur; bu bileşen onlar için gerekmez.
    /// Kutular havuzdan alınır; arazi, izlenen nesnenin çevresinde 1 m'lik küçük bir ağdır (siper tabanı ve krater dahil).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CarpismaHavuzu : MonoBehaviour
    {
        const float Adim = 4f; const int YamaN = 40;
        sealed class Izlenen { public Transform t; public float r; public Vector3 son = new Vector3(1e9f, 0, 0); public MeshCollider yama; public Mesh ag; public Vector3[] v; public int sira = -1; public double ox, oz; }
        HaritaDunyasi _d; readonly List<Izlenen> _iz = new List<Izlenen>(); readonly HashSet<int> _ist = new HashSet<int>(), _istK = new HashSet<int>(); readonly Dictionary<int, BoxCollider> _ac = new Dictionary<int, BoxCollider>(), _acK = new Dictionary<int, BoxCollider>(); readonly Stack<BoxCollider> _bos = new Stack<BoxCollider>(); readonly List<int> _sil = new List<int>(); readonly Dictionary<HaritaCarpisma.EkKutu, BoxCollider> _ek = new Dictionary<HaritaCarpisma.EkKutu, BoxCollider>(); readonly List<HaritaCarpisma.EkKutu> _ekL = new List<HaritaCarpisma.EkKutu>(), _ekSil = new List<HaritaCarpisma.EkKutu>();
        bool _kirli; int[] _yamaI; Transform _kok; float _t;
        public int AcikKutu => _ac.Count + _acK.Count + _ek.Count;
        /// <summary>Fizik katmanı; varsayılan 0.</summary>
        public int Katman;

        internal void Kur(HaritaDunyasi d) { _d = d; _kok = new GameObject("Carpisma").transform; _kok.SetParent(transform, false); if (!d.Bilgi.Buyuk) { var z = _kok.gameObject.AddComponent<BoxCollider>(); z.center = new Vector3(0, -.5f, 0); z.size = new Vector3(d.Bilgi.Dunya * 2f, 1f, d.Bilgi.Dunya * 2f); } }
        /// <summary>Nesnenin çevresinde fizik kutuları açık tutulur.</summary>
        public void Ekle(Transform t, float yaricap = 16f) { foreach (var q in _iz) if (q.t == t) { q.r = yaricap; return; } _iz.Add(new Izlenen { t = t, r = yaricap }); _kirli = true; }
        public void Cikar(Transform t) { for (int i = _iz.Count - 1; i >= 0; i--) if (_iz[i].t == t) Kapat(i); _kirli = true; }
        void Kapat(int i) { var q = _iz[i]; if (q.yama != null) Destroy(q.yama.gameObject); if (q.ag != null) Destroy(q.ag); _iz.RemoveAt(i); }
        /// <summary>Kapı gibi değişen kutular oynadı: bir sonraki adımda yenilenir.</summary>
        public void Kirlet() => _kirli = true;

        void FixedUpdate()
        {
            if (_d == null || _iz.Count == 0 && _ac.Count == 0) return; bool yeni = _kirli;
            for (int i = _iz.Count - 1; i >= 0; i--) { var q = _iz[i]; if (q.t == null) { Kapat(i); yeni = true; continue; } if ((q.t.position - q.son).sqrMagnitude > Adim * Adim) { q.son = q.t.position; yeni = true; if (_d.Carpisma.Buyuk) YamaBasla(q); } if (q.sira >= 0) YamaAdim(q, 9); }
            if (yeni) Yenile();
        }

        void Yenile()
        {
            _kirli = false; _ist.Clear(); _istK.Clear(); _ekL.Clear(); var c = _d.Carpisma; foreach (var q in _iz) { double x = -q.son.x, z = q.son.z, r = q.r + Adim; c.KutulariAl(x - r, z - r, x + r, z + r, _ist); c.KatlariAl(x - r, z - r, x + r, z + r, _istK); c.EkleriAl(x - r, z - r, x + r, z + r, _ekL); }
            Azalt(_ac, _ist); Azalt(_acK, _istK); _ekSil.Clear(); foreach (var kv in _ek) if (!kv.Key.Acik || !_ekL.Contains(kv.Key)) _ekSil.Add(kv.Key); foreach (var k in _ekSil) { Birak(_ek[k]); _ek.Remove(k); }
            foreach (int i in _ist) if (!_ac.ContainsKey(i) && c.Ray[i] != 1) { int j = i * 6; var B = c.B; _ac[i] = Kutu(B[j], B[j + 1], B[j + 2], B[j + 3], Math.Max(B[j + 4], -60), B[j + 5]); }
            foreach (int i in _istK) if (!_acK.ContainsKey(i)) _acK[i] = Kat(i);
            foreach (var k in _ekL) { if (!k.Acik || k.YalnizMermi) continue; if (_ek.TryGetValue(k, out var b)) Yerles(b, k.X0, k.X1, k.Z0, k.Z1, k.Y0, k.H); else _ek[k] = Kutu(k.X0, k.X1, k.Z0, k.Z1, k.Y0, k.H); }
        }
        void Azalt(Dictionary<int, BoxCollider> a, HashSet<int> ist) { _sil.Clear(); foreach (int k in a.Keys) if (!ist.Contains(k)) _sil.Add(k); foreach (int k in _sil) { Birak(a[k]); a.Remove(k); } }
        BoxCollider Al() { if (_bos.Count > 0) { var b = _bos.Pop(); b.enabled = true; return b; } var g = new GameObject("k") { layer = Katman }; g.transform.SetParent(_kok, false); return g.AddComponent<BoxCollider>(); }
        void Birak(BoxCollider b) { b.enabled = false; _bos.Push(b); }
        BoxCollider Kutu(double x0, double x1, double z0, double z1, double y0, double y1) { var b = Al(); Yerles(b, x0, x1, z0, z1, y0, y1); return b; }
        static void Yerles(BoxCollider b, double x0, double x1, double z0, double z1, double y0, double y1) { b.transform.SetLocalPositionAndRotation(new Vector3((float)-(x0 + x1) / 2, (float)(y0 + y1) / 2, (float)(z0 + z1) / 2), Quaternion.identity); b.center = Vector3.zero; b.size = new Vector3((float)(x1 - x0), (float)Math.Max(.02, y1 - y0), (float)(z1 - z0)); }
        // düz döşeme 12 cm kalın kutu; rampa eğimli kutu (üst yüzü verinin çizgisinde)
        BoxCollider Kat(int i)
        {
            const float Kal = .12f; var K = _d.Carpisma.Kat; int j = i * 6, e = _d.Carpisma.Eksen[i] & 3; double x0 = K[j], x1 = K[j + 1], z0 = K[j + 2], z1 = K[j + 3], a = K[j + 4], c = K[j + 5]; if (e == 0) return Kutu(x0, x1, z0, z1, a - Kal, a);
            var b = Al(); double u = e == 1 ? x1 - x0 : z1 - z0; float boy = (float)Math.Sqrt(u * u + (c - a) * (c - a)), ac = (float)(Math.Atan2(c - a, u) * 180 / Math.PI); var q = e == 1 ? Quaternion.Euler(0, 0, -ac) : Quaternion.Euler(-ac, 0, 0);
            b.transform.SetLocalPositionAndRotation(new Vector3((float)-(x0 + x1) / 2, (float)(a + c) / 2, (float)(z0 + z1) / 2) - q * Vector3.up * (Kal / 2), q); b.center = Vector3.zero; b.size = e == 1 ? new Vector3(boy, Kal, (float)(z1 - z0)) : new Vector3((float)(x1 - x0), Kal, boy); return b;
        }

        // ---- arazi yaması: YamaN × YamaN m, kare başına birkaç satır örneklenir
        void YamaBasla(Izlenen q) { q.ox = Math.Floor(-q.son.x) - YamaN / 2; q.oz = Math.Floor(q.son.z) - YamaN / 2; q.sira = 0; if (q.v == null) q.v = new Vector3[(YamaN + 1) * (YamaN + 1)]; }
        void YamaAdim(Izlenen q, int satir)
        {
            int n = YamaN + 1; var c = _d.Carpisma; for (int s = 0; s < satir && q.sira < n; s++, q.sira++) for (int i = 0; i < n; i++) { double x = q.ox + i, z = q.oz + q.sira; q.v[q.sira * n + i] = new Vector3((float)-x, (float)c.Arazi.YerY(x, z, c.Arazi.Siper != null && c.Arazi.Siper.Yeralti(x, z, q.son.y) ? q.son.y : 1e6), (float)z); }
            if (q.sira < n) return; q.sira = -1;
            if (_yamaI == null) { _yamaI = new int[YamaN * YamaN * 6]; int k = 0; for (int j = 0; j < YamaN; j++) for (int i = 0; i < YamaN; i++) { int a = j * n + i; _yamaI[k++] = a; _yamaI[k++] = a + 1; _yamaI[k++] = a + n; _yamaI[k++] = a + 1; _yamaI[k++] = a + n + 1; _yamaI[k++] = a + n; } }
            if (q.ag == null) { q.ag = new Mesh { name = "arazi_yamasi", hideFlags = HideFlags.DontSave }; q.ag.MarkDynamic(); q.ag.vertices = q.v; q.ag.triangles = _yamaI; var g = new GameObject("arazi") { layer = Katman }; g.transform.SetParent(_kok, false); q.yama = g.AddComponent<MeshCollider>(); q.yama.cookingOptions = MeshColliderCookingOptions.UseFastMidphase; } else q.ag.vertices = q.v;
            q.ag.RecalculateBounds(); q.yama.sharedMesh = null; q.yama.sharedMesh = q.ag;
        }
        void OnDestroy() { for (int i = _iz.Count - 1; i >= 0; i--) if (_iz[i].ag != null) Destroy(_iz[i].ag); }
    }
}
