using System;
using System.Collections.Generic;
using UnityEngine;

// AŞAMA 4 ORTAK SÖZLEŞME: araç modeli üreticisi (Blender/Tripo) ile Unity araç sistemi bu veri biçiminde anlaşır.
// Her araç: Assets/SonCephe/Art/Models/Araclar/<Ad>/<Ad>.fbx + <Ad>.json (bu sınıfın JSON karşılığı, alan adları aynı).
// FBX nesne adları:
//   <Ad>_LOD0, <Ad>_LOD1, <Ad>_LOD2 : gövde (tekerleksiz / pervanesiz)
//   <Ad>_COL                         : basit dışbükey çarpışma gövdesi (MeshCollider convex için ≤255 üçgen)
//   <Ad>_Enkaz                       : yanmış enkaz gövdesi (yoksa gövde koyu malzemeyle kullanılır)
//   Teker_<i>  (i = 0..n-1)          : tekerlek; pivot tekerlek merkezinde, dönme ekseni yerel X
//   Pervane_Ana, Pervane_Kuyruk      : helikopter/uçak pervaneleri; pivot dönme merkezinde, eksen spec'te
//   Kule, Namlu                       : silah kulesi (pivot dönme merkezinde, kule Y ekseninde, namlu X ekseninde döner)
// Koordinatlar Unity yerel uzayında (metre), araç önü +Z, yukarı +Y.
namespace SonCephe.Vehicles
{
    public enum VehicleKind { Car = 0, Truck = 1, Armored = 2, Helicopter = 3, Airplane = 4 }
    public enum SeatRole { Driver = 0, Passenger = 1, Gunner = 2 }

    [Serializable]
    public class WheelSpec
    {
        public string name;          // "Teker_0"
        public Vector3 pos;          // tekerlek merkezi
        public float radius = 0.4f;
        public float width = 0.3f;
        public bool steer;           // ön tekerlekler
        public bool drive = true;    // çekiş
    }

    [Serializable]
    public class SeatSpec
    {
        public SeatRole role;
        public Vector3 pos;          // kalça noktası
        public float yaw;            // derece, araç önüne göre
        public Vector3 exit;         // iniş noktası (araç dışında, yerde)
        public bool exposed;         // açık koltuk (kapı/kule): oturan vurulabilir
    }

    [Serializable]
    public class RotorSpec
    {
        public string name;          // "Pervane_Ana"
        public Vector3 pivot;
        public Vector3 axis = Vector3.up;
        public float maxRpm = 300f;
    }

    [Serializable]
    public class VehicleSpec
    {
        public string id;                    // "ZirhliArac"
        public string displayName;           // Türkçe: "Zırhlı Araç"
        public VehicleKind kind;
        public float mass = 1500f;
        public Vector3 size;                 // sınır kutusu boyutu
        public Vector3 centerOfMass;
        public float maxHealth = 1000f;
        public float fuelCapacity = 100f;    // litre
        public float fuelPerKm = 0.25f;
        public float maxSpeedKmh = 110f;
        public float enginePower = 1f;       // göreli
        public List<WheelSpec> wheels = new List<WheelSpec>();
        public List<SeatSpec> seats = new List<SeatSpec>();
        public List<RotorSpec> rotors = new List<RotorSpec>();
        public Vector3 turretPivot;          // Kule yoksa sıfır
        public Vector3 muzzle;               // namlu ucu (kule varsa)
        public string weaponId;              // araç silahı: "Makineli_127" vb. (yoksa boş)
        public Vector3 cameraOffset = new Vector3(0f, 3f, -8f);   // üçüncü şahıs takip
        public Vector3 smokePoint;           // motor dumanı noktası

        public static VehicleSpec FromJson(string json) => JsonUtility.FromJson<VehicleSpec>(json);
        public string ToJson() => JsonUtility.ToJson(this, true);
    }
}
