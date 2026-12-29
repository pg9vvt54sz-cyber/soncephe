using SonCephe.Web.Ag;
using SonCephe.Web.Karakter;

namespace SonCephe.Web.Oyun
{
    /// <summary>
    /// Maçtaki kişinin karakteri ve kıyafeti. Kurallar: web/arenaui.js forma (yalnız botlar takım formasıyla, kırmızılar bereyle), game.js botGiy, uniforma55.js (Çanakkale'de herkes üniformalı), kamu54.js.
    /// </summary>
    public struct KisiGiyimi { public string karakter; public KarakterEq eq; public GiyimDurum durum; }

    public static class MacGiyimi
    {
        /// <summary>Başkasının (oyuncu ya da bot) görünüşü.</summary>
        public static KisiGiyimi Baskasi(Mac m, int no, KarakterKatalog k)
        {
            var o = m.Kisi(no); var b = m.Baslangic; var g = new KisiGiyimi { karakter = "Can" }; bool bot = o == null || o.Bot;
            if (!bot) { g.karakter = k.KarTemiz(o.Karakter); g.eq = KarakterEq.Coz(o.Kusam, k); }
            if (b.Arena)
            {   // 4. elden sonra takımların rengi değişir (rk = tk ^ sav)
                if (bot) { int r = (o != null ? o.Takim : 0) ^ (m.Arena.Savunan != 0 ? 1 : 0); g.eq = k.forma.TryGetValue(r, out var f) ? new KarakterEq(f) : k.BotEq(no); g.durum.bere = g.durum.kaskYok = r == k.bereliTakim; }
                return g;
            }
            if (bot) g.eq = k.BotEq(no); if (b.Harita == "canakkale") Uniforma(ref g, m, no, k, m.Dusman(no)); return g;
        }

        /// <summary>Kendi görünüşüm: lobide giydiğim kıyafet.</summary>
        public static KisiGiyimi Ben(Mac m, KisiSecimi s, KarakterKatalog k, bool kaskGizli)
        {
            var g = new KisiGiyimi { karakter = k.KarTemiz(s != null ? s.Karakter : null), eq = s != null && !string.IsNullOrEmpty(s.Kusam) ? KarakterEq.Coz(s.Kusam, k) : new KarakterEq(k.eq0) }; g.durum.kaskGizli = kaskGizli;
            if (m != null && m.Baslangic != null && m.Baslangic.Harita == "canakkale") Uniforma(ref g, m, m.Ben, k, false); return g;
        }

        static readonly string[] Uniformali = { "Can", "Elif", "Ali", "Askim", "Ahu", "Aysun", "Kumru" }; // uniforma55.js KARS
        static void Uniforma(ref KisiGiyimi g, Mac m, int no, KarakterKatalog k, bool dusman)
        {
            if (System.Array.IndexOf(Uniformali, g.karakter) < 0) return; // kişisel asker karakteri kendi üniformasıyla kalır (uniEq)
            g.durum.uniforma = true; g.durum.dusman = dusman; g.durum.ton = no; var s = m.Baslangic.Savas; if (s == null) return; if (s.Roller.TryGetValue(no, out var r)) g.durum.rol = r; if (s.Kask.TryGetValue(no, out int ks)) g.durum.bulunanKask = ks; if (s.Kamuflaj.TryGetValue(no, out int km)) g.durum.kamuflaj = km;
        }

        /// <summary>Bulunan kask, çanta ve kamuflaj yerel oyuncunun üstünde görünür (game.js pickUp, canta55).</summary>
        public static void Bulunan(ref KisiGiyimi g, string canta, int kask, int kamuflaj)
        {
            if (!string.IsNullOrEmpty(canta)) { g.eq = new KarakterEq(g.eq); g.eq[KarakterEq.Canta] = canta; g.durum.haritaCantasi = g.durum.uniforma; } if (g.durum.uniforma) { g.durum.bulunanKask = kask; g.durum.kamuflaj = kamuflaj; }
        }
    }
}
