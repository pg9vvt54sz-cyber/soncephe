namespace SonCephe.Web.Ag
{
    /// <summary>Sunucu yapay oyuncuya ad göndermez; öldürme satırında "Düşman" yerine maç boyunca değişmeyen, aynı maçta yinelenmeyen bir ad yazılır.</summary>
    public static class BotAdlari
    {
        static readonly string[] A = { "Kara", "Demir", "Gölge", "Bozkır", "Çelik", "Fırtına", "Yalnız", "Sessiz", "Kızıl", "Ateş", "Deli", "Gece", "Boz", "Keskin", "Yaman", "Şahin", "Volkan", "Ayaz", "Pusu", "Hızır" };
        static readonly string[] B = { "Bora", "Tuna", "Kurt", "Doruk", "Kaya", "Umut", "Toprak", "Evren", "Ege", "Çınar", "Poyraz", "Atlas", "Bulut", "Barış", "Kuzey", "Aral", "Mert", "Alp", "Efe", "Kaan", "Arda", "Emir", "Yiğit" };
        /// <summary>tohum: maç numarası; i: kişinin sırası (0–459 arası birbirinden farklı çıkar).</summary>
        public static string Ad(long tohum, int i)
        {
            const int N = 20 * 23; int k = (int)((((i % N + N) % N) * 143L + (tohum & 0x7fffffff)) % N); // 143 ile 460 aralarında asal: her sıra ayrı çift
            string ad = A[k % 20] + B[k / 20]; uint h = unchecked((uint)(k * 2654435761L) ^ (uint)tohum * 40503u); h ^= h >> 13;
            return h % 5 < 2 ? ad + (h / 5 % 90 + 10) : ad;
        }
    }
}
