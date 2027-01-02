using System;
using SonCephe.Web.Ag;
using SonCephe.Web.Arac;
using SonCephe.Web.Hareket;
using SonCephe.Web.Oyun;
using SonCephe.Web.Ses;
using UnityEngine;

namespace SonCephe.Web.Surus
{
    /// <summary>
    /// Yerel oyuncunun araçla işi (arac.js bin, bindi, in, koltuk, koltukOl, sonuc, oyuncu, bakis, korna; hava51.js oyuncu, atla). Çevrim içinde binme sunucuya sorulur (BinmeYaniti), sürüşün yeri DurumDoldur ile gider.
    /// </summary>
    public sealed class AracSurucu
    {
        readonly AracYonetici Y; public readonly AracKontrol kontrol; public readonly YolcuSarkma sarkma = new YolcuSarkma(); public AracNesne arac; public int koltuk;
        OyuncuHareket O => Y.oyuncu; double _vYaw = double.NaN, _sonYaw = double.NaN, _sonP, _bakT, _kornaT = -1e9, _gorIstek; bool _shift; readonly Nokta _n = new Nokta(), _h = new Nokta(); public AracOturus oturus; public double gaz;
        /// <summary>Lobide seçili görünüm: aracın sınıfı (AracBilgi.sinif) → görünüm kimliği ya da null. Profil katmanı verir.</summary>
        public Func<string, string> seciliGorunum; /// <summary>Elinde silah var ve sırtında değil (Savaş kolu); null: OyuncuHareket.el'e bakılır.</summary>
        public Func<bool> silahElde, doldurmada;
        /// <summary>Bindi, indi ya da koltuk değişti.</summary>
        public event Action Degisti;

        internal AracSurucu(AracYonetici y) { Y = y; kontrol = new AracKontrol(y.oyuncu.Dokunmatik.motor); kontrol.duzen = KontrolAyarlari.Ayar.aracDuzen; kontrol.gorunur = Gorunur; kontrol.Bas += DugmeBas; oturus = new AracOturus(y.oyuncu.animator); }

        // ---- başkalarının sorduğu
        public bool Aracta => arac != null; public bool Sofor => arac != null && koltuk <= 0; public bool Yolcu => arac != null && koltuk > 0; public bool Kilitli => arac != null && Binis.Kilitli(arac.d, koltuk); public bool Silahli => arac != null && Binis.Silahli(arac.d, koltuk);
        /// <summary>Yolcu yeterince sarktı ya da yayayız: kişisel silah ateşlenebilir (arac.js atesHazir).</summary>
        public bool AtesHazir => arac == null || Silahli && sarkma.AtesHazir;
        /// <summary>İlk yardım, sargı ve enerji: araçta her koltukta kullanılır; silah kullanan yolcu sarkmaz.</summary>
        public bool IyilesmeOlur => arac == null || !arac.d.bozuk;
        /// <summary>Koltukta oturuyor; camdan sarkmıyor, araç silahını kullanmıyor. Ötekilere oturuş klibi gider: gitmezse yolcuyu kapının üstünde görürler.</summary>
        public bool Oturuyor => arac != null && !sarkma.Disari && !AracSilahi;
        /// <summary>Tank topu, taret ya da uçak makinelisi bu koltukta mı.</summary>
        public bool AracSilahi => arac != null && AracSilah.Kullanir(arac.d, koltuk, Y.TopcuVar(arac));
        /// <summary>Mantıksal konum: ayakta duran birinin kökü gibi (kalça 0,95 m yukarıda).</summary>
        public Vector3 Konum { get { AracUzay.Konum(arac.d, koltuk, sarkma.sark, _n); return new Vector3(-(float)_n.x, (float)_n.y, (float)_n.z); } }

        string Gorunum(AracNesne v) { if (seciliGorunum == null || v.d.sur == null || string.IsNullOrEmpty(v.d.sur.sinif)) return null; string g = seciliGorunum(v.d.sur.sinif); var b = AracVeri.Bul(g); return b != null && b.sinif == v.d.sur.sinif ? g : null; }
        static bool Dokunma => Application.isMobilePlatform; void Yazi(string s, float sn) { if (Y.durum != null) Y.durum.DuyuruYaz(s, sn); }

