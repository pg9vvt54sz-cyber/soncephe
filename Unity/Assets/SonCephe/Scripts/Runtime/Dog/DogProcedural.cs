using SonCephe.Core;
using UnityEngine;

namespace SonCephe.Dog
{
    /// <summary>
    /// Köpeğin animasyon üstü prosedürel hareketleri (LateUpdate):
    /// kuyruk sallama (ruh haline göre), başı bakılacak noktaya çevirme ve gövdeyi zemin eğimine (merdiven/rampa) hizalama.
    /// </summary>
    [DefaultExecutionOrder(90)]
    public class DogProcedural : MonoBehaviour
    {
        public DogCompanion dog;
        public Transform model;

        [Header("Kuyruk")]
        public float wagFrequency = 9f;
        public float wagMaxAngle = 28f;

        [Header("Baş")]
        public float maxYaw = 70f, maxPitch = 35f;
        public float lookSmooth = 6f;

        [Header("Zemin hizalama")]
        public float bodyLength = 0.7f;
        public float alignSmooth = 8f;

        Transform[] m_Tail;
        Transform[] m_Neck;
        static readonly float[] NeckWeights = { 0.3f, 0.3f, 0.4f };
        float m_Yaw, m_Pitch, m_BodyPitch, m_Phase;
        Quaternion m_ModelRest = Quaternion.identity;

        void Awake()
        {
            if (dog == null) dog = GetComponent<DogCompanion>();
            if (model == null && dog != null && dog.animator != null) model = dog.animator.transform;
            Transform root = model != null ? model : transform;
            if (model != null) m_ModelRest = model.localRotation;
            m_Tail = new[] { Find(root, "TailBase_1"), Find(root, "Tail_0"), Find(root, "Tail_1"), Find(root, "Tail_2"), Find(root, "Tail_3"), Find(root, "Tail_4") };
            m_Neck = new[] { Find(root, "Neck_0"), Find(root, "Neck_1"), Find(root, "Head") };
        }

        static Transform Find(Transform t, string name)
        {
            if (t.name == name || t.name.EndsWith(":" + name)) return t;
            foreach (Transform c in t) { var r = Find(c, name); if (r != null) return r; }
            return null;
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dog == null || dt <= 0f) return;
            AlignBody(dt);
            Wag(dt);
            Look(dt);
        }

        void Wag(float dt)
        {
            float happy = dog.Happiness;
            float amp = wagMaxAngle * Mathf.Lerp(0.15f, 1f, happy);
            m_Phase += dt * wagFrequency * Mathf.Lerp(0.6f, 1.2f, happy);
            Vector3 up = transform.up;
            int n = m_Tail.Length;
            for (int i = 0; i < n; i++)
            {
                var b = m_Tail[i];
                if (b == null) continue;
                float a = Mathf.Sin(m_Phase - i * 0.55f) * amp * (0.35f + 0.65f * i / (n - 1)) / n * 2f;
                b.rotation = Quaternion.AngleAxis(a, up) * b.rotation;
            }
        }

        void Look(float dt)
        {
            float ty = 0f, tp = 0f;
            if (dog.HasLookPoint && m_Neck[2] != null)
            {
                Vector3 local = transform.InverseTransformPoint(dog.LookPoint) - transform.InverseTransformPoint(m_Neck[2].position);
                ty = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -maxYaw, maxYaw);
                float flat = new Vector2(local.x, local.z).magnitude;
                tp = Mathf.Clamp(-Mathf.Atan2(local.y, Mathf.Max(0.01f, flat)) * Mathf.Rad2Deg, -maxPitch, maxPitch);
                if (Mathf.Abs(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg) > 150f) { ty = 0f; tp = 0f; } // tam arkadaysa çevirme
            }
            float k = 1f - Mathf.Exp(-lookSmooth * dt);
            m_Yaw = Mathf.Lerp(m_Yaw, ty, k);
            m_Pitch = Mathf.Lerp(m_Pitch, tp, k);
            Vector3 up = transform.up, right = transform.right;
            for (int i = 0; i < m_Neck.Length; i++)
            {
                var b = m_Neck[i];
                if (b == null) continue;
                float w = NeckWeights[i];
                b.rotation = Quaternion.AngleAxis(m_Yaw * w, up) * Quaternion.AngleAxis(m_Pitch * w, right) * b.rotation;
            }
        }

        void AlignBody(float dt)
        {
            if (model == null) return;
            float half = bodyLength * 0.5f;
            Vector3 up = Vector3.up;
            int mask = SCLayers.EnvironmentMask;
            Vector3 f = transform.position + transform.forward * half + up * 0.6f;
            Vector3 b = transform.position - transform.forward * half + up * 0.6f;
            float target = 0f;
            if (Physics.Raycast(f, Vector3.down, out var hf, 1.4f, mask, QueryTriggerInteraction.Ignore) &&
                Physics.Raycast(b, Vector3.down, out var hb, 1.4f, mask, QueryTriggerInteraction.Ignore))
            {
                float dy = hf.point.y - hb.point.y;
                target = Mathf.Clamp(-Mathf.Atan2(dy, bodyLength) * Mathf.Rad2Deg, -35f, 35f);
            }
            m_BodyPitch = Mathf.Lerp(m_BodyPitch, target, 1f - Mathf.Exp(-alignSmooth * dt));
            model.localRotation = Quaternion.Euler(m_BodyPitch, 0f, 0f) * m_ModelRest;
        }
    }
}
