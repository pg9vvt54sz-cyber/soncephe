using System;
using System.Collections.Generic;
using UnityEngine;
using static SonCephe.Map.SCJson;

namespace SonCephe.Map
{
    /// <summary>
    /// Tarayıcı oyunundaki şehrin (sehir.js) dökümünden Unity'ye koordinat dönüşümü.
    /// Kaynak three.js: sağ el, +X doğu, +Z GÜNEY, Y yukarı, rotation.y = yaw (Euler sırası YXZ).
    /// Unity: sol el, +X doğu, +Z KUZEY. Dünya dönüşümü Z aynasıdır: (x, y, z) → (x, y, −z).
    /// Kit/Tripo FBX'lerinin Unity yerel uzayı, aynı modelin web (glTF) yerel uzayının X aynasıdır
    /// (Blender (x,y,z) → glTF (x, z, −y), Unity FBX (−x, z, −y)); bu yüzden örnek dönüşü
    /// R_unity = Ml · Ry(π) · R_three · Ml olur (Ml: X aynası) — düz yaw için Unity yaw = 180° − yaw.
    /// Girilebilir binaların (Art/Map/Binalar) ön yüzü Unity'de +Z, web'de yaw 0 iken kapı −Z (kuzey):
    /// bina dönüşü R_unity = Mz · R_three · Mz, yani Unity yaw = −yaw.
    /// Buradaki bütün matematik yönetilen koddur (Unity motoru çağrısı yok): EditMode testleri motor dışında da koşar.
    /// </summary>
    public static class SehirDonusum
    {
        public const float SektorBoyu = 115f;
        const double Rad2Deg = 180.0 / Math.PI;

        public static Vector3 Konum(float x, float y, float z) => new Vector3(x, y, -z);

        static Quaternion Eksen(float ax, float ay, float az, double aci)
        {
            double h = aci * 0.5, s = Math.Sin(h);
            return new Quaternion((float)(ax * s), (float)(ay * s), (float)(az * s), (float)Math.Cos(h));
        }

        /// <summary>Hamilton çarpımı (a sonra uygulanır: sonuç = a ∘ b).</summary>
        public static Quaternion Carp(Quaternion a, Quaternion b) => new Quaternion(
            a.w * b.x + a.x * b.w + a.y * b.z - a.z * b.y,
            a.w * b.y - a.x * b.z + a.y * b.w + a.z * b.x,
            a.w * b.z + a.x * b.y - a.y * b.x + a.z * b.w,
            a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z);

        public static Vector3 Dondur(Quaternion q, Vector3 v)
        {
            // v' = v + 2w(u × v) + 2u × (u × v)
            float ux = q.x, uy = q.y, uz = q.z;
            float cx = uy * v.z - uz * v.y, cy = uz * v.x - ux * v.z, cz = ux * v.y - uy * v.x;
            float dx = uy * cz - uz * cy, dy = uz * cx - ux * cz, dz = ux * cy - uy * cx;
            return new Vector3(v.x + 2f * (q.w * cx + dx), v.y + 2f * (q.w * cy + dy), v.z + 2f * (q.w * cz + dz));
        }

        /// <summary>Kit/Tripo örneğinin Unity dönüşü. yaw, egimX, egimZ radyan (three.js Euler(egimX, yaw, egimZ, 'YXZ')).</summary>
        public static Quaternion OrnekDonus(float yaw, float egimX = 0f, float egimZ = 0f)
        {
            var q = Eksen(0, 1, 0, Math.PI + yaw);
            if (egimX != 0f) q = Carp(q, Eksen(1, 0, 0, egimX));
            if (egimZ != 0f) q = Carp(q, Eksen(0, 0, 1, egimZ));
            return new Quaternion(q.x, -q.y, -q.z, q.w);   // X aynasıyla eşlenik
        }

        /// <summary>Eğimsiz kit/Tripo örneğinin Unity yaw açısı (derece, −180..180].</summary>
        public static float OrnekYawDerece(float yaw) => Norm((float)(180.0 - yaw * Rad2Deg));

        /// <summary>Girilebilir binanın Unity yaw açısı (derece): kapı sokağa bakar.</summary>
        public static float BinaYawDerece(float yaw) => Norm((float)(-yaw * Rad2Deg));

