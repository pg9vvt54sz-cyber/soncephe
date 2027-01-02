using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using SonCephe.Web.Arac;
using SonCephe.Web.Hareket;
using SonCephe.Web.Oyun;
using SonCephe.Web.Ses;
using UnityEngine;

namespace SonCephe.Web.Surus
{
    /// <summary>
    /// Maçtaki bütün araçlar (arac.js, mac.js araclar, hava51.js ag, arac56.js yeni). Tek Update: ağdan gelen yerler, yerel sürüş, silahlar, görünüm, ses, duman; araçta oturan gövdelerin yeri.
    /// Kur ile maça bağlanır. mac null ise çevrim dışıdır: araçlar AracEkle ile eklenir, hasar yereldedir.
    /// Savaş kolunun ISavasAraclari arayüzü Sayi, Yer, DusmanVar, Isin ve Vuruldu ile aynı imzadadır.
    /// </summary>
    [DefaultExecutionOrder(-30), DisallowMultipleComponent]
    public sealed class AracYonetici : MonoBehaviour, ISurusOlay
    {
        public static AracYonetici Aktif { get; private set; } public const string BinEylemi = "arac_bin";
        public Mac mac { get; private set; } public OyuncuHareket oyuncu { get; private set; } public OyunDurumu durum { get; private set; } public SurusDunyasi dunya { get; private set; } public KaraSurus kara { get; private set; } public HavaSurus hava { get; private set; }
        public AracSurucu surucu { get; private set; } public AracAtesi ates { get; private set; } public AracKamera kamera { get; private set; } /// <summary>Havan ve obüs; kurulmadıysa null.</summary>
        public AgirSilahlar agir { get; private set; } /// <summary>Savaş gemileri, tünel roketatarları ve bunların (havan, obüs ile birlikte) ortak dürbünü.</summary>
        public Gemiler gemi { get; private set; } public Roketler roket { get; private set; } public readonly Nisan15 nisan = new Nisan15(); /// <summary>Oyuncu bir ağır silahın başında ya da gemide.</summary>
        public bool AgirVar => agir != null && agir.Var || gemi != null && gemi.Var || roket != null && roket.Var; /// <summary>Yerel dürbünün büyütmesi (1: yok).</summary>
        public float Buyutme => nisan.Acik ? Mathf.Max(1f, (float)nisan.b) : durum != null && durum.durbunde ? Mathf.Max(1f, durum.durbunBuyutme) : 1f; /// <summary>Hava saldırısı ve yerden fışkıran toprak.</summary>
        public HavaHucumuGorunum hucum { get; private set; } public readonly List<AracNesne> araclar = new List<AracNesne>(); readonly List<AracDurum> _durumlar = new List<AracDurum>();
        /// <summary>Yanında durulan, binilebilir araç; yoksa null.</summary>
        public AracNesne binilir { get; private set; } /// <summary>Şoförken "bKos"/ilk yardım düğmesi (Çatışma kolu).</summary>
        public Action iyiles; /// <summary>Çevrim dışında yerel oyuncunun hasarı (miktar, neden).</summary>
        public Action<float, string> oyuncuHasar; /// <summary>Çevrim dışında aracın ezdiği kişiler: (yer, ileri yön, yarı en, yarı boy, hasar).</summary>
        public Action<Vector3, Vector3, float, float, float> ezilen; /// <summary>Araçtaki gövdenin elindeki silah görünsün mü (kişi numarası; −1 yerel).</summary>
        public Action<int, bool> silahGorunsun; /// <summary>Araç kullanılamaz oldu (Eğitim, görevler).</summary>
        public event Action<AracNesne> AracBozuldu;
        public double simdi { get; private set; } internal float gostergeT; public bool Cevrimici => mac != null; public int BenNo => mac != null ? mac.Ben : 0;
        sealed class Oturan { public int no; public HareketAnimator a; public UzakGovde u; public AracOturus o; public bool gizli; public Renderer[] r; public string kar; public AgirEller el; public UzakSarkma sarkma; } readonly List<Oturan> _oturan = new List<Oturan>(); readonly List<MacAraci> _ag = new List<MacAraci>(); int _sira; Action<Nokta, Nokta, double> _eskiKenar; FizikDunyasi _fizik; bool _bagli; AracOturus _kendi; AgirEller _kendiEl; float _haritaT;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Baslat() => Aktif = null;

