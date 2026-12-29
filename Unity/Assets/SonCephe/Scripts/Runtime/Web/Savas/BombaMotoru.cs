using System;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>El bombasının uçuşu ve atış çizgisi (web/bombaat.js ucus + web/game.js updateNades). Çizgi ile gerçek bomba aynı adımı kullanır.</summary>
    public static class BombaMotoru
    {
        /// <summary>Web'de sis bombası 2,2 sn'de açılır (sis.js SIS.ac).</summary>
        public const float SisFitil = 2.2f;
        public static float Fitil(bool sis) => sis ? SisFitil : SilahVeri.Kural.bombaFitil;
        public static Vector3 IlkHiz(Vector3 yon) => yon * SilahVeri.Kural.bombaHiz + new Vector3(0f, SilahVeri.Kural.bombaYukari, 0f);

        /// <summary>Bir adım. 0: havada, 1: zemin ya da çatı, 2: duvar (n: duvarın yüzü; yer değişmez).</summary>
        public static int Ucus(ref Vector3 p, ref Vector3 v, float dt, ISavasDunyasi D, out Vector3 n)
        {
            n = Vector3.zero; var o = p; v.y -= SilahVeri.Kural.bombaYercekimi * dt; p += v * dt;
            float y = D.Zemin(p.x, p.z, Mathf.Max(o.y, p.y) - .1f) + .05f; if (p.y < y) { p.y = y; return 1; }
            var d = p - o; float l = d.magnitude; if (l < 1e-5f || !D.Isin(o, d / l, l, out var h)) return 0;
            if (h.normal.y > .7f) { p.y = h.nokta.y + .05f; return 1; }
            if (h.normal.y < -.7f) { p = o; n = Vector3.down; return 2; }
            p = o; n = new Vector3(h.normal.x, 0f, h.normal.z).normalized; return 2;
        }

        /// <summary>Gerçek bombanın karesi: 1/60 sn'lik alt adımlar, sekme ve sürtünme. Dönüş: bu karede duyulacak sekme oldu mu.</summary>
        public static bool Kare(ref Vector3 p, ref Vector3 v, float dt, ISavasDunyasi D)
        {
            bool ses = false; int k = Math.Max(1, (int)Math.Ceiling(dt * 60 - .01)); float q = dt / k;
            for (; k > 0; k--)
            {
                float vy = v.y; int c = Ucus(ref p, ref v, q, D, out var n);
                if (c == 1) { if (vy < -1.5f) ses = true; v.y = Mathf.Abs(v.y) * .38f; v.x *= .7f; v.z *= .7f; if (v.y < .4f) v.y = 0f; }
                else if (c == 2) { v -= n * (Vector3.Dot(v, n) * 1.45f); ses = true; }
            }
            return ses;
        }

        /// <summary>Atış çizgisi: en çok 300 adım. Y: noktalar (≥301 yer); n: değdiği yüzün yönü. Dönüş: nokta sayısı; degdi: 0 yok, 1 zemin, 2 duvar.</summary>
        public static int Cizgi(Vector3 yer, Vector3 yon, ISavasDunyasi D, Vector3[] Y, out int degdi, out Vector3 n)
        {
            var p = yer; var v = IlkHiz(yon); Y[0] = p; int s = 1; degdi = 0; n = Vector3.zero;
            for (int i = 0; i < 300 && degdi == 0 && s < Y.Length; i++) { degdi = Ucus(ref p, ref v, 1f / 60f, D, out n); Y[s++] = p; }
            return s;
        }

        /// <summary>Bombanın elden çıktığı yer: sağ omzun önü, duvara yakınken geride (web/game.js atisYeri). yaw: Unity y açısı (derece).</summary>
        public static Vector3 AtisYeri(Vector3 konum, float yaw, float goz, ISavasDunyasi D)
        {
            var r = Quaternion.Euler(0f, yaw, 0f); var o = konum + r * Vector3.right * .22f + Vector3.up * (goz + .08f); var f = r * Vector3.forward;
            float a = D.Isin(o, f, .6f, out var h) ? h.t : .6f; return o + f * Mathf.Clamp(a - .15f, 0f, .38f);
        }
    }

    public enum BombaHali { Yok, Tut, Ger, At }
    public enum BombaOlayi { Yok, Gerildi, Indirildi, AtisBasladi, ElindenCikti, YeniBomba, Bitti, Vazgecti }

    /// <summary>Bombanın eldeki durumu: elde, kol geride (nişan), atılıyor (web/game.js nade, updateNadeHand).</summary>
    public sealed class BombaEli
    {
        public BombaHali Hal { get; private set; }
        public bool Sis; public double T { get; private set; }
        /// <summary>Bomba bırakılınca dönülecek: silah mı, bıçak mı.</summary>
        public bool SilahVardi, BicakVardi;
        /// <summary>Düğmeye bomba ele alındıktan sonra yeniden basılmalı.</summary>
        bool _kilit, _cikti;
        public Vector3 Yon;
        public void Al(bool sis, bool silah, bool bicak) { Hal = BombaHali.Tut; Sis = sis; SilahVardi = silah; BicakVardi = bicak; _kilit = true; _cikti = false; T = 0; }
        public void Birak() { Hal = BombaHali.Yok; T = 0; _cikti = false; }
        /// <summary>Atış sürerken ateş edilemeyen süre.</summary>
        public double Mesgul => Hal == BombaHali.At ? Math.Max(.01, .9 - T) : 0;

        /// <summary>Her karede. adet: bu türden kalan (elinden çıkınca çağıran bir düşürür); nisan: nişan düğmesine basıldı (vazgeç).</summary>
        public BombaOlayi Kare(double dt, bool ates, bool nisan, bool tirmaniyor, Vector3 bakis, int adet)
        {
            if (Hal == BombaHali.Yok) return BombaOlayi.Yok;
            if (tirmaniyor && Hal != BombaHali.At) { if (Hal != BombaHali.Ger) return BombaOlayi.Yok; Hal = BombaHali.Tut; _kilit = true; return BombaOlayi.Indirildi; }
            bool yeni = false;
            if (Hal == BombaHali.Tut) { if (!ates) _kilit = false; else if (!_kilit) { Hal = BombaHali.Ger; yeni = true; } }
            if (Hal != BombaHali.At && nisan) { if (Hal == BombaHali.Ger) { Hal = BombaHali.Tut; _kilit = true; return BombaOlayi.Indirildi; } Birak(); return BombaOlayi.Vazgecti; }
            if (yeni) return BombaOlayi.Gerildi;
            if (Hal == BombaHali.Ger && !ates) { Hal = BombaHali.At; T = 0; Yon = bakis; _kilit = true; _cikti = false; return BombaOlayi.AtisBasladi; }
            if (Hal != BombaHali.At) return BombaOlayi.Yok;
            T += dt; if (!_cikti && T > CikisSn) { _cikti = true; return BombaOlayi.ElindenCikti; }
            if (T >= (adet > 0 ? .74 : .82)) { if (adet > 0) { Hal = BombaHali.Tut; T = 0; _cikti = false; _kilit = false; return BombaOlayi.YeniBomba; } Birak(); return BombaOlayi.Bitti; }
            return BombaOlayi.Yok;
        }
        /// <summary>
        /// Kol gerideyken bırakılan bombanın elden çıkış anı: kayıt .27 → .195 sn'ye 1,5 hızla geri gider, sonra .385'e 1,15 hızla gelir (bombaat.js K); en geç .4 sn.
        /// </summary>
        public const double CikisSn = (.27 - .195) / 1.5 + (.385 - .195) / 1.15;
        /// <summary>El hareketinin kaydındaki an (sn): atış hareketini çalan aynı eğriyi izler.</summary>
        public double KlipAni(double gerT) => Hal == BombaHali.At ? (T < .05 ? .27 - T * 1.5 : .195 + (T - .05) * 1.15) : Math.Min(.27, .1 + gerT * .75);
    }
}
