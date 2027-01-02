using System;
using System.Collections.Generic;

namespace SonCephe.Web.Hareket
{
    /// <summary>Joystiğin çalışma biçimi: Yaya analog çubuk (cubuk104.js), Hava doğrusal çubuk (serbest düşüş, paraşüt, araç koltuğu), Kapali düzenleyici ve menü.</summary>
    public enum CubukKipi { Kapali, Yaya, Hava }

    /// <summary>
    /// Çoklu dokunma (web/dokunma.js, dokun.js avucKur, cubuk104.js, game.js bindTouch). Ekranı bilmez: parmakların yerini (CSS px) ve değdiği ögenin kimliğini alır.
    /// Her parmak kendi düğmesini tutar; joystick, ateş, nişan ve bakış aynı anda çalışır. Düğmedeki parmak 12 px kayınca kamerayı da çevirir. Kaybolan parmak Canli ile kapanır.
    /// Öge kimlikleri web'dekilerle aynıdır: "" boş alan, "#" pencere ya da liste (oyun görmez), "kilit" otomatik koşu simgesi, "bFire", "s1"…
    /// </summary>
    public sealed class DokunmaMotoru
    {
        public const double Genis = 40, Avuc = 62, Kayma = 12, HavaYaricap = .39;
        enum Rol { Yok, Cubuk, Bakis, Dugme }
        sealed class Parmak { public int id; public string hedef, tut; public Rol rol; public double x, y, bx, by, cap, avucEsik; public bool cubukta, avuc; }

        readonly List<Parmak> P = new List<Parmak>(8); readonly Stack<Parmak> _bos = new Stack<Parmak>(); Parmak J; CubukKipi _kip = CubukKipi.Kapali;
        public readonly CubukMotoru cubuk = new CubukMotoru();
        /// <summary>Joystick dairesi (px, y aşağı): orta ve genişlik. Düzenleyicideki yer ve boy uygulanmış hâli.</summary>
        public double jx, jy, jw = 124;
        /// <summary>Tutulan çubuğun ortası ve yarıçapı (çizim için).</summary>
        public double cx, cy, R = 50;
        // ayarlar (KontrolAyari)
        public string tur = "serbest"; public double olu = .08; public bool nisanKamera = true, egilKamera = true;

        /// <summary>Basılı düğme (aynı işi yapanların ortak adı: iki ateş düğmesi "fire") ve bırakılması; ilk/son parmakta bir kez.</summary>
        public event Action<string> Bas, Birak;
        /// <summary>Dokunulan düğme: basar basmaz.</summary>
        public event Action<string> Dokun;
        /// <summary>Bakış: dx, dy (px, y aşağı) ve parmağın tuttuğu düğme ("" boş alan).</summary>
        public event Action<double, double, string> Bak;
        public event Action Titre;

        public bool CubukTutuk => J != null; public CubukKipi Kip => _kip;
        /// <summary>Web'in topuz yeri (−1…1; y aşağı).</summary>
        public double TopuzX => cubuk.kilit ? 0 : cubuk.ax; public double TopuzY => cubuk.kilit ? -1 : cubuk.ay;
        public int BakanParmak { get { int n = 0; for (int i = 0; i < P.Count; i++) if (P[i].rol == Rol.Bakis) n++; return n; } }

