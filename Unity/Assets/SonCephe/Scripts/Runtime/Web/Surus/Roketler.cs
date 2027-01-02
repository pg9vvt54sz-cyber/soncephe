using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using SonCephe.Web.Hareket;
using SonCephe.Web.Oyun;
using SonCephe.Web.Ses;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SonCephe.Web.Surus
{
    /// <summary>
    /// Tünel ağzı roketatarları ve siper bombası sandıkları (web/roket1915.js): başına geçme, dürbünle nişan, elle roket sürme, uçan çubuklu roket ve izi, sandıktan bomba.
    /// Kim kullanıyor, dolum, uçuş, hasar ve sandık stoku sunucudadır (sunucu/roket1915.js).
    /// </summary>
    public sealed class Roketler : AgirOrtak
    {
        public readonly List<Roketatar> L = new List<Roketatar>(); public readonly List<BombaSandigi> B = new List<BombaSandigi>(); readonly List<AgirMermi> _uc = new List<AgirMermi>(); readonly List<float> _iz = new List<float>(); double[][] _tab;
        /// <summary>Başında olunan roketatar; yoksa null.</summary>
        public Roketatar roket { get; private set; } public bool Var => roket != null;
        /// <summary>Haritadaki sandıkların yeri [x, z, y, yön] (web BOMBA15); taşınan el bombası sayısı ve sandıktan alınanın çantaya girişi (Savaş kolu).</summary>
        public Func<int, double[]> sandikYeri; public Func<int> bombaSayisi; public Action<int> bombaGeldi;
        int _iste = -1; double _ha, _he, _A, _E, _gA, _gE, _hT, _bekle, _cubuk, _hz, _yn; double _cp; bool _cpVar, _ynVar, _kpVar; Vector3 _kp; float _secT;

        internal Roketler(AracYonetici y) : base(y)
        {
            M.SavasBasladi += Savas; M.GeriDonuldu += Dondu; M.RoketDegisti += Durum; M.RoketNisanDegisti += Nisani; M.RoketDolduruluyor += Dolduruluyor; M.RoketAtti += Atti; M.RoketPatladi += Patladi; M.BombaSandigi += Sandik; if (M.Baslangic != null && M.Baslangic.Savas != null) Savas(M.Baslangic.Savas);
        }
        internal void Sil() { M.SavasBasladi -= Savas; M.GeriDonuldu -= Dondu; M.RoketDegisti -= Durum; M.RoketNisanDegisti -= Nisani; M.RoketDolduruluyor -= Dolduruluyor; M.RoketAtti -= Atti; M.RoketPatladi -= Patladi; M.BombaSandigi -= Sandik; Temizle(); Sil_(); }
        void Temizle() { if (Var) Kapa(); L.Clear(); B.Clear(); _uc.Clear(); _iz.Clear(); IsleriSil(); _iste = -1; }

        // ---- durum (sunucudan)
        void Dondu(MacBaslangic b) { if (b.Savas != null) Savas(b.Savas); }
        void Savas(SavasBilgisi s)
        {
            Temizle(); foreach (var h in s.Roketatarlar) { var m = new Roketatar { i = h.No, x = h.X, y = h.Y, z = h.Z, yaw = h.Yon, b = h.Kullanan, n = h.Mermi, dol = h.Dolu, a = h.NisanYonu, ca = h.NisanYonu, e = h.NisanEgimi, ce = h.NisanEgimi }; if (m.b == Y.BenNo) { M.RokettenCik(); m.b = -1; } L.Add(m); } _stok = s.BombaSandiklari; SandikKur(); _secT = 0f;
        }
        int[] _stok = Array.Empty<int>();
        /// <summary>Sandıkların yeri haritadadır; harita bağlanınca yeniden çağrılır.</summary>
        internal void SandikKur() { B.Clear(); if (sandikYeri == null) return; for (int i = 0; i < _stok.Length; i++) { var h = sandikYeri(i); if (h == null || h.Length < 4) continue; B.Add(new BombaSandigi { i = i, x = h[0], z = h[1], y = h[2], yaw = h[3], n = _stok[i] }); } }
        Roketatar R(int i) => i >= 0 && i < L.Count ? L[i] : null;
        void Durum(RoketDurumu m)
        {
            var h = R(m.No); if (h == null) return; h.b = m.Kullanan; h.n = m.Mermi; if (m.Dolu != h.dol) { h.dol = m.Dolu; if (m.Dolu != 2) h.t = 99f; if (m.Dolu == 1 && h == roket) Yazi("Roket kızakta – ateşe hazır", 1.3f); }
            if (m.Kullanan == Y.BenNo) { if (roket != h) { if (Simdi - _cikT < .8 || !Uygun()) { M.RokettenCik(); return; } Gir(h); } } else if (roket == h) Cik_("Roketatardan ayrıldın", true); else if (_iste == m.No) { _iste = -1; Yazi(h.b >= 0 ? "Roketatarı başkası kullanıyor" : "Roketatar kullanılamadı", 1.5f); }
        }
        void Nisani(RoketNisani m) { var h = R(m.No); if (h != null && h != roket) { h.a = m.Yon; h.e = m.Egim; } }
        void Dolduruluyor(int no) { var h = R(no); if (h == null) return; h.dol = 2; h.t = 0f; if (h.uz < 50f) SesCalar.Cal("ekipman_1", h.Yerel(RoketHesap.San[0], .4, RoketHesap.San[1]), .6f, .8f, 40f, 4f); }
        static readonly Color CAtis = SurusEfekt.Hex(0xa9a297), CIz = SurusEfekt.Hex(0xb5aea3);
        void Atti(RoketAtisi m)
        {
            var h = R(m.No); if (h == null || m.Yol.Length < 6) return; h.n = m.Mermi; h.dol = 0; h.t = 99f; h.at = 0f; var p = m.Yol; var s = new AgirMermi { kimlik = m.Kimlik, g = RoketHesap.G, bol = 30, perde = 1.15, x0 = p[0], y0 = p[1], z0 = p[2], vx = p[3], vy = p[4], vz = p[5] }; RoketHesap.Varis(Y.dunya, s); if (_uc.Count > 20) { _uc.RemoveAt(0); _iz.RemoveAt(0); } _uc.Add(s); _iz.Add(0f);
            var v = U(s.x0, s.y0, s.z0); float d = Vector3.Distance(v, SurusEfekt.KameraYeri); SesCalar.Cal("fuze_atis", v, 1.3f, .84f, 600f, 24f); var E = SurusEfekt.Al(); if (d < 300f && E != null) { var e = U(s.vx, s.vy, s.vz).normalized; E.Duman(SurusGoz.Alev, v - e * 1.3f, 1.1f, .16f, Color.white, 0f, 0f, 1f, true); for (int i = 0; i < 9; i++) E.Duman(SurusGoz.Duman, v - e * (1.1f + i * .38f) + new Vector3(Random.Range(-.25f, .25f), Random.Range(-.105f, .245f), Random.Range(-.25f, .25f)), .7f + i * .13f, Random.Range(1.4f, 2.4f), CAtis, .8f, .5f, .6f); }
            if (h == roket) { _bekle = 0; if (O.kamera != null) O.kamera.Sars(.22f, .3f); }
        }
        void Patladi(MermiPatladi m) { for (int i = 0; i < _uc.Count; i++) if (_uc[i].kimlik == m.MermiNo) { _iz.RemoveAt(i); _uc.RemoveAt(i); break; } Y.agir.Dustu(_uc, m, false); }
        void Sandik(BombaAlindi m)
        {
            foreach (var b in B) if (b.i == m.Sandik) b.n = m.Stok; if (m.Adet > 0) { if (bombaGeldi != null) bombaGeldi(m.Adet); SesCalar.Cal("ekipman_1", .6f); Yazi("+" + m.Adet + " siper bombası · atmak için BOMBA düğmesi", 2.2f); }
            else Yazi(m.Neden == "dolu" ? "En çok " + RoketHesap.BombaEn + " bomba taşınır" : m.Neden == "bos" ? "Sandık boş · birazdan dolar" : m.Neden == "bekle" ? "Biraz sonra yeniden alabilirsin" : m.Neden == "uzak" ? "Sandığa yaklaş" : "Alınamadı", 1.5f);
        }

        // ---- kullanma
        bool Uygun() { var p = O.Govde; return p.yasiyor && !p.yarali && !Y.surucu.Aracta && O.Mantik.hal == HareketHali.Yer && O.Mantik.yuruyus.tir == null && !p.suda; }
        bool Yakin(out Roketatar r, out BombaSandigi s)
        {
            r = null; s = null; if (L.Count == 0 && B.Count == 0 || Var || !Uygun()) return false; var p = O.Govde.pos; double ed = 9; foreach (var m in L) { double d = HM.Boy(m.x - p.x, m.z - p.z); if (d < RoketHesap.Yakin - .3 && d < ed && Math.Abs(m.y - p.y) < 1.4 && m.b < 0) { ed = d; r = m; } }
            foreach (var b in B) { double d = HM.Boy(b.x - p.x, b.z - p.z); if (d < 1.8 && d < ed && Math.Abs(b.y - p.y) < 1.5 && b.n > 0 && (bombaSayisi == null || bombaSayisi() < RoketHesap.BombaEn)) { ed = d; s = b; r = null; } } return r != null || s != null;
        }
        /// <summary>Yakındakinin düğme yazısı; yoksa null.</summary>
        internal string DugmeYazisi() => Yakin(out var r, out _) ? r != null ? "ROKETATARI KULLAN" : "BOMBA AL" : null;
        internal void Kullan() { if (Var) { Cik(); return; } if (Simdi - _basT < .5 || !Yakin(out var r, out var s)) return; _basT = Simdi; if (s != null) { M.BombaAl(s.i); return; } _iste = r.i; M.RoketeGec(r.i); }
        public void Cik() => Cik_("", false);
        void Gir(Roketatar m)
        {
            _iste = -1; Basla(Tut, false); roket = m; _ha = _A = m.ca = m.a; _he = _E = m.ce = m.e; _cpVar = _ynVar = _kpVar = false; _cubuk = 0; _bekle = 0; _hz = 0; _hT = 0; _gA = _gE = 9; var p = O.Govde; p.yaw = m.yaw + _A + HM.PI; p.pitch = 0; _sonY = p.yaw; N.Ac(3, 6); SesCalar.Cal("ekipman_1", .5f); Yazi(Application.isMobilePlatform ? "Sürükle: nişan al · Ateş: at / roket sür" : "Fare: nişan · Sol tık: at / roket sür · Teker: yaklaştır · F: ayrıl", 3f);
        }
        void Kapa() { if (!Var) return; roket = null; var p = O.Govde; Bitir(p.yasiyor && !p.yarali && !Y.surucu.Aracta); }
        void Cik_(string yazi, bool sunucudan)
        {
            if (!Var) return; var m = roket; var p = O.Govde; Kapa(); if (!sunucudan) M.RokettenCik(); if (m.b == Y.BenNo) m.b = -1; if (p.yasiyor && !p.yarali && !Y.surucu.Aracta) { p.yaw = m.yaw + m.ca + HM.PI; p.pitch = 0; } if (yazi.Length > 0) Yazi(yazi, 1.6f);
        }
        bool Durbunde => roket != null && roket.dol != 2 && Simdi - _t0 > .3;

        HareketDurumu Tut(float dt, HareketDurumu d)
        {
            var p = O.Govde; var m = roket; var In = O.Girdi; if (m == null || !Uygun() || p.vy > 1.5 || Simdi - _t0 > .5 && !Sirtta) { Cik_("", false); return d; } double c = Math.Min(1, HM.Boy(In.cubukX + In.tusX, In.cubukY + In.tusY)); _cubuk = c > .5 ? _cubuk + dt : 0; if (_cubuk > .3) { Cik_("", false); return d; } double n = Simdi, dy = HM.Sar(p.yaw - _sonY), dp = p.pitch;
            if (Durbunde)
            {
                double du = N.Duy * .8; _ha = HM.Kis(_ha + HM.Kis(dy, -.6, .6) * du, -RoketHesap.Aci, RoketHesap.Aci); _he = HM.Kis(_he + HM.Kis(dp, -.6, .6) * du * .8, RoketHesap.Az, RoketHesap.En); double en = RoketHesap.Don * dt, k = 1 - Math.Exp(-dt * 12); _A += HM.Kis((_ha - _A) * k, -en, en); _E += HM.Kis((_he - _E) * k, -en, en); m.a = m.ca = _A; m.e = _E;
                if (n - _hT > .12 && (Math.Abs(_A - _gA) > .0008 || Math.Abs(_E - _gE) > .0008)) { _hT = n; _gA = _A; _gE = _E; M.RoketNisanla(_A, _E); }
            }
            // yer: nişan yeri; doldururken sandığa gidip kızağın arkasına döner
            RoketHesap.Durus(m, out double hx, out double hz); m.YerelWeb(hx, 0, hz, _p); double ex = _p.x - p.pos.x, ez = _p.z - p.pos.z, dd = HM.Boy(ex, ez), ad = Math.Min(dd, 3.2 * dt); if (dd > 1e-4) { p.pos.x += ex / dd * ad; p.pos.z += ez / dd * ad; } _hz += (ad / Math.Max(dt, .001) - _hz) * (1 - Math.Exp(-dt * 10)); p.pos.y = Y.dunya.Zemin(p.pos.x, p.pos.z, p.pos.y + .4);
            double yon = m.yaw + m.ca - .1; if (m.dol == 2) { double t = m.t / RoketHesap.Dol; yon = t > .22 && t < .36 ? m.yaw - .2 : _hz > .7 ? Math.Atan2(ex, ez) : m.yaw + m.ca; } _yn = !_ynVar || n - _t0 < .1 ? yon : _yn + HM.Sar(yon - _yn) * (1 - Math.Exp(-dt * 10)); _ynVar = true;
            p.yaw = _sonY = m.yaw + _A + HM.PI; p.pitch = 0; p.durus = 0; p.vy = 0; p.kok = _yn; p.hiz = _hz; double v = _hz > .5 ? _hz : 0; d.hal = GovdeHali.Yer; d.yerde = true; d.dikeyHiz = 0; d.el = ElHali.Bos; d.kok = _yn; d.yaw = p.yaw; d.pitch = 0; d.com = d.yerdelik = 0; d.HizYaz(Math.Sin(_yn) * v, Math.Cos(_yn) * v); d.hedefHiz = v;
            bool bas = O.Kontrol.Ates; if (!bas) _basili = false; if (bas && !_basili && n - _t0 > .5) { _basili = true; if (n > _bekle) { _bekle = n + .7; if (m.dol == 1) M.RoketAt(_A, _E); else if (m.dol == 0 && m.n > 0) M.RoketDoldur(); else { SesCalar.Cal("bos_tetik", .5f); Yazi(m.dol == 2 ? "Roket kızağa sürülüyor" : "Roket bitti · birazdan gelir", 1f); } } } return d;
        }

        // ---- her kare
        internal void Kare(float dt)
        {
            Isler(dt); if (L.Count == 0 && B.Count == 0) return; var c = SurusEfekt.KameraYeri; bool sec = (_secT -= dt) <= 0f; if (sec) _secT = .25f; foreach (var m in L)
            {
                if (sec) m.uz = Vector3.Distance(m.Yer, c); m.at += dt; if (m.dol == 2) { float e = m.t; m.t += dt; if (m.uz < 50f && e < 3.6f && m.t >= 3.6f) SesCalar.Cal("carpma_metal", m.Yerel(0, 1.4, -.6), .5f, .8f, 40f, 4f); } if (m != roket || !Durbunde) { double k = 1 - Math.Exp(-dt * 7); m.ca += (m.a - m.ca) * k; double he = m.dol == 2 ? HM.Kis(m.e, -.02, .15) : m.e; m.ce += (he - m.ce) * k; } else m.ce = _E;
            }
            if (sec) foreach (var b in B) b.u = Vector3.Distance(U(b.x, b.y, b.z), c);
        }
        internal void KareSonu(float dt)
        {
            if (L.Count == 0 && B.Count == 0) return; var H = Harita; float bu = Mathf.Max(1f, Y.Buyutme); var c = SurusEfekt.KameraYeri; if (H != null && H.ParcaVar("RoketRay"))
            {
                foreach (var m in L)
                {
                    if (m.uz > 190f * bu) continue; int d = m.uz < 22f * bu ? 0 : m.uz < 60f * bu ? 1 : 2; bool uz = d > 1; H.ParcaKoy("RoketAyak", d, Donusum.Yxz(m.x, m.y, m.z, 0, m.yaw, 0).Parca(), uz); var R = m.Ray; H.ParcaKoy("RoketRay", d, R.Parca(), uz); double g = RoketHesap.Giris(m); if (g > 0) H.ParcaKoy("CubukRoket", d, (R * Donusum.Tasi(0, .36, -1.1 + 1.48 * g)).Parca(), uz);
                    if (m.n > 0) { m.YerelWeb(RoketHesap.San[0], 0, RoketHesap.San[1], _p); if (double.IsNaN(m.sandikY)) m.sandikY = Y.dunya.Zemin(_p.x, _p.z, m.y + 1.2); H.ParcaKoy("RoketSandik", d, Donusum.Yxz(_p.x, m.sandikY, _p.z, 0, m.yaw + Math.PI / 2, 0).Parca(), uz); }
                }
                foreach (var b in B) if (b.u < 90 * bu) H.ParcaKoy("BombaSandik", b.u < 14 * bu ? 0 : b.u < 34 * bu ? 1 : 2, Donusum.Yxz(b.x, b.y, b.z, 0, b.yaw, 0).Parca());
            }
            var E = SurusEfekt.Al(); for (int i = _uc.Count - 1; i >= 0; i--)
            {
                var s = _uc[i]; s.t += dt; if (s.t > s.T + 3) { _uc.RemoveAt(i); _iz.RemoveAt(i); continue; } if (s.t > s.T + .5) continue; s.Yer(s.t, _p); s.Yer(s.t + .03, _q); Vector3 a = U(_p), y = (U(_q) - a).normalized; float u = Vector3.Distance(a, c); if (u < 900f && H != null) H.ParcaKoy("CubukRoket", u < 40f ? 0 : 2, Matrix4x4.TRS(a, Quaternion.FromToRotation(Vector3.forward, y), Vector3.one * Mathf.Clamp(u / 45f, 1f, 5f)));
                if ((_iz[i] += dt) > .035f && u < 420f && E != null) { _iz[i] = 0f; float k = Mathf.Clamp(u / 80f, 1f, 3f); var q = a - y * (.5f * k); if (s.t < 1.6) E.Duman(SurusGoz.Alev, q, .55f * k, .06f, Color.white, 0f, 0f, 1f, true); E.Duman(SurusGoz.Duman, q, .5f * k, Random.Range(.9f, 1.4f), CIz, .8f, .4f, s.t < 1.6 ? .6f : .32f); }
                if (!s.islik && s.T - s.t < 1.6) { s.islik = true; var h = U(s.tx, s.ty, s.tz); if (Vector3.Distance(h, c) < 150f) SesCalar.Cal("bomba_islik", h, 1f, 1.15f, 300f, 20f); }
            }
            if (Var) { Kamera(dt); Gosterge(dt); }
        }

        // ---- kamera: dürbün; doldururken omuz arkası
        void Kamera(float dt)
        {
            var m = roket; var B_ = Y.surucu.oturus; bool dr = Durbunde; double f = N.Kare(dt); N.Cam(dr); if (dr)
            {
                B_.BasGizle(false); m.Ray.Nokta(-.17, .44, .72, _p); var a = U(_p); double h = Yukselis(a, _E); _cp = _cpVar ? _cp + (h - _cp) * (1 - Math.Exp(-dt * 9)) : h; _cpVar = true; double tp = m.at < .4f ? Math.Sin(m.at * 70) * .008 * (1 - m.at * 2.5) : 0; _kpVar = false; Koy(a, KameraKontrol.Bakis(m.yaw + _A + HM.PI, _cp + tp), f, true, dt); return;
            }
            if (Fpp) { var bas = O.animator != null && O.animator.Anim != null ? O.animator.Anim.GetBoneTransform(HumanBodyBones.Head) : null; var g = (bas != null ? bas.position : O.transform.position + Vector3.up * 1.6f) + Vector3.up * .12f; _kp = _kpVar ? Vector3.Lerp(_kp, g, 1f - Mathf.Exp(-dt * 16f)) : g; _kpVar = true; B_.BasGizle(true); Koy(_kp, KameraKontrol.Bakis((_ynVar ? _yn : m.yaw) + HM.PI, -.3), 66, false, dt); return; }
            B_.BasGizle(false); var o = m.Yerel(-.5, 1.15, -.4); double w = m.yaw + HM.PI - .75; var p = o + new Vector3(-(float)Math.Sin(w) * 3.4f, 1.1f, (float)Math.Cos(w) * 3.4f); var e = p - o; float L_ = e.magnitude; e /= L_; float t = Isin(o, e, L_); if (t < L_) p = o + e * Mathf.Max(1.2f, t - .25f); float y = (float)Y.dunya.Zemin(-p.x, p.z, p.y + 1) + .4f; if (p.y < y) p.y = y; _kp = _kpVar ? Vector3.Lerp(_kp, p, 1f - Mathf.Exp(-dt * 7f)) : p; _kpVar = true; Koy(_kp, Quaternion.LookRotation(o - _kp), 62, false, dt);
        }
        void Gosterge(float dt)
        {
            var D = Y.durum; if (D == null) return; var m = roket; bool dr = N.Acik; if (_tab == null) _tab = Nisan15.MesafeTablosu(RoketHesap.V, RoketHesap.G, 700, 50, 1.4); if ((_es -= dt) <= 0f || !_sVar) { _es = .08f; _sVar = true; RoketHesap.Yol(Y.dunya, m, _A, _E, _s); } var h = default(Vector3); if (dr) { N.Ciz(m.yaw + _A, _cpVar ? _cp : _E, _E, _tab); h = Halka(RoketHesap.Yaricap, dt); } else _nisan.HalkaGizle();
            D.havan = new HavanGostergesi { var = true, tur = AgirTuru.Roket, durbunde = dr, mermi = m.n, enCok = RoketHesap.Mermi, hazir = m.dol == 1, dolum = m.dol == 1 ? 1f : m.dol == 2 ? Mathf.Clamp01(m.t / (float)RoketHesap.Dol) : 0f, uzaklik = Mathf.Round((float)HM.Boy(_s.tx - m.x, _s.tz - m.z)), yukselis = (float)(_E * Mathf.Rad2Deg), yon = WebKoordinat.Yon((float)(m.yaw + _A)), isaretVar = dr, isaret = h, dugme = m.dol == 1 ? "ATEŞ" : m.dol == 2 ? "DOLUYOR" : m.n > 0 ? "DOLDUR" : "BİTTİ" };
        }

        /// <summary>LateUpdate, IK'dan sonra: bir gövdenin elleri.</summary>
        internal void Eller(int no, ref AgirEller e, HareketAnimator a, string karakter, float dt) { Roketatar h = null; foreach (var m in L) if (m.b == no) h = m; if (e == null) { if (h == null || a == null) return; e = new AgirEller(a, karakter); } if (h == null && !e.RoketteMi) return; e.RoketPoz(h, dt, no == Y.BenNo ? 0f : Vector3.Distance(e.kok.position, SurusEfekt.KameraYeri)); }
        /// <summary>Sehpa ve sandık oyuncuyu geçirmez.</summary>
        internal void It(Nokta p) { if (Var) return; foreach (var m in L) Cik(p, m.x, m.z, m.y, .62); foreach (var b in B) Cik(p, b.x, b.z, b.y, .42); }
        static void Cik(Nokta p, double x, double z, double y, double r) { double dx = p.x - x, dz = p.z - z; if (Math.Abs(dx) > r || Math.Abs(dz) > r || Math.Abs(p.y - y) >= 1.4) return; double d = HM.Boy(dx, dz); if (d < r && d > .01) { p.x = x + dx / d * r; p.z = z + dz / d * r; } }
        internal void Haritaya(List<HaritaNoktasi> H) { foreach (var m in L) H.Add(new HaritaNoktasi { tur = "roket", konum = m.Yer, yon = WebKoordinat.Yon((float)(m.yaw + m.ca)), benim = m == roket }); if (Var && _sVar) H.Add(new HaritaNoktasi { tur = "nisan", konum = U(_s.tx, _s.ty, _s.tz), yon = (float)RoketHesap.Yaricap, kaynak = roket.Yer, kaynakVar = true }); }
    }
}
