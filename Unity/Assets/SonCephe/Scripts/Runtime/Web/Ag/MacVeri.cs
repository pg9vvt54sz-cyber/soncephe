using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Ag
{
    /// <summary>Maç iletilerindeki alanları Unity eksenine çeviren tek yer; dönüşümün kendisi <see cref="WebKoordinat"/> içindedir.</summary>
    static class MacCevir
    {
        public static Vector3 Yer(JsonDeger m) => WebKoordinat.Nokta(m["x"].F(), m["y"].F(), m["z"].F());
        public static Vector3 Yer(JsonDeger m, string x, string y, string z) => WebKoordinat.Nokta(m[x].F(), m[y].F(), m[z].F());
        public static Vector3 Yer(double x, double y, double z) => WebKoordinat.Nokta((float)x, (float)y, (float)z);
        /// <summary>Yön ya da hız vektörü a, b, c.</summary>
        public static Vector3 Yon(JsonDeger m) => WebKoordinat.Nokta(m["a"].F(), m["b"].F(), m["c"].F());
        public static float Aci(double rad) => WebKoordinat.Yon((float)rad);
        /// <summary>
        /// Web'de yerel oyuncunun 'yaw' değeri kameranındır: 0 iken -Z'ye bakar, gövdenin yönü yaw + π olur. Araç, bot ve anlık görüntü yönleri ise doğrudan bakılan yöndür
        /// (sunucu/mac.js paketle gerçek oyuncuya π ekler). Sunucunun bize kendi yönümüzü verdiği iletiler buradan geçer.
        /// </summary>
        public static float Bakis(double rad) => Mathf.DeltaAngle(0, WebKoordinat.Yon((float)rad) + 180);
        /// <summary>Eğim (yukarı artı) eksen değişiminden etkilenmez.</summary>
        public static float Egim(double rad) => (float)rad * Mathf.Rad2Deg;
    }

    /// <summary>Maçtaki bir oyuncu ya da bot (sunucu/mac.js kart).</summary>
    public sealed class MacKisi
    {
        public int No, Takim, Kademe, Silah;
        public bool Bot, Bilgisayar;
        /// <summary>Botta (arena dışında) boştur.</summary>
        public string Gid = "", Ad = "", Karakter = "", Kusam = "", Desen = "", Ulke = "";
        /// <summary>Arena ve Ambar tablosu: hayatta mı ('ark').</summary>
        public bool Sag = true;
        internal static MacKisi Coz(JsonDeger k) => new MacKisi
        {
            No = k["i"].Tam(), Takim = k["tk"].Tam(-1), Kademe = k["kd"].Tam(), Silah = k["w"].Tam(-1), Bot = k["b"].Evet, Bilgisayar = k["pc"].Evet, Gid = k["gid"].Metin(), Ad = k["n"].Var ? Profil.AdTemiz(k["n"].Metin()) : "",
            Karakter = k["ch"].Metin(), Kusam = k["eq"].Metin(), Desen = k["ds"].Metin(), Ulke = k["ul"].Metin(), Sag = !k["al"].Geldi || k["al"].Evet
        };
    }

    /// <summary>Takım arkadaşı (kendimiz dahil): kimlik ve saniyede birkaç kez gelen durum ('tk').</summary>
    public sealed class MacUyesi
    {
        public int No, TakimNo, Seviye, Kademe;
        public string Gid = "", Ad = "", Karakter = "", Kusam = "", Desen = "", Silah = "", Ulke = "";
        public bool Bilgisayar;
        // ---- durum
        public bool DurumVar, Sag = true, Yarali, Kaldirildi, Mikrofon, Bagli = true;
        public int Can = 100, Oldurme;
        /// <summary>Harita işareti (Unity ekseni, y = 0).</summary>
        public Vector3? Isaret;
        /// <summary>Bu kişinin kaldırdığı arkadaş; yoksa -1.</summary>
        public int Kaldirdigi = -1;
        /// <summary>Yaralıysa ölümüne kalan saniye.</summary>
        public float Kan;
        /// <summary>Takip ettiği kişi; yoksa -1.</summary>
        public int Takip = -1;

        internal static MacUyesi Coz(JsonDeger u) => new MacUyesi
        {
            No = u["i"].Tam(), TakimNo = u["no"].Tam(), Seviye = u["lv"].Tam(1), Kademe = u["kd"].Tam(), Gid = u["gid"].Metin(), Ad = Profil.AdTemiz(u["n"].Metin()), Karakter = u["ch"].Metin(), Kusam = u["eq"].Metin(),
            Desen = u["ds"].Metin(), Silah = u["w"].Metin(), Ulke = u["ul"].Metin(), Bilgisayar = u["pc"].Evet
        };

        // [i, can, sağ, yaralı, kaldırıldı, öldürme, işaret, mikrofon, bağlı, kaldırdığı, kan, takip]
        internal void Durum(JsonDeger t)
        {
            DurumVar = true;
            Can = t[1].Tam(); Sag = t[2].Evet; Yarali = t[3].Evet; Kaldirildi = t[4].Evet; Oldurme = t[5].Tam();
            var mk = t[6];
            Isaret = mk.Adet == 2 ? MacCevir.Yer(mk[0].Sayi(), 0, mk[1].Sayi()) : (Vector3?)null;
            Mikrofon = t[7].Evet; Bagli = t[8].Evet; Kaldirdigi = t[9].Tam(-1); Kan = t[10].F(); Takip = t[11].Tam(-1);
        }
        internal void DurumAl(MacUyesi e)
        {
            DurumVar = e.DurumVar; Can = e.Can; Sag = e.Sag; Yarali = e.Yarali; Kaldirildi = e.Kaldirildi; Oldurme = e.Oldurme; Isaret = e.Isaret; Mikrofon = e.Mikrofon; Bagli = e.Bagli; Kaldirdigi = e.Kaldirdigi; Kan = e.Kan; Takip = e.Takip;
        }
    }

    /// <summary>Uçağın uçuş yolu ve o anki yeri (web/giris.js).</summary>
    public sealed class MacGiris
    {
        /// <summary>Bekleme alanındaki doğuş yeri.</summary>
        public Vector3 BeklemeYeri;
        /// <summary>Uçuş yolu (web ekseni): başlangıç x, z, yön, uzunluk.</summary>
        public double[] Yol = Array.Empty<double>();
        /// <summary>Uçağın görünümü (kartın sahibi en çok ödül alan oyuncu); yoksa null.</summary>
        public Dictionary<string, object> UcakKarti;
        /// <summary>Uçağın boyası (web/ucakui.js UCAK_DESEN sırası), herkeste aynı; bilinmiyorsa -1.</summary>
        public int Boya = -1;
        /// <summary>Boyanın iletideki alanları {ds}. İletinin belgesi iş bitince havuza döndüğü için ayrı belgedir.</summary>
        internal JsonDeger Ham;
        public const double AtlamaSn = 6, Irtifa = 1500; // web/giris.js ATLA, IRTIFA
        /// <summary>Uçağın hızı (m/sn) haritaya göredir (web/haritalar.js ucak, sunucu/buyukharita.js hiz): Karayel Adası 92, ötekiler 58.</summary>
        public double UcusHizi = 58;

        /// <param name="sn">Uçağa binildiğinden beri geçen saniye.</param>
        public Vector3 UcakYeri(double sn)
        {
            if (Yol.Length < 4) return BeklemeYeri;
            double d = (sn - AtlamaSn) * UcusHizi;
            return MacCevir.Yer(Yol[0] + Math.Sin(Yol[2]) * d, Irtifa, Yol[1] + Math.Cos(Yol[2]) * d);
        }
        public float UcakYonu => Yol.Length < 4 ? 0 : MacCevir.Aci(Yol[2]);
        /// <summary>Atlamayan oyuncunun kendiliğinden atıldığı saniye.</summary>
        public double OtomatikAtlama => Yol.Length < 4 ? 0 : AtlamaSn + Yol[3] / UcusHizi;
    }

    public sealed class MacAraci
    {
        public int No;
        public string Ad = "", Gorunum = "";
        public Vector3 Konum;
        public float Yon;
        /// <summary>null: tam can.</summary>
        public int? Can;
        public int Yakit = -1, PatlakLastik;
        public bool Hava, Patladi, Turbo;
        // ---- anlık (ikili paket)
        /// <summary>Sürücünün numarası; boşsa -1.</summary>
        public int Surucu = -1;
        public float Hiz;
        /// <summary>Hava aracının burnu (derece, yukarı artı), yatışı (Unity z açısı), rotor hızı (0-1).</summary>
        public float Egim, Yatis, Rotor;
        public bool KuleVar;
        public float KuleYonu, KuleEgim;
        /// <summary>Son paketin varış anı (AgSaat.Ms); hiç gelmediyse 0.</summary>
        public double SonPaket;
        internal readonly Oynatim Ara = new Oynatim();
        /// <summary>Sürücünün kişi kaydı aracın yerini de verir: daha sıktır ve anı doğrudur (aracın kendi kaydı 160 ms'de bir, anı sunucunun adımıdır). Koltuğun araca göre yeri iki kayıt aynı pakette gelince ölçülür.</summary>
        double kx, kz, surYas = 20, surT = -1, surAn = double.NegativeInfinity; double surX, surZ; bool kVar;
        internal void SurucuKaydi(double t, double yas, double x, double z, double r, double simdi)
        {
            surT = t; surYas += (yas - surYas) * .2; surX = x; surZ = z; surYasi = yas; if (!kVar || Hava) return;
            double s = Math.Sin(r), c = Math.Cos(r); Ara.Ekle(t - yas, x - (kx * c + kz * s), 0, z - (-kx * s + kz * c), r, simdi); surAn = t;
        }
        double surYasi;
        internal void SurucuDegisti() { kVar = false; surT = -1; surAn = double.NegativeInfinity; surYas = 20; }
        /// <summary>Aracın kendi kaydı.</summary>
        internal void YerKaydi(double t, double x, double y, double z, double r, double simdi)
        {
            bool ayni = surT == t; if (ayni && !Hava)
            {
                double s = Math.Sin(r), c = Math.Cos(r), dx = surX - x, dz = surZ - z, qx = dx * c - dz * s, qz = dx * s + dz * c, k = kVar ? .15 : 1; if (Math.Abs(qx) + Math.Abs(qz) < 9) { kx += (qx - kx) * k; kz += (qz - kz) * k; kVar = true; }
            }
            if (!Hava && t - surAn < 450) return; Ara.Ekle(t - (Surucu < 0 ? 0 : ayni ? surYasi : surYas), x, y, z, r, simdi);
        }

        /// <summary>Aracı ben sürüyordum, bıraktım: sunucunun ilk kaydı gelene kadar burada durur, binmeden önceki yerine dönmez.</summary>
        public void YerelBirak(Vector3 yer, float yon) { Ara.Sifirla(); SurucuDegisti(); Konum = yer; Yon = yon; }

        /// <summary>Aracın ara değerle bulunan yeri. Kendi kullandığımız araçta çağrılmaz. Kara aracında yükseklik zeminden bulunur (y = 0 döner).</summary>
        public bool Oku(double ms, double dt, out Vector3 yer, out float yon)
        {
            if (!Ara.Oku(ms, dt)) { yer = Konum; yon = Yon; return false; }
            yer = MacCevir.Yer(Ara.X, Ara.Y, Ara.Z);
            yon = MacCevir.Aci(Ara.R);
            return true;
        }
    }

    /// <summary>Sunucunun anlık görüntüsündeki oyuncu. Konumu akıcı okumak için <see cref="Oku"/> kullanılır.</summary>
    public sealed class AgKisi
    {
        public int No;
        public bool Sag, Yarali, Kaldirildi, Lamba, Nisan, Parasut, GeceGorusu, Susturucu, SilahSirtta, BicakElde, YumrukModu, BombaElde, BosSarjor;
        public MacYeri Yer;
        /// <summary>0 ayakta, 1 çömelmiş, 2 yatmış.</summary>
        public int Durus;
        /// <summary>Son paketteki konum ve açılar (Unity ekseni).</summary>
        public Vector3 Konum;
        public float Yon, Egim, BacakYonu;
        public int Klip, Silah, Durbun, Egilme, Can, Arac = -1, Koltuk;
        /// <summary>Atış sayacının alt 8 biti: önceki değerden farkı kadar atış oynatılır.</summary>
        public int AtisSayaci;
        /// <summary>0 yok, 0-1 şarjör değişim ilerlemesi.</summary>
        public float Sarjor;
        /// <summary>Son paketin varış anı (AgSaat.Ms).</summary>
        public double SonPaket;
        internal bool YerVar;
        internal readonly Oynatim Ara = new Oynatim();

        /// <summary>Ekranda gösterilecek yer: iki paketin arası doldurulur (<see cref="Oynatim"/>). Her karede en çok bir kez çağrılır.</summary>
        public bool Oku(double ms, double dt, out Vector3 yer, out float yon)
        {
            if (!Ara.Oku(ms, dt)) { yer = Konum; yon = Yon; return false; }
            yer = MacCevir.Yer(Ara.X, Ara.Y, Ara.Z);
            yon = MacCevir.Aci(Ara.R);
            return true;
        }
        /// <summary>Ara değerle bulunan yatay hız (m/sn).</summary>
        public double Hiz => Ara.Hiz;
    }

    /// <summary>Yerdeki eşya: ölen, bırakılan ya da sandıktan düşen.</summary>
    public sealed class MacEsyasi
    {
        public string Id = "", Tur = "", Desen = "";
        public int Adet;
        public Vector3 Konum;
        /// <summary>Bırakan kişi; yoksa -1.</summary>
        public int Birakan = -1;
        internal static MacEsyasi Coz(JsonDeger l) => new MacEsyasi { Id = l["id"].Metin(), Tur = l["kind"].Metin(), Adet = l["n"].Tam(1), Konum = MacCevir.Yer(l), Desen = l["ds"].Metin(), Birakan = l["i"].Tam(-1) };
    }

    public enum SandikTuru { Bot, Oyuncu, Yardim }

    /// <summary>
    /// Ölüm ya da yardım sandığı. Bot sandığının içeriği sunucudan gelmez: maç tohumundan üretilir (web/ganimet.js botIcerik, tohum <see cref="IcerikTohumu"/>).
    /// </summary>
    public sealed class MacSandigi
    {
        public string Id = "", Ad = "", Desen = "";
        public SandikTuru Tur;
        /// <summary>Sahibinin numarası (bot ve oyuncu sandığı; botun ikinci canındaki sandıkta + 1000); yardımda -1.</summary>
        public int Kisi = -1;
        public Vector3 Konum;
        /// <summary>Bot sandığında botun silahı.</summary>
        public int Silah = -1;
        public (string tur, int adet)[] Icerik = Array.Empty<(string, int)>();
        /// <summary>Yardım sandığının indiği an (sunucu saati, ms).</summary>
        public double InisZamani;
        public uint IcerikTohumu;

        /// <summary>Bot sandığının içerik tohumu (web/mac.js sandik): herkes aynı içeriği görür.</summary>
        public static uint Tohum(long macNo, int kisi) => unchecked((uint)(macNo % 1000000000L * 31 + kisi * 7919L));

        // 's': bot [id, x, y, z, silah, desen], 'p': oyuncu [id, x, y, z, ad, içerik, desen], 'h': yardım [id, x, y, z, ad, içerik, desen, inişZamanı]
        internal static MacSandigi Coz(JsonDeger s, long macNo)
        {
            var o = new MacSandigi { Id = s[0].Metin(), Konum = MacCevir.Yer(s[1].Sayi(), s[2].Sayi(), s[3].Sayi()) };
            char c = o.Id.Length > 0 ? o.Id[0] : 'p';
            if (c == 's')
            {
                o.Tur = SandikTuru.Bot;
                int.TryParse(o.Id.Substring(1), out o.Kisi);
                o.Silah = s[4].Tam(-1);
                o.Desen = s[5].Metin();
                o.IcerikTohumu = Tohum(macNo, o.Kisi);
                return o;
            }
            o.Ad = s[4].Metin();
            o.Icerik = s[5].Liste(x => (x[0].Metin(), x[1].Tam(1)));
            o.Desen = s[6].Metin();
            if (c == 'h') { o.Tur = SandikTuru.Yardim; o.InisZamani = s[7].Sayi(); return o; }
            o.Tur = SandikTuru.Oyuncu;
            int n = 1;
            while (n < o.Id.Length && o.Id[n] >= '0' && o.Id[n] <= '9') n++;
            if (int.TryParse(o.Id.Substring(1, n - 1), out int k)) o.Kisi = k;
            return o;
        }
    }

    /// <summary>Değişmiş kapı ya da camların listesi (web/kapi50.js, web/cam89.js). N ve Ozet, iki tarafın aynı sahneyi kurduğunu denetler.</summary>
    public sealed class MacDegisen
    {
        public int Adet;
        public string Ozet = "";
        /// <summary>Kapıda [no, durum, no, durum…], camda kırılanların numaraları.</summary>
        public int[] Veri = Array.Empty<int>();
        internal static MacDegisen Coz(JsonDeger d) => d.Var ? new MacDegisen { Adet = d["n"].Tam(), Ozet = d["h"].Metin(), Veri = d["d"].Tamlar() } : null;
    }

    public sealed class KirmiziBolge { public int No; public Vector3 Merkez; public float Yaricap, UyariSn, SureSn, GecenSn; }

    /// <summary>Hava saldırısı (sunucu/hucum52.js): uçakların rotası ve her füze ya da bombanın atılış ve değme noktası.</summary>
    public sealed class HavaHucumu
    {
        public struct Mermi { public int Ucak; public float AtisSn, UcusSn; public Vector3 Baslangic, Hedef; }
        public int No, UcakSayisi;
        public Vector3 Hedef;
        public float Yon, UcusYuksekligi, HedefSn, GecenSn;
        /// <summary>Füze yerine bomba atılır.</summary>
        public bool Bomba;
        public Mermi[] Mermiler = Array.Empty<Mermi>();
        /// <summary>Düşen uçak: hangi uçak, ne zaman, nereye; yoksa DusenUcak -1.</summary>
        public int DusenUcak = -1;
        public float DususSn;
        public Vector3 DususYeri;

        internal static HavaHucumu Coz(JsonDeger h, double gecen)
        {
            if (h.Adet < 9) return null;
            var o = new HavaHucumu
            {
                No = h[0].Tam(), Hedef = MacCevir.Yer(h[1].Sayi(), 0, h[2].Sayi()), Yon = MacCevir.Aci(h[3].Sayi()), UcusYuksekligi = h[4].F(), HedefSn = h[5].F(), UcakSayisi = h[6].Tam(), Bomba = h[8].Evet, GecenSn = (float)gecen,
                Mermiler = h[7].Liste(f => new Mermi { Ucak = f[0].Tam(), AtisSn = f[1].F(), Baslangic = MacCevir.Yer(f[2].Sayi(), f[3].Sayi(), f[4].Sayi()), Hedef = MacCevir.Yer(f[5].Sayi(), f[6].Sayi(), f[7].Sayi()), UcusSn = f[8].F() })
            };
            var d = h[9];
            if (d.Adet >= 5) { o.DusenUcak = d[0].Tam(); o.DususSn = d[1].F(); o.DususYeri = MacCevir.Yer(d[2].Sayi(), d[3].Sayi(), d[4].Sayi()); }
            return o;
        }
    }

    /// <summary>Havan (web/havan56.js).</summary>
    public sealed class MacHavani
    {
        public int No, Mermi, Kullanan = -1;
        /// <summary>0 boş, 1 dolu, 2 dolduruluyor. Her atıştan sonra mermi elle istenir.</summary>
        public int Dolu = 1;
        /// <summary>Nişancının durduğu yan: -1 ya da 1.</summary>
        public int Yan;
        public Vector3 Konum;
        /// <summary>Kurulu olduğu yön, namlunun yönü (derece) ve hedef uzaklığı (m).</summary>
        public float Yon, NisanYonu, Uzaklik;
    }

    /// <summary>Obüs (web/obus56.js): nişancı ve doldurucu.</summary>
    public sealed class MacObusu
    {
        public int No, Nisanci = -1, Doldurucu = -1, Mermi, SonDolduran = -1;
        /// <summary>0 boş, 1 dolu, 2 dolduruluyor.</summary>
        public int Dolu;
        public bool TekDolduruyor;
        public float DolmaSn, Yon, NisanYonu, NisanEgimi;
        public Vector3 Konum;
    }

    /// <summary>Savaş gemisi (web/gemi1915.js). Sayılar web ekseninde ve radyandır: gemi hesabı (Surus/GemiHesap.cs) aynı eksende yürür.</summary>
    public sealed class MacGemisi
    {
        public int No, Can = 100;
        /// <summary>0 yüzer, 1 batıyor, 2 yok.</summary>
        public int Hal;
        public double X, Z, Yon, Hiz, Donus, Gaz, Dumen, BatmaSn;
        /// <summary>Dokuz yerin kişi numaraları (0 dümen, 1 baş topu, 2 kıç topu, 3–8 güverte); boşsa -1.</summary>
        public int[] Koltuk = Array.Empty<int>();
        /// <summary>İki kulenin yönü, yükselişi ve mermisi.</summary>
        public double[] KuleYon = new double[2], KuleEgim = new double[2];
        public int[] KuleMermi = new int[2];
        /// <summary>Aldığı isabet; altıncıda kullanılmaz olur.</summary>
        public int Isabet;
        /// <summary>Yanan yerler, gemi ekseninde [x, y, z, boy]; en çok 6.</summary>
        public double[][] Yanan = Array.Empty<double[]>();
        internal static double[][] YananCoz(JsonDeger y) { var o = new double[y.Adet][]; for (int i = 0; i < o.Length; i++) { var q = y[i]; o[i] = new[] { q[0].Sayi(), q[1].Sayi(), q[2].Sayi(), q[3].Sayi() }; } return o; }
        internal static MacGemisi Coz(JsonDeger h, int no)
        {
            var g = new MacGemisi { No = no, X = h[0].Sayi(), Z = h[1].Sayi(), Yon = h[2].Sayi(), Hiz = h[3].Sayi(), Donus = h[4].Sayi(), Gaz = h[5].Sayi(), Dumen = h[6].Sayi(), Can = h[7].Tam(), Hal = h[8].Tam(), BatmaSn = h[9].Sayi(), Koltuk = h[10].Tamlar(), Isabet = h[12].Tam(), Yanan = YananCoz(h[13]) };
            for (int t = 0; t < 2; t++) { var k = h[11][t]; g.KuleYon[t] = k[0].Sayi(); g.KuleEgim[t] = k[1].Sayi(); g.KuleMermi[t] = k[2].Tam(); }
            return g;
        }
    }

    /// <summary>Tünel ağzındaki roketatar (web/roket1915.js); web ekseni, radyan.</summary>
    public sealed class MacRoketatari
    {
        public int No, Kullanan = -1, Mermi;
        /// <summary>0 boş, 1 dolu, 2 dolduruluyor.</summary>
        public int Dolu;
        public double X, Y, Z, Yon, NisanYonu, NisanEgimi;
    }

    public enum KaleDurumu { Kilitli, Acik, Alindi }

    /// <summary>Karargâh (web/kale56.js, sunucu/kale56.js bilgi).</summary>
    public sealed class KaleBilgisi
    {
        public KaleDurumu Durum;
        /// <summary>Açılmasına kalan saniye.</summary>
        public float AcilisSn;
        /// <summary>Elinde tutan takım; yoksa -1.</summary>
        public int Sahip = -1;
        public string SahipAd = "";
        public int Komutan = -1;
        public bool KomutanBot, OrtakKilitli;
        /// <summary>Sahiple ortak olan takımlar.</summary>
        public int[] Ortaklar = Array.Empty<int>();
        public int TarafSayisi, Destek, Sinir;
        /// <summary>Kazanmaya kalan saniye; sayım yoksa -1.</summary>
        public float SonSn = -1;
        /// <summary>Bu iletiyi doğuran olay: k60, k10, acildi, aldi, geri, devir, bos, son, dagildi ya da "".</summary>
        public string Olay = "";
        /// <summary>Olayda adı geçen eski sahip.</summary>
        public string EskiAd = "";
        public int[] EskiOrtaklar = Array.Empty<int>();
        /// <summary>"ortak" ve "destek" olayında yeni katılan takımlar: takım, komutanın adı, kişi.</summary>
        public KaleIstegi[] YeniOrtaklar = Array.Empty<KaleIstegi>();

        internal static KaleBilgisi Coz(JsonDeger k) => k.Var ? new KaleBilgisi
        {
            Durum = (KaleDurumu)Math.Max(0, Math.Min(2, k["d"].Tam())), AcilisSn = k["ac"].F(), Sahip = k["sh"].Tam(-1), SahipAd = k["ad"].Metin(), Komutan = k["ko"].Tam(-1), KomutanBot = k["bt"].Evet, OrtakKilitli = k["kl"].Evet,
            Ortaklar = k["o"].Tamlar(), TarafSayisi = k["n"].Tam(), Destek = k["ds"].Tam(), Sinir = k["s"].Tam(), SonSn = k["son"].F(-1), Olay = k["ol"].Metin(), EskiAd = k["ea"].Metin(), EskiOrtaklar = k["eo"].Tamlar(),
            YeniOrtaklar = k["y"].Liste(q => new KaleIstegi { Takim = q[0].Tam(-1), Ad = q[1].Metin(), Yasayan = q[2].Tam() })
        } : null;
    }

    /// <summary>Çanakkale'de yeniden doğma: revir (web/can55.js).</summary>
    public sealed class RevirKaydi
    {
        public int Kisi, KalanCan, Yatak;
        public Vector3 CadirYeri, YatakYeri;
        public float CadirYonu, GecenSn, IyilesmeSn;
        static readonly double[][] Yataklar = { new[] { -2, -3.0 }, new[] { 2, -3.0 }, new[] { -2, -.4 }, new[] { 2, -.4 }, new[] { -2, 2.2 }, new[] { 2, 2.2 } }; // sunucu/can55.js YATAK
        internal static RevirKaydi Coz(JsonDeger r)
        {
            var c = r["c"];
            int b = r["b"].Tam();
            double x = c[0].Sayi(), y = c[1].Sayi(), z = c[2].Sayi(), a = c[3].Sayi(), s = Math.Sin(a), k = Math.Cos(a);
            var q = Yataklar[Math.Max(0, Math.Min(Yataklar.Length - 1, b))];
            return new RevirKaydi
            {
                Kisi = r["i"].Tam(), Yatak = b, GecenSn = r["y"].F(), IyilesmeSn = r["s"].F(), KalanCan = r["n"].Tam(), CadirYeri = MacCevir.Yer(x, y, z), CadirYonu = MacCevir.Aci(a),
                YatakYeri = MacCevir.Yer(x + q[0] * k + q[1] * s, y + .55, z - q[0] * s + q[1] * k)
            };
        }
    }
    /// <summary>Revirden çıkınca binilen kişisel uçak.</summary>
    public sealed class KisiselUcak
    {
        /// <summary>Uçuş yolu, web ekseni: x, z, yön, uzunluk.</summary>
        public double[] Yol = Array.Empty<double>();
        public double Irtifa, GecenSn, Hiz;
        public Vector3 Yer(double ekSn)
        {
            if (Yol.Length < 3) return Vector3.zero;
            double d = (GecenSn + ekSn) * Hiz;
            return MacCevir.Yer(Yol[0] + Math.Sin(Yol[2]) * d, Irtifa, Yol[1] + Math.Cos(Yol[2]) * d);
        }
        internal static KisiselUcak Coz(JsonDeger u) => u.Var && u["r"].Var ? new KisiselUcak { Yol = u["r"].Sayilar(), Irtifa = u["irt"].Sayi(), GecenSn = u["y"].Sayi(), Hiz = u["hiz"].Sayi() } : null;
    }

    /// <summary>Çatışma başlayınca kurulan sahne nesneleri. Çatışma sürerken bağlanınca da gelir.</summary>
    public sealed class SavasBilgisi
    {
        public MacAraci[] Araclar = Array.Empty<MacAraci>();
        public MacHavani[] Havanlar = Array.Empty<MacHavani>();
        public MacObusu[] Obusler = Array.Empty<MacObusu>();
        public MacGemisi[] Gemiler = Array.Empty<MacGemisi>();
        public MacRoketatari[] Roketatarlar = Array.Empty<MacRoketatari>();
        /// <summary>Siper bombası sandıklarında kalan bomba; yerleri haritadadır (BOMBA15). Roketatarsız haritada boştur.</summary>
        public int[] BombaSandiklari = Array.Empty<int>();
        /// <summary>Haritada roketatar ya da bomba sandığı var (web B.rkt).</summary>
        public bool RoketVar;
        public KirmiziBolge Kirmizi;
        public HavaHucumu Hucum;
        public KaleBilgisi Kale;
        /// <summary>Ezilmiş dikenli tel parçaları.</summary>
        public int[] EzilenTeller = Array.Empty<int>();
        /// <summary>Numara → kamuflaj (1 tam, 2 yarım) ve özel kask seviyesi.</summary>
        public Dictionary<int, int> Kamuflaj = new Dictionary<int, int>(), Kask = new Dictionary<int, int>();
        /// <summary>Çanakkale: doğma hakkı, oyuncu rolleri ve revirdekiler.</summary>
        public int DogmaHakki;
        public Dictionary<int, string> Roller = new Dictionary<int, string>();
        public RevirKaydi[] Revir = Array.Empty<RevirKaydi>();

        static Dictionary<int, int> Harita(JsonDeger d)
        {
            var o = new Dictionary<int, int>();
            foreach (var x in d) o[x[0].Tam()] = x[1].Tam();
            return o;
        }
        internal static SavasBilgisi Coz(JsonDeger b)
        {
            var o = new SavasBilgisi();
            int n = 0;
            var l = new List<MacAraci>();
            foreach (var a in b["arac"])
                l.Add(new MacAraci { No = n++, Ad = a[0].Metin(), Konum = MacCevir.Yer(a[1].Sayi(), 0, a[2].Sayi()), Yon = MacCevir.Aci(a[3].Sayi()), Gorunum = a[4].Metin(), Can = a[5].SayiMi ? a[5].Tam() : (int?)null, Yakit = a[6].Tam(-1), PatlakLastik = a[7].Tam() });
            foreach (var a in b["hava"])
                l.Add(new MacAraci { No = a[0].Tam(), Ad = a[1].Metin(), Konum = MacCevir.Yer(a[2].Sayi(), a[5].Sayi(), a[3].Sayi()), Yon = MacCevir.Aci(a[4].Sayi()), Can = a[6].SayiMi ? a[6].Tam() : (int?)null, Patladi = a[7].Evet, Hava = true });
            o.Araclar = l.ToArray();
            n = 0;
            o.Havanlar = b["hvn"].Liste(h => new MacHavani { No = n++, Konum = MacCevir.Yer(h[0].Sayi(), h[1].Sayi(), h[2].Sayi()), Yon = MacCevir.Aci(h[3].Sayi()), Yan = h[4].Tam(), Mermi = h[5].Tam(), Kullanan = h[6].Tam(-1), NisanYonu = MacCevir.Aci(h[7].Sayi()), Uzaklik = h[8].F(), Dolu = h[9].Tam(1) });
            n = 0;
            o.Obusler = b["obs"].Liste(h => new MacObusu
            {
                No = n++, Konum = MacCevir.Yer(h[0].Sayi(), h[1].Sayi(), h[2].Sayi()), Yon = MacCevir.Aci(h[3].Sayi()), Nisanci = h[4].Tam(-1), Doldurucu = h[5].Tam(-1), Mermi = h[6].Tam(), Dolu = h[7].Tam(), DolmaSn = h[8].F(),
                SonDolduran = h[9].Tam(-1), TekDolduruyor = h[10].Evet, NisanYonu = MacCevir.Aci(h[11].Sayi()), NisanEgimi = MacCevir.Egim(h[12].Sayi())
            });
            n = 0;
            o.Gemiler = b["gmi"].Liste(h => MacGemisi.Coz(h, n++));
            n = 0;
            var rk = b["rkt"];
            o.RoketVar = rk.Var;
            o.Roketatarlar = rk["L"].Liste(h => new MacRoketatari { No = n++, X = h[0].Sayi(), Y = h[1].Sayi(), Z = h[2].Sayi(), Yon = h[3].Sayi(), Kullanan = h[4].Tam(-1), Mermi = h[5].Tam(), Dolu = h[6].Tam(), NisanYonu = h[7].Sayi(), NisanEgimi = h[8].Sayi() });
            o.BombaSandiklari = rk["B"].Tamlar();
            o.Kirmizi = KirmiziCoz(b);
            if (b["hc"].Var) o.Hucum = HavaHucumu.Coz(b["hc"], b["hcy"].Sayi());
            o.Kale = KaleBilgisi.Coz(b["kale"]);
            o.EzilenTeller = b["tel"].Tamlar();
            o.Kamuflaj = Harita(b["kamo"]);
            o.Kask = Harita(b["kask55"]);
            var c = b["c55"];
            o.DogmaHakki = c["hak"].Tam();
            foreach (var r in c["rol"]) o.Roller[r[0].Tam()] = r[1].Metin();
            o.Revir = c["rv"].Liste(RevirKaydi.Coz);
            return o;
        }
        internal static KirmiziBolge KirmiziCoz(JsonDeger b)
        {
            var k = b["kb"];
            return k.Adet < 6 ? null : new KirmiziBolge { No = k[0].Tam(), Merkez = MacCevir.Yer(k[1].Sayi(), 0, k[2].Sayi()), Yaricap = k[3].F(), UyariSn = k[4].F(), SureSn = k[5].F(), GecenSn = b["kby"].F() };
        }
    }

    /// <summary>Süren maça dönüş: kaldığımız yer, çanta ve biz yokken olanlar.</summary>
    public sealed class DonusBilgisi
    {
        /// <summary>true: kopan oyuncu geri döndü; false: süren maça sonradan katıldı.</summary>
        public bool GeriDonus;
        public Vector3 Konum;
        public float Yon;
        public MacYeri Yer;
        /// <summary>Bindiği araç ve koltuk; yoksa -1.</summary>
        public int Arac = -1, Koltuk;
        public bool Sag, Yarali, Kaldirildi;
        /// <summary>Oyunun <see cref="Mac.CantaKaynagi"/> ile en son sakladığı çanta; yoksa null.</summary>
        public Dictionary<string, object> Canta;
        public int Oldurme, KafadanOldurme, Rehin, Kurtarma;
        public double Hasar;
        public int[] Olenler = Array.Empty<int>();
        public string[] AlinanEsyalar = Array.Empty<string>();
        public MacEsyasi[] Yerdekiler = Array.Empty<MacEsyasi>();
        public MacSandigi[] Sandiklar = Array.Empty<MacSandigi>();
        /// <summary>Çanakkale: kalan doğma hakkı (-1 yok), revirde mi, kişisel uçakta mı.</summary>
        public int KalanCan = -1;
        public bool Revirde;
        public KisiselUcak Ucak;
    }

    /// <summary>Maçın başlangıç bilgisi ('basla').</summary>
    public sealed class MacBaslangic
    {
        public long MacNo;
        public string Harita = "", Mod = "", Faz = "";
        public int TakimBoyu, Ben, Takim, TakimNo;
        public uint Tohum;
        /// <summary>Bekleme alanının süresi (sn) ve başladığı an (sunucu saati, ms).</summary>
        /// <summary>Haritanın ışığı (Çanakkale): 1 alacakaranlık, 0 gündüz. Maç başında sunucu seçer; sonradan giren aynısını alır.</summary>
        public int Isik = 1;
        public double BeklemeSn, Baslangic, SunucuSaati;
        /// <summary>Süren maça yerden katıldım: bekleme alanı ve uçak yoktur, yerim <see cref="Yerim"/>.</summary>
        public bool YerdeDogma;
        /// <summary>Süren maça uçak havadayken katıldım: bekleme alanı atlanır, doğrudan uçaktayım.</summary>
        public bool HavadaKatildi;
        /// <summary>Sunucu üstteki kask ve yeleğin atılmasını biliyor.</summary>
        public bool ZirhAtilir;
        public MacGiris Giris = new MacGiris();
        /// <summary>Haritadaki kendi yerimiz. Süren maça katılınca ve dönüşte yükseklik de doğrudur; bekleme alanında y = 0'dır, giriş <see cref="Giris"/> ile yapılır.</summary>
        public Vector3 Yerim;
        public MacDegisen Kapilar, Camlar;
        public List<MacKisi> Kisiler = new List<MacKisi>();
        /// <summary>Arkadaşını izliyorsan onun numarası; oynuyorsan null.</summary>
        public string Izlenen;
        /// <summary>Çatışma başladıysa dolu.</summary>
        public SavasBilgisi Savas;
        public DonusBilgisi Donus;
        public bool Fpp => Mod.EndsWith("1", StringComparison.Ordinal);
        public bool Arena => Harita == "arena" || Harita == "ambar";

        internal static DonusBilgisi DonusCoz(JsonDeger m, long mi)
        {
            if (!m["konum"].Var) return null;
            var k = m["konum"];
            var st = m["st"];
            var b55 = m["ben55"];
            return new DonusBilgisi
            {
                GeriDonus = m["don"].Evet, Konum = MacCevir.Yer(k[0].Sayi(), k[1].Sayi(), k[2].Sayi()), Yon = MacCevir.Bakis(k[3].Sayi()), Yer = (MacYeri)Math.Max(0, Math.Min(3, m["durum"].Tam(3))), Arac = m["bin"].Adet == 2 ? m["bin"][0].Tam() : -1,
                Koltuk = m["bin"][1].Tam(), Sag = m["al"].Evet, Yarali = m["dn"].Evet, Kaldirildi = m["kal"].Evet, Canta = m["cnt"].Kopya() as Dictionary<string, object>, Oldurme = st[0].Tam(), KafadanOldurme = st[1].Tam(), Hasar = st[2].Sayi(),
                Rehin = st[3].Tam(), Kurtarma = st[4].Tam(), Olenler = m["olu"].Tamlar(), AlinanEsyalar = m["alinan"].Metinler(), Yerdekiler = m["dusen"].Liste(MacEsyasi.Coz), Sandiklar = m["sandik"].Liste(s => MacSandigi.Coz(s, mi)),
                KalanCan = b55["n"].Tam(-1), Revirde = b55["rv"].Evet, Ucak = KisiselUcak.Coz(b55["uc"])
            };
        }

        internal static MacBaslangic Coz(JsonDeger m)
        {
            long mi = m["mi"].Uzun();
            var go = m["go"];
            var o = new MacBaslangic
            {
                MacNo = mi, Harita = m["hr"].Metin(), Mod = m["mod"].Metin(), Faz = m["faz"].Metin(), TakimBoyu = m["boy"].Tam(4), Ben = m["ben"].Tam(), Takim = m["tk"].Tam(), TakimNo = m["no"].Tam(1), Tohum = unchecked((uint)m["tohum"].Uzun()),
                BeklemeSn = m["bek"].Sayi(40), Baslangic = m["t0"].Sayi(), SunucuSaati = m["sn"].Sayi(), YerdeDogma = m["yd"].Evet, HavadaKatildi = m["hv"].Evet, Isik = m["isk"].Tam(1), ZirhAtilir = m["zat"].Evet, Yerim = MacCevir.Yer(m["yer"][0].Sayi(), 0, m["yer"][1].Sayi()),
                Kapilar = MacDegisen.Coz(m["kp"]), Camlar = MacDegisen.Coz(m["cm"]), Izlenen = m["sey"].Metin(null),
                Giris = new MacGiris { UcusHizi = m["hr"].Esit("ada") || m["hr"].Esit("canakkale") ? 92 : 58, BeklemeYeri = MacCevir.Yer(go), Yol = go["r"].Sayilar(), UcakKarti = go["uk"].Kopya() as Dictionary<string, object>, Boya = go["ds"].Tam(-1), Ham = JsonBelge.Coz("{\"ds\":" + go["ds"].Tam(-1) + "}").Kok }
            };
            foreach (var k in m["kisi"]) o.Kisiler.Add(MacKisi.Coz(k));
            if (m["arac"].Var) o.Savas = SavasBilgisi.Coz(m);
            o.Donus = DonusCoz(m, mi);
            if (o.Donus != null) o.Yerim = o.Donus.Konum; // 'yer' alanında yükseklik yoktur; 'konum' tamdır. y = 0 kalırsa oyuncu yamacın altında sayılır, bomba ona işlemez
            return o;
        }
    }
}
