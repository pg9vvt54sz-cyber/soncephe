using System.Collections.Generic;
using SonCephe.Character;
using SonCephe.Core;
using SonCephe.Weapons;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Performance
{
    /// <summary>
    /// Uzaklığa göre ayrıntı: dürbün büyütmesini ölçer, LOD sapmasını ve yerdeki eşya görünme uzaklığını dürbüne uyarlar;
    /// karakterlerin (bot, zombi, uzak oyuncu) ayak IK, parmak pozu, deri kemiği ve gölge ayrıntısını sırayla günceller.
    /// Kamera karakterin yanındaysa (yerel oyuncu, izlenen oyuncu) uzaklık küçük olduğundan ayrıntı her zaman tamdır.
    /// İsabet kutuları, hareket, yapay zekâ ve ateş etme etkilenmez.
    /// </summary>
    public sealed class LODOptimizationManager
    {
        sealed class CharacterEntry
        {
            public CharacterMotor motor;
            public HumanoidIK ik;
            public HandGripPoser fingers;
            public WeaponHolder weapons;
            public SkinnedMeshRenderer[] skins;
            public ShadowCastingMode[] shadows;
            public int level;
        }

        static readonly List<CharacterEntry> s_Chars = new List<CharacterEntry>(64);
        static readonly Dictionary<CharacterMotor, CharacterEntry> s_ByMotor = new Dictionary<CharacterMotor, CharacterEntry>(64);

        const int PerFrame = 6;
        int m_Next;
        Camera m_Cam;
        float m_Zoom = 1f, m_LodBias = -1f, m_CullDist = -1f;
        readonly float[] m_LayerCull = new float[32];
        int m_PickupLayer = -1;

        /// <summary>CharacterMotor açılınca/kapanınca kaydolur; bileşen araması yalnızca kayıtta yapılır.</summary>
        public static void Register(CharacterMotor m)
        {
            if (m == null || !PerfState.Mobile || s_ByMotor.ContainsKey(m)) return;
            var e = new CharacterEntry
            {
                motor = m, ik = m.GetComponentInChildren<HumanoidIK>(true), fingers = m.GetComponentInChildren<HandGripPoser>(true), weapons = m.GetComponent<WeaponHolder>(),
                skins = m.GetComponentsInChildren<SkinnedMeshRenderer>(true),
            };
            e.shadows = new ShadowCastingMode[e.skins.Length];
            for (int i = 0; i < e.skins.Length; i++) e.shadows[i] = e.skins[i].shadowCastingMode;
            s_Chars.Add(e); s_ByMotor[m] = e;
        }

        public static void Unregister(CharacterMotor m)
        {
            if (ReferenceEquals(m, null) || !s_ByMotor.TryGetValue(m, out var e)) return;
            Apply(e, 0);
            s_ByMotor.Remove(m);
            int i = s_Chars.IndexOf(e), last = s_Chars.Count - 1;
            if (i >= 0) { s_Chars[i] = s_Chars[last]; s_Chars.RemoveAt(last); }
        }

        public static int CharacterCount => s_Chars.Count;

        /// <summary>Her kare (sabit iş: karede en çok altı karakter).</summary>
        public void Tick(QualityRow row)
        {
            if (m_Cam == null || !m_Cam.isActiveAndEnabled) { m_Cam = Camera.main; m_CullDist = -1f; if (m_Cam == null) return; }

            float zoom = 1f;
            if (!m_Cam.orthographic)
            {
                float aspect = Mathf.Max(0.1f, m_Cam.aspect);
                float vBase = 2f * Mathf.Atan(Mathf.Tan(SCSettings.FieldOfView * 0.5f * Mathf.Deg2Rad) / aspect) * Mathf.Rad2Deg;
                zoom = LodPolicy.Zoom(vBase, m_Cam.fieldOfView);
            }
            if (Mathf.Abs(zoom - m_Zoom) > 0.05f || (zoom < 1.05f && m_Zoom >= 1.05f)) m_Zoom = zoom < 1.05f ? 1f : zoom;
            PerfState.Zoom = m_Zoom;
            PerfState.Eye = m_Cam.transform.position;

            float bias = LodPolicy.ScopedBias(row.lodBias, m_Zoom);
            if (Mathf.Abs(bias - m_LodBias) > 0.02f || Mathf.Abs(QualitySettings.lodBias - bias) > 0.02f) { m_LodBias = bias; QualitySettings.lodBias = bias; }

            // yerdeki küçük eşyalar: dekor uzaklığının %60'ı (dürbünle bakınca büyütme kadar uzar)
            float cull = Mathf.Round(row.decorDistance * 0.6f * m_Zoom / 5f) * 5f;
            if (Mathf.Abs(cull - m_CullDist) > 1f)
            {
                m_CullDist = cull;
                if (m_PickupLayer < 0) m_PickupLayer = LayerMask.NameToLayer(SCLayers.Pickup);
                if (m_PickupLayer >= 0) { m_LayerCull[m_PickupLayer] = cull; m_Cam.layerCullDistances = m_LayerCull; m_Cam.layerCullSpherical = true; }
            }

            int n = Mathf.Min(PerFrame, s_Chars.Count);
            if (n == 0) return;
            Vector3 eye = m_Cam.transform.position;
            for (int k = 0; k < n; k++)
            {
                if (m_Next >= s_Chars.Count) m_Next = 0;
                var e = s_Chars[m_Next++];
                if (e.motor == null) { m_Next = Mathf.Max(0, m_Next - 1); Remove(e); if (s_Chars.Count == 0) return; continue; }
                float d = Vector3.Distance(eye, e.motor.transform.position);
                int lv = LodPolicy.CharacterLevel(e.level, d, m_Zoom, PerfState.CharNear, PerfState.CharMid, PerfState.CharFar);
                if (lv != e.level) Apply(e, lv);
            }
        }

        static void Remove(CharacterEntry e) { s_Chars.Remove(e); s_ByMotor.Remove(e.motor); }

        static void Apply(CharacterEntry e, int lv)
        {
            e.level = lv;
            if (e.ik != null) e.ik.lodFootIK = lv < 1;
            if (e.motor != null && e.motor.ali != null) e.motor.ali.lodFar = lv >= 2;
            if (e.fingers != null) e.fingers.lodFingers = lv < 1;
            if (e.weapons != null) e.weapons.lodPoseInterval = lv < 2 ? 1 : lv == 2 ? 2 : 4;
            for (int i = 0; i < e.skins.Length; i++)
            {
                var s = e.skins[i];
                if (s == null) continue;
                s.quality = lv < 1 ? SkinQuality.Auto : lv < 3 ? SkinQuality.Bone2 : SkinQuality.Bone1;
                // kamera birinci şahısta gövdeyi "yalnızca gölge" yapar (CameraRig): o durumdaki çizime dokunulmaz
                var now = s.shadowCastingMode;
                if (lv >= 2) { if (now == ShadowCastingMode.On || now == ShadowCastingMode.TwoSided) { e.shadows[i] = now; s.shadowCastingMode = ShadowCastingMode.Off; } }
                else if (now == ShadowCastingMode.Off && e.shadows[i] != ShadowCastingMode.Off) s.shadowCastingMode = e.shadows[i];
            }
        }

        /// <summary>Kalite ya da sahne değişince: eşikler yeniden değerlendirilsin.</summary>
        public void Refresh() { m_LodBias = -1f; m_CullDist = -1f; }

        /// <summary>Uygulamadan çıkmadan mobil denemesi kapatılırsa (Editor) karakterler tam ayrıntıya döner.</summary>
        public static void ResetAll() { for (int i = 0; i < s_Chars.Count; i++) Apply(s_Chars[i], 0); }
    }
}
