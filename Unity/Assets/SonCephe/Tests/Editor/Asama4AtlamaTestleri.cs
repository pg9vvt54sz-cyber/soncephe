using System.Collections.Generic;
using NUnit.Framework;
using SonCephe.Character;
using SonCephe.Drop;
using UnityEngine;

namespace SonCephe.Tests
{
    /// <summary>Aşama 4: uçuş hattı, atlama penceresi, paraşüt açılma kararı, takip hedefi ve düşüş hızı sınırları.</summary>
    public class Asama4AtlamaTestleri
    {
        const float World = 2048f;

        static bool Outside(Vector2 p) => p.x < 0f || p.y < 0f || p.x > World || p.y > World;

        [Test]
        public void RotaHaritayiKesiyorVeUclariDisarida()
        {
            for (int seed = 1; seed <= 300; seed++)
            {
                var r = DropRoute.Generate(seed, World, 600f, 400f);
                Assert.IsTrue(Outside(r.start), "başlangıç harita dışında olmalı, tohum " + seed);
                Assert.IsTrue(Outside(r.end), "bitiş harita dışında olmalı, tohum " + seed);
                Assert.GreaterOrEqual(r.LengthInside(World), World * 0.5f, "harita içinde yeterince uzun geçmeli, tohum " + seed);
                Assert.AreEqual(600f, r.altitude);
            }
        }

        [Test]
        public void RotaTohumaGoreBelirlenir()
        {
            var a = DropRoute.Generate(42, World, 600f);
            var b = DropRoute.Generate(42, World, 600f);
            var c = DropRoute.Generate(43, World, 600f);
            Assert.AreEqual(a.start, b.start);
            Assert.AreEqual(a.end, b.end);
            Assert.AreNotEqual(a.start, c.start);
        }

        [Test]
        public void KirpmaVeIzdusum()
        {
            var r = new DropRoute { start = new Vector2(-100f, 1024f), end = new Vector2(2148f, 1024f), altitude = 600f };
            Assert.IsTrue(r.ClipToSquare(0f, World, out float t0, out float t1));
            Assert.AreEqual(100f / 2248f, t0, 1e-4f);
            Assert.AreEqual(2148f / 2248f, t1, 1e-4f);
            Assert.AreEqual(World, r.LengthInside(World), 0.01f);
            Assert.AreEqual(0.5f, r.ParamOf(new Vector2(1024f, 1500f)), 1e-4f);
            Assert.AreEqual(90f, r.Heading, 1e-3f);   // +X yönü
            var miss = new DropRoute { start = new Vector2(-500f, -100f), end = new Vector2(3000f, -100f) };
            Assert.AreEqual(0f, miss.LengthInside(World));
        }

        [Test]
        public void AtlamaPenceresiHaritaIcinde()
        {
            for (int seed = 1; seed <= 100; seed++)
            {
                var r = DropRoute.Generate(seed, World, 600f, 400f);
                float entry = ParachuteRules.EntryParam(r, World, 60f);
                float eject = ParachuteRules.EjectParam(r, World, 150f);
                Assert.Less(entry, eject, "tohum " + seed);
                foreach (float t in new[] { entry, eject })
                {
                    var p = r.PointAt(t);
                    Assert.IsFalse(Outside(p), "atlama penceresi harita içinde olmalı, tohum " + seed);
                }
                Assert.IsFalse(ParachuteRules.CanJump(entry - 0.01f, entry, eject));
                Assert.IsTrue(ParachuteRules.CanJump((entry + eject) * 0.5f, entry, eject));
                Assert.IsFalse(ParachuteRules.CanJump(eject + 0.01f, entry, eject));
            }
        }

        [Test]
        public void OtomatikParasutAcilmaKarari()
        {
            Assert.IsFalse(ParachuteRules.ShouldAutoOpen(MoveMode.Freefall, 151f, 150f));
            Assert.IsTrue(ParachuteRules.ShouldAutoOpen(MoveMode.Freefall, 150f, 150f));
            Assert.IsTrue(ParachuteRules.ShouldAutoOpen(MoveMode.Freefall, 20f, 150f));
            Assert.IsFalse(ParachuteRules.ShouldAutoOpen(MoveMode.Parachute, 20f, 150f), "zaten açık");
            Assert.IsFalse(ParachuteRules.ShouldAutoOpen(MoveMode.Normal, 0f, 150f));
            Assert.IsFalse(ParachuteRules.ShouldAutoOpen(MoveMode.Seated, 0f, 150f), "uçakta açılmaz");
            Assert.IsTrue(ParachuteRules.CanOpenManually(MoveMode.Freefall, 400f));
            Assert.IsFalse(ParachuteRules.CanOpenManually(MoveMode.Freefall, 2f), "yere çok yakın");
            Assert.IsFalse(ParachuteRules.CanOpenManually(MoveMode.Parachute, 400f));
            Assert.AreEqual(36f, ParachuteRules.ToKmh(10f), 1e-4f);
        }

