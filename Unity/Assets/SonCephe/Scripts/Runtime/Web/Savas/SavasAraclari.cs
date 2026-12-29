using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Çatışmanın araçlara sordukları; sürüş tarafı SavasAraclari.Aktif'e yazar. Yokken araç vurulmaz ve füze araca kilitlenmez.
    /// </summary>
    public interface ISavasAraclari
    {
        /// <summary>Araç sayısı; numaralar 0…Sayi−1 ve sunucudakiyle aynıdır.</summary>
        int Sayi { get; }
        /// <summary>Aracın yeri (tabanı). Bozuk ya da yoksa false.</summary>
        bool Yer(int arac, out Vector3 yer);
        /// <summary>Aracın içinde düşman var mı (kilit yalnız dolu düşman aracına kurulur); çevrim dışında her araç true.</summary>
        bool DusmanVar(int arac);
        /// <summary>Mermi araca değiyor mu. haric: atanın kendi aracı (−1 yok). lastik: vurulan lastik (−1 gövde).</summary>
        bool Isin(Vector3 o, Vector3 yon, float enCok, int haric, out float t, out int arac, out int lastik);
        /// <summary>Çevrim dışı hasar; çevrim içinde sunucu uygular.</summary>
        void Vuruldu(int arac, float hasar, Vector3 yon, int lastik);
    }

    public static class SavasAraclari
    {
        public static ISavasAraclari Aktif;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { Aktif = null; }
        public static bool Isin(Vector3 o, Vector3 yon, float enCok, int haric, out float t, out int arac, out int lastik) { t = 0f; arac = lastik = -1; return Aktif != null && Aktif.Isin(o, yon, enCok, haric, out t, out arac, out lastik); }
        /// <summary>Füzenin gittiği orta nokta (fuzeatar52.js hedefYer: tabandan 1,2 m yukarı).</summary>
        public static bool Orta(int arac, out Vector3 v) { v = default; if (Aktif == null || arac < 0 || arac >= Aktif.Sayi || !Aktif.Yer(arac, out v)) return false; v.y += 1.2f; return true; }
    }
}
