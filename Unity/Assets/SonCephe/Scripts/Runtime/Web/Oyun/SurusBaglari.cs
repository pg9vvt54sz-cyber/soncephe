using System;
using System.Collections.Generic;
using SonCephe.Web.Hareket;
using SonCephe.Web.Harita;
using SonCephe.Web.Savas;
using SonCephe.Web.Surus;
using UnityEngine;

namespace SonCephe.Web.Oyun
{
    /// <summary>Aracın haritaya ve kişilere sorduklarının bağı: büyük haritada sınır ve üstünden geçilen küçük taşlar (buyuk.js taslar), araç silahının kişilere değmesi, çevrim dışı patlama hasarı.</summary>
    public static class SurusBaglari
    {
        public static void Kur(AracYonetici a, UcakAtlayis u, HaritaDunyasi h, SavasYonetici s)
        {
            var d = a.dunya; var A = h.Bilgi.Buyuk ? h.Carpisma.Arazi : null; if (A != null)
            {
                d.disari = (x, z) => z < BeklemeVeri.SinirZ ? A.Sinir(x, z) : -1e3; d.icte = p => { if (p.z >= BeklemeVeri.SinirZ) return false; double x = p.x, z = p.z; if (!A.SinirIcine(ref x, ref z)) return false; p.x = x; p.z = z; return true; }; var t = new Taslar(A); d.taslar = t.Al;
                if (u != null) u.sinir = d;
            }
            var ates = a.ates; if (ates == null) return; ates.kisiIsin = KisiIsin; ates.kisiVur = (no, n, yer) => { var k = SavasHedefi.Bul(no); if (k != null) s.YerelHasar(k, n, "mermi", false, null); }; ates.patlamaHasari = (y, r, n) => s.PatlamaHasari(y, r, n, true);
        }
        static bool KisiIsin(Vector3 o, Vector3 yon, float enCok, int arac, out float t, out int kisi)
        {
            double en = enCok; kisi = -1; var L = SavasHedefi.Hepsi; for (int i = 0; i < L.Count; i++) { var h = L[i]; if (h.ben || !h.yasiyor || h.arac == arac && arac >= 0 || !h.Isin(o, yon, en, out double u, out _)) continue; en = u; kisi = h.no; } t = (float)en; return kisi >= 0;
        }

        /// <summary>0,10–0,72 m yükseklikteki kayalar 64 m'lik karede bir kez toplanır; araç bunlara çarpmaz, üstünden geçer.</summary>
        sealed class Taslar
        {
            readonly AraziVeri A; readonly int _n; readonly Dictionary<int, List<SurusTasi>> _k = new Dictionary<int, List<SurusTasi>>();
            public Taslar(AraziVeri a) { A = a; _n = a.DogaBas != null && a.Kayalar.Length > 0 ? (int)Math.Round(Math.Sqrt(a.DogaBas.Length - 1)) : 0; }
            int H(double v) => (int)Math.Floor((v + A.Y) / AraziVeri.Doga);
            public void Al(double x, double z, double r, List<SurusTasi> L)
            {
                if (_n == 0 || z >= BeklemeVeri.SinirZ) return; for (int j = Math.Max(0, H(z - r)); j <= Math.Min(_n - 1, H(z + r)); j++) for (int i = Math.Max(0, H(x - r)); i <= Math.Min(_n - 1, H(x + r)); i++)
                    {
                        var T = Kare(j * _n + i); for (int q = 0; q < T.Count; q++) { var t = T[q]; if (Math.Abs(t.x - x) < r + t.r && Math.Abs(t.z - z) < r + t.r) L.Add(t); }
                    }
            }
            List<SurusTasi> Kare(int k)
            {
                if (_k.TryGetValue(k, out var T)) return T; if (_k.Count > 40) _k.Clear(); T = new List<SurusTasi>(); _k[k] = T;
                for (uint q = A.DogaBas[k]; q < A.DogaBas[k + 1]; q++) { if (A.DogaT[q] != 4) continue; double x = A.DogaX[q], z = A.DogaZ[q], s = A.DogaS[q]; var K = A.Kayalar[A.KayaNo(x, z)]; double h = K.H * s; if (h > .72 || h < .1) continue; double y = A.Al(x, z); T.Add(new SurusTasi(x, z, (K.X + K.Z) * s * .24, y + h - .12 * s, y)); }
                return T;
            }
        }
    }
}
