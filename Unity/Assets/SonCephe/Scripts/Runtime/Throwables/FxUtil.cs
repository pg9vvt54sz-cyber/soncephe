using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Throwables
{
    /// <summary>Kodla partikül efektleri kurmak için yardımcılar (URP Particles/Unlit, yumuşak nokta dokusu).</summary>
    public static class FxUtil
    {
        static Texture2D s_Dot;
        static Material s_Additive, s_Alpha;

        public static Texture2D SoftDot()
        {
            if (s_Dot != null) return s_Dot;
            const int N = 64;
            s_Dot = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "SC_YumusakNokta" };
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(N * 0.5f, N * 0.5f)) / (N * 0.5f);
                    float a = Mathf.Clamp01(1f - d); a = a * a * (3f - 2f * a);
                    px[y * N + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            s_Dot.SetPixels32(px);
            s_Dot.Apply(false, true);
            return s_Dot;
        }

        public static Material Additive => s_Additive != null ? s_Additive : (s_Additive = Make(true));
        public static Material Alpha => s_Alpha != null ? s_Alpha : (s_Alpha = Make(false));

        static Material Make(bool additive)
        {
            var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            var m = new Material(sh) { name = additive ? "SC_Efekt_Toplamsal" : "SC_Efekt_Saydam" };
            m.SetTexture("_BaseMap", SoftDot());
            m.mainTexture = SoftDot();
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", additive ? 2f : 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
            return m;
        }

        public static ParticleSystem System(Transform parent, string name, Material mat, float lifeMin, float lifeMax, float sizeMin, float sizeMax,
            float speedMin, float speedMax, Gradient colorOverLife, float gravity, float sizeGrow)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifeMin, lifeMax);
            main.startSize = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speedMin, speedMax);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 400;
            var em = ps.emission; em.enabled = true; em.rateOverTime = 0f;
            var sh = ps.shape; sh.enabled = true; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.3f;
            var col = ps.colorOverLifetime; col.enabled = true; col.color = colorOverLife;
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, sizeGrow));
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return ps;
        }

        public static Gradient Fade(Color a, Color b, float peakAlpha, float peakAt = 0.1f)
        {
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(a, 0f), new GradientColorKey(b, 1f) },
                      new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(peakAlpha, peakAt), new GradientAlphaKey(0f, 1f) });
            return g;
        }

        public static void Burst(ParticleSystem ps, int count)
        {
            ps.Clear(true);
            ps.Play(true);
            ps.Emit(count);
        }
    }
}
