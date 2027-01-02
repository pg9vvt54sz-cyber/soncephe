namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Animator'ın durum, parametre ve katman adları. Denetleyiciyi kuran Editor kodu ile onu süren HareketAnimator aynı listeyi okur; klip "aile|ad" (Art/Web/Klip/aile.glb içindeki ad).
    /// Geçişler denetleyicide değil HareketAnimator'dadır (CrossFade): duruş joystickle ya da deparla kendiliğinden değişemez.
    /// </summary>
    public static class HareketAdlari
    {
        public const string Denetleyici = "Assets/SonCephe/Art/Web/Klip/WebHareket.controller", Maske = "Assets/SonCephe/Animation/Web/UstGovde.mask", Adres = "Klip/WebHareket";
        public const int Govde = 0, Silah = 1, Eylem = 2;

        // parametreler (hepsi ondalık)
        public const string Sag = "sag", Ileri = "ileri", Hiz = "hiz", Com = "com", Evre = "evre", Nisan = "nisan", YatT = "yatT", KalkT = "kalkT", ZipT = "zipT", ZipK = "zipK", ZipX = "zipX", ZipY = "zipY", InisT = "inisT", TirT = "tirT", MerT = "merT", DonT = "donT", YuzT = "yuzT", YuzGit = "yuzGit", YuzDal = "yuzDal", YuzDik = "yuzDik", HavaX = "havaX", HavaY = "havaY", SilT = "silT", EylemT = "eylemT", YarT = "yarT";
        public static readonly string[] Parametreler = { Sag, Ileri, Hiz, Com, Evre, Nisan, YatT, KalkT, ZipT, ZipK, ZipX, ZipY, InisT, TirT, MerT, DonT, YuzT, YuzGit, YuzDal, YuzDik, HavaX, HavaY, SilT, EylemT, YarT };

        // gövde katmanının ağaçları
        public const string Yer = "Yer", Surun = "Surun", ZipCokus = "ZipCokus", ZipUcus = "ZipUcus", Dusme = "Dusme", Yuzme = "Yuzme", Dusus = "Dusus", Parasut = "Parasut", Merdiven = "Merdiven", Yarali = "Yarali", Bos = "Bos";

        /// <summary>Tek klipli durumlar, zamanını parametreden alanlar: { parametre, aile, klip… }. Durum adı klibin adıdır.</summary>
        public static readonly string[][] Zamanli =
        {
            new[] { YatT, "yat", "YatDik", "YatCom" },
            new[] { KalkT, "yat", "KalkDik", "KalkCom" },
            new[] { ZipK, "zip", "Yuru_S_K", "Yuru_L_K", "Kos_S_K", "Kos_L_K", "Depar_S_K", "Depar_L_K" },
            new[] { ZipT, "zip", "Yuru_S_U", "Yuru_L_U", "Kos_S_U", "Kos_L_U", "Depar_S_U", "Depar_L_U" },
            new[] { InisT, "zip", "In_Normal", "In_Sert", "In_Hafif", "In_Yuru_S", "In_Yuru_L", "In_Kos_S", "In_Kos_L", "In_Depar_S", "In_Depar_L" },
            new[] { TirT, "tir", "Engel_Dur", "Engel_Yuru_S", "Engel_Yuru_L", "Engel_Kos_S", "Engel_Kos_L", "Engel_KosYuksek", "Pencere_Dur", "Pencere_Kos", "Tir_Alcak_Dur", "Tir_Alcak_Kos", "Tir_Orta_Dur", "Tir_Orta_Kos", "Tir_Yuksek_Dur", "Tir_Yuksek_Kos", "Duvar_Dur", "Duvar_Kos" },
            new[] { DonT, "ali", "DonS45", "DonS90", "DonS135", "DonS180", "DonL45", "DonL90", "DonL135", "DonL180" },
            new[] { DonT, "comel", "ComDonS45", "ComDonS90", "ComDonS135", "ComDonL45", "ComDonL90", "ComDonL135" },
            new[] { YarT, "el", "Bayil", "Yarali_Kalk" },
            new[] { EylemT, "el", "Bomba_Tut", "Bomba_Ac", "Bomba_Ger", "Bomba_At", "Kaldir", "Al", "Al_Sol", "Al_Silah", "Sandik_Ac", "Sandik_Sec", "Sandik_Koy" } // TamGovde: dururken bacaklar da bu klipten
        };

        /// <summary>Kendi hızında oynayan tam gövde durumları: ölüm, sosyal hareketler, araç oturuşu, yaralı.</summary>
        public static readonly string[][] Serbest =
        {
            new[] { "olum", "Olum_Arka", "Olum_Diz", "Olum_Sag", "Olum_Sol", "Olum_Yat" },
            new[] { "dans", "Dans_Kelebek" },
            new[] { "hava", "Parasut_Acilis" },
            new[] { "eski_sosyal", "Asker_Selami", "El_Salla", "Zafer", "Emote_Yes", "Emote_Dance", "Dans_Tavuk", "Dans_Salsa", "Perende", "Firavun_Selami", "Mumya_Selami", "Icecek", "Interact", "Loot_Open", "Lobby_FoldArms", "Seat_Enter", "Seat_Exit" },
            new[] { "eski_temel", "Vehicle_Driver", "Takla", "Revive_Kneel" }
        };

        /// <summary>Üst gövde eylemleri (kol ve gövde maskesiyle): bomba, bıçak, yumruk, eşya, iyileşme, kask.</summary>
        public static readonly string[][] Eylemler =
        {
            new[] { "el", "Bomba_Tut", "Bomba_Ac", "Bomba_Ger", "Bomba_At", "Kaldir", "Al", "Al_Sol", "Al_Silah", "Sandik_Ac", "Sandik_Sec", "Sandik_Koy" },
            new[] { "eski_temel", "Knife_Attack", "Punch_Jab", "Punch_Cross", "Heal_Use" },
            new[] { "eski_anim51", "Kask_Tak", "Kask_Cikar" }
        };

        /// <summary>Denetleyicide olmayan bir ad istenirse kol boşa düşmesin diye eylem hiç başlatılmaz.</summary>
        public static bool EylemVar(string ad) { for (int i = 0; i < Eylemler.Length; i++) for (int j = 1; j < Eylemler[i].Length; j++) if (Eylemler[i][j] == ad) return true; return false; }

        /// <summary>Süresi boyunca kendi hızında yinelenen eylemlerin bir turu (sn, klip süresi); 0: verilen sürede bir kez oynar.</summary>
        public static float EylemTuru(string ad) => ad == "Heal_Use" ? 1.3333f : ad == "Sandik_Sec" ? 2.4f : ad == "Bomba_Tut" ? 3.8f : ad == "Bomba_Ger" ? 1.9f : 0f;

        /// <summary>Ayakta dururken bütün gövdeyle oynayan eylemler (çömelip alma, bomba atışı, diz çöküp kaldırma ve sandık). Yürürken yalnız belden yukarısı oynar.</summary>
        public static bool TamGovde(string ad) { var g = Zamanli[Zamanli.Length - 1]; for (int i = 2; i < g.Length; i++) if (g[i] == ad) return true; return false; }
        /// <summary>Yalnız durarak yapılan, dizin yerde olduğu işler: yürüyünce bırakılır.</summary>
        public static bool DizUstu(string ad) => ad == "Kaldir" || ad.StartsWith("Sandik_", System.StringComparison.Ordinal);

        /// <summary>İki el başka iştedir, silah sırta gider (web/kavrama.js SIRT): iyileşme, arkadaşını kaldırma, kask. Engelden atlarken silah elde kalır.</summary>
        public static bool IkiElli(string eylem) => eylem == "Heal_Use" || DizUstu(eylem) || eylem == "Kask_Tak" || eylem == "Kask_Cikar";
        public static bool IkiElliTirman(string kayit) => kayit != null && (kayit.StartsWith("Tir_", System.StringComparison.Ordinal) || kayit.StartsWith("Duvar_", System.StringComparison.Ordinal) || kayit.StartsWith("Pencere_", System.StringComparison.Ordinal));

        /// <summary>SilahSinifi sırasıyla klip aileleri: Klip/silah_*.glb.</summary>
        public static readonly string[] SilahAile = { "taarruz", "keskin", "smg", "hafif", "pompali", "agir", "fuze", "tabanca" };
        /// <summary>Zamanı silT'den gelen silah işleri: durum adı "aile_iş".</summary>
        public static readonly string[] SilahIs = { "Doldur", "Cek", "Koy", "Incele" };
        public const string SilahYat = "_Yer";
        /// <summary>Yerleşik sesli sosyal hareketlerin web'deki adları aynen korunur (ağdan gelen ad durum adıdır).</summary>
        public static bool Sosyal(string ad) { for (int i = 1; i < 4; i++) for (int j = 1; j < Serbest[i].Length; j++) if (Serbest[i][j] == ad && i != 2) return true; return false; }
    }
}
