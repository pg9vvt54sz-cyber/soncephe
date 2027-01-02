using System.Collections.Generic;
using SonCephe.Web.Hareket;
using SonCephe.Web.Oyun;
using SonCephe.Web.Performans;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    // Çizilen silah: üçüncü şahısta gövdeye takılı, birinci şahısta ve nişanda gözün önünde. Arayüz durumunun silah alanları da burada yazılır.
    public sealed partial class OyuncuSavas
    {
        public readonly SilahTasiyici tasiyici = new SilahTasiyici(); public readonly GozSilahi goz = new GozSilahi(); bool _silahYaz = true; int _elYuva = -2; bool _gizle;

        /// <summary>Üçüncü şahıs gövdesi kuruldu (karakter ya da giysi değişti).</summary>
        public void GovdeKur(string karakter, System.Func<string, Transform> kemik, HareketIK ik, Animator an, Transform kok) { tasiyici.Kur(karakter, kemik, ik); hedef.Kur(kok, an); _elYuva = -2; _silahYaz = true; }

        bool _ikiEl; // iyileşirken, tırmanırken, selam verirken silah sırttadır
        void SilahYaz()
        {
            _silahYaz = false; for (int i = 0; i < 3; i++)
            {
                string g = canta.Yuva[i]; if (g == null) { tasiyici.Yaz(i, null); continue; } var z = canta.Bekleyen(i); var t = z != null ? z.durbun : canta.Takili.Al(g); string ek = z != null ? z.ekler.Al("namlu") : canta.Ek(g, "namlu"); tasiyici.Yaz(i, g, DesenVeri.Silah(S.desenKodu, g), t != null && t.ana != null ? t.ana : "kirmizi", t != null && t.yan, ek ?? "");
            }
            var e = El; int y = e == ElIsi.Silah && !_ikiEl ? canta.ElYuva : -1; if (y != _elYuva) { bool hemen = _elYuva == -1 && K.Ates; _elYuva = y; tasiyici.Ele(y, hemen); } tasiyici.Bicak(e == ElIsi.Bicak, BicakTuru, DesenVeri.BicakDeseni(S.desenKodu)); bool cik = bomba.Hal == BombaHali.At && bomba.T > BombaEli.CikisSn; tasiyici.Bomba(e == ElIsi.Bomba && !cik, bomba.Sis, DesenVeri.Bomba(S.desenKodu, bomba.Sis));
        }
        float DolumEvre => atis.Dolduruyor && atis.DolumSuresi > 0 ? (float)(1 - atis.DolumKalan / atis.DolumSuresi) : -1f;

        /// <summary>Namlu ucu (dünya). gozde: birinci şahıs silahı çiziliyor.</summary>
        Vector3 NamluYeri(out bool gozde)
        {
            if (goz.Namlu(out var y)) { gozde = true; return y; } gozde = false; if (tasiyici.Namlu(out y)) return y; Bakis(out var o, out var d); return o + d * .8f + Vector3.up * -.12f;
        }

        /// <summary>Animasyon, IK ve kameradan sonra.</summary>
        internal void Son(float dt)
        {
            bool iki = H.animator != null && H.animator.IkiEl; if (iki != _ikiEl) { _ikiEl = iki; _silahYaz = true; } if (_silahYaz) SilahYaz(); bool fpp = H.baglam.fpp, camda = Aracta && aracSilah && sarkma > .55f && El == ElIsi.Silah /* camdan sarkıp nişan alan yolcu: silahı yayadaki gibi gözünün önündedir */, vm = sag && !Havada && (!Aracta || camda) && optik.SilahGorunur(fpp) && !elDurbunu.Acik && !Suda && (El != ElIsi.Silah || !Fuzede || !optik.Nisanda); bool gizle = H.kamera != null && H.kamera.GovdeGizli || govdeYok || Aracta && (aracKilitli || silahGizli); if (gizle != _gizle) { _gizle = gizle; tasiyici.Gizle(gizle); }
            tasiyici.fisek = atis.DolumFisek; if (H.animator != null) H.animator.dolumFisek = atis.DolumFisek; tasiyici.Kare(dt, DolumEvre, _shotGecen); var k = KareYonetici.Kamera; if (k == null) return; if (vm && fpp) BicakKamera(k.transform); var m = Mermi; bool silah = El == ElIsi.Silah; var an = H.animator; double hz = Aracta ? 0 : G.hiz; bool rahat = !Nisan && !atis.Dolduruyor && !(atis.NisT > 0) && !K.Ates;
            var y = yakin.Su; var yu = yakin.Yumruk; string g = canta.Elde; var gg = new GozGirdi
            {
                gorunur = vm, silah = g, desen = g != null ? DesenVeri.Silah(S.desenKodu, g) : "", durbun = g != null ? canta.AnaDurbun(g) : "kirmizi", namluEki = g != null ? canta.Ek(g, "namlu") ?? "" : "", yanVar = g != null && canta.YanVar(g), yanAcik = g != null && canta.Etkin == "yan",
                kinda = Sirtta, bicakta = Bicakta, iyilesiyor = iyi.Esya != null, bicakTur = BicakTuru, bicakDesen = DesenVeri.BicakDeseni(S.desenKodu), su = y == Vurus.Sag ? "sag" : y == Vurus.Sol ? "sol" : y == Vurus.Agir ? "agir" : y == Vurus.Cek ? "cek" : y == Vurus.Bak ? "bak" : null, suT = (float)yakin.T,
                yumruk = El == ElIsi.Yumruk, gard = (float)yakin.Gard, yumrukVar = yu != Vurus.Yok, bomba = bomba.Hal, sis = bomba.Sis, bombaCikti = bomba.Hal == BombaHali.At && bomba.T > BombaEli.CikisSn, bombaDesen = DesenVeri.Bomba(S.desenKodu, bomba.Sis),
                nisan = (float)optik.K, dolum = silah ? DolumEvre : -1f, fisek = atis.DolumFisek, atisGecen = _shotGecen, incele = silah ? (float)_inc : -1f, bosDolum = atis.BosDolum, sarjorBos = silah && m != null && m.sarjor <= 0, tetik = atis.Tetik, demir = Durbun == "demir", hizliAl = _hizliAl > 0f,
                kosu = rahat && hz > 3.4 ? 1f : 0f, depar = rahat && G.yerde && G.durus == 0 ? G.kosu && hz > 4 ? 1f : hz > 3.4 ? .42f : 0f : 0f, rahat = rahat, yerde = Aracta || G.yerde, hareketli = hz > .3, hiz = (float)hz, vy = Aracta ? 0f : (float)G.vy, yan = hz > .1 ? (float)(H.Durum.sag / hz) : 0f, adim = an != null && !Aracta ? (float)an.adim.evre : -1f
            };
            goz.Kare(gg, k, dt);
            DurumYaz();
        }
        // bicakvur.js kameraTep: savururken ve isabette bakış hafifçe sallanır
        void BicakKamera(Transform k)
        {
            var v = yakin.Su; float t = (float)yakin.T, i = (float)yakin.Isabet; if (v != Vurus.Sag && v != Vurus.Sol && v != Vurus.Agir && i <= 0f) return; float S0(float a, float b) => DolumEgrisi.Yum(a, b, t); float x = 0f, yy = 0f, z = 0f;
            if (v == Vurus.Sag || v == Vurus.Sol || v == Vurus.Agir) { float a = S0(.12f, .26f) * (1f - S0(.3f, .46f)), b = S0(.3f, .42f) * (1f - S0(.46f, .85f)), s = v == Vurus.Sag ? 1f : v == Vurus.Sol ? -1f : 0f; yy = s * (-.006f * a + .014f * b); z = s * (.004f * a + .016f * b); x = v == Vurus.Agir ? .012f * a - .024f * b : -.006f * b; }
            if (i > 0f) x += Mathf.Sin(i * 60f) * .01f * i; k.localRotation *= Quaternion.Euler(-x * Mathf.Rad2Deg, -yy * Mathf.Rad2Deg, z * Mathf.Rad2Deg);
        }

        // ------------------------------------------------------------------ arayüz durumu
        int _cantaImza; readonly List<(string silah, int yedek, bool tasinan)> _mer = new List<(string, int, bool)>();
        void DurumYaz()
        {
            var d = S.durum; d.can = can; d.enerji = (float)iyi.Enerji; d.yarali = yarali; d.sag = sag; d.kanSn = (float)kan; d.konum = Yer; d.yon = YonY; d.suda = Suda; d.nisanda = Nisanda; d.durbunde = optik.Nisanda && OptikMotoru.Buyuten(optik.Tur) && optik.K > .3; d.elDurbunu = elDurbunu.Acik; d.tekrarDoluyor = atis.Dolduruyor; d.dolum = Mathf.Max(0f, DolumEvre);
            d.durbunBuyutme = optik.Nisanda ? (float)optik.BuyutmeSu(Durbun) : 1f; bool deg = Nisan && OptikMotoru.Degisken(Durbun, out double az, out double cok) && (OptikMotoru.Buyuten(Durbun) || Durbun == "fuze"); if (deg) { OptikMotoru.Degisken(Durbun, out az, out cok); d.buyutme = new BuyutmeAyari { var = true, az = (float)az, cok = (float)cok, simdi = (float)optik.Hedef(Durbun) }; } else d.buyutme = default;
            d.bombaHazir = bomba.Hal != BombaHali.Yok; var e = El; d.secili = e == ElIsi.Bomba ? bomba.Sis ? 5 : 4 : e == ElIsi.Bicak ? 3 : e == ElIsi.Silah ? canta.ElYuva : -1; var g = Silah; var i = Girdi(false); d.sacilma = g != null && e == ElIsi.Silah ? (float)(Deger.Sacilma * atis.SacilmaCarpani(g, i)) : 0f; d.nisangahAcikligi = d.sacilma;
            bool f = Fuzede; var fz = new FuzeGostergesi { uyari = S.fuze.Uyari }; if (f) { var m = Mermi; fz.acik = true; fz.durbunde = optik.Nisanda && optik.K > .5; fz.kilitli = kilit.Kilitli; fz.doluyor = atis.Dolduruyor; fz.mermi = m != null ? m.sarjor + m.Yedek : 0; fz.koni = fz.durbunde ? SilahVeri.Fuze.koniDurbun : SilahVeri.Fuze.koni; fz.ilerleme = Mathf.Clamp01((float)kilit.Sure / SilahVeri.Fuze.kilit); if (kilit.Hedef >= 0 && SavasAraclari.Orta(kilit.Hedef, out var h)) { fz.hedefVar = true; fz.hedef = h; fz.uzaklik = Vector3.Distance(h, Yer); } } d.fuze = fz;
            for (int q = 0; q < 3; q++) { var y = d.yuvalar[q]; string a = canta.Yuva[q]; if (a == null) continue; var z = canta.Bekleyen(q); var m = canta.MermiAl(a); y.sarjor = canta.SarjorKapasite(q); y.mermi = z != null ? z.mermi : m != null ? m.sarjor : 0; y.yedek = m != null ? m.Yedek : 0; }
        }
        /// <summary>Çanta, yuva ve eklenti listeleri (değişince).</summary>
        internal void CantaYaz()
        {
            var d = S.durum; d.kaskSeviye = canta.KaskDayanim > 0 ? canta.KaskSeviye : 0; d.kaskDayanim = (float)canta.KaskDayanim; d.yelekSeviye = canta.YelekSeviye; d.yelekDayanim = canta.YelekYuzde; d.cantaSeviye = canta.CantaSeviye; d.cantaDolu = (float)canta.Yuk; d.cantaKapasite = (float)canta.Kapasite; d.bomba = canta.Esya.Al("nade"); d.sis = canta.Esya.Al("sis");
            for (int q = 0; q < 3; q++)
            {
                var y = d.yuvalar[q]; string a = canta.Yuva[q]; y.eklentiler.Clear(); if (a == null) { y.id = y.desen = y.durbun = y.kalibre = y.atisModu = ""; y.mermi = y.sarjor = y.yedek = 0; y.tek = false; continue; } var g = SilahVeri.Bul(a); var z = canta.Bekleyen(q); var t = z != null ? z.durbun : canta.Takili.Al(a); var ek = z != null ? z.ekler : canta.Ekler.Al(a);
                y.id = a; y.desen = DesenVeri.Silah(S.desenKodu, a); y.durbun = t != null && t.ana != null ? t.ana : "kirmizi"; y.kalibre = g.kalibre; y.tek = canta.Tekli[q] || g.atis == "tek"; y.atisModu = g.atis != "seri" ? "tek" : canta.Tekli[q] ? "tekli" : "oto"; if (ek != null) for (int j = 0; j < ek.Sayi; j++) y.eklentiler.Add(ek.Deger[j]); if (t != null && t.yan) y.eklentiler.Add("yan");
            }
            var b = d.yuvalar[3]; b.id = "Bicak_" + BicakTuru; b.desen = DesenVeri.BicakDeseni(S.desenKodu); var L = d.canta; L.Clear(); canta.Mermiler(_mer); foreach (var (s, n, _) in _mer) if (n > 0) L.Add(new CantaSatiri { id = "m_" + s, ad = SavasCantasi.EsyaAdi("m_" + s), adet = n, agirlik = n * Esya.EsyaVeri.MermiAgirligi(s) });
            for (int j = 0; j < canta.Esya.Sayi; j++) if (canta.Esya.Deger[j] > 0) L.Add(new CantaSatiri { id = canta.Esya.Ad[j], ad = SavasCantasi.EsyaAdi(canta.Esya.Ad[j]), adet = canta.Esya.Deger[j], agirlik = canta.Esya.Deger[j] * (float)SavasCantasi.Agirlik(canta.Esya.Ad[j]) }); foreach (var q in canta.Bosta) L.Add(new CantaSatiri { id = q, ad = SavasCantasi.EsyaAdi(q), adet = 1, agirlik = (float)SavasCantasi.Agirlik(q) }); d.esyaSurumu++;
        }

        /// <summary>Ağ durumunun savaş alanları (web net-vps.js durum); hareket alanlarını maç akışı doldurur.</summary>
        public void AgYaz(ref Ag.YerelDurum y)
        {
            var e = El; y.Silah = Ag.AgTablo.SilahNo(canta.Elde); y.AtisSayisi = _sayac; y.Nisan = Nisan || e == ElIsi.Silah && atis.NisT > 0 || bomba.Hal == BombaHali.Ger; y.Susturucu = Susturucu; y.SilahSirtta = Sirtta; y.BicakElde = Bicakta; y.YumrukModu = yakin.SonYumrukSag; y.BombaElde = bomba.Hal != BombaHali.Yok; y.SarjorSuruyor = atis.Dolduruyor; y.SarjorIlerleme = Mathf.Max(0f, DolumEvre); y.SarjorBostu = atis.BosDolum; y.Durbun = canta.DurbunKodu;
        }
    }
}
