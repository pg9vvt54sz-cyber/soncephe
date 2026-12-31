using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Arac;
using SonCephe.Web.Hareket;
using UnityEngine;

namespace SonCephe.Web.Surus
{
    /// <summary>
    /// Araç kamerası (arac.js kamera, hava51.js kamera ve bombaKam, tank52.js, tarama83.js, top51.js kamera): 3. şahıs, sürücü ve yolcu gözü, tankın yarığı, kubbesi ve dürbünü, taramacının omzu ve nişangâhı, uçaktan bomba izleme.
    /// Sarkıp nişan alan yolcuda yaya kamerası çalışır.
    /// </summary>
    public sealed class AracKamera
    {
        readonly AracYonetici Y; double _d, _fov = 60, _tUz; bool _tAcik; AracNesne _son; int _kip = -1; Transform _yarik, _kubbe; readonly Material[] _kesM = new Material[2]; readonly List<KeyValuePair<Renderer, Material>> _kesilen = new List<KeyValuePair<Renderer, Material>>(); readonly Nokta _n = new Nokta();
        /// <summary>Tankın nişan dürbünü açık: arayüz aralık çizgilerini çizer (uzaklık: AracAtesi.silah.uzak).</summary>
        public bool Durbun { get; private set; } /// <summary>Uçaktan düşen bomba izleniyor.</summary>
        public bool BombaBakis => Y.ates.bombaKamera.Acik;

        internal AracKamera(AracYonetici y) { Y = y; _ = Yukle(); }
        GameObject _yK, _kK; Material _kes; bool _bitti;
        async Task Yukle() { _yK = await Icerik.Al<GameObject>("Agir/Tank_Yarik"); _kK = await Icerik.Al<GameObject>("Agir/Tank_Kubbe"); _kes = await Icerik.Al<Material>("Malzeme/Surus_TankKes"); }
        internal void Sil() { _bitti = true; Gizle(); if (_yarik != null) UnityEngine.Object.Destroy(_yarik.gameObject); if (_kubbe != null) UnityEngine.Object.Destroy(_kubbe.gameObject); foreach (var m in _kesM) if (m != null) UnityEngine.Object.Destroy(m); if (_yK != null) Icerik.Birak<GameObject>("Agir/Tank_Yarik"); if (_kK != null) Icerik.Birak<GameObject>("Agir/Tank_Kubbe"); if (_kes != null) Icerik.Birak<Material>("Malzeme/Surus_TankKes"); }

        // ---- yardımcılar
        internal static Quaternion KasaDon(AracDurum d) { var M = AracUzay.Kasa(d, false); return Quaternion.LookRotation(new Vector3(-(float)M.a02, (float)M.a12, (float)M.a22), new Vector3(-(float)M.a01, (float)M.a11, (float)M.a21)); }
        Vector3 Nokta3(UzayM m, double x, double y, double z) { m.Nokta(x, y, z, _n); return new Vector3(-(float)_n.x, (float)_n.y, (float)_n.z); }
        static double E(double dt, double r) => HM.Pay(dt, r);
        float Isin(Vector3 o, Vector3 d, double en) => (float)Y.dunya.Isin(-o.x, o.y, o.z, -d.x, d.y, d.z, en);
        float Zemin(Vector3 p) => (float)Y.dunya.Zemin(-p.x, p.z, p.y);
        /// <summary>Aracın yatması bakışa k oranında geçer.</summary>
        Quaternion Yatik(AracDurum d, float k) => Quaternion.Slerp(Quaternion.identity, KasaDon(d) * Quaternion.Inverse(Quaternion.Euler(0f, -(float)d.yaw * Mathf.Rad2Deg, 0f)), k);
        // bakışın tersine giden kamera kolu: web (sin y·cos p, −sin p + ek, cos y·cos p)
        static Vector3 Geri(double yaw, double p, double ek) => new Vector3(-(float)(Math.Sin(yaw) * Math.Cos(p)), (float)(-Math.Sin(p) + ek), (float)(Math.Cos(yaw) * Math.Cos(p))).normalized;

