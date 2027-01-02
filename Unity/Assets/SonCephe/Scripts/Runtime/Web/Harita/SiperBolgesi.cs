using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace SonCephe.Web.Harita
{
    /// <summary>256 m'lik siper bölgesinin paketi: yaklaşınca açılır (iş parçacığında), uzaklaşınca bırakılır.</summary>
    internal sealed class SiperBolgesi
    {
        internal readonly int Bi, Bj; internal SiperPaketi Paket; internal int Son; bool _aciliyor, _yok; readonly Dictionary<long, int> _kesik = new Dictionary<long, int>(); int[] _ilk; // dilim: kare → ilk sıra
        internal bool HazirMi => Paket != null || _yok;
        internal SiperBolgesi(int i, int j) { Bi = i; Bj = j; }

        internal async void Ac()
        {
            if (_aciliyor || HazirMi) return; _aciliyor = true; string a = $"Veri/harita_canakkale_b{Bi:x}{Bj:x}"; // onaltılık sıra (is_canakkale.mjs)
            try
            {
                var t = await Icerik.Al<TextAsset>(a); if (t == null) { _yok = true; Debug.LogError("[SonCephe] siper bölgesi yok: " + a); return; } var b = t.bytes; Icerik.Birak<TextAsset>(a);
                var p = await Task.Run(() => new SiperPaketi(new HaritaPaketi(b))); for (int i = 0; i < p.Kesik.Length / 8; i++) _kesik[Anahtar(p.Kesik[i * 8], p.Kesik[i * 8 + 1], p.Kesik[i * 8 + 2])] = i; Paket = p;
            }
            finally { _aciliyor = false; }
        }
        internal void Birak() { if (_aciliyor) return; Paket = null; _kesik.Clear(); }

        static long Anahtar(int adm, int a, int b) => adm * 10000L + a * 100 + b;
        /// <summary>Arazi parçasının kesiği; yoksa −1. x0, z0: parçanın köşesi (web).</summary>
        internal int KesikBul(int adm, double x0, double z0) { int boy = adm * AraziOrucu.N; int a = (int)Math.Round((x0 + SiperAkisi.Y - Bi * 256) / boy), b = (int)Math.Round((z0 + SiperAkisi.Y - Bj * 256) / boy); return _kesik.TryGetValue(Anahtar(adm, a, b), out int i) ? i : -1; }
    }
}
