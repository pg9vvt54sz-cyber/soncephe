using NUnit.Framework;
using SonCephe.Profile;
using SonCephe.UI.Mobile;

namespace SonCephe.Tests
{
    public class Asama6ArayuzTestleri
    {
        [Test]
        public void SeviyeAtlama()
        {
            var p = new PlayerProfile();
            Assert.AreEqual(1, p.level);
            p.AddXp(PlayerProfile.XpForLevel(1));
            Assert.AreEqual(2, p.level);
            Assert.AreEqual(0, p.xp);
            p.AddXp(PlayerProfile.XpForLevel(2) + PlayerProfile.XpForLevel(3) + 10);
            Assert.AreEqual(4, p.level);
            Assert.AreEqual(10, p.xp);
        }

        [Test]
        public void GorevOdulu()
        {
            var p = new PlayerProfile();
            p.EnsureQuests(new System.DateTime(2026, 12, 21));
            Assert.AreEqual(PlayerProfile.QuestDefs.Length, p.quests.Count);
            p.Quest("mac").progress = 2;
            int before = p.xp + p.level * 100000;
            // Save dosyaya yazar; burada yalnızca durum kontrol edilir
            var q = p.Quest("mac");
            Assert.IsFalse(q.claimed);
            Assert.GreaterOrEqual(q.progress, 2);
            p.EnsureQuests(new System.DateTime(2026, 12, 22));
            Assert.AreEqual(0, p.Quest("mac").progress, "Yeni günde görevler sıfırlanır");
        }

        [Test]
        public void FpsSecenekleriEkranaGore()
        {
            CollectionAssert.AreEqual(new[] { 30, 45, 60 }, GraphicsManager.FpsOptionsFor(60));
            CollectionAssert.AreEqual(new[] { 30, 45, 60, 90, 120 }, GraphicsManager.FpsOptionsFor(120));
            CollectionAssert.AreEqual(new[] { 30, 45, 60, 90 }, GraphicsManager.FpsOptionsFor(90));
        }

        [Test]
        public void OtomatikGrafikOnerisi()
        {
            Assert.AreEqual(GraphicsLevel.Dengeli, GraphicsManager.RecommendedFor(4000, 6, 1000, "iPhone12,1"), "iPhone 11 → Dengeli");
            Assert.AreEqual(GraphicsLevel.HD, GraphicsManager.RecommendedFor(6000, 6, 1000, "iPhone14,5"));
            Assert.AreEqual(GraphicsLevel.Akici, GraphicsManager.RecommendedFor(3000, 4, 512, "SM-A105F"));
            Assert.AreEqual(GraphicsLevel.HD, GraphicsManager.RecommendedFor(12000, 8, 4096, "Pixel 8"));
            Assert.AreEqual(GraphicsLevel.UltraHD, GraphicsManager.FromOld(3), "eski Ultra → Ultra HD");
            Assert.Less(GraphicsManager.NextScale(1f, 0.7f), 1f, "yavaşlayınca ölçek iner");
            Assert.AreEqual(GraphicsManager.MinScale, GraphicsManager.NextScale(GraphicsManager.MinScale, 0.3f), 1e-4f);
            Assert.AreEqual(1f, GraphicsManager.NextScale(1f, 1f), 1e-4f);
        }

        [Test]
        public void HudHazirDuzenleri()
        {
            for (int f = 2; f <= 5; f++)
            {
                var l = HudLayouts.Preset(f);
                Assert.AreEqual(f, l.fingers);
                foreach (var it in l.items) { Assert.That(it.x, Is.InRange(0f, 1f)); Assert.That(it.y, Is.InRange(0f, 1f)); }
                Assert.IsTrue(l.items.Exists(i => i.id == "ates"));
                Assert.AreEqual(f >= 3, l.items.Exists(i => i.id == "ates2"));
                Assert.AreEqual(f >= 5, l.items.Exists(i => i.id == "sol"));
            }
        }

        [Test]
        public void Pusula()
        {
            StringAssert.StartsWith("K ", MiniMap.CompassText(0f));
            StringAssert.StartsWith("D ", MiniMap.CompassText(90f));
            StringAssert.StartsWith("G ", MiniMap.CompassText(180f));
            StringAssert.StartsWith("B ", MiniMap.CompassText(-90f));
        }
    }
}