        /// <summary>Araçtan inince: açılan iç görünüşler kapanır.</summary>
        internal void Birak() { Gizle(); if (_son != null && _son.gor != null) _son.gor.Icine(false); _son = null; Durbun = false; _d = 0; _tAcik = false; if (Y.oyuncu.kamera != null) { Y.oyuncu.kamera.yayaKamerasi = false; Y.oyuncu.kamera.Sifirla(); } }
        void Gizle() { if (_yarik != null) _yarik.gameObject.SetActive(false); if (_kubbe != null) _kubbe.gameObject.SetActive(false); Kes(null, 0); if (_kip == 1 && _son != null && _son.gor != null) KuleGor(_son.gor, true); _kip = -1; }
        static void KuleGor(AracGorunum g, bool ac) { if (g.KuleT != null && g.KuleT.gameObject.activeSelf != ac) g.KuleT.gameObject.SetActive(ac); }

        /// <summary>kes: 1 gövdenin göz gerisi, 2 kulenin kubbesi çizilmez (tank52.js kesM).</summary>
        void Kes(AracGorunum g, int kes)
        {
            for (int i = 0; i < _kesilen.Count; i++) if (_kesilen[i].Key != null) _kesilen[i].Key.sharedMaterial = _kesilen[i].Value; _kesilen.Clear(); if (g == null || kes == 0 || _kes == null) return; string on = kes == 1 ? "govde_LOD" : "kule_LOD";
            foreach (var r in g.GetComponentsInChildren<Renderer>(true))
            {
                if (!r.name.StartsWith(on, StringComparison.Ordinal)) continue; var a = r.sharedMaterial; if (a == null) continue; var m = _kesM[kes - 1]; if (m == null) { m = _kesM[kes - 1] = new Material(_kes) { name = "TankKes" + kes }; m.CopyMatchingPropertiesFromMaterial(a); m.SetFloat("_Kes", kes); }
                _kesilen.Add(new KeyValuePair<Renderer, Material>(r, a)); r.sharedMaterial = m;
            }
        }
        // kip 1 şoför yarığı, 2 kubbe, 3 dürbün
        void Ic(AracNesne v, int kip)
        {
            if (_kip == kip && _son == v && (kip == 3 || _kesilen.Count > 0 || _kes == null || v.d.bil.makineli)) return; Gizle(); _kip = kip; if (v.gor == null) { _kip = -1; return; }
            if (kip == 1) { if (_yarik == null && _yK != null) _yarik = UnityEngine.Object.Instantiate(_yK).transform; if (_yarik != null) { _yarik.gameObject.SetActive(true); _yarik.SetParent(v.gor.Kasa, false); _yarik.localPosition = v.d.bil.makineli ? new Vector3(-.42f, 1.54f, 1.66f) : new Vector3(0f, 1.56f, .95f); _yarik.localRotation = Quaternion.identity; } if (!v.d.bil.makineli) { Kes(v.gor, 1); KuleGor(v.gor, false); } }
            else if (kip == 2) { if (_kubbe == null && _kK != null) _kubbe = UnityEngine.Object.Instantiate(_kK).transform; if (_kubbe != null) { _kubbe.gameObject.SetActive(true); _kubbe.SetParent(v.gor.KuleT, false); _kubbe.localPosition = new Vector3(0f, .92f, 0f); _kubbe.localRotation = Quaternion.identity; } Kes(v.gor, 2); }
        }
        /// <summary>Görünüm silinmeden önce: iç mekân parçaları onunla birlikte yok olmasın.</summary>
        internal void GorunumGidiyor(AracGorunum g) { if (_yarik != null && _yarik.IsChildOf(g.transform)) { _yarik.SetParent(null, false); _yarik.gameObject.SetActive(false); } if (_kubbe != null && _kubbe.IsChildOf(g.transform)) { _kubbe.SetParent(null, false); _kubbe.gameObject.SetActive(false); } _kesilen.Clear(); _kip = -1; }