        /// <summary>
        /// Maça bağlar. Önce AracVeri.Yukle, SurusVeri.Yukle ve TutusVeri.Yukle beklenir (Hazirla). d, k verilmezse oyuncunun Unity çarpıştırıcılı dünyası kullanılır.
        /// </summary>
        public static AracYonetici Kur(Mac m, OyuncuHareket o, OyunDurumu D, IHareketDunyasi d = null, IKameraDunyasi k = null)
        {
            if (Aktif != null) Destroy(Aktif.gameObject); var g = new GameObject("AracYonetici"); var y = g.AddComponent<AracYonetici>(); Aktif = y; y.mac = m; y.oyuncu = o; y.durum = D; y._fizik = o.Fizik; y.dunya = new SurusDunyasi(d ?? o.Fizik, k ?? o.Fizik, y._durumlar); y.kara = new KaraSurus(y.dunya, y); y.hava = new HavaSurus(y.dunya, y); y.surucu = new AracSurucu(y); y.ates = new AracAtesi(y); y.kamera = new AracKamera(y); y.hucum = new HavaHucumuGorunum(y); D_(D, y); if (m != null) { y.agir = new AgirSilahlar(y); y.gemi = new Gemiler(y); y.roket = new Roketler(y); } y._kendi = y.surucu.oturus; y.Bagla(); return y;
        }
        public static async System.Threading.Tasks.Task Hazirla() { await AracVeri.Yukle(); await SurusVeri.Yukle(); await Silah.TutusVeri.Yukle(); }

        static void D_(OyunDurumu D, AracYonetici y) { if (D != null) D.nisan = y.nisan; }
        void Bagla()
        {
            _bagli = true; if (_fizik != null) { _eskiKenar = _fizik.kenar; _fizik.kenar = Kenar; } var t = oyuncu.Dokunmatik; if (t != null) t.ekDugme = surucu.kontrol.Vur; oyuncu.Kontrol.Dugme += surucu.Dugme; oyuncu.Kontrol.DugmeBirak += surucu.DugmeBirak; if (mac == null) return;
            mac.BinmeYaniti += surucu.Sonuc; mac.AracGorunumu += AgGorunum; mac.AracTurbosu += AgTurbo; mac.AracCani += AgCan; mac.LastikPatladi += AgLastik; mac.AracYakiti += AgYakit; mac.AracMermiSayisi += AgMermi; mac.TopAtesi += ates.TopGeldi; mac.MakineliAtesi += ates.MakineliGeldi; mac.HavaBombasi += ates.BombaGeldi; mac.HavaBombaSayisi += AgBomba; mac.AracPatladi += AgPatladi; mac.AracYenilendi += AgYeni; mac.Korna += AgKorna; mac.AractanIndirildi += AgIndir; mac.YerDuzeltildi += AgDuzelt; mac.GeriDonuldu += AgDonus;
        }
        void OnDestroy()
        {
            if (ReferenceEquals(Aktif, this)) Aktif = null; if (!_bagli) return; if (surucu.Aracta && oyuncu != null) surucu.Birak(); if (_fizik != null) _fizik.kenar = _eskiKenar; if (oyuncu != null && oyuncu.Kontrol != null) { if (oyuncu.Dokunmatik != null) oyuncu.Dokunmatik.ekDugme = null; oyuncu.Kontrol.Dugme -= surucu.Dugme; oyuncu.Kontrol.DugmeBirak -= surucu.DugmeBirak; }
            if (mac != null) { mac.BinmeYaniti -= surucu.Sonuc; mac.AracGorunumu -= AgGorunum; mac.AracTurbosu -= AgTurbo; mac.AracCani -= AgCan; mac.LastikPatladi -= AgLastik; mac.AracYakiti -= AgYakit; mac.AracMermiSayisi -= AgMermi; mac.TopAtesi -= ates.TopGeldi; mac.MakineliAtesi -= ates.MakineliGeldi; mac.HavaBombasi -= ates.BombaGeldi; mac.HavaBombaSayisi -= AgBomba; mac.AracPatladi -= AgPatladi; mac.AracYenilendi -= AgYeni; mac.Korna -= AgKorna; mac.AractanIndirildi -= AgIndir; mac.YerDuzeltildi -= AgDuzelt; mac.GeriDonuldu -= AgDonus; }
            foreach (var v in araclar) if (v != null) v.Sil(); araclar.Clear(); _durumlar.Clear(); ates.Sil(); kamera.Sil(); hucum.Sil(); if (gemi != null) gemi.Sil(); if (roket != null) roket.Sil(); if (agir != null) agir.Sil(); nisan.Kapat(); var e = SurusEfekt.Al(); if (e != null) e.Temizle(); if (durum != null) { durum.arac.no = -1; durum.top = default; durum.taramali = default; }
        }
        // yaya gövdesi araçların içinden geçmez (game.js collide)
        void Kenar(Nokta p, Nokta once, double dt) { if (_eskiKenar != null) _eskiKenar(p, once, dt); if (surucu == null || !surucu.Aracta) { SurusDunyasi.AraclardanCik(_durumlar, p, .35, p.y, null); if (agir != null) agir.It(p); if (roket != null) roket.It(p); } }

