using System;
using UnityEngine;

namespace SonCephe.Web.Ag
{
    public sealed partial class Mac
    {
        /// <summary>Şimdiye kadar işlenen anlık görüntü sayısı.</summary>
        public long GelenGoruntu { get; private set; }
        /// <summary>Anlık görüntü işlendi.</summary>
        public event Action GoruntuGeldi;

        /// <summary>
        /// Anlık görüntü paketi (sunucu/mac.js anlik, web/mac.js ikili). [2, u32 saat, u8 kişi, u8 —, u8 araç], kişi başına 23, araç başına 10 bayt; sonda 0x51 ile hava araçları ve kuleler.
        /// </summary>
        void Ikili(byte[] b, int uz, double simdi)
        {
            if (uz < 8 || b[0] != 2 || Durum != MacDurumu.Oyunda) return;
            GelenGoruntu++;
            double t = MacPaket.U32(b, 1);
            int n = b[5], nz = b[6], na = b[7], q = 8;
            if (uz < q + n * 23 + nz * 9 + na * 10) return;
            for (int k = 0; k < n; k++, q += 23) KisiOku(b, q, t, simdi);
            q += nz * 9;
            for (int k = 0; k < na; k++, q += 10)
            {
                var a = Arac(b[q]);
                if (a == null) continue;
                double x = MacPaket.S20(b, q + 1, b[q + 9] & 15), z = MacPaket.S20(b, q + 3, b[q + 9] >> 4), r = MacPaket.Aci(b, q + 5);
                a.Hiz = MacPaket.S8(b, q + 7) / 4f;
                SurucuYaz(a, b[q + 8]);
                a.SonPaket = simdi;
                a.Konum = MacCevir.Yer(x, a.Konum.y, z);
                a.Yon = MacCevir.Aci(r);
                a.YerKaydi(t, x, 0, z, r, simdi);
            }
            if (q + 1 < uz && b[q] == 0x51) HavaOku(b, q + 1, uz, t, simdi);
            GoruntuGeldi?.Invoke();
        }

        static void SurucuYaz(MacAraci a, int no) { if (no == 255) no = -1; if (a.Surucu == no) return; a.Surucu = no; a.SurucuDegisti(); }

        void KisiOku(byte[] b, int q, double t, double simdi)
        {
            int i = b[q];
            if (i == Ben) return;
            var d = anlik[i];
            if (d == null) { anlik[i] = d = new AgKisi { No = i }; gorunen.Add(d); }
            int f = b[q + 2], f3 = b[q + 3], h = b[q + 22], s20 = b[q + 20], k21 = b[q + 21];
            int once = d.YerVar ? (int)d.Yer : -1;
            double yas = b[q + 1] * 4, zaman = t - yas; bool oncekiSag = d.Sag;
            d.Sag = (f & 1) != 0; d.Yarali = (f & 2) != 0; d.Lamba = (f & 4) != 0; d.Nisan = (f & 8) != 0; d.Parasut = (f & 16) != 0; d.GeceGorusu = (f & 32) != 0; d.Kaldirildi = (f & 64) != 0; d.Susturucu = (f & 128) != 0;
            d.SilahSirtta = (s20 & 1) != 0; d.Durbun = s20 >> 1 & 15; d.BicakElde = (s20 & 32) != 0; d.YumrukModu = (s20 & 64) != 0; d.BombaElde = (s20 & 128) != 0;
            d.Yer = (MacYeri)(f3 & 3); d.Durus = f3 >> 2;
            double x = MacPaket.S20(b, q + 4, h & 15), z = MacPaket.S20(b, q + 8, h >> 4), y = MacPaket.S16(b, q + 6) / 20.0, r = MacPaket.Aci(b, q + 10);
            d.Konum = MacCevir.Yer(x, y, z);
            d.Yon = MacCevir.Aci(r);
            d.Egim = MacCevir.Egim(MacPaket.S8(b, q + 12) / 80.0);
            d.Klip = b[q + 13];
            d.BacakYonu = MacCevir.Aci(MacPaket.S8(b, q + 14) / 70.0);
            d.Silah = b[q + 15]; d.AtisSayaci = b[q + 16]; d.Sarjor = b[q + 17] / 255f; d.BosSarjor = (b[q + 17] & 1) != 0; d.Can = b[q + 18];
            d.Arac = b[q + 19] == 255 ? -1 : b[q + 19];
            d.Koltuk = k21 & 63;
            int e = k21 >> 6;
            d.Egilme = e == 1 ? 1 : e == 2 ? -1 : 0;
            d.SonPaket = simdi;
            if (once == 0 && d.Yer != MacYeri.Bekleme) { d.Ara.Sifirla(); d.YerVar = false; } // uçağa binince yol sıfırdan başlar
            if (!oncekiSag && d.Sag && d.YerVar) { d.Ara.Sifirla(); d.YerVar = false; } // yeniden doğdu: eski yerinden kayarak gelmesin
            if (d.Sag || !d.YerVar) d.Ara.Ekle(zaman, x, y, z, r, simdi);
            d.YerVar = true;
            if (d.Sag && d.Arac >= 0 && d.Koltuk == 0) { var a = Arac(d.Arac); if (a != null && a.Surucu == i) a.SurucuKaydi(t, yas, x, z, r - Math.PI, simdi); }
        }

        void HavaOku(byte[] b, int q, int uz, double t, double simdi)
        {
            int n = b[q++];
            for (int k = 0; k < n; k++)
            {
                if (q + 2 > uz) return;
                var a = Arac(b[q]);
                bool hava = b[q + 1] == 1;
                int boy = (hava ? 22 : 2) + 3;
                if (q + boy > uz) return;
                if (hava)
                {
                    double x = MacPaket.F32(b, q + 2), y = MacPaket.F32(b, q + 6), z = MacPaket.F32(b, q + 10), r = MacPaket.Aci(b, q + 14);
                    if (a != null && a.Hava)
                    {
                        a.Konum = MacCevir.Yer(x, y, z);
                        a.Yon = MacCevir.Aci(r);
                        a.Egim = MacCevir.Egim(MacPaket.S8(b, q + 16) / 80.0);
                        a.Yatis = MacCevir.Aci(MacPaket.S8(b, q + 17) / 80.0);
                        a.Hiz = MacPaket.S16(b, q + 18) / 50f;
                        SurucuYaz(a, b[q + 20]);
                        a.Rotor = b[q + 21] / 255f;
                        a.SonPaket = simdi;
                        a.YerKaydi(t, x, y, z, r, simdi);
                    }
                    q += 22;
                }
                else q += 2;
                if (a != null) { a.KuleVar = true; a.KuleYonu = MacCevir.Aci(MacPaket.Aci(b, q)); a.KuleEgim = MacCevir.Egim(MacPaket.S8(b, q + 2) / 80.0); }
                q += 3;
            }
        }
    }
}
