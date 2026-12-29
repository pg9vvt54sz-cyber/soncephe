using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SonCephe.Web.Ag
{
    public enum JsonTur : byte { Yok, Bos, Dogru, Yanlis, Sayi, Metin, Dizi, Nesne }

    /// <summary>
    /// Ağdan gelen JSON'un bellek ayırmayan çözücüsü. Sözlük kurmaz: düğümler düz bir dizide durur, metinler ancak istenince oluşturulur.
    /// Belge havuzdan alınır; <see cref="Birak"/> çağrılınca o belgenin bütün <see cref="JsonDeger"/> değerleri geçersizleşir.
    /// </summary>
    public sealed class JsonBelge
    {
        internal struct Dugum
        {
            public JsonTur Tur;
            public bool AdKacisli, Kacisli;
            public int AdBas, AdUz;     // anahtarın harfleri
            public int Bas, Uz;         // metnin harfleri
            public int Ilk, Sonraki;    // ilk çocuk, sıradaki kardeş (-1 yok)
            public int Adet;
            public double Sayi;
        }

        const int EnDerin = 64;
        static readonly ConcurrentBag<JsonBelge> Havuz = new ConcurrentBag<JsonBelge>();
        internal char[] H = new char[1024];
        internal Dugum[] D = new Dugum[128];
        int hn, dn;
        bool havuzda;

        public JsonDeger Kok => new JsonDeger(this, 0);

        public static JsonBelge Coz(byte[] b, int bas, int uz)
        {
            var j = Al();
            int en = Encoding.UTF8.GetMaxCharCount(uz);
            if (j.H.Length < en) j.H = new char[Math.Max(en, j.H.Length * 2)];
            j.hn = Encoding.UTF8.GetChars(b, bas, uz, j.H, 0);
            return j.Basla();
        }

        public static JsonBelge Coz(string s)
        {
            var j = Al();
            if (j.H.Length < s.Length) j.H = new char[Math.Max(s.Length, j.H.Length * 2)];
            s.CopyTo(0, j.H, 0, s.Length);
            j.hn = s.Length;
            return j.Basla();
        }

        static JsonBelge Al()
        {
            if (!Havuz.TryTake(out var j)) j = new JsonBelge();
            j.havuzda = false;
            j.dn = 0;
            return j;
        }

        JsonBelge Basla()
        {
            int i = 0;
            Deger(ref i, 0);
            Bosluk(ref i);
            if (i < hn) throw new FormatException("JSON sonunda fazlalık");
            return this;
        }

        /// <summary>Belgeyi havuza geri verir. Büyük belgeler (maç başlangıcı) havuzda tutulmaz.</summary>
        public void Birak()
        {
            if (havuzda) return;
            havuzda = true;
            if (H.Length <= 65536 && D.Length <= 8192 && Havuz.Count < 32) Havuz.Add(this);
        }

        int Yeni(JsonTur t)
        {
            if (dn == D.Length) Array.Resize(ref D, dn * 2);
            D[dn] = new Dugum { Tur = t, Ilk = -1, Sonraki = -1 };
            return dn++;
        }

        void Bosluk(ref int i) { while (i < hn && H[i] <= ' ') i++; }

        char Bak(ref int i)
        {
            Bosluk(ref i);
            if (i >= hn) throw new FormatException("JSON beklenmedik son");
            return H[i];
        }

        void Sozcuk(ref int i, string s)
        {
            if (i + s.Length > hn) throw new FormatException("JSON sözcüğü");
            for (int k = 0; k < s.Length; k++) if (H[i + k] != s[k]) throw new FormatException("JSON sözcüğü");
            i += s.Length;
        }

        void Metin(ref int i, out int bas, out int uz, out bool kacisli)
        {
            if (H[i] != '"') throw new FormatException("JSON metni bekleniyordu");
            bas = ++i;
            kacisli = false;
            while (true)
            {
                if (i >= hn) throw new FormatException("JSON metni kapanmadı");
                char c = H[i];
                if (c == '"') break;
                if (c == '\\') { kacisli = true; i++; }
                i++;
            }
            uz = i - bas;
            i++;
        }

        int Deger(ref int i, int derin)
        {
            if (derin > EnDerin) throw new FormatException("JSON çok derin");
            char c = Bak(ref i);
            switch (c)
            {
                case '{':
                case '[':
                {
                    bool nesne = c == '{';
                    char kapa = nesne ? '}' : ']';
                    int n = Yeni(nesne ? JsonTur.Nesne : JsonTur.Dizi), once = -1, adet = 0;
                    i++;
                    if (Bak(ref i) == kapa) { i++; return n; }
                    while (true)
                    {
                        int ab = 0, au = 0;
                        bool ak = false;
                        if (nesne)
                        {
                            Bak(ref i);
                            Metin(ref i, out ab, out au, out ak);
                            if (Bak(ref i) != ':') throw new FormatException("JSON ':' bekleniyordu");
                            i++;
                        }
                        int v = Deger(ref i, derin + 1);
                        D[v].AdBas = ab; D[v].AdUz = au; D[v].AdKacisli = ak;
                        if (once < 0) D[n].Ilk = v; else D[once].Sonraki = v;
                        once = v;
                        adet++;
                        char s = Bak(ref i);
                        i++;
                        if (s == ',') continue;
                        if (s != kapa) throw new FormatException("JSON ayracı");
                        D[n].Adet = adet;
                        return n;
                    }
                }
                case '"':
                {
                    int n = Yeni(JsonTur.Metin);
                    Metin(ref i, out D[n].Bas, out D[n].Uz, out D[n].Kacisli);
                    return n;
                }
                case 't': Sozcuk(ref i, "true"); return Yeni(JsonTur.Dogru);
                case 'f': Sozcuk(ref i, "false"); return Yeni(JsonTur.Yanlis);
                case 'n': Sozcuk(ref i, "null"); return Yeni(JsonTur.Bos);
                default:
                {
                    int n = Yeni(JsonTur.Sayi);
                    D[n].Sayi = SayiOku(ref i);
                    return n;
                }
            }
        }

        double SayiOku(ref int i)
        {
            int st = i;
            bool eksi = H[i] == '-';
            if (eksi) i++;
            long t = 0;
            int hane = 0;
            while (i < hn && H[i] >= '0' && H[i] <= '9') { t = t * 10 + (H[i] - '0'); hane++; i++; if (hane > 17) break; }
            if (hane == 0) throw new FormatException("JSON sayısı");
            bool duz = hane <= 17 && (i >= hn || !(H[i] == '.' || H[i] == 'e' || H[i] == 'E' || H[i] >= '0' && H[i] <= '9'));
            if (duz) return eksi ? -(double)t : t;
            while (i < hn && (H[i] >= '0' && H[i] <= '9' || H[i] == '.' || H[i] == 'e' || H[i] == 'E' || H[i] == '+' || H[i] == '-')) i++;
            return double.Parse(new ReadOnlySpan<char>(H, st, i - st), NumberStyles.Float, CultureInfo.InvariantCulture);
        }

        internal string Yazi(int bas, int uz, bool kacisli)
        {
            if (uz == 0) return "";
            if (!kacisli) return new string(H, bas, uz);
            var sb = new StringBuilder(uz);
            for (int i = bas, son = bas + uz; i < son; i++)
            {
                char c = H[i];
                if (c != '\\') { sb.Append(c); continue; }
                c = H[++i];
                switch (c)
                {
                    case 'n': sb.Append('\n'); break;
                    case 't': sb.Append('\t'); break;
                    case 'r': sb.Append('\r'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'u':
                        if (i + 4 >= son + 1) throw new FormatException("JSON kaçışı");
                        sb.Append((char)int.Parse(new ReadOnlySpan<char>(H, i + 1, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
                        i += 4;
                        break;
                    default: sb.Append(c); break;
                }
            }
            return sb.ToString();
        }

        internal bool AdEsit(int n, string ad)
        {
            ref var d = ref D[n];
            if (d.AdKacisli) return Yazi(d.AdBas, d.AdUz, true) == ad;
            if (d.AdUz != ad.Length) return false;
            for (int k = 0; k < ad.Length; k++) if (H[d.AdBas + k] != ad[k]) return false;
            return true;
        }
    }

    /// <summary>Belgedeki tek değer. Olmayan alan ve yanlış tür hata vermez, varsayılan değer döner.</summary>
    public readonly struct JsonDeger
    {
        readonly JsonBelge b;
        readonly int n;
        internal JsonDeger(JsonBelge b, int n) { this.b = b; this.n = n; }

        /// <summary>Değerin belgesini havuza geri verir (belge saklanmışsa).</summary>
        internal void BelgeBirak() { if (b != null) b.Birak(); }

        public JsonTur Tur => b == null || n < 0 ? JsonTur.Yok : b.D[n].Tur;
        /// <summary>Alan var ve null değil.</summary>
        public bool Var => Tur > JsonTur.Bos;
        /// <summary>Alan gelmiş (değeri null olsa bile).</summary>
        public bool Geldi => Tur != JsonTur.Yok;
        public int Adet => Tur >= JsonTur.Dizi ? b.D[n].Adet : 0;
        public string Ad => Tur == JsonTur.Yok ? "" : b.Yazi(b.D[n].AdBas, b.D[n].AdUz, b.D[n].AdKacisli);

        public JsonDeger this[string ad]
        {
            get
            {
                if (Tur != JsonTur.Nesne) return default;
                for (int k = b.D[n].Ilk; k >= 0; k = b.D[k].Sonraki) if (b.AdEsit(k, ad)) return new JsonDeger(b, k);
                return default;
            }
        }

        public JsonDeger this[int i]
        {
            get
            {
                if (Tur < JsonTur.Dizi || i < 0) return default;
                int k = b.D[n].Ilk;
                while (k >= 0 && i-- > 0) k = b.D[k].Sonraki;
                return k < 0 ? default : new JsonDeger(b, k);
            }
        }

        public string Metin(string def = "")
        {
            switch (Tur)
            {
                case JsonTur.Metin: return b.Yazi(b.D[n].Bas, b.D[n].Uz, b.D[n].Kacisli);
                case JsonTur.Sayi: return b.D[n].Sayi.ToString("R", CultureInfo.InvariantCulture);
                case JsonTur.Dogru: return "true";
                case JsonTur.Yanlis: return "false";
                default: return def;
            }
        }

        public bool Esit(string s)
        {
            if (Tur != JsonTur.Metin) return false;
            ref var d = ref b.D[n];
            if (d.Kacisli) return Metin() == s;
            if (d.Uz != s.Length) return false;
            for (int k = 0; k < s.Length; k++) if (b.H[d.Bas + k] != s[k]) return false;
            return true;
        }

        public bool SayiMi => Tur == JsonTur.Sayi;
        public double Sayi(double def = 0) => Tur == JsonTur.Sayi ? b.D[n].Sayi : Tur == JsonTur.Dogru ? 1 : Tur == JsonTur.Yanlis ? 0 : def;
        public float F(float def = 0) => (float)Sayi(def);
        public long Uzun(long def = 0)
        {
            double v = Sayi(def);
            return v >= long.MaxValue || v <= long.MinValue || double.IsNaN(v) ? def : (long)v;
        }
        public int Tam(int def = 0)
        {
            double v = Sayi(def);
            return v > int.MaxValue || v < int.MinValue || double.IsNaN(v) ? def : (int)v;
        }
        /// <summary>JavaScript doğruluğu: 0, "", null ve false yanlıştır.</summary>
        public bool Evet
        {
            get
            {
                switch (Tur)
                {
                    case JsonTur.Dogru: case JsonTur.Dizi: case JsonTur.Nesne: return true;
                    case JsonTur.Sayi: return b.D[n].Sayi != 0;
                    case JsonTur.Metin: return b.D[n].Uz > 0;
                    default: return false;
                }
            }
        }

        public string[] Metinler()
        {
            var o = new string[Adet];
            int i = 0;
            foreach (var x in this) o[i++] = x.Metin();
            return o;
        }
        public int[] Tamlar()
        {
            var o = new int[Adet];
            int i = 0;
            foreach (var x in this) o[i++] = x.Tam();
            return o;
        }
        public double[] Sayilar()
        {
            var o = new double[Adet];
            int i = 0;
            foreach (var x in this) o[i++] = x.Sayi();
            return o;
        }
        public T[] Liste<T>(Func<JsonDeger, T> f)
        {
            var o = new T[Adet];
            int i = 0;
            foreach (var x in this) o[i++] = f(x);
            return o;
        }

        /// <summary>Belgeden bağımsız kopya: Dictionary&lt;string, object&gt;, List&lt;object&gt;, double, bool, string ya da null.</summary>
        public object Kopya()
        {
            switch (Tur)
            {
                case JsonTur.Nesne:
                {
                    var o = new Dictionary<string, object>(Adet);
                    foreach (var x in this) o[x.Ad] = x.Kopya();
                    return o;
                }
                case JsonTur.Dizi:
                {
                    var l = new List<object>(Adet);
                    foreach (var x in this) l.Add(x.Kopya());
                    return l;
                }
                case JsonTur.Metin: return Metin();
                case JsonTur.Sayi: return b.D[n].Sayi;
                case JsonTur.Dogru: return true;
                case JsonTur.Yanlis: return false;
                default: return null;
            }
        }

        public Gezgin GetEnumerator() => new Gezgin(b, Tur >= JsonTur.Dizi ? b.D[n].Ilk : -1);

        public struct Gezgin
        {
            readonly JsonBelge b;
            int s, k;
            internal Gezgin(JsonBelge b, int ilk) { this.b = b; s = ilk; k = -1; }
            public bool MoveNext()
            {
                if (s < 0) return false;
                k = s;
                s = b.D[k].Sonraki;
                return true;
            }
            public JsonDeger Current => new JsonDeger(b, k);
        }
    }

    /// <summary>JSON yazıcı. Sayılar JavaScript'in okuduğu biçimde ve kültürden bağımsız yazılır.</summary>
    public static class JsonYaz
    {
        public static string Yaz(object o)
        {
            var sb = new StringBuilder(128);
            Deger(sb, o);
            return sb.ToString();
        }

        public static void Metin(StringBuilder sb, string s)
        {
            sb.Append('"');
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < ' ' || c == '\u2028' || c == '\u2029') sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
        }

        public static void Sayi(StringBuilder sb, double v)
        {
            if (double.IsNaN(v) || double.IsInfinity(v)) { sb.Append("null"); return; }
            if (v == Math.Floor(v) && Math.Abs(v) < 1e15) sb.Append((long)v);
            else sb.Append(v.ToString("R", CultureInfo.InvariantCulture));
        }

        public static void Deger(StringBuilder sb, object o)
        {
            switch (o)
            {
                case null: sb.Append("null"); return;
                case string s: Metin(sb, s); return;
                case bool b: sb.Append(b ? "true" : "false"); return;
                case int i: sb.Append(i); return;
                case long l: sb.Append(l); return;
                case double d: Sayi(sb, d); return;
                case float f: Sayi(sb, f); return;
                case byte y: sb.Append((int)y); return;
                case IEnumerable<KeyValuePair<string, object>> n:
                {
                    sb.Append('{');
                    bool ilk = true;
                    foreach (var k in n)
                    {
                        if (!ilk) sb.Append(',');
                        ilk = false;
                        Metin(sb, k.Key);
                        sb.Append(':');
                        Deger(sb, k.Value);
                    }
                    sb.Append('}');
                    return;
                }
                case System.Collections.IEnumerable e:
                {
                    sb.Append('[');
                    bool ilk = true;
                    foreach (var x in e)
                    {
                        if (!ilk) sb.Append(',');
                        ilk = false;
                        Deger(sb, x);
                    }
                    sb.Append(']');
                    return;
                }
                default: throw new ArgumentException("JSON'a yazılamayan tür: " + o.GetType().Name);
            }
        }
    }

    /// <summary>Sunucuya giden ileti: <c>Ileti.Yeni("yz").Ek("is", "al")</c>. Gönderilince havuza döner, yeniden kullanılmaz.</summary>
    public sealed class Ileti
    {
        static readonly Stack<Ileti> Havuz = new Stack<Ileti>();
        readonly StringBuilder S = new StringBuilder(128);
        char[] c = new char[256];

        public static Ileti Yeni(string t)
        {
            var i = Bos();
            i.Ek("t", t);
            return i;
        }

        /// <summary>'t' alanı olmayan gövde (HTTP istekleri).</summary>
        public static Ileti Bos()
        {
            Ileti i = null;
            lock (Havuz) if (Havuz.Count > 0) i = Havuz.Pop();
            if (i == null) i = new Ileti();
            i.S.Clear();
            i.S.Append('{');
            return i;
        }

        void Ad(string k)
        {
            if (S.Length > 1) S.Append(',');
            JsonYaz.Metin(S, k);
            S.Append(':');
        }

        /// <summary>null metin hiç yazılmaz (web'deki undefined gibi).</summary>
        public Ileti Ek(string k, string v) { if (v != null) { Ad(k); JsonYaz.Metin(S, v); } return this; }
        public Ileti Ek(string k, int v) { Ad(k); S.Append(v); return this; }
        public Ileti Ek(string k, long v) { Ad(k); S.Append(v); return this; }
        public Ileti Ek(string k, double v) { Ad(k); JsonYaz.Sayi(S, v); return this; }
        /// <summary>Web'deki gibi 1 ya da 0 olarak yazılır.</summary>
        public Ileti Ek(string k, bool v) { Ad(k); S.Append(v ? '1' : '0'); return this; }
        public Ileti Nesne(string k, object v) { Ad(k); JsonYaz.Deger(S, v); return this; }
        public Ileti BosDeger(string k) { Ad(k); S.Append("null"); return this; }

        /// <summary>UTF-8 baytlarını havuzdan alınan diziye yazar; diziyi alan geri verir. İletiyi bitirir.</summary>
        internal byte[] Bitir(out int uz)
        {
            S.Append('}');
            if (c.Length < S.Length) c = new char[Math.Max(S.Length, c.Length * 2)];
            S.CopyTo(0, c, 0, S.Length);
            var b = System.Buffers.ArrayPool<byte>.Shared.Rent(Encoding.UTF8.GetMaxByteCount(S.Length));
            uz = Encoding.UTF8.GetBytes(c, 0, S.Length, b, 0);
            if (c.Length <= 65536) lock (Havuz) if (Havuz.Count < 16) Havuz.Push(this);
            return b;
        }

        public override string ToString() => S + "}";
    }
}
