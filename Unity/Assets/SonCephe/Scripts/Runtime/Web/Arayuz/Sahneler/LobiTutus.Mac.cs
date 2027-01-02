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
        public struct MacGirdi { public int fisek; public float dt, hiz, yon, evre, com, yat, surun, hava, nisan, depar, dolum, cek, koy, incele, eylem, eylemSag, duvar, atisGecen, savas; public bool tetik; public UstGovde ust; public Vector3 bak; }

        static readonly string[] s_Durus = { "yuru", "kos", "depar", "comel", "hava", "nisan", "yat", "surun" };
        static readonly float[] s_Rahat = { -.035f, -.13f, .02f, -.16f, .16f, -.06f };
        readonly float[] _p = new float[8], _h = new float[8]; float _wy, _wk, _wd, _wh, _ws, _wr, _solW, _yk, _ad, _faz, _nefT; bool _mVar; Vector3 _uc, _el; bool _elVar; Quaternion _gd = Quaternion.identity; Transform _kalca;
        public bool Hazir => _hazir;

        /// <summary>Maç gövdesine bağlanır. kemik: web kemik adıyla dönüşüm.</summary>
        public void Kur(string karakter, Transform kok, Func<string, Transform> kemik)
        {
            _kar = karakter ?? ""; _kok = kok; _hazir = _mVar = false; _o = TutusVeri.Olcu(_kar) ?? TutusVeri.Olcu("Erkek"); _yz = null; if (s_Is == null) _ = Yukle();
            _gogus = kemik("UpperChest"); _bas = kemik("Head"); _boyun = kemik("Neck"); _kalca = kemik("Hips"); _hazir = Bagla(_sol, kemik, "Left_") & Bagla(_sag, kemik, "Right_") && _kok != null && _gogus != null && _bas != null && _kalca != null && _o != null;
        }
        public void MacSifirla() { _mVar = false; }
        /// <summary>Sağ elin parmakları bıçağın ya da bombanın çevresine kapanır (kavrama.js parmak).</summary>
        public void Kavra(ElTutus t, float w) { if (!_hazir || t == null || t.parmak == null || w <= 0f) return; for (int i = 0; i < 15 && i < t.parmak.Length; i++) if (_sag.g[i] != null) _sag.g[i].localRotation = w < .999f ? Quaternion.Slerp(_sag.g[i].localRotation, t.parmak[i], w) : t.parmak[i]; }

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
            if (dipcik && tur != "fuze")
            {   // rahat tutuş: dururken ve yürürken silah boyunda değil göğsün altında, belin önünde durur; koşarken ve çömelirken payı azalır, nişanda ve ateşte hiç yoktur
                float r = (1f - wn) * (1f - ym) * (1f - _wr) * (1f - _wh) * (1f - .6f * _wk) * (1f - .55f * g.com) * (tur == "agir" ? .6f : 1f); if (r > .001f) for (int i = 0; i < 6; i++) _h[i] += s_Rahat[i] * r;
            }
            float ads = (float)g.ust.Ads; _h[0] += .012f * ads * (1f - ym); _h[1] += (dipcik ? .028f : .045f) * ads * (1f - ym) * (1f - _wr); if (ym > 0f) _h[5] -= .22f * _wr * ym;
            if (dipcik && tur != "fuze") { _h[1] += .05f * g.savas * (1f - _wr) + .07f * g.com * (1f - ym) * (1f - wn) * (1f - _wr) * (1f - _wk); _h[3] -= .10f * g.com * (1f - ym) * (1f - wn) * (1f - _wr); } // savaş duruşunda dipçik yanağa kalkar; çömelince silah göğüste durur
            if (dipcik && _wd > 0f) { float r = _wd * (1f - wn) * (1f - ym) * (1f - _wr) * (1f - _wh) * (1f - g.com) * (tur == "fuze" ? .4f : 1f); _h[1] += .03f * r; _h[2] -= .02f * r; _h[3] += .30f * r; _h[4] -= .50f * r; } // deparda silah göğüste, dipçik omuzda, namlu öne aşağı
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
            tx = Mathf.Clamp(x, -.3f, .55f) * (.82f - .62f * _wh) + .03f + .05f * _wk - .06f * wn + il * (.05f + .02f * _wd + .028f * Mathf.Cos(sal)) + .014f * _wy * (1f - wn) * (1f + Mathf.Cos(sal)) + .12f * g.savas * (1f - c) - .13f * c * (1f - wn) + .08f * _wd * (1f - wn) * (1f - _wh) * (1f - c); ty = _p[7] * (1f - .35f * Mathf.Abs(Mathf.Sin(g.yon)) * _wk) + Mathf.Clamp(y, -.6f, .6f) * (.34f + .1f * _wd + .22f * il) + .10f * Mathf.Sin(_faz) * _ad; tz = Mathf.Clamp(z, -.4f, .4f) * (.3f + .25f * il) - .05f * Mathf.Sin(_faz) * _ad;
        }
        /// <summary>(158, aliAnim.js DIK) gövde daha dik: bel–boyun çizgisinin öne eğimi bas'ı aşınca aşan kısmın pay kadarı omurlarda geri alınır; kalca: savaş duruşunda kalçanın öne yatması (rad).</summary>
        public const float DikBas = .03f, DikPay = .58f, DikKalca = .09f;
        /// <summary>Üç omurun toplam doğrulması (rad, + geriye). cizgi: belden boyuna, dünya; c: çömelme.</summary>
        public static float GovdeDik(Vector3 cizgi, Vector3 yuk, Vector3 ile, float c)
        {
            float a = Mathf.Clamp(Mathf.Atan2(Vector3.Dot(cizgi, ile), Vector3.Dot(cizgi, yuk)) - DikBas, 0f, 1.2f) * (DikPay * (1f - .5f * c)) / 2.4f; return a > .002f ? a * 3f : 0f;
        }
        /// <summary>Silah eldeyken baş hafifçe öne eğiktir (rad, + aşağı); nişanda, yatarken ve yukarı bakarken kalkar.</summary>
        /// <summary>Zıplarken baş ileri bakar. Koşu tutuşu başı öne eğik gövdeye göre geri kaldırır; gövde zıplayınca dikleşir, baş 20-30° göğe bakıyordu. yuz: yüzün yönü, egik: sonradan eklenecek baş eğimi, w: ağırlık. Dönen: başın sağ eksende döneceği açı (radyan, artı: aşağı).</summary>
        public static float BasDuz(Vector3 yuz, float egik, float w) => w <= 0f ? 0f : w * Mathf.Clamp(Mathf.Asin(Mathf.Clamp(yuz.y, -1f, 1f)) + .2f - egik, -.45f, .9f);
        public static float BasEgik(in MacGirdi g, float w) => w * (1f - .85f * g.hava) * (1f - g.yat) * (1f - .8f * g.nisan) * (.21f - .05f * Yum(2.2f, 3.3f, g.hiz)) * (1f - .8f * g.com) * (1f - Yum(.1f, .5f, g.bak.y));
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
            if (ym > .001f) { var om = Yerel(_sag.U.position); var c = new Vector3(om.x - .015f - _p[0], om.y + _p[1], om.z + _p[2] + (dip ? .02f + Mathf.Max(0f, .37f - (dz + .07f)) : -.02f)); if (dip) c.y -= Mathf.Clamp(t.sag.yer.y + .01f, 0f, .08f); y0 = Vector3.Lerp(y0, c, ym); }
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
            float kol = _o.ustKol + _o.onKol, gec = 1f - g.eylem, sagW = w * (1f - g.eylemSag); if (g.cek >= 0f) sagW *= Yum(.12f, .5f, g.cek); if (g.koy >= 0f) sagW *= 1f - Yum(.3f, .8f, g.koy);
            float sh = t.sol == null ? 0f : Mathf.Max(_wr, _p[6]) * (1f - serbest); if (g.cek >= 0f) sh *= Yum(.45f, .9f, g.cek); if (g.koy >= 0f) sh *= 1f - Yum(.05f, .35f, g.koy); Yak(ref _solW, sh, dt, .06f); float solW = w * gec * _solW; bool dol = g.dolum >= 0f && g.dolum < 1f && t.sarjor != null;
            if (t.sol != null && solW > .5f) for (int i = 0; i < 3; i++) { float e = dol ? 0f : Kisa(_sol, Dunya(yer + q * t.sol.yer), s, kol, out var y1); if (e > 0f) yer += kt * YonSol() * (e / s); float k = Kisa(_sag, Dunya(yer + q * t.sag.yer), s, kol, out var y2); if (k > 0f) yer += kt * y2 * (k / s); if (e <= 0f && k <= 0f) break; }
            Vector3 YonSol() { Kisa(_sol, Dunya(yer + q * t.sol.yer), s, kol, out var y1); return y1; }
            float nw = Mathf.Max(wn, g.com * .5f); var ds = Vector3.Lerp(new Vector3(.80f, -.58f, -.22f + .3f * nw), new Vector3(.26f, -.85f, -.5f), ym); var dl = Vector3.Lerp(new Vector3(-.62f + .1f * nw, -.45f - .4f * nw, -.62f + .5f * nw), new Vector3(-.85f, -.52f, -.1f), ym);
            _sag.zemin = _sol.zemin = ym > .3f ? 0f : -9f; _rahatK = 1f - Mathf.Exp(-dt / .06f); Vector3 sh0 = Dunya(yer + q * t.sag.yer), gh = sh0; Quaternion sq = kq * q * t.sag.donus, gq = sq; float gev = Yum(.6f, 1f, sagW);
            SilahEkDonus = Quaternion.identity; SilahEkYer = Vector3.zero;
            if (gev > 0f)
            {   // bilek hâlâ çok kırıksa el kabzanın çevresinde döner, silah yerinde kalır
                Quaternion r0 = _sag.S != null ? _sag.S.rotation : default, r1 = _sag.U.rotation, r2 = _sag.F.rotation, r3 = _sag.H.rotation; El(_sag, sh0, sq, t.sag, 1f, s, kol, true, !g.tetik, kq * ds); gq = Gevset(_sag, sq, .62f, .75f, .5f * gev); if (_sag.S != null) _sag.S.rotation = r0; _sag.U.rotation = r1; _sag.F.rotation = r2; _sag.H.rotation = r3;
                var kb = Dunya(yer + q * b.kabza); gh = kb + gq * Quaternion.Inverse(sq) * (sh0 - kb); var hq = Quaternion.Inverse(gq); SilahEkDonus = hq * sq; SilahEkYer = hq * (sh0 - gh);
            }
            El(_sag, gh, gq, t.sag, sagW, s, kol, true, !g.tetik, kq * ds);
            if (t.sol != null && solW > .002f)
            {
                var lp = t.sol.yer; var lq = t.sol.donus; if (b.parca > 1) lp.z -= SilahHareket.Pompa(g.atisGecen); if (ym > 0f && dip) lp.z -= Mathf.Clamp(t.sol.yer.z - t.sag.yer.z - .21f, 0f, .17f) * ym; var E = default(DolumEgrisi); if (dol) { E = DolumEgrisi.Al(b, g.dolum, g.fisek); lp = Vector3.Lerp(lp, t.sarjor.yer + DolumEgrisi.Cekme(b, E.d), E.a); lq = Quaternion.Slerp(lq, t.sarjor.donus, E.a); }
                var h = yer + q * lp; var hq = q * lq; if (dol && E.k > 0f) { var kem = ym > .3f ? _uc + gf * new Vector3(-.20f, .02f, .10f) : Yerel(_kalca.position) + new Vector3(-.17f, .02f, .17f); h = Vector3.Lerp(h, kem, E.k) + new Vector3(0f, 0f, E.k * (1f - E.k) * .10f); }
                var lh = Dunya(h); var ld = kq * hq; El(_sol, lh, ld, dol && E.a > .5f ? t.sarjor : t.sol, solW, s, kol, false, false, kq * dl);
                if (solW > .999f) { float ser = dol ? Mathf.Max(E.k, E.a * .6f) : 0f; var gd = Gevset(_sol, ld, Mathf.Lerp(.7f, .3f, ser), Mathf.Lerp(.7f, 1f, ser), Mathf.Lerp(.45f, 1.7f, ser)); El(_sol, lh, gd, dol && E.a > .5f ? t.sarjor : t.sol, 1f, s, kol, false, false, kq * dl); }
            }
            _mVar = true;
        }

        /// <summary>Silahın kök uzayındaki dönüşü (bakış sapması hariç). eg: namlunun yukarı açısı.</summary>
        internal Quaternion SilahDonus(float eg, float nef, float ag, float yana, float egri) => Euler(_p[3] - eg + (.03f * Mathf.Cos(2f * _faz) * _ad + .010f * nef) * ag, _p[4] + .06f * Mathf.Sin(_faz) * _ad * ag + yana, _p[5] + .035f * Mathf.Sin(_faz + .5f) * _ad + egri);
        const int DonN = 24; const float DonA = 10f * Mathf.Deg2Rad;
        /// <summary>Dirsek omuz–el ekseni çevresinde bileğin en az kırıldığı yere döner; istenen yönden, gövdeden ve yerden uzak durmanın bedeli birlikte tartılır.</summary>
        void Rahat(Kol e, Quaternion don, bool sag, float s)
        {
            Vector3 a = e.U.position, ek = e.H.position - a, b = e.F.position - a; float L = ek.magnitude; if (L < 1e-4f) return; ek /= L; var d = e.H.localPosition.normalized; var f0 = Quaternion.Inverse(e.F.rotation); var h0 = Quaternion.Inverse(e.h0); var sagY = _kok.right; Vector3 om = a - _kok.position; float omx = Vector3.Dot(om, sagY) * (sag ? 1f : -1f), en = float.MaxValue, o1 = 0f, o2 = 0f, once = 0f, so = 0f; int eni = 0;
            float Bedel(float p)
            {
                var q = f0 * (Quaternion.AngleAxis(-p * Mathf.Rad2Deg, ek) * don) * h0; if (q.w < 0f) q = new Quaternion(-q.x, -q.y, -q.z, -q.w); float k = Mathf.Acos(Mathf.Clamp(Vector3.Dot(q * d, d), -1f, 1f)), t = 2f * Mathf.Atan2(q.x * d.x + q.y * d.y + q.z * d.z, q.w); var y = Quaternion.AngleAxis(p * Mathf.Rad2Deg, ek) * b + om; k = Mathf.Max(0f, k - .3f);
                float ic = Mathf.Max(0f, omx - .01f * s - Vector3.Dot(y, sagY) * (sag ? 1f : -1f)) / s, yer = Mathf.Max(0f, e.zemin + .05f - y.y / s), yuk = Mathf.Max(0f, (y.y - om.y) / s + .08f); return k * k + .3f * t * t + .11f * p * p + ic * ic * 30f + yer * yer * 160f + yuk * yuk * 45f;
            }
            for (int i = 0; i <= DonN; i++) { float c = Bedel((i - DonN / 2) * DonA); if (i == eni + 1 && i > 0 && en < float.MaxValue) so = c; if (c < en) { en = c; eni = i; once = o1; so = c; } o2 = o1; o1 = c; }
            float r = 0f; if (eni > 0 && eni < DonN) { float n = once + so - 2f * en; if (n > 1e-6f) r = Mathf.Clamp(.5f * (once - so) / n, -.5f, .5f); } float h = (eni - DonN / 2 + r) * DonA; e.don = e.dVar && _mVar ? e.don + (h - e.don) * _rahatK : h; e.dVar = true; e.U.rotation = Quaternion.AngleAxis(e.don * Mathf.Rad2Deg, ek) * e.U.rotation;
        }
        float _rahatK = 1f;
        /// <summary>Kırılma sınırı aşan eli silahtaki yerinden oynatmadan ön kola doğru çevirir (en çok enCok rad).</summary>
        static Quaternion Gevset(Kol e, Quaternion don, float sinir, float pay, float enCok)
        {
            var q = Quaternion.Inverse(e.F.rotation) * don * Quaternion.Inverse(e.h0); Vector3 d = e.H.localPosition.normalized, y = q * d; float k = Mathf.Acos(Mathf.Clamp(Vector3.Dot(y, d), -1f, 1f)); if (k <= sinir) return don; var ek = Vector3.Cross(y, d); if (ek.sqrMagnitude < 1e-8f) return don; float a = Mathf.Min((k - sinir) * pay, enCok); return e.F.rotation * Quaternion.AngleAxis(a * Mathf.Rad2Deg, ek.normalized) * Quaternion.Inverse(e.F.rotation) * don;
        }
        /// <summary>Sağ el gevşeyince silahın elin içindeki payı: elin yerel uzayında dönüş ve ötelenme (m, dünya ölçeğinde). HareketIK silaha yazar.</summary>
        public Quaternion SilahEkDonus { get; private set; } = Quaternion.identity; public Vector3 SilahEkYer { get; private set; }
        internal float[] Poz => _p;
        /// <summary>Bileğin ön kola göre kırılması ve burulması (derece): sınama ölçer.</summary>
        internal Vector2 Bilek(bool sag) { var e = sag ? _sag : _sol; Olc(e, e.H.localRotation, out float k, out float b); return new Vector2(k * Mathf.Rad2Deg, b * Mathf.Rad2Deg); }
        static void Olc(Kol e, Quaternion yerel, out float kir, out float bur)
        {
            Vector3 d = e.H.localPosition.normalized; var q = yerel * Quaternion.Inverse(e.h0); if (q.w < 0f) q = new Quaternion(-q.x, -q.y, -q.z, -q.w); kir = Mathf.Acos(Mathf.Clamp(Vector3.Dot(q * d, d), -1f, 1f)); bur = 2f * Mathf.Atan2(q.x * d.x + q.y * d.y + q.z * d.z, q.w);
        }
    }
}
