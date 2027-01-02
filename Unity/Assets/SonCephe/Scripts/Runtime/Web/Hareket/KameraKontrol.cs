using System;
using UnityEngine;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Oyuncu kamerası (web/game.js updateCamera, aliKamera, applyLean; kamera105.js): omuz kamerası, birinci şahıs, nişanda göze geçiş, serbest bakış, eğilme, su altı, paraşüt, görüş açısı ve sarsıntı.
    /// Araçta kamerayı araç kolu sürer (OyuncuHareket.baglam.aracta).
    /// </summary>
    [RequireComponent(typeof(Camera)), DisallowMultipleComponent]
    public sealed class KameraKontrol : MonoBehaviour
    {
        Camera _k; readonly KameraTakip _tk = new KameraTakip(); double _goz = double.NaN, _gec, _sT, _sA, _dep, _basD; readonly Nokta _n = new Nokta(), _n2 = new Nokta(); float _fov = 60f; bool _gizli;
        /// <summary>Omuz kamerası sol omuzda · geri tepmenin kamerayı itişi (m) ve yatması (rad) · nişan büyütmesi (1: yok) · atış sonrası bekleme (sn).</summary>
        public bool omuzSol; public double tepme, tepmeYatis, tepmeSekme, buyutme = 1, atisBekleme;
        /// <summary>Karakterin gövdesi çizilmesin (birinci şahıs, dürbün ya da kamera gövdenin içinde).</summary>
        public event Action<bool> GovdeGizle; public bool GovdeGizli => _gizli;
        public double NisanGecis => _gec; /// <summary>Nişanın çıktığı yer ve yön: serbest bakışta da karakterin baktığı yer (mermi buradan hesaplanır).</summary>
        public Vector3 NisanYeri { get; private set; } public Vector3 NisanYonu { get; private set; } = Vector3.forward;
        /// <summary>Gözün gövdeye göre yeri verilirse birinci şahısta oraya biner (karakter modelinin göz kemiği).</summary>
        public Transform goz;

        void Awake() { _k = GetComponent<Camera>(); _k.nearClipPlane = .05f; Performans.RenkYonetici.KameraHazirla(_k); _fov = _k.fieldOfView; }
        void OnEnable() { Performans.KareYonetici.Kamera = _k; } void OnDisable() { if (ReferenceEquals(Performans.KareYonetici.Kamera, _k)) Performans.KareYonetici.Kamera = null; }
        readonly KameraHissi _his = new KameraHissi();
        /// <summary>Vuruldum: kamera merminin geldiği yana irkilir. yon: bakışa göre derece (0 ön, + sağ); NaN: bilinmiyor.</summary>
        public void Vuruldu(float hasar, float yon) => _his.Vuruldu(hasar, yon * Mathf.Deg2Rad);
        public void Sifirla() { _his.Sifirla(); _tk.Sifirla(); _goz = double.NaN; _gec = _dep = _basD = 0; _sT = _sA = 0; }
        /// <summary>Patlama ve ağır silah sarsıntısı. a: 0–1, t: sn.</summary>
        public void Sars(float a, float t) { _sA = Math.Max(_sA, a); _sT = Math.Max(_sT, t); }
        /// <summary>game.js explosion: 60 m'ye kadar uzaklıkla azalır.</summary>
        public void Patlama(Vector3 yer) => Sars(Mathf.Clamp01(1f - Vector3.Distance(transform.position, yer) / 60f) * .5f, .5f);

        /// <summary>Araç kamerası (Surus kolu) bunlarla aynı kamerayı sürer: araçta sarkıp nişan alan yolcuda yaya kamerası çalışır; öteki hâllerde yer, görüş açısı, sarsıntı ve gövde gizliliği dışarıdan yazılır.</summary>
        public bool yayaKamerasi, disKamera; public float Fov { get => _fov; set { _fov = value; _k.fieldOfView = value; } } public Camera Kamera => _k;
        /// <summary>Kareyi yazar ve sarsıntıyı ilerletir. nisanYeri: merminin ve nişangâhın çıktığı yer.</summary>
        public void DisaridanYaz(Vector3 yer, Quaternion don, Vector3 nisanYeri, Vector3 nisanYonu, bool govdeGizli, float dt)
        {
            NisanYeri = nisanYeri; NisanYonu = nisanYonu; if (_sT > 0) { float s = (float)(_sA * _sT); yer += new Vector3(UnityEngine.Random.Range(-s, s), UnityEngine.Random.Range(-s, s), UnityEngine.Random.Range(-s, s)); _sT -= dt; if (_sT <= 0) _sT = _sA = 0; }
            transform.SetPositionAndRotation(yer, don); if (govdeGizli != _gizli) { _gizli = govdeGizli; var e = GovdeGizle; if (e != null) e(govdeGizli); }
        }

        internal void Kare(OyuncuHareket o, float dt)
        {
            var b = o.baglam; if (disKamera || b.aracta && !yayaKamerasi) return; var M = o.Mantik; var p = M.p; var Y = M.yuruyus; var d = o.Durum; bool nis = o.Kontrol.Nisan, hava = b.havada, suda = p.suda && !hava, kapanik = !p.yasiyor || p.yarali;
            _dep += ((!hava && !nis && p.yasiyor && p.hiz > 4.6 && p.durus == 0 ? 1 : 0) - _dep) * HM.Pay(dt, 6); // hareket.js deparKam: koşarken görüş açısı az açılır
            _gec = HM.Kis(_gec + (nis ? dt / .10 : -dt / .15), 0, 1); double taban = Gorus.TabanFov(b.fpp, KontrolAyari.FovT, KontrolAyari.FovF), fh = Gorus.OptikFov(taban, nis || b.elDurbunu ? buyutme : 1) + (b.fpp ? 2.5 * _dep : 0) + (hava ? M.havaDurus.dal * 9 + M.havaDurus.il * 3 : 0); _fov += ((float)fh - _fov) * (float)HM.Pay(dt, Gorus.FovGecis); _k.fieldOfView = _fov; o.baglam.fovOran = _fov / taban;
            bool yaya = !hava && !suda && M.hal == HareketHali.Yer && Y.tir == null && p.yasiyor; _his.Kare(dt, yaya ? -Y.S.vx * Math.Sin(p.yaw) - Y.S.vz * Math.Cos(p.yaw) : 0, !yaya || Y.S.yerde, p.vy, yaya && !b.fpp && !nis && !p.yarali);
            double gw = suda ? (p.dalD > 0 ? DalisMotoru.Goz(p) : .75) - p.pos.y : M.hal == HareketHali.Merdiven ? 1.6 : Gorus.Goz[p.durus]; _goz = double.IsNaN(_goz) ? gw : _goz + (gw - _goz) * HM.Pay(dt, 17);
            Vector3 yer; Quaternion bak = Bakis(p.yaw, p.pitch), don = bak; bool icinde = (b.fpp || b.elDurbunu || nis && _gec >= .6) && !hava && p.yasiyor;
            if (icinde)
            {   // göz: duvara 20 cm'den çok yaklaşmaz
                if (goz != null && b.fpp && !nis) yer = goz.position; else yer = o.transform.position + Vector3.up * (float)(_goz + .05 + (p.suda ? 0 : Y.S.gorY));
                Vector3 yn = bak * Vector3.forward; yn.y = 0f; float oda = yn.sqrMagnitude > 1e-4f && Physics.Raycast(yer, yn.normalized, out var v, .9f, o.Fizik.kameraMaske, QueryTriggerInteraction.Ignore) ? v.distance : .9f; yer += bak * Vector3.forward * Mathf.Max(0f, Mathf.Min(goz != null && b.fpp && !nis ? .06f : .32f, oda - .2f));
                {   // alçak döşemenin, kirişin, lentonun altından geçerken baş eğilir: göz tahtanın içine girmez. Yaklaştıkça yumuşak iner (game.js basEg)
                    Al(_n, yer); double h = p.suda ? 0 : _n.y - o.KameraM.Dunya.BasEgik(_n, p.pos.y); _basD += (h - _basD) * HM.Pay(dt, h > _basD ? 30 : 9); if (_basD < .001) _basD = 0; yer.y -= (float)_basD;
                }
                NisanYeri = yer; NisanYonu = bak * Vector3.forward; var g = o.Kontrol.goz; if (g.Acik) don = Quaternion.AngleAxis((float)(-g.y * Mathf.Rad2Deg), Vector3.up) * bak * Quaternion.AngleAxis((float)(-g.p * Mathf.Rad2Deg), Vector3.right); if (tepmeYatis != 0) don *= Quaternion.AngleAxis((float)(tepmeYatis * Mathf.Rad2Deg), Vector3.forward);
                o.KameraM.d = 0;
            }
            else
            {
                var K = o.KameraM; if (K.d == 0) K.Sifirla(); double yz = hava ? o.Fizik.Zemin(p.pos.x, p.pos.z, p.pos.y) : p.pos.y;
                K.Kare(_tk.Kare(p, Y, dt, _gec, b.fpp, hava, M.parasut, M.egil, omuzSol, o.Kontrol.ayar.tppUz, tepme - _his.Geri, atisBekleme, yz, M.havaDurus.dal), dt);
                double ky = K.poz.y; if (suda) ky = Math.Min(ky, DalisMotoru.KameraUst(p)); yer = new Vector3(-(float)K.poz.x, (float)ky, (float)K.poz.z); don = Bakis(K.yaw, K.pitch); NisanYeri = new Vector3(-(float)K.asil.x, (float)K.asil.y, (float)K.asil.z); NisanYonu = bak * Vector3.forward;
            }
            if (_his.Y != 0) { yer.y += (float)_his.Y; NisanYeri += Vector3.up * (float)_his.Y; } if (_his.Yatis != 0) don *= Quaternion.AngleAxis((float)(_his.Yatis * Mathf.Rad2Deg), Vector3.forward);
            if (tepmeSekme != 0) don *= Quaternion.AngleAxis((float)(-tepmeSekme * Mathf.Rad2Deg), Vector3.right); if (!icinde && tepmeYatis != 0) don *= Quaternion.AngleAxis((float)(tepmeYatis * .6 * Mathf.Rad2Deg), Vector3.forward);
            double l = M.egilS; if (Math.Abs(l) >= .01)
            {   // eğilme: kamera yana kayar ve yatar; duvara, döşemeye girmez, 3. şahısta duvar köşesinin arkasına geçmez
                var D = o.KameraM.Dunya; Vector3 yn = bak * Vector3.right * Math.Sign(l); yn.y = 0f; yn.Normalize(); Al(_n, yer); double u = Math.Max(0, Math.Min(Math.Abs(l) * Gorus.EgilmeKay, D.Isin(_n, -yn.x, 0, yn.z, 1.1) - .2)); if (u > .01) { Al(_n2, yer + yn * (float)u); u *= D.Kat(_n, _n2, .12); }
                if (u > .01 && !icinde && !hava && !Gorunur(D, o.KameraM.bas, yer + yn * (float)u)) { double a = 0, e = u; for (int i = 0; i < 5; i++) { double m = (a + e) / 2; if (Gorunur(D, o.KameraM.bas, yer + yn * (float)m)) a = m; else e = m; } u = a; }
                Vector3 ek = yn * (float)u; yer += ek; NisanYeri += ek; don *= Quaternion.AngleAxis((float)(-l * Gorus.EgilmeYat * Mathf.Rad2Deg), Vector3.forward);
            }
            {   // en sonda kamera duvardan, kirişten ve siper toprağından açığa itilir (applyLean → kamIt)
                Al(_n, yer); o.KameraM.Dunya.It(_n, KameraMotoru.Kure); var y2 = new Vector3(-(float)_n.x, (float)_n.y, (float)_n.z); if (icinde) NisanYeri += y2 - yer; yer = y2;
            }
            if (_sT > 0) { float s = (float)(_sA * _sT); yer += new Vector3(UnityEngine.Random.Range(-s, s), UnityEngine.Random.Range(-s, s), UnityEngine.Random.Range(-s, s)); _sT -= dt; if (_sT <= 0) _sT = _sA = 0; }
            transform.SetPositionAndRotation(yer, don); bool gz = icinde || o.KameraM.gizli && !kapanik; if (gz != _gizli) { _gizli = gz; var e = GovdeGizle; if (e != null) e(gz); }
        }
        static void Al(Nokta n, Vector3 v) { n.x = -v.x; n.y = v.y; n.z = v.z; }
        bool Gorunur(IKameraDunyasi D, Nokta bas, Vector3 v) { double x = -v.x - bas.x, y = v.y - bas.y, z = v.z - bas.z, l = Math.Sqrt(x * x + y * y + z * z); return l < .3 || l > 6 || D.Isin(bas, x / l, y / l, z / l, l + .1) >= l + .1; }
        /// <summary>Web bakışı (yaw, pitch rad) → Unity dönüşü.</summary>
        public static Quaternion Bakis(double yaw, double pitch) => Quaternion.Euler(-(float)(pitch * Mathf.Rad2Deg), 180f - (float)(yaw * Mathf.Rad2Deg), 0f);
    }
}
