using UnityEngine;

namespace SonCephe.Web.Karakter
{
    /// <summary>karlod.js ve kopek51.js: ölçüt uzaklık değil, karakterin ekrandaki piksel boyudur. Motor nesnesi kullanmaz.</summary>
    public static class KarakterLod
    {
        /// <summary>1 m'lik boyun 1 m uzakta kaç piksel olduğu. buyut: dürbün büyütmesi (ayrıntıyı yükseltir).</summary>
        public static float Olcek(float pikselYukseklik, float fovDerece, float buyut = 1f) =>
            pikselYukseklik / (2f * Mathf.Tan(fovDerece * Mathf.Deg2Rad / 2f)) * Mathf.Min(3f, Mathf.Max(1f, buyut * .75f));

        public static float PikselBoy(float olcek, float uzaklik, float boy = 1.8f) => boy * olcek / Mathf.Max(.5f, uzaklik);

        /// <summary>Yük varken küçük hedefler bir miktar sadeleşir; büyük ve yakın hedef hep tam ayrıntı.</summary>
        public static float YukBoy(float boy, int yuk) => boy >= 120f || yuk == 0 ? boy : boy * (yuk == 1 ? .88f : .74f);

        /// <summary>Pay, sınırda gidip gelmeyi (titremeyi) önler.</summary>
        public static int Sec(int s, float boy, float[] esik, float pay)
        {
            while (s < 3 && boy < esik[s]) s++;
            while (s > 0 && boy > esik[s - 1] * pay) s--;
            return s;
        }

        /// <summary>Köpek: 1 yakın, 2, 3 uzak (esik: kiyafet.json › lod.kopek).</summary>
        public static int KopekSec(int s, float boy, float[] e) => boy < (s > 1 ? e[0] : e[1]) ? boy < (s > 2 ? e[2] : e[3]) ? 3 : 2 : 1;

        /// <summary>Animasyonun yenilenme aralığı (sn); 0: her karede.</summary>
        public static float AnimAra(float boy, bool gorunur, float d, int yuk = 0)
        {
            if (!gorunur) return d < 12f ? 1f / 20f : d < 60f ? (1 + yuk) / 20f : .3f + yuk * .1f;
            if (boy > 45f) return 0f;
            float ara = boy > 24f ? 1f / 32f : boy > 12f ? 1f / 22f : boy > 6f ? 1f / 14f : 1f / 9f;
            return d < 20f ? ara : ara * (1f + yuk * .2f);
        }

        /// <summary>durbunNet: dürbünde uzak parlaması görünen yakınlığa göre kısılır.</summary>
        public static float KenarUzaklik(float buyut) => buyut > 1.6f ? Mathf.Pow(buyut / 1.6f, -1.45f) : 1f;
    }
}
