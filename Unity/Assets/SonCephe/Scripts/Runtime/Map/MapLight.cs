using System.Collections.Generic;
using SonCephe.Core;
using UnityEngine;

namespace SonCephe.Map
{
    /// <summary>
    /// Sokak lambası / bina içi ışık / yanan varil. Işık bileşeni varsayılan kapalıdır;
    /// MapLightManager gece olduğunda kameraya en yakın birkaç tanesini açar (mobil performans).
    /// </summary>
    [RequireComponent(typeof(Light))]
    public class MapLight : MonoBehaviour, IIndexed
    {
        public static readonly List<MapLight> All = new List<MapLight>();

        public string kind = "sokak";          // sokak, ic, ates
        public bool flicker;
        public float baseIntensity = 1.5f;
        [Tooltip("Yangın gibi gündüz de yanan ışık")] public bool alwaysOn;

        [System.NonSerialized] public Light lightComp;
        [System.NonSerialized] public float sqrDist;
        float m_Seed;

        void Awake()
        {
            lightComp = GetComponent<Light>();
            lightComp.enabled = false;
            m_Seed = Random.value * 100f;
        }

        int IIndexed.ListIndex { get; set; } = -1;
        void OnEnable() => All.AddIndexed(this);
        void OnDisable() => All.RemoveIndexed(this);

        public void Tick(float t)
        {
            if (!flicker) { lightComp.intensity = baseIntensity; return; }
            float n = Mathf.PerlinNoise(m_Seed, t * (kind == "ates" ? 6f : 3f));
            if (kind == "ates") lightComp.intensity = baseIntensity * (0.7f + 0.6f * n);
            else lightComp.intensity = n < 0.32f ? 0f : baseIntensity * (0.6f + 0.5f * n);   // bozuk lamba: arada söner
        }
    }
}