        // ---- binme, inme
        /// <summary>Yakındaki araca biner; araçtaysa iner (F / BİN).</summary>
        public void Kullan() { if (O == null || O.Govde.yarali || !O.Govde.yasiyor) return; if (arac != null) { In(); return; } if (O.Mantik.hal != HareketHali.Yer || O.Mantik.yuruyus.tir != null) return; var v = Y.Yakin(O.Govde.pos); if (v == null) { Yazi("Yakında araç yok", 1.2f); return; } Bin(v); }
        public void Bin(AracNesne v, int s = -1) { if (v.d.yakit == 0) { Yazi("Benzin yok", 2f); return; } if (Y.Cevrimici) { Y.mac.Bin(v.No, s, Gorunum(v)); return; } Bindi(v, s < 0 ? Bos(v) : s); }
        static int Bos(AracNesne v) { for (int i = 0; i < v.kisi.Length; i++) if (v.kisi[i] < 0) return i; return 0; }
        internal void Sonuc(BinmeSonucu m) { if (!m.Oldu) { Yazi(Binis.RetYazisi(m.Neden), 1.4f); return; } var v = Y.Bul(m.Arac); if (v == null || !O.Govde.yasiyor) return; if (arac == v) { if (m.Koltuk != koltuk) KoltukOl(m.Koltuk); } else Bindi(v, m.Koltuk); }
        /// <summary>Koltuğa oturtur (sunucunun yanıtı, yeniden bağlanma, çevrim dışı).</summary>
        public void Bindi(AracNesne v, int s)
        {
            bool yeni = arac != v; var d = v.d; var yer = v.Konum; if (yeni) SesCalar.Cal("arac_kapi", yer, .8f, 1f, 30f); if (s == 0 && !d.bozuk && Math.Abs(d.speed) < 3) SesCalar.Cal(d.Agir ? "arac_mars_agir" : "arac_mars", yer, .7f, d.Motor ? 1.25f : 1f, 40f);
            if (yeni && arac != null) Bosalt(); double p = O.Govde.pitch, yw = O.Govde.yaw; arac = v; koltuk = s; v.kisi[Mathf.Clamp(s, 0, v.kisi.Length - 1)] = Y.BenNo; sarkma.disT = sarkma.sark = 0; AracUzay.Konum(d, s, 0, _n); O.Mantik.Sifirla(_n.x, _n.y, _n.z, yw); O.Govde.pitch = p; O.Kontrol.Birakti(); O.baglam.aracta = true; O.kilitli = true; O.baglam.aracDuyar = kontrol.Duyar; kontrol.Birak();
            if (yeni) { O.Govde.yaw = HM.Sar(d.yaw + HM.PI); O.Govde.pitch = OnP(); _sonYaw = _vYaw = double.NaN; d.vx = Math.Sin(d.yaw) * d.speed; d.vz = Math.Cos(d.yaw) * d.speed; }
            if (s == 0) { if (d.Hava) Y.hava.Devral(d); if (!Y.Cevrimici) { string g = Gorunum(v); if (g != null) v.Gorunum(g); } } if (yeni) Yazi(Binis.Ipucu(d, s, Dokunma), d.Siper ? 3.6f : d.Hava || s == 1 && d.TopVar ? 3.4f : 2.6f); Haber();
        }
        /// <summary>İner; yüksekteki hava aracından paraşütle atlar. sessiz: sunucu indirdi, düşme hasarı işlenmez.</summary>
        public void In(bool sessiz = false)
        {
            var v = arac; if (v == null) return; var d = v.d; bool sof = koltuk <= 0; double h = Math.Abs(d.speed); int s = koltuk; if (d.Hava && Binis.HavadanAtla(Y.hava, d, s, _n, _h))
            {
                Cik(v); O.Mantik.Sifirla(_n.x, _n.y, _n.z, O.Govde.yaw); O.Mantik.HavayaBirak(_h.x, -4, _h.z); O.Govde.pitch = -.35; if (Y.Cevrimici) Y.mac.AractanIn(); if (sof) { d.hizU = double.NaN; d.gaz = 0; } SesCalar.Cal("arac_kapi", v.Konum, .7f, .9f, 30f); Haber(); return;
            }
            Binis.InisYeri(Y.dunya, d, s, _n, oturus.InisGeri(v, s)); Cik(v); double p = O.Govde.pitch; O.Mantik.Sifirla(_n.x, _n.y, _n.z, O.Govde.yaw); O.Govde.pitch = p; O.Govde.kok = O.Govde.yaw + HM.PI; O.KameraM.Sifirla();
            SesCalar.Cal("arac_kapi", v.Konum, .8f, .95f, 30f); if (Y.Cevrimici) Y.mac.AractanIn(); if (sof) { d.speed = d.vx = d.vz = d.yawV = 0; } double n = sessiz ? 0 : Binis.InisHasari(h); if (n > 0) Y.InisHasari(n); Haber();
        }
        void Bosalt() { Y.kara.TurboTut(arac.d, false); for (int i = 0; i < arac.kisi.Length; i++) if (arac.kisi[i] == Y.BenNo) arac.kisi[i] = -1; }
        void Cik(AracNesne v) { Bosalt(); arac = null; koltuk = 0; gaz = 0; sarkma.disT = sarkma.sark = 0; O.baglam.aracta = false; O.aracSilahli = false; O.kilitli = false; if (O.animator != null) O.animator.AracPozu("Vehicle_Driver"); if (O.Govde.yasiyor) oturus.InisBasla(); oturus.Birak(); kontrol.Birak(); O.Kontrol.Birakti(); if (v.gor != null) v.gor.Icine(false); Y.kamera.Birak(); }
        /// <summary>Ölünce, savaştan çıkınca: iniş yeri aranmaz.</summary>
        public void Birak() { if (arac == null) return; Cik(arac); Haber(); }
        /// <summary>n &lt; 0: sıradaki boş koltuk.</summary>
        public void Koltuk(int n = -1) { var v = arac; if (v == null) return; int N = v.d.bil.koltuk.Length; if (n >= N) return; if (Y.Cevrimici) { Y.mac.Bin(v.No, n < 0 ? -2 : n, Gorunum(v)); return; } int s = n < 0 ? (koltuk + 1) % N : n; if (s != koltuk) KoltukOl(s); }
        void KoltukOl(int s)
        {
            var d = arac.d; Y.kara.TurboTut(d, false); int e = koltuk; for (int i = 0; i < arac.kisi.Length; i++) if (arac.kisi[i] == Y.BenNo) arac.kisi[i] = -1; koltuk = s; arac.kisi[Mathf.Clamp(s, 0, arac.kisi.Length - 1)] = Y.BenNo; sarkma.disT = sarkma.sark = 0; kontrol.Birak(); if (e <= 0 && s > 0 && !Y.Cevrimici) d.speed = d.vx = d.vz = 0;
            if (s <= 0) { d.vx = Math.Sin(d.yaw) * d.speed; d.vz = Math.Cos(d.yaw) * d.speed; if (d.Hava) Y.hava.Devral(d); } O.Kontrol.Birakti(); if (arac.gor != null) arac.gor.Icine(false); SesCalar.Cal("arac_kapi", arac.Konum, .4f, 1.2f, 20f); Yazi(Binis.KoltukYazisi(d, s), 1.2f); Haber();
        }
        void Haber() { Y.gostergeT = 0f; var e = Degisti; if (e != null) e(); }

