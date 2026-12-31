using System;
using SonCephe.Web.Hareket;
using SonCephe.Web.Savas;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>
    /// Maçta silahın tutuluşu (web/aliSilah.js silKare): göğüs silahın duruşuna döner ve adımla çalışır, silah duruşa göre (yürüme, koşu, depar, çömelme, nişan, yatma…) omuz çukuruna yerleşir,
    /// adımla ve nefesle oynar, iki el kendi kabza ve kundak yerine uzanır. HareketIK her karede, Animator pozundan sonra çağırır; lobi duruşu LobiTutus.cs'tedir.
    /// </summary>
    public sealed partial class LobiTutus
    {
        /// <summary>Bir karenin girdisi. evre: adım çevrimi 0–1 · yon: gidiş yönü (rad, 0 ileri) · dolum, cek, koy, incele: işin evresi 0–1, sürmüyorsa −1 · cekme: duvarda geri çekilme (m).</summary>
        public struct MacGirdi { public float dt, hiz, yon, evre, com, yat, surun, hava, nisan, depar, dolum, cek, koy, incele, eylem, duvar, atisGecen; public bool tetik; public UstGovde ust; public Vector3 bak; }

        static readonly string[] s_Durus = { "yuru", "kos", "depar", "comel", "hava", "nisan", "yat", "surun" };
        readonly float[] _p = new float[8], _h = new float[8]; float _wy, _wk, _wd, _wh, _ws, _wr, _solW, _yk, _ad, _faz, _nefT; bool _mVar; Vector3 _uc, _el; bool _elVar; Quaternion _gd = Quaternion.identity; Transform _kalca;
        public bool Hazir => _hazir;

        /// <summary>Maç gövdesine bağlanır. kemik: web kemik adıyla dönüşüm.</summary>
        public void Kur(string karakter, Transform kok, Func<string, Transform> kemik)
        {
            _kar = karakter ?? ""; _kok = kok; _hazir = _mVar = false; _o = TutusVeri.Olcu(_kar) ?? TutusVeri.Olcu("Erkek"); _yz = null; if (s_Is == null) _ = Yukle();
            _gogus = kemik("UpperChest"); _bas = kemik("Head"); _boyun = kemik("Neck"); _kalca = kemik("Hips"); _hazir = Bagla(_sol, kemik, "Left_") & Bagla(_sag, kemik, "Right_") && _kok != null && _gogus != null && _bas != null && _kalca != null && _o != null;
        }
        public void MacSifirla() { _mVar = false; }

        internal static float Yum(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3f - 2f * x); }
        void Yak(ref float v, float h, float dt, float t) => v = _mVar ? v + (h - v) * (1f - Mathf.Exp(-dt / t)) : h;
        static void Kar(float[] v, string tur, string durum, float a) { if (a <= .001f || !TutusVeri.Ali(tur, durum, out var d)) return; Kar(v, d, a); }
        static void Kar(float[] v, in AliDurus d, float a) { v[0] += (d.poz.x - v[0]) * a; v[1] += (d.poz.y - v[1]) * a; v[2] += (d.poz.z - v[2]) * a; v[3] += (d.poz.egim - v[3]) * a; v[4] += (d.poz.yon - v[4]) * a; v[5] += (d.poz.yatis - v[5]) * a; v[6] += (d.el - v[6]) * a; v[7] += (d.bas - v[7]) * a; }

        /// <summary>Duruş payları ve bu karenin silah pozu: [x sola, y, z, namlu aşağı, sola, yatış, sol elin payı, göğsün sağa dönüşü].</summary>
        internal void Duruslar(string tur, bool dipcik, bool usten, in MacGirdi g)
        {
            float dt = g.dt, ym = g.yat; Yak(ref _wy, Yum(.15f, .8f, g.hiz), dt, .09f); Yak(ref _wk, Yum(2.2f, 3.3f, g.hiz), dt, .1f); Yak(ref _wd, g.depar, dt, .1f); Yak(ref _wh, g.hava, dt, .07f); Yak(ref _ws, g.surun, dt, .1f); float wn = g.nisan * (1f - _ws);
            _wr = g.dolum >= 0f && g.dolum < 1f ? Yum(0f, .12f, g.dolum) * (1f - Yum(.88f, 1f, g.dolum)) : Mathf.Max(0f, _wr - dt / .12f);
            for (int i = 0; i < 8; i++) _h[i] = 0f; Kar(_h, tur, "bekle", 1f); Kar(_h, tur, "yuru", _wy); Kar(_h, tur, "kos", _wk); Kar(_h, tur, "depar", _wd); Kar(_h, tur, "comel", g.com * (1f - ym)); Kar(_h, tur, "hava", _wh * .8f); Kar(_h, tur, "nisan", wn); Kar(_h, tur, "yat", ym); Kar(_h, tur, "surun", _ws * ym * (1f - _wr));
            if (_wr > 0f && TutusVeri.AliDoldur(usten ? "keskin" : tur, out var d)) Kar(_h, d, _wr * (1f - ym) * .9f);
            float ads = (float)g.ust.Ads; _h[0] += .012f * ads * (1f - ym); _h[1] += (dipcik ? .028f : .045f) * ads * (1f - ym) * (1f - _wr); if (ym > 0f) _h[5] -= .22f * _wr * ym;
            float k = _mVar ? 1f - Mathf.Exp(-dt / (g.nisan > .5f ? .03f : .05f)) : 1f; for (int i = 0; i < 8; i++) _p[i] += (_h[i] - _p[i]) * k;
            float dik = 1f - ym; _faz = g.evre * 2f * Mathf.PI; _ad = (_wy * .35f + _wk * .5f + _wd * .55f) * dik * (1f - wn * .6f) * (1f - _wh); _nefT += dt;
        }

        // kök uzayındaki göğüs çerçevesi ↔ eğim (x, öne +), dönüş (y, sağa +), yatış (z)
        static Quaternion Cerceve(float x, float y, float z) => Quaternion.AngleAxis(y * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(z * Mathf.Rad2Deg, Vector3.forward) * Quaternion.AngleAxis(x * Mathf.Rad2Deg, Vector3.right);
        static void Coz(Quaternion q, out float x, out float y, out float z)
        {
            var r = q * Vector3.right; y = Mathf.Atan2(-r.z, r.x); z = Mathf.Asin(Mathf.Clamp(r.y, -1f, 1f)); var k = Quaternion.Inverse(Cerceve(0f, y, z)) * q; if (k.w < 0f) k = new Quaternion(-k.x, -k.y, -k.z, -k.w); x = 2f * Mathf.Atan2(k.x, k.w);
        }

        /// <summary>1. adım. Göğsün silah duruşuna gelmesi için omurganın toplam dönüşü (dünya); çağıran omurlara eşit böler. w: silah katmanının payı.</summary>
        public Quaternion Gogus(SilahBilgi b, in MacGirdi g, float w)
        {
            Duruslar(b.tur, b.dipcikVar, b.ustenDolum, g); float gw = w * (1f - g.yat); if (gw <= .001f) return Quaternion.identity;
            var kq = _kok.rotation; Coz(Quaternion.Inverse(kq) * _gogus.rotation * Quaternion.Inverse(_o.cepDonus), out float x, out float y, out float z); GogusHedef(x, y, z, g, out x, out y, out z);
            var d = kq * Cerceve(x, y, z) * _o.cepDonus * Quaternion.Inverse(_gogus.rotation); if (d.w < 0f) d = new Quaternion(-d.x, -d.y, -d.z, -d.w); return Quaternion.Slerp(Quaternion.identity, d, gw);
        }
        /// <summary>Klibin göğsünden silahlı göğse: öne eğilme hızla artar, omuzlar adıma ters döner, gövde basan ayağa yatar.</summary>
        internal void GogusHedef(float x, float y, float z, in MacGirdi g, out float tx, out float ty, out float tz)
        {
            float wn = g.nisan * (1f - _ws), c = g.com * (1f - g.yat), sal = _faz * 2f, il = _wk * (1f - wn * .75f) * (1f - _wh) * (1f - c) * Mathf.Max(0f, Mathf.Cos(g.yon));
            tx = Mathf.Clamp(x, -.3f, .55f) * .82f + .03f + .05f * _wk - .06f * wn + il * (.12f + .04f * _wd + .028f * Mathf.Cos(sal)) + .014f * _wy * (1f - wn) * (1f + Mathf.Cos(sal)); ty = _p[7] * (1f - .35f * Mathf.Abs(Mathf.Sin(g.yon)) * _wk) + Mathf.Clamp(y, -.6f, .6f) * (.34f + .1f * _wd + .22f * il) + .10f * Mathf.Sin(_faz) * _ad; tz = Mathf.Clamp(z, -.4f, .4f) * (.3f + .25f * il) - .05f * Mathf.Sin(_faz) * _ad;
        }
        /// <summary>2. adım: omurga döndü, bakışa uyma daha uygulanmadı.</summary>
        public void GogusSon() { Coz(Quaternion.Inverse(_kok.rotation) * _gogus.rotation * Quaternion.Inverse(_o.cepDonus), out float x, out float y, out float z); _gd = Cerceve(x * .55f, y, z * .5f); }

        /// <summary>3. adım: silahın yeri ve iki kol. ek: omurgaya sonradan uygulanan dönüş (bakış, eğilme, sarsıntı; dünya).</summary>
        public void Mac(SilahBilgi b, SilahTutus t, in MacGirdi g, float w, Quaternion ek)
        {
            float s = _kok.lossyScale.x, dt = g.dt, ym = g.yat, dik = 1f - ym, wn = g.nisan * (1f - _ws); var kq = _kok.rotation; var kt = Quaternion.Inverse(kq); var kp = _kok.position; var u = g.ust; bool dip = b.dipcikVar;
            Vector3 Yerel(Vector3 d) => kt * (d - kp) / s; Vector3 Dunya(Vector3 y) => kp + kq * (y * s);
            // silahın dönüşü: duruş + bakış + adım + nefes + tepme
            float nef = Mathf.Sin(_nefT * 2f * Mathf.PI / 3.7f) * (1f - _wk) * (1f - wn * .6f), ag = b.tur == "agir" ? .7f : b.Tabanca ? 1.2f : 1f, eg = (float)u.sil * (1f - .65f * _wr) + (float)u.kalk;
            Vector3 f = g.bak; f.y = 0f; float sap = f.sqrMagnitude > 1e-4f ? Vector3.SignedAngle(_kok.forward, f, Vector3.up) : 0f; var q = Quaternion.AngleAxis(Mathf.Clamp(sap, -80f, 80f) * wn, Vector3.up) * SilahDonus(eg, nef, ag, (float)u.yana, (float)u.egri);
            float inc = g.incele >= 0f && g.incele < 1f ? Yum(0f, .15f, g.incele) * (1f - Yum(.85f, 1f, g.incele)) : 0f; if (inc > 0f) q = q * Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(-14f, 0f, g.incele < .5f ? 46f : -38f), inc * Mathf.Abs(Mathf.Sin(g.incele * 2f * Mathf.PI)));
            // yeri: dipçik omuz çukurunda, dipçiksizde kabza göğsün önünde. Gövdenin sarsıntısını kollar karşılar
            var uc = Yerel(_gogus.position); if (!_mVar) _uc = uc; else _uc += (uc - _uc) * (1f - Mathf.Exp(-dt / (.012f + .05f * dik * Mathf.Max(_wy, _wk)))); var gf = kt * ek * kq * _gd; float dz = t.sag.yer.z - b.dipcik.z, kisa = dip ? Mathf.Max(0f, .32f - dz) : 0f; var bag = dip ? b.dipcik : b.kabza;
            var y0 = gf * (dip ? _o.cep + new Vector3(-_p[0], _p[1], _p[2] + kisa * .4f) : new Vector3(-_p[0], _p[1] + .02f, _p[2] + .10f)) + _uc;
            if (ym > .001f) { var om = Yerel(_sag.U.position); var c = new Vector3(om.x - .015f - _p[0], om.y + _p[1], om.z + _p[2] + (dip ? .02f + Mathf.Max(0f, .30f - (dz + .07f)) : -.02f)); if (dip) c.y -= Mathf.Clamp(t.sag.yer.y + .01f, 0f, .08f); y0 = Vector3.Lerp(y0, c, ym); }
            y0.y += -.008f * Mathf.Cos(2f * _faz) * _ad + .003f * nef; var yer = y0 - q * bag + q * new Vector3(0f, 0f, -(float)u.geri);
            // sürünürken ve tabancayla deparda silah hareket eden sağ eli izler
            float kol1 = b.Tabanca ? _wd * (1f - wn) * dik * (1f - _wh) : 0f, sur = _ws * ym, serbest = Mathf.Max(kol1, sur) * (1f - _wr);
            if (serbest > .001f)
            {
                var h = Yerel(_sag.H.position); if (kol1 > 0f) { h.y += .06f * kol1; h = Vector3.Lerp(h, gf * new Vector3(.13f, -.22f, .24f) + _uc, .4f * kol1); } if (sur > .01f) { float bx = Yerel(_bas.position).x; h.x = Mathf.Lerp(h.x, Mathf.Max(h.x, Mathf.Max(_uc.x, bx) + (dip ? .20f : .14f)), sur); h.z = Mathf.Lerp(h.z, Mathf.Max(h.z, _uc.z + (dip ? .30f : .22f)), sur); }
                if (_elVar) h = Vector3.Lerp(_el, h, 1f - Mathf.Exp(-dt / (kol1 > 0f ? .022f : .06f))); _el = h; _elVar = true; yer = Vector3.Lerp(yer, h - q * b.kabza, serbest);
            }
            else _elVar = false;
            // duvarda geri çekilir, namlu kalkar
            if (g.duvar > 0f) { float a = Mathf.Min(g.duvar, .22f), k = Mathf.Clamp01((g.duvar - .22f) / .2f) * 38f; yer -= q * new Vector3(0f, 0f, a); if (k > 0f) { var m = yer + q * bag; q = q * Quaternion.AngleAxis(-k, Vector3.right); yer = m - q * bag; } }
            // yatarken silah yere girmez
            if (ym > 0f || _yk > 0f) { float en = 0f; if (ym > 0f) { Alt(new Vector3(0f, b.namlu.y - .03f, b.namlu.z)); Alt(new Vector3(0f, b.kutu.min.y, b.kabza.z + .10f)); if (dip) Alt(new Vector3(0f, b.dipcik.y - .07f, b.dipcik.z)); } void Alt(Vector3 n) => en = Mathf.Max(en, .028f - (q * n + yer).y); en *= ym; _yk += (en - _yk) * (1f - Mathf.Exp(-dt / (en > _yk ? .02f : .08f))); if (_yk < .0005f) _yk = 0f; yer.y += _yk; }

            // sol elin silahtaki yeri; şarjör değişirken kundak → şarjör → kemer → yuva
            float kol = _o.ustKol + _o.onKol, gec = 1f - g.eylem, sagW = w * gec; if (g.cek >= 0f) sagW *= Yum(.12f, .5f, g.cek); if (g.koy >= 0f) sagW *= 1f - Yum(.3f, .8f, g.koy);
            float sh = t.sol == null ? 0f : Mathf.Max(_wr, _p[6]) * (1f - serbest); if (g.cek >= 0f) sh *= Yum(.45f, .9f, g.cek); if (g.koy >= 0f) sh *= 1f - Yum(.05f, .35f, g.koy); Yak(ref _solW, sh, dt, .06f); float solW = w * gec * _solW; bool dol = g.dolum >= 0f && g.dolum < 1f && t.sarjor != null;
            if (t.sol != null && solW > .5f) for (int i = 0; i < 3; i++) { float e = dol ? 0f : Kisa(_sol, Dunya(yer + q * t.sol.yer), s, kol, out var y1); if (e > 0f) yer += kt * YonSol() * (e / s); float k = Kisa(_sag, Dunya(yer + q * t.sag.yer), s, kol, out var y2); if (k > 0f) yer += kt * y2 * (k / s); if (e <= 0f && k <= 0f) break; }
            Vector3 YonSol() { Kisa(_sol, Dunya(yer + q * t.sol.yer), s, kol, out var y1); return y1; }
            float nw = Mathf.Max(wn, g.com * .5f); var ds = Vector3.Lerp(new Vector3(.80f, -.58f, -.22f + .3f * nw), new Vector3(.26f, -.85f, -.5f), ym); var dl = Vector3.Lerp(new Vector3(-.62f + .1f * nw, -.45f - .4f * nw, -.62f + .5f * nw), new Vector3(-.85f, -.52f, -.1f), ym);
            El(_sag, Dunya(yer + q * t.sag.yer), kq * q * t.sag.donus, t.sag, sagW, s, kol, true, !g.tetik, kq * ds);
            if (t.sol != null && solW > .002f)
            {
                var lp = t.sol.yer; var lq = t.sol.donus; if (b.parca > 1) lp.z -= SilahHareket.Pompa(g.atisGecen); if (ym > 0f && dip) lp.z -= Mathf.Clamp(t.sol.yer.z - t.sag.yer.z - .21f, 0f, .17f) * ym; var E = default(DolumEgrisi); if (dol) { E = DolumEgrisi.Al(b, g.dolum); lp = Vector3.Lerp(lp, t.sarjor.yer + DolumEgrisi.Cekme(b, E.d), E.a); lq = Quaternion.Slerp(lq, t.sarjor.donus, E.a); }
                var h = yer + q * lp; var hq = q * lq; if (dol && E.k > 0f) { var kem = ym > .3f ? _uc + gf * new Vector3(-.20f, .02f, .10f) : Yerel(_kalca.position) + new Vector3(-.17f, .02f, .17f); h = Vector3.Lerp(h, kem, E.k) + new Vector3(0f, 0f, E.k * (1f - E.k) * .10f); }
                El(_sol, Dunya(h), kq * hq, dol && E.a > .5f ? t.sarjor : t.sol, solW, s, kol, false, false, kq * dl);
            }
            _mVar = true;
        }

        /// <summary>Silahın kök uzayındaki dönüşü (bakış sapması hariç). eg: namlunun yukarı açısı.</summary>
        internal Quaternion SilahDonus(float eg, float nef, float ag, float yana, float egri) => Euler(_p[3] - eg + (.03f * Mathf.Cos(2f * _faz) * _ad + .010f * nef) * ag, _p[4] + .06f * Mathf.Sin(_faz) * _ad * ag + yana, _p[5] + .035f * Mathf.Sin(_faz + .5f) * _ad + egri);
        internal float[] Poz => _p;
    }
}
