using System;
using System.Collections.Generic;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Uzunluk: px ve yüzde toplamı (CSS calc). Verilmemişse içerikten bulunur.</summary>
    public struct Olcu
    {
        public float px, yuzde; public bool var;
        public Olcu(float px, float yuzde = 0) { this.px = px; this.yuzde = yuzde; var = true; }
        public static implicit operator Olcu(float px) => float.IsNaN(px) ? default : new Olcu(px);
        /// <summary>Üst kutu boyu belli değilse yüzde de belli değildir (NaN).</summary>
        public float Coz(float ust) => !var ? float.NaN : yuzde == 0 ? px : float.IsNaN(ust) || float.IsInfinity(ust) ? float.NaN : px + ust * yuzde * .01f;
    }
    /// <summary>Ana eksende dağıtım (justify-content).</summary>
    public enum Dagit : byte { Bas, Orta, Son, Arasi, Cevre, Esit }
    /// <summary>Çapraz eksende hiza (align-items / align-self).</summary>
    public enum Hiza : byte { Kendiliginden, Esnet, Bas, Orta, Son, Taban }
    public enum Dizim : byte { Sutun, Satir, Izgara, Liste }
    public enum Sigdir : byte { Kapla, Icer, Doldur }
    /// <summary>Kendi başına süren küçük canlandırmalar; ekran yeniden çizilmez.</summary>
    public enum Canli : byte { Yok, Don, Nabiz, SolukBelir, AsagidanGel, YukaridanGel, SagdanGel, SoldanGel, Buyu, Parla, Yanson }
    public enum GirisTuru : byte { Yazi, Sifre, Sayi, CokSatir }

    /// <summary>Sürükleme bilgisi: konumlar düğümün kendi sol üstünden px.</summary>
    public struct Cekme { public float x, y, dx, dy, en, boy; public bool basladi, bitti; /// <summary>Parmağın ekrandaki yeri (px, y aşağı).</summary>
        public float ex, ey; }

    /// <summary>Düğümün ekrandaki karşılığı: ağaç yeniden kurulmadan tek düğümü günceller (maç göstergeleri her karede bununla çalışır).</summary>
    public interface IGorsel { void Tazele(); void Tasi(); }

    /// <summary>Yazı girişi alanı.</summary>
    public sealed class GirisAlani { public string deger = "", yer = ""; public int enCok; public GirisTuru tur; public Action<string> degisti, gonder; public Action<bool> odak; public Renk renk = Renk.Beyaz, yerRenk = "rgba(255,255,255,.45)"; public Tip tip; public float boy = 16; public int hiza; }

    /// <summary>
    /// Arayüz ağacının bir düğümü (Unity'den bağımsız). Ekranlar bu ağacı kurar; <see cref="Yerlesim"/> CSS'in esnek kutu, ızgara ve mutlak yer kurallarıyla yerleştirir,
    /// çizici (Unity'de ArayuzCizici) yalnız değişen düğümü günceller. Uzunluklar web'deki px'tir: telefonda ekran boyu ~390 px sayılır.
    /// </summary>
    public sealed class Dugum
    {
        // ---- düzen
        public Dizim dizim; public Olcu en, boy, enAz, enCok, boyAz, boyCok, taban; public float icU, icR, icA, icS, disU, disR, disA, disS, kU, kR, kA, kS;
        public float buyu, kucul = 1, bosluk, satirBosluk = float.NaN, oran, oteX, oteY, otePx, otePy, donme, olcek = 1; public Dagit dagit; public Hiza hiza = Hiza.Esnet, kendi;
        public bool sar, mutlak, kirp, gizli; public Olcu ust, sag, alt, sol; public int kaydir, kolonKapla = 1; public float[] kolonlar; public float kolonAz;
        // ---- görünüş
        public Katman[] zemin; public string zeminYazi, golgeYazi; public Renk kenarRenk, kenarRenkU, kenarRenkR, kenarRenkA, kenarRenkS; public float k1, k2, k3, k4, egik, saydam = 1; public Golge[] golge;
        /// <summary>Kutunun yerine dışbükey çokgen (clip-path): en, boy → köşeler (x, y, x, y…), saat yönünde.</summary>
        public Func<float, float, float[]> cokgen;
        public string resim, simge; public Sigdir sigdir; public Renk boya = Renk.Beyaz; public float resimX = .5f, resimY = .5f; public float[] kesit; public bool ayna, gri, parlak;
        // ---- yazı
        public Parca[] yazi; public Tip tip = Tip.B5; public float yaziBoy = 16, satirYuk, harfAra; public Renk renk = "#eef0f2"; /// <summary>Yazı yukarıdan aşağı bu renge geçer (YGecis).</summary>
        public Renk renkAlt; public bool yaziGecis; public int yaziHiza; public bool tek, italik, ustte; public int satirCok; public Golge[] yaziGolge;
        // ---- etkileşim
        public Action tikla, basili, birakildi, uzunBas; public Action<Cekme> cek; public bool etkin = true, sessiz; public GirisAlani giris; public string ad;
        // ---- özel
        public Canli canli; public float canliSure, canliGecik; public string sahne; public bool ayriCanvas; public Func<string> canliYazi; public float canliAralik = 1; public Action<float> kaydirildi; public string anahtar;
        // ---- liste (yalnız görünen öğeler kurulur)
        public int adet; public float ogeEn, ogeBoy; public int listeKolon = 1; public Func<int, Dugum> uret; public float kayma; public int listeIlk = -1, listeSon = -1;
        // ---- serbest çizim: üçgenleri çağıran üretir (düğüm, ağ, bir fiziksel piksel). cizimResim verilirse u, v o resimdendir (sol üst 0,0). cizimSurumu değişince yeniden çizilir.
        public Action<Dugum, SekilAgi, float> cizim; public string cizimResim; public int cizimSurumu;
        /// <summary>Ağaçta durur ama çizilmez (Gorun).</summary>
        public bool sonuk; /// <summary>Altındakilerle birlikte solma (CanvasGroup); NaN: yok. Solma() ile değişir.</summary>
        public float solma = float.NaN; internal IGorsel gor;
        // ---- sonuç
        public float x, y, w, h, icerikEn, icerikBoy; public List<SatirParca> satirlar;
        public readonly List<Dugum> cocuk = new List<Dugum>();
        internal float o0w, o0h, o0a, o0x, o0y, o1w, o1h, o1a, o1x, o1y, o2w, o2h, o2a, o2x, o2y; internal float otoAz; internal byte onbellek;

        // -------------------------------------------------------------- kurucular
        public static Dugum Sutun(params Dugum[] c) => new Dugum().Ekle(c);
        public static Dugum Satir(params Dugum[] c) { var d = new Dugum { dizim = Dizim.Satir }; return d.Ekle(c); }
        public static Dugum Yaz(string yazi, float boy, Tip tip, string renk = null)
        {
            var d = new Dugum { yazi = new[] { new Parca { yazi = yazi ?? "" } }, yaziBoy = boy, tip = tip }; if (renk != null) d.renk = renk; return d;
        }
        public static Dugum Yaz(float boy, Tip tip, string renk, params Parca[] p) => new Dugum { yazi = p, yaziBoy = boy, tip = tip, renk = renk ?? "#eef0f2" };
        public static Parca P(string yazi, string renk = null, float boy = 0) => new Parca { yazi = yazi, renkli = renk != null, renk = renk, boy = boy };
        public static Parca P(string yazi, string renk, float boy, Tip tip) => new Parca { yazi = yazi, renkli = renk != null, renk = renk, boy = boy, tip = tip, tipli = true };
        public static Dugum Res(string adres, Sigdir s = Sigdir.Kapla) => new Dugum { resim = adres, sigdir = s };
        public static Dugum Sim(string ad, float boy, string renk = null) { var d = new Dugum { simge = ad, en = boy, boy = boy, kucul = 0 }; if (renk != null) d.boya = renk; return d; }
        public static Dugum Bos(float esne = 1) => new Dugum { buyu = esne, taban = 0f };
        /// <summary>Yalnız görünen öğeleri kuran dikey ızgara. en 0 ise sütunlar kutuyu eşit paylaşır.</summary>
        public static Dugum Liste(int adet, int kolon, float ogeBoy, float bosluk, Func<int, Dugum> uret) =>
            new Dugum { dizim = Dizim.Liste, adet = adet, listeKolon = Math.Max(1, kolon), ogeBoy = ogeBoy, bosluk = bosluk, uret = uret, kaydir = 1, kirp = true };
        /// <summary>Yalnız görünen sütunları kuran yatay şerit; listeKolon satır sayısıdır.</summary>
        public static Dugum Serit(int adet, int satir, float ogeEn, float bosluk, Func<int, Dugum> uret) =>
            new Dugum { dizim = Dizim.Liste, adet = adet, listeKolon = Math.Max(1, satir), ogeEn = ogeEn, bosluk = bosluk, uret = uret, kaydir = 2, kirp = true };

        // -------------------------------------------------------------- düzen
        public Dugum Ekle(params Dugum[] c) { if (c != null) foreach (var d in c) if (d != null) cocuk.Add(d); return this; }
        public Dugum Ekle(IEnumerable<Dugum> c) { foreach (var d in c) if (d != null) cocuk.Add(d); return this; }
        public Dugum En(Olcu v) { en = v; return this; }
        public Dugum Boy(Olcu v) { boy = v; return this; }
        public Dugum Kare(float v) { en = v; boy = v; return this; }
        public Dugum EnY(float yuzde, float px = 0) { en = new Olcu(px, yuzde); return this; }
        public Dugum BoyY(float yuzde, float px = 0) { boy = new Olcu(px, yuzde); return this; }
        public Dugum EnAz(Olcu v) { enAz = v; return this; }
        public Dugum EnCok(Olcu v) { enCok = v; return this; }
        public Dugum BoyAz(Olcu v) { boyAz = v; return this; }
        public Dugum BoyCok(Olcu v) { boyCok = v; return this; }
        public Dugum Ic(float a) { icU = icR = icA = icS = a; return this; }
        public Dugum Ic(float dikey, float yatay) { icU = icA = dikey; icR = icS = yatay; return this; }
        public Dugum Ic(float u, float r, float a, float s) { icU = u; icR = r; icA = a; icS = s; return this; }
        public Dugum Dis(float a) { disU = disR = disA = disS = a; return this; }
        public Dugum Dis(float dikey, float yatay) { disU = disA = dikey; disR = disS = yatay; return this; }
        /// <summary>Dış boşluk; float.NaN = auto.</summary>
        public Dugum Dis(float u, float r, float a, float s) { disU = u; disR = r; disA = a; disS = s; return this; }
        /// <summary>flex: g 1 0 (kalan yeri paylaşır).</summary>
        public Dugum Esne(float g = 1) { buyu = g; taban = 0f; return this; }
        /// <summary>flex-grow: içerik boyundan başlayarak büyür.</summary>
        public Dugum Buyu(float g = 1, float tabanPx = float.NaN) { buyu = g; taban = tabanPx; return this; }
        public Dugum Kucul(float k) { kucul = k; return this; }
        public Dugum Bosluk(float b, float satir = float.NaN) { bosluk = b; satirBosluk = satir; return this; }
        public Dugum Dagit(Dagit d) { dagit = d; return this; }
        public Dugum Diz(Hiza h) { hiza = h; return this; }
        public Dugum Kendi(Hiza h) { kendi = h; return this; }
        /// <summary>İki eksende ortalar.</summary>
        public Dugum Ortala() { dagit = Arayuz.Dagit.Orta; hiza = Hiza.Orta; return this; }
        public Dugum Sar() { sar = true; return this; }
        /// <summary>Eşit sütunlu ızgara.</summary>
        /// <summary>İlk çocuk olarak ekler.</summary>
        public Dugum Basa(Dugum c) { if (c != null) cocuk.Insert(0, c); return this; }
        public Dugum Izgara(int kolon) { dizim = Dizim.Izgara; kolonlar = new float[kolon]; for (int i = 0; i < kolon; i++) kolonlar[i] = -1; return this; }
        /// <summary>Sütun genişlikleri: artı sayı px, eksi sayı pay (−1 = 1fr).</summary>
        public Dugum Izgara(params float[] kolon) { dizim = Dizim.Izgara; kolonlar = kolon; return this; }
        /// <summary>repeat(auto-fill, minmax(en, 1fr)).</summary>
        public Dugum IzgaraEn(float en) { dizim = Dizim.Izgara; kolonAz = en; return this; }
        public Dugum Kapla(int kolon) { kolonKapla = kolon; return this; }
        /// <summary>Üst kutuya göre yer (px); NaN: verilmedi.</summary>
        public Dugum Mutlak(float u = float.NaN, float r = float.NaN, float a = float.NaN, float s = float.NaN) { mutlak = true; ust = u; sag = r; alt = a; sol = s; return this; }
        public Dugum Dolu() => Mutlak(0, 0, 0, 0);
        public Dugum Yer(Olcu u, Olcu r, Olcu a, Olcu s) { mutlak = true; ust = u; sag = r; alt = a; sol = s; return this; }
        /// <summary>Kendi boyunun yüzdesi kadar kaydırır (translate).</summary>
        public Dugum Otele(float x, float y, float px = 0, float py = 0) { oteX = x; oteY = y; otePx = px; otePy = py; return this; }
        public Dugum Don(float derece) { donme = derece; return this; }
        public Dugum Olcek(float k) { olcek = k; return this; }
        public Dugum Oran(float r) { oran = r; return this; }
        public Dugum Gizle(bool g = true) { gizli = g; return this; }
        /// <summary>Yerini korur ama çizilmez; Gorun() ile değişir.</summary>
        public Dugum Sonuk(bool s = true) { sonuk = s; return this; }
        public Dugum Kirp() { kirp = true; return this; }
        /// <summary>Kaydırılabilir kutu: 1 dikey, 2 yatay. Ad verilirse kayma ekran yeniden çizilince korunur.</summary>
        public Dugum Kaydir(string ad, int yon = 1) { kaydir = yon; kirp = true; this.ad = ad; return this; }

        // -------------------------------------------------------------- görünüş
        /// <summary>Çalışırken bulunan düz renk zemin.</summary>
        public Dugum Duz(Renk r) { zeminYazi = "#" + r.r.ToString("x2") + r.g.ToString("x2") + r.b.ToString("x2") + r.a.ToString("x2"); zemin = new[] { new Katman { duz = r } }; return this; }
        public Dugum Zemin(string css) { zeminYazi = css; zemin = Css.Zemin(css); return this; }
        public Dugum Kenar(float px, string css) { kU = kR = kA = kS = px; kenarRenk = kenarRenkU = kenarRenkR = kenarRenkA = kenarRenkS = css; return this; }
        public Dugum KenarU(float px, string css) { kU = px; kenarRenkU = css; return this; }
        public Dugum KenarR(float px, string css) { kR = px; kenarRenkR = css; return this; }
        public Dugum KenarA(float px, string css) { kA = px; kenarRenkA = css; return this; }
        public Dugum KenarS(float px, string css) { kS = px; kenarRenkS = css; return this; }
        public Dugum Kose(float r) { k1 = k2 = k3 = k4 = r; return this; }
        /// <summary>Köşeler: sol üst, sağ üst, sağ alt, sol alt.</summary>
        public Dugum Kose(float a, float b, float c, float d) { k1 = a; k2 = b; k3 = c; k4 = d; return this; }
        /// <summary>Web'deki .slant: üst kenar sağa kayık paralelkenar.</summary>
        public Dugum Egik(float px) { egik = px; return this; }
        public Dugum Cokgen(Func<float, float, float[]> f) { cokgen = f; return this; }
        public Dugum Golge(string css) { golgeYazi = css; golge = Css.Golge(css); return this; }
        public Dugum Saydam(float a) { saydam = a; return this; }
        public Dugum Boya(string css) { boya = css; return this; }
        public Dugum ResimYer(float x, float y) { resimX = x; resimY = y; return this; }
        /// <summary>Resmin bir bölümü (0-1; x, y, en, boy; sol üstten).</summary>
        public Dugum Kesit(float x, float y, float w, float h) { kesit = new[] { x, y, w, h }; return this; }

        // -------------------------------------------------------------- yazı
        /// <summary>Satır yüksekliği (yazı boyunun katı).</summary>
        public Dugum Lh(float kat) { satirYuk = kat; return this; }
        public Dugum Ara(float px) { harfAra = px; return this; }
        public Dugum Tek() { tek = true; return this; }
        public Dugum Satirlar(int enCok) { satirCok = enCok; return this; }
        public Dugum Italik() { italik = true; return this; }
        public Dugum YOrta() { yaziHiza = 1; return this; }
        public Dugum YSag() { yaziHiza = 2; return this; }
        /// <summary>Kutu yazıdan yüksekse yazı ortaya değil üste oturur.</summary>
        public Dugum Ustte() { ustte = true; return this; }
        /// <summary>Yazının rengi yukarıdan aşağı geçişlidir: üstte renk, altta bu renk.</summary>
        public Dugum YGecis(string alt) { renkAlt = alt; yaziGecis = true; return this; }
        public Dugum YGolge(string css) { yaziGolge = Css.Golge(css); return this; }

        // -------------------------------------------------------------- yerinde güncelleme (yalnız çizilmiş düğümde; ağacın yerleşimi değişmez)
        public Dugum Cizim(Action<Dugum, SekilAgi, float> f, string resim = null) { cizim = f; cizimResim = resim; return this; }
        /// <summary>Çizimi başka düğümleri de değiştiriyorsa (haritadaki yazılar): ağ, Unity'nin çizim geçişinden önce hesaplanır.</summary>
        public Dugum Onden() { onden = true; return this; } public bool onden;
        /// <summary>Sınama: çizim geçişi sürerken yapılan düğüm değişiklikleri (motorda kaybolur).</summary>
        public static bool gecis; public static int gecisKaybi; static void Bak() { if (gecis) gecisKaybi++; }
        /// <summary>Renk, yazı, resim değişti: yazı kutusunun içinde yeniden dizilir.</summary>
        public void Tazele() { Bak(); if (yazi != null) Yerlesim.YaziYenile(this); if (gor != null) gor.Tazele(); }
        /// <summary>Yalnız yer, dönme, ölçek ya da görünürlük değişti.</summary>
        public void Tasi() { Bak(); if (gor != null) gor.Tasi(); }
        /// <summary>Serbest çizimi yeniler.</summary>
        public void CizimYenile() { Bak(); cizimSurumu++; if (gor != null) gor.Tazele(); }
        public Dugum Solar(float a) { solma = a; return this; }
        public void SolmaKoy(float a) { a = a < 0 ? 0 : a > 1 ? 1 : a; if (solma == a) return; solma = a; if (gor != null) gor.Tasi(); }
        public void Gorun(bool g) { if (sonuk != g) return; Bak(); sonuk = !g; if (gor != null) gor.Tasi(); }
        /// <summary>Tek parçalı yazıyı değiştirir; aynıysa iş yapmaz.</summary>
        public void YaziKoy(string s) { if (ReferenceEquals(yazi[0].yazi, s) || yazi[0].yazi == s) return; Bak(); yazi[0].yazi = s;
            // eni içerikten gelen tek satırlık kutu uzayan yazıyla büyür (kesilmez): ortalıysa iki yana, değilse sağa
            if (tek && yazi.Length == 1 && !en.var && !enCok.var && buyu == 0 && !(mutlak && sag.var && sol.var) && satirlar != null) { float g = YaziOlcu.En(s ?? "", tip, yaziBoy, harfAra) + icS + icR + kS + kR; if (g > w + .5f) { if (yaziHiza == 1) x -= (g - w) / 2; else if (yaziHiza == 2) x -= g - w; w = g; if (gor != null) gor.Tasi(); } }
            Tazele(); }
        public void RenkKoy(Renk r) { if (renk.Ayni(r)) return; Bak(); renk = r; if (gor != null) gor.Tazele(); }
        public void BoyaKoy(Renk r) { if (boya.Ayni(r)) return; boya = r; if (gor != null) gor.Tazele(); }
        /// <summary>Kutunun yerini değiştirir (üst kutunun sol üstünden px).</summary>
        public void YerKoy(float yx, float yy) { if (x == yx && y == yy) return; Bak(); x = yx; y = yy; if (gor != null) gor.Tasi(); }
        public void EnKoy(float v) { if (w == v) return; w = v; if (gor != null) { gor.Tasi(); gor.Tazele(); } }

        // -------------------------------------------------------------- etkileşim
        public Dugum Tikla(Action a, bool sessiz = false) { tikla = a; this.sessiz = sessiz; return this; }
        public Dugum Bas(Action bas, Action birak = null) { basili = bas; birakildi = birak; return this; }
        public Dugum Uzun(Action a) { uzunBas = a; return this; }
        public Dugum Cek(Action<Cekme> a) { cek = a; return this; }
        /// <summary>Kaydırılan listedeki öğe: yana çekince sürüklenir, dik çekince liste kayar.</summary>
        public Dugum CekYatay(Action<Cekme> a) { cek = a; cekYatay = true; return this; } public bool cekYatay;
        public Dugum Etkin(bool e) { etkin = e; if (!e) saydam *= .45f; return this; }
        public Dugum Ad(string a) { ad = a; return this; }
        /// <summary>Kardeşleri arasındaki kimlik: sıra değişse de aynı görsel kullanılır.</summary>
        public Dugum Anahtar(string a) { anahtar = a; return this; }
        public Dugum Canlandir(Canli c, float sn = 0, float gecik = 0) { canli = c; canliSure = sn; canliGecik = gecik; return this; }
        /// <summary>Ekran çizilmeden, verilen aralıkla tazelenen yazı (sayaç). Kendi Canvas'ında durur.</summary>
        public Dugum CanliYazi(Func<string> f, float aralikSn = 1) { canliYazi = f; canliAralik = aralikSn; ayriCanvas = true; if (yazi == null || yazi.Length == 0) yazi = new[] { new Parca { yazi = "" } }; yazi[0].yazi = f(); return this; }
        /// <summary>Canlı 3B görüntü (karakter, silah, araç, rozet); görüntüyü sahne sağlayıcısı verir.</summary>
        public Dugum Sahne(string kimlik) { sahne = kimlik; return this; }
        public Dugum AyriCanvas() { ayriCanvas = true; return this; }
        public Dugum KaydirInce(Action<float> f) { kaydirildi = f; return this; }

        public bool Dokunulur => tikla != null || basili != null || birakildi != null || uzunBas != null || cek != null;
        public Dugum Bul(string a) { if (ad == a) return this; foreach (var c in cocuk) { var d = c.Bul(a); if (d != null) return d; } return null; }
        /// <summary>Düğümün altındaki bütün yazı (sınama ve ekran okuyucu).</summary>
        public string Metin()
        {
            var s = new System.Text.StringBuilder(); Topla(this, s); return s.ToString();
        }
        static void Topla(Dugum d, System.Text.StringBuilder s) { if (d.gizli || d.sonuk) return; if (d.yazi != null) { foreach (var p in d.yazi) s.Append(p.yazi); s.Append(' '); } foreach (var c in d.cocuk) Topla(c, s); }
    }
}
