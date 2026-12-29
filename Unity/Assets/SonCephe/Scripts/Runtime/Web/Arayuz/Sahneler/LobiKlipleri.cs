namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>
    /// Lobideki karakterin klipleri: durum adı → Art/Web/Klip dosyası ve klibi. Denetleyiciyi kuran Editor kodu (LobiKurulumu) ile oynatan LobiKisi aynı listeyi okur. Motor kullanmaz.
    /// </summary>
    public static class LobiKlipleri
    {
        public const string Denetleyici = "Assets/SonCephe/Art/Web/Klip/WebLobi.controller", Adres = "Klip/WebLobi", Bekle = "Idle", Kos = "Kos";
        public static readonly string[][] Durumlar =
        {
            new[] { Bekle, "eski_temel", "Idle" }, new[] { Kos, "eski_hareket62", "B_Depar" }, new[] { "Takla", "eski_temel", "Takla" }, new[] { "Reload_Rifle", "eski_temel", "Reload_Rifle" }, new[] { "Fire_Rifle", "eski_temel", "Fire_Rifle" },
            new[] { "Asker_Selami", "eski_sosyal", "Asker_Selami" }, new[] { "El_Salla", "eski_sosyal", "El_Salla" }, new[] { "Zafer", "eski_sosyal", "Zafer" }, new[] { "Emote_Yes", "eski_sosyal", "Emote_Yes" }, new[] { "Emote_Dance", "eski_sosyal", "Emote_Dance" },
            new[] { "Dans_Tavuk", "eski_sosyal", "Dans_Tavuk" }, new[] { "Dans_Salsa", "eski_sosyal", "Dans_Salsa" }, new[] { "Perende", "eski_sosyal", "Perende" }, new[] { "Firavun_Selami", "eski_sosyal", "Firavun_Selami" }, new[] { "Mumya_Selami", "eski_sosyal", "Mumya_Selami" },
            new[] { "Lobby_FoldArms", "eski_sosyal", "Lobby_FoldArms" }, new[] { "Dans_Kelebek", "dans", "Dans_Kelebek" }
        };

        /// <summary>Hareket numarası → durum (web/jest.js JEST sırası); lobide yapılmayanlar null. sure 0: klibin kendi boyu.</summary>
        static readonly (string ad, float sure)[] Jestler = { ("Asker_Selami", 2.3f), ("El_Salla", 0), ("Zafer", 0), ("Emote_Yes", 0), ("Emote_Dance", 6), ("Dans_Tavuk", 0), ("Dans_Salsa", 0), ("Perende", 0), ("Firavun_Selami", 0), (null, 0), (null, 0), ("Mumya_Selami", 0), ("Dans_Kelebek", 0) };
        public const int Firavun = 8, Mumya = 11, KelebekDansi = 12;
        public static bool Jest(int no, out string ad, out float sure) { ad = null; sure = 0; if (no < 0 || no >= Jestler.Length) return false; ad = Jestler[no].ad; sure = Jestler[no].sure; return ad != null; }

        /// <summary>Karaktere dokununca yapılan hareketler ve süreleri (game.js buildLobby).</summary>
        public static readonly (string ad, float sure)[] Dokunus = { ("Reload_Rifle", 2.6f), ("Emote_Yes", 2.6f), ("Fire_Rifle", 1.2f), ("Lobby_FoldArms", 3.5f), ("Emote_Dance", 4f) };
        /// <summary>Silahın ele alınmış kaldığı klipler; ötekilerde sırta gider (iki el gerekir).</summary>
        public static bool SilahElde(string ad) => ad == Bekle || ad == "Reload_Rifle" || ad == "Fire_Rifle";
        /// <summary>Şahsa özel durumlar: yalnız bu kostümde oynar.</summary>
        public static bool Uygun(int no, string kostum) => no == Firavun ? kostum == "firavun" : no != Mumya || kostum != null && kostum.StartsWith("mumya", System.StringComparison.Ordinal);
    }
}