        public static Quaternion BinaDonus(float yaw) => Eksen(0, 1, 0, -yaw);

        /// <summary>İleri ekseni web'de yerel +Z olan nesneler (araç noktaları): Unity yaw = 180° − yaw.</summary>
        public static Quaternion IleriZDonus(float yaw) => Eksen(0, 1, 0, Math.PI - yaw);

        public static float Norm(float derece)
        {
            derece %= 360f;
            if (derece > 180f) derece -= 360f;
            if (derece <= -180f) derece += 360f;
            return derece;
        }

        /// <summary>Örneğin Unity ölçeği: yatay ölçek × düşey ölçek × (web modeli ile Unity FBX'i arasındaki ölçü farkı).</summary>
        public static Vector3 OrnekOlcek(SehirOrnek o, float webOlcek = 1f) => new Vector3(o.olcek * webOlcek, o.olcekY * webOlcek, o.olcek * webOlcek);

        /// <summary>Modelin Unity yerel uzayındaki bir noktasının, verilen örnekteki Unity dünya konumu.</summary>
        public static Vector3 OrnekNokta(SehirOrnek o, Vector3 yerel, float webOlcek = 1f)
        {
            var s = OrnekOlcek(o, webOlcek);
            var p = Dondur(OrnekDonus(o.yaw, o.egimX, o.egimZ), new Vector3(yerel.x * s.x, yerel.y * s.y, yerel.z * s.z));
            return Konum(o.x, o.y, o.z) + p;
        }

        public static int SektorSayisi(float dunya, float boy = SektorBoyu) => Mathf.Max(1, (int)Math.Ceiling(dunya / boy - 1e-4));

        /// <summary>
        /// 115 m'lik sektör indisi; tarayıcıdaki parça anahtarıyla aynıdır: i = ⌊(x + dünya/2) / 115⌋ (batı→doğu),
        /// j = ⌊(z_three + dünya/2) / 115⌋ (kuzey→güney). Şehir dışındaki (çevre kuşağı) noktalar kenar sektöre alınır.
        /// </summary>
        public static Vector2Int Sektor(float x, float zThree, float dunya, float boy = SektorBoyu)
        {
            int n = SektorSayisi(dunya, boy);
            int i = (int)Math.Floor((x + dunya * 0.5f) / boy), j = (int)Math.Floor((zThree + dunya * 0.5f) / boy);
            return new Vector2Int(Mathf.Clamp(i, 0, n - 1), Mathf.Clamp(j, 0, n - 1));
        }

        /// <summary>Sektörün Unity dünya merkezi (y = 0).</summary>
        public static Vector3 SektorMerkezi(int i, int j, float dunya, float boy = SektorBoyu)
            => new Vector3((i + 0.5f) * boy - dunya * 0.5f, 0f, -((j + 0.5f) * boy - dunya * 0.5f));

        public static Color32 Renk(int rgb) => new Color32((byte)((rgb >> 16) & 255), (byte)((rgb >> 8) & 255), (byte)(rgb & 255), 255);
    }

    /// <summary>Eksen hizalı dikdörtgen, three.js koordinatlarında (x doğu, z güney).</summary>
    [Serializable]
    public struct SehirDortgen
    {
        public float x0, x1, z0, z1;
        public SehirDortgen(float x0, float x1, float z0, float z1) { this.x0 = x0; this.x1 = x1; this.z0 = z0; this.z1 = z1; }
        public float Gen => x1 - x0;
        public float Der => z1 - z0;
        public float MerkezX => (x0 + x1) * 0.5f;
        public float MerkezZ => (z0 + z1) * 0.5f;
        /// <summary>İki dikdörtgen arasındaki ayrıklık (m). Negatifse iç içe geçmişlerdir.</summary>
        public static float Aralik(SehirDortgen a, SehirDortgen b)
            => Mathf.Max(Mathf.Max(a.x0 - b.x1, b.x0 - a.x1), Mathf.Max(a.z0 - b.z1, b.z0 - a.z1));
        public bool Kesisir(SehirDortgen b) => Aralik(this, b) < 0f;
    }

