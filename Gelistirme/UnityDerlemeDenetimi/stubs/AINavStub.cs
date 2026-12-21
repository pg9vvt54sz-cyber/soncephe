// DERLEME KONTROLU ICIN STUB
namespace Unity.AI.Navigation {
    public class NavMeshSurface : UnityEngine.MonoBehaviour { public void BuildNavMesh() { } public int agentTypeID { get; set; } public UnityEngine.LayerMask layerMask { get; set; } public UnityEngine.AI.NavMeshCollectGeometry useGeometry { get; set; } public CollectObjects collectObjects { get; set; } public UnityEngine.AI.NavMeshData navMeshData { get; set; } public void RemoveData() { } public bool overrideVoxelSize { get; set; } public float voxelSize { get; set; } public bool overrideTileSize { get; set; } public int tileSize { get; set; } }
    public enum CollectObjects { All, Volume, Children, MarkedWithModifier }
    public class NavMeshModifier : UnityEngine.MonoBehaviour { public bool ignoreFromBuild { get; set; } public bool overrideArea { get; set; } public int area { get; set; } }
}
