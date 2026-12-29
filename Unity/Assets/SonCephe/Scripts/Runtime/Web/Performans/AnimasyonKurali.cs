using System;

namespace SonCephe.Web.Performans
{
    /// <summary>Uzak karakterin animasyon sıklığı ve harita ayrıntı uzaklığı (saf; karlod.js animAra, kalite.js mesafeOrani). Ölçüt uzaklık değil ekrandaki piksel boyudur: dürbünle bakınca akıcılık kendiliğinden gelir.</summary>
    public static class AnimasyonKurali
    {
        /// <summary>Kişinin ekrandaki boyu. ekranBoyu web'deki gibi ölçek uygulanmamış noktadır (telefonda yaklaşık 390-430), buyut: dürbün büyütmesi.</summary>
        public static float PikselBoy(float uzaklik, float ekranBoyu, float dikeyAci, float buyut, float boy = 1.8f) =>
            boy * (float)(ekranBoyu / (2 * Math.Tan(dikeyAci * Math.PI / 360))) * Math.Min(3f, Math.Max(1f, buyut * .75f)) / Math.Max(.5f, uzaklik);

        /// <summary>İki animasyon adımı arasındaki süre (sn); 0: her karede. yuk: 0-2 (kalite basamağı).</summary>
        public static float Aralik(float boy, bool gorunur, float uzaklik, int yuk)
        {
            if (!gorunur) return uzaklik < 12 ? 1f / 20 : uzaklik < 60 ? (1 + yuk) / 20f : .3f + yuk * .1f;
            if (boy > 45) return 0;
            float ara = boy > 24 ? 1f / 32 : boy > 12 ? 1f / 22 : boy > 6 ? 1f / 14 : 1f / 9;
            return uzaklik < 20 ? ara : ara * (1 + yuk * .2f);
        }

        // duzey.js DUZEY.uzak ve kalite.js DETAY
        static readonly float[] s_Uzak = { .75f, .88f, 1f, 1f, 1f, 1f }, s_Detay = { 1f, .85f, .64f };

        /// <summary>Harita ayrıntı uzaklığı çarpanı (kalite.js mesafeOrani). yuk: 0-2, isi: 0 yok, 1 ılık, 2 ciddi.</summary>
        public static float MesafeOrani(int duzey, int yuk, int isi) =>
            Math.Max(.55f, s_Uzak[Math.Max(0, Math.Min(5, duzey))] * Math.Min(s_Detay[Math.Max(0, Math.Min(2, yuk))], isi >= 2 ? .72f : isi == 1 ? .9f : 1f));
    }
}