        // ---- araç listesi
        public AracNesne Bul(int no) => no >= 0 && no < araclar.Count ? araclar[no] : null;
        /// <summary>Çevrim dışında araç ekler. yon: Unity y açısı.</summary>
        public AracNesne AracEkle(string ad, Vector3 yer, float yon, string gorunum = null) { var v = Yeni(araclar.Count, ad, gorunum); v.d.Sifirla(-yer.x, yer.y, yer.z, WebKoordinat.WebYon(yon)); Yerlestir(v); araclar.Add(v); _durumlar.Add(v.d); return v; }
        AracNesne Yeni(int no, string ad, string gor) { var v = new AracNesne(no, ad, gor, transform); if (Cevrimici && v.d.sur != null && v.d.sur.sunucuCan > 0f) v.d.can = v.d.canM = v.d.sur.sunucuCan; return v; }
        void Yerlestir(AracNesne v) { var d = v.d; if (d.Hava) { double a = hava.AltY(d.pos.x, d.pos.z, d.pos.y); d.pos.y = d.pos.y > a + 1.5 ? d.pos.y : a; hava.Gorunus(d, 0); } else { d.pos.y = dunya.Zemin(d.pos.x, d.pos.z, d.pos.y > 0 ? d.pos.y : 400); kara.Uzak(d, .016, true); } }
        void AgdanKur()
        {
            var L = mac.Araclar; for (int i = 0; i < L.Count; i++)
            {
                var a = L[i]; if (i < araclar.Count && _ag[i] == a) continue; if (i < araclar.Count) { if (araclar[i] != null) { if (surucu.arac == araclar[i]) surucu.Birak(); araclar[i].Sil(); } } else { araclar.Add(null); _durumlar.Add(null); _ag.Add(null); }
                _ag[i] = a; araclar[i] = null; _durumlar[i] = null; if (a == null || AracVeri.Bul(a.Ad) == null) continue; var v = Yeni(a.No, a.Ad, a.Gorunum); v.ag = a; var d = v.d; d.Sifirla(-a.Konum.x, a.Konum.y, a.Konum.z, WebKoordinat.WebYon(a.Yon)); if (a.Can.HasValue) d.can = d.canM; araclar[i] = v; _durumlar[i] = d; Yerlestir(v);
                if (a.Yakit >= 0) d.yakit = a.Yakit; for (int b = 0; b < 8; b++) if ((a.PatlakLastik >> b & 1) != 0) kara.LastikPatla(d, b, true, false); d.turU = a.Turbo; if (a.Can.HasValue) CanYaz(v, a.Can.Value, true); if (a.Patladi) { HavaSurus.Patla(d, d.pos.x, d.pos.y, d.pos.z, d.yaw); v.enkazSn = 60f; }
            }
            for (int i = araclar.Count - 1; i >= L.Count; i--) { if (araclar[i] != null) { if (surucu.arac == araclar[i]) surucu.Birak(); araclar[i].Sil(); } araclar.RemoveAt(i); _durumlar.RemoveAt(i); _ag.RemoveAt(i); }
        }

        // ---- ağ olayları
        void AgGorunum(int i, string g) { var v = Bul(i); if (v != null) v.Gorunum(g); } void AgTurbo(int i, bool a) { var v = Bul(i); if (v != null) v.d.turU = a; } void AgCan(AracDegeri m) { var v = Bul(m.Arac); if (v != null) CanYaz(v, m.Deger, false); }
        void AgLastik(AracDegeri m) { var v = Bul(m.Arac); if (v == null) return; for (int b = 0; b < 8; b++) if ((m.Deger >> b & 1) != 0) kara.LastikPatla(v.d, b, false, surucu.arac == v); } void AgYakit(AracDegeri m) { var v = Bul(m.Arac); if (v != null) kara.Yakit(v.d, m.Deger, surucu.arac == v && surucu.Sofor); }
        void AgMermi(AracMermisi m) { var v = Bul(m.Arac); if (v != null) { v.d.mermi = m.Mermi; v.d.dolum = simdi + m.DolmaMs; } } void AgBomba(AracDegeri m) { } // bomba sınırsızdır (arac56.js hbM boş)
        void AgPatladi(AracYeri m) { var v = Bul(m.Arac); if (v == null || v.d.patladi) return; HavaSurus.Patla(v.d, -m.Konum.x, m.Konum.y, m.Konum.z, WebKoordinat.WebYon(m.Yon)); v.SesSus(); Enkaz(v); }
        void AgYeni(AracYeri m) { var v = Bul(m.Arac); if (v != null) Yenile(v, m.Konum, m.Yon); } void AgKorna(int i) { var v = Bul(i); if (v != null && v != surucu.arac) KornaSesi(v); } void AgIndir() { if (surucu.Aracta) surucu.In(true); }
        /// <summary>Yerel yer düzeltmesi araçta burada işlenir; yayada maç sahnesine bırakılır (MacSahnesi.Duzeltildi).</summary>
        public event Action<Vector3> YayaDuzeltildi; readonly YerDuzeltme _duz = new YerDuzeltme(); void AgDuzelt(Vector3 y)
        {
            if (AgirVar) return; bool sof = surucu.Sofor; var ben = surucu.Aracta ? surucu.arac.Konum : oyuncu.transform.position; var B = mac.Baglanti; if (!_duz.Uygula(AgSaat.Ms, Vector3.Distance(ben, y), sof ? 14f : 8f, B.SonTakilma, B.PingMs)) return; if (surucu.Duzelt(y)) return; var e = YayaDuzeltildi; if (e != null) e(y);
        }
        void AgDonus(MacBaslangic b) { if (b.Donus == null) return; AgdanKur(); KoltugaDon(b.Donus.Arac, b.Donus.Koltuk); }
        /// <summary>Yeniden bağlanınca koltuk korunur (mac.js koltugaDon). arac −1: yayadır.</summary>
        public void KoltugaDon(int arac, int koltuk) { var v = Bul(arac); if (v != null) { if (surucu.arac != v || surucu.koltuk != koltuk) surucu.Bindi(v, koltuk); } else if (surucu.Aracta) surucu.Birak(); }
        /// <summary>Yok edilen araç yerinde yeniden kurulur (arac56.js yeni).</summary>
        public void Yenile(AracNesne v, Vector3 yer, float yon) { if (surucu.arac == v) surucu.In(true); v.SesSus(); v.d.Sifirla(-yer.x, yer.y, yer.z, WebKoordinat.WebYon(yon)); v.enkazSn = 0f; v.kapak = v.kapakT = v.cik = 0f; if (v.gor != null) v.gor.Onar(); Yerlestir(v); if (Vector3.Distance(SurusEfekt.KameraYeri, yer) < 160f) SesCalar.Cal("arac_mars_agir", yer, .5f, 1f, 60f); }