        /// <summary>Rahat bakış eğimi (arac.js onP).</summary>
        public double OnP() { var d = arac.d; if (!O.baglam.fpp) return -.2; return d.Siper ? -.05 : d.Motor ? d.olcu.goz != null && d.olcu.goz.Length > 2 ? d.olcu.goz[2] : -.27 : d.olcu.kok ? -.25 : d.Agir ? -.17 : -.15; }
        public void KameraDegis() { O.baglam.fpp = !O.baglam.fpp; if (Sofor) O.Govde.pitch = OnP(); }
        public void Korna()
        {
            if (!Sofor || arac.d.Hava || Y.simdi - _kornaT < 650) return; _kornaT = Y.simdi; Y.KornaSesi(arac); if (Y.Cevrimici) Y.mac.KornaCal();
        }
        /// <summary>Maçta görünüm değiştirme (garaj): çevrim içinde sunucu onaylar (AracGorunumu).</summary>
        public void GorunumDegis(string id) { if (arac == null || id == arac.d.gor || Y.simdi - _gorIstek < 400) return; var b = AracVeri.Bul(id); if (b == null || b.sinif != arac.d.sur.sinif) return; _gorIstek = Y.simdi; if (Y.Cevrimici) Y.mac.AracGorunumuYaz(id); else arac.Gorunum(id); }

