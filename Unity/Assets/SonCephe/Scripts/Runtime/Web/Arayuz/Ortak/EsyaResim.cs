using System;
using System.Collections.Generic;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Eşya, desen ve ödüllerin küçük resimleri. Desenler eşya başına tek atlastadır (web/desen.js desenResim); ödül anahtarı web/rpui.js rpResim ile aynı okunur.</summary>
    public static class EsyaResim
    {
        struct Goz { public string dosya; public float x, y, w, h; }
        static Dictionary<string, Goz> R, Z; static Dictionary<string, string> U, A; static string[] emAd, emKod;
        static void Hazirla()
        {
            if (R != null) return; R = new Dictionary<string, Goz>(StringComparer.Ordinal); Z = new Dictionary<string, Goz>(StringComparer.Ordinal);
            foreach (var s in DesenResimVerisi.Resim.Split('\n')) { var p = s.Split(';'); float sx = int.Parse(p[3]), sy = int.Parse(p[5]); R[p[0]] = new Goz { dosya = "Arayuz/" + p[1], x = int.Parse(p[2]) / sx, y = int.Parse(p[4]) / sy, w = 1 / sx, h = 1 / sy }; }
            foreach (var s in DesenResimVerisi.Serit.Split('\n')) { var p = s.Split(';'); float n = int.Parse(p[3]); Z[p[0]] = new Goz { dosya = p[1] == "RP" ? "" : "Arayuz/Desen/" + p[1], y = int.Parse(p[2]) / n, w = 1, h = 1 / n }; }
            U = Tablo(DesenResimVerisi.Unvan); A = Tablo(DesenResimVerisi.Arac); var e = DesenResimVerisi.Emoji.Split('|'); emKod = new string[e.Length]; emAd = new string[e.Length]; for (int i = 0; i < e.Length; i++) { int n = e[i].IndexOf(';'); emKod[i] = e[i].Substring(0, n); emAd[i] = e[i].Substring(n + 1); }
        }
        static Dictionary<string, string> Tablo(string s) { var d = new Dictionary<string, string>(StringComparer.Ordinal); foreach (var x in s.Split('|')) { int n = x.IndexOf(';'); d[x.Substring(0, n)] = x.Substring(n + 1); } return d; }
        static Dugum Ciz(Goz g, Sigdir s) { var d = Dugum.Res(g.dosya, s); if (g.w < 1 || g.h < 1) d.Kesit(g.x, g.y, g.w, g.h); return d; }

        /// <summary>Bir eşyanın verilen desenle küçük resmi. esya: silah adı, "b_avci", "kasa", "eldiven", "Bomba", "Sis"; desen boşsa standart.</summary>
        public static Dugum Desen(string esya, string desen) { Hazirla(); if (R.TryGetValue(esya + "|" + (desen ?? ""), out var g) || R.TryGetValue(esya + "|", out g)) return Ciz(g, Sigdir.Icer); return new Dugum(); }
        /// <summary>Desenin renk şeridi (kart zemini).</summary>
        public static Dugum Serit(string desen) { Hazirla(); if (desen == null || !Z.TryGetValue(desen, out var g)) return null; return g.dosya.Length == 0 ? new Dugum().Zemin("linear-gradient(100deg,#7a1f58,#e65cae 26%,#ffd3ea 44%,#f58ac6 58%,#c2368c 80%,#5c1546)") : Ciz(g, Sigdir.Doldur); }
        public static string UnvanAdi(string id) { Hazirla(); return id != null && U.TryGetValue(id, out var s) ? s : ""; }
        public static string AracAdi(string id) { Hazirla(); return id != null && A.TryGetValue(id, out var s) ? s : id ?? ""; }
        public static int EmojiSayisi { get { Hazirla(); return emKod.Length; } }
        public static string EmojiKodu(int i) { Hazirla(); return emKod[i]; }
        public static string EmojiAdi(int i) { Hazirla(); return emAd[i]; }
        public static string EmojiAdres(int i) { Hazirla(); return "Arayuz/Rp/em_" + emKod[i]; }

        /// <summary>Hak anahtarının ("d.gece", "y.ust.x", "o.M416.6", "v.gul", "uc") resmi; verilen kutuyu doldurur. foto: çerçeve ödülünde görünen fotoğraf.</summary>
        public static Dugum Hak(string k, float en, float boy, long uc = 0, string foto = null)
        {
            var p = (k ?? "").Split('.'); string h = p[0], a = p.Length > 1 ? p[1] : "", b = p.Length > 2 ? p[2] : ""; float m = Math.Min(en, boy); Dugum d;
            switch (h)
            {
                case "d": d = Desen("M416", a); break; case "k": d = Desen("kasa", a); break; case "e": d = Desen("eldiven", a); break; case "b": d = Desen("b_" + a, ""); break;
                case "o": d = b != "6" ? Desen(a, a + "." + b) : Dugum.Res("Arayuz/Rp/" + a.ToLowerInvariant() + "_ikon", Sigdir.Icer); break;
                case "a": d = Dugum.Res(a == "PembeCabrio" ? "Arayuz/Rp/cabrio_ikon" : "Arayuz/Esya/arac_" + a, Sigdir.Icer); break;
                case "y": d = Dugum.Res("Arayuz/Esya/" + a + "_" + b, Sigdir.Icer); break; case "j": d = Dugum.Res("Arayuz/Rp/dans_ikon", Sigdir.Icer); break;
                case "v": return Dugum.Satir(Dugum.Res("Arayuz/Rp/av_" + a).Kare(m).Kose(m / 2)).Ortala().En(en).Boy(boy);
                case "g": return Dugum.Satir(Dugum.Res("Arayuz/Rp/ar_" + a).En(en).Boy(boy * .86f).Kose(2)).Ortala().En(en).Boy(boy);
                case "m": d = Dugum.Res("Arayuz/Rp/em_" + a, Sigdir.Icer); break;
                case "c": return Dugum.Satir(Oge.Avatar(m * .82f, foto ?? Oge.VarsayilanFoto, "", "", a)).Ortala().En(en).Boy(boy);
                case "u": return Dugum.Satir(Dugum.Yaz(UnvanAdi(a), Math.Min(15, boy * .3f), Tip.C7, "#ffe3f2").Lh(1.05f).YOrta().EnCok(en)).Ortala().En(en).Boy(boy);
                case "uc": return Dugum.Sutun(Dugum.Res("Arayuz/Uc/uc", Sigdir.Icer).En(en).Boy(boy * .62f), Dugum.Yaz(Kit.Sayi(uc), boy * .4f, Tip.C7, "#ffd76a").Lh(1).Tek().YOrta().YGolge("0 1px 3px #000")).Ortala().En(en).Boy(boy);
                default: return new Dugum().En(en).Boy(boy);
            }
            return d.En(en).Boy(boy);
        }
        /// <summary>Hak bir 3B modelle gösterilebilir mi (web/rpsahne.js ucBoyutlu).</summary>
        public static bool UcBoyutlu(string k) { char h = string.IsNullOrEmpty(k) ? ' ' : k[0]; return k != null && k.Length > 1 && k[1] == '.' && "odkebayj".IndexOf(h) >= 0; }
    }
}