        // ---- can
        void Enkaz(AracNesne v) { v.enkazSn = 0f; if (v.gor != null) { kamera.GorunumGidiyor(v.gor); v.gor.EnkazYap(); } }
        /// <summary>arac.js canYaz: çevrim içinde sunucunun, çevrim dışında yerel hasarın sonucu.</summary>
        public void CanYaz(AracNesne v, double h, bool sessiz)
        {
            var d = v.d; d.can = HM.Kis(h, 0, d.canM); if (d.can > 0 || d.bozuk) return; d.bozuk = true; bool benim = surucu.arac == v; var y = v.Konum;
            if (!d.Hava && !d.Siper) { d.speed = d.vx = d.vz = d.yawV = 0; d.turU = d.tur = false; v.SesSus(); Enkaz(v); if (sessiz) v.enkazSn = 60f; else { var e = SurusEfekt.Al(); if (e != null) e.Patlama(y + Vector3.up * .6f, 10, false, 0f); SesCalar.Cal("patlama", y, 1.3f, .9f, 400f); if (!Cevrimici && benim) { surucu.In(true); if (oyuncuHasar != null) oyuncuHasar(999f, "arac"); } } }
            else { if (d.Siper) Enkaz(v); if (!sessiz) { v.SesSus(); SesCalar.Cal("carpma_metal", y, .9f); if (benim) { if (durum != null) durum.DuyuruYaz(d.Hava ? "VURULDUN · araç düşüyor, atla!" : "Tank patladı!", 2f); if (!Cevrimici) surucu.In(true); } } else v.enkazSn = 60f; }
            if (AracBozuldu != null) AracBozuldu(v);
        }
        internal void InisHasari(double n) { if (Cevrimici) mac.Dustum(n); else if (oyuncuHasar != null) oyuncuHasar((float)n, "dusme"); }
        internal void KornaSesi(AracNesne v) => SesCalar.Cal("korna", v.Konum, .8f, v.d.Agir ? .72f : v.d.Motor ? 1.25f : 1f, 140f);

        // ---- Savaş kolunun sordukları (ISavasAraclari)
        public int Sayi => araclar.Count;
        public bool Yer(int arac, out Vector3 yer) { var v = Bul(arac); if (v == null || v.d.bozuk || v.d.patladi) { yer = default; return false; } yer = v.Konum; return true; }
        public bool DusmanVar(int arac) { if (!Cevrimici) return true; var v = Bul(arac); if (v == null) return false; for (int i = 0; i < v.kisi.Length; i++) if (v.kisi[i] >= 0 && mac.Dusman(v.kisi[i])) return true; return false; }
        Func<AracDurum, double> _kapak; double KapakPay(AracDurum d) { var v = Bul(d.no); return v != null ? v.kapak : 0; }
        public bool Isin(Vector3 o, Vector3 yon, float enCok, int haric, out float t, out int arac, out int lastik)
        {
            var h = Bul(haric); if (_kapak == null) _kapak = KapakPay; var d = AracIsini.Isin(_durumlar, -o.x, o.y, o.z, -yon.x, yon.y, yon.z, enCok, h != null ? h.d : null, _kapak, out double u, out lastik); t = (float)u; arac = d != null ? d.no : -1; return d != null;
        }
        public void Vuruldu(int arac, float hasar, Vector3 yon, int lastik)
        {
            var v = Bul(arac); if (v == null || Cevrimici) return; var d = v.d; if (lastik >= 0) kara.LastikPatla(d, lastik, false, surucu.arac == v); CanYaz(v, d.can - hasar, false);
        }
        internal bool KisiKapsul(Vector3 o, Vector3 yon, float en, int arac, out float t, out int kisi)
        {
            t = en; kisi = -1; if (mac == null) return false; var L = mac.Anlik; for (int i = 0; i < L.Count; i++)
            {
                var k = L[i]; if (k == null || !k.Sag || k.Arac == arac || !mac.Dusman(k.No)) continue; float ust = k.Durus == 2 ? .5f : k.Durus == 1 ? 1.15f : 1.65f; Vector3 a = k.Konum + Vector3.up * .35f, b = k.Konum + Vector3.up * ust; float u = Vector3.Dot((a + b) * .5f - o, yon); if (u < 0f || u > t) continue; var q = o + yon * u; float y = Mathf.Clamp(q.y, a.y, b.y); if ((new Vector3(a.x, y, a.z) - q).sqrMagnitude < .1225f) { t = u; kisi = k.No; }
            }
            return kisi >= 0;
        }

