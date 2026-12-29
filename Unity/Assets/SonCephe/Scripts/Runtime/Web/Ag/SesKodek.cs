using System;
using System.Collections.Generic;

namespace SonCephe.Web.Ag
{
    /// <summary>16 kHz tek kanal IMA-ADPCM (web/ses.js kodla, coz): 640 örnek → 324 bayt. Bayt bayt aynı sonucu verir.</summary>
    public sealed class SesKodek
    {
        public const int Hz = 16000, Parca = 640, PaketBoyu = 4 + Parca / 2;
        static readonly int[] Adim =
        {
            7, 8, 9, 10, 11, 12, 13, 14, 16, 17, 19, 21, 23, 25, 28, 31, 34, 37, 41, 45, 50, 55, 60, 66, 73, 80, 88, 97, 107, 118, 130, 143, 157, 173, 190, 209, 230, 253, 279, 307, 337, 371, 408, 449, 494, 544, 598, 658, 724, 796, 876, 963,
            1060, 1166, 1282, 1411, 1552, 1707, 1878, 2066, 2272, 2499, 2749, 3024, 3327, 3660, 4026, 4428, 4871, 5358, 5894, 6484, 7132, 7845, 8630, 9493, 10442, 11487, 12635, 13899, 15289, 16818, 18500, 20350, 22385, 24623, 27086, 29794, 32767
        };
        static readonly int[] Idx = { -1, -1, -1, -1, 2, 4, 6, 8 };

        int p, i, sus;

        static int Kis(int v, int a, int b) => v < a ? a : v > b ? b : v;
        static void Ilerle(ref int p, ref int i, int k)
        {
            int s = Adim[i], f = s >> 3;
            if ((k & 4) != 0) f += s;
            if ((k & 2) != 0) f += s >> 1;
            if ((k & 1) != 0) f += s >> 2;
            p = Kis(p + ((k & 8) != 0 ? -f : f), -32768, 32767);
            i = Kis(i + Idx[k & 7], 0, 88);
        }

        /// <summary>Konuşma algılama: ses eşiği aşılınca 12 parça (480 ms) daha gönderilir (web/ses.js parca).</summary>
        /// <returns>true: parça gönderilmeli.</returns>
        public bool Konusuyor(float[] f, int bas)
        {
            double e = 0;
            for (int n = 0; n < Parca; n++) { double v = f[bas + n]; e += v * v; }
            sus = Math.Sqrt(e / Parca) > .008 ? 12 : sus - 1;
            if (sus > 0) return true;
            p = i = 0;
            return false;
        }

        /// <param name="o">En az <see cref="PaketBoyu"/> bayt yer.</param>
        public void Kodla(float[] f, int bas, byte[] o, int obas)
        {
            o[obas] = (byte)p; o[obas + 1] = (byte)(p >> 8); o[obas + 2] = (byte)i; o[obas + 3] = 1;
            for (int n = 0; n < Parca; n++)
            {
                int h = Kis((int)AgArac.Yuvarla(AgArac.Kistir(f[bas + n], -2, 2) * 32767), -32768, 32767), e = h - p, k = 0;
                if (e < 0) { k = 8; e = -e; }
                int s = Adim[i];
                if (e >= s) { k |= 4; e -= s; }
                s >>= 1;
                if (e >= s) { k |= 2; e -= s; }
                s >>= 1;
                if (e >= s) k |= 1;
                Ilerle(ref p, ref i, k);
                int y = obas + 4 + (n >> 1);
                if ((n & 1) != 0) o[y] |= (byte)(k << 4); else o[y] = (byte)k;
            }
        }

        public static bool Gecerli(byte[] b, int bas, int n) => n >= 20 && n <= 1000 && b[bas + 3] == 1;

        /// <returns>Çözülen örnek sayısı.</returns>
        public static int Coz(byte[] b, int bas, int n, float[] o)
        {
            int p = (short)(b[bas] | b[bas + 1] << 8), i = Kis(b[bas + 2], 0, 88), en = Math.Min((n - 4) * 2, o.Length);
            for (int k = 0; k < en; k++)
            {
                int c = b[bas + 4 + (k >> 1)];
                Ilerle(ref p, ref i, (k & 1) != 0 ? c >> 4 : c & 15);
                o[k] = p / 32768f;
            }
            return en;
        }
    }

    /// <summary>
    /// Bir konuşmacının çalma kuyruğu: 100 ms ön bekleme, 600 ms'den fazla biriken parça atılır (web/ses.js gelen).
    /// Yazan ağ, okuyan ses iş parçacığıdır.
    /// </summary>
    public sealed class SesKuyrugu
    {
        const int On = SesKodek.Hz / 10, En = SesKodek.Hz * 6 / 10;
        readonly float[] h = new float[SesKodek.Hz];
        readonly object kilit = new object();
        int oku, dolu;
        bool caliyor;
        /// <summary>Son parçanın varış anı (AgSaat.Ms).</summary>
        public double SonMs { get; private set; } = double.MinValue;

        public void Ekle(float[] f, int n, double ms)
        {
            lock (kilit)
            {
                SonMs = ms;
                if (dolu + n > En + SesKodek.Parca) return;
                for (int k = 0; k < n; k++) h[(oku + dolu + k) % h.Length] = f[k];
                dolu += n;
                if (dolu >= On) caliyor = true;
            }
        }

        /// <summary>Sıradaki örnekler; kuyruk boşsa sessizlik.</summary>
        public void Oku(float[] o, int n, float duzey)
        {
            lock (kilit)
            {
                int k = 0;
                if (caliyor) for (; k < n && dolu > 0; k++, dolu--) { o[k] = h[oku] * duzey; oku = (oku + 1) % h.Length; }
                for (; k < n; k++) o[k] = 0;
                if (dolu == 0) caliyor = false; // boşaldı: yeniden 100 ms birikene kadar beklenir
            }
        }
    }

    /// <summary>Ses paketlerinin hattaki biçimi: giden [1] + paket, gelen [1] + 9 harf oyuncu numarası + paket.</summary>
    public static class SesPaketi
    {
        public static bool Coz(byte[] b, int n, Dictionary<uint, string> adlar, out string gid, out int bas)
        {
            gid = null; bas = 10;
            if (n < 14 || b[0] != 1) return false;
            uint no = 0;
            for (int k = 1; k < 10; k++) { int c = b[k] - '0'; if (c < 0 || c > 9) return false; no = no * 10 + (uint)c; }
            if (!adlar.TryGetValue(no, out gid)) adlar[no] = gid = no.ToString("D9"); // konuşan başına tek metin
            return true;
        }
    }
}