        // ---- kare
        internal void Kare(float dt)
        {
            var S = Y.surucu; var o = Y.oyuncu; var K = o.kamera; if (K == null) return; var v = S.arac; if (v == null) { if (_son != null) Birak(); return; } if (_son != v) { if (_son != null) Birak(); _son = v; _fov = K.Fov; }
            var d = v.d; var p = o.Govde; int s = S.koltuk; bool bir = o.baglam.fpp, ads = o.Kontrol.Nisan; var goz = o.Kontrol.goz; float gy = goz.Acik ? (float)goz.y : 0f, gp = goz.Acik ? (float)goz.p : 0f; var bak = KameraKontrol.Bakis(p.yaw, p.pitch); Durbun = false; K.yayaKamerasi = false; double h = Math.Abs(d.speed) / (d.max > 0 ? d.max : 20);
            Vector3 yer; Quaternion don; bool gizli; if (d.bil.makineli && Tarama(v, s, bir, bak, dt, gy, out yer, out don, out gizli)) { Yaz(yer, don, gy, gp, gizli, false, dt); return; }
            if (d.Siper && !d.bil.makineli && Tank(v, s, bir, bak, dt, gy, out yer, out don)) { Yaz(yer, don, gy, gp, true, false, dt); return; } if (_kip >= 0) Gizle();
            if (d.olcu.kuleTop && !d.Siper && s == 1 && bir) { Ic(v, false); bool col = d.gor == "ZirhliArac"; var g = AracUzay.Kule(d); yer = Nokta3(g, .34, col ? 1.02 : (d.olcu.kuleP != null ? d.olcu.kuleP[1] : .3) + .72, col ? .80 : .75); Fov(52, 8, dt); Yaz(yer, bak, gy, gp, true, false, dt); return; }
            if (d.Hava) { Hava(v, s, bir, bak, h, dt, gy, gp); return; } bool dis = s > 0 && S.sarkma.sark > .55; if (dis && (bir || ads)) { Ic(v, false); S.oturus.BasGizle(false); K.yayaKamerasi = true; _fov = K.Fov; return; }
            if (bir) Birinci(v, s, h, dt, gy, gp); else Ucuncu(v, s, dis, bak, h, dt);
        }
        void Ic(AracNesne v, bool ac) { if (v.gor != null) v.gor.Icine(ac); }
        void Fov(double h, double hiz, float dt, double yapis = 0) { _fov = yapis > 0 && Math.Abs(_fov - h) < yapis ? h : _fov + (h - _fov) * E(dt, hiz); }
        void Yaz(Vector3 yer, Quaternion don, float gy, float gp, bool gizli, bool basGizli, float dt)
        {
            var K = Y.oyuncu.kamera; var yon = don * Vector3.forward; if (gy != 0f || gp != 0f) don = Quaternion.AngleAxis(-gy * Mathf.Rad2Deg, Vector3.up) * don * Quaternion.AngleAxis(-gp * Mathf.Rad2Deg, Vector3.right); K.Fov = (float)_fov; Y.surucu.oturus.BasGizle(basGizli); K.DisaridanYaz(yer, don, yer, yon, gizli, dt);
        }
        static double Taban(OyuncuHareket o) => Gorus.TabanFov(o.baglam.fpp, KontrolAyari.FovT, KontrolAyari.FovF);
        bool GovdeGorunur(AracNesne v, int s) => Binis.Gorunur(v.d, s, Y.surucu.sarkma.sark, Y.surucu.oturus.Binme);

