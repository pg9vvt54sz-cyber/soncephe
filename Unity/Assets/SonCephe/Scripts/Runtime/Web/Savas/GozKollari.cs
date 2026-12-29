using System.Collections.Generic;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Birinci şahıs kolları: karakterin yalnız kol ve el üçgenlerini gösteren ikinci görünümü (KarakterGorunum.GorusSec(Birinci)) kameranın altına oturtulur; eller iki kemikli IK ile silahın tutma yerlerine gider
    /// (web/game.js buildArms, vmArms; kavrama.js fppEller, el, dirsek, bukum). Hesap ölçeksiz uzayda yapılır, bu yüzden GozSilahi kolları yerleştirirken kökün ölçeği 1'dir.
    /// </summary>
    public sealed class GozKollari
    {
        sealed class Kol { public Transform S, U, F, H; public readonly Transform[] g = new Transform[15]; public Quaternion h0; public readonly Quaternion[] g0 = new Quaternion[15]; public float tw; public bool twVar; public Vector3 parmak, enlem; }
        static readonly string[] Yan = { "Left", "Right" }, Par = { "Thumb", "Index", "Middle", "Ring", "Pinky" }, Bog = { "Proximal", "Intermediate", "Distal" };
        readonly Kol[] _k = { new Kol(), new Kol() }; readonly List<Transform> _ke = new List<Transform>(), _go = new List<Transform>(); Quaternion[] _poz = new Quaternion[0]; bool _pozVar; float _boy; Transform _gogus, _bas; readonly HashSet<string> _ad = new HashSet<string>();
        public Transform Kok { get; private set; } public string Karakter { get; private set; } = ""; public bool Hazir { get; private set; }

        /// <summary>kok: kol görünümünün kökü (kendi Animator'ı durdurulur) · govde: oyuncunun asıl gövdesi; temel poz ondan alınır.</summary>
        public bool Kur(Transform kok, Animator an, Transform govde, Animator gan, string karakter)
        {
            Hazir = _pozVar = false; Kok = kok; Karakter = karakter; _ke.Clear(); _go.Clear(); if (kok == null) return false; var A = Topla(kok); var G = govde != null ? Topla(govde) : new Dictionary<string, Transform>(); if (an != null) an.enabled = false; if (gan != null) gan.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            Transform B(string ad, HumanBodyBones h) => A.TryGetValue(ad, out var t) ? t : an != null && an.isHuman ? an.GetBoneTransform(h) : null;
            for (int y = 0; y < 2; y++)
            {
                var k = _k[y]; string n = Yan[y] + "_"; bool sol = y == 0; k.S = B(n + "Shoulder", sol ? HumanBodyBones.LeftShoulder : HumanBodyBones.RightShoulder); k.U = B(n + "UpperArm", sol ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm); k.F = B(n + "LowerArm", sol ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm); k.H = B(n + "Hand", sol ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
                if (k.U == null || k.F == null || k.H == null) return false; k.h0 = k.H.localRotation; k.twVar = false; int b0 = (int)(sol ? HumanBodyBones.LeftThumbProximal : HumanBodyBones.RightThumbProximal); for (int i = 0; i < 15; i++) { k.g[i] = B(n + Par[i / 3] + Bog[i % 3], (HumanBodyBones)(b0 + i)); if (k.g[i] != null) k.g0[i] = k.g[i].localRotation; }
                if (k.g[6] != null && k.g[3] != null && k.g[12] != null) { k.parmak = k.g[6].localPosition.normalized; k.enlem = k.g[3].localPosition - k.g[12].localPosition; }
            }
            _gogus = B("UpperChest", HumanBodyBones.UpperChest); if (_gogus == null) _gogus = B("Chest", HumanBodyBones.Chest); _bas = B("Head", HumanBodyBones.Head); if (_gogus == null) return false;
            foreach (var kv in A) if (G.TryGetValue(kv.Key, out var g) && kv.Value != kok) { _ke.Add(kv.Value); _go.Add(g); }
            _poz = new Quaternion[_ke.Count]; _boy = Vector3.Distance(_k[1].U.position, _k[1].F.position) + Vector3.Distance(_k[1].F.position, _k[1].H.position); return Hazir = true;
        }
        public void Birak() { Hazir = false; Kok = null; _ke.Clear(); _go.Clear(); }
        static Dictionary<string, Transform> Topla(Transform k) { var s = new Dictionary<string, Transform>(80); void T(Transform t) { if (!s.ContainsKey(t.name)) s[t.name] = t; for (int i = 0; i < t.childCount; i++) T(t.GetChild(i)); } T(k); return s; }

        /// <summary>Gövdenin o anki pozunu alır. sabit: gövde silahı duruşta tutuyor; bu poz bundan sonra temel olarak saklanır.</summary>
        public void PozAl(bool canli, bool sabit)
        {
            if (canli || !_pozVar) { for (int i = 0; i < _ke.Count; i++) if (_ke[i] != null && _go[i] != null) { var q = _go[i].localRotation; _ke[i].localRotation = q; if (sabit) _poz[i] = q; } if (sabit) _pozVar = true; }
            else for (int i = 0; i < _ke.Count; i++) if (_ke[i] != null) _ke[i].localRotation = _poz[i];
        }
        /// <summary>Göğsü (ya da yumrukta başı) dünyada verilen yere getirir.</summary>
        public void Yerlestir(Vector3 yer, Quaternion don, bool bas) { Kok.rotation = don; var t = bas && _bas != null ? _bas : _gogus; Kok.position += yer - t.position; }

        /// <summary>Elin dünyadaki hedefi. ac: parmakların açılması; duz: işaret parmağı tetiğin dışında.</summary>
        public void El(bool sag, Vector3 yer, Quaternion don, ElTutus t, ElTutus t2, float k2, bool duz, float ac = 0f)
        {
            var e = _k[sag ? 1 : 0]; Vector3 a = e.U.position; float uz = Vector3.Distance(a, yer) - _boy * .9f;
            if (uz > 0f && e.S != null) { Vector3 b = e.S.position, c = a - b, ek = Vector3.Cross(c, yer - b); float l = c.magnitude; if (l > .02f && ek.sqrMagnitude > 1e-8f) e.S.rotation = Quaternion.AngleAxis(Mathf.Clamp(uz * 1.3f / l, 0f, .62f) * Mathf.Rad2Deg, ek.normalized) * e.S.rotation; }
            Ik(e, yer); Dirsek(e, Kok.rotation * (sag ? new Vector3(.62f, -1f, -.18f) : new Vector3(-.3f, -1f, -.18f))); Ik(e, yer); e.H.rotation = don; Bukum(e); if (t == null || t.parmak == null) return;
            for (int i = 0; i < 15; i++)
            {
                if (e.g[i] == null) continue; var q = duz && t.tetikDisi != null && i > 2 && i < 6 && i - 3 < t.tetikDisi.Length ? t.tetikDisi[i - 3] : t.parmak[i]; if (t2 != null && t2.parmak != null && k2 > 0f) q = Quaternion.Slerp(q, t2.parmak[i], k2); if (ac > .01f && !(i > 2 && i < 6)) q = Quaternion.Slerp(q, e.g0[i], ac * .8f); e.g[i].localRotation = q;
            }
        }
        public Transform SolEl => _k[0].H;
        /// <summary>Kurma kolunu tutan sol elin dönüşü (parmaklar sağa uzanır, avuç aşağı).</summary>
        public Quaternion KurmaDon(Quaternion silah, bool tabanca)
        {
            var e = _k[0]; if (e.parmak == Vector3.zero) return silah; return silah * Taban(DolumEgrisi.KurmaParmak(tabanca), new Vector3(.15f, .05f, -1f)) * Quaternion.Inverse(Taban(e.parmak, e.enlem));
        }
        // parmak yönü ileri, serçeden işarete yön yukarı olan taban
        static Quaternion Taban(Vector3 f, Vector3 y) => Quaternion.LookRotation(f, y);

        static void Ik(Kol e, Vector3 h)
        {
            Vector3 a = e.U.position, b = e.F.position, c = e.H.position; float ab = Vector3.Distance(a, b), bc = Vector3.Distance(b, c); if (ab < 1e-4f || bc < 1e-4f) return; float L = Mathf.Clamp(Vector3.Distance(a, h), Mathf.Abs(ab - bc) + .001f, (ab + bc) * .9995f);
            float c0 = Mathf.Acos(Mathf.Clamp(Vector3.Dot((a - b).normalized, (c - b).normalized), -1f, 1f)), c1 = Mathf.Acos(Mathf.Clamp((ab * ab + bc * bc - L * L) / (2f * ab * bc), -1f, 1f)); var ek = Vector3.Cross(c - a, b - a); if (ek.sqrMagnitude < 1e-10f) ek = Vector3.right; e.F.rotation = Quaternion.AngleAxis((c1 - c0) * Mathf.Rad2Deg, ek.normalized) * e.F.rotation;
            Vector3 d = (e.H.position - a).normalized, y = (h - a).normalized; ek = Vector3.Cross(d, y); if (ek.sqrMagnitude > 1e-12f) e.U.rotation = Quaternion.AngleAxis(Mathf.Acos(Mathf.Clamp(Vector3.Dot(d, y), -1f, 1f)) * Mathf.Rad2Deg, ek.normalized) * e.U.rotation;
        }
        static void Dirsek(Kol e, Vector3 yon)
        {
            Vector3 a = e.U.position, d = e.H.position - a; float L = d.magnitude; if (L < 1e-4f) return; d /= L; Vector3 b = e.F.position - a; b -= d * Vector3.Dot(b, d); Vector3 f = yon - d * Vector3.Dot(yon, d); if (b.sqrMagnitude < 1e-7f || f.sqrMagnitude < 1e-7f) return; e.U.rotation = Quaternion.AngleAxis(Vector3.SignedAngle(b, f, d), d) * e.U.rotation;
        }
        // elin kendi ekseni etrafındaki dönüşünün yarısı ön kola dağılır: bilek burulup incelmez
        static void Bukum(Kol e)
        {
            Vector3 d = e.H.localPosition.normalized; var q = e.H.localRotation * Quaternion.Inverse(e.h0); if (q.w < 0f) q = new Quaternion(-q.x, -q.y, -q.z, -q.w); float tw = 2f * Mathf.Atan2(q.x * d.x + q.y * d.y + q.z * d.z, q.w);
            if (e.twVar) { float n = Mathf.Round((e.tw - tw) / (2f * Mathf.PI)) * 2f * Mathf.PI; if (Mathf.Abs(tw + n) < 4.3f) tw += n; } e.tw = tw; e.twVar = true; float at = Mathf.Abs(tw), k = at > Mathf.PI ? Mathf.Sign(tw) * Mathf.Lerp(.9f, -.9f, (at - Mathf.PI) / (4.3f - Mathf.PI)) : Mathf.Clamp(tw * .5f, -.9f, .9f);
            if (Mathf.Abs(k) < .001f) return; var r = Quaternion.AngleAxis(k * Mathf.Rad2Deg, d); e.F.localRotation *= r; e.H.localRotation = Quaternion.Inverse(r) * e.H.localRotation;
        }
    }
}
