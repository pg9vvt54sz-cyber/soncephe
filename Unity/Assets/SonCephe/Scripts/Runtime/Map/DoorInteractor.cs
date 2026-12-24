using SonCephe.Core;
using UnityEngine;

namespace SonCephe.Map
{
    /// <summary>
    /// Oyuncu kapı etkileşimi: önündeki kapıya "Etkileşim" (F / mobil buton) ile aç-kapat.
    /// "Otomatik kapı açma" ayarı açıksa kapıya doğru yürürken kapı kendiliğinden açılır.
    /// HUD, Focus ile "KAPIYI AÇ / KAPIYI KAPAT" yazısını gösterir.
    /// </summary>
    public class DoorInteractor : MonoBehaviour
    {
        public float reach = 2.0f;
        public float autoOpenDistance = 1.3f;
        public Transform view;

        public static MapDoor Focus { get; private set; }
        public static string FocusText => Focus == null ? null : (Focus.locked ? "KİLİTLİ" : Focus.IsOpen ? "KAPIYI KAPAT" : "KAPIYI AÇ");

        readonly Collider[] m_Hits = new Collider[16];
        Vector3 m_LastPos; float m_Scan; Collider m_FocusCol;
        const float ScanInterval = 0.08f;

        void OnDisable() { if (Focus != null) Focus = null; }

        void Update()
        {
            Vector3 origin = transform.position + Vector3.up * 1.1f;
            Vector3 fwd = view != null ? Vector3.ProjectOnPlane(view.forward, Vector3.up).normalized : transform.forward;
            m_Scan -= Time.deltaTime;
            // çevre taraması saniyede ~12 kez; tuş ve otomatik açma her karede bakılır
            if (m_Scan <= 0f) { m_Scan = ScanInterval; Scan(origin, fwd); }
            var best = Focus;

            // yerdeki eşya kapıdan daha yakınsa F tuşu eşyayı toplar (ItemPickup), kapıyı değil
            bool itemCloser = false;
            var item = SonCephe.Items.ItemPickup.Focus;
            if (best != null && item != null)
            {
                Vector3 di = item.transform.position - origin; di.y = 0f;
                Vector3 dd = FocusCenter() - origin; dd.y = 0f;
                itemCloser = di.magnitude < dd.magnitude;
            }
            if (best != null && !itemCloser && !SCInput.BlockGameplay && SCInput.Down(SCAction.Interact)) best.Toggle();

            if (SCSettings.AutoDoor && best != null && !best.IsOpen)
            {
                Vector3 vel = (transform.position - m_LastPos) / Mathf.Max(Time.deltaTime, 1e-4f);
                vel.y = 0f;
                Vector3 to = FocusCenter() - transform.position; to.y = 0f;
                if (to.magnitude < autoOpenDistance && vel.magnitude > 0.5f && Vector3.Dot(vel.normalized, to.normalized) > 0.5f) best.Open();
            }
            m_LastPos = transform.position;
        }

        Vector3 FocusCenter() => m_FocusCol != null ? m_FocusCol.bounds.center : Focus.transform.position;

        void Scan(Vector3 origin, Vector3 fwd)
        {
            int n = Physics.OverlapSphereNonAlloc(origin, reach, m_Hits, ~0, QueryTriggerInteraction.Ignore);
            MapDoor best = null; float bestScore = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                var d = m_Hits[i].GetComponentInParent<MapDoor>();
                if (d == null) continue;
                Vector3 c = m_Hits[i].bounds.center - origin; c.y = 0f;
                float dist = c.magnitude;
                float facing = dist > 0.01f ? Vector3.Dot(c / dist, fwd) : 1f;
                if (facing < 0.2f) continue;
                float score = dist * (2f - facing);
                if (score < bestScore) { bestScore = score; best = d; }
            }
            if (best != null && (best != Focus || m_FocusCol == null)) m_FocusCol = best.GetComponent<Collider>();
            Focus = best;
        }
    }
}