        [Test]
        public void TakipHedefiSecimi()
        {
            var c = new List<FollowCandidate>
            {
                new FollowCandidate(3, 1, false),
                new FollowCandidate(1, 1, false),
                new FollowCandidate(2, 2, false),
                new FollowCandidate(5, 1, true),
            };
            Assert.AreEqual(1, DropFollow.LeaderId(c, 1));
            Assert.AreEqual(2, DropFollow.LeaderId(c, 2));
            Assert.AreEqual(1, DropFollow.SelectTarget(c, 3, FollowMode.Leader));
            Assert.AreEqual(-1, DropFollow.SelectTarget(c, 1, FollowMode.Leader), "lider kendini takip etmez");
            Assert.AreEqual(-1, DropFollow.SelectTarget(c, 2, FollowMode.Teammate), "takımında başka kimse yok");
            Assert.AreEqual(1, DropFollow.SelectTarget(c, 3, FollowMode.Teammate));
            Assert.AreEqual(1, DropFollow.SelectTarget(c, 3, FollowMode.Teammate, 5), "ölü arkadaş seçilmez");
            Assert.AreEqual(1, DropFollow.SelectTarget(c, 3, FollowMode.Teammate, 2), "başka takımdan seçilmez");
            Assert.AreEqual(-1, DropFollow.SelectTarget(c, 3, FollowMode.None));
            Assert.AreEqual(-1, DropFollow.SelectTarget(c, 99, FollowMode.Leader), "kayıtsız katılımcı");
            // dışarıdan atanan lider
            Assert.AreEqual(3, DropFollow.SelectTarget(c, 1, FollowMode.Leader, -1, 3));
            Assert.AreEqual(1, DropFollow.SelectTarget(c, 3, FollowMode.Leader, -1, 2), "başka takımın üyesi lider olamaz");
            Assert.AreEqual(1, DropFollow.SelectTarget(c, 3, FollowMode.Leader, -1, 5), "ölü lider geçersiz");
            // arkadaşlar arasında döngü
            c.Add(new FollowCandidate(7, 1, false));
            Assert.AreEqual(1, DropFollow.NextTeammate(c, 3, -1));
            Assert.AreEqual(7, DropFollow.NextTeammate(c, 3, 1));
            Assert.AreEqual(1, DropFollow.NextTeammate(c, 3, 7));
            Assert.AreEqual(-1, DropFollow.NextTeammate(c, 2, -1));
        }

        [Test]
        public void DususHiziSinirlari()
        {
            var p = ScriptableObject.CreateInstance<LocomotionProfile>();
            try
            {
                new DropTuning().ApplyTo(p);
                Assert.AreEqual(50f, p.freefallSpeed, 1e-4f);
                Assert.AreEqual(75f, p.freefallDiveSpeed, 1e-4f);
                Assert.AreEqual(50f, p.freefallHorizontal, 1e-4f);
                Assert.GreaterOrEqual(p.freefallDiveSpeed, p.freefallSpeed);
                Assert.GreaterOrEqual(p.parachuteDiveFall, p.parachuteFallSpeed);
                Assert.Less(p.parachuteFallSpeed, p.freefallSpeed, "paraşüt düşüşü yavaşlatmalı");

                var wild = new DropTuning { freefallSpeed = 500f, diveSpeed = 10f, horizontal = 999f, parachuteFall = 0f, parachuteDive = -5f, parachuteForward = 100f, parachuteMaxForward = 1f };
                wild.ApplyTo(p);
                Assert.AreEqual(DropTuning.MaxFall, p.freefallSpeed, 1e-4f);
                Assert.AreEqual(DropTuning.MaxFall, p.freefallDiveSpeed, 1e-4f, "dalış normal düşüşten yavaş olamaz");
                Assert.AreEqual(DropTuning.MaxHorizontal, p.freefallHorizontal, 1e-4f);
                Assert.AreEqual(DropTuning.MinChuteFall, p.parachuteFallSpeed, 1e-4f);
                Assert.AreEqual(p.parachuteFallSpeed, p.parachuteDiveFall, 1e-4f);
                Assert.AreEqual(DropTuning.MaxChuteForward, p.parachuteForward, 1e-4f);
                Assert.AreEqual(p.parachuteForward, p.parachuteMaxForward, 1e-4f);
            }
            finally { Object.DestroyImmediate(p); }
        }
    }
}
