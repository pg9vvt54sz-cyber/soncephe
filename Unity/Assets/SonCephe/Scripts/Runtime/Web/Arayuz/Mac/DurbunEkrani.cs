using SonCephe.Web.Hareket;
using SonCephe.Web.Surus;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Kurulu silahların ortak dürbün camı ve BÜYÜT düğmesi (web/nisan15.js ciz, #nz15, #nzB): yuvarlak karartma, artı, açı taksimatı, silahın balistiğine göre mesafe çizgileri, üstte yön şeridi.
    /// Değerleri silahlar yazar (Surus/Nisan15.cs).
    /// </summary>
    public sealed class DurbunEkrani : HudEkrani
    {
        public override int Kat => -10; const float D2 = Mathf.Deg2Rad; readonly Kalem K = new Kalem(); Dugum cam, yazi; bool var_, acik; (int, int, int, int, int) key = Yok; static readonly (int, int, int, int, int) Yok = (int.MinValue, 0, 0, 0, 0); readonly Dugum[] yat = new Dugum[20], dik = new Dugum[16], mes = new Dugum[10], serit = new Dugum[8]; static readonly Renk Koyu = "rgba(10,10,8,.92)", Acik = "rgba(240,226,186,.95)"; const string Hale = "0 0 3px rgba(244,232,200,.75)";
        Nisan15 N => D.nisan; bool Gor => N != null && N.Var && !H.MacBitti && !H.Izle && !H.Revirde && !H.Duzenleniyor && !H.HaritaAcik; bool CamAcik => Gor && N.Acik;

        public override Dugum Ciz()
        {
            var_ = Gor; acik = CamAcik; cam = yazi = null; key = Yok; var y = Yuzey(); if (!var_) return y; if (acik)
            {
                y.Ekle(cam = new Dugum().Dolu().Cizim(CamCiz)); for (int i = 0; i < yat.Length; i++) y.Ekle(yat[i] = No("#0a0a08", 40, 12, true)); for (int i = 0; i < dik.Length; i++) y.Ekle(dik[i] = No("#0a0a08", 30, 12, false)); for (int i = 0; i < mes.Length; i++) y.Ekle(mes[i] = No("#0a0a08", 50, 13, false).YGolge(Hale)); for (int i = 0; i < serit.Length; i++) y.Ekle(serit[i] = No(Acik, 40, 12, true));
            }
            y.Ekle(Kutu(H.Y.En - H.Y.GR - 128 - 60, H.Y.Boy - H.Y.GA - 122 - 60, 60, 60).Kose(30).Kenar(2, "rgba(255,236,190,.85)").Zemin("rgba(16,18,16,.62)").Ad("nzB").Ekle(Dugum.Yaz("BÜYÜT", 12, Tip.C6, "#f4e7c4").Tek().YOrta().Lh(14 / 12f).Mutlak(-19, -10, float.NaN, -10), yazi = Dugum.Yaz("", 21, Tip.C7, "#fff").Tek().YOrta().Lh(1).YGolge("0 1px 2px #000").Mutlak(17, 0, float.NaN, 0)).Tikla(() => { if (N != null) N.Sonraki(); })); return y;
        }
        static Dugum No(Renk r, float en, float boy, bool orta) { var d = Dugum.Yaz("", boy, Tip.C6, "#fff").Tek().Lh(1).Mutlak(0, float.NaN, float.NaN, 0).En(en); d.renk = r; if (orta) d.YOrta(); d.sonuk = true; return d; }
        static readonly string[] s_Yz = new string[1000]; static string Yz(float d) { int i = Mathf.RoundToInt(d * 10); string s = i >= 0 && i < s_Yz.Length ? s_Yz[i] : null; if (s != null) return s; s = (Mathf.Round(d * 10) / 10).ToString("0.#", Kit.Tr); if (i >= 0 && i < s_Yz.Length) s_Yz[i] = s; return s; }

        static void Yaz(Dugum[] L, ref int n, string s, float x, float y) { if (n >= L.Length) return; var d = L[n++]; d.YaziKoy(s); d.YerKoy(x, y); d.Gorun(true); } static void Kalan(Dugum[] L, int n) { for (; n < L.Length; n++) L[n].Gorun(false); }
        public override void Kare(float dt)
        {
            if (dt > 0 && (var_ != Gor || acik != CamAcik)) { Yenile(); return; } if (!var_) return; yazi.YaziKoy(N.Yazi); if (cam == null || !N.cizim) return; float W = H.Y.En, He = H.Y.Boy, f = (float)N.Fov, yon = (float)N.yon / D2, cp = (float)N.cp / D2, ee = (float)(N.e ?? 0) / D2; var k = (Mathf.RoundToInt(f * 100), Mathf.RoundToInt(yon * 10), Mathf.RoundToInt(cp * 20), Mathf.RoundToInt(ee * 20), N.tab != null ? N.tab.Length : 0); if (k == key) return; key = k; cam.CizimYenile(); /* yazı kurulmaz: dürbün açıkken kare başına bellek ayrılmaz */
            float X = W / 2, Y = He / 2, R = Mathf.Max(He * .62f, W * .40f), px = He / f; Nisan15.Adim(f, out double kc, out int or, out int yn); int n = 0; for (int i = or * yn; i * kc * px < R * .68; i += or * yn) { float d = (float)(i * kc); Yaz(yat, ref n, Yz(d), X - d * px - 20, Y + 16); Yaz(yat, ref n, Yz(d), X + d * px - 20, Y + 16); } Kalan(yat, n); n = 0; int m = 0;
            if (N.tab != null) { float son = -99; foreach (var t in N.tab) { if ((int)t[0] % 200 != 0) continue; float y = Y + MesafeY(t[1], px); if (y > Y + He * .40f || y < Y - He * .36f || Mathf.Abs(y - son) <= 13 || Mathf.Abs(y - Y) <= 9) continue; son = y; Yaz(mes, ref m, Sayilar.Al((int)t[0]), X + 20, y - 6.5f); } }
            else for (int i = or * yn; i * kc * px < He * .36; i += or * yn) { float d = (float)(i * kc); Yaz(dik, ref n, Yz(d), X + 16, Y - d * px - 6); Yaz(dik, ref n, Yz(d), X + 16, Y + d * px - 6); } Kalan(dik, n); Kalan(mes, m);
            float yb = SeritY(He), gen = Mathf.Min(150, R * .5f); n = 0; for (int i = Mathf.CeilToInt((yon - gen / 9) / 5) * 5; i <= yon + gen / 9; i += 5) if (Mathf.Abs(i - yon) * 9 < gen - 8) Yaz(serit, ref n, Sayilar.Al(((180 - i) % 360 + 360) % 360), X - (i - yon) * 9 - 20, yb); Kalan(serit, n);
        }
        static float SeritY(float He) => 74 / 414f * He < 60 ? He * .17f : 74; float MesafeY(double yuk, float px) => (float)((yuk - ((N.e ?? N.cp) - N.cp)) / D2) * px;

        void CamCiz(Dugum d, SekilAgi A, float px0)
        {
            if (N == null) return; float W = d.w, He = d.h, R = Mathf.Max(He * .62f, W * .40f), f = (float)N.Fov, px = He / f; K.Bas(A, W / 2, He / 2, 1, px0); const int S = 64; int i0 = A.nokta.Count; float en = Mathf.Sqrt(W * W + He * He); // karartma halkaları: R*.8 saydam, ortası yarı, R*1.06 siyah
            float[] r = { R * .8f, R * .943f, R * 1.06f, en }; Renk[] c = { "rgba(6,6,4,0)", "rgba(6,6,4,.55)", "rgba(4,4,3,.985)", "rgba(4,4,3,.985)" }; for (int j = 0; j <= S; j++) { float a = j * Mathf.PI * 2 / S, s = Mathf.Sin(a), k = Mathf.Cos(a); for (int q = 0; q < 4; q++) A.N(W / 2 + k * r[q], He / 2 + s * r[q], c[q]); } for (int j = 0; j < S; j++) for (int q = 0; q < 3; q++) { int a = i0 + j * 4 + q, b = a + 4; A.U(a, a + 1, b); A.U(a + 1, b + 1, b); }
            K.Dik(-W / 2, -He / 2, W, He, "rgba(70,52,24,.07)"); K.Dik(-.6f, -He / 2, 1.2f, He / 2 - 7, Koyu); K.Dik(-.6f, 7, 1.2f, He / 2 - 7, Koyu); K.Dik(-R, -.6f, R - 7, 1.2f, Koyu); K.Dik(7, -.6f, R - 7, 1.2f, Koyu); K.Dik(-1, -1, 2, 2, Koyu); K.Dik(-3, Mathf.Max(-He / 2, -R), 6, R * .3f, Koyu); K.Dik(-R, -3, R * .3f, 6, Koyu); K.Dik(R * .7f, -3, R * .3f, 6, Koyu);
            Nisan15.Adim(f, out double kc, out int or, out int yn); for (int i = 1; i * kc * px < R * .68; i++) { float x = (float)(i * kc) * px, u = i % or != 0 ? 5 : i % (or * yn) != 0 ? 9 : 14; K.Dik(-x - .6f, 0, 1.2f, u, Koyu); K.Dik(x - .6f, 0, 1.2f, u, Koyu); }
            // mesafe çizgileri: hedef, kendi uzaklığının çizgisine getirilince mermi ona varır
            if (N.tab != null) foreach (var t in N.tab) { float y = MesafeY(t[1], px); if (y > He * .40f || y < -He * .36f) continue; bool b = (int)t[0] % 200 == 0; float u = b ? 15 : 8, k = b ? 1.6f : 1.1f; K.Dik(-u, y - k / 2, 2 * u, k, Koyu); }
            else for (int i = 1; i * kc * px < He * .36; i++) { float y = (float)(i * kc) * px, u = i % or != 0 ? 4 : i % (or * yn) != 0 ? 7 : 12; K.Dik(-u, y - .6f, 2 * u, 1.2f, Koyu); K.Dik(-u, -y - .6f, 2 * u, 1.2f, Koyu); }
            float yb = SeritY(He) - He / 2, y0 = (float)N.yon / D2, gen = Mathf.Min(150, R * .5f); K.Dik(-gen, yb - 2, gen * 2, 32, "rgba(12,12,10,.42)"); for (int i = Mathf.CeilToInt(y0 - gen / 9); i <= y0 + gen / 9; i++) { float x = -(i - y0) * 9, u = i % 5 != 0 ? 7 : 13; K.Dik(x - .6f, yb + 28 - u, 1.2f, u, Acik); } K.Dik(-1, yb + 13, 2, 17, "#ff4a34");
        }
    }
}