    public class SehirYol { public SehirDortgen d; public string tur; public bool Ana => tur != "ara" && tur != "otopark"; }
    public struct SehirCizgi { public SehirDortgen d; public bool sari; }
    public struct SehirDuvar { public SehirDortgen d; public float h; }
    public struct SehirOzel { public string tur; public float x, z, yaw; }
    public struct SehirAtes { public float x, y, z, boy; }
    public struct SehirDuman { public float x, y, z, boy, yukseklik; }
    public struct SehirYanik { public float x, z, r, alfa; public bool pist; }
    public struct SehirLamba { public float x, y, z; public bool bozuk; }
    public struct SehirArac { public string ad; public float x, z, yaw; }
    public struct SehirEtiket { public string ad; public float x, z; }

    /// <summary>Zemin boyası: k = 0 toprak, 1 taş döşeme, 2 yanık. Daire (x, z, r) ya da dikdörtgen.</summary>
    public struct SehirBoya { public int k; public bool dikdortgen; public SehirDortgen d; public float x, z, r, g; }

    public struct SehirOrnek
    {
        public float x, y, z, yaw, olcek, egimX, egimZ, olcekY;
        public int renk;   // 0xRRGGBB
        public bool Renkli => (renk & 0xFFFFFF) != 0xFFFFFF;
    }

    public class SehirEv
    {
        public float x, z, w, d, yaw, damage;
        public string style;
        public int floors;
        /// <summary>Kapı kuzeye ya da güneye bakıyorsa cephe (w) X ekseni boyuncadır.</summary>
        public bool Yatay => Math.Abs(Math.Sin(yaw)) < 0.5;
        /// <summary>Verilen cephe genişliği ve derinlikle taban dikdörtgeni (three.js koordinatları).</summary>
        public SehirDortgen Taban(float gen, float der)
        {
            float hx = (Yatay ? gen : der) * 0.5f, hz = (Yatay ? der : gen) * 0.5f;
            return new SehirDortgen(x - hx, x + hx, z - hz, z + hz);
        }
        public SehirDortgen Parsel => Taban(w, d);
        /// <summary>Kapının baktığı yön (Unity dünya uzayı, birim vektör).</summary>
        public Vector3 KapiYonu => new Vector3(-(float)Math.Sin(yaw), 0f, (float)Math.Cos(yaw));
    }

    public class SehirModelBilgi { public string kit; public Vector3 boy; public string col; }

    /// <summary>sehir_duzeni.json içeriği.</summary>
    public class SehirVerisi
    {
        public int tohum;
        public float dunya;
        public float[] anaX, anaZ, genX, genZ;
        public string[][] plan;
        public readonly Dictionary<string, string> bolgeAdi = new Dictionary<string, string>();
        public readonly List<SehirEtiket> etiketler = new List<SehirEtiket>();
        public readonly List<SehirYol> yollar = new List<SehirYol>();
        public readonly List<SehirCizgi> cizgiler = new List<SehirCizgi>();
        public readonly List<SehirDortgen> kaldirimlar = new List<SehirDortgen>();
        public readonly List<SehirEv> evler = new List<SehirEv>();
        public readonly List<SehirDuvar> duvarlar = new List<SehirDuvar>();
        public readonly List<SehirOzel> ozel = new List<SehirOzel>();
        public readonly Dictionary<string, List<SehirOrnek>> ornek = new Dictionary<string, List<SehirOrnek>>();
        public readonly Dictionary<string, SehirModelBilgi> model = new Dictionary<string, SehirModelBilgi>();
        public readonly List<SehirAtes> ates = new List<SehirAtes>();
        public readonly List<SehirDuman> duman = new List<SehirDuman>();
        public readonly List<SehirYanik> yanik = new List<SehirYanik>();
        public readonly List<SehirBoya> boya = new List<SehirBoya>();
        public readonly List<SehirLamba> lamba = new List<SehirLamba>();
        public readonly List<SehirArac> arac = new List<SehirArac>();
        public readonly List<Vector3> park = new List<Vector3>();   // x, z, yarıçap (three.js)

        public int OrnekSayisi { get { int n = 0; foreach (var l in ornek.Values) n += l.Count; return n; } }

