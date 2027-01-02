using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using SonCephe.Map;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Kontrol ayarları; adları, varsayılanları ve sınırları web'dekiyle aynıdır (game.js settings, SENS_DEF, GYRO_DEF, ayarAl). Web'in kayıtlı ayar nesnesi (hesaptaki "ay.s") olduğu gibi okunur,
    /// yazılan nesneyi web de okur. Web'de herkeste sabit olan değerler (fovT 80, fovF 90, btnAlpha .9, joyOlu .08…) burada da sabittir.
    /// </summary>
    public sealed class KontrolAyari
    {
        public const double FovT = 75, FovF = 90, DugmeSaydam = .9, JoyOlu = .08;
        public readonly Hassasiyet hassas = new Hassasiyet(); public readonly HudDuzeni duzen = new HudDuzeni(), aracDuzen = new HudDuzeni(AracOge.Ogeler, "arac");
        /// <summary>gyroMode: kapali | nisan | her · aimMode, egMod: dokun | tut | karma · joyTur: sabit | serbest | kayan · startCam: tpp | fpp</summary>
        public string gyroMode = "kapali", aimMode = "dokun", egMod = "tut", joyTur = "serbest", startCam = "tpp";
        public bool leanAds = true, egKam = true, nisKam = true, tirman = true, gozB = true, dikiz = true, vibrate = true, aimAssist = true; public double tppUz = 1, fareHiz = 1, zoomX6 = 6, zoomX8 = 8, ts;

        static string Sec(object o, string eski, params string[] L) => o is string s && Array.IndexOf(L, s) >= 0 ? s : eski;
        static bool Sayi(object o, out double d) { d = 0; if (o is bool || o is string || !(o is IConvertible c)) return false; d = c.ToDouble(CultureInfo.InvariantCulture); return !double.IsNaN(d) && !double.IsInfinity(d); }

        public void Oku(string json) { Oku(SCJson.O(SCJson.Parse(json))); }
        /// <summary>Yalnız tanınan ve türü doğru alanlar alınır; ötekiler olduğu gibi kalır.</summary>
        public void Oku(Dictionary<string, object> s)
        {
            if (s == null) return; object A(string k) => s.TryGetValue(k, out var v) ? v : null; void B(string k, ref bool h) { if (A(k) is bool b) h = b; } void D(string k, ref double h, double a, double b) { if (Sayi(A(k), out double v)) h = HM.Kis(v, a, b); }
            B("leanAds", ref leanAds); B("egKam", ref egKam); B("nisKam", ref nisKam); B("tirman", ref tirman); B("gozB", ref gozB); B("dikiz", ref dikiz); B("vibrate", ref vibrate); B("aimAssist", ref aimAssist);
            D("vertMul", ref hassas.dikey, .2, 3); D("tppUz", ref tppUz, .7, 1.6); D("fareHiz", ref fareHiz, .1, 5); D("ts", ref ts, 0, 1e15);
            gyroMode = Sec(A("gyroMode"), gyroMode, "kapali", "nisan", "her"); aimMode = Sec(A("aimMode"), aimMode, "dokun", "tut", "karma"); joyTur = Sec(A("joyTur"), joyTur, "sabit", "serbest", "kayan"); startCam = Sec(A("startCam"), startCam, "tpp", "fpp");
            egMod = Sec(A("egMod"), leanAds ? "tut" : "dokun", "dokun", "tut", "karma"); // eski kayıt: eğilme biçimi dürbün ayarından çıkar (egModGec)
            if (SCJson.O(A("zoomS")) is Dictionary<string, object> z) { if (z.TryGetValue("x6", out var a) && Sayi(a, out double x)) zoomX6 = HM.Kis(x, 3, 6); if (z.TryGetValue("x8", out a) && Sayi(a, out x)) zoomX8 = HM.Kis(x, 4, 8); }
            if (SCJson.O(A("sx")) is Dictionary<string, object> S)
                for (int i = 0; i < 12; i++)
                {
                    if (!S.TryGetValue(AyarKodu.SX[i], out var v)) continue; if (i < 4) { if (Sayi(v, out double q)) hassas.sx[i, 0] = hassas.sx[i, 1] = q; }
                    else if (v is List<object> L && L.Count == 2 && Sayi(L[0], out double q0) && Sayi(L[1], out double q1)) { hassas.sx[i, 0] = q0; hassas.sx[i, 1] = q1; }
                }
            if (SCJson.O(A("gx")) is Dictionary<string, object> G) for (int i = 0; i < 10; i++) if (G.TryGetValue(AyarKodu.GX[i], out var v) && Sayi(v, out double q)) hassas.gx[i] = q;
            duzen.Oku(s); aracDuzen.Oku(s);
        }

        /// <summary>Web'in ayar nesnesindeki kontrol alanları.</summary>
        public string Yaz()
        {
            var b = new StringBuilder(1024); string N(double v) => v.ToString("R", CultureInfo.InvariantCulture); string T(bool v) => v ? "true" : "false";
            b.Append("{\"ts\":").Append(N(ts)).Append(",\"vertMul\":").Append(N(hassas.dikey)).Append(",\"gyroMode\":\"").Append(gyroMode).Append("\",\"aimMode\":\"").Append(aimMode).Append("\",\"egMod\":\"").Append(egMod).Append("\",\"joyTur\":\"").Append(joyTur).Append("\",\"startCam\":\"").Append(startCam);
            b.Append("\",\"leanAds\":").Append(T(leanAds)).Append(",\"egKam\":").Append(T(egKam)).Append(",\"nisKam\":").Append(T(nisKam)).Append(",\"tirman\":").Append(T(tirman)).Append(",\"gozB\":").Append(T(gozB)).Append(",\"dikiz\":").Append(T(dikiz)).Append(",\"vibrate\":").Append(T(vibrate)).Append(",\"aimAssist\":").Append(T(aimAssist));
            b.Append(",\"tppUz\":").Append(N(tppUz)).Append(",\"fareHiz\":").Append(N(fareHiz)).Append(",\"zoomS\":{\"x6\":").Append(N(zoomX6)).Append(",\"x8\":").Append(N(zoomX8)).Append("},\"sx\":{");
            for (int i = 0; i < 12; i++) { if (i > 0) b.Append(','); b.Append('"').Append(AyarKodu.SX[i]).Append("\":"); if (i < 4) b.Append(N(hassas.sx[i, 0])); else b.Append('[').Append(N(hassas.sx[i, 0])).Append(',').Append(N(hassas.sx[i, 1])).Append(']'); }
            b.Append("},\"gx\":{"); for (int i = 0; i < 10; i++) { if (i > 0) b.Append(','); b.Append('"').Append(AyarKodu.GX[i]).Append("\":").Append(N(hassas.gx[i])); } b.Append('}'); duzen.Yaz(b); if (aracDuzen.Dokunulmus) aracDuzen.Yaz(b); return b.Append('}').ToString();
        }

        /// <summary>SCH1 hassasiyet kodu (kod118.js). Geçersizse hiçbir şey değişmez.</summary>
        public bool HassasKoduYukle(string kod)
        {
            var h = AyarKodu.HassasOku(kod); if (h == null) return false; Array.Copy(h.sx, hassas.sx, h.sx.Length); Array.Copy(h.gx, hassas.gx, h.gx.Length); hassas.dikey = h.dikey; return true;
        }
        public string HassasKodu() => AyarKodu.HassasKodu(hassas);
    }

    /// <summary>
    /// Düğme düzeni ve düzenleyicisinin mantığı (game.js applyHud, edKayit, edTasi, edDeger, hudYaz, hudKurtar, yedekAl). Yerler en yakın kenardan px olarak saklanır: başka ekranda da parmağa aynı uzaklıkta kalır.
    /// </summary>
    public sealed class HudDuzeni
    {
        /// <summary>Kullanılan, en son kaydedilen, ondan önceki düzen (null: varsayılan) · sifir: oyuncu bilerek sıfırladı.</summary>
        public Dictionary<string, AyarKodu.Yer> kullanilan, son, onceki; public bool sifir;
        /// <summary>Düzenleyicideki taslak; KAYDET'e kadar kalıcı değildir.</summary>
        public Dictionary<string, AyarKodu.Yer> taslak; public string secili; Dictionary<string, AyarKodu.Yer> _geri;
        static readonly HashSet<string> _kal = new HashSet<string>(); static readonly Dictionary<string, HudOge> _oge = new Dictionary<string, HudOge>();
        static HudDuzeni() { foreach (var L in new[] { HudVeri.Ogeler, AracOge.Ogeler }) foreach (var o in L) { _oge[o.id] = o; if (o.gizlenmez) _kal.Add(o.id); } }
        readonly HudOge[] _L; readonly string _on;
        public HudDuzeni() : this(HudVeri.Ogeler, "hud") { }
        /// <summary>on: ayar kaydındaki alanların ön eki (hud: hudP, hudSon…; arac: aracP, aracSon…).</summary>
        public HudDuzeni(HudOge[] ogeler, string on) { _L = ogeler; _on = on; }
        public HudOge[] Ogeler => _L; public bool Dokunulmus => kullanilan != null || son != null || onceki != null || sifir;
        public static HudOge Oge(string id) => _oge.TryGetValue(id, out var o) ? o : null; public static ICollection<string> Kalanlar => _kal;

        public static void Kenar(double v, double L, out char k, out double d) { if (v < L * .36) { k = 'b'; d = v; } else if (v > L * .64) { k = 's'; d = L - v; } else { k = 'o'; d = v - L / 2; } }
        public static double KenarAc(char k, double d, double L) => HM.Kis(k == 'b' ? d : k == 's' ? L - d : L / 2 + d, 14, L - 14);

        /// <summary>Ögenin ekrandaki ortası (px, y aşağı), ölçeği, saydamlığı. Dönen: görünür mü (oyuncu gizlemedi).</summary>
        public bool YerBul(string id, double W, double H, out double x, out double y, out double s, out double a)
        {
            var L = taslak ?? kullanilan; if (L != null && L.TryGetValue(id, out var c)) { x = KenarAc(c.kx, c.x, W); y = KenarAc(c.ky, c.y, H); s = c.s; a = c.a; return !c.g || _kal.Contains(id); }
            var o = Oge(id); s = 1; a = KontrolAyari.DugmeSaydam; if (o == null) { x = y = 0; return false; }
            x = o.kx == 'b' ? o.x : o.kx == 's' ? W - o.x : W / 2 + o.x; y = o.ky == 'b' ? o.y : o.ky == 's' ? H - o.y : H / 2 + o.y; if (id == "bFire2") y = H - Math.Min(320, H - 58); if (id == "bKos") y = H - Math.Min(247, H - 110); return true;
        }

        /// <summary>Ögenin yerini oyuncu mu belirledi. Varsayılan yerler ekranın güvenli alanına (çentik, alt çubuk) göredir, elle konan yer ekranın kendisine.</summary>
        public bool Ozel(string id) { var L = taslak ?? kullanilan; return L != null && L.ContainsKey(id); }
        /// <summary>Bu noktadaki öge (px, y aşağı); üst üste gelirse ortası en yakın olan. gorunur: oyun şu an gösteriyor mu (null: hepsi).</summary>
        public string Vur(double px, double py, Kutu ekran, Kutu guvenli, Func<string, bool> gorunur)
        {
            string en = ""; double ed = 1;
            foreach (var o in _L)
            {
                if (o.id == "joy" && gorunur != null || gorunur != null && !gorunur(o.id)) continue; bool v = YerBul(o.id, ekran, guvenli, out double x, out double y, out double s, out _); if (!v && taslak == null) continue;
                double dx = Math.Abs(px - x) / (o.en * s / 2), dy = Math.Abs(py - y) / (o.boy * s / 2), u = o.en == o.boy ? HM.Boy(dx, dy) : Math.Max(dx, dy); if (u < ed) { ed = u; en = o.id; }
            }
            return en;
        }
        public struct Kutu { public double x, y, en, boy; public Kutu(double x, double y, double en, double boy) { this.x = x; this.y = y; this.en = en; this.boy = boy; } }
        /// <summary>Araçta ve gemide düğmelerin yerini değiştiren (MacHud): çizim de dokunuş da buradan geçer. Düzenleyicide sorulmaz.</summary>
        public delegate void KipYeri(string id, ref double x, ref double y, ref double s); public KipYeri kip;
        public bool YerBul(string id, Kutu ekran, Kutu guvenli, out double x, out double y, out double s, out double a) { bool v = YerBul_(id, ekran, guvenli, out x, out y, out s, out a); if (kip != null && taslak == null) kip(id, ref x, ref y, ref s); return v; }
        bool YerBul_(string id, Kutu ekran, Kutu guvenli, out double x, out double y, out double s, out double a)
        {
            if (Ozel(id)) return YerBul(id, ekran.en, ekran.boy, out x, out y, out s, out a); bool v = YerBul(id, guvenli.en, guvenli.boy, out x, out y, out s, out a); x += guvenli.x; y += guvenli.y;
            if (v && id == "bIsr" && kullanilan != null) { if (!ReferenceEquals(_bosL, kullanilan) || _bosE != ekran.en || _bosB != ekran.boy) { _bosL = kullanilan; _bosE = ekran.en; _bosB = ekran.boy; _bosVar = BosYer(id, ekran, guvenli, x, y, out _bosX, out _bosY); } x = _bosX; y = _bosY; return _bosVar || taslak != null; }
            return v;
        }
        Dictionary<string, AyarKodu.Yer> _bosL; double _bosE, _bosB, _bosX, _bosY; bool _bosVar;
        /// <summary>Sonradan eklenen düğme, düğmelerini kendi yerleştirmiş oyuncuda hiçbir düğmenin üstüne gelmez: varsayılan yerine en yakın boş yere konur, boş yer yoksa çıkmaz (düzenleyiciden konabilir).</summary>
        bool BosYer(string id, Kutu ekran, Kutu guvenli, double x0, double y0, out double bx, out double by)
        {
            var ben = Oge(id); double yar = ben.en / 2 + 4; var E = new List<Kutu> { new Kutu(0, 0, guvenli.x + 180, guvenli.y + 125), new Kutu(ekran.en / 2 - 110, ekran.boy / 2 - 90, 220, 180) }; // takım listesi, nişangâhın çevresi
            foreach (var o in _L) { if (o.id == id || o.id == "zmK" || o.id == "bDur" || o.id == "bChute") continue; if (!YerBul(o.id, ekran, guvenli, out double x, out double y, out double s, out _)) continue; double w = o.en * s, h = o.boy * s; E.Add(new Kutu(x - w / 2, y - h / 2, w, h)); }
            bool Bos(double x, double y) { if (x < guvenli.x + yar || y < guvenli.y + yar || x > guvenli.x + guvenli.en - yar || y > guvenli.y + guvenli.boy - yar) return false; foreach (var k in E) if (x + yar > k.x && x - yar < k.x + k.en && y + yar > k.y && y - yar < k.y + k.boy) return false; return true; }
            for (double r = 0; r <= 420; r += 10) for (int i = 0, n = r == 0 ? 1 : (int)(r * .63) + 4; i < n; i++) { double q = Math.PI * 2 * i / n; bx = x0 + Math.Cos(q) * r; by = y0 + Math.Sin(q) * r; if (Bos(bx, by)) return true; }
            bx = x0; by = y0; return false;
        }

        // ---- düzenleyici
        static Dictionary<string, AyarKodu.Yer> Kopya(Dictionary<string, AyarKodu.Yer> L) => L == null || L.Count == 0 ? null : new Dictionary<string, AyarKodu.Yer>(L);
        static bool Ayni(Dictionary<string, AyarKodu.Yer> a, Dictionary<string, AyarKodu.Yer> b)
        {
            int n = a == null ? 0 : a.Count; if (n != (b == null ? 0 : b.Count)) return false; if (n == 0) return true;
            foreach (var q in a) if (!b.TryGetValue(q.Key, out var v) || v.kx != q.Value.kx || v.ky != q.Value.ky || v.x != q.Value.x || v.y != q.Value.y || v.s != q.Value.s || v.a != q.Value.a || v.g != q.Value.g) return false; return true;
        }
        public void Ac() { taslak = Kopya(kullanilan) ?? new Dictionary<string, AyarKodu.Yer>(); secili = null; _geri = null; }
        public void Vazgec() { taslak = null; secili = null; _geri = null; }
        AyarKodu.Yer Kayit(string id, double W, double H)
        {
            if (taslak.TryGetValue(id, out var c)) return c; YerBul(id, W, H, out double x, out double y, out _, out double a); Kenar(x, W, out c.kx, out c.x); Kenar(y, H, out c.ky, out c.y); c.s = 1; c.a = a; return c;
        }
        public void Tasi(string id, double x, double y, double W, double H) { if (taslak == null || Oge(id) == null) return; var c = Kayit(id, W, H); Kenar(HM.Kis(x, 16, W - 16), W, out c.kx, out c.x); Kenar(HM.Kis(y, 16, H - 16), H, out c.ky, out c.y); taslak[id] = c; _geri = null; }
        static double Yuz(double v) => Math.Floor(v * 100 + .5) / 100;
        public void Boy(string id, double s, double W, double H) { if (taslak == null || Oge(id) == null) return; var c = Kayit(id, W, H); c.s = Yuz(HM.Kis(s, .5, 2)); taslak[id] = c; _geri = null; }
        public void Saydam(string id, double a, double W, double H) { if (taslak == null || Oge(id) == null) return; var c = Kayit(id, W, H); c.a = Yuz(HM.Kis(a, .15, 1)); taslak[id] = c; _geri = null; }
        /// <summary>Gizle/göster. Joystick, silah yuvaları, harita ve ayarlar gizlenemez.</summary>
        public bool Gizle(string id, double W, double H) { if (taslak == null || Oge(id) == null || _kal.Contains(id)) return false; var c = Kayit(id, W, H); c.g = !c.g; taslak[id] = c; _geri = null; return true; }
        /// <summary>SIFIRLA; hemen ardından ikinci basış eski düzeni geri getirir (true: geri geldi).</summary>
        public bool SifirlaYaDaGeriAl() { if (taslak == null) return false; if (_geri != null && taslak.Count == 0) { taslak = _geri; _geri = null; return true; } _geri = Kopya(taslak) ?? Kopya(son); taslak = new Dictionary<string, AyarKodu.Yer>(); secili = null; return false; }
        /// <summary>Taslaktan farklı en yeni kayıt (YEDEK).</summary>
        public bool YedekYukle() { if (taslak == null) return false; foreach (var L in new[] { kullanilan, son, onceki }) if (L != null && L.Count > 0 && !Ayni(L, taslak)) { taslak = Kopya(L); _geri = null; return true; } return false; }
        public bool KodYukle(string kod) { var L = AyarKodu.DugmeOku(kod, _kal); if (L == null) return false; if (taslak != null) { taslak = L; _geri = null; } else Koy(L); return true; }
        public string Kod() { var L = taslak ?? kullanilan; var S = new List<KeyValuePair<string, AyarKodu.Yer>>(); if (L != null) S.AddRange(L); return AyarKodu.DugmeKodu(S); }
        public void Kaydet() { if (taslak == null) return; Koy(taslak); Vazgec(); }
        /// <summary>hudYaz: kullanılan düzen değişirken eskisi yedeğe geçer.</summary>
        public void Koy(Dictionary<string, AyarKodu.Yer> L) { if (kullanilan != null && kullanilan.Count > 0 && !Ayni(kullanilan, L)) onceki = Kopya(kullanilan); kullanilan = Kopya(L); if (kullanilan != null) son = Kopya(kullanilan); sifir = kullanilan == null; }
        /// <summary>hudKurtar: düzen bilerek sıfırlanmadan kaybolduysa yedekten gelir.</summary>
        public bool Kurtar() { if (kullanilan != null) { if (son == null) son = Kopya(kullanilan); } else if (!sifir && son != null) { kullanilan = Kopya(son); return true; } return false; }

        // ---- web kaydı: hudP, hudSon, hudOnc, hudSf · {id:{x:["b",12],y:["s",40],s:1,a:.9,g:1}}
        static bool Kose(object o, out char k, out double d)
        {
            k = 'o'; d = 0; if (!(o is List<object> L) || L.Count < 2 || !(L[0] is string s) || s != "b" && s != "s" && s != "o" || L[1] is string || L[1] is bool || !(L[1] is IConvertible c)) return false; k = s[0]; d = c.ToDouble(CultureInfo.InvariantCulture); return !double.IsNaN(d) && !double.IsInfinity(d);
        }
        static double San(Dictionary<string, object> c, string k, double a, double b) { double v = c.TryGetValue(k, out var o) && o is IConvertible q && !(o is string) && !(o is bool) ? q.ToDouble(CultureInfo.InvariantCulture) : 0; return HM.Kis(v == 0 || double.IsNaN(v) ? 1 : v, a, b); }
        Dictionary<string, AyarKodu.Yer> Duz(object o)
        {
            var L = SCJson.O(o); if (L == null) return null; Dictionary<string, AyarKodu.Yer> S = null;
            foreach (var e in _L)
            {
                if (!L.TryGetValue(e.id, out var h) || !(SCJson.O(h) is Dictionary<string, object> c)) continue; var y = new AyarKodu.Yer(); if (!c.TryGetValue("x", out var qx) || !c.TryGetValue("y", out var qy) || !Kose(qx, out y.kx, out y.x) || !Kose(qy, out y.ky, out y.y)) continue;
                y.s = San(c, "s", .5, 2); y.a = San(c, "a", .15, 1); y.g = c.TryGetValue("g", out var g) && g != null && !(g is bool b && !b) && !(g is IConvertible i && !(g is string) && i.ToDouble(CultureInfo.InvariantCulture) == 0); (S ??= new Dictionary<string, AyarKodu.Yer>())[e.id] = y;
            }
            return S;
        }
        public void Oku(Dictionary<string, object> s)
        {
            if (s.TryGetValue(_on + "P", out var p)) kullanilan = Duz(p); if (s.TryGetValue(_on + "Son", out p)) son = Duz(p) ?? son; if (s.TryGetValue(_on + "Onc", out p)) onceki = Duz(p) ?? onceki; if (s.TryGetValue(_on + "Sf", out p)) sifir = p is bool b && b; Kurtar();
        }
        static void Yaz(StringBuilder b, string ad, Dictionary<string, AyarKodu.Yer> L)
        {
            b.Append(",\"").Append(ad).Append("\":"); if (L == null) { b.Append("null"); return; } b.Append('{'); bool ilk = true; string N(double v) => v.ToString("R", CultureInfo.InvariantCulture);
            foreach (var q in L) { if (!ilk) b.Append(','); ilk = false; var c = q.Value; b.Append('"').Append(q.Key).Append("\":{\"x\":[\"").Append(c.kx).Append("\",").Append(N(c.x)).Append("],\"y\":[\"").Append(c.ky).Append("\",").Append(N(c.y)).Append("],\"s\":").Append(N(c.s)).Append(",\"a\":").Append(N(c.a)); if (c.g) b.Append(",\"g\":1"); b.Append('}'); }
            b.Append('}');
        }
        public void Yaz(StringBuilder b) { Yaz(b, _on + "P", kullanilan); if (son != null) Yaz(b, _on + "Son", son); if (onceki != null) Yaz(b, _on + "Onc", onceki); b.Append(",\"").Append(_on).Append("Sf\":").Append(sifir ? "true" : "false"); }
    }
}
