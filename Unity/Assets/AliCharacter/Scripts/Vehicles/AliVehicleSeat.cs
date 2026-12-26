using UnityEngine;

namespace AliCharacter
{
    /// <summary>Koltuk: oturma, biniş (sol/sağ kapı), iniş ve direksiyon el noktaları.</summary>
    public class AliVehicleSeat : MonoBehaviour
    {
        public AliVehicle vehicle; public bool driver; [Tooltip("Karakter kökünün oturunca durduğu yer")] public Transform seat; public Transform[] entries = new Transform[0], exits = new Transform[0]; public Transform rightHand, leftHand; [System.NonSerialized] public AliVehicleOccupant occupant; public bool Free => occupant == null;
        void OnDrawGizmosSelected() { Gizmos.color = Color.green; if (seat != null) Gizmos.DrawWireSphere(seat.position, 0.12f); Gizmos.color = Color.cyan; foreach (var e in entries) if (e != null) Gizmos.DrawWireSphere(e.position, 0.2f); Gizmos.color = Color.yellow; foreach (var e in exits) if (e != null) Gizmos.DrawWireCube(e.position, Vector3.one * 0.3f); }
    }
}
