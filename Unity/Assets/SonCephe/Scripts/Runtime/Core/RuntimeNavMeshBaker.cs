using UnityEngine;
#if SC_AI_NAV
using Unity.AI.Navigation;
#endif

namespace SonCephe.Core
{
    /// <summary>
    /// Küçük test sahneleri için NavMesh'i oyun başında oluşturur (köpek ve botlar merdiven/engel dolaşabilsin).
    /// Büyük harita bölümleri editörde önceden fırınlanır.
    /// </summary>
    [DefaultExecutionOrder(-200)]
    public class RuntimeNavMeshBaker : MonoBehaviour
    {
#if SC_AI_NAV
        public NavMeshSurface surface;

        void Awake()
        {
            if (surface == null) surface = GetComponent<NavMeshSurface>();
            if (surface != null && surface.navMeshData == null) surface.BuildNavMesh();
        }
#endif
    }
}
