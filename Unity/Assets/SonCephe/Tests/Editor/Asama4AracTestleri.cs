using System.Collections.Generic;
using NUnit.Framework;
using SonCephe.Combat;
using SonCephe.Vehicles;
using UnityEngine;

namespace SonCephe.Tests
{
    /// <summary>Aşama 4 araç sistemi: sahne gerektirmeyen saf mantık testleri.</summary>
    public class Asama4AracTestleri
    {
        [Test]
        public void HizDonusumu()
        {
            Assert.AreEqual(36f, VehicleMath.MsToKmh(10f), 1e-4f);
            Assert.AreEqual(10f, VehicleMath.KmhToMs(36f), 1e-4f);
            Assert.AreEqual(105f, VehicleMath.MsToKmh(VehicleMath.KmhToMs(105f)), 1e-3f);
        }

        [Test]
        public void YakitTuketimi()
        {
            // 2 km × 0.35 L/km = 0.7 L
            Assert.AreEqual(0.7f, VehicleMath.FuelForDistance(2000f, 0.35f), 1e-4f);
            Assert.AreEqual(0f, VehicleMath.FuelForDistance(-5f, 0.35f));
            Assert.AreEqual(200f, VehicleMath.RangeKm(70f, 0.35f), 1e-3f);
            // hava aracı rölantide kara aracından çok yakar
            Assert.Greater(VehicleMath.IdleFuelPerSecond(VehicleKind.Helicopter, 1f), VehicleMath.IdleFuelPerSecond(VehicleKind.Car, 1f));
            // ZIP araçlarının deposu en az ~150 km yetmeli
            foreach (var (_, _, s) in VehicleCatalog.ZipVehicles())
                Assert.GreaterOrEqual(VehicleMath.RangeKm(s.fuelCapacity, s.fuelPerKm), 150f, s.id);
        }

        [Test]
        public void HasarEsikleri()
        {
            Assert.AreEqual(VehicleCondition.Intact, VehicleMath.Condition(1000f, 1000f));
            Assert.AreEqual(VehicleCondition.Intact, VehicleMath.Condition(501f, 1000f));
            Assert.AreEqual(VehicleCondition.Damaged, VehicleMath.Condition(500f, 1000f));   // %50: duman
            Assert.AreEqual(VehicleCondition.Damaged, VehicleMath.Condition(201f, 1000f));
            Assert.AreEqual(VehicleCondition.Burning, VehicleMath.Condition(200f, 1000f));   // %20: ateş
            Assert.AreEqual(VehicleCondition.Wrecked, VehicleMath.Condition(0f, 1000f));
            Assert.AreEqual("YANIYOR!", VehicleMath.ConditionText(VehicleCondition.Burning));
        }

        [Test]
        public void HasarCarpanlari()
        {
            // mermi zırhlıya az, patlama helikoptere çok işler; bıçak araca işlemez
            Assert.Less(VehicleMath.DamageMultiplier(VehicleKind.Armored, DamageType.Bullet), VehicleMath.DamageMultiplier(VehicleKind.Car, DamageType.Bullet));
            Assert.Greater(VehicleMath.DamageMultiplier(VehicleKind.Helicopter, DamageType.Explosion), VehicleMath.DamageMultiplier(VehicleKind.Car, DamageType.Explosion));
            Assert.Greater(VehicleMath.DamageMultiplier(VehicleKind.Car, DamageType.Explosion), VehicleMath.DamageMultiplier(VehicleKind.Car, DamageType.Bullet));
            Assert.AreEqual(0f, VehicleMath.DamageMultiplier(VehicleKind.Car, DamageType.Melee));
            Assert.AreEqual(0f, VehicleMath.DamageMultiplier(VehicleKind.Car, DamageType.Zone));
        }

        [Test]
        public void CarpmaHasari()
        {
            Assert.AreEqual(0f, VehicleMath.CollisionDamage(5.9f));
            Assert.Greater(VehicleMath.CollisionDamage(20f), VehicleMath.CollisionDamage(10f));
            Assert.AreEqual(0f, VehicleMath.PedestrianDamage(2.5f));
            // ~54 km/s çarpma 100 canlı yayayı öldürür, ~18 km/s öldürmez
            Assert.Greater(VehicleMath.PedestrianDamage(VehicleMath.KmhToMs(54f)), 100f);
            Assert.Less(VehicleMath.PedestrianDamage(VehicleMath.KmhToMs(18f)), 30f);
            Assert.AreEqual(0f, VehicleMath.ExitDamage(25f));
            Assert.Greater(VehicleMath.ExitDamage(80f), 0f);
        }

        [Test]
        public void SurusYardimcilari()
        {
            float vmax = VehicleMath.KmhToMs(100f);
            Assert.Greater(VehicleMath.SteerAngle(0f, vmax), VehicleMath.SteerAngle(vmax, vmax));
            Assert.AreEqual(0f, VehicleMath.DriveForce(1000f, vmax, vmax));
            Assert.AreEqual(1000f, VehicleMath.DriveForce(1000f, 0f, vmax), 1e-3f);
            Assert.Greater(VehicleMath.DriveForce(1000f, vmax * 0.5f, vmax), 0f);
        }

