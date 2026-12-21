using System.Collections.Generic;
using SonCephe.Cameras;
using UnityEngine;

namespace SonCephe.Throwables
{
    /// <summary>Havuzlanmış patlama efekti: ateş topu, duman, kıvılcım/moloz, ışık flaşı, ses, kamera sarsıntısı.</summary>
    public class ExplosionFx : MonoBehaviour
    {
        static readonly Stack<ExplosionFx> s_Pool = new Stack<ExplosionFx>();
        static Transform s_Root;
        public static AudioClip DefaultClip;   // ses dosyası eklendiğinde atanır

        ParticleSystem m_Fire, m_Smoke, m_Sparks;
        Light m_Light;
        AudioSource m_Audio;
        float m_T = -1f;
        const float Life = 6f;

        public static void Play(Vector3 pos, float scale = 1f)
        {
            var fx = s_Pool.Count > 0 ? s_Pool.Pop() : Create();
            fx.transform.position = pos;
            fx.transform.localScale = Vector3.one * scale;
            fx.gameObject.SetActive(true);
            fx.Run();
            ShakeCameras(pos, 9f * scale);
        }

        public static void ShakeCameras(Vector3 pos, float radius)
        {
            var rig = CameraRigCache();
            if (rig == null || rig.cam == null) return;
            float d = Vector3.Distance(rig.cam.transform.position, pos);
            float k = 1f - Mathf.Clamp01(d / (radius * 4f));
            if (k > 0f) rig.AddShake(0.15f + 0.85f * k * k);
        }

        static CameraRig s_Rig;
        static CameraRig CameraRigCache()
        {
            if (s_Rig == null) s_Rig = FindFirstObjectByType<CameraRig>();
            return s_Rig;
        }

        static ExplosionFx Create()
        {
            if (s_Root == null) { s_Root = new GameObject("SC_PatlamaHavuzu").transform; DontDestroyOnLoad(s_Root.gameObject); }
            var go = new GameObject("Patlama");
            go.transform.SetParent(s_Root, false);
            var fx = go.AddComponent<ExplosionFx>();
            fx.m_Fire = FxUtil.System(go.transform, "AtesTopu", FxUtil.Additive, 0.25f, 0.6f, 1.5f, 3.2f, 2f, 7f,
                FxUtil.Fade(new Color(1f, 0.85f, 0.45f), new Color(1f, 0.25f, 0.05f), 1f, 0.05f), -0.2f, 1.8f);
            fx.m_Smoke = FxUtil.System(go.transform, "Duman", FxUtil.Alpha, 2.5f, 4.5f, 2f, 4f, 0.5f, 2.5f,
                FxUtil.Fade(new Color(0.25f, 0.23f, 0.21f), new Color(0.45f, 0.44f, 0.42f), 0.75f, 0.12f), -0.05f, 2.6f);
            fx.m_Sparks = FxUtil.System(go.transform, "Kivilcim", FxUtil.Additive, 0.4f, 1.2f, 0.05f, 0.14f, 8f, 18f,
                FxUtil.Fade(new Color(1f, 0.8f, 0.4f), new Color(1f, 0.4f, 0.1f), 1f, 0.02f), 1.2f, 0.4f);
            var lg = new GameObject("Flas");
            lg.transform.SetParent(go.transform, false);
            lg.transform.localPosition = Vector3.up * 0.6f;
            fx.m_Light = lg.AddComponent<Light>();
            fx.m_Light.type = LightType.Point;
            fx.m_Light.color = new Color(1f, 0.65f, 0.3f);
            fx.m_Light.range = 14f;
            fx.m_Light.shadows = LightShadows.None;
            fx.m_Light.enabled = false;
            fx.m_Audio = go.AddComponent<AudioSource>();
            fx.m_Audio.spatialBlend = 1f;
            fx.m_Audio.rolloffMode = AudioRolloffMode.Linear;
            fx.m_Audio.maxDistance = 250f;
            fx.m_Audio.playOnAwake = false;
            return fx;
        }

        void Run()
        {
            m_T = 0f;
            FxUtil.Burst(m_Fire, 28);
            FxUtil.Burst(m_Smoke, 22);
            FxUtil.Burst(m_Sparks, 40);
            m_Light.enabled = true;
            m_Light.intensity = 12f;
            if (DefaultClip != null) m_Audio.PlayOneShot(DefaultClip);
        }

        void Update()
        {
            if (m_T < 0f) return;
            m_T += Time.deltaTime;
            if (m_Light.enabled)
            {
                m_Light.intensity = Mathf.Lerp(12f, 0f, m_T / 0.35f);
                if (m_T > 0.35f) m_Light.enabled = false;
            }
            if (m_T > Life)
            {
                m_T = -1f;
                gameObject.SetActive(false);
                s_Pool.Push(this);
            }
        }
    }
}
