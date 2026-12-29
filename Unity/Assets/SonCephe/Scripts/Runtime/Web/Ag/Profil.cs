using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// Hesabın profil kaydı (web/game.js prof). Sunucu bütün kaydı saklar ama sayaçları, seviyeyi ve hakları telefondan kabul etmez
    /// (sunucu/hesap.js profBirlestir); bu yüzden onlar burada yalnız okunur.
    /// Bilinmeyen alanlar korunur: kayıt her zaman bütün olarak geri gönderilir.
    /// </summary>
    public sealed class Profil
    {
        static readonly Regex Gizli = new Regex("[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u202a-\u202e\u2066-\u2069]", RegexOptions.CultureInvariant);
        public Dictionary<string, object> Ham { get; private set; } = new Dictionary<string, object>();
        internal bool Kirli { get; private set; }
        internal double KirliMs { get; private set; }

        /// <summary>Oyuncunun değiştirdiği bir alan yazıldı.</summary>
        public event Action Yazildi;

        // ---- yalnız sunucunun yazdığı alanlar
        public int Seviye => Math.Max(1, Tam("level", 1));
        public int Xp => Tam("xp");
        public int Mac => Tam("matches");
        public int Galibiyet => Tam("wins");
        public int Oldurme => Tam("kills");
        public int Olum => Tam("deaths");
        public double Hasar => Sayi("dmg");
        public double SureSn => Sayi("time");
        public int EnIyi => Tam("best");
        public int KademePuani => Tam("kp");
        public int KademePuaniEn => Math.Max(KademePuani, Tam("kpEn"));
        public int Kademe => Ham.ContainsKey("kn") ? Tam("kn") : SonCephe.Web.Ag.Kademe.No(KademePuani);
        public int KademeEn => Tam("enk");
        /// <summary>Hesaba açılmış eşyalar (sandık, RP, hediye): envanter hakları.</summary>
        public HashSet<string> Haklar { get; private set; } = new HashSet<string>();
        /// <summary>Sezon damgalı çerçeveler.</summary>
        public HashSet<string> SezonCerceveleri { get; private set; } = new HashSet<string>();
        public bool HakVar(string esya) => Haklar.Contains(esya);

        // ---- oyuncunun seçimleri
        public string Ad { get => Metin("name", "Oyuncu"); set { Ham["adT"] = Math.Floor(AgSaat.Simdi); Yaz("name", AdTemiz(value)); } }
        public string Karakter { get => Metin("char", "Can"); set => Yaz("char", value); }
        public string Silah { get => Metin("weapon", "M416"); set => Yaz("weapon", value); }
        public string Silah2 { get => Metin("weapon2", "AKM"); set => Yaz("weapon2", value); }
        /// <summary>Kuşam seçimi: yuva → eşya (web prof.eq).</summary>
        public Dictionary<string, object> Kusam => Alt("eq");
        /// <summary>Silah desenleri: silah → desen (web prof.sd).</summary>
        public Dictionary<string, object> Desenler => Alt("sd");
        public string Cerceve => Metin("cr", "");

        /// <summary>Ayarların buluttaki kopyası (web 'ay'.s) ve değişme zamanı.</summary>
        public Dictionary<string, object> Ayarlar { get; private set; }
        public double AyarZamani { get; private set; }
        internal Dictionary<string, object> ArkadasYedek { get; private set; }

        public static string AdTemiz(string s)
        {
            s = Gizli.Replace(s ?? "", "").Trim();
            if (s.Length > 16) s = s.Substring(0, 16);
            return s.Length == 0 ? "Oyuncu" : s;
        }

        public object Al(string k) => Ham.TryGetValue(k, out var v) ? v : null;
        public double Sayi(string k, double def = 0) => Al(k) is double d ? d : Al(k) is int i ? i : def;
        public int Tam(string k, int def = 0) => (int)Math.Max(int.MinValue, Math.Min(int.MaxValue, Sayi(k, def)));
        public string Metin(string k, string def = "") => Al(k) as string ?? def;
        Dictionary<string, object> Alt(string k)
        {
            if (Al(k) is Dictionary<string, object> d) return d;
            d = new Dictionary<string, object>();
            Ham[k] = d;
            return d;
        }

        /// <summary>Oyuncunun seçimini yazar; 1,5 saniye sonra hesaba kaydedilir. Kusam ya da Desenler elle değiştirilince <see cref="Isaretle"/> çağrılır.</summary>
        public void Yaz(string k, object v) { Ham[k] = v; Isaretle(); }

        public void Isaretle()
        {
            Ham["sv"] = Math.Floor(AgSaat.Simdi);
            Kirli = true;
            KirliMs = AgSaat.Ms;
            Yazildi?.Invoke();
        }

        public void AyarYaz(Dictionary<string, object> ayarlar)
        {
            Ayarlar = ayarlar;
            AyarZamani = Math.Floor(AgSaat.Simdi);
            Isaretle();
        }

        internal void Sifirla()
        {
            Ham = new Dictionary<string, object>();
            Haklar = new HashSet<string>();
            SezonCerceveleri = new HashSet<string>();
            Ayarlar = null;
            ArkadasYedek = null;
            AyarZamani = 0;
            Kirli = false;
        }

        /// <summary>
        /// Sunucudaki kayıt: sayaçlar ve haklar her zaman sunucudan alınır; seçimler, burada kaydedilmemiş daha yeni bir değişiklik yoksa alınır
        /// (web/game.js onAcct, 'sv' karşılaştırması).
        /// </summary>
        internal void SunucudanAl(JsonDeger p)
        {
            if (p.Tur != JsonTur.Nesne) return;
            var y = (Dictionary<string, object>)p.Kopya();
            var ay = y.TryGetValue("ay", out var a) ? a as Dictionary<string, object> : null;
            y.Remove("ay");
            double sv = y.TryGetValue("sv", out var s) && s is double d ? d : 0;
            bool yeni = !Kirli || sv > Sayi("sv");
            foreach (var k in y) if (yeni || SunucuAlani(k.Key)) Ham[k.Key] = k.Value;
            Haklar = Kume(Al("hk"));
            SezonCerceveleri = Kume(Al("cv"));
            if (ay == null) return;
            double t = ay.TryGetValue("t", out var tt) && tt is double td ? td : 0;
            if (ay.TryGetValue("s", out var ss) && ss is Dictionary<string, object> sd && t > AyarZamani) { Ayarlar = sd; AyarZamani = t; }
            if (ay.TryGetValue("f", out var f)) ArkadasYedek = f as Dictionary<string, object>;
        }

        static bool SunucuAlani(string k)
        {
            switch (k)
            {
                case "matches": case "wins": case "kills": case "deaths": case "dmg": case "time": case "best": case "kp": case "kpEn": case "kn": case "enk":
                case "level": case "xp": case "history": case "cv": case "hk": case "cr": return true;
                default: return false;
            }
        }

        static HashSet<string> Kume(object o)
        {
            var h = new HashSet<string>();
            if (o is List<object> l) foreach (var x in l) if (x is string s) h.Add(s);
            return h;
        }

        internal void HaklarYaz(JsonDeger hk)
        {
            if (hk.Tur != JsonTur.Dizi) return;
            Ham["hk"] = hk.Kopya();
            Haklar = Kume(Ham["hk"]);
        }

        internal void SezonCercevesiYaz(JsonDeger cv) { Ham["cv"] = cv.Kopya(); SezonCerceveleri = Kume(Ham["cv"]); }

        internal void CerceveYaz(string c) { Ham["cr"] = c; }

        /// <summary>Kaydedilecek bütün kayıt (web/game.js hesapVeri).</summary>
        internal Dictionary<string, object> Kayit(object arkadaslar)
        {
            var o = new Dictionary<string, object>(Ham);
            o["ay"] = new Dictionary<string, object> { ["t"] = AyarZamani, ["s"] = Ayarlar ?? new Dictionary<string, object>(), ["f"] = arkadaslar };
            Kirli = false;
            return o;
        }
        internal void KayitOlmadi() { if (!Kirli) { Kirli = true; KirliMs = AgSaat.Ms; } }
    }
}