        static float[] Dizi(object o) { var l = L(o); var a = new float[l.Count]; for (int i = 0; i < a.Length; i++) a[i] = F(l[i]); return a; }
        static SehirDortgen Dort(List<object> l, int i = 0) => new SehirDortgen(F(l[i]), F(l[i + 1]), F(l[i + 2]), F(l[i + 3]));

        public static SehirVerisi Coz(string json)
        {
            var d = O(Parse(json));
            if (d == null) throw new FormatException("sehir_duzeni.json bir nesne değil");
            var v = new SehirVerisi
            {
                tohum = I(Get(d, "tohum")), dunya = F(Get(d, "dunya"), 920f),
                anaX = Dizi(Get(d, "anaX")), anaZ = Dizi(Get(d, "anaZ")), genX = Dizi(Get(d, "genX")), genZ = Dizi(Get(d, "genZ")),
            };
            var pl = L(Get(d, "plan"));
            v.plan = new string[pl.Count][];
            for (int j = 0; j < pl.Count; j++) { var r = L(pl[j]); v.plan[j] = new string[r.Count]; for (int i = 0; i < r.Count; i++) v.plan[j][i] = S(r[i]); }
            var bo = O(Get(d, "bolge"));
            if (bo != null) foreach (var kv in bo) { var l = L(kv.Value); v.bolgeAdi[kv.Key] = l.Count > 0 ? S(l[0]) : kv.Key; }
            foreach (var o in L(Get(d, "etiket"))) { var l = L(o); v.etiketler.Add(new SehirEtiket { ad = S(l[0]), x = F(l[1]), z = F(l[2]) }); }
            foreach (var o in L(Get(d, "yollar"))) { var l = L(o); v.yollar.Add(new SehirYol { d = Dort(l), tur = l.Count > 4 ? S(l[4]) : "ara" }); }
            foreach (var o in L(Get(d, "cizgi"))) { var l = L(o); v.cizgiler.Add(new SehirCizgi { d = Dort(l), sari = l.Count > 4 && F(l[4]) != 0f }); }
            foreach (var o in L(Get(d, "kaldirim"))) v.kaldirimlar.Add(Dort(L(o)));
            foreach (var o in L(Get(d, "evler")))
            {
                var e = O(o);
                v.evler.Add(new SehirEv
                {
                    x = F(Get(e, "x")), z = F(Get(e, "z")), w = F(Get(e, "w")), d = F(Get(e, "d")), yaw = F(Get(e, "yaw")),
                    damage = F(Get(e, "damage")), style = S(Get(e, "style"), "ev"), floors = I(Get(e, "floors"), 1),
                });
            }
            foreach (var o in L(Get(d, "duvar"))) { var l = L(o); v.duvarlar.Add(new SehirDuvar { d = Dort(l), h = l.Count > 4 ? F(l[4]) : 2.6f }); }
            foreach (var o in L(Get(d, "ozel"))) { var l = L(o); v.ozel.Add(new SehirOzel { tur = S(l[0]), x = F(l[1]), z = F(l[2]), yaw = l.Count > 3 ? F(l[3]) : 0f }); }
            var orn = O(Get(d, "ornek"));
            if (orn != null)
                foreach (var kv in orn)
                {
                    var list = new List<SehirOrnek>();
                    foreach (var o in L(kv.Value))
                    {
                        var l = L(o);
                        float s = l.Count > 4 ? F(l[4], 1f) : 1f;
                        list.Add(new SehirOrnek
                        {
                            x = F(l[0]), y = F(l[1]), z = F(l[2]), yaw = l.Count > 3 ? F(l[3]) : 0f, olcek = s,
                            renk = l.Count > 5 ? Convert.ToInt32(l[5], System.Globalization.CultureInfo.InvariantCulture) : 0xFFFFFF,
                            egimX = l.Count > 6 ? F(l[6]) : 0f, egimZ = l.Count > 7 ? F(l[7]) : 0f, olcekY = l.Count > 8 ? F(l[8], s) : s,
                        });
                    }
                    v.ornek[kv.Key] = list;
                }
            var mo = O(Get(d, "model"));
            if (mo != null)
                foreach (var kv in mo)
                {
                    var m = O(kv.Value); var b = L(Get(m, "boy"));
                    v.model[kv.Key] = new SehirModelBilgi { kit = S(Get(m, "kit")), col = S(Get(m, "col"), "none"), boy = b.Count >= 3 ? new Vector3(F(b[0]), F(b[1]), F(b[2])) : Vector3.zero };
                }
            foreach (var o in L(Get(d, "ates"))) { var l = L(o); v.ates.Add(new SehirAtes { x = F(l[0]), y = F(l[1]), z = F(l[2]), boy = l.Count > 3 ? F(l[3]) : 1.6f }); }
            foreach (var o in L(Get(d, "duman"))) { var l = L(o); v.duman.Add(new SehirDuman { x = F(l[0]), y = F(l[1]), z = F(l[2]), boy = l.Count > 3 ? F(l[3]) : 3f, yukseklik = l.Count > 4 ? F(l[4]) : 34f }); }
            foreach (var o in L(Get(d, "yanik"))) { var l = L(o); v.yanik.Add(new SehirYanik { x = F(l[0]), z = F(l[1]), r = l.Count > 2 ? F(l[2]) : 12f, alfa = l.Count > 3 ? F(l[3]) : 0.85f, pist = l.Count > 4 && F(l[4]) != 0f }); }
            foreach (var o in L(Get(d, "boya")))
            {
                var l = L(o);
                if (l.Count >= 7) v.boya.Add(new SehirBoya { k = I(l[0]), dikdortgen = true, d = Dort(l, 1), g = F(l[5]) });
                else v.boya.Add(new SehirBoya { k = I(l[0]), x = F(l[1]), z = F(l[2]), r = F(l[3]), g = l.Count > 4 ? F(l[4]) : 1f });
            }
            foreach (var o in L(Get(d, "lamba"))) { var l = L(o); v.lamba.Add(new SehirLamba { x = F(l[0]), y = F(l[1]), z = F(l[2]), bozuk = l.Count > 3 && F(l[3]) != 0f }); }
            foreach (var o in L(Get(d, "arac"))) { var l = L(o); v.arac.Add(new SehirArac { ad = S(l[0]), x = F(l[1]), z = F(l[2]), yaw = l.Count > 3 ? F(l[3]) : 0f }); }
            foreach (var o in L(Get(d, "park"))) { var l = L(o); v.park.Add(new Vector3(F(l[0]), F(l[1]), l.Count > 2 ? F(l[2]) : 0f)); }
            return v;
        }
    }

