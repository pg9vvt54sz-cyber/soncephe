using UnityEngine;

namespace AliCharacter
{
    public class AliPooled : MonoBehaviour
    {
        [HideInInspector] public GameObject source; [Tooltip("0: elle bırakılır")] public float life; float m_Left;
        void OnEnable() => m_Left = life;
        void Update() { if (life > 0f && (m_Left -= Time.deltaTime) <= 0f) AliPool.Release(gameObject); }
    }
}