        // ---- yakınlık
        public AracNesne Yakin(Nokta p) { var d = Binis.Yakin(_durumlar, p); return d != null ? Bul(d.no) : null; }
        /// <summary>Nişancı koltuğunda başkası oturuyor (paketi 3 sn'den yeni).</summary>
        internal bool TopcuVar(AracNesne v) { if (mac == null) return false; var L = mac.Anlik; double t = AgSaat.Ms; for (int i = 0; i < L.Count; i++) { var k = L[i]; if (k != null && k.Sag && k.Arac == v.No && k.Koltuk == 1 && k.No != mac.Ben && t - k.SonPaket < 3000) return true; } return false; }

        // ---- araçta oturan başka gövdeler
        /// <summary>Uzak oyuncunun gövdesi kurulunca (Karakter/Maç kolu). Araçtayken kökünü ve kemiklerini bu sınıf yazar.</summary>
        public void GovdeKaydet(int kisi, UzakGovde u, string karakter = "Erkek") { if (u == null || u.animator == null) return; GovdeSil(kisi); _oturan.Add(new Oturan { no = kisi, u = u, a = u.animator, kar = karakter, o = new AracOturus(u.animator) { karakter = karakter } }); }
        public void GovdeSil(int kisi) { for (int i = _oturan.Count - 1; i >= 0; i--) if (_oturan[i].no == kisi) { var o = _oturan[i]; Gizle(o, false); if (o.o.arac != null) { o.o.Birak(); if (o.u != null) o.u.aracta = false; } /* gövde havuza koltuk kaymasıyla dönmesin */ _oturan.RemoveAt(i); } }
        void Gizle(Oturan o, bool g) { if (o.gizli == g) return; o.gizli = g; if (o.u == null) return; if (g) o.r = o.u.GetComponentsInChildren<Renderer>(); if (o.r != null) foreach (var r in o.r) if (r != null) r.forceRenderingOff = g; }
        void Doluluk()
        {
            for (int i = 0; i < araclar.Count; i++) { var v = araclar[i]; if (v == null) continue; for (int s = 0; s < v.kisi.Length; s++) if (v.kisi[s] != BenNo || surucu.arac != v || s != surucu.koltuk) v.kisi[s] = -1; v.dolu = surucu.arac == v; } if (mac == null) return;
            var L = mac.Anlik; for (int i = 0; i < L.Count; i++) { var k = L[i]; if (k == null || !k.Sag || k.Arac < 0 || k.No == mac.Ben) continue; var v = Bul(k.Arac); if (v == null || k.Koltuk < 0 || k.Koltuk >= v.kisi.Length) continue; v.kisi[k.Koltuk] = k.No; v.dolu = true; }
        }
        void OturanKok(float dt)
        {
            for (int i = _oturan.Count - 1; i >= 0; i--)
            {
                var o = _oturan[i]; if (o.u == null) { _oturan.RemoveAt(i); continue; } var k = mac != null ? mac.AnlikKisi(o.no) : null; var v = k != null && k.Sag && k.Arac >= 0 ? Bul(k.Arac) : null; if (v == null) { if (o.o.arac != null) { if (k != null && k.Sag) o.o.InisBasla(); o.o.Birak(); o.u.aracta = false; Gizle(o, false); if (silahGorunsun != null) silahGorunsun(o.no, true); } continue; }
                if (o.o.arac == null) o.sarkma.Sifirla(); bool dis = o.sarkma.Kare(dt, k.Koltuk <= 0 || AgTablo.KlipAdi(k.Klip) == "Vehicle_Driver", k.Nisan, k.Sarjor > 0f, k.AtisSayaci); bool once = o.o.SilahGorunur, ilk = o.o.arac == null; o.o.Kok(v, k.Koltuk, HM.Sar(WebKoordinat.WebYon(k.Yon) - HM.PI), k.Egim * Mathf.Deg2Rad, dis, false, false, dt); o.u.aracta = o.o.sark < .35f; Gizle(o, !Binis.Gorunur(v.d, k.Koltuk, o.o.sark, o.o.Binme)); if (silahGorunsun != null && (ilk || once != o.o.SilahGorunur)) silahGorunsun(o.no, o.o.SilahGorunur);
            }
        }

