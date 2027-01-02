using System;
using System.Text;

namespace SonCephe.Web.Karakter
{
    /// <summary>Oyuncunun giydikleri. Kod biçimi web ve sunucuyla birebir aynıdır (kiyafet.js › kodla/coz, sunucu/kademe.js): yuva sırasına göre virgüllü kimlikler, "std,std,…".</summary>
    [Serializable]
    public sealed class KarakterEq : IEquatable<KarakterEq>
    {
        /// <summary>kiyafet.js › SIRA. "sac" oyundan kalkan yuvadır; sıra eski sürümlerle aynı kalsın diye durur, hep boştur.</summary>
        public static readonly string[] Sira = { "ust", "pantolon", "ayakkabi", "eldiven", "kask", "maske", "gozluk", "canta", "parasut", "aksesuar", "kostum", "tac", "sac", "kanat" };
        public const int Ust = 0, Pantolon = 1, Ayakkabi = 2, Eldiven = 3, Kask = 4, Maske = 5, Gozluk = 6, Canta = 7, Parasut = 8, Aksesuar = 9, Kostum = 10, Tac = 11, Sac = 12, Kanat = 13;

        readonly string[] _d = new string[Sira.Length];
        /// <summary>Savaş köpeği (kod dışında, ayrı ayar).</summary>
        public bool kopek; // (159) köpek oyundan kalktı

        public KarakterEq() { for (int i = 0; i < _d.Length; i++) _d[i] = ""; }
        public KarakterEq(KarakterEq o) { Array.Copy(o._d, _d, _d.Length); kopek = o.kopek; }

        public string this[int i] { get => _d[i]; set => _d[i] = value ?? ""; }
        public string this[string yuva]
        {
            get { int i = Array.IndexOf(Sira, yuva); return i < 0 ? "" : _d[i]; }
            set { int i = Array.IndexOf(Sira, yuva); if (i < 0) throw new ArgumentException("bilinmeyen yuva: " + yuva); _d[i] = value ?? ""; }
        }

        public string Kodla()
        {
            var s = new StringBuilder(96);
            for (int i = 0; i < _d.Length; i++) { if (i > 0) s.Append(','); s.Append(_d[i]); }
            return s.ToString();
        }

        /// <summary>Koddan çözer: eksik alan ve katalogda olmayan değer standart sayılır; boş değer yalnız çıkarılabilen yuvalarda geçerlidir.</summary>
        public static KarakterEq Coz(string s, KarakterKatalog k)
        {
            var o = new KarakterEq(k.eq0);
            var p = (s ?? "").Split(',');
            for (int i = 0; i < Sira.Length && i < p.Length; i++)
                if (p[i].Length == 0 ? k.bosGecer[i] : k.Bul(Sira[i], p[i]) != null) o._d[i] = p[i];
            return o;
        }

        public bool Equals(KarakterEq o)
        {
            if (o == null || kopek != o.kopek) return false;
            for (int i = 0; i < _d.Length; i++) if (_d[i] != o._d[i]) return false;
            return true;
        }
        public override bool Equals(object o) => o is KarakterEq e && Equals(e);
        public override int GetHashCode() { int h = kopek ? 1 : 0; foreach (var x in _d) h = h * 31 + x.GetHashCode(); return h; }
    }
}
