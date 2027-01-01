using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Envanterde görünen bir eşya: d desen, k sandık, e eldiven deseni, b bıçak modeli, y giysi, s silah, a araç, c karakter.</summary>
    public sealed class Esya
    {
        public char Tur; public string Bolum, Id, Ad, Harf, Renk, Hak; public int Sn, Rp; string oz;
        /// <summary>D destansı ya da parlak desen, V vitrin deseni, S sade desen ya da sivil giysi, E kısa etek, A ayrı aksesuar, O kişisel karakter.</summary>
        public bool Var(char c) => oz.IndexOf(c) >= 0;
        public int Koltuk => oz.Length > 0 && char.IsDigit(oz[0]) ? oz[0] - '0' : 0;
        /// <summary>Listeye başta eklenen "Standart" öğesi.</summary>
        public Esya Duz() { oz = ""; return this; }
        internal static Esya Coz(string s) { var p = s.Split(';'); return new Esya { Tur = p[0][0], Bolum = p[1], Id = p[2], Ad = p[3], Harf = p[4], Sn = int.Parse(p[5]), Rp = int.Parse(p[6]), Renk = p[7], oz = p[8], Hak = p[9] }; }
        /// <summary>Mağaza sandığından çıkan türler (web/desen.js magazada, sunucu/sans.js TUM): iki kırmızı silah deseni, eldivenler, giysiler.</summary>
        public bool Magazada => Sn > 0 && Rp == 0 && Hak.Length > 1 && Hak[1] == '.' && (Hak[0] == 'o' || Hak[0] == 'e' || Hak[0] == 'y');
        /// <summary>Nasıl açıldığı (web/desen.js sartYazi).</summary>
        public string Sart => Rp > 0 ? Tur == 'y' ? "RP Sezon 01 ödülü" : $"RP Sezon 01 · {Rp}. seviye ödülü" : Sn > 0 ? EsyaKatalogu.Nadirlik[Math.Min(5, Sn)] + (Magazada ? " · Mağaza sandığından çıkar" : " · şu an mağazada yok") : "Herkese açık";
    }

    /// <summary>Eşya tabloları; web'deki desen.js, kiyafet.js, arac.js ve karakterler.js'ten üretilir.</summary>
    public static class EsyaKatalogu
    {
        public static readonly string[] Nadirlik = { "", "Sıradan", "Nadir", "Destansı", "Efsane", "Kızıl Efsane" };
        /// <summary>Desen kodundaki silah sırası (web/desen.js SIRA); değişmez.</summary>
        public static readonly string[] Silahlar = { "M416", "AKM", "M1911", "M16", "KSR29", "R870", "M60", "VZ61", "AUG", "Groza", "AWM", "M249", "Uzi", "UMP", "Kar98", "M24" };
        /// <summary>Kuşam kodundaki sıra (web/kiyafet.js SIRA). "sac" oyundan kalkan yerdir, hep boştur.</summary>
        static readonly string[] EqSira = { "ust", "pantolon", "ayakkabi", "eldiven", "kask", "maske", "gozluk", "canta", "parasut", "aksesuar", "kostum", "tac", "sac", "kanat" };
        static readonly Dictionary<string, string> Eq0 = new Dictionary<string, string> { ["ust"] = "std", ["pantolon"] = "std", ["ayakkabi"] = "std", ["eldiven"] = "std", ["kask"] = "std", ["canta"] = "kucuk_col", ["parasut"] = "haki", ["aksesuar"] = "ilkyardim" };
        static List<Esya> hepsi; static readonly Dictionary<string, List<Esya>> bolum = new Dictionary<string, List<Esya>>(StringComparer.Ordinal); static readonly Dictionary<string, Esya> hak = new Dictionary<string, Esya>(StringComparer.Ordinal), kimlik = new Dictionary<string, Esya>(StringComparer.Ordinal);
        static void Hazirla()
        {
            if (hepsi != null) return; hepsi = new List<Esya>(); foreach (var s in EsyaKatalogVerisi.Hepsi.Split('\n')) { var e = Esya.Coz(s); hepsi.Add(e); string b = e.Tur == 'd' || e.Tur == 'a' || e.Tur == 'y' || e.Tur == 's' ? e.Tur + ":" + e.Bolum : e.Tur + ":"; if (!bolum.TryGetValue(b, out var l)) bolum[b] = l = new List<Esya>(); l.Add(e); if (e.Hak.Length > 0 && !hak.ContainsKey(e.Hak)) hak[e.Hak] = e; string k = e.Tur + ":" + (e.Tur == 'y' ? e.Bolum + "." : "") + e.Id; if (!kimlik.ContainsKey(k)) kimlik[k] = e; }
        }
        static readonly List<Esya> Bos = new List<Esya>();
        public static List<Esya> Hepsi { get { Hazirla(); return hepsi; } }
        /// <summary>Türün bölümü: "d:" ortak desenler, "d:M416" o silahın kendi desenleri, "y:ust", "s:tufek", "a:sedan", "k:", "e:", "b:", "c:".</summary>
        public static List<Esya> Bolum(string b) { Hazirla(); return bolum.TryGetValue(b, out var l) ? l : Bos; }
        public static Esya Hak(string anahtar) { Hazirla(); return anahtar != null && hak.TryGetValue(anahtar, out var e) ? e : null; }
        /// <summary>"d:gece", "y:ust.std", "s:M416", "a:Toros", "c:Can".</summary>
        public static Esya Bul(string k) { Hazirla(); return k != null && kimlik.TryGetValue(k, out var e) ? e : null; }
        /// <summary>Eşyaya takılabilen desenler: önce kendisininkiler, sonra ortak olanlar.</summary>
        public static List<Esya> Desenler(string ad) { var l = new List<Esya>(Bolum("d:" + ad)); if (ad != "Bomba" && ad != "Sis") l.AddRange(Bolum("d:")); return l; }
        public static bool DesenUygun(string ad, Esya d) => d != null && (d.Bolum.Length == 0 || d.Bolum == ad);
        public static string AdBul(string anahtar) { var e = Hak(anahtar); return e != null ? e.Ad : anahtar != null && anahtar.StartsWith("c.", StringComparison.Ordinal) ? Kademe.CerceveAdi(anahtar.Substring(2)) + " çerçevesi" : ""; }
        internal static string[] KusamSirasi => EqSira;
        internal static string KusamVarsayilan(string k) => Eq0.TryGetValue(k, out var s) ? s : "";
    }

    /// <summary>Oyuncunun kuşandıkları ve kilit kuralları (web/desen.js acikMi, web/kiyafet.js sahipMi, web/garaj.js). Kilidi sunucu da denetler.</summary>
    public sealed class Dolap
    {
        public static readonly string[] Bolgeler = { "ust", "pantolon", "ayakkabi", "eldiven" };
        readonly AgIstemci a; readonly Oturum o; Profil P => a.Profil;
        public Dolap(Oturum o) { this.o = o; a = o.Istemci; }
        bool Ozel => a.Hesap.Bilgi != null && a.Hesap.Bilgi.Ozel;

        public bool Acik(Esya e)
        {
            if (e == null) return false; if (e.Tur == 'c') return !e.Var('O') || o.OzelKarakter == e.Id; if (e.Tur == 's') return true; if (P.HakVar(e.Hak)) return true;
            if (e.Tur == 'y') return e.Rp == 0 && (e.Sn == 0 || Ozel || Kisisel); return e.Sn == 0 || Ozel && e.Rp == 0;
        }
        /// <summary>Kişisel karakter seçiliyken bütün giysiler sahibine açıktır.</summary>
        bool Kisisel { get { var k = EsyaKatalogu.Bul("c:" + P.Karakter); return k != null && k.Var('O') && Acik(k); } }
        public bool Giyer(Esya e) => !e.Var('E') || P.Karakter != "Can" && P.Karakter != "Ali";

        // ---------------------------------------------------------------- giysi
        public string Eq(string k) => P.Kusam.TryGetValue(k, out var v) && v is string s ? s : EsyaKatalogu.KusamVarsayilan(k);
        public bool KopekVar => !P.Kusam.TryGetValue("kopek", out var v) || v is double d && d != 0 || v is int i && i != 0 || v is bool b && b;
        public bool Takili(Esya e)
        {
            if (e.Tur == 's') return P.Silah == e.Id || P.Silah2 == e.Id || e.Bolum == "tabanca" || e.Bolum == "bicak" || e.Bolum == "bomba"; if (e.Bolum == "set") { foreach (var b in Bolgeler) if (Eq(b) != e.Id) return false; return true; }
            return e.Var('A') ? KopekVar : Eq(e.Bolum) == e.Id;
        }
        /// <summary>Takımın bütün parçaları sende mi.</summary>
        public bool Tamam(Esya e) { if (e.Var('D')) return true; if (e.Bolum != "set") return false; foreach (var b in Bolgeler) if (!Acik(EsyaKatalogu.Bul("y:" + b + "." + e.Id))) return false; return true; }
        static bool KostumuCikarir(string b) => b == "set" || b == "maske" || b == "gozluk" || Array.IndexOf(Bolgeler, b) >= 0;
        /// <summary>Giysiyi verilen kuşama uygular (önizleme ve kuşanma aynı kural).</summary>
        public static void Uygula(Dictionary<string, object> eq, Esya e, bool cikar)
        {
            if (e.Bolum == "set") foreach (var b in Bolgeler) eq[b] = e.Id; else if (e.Var('A')) eq[e.Id] = cikar ? 0 : 1; else eq[e.Bolum] = cikar ? "" : e.Id;
            if (cikar) return; if (KostumuCikarir(e.Bolum)) eq["kostum"] = ""; if (e.Bolum == "maske") eq["gozluk"] = ""; if (e.Bolum == "gozluk") eq["maske"] = "";
        }
        public void Giy(Esya e, bool cikar) { if (!Acik(e)) return; Uygula(P.Kusam, e, cikar); P.Isaretle(); }
        public void SilahSec(Esya e, bool ikinci) { string s1 = P.Silah, s2 = P.Silah2; if (ikinci) { if (s1 == e.Id) P.Silah = s2; P.Silah2 = e.Id; } else { if (s2 == e.Id) P.Silah2 = s1; P.Silah = e.Id; } }
        /// <summary>Karakter değişince kilitli parçalar standarda döner.</summary>
        public void KarakterSec(string k) { P.Karakter = k; foreach (var b in EsyaKatalogu.KusamSirasi) { var e = EsyaKatalogu.Bul("y:" + b + "." + Eq(b)); if (e != null && !Acik(e)) P.Kusam[b] = EsyaKatalogu.KusamVarsayilan(b); } P.Isaretle(); }

        // ---------------------------------------------------------------- desen, sandık, bıçak, eldiven, araç
        public string Desen(string ad) { var e = P.Desenler.TryGetValue(ad, out var v) ? DesenBul(ad, v as string) : null; return e != null && Acik(e) ? e.Id : ""; }
        public static Esya DesenBul(string ad, string id) { if (string.IsNullOrEmpty(id)) return null; foreach (var d in EsyaKatalogu.Bolum("d:" + ad)) if (d.Id == id) return d; foreach (var d in EsyaKatalogu.Bolum("d:")) if (d.Id == id) return d; return null; }
        public void DesenYaz(string ad, string id) { if (string.IsNullOrEmpty(id)) P.Desenler.Remove(ad); else if (Acik(DesenBul(ad, id))) P.Desenler[ad] = id; P.Isaretle(); }
        string Secili(string alan, char tur, string yok) { var e = EsyaKatalogu.Bul(tur + ":" + P.Metin(alan)); return e != null && Acik(e) ? e.Id : yok; }
        public string Kasa => Secili("sk", 'k', ""); public string Bicak => Secili("bm", 'b', "komando"); public string Eldiven => Secili("ed", 'e', "");
        public void KasaYaz(string id) => P.Yaz("sk", id); public void BicakYaz(string id) => P.Yaz("bm", id); public void EldivenYaz(string id) => P.Yaz("ed", id);
        /// <summary>Sınıfta seçilen araç görünümü; seçilmediyse boş.</summary>
        public string Arac(string sinif) { string s = P.Kusam.TryGetValue(sinif, out var v) ? v as string : null; if (string.IsNullOrEmpty(s)) { var e = EsyaKatalogu.Bul("a:" + (P.Kusam.TryGetValue("arac", out var w) ? w as string : null)); s = e != null && e.Bolum == sinif ? e.Id : ""; } var x = EsyaKatalogu.Bul("a:" + s); return x != null && x.Bolum == sinif && Acik(x) ? s : ""; }
        public void AracYaz(string sinif, string id) { var e = EsyaKatalogu.Bul("a:" + (P.Kusam.TryGetValue("arac", out var w) ? w as string : null)); if (e != null && e.Bolum == sinif) P.Kusam["arac"] = ""; P.Kusam[sinif] = id; P.Isaretle(); }

        // ---------------------------------------------------------------- ağ kodları
        /// <summary>web/kiyafet.js kodla.</summary>
        public string KusamKodu() { var s = new System.Text.StringBuilder(); foreach (var k in EsyaKatalogu.KusamSirasi) { if (s.Length > 0 || k != "ust") s.Append(','); s.Append(k == "sac" ? "" : Eq(k)); } return s.ToString(); }
        /// <summary>web/desen.js kodla: 25 harf, '-' standart.</summary>
        public string DesenKodu()
        {
            var s = new System.Text.StringBuilder(25); string D(string ad) { string id = Desen(ad); return id.Length > 0 ? DesenBul(ad, id).Harf : "-"; } string E(char t, string id) { var e = EsyaKatalogu.Bul(t + ":" + id); return e != null && e.Harf.Length > 0 ? e.Harf : "-"; } var S = EsyaKatalogu.Silahlar;
            for (int i = 0; i < 8; i++) s.Append(D(S[i])); s.Append(E('k', Kasa)); string c = Kademe.CerceveGor(P); int n = c.IndexOf('.'); s.Append(CerceveHarfi(n < 0 ? c : c.Substring(0, n))); s.Append(Bicak == "komando" ? "-" : E('b', Bicak)).Append(D("Bicak")).Append(E('e', Eldiven)); for (int i = 8; i < 16; i++) s.Append(D(S[i])); return s.Append(D("Bomba")).Append(D("Sis")).Append("--").ToString();
        }
        static string CerceveHarfi(string c) { switch (c) { case "bronz": return "b"; case "gumus": return "g"; case "altin": return "a"; case "platin": return "p"; case "as": return "x"; case "asusta": return "u"; case "elmas": return "e"; case "tac": return "t"; case "ashakim": return "h"; case "fatih": return "f"; case "kelebek": return "k"; case "ractac": return "r"; case "sezon1": return "s"; } return "-"; }
    }

    public sealed partial class Oturum
    {
        Dolap dolap; AgIstemci dolapA;
        /// <summary>Kuşanılanlar; oturum değişince yenilenir.</summary>
        public Dolap Dolap { get { if (dolap == null || dolapA != Istemci) { dolapA = Istemci; dolap = new Dolap(this); } return dolap; } }
        partial void KodYaz(Profil p, KisiSecimi s) { s.Kusam = Dolap.KusamKodu(); s.Desen = Dolap.DesenKodu(); }
        /// <summary>Hesaba tanımlı kişisel karakterin kimliği (sunucudan); yoksa boş.</summary>
        public string OzelKarakter { get { var b = Istemci.Hesap.Bilgi; return b == null ? "" : b.OzelKarakter; } }
    }
}
