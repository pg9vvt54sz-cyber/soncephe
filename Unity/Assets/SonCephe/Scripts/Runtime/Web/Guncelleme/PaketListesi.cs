using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using SonCephe.Map;

namespace SonCephe.Web.Guncelleme
{
    /// <summary>
    /// paket_listesi.json: bir içerik sürümünün bütün dosyaları (Addressables paketleri ve kataloğu). Uygulamanın içinde (StreamingAssets/aa) kendi listesi,
    /// sunucuda en yeni liste durur; fark indirilir. Sürüm kimliği dosyaların özetinden hesaplanır: elle değiştirilen ya da yarım kopyalanan liste reddedilir.
    /// Kurallar web oyunundaki uygulama/ortak/guncelle.js ile aynıdır.
    /// </summary>
    public sealed class PaketListesi
    {
        /// <summary>Uygulama kodunun içerik sürümü. Yeni C# sınıfı isteyen içerik yayımlanacaksa bir artırılır; eski uygulamalar o içeriği indirmez.</summary>
        public const int Kabuk = 1;
        public const string DosyaAdi = "paket_listesi.json";
        const int EnCokDosya = 20000;
        const long EnBuyukDosya = 1024L * 1048576, EnBuyukToplam = 16L * 1024 * 1048576;

        public sealed class Dosya
        {
            public string ad, sha, grup;
            public long boyut;
            /// <summary>Bu listenin geldiği uygulamanın içinde mi (yalnız uygulamanın kendi listesinde anlamlı).</summary>
            public bool yerel;
            /// <summary>Uygulamanın içindeki yeri, aa/ klasörüne göre ("Android/x.bundle").</summary>
            public string yol = "";
            /// <summary>Depodaki ve sunucudaki adı: içerik özeti + uzantı.</summary>
            public string DepoAdi => sha + Uzanti(ad);
        }

        public string surum = "", ad = "", unity = "", platform = "", katalog = "", adres = "";
        public int kabuk = Kabuk;
        public readonly Dictionary<string, Dosya> dosyalar = new Dictionary<string, Dosya>(StringComparer.Ordinal);
        /// <summary>İsteğe bağlı indirme birimleri (haritalar, araçlar…). Burada olmayan birim zorunludur.</summary>
        public readonly HashSet<string> istege = new HashSet<string>(StringComparer.Ordinal);

        /// <summary>Birim → onunla birlikte inmesi gereken birimler (harita → araçlar, haritaların ortak dokuları).</summary>
        public readonly Dictionary<string, List<string>> bag = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        /// <summary>Birimin kendisi ve bağlı olduğu bütün birimler.</summary>
        public HashSet<string> Kapsam(IEnumerable<string> birimler)
        {
            var s = new HashSet<string>(StringComparer.Ordinal); var k = new Stack<string>(birimler);
            while (k.Count > 0) { var b = k.Pop(); if (s.Add(b) && bag.TryGetValue(b, out var l)) foreach (var x in l) k.Push(x); }
            return s;
        }

        public Dosya Katalog => dosyalar.TryGetValue(katalog, out var d) ? d : null;
        public static string Uzanti(string ad) { int i = ad.LastIndexOf('.'); return i > 0 ? ad.Substring(i) : ""; }

        static GuncellemeHatasi Hata(string m) => new GuncellemeHatasi(HataTuru.Liste, "İçerik listesi geçersiz: " + m);

        static bool Onalti(string s, int n)
        {
            if (s == null || s.Length != n) return false;
            foreach (char c in s) if (!(c >= '0' && c <= '9' || c >= 'a' && c <= 'f')) return false;
            return true;
        }

        /// <summary>Düz dosya adı: klasör ayracı, ".." ve denetim karakteri taşımaz.</summary>
        static bool AdUygun(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length > 200 || s[0] == '.' || s.Contains("..")) return false;
            foreach (char c in s) if (!(char.IsLetterOrDigit(c) && c < 128 || c == '_' || c == '-' || c == '.' || c == '+' || c == '@')) return false;
            string u = Uzanti(s);
            return u == ".bundle" || u == ".bin" || u == ".json";
        }