        // ---- düğmeler
        bool Gorunur(string id)
        {
            if (Y.AgirVar) return id == "hCik" && !Y.gemi.Var /* gemide "GEMİDEN İN" düğmesi var; burası makine telgrafının yeri */ || id == "aKoltuk" && Y.agir.Obuste; var v = arac; if (v == null || id == "hCik") return false; var d = v.d; bool sof = koltuk <= 0, kara = sof && !d.Hava, dir = kontrol.Bicim == SurusBicimi.Direksiyon, yonsuz = dir || kontrol.Bicim == SurusBicimi.Cubuk;
            switch (id) { case "aIleri": case "aGeri": return kara && kontrol.Bicim != SurusBicimi.Cubuk; case "aFren": case "aKorna": case "aOto": return kara; case "aSol": case "aSag": return kara && !yonsuz; case "aDir": return kara && dir; case "aTurbo": return kara && !d.Motor; case "hvYuk": case "hvAl": return sof && d.Hava; case "hvBom": return sof && d.bil.jet; case "bTar": return d.bil.makineli && koltuk <= 1; case "aKoltuk": return d.bil.koltuk.Length > 1; default: return true; }
        }
        void DugmeBas(string id)
        {
            switch (id) { case "aIn": In(); break; case "aKoltuk": Koltuk(); break; case "bTar": Koltuk(koltuk == 1 ? 0 : 1); break; case "aKam": KameraDegis(); break; case "aKorna": Korna(); break; case "aOto": if (Sofor) kontrol.oto = !kontrol.oto; break; case "hvBom": Y.ates.BombaBirak(); break; }
        }
        /// <summary>Bin/in/koltuk düğmesinin burada işlendiği kare: aynı dokunuş arayüzden (IOyunIslem) ikinci kez gelirse sayılmaz.</summary>
        public int dugmeKare = -1;
        /// <summary>KontrolMantigi.Dugme: araçla ilgili olanı işler.</summary>
        internal void Dugme(string id) { if (id == "bUse") { if (arac != null || Y.binilir != null && (Y.durum == null || Y.durum.eylemler.Count == 0 || Y.durum.eylemler[0].id == AracYonetici.BinEylemi)) { dugmeKare = Time.frameCount; Kullan(); } return; } if (arac == null) return; if (id == "aIn" || id == "aKoltuk") dugmeKare = Time.frameCount; kontrol.Basildi(id); if (Kilitli && id == "bKos" && Sofor && Y.iyiles != null) Y.iyiles(); }
        internal void DugmeBirak(string id) => kontrol.Birakildi(id);

