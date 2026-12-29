using System;
using System.Collections.Generic;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Web'in yazı tipleri. B: Barlow, C: Barlow Condensed, O: Oswald; sayı kalınlıktır (5: 500, 6: 600, 7: 700).</summary>
    public enum Tip : byte { B5, B7, C6, C7, O5, O7 }

    /// <summary>Aynı biçimdeki yazı parçası. Boş bırakılan (0, null) değer düğümünkini alır.</summary>
    public struct Parca { public string yazi; public Renk renk; public bool renkli; public float boy; public Tip tip; public bool tipli; }

    /// <summary>Yerleşmiş bir satır parçası: düğümün sol üstünden x ve taban çizgisi (px).</summary>
    public struct SatirParca { public string yazi; public float x, taban, en, boy; public Tip tip; public Renk renk; public bool renkli; }

    /// <summary>Yazı ölçüsü ve satır kırma. Genişlikler yazı tipi dosyasından gelir; Unity de aynı genişliklerle dizer.</summary>
    public static class YaziOlcu
    {
        static readonly short[] Sira = Kur();   // harf → YaziVerisi.En sırası, -1: yok
        static short[] Kur()
        {
            var s = new short[8500]; for (int i = 0; i < s.Length; i++) s[i] = -1;
            short n = 0; var a = YaziVerisi.Aralik;
            for (int i = 0; i < a.Length; i += 2) for (int c = a[i]; c <= a[i + 1]; c++) { if (c < s.Length) s[c] = n; n++; }
            return s;
        }
        /// <summary>1 px yazıda harfin ilerlemesi. Yazı tipinde olmayan harf cihazın yazı tipinden gelir; eni kestirilir.</summary>
        public static float Harf(char c, Tip t)
        {
            if (c < Sira.Length && Sira[c] >= 0) { int e = YaziVerisi.En[(int)t][Sira[c]]; if (e > 0) return e * .001f; }
            if (c == '\u200b' || c == '\ufe0f' || c == '\u200d') return 0;
            return char.IsHighSurrogate(c) ? 1f : char.IsLowSurrogate(c) ? .2f : .6f;
        }
        public static float En(string s, Tip t, float boy, float ara = 0)
        {
            float w = 0; for (int i = 0; i < s.Length; i++) w += Harf(s[i], t) * boy + ara;
            return w;
        }
        public static float Ust(Tip t) => YaziVerisi.Ust[(int)t] * .001f;
        public static float Alt(Tip t) => YaziVerisi.Alt[(int)t] * .001f;

        static readonly List<(int p, int b, int s, float w, bool bosluk, bool satir)> Kelime = new List<(int, int, int, float, bool, bool)>();

        /// <summary>Tek satıra sığan yazı: parçalar bölünmeden konur, bellek ayrılmaz (maç sayaçları her değişmede buradan geçer).</summary>
        static bool TekDiz(Parca[] P, Tip tip, float boy, float satirYuk, float ara, float enCok, int hiza, List<SatirParca> satirlar, out float en)
        {
            float w = 0, ustB = 0, altB = 0; en = 0;
            for (int i = 0; i < P.Length; i++)
            {
                var s = P[i].yazi; if (string.IsNullOrEmpty(s)) continue; if (s.IndexOf('\n') >= 0 || s[s.Length - 1] == ' ' && i == P.Length - 1) return false;
                var t = P[i].tipli ? P[i].tip : tip; float b = P[i].boy > 0 ? P[i].boy : boy; w += En(s, t, b, ara); ustB = Math.Max(ustB, Ust(t) * b); altB = Math.Max(altB, Alt(t) * b);
            }
            if (w == 0 || w > enCok + .01f) return false; float x = float.IsInfinity(enCok) ? 0 : hiza == 1 ? (enCok - w) / 2 : hiza == 2 ? enCok - w : 0, taban = (satirYuk - ustB - altB) / 2 + ustB;
            for (int i = 0; i < P.Length; i++)
            {
                var s = P[i].yazi; if (string.IsNullOrEmpty(s)) continue; var t = P[i].tipli ? P[i].tip : tip; float b = P[i].boy > 0 ? P[i].boy : boy, e = En(s, t, b, ara);
                satirlar.Add(new SatirParca { yazi = s, x = x, en = e, taban = taban, boy = b, tip = t, renk = P[i].renk, renkli = P[i].renkli }); x += e;
            }
            en = (float)Math.Ceiling(w * 8 - .01f) / 8; return true;
        }

        /// <summary>Parçaları verilen ene sığdırır. satirlar null ise yalnız ölçer. tek: sarmaz, sığmayanı "…" ile keser.</summary>
        public static void Diz(Parca[] P, Tip tip, float boy, float satirYuk, float ara, float enCok, bool tek, int satirCok, int hiza, List<SatirParca> satirlar, out float en, out float yuk)
        {
            if (tek && satirlar != null && TekDiz(P, tip, boy, satirYuk, ara, enCok, hiza, satirlar, out en)) { yuk = satirYuk; return; }
            en = 0; yuk = 0; var K = Kelime; K.Clear();
            for (int p = 0; p < P.Length; p++)
            {
                var s = P[p].yazi; if (string.IsNullOrEmpty(s)) continue;
                var t = P[p].tipli ? P[p].tip : tip; float b = P[p].boy > 0 ? P[p].boy : boy; int i = 0;
                while (i < s.Length)
                {
                    if (s[i] == '\n') { K.Add((p, i, 0, 0, false, true)); i++; continue; }
                    int j = i; bool bs = s[i] == ' '; float w = 0;
                    while (j < s.Length && s[j] != '\n' && s[j] == ' ' == bs) { w += Harf(s[j], t) * b + ara; j++; if (!bs && s[j - 1] == '-' && j < s.Length) break; }
                    K.Add((p, i, j - i, w, bs, false)); i = j;
                }
            }
            float lh = satirYuk, sinir = enCok + .01f; int bas = 0, sat = 0;
            while (bas < K.Count || sat == 0)
            {
                float w = 0, son = 0; int k = bas, bit = bas; bool kir = false;
                if (tek) { for (; k < K.Count; k++) { w += K[k].w; if (!K[k].bosluk) { son = w; bit = k + 1; } } }
                else for (; k < K.Count; k++)
                    {
                        var q = K[k]; if (q.satir) { kir = true; break; }
                        if (!q.bosluk && w + q.w > sinir && bit > bas) break;
                        w += q.w; if (!q.bosluk) { son = w; bit = k + 1; }
                    }
                bool kes = tek && son > sinir, sonSatir = satirCok > 0 && sat + 1 == satirCok && !tek && Kalan(K, kir ? k + 1 : bit);
                if (satirlar != null)
                {
                    int ilk = satirlar.Count; float x = 0, nokta = kes || sonSatir ? En("…", tip, boy, ara) : 0; float cap = enCok - nokta; bool tasti = false;
                    for (int i = bas; i < bit && !tasti; i++)
                    {
                        var q = K[i]; if (q.satir) continue;
                        var pr = P[q.p]; var t = pr.tipli ? pr.tip : tip; float b = pr.boy > 0 ? pr.boy : boy; int n = q.s; float qw = q.w;
                        if ((kes || sonSatir) && x + qw > cap) { n = 0; qw = 0; while (n < q.s) { float h = Harf(pr.yazi[q.b + n], t) * b + ara; if (x + qw + h > cap) break; qw += h; n++; } tasti = true; }
                        string y = pr.yazi.Substring(q.b, n); if (tasti) { y += "…"; qw += nokta; }
                        int s0 = satirlar.Count - 1;
                        if (s0 >= ilk && satirlar[s0].renkli == pr.renkli && satirlar[s0].renk.Ayni(pr.renk) && satirlar[s0].tip == t && satirlar[s0].boy == b) { var e = satirlar[s0]; e.yazi += y; e.en += qw; satirlar[s0] = e; }
                        else satirlar.Add(new SatirParca { yazi = y, x = x, en = qw, boy = b, tip = t, renk = pr.renk, renkli = pr.renkli });
                        x += qw;
                    }
                    if (sonSatir && !tasti && satirlar.Count > ilk) { var e = satirlar[satirlar.Count - 1]; e.yazi += "…"; e.en += nokta; satirlar[satirlar.Count - 1] = e; x += nokta; }
                    float kay = float.IsInfinity(enCok) ? 0 : hiza == 1 ? (enCok - x) / 2 : hiza == 2 ? enCok - x : 0;
                    float ustB = 0, altB = 0; for (int i = ilk; i < satirlar.Count; i++) { ustB = Math.Max(ustB, Ust(satirlar[i].tip) * satirlar[i].boy); altB = Math.Max(altB, Alt(satirlar[i].tip) * satirlar[i].boy); }
                    float taban = yuk + (lh - ustB - altB) / 2 + ustB;
                    for (int i = ilk; i < satirlar.Count; i++) { var e = satirlar[i]; e.x += kay; e.taban = taban; satirlar[i] = e; }
                }
                en = Math.Max(en, kes ? enCok : son); yuk += lh; sat++;
                bas = kir ? k + 1 : bit; while (!kir && bas < K.Count && K[bas].bosluk) bas++;
                if (tek || satirCok > 0 && sat >= satirCok || bas >= K.Count) break;
            }
            en = (float)Math.Ceiling(en * 8 - .01f) / 8;
        }
        static bool Kalan(List<(int p, int b, int s, float w, bool bosluk, bool satir)> K, int i) { for (; i < K.Count; i++) if (!K[i].bosluk && !K[i].satir) return true; return false; }
    }
}
