using SonCephe.Core;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>Unity çarpıştırıcılarından yanıt verir (Environment katmanı).</summary>
    public sealed class FizikSavasDunyasi : ISavasDunyasi
    {
        public int maske = SCLayers.EnvironmentMask;
        public bool Isin(Vector3 o, Vector3 d, float enCok, out SavasVurus v)
        {
            v = default; if (enCok <= 0f || !Physics.Raycast(o, d, out var h, enCok, maske, QueryTriggerInteraction.Ignore)) return false;
            v.t = h.distance; v.nokta = h.point; v.normal = h.normal; v.sahip = h.collider; var m = h.collider.sharedMaterial; v.malzeme = m != null ? m.name : ""; return true;
        }
        public float Zemin(float x, float z, float y) => Physics.Raycast(new Vector3(x, y + .45f, z), Vector3.down, out var h, 400f, maske, QueryTriggerInteraction.Ignore) ? h.point.y : y - 400f;
    }
}