        public static PaketListesi Oku(string json)
        {
            try
            {
                var o = SCJson.O(SCJson.Parse(json));
                if (o == null || SCJson.I(SCJson.Get(o, "bicim")) != 1) throw Hata("biçim");
                var l = new PaketListesi
                {
                    surum = SCJson.S(SCJson.Get(o, "surum")), ad = SCJson.S(SCJson.Get(o, "ad")), unity = SCJson.S(SCJson.Get(o, "unity")), platform = SCJson.S(SCJson.Get(o, "platform")),
                    katalog = SCJson.S(SCJson.Get(o, "katalog")), adres = SCJson.S(SCJson.Get(o, "adres")), kabuk = SCJson.I(SCJson.Get(o, "kabuk"), -1),
                };
                foreach (var x in SCJson.L(SCJson.Get(o, "istege"))) l.istege.Add(SCJson.S(x));
                if (SCJson.Get(o, "bag") is Dictionary<string, object> bg)
                    foreach (var x in bg) { var y = new List<string>(); foreach (var z in SCJson.L(x.Value)) y.Add(SCJson.S(z)); l.bag[x.Key] = y; }
                long top = 0;
                foreach (var x in SCJson.L(SCJson.Get(o, "dosyalar")))
                {
                    var d = SCJson.O(x);
                    double b = SCJson.Get(d, "boyut") is double q ? q : -1;
                    var y = new Dosya { ad = SCJson.S(SCJson.Get(d, "dosya")), sha = SCJson.S(SCJson.Get(d, "sha256")), grup = SCJson.S(SCJson.Get(d, "grup")), yerel = SCJson.B(SCJson.Get(d, "yerel")), yol = SCJson.S(SCJson.Get(d, "yol")) };
                    if (!AdUygun(y.ad) || l.dosyalar.ContainsKey(y.ad)) throw Hata("dosya adı " + y.ad);
                    if (!Onalti(y.sha, 64) || !(b >= 0) || b > EnBuyukDosya || b != Math.Floor(b)) throw Hata("dosya bilgisi " + y.ad);
                    if (y.yol.Contains("..") || y.yol.StartsWith("/")) throw Hata("dosya yeri " + y.ad);
                    y.boyut = (long)b; top += y.boyut; l.dosyalar.Add(y.ad, y);
                }
                if (l.dosyalar.Count == 0 || l.dosyalar.Count > EnCokDosya || top > EnBuyukToplam) throw Hata("dosya sayısı ya da toplam boyut");
                if (l.kabuk < 0 || l.unity.Length == 0 || l.platform.Length == 0) throw Hata("uyum bilgisi");
                if (l.Katalog == null) throw Hata("katalog yok");
                if (l.Kimlik() != l.surum) throw Hata("kimlik tutmuyor");
                return l;
            }
            catch (GuncellemeHatasi) { throw; }
            catch (Exception e) { throw new GuncellemeHatasi(HataTuru.Liste, "İçerik listesi okunamadı: " + e.Message, e); }
        }

        /// <summary>Dosya adı, boyutu ve özetlerinden 16 haneli sürüm kimliği.</summary>
        public string Kimlik()
        {
            var k = new List<string>(dosyalar.Keys);
            k.Sort(StringComparer.Ordinal);
            var b = new StringBuilder();
            foreach (var a in k) { var d = dosyalar[a]; b.Append(a).Append(' ').Append(d.boyut.ToString(CultureInfo.InvariantCulture)).Append(' ').Append(d.sha).Append('\n'); }
            b.Append(katalog).Append('\n');
            using (var s = SHA256.Create()) return Hex(s.ComputeHash(Encoding.UTF8.GetBytes(b.ToString()))).Substring(0, 16);
        }

