using UnityEngine;

namespace SonCephe.Map
{
    /// <summary>Ana harita sahnesindeki erişim noktası: harita bilgisi, akış ve ışık yöneticisi.</summary>
    [DefaultExecutionOrder(-300)]
    public class MapRuntime : MonoBehaviour
    {
        public static MapRuntime Instance { get; private set; }

        public MapInfoAsset info;
        public MapStreamer streamer;
        public MapLightManager lights;
        public Terrain terrain;

        void Awake() { Instance = this; }
        void OnDestroy() { if (Instance == this) Instance = null; }

        /// <summary>Arazi yüksekliği (bina/yol yoksa zemin).</summary>
        public float GroundHeight(Vector3 p)
        {
            if (terrain != null) return terrain.SampleHeight(p) + terrain.transform.position.y;
            return info != null ? info.groundHeight : 0f;
        }
    }
}