    // ------------------------------------------------------------------ kit kaydı (_kitler.json)
    public class SehirKitKaydi
    {
        public string ad, klasor, mat, baseColor, normal, ms;
        public bool alfa, ciftYuzlu, prosedurel;
        public float alfaEsik = 0.5f;
    }

    public class SehirModelKaydi
    {
        public string ad, kit, tur, fbx, mat, col, colAg;
        public Vector3 sinirMin, sinirMax;
        public string[] lod = new string[0];
        public float webOlcek = 1f;
        public int gor = 1, atlasSira;
        public bool isikVar, kapsulVar;
        public Vector3 isikPos, kapsulMerkez;
        public float isikMenzil = 16f, isikSiddet = 1f, kapsulR = 0.25f, kapsulH = 2f;
        public Vector3 Boy => sinirMax - sinirMin;
    }

    public class SehirKitKayitlari
    {
        public readonly Dictionary<string, SehirKitKaydi> kitler = new Dictionary<string, SehirKitKaydi>();
        public readonly Dictionary<string, SehirModelKaydi> modeller = new Dictionary<string, SehirModelKaydi>();

        public static SehirKitKayitlari Coz(string json)
        {
            var d = O(Parse(json));
            var r = new SehirKitKayitlari();
            var ks = O(Get(d, "kitler"));
            if (ks != null)
                foreach (var kv in ks)
                {
                    var k = O(kv.Value);
                    r.kitler[kv.Key] = new SehirKitKaydi
                    {
                        ad = kv.Key, klasor = S(Get(k, "klasor"), null), mat = S(Get(k, "mat")), alfa = B(Get(k, "alfa")), alfaEsik = F(Get(k, "alfa_esik"), 0.5f),
                        ciftYuzlu = B(Get(k, "cift_yuzlu")), prosedurel = B(Get(k, "prosedurel")),
                        baseColor = S(Get(k, "baseColor"), null), normal = S(Get(k, "normal"), null), ms = S(Get(k, "ms"), null),
                    };
                }
            var ms = O(Get(d, "modeller"));
            if (ms != null)
                foreach (var kv in ms)
                {
                    var m = O(kv.Value);
                    var e = new SehirModelKaydi
                    {
                        ad = kv.Key, kit = S(Get(m, "kit")), tur = S(Get(m, "tur"), "kit"), fbx = S(Get(m, "fbx"), null), mat = S(Get(m, "mat"), null),
                        col = S(Get(m, "col"), "none"), colAg = S(Get(m, "col_ag"), null), webOlcek = F(Get(m, "web_olcek"), 1f), gor = I(Get(m, "gor"), 1),
                        atlasSira = I(Get(m, "atlas_sira")),
                    };
                    var sn = L(Get(m, "sinir"));
                    if (sn.Count == 2) { e.sinirMin = V3(sn[0]); e.sinirMax = V3(sn[1]); }
                    var lods = L(Get(m, "lod")); e.lod = new string[lods.Count];
                    for (int i = 0; i < lods.Count; i++) e.lod[i] = S(lods[i]);
                    var isik = O(Get(m, "isik"));
                    if (isik != null) { e.isikVar = true; e.isikPos = V3(Get(isik, "pos")); e.isikMenzil = F(Get(isik, "menzil"), 16f); e.isikSiddet = F(Get(isik, "siddet"), 1f); }
                    var kap = O(Get(m, "kapsul"));
                    if (kap != null) { e.kapsulVar = true; e.kapsulR = F(Get(kap, "r"), 0.25f); e.kapsulH = F(Get(kap, "h"), 2f); e.kapsulMerkez = V3(Get(kap, "merkez")); }
                    r.modeller[kv.Key] = e;
                }
            return r;
        }
    }

