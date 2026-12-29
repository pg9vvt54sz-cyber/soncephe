using System;

namespace SonCephe.Web.Performans
{
    /// <summary>Uzak karakterin animasyon sıklığı (saf; karlod.js animAra). Ölçüt uzaklık değil ekrandaki piksel boyudur: dürbünle bakınca akıcılık kendiliğinden gelir.</summary>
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
    }
}