        static string Ortak(string h) => h == "bFire" || h == "bFire2" ? "fire" : h == "bAim" || h == "bLeanL" || h == "bLeanR" || h == "bGoz" || h == "bMic" || h == "bCrouch" || h == "bProne" || h == "bJump" || h.Length > 1 && h[0] == 'a' && h[1] >= 'A' && h[1] <= 'Z' || h == "hvYuk" || h == "hvAl" || h == "hvBom" || h == "bTar" ? h : null;
        /// <summary>Basılı tutulan düğmenin parmağı başka düğmenin üstüne kaydı mı diye sorulur (araç okları, arac.js sec).</summary>
        public bool ParmakYeri(string tutulan, int sira, out double x, out double y) { x = y = 0; for (int i = 0; i < P.Count; i++) if (P[i].tut == tutulan && sira-- == 0) { x = P[i].x; y = P[i].y; return true; } return false; }
        static bool DokunmaAninda(string h) => h != "bFire" && h != "bFire2" && h != "bAim" && h != "bLeanL" && h != "bLeanR" && h != "bGoz" && h != "bMic";
        public bool Basili(string ad) { for (int i = 0; i < P.Count; i++) if (P[i].tut == ad) return true; return false; }
        /// <summary>Düğmenin üstüne basmış parmak sürüyor mu (çizim: basılı hâl). İki ateş düğmesini ayırır.</summary>
        /// <summary>Çubuğa ve düğmelere değmeyen iki parmağın arası (px); iki parmak yoksa -1 (web/nisan15.js yakınlaştırma).</summary>
        public double IkiParmak() { Parmak a = null; for (int i = 0; i < P.Count; i++) { var p = P[i]; if (p.hedef != "" || p.cubukta || p.avuc) continue; if (a == null) a = p; else return Math.Sqrt((p.x - a.x) * (p.x - a.x) + (p.y - a.y) * (p.y - a.y)); } return -1; }
        public bool Dokunulan(string id) { for (int i = 0; i < P.Count; i++) if (P[i].hedef == id) return true; return false; }
        Parmak Bul(int id) { for (int i = 0; i < P.Count; i++) if (P[i].id == id) return P[i]; return null; }

        /// <summary>Araca binme, havaya çıkma, inme: çubuğu tutan parmak kalkmadan yeni çubuğa geçer (kıpırdayınca, merkez yerinde).</summary>
        public void KipYap(CubukKipi k) { if (k == _kip) return; _kip = k; CubukBirak(); if (k == CubukKipi.Kapali) Hepsi(); }

        void CubukBirak() { if (J != null) { J.rol = Rol.Yok; J = null; } cubuk.Sifirla(); }
        bool Yakin(double x, double y) => HM.Boy(x - jx, y - jy) < jw * CubukMotoru.TutmaOran;
        bool Icinde(double x, double y) => Yakin(x, y) || tur != "sabit" && x < jx - jw / 2 + jw * 1.3 && y > jy - jw / 2 - jw * .35;

        void Tut(Parmak p, bool alt)
        {
            bool kay = alt || tur == "kayan" || tur != "sabit" && !Yakin(p.x, p.y); J = p; p.rol = Rol.Cubuk; p.cubukta = true; cx = kay ? p.x : jx; cy = kay ? p.y : jy;
            R = _kip == CubukKipi.Yaya ? Math.Max(32, jw * CubukMotoru.Yaricap) : Math.Max(34, jw * HavaYaricap); bool k = cubuk.kos; cubuk.Sifirla(); cubuk.kos = k && _kip == CubukKipi.Yaya; Cek(p); // KOŞ'a basıp çubuğa geçince hızlı koşu sürer
        }

        void Cek(Parmak p)
        {
            double dx = p.x - cx, dy = p.y - cy; if (_kip == CubukKipi.Yaya) { cubuk.Cek(dx, dy, R, olu); return; }
            double L = HM.Boy(dx, dy), m = L > R ? R / L : 1; cubuk.ax = cubuk.x = dx * m / R; cubuk.ay = dy * m / R; cubuk.y = -cubuk.ay; cubuk.L = L / R;
        }

        /// <summary>KOŞ düğmesi: çubuk tutukken hızlı koşu, boştayken bakılan yöne kendiliğinden koşu (cubuk104.js A.kos).</summary>
        public void Kos() { if (_kip != CubukKipi.Yaya) return; cubuk.Dugme(J != null); if (Titre != null) Titre(); if (J != null) Cek(J); }

