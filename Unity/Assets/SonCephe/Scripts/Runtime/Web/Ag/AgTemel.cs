using System;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// Sunucunun ya da hattın verdiği hata. <see cref="Kod"/> sunucunun kodudur; <see cref="Belirsiz"/> ise isteğin işlenip işlenmediği bilinmez,
    /// aynı işlem numarasıyla yeniden denenir (web/net-vps.js 'unavailable').
    /// </summary>
    public sealed class AgHata : Exception
    {
        public const string Yok = "unavailable";
        public string Kod { get; }
        /// <summary>HTTP durum kodu; WebSocket isteklerinde 0.</summary>
        public int Durum { get; }
        /// <summary>Banlı hesapta bitiş zamanı (ms) ve nedeni.</summary>
        public long BanBitis { get; internal set; }
        public string BanNeden { get; internal set; } = "";
        public bool Belirsiz => Kod == Yok;
        public AgHata(string kod, string mesaj, int durum = 0) : base(string.IsNullOrEmpty(mesaj) ? "Bir hata oldu" : mesaj) { Kod = kod ?? ""; Durum = durum; }
    }

    /// <summary>Saatler: <see cref="Ms"/> kesintisiz sayaç (performance.now), <see cref="Simdi"/> cihaz saati (Date.now).</summary>
    public static class AgSaat
    {
        static readonly Stopwatch S = Stopwatch.StartNew();
        public static double Ms => S.Elapsed.TotalMilliseconds;
        public static double Simdi => (DateTime.UtcNow - DateTime.UnixEpoch).TotalMilliseconds;
    }

    public static class AgArac
    {
        /// <summary>Çift işlemi önleyen işlem numarası: 12 rastgele bayt (web/rpui.js, web/sans.js).</summary>
        public static string YeniNo()
        {
            var b = new byte[12];
            RandomNumberGenerator.Fill(b);
            var sb = new StringBuilder(24);
            foreach (var x in b) sb.Append(x.ToString("x2"));
            return sb.ToString();
        }

        const string Harf = "abcdefghijkmnpqrstuvwxyz23456789"; // web/game.js makeCode: karışan harfler yok
        public static string TakimKodu()
        {
            var b = new byte[8];
            RandomNumberGenerator.Fill(b);
            var c = new char[8];
            for (int i = 0; i < 8; i++) c[i] = Harf[b[i] & 31];
            return new string(c);
        }

        /// <summary>Hesap kimliğinden 9 haneli oyuncu numarası (web/game.js gidOf, sunucu/gid.js): FNV-1a.</summary>
        public static string GidOf(string uid)
        {
            uint h = 2166136261;
            foreach (char c in uid) h = unchecked((h ^ c) * 16777619);
            return (100000000 + h % 900000000).ToString();
        }

        public static double Kistir(double v, double a, double b) => v < a ? a : v > b ? b : v;
        /// <summary>JavaScript Math.round: yarım değer yukarı yuvarlanır.</summary>
        public static double Yuvarla(double v) => Math.Floor(v + 0.5);

        /// <summary>Sonucu beklenmeyen istek; hatası günlüğe yazılır.</summary>
        public static async void Unut(this Task t, Action<string> gunluk = null)
        {
            try { await t; }
            catch (Exception e) { if (gunluk != null) gunluk(e.Message); }
        }
    }
}
