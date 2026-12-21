using NUnit.Framework;
using SonCephe.Healing;
using SonCephe.Match;

namespace SonCephe.Tests
{
    public class Asama3MacTestleri
    {
        [Test]
        public void XpFormulu()
        {
            // 10 dk × 10 + 3 öldürme × 50 + 400/5 + 1. sıra bonusu 300
            Assert.AreEqual(100 + 150 + 80 + 300, MatchRules.ComputeXp(600f, 3, 400f, 1, 25));
            Assert.AreEqual(0, MatchRules.PlacementBonus(20, 25));
            Assert.AreEqual(75, MatchRules.PlacementBonus(10, 25));
            Assert.AreEqual("02:05", MatchRules.FormatTime(125f));
        }

        [Test]
        public void IyilestirmeSinirlari()
        {
            var b = HealingRules.Get(HealingRules.Bandaj.id);
            Assert.AreEqual(50f, HealingRules.Apply(40f, 100f, b), 0.001f);
            Assert.AreEqual(75f, HealingRules.Apply(70f, 100f, b), 0.001f);
            Assert.IsFalse(HealingRules.CanUse(75f, 100f, b));
            Assert.IsFalse(HealingRules.CanUse(0f, 100f, b));
            var ilk = HealingRules.IlkYardim;
            Assert.AreEqual(75f, HealingRules.Apply(10f, 100f, ilk), 0.001f);
            var kit = HealingRules.SaglikCantasi;
            Assert.IsTrue(HealingRules.CanUse(80f, 100f, kit));
            Assert.AreEqual(100f, HealingRules.Apply(5f, 100f, kit), 0.001f);
            Assert.AreEqual(90f, HealingRules.Apply(90f, 100f, b), 0.001f); // sınır üstünde can düşmez
        }

        [Test]
        public void TakimElenmesiVeKazanan()
        {
            var t = new TeamTracker();
            Assert.IsTrue(t.Register(1, 1));
            Assert.IsTrue(t.Register(2, 1));
            Assert.IsTrue(t.Register(3, 2));
            Assert.IsTrue(t.Register(4, 3));
            Assert.AreEqual(3, t.TotalTeams);

            Assert.IsTrue(t.MarkDead(1, out int elim, out _));
            Assert.AreEqual(-1, elim, "Takımda hayatta üye varken takım elenmez");
            Assert.IsTrue(t.IsTeamAlive(1));

            Assert.IsTrue(t.MarkDead(4, out elim, out int place));
            Assert.AreEqual(3, elim); Assert.AreEqual(3, place);
            Assert.IsFalse(t.HasWinner);

            Assert.IsTrue(t.MarkDead(3, out elim, out place));
            Assert.AreEqual(2, elim); Assert.AreEqual(2, place);
            Assert.IsTrue(t.HasWinner);
            Assert.AreEqual(1, t.WinnerTeam);
            Assert.AreEqual(1, t.PlacementOf(1));

            Assert.IsFalse(t.MarkDead(1, out _, out _), "Ölü tekrar ölemez");
            Assert.IsFalse(t.Register(1, 1), "Ölen oyuncu aynı maçta yeniden doğamaz");
        }

        [Test]
        public void TekTakimdaKazananIlanEdilmez()
        {
            var t = new TeamTracker();
            t.Register(1, 1);
            t.Register(2, 1);
            t.MarkDead(1, out _, out _);
            Assert.IsFalse(t.HasWinner);
        }
    }
}
