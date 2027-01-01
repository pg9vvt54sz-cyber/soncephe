// Unity/Tools/Aktarim/is_hud.mjs üretir; elle değiştirilmez.
namespace SonCephe.Web.Hareket
{
    /// <summary>Düzenlenebilen bir arayüz ögesi: web kimliği, adı, varsayılan yeri (b: sol/üst, s: sağ/alt, o: orta kenarından px) ve boyu (px).</summary>
    public sealed class HudOge
    {
        public readonly string id, ad; public readonly char kx, ky; public readonly double x, y, en, boy; public readonly bool gizlenmez, oyunGosterir;
        public HudOge(string id, string ad, char kx, double x, char ky, double y, double en, double boy, bool gizlenmez, bool oyunGosterir) { this.id = id; this.ad = ad; this.kx = kx; this.x = x; this.ky = ky; this.y = y; this.en = en; this.boy = boy; this.gizlenmez = gizlenmez; this.oyunGosterir = oyunGosterir; }
    }

    public static class HudVeri
    {
        /// <summary>game.js ED_N, ED_KAL, ED_GOR; yerler oyunun kendi sayfasından ölçüldü.</summary>
        public static readonly HudOge[] Ogeler =
        {
            new HudOge("joy", "Joystick", 'b', 135, 's', 114, 124, 124, true, false),
            new HudOge("bFire", "Ateş", 's', 108, 's', 86, 76, 76, false, false),
            new HudOge("bFire2", "Sol ateş", 'b', 184, 's', 320, 58, 58, false, false),
            new HudOge("bAim", "Nişan", 's', 150, 's', 172, 74, 74, false, false),
            new HudOge("bDur", "Dürbün (Ambar)", 's', 174, 's', 240, 40, 40, false, false),
            new HudOge("zmK", "Yakınlaştırma", 'b', 242, 'o', 15.6, 44, 234, false, false),
            new HudOge("bReload", "Şarjör", 's', 178, 's', 80, 42, 42, false, false),
            new HudOge("bJump", "Zıpla", 's', 35, 's', 196, 44, 44, false, false),
            new HudOge("bCrouch", "Eğil", 's', 84, 's', 170, 44, 44, false, false),
            new HudOge("bProne", "Yat", 's', 35, 's', 142, 44, 44, false, false),
            new HudOge("bLeanL", "Sola eğil", 's', 210, 's', 196, 38, 38, false, false),
            new HudOge("bLeanR", "Sağa eğil", 's', 210, 's', 150, 38, 38, false, false),
            new HudOge("bKnife", "Bıçak", 's', 228, 's', 104, 36, 36, false, false),
            new HudOge("bKos", "Hızlı koş", 'b', 196, 's', 247, 46, 46, false, false),
            new HudOge("bJest", "Hareketler", 'o', -102, 's', 135, 34, 34, false, false),
            new HudOge("bUse", "Bin / İn", 'o', -115, 's', 223, 54, 54, false, false),
            new HudOge("bCam", "Kamera", 'b', 32, 's', 199, 40, 40, false, false),
            new HudOge("bGoz", "Göz (etrafa bak)", 's', 135, 'b', 135, 34, 34, false, false),
            new HudOge("bElD", "El dürbünü", 's', 175, 'b', 97, 34, 34, false, false),
            new HudOge("bBag", "Çanta", 's', 92, 's', 219, 38, 38, false, false),
            new HudOge("bSpk", "Hoparlör", 's', 135, 'b', 60, 30, 30, false, false),
            new HudOge("bMic", "Mikrofon", 's', 135, 'b', 97, 30, 30, false, false),
            new HudOge("sMed", "İlk yardım", 'o', -128, 's', 29, 38, 42, false, false),
            new HudOge("sNade", "Bomba", 'o', 128, 's', 29, 38, 42, false, false),
            new HudOge("s1", "1. silah", 'o', -62.5, 's', 46.5, 81, 43, true, false),
            new HudOge("s2", "2. silah", 'o', 21.5, 's', 46.5, 81, 43, true, false),
            new HudOge("s3", "Tabanca", 'o', 84, 's', 39.5, 38, 29, true, false),
            new HudOge("yazB", "Mesaj", 's', 211, 'b', 23, 30, 30, false, false),
            new HudOge("mm", "Mini harita", 's', 60, 'b', 60, 104, 104, true, false),
            new HudOge("pauseBtn", "Ayarlar", 's', 135, 'b', 23, 30, 30, true, false),
            new HudOge("bBil", "Bildir", 's', 173, 'b', 23, 30, 30, true, false),
            new HudOge("aGor", "Araç görünümü", 's', 173, 'b', 61, 30, 30, false, false),
            new HudOge("pick", "Yerdeki eşyalar", 's', 310, 'b', 70, 152, 60, true, true),
            new HudOge("bAct", "Kaldır (arkadaş)", 'o', 0, 's', 151, 62, 62, true, true),
            new HudOge("bChute", "Atla / Paraşüt", 's', 63, 's', 65, 74, 74, true, true),
            new HudOge("compass", "Pusula", 'o', 0, 'b', 18, 320.7, 30, false, false),
            new HudOge("bIsr", "İşaretle", 's', 35, 's', 240, 34, 34, false, false)
        };
    }
}