    // ------------------------------------------------------------------ evler → girilebilir bina varlıkları
    public class SehirBinaTanimi { public string ad, cat; public float W, D; public int kat; }

    public struct SehirEvSecimi
    {
        public string bina;
        public float sx, sz;          // cephe (yerel X) ve derinlik (yerel Z) ölçeği
        public bool sigdi;            // ±%15 ölçekle parsele (izinli taşma payı içinde) sığdı
        public bool turUydu, katUydu;
        public bool olcekSinirda;     // gereken ölçek ±%15 dışındaydı, sınıra kırpıldı
        public float tasma;           // kenar başına parsel dışına taşma (m; negatif = içeride)
        public float gen, der;        // ölçeklenmiş taban
    }

    /// <summary>
    /// Web şehrindeki prosedürel evlerin (ev/apartman/dükkân, kat, w×d) yerine eldeki girilebilir binalardan en uygununu seçer.
    /// Ölçek cephe ve derinlikte ayrı ayrı en çok ±%15; yükseklik ölçeklenmez. Parsel dışına taşma, komşu parsele ve yola
    /// olan boşluğa göre sınırlanır (çakışma olmaz). Sığan aday yoksa en az taşan seçilir ve sayılır.
    /// </summary>
    public static class SehirEvEsleme
    {
        public const float OlcekPay = 0.15f;
        public const float EnCokTasma = 0.5f;

        public static bool TurUyar(string style, string cat)
        {
            switch (style)
            {
                case "ev": return cat == "ev";
                case "apartman": return cat == "apartman" || cat == "apartman_dukkan";
                case "dukkan": return cat == "dukkanlar" || cat == "apartman_dukkan";
            }
            return false;
        }

        public static bool AdayMi(string cat) => cat == "ev" || cat == "apartman" || cat == "apartman_dukkan" || cat == "dukkanlar";

        /// <summary>_binalar.json içinden ev yerine konabilecek binalar (dosyadaki sırayla).</summary>
        public static List<SehirBinaTanimi> Adaylar(string binalarJson)
        {
            var list = new List<SehirBinaTanimi>();
            var d = O(Parse(binalarJson));
            foreach (var kv in d)
            {
                var b = O(kv.Value); string cat = S(Get(b, "cat"));
                if (!AdayMi(cat)) continue;
                list.Add(new SehirBinaTanimi { ad = kv.Key, cat = cat, W = F(Get(b, "W")), D = F(Get(b, "D")), kat = I(Get(b, "floors"), 1) });
            }
            return list;
        }

