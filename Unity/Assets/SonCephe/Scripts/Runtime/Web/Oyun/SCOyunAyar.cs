namespace SonCephe.Web.Oyun
{
    /// <summary>Oyunun hangi sahne akışıyla paketleneceği tek yerden seçilir.</summary>
    public static class SCOyunAyar
    {
        /// <summary>true: paket yeni akışla (Web_Acilis → Web_Lobi → Web_Mac) açılır; eski Lobi ve Sahne_KarakterTest projede durur ama derleme listesine girmez. false: eski sahneler yine başta, yeniler listenin sonunda.</summary>
        public static bool YeniAkis => true;
        public const string Acilis = "Web_Acilis", Lobi = "Web_Lobi", Mac = "Web_Mac", Klasor = "Assets/SonCephe/Scenes/Web/";
        /// <summary>Derleme sırası: açılış hep ilk.</summary>
        public static readonly string[] Sahneler = { Klasor + Acilis + ".unity", Klasor + Lobi + ".unity", Klasor + Mac + ".unity" };
    }
}
