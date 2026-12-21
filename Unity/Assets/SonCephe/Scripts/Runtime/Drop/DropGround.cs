using SonCephe.Core;
using SonCephe.Map;
using UnityEngine;

namespace SonCephe.Drop
{
    /// <summary>Havadaki bir noktanın altındaki zemin yüksekliği: önce çarpışma (bina, çatı, arazi), sonra arazi verisi.</summary>
    public static class DropGround
    {
        const float MaxRay = 5000f;

        public static float GroundY(Vector3 p)
        {
            float best = float.NegativeInfinity;
            if (Physics.Raycast(p + Vector3.up * 0.2f, Vector3.down, out var hit, MaxRay, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore))
                best = hit.point.y;
            // akış sistemi hücreyi henüz yüklemediyse çarpışma yoktur: arazi verisine düş
            float terrainY = float.NegativeInfinity;
            var mr = MapRuntime.Instance;
            if (mr != null && (mr.terrain != null || mr.info != null)) terrainY = mr.GroundHeight(p);
            else if (Terrain.activeTerrain != null) terrainY = Terrain.activeTerrain.SampleHeight(p) + Terrain.activeTerrain.transform.position.y;
            if (terrainY > best && terrainY <= p.y + 0.5f) best = terrainY;
            return float.IsNegativeInfinity(best) ? 0f : best;
        }

        public static float HeightAboveGround(Vector3 p) => Mathf.Max(0f, p.y - GroundY(p));
    }
}
