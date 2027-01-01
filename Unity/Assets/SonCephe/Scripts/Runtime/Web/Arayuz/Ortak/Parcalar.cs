using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Oyuncu sayfalarının ortak parçaları: rütbe rozeti, çerçeveli avatar, bayrak, klan simgesi, UC yazısı (web/kademe.js, bayrak.js, ajans.js).</summary>
    public static class Oge
    {
        // ---------------------------------------------------------------- görsel adresleri
        /// <summary>Web'deki "img/rp/av_gul.webp" → içerik adresi "Arayuz/Rp/av_gul". Tanınmayan yol boş döner.</summary>
        public static string Img(string yol)
        {
            if (string.IsNullOrEmpty(yol) || !yol.StartsWith("img/", StringComparison.Ordinal)) return ""; string s = yol.Substring(4); int n = s.LastIndexOf('.'), b = s.LastIndexOf('/'); string ad = s.Substring(b + 1, (n < 0 ? s.Length : n) - b - 1), k = b < 0 ? "" : s.Substring(0, b);
            switch (k) { case "esya": return "Arayuz/Esya/" + ad; case "rp": return "Arayuz/Rp/" + ad; case "uc": return "Arayuz/Uc/" + ad; case "rutbe": return "Arayuz/Rutbe/" + ad; case "desen": return "Arayuz/Desen/" + ad; case "salon": return "Arayuz/Kart/" + ad; case "": return (ad.StartsWith("lobi_", StringComparison.Ordinal) ? "Arayuz/Lobi/" : "Arayuz/Kart/") + ad; }
            return "";
        }
        public const string VarsayilanFoto = "Arayuz/Kart/avatar";
        public static string Foto(string prof) { string a = Img(prof); return a.Length > 0 ? a : VarsayilanFoto; }

        // ---------------------------------------------------------------- rütbe rozeti
        static readonly string[] GrupRenk = { "#d98a4e", "#d3dbe6", "#ffc84a", "#6fd8ff", "#3fd878", "#b877ff", "#ff5a3c", "#4f9dff", "#ffb02e", "#ff4a4a" };
        static readonly string[] KurdeleRenk = { "#7c4a26", "#59636f", "#8a6410", "#17748f", "#157040", "#6a35a3", "#9d2f1b", "#285a9e", "#94600c", "#8d1a24" };
        /// <summary>Rozetin altındaki ad kurdelesinin rengi.</summary>
        public static string RutbeKurdele(int k) => KurdeleRenk[Kademe.Grup(k)];
        public static string RutbeRengi(int k) => GrupRenk[Kademe.Grup(k)];
        /// <summary>Küçük rozet; 34 px ve üstünde altında kademe sayısı yazar.</summary>
        public static Dugum Rozet(int k, float b, bool yazili = true)
        {
            int g = Kademe.Grup(k); string n = Kademe.AltNo(k);
            var d = new Dugum().Kare(b).Kucul(0).Ekle(Dugum.Res("Arayuz/Rutbe/" + (b > 110 ? "rozet4" : b > 44 ? "rozetb" : "rozet"), Sigdir.Doldur).Kesit(g % 5 * .2f, g / 5 * .5f, .2f, .5f).Dolu());
            if (yazili && b >= 34 && n.Length > 0) { bool y = n[0] == '★'; float f = Math.Max(9, b * .17f); d.Ekle(Dugum.Satir(y ? Dugum.Sim("yildiz", f * .95f, "#fff3cf") : null, Dugum.Yaz(y ? n.Substring(1) : n, f, Tip.O7, "#fff3cf").Lh(1.35f).Tek()).Ortala().Bosluk(1).Ic(0, f * .4f).EnAz(b * .34f).Zemin("linear-gradient(#2b323b,#11151a)").Kenar(1, "rgba(255,220,140,.6)").Kose(3).Yer(default, default, -b * .04f, new Olcu(0, 50)).Otele(-50, 0)); }
            return d;
        }

        // ---------------------------------------------------------------- avatar ve çerçeve
        static readonly string[] HarfRenk = { "#3f6f9e", "#8a5a2c", "#4d7a48", "#8b3f3a", "#5b5394", "#2f7f7a", "#96702a", "#6a6f78" };
        static int KareYeri(string c) { switch (c) { case "elmas": return 0; case "tac": return 1; case "ashakim": return 2; case "fatih": return 3; } return -1; }
        static int RpYeri(string c) { switch (c) { case "kelebek": return 0; case "ractac": return 1; case "sezon1": return 2; } return -1; }
        /// <summary>Yuvarlak (çerçevesiz) ya da kare çerçeveli avatar. foto boşsa baş harfi yazar. tam: büyük gösterimde ışıklı.</summary>
        public static Dugum Avatar(float b, string foto, string gid, string ad, string cerceve, int sezonNo = 0, bool tam = false)
        {
            string cAd = "", ck = cerceve ?? ""; int damga = 0, yer = -1; bool rp = false; { int n = ck.IndexOf('.'); if (n > 0) { int.TryParse(ck.Substring(n + 1), out damga); cAd = ck.Substring(0, n); } else cAd = ck; yer = KareYeri(cAd); if (yer < 0) { yer = RpYeri(cAd); rp = yer >= 0; } }
            var d = new Dugum().Kare(b).Kucul(0); bool c = yer >= 0; float f = c ? b * .68f * 1.07f : b * .92f, o = (b - f) / 2; Dugum yuz;
            if (!string.IsNullOrEmpty(foto)) yuz = Dugum.Res(foto).ResimYer(.5f, c ? .12f : .15f);
            else { int h = 7; foreach (char x in gid ?? "") h = unchecked(h * 31 + x); yuz = Dugum.Satir(Dugum.Yaz(Kit.Buyuk(string.IsNullOrEmpty(ad) ? "?" : ad.Substring(0, 1)), f * .5f, Tip.O7, "#fff").Lh(1).Tek()).Ortala().Zemin(HarfRenk[(int)((uint)h % 8)]); }
            d.Ekle(yuz.Kare(f).Mutlak(o, float.NaN, float.NaN, o).Kose(c ? f * .04f : f / 2)); if (!c) { yuz.Golge("0 0 0 2px #7d8893"); return d; }
            float q = b * .68f * 1.768f, p = (b - q) / 2; string isik = cAd == "tac" ? "#a64bff" : cAd == "ashakim" ? "#ff3a2c" : cAd == "fatih" ? "#ffb52e" : rp ? "#ff6cc0" : "#58d6ff";
            var cer = new Dugum().Kare(q).Mutlak(p, float.NaN, float.NaN, p); if (tam) cer.Ekle(new Dugum().Yer(new Olcu(0, 17), new Olcu(0, 17), new Olcu(0, 17), new Olcu(0, 17)).Kose(q * .05f).Golge($"0 0 {F(q * .08f)}px {F(q * .02f)}px {isik}").Saydam(.35f).Canlandir(Canli.Nabiz, 3));
            cer.Ekle(Dugum.Res(rp ? tam ? "Arayuz/Rp/cer" : "Arayuz/Rp/cerk" : tam ? "Arayuz/Rutbe/cer4" : "Arayuz/Rutbe/cer4k", Sigdir.Doldur).Kesit(yer % 2 * .5f, yer / 2 * .5f, .5f, .5f).Dolu());
            int no = damga > 0 ? damga : cAd == "fatih" ? sezonNo : 0; if (no > 0) cer.Ekle(Plaka(cAd, no, q * (tam ? .42f : .7f)).Yer(new Olcu(0, 83.9f), default, default, new Olcu(0, 50)).Otele(-50, -50));
            return d.Ekle(cer);
        }
        /// <summary>Yalnız çerçeve ("tac.1"); yoksa null.</summary>
        public static Dugum Cerceve(string c, float b, int sezonNo = 0)
        {
            if (!Kademe.CerceveCoz(c, out string a, out _, out int s)) return null; int y = KareYeri(a); bool rp = y < 0; if (rp) y = RpYeri(a); if (y < 0) return null;
            var d = new Dugum().Kare(b).Kucul(0).Ekle(Dugum.Res(rp ? "Arayuz/Rp/cerk" : "Arayuz/Rutbe/cer4k", Sigdir.Doldur).Kesit(y % 2 * .5f, y / 2 * .5f, .5f, .5f).Dolu()); if (s == 0 && a == "fatih") s = sezonNo;
            return s > 0 ? d.Ekle(Plaka(a, s, b * .7f).Yer(new Olcu(0, 83.9f), default, default, new Olcu(0, 50)).Otele(-50, -50)) : d;
        }
        static string F(float v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        static readonly string[] Plk = { "bronz", "gumus", "altin", "platin", "elmas", "tac", "ashakim", "fatih" };
        static Dugum Plaka(string a, int n, float en)
        {
            int i = Math.Max(0, Array.IndexOf(Plk, a)), l = n.ToString().Length; float f = (l < 2 ? 23 : l < 3 ? 22 : l < 4 ? 19.5f : 16.5f) * en / 95;
            return Dugum.Satir(Dugum.Yaz("S" + n, f, Tip.O7, "#ffe9ad").Lh(1).Tek().YGolge("0 0 1px #120800,0 1px 1px #120800").Ustte()).Ortala().En(en).Boy(en * 31.6f / 95).Basa(Dugum.Res("Arayuz/Rutbe/plaka", Sigdir.Doldur).Kesit(0, i * .125f, 1, .125f).Dolu());
        }
        /// <summary>Kendi avatarın: fotoğraf ve seçili çerçeve profilden.</summary>
        public static Dugum Benim(AgIstemci a, float b, bool tam = false) => Avatar(b, Foto(a.Profil.Metin("foto")), a.Hesap.Bilgi.Gid, a.Profil.Ad, Kademe.CerceveGor(a.Profil), a.Rutbe.SezonNo, tam);

        // ---------------------------------------------------------------- bayrak
        static readonly string[] Kodlar = UlkeVerisi.Kod.Split(' '), Adlar = UlkeVerisi.Ad.Split('|'); static Dictionary<string, int> ulkeNo;
        static int Ulke(string k) { if (ulkeNo == null) { ulkeNo = new Dictionary<string, int>(); for (int i = 0; i < Kodlar.Length; i++) ulkeNo[Kodlar[i]] = i; } return !string.IsNullOrEmpty(k) && ulkeNo.TryGetValue(k.ToLowerInvariant(), out int n) ? n : -1; }
        /// <summary>Ülke bilinmiyorsa null: hiçbir şey çizilmez.</summary>
        public static Dugum Bayrak(string kod, float boy) { int n = Ulke(kod); if (n < 0) return null; int st = (Kodlar.Length + 15) / 16; return Dugum.Res("Arayuz/Kart/bayrak", Sigdir.Doldur).Kesit(n % 16 / 16f, n / 16 / (float)st, 1 / 16f, 1f / st).En(boy * 4 / 3).Boy(boy).Kucul(0).Kose(1.5f); }
        public static string UlkeAdi(string kod) { int n = Ulke(kod); return n < 0 ? "" : Adlar[n]; }
        /// <summary>Seçim listesi: adı bilinen ülkeler, Türkçe sırayla (kod, ad).</summary>
        public static List<(string kod, string ad)> Ulkeler()
        {
            var L = new List<(string, string)>(); for (int i = 0; i < Kodlar.Length; i++) if (Adlar[i] != Kodlar[i].ToUpperInvariant()) L.Add((Kodlar[i], Adlar[i])); L.Sort((x, y) => Karsilastir(x.Item2, y.Item2)); return L;
        }
        const string Sira = "abcçdefgğhıijklmnoöpqrsştuüvwxyz";
        /// <summary>Türkçe harf sırası (cihazın diline bağlı değildir).</summary>
        public static int Karsilastir(string a, string b)
        {
            for (int i = 0; i < a.Length && i < b.Length; i++) { char x = Kucuk(a[i]), y = Kucuk(b[i]); if (x == y) continue; int m = Sira.IndexOf(x), n = Sira.IndexOf(y); return m >= 0 && n >= 0 ? m - n : m >= 0 ? 1 : n >= 0 ? -1 : x - y; }
            return a.Length - b.Length;
        }
        static char Kucuk(char c) => c == 'I' ? 'ı' : c == 'İ' ? 'i' : char.ToLowerInvariant(c);
        /// <summary>Türkçe küçük harf; aramada kullanılır.</summary>
        public static string Kucult(string s) { var b = new char[s.Length]; for (int i = 0; i < b.Length; i++) b[i] = Kucuk(s[i]); return new string(b); }

        // ---------------------------------------------------------------- klan simgesi
        public static readonly string[] KlanRenk = { "#ffffff", "#ffc94d", "#ff8a2a", "#e2483d", "#d23f7c", "#8b5cf0", "#3f7ff0", "#2bb3d9", "#2bb58a", "#7ac142", "#8c97a3", "#1b2027" };
        public const int KlanSimgeSayisi = 16;
        /// <summary>logo: simge, simge rengi, zemin rengi.</summary>
        public static Dugum KlanLogo(int[] l, float b)
        {
            int s = l != null && l.Length > 0 && l[0] >= 0 && l[0] < KlanSimgeSayisi ? l[0] : 0, r = l != null && l.Length > 1 && l[1] >= 0 && l[1] < 12 ? l[1] : 0, z = l != null && l.Length > 2 && l[2] >= 0 && l[2] < 12 ? l[2] : 11;
            return new Dugum().Kare(b).Kucul(0).Ekle(Dugum.Sim("klan_zemin", b, KlanRenk[z]).Mutlak(0, float.NaN, float.NaN, 0), Dugum.Sim("klan_kenar", b, KlanRenk[r]).Mutlak(0, float.NaN, float.NaN, 0), Dugum.Sim("klan_s" + s, b, KlanRenk[r]).Mutlak(0, float.NaN, float.NaN, 0));
        }

        static readonly string[] Roller = { "Üye", "Yönetici", "Klan lideri" };
        public static string RolAdi(int r) => Roller[r < 0 || r > 2 ? 0 : r];

        // ---------------------------------------------------------------- küçük parçalar
        /// <summary>UC simgesi (web .ucI: 22,7 × 12,7).</summary>
        public static Dugum UcSimge(float boy = 12.7f) => Dugum.Res("Arayuz/Uc/uc", Sigdir.Icer).En(boy * 1.79f).Boy(boy).Kucul(0);
        /// <summary>UC simgesi ve sayısı.</summary>
        public static Dugum Uc(double n, float boy = 14, string renk = "#fff") => Dugum.Satir(UcSimge(boy * .88f), Dugum.Yaz(Kit.Sayi(n), boy, Tip.C7, renk).Lh(1).Ara(.3f).Tek()).Diz(Hiza.Orta).Bosluk(boy * .33f).Kucul(0);
        /// <summary>Bilgisayardan oynayan (web .pcR).</summary>
        public static Dugum Pc() => Dugum.Yaz("PC", 9, Tip.B7, "#cfe3ff").Lh(1.3f).Tek().Ic(0, 3).Kose(2).Zemin("rgba(60,110,180,.55)").Kucul(0);
        /// <summary>Kırmızı sayı işareti; n 0 ise null.</summary>
        public static Dugum Isaret(int n, float boy = 11) => n <= 0 ? null : Dugum.Yaz(Math.Min(99, n).ToString(), boy, Tip.B7, "#fff").Lh(1).Tek().YOrta().Ic(boy * .25f, boy * .4f).EnAz(boy * 1.5f).Kose(boy).Zemin("#e5483b").Kucul(0);
        /// <summary>Web'deki .panel .box penceresi: başlık, KAPAT ve kaydırılan içerik.</summary>
        public static Dugum Kutu(ArayuzYonetici y, string baslik, Action kapat, float en, string kaydirma, params Dugum[] icerik) =>
            Dugum.Sutun(Dugum.Sutun(
                Dugum.Satir(Dugum.Yaz(baslik, 18, Tip.O7, Tema.Altin).Lh(1.3f), Kit.Dugme("KAPAT", kapat, 34)).Dagit(Dagit.Arasi).Diz(Hiza.Orta).Bosluk(10).Dis(0, 0, 4, 0).Kucul(0),
                Dugum.Sutun(icerik).Kaydir(kaydirma).Kucul(1)).Ic(12, 14).En(Math.Min(en, y.En - 32)).BoyCok(y.Boy * .84f).Zemin("#15181c").Kenar(1, Tema.Cizgi).Kose(14).Golge("0 20px 60px rgba(0,0,0,.6)").Tikla(() => { }, true))
            .Ortala().Ic(16).Zemin("rgba(0,0,0,.55)").Tikla(kapat, true);
        /// <summary>"az önce", "5 dk önce", "3 sa önce", "2 gün önce".</summary>
        public static string Once(double simdi, double t) { double d = (simdi - t) / 60000; return d < 1 ? "az önce" : d < 60 ? (int)d + " dk önce" : d < 1440 ? (int)(d / 60) + " sa önce" : (int)(d / 1440) + " gün önce"; }
        static readonly string[] Aylar = { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" };
        public static DateTime Tarih(double ms) => DateTime.UnixEpoch.AddMilliseconds(ms).ToLocalTime();
        public static string GunAy(double ms) { var d = Tarih(ms); return d.Day + " " + Aylar[d.Month - 1]; }
        public static string Saat(double ms) => Tarih(ms).ToString("HH:mm", System.Globalization.CultureInfo.InvariantCulture);
    }
}