        // ---- her kare (arac.js oyuncu, bakis)
        internal void Kare(float dt)
        {
            var o = O; if (arac == null) { kontrol.pilotDizilis = false; if (oturus.arac != null) oturus.Birak(); return; } if (!o.Govde.yasiyor) { Birak(); return; }
            var v = arac; var d = v.d; var p = o.Govde; bool sof = koltuk <= 0; kontrol.pilotDizilis = sof && d.Hava || sof && d.Siper && !d.bil.makineli; if (AracKontrol.Tus(3, true)) Koltuk(); if (sof && AracKontrol.Tus(5, true)) Korna(); if (d.bil.jet && sof && AracKontrol.Tus(4, true)) Y.ates.BombaBirak(); if (arac == null) return;
            if (sof && d.Hava) { var g = kontrol.Hava(o.Girdi); p.yaw = Y.hava.Pilot(d, dt, g, p.yaw); gaz = Math.Abs(g.y); sarkma.Adim(dt, false, false, false, false, false); }
            else if (sof)
            {
                var g = kontrol.Kara(o.Girdi, dt, d.can > 0); bool sh = AracKontrol.Tus(1); if (sh != _shift) { _shift = sh; kontrol.turbo = sh; } Y.kara.TurboTut(d, kontrol.turbo); gaz = Math.Abs(g.y); if (AracSilahi && o.Kontrol.Ates) _bakT = 5; Y.kara.Sur(d, dt, g, true); sarkma.Adim(dt, false, false, false, false, false); if (arac != v) return;
                double dy = HM.Sar(d.yaw - (double.IsNaN(_vYaw) ? d.yaw : _vYaw)); if (!double.IsNaN(_sonYaw) && (Math.Abs(HM.Sar(p.yaw - _sonYaw)) > .002 || Math.Abs(p.pitch - _sonP) > .002)) _bakT = 1.0; p.yaw += dy; _bakT = Math.Max(0, _bakT - dt); // dokunmayınca bakış yavaşça öne toplanır
                if (_bakT == 0 && Math.Abs(d.speed) > 1.5) { double k = HM.Pay(dt, 3.4); p.yaw += HM.Sar(d.yaw + HM.PI - p.yaw) * k; p.pitch += (OnP() - p.pitch) * k; } _sonYaw = p.yaw; _sonP = p.pitch; _vYaw = d.yaw;
            }
            else
            {
                bool sil = Binis.Silahli(d, koltuk), el = silahElde != null ? silahElde() : o.el == ElHali.Silah; sarkma.Adim(dt, sil, sil && o.Kontrol.Ates, sil && o.Kontrol.Nisan, doldurmada != null && doldurmada(), el); double dy = HM.Sar(d.yaw - (double.IsNaN(_vYaw) ? d.yaw : _vYaw)); if (sil && !sarkma.Disari) p.yaw += dy; _vYaw = d.yaw; _sonYaw = double.NaN; gaz = 0;
            }
            v.dolu = true; p.yaw = HM.Sar(p.yaw); p.hiz = p.vy = 0; p.yerde = true; p.durus = 0; bool sarkik = sarkma.sark > .02; o.aracSilahli = Silahli && sarkik; if (o.animator != null) o.animator.AracPozu("Vehicle_Driver"); o.baglam.aracDuyar = kontrol.Duyar;
            AracUzay.Konum(d, koltuk, sarkma.sark, _n); p.pos.x = _n.x; p.pos.y = _n.y; p.pos.z = _n.z;
        }
        /// <summary>Gövdeyi koltuğa koyar; kasa pozu yazıldıktan sonra.</summary>
        internal void Oturt(float dt) { if (arac == null) return; var p = O.Govde; O.AracYeriYaz(); oturus.Kok(arac, koltuk, p.yaw, p.pitch, sarkma.Disari, true, O.baglam.fpp, dt); p.kok = oturus.KokYaw; p.legYaw = oturus.BacakYonu; }

        /// <summary>Sunucu yeri düzeltti (arac.js duz, hava51.js duz). true: araçta işlendi.</summary>
        internal bool Duzelt(Vector3 y) { if (arac == null) return false; if (koltuk > 0) return true; var d = arac.d; if (d.Hava) { HavaSurus.Duzelt(d, -y.x, y.y, y.z); return true; } d.pos.x = -y.x; d.pos.z = y.z; d.vx *= .3; d.vz *= .3; d.speed *= .3; return true; }

        /// <summary>
        /// Konum paketinin araç alanları (mac.js gonder, arac.js ek): şoför aracın yerini ve yönünü, pilot ve topçu eğim, kule ve rotoru da bildirir. Araçta değilse Arac = −1 yazar.
        /// </summary>
        public void DurumDoldur(ref YerelDurum q)
        {
            if (arac == null) { q.Arac = -1; q.Surucu = q.Pilot = q.KuleNisancisi = false; return; } var d = arac.d; const float D = Mathf.Rad2Deg; q.Arac = arac.No; q.Surucu = koltuk <= 0; q.AracHizi = (float)d.speed; q.Pilot = q.Surucu && d.Hava; q.KuleNisancisi = AracSilahi; if (q.Surucu) { q.Konum = arac.Konum; q.Yon = -(float)d.yaw * D; } else q.Konum = Konum;
            q.AracEgim = (float)d.pi * D; q.AracYatis = -(float)d.ro * D; q.KuleYonu = -(float)d.ky * D; q.KuleEgim = (float)d.kp * D; q.Rotor = (float)d.rot;
        }
    }
}
