using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using SonCephe.Web.Guncelleme;
using SonCephe.Web.Performans;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Yüklü harita. Yukle() veriyi (çarpışma, arazi, ganimet, araç, bölge adı) ve görüntüyü getirir; oyun kolları yalnız bu sınıfla konuşur.
    /// Noktalar Unity koordinatındadır (x web'in tersi); sunucu ağ iletisindeki web koordinatı WebKoordinat ile çevrilir.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HaritaDunyasi : MonoBehaviour
    {
        /// <summary>O anki harita; yoksa null.</summary>
        public static HaritaDunyasi Aktif { get; private set; }
        public static event Action<HaritaDunyasi> Acildi; public static event Action Kapandi;

        [Serializable] public struct Yer { public Vector3 nokta; /* derece, Unity */ public float yon; public string ad; public float yaricap; public string tur; }
        /// <summary>Silah masası (Ambar, Eğitim): model adı (w_M416…), konum, yön.</summary>
        public struct Masa { public string Silah; public Vector3 Nokta; public float Yon; }

        public HaritaBilgi Bilgi { get; private set; }
        public HaritaPaketi Veri { get; private set; }
        public HaritaCarpisma Carpisma { get; private set; }
        public HaritaIsik Isik { get; private set; }
        public CarpismaHavuzu Havuz { get; private set; }
        public HaritaKapilari Kapilar { get; private set; }
        public HaritaCamlari Camlar { get; private set; }
        public HaritaAkisi Akis { get; private set; }
        /// <summary>Daralan bölgenin duvarı: maç kolu Goster/Gizle ile yönetir.</summary>
        public BolgeDuvari Bolge { get; private set; }
        public HaritaMalzemeleri Malzemeler { get; private set; }

        /// <summary>İniş yerleri (botların ve otomatik inişin hedefleri), web verisindeki INIS.</summary>
        public Yer[] Inis { get; private set; } = Array.Empty<Yer>();
        /// <summary>Takımların doğma noktaları: [takım][sıra] (Ambar, Kum Kale); öbür haritalarda boş.</summary>
        public Vector3[][] Dogus { get; private set; } = Array.Empty<Vector3[]>();
        /// <summary>Ganimet noktaları (GAN; Çanakkale'de tünel içindekiler TGAN sonda).</summary>
        public Vector3[] Ganimet { get; private set; } = Array.Empty<Vector3>();
        /// <summary>Araç noktaları: ad = araç türü.</summary>
        public Yer[] Arac { get; private set; } = Array.Empty<Yer>();
        /// <summary>Bölge adları (YER / ETIKET).</summary>
        public Yer[] Bolgeler { get; private set; } = Array.Empty<Yer>();
        public Masa[] Masalar { get; private set; } = Array.Empty<Masa>();
        /// <summary>Atış hedefleri ve kuklalar (Eğitim), web verisindeki sırayla ham sayılar.</summary>
        public List<object> Hedefler => Veri.L("hedef");
        public List<object> Kuklalar => Veri.L("kukla");

        GameObject _govde; string _prefabAdres, _malzemeAdres; Transform _hedef; Cubemap _yansima; int _no; static int s_No;
        const string OrtamAdres = "Veri/ortam_oda";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Sifirla() { Aktif = null; s_No = 0; Acildi = null; Kapandi = null; }

        /// <summary>Haritayı yükler ("ambar", "arena", "egitim", "canakkale", "ada"). Yükleme sürerken yeni Yukle/Bosalt çağrılırsa eskisi yarıda bırakılır ve null döner. merkez: büyük haritada ilk hazırlanacak yer (Unity koordinatı).</summary>
        public static async Task<HaritaDunyasi> Yukle(string ad, IProgress<float> ilerleme = null, Vector3? merkez = null)
        {
            Bosalt(); int no = ++s_No; ilerleme?.Report(0f); await HaritaKatalog.Yukle(); var b = HaritaKatalog.Al(ad); if (b == null) { Debug.LogError("[SonCephe] harita yok: " + ad); return null; }
            string birim = "Harita_" + char.ToUpperInvariant(ad[0]) + ad.Substring(1); // IcerikTablosu.Haritalar
            if (!IcerikGuncelleyici.PaketHazir(birim) && !await IcerikGuncelleyici.PaketIndir(birim)) return null; if (no != s_No) return null;
            string va = "Veri/harita_" + ad; var t = await Icerik.Al<TextAsset>(va); if (t == null) return null; var ham = t.bytes; Icerik.Birak<TextAsset>(va); if (no != s_No) return null; ilerleme?.Report(.1f);
            var (p, c) = await Task.Run(() => { var q = new HaritaPaketi(ham); var w = new HaritaCarpisma(q); q.DizileriBirak(); return (q, w); }); ham = null; /* açılmış paket (20 MB) maç boyunca tutulmaz; Veri'de yalnız Bilgi kalır */ if (no != s_No) return null; ilerleme?.Report(.25f);
            var g = new GameObject("Harita_" + ad); var d = g.AddComponent<HaritaDunyasi>(); d._no = no; d.Bilgi = b; d.Veri = p; d.Carpisma = c; d.VeriOku(); Aktif = d;
            string ma = "Harita/malzemeler_" + (b.Buyuk ? ad : "ortak"); d.Malzemeler = await Icerik.Al<HaritaMalzemeleri>(ma); if (d.Malzemeler != null) d._malzemeAdres = ma; if (no != s_No) return null;
            double[] dagin = null; var oda = await Icerik.Al<TextAsset>(OrtamAdres); if (oda != null) { d._yansima = OrtamKubu.Kur(oda.bytes); if (!b.Buyuk) dagin = OrtamKubu.Dagin(oda.bytes); Icerik.Birak<TextAsset>(OrtamAdres); } if (no != s_No) return null; ilerleme?.Report(.35f);
            d.Isik = g.AddComponent<HaritaIsik>(); d.Isik.Kur(d, b, d.Malzemeler != null ? d.Malzemeler.Al("gok") : null, d._yansima, dagin);
            d.Havuz = g.AddComponent<CarpismaHavuzu>(); d.Havuz.Kur(d);
            if (b.Buyuk) { d.Akis = g.AddComponent<HaritaAkisi>(); if (!await d.Akis.Kur(d, merkez ?? (d.Inis.Length > 0 ? d.Inis[0].nokta : Vector3.zero), ilerleme) || no != s_No) return null; if (d.Malzemeler != null) { var gr = new Dictionary<VertexAttributeDescriptor[], List<Material>>(); foreach (var k in d.Malzemeler.malzemeler) { if (k == null) continue; var z = AgPaketi.Duzen(k.name); if (!gr.TryGetValue(z, out var l)) gr[z] = l = new List<Material>(); l.Add(k); } foreach (var e in gr) { await GolgelendiriciIsitma.Isit(e.Value.ToArray(), e.Key); if (no != s_No) return null; } } }
            else
            {
                string a = "Harita/" + ad; var pf = await Icerik.Al<GameObject>(a); if (no != s_No) { if (pf != null) Icerik.Birak<GameObject>(a); return null; } if (pf == null) { Bosalt(); return null; }
                await GolgelendiriciIsitma.Isit(new[] { pf }); if (no != s_No) { Icerik.Birak<GameObject>(a); return null; } // doku ve gölgelendiriciler yükleme ekranında ekran kartına gider
                d._prefabAdres = a; d._govde = Instantiate(pf, g.transform, false); d._govde.name = ad; Hazirla(d._govde);
            }
            d.Kapilar = g.AddComponent<HaritaKapilari>(); await d.Kapilar.Kur(d); if (no != s_No) return null;
            d.Camlar = g.AddComponent<HaritaCamlari>(); d.Camlar.Kur(d); d.Bolge = g.AddComponent<BolgeDuvari>(); d.Bolge.Kur(d);
            SesHavuzu.Engel = (a, b) => !d.Gorur(a, b); // arada duvar varsa ses boğuklaşır
            if (d.Akis != null) d.Akis.Basla(); ilerleme?.Report(1f); Acildi?.Invoke(d); return d;
        }

        /// <summary>Haritayı ve yüklenmekte olanı kaldırır; bellek Addressables'a geri verilir.</summary>
        public static void Bosalt()
        {
            s_No++; if (Aktif == null) return; var d = Aktif; Aktif = null; d.Birak(); if (d.gameObject != null) Destroy(d.gameObject); Kapandi?.Invoke();
        }

        void Birak()
        {
            SesHavuzu.Engel = null;
            if (Akis != null) Akis.Bosalt(); if (_govde != null) { Destroy(_govde); _govde = null; }
            if (_prefabAdres != null) { Icerik.Birak<GameObject>(_prefabAdres); _prefabAdres = null; } if (_malzemeAdres != null) { Icerik.Birak<HaritaMalzemeleri>(_malzemeAdres); _malzemeAdres = null; } if (_yansima != null) { Destroy(_yansima); _yansima = null; }
        }

        void OnDestroy() { if (Aktif == this) { Aktif = null; Birak(); Kapandi?.Invoke(); } }

        // haritanın kendi ağları ışık almaz/vermez ayarı prefabda gelir; burada yalnız duran çizim bayrakları tamamlanır
        static void Hazirla(GameObject g) { foreach (var r in g.GetComponentsInChildren<MeshRenderer>(true)) { r.lightProbeUsage = LightProbeUsage.Off; r.allowOcclusionWhenDynamic = false; } }

        void VeriOku()
        {
            var y = Veri.L("inis"); Inis = new Yer[y.Count]; for (int i = 0; i < y.Count; i++) { var q = HaritaPaketi.Dizi(y[i]); Inis[i] = new Yer { nokta = Yerde(q[0], q[1]), yon = q.Length > 2 ? WebKoordinat.Yon((float)q[2]) : 0f }; }
            y = Veri.L("dogus"); Dogus = new Vector3[y.Count][]; for (int i = 0; i < y.Count; i++) { var l = SCJson.L(y[i]); Dogus[i] = new Vector3[l.Count]; for (int j = 0; j < l.Count; j++) { var q = HaritaPaketi.Dizi(l[j]); Dogus[i][j] = Yerde(q[0], q[1]); } }
            var gn = new List<Vector3>(); foreach (var o in Veri.L("ganimet")) { var q = HaritaPaketi.Dizi(o); gn.Add(q.Length > 2 ? WebKoordinat.Nokta((float)q[0], (float)q[1], (float)q[2]) : Yerde(q[0], q[1])); } foreach (var o in Veri.L("TGAN")) { var q = HaritaPaketi.Dizi(o); gn.Add(WebKoordinat.Nokta((float)q[0], (float)q[1], (float)q[2])); } Ganimet = gn.ToArray();
            y = Veri.L("arac"); Arac = new Yer[y.Count]; for (int i = 0; i < y.Count; i++) { var l = SCJson.L(y[i]); Arac[i] = new Yer { ad = SCJson.S(l[0]), nokta = Yerde(HaritaPaketi.Sayi(l[1]), HaritaPaketi.Sayi(l[2])), yon = l.Count > 3 ? WebKoordinat.Yon(SCJson.F(l[3])) : 0f }; }
            y = Bilgi.Buyuk ? Veri.L("YER") : Veri.L("etiket"); Bolgeler = new Yer[y.Count]; for (int i = 0; i < y.Count; i++) { var l = SCJson.L(y[i]); Bolgeler[i] = new Yer { ad = SCJson.S(l[0]), nokta = Yerde(HaritaPaketi.Sayi(l[1]), HaritaPaketi.Sayi(l[2])), yaricap = l.Count > 3 ? SCJson.F(l[3]) : 0f, tur = l.Count > 4 ? SCJson.S(l[4]) : "" }; }
            y = Veri.L("masa"); Masalar = new Masa[y.Count]; for (int i = 0; i < y.Count; i++) { var l = SCJson.L(y[i]); Masalar[i] = new Masa { Silah = SCJson.S(l[0]), Nokta = WebKoordinat.Nokta(SCJson.F(l[1]), SCJson.F(l[2]), SCJson.F(l[3])), Yon = l.Count > 4 ? WebKoordinat.Yon(SCJson.F(l[4])) : 0f }; }
        }
        Vector3 Yerde(double x, double z) => WebKoordinat.Nokta((float)x, (float)Carpisma.Yer(x, z), (float)z);

        // ------------------------------------------------------------ sorgular (Unity koordinatı)
        /// <summary>Çevresi yüklü tutulacak nesne (oyuncu, izlenen kişi, uçak). Yakını tam ayrıntılı kalır, fizik kutuları çevresinde açılır.</summary>
        public Transform Hedef { get => _hedef; set { if (_hedef == value) return; if (_hedef != null) Havuz.Cikar(_hedef); _hedef = value; if (value != null) Havuz.Ekle(value, 24f); } }

        /// <summary>Ayağı p.y'de olanın bastığı yüzeyin yüksekliği (döşeme, rampa, arazi, siper tabanı).</summary>
        public float Zemin(Vector3 p) => (float)Carpisma.Zemin(-p.x, p.z, p.y);
        /// <summary>Üstten bakınca basılacak yer (iniş, eşya düşürme).</summary>
        public float Yukseklik(float x, float z) => (float)Carpisma.Yer(-x, z);
        public bool Suda(Vector3 p) => Carpisma.Suda(-p.x, p.z);
        /// <summary>Su yüzü; su yoksa -∞.</summary>
        public float SuYuksekligi(Vector3 p) => (float)Carpisma.SuYuksekligi(-p.x, p.z);
        public float Tavan(Vector3 p) => (float)Carpisma.Tavan(-p.x, p.z, p.y);

        public struct Vurus { public float Uzaklik; public Vector3 Nokta, Normal; public string Malzeme; public object Sahip; }
        /// <summary>Mermi, kamera ve görüş ışını: haritanın kendi verisinden (sunucuyla aynı sonuç). yon birim olmalı.</summary>
        public bool Isin(Vector3 p, Vector3 yon, float enCok, out Vurus v)
        {
            v = default; double t = Carpisma.Isin(-p.x, p.y, p.z, -yon.x, yon.y, yon.z, enCok); if (t >= enCok) return false;
            v.Uzaklik = (float)t; v.Nokta = p + yon * (float)t; v.Malzeme = "toprak"; int k = Carpisma.SonIsinKutu; var e = Carpisma.SonEk;
            if (e != null) { v.Sahip = e.Sahip; v.Malzeme = Ad(e.Mat); v.Normal = KutuNormal(v.Nokta, e.X0, e.X1, e.Z0, e.Z1, e.Y0, e.H); }
            else if (k >= 0) { int j = k * 6; var B = Carpisma.B; v.Malzeme = Ad(Carpisma.Mat[k]); v.Normal = KutuNormal(v.Nokta, B[j], B[j + 1], B[j + 2], B[j + 3], B[j + 4], B[j + 5]); }
            else v.Normal = YerNormali(v.Nokta);
            return true;
        }
        // çatı kiremidi: mermi izi, sekme ve adım sesi betonunkidir
        string Ad(int m) { if (m >= Carpisma.MalzemeAdlari.Length) return "beton"; string a = Carpisma.MalzemeAdlari[m]; return a == "kiremit" ? "beton" : a; }
        static Vector3 KutuNormal(Vector3 u, double x0, double x1, double z0, double z1, double y0, double h)
        {
            double x = -u.x, en = 1e9; var n = Vector3.up; void B(double f, Vector3 q) { f = Math.Abs(f); if (f < en) { en = f; n = q; } }
            B(x - x0, Vector3.right); B(x - x1, Vector3.left); B(u.z - z0, Vector3.back); B(u.z - z1, Vector3.forward); B(u.y - y0, Vector3.down); B(u.y - h, Vector3.up); return n;
        }
        Vector3 YerNormali(Vector3 p) { if (Carpisma.Arazi == null) return Vector3.up; var a = Carpisma.Arazi; const double e = .5; double x = -p.x, z = p.z; return new Vector3((float)(a.Yer(x + e, z) - a.Yer(x - e, z)), (float)(2 * e), (float)(a.Yer(x, z - e) - a.Yer(x, z + e))).normalized; }

        /// <summary>İki nokta birbirini görüyor mu (düşman işareti, bot görüşü).</summary>
        public bool Gorur(Vector3 a, Vector3 b) => Carpisma.Gorur(-a.x, a.y, a.z, -b.x, b.y, b.z);
        /// <summary>En yakın bölge adı (yarıçapının içindeyse); yoksa null.</summary>
        public string BolgeAdi(Vector3 p) { string ad = null; float en = float.MaxValue; for (int i = 0; i < Bolgeler.Length; i++) { var y = Bolgeler[i]; float u = Vector2.Distance(new Vector2(p.x, p.z), new Vector2(y.nokta.x, y.nokta.z)); if (u < Mathf.Max(20f, y.yaricap) && u < en) { en = u; ad = y.ad; } } return ad; }

        /// <summary>Mini harita dokusunun adresi ("Harita/mini_ambar"); doku bütün haritayı kaplar (eni Dunya, boyu 2 × YariZ), üst kenarı kuzeydir (-z).</summary>
        public string MiniHarita => "Harita/mini_" + Bilgi.Anahtar;
        /// <summary>Unity noktasının mini harita dokusundaki yeri (0..1; sol alt köşe 0,0).</summary>
        public Vector2 MiniHaritaUv(Vector3 p) => new Vector2(-p.x / Bilgi.Dunya + .5f, .5f - p.z / (Bilgi.YariZ * 2f));
    }
}
