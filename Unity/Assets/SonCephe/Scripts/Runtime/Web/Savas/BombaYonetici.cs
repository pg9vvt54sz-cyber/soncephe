using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Silah;
using SonCephe.Web.Ses;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Havadaki el ve sis bombaları (game.js throwNade, updateNades) ve atış çizgisi (bombaat.js cizgiKur). Çevrim içinde patlama ve sis sunucudan gelir; burada yalnız bombanın yolu çizilir.
    /// </summary>
    public sealed class BombaYonetici
    {
        sealed class Bomba { public Vector3 p, v; public Vector3 don; public float t; public bool sis, yerel; public int atan; public string desen; public EldeGorunum g; public bool bitti, duyuldu; }
        const int CN = 56;
        readonly List<Bomba> _l = new List<Bomba>(); readonly Stack<EldeGorunum>[] _bos = { new Stack<EldeGorunum>(), new Stack<EldeGorunum>() }; readonly Transform _kok;
        EfektAgi _cizgi, _halka; readonly Vector3[] _yol = new Vector3[320]; bool _kapandi;
        /// <summary>Bomba patladı ya da sis açıldı (yer, sis, atan, yerel atış). Çevrim dışında hasarı dinleyen hesaplar.</summary>
        public event Action<Vector3, bool, int, bool> Bitti;
        public int Sayi => _l.Count;
        /// <summary>Başkasının attığı el bombası yakına düştü mü; her bomba bir kez sayılır (asker sesleri).</summary>
        public bool YeniYakin(Vector3 p, float r) { bool v = false; for (int i = 0; i < _l.Count; i++) { var b = _l[i]; if (b.sis || b.yerel || b.duyuldu || (b.p - p).sqrMagnitude > r * r) continue; b.duyuldu = v = true; } return v; }
        /// <summary>Uyarının menzili (m). Patlama 8 m'ye kadar yaralar (sunucu); pay, yuvarlanan bombaya ve kaçmaya yeter.</summary>
        public const float TehlikeUzak = 12f;
        /// <summary>Menzildeki en yakın canlı el bombası (kendiminki de sayılır, sis sayılmaz): yeri ve patlamasına kalan süre (sn). Salt okunur, bellek ayırmaz; HUD her karede sorabilir.</summary>
        public bool YakinTehlike(Vector3 goz, out Vector3 yer, out float kalan)
        {
            float en = TehlikeUzak * TehlikeUzak; int k = -1; yer = default; kalan = 0f; for (int i = 0; i < _l.Count; i++) { var b = _l[i]; if (b.sis || b.bitti || b.t <= 0f) continue; float u = (b.p - goz).sqrMagnitude; if (u < en) { en = u; k = i; } }
            if (k < 0) return false; yer = _l[k].p; kalan = _l[k].t; return true;
        }
        public BombaYonetici(Transform kok) { _kok = kok; }

        /// <summary>Yükleme ekranında: çizginin malzemesi ve bomba modelleri.</summary>
        public async Task Hazirla()
        {
            var m = await EfektAgi.MalzemeAl("Serit"); if (_kapandi || m == null || _cizgi != null) return;
            _cizgi = new EfektAgi("BombaCizgisi", m, CN - 1, EfektAgi.Dortgen, _kok); _halka = new EfektAgi("DusmeIsareti", m, 1, EfektAgi.Dortgen, _kok);
            for (int i = 0; i < 2; i++) { var g = await EldeGorunum.Bomba(i == 1, _kok); if (g != null) { g.gameObject.SetActive(false); if (_kapandi) UnityEngine.Object.Destroy(g.gameObject); else _bos[i].Push(g); } }
        }

        /// <summary>yon: atış yönü (birim). yerel: bu cihazın atışı.</summary>
        public void At(Vector3 yer, Vector3 yon, bool sis, string desen, int atan, bool yerel) => HizlaAt(yer, BombaMotoru.IlkHiz(yon), sis, desen, atan, yerel);
        /// <summary>Ağdan gelen bomba: ilk hızı bellidir.</summary>
        public async void HizlaAt(Vector3 yer, Vector3 hiz, bool sis, string desen, int atan, bool yerel)
        {
            var b = new Bomba { p = yer, v = hiz, sis = sis, desen = desen ?? "", atan = atan, yerel = yerel, t = BombaMotoru.Fitil(sis) }; _l.Add(b);
            var h = _bos[sis ? 1 : 0]; var g = h.Count > 0 ? h.Pop() : await EldeGorunum.Bomba(sis, _kok); if (g == null) return;
            if (b.bitti || _kapandi) { Geri(g, sis); return; }
            b.g = g; g.transform.SetPositionAndRotation(b.p, Quaternion.identity); g.gameObject.SetActive(true); await g.DesenKoy(b.desen);
        }
        void Geri(EldeGorunum g, bool sis) { if (g == null) return; if (_kapandi || _bos[sis ? 1 : 0].Count >= 6) { UnityEngine.Object.Destroy(g.gameObject); return; } g.gameObject.SetActive(false); _bos[sis ? 1 : 0].Push(g); }

        public void Kare(float dt)
        {
            for (int i = _l.Count - 1; i >= 0; i--)
            {
                var b = _l[i]; float h = b.v.magnitude; b.don.x += dt * h * .9f; b.don.z += dt * h * .4f; if (BombaMotoru.Kare(ref b.p, ref b.v, dt, SavasDunyasi.Aktif)) SesCalar.Cal("bomba_sekme", b.p, .6f); if (SavasDunyasi.BombaSek != null) SavasDunyasi.BombaSek(ref b.p, ref b.v);
                if (b.g != null) b.g.transform.SetPositionAndRotation(b.p, Quaternion.Euler(b.don.x * Mathf.Rad2Deg, 0f, -b.don.z * Mathf.Rad2Deg));
                if ((b.t -= dt) > 0f) continue;
                b.bitti = true; _l.RemoveAt(i); Geri(b.g, b.sis); b.g = null; if (Bitti != null) Bitti(b.p, b.sis, b.atan, b.yerel);
            }
        }

        /// <summary>Atış çizgisi ve düşme işareti: el bombası kırmızı, sis beyaz. Her kare çağrılır.</summary>
        public void Ciz(Vector3 yer, Vector3 yon, bool sis, Vector3 kamera)
        {
            if (_cizgi == null) return; int n = BombaMotoru.Cizgi(yer, yon, SavasDunyasi.Aktif, _yol, out int degdi, out var nr); if (n < 2) { Gizle(); return; }
            Vector4 r = ((Color)(sis ? new Color(.93f, .95f, .90f) : new Color(1f, .09f, .07f))).linear; Vector3 oa = default, ob = default; float oal = 0f;
            for (int i = 0; i < CN; i++)
            {
                float f = (float)i / (CN - 1) * (n - 1); int k = Mathf.Min(n - 2, (int)f); var a = Vector3.Lerp(_yol[k], _yol[k + 1], f - k); var t = _yol[k + 1] - _yol[k]; var e = kamera - a; float uz = e.magnitude;
                t = Vector3.Cross(t, e).normalized * (Mathf.Min(.20f, .016f + uz * .0056f) * (.42f + .58f * f / (n - 1))); Vector3 A = a + t, B = a - t; float al = Mathf.Clamp01((f / (n - 1) - .02f) / .10f) * (sis ? .62f : .88f);
                if (i > 0) { Kose(_cizgi, (i - 1) * 4, oa, r, oal); Kose(_cizgi, (i - 1) * 4 + 1, ob, r, oal); Kose(_cizgi, (i - 1) * 4 + 2, B, r, al); Kose(_cizgi, (i - 1) * 4 + 3, A, r, al); _cizgi.Degisti(i - 1); }
                oa = A; ob = B; oal = al;
            }
            _cizgi.Gonder(); _cizgi.Acik = true; if (degdi == 0) { _halka.Acik = false; return; }
            Vector3 u = degdi == 2 ? nr : Vector3.up, p = _yol[n - 1] + u * (degdi == 2 ? .05f : .02f), x = Vector3.Cross(u, Mathf.Abs(u.y) > .5f ? Vector3.forward : Vector3.up).normalized, y = Vector3.Cross(x, u); float s = Mathf.Max(1.15f, Vector3.Distance(kamera, p) / 11f) * .56f; r.w = 1f;
            for (int j = 0; j < 4; j++) { var q = EfektAgi.Dortgen[j].uv; ref var c = ref _halka.K[j]; var w = p + x * ((q.x * 2f - 1f) * s) + y * ((q.y * 2f - 1f) * s); c.a = new Vector4(w.x, w.y, w.z, 1f); c.b = r; }
            _halka.Degisti(0); _halka.Gonder(); _halka.Acik = true;
        }
        static void Kose(EfektAgi g, int i, Vector3 p, Vector4 r, float a) { ref var k = ref g.K[i]; k.a = new Vector4(p.x, p.y, p.z, 0f); r.w = a; k.b = r; }
        public void Gizle() { if (_cizgi != null) { _cizgi.Acik = false; _halka.Acik = false; } }

        public void Temizle() { for (int i = 0; i < _l.Count; i++) { _l[i].bitti = true; Geri(_l[i].g, _l[i].sis); } _l.Clear(); Gizle(); }
        public void Kapat() { _kapandi = true; Temizle(); foreach (var h in _bos) while (h.Count > 0) { var g = h.Pop(); if (g != null) UnityEngine.Object.Destroy(g.gameObject); } if (_cizgi != null) { _cizgi.Sil(); _halka.Sil(); _cizgi = _halka = null; } }
    }
}
