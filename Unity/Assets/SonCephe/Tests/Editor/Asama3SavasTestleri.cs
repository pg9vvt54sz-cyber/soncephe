using NUnit.Framework;
using SonCephe.Character;
using SonCephe.Combat;
using SonCephe.Items;
using UnityEngine;

namespace SonCephe.Tests
{
    /// <summary>Aşama 3 savaş mantığı: hasar, bölge çarpanı, menzil düşüşü, zırh, düşme, iyileştirme, yayılma.</summary>
    public class Asama3SavasTestleri
    {
        class SahteZirh : IArmorProvider
        {
            public float Absorb(HitZone zone, DamageType type, float damage) => zone == HitZone.Head ? damage * 0.3f : damage * 0.5f;
        }

        static GameObject s_Go;
        static CharacterHealth Yeni()
        {
            s_Go = new GameObject("TestKarakter");
            return s_Go.AddComponent<CharacterHealth>();
        }

        [TearDown]
        public void Temizle() { if (s_Go != null) Object.DestroyImmediate(s_Go); }

        static DamageInfo Mermi(float a, HitZone z = HitZone.Body) => new DamageInfo { amount = a, type = DamageType.Bullet, zone = z, direction = Vector3.forward };

        [Test]
        public void BolgeCarpanlari()
        {
            Assert.AreEqual(2.3f, CharacterHealth.ZoneMultiplier(HitZone.Head), 1e-4f);
            Assert.AreEqual(1f, CharacterHealth.ZoneMultiplier(HitZone.Body), 1e-4f);
            Assert.AreEqual(0.9f, CharacterHealth.ZoneMultiplier(HitZone.Arm), 1e-4f);
            Assert.AreEqual(0.85f, CharacterHealth.ZoneMultiplier(HitZone.Leg), 1e-4f);
            Assert.AreEqual(48f * 2.3f, CharacterHealth.ComputeDamage(Mermi(48f, HitZone.Head), null), 1e-3f);
            // patlama hasarına bölge çarpanı uygulanmaz
            var pat = new DamageInfo { amount = 50f, type = DamageType.Explosion, zone = HitZone.Head };
            Assert.AreEqual(50f, CharacterHealth.ComputeDamage(pat, null), 1e-3f);
        }

        [Test]
        public void ZirhHasariAzaltir()
        {
            var z = new SahteZirh();
            Assert.AreEqual(48f * 2.3f * 0.3f, CharacterHealth.ComputeDamage(Mermi(48f, HitZone.Head), z), 1e-3f);
            Assert.AreEqual(24f, CharacterHealth.ComputeDamage(Mermi(48f), z), 1e-3f);
            // düşme hasarını zırh azaltmaz
            var d = new DamageInfo { amount = 30f, type = DamageType.Fall, zone = HitZone.Leg };
            Assert.AreEqual(30f, CharacterHealth.ComputeDamage(d, z), 1e-3f);
        }

        [Test]
        public void MenzilDususu()
        {
            var s = GunStats.CreateDefault(ItemIds.AKM);
            Assert.AreEqual(s.damage, GunStats.DamageAtDistance(s, 0f), 1e-4f);
            Assert.AreEqual(s.damage, GunStats.DamageAtDistance(s, s.falloffStart), 1e-4f);
            Assert.AreEqual(s.damage * s.minDamageMultiplier, GunStats.DamageAtDistance(s, s.falloffEnd), 1e-3f);
            Assert.AreEqual(s.damage * s.minDamageMultiplier, GunStats.DamageAtDistance(s, s.falloffEnd * 3f), 1e-3f);
            float mid = GunStats.DamageAtDistance(s, (s.falloffStart + s.falloffEnd) * 0.5f);
            Assert.Less(mid, s.damage);
            Assert.Greater(mid, s.damage * s.minDamageMultiplier);
            Object.DestroyImmediate(s);
        }

        [Test]
        public void VarsayilanSilahDegerleri()
        {
            var akm = GunStats.CreateDefault(ItemIds.AKM);
            var m4 = GunStats.CreateDefault(ItemIds.M416);
            var m16 = GunStats.CreateDefault(ItemIds.M16);
            Assert.AreEqual(48f, akm.damage); Assert.AreEqual(600f, akm.rpm); Assert.AreEqual(30, akm.magazineSize);
            Assert.AreEqual(ItemIds.Mermi762, akm.ammoId);
            Assert.AreEqual(41f, m4.damage); Assert.AreEqual(680f, m4.rpm); Assert.AreEqual(30, m4.magazineSize);
            Assert.AreEqual(ItemIds.Mermi556, m4.ammoId);
            Assert.AreEqual(43f, m16.damage); Assert.AreEqual(FireMode.Burst, m16.fireModes[0]); Assert.AreEqual(3, m16.burstCount);
            Assert.IsNull(GunStats.CreateDefault("YokBoyleSilah"));
            Object.DestroyImmediate(akm); Object.DestroyImmediate(m4); Object.DestroyImmediate(m16);
        }