        [Test]
        public void KoltukAtamaVeDegistirme()
        {
            var seats = new SeatTable<string>(new List<SeatRole> { SeatRole.Driver, SeatRole.Passenger, SeatRole.Passenger, SeatRole.Gunner });
            Assert.AreEqual(4, seats.Count);
            Assert.AreEqual(0, seats.FirstFree(true));                // ilk binen sürücü
            Assert.IsTrue(seats.Assign("ali", seats.FirstFree(true)));
            Assert.AreEqual("ali", seats.Driver);
            Assert.AreEqual(1, seats.FirstFree(true));                // sürücü dolu: sıradaki
            Assert.IsTrue(seats.Assign("ayse", 3));
            Assert.IsFalse(seats.Assign("veli", 3));                   // dolu koltuk
            Assert.IsFalse(seats.Assign("ali", 2));                    // aynı kişi iki koltukta olamaz
            Assert.IsTrue(seats.Move("ayse", 2));
            Assert.IsTrue(seats.IsFree(3));
            Assert.IsFalse(seats.Move("ayse", 0));                     // dolu koltuğa geçilemez
            Assert.IsTrue(seats.Release("ali"));
            Assert.IsNull(seats.Driver);
            Assert.AreEqual(0, seats.FirstFree(true));
            Assert.AreEqual(0, seats.FirstFree(false));
            Assert.IsTrue(seats.Assign("veli", 1));
            Assert.AreEqual(0, seats.FirstFree(true));                // sürücü koltuğu boşsa önce o
            Assert.AreEqual(0, seats.FirstFree(false));
            Assert.IsTrue(seats.Release("veli"));
            Assert.AreEqual(1, seats.OccupiedCount);
            Assert.IsTrue(seats.Assign("a", 0)); Assert.IsTrue(seats.Assign("b", 1)); Assert.IsTrue(seats.Assign("c", 3));
            Assert.AreEqual(-1, seats.FirstFree(true));                // araç dolu
        }

        [Test]
        public void TanimJsonGidisDonus()
        {
            foreach (var (_, _, s) in VehicleCatalog.ZipVehicles())
            {
                var back = VehicleSpec.FromJson(s.ToJson());
                Assert.AreEqual(s.id, back.id);
                Assert.AreEqual(s.kind, back.kind);
                Assert.AreEqual(s.seats.Count, back.seats.Count);
                Assert.AreEqual(s.wheels.Count, back.wheels.Count);
                Assert.AreEqual(s.rotors.Count, back.rotors.Count);
                Assert.AreEqual(s.seats[0].role, back.seats[0].role);
                Assert.That(Vector3.Distance(s.seats[0].exit, back.seats[0].exit), Is.LessThan(1e-4f));
                Assert.AreEqual(s.weaponId, back.weaponId);
                Assert.That(Vector3.Distance(s.cameraOffset, back.cameraOffset), Is.LessThan(1e-4f));
            }
            // model üreticisinin yazdığı biçim (alan adları sözleşmedeki gibi)
            const string json = "{\"id\":\"Kamyon\",\"displayName\":\"Askerî Kamyon\",\"kind\":1,\"mass\":9000,\"size\":{\"x\":2.5,\"y\":3.2,\"z\":8},"
                + "\"wheels\":[{\"name\":\"Teker_0\",\"pos\":{\"x\":-1,\"y\":0.55,\"z\":2.8},\"radius\":0.55,\"width\":0.4,\"steer\":true,\"drive\":true}],"
                + "\"seats\":[{\"role\":0,\"pos\":{\"x\":-0.6,\"y\":1.6,\"z\":2.6},\"yaw\":0,\"exit\":{\"x\":-2.2,\"y\":0,\"z\":2.6},\"exposed\":false}]}";
            var k = VehicleSpec.FromJson(json);
            Assert.AreEqual(VehicleKind.Truck, k.kind);
            Assert.AreEqual(1, k.wheels.Count);
            Assert.IsTrue(k.wheels[0].steer);
            Assert.AreEqual(SeatRole.Driver, k.seats[0].role);
            Assert.AreEqual(100f, k.fuelCapacity, 1e-4f);   // verilmeyen alan varsayılanı korur
        }

        [Test]
        public void ZipAracTanimlari()
        {
            var araba = VehicleCatalog.AskeriAraba();
            Assert.AreEqual(VehicleKind.Car, araba.kind);
            Assert.AreEqual(4, araba.wheels.Count);
            Assert.AreEqual(1, araba.seats.FindAll(s => s.role == SeatRole.Driver).Count);
            Assert.IsTrue(araba.seats.Exists(s => s.role == SeatRole.Gunner && s.exposed));
            var heli = VehicleCatalog.Helikopter();
            Assert.AreEqual(VehicleKind.Helicopter, heli.kind);
            Assert.AreEqual(2, heli.rotors.Count);
            Assert.AreEqual(0, heli.wheels.Count);
            // çıkış noktaları gövdenin dışında olmalı
            foreach (var s in new[] { araba, heli })
                foreach (var seat in s.seats)
                    Assert.Greater(Mathf.Abs(seat.exit.x), s.size.x * 0.5f, s.id + " çıkış noktası gövde içinde");
            var top = VehicleCatalog.Weapon(VehicleCatalog.Top20);
            Assert.IsTrue(top.rockets);
            var mg = VehicleCatalog.Weapon(VehicleCatalog.Makineli127);
            Assert.AreEqual(60f, mg.damage);
            Assert.AreEqual(500f, mg.rpm);
        }
    }
}