        void Birinci(AracNesne v, int s, double h, float dt, float gy, float gp)
        {
            var d = v.d; var o = Y.oyuncu; var p = o.Govde; var k = d.bil.koltuk[s]; double kx = -k.yer.x, ky = k.yer.y, kz = k.yer.z, kon = s < d.olcu.yon.Length ? d.olcu.yon[s] : 0; bool moto = d.Motor, sark3 = k.sark == 3, per = d.bil.kapali && k.sark == 2 && s > 0, icv = d.bil.icUst > 0f;
            if (moto && s == 0) { double q = HM.Sar(p.yaw - d.yaw - HM.PI); if (Math.Abs(q) > 1.65) p.yaw = d.yaw + HM.PI + Math.Sign(q) * 1.65; } Ic(v, !moto && !per && !sark3); bool gor = !per && (!d.bil.kapali || s == 0 || sark3) && Math.Abs(HM.Sar(p.yaw + gy - d.yaw - kon - HM.PI)) < (kon != 0 ? .7 : 1.12);
            var M = AracUzay.Kasa(d); Vector3 yer; if (moto) { var g = d.olcu.goz; yer = Nokta3(M, kx, s > 0 ? ky + .8 : g != null ? g[0] : 1.66, s > 0 ? kz - .02 : g != null ? g[1] : -.3); } else if (per) { yer = Nokta3(M, kx, d.olcu.hgt + .22, kz); if (d.olcu.kuleTop) yer.y = Mathf.Max(yer.y, KuleUst(v) + .12f); }
            else if (d.olcu.gozA != null) yer = Nokta3(M, kx, d.olcu.gozA[0], d.olcu.gozA[1]); else yer = Nokta3(M, kx, icv ? Math.Min(ky + (d.olcu.kok ? .71 : .74), d.bil.icUst - (d.olcu.kok ? .10 : .07)) : ky + .84, kz + (sark3 ? -.12 : icv ? d.olcu.kok ? .10 : .36 : .17));
            Fov((moto ? 78 : 72) + h * 5 + (d.tur ? 5 : 0), 8, dt); Yaz(yer, Yatik(d, moto ? .55f : .8f) * KameraKontrol.Bakis(p.yaw, p.pitch), gy, gp, !gor, true, dt);
        }
        AracGorunum _kuG; float _kuY; float KuleUst(AracNesne v) { if (v.gor == null || v.gor.KuleT == null) return -99f; if (_kuG != v.gor) { _kuG = v.gor; float y = -99f; foreach (var r in v.gor.KuleT.GetComponentsInChildren<Renderer>(true)) y = Mathf.Max(y, r.bounds.max.y); _kuY = y - v.gor.transform.position.y; } return _kuY + (float)v.d.pos.y; }

        void Ucuncu(AracNesne v, int s, bool dis, Quaternion bak, double h, float dt)
        {
            var d = v.d; var o = Y.oyuncu; var p = o.Govde; Ic(v, false); bool agir = d.Agir, buyuk = d.olcu.olcek > 1; double uz = d.olcu.len * .5 + (d.Motor ? 3.4 : agir ? 5.6 : 4.3) /* PUBG Mobile gibi: araç kadrajın alt yarısında, önü açık */ * (buyuk ? 1.32 : 1) * o.Kontrol.ayar.tppUz + h * 1.1, yk = agir ? d.olcu.hgt * .82 : d.Motor ? 1.6 * d.olcu.olcek : d.Araba ? Math.Max(1.65 * d.olcu.olcek, d.olcu.hgt * .98) : 1.6, ust = agir ? .2 : .15, k = dis ? HM.Kis((Y.surucu.sarkma.sark - .55) / .4, 0, 1) : 0;
            Fov(Taban(o) + 3 + Math.Min(1, h) * 9 + (d.tur ? 6 : 0), 4, dt); var m = v.Konum + Vector3.up * (float)yk; if (dis) { double c = Math.Cos(p.yaw), n = Math.Sin(p.yaw); var om = new Vector3(-(float)(p.pos.x + c * .52), (float)p.pos.y + 1.72f, (float)(p.pos.z - n * .52)); m = Vector3.Lerp(m, om, (float)k); uz += (2.5 - uz) * k; }
            var g = Geri(p.yaw, Math.Max(-1.4, p.pitch - ust * (1 - k)), .06); double t = Isin(m, g, uz + .35), q = Math.Min(uz, Math.Max(1, t - .3)); _d = q < _d ? q : _d + (q - _d) * E(dt, 4); var y = m + g * (float)_d; float z = Zemin(y) + .28f; if (y.y < z) y.y = z;
            if (dis) { double cx = -y.x - d.pos.x, cz = y.z - d.pos.z, s1 = Math.Sin(d.yaw), c1 = Math.Cos(d.yaw), ax = Math.Abs(cx * c1 - cz * s1) - d.olcu.hx - .35, az = Math.Abs(cx * s1 + cz * c1) - d.olcu.hz - .35, b = HM.Kis(1 - Math.Max(ax, az) / .5, 0, 1); float tv = (float)(d.pos.y + d.olcu.hgt + .32); if (y.y < tv) y.y += (tv - y.y) * (float)b; }
            Yaz(y, bak, 0f, 0f, !GovdeGorunur(v, s), false, dt); // serbest bakışta araç kamerası dönmez (web)
        }