        /// <summary>Her evin kenar başına izinli taşması: komşu parsele boşluğun yarısı ve yola boşluk (5 cm pay), en çok 0,5 m.</summary>
        public static float[] IzinliTasma(SehirVerisi v)
        {
            int n = v.evler.Count;
            var r = new SehirDortgen[n];
            for (int i = 0; i < n; i++) r[i] = v.evler[i].Parsel;
            var izin = new float[n];
            for (int i = 0; i < n; i++)
            {
                float g = EnCokTasma;
                for (int j = 0; j < n; j++) if (j != i) g = Mathf.Min(g, SehirDortgen.Aralik(r[i], r[j]) * 0.5f - 0.05f);
                foreach (var y in v.yollar) g = Mathf.Min(g, SehirDortgen.Aralik(r[i], y.d) - 0.05f);
                izin[i] = Mathf.Max(0f, g);
            }
            return izin;
        }

        public static SehirEvSecimi Sec(SehirEv ev, int sira, IList<SehirBinaTanimi> binalar, float izinliTasma)
        {
            var best = default(SehirEvSecimi); double bestCost = double.MaxValue;
            for (int n = 0; n < binalar.Count; n++)
            {
                var b = binalar[n];
                float sx = Mathf.Clamp(ev.w / b.W, 1f - OlcekPay, 1f + OlcekPay), sz = Mathf.Clamp(ev.d / b.D, 1f - OlcekPay, 1f + OlcekPay);
                float t = Mathf.Max((b.W * sx - ev.w) * 0.5f, (b.D * sz - ev.d) * 0.5f);
                bool fits = t <= izinliTasma + 1e-4f, tur = TurUyar(ev.style, b.cat);
                double cost = (fits ? 0.0 : 1000.0 + 100.0 * t) + (tur ? 0.0 : 100.0) + 40.0 * Math.Abs(b.kat - ev.floors)
                              + Math.Abs(Math.Log(ev.w / (b.W * sx))) + Math.Abs(Math.Log(ev.d / (b.D * sz))) + 0.2 * ((sira + n) % 2);
                if (cost >= bestCost) continue;
                bestCost = cost;
                best = new SehirEvSecimi
                {
                    bina = b.ad, sx = sx, sz = sz, sigdi = fits, turUydu = tur, katUydu = b.kat == ev.floors, tasma = t, gen = b.W * sx, der = b.D * sz,
                    olcekSinirda = Math.Abs(ev.w / b.W - sx) > 1e-4f || Math.Abs(ev.d / b.D - sz) > 1e-4f,
                };
            }
            return best;
        }

        public static SehirEvSecimi[] HepsiniSec(SehirVerisi v, IList<SehirBinaTanimi> binalar)
        {
            var izin = IzinliTasma(v);
            var s = new SehirEvSecimi[v.evler.Count];
            for (int i = 0; i < s.Length; i++) s[i] = Sec(v.evler[i], i, binalar, izin[i]);
            return s;
        }
    }

    // ------------------------------------------------------------------ zemin boyası → splat
    /// <summary>
    /// Zemin splat'i: tarayıcıdaki zeminKur() ile aynı boyama (R toprak, G taş döşeme, B yanık; toplamalı).
    /// Kanal değerleri 0..1; dizi [satır (Unity +Z yönünde), sütun (+X), kanal].
    /// </summary>
    public static class SehirZemin
    {
        /// <summary>Zemin kenarı (m): dünya + 400 (tarayıcıdaki ile aynı).</summary>
        public static float Kenar(SehirVerisi v) => v.dunya + 400f;

        /// <summary>sehir.js tohumla(): mulberry32.</summary>
        public static Func<double> Tohumla(uint s)
        {
            uint a = s;
            return () =>
            {
                unchecked
                {
                    a += 0x6D2B79F5u;
                    uint t = (a ^ (a >> 15)) * (1u | a);
                    t = (t + ((t ^ (t >> 7)) * (61u | t))) ^ t;
                    return (t ^ (t >> 14)) / 4294967296.0;
                }
            };
        }