        /// <summary>Parmak değdi. cap: temasın yarıçapı (px, bilinmiyorsa 0).</summary>
        public void Basla(int id, double x, double y, double cap, string hedef)
        {
            if (Bul(id) != null) Bitir(id); if (_kip == CubukKipi.Kapali || hedef == "#") return;
            var p = _bos.Count > 0 ? _bos.Pop() : new Parmak(); p.id = id; p.hedef = hedef; p.tut = null; p.rol = Rol.Yok; p.x = p.bx = x; p.y = p.by = y; p.cap = cap; p.avucEsik = 0; p.cubukta = false; p.avuc = cap >= Avuc; P.Add(p);
            if (hedef == "kilit" && cubuk.kilit) { CubukBirak(); return; }
            if (hedef == "" || hedef == "kilit" || hedef == "joy")
            {
                bool dairede = HM.Boy(x - jx, y - jy) < jw * .5; p.cubukta = dairede;
                if (J == null && (dairede || !p.avuc && Icinde(x, y))) { Tut(p, false); return; } // dairenin üstüne basan geniş başparmak da tutar; avuç yalnız dairenin dışında sayılmaz
                if (dairede) return; // joystiği tutan parmak varken değen ikinci parmak onu elinden alamaz
                if (cap >= Genis) p.avucEsik = p.avuc ? 30 : 8; else p.rol = Rol.Bakis; return;
            }
            string o = Ortak(hedef); if (o != null) { bool ilk = !Basili(o); p.tut = o; if (ilk && Bas != null) Bas(o); }
            bool e = hedef == "bLeanL" || hedef == "bLeanR"; if (hedef == "bFire" || hedef == "bGoz" || e && egilKamera) p.rol = Rol.Bakis; else if (hedef != "bMic" && !e && (hedef != "bAim" || nisanKamera)) p.rol = Rol.Dugme;
            if (DokunmaAninda(hedef) && Dokun != null) Dokun(hedef);
        }

        public void Tasi(int id, double x, double y, double cap)
        {
            var p = Bul(id); if (p == null) return; double dx = x - p.x, dy = y - p.y; p.cap = cap;
            if (p == J) { p.x = x; p.y = y; Cek(p); return; }
            if (J == null && _kip != CubukKipi.Kapali && p.rol != Rol.Bakis && (dx != 0 || dy != 0))
            {   // sahipsiz kalan joystick parmağı kıpırdayınca çubuğu alır; araç oklarında kalan parmak araçtan inince (merkez parmağın altı)
                bool ok = p.hedef == "aSol" || p.hedef == "aSag" || p.hedef == "aIleri" || p.hedef == "aGeri" || p.hedef == "aFren" || p.hedef == "aDir";
                if (p.cubukta || _kip == CubukKipi.Yaya && ok && Icinde(x, y)) { p.x = x; p.y = y; Tut(p, ok && !p.cubukta); return; }
            }
            if (p.cubukta) { p.x = x; p.y = y; return; }
            if (p.tut != null && (p.hedef[0] == 'a' || p.hedef[0] == 'h')) { p.x = x; p.y = y; return; } // araç oklarında kayan parmak kamerayı çevirmez, öteki oka geçer
            if (p.rol == Rol.Bakis) { p.x = x; p.y = y; if (dx != 0 || dy != 0) { if (Bak != null) Bak(dx, dy, p.tut ?? ""); } return; }
            if (p.rol == Rol.Dugme) { if (HM.Boy(x - p.bx, y - p.by) >= Kayma) { p.rol = Rol.Bakis; p.x = x; p.y = y; } return; }
            if (p.avucEsik > 0)
            {   // yassı başparmak 8 px, avuç 30 px (başka bakış parmağı varken 56 px) kayana kadar kamerayı oynatmaz
                if (cap >= Avuc) p.avucEsik = 30; if (HM.Boy(x - p.bx, y - p.by) < (p.avucEsik == 30 && BakanParmak > 0 ? 56 : p.avucEsik)) return; p.avucEsik = 0; p.rol = Rol.Bakis; p.x = x; p.y = y;
            }
        }

        public void Bitir(int id)
        {
            var p = Bul(id); if (p == null) return; P.Remove(p); if (p == J) { bool kil = _kip == CubukKipi.Yaya && cubuk.KilitHazir; CubukBirak(); if (kil) { cubuk.Dugme(false); if (Titre != null) Titre(); } } string t = p.tut; p.tut = null; p.rol = Rol.Yok; _bos.Push(p); if (t != null && !Basili(t) && Birak != null) Birak(t);
        }

        /// <summary>Bitişi duyulmamış parmakları kapatır. var(id): parmak hâlâ ekranda mı.</summary>
        public void Canli(Func<int, bool> var) { for (int i = P.Count - 1; i >= 0; i--) if (i < P.Count && !var(P[i].id)) Bitir(P[i].id); }
        /// <summary>Uygulama arka plana geçti, menü açıldı: her şey bırakılır.</summary>
        public void Hepsi() { while (P.Count > 0) Bitir(P[P.Count - 1].id); CubukBirak(); }
    }
}
