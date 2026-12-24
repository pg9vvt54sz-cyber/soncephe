using System.Collections.Generic;
using SonCephe.Core;
using UnityEngine;

namespace SonCephe.Map
{
    /// <summary>
    /// Menteşeli kapı. Nesnenin kökeni menteşededir (bina üreticisi böyle dışa aktarır).
    /// Açılış yönü bina meta verisindeki "open" vektöründen gelir; ±açı içinden kapının o yöne savrulduğu seçilir.
    /// Oyuncu (DoorInteractor) ve botlar (OpenFor) kullanır. NavMesh kapılar yok sayılarak fırınlanır.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public class MapDoor : MonoBehaviour, IIndexed
    {
        public static readonly List<MapDoor> All = new List<MapDoor>();

        [Tooltip("Bina uzayında kapının açıldığı taraf (meta veri).")]
        public Vector3 openDirection = Vector3.forward;
        public float openAngle = 95f;
        public float speed = 200f;
        public bool startOpen;
        public bool locked;
        public string kind = "ic";
        public int level;
        public AudioClip openClip, closeClip;

        Quaternion m_Closed;
        float m_Current, m_Target;
        int m_Sign = 1;
        bool m_Init;
        AudioSource m_Audio;

        public bool IsOpen => m_Target > 1f;
        public bool IsMoving => !Mathf.Approximately(m_Current, m_Target);

        void Awake()
        {
            All.AddIndexed(this);   // OnEnable'a bağlı değil: kapı Update'i kapalıyken de listede kalır
            Init();
        }

        void Init()
        {
            if (m_Init) return;
            m_Init = true;
            m_Closed = transform.localRotation;
            var box = GetComponent<BoxCollider>();
            Vector3 c0 = m_Closed * box.center;
            Vector3 cp = Quaternion.AngleAxis(openAngle, Vector3.up) * c0;
            Vector3 cm = Quaternion.AngleAxis(-openAngle, Vector3.up) * c0;
            Vector3 od = openDirection.sqrMagnitude > 1e-4f ? openDirection.normalized : Vector3.forward;
            m_Sign = Vector3.Dot(cp - c0, od) >= Vector3.Dot(cm - c0, od) ? 1 : -1;
            if (startOpen) { m_Current = m_Target = openAngle; Apply(); }
            enabled = false;
        }

        int IIndexed.ListIndex { get; set; } = -1;
        void OnDestroy() { All.RemoveIndexed(this); }

        public void Toggle()
        {
            if (IsOpen) Close(); else Open();
        }

        public void Open()
        {
            Init();
            if (locked || IsOpen) return;
            m_Target = openAngle;
            Play(openClip);
            enabled = true;
        }

        public void Close()
        {
            Init();
            if (!IsOpen) return;
            m_Target = 0f;
            Play(closeClip);
            enabled = true;
        }

        /// <summary>Botlar için: kapalıysa aç, kapıdan geçtikten sonra kapatma kararını bot verir.</summary>
        public bool OpenFor(Transform who)
        {
            if (locked) return false;
            Open();
            return true;
        }

        void Play(AudioClip c)
        {
            if (c == null) return;
            if (m_Audio == null)
            {
                m_Audio = gameObject.AddComponent<AudioSource>();
                m_Audio.spatialBlend = 1f; m_Audio.maxDistance = 25f; m_Audio.rolloffMode = AudioRolloffMode.Linear;
            }
            m_Audio.PlayOneShot(c);
        }

        void Update()
        {
            m_Current = Mathf.MoveTowards(m_Current, m_Target, speed * Time.deltaTime);
            Apply();
            if (Mathf.Approximately(m_Current, m_Target)) enabled = false;
        }

        // ön koşul: hareket etmeyen collider yerine kinematik olmayan statik collider; kapı dönerken oyuncuyu itmez, CharacterController çözer.
        void Apply()
        {
            transform.localRotation = Quaternion.AngleAxis(m_Sign * m_Current, Vector3.up) * m_Closed;
        }

        /// <summary>Verilen noktaya en yakın kapı (bot ve oyuncu için).</summary>
        public static MapDoor Nearest(Vector3 p, float maxDist)
        {
            MapDoor best = null;
            float bd = maxDist * maxDist;
            for (int i = 0; i < All.Count; i++)
            {
                var d = All[i];
                if (d == null) continue;
                float s = (d.transform.position - p).sqrMagnitude;
                if (s < bd) { bd = s; best = d; }
            }
            return best;
        }
    }
}
