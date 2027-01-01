using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using SonCephe.Web.Karakter;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>
    /// Lobi duruşunda silahın tutuluşu (web/kavrama.js tutus, 'lobi' pozu): silah omuz cebine göre yerleşir, göğse girmez, iki el silaha uzanır, parmaklar kavrar.
    /// Animator pozundan sonra, karakter başına bir kez çağrılır. Silah sağ ele bağlı olduğundan (SilahGorunum.EleTak) sağ el yerine oturunca silah da oturur.
    /// </summary>
    public sealed partial class LobiTutus
    {
        sealed class Kol { public Transform S, U, F, H; public readonly Transform[] g = new Transform[15]; public Quaternion h0; public float don, zemin = -9f; public bool dVar; }
        sealed class Yuzey { public float x0, y0, a; public int n, m; public float[] z; }
        static readonly string[] Par = { "Thumb", "Index", "Middle", "Ring", "Pinky" }, Bog = { "Proximal", "Intermediate", "Distal" };
        static readonly Dictionary<string, Yuzey> s_Yuz = new Dictionary<string, Yuzey>(); static Task s_Is;
        readonly Kol _sol = new Kol(), _sag = new Kol(); Transform _kok, _gogus, _bas, _boyun; KarakterOlcu _o; Yuzey _yz; string _kar = ""; bool _hazir;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Sifirla() { s_Yuz.Clear(); s_Is = null; }
        /// <summary>Tutuş verisi ve karakterlerin ölçülmüş göğüs yüzeyi.</summary>
        public static Task Yukle() => s_Is ??= YukleIc();
        static async Task YukleIc()
        {
            await TutusVeri.Yukle(); await SilahVeri.Yukle(); string t = await WebTablo.Metin("Veri/tutus"); if (t == null) { s_Is = null; return; }
            foreach (var kv in WebTablo.Alt(WebTablo.Coz(t), "karakter")) { var y = SCJson.O(SCJson.Get(SCJson.O(kv.Value), "yuz")); if (y != null) s_Yuz[kv.Key] = new Yuzey { x0 = WebTablo.F(y, "x0"), y0 = WebTablo.F(y, "y0"), a = WebTablo.F(y, "a"), n = (int)WebTablo.F(y, "n"), m = (int)WebTablo.F(y, "m"), z = WebTablo.Sayilar(SCJson.Get(y, "z")) }; }
        }

        public void Kur(KarakterGorunum g)
        {
            _kar = g.Karakter; _kok = g.Kok; _hazir = false; _o = TutusVeri.Olcu(_kar) ?? TutusVeri.Olcu("Erkek"); if (!s_Yuz.TryGetValue(_kar, out _yz)) s_Yuz.TryGetValue("Erkek", out _yz);
            _gogus = g.Kemik("UpperChest"); _bas = g.Kemik("Head"); _boyun = g.Kemik("Neck"); _hazir = Bagla(_sol, g.Kemik, "Left_") & Bagla(_sag, g.Kemik, "Right_") && _kok != null && _gogus != null && _bas != null && _boyun != null && _o != null;
        }
        static bool Bagla(Kol k, Func<string, Transform> kemik, string y)
        {
            k.S = kemik(y + "Shoulder"); k.U = kemik(y + "UpperArm"); k.F = kemik(y + "LowerArm"); k.H = kemik(y + "Hand"); for (int i = 0; i < 15; i++) k.g[i] = kemik(y + Par[i / 3] + Bog[i % 3]); if (k.U == null || k.F == null || k.H == null) return false; k.h0 = k.H.localRotation; return true;
        }

        /// <summary>pay: silahın eldeliği 0-1 (sırttan ele geçerken artar). solPay: sol elin silahta kalma payı (şarjör değiştirirken 0).</summary>
        public void Kare(string silah, float pay, float solPay = 1f)
        {
            if (!_hazir || pay <= .002f) return; var b = SilahVeri.Bul(silah); var t = TutusVeri.Bul(_kar, silah); if (b == null || t == null || t.sag == null) return; var pr = TutusVeri.Profil(b.tur); if (pr == null || !pr.Poz("lobi", out var p)) return;
            float s = _kok.lossyScale.x; var kq = _kok.rotation; var kt = Quaternion.Inverse(kq); Vector3 Yerel(Vector3 d) => kt * (d - _kok.position) / s; Vector3 Dunya(Vector3 y) => _kok.position + kq * (y * s);
            // silahın kök uzayındaki dönüşü ve yeri
            var q = Euler(p.egim, p.yon, p.yatis); Vector3 yer; var gq = kt * _gogus.rotation * Quaternion.Inverse(_o.cepDonus); var gp = Yerel(_gogus.position); float kol = _o.ustKol + _o.onKol;
            if (b.Tabanca) { var bp = Yerel(_bas.position); var ny = Yerel(_boyun.position); yer = new Vector3(ny.x, bp.y + _o.goz.y * .9f - (b.gez - b.kabza.y), ny.z) + new Vector3(-p.x, p.y, kol * .8f * p.z) - q * b.kabza; }
            else { var dip = b.dipcikVar ? b.dipcik : new Vector3(0f, b.kabza.y + .03f, b.kabza.z - .17f); yer = gq * _o.cep + gp + p.Konum - q * dip; }
            // dipçik göğse girmez: ölçülmüş ön yüzeye göre öne itilir
            float it = 0f; var gt = Quaternion.Inverse(gq);
            if (b.dipcikVar) { for (int i = 0; i < 5; i++) for (int j = -1; j < 2; j += 2) { Vector2 n = s_Dip[i]; bool yk = n.y < .05f; Bak(new Vector3(j * .018f, b.dipcik.y + n.x * (yk ? 1f : .4f), b.dipcik.z + n.y), yk ? 0f : .008f); } }
            else Bak(new Vector3(0f, b.kabza.y + .06f, b.kutu.min.z), .03f);
            void Bak(Vector3 n, float w) { var a = gt * (q * n + yer - gp); if (a.z > -.12f) it = Mathf.Max(it, On(-a.x, a.y) + w - a.z); }
            if (it > .0005f) yer += gq * new Vector3(0f, 0f, Mathf.Min(it, .22f));
            // yetişmeyen el varsa silah o omza yaklaşır
            if (t.sol != null && !b.Tabanca) for (int i = 0; i < 4; i++) { float e = Kisa(_sol, Dunya(yer + q * t.sol.yer), s, kol, out var y1); if (e > 0f) yer += kt * y1 * (e / s); float f = Kisa(_sag, Dunya(yer + q * t.sag.yer), s, kol, out var y2); if (f > 0f) yer += kt * y2 * (f / s); if (e <= 0f && f <= 0f) break; }
            El(_sag, Dunya(yer + q * t.sag.yer), kq * q * t.sag.donus, t.sag, pay, s, kol, true, true); if (t.sol != null && pay * solPay > .002f) El(_sol, Dunya(yer + q * t.sol.yer), kq * q * t.sol.donus, t.sol, pay * solPay, s, kol, false, false);
        }
        static readonly Vector2[] s_Dip = { new Vector2(.05f, .012f), new Vector2(-.07f, .012f), new Vector2(0f, .1f), new Vector2(0f, .2f), new Vector2(-.03f, .3f) };

        // three.js Euler 'YXZ' (radyan) → Unity
        static Quaternion Euler(float x, float y, float z) => Quaternion.AngleAxis(-y * Mathf.Rad2Deg, Vector3.up) * Quaternion.AngleAxis(x * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-z * Mathf.Rad2Deg, Vector3.forward);

        float On(float x, float y)
        {
            var Y = _yz; if (Y == null) return -9f; float i = (x - Y.x0) / Y.a, j = (y - Y.y0) / Y.a; if (i < 0f || j < 0f || i >= Y.n - 1 || j >= Y.m - 1) return -9f; int a = (int)i, b = (int)j, k = b * Y.n + a; if (k + Y.n + 1 >= Y.z.Length) return -9f;
            float u = i - a, v = j - b, p = Y.z[k], q = Y.z[k + 1], r = Y.z[k + Y.n], s = Y.z[k + Y.n + 1]; return p < -5f || q < -5f || r < -5f || s < -5f ? -9f : Mathf.Lerp(Mathf.Lerp(p, q, u), Mathf.Lerp(r, s, u), v);
        }

        static float Kisa(Kol e, Vector3 h, float s, float kol, out Vector3 yon) { Vector3 a = e.U.position, d = a - h; float uz = d.magnitude, en = (Vector3.Distance(a, e.F.position) + Vector3.Distance(e.F.position, e.H.position)) * .9985f + (e.S != null ? .05f * s : 0f); yon = uz > 1e-4f ? d / uz : Vector3.zero; return uz - en; }

        void El(Kol e, Vector3 h, Quaternion don, ElTutus t, float w, float s, float kol, bool sag, bool duz, Vector3 dirsek = default)
        {
            Quaternion u0 = e.U.rotation, f0 = e.F.rotation, h0 = e.H.rotation; var s0 = e.S != null ? e.S.rotation : default; Vector3 a = e.U.position, hk = e.H.position, dk = Dir(e); float uz = Vector3.Distance(a, h) / s - kol * .9f;
            if (uz > 0f && e.S != null) { Vector3 b = e.S.position, c = a - b, ek = Vector3.Cross(c, h - b); float l = c.magnitude / s; if (l > .02f && ek.sqrMagnitude > 1e-8f) e.S.rotation = Quaternion.AngleAxis(Mathf.Clamp(uz * 1.3f / l, 0f, .62f) * Mathf.Rad2Deg, ek.normalized) * e.S.rotation; }
            Ik(e, h); Dirsek(e, dirsek != Vector3.zero ? dirsek : _kok.rotation * (sag ? new Vector3(.62f, -1f, -.18f) : new Vector3(-.3f, -1f, -.18f))); Ik(e, h); Rahat(e, don, sag, s); e.H.rotation = don; Bukum(e);
            if (w < .999f)
            {   // geçiş: el klipteki yerinden tutuşa düz gider, dirsek birlikte döner. Dönüşler ayrı ayrı karıştırılsa kol iki poz ters düşünce bir karede öbür yandan geçerdi
                Quaternion u1 = e.U.rotation, f1 = e.F.rotation, h1 = e.H.rotation; var d1 = Dir(e); var hh = Vector3.Lerp(hk, h, w); var dd = Vector3.Slerp(dk, d1, w); if (e.S != null) e.S.rotation = Quaternion.Slerp(s0, e.S.rotation, w);
                void Kur(Quaternion u, Quaternion f) { e.U.rotation = u; e.F.rotation = f; Ik(e, hh); if (dd.sqrMagnitude > 1e-6f) Dirsek(e, dd); Ik(e, hh); }
                Kur(u0, f0); u0 = e.U.rotation; f0 = e.F.rotation; Kur(u1, f1); u1 = e.U.rotation; f1 = e.F.rotation; e.U.rotation = Quaternion.Slerp(u0, u1, w); e.F.rotation = Quaternion.Slerp(f0, f1, w); e.H.rotation = Quaternion.Slerp(h0, h1, w);
            }
            if (t.parmak == null) return; for (int i = 0; i < 15 && i < t.parmak.Length; i++) { if (e.g[i] == null) continue; var q = duz && t.tetikDisi != null && i > 2 && i < 6 && i - 3 < t.tetikDisi.Length ? t.tetikDisi[i - 3] : t.parmak[i]; e.g[i].localRotation = w < .999f ? Quaternion.Slerp(e.g[i].localRotation, q, w) : q; }
        }

        static void Ik(Kol e, Vector3 h)
        {
            Vector3 a = e.U.position, b = e.F.position, c = e.H.position; float ab = Vector3.Distance(a, b), bc = Vector3.Distance(b, c); if (ab < 1e-4f || bc < 1e-4f) return; float L = Mathf.Clamp(Vector3.Distance(a, h), Mathf.Abs(ab - bc) + .001f, (ab + bc) * .9995f);
            float c0 = Mathf.Acos(Mathf.Clamp(Vector3.Dot((a - b).normalized, (c - b).normalized), -1f, 1f)), c1 = Mathf.Acos(Mathf.Clamp((ab * ab + bc * bc - L * L) / (2f * ab * bc), -1f, 1f)); var ek = Vector3.Cross(c - a, b - a); if (ek.sqrMagnitude < 1e-10f) ek = Vector3.right; e.F.rotation = Quaternion.AngleAxis((c1 - c0) * Mathf.Rad2Deg, ek.normalized) * e.F.rotation;
            Vector3 d = (e.H.position - a).normalized, y = (h - a).normalized; ek = Vector3.Cross(d, y); if (ek.sqrMagnitude > 1e-12f) e.U.rotation = Quaternion.AngleAxis(Mathf.Acos(Mathf.Clamp(Vector3.Dot(d, y), -1f, 1f)) * Mathf.Rad2Deg, ek.normalized) * e.U.rotation;
        }
        // dirseğin omuz–el çizgisinden dışa yönü
        static Vector3 Dir(Kol e) { Vector3 a = e.U.position, d = (e.H.position - a).normalized, b = e.F.position - a; return (b - d * Vector3.Dot(b, d)).normalized; }
        static void Dirsek(Kol e, Vector3 yon)
        {
            Vector3 a = e.U.position, d = e.H.position - a; float L = d.magnitude; if (L < 1e-4f) return; d /= L; Vector3 b = e.F.position - a; b -= d * Vector3.Dot(b, d); Vector3 f = yon - d * Vector3.Dot(yon, d); if (b.sqrMagnitude < 1e-7f || f.sqrMagnitude < 1e-7f) return; e.U.rotation = Quaternion.AngleAxis(Vector3.SignedAngle(b, f, d), d) * e.U.rotation;
        }
        // elin kendi ekseni etrafındaki dönüşünün yarısı ön kola dağılır: bilek burulup incelmez
        static void Bukum(Kol e)
        {
            Vector3 d = e.H.localPosition.normalized; var q = e.H.localRotation * Quaternion.Inverse(e.h0); if (q.w < 0f) q = new Quaternion(-q.x, -q.y, -q.z, -q.w); float tw = 2f * Mathf.Atan2(q.x * d.x + q.y * d.y + q.z * d.z, q.w), k = Mathf.Clamp(tw * .5f, -.9f, .9f); if (Mathf.Abs(k) < .001f) return;
            var r = Quaternion.AngleAxis(k * Mathf.Rad2Deg, d); e.F.localRotation *= r; e.H.localRotation = Quaternion.Inverse(r) * e.H.localRotation;
        }
    }
}
