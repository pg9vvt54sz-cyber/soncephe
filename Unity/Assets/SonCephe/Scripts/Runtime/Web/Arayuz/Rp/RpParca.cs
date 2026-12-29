using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>RP ekranlarının ortak çizimleri ve renkleri (web/stil149.css).</summary>
    static class RpParca
    {
        public const string Pm = "#ff5fb0", Pembe = "linear-gradient(#ff86c4,#e0439a)", Mor = "rgba(92,40,108,.86)", Dolgu = "linear-gradient(90deg,#c9b6ff,#ff5fb0 60%,#ffd2c0)";
        public static readonly string[] Nadirlik = { "", "Sıradan", "Nadir", "Destansı", "Efsane", "Kraliçe" };
        static readonly string[] N = { "#8f7fa6", "#8f7fa6", "#7fb6ff", "#c792ff", "#ff85c8", "#ffc3a6" }, Kk = { "#4b3a5c", "#4b3a5c", "#234a83", "#562a8c", "#8a2166", "#a83a6c" };
        public static string Renk(int n) => N[Math.Max(0, Math.Min(5, n))];
        public static string TurAdi(string t)
        {
            switch (t) { case "desen": return "Silah deseni"; case "sandik": return "Ölüm sandığı deseni"; case "eldiven": return "Eldiven"; case "giysi": return "Kıyafet"; case "canta": return "Çanta"; case "parasut": return "Paraşüt"; case "avatar": return "Profil fotoğrafı"; case "arka": return "Profil arka planı"; case "unvan": return "Ünvan"; case "emoji": return "Emoji"; case "cerceve": return "Profil çerçevesi"; case "bicak": return "Bıçak"; case "arac": return "Araç görünümü"; case "silah": return "Silah görünümü"; case "dans": return "Dans"; case "uc": return "Alınca bakiyene eklenir"; case "tac": return "Taç"; case "kanat": return "Kanat"; case "kiyafet": return "Kadın kıyafeti"; }
            return "";
        }
        public static string Kutu(int n) => $"linear-gradient(150deg,rgba(29,10,38,.28),transparent),linear-gradient(rgba(255,255,255,.04),rgba(0,0,0,.12)),{Kk[Math.Max(0, Math.Min(5, n))]}";
        public static Dugum Dugme(string y, Action a, float u, bool koyu = false, float boy = 34, float yazi = 13) => Dugum.Yaz(y, yazi * u, Tip.C7, koyu ? "#ffe3f2" : "#fff").Lh(1).Ara(.4f).Tek().YOrta().YGolge("0 1px 1px rgba(90,8,60,.6)").Ic(0, 14 * u).Boy(boy * u).Kucul(0).Kose(4 * u).Zemin(koyu ? Mor : Pembe).Tikla(a);
        /// <summary>Etkin değilken web'deki gibi soluk.</summary>
        public static Dugum Etkin(Dugum d, bool e) => e ? d : d.Etkin(false).Zemin("rgba(80,54,92,.6)").Saydam(.45f);
        public static string AnaHak(RpOdulu o) => o.Uc > 0 ? "uc" : o.Anahtarlar.Length > 0 ? o.Anahtarlar[o.Anahtarlar.Length - 1] : "";
        public static Dugum Resim(RpOdulu o, float en, float boy, string foto) => EsyaResim.Hak(AnaHak(o), en, boy, o.Uc, foto);
        public static readonly Func<float, float, float[]> Altigen = (w, h) => new[] { w / 2, 0, w, h * .25f, w, h * .75f, w / 2, h, 0, h * .75f, 0, h * .25f };
        public static Dugum Rozet(string yazi, float u) => Dugum.Satir(Dugum.Satir(Dugum.Yaz(yazi, 24 * u, Tip.C7, "#fff").Lh(1).Tek()).Ortala().En(45 * u).Boy(49 * u).Zemin("linear-gradient(#5a1a5c,#2c0c3a)").Cokgen(Altigen)).Ortala().En(50 * u).Boy(54 * u).Kucul(0).Zemin("linear-gradient(150deg,#fff0f8,#ffa9d6 32%,#d8468f 68%,#ffd9c8)").Cokgen(Altigen);
        /// <summary>Kazanılan ödül kartı: resim ve ad.</summary>
        public static Dugum Kart(RpOdulu o, float u, string foto, int seviye = 0) => Dugum.Sutun(Dugum.Satir(Resim(o, 90 * u, 58 * u, foto)).Ortala().Boy(62 * u), Dugum.Satir(Dugum.Yaz(o.Uc > 0 ? Kit.Sayi(o.Uc) + " UC" : o.Ad, 11.5f * u, Tip.C6, "#fff").Lh(1.05f).YOrta().Satirlar(2)).Ortala().Esne().Ic(0, 4)).En(104 * u).Boy(94 * u).Kucul(0).Kose(3 * u).Zemin(Kutu(o.Nadirlik)).KenarA(2.5f * u, Renk(o.Nadirlik)).Kirp().Ekle(seviye > 0 ? Dugum.Yaz(seviye.ToString(), 10 * u, Tip.C7, "#fff").Lh(1.3f).Tek().Ic(0, 4).Mutlak(3, float.NaN, float.NaN, 3).Kose(6).Zemin("#43204f") : null);
        /// <summary>UC ödülleri tek kartta toplanır.</summary>
        public static List<RpOdulu> Topla(IEnumerable<RpOdulu> L) { var y = new List<RpOdulu>(); int uc = 0; foreach (var o in L) if (o.Uc > 0) uc += o.Uc; else y.Add(o); if (uc > 0) y.Insert(0, new RpOdulu { Anahtarlar = new[] { "uc" }, Tur = "uc", Ad = Kit.Sayi(uc) + " UC", Nadirlik = 2, Uc = uc }); return y; }
        /// <summary>Kutlamada uçuşan kelebekler.</summary>
        public static void Kelebekler(Dugum kap, int n, float en, float boy) { for (int i = 0; i < n; i++) { double a = i * 137.5 * Math.PI / 180; float r = (26 + i * 29 % 40) / 100f * boy, s = .5f + i * 7 % 10 / 12f; kap.Ekle(Dugum.Res("Arayuz/Rp/em_kelebek", Sigdir.Icer).En(26 * s).Boy(22 * s).Mutlak(boy / 2 + (float)Math.Sin(a) * r, float.NaN, float.NaN, en / 2 + (float)Math.Cos(a) * r).Don(i * 47 % 60 - 30).Canlandir(Canli.Buyu, .8f, i % 7 * .07f)); } }
    }

    /// <summary>RP penceresi: karartılmış zemin üstünde kutu ya da kutlama.</summary>
    public sealed class RpPencere : OyunEkrani
    {
        public Func<RpPencere, Dugum> kur; public int kelebek; public float sure; public bool dokunKapat; public Action kapaninca; double t0; float K => Math.Min(1.7f, Math.Max(.76f, Y.Boy / 414f));
        public override bool Kaplar => false; public override int Kat => 110; public override Konu Konular => Konu.Rp;
        public override void Acildi() => t0 = Y.Zaman;
        public override void Saniye() { if (sure > 0 && Y.Zaman - t0 >= sure) Kapat(); }
        public override void Kapandi() { if (kapaninca != null) kapaninca(); }
        public override Dugum Ciz() { var d = Dugum.Sutun().Ortala().Zemin("rgba(16,3,26,.74)").Tikla(() => { if (dokunKapat) Kapat(); }, true); RpParca.Kelebekler(d, kelebek, Y.En, Y.Boy); return d.Ekle(kur(this)); }
        /// <summary>Başlık, yazı ve düğmeli kutu.</summary>
        public static Dugum Kutu(float u, string baslik, params Dugum[] c) => Dugum.Sutun(Dugum.Yaz(baslik, 19 * u, Tip.C7, "#ffc0e0").Lh(1.1f).Ara(.9f).YOrta()).Ekle(c).Bosluk(13 * u).Ic(20 * u, 22 * u).En(380 * u).Zemin("linear-gradient(160deg,#4d1a58,#2a0d38)").Kenar(1, "rgba(255,190,226,.45)").Kose(6 * u).Tikla(() => { }, true);
        public static Dugum Yazi(float u, string s) => Dugum.Yaz(s, 17 * u, Tip.C6, "#fff4f8").Lh(1.3f).YOrta();
    }
}
