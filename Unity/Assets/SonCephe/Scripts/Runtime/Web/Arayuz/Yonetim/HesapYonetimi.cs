using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Yöneticinin bir oyuncu hesabı için bölümü (web/yonetim.js): süreli ban, yetki, kilitli eşya gönderme. Profilde ve Ayarlar › Yönetim'de aynı parça kullanılır.
    /// Burada yetki verilmez: her isteği sunucu denetler.
    /// </summary>
    public sealed class HesapYonetimi
    {
        static readonly (int gun, string ad)[] Gun = { (1, "1 GÜN"), (7, "7 GÜN"), (365, "1 YIL") }; static readonly (char k, string ad)[] Kat = { ('d', "Silah desenleri"), ('k', "Sandıklar"), ('b', "Bıçaklar"), ('e', "Eldivenler"), ('c', "Çerçeveler"), ('a', "Araçlar"), ('y', "Giysiler"), ('o', "Özel hesap") };
        readonly OyunEkrani e; readonly Oturum O; readonly bool yalnizBan; readonly Action bitti; readonly string gid; HesapDurumu D; string hata = "", neden = ""; int gun; char kat = 'd'; readonly HashSet<string> sec = new HashSet<string>(); static List<(string k, char h, string ad)> esya;
        AgIstemci A => O.Istemci; ArayuzYonetici Y => e.Y;
        /// <param name="bitti">Ban ya da yetki değişti.</param>
        public HesapYonetimi(OyunEkrani e, string gid, bool yalnizBan = false, string neden = "", Action bitti = null) { this.e = e; this.gid = gid; this.yalnizBan = yalnizBan; this.neden = neden; this.bitti = bitti; O = (Oturum)e.Y.Baglam; Cek(); }
        async void Cek() { try { D = await A.Bildirme.HesapBak(gid); hata = ""; } catch (AgHata h) { hata = Ekran.Hata(h); } e.Yenile(); }

        /// <summary>Gönderilebilen kilitli eşyalar oyunun kendi tablosundan gelir; RP eşyası elle gönderilmez.</summary>
        public static List<(string k, char h, string ad)> Esyalar()
        {
            if (esya != null) return esya; var L = new List<(string, char, string)>(); foreach (var x in EsyaKatalogu.Hepsi) if (x.Sn > 0 && x.Rp == 0 && x.Hak.Length > 0 && (x.Tur == 'd' && x.Bolum.Length == 0 || x.Tur == 'k' || x.Tur == 'b' || x.Tur == 'e' || x.Tur == 'a' || x.Tur == 'y')) L.Add((x.Hak, x.Tur, x.Ad));
            foreach (var c in new[] { "elmas", "tac", "ashakim", "fatih" }) L.Add(("c." + c, 'c', Kademe.CerceveAdi(c))); L.Add(("ozel", 'o', "Özel hesap")); return esya = L;
        }
        bool Var(string k) => k == "ozel" ? D.Ozel : D.Haklar.Contains(k) || D.Ozel && k[0] != 'c' || k[0] == 'c' && Kademe.CerceveCoz(k.Substring(2), out _, out int g, out _) && g < 10 && Kademe.Grup(D.Kisi.Kademe) >= g;
        internal static string Kalan(double ms) { int d = (int)Math.Max(1, Math.Ceiling(ms / 60000)), g = d / 1440, s = d % 1440 / 60; return g > 0 ? g + " gün" + (s > 0 ? " " + s + " saat" : "") : s > 0 ? s + " saat " + d % 60 + " dk" : d + " dk"; }
        internal static string Tarih(double t) => Oge.GunAy(t) + " " + Oge.Tarih(t).Year + " " + Oge.Saat(t);

        // ---------------------------------------------------------------- parçalar (Bakım ve Ayarlar da kullanır)
        internal static Dugum Not(string s) => Dugum.Yaz(s, 14, Tip.C6, "#c3cad0").Lh(1.3f).Kucul(0);
        internal static Dugum H4(string s, int n = 0) => Dugum.Satir(Dugum.Yaz(s, 15, Tip.C7, "#ffd98a").Lh(1.3f), n > 0 ? Dugum.Yaz(n.ToString(), 13, Tip.C7, "#14120a").Lh(1.35f).Tek().Ic(0, 7).Kose(9).Zemin("#ffd21f") : null).Diz(Hiza.Orta).Bosluk(6).Kucul(0);
        internal static Dugum Dg(string s, Action a, string k, char tur = ' ') => Dugum.Yaz(s, 14, Tip.C7, tur == 'a' ? "#1b1305" : "#fff").Lh(1.1f).Tek().YOrta().Boy(44).Ic(14, 10).Kose(4).Zemin(tur == 'a' ? Tema.AltinZemin : tur == 'k' ? "#a8322a" : Tema.DugmeZemin).Kenar(1, tur == 'a' ? "#ffe39b" : tur == 'k' ? "#d4584e" : Tema.Cizgi).Tikla(a).Ad(k);
        internal static Dugum Alan(string ad, string v, string yer, Action<string> f, int en, Action<string> g = null) { var d = Kit.Alan(ad, v, yer, f, en, GirisTuru.Yazi, g).Boy(44).Ic(0, 12).Zemin("rgba(0,0,0,.45)").Kenar(1, "rgba(255,255,255,.28)").Kose(5); d.giris.tip = Tip.C6; return d; }
        static Dugum Bolum(params Dugum[] c) => Dugum.Sutun(c).Bosluk(8).Ic(10, 0, 0, 0).Kucul(0).KenarU(1, "rgba(255,255,255,.12)");

        public Dugum Ciz()
        {
            var K = Dugum.Sutun().Bosluk(10).Ic(10, 12).Kose(8).Kucul(0).Zemin("rgba(10,13,16,.72)").KenarS(3, "#e2574c"); if (D == null) return K.Ekle(Not(hata.Length > 0 ? hata : "Yükleniyor…")); var k = D.Kisi; bool ben = k.Gid == O.Ben;
            if (!yalnizBan) K.Ekle(Dugum.Satir(Dugum.Yaz("Yönetim", 18, Tip.C7).Lh(1.3f), Dugum.Yaz($"{k.Ad}{(k.Ad != k.HesapAdi ? $" ({k.HesapAdi})" : "")} · ID {k.Gid} · {(k.Cevrimici == 2 ? "maçta" : k.Cevrimici > 0 ? "çevrim içi" : "çevrim dışı")}", 13, Tip.C6, "#b9c1c8").Lh(1.3f)).Sar().Diz(Hiza.Orta).Bosluk(10, 2)); K.Ekle(Ban(k, ben)); if (yalnizBan) return K;
            if (!ben && !D.Yonetici) K.Ekle(Bolum(H4("Yetki"), Not(D.Yetkili ? "Bu oyuncu yetkili: bildirimlere ve ban listesine bakar, maçları izler. Banlayamaz, eşya gönderemez." : "Yetkili yalnız bakabilir: bildirimleri ve ban listesini görür, maçları izler. Banlayamaz, eşya gönderemez, yetki veremez."), Dugum.Satir(Dg(D.Yetkili ? "YETKİYİ AL" : "YETKİ VER", Yetki, "yet", D.Yetkili ? 'k' : 'a').Esne())));
            return K.Ekle(Esya_());
        }
        void Yetki()
        {
            bool ver = !D.Yetkili; string kim = $"{D.Kisi.Ad} (ID {D.Kisi.Gid})"; Y.Onayla(ver ? kim + " yetkili yapılsın mı? Bildirimleri görür ve maç izler; banlayamaz." : kim + " oyuncusunun yetkisi alınsın mı?", ver ? "Yetki ver" : "Yetkiyi al", async () => { D = await A.Bildirme.YetkiliYap(D.Kisi.Gid, ver); Y.Uyari(ver ? "Yetki verildi" : "Yetki alındı"); e.Yenile(); bitti?.Invoke(); });
        }
        Dugum Ban(OyuncuOzet k, bool ben)
        {
            var B = Dugum.Sutun(H4("Hesabı kapat")).Bosluk(8).Kucul(0); double simdi = A.Baglanti.SunucuSaati;
            if (D.BanBitis > simdi) return B.Ekle(Dugum.Sutun(Dugum.Yaz($"HESAP KAPALI · {Kalan(D.BanBitis - simdi)} kaldı", 15, Tip.C7, "#ffb4ac").Lh(1.3f), Dugum.Yaz("Neden: " + D.BanNeden, 14, Tip.C6).Lh(1.3f), Dugum.Yaz((D.Banlayan.Length > 0 ? D.Banlayan + " · " : "") + "bitiş " + Tarih(D.BanBitis), 13, Tip.C6, "#b9c1c8").Lh(1.3f)).Bosluk(2).Ic(8, 10).Kose(6).Zemin("rgba(168,50,42,.32)"),
                Dugum.Satir(Dg("BANI KALDIR", () => Y.Onayla(k.Ad + " oyuncusunun banı kaldırılsın mı?", "Banı kaldır", async () => { D = await A.Bildirme.BanKaldir(k.Gid); Y.Uyari("Ban kaldırıldı"); e.Yenile(); bitti?.Invoke(); }), "banac", 'a').Esne()));
            if (ben || D.Yonetici) return B.Ekle(Not(ben ? "Kendi hesabın banlanamaz." : "Bu oyuncu da yönetici: banlanamaz.")); var g = Dugum.Satir().Bosluk(8); foreach (var x in Gun) { int n = x.gun; g.Ekle(Dg(x.ad, () => { gun = n; e.Yenile(); }, "gun:" + n, gun == n ? 'a' : ' ').Esne()); }
            return B.Ekle(g, Dugum.Satir(Alan("yonN", neden, "Ban nedeni (zorunlu)", s => neden = s, 120).Esne(3), Dg("BANLA", Banla, "ban", 'k').Esne()).Bosluk(8));
        }
        void Banla()
        {
            string n = neden.Trim(), ga = ""; if (gun == 0) { Y.Uyari("Önce ban süresini seç"); return; } if (n.Length < 3) { Y.Uyari("Ban nedenini yaz (en az 3 harf)"); return; } foreach (var x in Gun) if (x.gun == gun) ga = Oge.Kucult(x.ad);
            Y.Onayla($"{D.Kisi.Ad} (ID {D.Kisi.Gid}) hesabı {ga} kapatılsın mı? Neden: {n}", "Banla", async () => { D = await A.Bildirme.Banla(D.Kisi.Gid, gun, n); gun = 0; Y.Uyari("Hesap kapatıldı"); e.Yenile(); bitti?.Invoke(); });
        }
        Dugum Esya_()
        {
            var L = new List<(string k, char h, string ad)>(); foreach (var x in Esyalar()) if (x.h == kat) L.Add(x); var nav = Dugum.Satir().Bosluk(6).Kaydir("yonK", 2).Boy(40);
            foreach (var x in Kat) { char k = x.k; int n = 0; foreach (var q in Esyalar()) if (q.h == k && sec.Contains(q.k)) n++; bool on = kat == k; nav.Ekle(Dugum.Satir(Dugum.Yaz(x.ad, 14, Tip.C6, on ? "#fff" : "#c3cad0").Lh(1).Tek(), n > 0 ? Dugum.Yaz(n.ToString(), 11, Tip.C7, "#14181d").Lh(1.45f).Tek().Ic(0, 5).Kose(8).Zemin("#ffc94d") : null).Ortala().Bosluk(5).Boy(40).Ic(0, 11).Kucul(0).KenarA(2, on ? "#ffc94d" : "transparent").Tikla(() => { kat = k; e.kayma["yonI"] = 0; e.Yenile(); }).Ad("kat:" + k)); }
            var iz = new Dugum().IzgaraEn(96).Bosluk(6).BoyCok(220).Kaydir("yonI").Kucul(0); foreach (var x in L)
            {
                string k = x.k; bool s = sec.Contains(k), v = Var(k); Dugum r = k == "ozel" ? Dugum.Sim("yildiz", 28, "#ffc94d") : x.h == 'c' ? Oge.Avatar(46, Oge.VarsayilanFoto, "", "", k.Substring(2)) : EsyaResim.Hak(k, 84, 42);
                iz.Ekle(Dugum.Sutun(Dugum.Satir(r).Ortala().Boy(46).Kucul(0), Dugum.Yaz(x.ad, 12, Tip.C6, "#e8ecef").Lh(1.1f).YOrta()).Diz(Hiza.Orta).Bosluk(2).BoyAz(76).Ic(5, 4).Kose(6).Zemin(s ? "rgba(255,201,77,.16)" : "rgba(255,255,255,.05)").Kenar(1, s ? "#ffc94d" : "rgba(255,255,255,.14)").Saydam(v && !s ? .62f : 1).Ekle(s ? Dugum.Sim("onay", 11, "#7de07f").Mutlak(4, 5) : v ? Dugum.Yaz("Açık", 11, Tip.C7, "#7de07f").Lh(1).Tek().Mutlak(3, 5) : null).Tikla(() => { if (!sec.Remove(k)) sec.Add(k); e.Yenile(); }).Ad("e:" + k));
            }
            int say = sec.Count; return Bolum(H4("Kilitli eşya gönder"), nav, iz, kat == 'o' ? Not("Bütün silah, sandık, bıçak ve eldiven desenleri, kıyafetler ve özel araçlar açılır (Ali ve Esma hesaplarındaki gibi).") : null, Dugum.Satir(
                Dg("BU BÖLÜMÜN HEPSİ", () => { bool hep = true; foreach (var x in L) if (!sec.Contains(x.k)) hep = false; foreach (var x in L) if (hep) sec.Remove(x.k); else sec.Add(x.k); e.Yenile(); }, "hep").Esne(), Dg("TÜM KİLİTLİLER", () => { sec.Clear(); foreach (var x in Esyalar()) if (x.k != "ozel" && !Var(x.k)) sec.Add(x.k); if (sec.Count == 0) Y.Uyari("Bu oyuncuda kilitli eşya kalmamış"); e.Yenile(); }, "tum").Esne(),
                Dg("GÖNDER" + (say > 0 ? $" ({say})" : ""), Gonder, "gon", 'a').Esne().Etkin(say > 0)).Bosluk(8));
        }
        void Gonder()
        {
            var L = new List<string>(sec); if (L.Count == 0) return; Y.Onayla($"{D.Kisi.Ad} (ID {D.Kisi.Gid}) oyuncusuna {L.Count} eşya gönderilsin mi?", "Gönder", async () =>
            {
                int yeni = 0; foreach (var k in L) if (!Var(k)) yeni++; await A.Bildirme.HediyeGonder(D.Kisi.Gid, L.ToArray()); D = await A.Bildirme.HesapBak(gid); sec.Clear(); e.Yenile(); Y.Uyari($"{L.Count} eşya gönderildi" + (yeni < L.Count ? $" · {yeni} tanesi yeni açıldı" : "") + (D.Kisi.Cevrimici > 0 ? "" : " · oyuna girince görecek"), 4);
            });
        }
    }
}
