using System;
using SonCephe.Web.Hareket;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Surus
{
    /// <summary>Havan ve obüs başındaki gövdenin el ve bel hareketi (kurulu56.js elKoy, havan56.js poz, obus56.js poz). HareketIK'dan sonra çalışır; kemikler her karede Animator'ın pozundan başlar.</summary>
    internal sealed class AgirEller
    {
        sealed class Kol { public Transform S; public AracOturus.Kol k; public float boy; public Quaternion[] poz; }
        public readonly Transform kok; readonly Transform _bas, _boyun; readonly Transform[] _bel = new Transform[3]; static readonly float[] Pay = { .4f, .35f, .25f }; readonly Kol _sol, _sag; float _hw, _ow, _rw; Havan _h; Obus _o; Roketatar _r; readonly string _kar; bool _poz;
        public bool Bos => _hw <= 0f && _ow <= 0f; public bool RoketteMi => _rw > 0f;

        public AgirEller(HareketAnimator a, string karakter)
        {
            kok = a.transform; _kar = karakter; var A = a.Anim; if (A == null || !A.isHuman) return; _bas = A.GetBoneTransform(HumanBodyBones.Head); _boyun = A.GetBoneTransform(HumanBodyBones.Neck); _bel[0] = A.GetBoneTransform(HumanBodyBones.Spine); _bel[1] = A.GetBoneTransform(HumanBodyBones.Chest); _bel[2] = A.GetBoneTransform(HumanBodyBones.UpperChest); _sol = Al(A, true); _sag = Al(A, false);
        }
        static Kol Al(Animator A, bool sol) { var k = AracOturus.KolBul(A, sol); if (k == null || k.g[3] == null || k.g[6] == null || k.g[12] == null) return null; return new Kol { k = k, S = A.GetBoneTransform(sol ? HumanBodyBones.LeftShoulder : HumanBodyBones.RightShoulder), boy = Vector3.Distance(k.U.position, k.F.position) + Vector3.Distance(k.F.position, k.H.position) }; }
        void PozAl() { if (_poz || !TutusVeri.Hazir) return; _poz = true; var t = TutusVeri.Bul(_kar, "ElBombasi") ?? TutusVeri.Bul("Erkek", "ElBombasi") ?? TutusVeri.Bul(_kar, "Bicak"); if (t == null) return; if (_sol != null && t.sol != null) _sol.poz = t.sol.parmak; if (_sag != null && t.sag != null) _sag.poz = t.sag.parmak; }
        static float SS(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3f - 2f * x); }
        static void Don(Transform b, Vector3 eks, float rad) { if (b != null) b.rotation = Quaternion.AngleAxis(rad * Mathf.Rad2Deg, eks) * b.rotation; }

        // orta parmak kökü hedefe gelir, parmaklar ileri doğrultusunda, işaret parmağı ust yanında; uzak hedefe omuz da uzanır
        void ElKoy(Kol e, Vector3 hedef, Vector3 ileri, Vector3 ust, float w)
        {
            if (e == null || w <= 0f || ileri.sqrMagnitude < 1e-8f) return; var k = e.k; Quaternion q0 = e.S != null ? e.S.localRotation : default, q1 = k.U.localRotation, q2 = k.F.localRotation, q3 = k.H.localRotation; ileri.Normalize(); float boy = Vector3.Distance(k.H.position, k.g[6].position); var bil = hedef - ileri * (boy * .92f);
            float fz = Vector3.Distance(k.U.position, bil) - e.boy * .92f; if (fz > 0f && e.S != null) { Vector3 a = k.U.position - e.S.position, n = bil - e.S.position, c = Vector3.Cross(a, n); float cl = a.magnitude; if (cl > .02f && c.sqrMagnitude > 1e-8f) Don(e.S, c.normalized, Mathf.Clamp(fz * 1.2f / cl, 0f, .55f)); }
            AracOturus.KolIK(k, bil, kok.rotation * new Vector3(-k.y * .6f, -1f, -.2f)); Vector3 x = (k.g[6].position - k.H.position).normalized, y = k.g[3].position - k.g[12].position; if (Vector3.Cross(x, y).sqrMagnitude > 1e-10f && Vector3.Cross(ileri, ust).sqrMagnitude > 1e-8f) k.H.rotation = Quaternion.LookRotation(ileri, ust) * Quaternion.Inverse(Quaternion.LookRotation(x, y)) * k.H.rotation;
            if (w < .999f) { if (e.S != null) e.S.localRotation = Quaternion.Slerp(q0, e.S.localRotation, w); k.U.localRotation = Quaternion.Slerp(q1, k.U.localRotation, w); k.F.localRotation = Quaternion.Slerp(q2, k.F.localRotation, w); k.H.localRotation = Quaternion.Slerp(q3, k.H.localRotation, w); }
            if (e.poz != null && e.poz.Length >= 15) for (int i = 0; i < 15; i++) if (k.g[i] != null) k.g[i].localRotation = Quaternion.Slerp(k.g[i].localRotation, e.poz[i], w);
        }

        /// <summary>havan56.js poz: mermiyi ağza götürür, bırakır, sakınır, sandıktan yenisini alır.</summary>
        public void HavanPoz(Havan m, float dt, float uz)
        {
            if (m == null && _hw <= 0f) return; _hw = Mathf.Clamp01(_hw + (m != null ? dt * 4f : -dt * 5f)); var h = m ?? _h; _h = h; if (_hw <= 0f || h == null || uz > 60f || _bas == null || _sol == null || _sag == null) return; if ((kok.position - h.Yer).sqrMagnitude > 9f) { _hw = 0f; return; } PozAl(); float k = _hw * _hw * (3f - 2f * _hw), t = h.t, s = h.s;
            float bir = SS(0f, (float)HavanHesap.El, t), sak = SS(.30f, .55f, t) * (1f - SS(.80f, 1f, t)), san = SS(.85f, 1.32f, t) * (1f - SS(1.50f, 2f, t)), haz = 1f - Mathf.Max(sak, san), yn = Mathf.Sin(Time.time * 1.7f) * .012f; Vector3 f = kok.forward, sg = kok.right, sl = -sg, us0 = Vector3.up;
            float eg = (.16f + yn + sak * .34f + san * .42f) * k, dn = (s * .42f * (1f - san) - s * .12f * san) * k; for (int i = 0; i < 3; i++) { Don(_bel[i], us0, -dn * Pay[i]); Don(_bel[i], sg, eg * Pay[i]); } Don(_boyun, sg, (-eg * .35f + sak * .25f) * k); Don(_bas, sg, (-eg * .3f + sak * .2f + san * .15f) * k); Don(_bas, us0, dn * .4f);
            bool sagEl = s < 0f; Kol e1 = sagEl ? _sag : _sol, e2 = sagEl ? _sol : _sag; float i1 = sagEl ? -1f : 1f; var ax = h.Eksen; var hd = h.Agiz(Mathf.Lerp(.30f, .17f, bir));
            var b = _bas.position + sl * (i1 * .19f) + f * .10f + Vector3.down * .03f; var d = h.Yerel(-s * .62f, .30f, .42f); hd = hd * haz + b * sak + d * san; if (san > 0f && san < 1f) hd.y += Mathf.Sin(san * Mathf.PI) * .10f; var il = hd - e1.k.U.position; il.y *= .35f; il += sl * (-i1 * .55f); il.Normalize(); var us = Vector3.Lerp(ax, us0, san).normalized; ElKoy(e1, hd - il * .035f, il, us, k);
            var p = Vector3.Lerp(e1.k.g[6].position, e1.k.H.position, .18f) + Vector3.Cross(il, us) * (i1 * .055f); if (t < HavanHesap.El) p = Vector3.Lerp(p, h.Agiz(Mathf.Lerp(.30f, .12f, bir)), bir); h.elYer = p; h.elDon = Quaternion.FromToRotation(Vector3.up, us); h.elVar = k > .5f;
            double w = h.yaw + h.ca; hd = h.Yerel(0, .115, -.30) + ax * .50f + new Vector3(-(float)Math.Cos(w), 0f, -(float)Math.Sin(w)) * (-s * .085f); b = _bas.position + sl * (-i1 * .19f) + f * .10f + Vector3.down * .03f; hd = Vector3.Lerp(hd, b, sak); il = (hd - e2.k.U.position).normalized; ElKoy(e2, hd, il, Vector3.Lerp(ax, us0, .3f).normalized, k * (1f - san * .35f));
        }

        /// <summary>obus56.js poz: nişancı çarkları çevirir; dolduran mermiyi kasadan alır, hazneye sürer, kamayı kapatır.</summary>
        public void ObusPoz(Obus m, int rol, int no, float dt, float uz)
        {
            if (m == null && _ow <= 0f) return; _ow = Mathf.Clamp01(_ow + (m != null ? dt * 4f : -dt * 5f)); var h = m ?? _o; _o = h; if (_ow <= 0f || h == null || uz > 70f || _bas == null || _sol == null || _sag == null) return; if ((kok.position - h.Yer).sqrMagnitude > 36f) { _ow = 0f; return; } bool d = h.dol == 2 && h.kim == no; if (!d && rol == 1) return; PozAl();
            float k = _ow * _ow * (3f - 2f * _ow), t = h.t; var E = h.Evre; Vector3 f = kok.forward, sg = kok.right, sl = -sg, yk = Vector3.up; void Eg(float a) { for (int i = 0; i < 3; i++) Don(_bel[i], sg, a * Pay[i] * k); Don(_bas, sg, -a * .25f * k); } void El(Kol e, Vector3 hd, Vector3 us, float ag) { if (ag <= .01f) return; var il = hd - e.k.U.position; il.y *= .5f; ElKoy(e, hd, il, us, ag); }
            if (!d)
            {
                Eg(.10f); float ca = (float)h.ca, ce = (float)h.ce, y = h.dol == 1 ? ca * 30f : 0f; El(_sol, h.Don(.56f, 1.06f + Mathf.Cos(y) * .13f, -.34f + Mathf.Sin(y) * .13f), yk, k); El(_sag, h.Don(.56f, 1.30f + Mathf.Cos(ce * 40f + 1f) * .10f, -.52f + Mathf.Sin(ce * 40f + 1f) * .10f), yk, k); return;
            }
            float al = SS(E[0], E[1] - .4f, t), kal = SS(E[1] - .4f, E[1] + .15f, t), yak = SS(E[2] - .35f, E[3], t), sur = SS(E[3], E[4] - .15f, t), kap = SS(E[4], E[4] + .2f, t), son = SS(E[5], E[5] + .3f, t); if (t < E[0] * .7f || son >= 1f) return; Eg(.62f * al * (1f - kal) + .10f * kal * (1f - kap) + .30f * sur * (1f - kap) + .08f);
            float kt = h.kn > 16 ? .9f : h.kn > 8 ? .6f : .3f; var a0 = kok.position + f * .62f; a0.y = (float)h.y + kt + .10f; var a1 = kok.position + f * .33f + yk * 1.14f; var p = Vector3.Lerp(a0, a1, kal); p.y += Mathf.Sin(kal * Mathf.PI) * .08f; var us = (sl + yk * (.18f * kal)).normalized; var ax = h.Eksen; p = Vector3.Lerp(p, h.Ns(0, 0, Mathf.Lerp(-1.52f, -.86f, sur)), yak); us = Vector3.Lerp(us, ax, yak).normalized;
            h.elYer = p; h.elDon = Quaternion.FromToRotation(yk, us); if (t > E[0] + (E[1] - E[0]) * .45f && t < E[4] + .25f) h.elVar = true; float ag = k * SS(E[0] * .7f, E[0] + .15f, t) * (1f - son);
            var h1 = p + us * Mathf.Lerp(-.17f, -.33f, yak); h1.y -= .07f * (1f - yak); var h2 = p + us * .16f; h2.y -= .075f; float kol = Mathf.Max(SS(E[2] - .1f, E[2] + .15f, t) * (1f - SS(E[3] - .1f, E[3] + .15f, t)), kap); h2 = Vector3.Lerp(h2, h.Ns(.345 + h.km * .27, .10, -1.10), kol); if (kap > 0f) h1 = Vector3.Lerp(h1, h.Don(-.36, 1.15, -1.15), kap);
            El(_sag, h1, Vector3.Lerp(us, yk, .1f), ag); El(_sol, h2, Vector3.Lerp(us, yk, kol), ag);
        }

        /// <summary>roket1915.js poz: nişanda sağ el dürbünde, sol el yükseliş kolunda; dolumda roketi sandıktan alır, kızağa sürer.</summary>
        public void RoketPoz(Roketatar m, float dt, float uz)
        {
            if (m == null && _rw <= 0f) return; _rw = Mathf.Clamp01(_rw + (m != null ? dt * 4f : -dt * 5f)); var h = m ?? _r; _r = h; if (_rw <= 0f || h == null || uz > 50f || _bas == null || _sol == null || _sag == null) return; if ((kok.position - h.Yer).sqrMagnitude > 16f) { _rw = 0f; return; } PozAl(); float k = _rw * _rw * (3f - 2f * _rw), t = h.dol == 2 ? h.t : -1f; Vector3 f = kok.forward, sg = kok.right, sl = -sg, yk = Vector3.up;
            void Eg(float a) { for (int i = 0; i < 3; i++) Don(_bel[i], sg, a * Pay[i] * k); Don(_bas, sg, -a * .3f * k); } void El(Kol e, Vector3 hd, float ag) { if (ag <= .01f) return; var il = hd - e.k.U.position; il.y *= .5f; ElKoy(e, hd, il, yk, ag); } var R = h.Ray; Vector3 N(double x, double y, double z) { R.Nokta(x, y, z, s_n); return new Vector3(-(float)s_n.x, (float)s_n.y, (float)s_n.z); }
            if (t < 0f) { Eg(.22f); El(_sag, N(-.17, .33, -.32), k); El(_sol, N(.24, .03, -.06), k); return; }
            float al = SS(.9f, 1.5f, t), kal = SS(1.5f, 2.1f, t), sur = SS(2.9f, 3.6f, t), son = SS(3.7f, 4.2f, t); if (al <= 0f || son >= 1f) return; Eg(.55f * al * (1f - kal)); var p = kok.position + f * .55f; p.y += Mathf.Lerp(.5f, 1.15f, kal); float ya = SS(2.5f, 2.9f, t); p = Vector3.Lerp(p, N(0, .36, Mathf.Lerp(-1.1f, .38f, sur) - .3f), ya); float ag = k * al * (1f - son); El(_sag, p - sl * (.13f * (1f - ya)) - f * (.15f * ya), ag); El(_sol, p + sl * (.15f * (1f - ya)) + f * (.15f * ya), ag);
        }
        static readonly Nokta s_n = new Nokta();
    }
}
