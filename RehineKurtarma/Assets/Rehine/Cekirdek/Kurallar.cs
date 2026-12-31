namespace Rehine
{
    public enum Tur : byte { Asker, Terorist, Rehine }
    public enum Durus : byte { Ayakta, Egik, Yatik }
    public enum Hal : byte { Saglam, Yarali, Olu, Bagli, Kurtuldu, Iniste, Aracta }
    public enum BombaTur : byte { El, Sis, Molotof }
    public enum SilahNo : byte { Tufek, Tabanca, Bicak }

    [System.Flags]
    public enum Tus : ushort
    {
        Kos = 1, Egil = 2, Yat = 4, Zipla = 8, SolaEgil = 16, SagaEgil = 32, Ates = 64, Nisan = 128,
        Sarjor = 256, Etkiles = 512, Iyiles = 1024, Bomba = 2048, TekAtis = 4096, Bin = 8192
    }

    public sealed class Silah
    {
        public string ad; public int sarjor, yedek; public float hasar, aralik, dolum, yayilma, nisanYayilma, tepme, menzil; public bool oto;
        public static readonly Silah[] Liste =
        {
            new Silah { ad = "Tüfek", sarjor = 30, yedek = 150, hasar = 34, aralik = .085f, dolum = 2.1f, yayilma = 1.7f, nisanYayilma = .28f, tepme = .55f, menzil = 220, oto = true },
            new Silah { ad = "Tabanca", sarjor = 15, yedek = 60, hasar = 29, aralik = .16f, dolum = 1.6f, yayilma = 1.9f, nisanYayilma = .5f, tepme = .9f, menzil = 90 },
            new Silah { ad = "Bıçak", hasar = 75, aralik = .6f, menzil = 1.9f },
        };
    }

    public static class Kural
    {
        public const int SURUM = 1, KAPI = 7777, ENCOK_OYUNCU = 5, REHINE = 3, CAN_HAKKI = 3, TERORIST = 60, SOKAKTA = 4;
        public const float DT = 1f / 30f, KURTARMA_YARI = 9f, MAC_SURESI = 20 * 60, COZME = 3f, KALDIRMA = 4f, KANAMA = 45f, DOGUS = 5f, IYILES = 3.2f;
        /// <summary>Oyun gece başlar; onuncu dakikada kendiliğinden ağarır.</summary>
        public const float GECE = 10 * 60, AGARMA = 40;
        public static float Gunduz(float sure) => Mat.Kis((sure - GECE) / AGARMA, 0, 1);
        public const float SIS_SURE = 18, SIS_YARI = 4.4f, ALEV_SURE = 9, ALEV_YARI = 2.9f, PATLAMA_YARI = 7.5f;
        public static readonly V3 BASLANGIC = new V3(0, 0, -106);
        public static float Boy(Durus d) => d == Durus.Ayakta ? 1.80f : d == Durus.Egik ? 1.20f : .55f;
        public static float Goz(Durus d) => d == Durus.Ayakta ? 1.63f : d == Durus.Egik ? 1.02f : .34f;
    }
}
