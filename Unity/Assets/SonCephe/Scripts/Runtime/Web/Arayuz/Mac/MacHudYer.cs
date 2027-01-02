using System;
using System.Collections.Generic;
using SonCephe.Web.Hareket;
using SonCephe.Web.Oyun;
using SonCephe.Web.Surus;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Araçta ve gemide düğmelerin yeri. Oyuncu yürürken kullandığı düğmeleri istediği yere koyabilir; araç ve gemi düğmeleri onların üstüne gelmesin diye burada boş yer bulunur.
    /// Hem çizim hem dokunuş aynı yeri HudDuzeni.kip ile sorar: görünen düğme ile basılan yer ayrılamaz.
    /// </summary>
    public sealed partial class MacHud
    {
        /// <summary>Dolu yer: ortası ve yarı boyu (px, y aşağı); yuvarlaksa köşeleri sayılmaz.</summary>
        struct Dolu_ { public float x, y, yx, yy; public bool yu; }
        readonly List<Dolu_> _dl = new List<Dolu_>(40); ulong _yerAn; bool _yerVar, _bulunuyor;
        struct Yr { public float x, y, s; } Yr _ates, _nisan, _bact; bool _atesVar, _nisanVar;
        /// <summary>Gemide: yer düğmeleri (dizi: 2×2, 4×1 ya da 1×4), hedef düğmesi ve makine telgrafının sol üst köşesi.</summary>
        public Rect GemiYerleri, GemiHedefi, GemiTelgrafi; public int GemiSutun = 2; public const float GemiKutuEn = 314, GemiKutuBoy = 57;
        static readonly string[] s_Kucuk = { "pauseBtn", "bBil", "bSpk", "bMic", "yazB", "aGor", "bUse", "sMed" };

        internal void YerBagla() { Duzen.kip = KipYeri; } internal void YerCoz() { if (Duzen.kip == KipYeri) Duzen.kip = null; _yerAn = 0; _yerVar = false; }
        bool AracYeriGerek => Aracta && (Sofor || Kilitli || Yolcu) && !Duzenleniyor; bool GemiYeriGerek => Havanda && D.gemi.var && !Duzenleniyor;

        void KipYeri(string id, ref double x, ref double y, ref double s)
        {
            if (_bulunuyor || D == null || Duzenleniyor || !(id == "bFire" || id == "bAim" || id == "bAct")) return; bool a = AracYeriGerek, g = !a && GemiYeriGerek;
            if (id == "bAct" && Havanda && !g) { x = Y.En - Y.GR - (Y.En <= 820 ? 204 : 212) - 31; y = Y.Boy - Y.GA - 30 - 31; s = 1; return; } // body.havanda #bAct
            if (!a && !g) return; YerlesimBul(a); if (!_yerVar) return;
            if (id == "bFire" && a && _atesVar) { x = _ates.x; y = _ates.y; s = _ates.s; } else if (id == "bAim" && a && _nisanVar) { x = _nisan.x; y = _nisan.y; s = _nisan.s; } else if (id == "bAct" && g) { x = _bact.x; y = _bact.y; s = _bact.s; }
        }
        /// <summary>Gemi göstergesi çizilmeden önce yerler hazır olsun.</summary>
        internal void GemiYerlesimi() { if (GemiYeriGerek) YerlesimBul(false); }

        void Ekle_(float x, float y, float yx, float yy, bool yu) { _dl.Add(new Dolu_ { x = x, y = y, yx = yx, yy = yy, yu = yu }); }
        void Kutu_(float x, float y, float en, float boy) => Ekle_(x + en / 2, y + boy / 2, en / 2, boy / 2, false);
        /// <summary>Düzendeki öge (oyuncunun yeri ve boyuyla) dolu sayılır. Dönen: oyuncu gizlemedi.</summary>
        bool OgeEkle(string id, float boy = 0) { var o = HudDuzeni.Oge(id); if (o == null || !YerBul(id, out float x, out float y, out float s, out _)) return false; float w = (boy > 0 ? boy : (float)o.en) * s / 2, h = (boy > 0 ? boy : (float)o.boy) * s / 2; Ekle_(x, y, w, h, o.en == o.boy); return true; }

        /// <summary>Öge bu yere sığıyor mu: ekranın içinde ve hiçbir dolu yere değmiyor (pay px).</summary>
        bool Bos_(float x, float y, float yx, float yy, bool yu, float pay)
        {
            if (x - yx < Y.GS + 2 || y - yy < Y.GU + 2 || x + yx > Y.En - Y.GR - 2 || y + yy > Y.Boy - Y.GA - 2) return false;
            for (int i = 0; i < _dl.Count; i++)
            {
                var d = _dl[i]; float ax = Mathf.Abs(x - d.x), ay = Mathf.Abs(y - d.y); if (ax >= yx + d.yx + pay || ay >= yy + d.yy + pay) continue; if (!yu && !d.yu) return false;
                if (yu && d.yu) { if (ax * ax + ay * ay < (yx + d.yx + pay) * (yx + d.yx + pay)) return false; continue; }
                float r = (yu ? yx : d.yx) + pay, kx = Mathf.Max(0, ax - (yu ? d.yx : yx)), ky = Mathf.Max(0, ay - (yu ? d.yy : yy)); if (kx * kx + ky * ky < r * r) return false;
            }
            return true;
        }
        /// <summary>İstenen yere en yakın boş yer; yoksa false ve yer değişmez.</summary>
        bool Ara(ref float x, ref float y, float yx, float yy, bool yu, float pay, out float uzak)
        {
            float x0 = Mathf.Clamp(x, Y.GS + yx + 2, Mathf.Max(Y.GS + yx + 2, Y.En - Y.GR - yx - 2)), y0 = Mathf.Clamp(y, Y.GU + yy + 2, Mathf.Max(Y.GU + yy + 2, Y.Boy - Y.GA - yy - 2)); uzak = 0; for (float r = 0; r <= 520; r += 8)
            {
                int n = r == 0 ? 1 : (int)(r * .7f) + 6; for (int i = 0; i < n; i++) { float q = Mathf.PI * 2 * i / n, a = x0 + Mathf.Cos(q) * r, b = y0 + Mathf.Sin(q) * r; if (!Bos_(a, b, yx, yy, yu, pay)) continue; x = a; y = b; uzak = r; return true; }
            }
            x = x0; y = y0; uzak = 9999; return false;
        }

        ulong YerAnahtari(bool arac)
        {
            ulong h = 1469598103934665603; void K(float v) => h = (h ^ (ulong)(long)(v * 16)) * 1099511628211; K(arac ? 1 : 2); K(Y.En); K(Y.Boy); K(Y.GS); K(Y.GR); K(Y.GU); K(Y.GA); K(Top ? 1 : 0); K(Sofor ? 1 : 0); K(Siper ? 1 : 0); K(Hava ? 1 : 0); K(M != null ? M.Uyeler.Count : 0); K(D.gemi.tur);
            for (int i = 0; i < _dl.Count; i++) { var d = _dl[i]; K(d.x); K(d.y); K(d.yx); K(d.yy); } return h | 1;
        }

        void YerlesimBul(bool arac)
        {
            _bulunuyor = true; try
            {
                _dl.Clear(); for (int i = 0; i < s_Kucuk.Length; i++) if (Gorunur(s_Kucuk[i])) OgeEkle(s_Kucuk[i]); OgeEkle("mm"); if (arac && Gorunur("mm") && YerBul("mm", out float mx, out float my, out float ms, out _)) Ekle_(mx, my + 62 * ms, 52 * ms, 11 * ms, false); /* altındaki süre */ float ax = 0, ay = 0, asc = 1, nx = 0, ny = 0, nsc = 1; bool av = YerBul("bFire", out ax, out ay, out asc, out _), nv = YerBul("bAim", out nx, out ny, out nsc, out _);
                if (arac)
                {
                    bool pilot = D.arac.Acik && D.arac.surucu && (D.arac.hava || D.arac.siper && !D.arac.makineliVar); var gr = AracDugmesi; if (gr != null) foreach (var d in AracKontrol.Dugmeler) if (gr(d.id) && AracYer(d, pilot, out float x, out float y, out float s, out _)) { Ekle_(x, y, d.en * s / 2, d.en * s / 2, true); if (d.id != "aKoltuk" && d.id != "aKam" && d.id != "aDir") Ekle_(x, y + d.en * s / 2 + 8 * s, 18 * s, 7 * s, false); /* altındaki yazı */ }
                    if (Gorunur("joy")) OgeEkle("joy"); Ekle_(Y.En / 2, Y.Boy / 2, 62, 46, false); Ekle_(Y.En / 2, Y.Boy - Y.GA - 20, 125, 32, false); // nişangâh; hız şeridi
                }
                else
                {
                    _dl.Add(new Dolu_ { x = 0, y = Y.Boy * .52f, yx = Y.GS * .5f + 2, yy = 52 }); Kutu_(8 + Y.GS, 28 + Y.GU, 98, 21 * (M != null ? M.Uyeler.Count + 1 : 1)); OgeEkle("joy"); if (av) Ekle_(ax, ay, 42 * asc, 42 * asc, true);
                    Kutu_(Y.En / 2 - GemiKutuEn / 2, Y.Boy - Y.GA - 12 - GemiKutuBoy - 10, GemiKutuEn, GemiKutuBoy + 10); Ekle_(Y.En - Y.GR - 158, Y.Boy - Y.GA - 156, 32, 40, false); /* BÜYÜT */ Ekle_(Y.En / 2, Y.Boy / 2, 74, 74, false); // nişangâh ve düşeceği yer
                }
                ulong k = YerAnahtari(arac); for (int i = 0; i < 1; i++) { k = (k ^ (ulong)(long)(ax * 16 + ay * 7919 + asc * 977)) * 1099511628211; k = (k ^ (ulong)(long)(nx * 16 + ny * 7919 + nsc * 977)) * 1099511628211; } if (_yerVar && k == _yerAn) return; _yerAn = k; _yerVar = true;
                if (arac) AracYerlesimi(ax, ay, asc, av, nx, ny, nsc, nv); else GemiYerleri_();
            }
            finally { _bulunuyor = false; }
        }

        static readonly float[] s_Kucult = { 1, .85f, .7f, .58f, .48f };
        Yr Sigdir(float x, float y, float cap, float s) { for (int i = 0; i < s_Kucult.Length; i++) { float q = Mathf.Max(s * s_Kucult[i], .62f), X = x, Z = y, r = cap * q / 2; if (Ara(ref X, ref Z, r, r, true, 4, out float u) && (u < 150 || i == s_Kucult.Length - 1)) return new Yr { x = X, y = Z, s = q }; } return new Yr { x = x, y = y, s = Mathf.Min(s, 1) }; }
        /// <summary>Araçta ateş ve nişan: oyuncunun koyduğu yer boşsa orası, değilse en yakın boş yer. Topçu şoförün varsayılan yeri sağda, yön oklarının üstündedir.</summary>
        void AracYerlesimi(float ax, float ay, float asc, bool av, float nx, float ny, float nsc, bool nv)
        {
            bool top = Top && Sofor && !Hava; if (top && !Duzen.Ozel("bFire")) { ax = Y.En - Y.GR - 92; ay = Y.Boy - Y.GA - 228; asc = .95f; } if (top && !Duzen.Ozel("bAim")) { nx = Y.En - Y.GR - 168; ny = Y.Boy - Y.GA - 222; nsc = .78f; }
            bool at = av && Gorunur("bFire"), ni = nv && Gorunur("bAim"); _atesVar = at; _nisanVar = ni; if (at) { _ates = Sigdir(ax, ay, 76, asc); Ekle_(_ates.x, _ates.y, 38 * _ates.s, 38 * _ates.s, true); } if (ni) _nisan = Sigdir(nx, ny, 74, nsc);
        }

        void GemiYerleri_()
        {
            bool kisa = Y.Boy <= 450; float kw = kisa ? 84 : 96, kh = kisa ? 38 : 40, ar = kisa ? 6 : 7; int tk = M != null ? M.Uyeler.Count + 1 : 1;
            // telgraf ve görüş düğmesi: sağda, küçük düğmelerin solunda ya da altında
            float th = kisa ? 196 : 242, tx = Y.En - Y.GR - 20 - 56, t0 = kisa ? 144 : Y.Boy * .30f, ty = t0 + th / 2; int bt = _dl.Count; for (int i = 0; i < _dl.Count; i++) { var d = _dl[i]; if (d.yx == 32 && d.yy == 40) { bt = i; _dl.RemoveAt(i); break; } } // BÜYÜT yalnız kulede vardır
            if (!Ara(ref tx, ref ty, 56, th / 2, false, 4, out _)) { tx = Y.En - Y.GR - 76; th -= 38; ty = t0 + th / 2; Ara(ref tx, ref ty, 56, th / 2, false, 3, out _); } GemiTelgrafi = new Rect(tx - 56, ty - th / 2, 112, th); Ekle_(Y.En - Y.GR - 158, Y.Boy - Y.GA - 156, 32, 40, false); Ekle_(tx, ty, 56, th / 2, false);
            float bx = Y.En - Y.GR - 168, by = Y.Boy - Y.GA - 61; _bact = new Yr { x = bx, y = by, s = 1 }; for (float q = 1; q > .7f; q -= .12f) { float X = bx, Z = by; if (Ara(ref X, ref Z, 31 * q, 31 * q, true, 4, out float u) && u < 190) { _bact = new Yr { x = X, y = Z, s = q }; break; } } Ekle_(_bact.x, _bact.y, 31 * _bact.s, 31 * _bact.s, true);
            // yer düğmeleri: üç dizilişten varsayılan yere en yakın olanı
            float x0 = 14 + Y.GS, y0 = kisa ? Mathf.Max(54, 32 + Y.GU + 21 * tk) : Y.Boy * .36f, en = 99999; for (int c = 0; c < 3; c++)
            {
                int su = c == 0 ? kisa ? 2 : 1 : c == 1 ? kisa ? 1 : 2 : 4, sa = 4 / su; float w = su * kw + (su - 1) * ar, h = sa * kh + (sa - 1) * ar, x = x0 + w / 2, y = y0 + h / 2; if (!Ara(ref x, ref y, w / 2, h / 2, false, 4, out float u)) continue; u += c * 24; if (u < en) { en = u; GemiSutun = su; GemiYerleri = new Rect(x - w / 2, y - h / 2, w, h); }
            }
            if (en > 99998) { GemiSutun = kisa ? 2 : 1; float w = GemiSutun * kw + (GemiSutun - 1) * ar; GemiYerleri = new Rect(x0, y0, w, 4 / GemiSutun * (kh + ar) - ar); }
            var r = GemiYerleri; Kutu_(r.x, r.y, r.width, r.height); float hx = r.xMax + ar + 61, hy = r.y + kh / 2; if (!kisa) { hx = r.x + 61; hy = r.yMax + ar + kh / 2; } Ara(ref hx, ref hy, 61, kh / 2, false, 2, out _); GemiHedefi = new Rect(hx - 61, hy - kh / 2, 122, kh);
        }
    }
}
