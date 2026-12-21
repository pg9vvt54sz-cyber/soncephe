using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Vehicles
{
    /// <summary>Araç silahı değerleri (araç prefabı kurulurken VehicleWeapon'a yazılır).</summary>
    public struct VehicleWeaponPreset
    {
        public string id, displayName;
        public float damage, rpm, range, spread, heatPerShot;
        public float yawLimit, pitchMin, pitchMax, turnSpeed;
        public bool rockets;
        public int rocketCount;
        public float rocketDamage, rocketRadius, rocketCooldown, rocketSpeed;
        public SeatRole operatorRole;
    }

    /// <summary>
    /// ZIP içindeki araç modellerinin (Araba.fbx, Helikopter.fbx) elle ölçülmüş araç tanımları ve araç silahı değerleri.
    /// Ölçüler modelin Blender görünümünden alındı (araç uzayı: ön +Z, yukarı +Y, metre).
    /// Aşama 4 model üreticisinin araçları kendi JSON dosyalarıyla gelir (Art/Models/Araclar/&lt;Ad&gt;/&lt;Ad&gt;.json).
    /// </summary>
    public static class VehicleCatalog
    {
        public const string Makineli127 = "Makineli_127";
        public const string Top20 = "Top_20mm";

        /// <summary>ZIP "Araba" modeli: kuleli zırhlı askerî araç (tekerlekler gövdeyle tek parça, kule gövdeyle birleşik).</summary>
        public const string AskeriArabaModel = "Araba";
        /// <summary>Modelin önünü +Z'ye çeviren dönüş (FBX'te ön +X yönünde).</summary>
        public const float AskeriArabaModelYaw = -90f;
        public const string HelikopterModel = "Helikopter";
        /// <summary>FBX'te burun -X yönünde.</summary>
        public const float HelikopterModelYaw = 90f;

        public static VehicleSpec AskeriAraba()
        {
            var s = new VehicleSpec
            {
                id = "AskeriAraba",
                displayName = "Askerî Araç",
                kind = VehicleKind.Car,
                mass = 4200f,
                size = new Vector3(2.38f, 3.02f, 5.9f),
                centerOfMass = new Vector3(0f, 0.85f, 0.1f),
                maxHealth = 1600f,
                fuelCapacity = 80f,
                fuelPerKm = 0.35f,
                maxSpeedKmh = 105f,
                enginePower = 1f,
                turretPivot = new Vector3(0f, 2.65f, 0.35f),
                muzzle = new Vector3(0f, 2.8f, 1.63f),
                weaponId = Makineli127,
                cameraOffset = new Vector3(0f, 3.6f, -9f),
                smokePoint = new Vector3(0f, 1.8f, 2.3f),
            };
            const float r = 0.52f, x = 0.95f;
            s.wheels.Add(new WheelSpec { name = "Teker_0", pos = new Vector3(-x, r, 1.9f), radius = r, width = 0.36f, steer = true, drive = true });
            s.wheels.Add(new WheelSpec { name = "Teker_1", pos = new Vector3(x, r, 1.9f), radius = r, width = 0.36f, steer = true, drive = true });
            s.wheels.Add(new WheelSpec { name = "Teker_2", pos = new Vector3(-x, r, -1.6f), radius = r, width = 0.36f, steer = false, drive = true });
            s.wheels.Add(new WheelSpec { name = "Teker_3", pos = new Vector3(x, r, -1.6f), radius = r, width = 0.36f, steer = false, drive = true });
            s.seats.Add(new SeatSpec { role = SeatRole.Driver, pos = new Vector3(-0.5f, 1.3f, 0.35f), exit = new Vector3(-2.1f, 0f, 0.35f) });
            s.seats.Add(new SeatSpec { role = SeatRole.Passenger, pos = new Vector3(0.5f, 1.3f, 0.35f), exit = new Vector3(2.1f, 0f, 0.35f) });
            s.seats.Add(new SeatSpec { role = SeatRole.Passenger, pos = new Vector3(-0.5f, 1.3f, -1.05f), exit = new Vector3(-2.1f, 0f, -1.1f) });
            s.seats.Add(new SeatSpec { role = SeatRole.Gunner, pos = new Vector3(0f, 1.9f, 0.15f), exit = new Vector3(2.1f, 0f, -1.1f), exposed = true });
            return s;
        }

        public static VehicleSpec Helikopter()
        {
            var s = new VehicleSpec
            {
                id = "Helikopter",
                displayName = "Saldırı Helikopteri",
                kind = VehicleKind.Helicopter,
                mass = 5200f,
                size = new Vector3(4.5f, 4.7f, 14.2f),
                centerOfMass = new Vector3(0f, 1.5f, 1.3f),
                maxHealth = 1400f,
                fuelCapacity = 300f,
                fuelPerKm = 1.2f,
                maxSpeedKmh = 260f,
                enginePower = 1f,
                turretPivot = new Vector3(0f, 0.85f, 6.0f),
                muzzle = new Vector3(0f, 0.97f, 7.25f),
                weaponId = Top20,
                cameraOffset = new Vector3(0f, 4.5f, -16f),
                smokePoint = new Vector3(0f, 3.1f, 0.2f),
            };
            s.rotors.Add(new RotorSpec { name = "Rotor_Main", pivot = new Vector3(0f, 3.74f, 1.586f), axis = Vector3.up, maxRpm = 320f });
            s.rotors.Add(new RotorSpec { name = "Rotor_Tail", pivot = new Vector3(-0.439f, 3.144f, -6.077f), axis = Vector3.right, maxRpm = 1400f });
            s.seats.Add(new SeatSpec { role = SeatRole.Driver, pos = new Vector3(0f, 1.55f, 3.0f), exit = new Vector3(-2.7f, 0f, 3.0f) });
            s.seats.Add(new SeatSpec { role = SeatRole.Gunner, pos = new Vector3(0f, 1.35f, 4.4f), exit = new Vector3(2.7f, 0f, 4.4f) });
            s.seats.Add(new SeatSpec { role = SeatRole.Passenger, pos = new Vector3(-1.3f, 1.05f, 1.6f), exit = new Vector3(-3.1f, 0f, 1.6f), exposed = true });
            s.seats.Add(new SeatSpec { role = SeatRole.Passenger, pos = new Vector3(1.3f, 1.05f, 1.6f), yaw = 0f, exit = new Vector3(3.1f, 0f, 1.6f), exposed = true });
            return s;
        }

        /// <summary>ZIP modellerinin kimlikleri → (model adı, model dönüşü, tanım).</summary>
        public static IEnumerable<(string modelName, float modelYaw, VehicleSpec spec)> ZipVehicles()
        {
            yield return (AskeriArabaModel, AskeriArabaModelYaw, AskeriAraba());
            yield return (HelikopterModel, HelikopterModelYaw, Helikopter());
        }

        public static VehicleWeaponPreset Weapon(string id)
        {
            switch (id)
            {
                case Top20:
                    return new VehicleWeaponPreset
                    {
                        id = Top20, displayName = "20 mm Top + Roket", damage = 75f, rpm = 600f, range = 1400f, spread = 0.45f,
                        heatPerShot = 0.02f, yawLimit = 60f, pitchMin = -45f, pitchMax = 12f, turnSpeed = 110f,
                        rockets = true, rocketCount = 8, rocketDamage = 190f, rocketRadius = 7f, rocketCooldown = 0.9f, rocketSpeed = 140f,
                        operatorRole = SeatRole.Gunner,
                    };
                default:   // Makineli_127 ve bilinmeyenler
                    return new VehicleWeaponPreset
                    {
                        id = string.IsNullOrEmpty(id) ? Makineli127 : id, displayName = "12.7 mm Makineli", damage = 60f, rpm = 500f, range = 1200f, spread = 0.35f,
                        heatPerShot = 0.025f, yawLimit = 180f, pitchMin = -12f, pitchMax = 40f, turnSpeed = 90f,
                        rockets = false, rocketCount = 0, rocketDamage = 0f, rocketRadius = 0f, rocketCooldown = 1f, rocketSpeed = 0f,
                        operatorRole = SeatRole.Gunner,
                    };
            }
        }
    }
}
