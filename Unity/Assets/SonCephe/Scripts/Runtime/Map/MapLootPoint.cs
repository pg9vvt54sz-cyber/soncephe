using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Map
{
    /// <summary>
    /// Yağma (eşya) doğma noktası. Bina üreticisinin oda türü (mutfak, banyo, cephanelik…) ve bölge kalitesi saklanır.
    /// Eşyaları dağıtan sistem (LootDirector) oynanış aşamasında bu listeyi okur; sunucu yetkili olarak doldurur.
    /// </summary>
    public class MapLootPoint : MonoBehaviour
    {
        public static readonly List<MapLootPoint> All = new List<MapLootPoint>();

        [Tooltip("Oda türü: oturma, mutfak, banyo, yatak, ofis, depo, cephanelik, cati, sinif, hastane, dukkan…")]
        public string roomKind = "genel";
        [Range(1, 3)] public int quality = 1;
        public int floor;

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        void OnDrawGizmos()
        {
            Gizmos.color = quality >= 3 ? new Color(1f, 0.3f, 0.2f) : quality == 2 ? new Color(1f, 0.8f, 0.2f) : new Color(0.4f, 1f, 0.4f);
            Gizmos.DrawWireCube(transform.position + Vector3.up * 0.15f, new Vector3(0.4f, 0.3f, 0.4f));
        }
    }
}
