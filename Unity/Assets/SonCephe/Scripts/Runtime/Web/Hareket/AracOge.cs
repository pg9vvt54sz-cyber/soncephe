namespace SonCephe.Web.Hareket
{
    /// <summary>Düzenleyicide yeri, boyu ve saydamlığı ayarlanabilen araç düğmeleri (Ayarlar › Kontroller › ARAÇ BUTONLARI). Varsayılan yerler AracKontrol.Dugmeler ile aynıdır.</summary>
    public static class AracOge
    {
        public static readonly HudOge[] Ogeler =
        {
            new HudOge("aIleri", "İleri", 'b', 92, 's', 117, 60, 60, true, false),
            new HudOge("aGeri", "Geri", 'b', 92, 's', 45, 60, 60, true, false),
            new HudOge("aSol", "Sola dön", 's', 190, 's', 62, 64, 64, true, false),
            new HudOge("aSag", "Sağa dön", 's', 104, 's', 62, 64, 64, true, false),
            new HudOge("aFren", "Fren", 'b', 32, 's', 136, 46, 46, false, false),
            new HudOge("aTurbo", "Turbo", 'b', 92, 's', 197, 62, 62, false, false),
            new HudOge("aOto", "Otomatik", 's', 140, 's', 136, 46, 46, false, false),
            new HudOge("aKorna", "Korna", 's', 36, 's', 62, 46, 46, false, false),
            new HudOge("aIn", "İn", 's', 66, 's', 140, 46, 46, true, false),
            new HudOge("aKoltuk", "Koltuk", 'b', 187, 's', 30, 40, 40, false, false),
            new HudOge("aKam", "Kamera", 'b', 143, 's', 30, 40, 40, false, false)
        };
    }
}
