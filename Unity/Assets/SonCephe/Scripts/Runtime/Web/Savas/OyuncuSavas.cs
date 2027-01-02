using System;
using System.Collections.Generic;
using SonCephe.Performance;
using SonCephe.Web.Hareket;
using SonCephe.Web.Oyun;
using SonCephe.Web.Performans;
using SonCephe.Web.Ses;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    public enum ElIsi { Silah, Bicak, Yumruk, Bomba }

    /// <summary>
    /// Yerel oyuncunun silahı ve canı (web/game.js updatePlayer'ın ateş kısmı, reloadGun, holster, silahSec, knife, yumruk, nade, shoot). Çevrim içinde isabet yalnız bildirilir; hasar, bayılma ve ölüm sunucudan gelir.
    /// Eğitim'de (mac yok) hedef ve kuklalar yerelde hesaplanır. Eşya, iyileşme ve kaldırma OyuncuSavas.Esya.cs'te, çizilen silah ve birinci şahıs OyuncuSavas.Gorunum.cs'tedir.
    /// </summary>
    public sealed partial class OyuncuSavas
    {
        readonly SavasYonetici S; OyuncuHareket H => S.oyuncu; HareketGovde G => S.oyuncu.Govde; KontrolMantigi K => S.oyuncu.Kontrol; Ag.Mac Mac => S.mac; bool Net => S.mac != null;
        public readonly SavasCantasi canta = new SavasCantasi(); public readonly AtisMotoru atis = new AtisMotoru(); public readonly TepmeMotoru tepme = new TepmeMotoru(); public readonly OptikMotoru optik = new OptikMotoru(); public readonly ElDurbunu elDurbunu = new ElDurbunu();
        public readonly BombaEli bomba = new BombaEli(); public readonly YakinDovus yakin = new YakinDovus(); public readonly IyilesmeMotoru iyi = new IyilesmeMotoru(); public readonly FuzeKilidi kilit = new FuzeKilidi(); public readonly BulaniklikMotoru bulanik = new BulaniklikMotoru();
        public readonly SavasSesi ses = new SavasSesi(); public readonly ToplamaSirasi toplama; public readonly SavasHedefi hedef = new SavasHedefi { ben = true, dusman = false, ad = "ben" };

        public float can = 100f; public bool sag = true, yarali; public double kan; /// <summary>Maç akışı ateşi tümden kapatabilir (tören, sahne).</summary>
        public bool atesKapali; /// <summary>Araçtan sarkarak ateş (sürüş tarafı yazar): 0–1; .55'ten sonra nişan alınır.</summary>
        public float sarkma; /// <summary>Bu koltuktan elindeki silahla ateş edilebilir.</summary>
        public bool aracSilah; /// <summary>Kapalı ya da taramalı koltuk: eldeki silah hiç kullanılmaz.</summary>
        public bool aracKilitli = true; /// <summary>Oyuncunun içinde olduğu araç; yoksa −1.</summary>
        public int arac = -1; public bool surucu; /// <summary>Araçta otururken eldeki silah görünmez (sürüş yazar).</summary>
        public bool silahGizli; /// <summary>Gövde sahnede yok (ölünce izlerken, seyirci): elindekiler de çizilmez.</summary>
        public bool govdeYok;
        public bool Sirtta { get; private set; } = true; public bool Bicakta { get; private set; } bool _bicakSilah, _suSilah, _atesK, _suda, _aracta; double _inc = -1, _cekSes; int _sayac; float _hizliAl, _shotGecen = 9f, _suT; double _duyarT;
        float _kafaT = -9f, _isaretT, _bombaGer; int _kare; bool _duvar, _yavas; Vector3 _girisYeri;
        /// <summary>Çevrim içi durum iletisindeki atış sayısı.</summary>
        public int AtisSayisi => _sayac;
        /// <summary>Kendi atışımla isabet: nişangâh işareti (öldürdü, kafadan, renk).</summary>
        public event Action<bool, bool, Color> IsabetIsareti;
        /// <summary>Silah ateşledi (susturucusuz): düşman botları ve mini harita duyar.</summary>
        public event Action<Vector3, bool> AtesEttim;

        internal OyuncuSavas(SavasYonetici s)
        {
            S = s; toplama = new ToplamaSirasi(canta); canta.Simdi = () => S.Ms; canta.Duyuru += (y, sn) => S.Duyur(y, sn); canta.Ses += (a, v, h) => SesCalar.Cal(a, v, h); canta.Degisti += () => S.CantaDegisti(); canta.TakiliDegisti += g => { _silahYaz = true; };
            ses.Eldeki = () => El == ElIsi.Silah ? canta.Elde : null; kilit.Aday = FuzeAdayi; kilit.Bildir = h => { if (Net) Mac.FuzeKilitle(h); }; kilit.Bip = (v, h) => SesCalar.Cal("fuze_bip", v, h);
            elDurbunu.Degisti += ac => { SesCalar.Cal("kumas", ac ? .35f : .22f, ac ? 1.15f : .95f); if (ac) K.NisanBirak(); S.durum.elDurbunu = ac; }; EsyaKur();
        }

        // ------------------------------------------------------------------ hâl
        /// <summary>Elde ne var (web elHal).</summary>
        public ElIsi El => bomba.Hal != BombaHali.Yok ? ElIsi.Bomba : Bicakta ? ElIsi.Bicak : Sirtta || canta.Elde == null ? ElIsi.Yumruk : ElIsi.Silah;
        public bool Havada => H.baglam.havada; bool Suda => G.suda; bool Aracta => H.baglam.aracta; bool Tirman => H.Mantik.yuruyus.tir != null || H.Mantik.hal == HareketHali.Merdiven;
        bool _sandikAcik;
        bool Yaya => sag && !yarali && !Aracta && !Havada;
        /// <summary>Havan ya da obüs başında: ateş ve nişan düğmeleri o silahındır; yumruk, bıçak, bomba ve el dürbünü çalışmaz (game.js: HAVAN.oyuncu true dönünce silah işlenmez).</summary>
        bool Agirda => H.tutulu != null;
        SilahBilgi Silah => SilahVeri.Bul(canta.Elde); SilahDegeri Deger => canta.Elde != null ? canta.Deger(canta.Elde) : null; SilahMermisi Mermi => canta.MermiAl(canta.Elde);
        public bool Fuzede { get { var g = Silah; return g != null && g.fuze && El == ElIsi.Silah; } }
        /// <summary>Nişan alınıyor (web adsOn).</summary>
        public bool Nisan => sag && K.nisanIstek && El == ElIsi.Silah && !Suda && !Havada && (!Aracta || aracSilah);
        /// <summary>Dürbün görüntüsü verilebilir: dolum, silah çekme ve bomba sırasında silah gözden iner.</summary>
        bool Nisanda => Nisan && !atis.Dolduruyor && !(atis.CekKalan > 0) && !(Aracta && !(sarkma > .55f));
        string Durbun => Fuzede ? "fuze" : canta.Elde != null ? canta.Etkin : "demir";
        bool Susturucu { get { var d = Deger; return d != null && d.Namlu == "susturucu"; } }
        Vector3 Yer => H.transform.position; static float GozBoyu(int durus) => durus == 2 ? .35f : durus == 1 ? 1.05f : 1.45f;
        /// <summary>Nişanın çıktığı yer ve yön; araçta kamera oyuncu hareketinden bağımsız olduğundan kameradan okunur.</summary>
        void Bakis(out Vector3 o, out Vector3 d) { if (Aracta || H.kamera == null) { var k = KareYonetici.Kamera; if (k != null) { o = k.transform.position; d = k.transform.forward; return; } } if (H.kamera != null && H.kamera.NisanYeri != Vector3.zero) o = H.kamera.NisanYeri; else o = Yer + Vector3.up * 1.6f; d = H.Bakis; }
        void Ses(string ad, float v, float h = 1f) => SesCalar.Cal(ad, v, h);

        /// <summary>Maçın ya da Eğitim'in başında: çanta, can ve eller sıfırlanır.</summary>
        public void Basla(IReadOnlyDictionary<string, int> esya, double kapasite, params string[] silahlar)
        {
            canta.Basla(esya, kapasite, silahlar); can = 100f; sag = true; yarali = false; kan = 0; iyi.Iptal(); iyi.Enerji = 0; bomba.Birak(); yakin.Birak(); Bicakta = _bicakSilah = _suSilah = false; atis.SilahDegisti(0); tepme.Sifirla(); optik.Sifirla(); bulanik.Sil(); kilit.Dusur(); toplama.Sil(); ses.Temizle(); _inc = -1; _sayac = 0; _atesK = false; KaldirmaSil(); elDurbunu.Ayar(false, false);
            Sirtta = canta.Elde == null; _silahYaz = true; S.CantaDegisti();
        }

        // ------------------------------------------------------------------ silah seçme
        /// <summary>Silah sırta ya da ele (web holster).</summary>
        public void Kina(bool sirta)
        {
            if (!sag || Aracta && surucu || Havada || yarali || Suda && Sirtta || sirta == Sirtta && canta.Elde != null) return; if (canta.Elde == null) { S.Duyur("Silahın yok · evlerden silah bul", 1.4f); return; }
            Sirtta = sirta; atis.DolumIptal(); _inc = -1; if (sirta) K.NisanBirak(); else { atis.CekKalan = .34; yakin.Birak(); } Ses("silah_cek", .5f, sirta ? .85f : 1.05f); S.Duyur(sirta ? "Silah sırtta · daha hızlı koşarsın" : "Silah elde", 1.2f); if (H.animator != null && !sirta) H.animator.SilahIsi("Cek", .34f); _silahYaz = true; S.CantaDegisti();
        }
        /// <summary>Yuva düğmesi (web yuvaBas): eldeki yuva sırta gider, öbürü ele gelir. 3: bıçak.</summary>
        public void YuvaBas(int i)
        {
            if (i == 3) { BicakAl(!Bicakta); return; } if (i < 0 || i > 2 || canta.Yuva[i] == null) return; if (bomba.Hal != BombaHali.Yok) { if (bomba.Hal == BombaHali.At) return; BombaBirak(false); } if (Bicakta) BicakAl(false, false);
            if (!Sirtta && canta.ElYuva == i) Kina(true); else YuvaSec(i);
        }
        void YuvaSec(int i)
        {
            if (yarali || !sag || Aracta && surucu || Havada || Suda) return; bool ayni = canta.ElYuva == i; if (Sirtta) { Kina(false); if (ayni || Sirtta) return; } if (!canta.Sec(i)) return; SilahSecildi(.4); Ses("silah_cek", .6f);
        }
        /// <summary>Ele yeni silah geldi (yuva değişti, yerden alındı).</summary>
        void SilahSecildi(double cek)
        {
            Sirtta = canta.Elde == null; atis.SilahDegisti(cek, canta.Elde); _inc = -1; canta.YanAcik = false; _shotGecen = 9f; _silahYaz = true; if (H.animator != null && !Sirtta && cek > .2) H.animator.SilahIsi("Cek", (float)cek); S.CantaDegisti();
        }
        public void Doldur()
        {
            if (Bicakta) { if (yakin.Bak()) Ses("silah_cek", .2f, 1.8f); return; } if (yarali || !sag || El != ElIsi.Silah || Aracta && aracKilitli) return; var g = Silah; if (!atis.DolumBasla(Deger, Mermi)) return;
            _inc = -1; SavasSesi.Dolum(g, (float)atis.DolumSuresi); if (EfektYonetici.KelebekMi(S.desenKodu, g.id)) EfektYonetici.KelebekSilah(NamluSimdi, (float)atis.DolumSuresi); if (H.animator != null) H.animator.SilahIsi("Doldur", (float)atis.DolumSuresi);
        }
        /// <summary>Silahı incele (yuvaya basılı tutunca).</summary>
        public void Incele()
        {
            if (Bicakta) { Doldur(); return; } var g = Silah; if (!Yaya || El != ElIsi.Silah || g.fuze || atis.Dolduruyor || Nisan || iyi.Esya != null || _inc >= 0 || G.hiz > 5) return; _inc = 0; if (H.animator != null) H.animator.SilahIsi("Incele", GozVeri.InceSure); if (EfektYonetici.KelebekMi(S.desenKodu, g.id)) EfektYonetici.KelebekSilah(NamluSimdi, 0f);
        }
        (Vector3, Vector3, bool) NamluSimdi() => (NamluYeri(out _), H.Bakis, El == ElIsi.Silah);
        public void AtisModu()
        {
            var g = Silah; if (g == null) return; if (g.atis != "seri") { S.Duyur("Bu silah yalnız tek atış yapar", 1.2f); return; } int y = canta.ElYuva; if (y < 0) return; canta.Tekli[y] = !canta.Tekli[y]; S.CantaDegisti(); S.Duyur(canta.Tekli[y] ? "Atış modu: tek atış" : "Atış modu: otomatik", 1f);
        }

        // ------------------------------------------------------------------ bıçak ve yumruk
        string BicakTuru => DesenVeri.BicakTuru(S.desenKodu); 
        public void BicakAl(bool al, bool geriVer = true)
        {
            if (Suda || !Yaya || Bicakta == al) return; if (!al)
            {
                if (yakin.Bekleme > 0) return; Bicakta = false; yakin.Birak(); _silahYaz = true; if (!geriVer) return; if (_bicakSilah && canta.Elde != null) Kina(false); else { Ses("silah_cek", .3f, 1.3f); S.Duyur("Bıçak kında · ateş: yumruk", 1.4f); } S.CantaDegisti(); return;
            }
            if (bomba.Hal == BombaHali.At) return; if (bomba.Hal != BombaHali.Yok) BombaBirak(false); _bicakSilah = !Sirtta && canta.Elde != null; if (_bicakSilah) Kina(true); Bicakta = true; yakin.Birak(); K.NisanBirak(); yakin.Cek(); Ses("silah_cek", .35f, 1.5f); S.Duyur("Bıçak elde · ateş: savur · nişan: sapla · şarjör: incele", 2.2f); _silahYaz = true; S.CantaDegisti();
        }
        void Savur(bool agir)
        {
            if (Suda || !Yaya || Tirman) return; var v = yakin.Vur(agir, YakinDovus.AgirCarpan(BicakTuru)); if (v == Vurus.Yok) return; atis.DolumIptal(); IyilesmeKes("vuruş");
            if (H.animator != null) H.animator.Eylem(YakinDovus.Bilgi(v).klip, (float)yakin.Sure); Ses("bicak", agir ? .75f : .6f, agir ? .78f : v == Vurus.Sag ? 1.12f : 1f);
        }
        void YumrukAt()
        {
            if (Suda || !Yaya || Tirman || iyi.Esya != null || Kaldiriyor || G.durus == 2) return; var v = yakin.YumrukAt(); if (v == Vurus.Yok) return; if (H.animator != null) H.animator.Eylem(v == Vurus.YumrukSag ? "Punch_Cross" : "Punch_Jab", (float)yakin.YumrukSn); Ses("yumruk_savur", .5f, v == Vurus.YumrukSag ? .96f : 1.08f);
        }
        void VurusIsabet(Vurus v)
        {
            if (!sag) return; bool y = v == Vurus.YumrukSag || v == Vurus.YumrukSol; if (y && El != ElIsi.Yumruk) return; var ben = Yer; var f = H.Bakis; f.y = 0f; f.Normalize(); int dr = G.durus; var goz = ben + Vector3.up * (y ? dr > 0 ? 1f : 1.4f : dr == 2 ? .4f : dr == 1 ? 1f : 1.45f);
            SavasHedefi h = null; float en = YakinDovus.Erim(v); var L = SavasHedefi.Hepsi;
            for (int i = 0; i < L.Count; i++) { var u = L[i]; if (u.ben || !u.yasiyor || !u.dusman || y && u.arac >= 0) continue; if (!YakinDovus.Erer(v, ben, f, u.konum, en, out float d) || y && !SavasDunyasi.Gorur(goz, u.konum + Vector3.up * (u.durus == 2 ? .4f : 1.1f))) continue; en = d; h = u; }
            if (h != null)
            {
                yakin.Isabet = y ? .6 : 1; bool oldu = false; if (Net) { if (S.Sahada) { if (y) Mac.YumrukVurdu(h.no); else Mac.BicakVurdu(h.no, v == Vurus.Agir); } } else { oldu = S.YerelHasar(h, YakinDovus.Hasar(v), y ? "yumruk" : "bicak", false, null); EfektYonetici.Isabet(h.no, h.konum + Vector3.up * (h.durus == 2 ? .35f : 1.2f), h.durus == 2, y ? DesenVeri.Eldiven(S.desenKodu) : DesenVeri.BicakDeseni(S.desenKodu)); }
                EfektYonetici.Carpma(h.konum + Vector3.up * (y ? 1.35f : 1.2f) - (y ? f * .2f : Vector3.zero), "et", false); if (y) Ses("yumruk", .95f, UnityEngine.Random.Range(.94f, 1.08f)); else Ses("carpma_et", v == Vurus.Agir ? 1f : .85f, v == Vurus.Agir ? .8f : 1.15f); if (!Net) Isaret(oldu, false); return;
            }
            var dd = f; dd.y = Mathf.Tan(Mathf.Clamp((float)G.pitch, y ? -.9f : -1.1f, y ? .7f : .9f)); dd.Normalize(); if (!SavasDunyasi.Aktif.Isin(goz, dd, y ? 1.05f : 1.45f, out var w)) return; yakin.Isabet = y ? .4 : .7; EfektYonetici.Carpma(goz + dd * (w.t - .02f), w.malzeme == "metal" ? "metal" : "beton", false); if (y) Ses("yumruk", .5f, 1.2f); else Ses("carpma_metal", .5f, 1.35f);
        }

        // ------------------------------------------------------------------ bomba
        /// <summary>Bomba düğmesi: ele alır ya da vazgeçer (web nade).</summary>
        public void BombaBas()
        {
            if (bomba.Hal != BombaHali.Yok) { if (bomba.Hal != BombaHali.At) BombaBirak(); return; } string t = canta.BombaTur; if (Donmus || Suda || !Yaya || Tirman || canta.Esya.Al(t) <= 0 || yakin.Bekleme > 0 || yakin.YumrukBekleme > 0) return;
            bool bc = Bicakta, sl = bc ? _bicakSilah : !Sirtta && canta.Elde != null; if (bc) { Bicakta = false; yakin.Birak(); } if (!Sirtta && canta.Elde != null) Kina(true); K.NisanBirak(); iyi.Iptal(); yakin.Birak(); bomba.Al(t == "sis", sl, bc); _atesK = true; _bombaGer = 0f;
            if (H.animator != null) H.animator.Eylem("Bomba_Tut", .3f, true); Ses("silah_cek", .35f, 1.4f); S.Duyur("Ateşe basılı tut: nişan al · bırak: at · bombaya bas: vazgeç", 2.6f); _silahYaz = true; S.CantaDegisti();
        }
        void BombaBirak(bool don = true)
        {
            if (bomba.Hal == BombaHali.Yok) return; bool atiyordu = bomba.Hal == BombaHali.At; bomba.Birak(); if (H.animator != null && !atiyordu) H.animator.EylemBirak(); S.bomba.Gizle(); _silahYaz = true;
            if (don && Yaya && Sirtta && !Suda && !Tirman) { if (bomba.SilahVardi && canta.Elde != null && !bomba.BicakVardi) Kina(false); else if (bomba.BicakVardi) { BicakAl(true); _bicakSilah = bomba.SilahVardi; } } S.CantaDegisti();
        }
        /// <summary>El bombası ile sis arasında geçiş (web bombaDegis).</summary>
        public void BombaDegis(string tur = null)
        {
            if (bomba.Hal == BombaHali.At) return; string y = tur ?? (canta.BombaTur == "sis" ? "nade" : "sis"); if (!(canta.Esya.Al(y) > 0)) { S.Duyur(SavasCantasi.EsyaAdi(y) + " yok", 1f); return; } if (canta.BombaTur != y || tur == null) Ses("ui_tik", .5f); canta.BombaTur = y; if (bomba.Hal != BombaHali.Yok) bomba.Sis = y == "sis"; _silahYaz = true; S.CantaDegisti();
        }
        void BombaKare(float dt)
        {
            if (bomba.Hal == BombaHali.Yok) return; string t = bomba.Sis ? "sis" : "nade"; int n = canta.Esya.Al(t); bool at = bomba.Hal == BombaHali.At; if (iyi.Esya != null && !at) { BombaBirak(); return; }
            if (!Yaya || Suda || Bicakta || !Sirtta && canta.Elde != null && !at || !at && n <= 0) { BombaBirak(n <= 0); return; }
            Bakis(out _, out var d); bool nis = K.nisanIstek; if (nis && !at) K.NisanBirak(); var o = bomba.Kare(dt, K.Ates && !Donmus, nis, Tirman, d, n); if (bomba.Hal == BombaHali.Ger) _bombaGer += dt; else _bombaGer = 0f; var a = H.animator;
            switch (o)
            {
                case BombaOlayi.Gerildi: if (a != null) a.Eylem("Bomba_Ger", .23f, true); Ses("silah_cek", .25f, 1.9f); break;
                case BombaOlayi.Indirildi: _atesK = true; if (a != null) a.Eylem("Bomba_Tut", .3f, true); if (nis) S.Duyur("Atış iptal", 1f); break;
                case BombaOlayi.AtisBasladi: _atesK = true; if (a != null) a.Eylem("Bomba_At", .74f); IyilesmeKes("bomba"); break;
                case BombaOlayi.ElindenCikti: if (n > 0) { canta.Kullan(t); var y = BombaMotoru.AtisYeri(Yer, YonY, GozYuksek, SavasDunyasi.Aktif); S.bomba.At(y, bomba.Yon, bomba.Sis, DesenVeri.Bomba(S.desenKodu, bomba.Sis), S.Ben, true); if (Net) Mac.BombaAt(y, bomba.Yon, bomba.Sis); Ses("bicak", .35f, .7f); } _silahYaz = true; break;
                case BombaOlayi.YeniBomba: _atesK = false; if (a != null) a.Eylem("Bomba_Tut", .3f, true); Ses("silah_cek", .3f, 1.5f); _silahYaz = true; S.CantaDegisti(); break;
                case BombaOlayi.Vazgecti: _atesK = true; bomba.Al(bomba.Sis, bomba.SilahVardi, bomba.BicakVardi); BombaBirak(); return;
                case BombaOlayi.Bitti: _atesK = true; bomba.Al(bomba.Sis, bomba.SilahVardi, bomba.BicakVardi); BombaBirak(); return;
            }
            if (Tirman || bomba.Hal != BombaHali.Ger && bomba.Hal != BombaHali.Tut) { S.bomba.Gizle(); return; } var k = KareYonetici.Kamera; if (bomba.Hal == BombaHali.Ger && k != null) S.bomba.Ciz(BombaMotoru.AtisYeri(Yer, YonY, GozYuksek, SavasDunyasi.Aktif), d, bomba.Sis, k.transform.position); else S.bomba.Gizle();
        }
        float YonY => 180f - (float)G.yaw * Mathf.Rad2Deg; float GozYuksek => (float)Gorus.Goz[Mathf.Clamp(G.durus, 0, 2)];
        bool Donmus => S.donmus || atesKapali;

        // ------------------------------------------------------------------ füze
        int FuzeAdayi(int onceki, bool durbun)
        {
            var A = SavasAraclari.Aktif; if (A == null) return -1; Bakis(out var o, out var d); int iyiNo = -1; float en = durbun ? SilahVeri.Fuze.koniDurbun : SilahVeri.Fuze.koni;
            for (int i = 0; i < A.Sayi; i++)
            {
                if (i == arac || !A.Yer(i, out var y) || !A.DusmanVar(i)) continue; y.y += 1.2f; var v = y - o; float L = v.magnitude; if (L < 8f || L > 400f) continue; float a = FuzeMotoru.Aci(d, v / L); float sinir = (durbun ? SilahVeri.Fuze.koniDurbun : SilahVeri.Fuze.koni) * (i == onceki ? 1.5f : 1f); if (a > sinir) continue; if (i == onceki) a *= .6f; if (a < en && SavasDunyasi.Gorur(o, y) && !SisYonetici.Kapali(o, y)) { en = a; iyiNo = i; }
            }
            return iyiNo;
        }
        void FuzeKare(float dt)
        {
            bool elde = Fuzede && sag && !yarali && !Aracta && !Suda && !Havada; if (!elde) { kilit.Kare(dt, false, false, false); return; } bool dur = optik.Nisanda && optik.K > .5; var m = Mermi; bool hazir = !(atis.CekKalan > 0) && bomba.Hal == BombaHali.Yok; var ist = kilit.Tetik(dt, atis.Tetik && hazir, dur); kilit.Kare(dt, hazir, m != null && m.sarjor > 0 && !atis.Dolduruyor, dur);
            if (m == null) return; if (m.sarjor <= 0 && m.Yedek > 0 && !atis.Dolduruyor && !(atis.Bekleme > 0)) Doldur(); if (ist == FuzeIstek.Yok || atis.Dolduruyor || atis.Bekleme > 0) return;
            if (ist == FuzeIstek.KilitYok) { S.Duyur("Kilit tamamlanmadı", 1f); return; }
            if (m.sarjor <= 0) { Ses("bos_tetik", .5f); atis.Bekleme = .3; if (m.Yedek > 0) Doldur(); else S.Duyur("Füze kalmadı", 1.2f); return; }
            if (Donmus) return; m.sarjor--; atis.Bekleme = .6; atis.AtisT = .45; atis.NisT = .9; _shotGecen = 0f; S.atisVar = true; Bakis(out var go, out var d); Vector3 o; if (optik.Nisanda || H.baglam.fpp) o = go; else { o = Yer + Vector3.up * (G.durus == 2 ? .4f : G.durus == 1 ? 1.05f : 1.55f); var son = go + d * SavasDunyasi.Isin(go, d, 400f); d = (son - o).normalized; }
            var yan = Vector3.Cross(Vector3.up, d).normalized; o += d * .8f + yan * .16f; int h = kilit.Kilitli ? kilit.Hedef : -1; S.fuze.BenAttim(o, d, h); if (Net) Mac.FuzeAt(d, h); kilit.Dusur(); G.pitch += .03; goz.Itme(.03f); optik.Atis(2.4); _sayac++; if (AtesEttim != null) AtesEttim(o, false); S.CantaDegisti();
        }

        // ------------------------------------------------------------------ ateş
        AtisGirdi Girdi(bool tetik)
        {
            var g = Silah; bool nis = Nisan; return new AtisGirdi { tetik = tetik, kaldirildi = !K.Ates && !_atesK && El == ElIsi.Silah && !yarali, birakinca = g != null && (g.parca > 1 ? SavasAyari.PompaliBirakinca : SavasAyari.KurmaliBirakinca), tekli = canta.ElYuva >= 0 && canta.Tekli[canta.ElYuva], aracta = Aracta,
                engel = Aracta && (!aracSilah || !(sarkma > .55f)) || yakin.Bekleme > 0 || bomba.Mesgul > 0, nisanda = nis, fpp = H.baglam.fpp, hareketli = G.hiz > .5, yerde = G.yerde, durus = G.durus, buyutme = OptikMotoru.Buyutme(Durbun) };
        }
        void Ates(SilahBilgi g, in AtisGirdi i)
        {
            var d = Deger; var m = Mermi; Bakis(out var go, out var yon); bool sus = Susturucu, gozde = optik.Nisanda && optik.Tp >= .6 || i.fpp; Vector3 o, dd;
            if (gozde || Aracta) { o = go; dd = yon; } else { o = Yer + Vector3.up * GozBoyu(i.durus); dd = (MermiYonetici.NisanNoktasi(go, yon, g.menzil, Yer, hedef, arac) - o).normalized; }
            double sac = atis.SacilmaCarpani(g, i) * d.Sacilma; Isaretle(go, yon, g.menzil); var nm = NamluYeri(out bool vm); if (S.poligon != null) { S.poligon.AtisSayisi++; S.PoligonYaz(); }
            for (int k = Mathf.Max(1, g.parca); k > 0; k--) Mermi1(g, o, AtisMotoru.Sac(dd, sac), nm, !i.nisanda);
            float kis = d.Namlu == "susturucu" ? .3f : d.Namlu == "alev" ? .6f : 1f; if (i.nisanda) { /* nişan alırken alev, ışığı ve mermi izi gözün önünde beyaz parlama yapıyordu: yalnız kovan atılır */ if (vm) EfektYonetici.KovanGozde(goz.NamluGoz, g.id, goz.Kok); else EfektYonetici.Kovan(nm, yon, g.id); } else if (vm) EfektYonetici.NamluAtesiGoz(nm, yon, g.id, d.Namlu == "susturucu" ? .22f : d.Namlu == "alev" ? .5f : 1f, goz.Olcek, S.desenKodu, goz.NamluGoz, goz.Kok); else EfektYonetici.NamluAtesi(nm, yon, g.id, kis, S.desenKodu);
            _sayac++; _shotGecen = 0f; S.atisVar = true; tepme.Atis(g.tepme, d.TepmeOrani, i.nisanda, i.nisanda ? OptikMotoru.Buyutme(Durbun) : 1, i.durus, Aracta); if (vm) goz.Atis((float)d.Tepme); optik.Atis(d.Tepme); atis.AtisSonrasi(); _inc = -1; if (H.animator != null && H.animator.SilahIsinde && !atis.Dolduruyor) H.animator.SilahIsiBirak();
            ses.Ben(g, sus, m.sarjor, d.Sarjor); if (AtesEttim != null) AtesEttim(o, sus); if (!sus) { _duyarT = S.Ms; }
            S.CantaDegisti();
        }
        void Mermi1(SilahBilgi g, Vector3 o, Vector3 d, Vector3 nm, bool izli)
        {
            var s = S.mermi.At(o, d, g.menzil, g.id, nm, hedef, arac, izli); if (s.kisi != null)
            {
                if (Net) { if (S.Sahada) Mac.MermiVurdu(s.kisi.no, Ag.AgTablo.SilahNo(g.id), o, d, s.kafa); return; } if (!s.kisi.kukla) return;
                double h = HasarHesabi.Mermi(SilahDegeri.Tam(g.hasar), s.t, SilahDegeri.Tam(g.menzil), s.kafa); if (!s.kisi.yarali) h = HasarHesabi.Keskin(g.id, h, 999); bool oldu = S.YerelHasar(s.kisi, (float)h, "mermi", s.kafa, g.id, s.t); Isaret(oldu, s.kafa); EfektYonetici.Isabet(s.kisi.no, s.kisi.konum + Vector3.up * 1.2f, false, DesenVeri.Silah(S.desenKodu, g.id));
            }
            else if (s.hedefVar && S.poligon != null) { var r = S.poligon.Vuruldu(s.hedef, Yer); S.PoligonIsabet(s.hedef, r); Isaret(false, r.tam); }
            else if (s.arac >= 0 && S.Sahada) { if (Net) Mac.GovdeVurdu(s.arac, o, d, s.lastik); else if (SavasAraclari.Aktif != null) SavasAraclari.Aktif.Vuruldu(s.arac, g.botHasar > 0 ? g.botHasar : g.hasar, d, s.lastik); }
        }
        // dusman.js ates: nişangâh görünen düşmanın üstündeyken atılınca takıma işaret
        void Isaretle(Vector3 o, Vector3 d, float menzil)
        {
            if (!Net || Mac.Uyeler.Count < 2 || !S.Sahada) return; float en = Mathf.Min(menzil, 440f); double b = SavasDunyasi.Isin(o, d, en); SavasHedefi h = null; var L = SavasHedefi.Hepsi;
            for (int i = 0; i < L.Count; i++) { var u = L[i]; if (u.ben || !u.dusman || !u.yasiyor) continue; if (DusmanIsaretleri.Ustunde(u.konum, u.durus, o, d, b, out double t)) { b = t; h = u; } }
            if (h != null && !SisYonetici.Kapali(o, h.konum) && S.isaret.Bildir(h.no, S.An)) Mac.DusmanIsaretle(h.no);
        }
        /// <summary>İsabet işareti (web hitMarker): kafadan isabette kısa tık, renk öldüren desenin rengi.</summary>
        public void Isaret(bool oldurdu, bool kafa)
        {
            float t = Time.unscaledTime; if (kafa) { if (t - _kafaT > .06f) Ses("kafa_tik", .95f, UnityEngine.Random.Range(.97f, 1.04f)); _kafaT = t; } bool kz = t - _kafaT < .26f; var id = DesenVeri.Olduren(S.desenKodu, canta.Elde, El == ElIsi.Bicak ? "bicak" : El == ElIsi.Yumruk ? "yumruk" : El == ElIsi.Bomba ? "bomba" : "mermi", null); var q = DesenVeri.Bul(id);
            if (IsabetIsareti != null) IsabetIsareti(oldurdu, kz, kz ? new Color32(0xff, 0x1a, 0x12, 255) : q != null && q.renk != null && q.renk.Length > 0 ? q.renk[0] : Color.white); S.durum.IsabetYaz(new IsabetBilgisi { kafadan = kz, oldurdu = oldurdu, konum = Vector3.zero, renk = !kz && q != null && q.renk != null && q.renk.Length > 0 ? (Color32)q.renk[0] : default }); if (oldurdu) Titret();
        }
        void Titret() { if (K.ayar.vibrate) Titresim.Kisa(); }

        // ------------------------------------------------------------------ kare
        /// <summary>HareketYonetici.Update'ten sonra, animasyondan önce.</summary>
        internal void Kare(float dt)
        {
            _kare++; var g = G; var bg = H.baglam; g.yasiyor = sag; if (g.yarali != yarali) { g.yarali = yarali; if (yarali) g.durus = 2; } if (H.animator != null) { H.animator.kaldiriliyor = yarali && Kaldiran >= 0; bool sa = S.sandik.Acik != null; if (sa != _sandikAcik) { _sandikAcik = sa; if (!H.baglam.fpp || !sa) H.animator.Sandik(sa); } } hedef.konum = Yer; hedef.durus = g.durus; hedef.yasiyor = sag; hedef.yarali = yarali; hedef.arac = arac; hedef.yon = H.transform.eulerAngles.y;
            if (!sag) { K.NisanBirak(); if (bomba.Hal != BombaHali.Yok) BombaBirak(false); elDurbunu.Ayar(false, false); optik.Kare(dt, false, Durbun, g.yaw, g.pitch); bulanik.Kare(dt); ses.Kare(dt); Baglam(dt); return; }
            // su: silah sırta gider, çıkınca geri gelir (girdiğin andaki silah)
            if (Suda != _suda) { _suda = Suda; if (_suda) { _suSilah = !Sirtta && canta.Elde != null; IyilesmeKes("suya girdin"); atis.DolumIptal(); K.NisanBirak(); if (bomba.Hal != BombaHali.Yok) BombaBirak(false); if (Bicakta) { Bicakta = false; yakin.Birak(); } Sirtta = true; _silahYaz = true; S.CantaDegisti(); } else if (_suSilah && canta.Elde != null) { _suSilah = false; Kina(false); } }
            if (Aracta != _aracta) { _aracta = Aracta; K.NisanBirak(); atis.DolumIptal(); IyilesmeKes(_aracta ? "araca bindin" : "araçtan indin"); KaldirmaBirak(); if (_aracta) { if (bomba.Hal != BombaHali.Yok) BombaBirak(false); if (Bicakta) { Bicakta = false; yakin.Birak(); } S.sandik.PencereKapat(); } else S.fuze.UyariYaz(0); _silahYaz = true; }
            bool agir = Agirda; if (agir) { K.NisanBirak(); iyi.Iptal(); if (bomba.Hal != BombaHali.Yok) BombaBirak(false); if (Bicakta) { Bicakta = false; yakin.Birak(); _silahYaz = true; S.CantaDegisti(); } }
            bool bas = K.Ates && bg.oyunda && !agir; bool elOlur = Yaya && !agir && !Suda && !Tirman && bg.oyunda && iyi.Esya == null && !Kaldiriyor && bomba.Hal == BombaHali.Yok; if (elDurbunu.Kare(dt, elOlur, bas, K.nisanIstek || g.kosu || g.hiz > 6.9 || !g.yerde && g.vy > 1.5, UzaklikOlc)) _atesK = true;
            var el = El; if (el == ElIsi.Yumruk && K.nisanIstek && !Aracta) K.NisanBirak();
            if (Bicakta && K.nisanIstek && !(yakin.Bekleme > 0) && el == ElIsi.Bicak) { Savur(true); if (K.ayar.aimMode != "tut" && PerfState.Mobile) K.NisanBirak(); }
            if (agir) _atesK = true; else if (el != ElIsi.Bomba) { if (!bas) _atesK = false; else if (el != ElIsi.Silah && bg.oyunda && !Donmus) { _atesK = true; if (!Aracta) { if (el == ElIsi.Bicak) { if (!(yakin.Bekleme > 0)) Savur(false); } else YumrukAt(); } } }
            var vur = yakin.Kare(dt); if (vur != Vurus.Yok) VurusIsabet(vur);
            BombaKare(dt); if (_inc >= 0) { _inc += dt; if (_inc >= GozVeri.InceSure || atis.Dolduruyor || Nisan || El != ElIsi.Silah || bas) { _inc = -1; if (H.animator != null && !atis.Dolduruyor) H.animator.SilahIsiBirak(); } }

            var gs = El == ElIsi.Silah ? Silah : null; bool tet = bas && !_atesK && !Donmus && !yarali && gs != null && !Suda && !Havada && !Tirman && !(Aracta && aracKilitli); var i = Girdi(tet); var de = gs != null ? Deger : null; double doluydu = atis.DolumKalan;
            var son = atis.Kare(dt, de, gs != null ? Mermi : null, i, out bool bitti); if (atis.NisT > .12 && !bas && g.hiz > .3) atis.NisT = .12; if (bitti) { _silahYaz = true; S.CantaDegisti(); }
            double yaw = g.yaw, pitch = g.pitch; tepme.Kare(dt, ref yaw, ref pitch, atis.Basili); g.yaw = yaw; g.pitch = pitch; _shotGecen += dt; if (_hizliAl > 0f) _hizliAl -= dt;
            if (gs != null) { if (son == AtisSonuc.Ates) Ates(gs, i); else if (son == AtisSonuc.Bos) { Ses("bos_tetik", .5f); Doldur(); } } FuzeKare(dt);
            IyilesmeKare(dt); KaldirmaKare(dt); ToplaKare(dt); YardimciBak(gs);
            optik.Kare(dt, Nisanda, Durbun, g.yaw, g.pitch); bulanik.Kare(dt); ses.Kare(dt); if (yarali) { kan = Math.Max(0, kan - dt); if (Kaldiran < 0) S.DuyurKan(kan); if (!Net && kan <= 0) Ol(); } Baglam(dt); if (!Net) can = (float)iyi.EnerjiKare(dt, can); else iyi.EnerjiKare(dt, 0);
        }
        int UzaklikOlc() { Bakis(out var o, out var d); float u = SavasDunyasi.Isin(o, d, ElDurbunu.EnUzak + 1f); foreach (var h in SavasHedefi.Hepsi) if (!h.ben && h.yasiyor && h.Isin(o, d, u, out double t, out _)) u = (float)t; if (SavasAraclari.Isin(o, d, u, arac, out float a, out _, out _)) u = a; return u >= ElDurbunu.EnUzak ? 0 : Mathf.RoundToInt(u); }

        /// <summary>Hareketin, kameranın ve arayüzün okuduğu hâller.</summary>
        void Baglam(float dt)
        {
            var b = H.baglam; var el = El; string tur = Durbun; b.elDurbunu = elDurbunu.Acik; b.optikAcik = optik.Nisanda && optik.K > .3; b.durbun = tur; b.yavasla = _yavas; bool deg = OptikMotoru.Degisken(tur, out _, out double en) && (tur == "x6" || tur == "x8"); b.buyutmeOran = optik.Nisanda && deg ? en / Math.Max(1, optik.BuyutmeSu(tur)) : 1; H.baglam = b;
            H.el = el == ElIsi.Silah ? ElHali.Silah : el == ElIsi.Bicak ? ElHali.Bicak : el == ElIsi.Bomba ? ElHali.Bomba : ElHali.Bos; var s = Silah; if (s != null) H.sinif = Sinif(s); H.iyilesiyor = iyi.Esya != null; H.bombaAtiyor = bomba.Hal != BombaHali.Yok; H.silahHazir = el == ElIsi.Silah && (atis.NisT > 0 || atis.AtisT > 0); H.enerji = iyi.Enerji; H.kilitli = S.donmus;
            if (H.kamera != null) { H.kamera.tepme = tepme.Geri; H.kamera.tepmeYatis = tepme.Roll; H.kamera.tepmeSekme = tepme.Sekme; H.kamera.buyutme = elDurbunu.Acik ? elDurbunu.Buyut : optik.Nisanda ? optik.BuyutmeSu(tur) : 1; H.kamera.atisBekleme = Math.Max(0, atis.AtisT); }
        }
        public static SilahSinifi Sinif(SilahBilgi s) => s.fuze ? SilahSinifi.Fuze : s.Tabanca ? SilahSinifi.Tabanca : s.tur == "pompali" ? SilahSinifi.Pompali : s.tur == "agir" ? SilahSinifi.Agir : s.tur == "keskin" || s.keskin ? SilahSinifi.Keskin : s.tur == "smg" ? SilahSinifi.Smg : s.tur == "hafif" ? SilahSinifi.Hafif : SilahSinifi.Taarruz;

        // game.js yavasBak, duvarBak ve nişangâhın altındaki düşman
        void YardimciBak(SilahBilgi g)
        {
            bool sil = g != null && !yarali; if (_kare % 5 == 0)
            {
                _duvar = false; if (sil && SavasAyari.DuvarEngeli && !g.fuze && Yaya && !Tirman && !H.baglam.fpp && !(optik.Nisanda && optik.Tp >= .6)) { Bakis(out var o, out var d); var a = Yer + Vector3.up * GozBoyu(G.durus); var v = MermiYonetici.NisanNoktasi(o, d, g.menzil, Yer, hedef) - a; float L = v.magnitude, t = L > 1.2f ? SavasDunyasi.Isin(a, v / L, L) : L; _duvar = t < L - .6f && t < 12f; }
            }
            if (_kare % 4 != 0) return; _yavas = false; if (!sil) { S.durum.dusmanUstunde = false; return; } bool ust = false; { Bakis(out var o, out var d); var L = SavasHedefi.Hepsi; for (int i = 0; i < L.Count && !ust; i++) { var u = L[i]; if (u.ben || !u.dusman || !u.yasiyor || !u.gorunur || !DusmanIsaretleri.Yavasla(u.konum, u.durus, o, d)) continue; if (SavasDunyasi.Gorur(o, u.konum + Vector3.up * (u.durus == 2 ? .3f : 1.2f)) && !SisYonetici.Kapali(o, u.konum)) ust = true; } }
            S.durum.dusmanUstunde = ust; _yavas = ust && PerfState.Mobile && K.ayar.aimAssist;
        }
        public bool DuvarVar => _duvar;
    }
}