        public static float[,,] Splat(SehirVerisi v, int n)
        {
            float G = Kenar(v), px = G / n;
            var a = new float[n, n, 3];
            // (ix, iz3): sütun ve three.js z yönünde satır → Unity satırı n-1-iz3
            void Ekle(int k, int ix, int iz3, float g)
            {
                if (ix < 0 || iz3 < 0 || ix >= n || iz3 >= n || g <= 0f) return;
                int row = n - 1 - iz3;
                a[row, ix, k] = Mathf.Min(1f, a[row, ix, k] + g);
            }
            int Hucre(float w) => (int)Math.Floor((w + G * 0.5f) / px);
            float Merkez(int i) => (i + 0.5f) * px - G * 0.5f;

            // rastgele toprak lekeleri (tuval 512 px üzerinde tanımlı; tohum 77)
            var rr = Tohumla(77);
            const float tuval = 512f;
            for (int i = 0; i < 420; i++)
            {
                float alfa = (float)(0.1 + rr() * 0.3);
                float cx = (float)(rr() * tuval) / tuval * G - G * 0.5f, cz = (float)(rr() * tuval) / tuval * G - G * 0.5f;
                float r = (float)(2 + rr() * 9) / tuval * G;
                for (int iz = Hucre(cz - r); iz <= Hucre(cz + r); iz++)
                    for (int ix = Hucre(cx - r); ix <= Hucre(cx + r); ix++)
                    {
                        float dx = Merkez(ix) - cx, dz = Merkez(iz) - cz, dd = Mathf.Sqrt(dx * dx + dz * dz);
                        Ekle(0, ix, iz, alfa * Mathf.Clamp01((r - dd) / px + 0.5f));
                    }
            }
            foreach (var b in v.boya)
            {
                int k = Mathf.Clamp(b.k, 0, 2);
                if (b.dikdortgen)
                {
                    for (int iz = Hucre(b.d.z0); iz <= Hucre(b.d.z1); iz++)
                        for (int ix = Hucre(b.d.x0); ix <= Hucre(b.d.x1); ix++)
                        {
                            // kenar pikselleri kapsama oranıyla
                            float kx = Mathf.Clamp01((Mathf.Min(b.d.x1, Merkez(ix) + px * 0.5f) - Mathf.Max(b.d.x0, Merkez(ix) - px * 0.5f)) / px);
                            float kz = Mathf.Clamp01((Mathf.Min(b.d.z1, Merkez(iz) + px * 0.5f) - Mathf.Max(b.d.z0, Merkez(iz) - px * 0.5f)) / px);
                            Ekle(k, ix, iz, b.g * kx * kz);
                        }
                }
                else
                {
                    float r = Mathf.Max(1.2f * G / tuval, b.r), r0 = r * 0.35f;
                    for (int iz = Hucre(b.z - r); iz <= Hucre(b.z + r); iz++)
                        for (int ix = Hucre(b.x - r); ix <= Hucre(b.x + r); ix++)
                        {
                            float dx = Merkez(ix) - b.x, dz = Merkez(iz) - b.z, dd = Mathf.Sqrt(dx * dx + dz * dz);
                            Ekle(k, ix, iz, b.g * Mathf.Clamp01((r - dd) / (r - r0)));
                        }
                }
            }
            return a;
        }

        /// <summary>
        /// Splat kanallarından arazi katmanı ağırlıkları [çim, toprak, taş, yanık] (toplam 1); tarayıcıdaki gölgelendiricinin
        /// sıralı karışımı: çim → toprak (R) → taş (G) → yanık (B, en çok 0,82).
        /// </summary>
        public static void Agirliklar(float r, float g, float b, out float cim, out float toprak, out float tas, out float yanik)
        {
            yanik = Mathf.Clamp(b * 0.75f, 0f, 0.82f);
            tas = Mathf.Clamp01(g) * (1f - yanik);
            toprak = Mathf.Clamp01(r) * (1f - Mathf.Clamp01(g)) * (1f - yanik);
            cim = Mathf.Max(0f, 1f - yanik - tas - toprak);
        }
    }
}