        void Hava(AracNesne v, int s, bool bir, Quaternion bak, double h, float dt, float gy, float gp)
        {
            var d = v.d; var o = Y.oyuncu; var p = o.Govde; bool hl = d.bil.hava == 1, ic = bir && s < (hl ? 2 : 1); var bk = d.bil.jet && s == 0 ? Y.ates.bombaKamera : null; bool bom = bk != null && bk.k > 0; if (ic && v.gor != null) v.gor.KokpitYeri(s); Ic(v, ic && !(bom && bk.k >= .12)); Vector3 yer; Quaternion don;
            if (bir)
            {
                var k = d.bil.koltuk[s]; var M = AracUzay.Kasa(d); yer = hl ? Nokta3(M, s < 2 ? 0 : -k.yer.x * 2.6, s == 1 ? 2.22 : s > 0 ? 2.55 : 2.62, s == 1 ? 5.2 : s > 0 ? k.yer.z : 3.5) : Nokta3(M, 0, k.yer.y + .82, k.yer.z + .10); don = Yatik(d, .6f) * bak; if (bom) Bomba(v, bk, 0f, -1f, ref yer, ref don); Fov(74 + h * 4, 8, dt); Yaz(yer, don, gy, gp, true, false, dt); return;
            }
            Fov(Taban(o) + 4 + Math.Min(1, h) * 6, 5, dt); double k0 = hl ? 17 : d.bil.jet ? 23 : 12.5, k1 = hl ? 4.6 : d.bil.jet ? 4.2 : 3.2, uz = k0 * o.Kontrol.ayar.tppUz + h * 2.5; var m = v.Konum + Vector3.up * (float)k1; var g = Geri(p.yaw, p.pitch - .12, .04); double q = Math.Min(uz, Math.Max(2, Isin(m, g, uz + .4) - .35)); _d = q < _d ? q : _d + (q - _d) * E(dt, 4); yer = m + g * (float)_d; float z = Zemin(yer) + .35f; if (yer.y < z) yer.y = z; don = bak; if (bom) Bomba(v, bk, 9f, 8f, ref yer, ref don); Yaz(yer, don, 0f, 0f, !GovdeGorunur(v, s), false, dt);
        }
        // hava51.js bombaKam: uçağın yanından ya da altından düşen bombaya bakar; ekranın yukarısı uçağın gidiş yönüdür
        static void Bomba(AracNesne v, BombaKamerasi b, float yan, float ust, ref Vector3 yer, ref Quaternion don) { double s = Math.Sin(v.d.yaw), c = Math.Cos(v.d.yaw); var p = new Vector3(-(float)(v.d.pos.x + c * yan), (float)v.d.pos.y + ust, (float)(v.d.pos.z - s * yan)); var x = new Vector3(-(float)b.x.x, (float)b.x.y, (float)b.x.z); if ((x - p).sqrMagnitude < .01f) return; var q = Quaternion.LookRotation(x - p, new Vector3(-(float)s, 0f, (float)c)); float k = (float)b.Pay; yer = Vector3.Lerp(yer, p, k); don = Quaternion.Slerp(don, q, k); }

