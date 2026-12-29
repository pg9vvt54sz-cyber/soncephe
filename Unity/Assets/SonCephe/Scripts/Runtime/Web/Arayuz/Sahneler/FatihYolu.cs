using System;

namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>Fatih'in lobiye girişinin zamanı ve yolu (web/fatihgir.js): 7 m geriden koşar, takla atıp yerine iner, asker selamı verir. Web ekseninde; motor kullanmaz.</summary>
    public static class FatihYolu
    {
        public const float Kos = 1.3f, Tak = .97f, Selam = 2.3f, Son = Kos + Tak + Selam, Uzak = 7f;
        public static readonly string[] Klip = { LobiKlipleri.Kos, "Takla", "Asker_Selami" };
        public static float Yum(float a, float b, float x) { x = Math.Min(1, Math.Max(0, (x - a) / (b - a))); return x * x * (3 - 2 * x); }
        public static int Faz(float t) => t < Kos ? 0 : t < Kos + Tak ? 1 : 2;
        /// <summary>t anındaki yer ve yön (radyan); x, z, yon: varılacak duruş.</summary>
        public static void Yer(float t, float x, float z, float yon, out float px, out float pz, out float y)
        {
            float s = x < -.2f ? -1 : x > .2f ? 1 : -.35f, bx = x + s * 2.6f, bz = z - Uzak, o = t < Kos ? t / Kos * .8f : .8f + .2f * Yum(0, Tak * .8f, t - Kos); px = bx + (x - bx) * o; pz = bz + (z - bz) * o; float git = (float)Math.Atan2(x - bx, z - bz); y = git + (yon - git) * Yum(Kos + Tak * .35f, Kos + Tak, t);
        }
    }

    /// <summary>Kimin girişi gösterilir: takıma yeni gelen Fatih (yeniden bağlanan ve ben girdiğimde orada olan hariç), bir de oturumda bir kez kendim. Motor kullanmaz.</summary>
    public sealed class FatihKurali
    {
        readonly System.Collections.Generic.Dictionary<string, double> _g = new System.Collections.Generic.Dictionary<string, double>(); string _oda = ""; double _odaT; bool _ben, _ilk;
        /// <summary>Takım listesi değişti. oda null: takımda değil.</summary>
        public void Liste(string oda, bool lider, int kademem, Predicate<string> var_, double an)
        {
            oda = oda ?? ""; if (oda != _oda) { bool ilk = oda.Length > 0 && !lider; _oda = oda; _odaT = an; _g.Clear(); if (ilk && kademem == 100 && _ilk) _ben = true; }
            var L = new System.Collections.Generic.List<string>(_g.Keys); foreach (var g in L) { double t = _g[g]; bool v = var_(g); if (!v && t == 0) _g[g] = an; else if (v && t != 0 && an - t < 8) _g[g] = 0; }
        }
        /// <summary>Takıma gelen kişinin karakteri kuruldu; girişi gösterilecekse true.</summary>
        public bool Geldi(string gid, int kademe, bool koptu, bool lider, double an) { bool v = _g.TryGetValue(gid, out double t) && (t == 0 || an - t < 8); _g[gid] = 0; return !v && kademe == 100 && !koptu && (lider || an - _odaT >= 2.5); }
        /// <summary>Kendi girişim: lobi boşken, oturumda bir kez ve başkasının odasına girince.</summary>
        public bool Kendim(int kademem, bool bos) { if (kademem != 100 || _ilk && !_ben || !bos) return false; _ilk = true; _ben = false; return true; }
    }
}
