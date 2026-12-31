using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Rehine
{
    /// <summary>Gece, gün doğumu, gece görüşü ve yangın/patlama ışıkları.</summary>
    public sealed class Isik : MonoBehaviour
    {
        public static Isik b; Light gunes; Material gok; Bloom bloom; Vignette vinyet; FilmGrain gren; ColorAdjustments renk; ChannelMixer karisim; Tonemapping ton; float gorus, gunduz = -1; readonly Vector4[] ip = new Vector4[8]; readonly Vector4[] ic = new Vector4[8];
        struct I { public Vector3 p; public float menzil; public Color c; public float puan; } readonly List<I> aday = new List<I>(); struct Flas { public Vector3 p; public float menzil, bas, sure; public Color c; } readonly List<Flas> flas = new List<Flas>(); readonly List<Vector3> yangin = new List<Vector3>();
        static readonly int P = Shader.PropertyToID("_RIsikP"), C = Shader.PropertyToID("_RIsikC"), FP = Shader.PropertyToID("_RFenerP"), FD = Shader.PropertyToID("_RFenerD"), GO = Shader.PropertyToID("_RGok"), ZE = Shader.PropertyToID("_RZemin"), SI = Shader.PropertyToID("_RSis"), SA = Shader.PropertyToID("_RSisA");

        void Awake()
        {
            b = this; var g = new GameObject("Gunes"); g.transform.SetParent(transform, false); gunes = g.AddComponent<Light>(); gunes.type = LightType.Directional; gunes.shadows = LightShadows.Soft; gunes.shadowStrength = 1; gunes.shadowBias = .05f; gunes.shadowNormalBias = .4f; RenderSettings.sun = gunes;
            gok = new Material(Varlik.Golge("Gok")); gok.SetTexture("_MainTex", Varlik.Al<Texture2D>("Doku/Gok")); RenderSettings.skybox = gok; RenderSettings.fog = false; RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = Color.black; RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            var v = new GameObject("Islem").AddComponent<Volume>(); v.transform.SetParent(transform, false); v.isGlobal = true; var pr = ScriptableObject.CreateInstance<VolumeProfile>(); v.sharedProfile = pr;
            ton = pr.Add<Tonemapping>(true); ton.mode.value = TonemappingMode.Neutral; bloom = pr.Add<Bloom>(true); bloom.threshold.value = 1.1f; bloom.intensity.value = .35f; bloom.scatter.value = .6f; bloom.highQualityFiltering.value = false; vinyet = pr.Add<Vignette>(true); vinyet.intensity.value = .18f; vinyet.smoothness.value = .5f; gren = pr.Add<FilmGrain>(true); gren.type.value = FilmGrainLookup.Medium1; gren.intensity.value = 0; renk = pr.Add<ColorAdjustments>(true); karisim = pr.Add<ChannelMixer>(true);
        }
        public void Yanginlar() { yangin.Clear(); foreach (var n in Varlik.harita.noktalar) if (n.tur == 2) yangin.Add(Varlik.V(n.p)); }
        public IReadOnlyList<Vector3> YanginYerleri => yangin; public float Gunduz => gunduz; public bool Gorus;
        public void Parla(Vector3 p, float menzil, Color c, float sure) { if (flas.Count > 40) flas.RemoveAt(0); flas.Add(new Flas { p = p, menzil = menzil, c = c, bas = Time.time, sure = sure }); }
        public void Ekle(Vector3 p, float menzil, Color c) { float d = (p - Camera.main.transform.position).sqrMagnitude; if (d < 6400) aday.Add(new I { p = p, menzil = menzil, c = c, puan = d / Mathf.Max(.2f, c.maxColorComponent * menzil) }); }

        /// <summary>Kamera yerleştikten sonra her kare çağrılır.</summary>
        public void Guncelle(Camera k, float yeniGunduz, float dt)
        {
            gunduz = yeniGunduz; float s = Mathf.SmoothStep(0, 1, gunduz), saf = Mathf.Clamp01(gunduz * 2) * Mathf.Clamp01((1 - gunduz) * 2); gorus = Mathf.MoveTowards(gorus, Gorus ? 1 : 0, dt * 3.5f);
            var ay = new Vector3(-.42f, .62f, .38f).normalized; var gun = new Vector3(-.55f, Mathf.Lerp(.12f, .62f, s), -.45f).normalized; var yon = gunduz < .15f ? ay : gun; gunes.transform.rotation = Quaternion.LookRotation(-yon); float gec = gunduz < .15f ? 1 - gunduz / .15f : (gunduz - .15f) / .85f; gunes.color = gunduz < .15f ? new Color(.48f, .60f, .86f) : Color.Lerp(new Color(1, .58f, .32f), new Color(1, .90f, .76f), gec); gunes.intensity = gunduz < .15f ? .20f * gec : 1.35f * gec;
            Color go = Color.Lerp(new Color(.030f, .039f, .062f), new Color(.52f, .53f, .56f), s) + new Color(.10f, .05f, .03f) * saf, ze = Color.Lerp(new Color(.017f, .019f, .026f), new Color(.42f, .38f, .33f), s), si = Color.Lerp(new Color(.012f, .016f, .026f), new Color(.60f, .55f, .47f), s) + new Color(.10f, .05f, .02f) * saf; if (gorus > 0) { go += new Color(.075f, .075f, .075f) * gorus * (1 - s); ze += new Color(.05f, .05f, .05f) * gorus * (1 - s); }
            Shader.SetGlobalVector(GO, go); Shader.SetGlobalVector(ZE, ze); Shader.SetGlobalVector(SI, si); Shader.SetGlobalVector(SA, new Vector4(Mathf.Lerp(.0075f, .0036f, s), .6f, 0, 0)); gok.SetFloat("_Gunduz", s); gok.SetVector("_Ay", ay); k.backgroundColor = si;
            // ışık adayları: yangınlar, molotoflar, anlık parlamalar
            float z = Time.time; for (int i = 0; i < yangin.Count; i++) { float t = .75f + .25f * Mathf.PerlinNoise(z * 7, i * 3.7f); Ekle(yangin[i] + Vector3.up * .7f, 9, new Color(1.5f, .62f, .20f) * t); }
            for (int i = flas.Count - 1; i >= 0; i--) { var f = flas[i]; float t = (z - f.bas) / f.sure; if (t >= 1) { flas.RemoveAt(i); continue; } Ekle(f.p, f.menzil, f.c * ((1 - t) * (1 - t) * (1 - .72f * gorus))); }
            aday.Sort((x, y) => x.puan.CompareTo(y.puan)); for (int i = 0; i < 8; i++) { if (i < aday.Count) { var a = aday[i]; ip[i] = new Vector4(a.p.x, a.p.y, a.p.z, 1 / (a.menzil * a.menzil)); ic[i] = a.c; } else { ip[i] = new Vector4(0, -999, 0, 1); ic[i] = Vector4.zero; } } aday.Clear(); Shader.SetGlobalVectorArray(P, ip); Shader.SetGlobalVectorArray(C, ic);
            var kt = k.transform; Shader.SetGlobalVector(FP, new Vector4(kt.position.x, kt.position.y, kt.position.z, .34f * gorus)); var fd = kt.forward; Shader.SetGlobalVector(FD, new Vector4(fd.x, fd.y, fd.z, .55f));
            // gece görüşü: tek renk yeşil, parlaklık artışı, gren
            float e = gorus; renk.postExposure.value = Mathf.Lerp(Mathf.Lerp(.55f, .32f, s), 2.3f - 1.9f * s, e); renk.contrast.value = Mathf.Lerp(8, 14, e); karisim.redOutRedIn.value = Mathf.Lerp(100, 6, e); karisim.redOutGreenIn.value = 10 * e; karisim.redOutBlueIn.value = 3 * e; karisim.greenOutRedIn.value = 38 * e; karisim.greenOutGreenIn.value = Mathf.Lerp(100, 62, e); karisim.greenOutBlueIn.value = 20 * e; karisim.blueOutRedIn.value = 9 * e; karisim.blueOutGreenIn.value = 16 * e; karisim.blueOutBlueIn.value = Mathf.Lerp(100, 5, e); gren.intensity.value = .4f * e; vinyet.intensity.value = Mathf.Lerp(.18f, .42f, e); bloom.intensity.value = Mathf.Lerp(.35f, .8f, e); Varlik.IsiParlaklik(e * (1 - s) * .32f);
        }
    }
}
