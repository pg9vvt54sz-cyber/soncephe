namespace AliCharacter
{
    public enum AliGround { Concrete, Asphalt, Dirt, Grass, Metal, Wood, Rubble, Water }

    /// <summary>Bütün sesler. Adım ve çarpma sesleri AliGround sırasıyla gider.</summary>
    public enum AliSound
    {
        None,
        Step_Concrete, Step_Asphalt, Step_Dirt, Step_Grass, Step_Metal, Step_Wood, Step_Rubble, Step_Water,
        Crawl, Jump, Land, Land_Hard, Climb, Gear, Breath,
        Shot_AKM, Shot_M416, Shot_M16, Shot_Sniper, Shot_Shotgun, Shot_LMG, Shot_SMG, Shot_Pistol, Dry,
        Reload_Rifle, Reload_Sniper, Reload_Shell, Reload_LMG, Reload_Pistol, Bolt, Pump, Draw,
        Hit_Concrete, Hit_Dirt, Hit_Metal, Hit_Wood, Hit_Body, Knife, Throw, Grenade_Bounce, Explosion,
        Pickup, Heal, Splash, Stroke, Underwater,
        Chute_Open, Air_Wind, Plane, Engine, Engine_Start, Car_Door, Skid, Count
    }

    public readonly struct AliSoundInfo
    {
        public readonly string[] Files; public readonly float Volume, Range, Jitter; public readonly bool Loop;
        public AliSoundInfo(float volume, float range, float jitter, bool loop, params string[] files) { Volume = volume; Range = range; Jitter = jitter; Loop = loop; Files = files; }
    }

    /// <summary>Ses → dosya tablosu (Assets/AliCharacter/Audio). Kaynak ve lisanslar aynı klasördeki LISANS.md'de.</summary>
    public static class AliSoundTable
    {
        public static readonly AliSoundInfo[] All = Make();
        static AliSoundInfo[] Make()
        {
            var a = new AliSoundInfo[(int)AliSound.Count];
            void S(AliSound s, float v, float range, float jitter, params string[] f) => a[(int)s] = new AliSoundInfo(v, range, jitter, false, f);
            void L(AliSound s, float v, float range, string f) => a[(int)s] = new AliSoundInfo(v, range, 0f, true, f);
            string[] N(string n, int c) { var r = new string[c]; for (int i = 0; i < c; i++) r[i] = n + "_" + (i + 1); return r; }
            string[] M(string n, int c) { var r = N(n, c); r[0] = n; return r; }
            a[0] = new AliSoundInfo(0f, 1f, 0f, false);
            S(AliSound.Step_Concrete, 0.55f, 28f, 0.06f, N("ad_beton", 4)); S(AliSound.Step_Asphalt, 0.55f, 28f, 0.06f, N("ad_asfalt", 4)); S(AliSound.Step_Dirt, 0.55f, 26f, 0.06f, N("ad_toprak", 4)); S(AliSound.Step_Grass, 0.5f, 24f, 0.06f, N("ad_cimen", 4));
            S(AliSound.Step_Metal, 0.5f, 34f, 0.05f, N("ad_metal", 4)); S(AliSound.Step_Wood, 0.55f, 30f, 0.05f, N("ad_tahta", 4)); S(AliSound.Step_Rubble, 0.55f, 30f, 0.06f, N("ad_moloz", 4)); S(AliSound.Step_Water, 0.55f, 30f, 0.07f, N("ad_su", 4));
            S(AliSound.Crawl, 0.4f, 14f, 0.08f, N("surun", 2)); S(AliSound.Jump, 0.5f, 22f, 0.05f, "zipla"); S(AliSound.Land, 0.6f, 28f, 0.05f, "inis"); S(AliSound.Land_Hard, 0.8f, 36f, 0.04f, "inis_sert"); S(AliSound.Climb, 0.5f, 20f, 0.05f, "tirman"); S(AliSound.Gear, 0.35f, 14f, 0.06f, N("ekipman", 3)); S(AliSound.Breath, 0.35f, 8f, 0.03f, "nefes");
            S(AliSound.Shot_AKM, 1f, 320f, 0.03f, M("ates_akm", 3)); S(AliSound.Shot_M416, 1f, 320f, 0.03f, M("ates_m416", 3)); S(AliSound.Shot_M16, 1f, 320f, 0.03f, M("ates_m16", 3)); S(AliSound.Shot_Sniper, 1f, 450f, 0.02f, M("ates_m24", 2)); S(AliSound.Shot_Shotgun, 1f, 280f, 0.03f, M("ates_pompali", 2)); S(AliSound.Shot_LMG, 1f, 350f, 0.03f, M("ates_m249", 3)); S(AliSound.Shot_SMG, 0.95f, 240f, 0.03f, M("ates_uzi", 3)); S(AliSound.Shot_Pistol, 0.95f, 220f, 0.03f, M("ates_tabanca", 3)); S(AliSound.Dry, 0.6f, 10f, 0.03f, "bos_tetik");
            S(AliSound.Reload_Rifle, 0.7f, 18f, 0f, "sarjor_tufek"); S(AliSound.Reload_Sniper, 0.7f, 18f, 0f, "sarjor_keskin"); S(AliSound.Reload_Shell, 0.7f, 18f, 0.04f, "fisek_tak"); S(AliSound.Reload_LMG, 0.7f, 18f, 0f, "sarjor_makineli"); S(AliSound.Reload_Pistol, 0.7f, 16f, 0f, "sarjor_tabanca"); S(AliSound.Bolt, 0.65f, 18f, 0.02f, "surgu"); S(AliSound.Pump, 0.7f, 20f, 0.02f, "pompa"); S(AliSound.Draw, 0.55f, 14f, 0.04f, "silah_cek");
            S(AliSound.Hit_Concrete, 0.6f, 40f, 0.1f, "carpma_beton"); S(AliSound.Hit_Dirt, 0.6f, 36f, 0.1f, "carpma_toprak"); S(AliSound.Hit_Metal, 0.6f, 48f, 0.1f, "carpma_metal"); S(AliSound.Hit_Wood, 0.6f, 40f, 0.1f, "carpma_tahta"); S(AliSound.Hit_Body, 0.65f, 26f, 0.08f, "yumruk"); S(AliSound.Knife, 0.6f, 14f, 0.06f, "bicak"); S(AliSound.Throw, 0.5f, 14f, 0.06f, "yumruk_savur"); S(AliSound.Grenade_Bounce, 0.6f, 24f, 0.08f, "bomba_sekme"); S(AliSound.Explosion, 1f, 450f, 0.03f, "patlama");
            S(AliSound.Pickup, 0.6f, 12f, 0.04f, "esya_al"); S(AliSound.Heal, 0.6f, 12f, 0f, "iyiles"); S(AliSound.Splash, 0.8f, 40f, 0.05f, "su_sicrama"); S(AliSound.Stroke, 0.45f, 22f, 0.08f, N("su_kulac", 2)); L(AliSound.Underwater, 0.5f, 6f, "su_alti");
            S(AliSound.Chute_Open, 0.85f, 90f, 0f, "parasut_ac"); L(AliSound.Air_Wind, 0.7f, 10f, "parasut_ruzgar"); L(AliSound.Plane, 1f, 700f, "ucak_motor"); L(AliSound.Engine, 0.6f, 130f, "arac_motor_dizel"); S(AliSound.Engine_Start, 0.7f, 60f, 0f, "arac_mars"); S(AliSound.Car_Door, 0.7f, 26f, 0.04f, "arac_kapi"); S(AliSound.Skid, 0.6f, 80f, 0.05f, "fren");
            return a;
        }

        public static AliSound Step(AliGround g) => AliSound.Step_Concrete + (int)g;
        public static AliSound Impact(AliGround g) => g == AliGround.Metal ? AliSound.Hit_Metal : g == AliGround.Wood ? AliSound.Hit_Wood : g == AliGround.Dirt || g == AliGround.Grass || g == AliGround.Water ? AliSound.Hit_Dirt : AliSound.Hit_Concrete;
        /// <summary>Adımın yüksekliği: çömelik ve yavaş gidiş sessizdir.</summary>
        public static float StepVolume(Stance s, Gait g) => (s == Stance.Crouch ? 0.35f : 1f) * (g == Gait.Walk ? 0.45f : g == Gait.Sprint ? 1.15f : 0.85f);
    }
}
