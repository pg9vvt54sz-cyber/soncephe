using UnityEngine;

namespace SonCephe.Map
{
    /// <summary>Hücre sahnesinin kökü: koordinat bilgisi (hata ayıklama ve araçlar için).</summary>
    public class MapCellRoot : MonoBehaviour
    {
        public Vector2Int coord;
        public int placements;
    }
}
