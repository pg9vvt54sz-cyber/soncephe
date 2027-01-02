using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using SonCephe.Web.Hareket;
using SonCephe.Web.Harita;
using SonCephe.Web.Oyun;
using SonCephe.Web.Ses;
using UnityEngine;
using Random = UnityEngine.Random;
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SonCephe.Web.Surus
{
    /// <summary>
    /// Savaş gemileri (web/gemi1915.js): binme, dokuz yer, dümen ve makine telgrafı, döner kuleler ve dürbün, uçan mermiler, su sütunu, köpük, baca dumanı, yanma ve batma, güvertedeki yolcular.
    /// Kim nerede oturuyor, gemi nereye gider, mermi, hasar ve batma sunucudadır (sunucu/gemi1915.js). Modeller yapı takımındandır (Harita/Parca1915.cs).
    /// </summary>
    public sealed class Gemiler : AgirOrtak
    {
        public readonly List<Gemi> L = new List<Gemi>(); readonly Dictionary<int, Vector2Int> _kisi = new Dictionary<int, Vector2Int>(); readonly List<AgirMermi> _uc = new List<AgirMermi>(); readonly Transform[] _mr = new Transform[24]; readonly GemiKopugu _kopuk = new GemiKopugu(); double[][] _tab;
        /// <summary>Binilen gemi; yoksa null. Koltuk: 0 dümen, 1 baş topu, 2 kıç topu, 3–8 güverte.</summary>
        public Gemi gemi { get; private set; } public int Koltuk { get; private set; } public bool Var => gemi != null; public bool Dumende => Var && Koltuk == 0; int Tur => GemiHesap.Tur(Koltuk);
        double _tT, _ha, _he, _A, _E, _gA, _gE, _hT, _bekle, _cev, _gaz, _gB, _sT, _sG, _sD; double _cp; bool _cpVar, _dis = true;

        internal Gemiler(AracYonetici y) : base(y)
        {
            M.SavasBasladi += Savas; M.GeriDonuldu += Dondu; M.GemiDegisti += Durum; M.GemiYenilendi += Yenilendi; M.GemiKoltuklari += Koltuklar; M.GemiKuleNisani += KuleNisani; M.GemiKuleDolumu += Dolum; M.GemiAtti += Atti; M.GemiMermisiPatladi += Patladi; M.GemiBatiyor += Batiyor; M.GemiReddi += Red; M.GemidenIndi += Indi; M.GemiVuruldu += Vuruldu; M.GemiCarpti += Carpti; if (M.Baslangic != null && M.Baslangic.Savas != null) Savas(M.Baslangic.Savas);
        }
        internal void Sil()
        {
            M.SavasBasladi -= Savas; M.GeriDonuldu -= Dondu; M.GemiDegisti -= Durum; M.GemiYenilendi -= Yenilendi; M.GemiKoltuklari -= Koltuklar; M.GemiKuleNisani -= KuleNisani; M.GemiKuleDolumu -= Dolum; M.GemiAtti -= Atti; M.GemiMermisiPatladi -= Patladi; M.GemiBatiyor -= Batiyor; M.GemiReddi -= Red; M.GemidenIndi -= Indi; M.GemiVuruldu -= Vuruldu; M.GemiCarpti -= Carpti;
            Temizle(); _kopuk.Sil(); foreach (var t in _mr) if (t != null) UnityEngine.Object.Destroy(t.gameObject); Sil_();
        }
        void Temizle() { if (Var) Kapa(); L.Clear(); _kisi.Clear(); _uc.Clear(); IsleriSil(); for (int i = 0; i < _fis.Length; i++) _fis[i].t = 0f; }

        // ---- durum (sunucudan)
        void Dondu(MacBaslangic b) { if (b.Savas != null) Savas(b.Savas); }
        void Savas(SavasBilgisi s) { Temizle(); foreach (var g in s.Gemiler) L.Add(Gemi.Kur(g)); Kisiler(); if (_kisi.ContainsKey(Y.BenNo)) M.GemidenIn(); }
        void Kisiler() { _kisi.Clear(); foreach (var g in L) for (int k = 0; k < g.kol.Length && k < GemiHesap.KoltukSayisi; k++) if (g.kol[k] >= 0) _kisi[g.kol[k]] = new Vector2Int(g.i, k); }
        Gemi G(int i) => i >= 0 && i < L.Count ? L[i] : null;
        void Durum(GemiDurumu m) { var g = G(m.No); if (g != null) g.Durum(m); } void Yenilendi(GemiDurumu m) { var g = G(m.No); if (g != null) g.Yenile(m); }
        void Koltuklar(int no, int[] kol) { var g = G(no); if (g == null) return; g.kol = kol; Kisiler(); int k = Array.IndexOf(kol, Y.BenNo); if (k >= 0) { if (gemi != g) { if (Simdi - _cikT < .6) { M.GemidenIn(); return; } Gir(g, k); } else if (k != Koltuk) Yerles(k); } else if (gemi == g) Kapa(); }
        bool Benim(int no, int kule) => gemi != null && gemi.i == no && Koltuk == kule + 1;
        void KuleNisani(GemiNisani m) { var g = G(m.No); if (g != null && m.Kule >= 0 && m.Kule < 2 && !Benim(m.No, m.Kule)) { g.K[m.Kule].a = m.Yon; g.K[m.Kule].e = m.Egim; } }
        void Dolum(GemiDolumu m) { var g = G(m.No); if (g != null && m.Kule >= 0 && m.Kule < 2) { g.K[m.Kule].n = m.Mermi; g.K[m.Kule].hz = Simdi + m.DolmaSn; } }
        void Atti(GemiAtisi m)
        {
            var g = G(m.No); if (g == null || m.Kule < 0 || m.Kule > 1) return; var k = g.K[m.Kule]; k.n = m.Mermi; k.at = 0; if (!Benim(m.No, m.Kule)) { k.a = m.Yon; k.e = m.Egim; }
            for (int j = 0; j < m.Yol.Length; j++) { var p = m.Yol[j]; var s = new AgirMermi { kimlik = m.Kimlik[j], t = j > 0 ? -.22 : 0, bol = 46, perde = .66, g = GemiHesap.G, x0 = p[0], y0 = p[1], z0 = p[2], vx = p[3], vy = p[4], vz = p[5] }; GemiHesap.Varis(Y.dunya, s); if (_uc.Count > 40) _uc.RemoveAt(0); _uc.Add(s); Sonra(j * .22f, () => AtisEfekt(s)); } if (gemi == g && m.Atan == Y.BenNo) _bekle = 0;
        }
        // düşüş: suda su sütunu, karada toprak ve patlama
        void Patladi(MermiPatladi m) { var v = m.Konum; if (!(v.y < .35f && Y.dunya.Derin(-v.x, v.z) > .2)) { Y.agir.Dustu(_uc, m, true); return; } for (int i = 0; i < _uc.Count; i++) if (_uc[i].kimlik == m.MermiNo) { _uc.RemoveAt(i); break; } Sutun(-v.x, v.z); }
        static readonly float[] s_BatisZ = { 16, -4, -18, 4 };
        void Batiyor(int no)
        {
            var g = G(no); if (g == null) return; g.hal = 1; g.bt = 0; Yazi(gemi == g ? "GEMİ BATIYOR!" : GemiHesap.Isim[g.i % GemiHesap.Isim.Length] + " gambotu batıyor", 3f); for (int i = 0; i < 4; i++) { float z = s_BatisZ[i]; Sonra(i * .42f, () => { g.m.Nokta((Random.value - .5) * 6, 4, z, _p); var v = U(_p); Icine(ref v); var E = SurusEfekt.Al(); if (E != null) E.Patlama(v, Vector3.Distance(v, SurusEfekt.KameraYeri) < 160f ? 3 : 0); }); }
        }
        void Red(string n) => Yazi(n == "batik" ? "Gemi batıyor" : n == "dolu" ? "Gemide yer yok" : n == "uzak" ? "Gemiye yaklaş" : "Gemiye binilemedi", 1.6f);
        // yeni yeri sunucu söyler
        void Indi(GemidenInis m) { Kapa(); var p = O.Govde; if (!p.yasiyor || Y.surucu.Aracta) return; p.suda = false; p.pitch = 0; O.YerDuzelt(m.Konum); if (m.Neden == "bat") Yazi("Gemi battı – yüzerek kıyıya çık", 3f); }
        void Vuruldu(GemiIsabeti m) { var g = G(m.No); if (g != null) g.can = m.Can; Yazi("GEMİYE İSABET · " + m.Hasar + " hasar · gövde %" + m.Can, 1.5f); SesCalar.Cal("carpma_metal", .5f, .7f); }
        void Carpti(int no) { var g = G(no); if (g == null) return; g.m.Nokta(0, 1, 20, _p); SesCalar.Cal("carpma_metal", U(_p), 1.1f, .5f, 200f, 16f); if (gemi == g) { if (O.kamera != null) O.kamera.Sars(.3f, .5f); Yazi("GEMİ ÇARPTI", 1.2f); } }

        // ---- kullanma
        bool Uygun() { var p = O.Govde; return p.yasiyor && !p.yarali && !Y.surucu.Aracta && O.Mantik.hal == HareketHali.Yer && O.Mantik.yuruyus.tir == null; }
        /// <summary>Kıyıdan, iskeleden ya da yüzerken binilebilecek gemi.</summary>
        internal Gemi Yakin() { var p = O.Govde.pos; if (L.Count == 0 || Var || p.y > 8 || !Uygun()) return null; foreach (var g in L) { if (g.hal != 0 || Math.Abs(g.x - p.x) > 45 || Math.Abs(g.z - p.z) > 45 || g.Uzaklik(p.x, p.z) >= GemiHesap.Bin - .6) continue; int n = 0; foreach (int u in g.kol) if (u >= 0) { if (M.Dusman(u)) return null; n++; } if (n < GemiHesap.KoltukSayisi) return g; } return null; }
        internal void Kullan() { if (Simdi - _basT < .5) return; if (Var) { _basT = Simdi; M.GemidenIn(); return; } var g = Yakin(); if (g == null) return; _basT = Simdi; M.GemiyeBin(g.i); }
        /// <summary>Yer düğmesi: 0 dümen, 1 baş topu, 2 kıç topu, 3 güverte.</summary>
        public void KoltukSec(int i)
        {
            var g = gemi; if (g == null || O.Govde.yarali) return; if (i < 3) { if (Koltuk == i) return; if (g.kol[i] >= 0) { Yazi("Bu yer dolu", 1.2f); return; } M.GemiKoltugu(i); return; }
            if (Tur == 2) { M.GemiKoltugu(-1); return; } for (int j = 3; j < g.kol.Length; j++) if (g.kol[j] < 0) { M.GemiKoltugu(j); return; } Yazi("Güvertede yer yok", 1.2f);
        }
        void GazVer(int i) { if (Dumende) _gaz = GemiHesap.YolGazi[i]; } void DisDegis() { if (Dumende) _dis = !_dis; }
        void Gir(Gemi g, int k) { var p = O.Govde; O.Mantik.yuzme.Birak(p); p.suda = false; O.Mantik.yuruyus.tir = null; Basla(Tut, true); gemi = g; _gaz = 0; _dis = !Fpp; SesCalar.Cal("ekipman_1", .5f); Yerles(k); }
        void Yerles(int k)
        {
            var p = O.Govde; var g = gemi; Koltuk = k; _tT = Simdi; _basili = O.Kontrol.Ates; _bekle = 0; _sVar = false; _cpVar = false; N.Kapat(); _hT = _sT = 0; _gA = _gE = _sG = _sD = 9; int t = Tur;
            if (t == 1) { var q = g.K[k - 1]; _ha = _A = q.ca = q.a; _he = _E = q.ce = q.e; N.Ac(3, 8); p.yaw = g.yaw + GemiHesap.KuleW[k - 1] + _A + HM.PI; Yazi(Application.isMobilePlatform ? "Sürükle: kuleyi çevir · 3x düğmesi ya da iki parmak: yaklaştır" : "Fare: kuleyi çevir · Sol tık: ateş · Teker: yaklaştır · 1-4: yer değiştir", 3.2f); }
            else { p.yaw = g.yaw + HM.PI; if (t == 0) { N.Ac(1, 8); _gaz = 0; Yazi(Application.isMobilePlatform ? "Çubuk: yana dümen, ileri-geri makine · Sağdaki telgraftan hız seç" : "W-S: makine · A-D: dümen · V: köprü / dış görüş · 1-4: yer değiştir", 3.6f); } else Yazi("Güvertedesin · soldaki düğmelerden yer değiştir", 2.4f); } p.pitch = t != 0 ? 0 : -.16; _sonY = p.yaw; _sonP = p.pitch;
        }
        void Kapa() { if (!Var) return; gemi = null; var p = O.Govde; Bitir(p.yasiyor && !p.yarali); if (Y.durum != null) Y.durum.gemi.var = false; }
        internal void Birak() { if (Var) { M.GemidenIn(); Kapa(); } }

        // ---- yerel oyuncunun karesi: yürüme ve zemin işlenmez, gövde koltuğundadır
        HareketDurumu Tut(float dt, HareketDurumu d)
        {
            var p = O.Govde; var g = gemi; if (g == null || !p.yasiyor || Y.surucu.Aracta || O.Mantik.hal != HareketHali.Yer) { Kapa(); return d; } double n = Simdi; int t = Tur; var In = O.Girdi; if (!p.yarali && n - _t0 > .5 && !Sirtta && Sirtla != null) { _sirtli = true; Sirtla(true); } double dw = g.w * dt; if (t != 1) p.yaw += dw;
            if (t == 1 && !p.yarali)
            {
                int ku = Koltuk - 1; var k = g.K[ku]; double du = N.Duy * .9, dy = HM.Sar(p.yaw - _sonY), dp = p.pitch - _sonP; _ha = HM.Kis(_ha + HM.Kis(dy, -.6, .6) * du - dw, -GemiHesap.Yon, GemiHesap.Yon); /* gemi dönerken nişan hedefte kalır */ _he = HM.Kis(_he + HM.Kis(dp, -.6, .6) * du * .6, GemiHesap.Az, GemiHesap.En); double en = GemiHesap.Don * dt, k9 = 1 - Math.Exp(-dt * 9); _A = HM.Kis(_A + HM.Kis((_ha - _A) * k9, -en, en), -GemiHesap.Yon, GemiHesap.Yon); _E = HM.Kis(_E + HM.Kis((_he - _E) * k9, -en, en), GemiHesap.Az, GemiHesap.En); k.a = k.ca = _A; k.e = k.ce = _E; p.yaw = g.yaw + GemiHesap.KuleW[ku] + _A + HM.PI; p.pitch = 0;
                _cev += Math.Abs(HM.Kis((_ha - _A) * k9, -en, en)); if (_cev > .05) { _cev = 0; SesCalar.Cal("bos_tetik", .10f, .5f); } if (n - _hT > .12 && (Math.Abs(_A - _gA) > .0006 || Math.Abs(_E - _gE) > .0006)) { _hT = n; _gA = _A; _gE = _E; M.GemiNisanla(_A, _E); }
                bool bas = O.Kontrol.Ates; if (!bas) _basili = false; if (bas && !_basili && n - _tT > .5) { if (n >= k.hz && k.n > 0 && n > _bekle) { _bekle = n + .7; M.GemiAt(_A, _E); } else if (n > _bekle) { _bekle = n + .7; SesCalar.Cal("bos_tetik", .5f); Yazi(k.n <= 0 ? "Cephane bitti · gemi yerine dönünce dolar" : "Kule dolduruluyor", 1f); } _basili = true; }
            }
            if (t == 0 && !p.yarali)
            {   // makine: çubuk ileri-geri itilince kol yürür ve orada kalır; 0'da bir an durur
                double mx = HM.Kis(In.cubukX + In.tusX, -1, 1), my = HM.Kis(In.cubukY + In.tusY, -1, 1); _gaz = GemiHesap.Gaz(_gaz, my, dt, ref _gB); double dm = Math.Abs(mx) > .12 ? mx : 0; if (n - _sT > .1 && (Math.Abs(_gaz - _sG) > .01 || Math.Abs(dm - _sD) > .04 || n - _sT > 1.5)) { _sT = n; _sG = _gaz; _sD = dm; M.GemiSur(_gaz, dm); }
            }
            Oturt(); p.vy = 0; p.hiz = 0; p.yerde = true; p.suda = false; p.durus = 0; p.legYaw = 0; p.kok = t != 0 ? p.yaw + HM.PI : g.yaw; _sonY = p.yaw; _sonP = p.pitch; if (!p.yarali) d.hal = GovdeHali.Yer; d.yerde = true; d.dikeyHiz = 0; d.el = ElHali.Bos; d.kok = p.kok; d.yaw = p.yaw; d.pitch = p.pitch; d.com = d.yerdelik = 0; d.hedefHiz = 0; d.HizYaz(0, 0); return d;
        }
        void Oturt() { var q = GemiHesap.Kol[Koltuk]; gemi.m.Nokta(q[0], q[1], q[2], O.Govde.pos); }

        // ---- her kare: gemiler yürür, yerel oyuncu koltuğuyla gider (OyuncuHareket bundan önce çalışır)
        internal void Kare(float dt)
        {
            Isler(dt); if (L.Count == 0) return; double z = Simdi; var c = SurusEfekt.KameraYeri; for (int i = 0; i < L.Count; i++) { var g = L[i]; g.Kare(dt, z, gemi == g ? Koltuk - 1 : -1); g.u = g.hal == 2 ? 1e9 : Vector3.Distance(c, U(g.x, 4, g.z)); } if (Var) { Oturt(); O.AracYeriYaz(); Tuslar(); }
        }
        void Tuslar()
        {
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            var t = Keyboard.current; if (t == null) return; if (t.digit1Key.wasPressedThisFrame) KoltukSec(0); else if (t.digit2Key.wasPressedThisFrame) KoltukSec(1); else if (t.digit3Key.wasPressedThisFrame) KoltukSec(2); else if (t.digit4Key.wasPressedThisFrame) KoltukSec(3); else if (t.vKey.wasPressedThisFrame) DisDegis();
#endif
        }

        /// <summary>LateUpdate: çizim, uçan mermiler, kamera ve gösterge. bu: yerel dürbünün büyütmesi.</summary>
        internal void KareSonu(float dt)
        {
            if (L.Count == 0) return; var H = Harita; float bu = Mathf.Min(3f, Y.Buyutme), l0 = (Application.isMobilePlatform ? 62f : 100f) * bu, l1 = (Application.isMobilePlatform ? 210f : 330f) * bu; bool hazir = H != null && H.ParcaVar("Ganbot"); _kopuk.Basla();
            for (int i = 0; i < L.Count; i++)
            {
                var g = L[i]; if (g.hal == 2) continue; int d = gemi == g ? 0 : g.u - 20 < l0 ? 0 : g.u < l1 ? 1 : 2;
                if (hazir) { H.ParcaKoy("Ganbot", d, g.m.Parca(), d > 1); for (int t = 0; t < 2; t++) { var k = g.KuleM(t); H.ParcaKoy("GanbotKule", d, k.Parca(), d > 1); H.ParcaKoy("GanbotNamlu", d, g.NamluM(t, k).Parca(), d > 1); } _kopuk.Gemi(g, Simdi); Dumanla(H, g, dt); }
                if (Math.Abs(g.v) > 1.5 && g.u < 130 && (g.sT -= dt) <= 0) { g.sT = 1.1; g.m.Nokta(0, .5, 30, _p); SesCalar.Cal("su_kulac", U(_p), Mathf.Min(.8f, (float)Math.Abs(g.v) / 9f), .42f + Random.value * .08f, 160f, 18f); }
            }
            if (hazir) { H.KopukKoy(_kopuk.Bitir()); for (int i = 0; i < _fis.Length; i++) if (_fis[i].t > 0f) { _fis[i].t -= dt; H.AtesKoy(_fis[i].p, 3, 13f, 48 + i); } }
            int n = Y.agir.Ucus(_uc, _mr, 0, Y.agir.ObusMermisi, dt); for (int i = n; i < _mr.Length; i++) if (_mr[i] != null && _mr[i].gameObject.activeSelf) _mr[i].gameObject.SetActive(false); if (Var) { Kamera(dt); Gosterge(dt); }
        }

        // ---- kamera
        void Kamera(float dt)
        {
            var g = gemi; var p = O.Govde; int t = Tur; var B = Y.surucu.oturus; double f = 62; if (t == 1)
            {
                int ku = Koltuk - 1; double w = g.yaw + GemiHesap.KuleW[ku] + _A; f = N.Kare(dt); g.m.Nokta(0, GemiHesap.KuleY[ku] + 2.72, GemiHesap.KuleZ[ku], _p); _p.x += Math.Sin(w) * .35; _p.z += Math.Cos(w) * .35; var a = U(_p); double h = Yukselis(a, _E); _cp = _cpVar ? _cp + (h - _cp) * (1 - Math.Exp(-dt * 9)) : h; _cpVar = true; double at = g.K[ku].at, tp = at < .6 ? Math.Sin(at * 55) * .007 * (1 - at / .6) : 0; N.Cam(true); B.BasGizle(false); Koy(a, KameraKontrol.Bakis(w + HM.PI, _cp + tp), f, true, dt); return;
            }
            if (t == 0 && !_dis) { f = N.Kare(dt); bool zo = N.b > 1.25; g.m.Nokta(0, 10.12, 10.35, _p); /* pusulanın önü: brandanın üstünden baş üstü görünür */ N.Cam(zo); B.BasGizle(true); Koy(U(_p), KameraKontrol.Bakis(p.yaw, HM.Kis(p.pitch, -1.1, .9)), f, zo, dt); return; }
            bool dumen = t == 0; N.Cam(false); var q = GemiHesap.Kol[Koltuk]; if (!dumen && Fpp) { B.BasGizle(true); g.m.Nokta(q[0], q[1] + 1.66, q[2], _p); Koy(U(_p), KameraKontrol.Bakis(p.yaw, HM.Kis(p.pitch, -1.1, .9)), 66, false, dt); return; }
            B.BasGizle(false); double R = dumen ? 50 : 5.2, eg = HM.Kis(p.pitch + (dumen ? -.06 : 0), -1, dumen ? .02 : .35), cy = Math.Cos(eg); if (dumen) { _q.x = g.x; _q.y = 7.5; _q.z = g.z; } else g.m.Nokta(q[0], q[1] + 1.7, q[2], _q); double ax = _q.x + Math.Sin(p.yaw) * cy * R, ay = Math.Max(1.2, _q.y - Math.Sin(eg) * R), az = _q.z + Math.Cos(p.yaw) * cy * R, ty = Y.dunya.Zemin(ax, az, 200) + 1.2; if (ay < ty && Y.dunya.Derin(ax, az) < .1) ay = ty; var v = U(ax, ay, az); Koy(v, Quaternion.LookRotation(U(_q) - v), dumen ? 60 : 64, false, dt); if (dumen && N.hb > 1.25) _dis = false; // dürbün açılınca köprüye geçer
        }

        // ---- göstergeler
        void Gosterge(float dt)
        {
            var D = Y.durum; if (D == null) return; var g = gemi; int t = Tur; double n = Simdi; var G = D.gemi; G.var = true; G.koltuk = Koltuk; G.tur = t; G.can = g.can; G.hiz = (int)HM.Yuvarla(Math.Abs(g.v * 1.944)); G.rota = GemiHesap.Rota(g.yaw); G.dumen = (int)HM.Yuvarla(g.d * 30); G.yol = GemiHesap.YolSirasi(_gaz); G.dis = _dis; G.dolu = 0; for (int i = 0; i < 3 && i < g.kol.Length; i++) if (g.kol[i] >= 0) G.dolu |= 1 << i; G.uyari = g.hal != 0 ? "GEMİ BATIYOR · ATLA!" : t == 0 && g.s ? "SIĞ SU · MAKİNE YAVAŞLIYOR" : g.can < 35 ? "GÖVDE AĞIR HASARLI" : ""; if (G.koltukSec == null) { G.koltukSec = KoltukSec; G.gazVer = GazVer; G.disDegis = DisDegis; }
            if (t == 1)
            {
                int ku = Koltuk - 1; var k = g.K[ku]; if (_tab == null) _tab = Nisan15.MesafeTablosu(GemiHesap.V, GemiHesap.G, 1100, 50, 6); if ((_es -= dt) <= 0f || !_sVar) { _es = .08f; _sVar = true; GemiHesap.Yol(Y.dunya, g, ku, _A, _E, _s); } N.Ciz(g.yaw + GemiHesap.KuleW[ku] + _A, _cpVar ? _cp : _E, _E, _tab); double q = HM.Kis(1 - (k.hz - n) / GemiHesap.Dol, 0, 1);
                D.havan = new HavanGostergesi { var = true, tur = AgirTuru.GemiTopu, durbunde = true, mermi = k.n, enCok = GemiHesap.Mermi, hazir = q >= 1 && k.n > 0, dolum = (float)q, uzaklik = Mathf.Round((float)HM.Boy(_s.tx - g.x, _s.tz - g.z)), yukselis = (float)(_E * Mathf.Rad2Deg), yon = WebKoordinat.Yon((float)(g.yaw + GemiHesap.KuleW[ku] + _A)), isaretVar = true, isaret = Halka(GemiHesap.Yaricap, dt), dugme = k.n <= 0 ? "BİTTİ" : q >= 1 ? "ATEŞ" : "DOLUYOR" }; return;
            }
            _nisan.HalkaGizle(); D.havan = new HavanGostergesi { var = true, tur = t == 0 ? AgirTuru.GemiDumen : AgirTuru.GemiGuverte, durbunde = N.Acik, dugme = "" }; if (t == 0 && N.Acik) N.Ciz(O.Govde.yaw + HM.PI, O.Govde.pitch, null, null);
        }

        // ---- etkiler
        // su sütunu: denize düşen merminin duman düzeni (13 sn'lik döngüsü, x en çok 1,4 m kaydırılarak tam düşüş anına getirilir)
        struct Fis { public Vector3 p; public float t; } readonly Fis[] _fis = new Fis[8]; int _fs; static double Kesir(double v) => v - Math.Floor(v);
        void Sutun(double x, double z)
        {
            var v = U(x, .1, z); float d = Vector3.Distance(v, SurusEfekt.KameraYeri); var H = Harita; if (H != null) H.SuIzi(v, 3f); Sonra(d > 30f ? d / 340f : 0f, () => { SesCalar.Cal("su_sicrama", v, 1.6f, .55f, 900f, 60f); SesCalar.Cal("patlama", v, .55f, .62f, 900f, 45f); }); if (d < 60f && O.kamera != null) O.kamera.Sars(.2f * (1f - d / 60f), .4f);
            double f = Kesir(1.002 - Kesir(HaritaIsik.Zaman15 / 13.0) - Kesir(x * .371 + z * .173)); if (f > .5) f -= 1; ref var q = ref _fis[_fs++ % 8]; q.t = 2.7f; q.p = U(x + f / .371, .2, z);
        }
        static readonly Color CAtis = SurusEfekt.Hex(0xa9a297), CBaca = SurusEfekt.Hex(0x2b2927), CBuhar = SurusEfekt.Hex(0x8b8782);
        void AtisEfekt(AgirMermi s)
        {
            var v = U(s.x0, s.y0, s.z0); float d = Vector3.Distance(v, SurusEfekt.KameraYeri); Sonra(d > 25f ? d / 340f : 0f, () => { SesCalar.Cal("obus_at", v, 1.6f, .86f + Random.value * .06f, 2000f, 85f); if (d < 60f && O.kamera != null) O.kamera.Sars(.5f * (1f - d / 75f), .6f); }); var E = SurusEfekt.Al(); if (E == null) return; var w = v; float or = Icine(ref w); var e = U(s.vx, s.vy, s.vz).normalized; bool cok = d < 260f; E.Duman(SurusGoz.Alev, w, 2.8f * or, .14f, Color.white, 0f, 0f, 1f, true); E.Duman(SurusGoz.Alev, w + e * (1.5f * or), 1.9f * or, .11f, Color.white, 0f, 0f, 1f, true);
            for (int i = 0; i < (cok ? 9 : 4); i++) E.Duman(SurusGoz.Duman, w + e * ((.4f + i * .8f) * or) + new Vector3(Random.Range(-.4f, .4f), Random.Range(-.18f, .42f), Random.Range(-.4f, .4f)) * or, (1.7f + i * .3f) * or, Random.Range(1.8f, 3.4f), CAtis, .6f, .8f, .62f);
        }
        void Dumanla(HaritaAkisi H, Gemi g, float dt)
        {
            if (g.u > 900) return; var E = SurusEfekt.Al(); double yan = g.hal == 1 ? 1 : g.can < 35 ? .6 : g.can < 60 ? .2 : 0; g.dT -= dt * (.35 + HM.Kis(Math.Abs(g.v) / 5 + Math.Abs(g.g) * .5, 0, 1.4) * 1.5) * (g.u > 300 ? .4 : 1);
            if (g.dT <= 0 && g.hal == 0) { g.dT = .55; g.bc = 1 - g.bc; var q = GemiHesap.Baca[g.bc]; g.m.Nokta(q[0], q[1], q[2], _p); var v = U(_p); float or = Icine(ref v); bool yk = Math.Abs(g.g) > .1 || Math.Abs(g.v) > 1; if (E != null) E.Duman(SurusGoz.Bulut, v, (yk ? 2.7f : 1.2f) * or, yk ? 5f : 2.6f, yk ? CBaca : CBuhar, .5f, 2.1f * or, yk ? .9f : .3f); }
            if (yan < .6) { if (yan > 0 && (g.yT -= dt) <= 0) { g.yT = .5; g.m.Nokta(1, 6, -3, _p); if (E != null) E.Duman(SurusGoz.Bulut, U(_p), 2.4f, 4f, CBaca, .5f, 2.6f, .75f); } return; }
            // yangın: güvertede beş ateş ve üç duman kaynağı; suya giren kaynak söner
            for (int i = 0; i < GemiHesap.Yangin.Length; i++) { var q = GemiHesap.Yangin[i]; g.m.Nokta(q[0], q[1], q[2], _p); if (_p.y >= (q[3] == 1 ? .4 : -.5)) H.AtesKoy(U(_p), (int)q[3], (float)(q[4] * (g.hal == 1 ? 1 : .6)), g.i * 8 + i); }
        }

        // ---- öteki oyuncular, çarpışma ve harita
        /// <summary>Gemideki kişinin güvertedeki yeri (ağ konumu ile gemi arasında titremesin). dumen: yönü geminin yönüdür (Unity derecesi).</summary>
        internal bool Kisi(int no, out Vector3 yer, out bool dumen, out float yon) { yer = default; dumen = false; yon = 0f; if (!_kisi.TryGetValue(no, out var q)) return false; var g = L[q.x]; if (g.hal == 2) return false; var o = GemiHesap.Kol[q.y]; g.m.Nokta(o[0], o[1], o[2], _p); yer = U(_p); dumen = q.y == 0; yon = WebKoordinat.Yon((float)g.yaw); return true; }
        /// <summary>Kişi bir gemidedir (asker sesleri, harita).</summary>
        public bool Gemide(int no) => _kisi.ContainsKey(no);
        public double Isin(double ox, double oy, double oz, double dx, double dy, double dz, double en) => GemiHesap.Isin(L, ox, oy, oz, dx, dy, dz, en);
        public void It(Nokta p, double r, double y) => GemiHesap.It(L, p, r, y);
        internal void Haritaya(List<HaritaNoktasi> H)
        {
            foreach (var g in L) { if (g.hal == 2) continue; bool dost = false; foreach (int u in g.kol) if (u >= 0 && !M.Dusman(u)) dost = true; H.Add(new HaritaNoktasi { tur = "gemi", konum = U(g.x, 0, g.z), yon = WebKoordinat.Yon((float)g.yaw), sonuk = g.hal != 0, benim = g == gemi, dost = dost }); } if (Var && Tur == 1 && _sVar) H.Add(new HaritaNoktasi { tur = "nisan", konum = U(_s.tx, _s.ty, _s.tz), yon = (float)GemiHesap.Yaricap, kaynak = U(gemi.x, 0, gemi.z), kaynakVar = true });
        }
    }
}