        // ---- kare
        bool _silah = true;
        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, .05f); if (!_bagli || dt <= 0f || oyuncu == null || !AracVeri.Hazir) return; simdi = Time.timeAsDouble * 1000; kara.simdi = hava.simdi = simdi; kara.cevrimici = Cevrimici; if (mac != null) AgdanKur(); Doluluk(); if (agir != null) { if (nisan.Var) nisan.Teker(FareTekeri()); agir.Kare(dt); gemi.Kare(dt); roket.Kare(dt); } hucum.Kare(dt); surucu.Kare(dt); Uzaklar(dt); Gorunumler(dt); surucu.Oturt(dt); OturanKok(dt); ates.Kare(dt);
            bool sg = !surucu.Aracta || _kendi.SilahGorunur; if (sg != _silah) { _silah = sg; if (silahGorunsun != null) silahGorunsun(-1, sg); } if ((gostergeT -= dt) <= 0f) { gostergeT = .1f; Gosterge(); } if ((_haritaT -= dt) <= 0f) { _haritaT = .25f; Harita(); }
        }
        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, .05f); if (!_bagli || dt <= 0f || oyuncu == null || surucu == null) return; if (surucu.Aracta) _kendi.Kemik(true); else _kendi.InisKare(dt); var g = SurusEfekt.KameraYeri; for (int i = 0; i < _oturan.Count; i++) { var o = _oturan[i]; if (o.u != null && o.o.arac != null && !o.gizli) { float u = (o.u.transform.position - g).sqrMagnitude; if (u < 14400f) o.o.Kemik(u < 1600f); } else if (o.u != null && o.o.Iniyor) o.o.InisKare(dt); else if (o.u != null && agir != null) { if (gemi.Kisi(o.no, out var gy, out bool dm, out float yn)) o.u.transform.SetPositionAndRotation(gy, dm ? Quaternion.Euler(0f, yn, 0f) : o.u.transform.rotation); if (!agir.Bos) agir.Eller(o.no, ref o.el, o.a, o.kar, dt); roket.Eller(o.no, ref o.el, o.a, o.kar, dt); } } if (agir != null && !surucu.Aracta) { if (!agir.Bos) agir.Eller(BenNo, ref _kendiEl, oyuncu.animator, _kendi.karakter, dt); roket.Eller(BenNo, ref _kendiEl, oyuncu.animator, _kendi.karakter, dt); } kamera.Kare(dt); if (durum != null) ates.Gosterge(durum); if (agir != null) { agir.KareSonu(dt); gemi.KareSonu(dt); roket.KareSonu(dt); }
        }

        void Uzaklar(float dt)
        {
            _sira = (_sira + 1) % 9000; var g = SurusEfekt.KameraYeri; double ms = AgSaat.Ms; for (int i = 0; i < araclar.Count; i++)
            {
                var v = araclar[i]; if (v == null) continue; var d = v.d; var a = v.ag; bool ben = surucu.arac == v && surucu.koltuk <= 0 && (!d.Hava || d.can > 0); if (a != null && a.KuleVar) { d.kyH = HM.Sar(WebKoordinat.WebYon(a.KuleYonu)); d.kpH = a.KuleEgim * Mathf.Deg2Rad; } AracSilah.Dinlen(d, dt, surucu.arac == v && surucu.AracSilahi); if (ben) { v.uyku = 0; v.bendeydi = true; continue; } if (v.bendeydi) { v.bendeydi = false; if (a != null) a.YerelBirak(v.Konum, WebKoordinat.Yon((float)d.yaw)); }
                Vector3 y = default; float yn = 0f; bool var_ = a != null && a.SonPaket > 0 && a.Oku(ms, dt, out y, out yn);
                if (d.Hava) { if (d.patladi) continue; if (var_) { d.pos.x = -y.x; d.pos.y = y.y; d.pos.z = y.z; d.yaw = WebKoordinat.WebYon(yn); } if (a != null) hava.Uzak(d, dt, a.Egim * Mathf.Deg2Rad, -a.Yatis * Mathf.Deg2Rad, a.Rotor, a.Hiz, a.SonPaket > 0); else hava.Uzak(d, dt, 0, 0, 0, 0, false); continue; }
                if (d.bozuk && !d.Siper) { d.speed = 0; continue; } if (var_) { d.pos.x = -y.x; d.pos.z = y.z; d.yaw = WebKoordinat.WebYon(yn); } bool sur = a != null && a.Surucu >= 0 && a.SonPaket > 0; d.speed = sur && ms - a.SonPaket < 1200 ? a.Hiz : a == null && surucu.arac != v ? d.speed * Math.Exp(-dt * 1.4) : 0; if (Math.Abs(d.speed) < .05) d.speed = 0; if (!sur) d.turU = false;
                if (a == null && d.speed != 0) { d.pos.x += Math.Sin(d.yaw) * d.speed * dt; d.pos.z += Math.Cos(d.yaw) * d.speed * dt; } // çevrim dışında inilen araç biraz daha yuvarlanır
                if (d.speed == 0 && !var_ && (v.duranSn += dt) > 1.5 || d.speed == 0 && var_ && (v.duranSn += dt) > 1.5) { if ((_sira + i) % 90 != 0) continue; } else if (d.speed != 0) v.duranSn = 0; float u = (v.Konum - g).magnitude; if (u > 330f) { if ((_sira + i) % 6 == 0) kara.Uzak(d, Math.Min(.05, dt * 6), false); } else kara.Uzak(d, dt, u < 90f);
            }
        }

        void Gorunumler(float dt)
        {
            var g = SurusEfekt.KameraYeri; var E = SurusEfekt.Al(); bool kurdu = false; for (int i = 0; i < araclar.Count; i++)
            {
                var v = araclar[i]; if (v == null) continue; var d = v.d; float u = (v.Konum - g).magnitude; bool benim = surucu.arac == v, sof = v.kisi[0] >= 0; if (v.gor == null) { if ((benim || u < AracNesne.Kur_ && !kurdu) && !v.yukleniyor) { v.Yukle(); if (v.yukleniyor || v.gor != null) kurdu = true; } } /* karede en çok bir araç kurulur: köye inerken kare takılmaz */ else if (u > AracNesne.Birak_ && !benim) { if (E != null) E.turbo.Isaret(d, null, false); v.GorunumBirak(); }
                v.Ciz(dt); v.SesKare(dt, benim && sof ? surucu.gaz : HM.Kis(Math.Abs(d.speed) / Math.Max(1, d.max), 0, 1), benim, benim && oyuncu.baglam.fpp, sof, u); if (E != null && v.gor != null) { bool tb = (d.tur || d.turU) && !d.bozuk && u < 260f; E.turbo.Isaret(d, v.gor.Yatma != null ? v.gor.Yatma : v.gor.transform, tb); } if (sof && !benim && !d.bozuk && u < 140f && durum != null && (v.sesIzT -= dt) <= 0f) { v.sesIzT = .4f; if (mac == null || mac.Dusman(v.kisi[0])) durum.SesYaz(new SesIzi { tur = "arac", konum = v.Konum, siddet = 1f }); } /* duyulan araç mini haritada yönüyle görünür (arac.js 241) */ if (u < 330f) AracEfekti.Kare(v, dunya, dt, u, sof, benim && surucu.koltuk <= 0, simdi);
            }
        }

        // ---- gösterge ve eylem
        void Gosterge()
        {
            var p = oyuncu.Govde; binilir = !surucu.Aracta && p.yasiyor && !p.yarali && oyuncu.Mantik.hal == HareketHali.Yer && !AgirVar ? Yakin(p.pos) : null; var D = durum; if (D == null) return; EylemYaz(D, BinEylemi, binilir != null ? "Bin" : null, "arac"); EylemYaz(D, AgirSilahlar.EylemAdi, AgirYazi(), gemi.Var || roket.Var || agir.Var ? "a_in" : null);
            var A = D.arac; var v = surucu.arac; if (v == null) { A.no = -1; return; } var d = v.d; int s = surucu.koltuk; if (A.no != v.No || A.tekerler.Length != d.olcu.tek.Length) { A.tekerler = new Vector2[d.olcu.tek.Length]; for (int t = 0; t < A.tekerler.Length; t++) A.tekerler[t] = new Vector2((float)d.olcu.tek[t][0], (float)d.olcu.tek[t][d.olcu.tek[t].Length - 1]); } A.no = v.No; A.koltuk = s; A.ad = d.bil != null ? d.bil.ad : d.ad; A.gorunum = d.gor; A.tur = d.Hava ? d.bil.hava == 1 ? "helikopter" : "ucak" : d.Siper ? "tank" : d.bil.tip; A.koltukSayisi = d.bil.koltuk.Length; A.gaz = (float)d.gaz; A.hizKmS = Mathf.Round((float)Math.Abs(d.speed) * 3.6f); A.can = d.canM > 0 ? (float)(d.can / d.canM) : 0f; A.yakit = d.yakit < 0 ? -1f : (float)d.yakit / 100f;
            A.irtifa = d.Hava ? Mathf.Max(0f, (float)hava.Yukseklik(d)) : 0f; A.patlakLastik = d.las; A.turbo = d.tur; A.hava = d.Hava; A.surucu = s <= 0; A.topcu = s == 1 && d.TopVar; A.kilitli = surucu.Kilitli; A.jet = d.bil.jet && s <= 0; A.siper = d.Siper && (d.bil.makineli ? s == 1 : s < 2); A.makineliVar = d.bil.makineli; A.otoHiz = surucu.kontrol.oto; A.bombaSayisi = -1; A.topMermi = d.TopVar || d.Hava ? AracSilah.Hak(d) : 0; A.topDolma = Mathf.Max(0f, (float)(d.dolum - simdi) / 1000f);
        }
        static double FareTekeri()
        {
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            var f = UnityEngine.InputSystem.Mouse.current; return f != null ? f.scroll.ReadValue().y : 0;
#else
            return 0;
#endif
        }
        // düğme tek: önce başında olunan, sonra roketatar ve sandık, havan ve obüs, en son gemi (web/game.js)
        string AgirYazi() { if (agir == null) return null; if (gemi.Var) return "GEMİDEN İN"; if (roket.Var || agir.Var) return "BIRAK"; string s = roket.DugmeYazisi(); if (s == null && !agir.Bos) s = agir.DugmeYazisi(); return s != null ? s : gemi.BinYazisi(); }
        void AgirKullan() { if (agir == null) return; if (gemi.Var) gemi.Kullan(); else if (roket.Var) roket.Kullan(); else if (agir.Var) agir.Kullan(); else if (roket.DugmeYazisi() != null) roket.Kullan(); else if (!agir.Bos && agir.DugmeYazisi() != null) agir.Kullan(); else gemi.Kullan(); }
        static void EylemYaz(OyunDurumu D, string id, string yazi, string simge)
        {
            int e = -1; for (int i = 0; i < D.eylemler.Count; i++) if (D.eylemler[i].id == id) e = i; if (yazi == null) { if (e >= 0) { D.eylemler.RemoveAt(e); D.eylemSurumu++; } return; } if (e >= 0 && D.eylemler[e].yazi == yazi) return; var y = new EylemDugmesi { id = id, yazi = yazi, simge = simge }; if (e >= 0) D.eylemler[e] = y; else D.eylemler.Add(y); D.eylemSurumu++;
        }
        // haritada araçlar, havanlar, obüsler ve nişan (D.haritaNoktalari'ndaki yalnız bu türler)
        void Harita()
        {
            var D = durum; if (D == null) return; var L = D.haritaNoktalari; for (int i = L.Count - 1; i >= 0; i--) { string t = L[i].tur; if (t == "tasit" || t == "havan" || t == "obus" || t == "nisan" || t == "gemi" || t == "gemimenzil" || t == "gemihedef" || t == "roket") L.RemoveAt(i); }
            for (int i = 0; i < araclar.Count; i++) { var v = araclar[i]; if (v != null) L.Add(new HaritaNoktasi { tur = "tasit", konum = v.Konum, yon = WebKoordinat.Yon((float)v.d.yaw), sonuk = v.d.bozuk }); } if (agir != null) { gemi.Haritaya(L); roket.Haritaya(L); agir.Harita(L); } D.haritaSurumu++;
        }
        /// <summary>IOyunIslem.Eylem: araçla ilgiliyse işler ve true döner.</summary>
        public bool Eylem(string id) { if (id == BinEylemi) { surucu.Kullan(); return true; } if (id == AgirSilahlar.EylemAdi) { AgirKullan(); return true; } return false; }
        // IOyunIslem'in araç kısmı
        public void KoltukDegis(int koltuk) { if (!AgirVar) surucu.Koltuk(koltuk); } public void AracIn() { if (AgirVar) AgirKullan(); else if (surucu.Aracta) surucu.In(); } public void Korna(bool basili) { if (basili) surucu.Korna(); } public void Turbo(bool basili) { surucu.kontrol.turbo = basili; }

        // ---- sürüşün bildirdikleri
        void ISurusOlay.Ses(string ad, double x, double y, double z, double ses, double perde, double menzil) => SesCalar.Cal(ad, new Vector3(-(float)x, (float)y, (float)z), (float)ses, (float)perde, menzil > 0 ? (float)menzil : 120f);
        void ISurusOlay.Sars(double a, double t) { if (oyuncu.kamera != null) oyuncu.kamera.Sars((float)a, (float)t); } void ISurusOlay.Yazi(string s, double t) { if (durum != null) durum.DuyuruYaz(s, (float)t); }
        void ISurusOlay.CarpmaHasari(AracDurum d, int n) { if (Cevrimici) mac.AracCarpti(n); else { var v = Bul(d.no); if (v != null) CanYaz(v, d.can - n, false); } } void ISurusOlay.Turbo(AracDurum d, bool a) { if (Cevrimici) mac.TurboYaz(a); }
        void ISurusOlay.YakitBitti(AracDurum d) { if (surucu.arac != null && surucu.arac.d == d) surucu.In(); }
        // önündekini ezme: çevrim içinde yalnız vurulan bildirilir
        void ISurusOlay.Ez(AracDurum d, double s, double c)
        {
            if (mac == null) { if (ezilen != null) ezilen(new Vector3(-(float)d.pos.x, (float)d.pos.y, (float)d.pos.z), new Vector3(-(float)s, 0f, (float)c), (float)d.olcu.hx + .35f, (float)d.olcu.hz + .5f, 200f); return; } var L = mac.Anlik; for (int i = 0; i < L.Count; i++)
            {
                var k = L[i]; if (k == null || !k.Sag || k.Arac >= 0 || !mac.Dusman(k.No)) continue; double dx = -k.Konum.x - d.pos.x, dz = k.Konum.z - d.pos.z; if (Math.Abs(k.Konum.y - d.pos.y) > 1.6 || Math.Abs(dx * s + dz * c) > d.olcu.hz + .5 || Math.Abs(dx * c - dz * s) > d.olcu.hx + .35) continue; mac.AraclaVurdum(k.No); SesCalar.Cal("carpma", k.Konum, .5f);
            }
        }
    }
}
