using System;
using System.Collections.Generic;
using SonCephe.Performance;
using SonCephe.Web.Esya;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Yerdeki eşyalar (game.js lootEkle, lootAday, lootKur, updateLoot): binlerce eşyanın modeli yalnız yaklaşınca kurulur, uzaklaşınca havuza döner. Eşyalar 32 m'lik hücrelerde tutulur.
    /// </summary>
    public sealed class YerEsyalari
    {
        const int HUCRE = 32, HAVUZ = 6;
        sealed class Gorunum { public EsyaGorunum g; public string desen = ""; }
        sealed class Kurulum { public bool iptal; }
        readonly Dictionary<long, List<YerdekiEsya>> _h = new Dictionary<long, List<YerdekiEsya>>(); readonly Dictionary<string, YerdekiEsya> _id = new Dictionary<string, YerdekiEsya>(); readonly List<YerdekiEsya> _gorunen = new List<YerdekiEsya>(64);
        readonly Dictionary<string, Stack<Gorunum>> _bos = new Dictionary<string, Stack<Gorunum>>(); readonly Transform _kok; bool _kapandi; int _no;
        /// <summary>Ada haritası: eşyanın yüksekliği akıştaki kat ve rampaya göre yeniden ölçülür.</summary>
        public bool AkanHarita;
        /// <summary>Eğitim alanı: masadaki eşya 25 m'den görünür (öteki masalar 16 m).</summary>
        public bool Egitim;
        public int Sayi => _id.Count; public int GorunenSayi => _gorunen.Count;
        public YerEsyalari(Transform kok) { _kok = kok; }

        static long Anahtar(float x, float z) => ((long)Mathf.FloorToInt(x / HUCRE) << 32) ^ (uint)Mathf.FloorToInt(z / HUCRE);
        /// <summary>Kendi (çevrim dışı) eşya numarası.</summary>
        public string YeniNo() => "y" + ++_no;
        public YerdekiEsya Bul(string id) => id != null && _id.TryGetValue(id, out var l) ? l : null;
        public YerdekiEsya Ekle(string id, string tur, int adet, Vector3 yer, string desen = "", bool masa = false, float yon = float.NaN, bool dustu = false)
        {
            id = id ?? YeniNo(); if (_id.ContainsKey(id)) return null; tur = SavasCantasi.YerelAd(tur); if (!OlumSandiklari.Gecer(tur)) return null;
            var l = new YerdekiEsya { id = id, tur = tur, adet = SavasCantasi.SilahMi(tur) ? 1 : adet, yer = yer, desen = desen ?? "", masa = masa, dustu = dustu, yon = float.IsNaN(yon) ? UnityEngine.Random.Range(0f, 360f) : yon }; _id.Add(id, l);
            long k = Anahtar(yer.x, yer.z); if (!_h.TryGetValue(k, out var g)) _h.Add(k, g = new List<YerdekiEsya>()); g.Add(l); return l;
        }
        /// <summary>Maçın tohumlu eşyaları (Ganimet.Mac).</summary>
        public void Ekle(List<GanimetEsyasi> l) { for (int i = 0; i < l.Count; i++) { var e = l[i]; Ekle(e.Id, e.Tur, e.Adet, new Vector3(-(float)e.X, (float)e.Y, (float)e.Z)); } }
        /// <summary>Yere bırakılan eşya (Mac.EsyaDustu). desenHarfi: bırakanın silah deseni.</summary>
        public YerdekiEsya Dustu(string id, string tur, int adet, Vector3 yer, string desenHarfi) => Ekle(id, tur, adet, yer, SavasCantasi.SilahMi(tur) && !string.IsNullOrEmpty(desenHarfi) ? DesenVeri.HarfDeseni(desenHarfi, tur.Substring(2)) : "", dustu: true);
        public bool Sil(string id)
        {
            if (id == null || !_id.TryGetValue(id, out var l)) return false; _id.Remove(id); long k = Anahtar(l.yer.x, l.yer.z); if (_h.TryGetValue(k, out var g)) { g.Remove(l); if (g.Count == 0) _h.Remove(k); }
            Birak(l); _gorunen.Remove(l); return true;
        }

        // ------------------------------------------------------------------ görünüm havuzu
        static string Model(string tur) => SavasCantasi.SilahMi(tur) ? tur.Substring(2) : SavasCantasi.MermiMi(tur) ? "mermi:" + SavasCantasi.Kalibre(tur.Substring(2)) : tur;
        async void Kur(YerdekiEsya l)
        {
            string m = Model(l.tur); float y = l.yer.y; if ((AkanHarita || l.dustu) && !l.masa) { float kat = SavasDunyasi.Aktif.Zemin(l.yer.x, l.yer.z, l.yer.y - .34f); if (kat >= l.yer.y - 2.4f) y = kat; }
            var yer = new Vector3(l.yer.x, y, l.yer.z); Gorunum g = null; if (_bos.TryGetValue(m, out var h) && h.Count > 0) g = h.Pop();
            if (g == null)
            {
                var k = new Kurulum(); l.gorunum = k; var e = await EsyaGorunum.Olustur(m, yer, l.yon, _kok); if (e == null) return; g = new Gorunum { g = e };
                if (_kapandi || k.iptal) { if (_kapandi) UnityEngine.Object.Destroy(e.gameObject); else Havuza(m, g); return; }
            }
            l.gorunum = g; g.g.transform.SetPositionAndRotation(yer, Quaternion.Euler(0f, l.yon, 0f)); g.g.gameObject.SetActive(true);
            if (g.desen != l.desen) { g.desen = l.desen; var s = g.g.GetComponentInChildren<SilahGorunum>(true); if (s != null) await s.DesenKoy(l.desen); }
        }
        void Birak(YerdekiEsya l) { if (l.gorunum is Kurulum k) k.iptal = true; else if (l.gorunum is Gorunum g) Havuza(Model(l.tur), g); l.gorunum = null; }
        void Havuza(string m, Gorunum g) { if (g.g == null) return; if (!_bos.TryGetValue(m, out var h)) _bos.Add(m, h = new Stack<Gorunum>()); if (h.Count >= HAVUZ) { UnityEngine.Object.Destroy(g.g.gameObject); return; } g.g.gameObject.SetActive(false); h.Push(g); }

        // ------------------------------------------------------------------ kare
        /// <summary>Görünümleri kurar ve bırakır; 2,2 m içindekileri yakından uzağa Y'ye yazar. havada: uçakta ve paraşütte model tutulmaz.</summary>
        public void Kare(Vector3 p, bool havada, List<YerdekiEsya> Y)
        {
            Y.Clear(); float mesafe = PerfState.Mobile ? 42f : 56f, lg2 = mesafe * mesafe, masa2 = Egitim ? 625f : 256f; int kur = PerfState.Mobile ? 3 : 5;
            for (int i = _gorunen.Count - 1; i >= 0; i--) { var l = _gorunen[i]; float x = l.yer.x - p.x, z = l.yer.z - p.z, d2 = x * x + z * z; if (havada || d2 > (l.masa ? masa2 : lg2) * 1.2f || d2 > 36f && Mathf.Abs(l.yer.y - p.y) > 2.9f) { Birak(l); _gorunen.RemoveAt(i); } }
            if (havada) return;
            int x0 = Mathf.FloorToInt((p.x - mesafe) / HUCRE), x1 = Mathf.FloorToInt((p.x + mesafe) / HUCRE), z0 = Mathf.FloorToInt((p.z - mesafe) / HUCRE), z1 = Mathf.FloorToInt((p.z + mesafe) / HUCRE);
            for (int a = x0; a <= x1; a++) for (int b = z0; b <= z1; b++)
                {
                    if (!_h.TryGetValue(((long)a << 32) ^ (uint)b, out var g)) continue;
                    for (int i = 0; i < g.Count; i++)
                    {
                        var l = g[i]; float x = l.yer.x - p.x, z = l.yer.z - p.z, d2 = x * x + z * z, dy = Mathf.Abs(l.yer.y - p.y); if (d2 >= (l.masa ? masa2 : lg2) || d2 >= 36f && dy >= 2.6f) continue;
                        // hemen alınabilecek eşya uzaktaki modelleri beklemez
                        if (l.gorunum == null && (kur > 0 || d2 < 4.84f && dy < 2.2f)) { kur--; _gorunen.Add(l); Kur(l); }
                        if (d2 >= 4.84f || (l.uzak = Mathf.Sqrt(d2 + dy * dy)) >= ToplamaSirasi.Yakin) continue; int j = Y.Count; Y.Add(l); while (j > 0 && Y[j - 1].uzak > l.uzak) { Y[j] = Y[j - 1]; j--; } Y[j] = l;
                    }
                }
        }
        /// <summary>Çantada yer açıldı: dolu diye atlanan eşyalar yeniden denenir.</summary>
        public void DoluSifirla() { foreach (var kv in _id) { kv.Value.dolu = false; kv.Value.doluMs = 0; } }

        public void Temizle() { for (int i = 0; i < _gorunen.Count; i++) Birak(_gorunen[i]); _gorunen.Clear(); _h.Clear(); _id.Clear(); _no = 0; }
        public void Kapat() { Temizle(); _kapandi = true; foreach (var kv in _bos) while (kv.Value.Count > 0) { var g = kv.Value.Pop(); if (g.g != null) UnityEngine.Object.Destroy(g.g.gameObject); } _bos.Clear(); }
    }
}