        [Test]
        public void DusmeHasari()
        {
            Assert.AreEqual(0f, CharacterHealth.FallDamage(3.5f, 4f, 4f, 1.4f));
            Assert.AreEqual(49.1f, CharacterHealth.FallDamage(10f, 4f, 4f, 1.4f), 0.5f);
            Assert.GreaterOrEqual(CharacterHealth.FallDamage(14f, 4f, 4f, 1.4f), 99f);
        }

        [Test]
        public void OlunceCanliDegil()
        {
            var h = Yeni();
            Assert.IsTrue(h.IsAlive);
            Assert.AreEqual(100f, h.Health);
            int olum = 0;
            h.Died += _ => olum++;
            float d = h.ApplyDamage(Mermi(150f));
            Assert.AreEqual(100f, d, 1e-3f, "düşen can, kalan candan fazla olamaz");
            Assert.IsFalse(h.IsAlive);
            Assert.AreEqual(0f, h.Health);
            Assert.AreEqual(1, olum);
            Assert.AreEqual(0f, h.ApplyDamage(Mermi(10f)), "ölüye hasar işlenmez");
            Assert.AreEqual(1, olum);
        }

        [Test]
        public void IyilestirmeSiniri()
        {
            var h = Yeni();
            h.ApplyDamage(Mermi(60f));
            Assert.AreEqual(40f, h.Health, 1e-3f);
            h.Heal(50f, 75f);          // bandaj/ilk yardım sınırı
            Assert.AreEqual(75f, h.Health, 1e-3f);
            h.Heal(50f, 75f);
            Assert.AreEqual(75f, h.Health, 1e-3f);
            h.Heal(100f, 100f);        // sağlık çantası
            Assert.AreEqual(100f, h.Health, 1e-3f);
            h.Heal(100f, 500f);        // azami canı geçemez
            Assert.AreEqual(100f, h.Health, 1e-3f);
        }

        [Test]
        public void HasarYonuKaydi()
        {
            var h = Yeni();
            h.ApplyDamage(new DamageInfo { amount = 5f, type = DamageType.Bullet, direction = Vector3.left });
            h.ApplyDamage(new DamageInfo { amount = 5f, type = DamageType.Bullet, direction = Vector3.back });
            Assert.AreEqual(Vector3.back, h.GetRecentDamage(0).direction);
            Assert.AreEqual(Vector3.left, h.GetRecentDamage(1).direction);
            Assert.Less(h.GetRecentDamage(2).time, 0f);
        }

        [Test]
        public void Dokunulmazlik()
        {
            var h = Yeni();
            h.invulnerable = true;
            Assert.AreEqual(0f, h.ApplyDamage(Mermi(50f)));
            Assert.AreEqual(100f, h.Health);
        }

        [Test]
        public void YayilmaKurallari()
        {
            var s = GunStats.CreateDefault(ItemIds.M416);
            float hip = WeaponController.SpreadFor(s, false, 0f, false, Stance.Stand, 0f);
            float aim = WeaponController.SpreadFor(s, true, 0f, false, Stance.Stand, 0f);
            float run = WeaponController.SpreadFor(s, false, 1f, false, Stance.Stand, 0f);
            float air = WeaponController.SpreadFor(s, false, 0f, true, Stance.Stand, 0f);
            float prone = WeaponController.SpreadFor(s, false, 0f, false, Stance.Prone, 0f);
            Assert.Less(aim, hip);
            Assert.Greater(run, hip);
            Assert.Greater(air, run);
            Assert.Less(prone, hip);
            // koni dışına çıkmaz
            for (int i = 0; i < 64; i++)
            {
                float a = i / 64f * Mathf.PI * 2f;
                var dir = Ballistics.SpreadDirection(Vector3.forward, 3f, new Vector2(Mathf.Cos(a), Mathf.Sin(a)));
                Assert.LessOrEqual(Vector3.Angle(Vector3.forward, dir), 3.01f);
            }
            Assert.AreEqual(Vector3.forward, Ballistics.SpreadDirection(Vector3.forward, 0f, Vector2.one));
            Object.DestroyImmediate(s);
        }

        [Test]
        public void YuzeySiniflandirma()
        {
            Assert.AreEqual(SurfaceKind.Metal, CombatEffects.ClassifyName("Pasli_Metal"));
            Assert.AreEqual(SurfaceKind.Metal, CombatEffects.ClassifyName("Konteyner_Mavi"));
            Assert.AreEqual(SurfaceKind.Dirt, CombatEffects.ClassifyName("Cim"));
            Assert.AreEqual(SurfaceKind.Wood, CombatEffects.ClassifyName("Ahsap_Kasalar"));
            Assert.AreEqual(SurfaceKind.Concrete, CombatEffects.ClassifyName("Siva_Bej"));
            Assert.AreEqual(SurfaceKind.Water, CombatEffects.ClassifyName("Nehir_3_6"));
            Assert.AreEqual(SurfaceKind.Metal, CombatEffects.ClassifyName("Su_Kulesi_1"));
        }
    }
}