        // ---- siper tankı
        bool Tank(AracNesne v, int s, bool bir, Quaternion bak, float dt, float gy, out Vector3 yer, out Quaternion don)
        {
            yer = default; don = bak; var d = v.d; var S = Y.surucu; bool dur = S.AracSilahi && Y.oyuncu.Kontrol.nisanIstek; if (s > 1 || !dur && !bir) return false; var p = Y.oyuncu.Govde; Ic(v, false); if (dur) { Ic(v, 3); Durbun = true; yer = Nokta3(AracUzay.Kule(d), -.30, .46, 1.02); Fov(17.2, 16, dt, .4); return true; }
            if (s == 0) { Ic(v, 1); double q = HM.Kis(HM.Sar(p.yaw + gy - d.yaw - HM.PI), -1.2, 1.2); yer = Nokta3(AracUzay.Kasa(d), Math.Sin(q) * .06, 1.56, .95 + Math.Cos(q) * .05); Fov(66, 9, dt); } else { Ic(v, 2); double q = HM.Sar(p.yaw + gy - HM.PI - d.yaw - d.ky); yer = Nokta3(AracUzay.Kule(d), Math.Sin(q) * .20, .92, Math.Cos(q) * .20); Fov(60, 9, dt); }
            don = Yatik(d, .85f) * bak; return true;
        }

        // ---- taramalı siper aracı
        bool Tarama(AracNesne v, int s, bool bir, Quaternion bak, float dt, float gy, out Vector3 yer, out Quaternion don, out bool gizli)
        {
            yer = default; don = bak; gizli = true; var d = v.d; var o = Y.oyuncu; var p = o.Govde; if (s != 1 || d.bozuk)
            {
                _tAcik = false; if (s > 1 || d.bozuk) o.baglam.fpp = false; if (!o.baglam.fpp) return false; Ic(v, 1); double q = HM.Kis(HM.Sar(p.yaw + gy - d.yaw - HM.PI), -1.2, 1.2); yer = Nokta3(AracUzay.Kasa(d), .42 + Math.Sin(q) * .06, 1.54, 1.66 + Math.Cos(q) * .05); Fov(66, 9, dt); don = Yatik(d, .85f) * bak; return true;
            }
            if (_kip >= 0) Gizle(); if (o.Kontrol.nisanIstek || bir)
            {
                _tAcik = false; double cp = Math.Cos(p.pitch); AracUzay.Kasa(d).TersYon(-Math.Sin(p.yaw) * cp, Math.Sin(p.pitch), -Math.Cos(p.yaw) * cp, _n); double f = HM.Sar(Math.Atan2(_n.x, _n.z) - d.ky), g = Math.Asin(HM.Kis(_n.y, -1, 1)) - d.kp; if (Math.Abs(f) < .12 && Math.Abs(g) < .12) { d.ky = HM.Sar(d.ky + f); d.kp += g; if (v.gor != null) v.gor.Poz(d, 0f); }
                yer = Nokta3(AracUzay.Namlu(d), 0, .1835 + .03, -.44 - .36); Fov(o.Kontrol.nisanIstek ? 34 : 56, 16, dt, .3); don = Quaternion.LookRotation(bak * Vector3.forward, KasaDon(d) * Vector3.up); return true;
            }
            gizli = false; if (!_tAcik) { _tAcik = true; _tUz = .7; } _tUz += (1.42 - _tUz) * E(dt, 6); var a = Nokta3(AracUzay.Kule(d), .05, .92, -.10); a += new Vector3(-(float)Math.Cos(p.yaw) * .60f, .16f, -(float)Math.Sin(p.yaw) * .60f); var c = Geri(p.yaw, p.pitch, 0); double t = Isin(a, c, _tUz + .25), q2 = Math.Min(_tUz, Math.Max(.3, t - .2)); yer = a + c * (float)q2; float z = Zemin(yer) + .25f; if (yer.y < z) yer.y = z; Fov(Taban(o), 10, dt, .3); return true;
        }
    }
}