        public string Yaz()
        {
            var b = new StringBuilder("{\"bicim\":1");
            void M(string k, string v) { b.Append(",\"").Append(k).Append("\":\"").Append(Kacis(v)).Append('"'); }
            M("surum", surum); M("ad", ad); M("unity", unity); M("platform", platform); M("katalog", katalog); M("adres", adres);
            b.Append(",\"kabuk\":").Append(kabuk.ToString(CultureInfo.InvariantCulture)).Append(",\"istege\":[");
            var i = new List<string>(istege); i.Sort(StringComparer.Ordinal);
            for (int n = 0; n < i.Count; n++) b.Append(n > 0 ? "," : "").Append('"').Append(Kacis(i[n])).Append('"');
            b.Append("],\"bag\":{");
            var bk = new List<string>(bag.Keys); bk.Sort(StringComparer.Ordinal);
            for (int n = 0; n < bk.Count; n++)
            {
                b.Append(n > 0 ? "," : "").Append('"').Append(Kacis(bk[n])).Append("\":[");
                var v = bag[bk[n]]; for (int m = 0; m < v.Count; m++) b.Append(m > 0 ? "," : "").Append('"').Append(Kacis(v[m])).Append('"');
                b.Append(']');
            }
            b.Append("},\"dosyalar\":[");
            var k2 = new List<string>(dosyalar.Keys); k2.Sort(StringComparer.Ordinal);
            for (int n = 0; n < k2.Count; n++)
            {
                var d = dosyalar[k2[n]];
                b.Append(n > 0 ? ",\n" : "\n").Append("{\"dosya\":\"").Append(Kacis(d.ad)).Append("\",\"boyut\":").Append(d.boyut.ToString(CultureInfo.InvariantCulture)).Append(",\"sha256\":\"").Append(d.sha)
                 .Append("\",\"grup\":\"").Append(Kacis(d.grup)).Append('"');
                if (d.yerel) b.Append(",\"yerel\":true");
                if (!string.IsNullOrEmpty(d.yol)) b.Append(",\"yol\":\"").Append(Kacis(d.yol)).Append('"');
                b.Append('}');
            }
            return b.Append("\n]}\n").ToString();
        }

        static string Kacis(string s)
        {
            var b = new StringBuilder();
            foreach (char c in s ?? "") { if (c == '"' || c == '\\') b.Append('\\').Append(c); else if (c < 32) b.Append("\\u").Append(((int)c).ToString("x4")); else b.Append(c); }
            return b.ToString();
        }

        public static string Hex(byte[] h)
        {
            var c = new char[h.Length * 2];
            for (int i = 0; i < h.Length; i++) { c[i * 2] = "0123456789abcdef"[h[i] >> 4]; c[i * 2 + 1] = "0123456789abcdef"[h[i] & 15]; }
            return new string(c);
        }

        /// <summary>Dosyanın SHA-256 özeti (akışla; bütün dosya belleğe alınmaz).</summary>
        public static string Ozet(string yol)
        {
            using (var s = SHA256.Create())
            using (var f = new FileStream(yol, FileMode.Open, FileAccess.Read, FileShare.Read, 1 << 17)) return Hex(s.ComputeHash(f));
        }

        /// <summary>
        /// Sunucu adresi: yalnız HTTPS; şifresiz bağlantıya yalnız aynı makinedeki deneme sunucusunda izin verilir (guncelle.js tabanAl). Uygun değilse "".
        /// </summary>
        public static string Taban(string a)
        {
            if (string.IsNullOrWhiteSpace(a) || !Uri.TryCreate(a.Trim(), UriKind.Absolute, out var u)) return "";
            bool yerel = u.Host == "localhost" || u.Host == "127.0.0.1";
            if (!string.IsNullOrEmpty(u.UserInfo) || !(u.Scheme == "https" || u.Scheme == "http" && yerel) || u.Query.Length > 0 || u.Fragment.Length > 0) return "";
            return u.GetLeftPart(UriPartial.Path).TrimEnd('/') + "/";
        }
    }
}
