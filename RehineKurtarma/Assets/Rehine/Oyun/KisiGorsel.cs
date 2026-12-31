using UnityEngine;
using UnityEngine.Rendering;

namespace Rehine
{
    /// <summary>Bir askerin, teröristin ya da rehinenin ekrandaki gövdesi. Duruşu AskerDurus hesaplar, burası kemiklere yazar.</summary>
    public sealed class KisiGorsel
    {
        public readonly GameObject g; readonly Transform[] kemik; readonly SkinnedMeshRenderer r; readonly int basNo; readonly Mesh[] lod; public readonly AskerDurus d; readonly MeshFilter silahF; readonly MeshRenderer silahR; readonly Transform silahT; int lodNo = -1; SilahNo silah = (SilahNo)9; float birikme; public DurusIstek istek; Vector3 onceki; Vector3 hiz; bool ilk = true; public readonly string model;
        static readonly string[] SILAH = { "Tufek", "Tabanca", "Bicak" }; public static readonly Vector3[] NAMLU = { new Vector3(-.005f, .105f, .54f), new Vector3(-.005f, .062f, .19f), Vector3.zero };

        public KisiGorsel(Tur tur, byte gorunus, Transform ata)
        {
            string doku, nor; if (tur == Tur.Terorist) { model = "Terorist"; doku = gorunus == 0 ? "Terorist1" : "Terorist2"; nor = "Ali"; } else if (tur == Tur.Rehine) { model = gorunus == 0 ? "Gurbet" : "Ali"; doku = gorunus == 0 ? "Rehine1" : "Rehine2"; nor = model; } else { model = doku = nor = gorunus == 0 ? "Ali" : "Gurbet"; }
            int gv = model == "Gurbet" ? 1 : 0; var I = Varlik.iskelet; g = new GameObject(tur + " " + doku); g.transform.SetParent(ata, false); kemik = new Transform[I.Say]; for (int i = 0; i < I.Say; i++) { var t = new GameObject(I.ad[i]).transform; t.SetParent(I.ata[i] < 0 ? g.transform : kemik[I.ata[i]], false); t.localPosition = Varlik.V(I.yer[gv][i]); kemik[i] = t; }
            var b = new GameObject("Govde"); b.transform.SetParent(g.transform, false); r = b.AddComponent<SkinnedMeshRenderer>(); lod = Varlik.Kisi(model); r.sharedMesh = lod[0]; r.bones = kemik; r.rootBone = kemik[0]; r.localBounds = new Bounds(Vector3.zero, new Vector3(2.4f, 2.4f, 2.4f)); r.sharedMaterial = Varlik.KarakterM(doku, nor, false); r.quality = SkinQuality.Bone4; r.updateWhenOffscreen = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.Camera;
            silahT = new GameObject("Silah").transform; silahT.SetParent(g.transform, false); silahF = silahT.gameObject.AddComponent<MeshFilter>(); silahR = silahT.gameObject.AddComponent<MeshRenderer>(); silahR.lightProbeUsage = LightProbeUsage.Off; silahR.reflectionProbeUsage = ReflectionProbeUsage.Off; d = new AskerDurus(I, gv); basNo = System.Array.IndexOf(I.ad, "Head"); if (basNo < 0) basNo = 0;
        }
        public bool Gorunur { set { if (g.activeSelf != value) { g.SetActive(value); ilk = true; } } }
        /// <summary>Birinci şahısta nişan alınırken silahı tam bakış yönüne çevirir (kabza yerinde kalır).</summary>
        public void SilahCevir(Quaternion q, float n) { silahT.rotation = Quaternion.Slerp(silahT.rotation, q, n); }
        public void GovdeGizle(bool b) { r.shadowCastingMode = b ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On; }
        public Vector3 Namlu => silahT.TransformPoint(NAMLU[(int)silah > 2 ? 0 : (int)silah]); public Quaternion SilahYon => silahT.rotation; public Vector3 Bas => kemik[basNo].position; public float Hiz => new Vector2(hiz.x, hiz.z).magnitude; public Vector3 Silah => silahT.position;

        /// <summary>İstenen hız verilmezse yer değişiminden bulunur.</summary>
        public void Guncelle(Vector3 p, float yaw, float dt, float uzak, Vector3? hizi = null)
        {
            var t = g.transform; t.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); if (ilk) { onceki = p; hiz = Vector3.zero; } var h = hizi ?? (dt > 1e-5f ? (p - onceki) / dt : Vector3.zero); if (h.sqrMagnitude > 200) h = Vector3.zero; onceki = p; hiz = ilk ? h : Vector3.Lerp(hiz, h, 1 - Mathf.Exp(-dt * 12));
            int l = uzak < 14 ? 0 : uzak < 38 ? 1 : 2; if (l != lodNo) { lodNo = l; r.sharedMesh = lod[l]; r.quality = l == 0 ? SkinQuality.Bone4 : SkinQuality.Bone2; silah = (SilahNo)9; }
            if (istek.silah != silah) { silah = istek.silah; string a = SILAH[(int)silah]; silahF.sharedMesh = Varlik.Kati(a)[uzak < 10 ? 0 : 1]; silahR.sharedMaterial = Varlik.KarakterM(a, a, true); }
            // uzaktakilerin duruşu seyrek hesaplanır
            birikme += dt; float ara = uzak < 18 ? 0 : uzak < 40 ? .032f : .066f; if (birikme < ara && !ilk) return; if (!ilk && uzak > 8 && !r.isVisible && istek.hal != Hal.Olu) { birikme = 0; return; } Vector3 y = Quaternion.Euler(0, -yaw, 0) * hiz; istek.hx = y.x; istek.hz = y.z; d.Hesapla(istek, Mathf.Min(birikme, .1f)); birikme = 0; ilk = false;
            var q = d.yerel; kemik[0].localPosition = Varlik.V(d.kalca); for (int i = 0; i < kemik.Length; i++) { if (l > 0 && Parmak(i)) continue; var z = q[i]; kemik[i].localRotation = new Quaternion(z.x, z.y, z.z, z.w); }
            if (silahR.enabled != d.silahVar) silahR.enabled = d.silahVar; if (d.silahVar) silahT.SetLocalPositionAndRotation(Varlik.V(d.silahP), Varlik.Q(d.silahQ));
        }
        static bool[] parmak; static bool Parmak(int i) { if (parmak == null) { var a = Varlik.iskelet.ad; var p = new bool[a.Length]; for (int k = 0; k < p.Length; k++) p[k] = a[k].EndsWith("Distal") || a[k].EndsWith("End") || a[k].EndsWith("Eye"); parmak = p; } return parmak[i]; }
        public void Yok() { Object.Destroy(g); }
    }
}
