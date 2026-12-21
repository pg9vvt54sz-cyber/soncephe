using NUnit.Framework;
using SonCephe.AI;
using SonCephe.World;
using UnityEngine;

namespace SonCephe.Tests
{
    public class Asama5DunyaTestleri
    {
        [Test]
        public void ZorlukSeviyeleriSiraliVeDengeli()
        {
            var k = BotSkill.For(BotDifficulty.Kolay); var o = BotSkill.For(BotDifficulty.Orta); var z = BotSkill.For(BotDifficulty.Zor);
            Assert.Greater(k.reaction, o.reaction); Assert.Greater(o.reaction, z.reaction);
            Assert.Greater(k.spreadDeg, o.spreadDeg); Assert.Greater(o.spreadDeg, z.spreadDeg);
            Assert.Less(k.viewRange, z.viewRange);
            Assert.LessOrEqual(z.health, 120f, "Zor bot oyuncudan çok güçlü olmamalı");
        }

        [Test]
        public void ZorlukKarisimiOranlari()
        {
            var mix = new Vector3(0.35f, 0.45f, 0.2f);
            Assert.AreEqual(BotDifficulty.Kolay, BotDirector.PickDifficulty(mix, 0.1f));
            Assert.AreEqual(BotDifficulty.Orta, BotDirector.PickDifficulty(mix, 0.5f));
            Assert.AreEqual(BotDifficulty.Zor, BotDirector.PickDifficulty(mix, 0.95f));
        }

        [Test]
        public void ZombiTurleri()
        {
            Assert.IsTrue(ZombieStats.For(ZombieType.Kosan).runs);
            Assert.IsFalse(ZombieStats.For(ZombieType.Yavas).runs);
            Assert.Greater(ZombieStats.For(ZombieType.Guclu).health, ZombieStats.For(ZombieType.Yavas).health * 2f);
            Assert.AreEqual(ZombieType.Guclu, ZombieSpawner.PickType(new Vector3(0.6f, 0.3f, 0.1f), 0.97f));
        }

        [Test]
        public void GeceZombiSayisiArtarSabahAzalir()
        {
            Assert.AreEqual(6, ZombieSpawner.TargetCount(0f, 6, 60));
            Assert.AreEqual(60, ZombieSpawner.TargetCount(1f, 6, 60));
            Assert.Less(ZombieSpawner.TargetCount(0.3f, 6, 60), ZombieSpawner.TargetCount(0.8f, 6, 60));
        }

        [Test]
        public void GunesVeKaranlik()
        {
            Assert.AreEqual(1f, DayNightCycle.SunElevation(12f), 1e-4f);
            Assert.AreEqual(-1f, DayNightCycle.SunElevation(0f), 1e-4f);
            Assert.AreEqual(0f, DayNightCycle.DarknessFrom(DayNightCycle.SunElevation(12f)), 1e-4f);
            Assert.AreEqual(1f, DayNightCycle.DarknessFrom(DayNightCycle.SunElevation(0f)), 1e-4f);
            Assert.Greater(DayNightCycle.DarknessFrom(DayNightCycle.SunElevation(19.5f)), 0.5f);
        }

        [Test]
        public void HavaDurumuHedefleri()
        {
            Assert.AreEqual(0f, WeatherSystem.For(WeatherKind.Acik).rain);
            Assert.Greater(WeatherSystem.For(WeatherKind.Firtina).rain, WeatherSystem.For(WeatherKind.Yagmur).rain);
            Assert.AreEqual(1f, WeatherSystem.For(WeatherKind.Sis).fog);
        }
    }
}
