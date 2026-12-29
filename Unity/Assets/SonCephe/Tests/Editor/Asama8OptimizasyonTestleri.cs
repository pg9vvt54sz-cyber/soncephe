using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SonCephe.Core;
using SonCephe.Performance;

namespace SonCephe.Tests
{
    /// <summary>
    /// Harita optimizasyonunun saf kuralları: bölgesel eşya ızgarası, harita tanıma, havuz yedeği. UnityEngine kullanmaz: dotnet ile de çalışır.
    /// </summary>
    public class Asama8OptimizasyonTestleri
    {
        sealed class Esya : IGridItem { public long GridCell { get; set; } public int GridSlot { get; set; } = -1; public float x, z; public bool var_; }

        [Test]
        public void Izgara_BinlerceIslemdeButunListeyiGezmekleAyniSonucuVerir()
        {
            var r = new Random(7); var g = new SpatialGrid<Esya>(8f);
            var hepsi = new Esya[600]; for (int i = 0; i < hepsi.Length; i++) hepsi[i] = new Esya();
            var bulunan = new List<Esya>();
            for (int adim = 0; adim < 20000; adim++)
            {
                var e = hepsi[r.Next(hepsi.Length)];
                if (e.var_ && r.Next(3) == 0) { g.Remove(e); e.var_ = false; }
                else { e.x = (float)(r.NextDouble() * 400 - 200); e.z = (float)(r.NextDouble() * 400 - 200); g.Put(e, e.x, e.z); e.var_ = true; }
                if (adim % 10 != 0) continue;
                float px = (float)(r.NextDouble() * 420 - 210), pz = (float)(r.NextDouble() * 420 - 210), y = (float)(r.NextDouble() * 20);
                bulunan.Clear(); g.Query(px, pz, y, bulunan);
                var beklenen = new HashSet<Esya>(hepsi.Where(h => h.var_ && (h.x - px) * (h.x - px) + (h.z - pz) * (h.z - pz) <= y * y));
                Assert.AreEqual(beklenen.Count, bulunan.Count); Assert.IsTrue(beklenen.SetEquals(bulunan));
            }
            Assert.AreEqual(hepsi.Count(h => h.var_), g.Count);
        }

        [Test]
        public void Izgara_CiftEklemeVeCiftCikarmaZararsizdir()
        {
            var g = new SpatialGrid<Esya>(8f); var e = new Esya(); var l = new List<Esya>();
            g.Put(e, 1f, 1f); g.Put(e, 1f, 1f); g.Put(e, 100f, -50f);
            Assert.AreEqual(1, g.Count);
            g.Query(1f, 1f, 5f, l); Assert.AreEqual(0, l.Count);
            g.Query(100f, -50f, 0.5f, l); Assert.AreEqual(1, l.Count);
            g.Remove(e); g.Remove(e);
            Assert.AreEqual(0, g.Count); Assert.AreEqual(0, g.CellCount);
        }

        [Test]
        public void Izgara_IsindiktanSonraBellekAyirmaz()
        {
            var g = new SpatialGrid<Esya>(8f); var l = new List<Esya>(256); var h = new Esya[200];
            for (int i = 0; i < h.Length; i++) h[i] = new Esya();
            void Tur() { for (int i = 0; i < h.Length; i++) g.Put(h[i], i % 20 * 5f, i / 20 * 5f); for (int i = 0; i < 100; i++) { l.Clear(); g.Query(i, i * 0.5f, 6f, l); } for (int i = 0; i < h.Length; i++) g.Remove(h[i]); }
            Tur(); Tur();
            long once = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 20; i++) Tur();
            Assert.LessOrEqual(GC.GetAllocatedBytesForCurrentThread() - once, 4096);   // kapanış nesneleri dışında ayırma yok
        }

        [TestCase("Harita_SonCephe", GameMap.Sehir)]
        [TestCase("Harita_Canakkale", GameMap.Canakkale)]
        [TestCase("Çanakkale", GameMap.Canakkale)]
        [TestCase("AMBAR 4v4", GameMap.Ambar)]
        [TestCase("Karayel Adası", GameMap.KarayelAdasi)]
        [TestCase("KARAYEL_ADASI", GameMap.KarayelAdasi)]
        [TestCase("Kum Kale 8v8", GameMap.KumKale8v8)]
        [TestCase("Lobi", GameMap.Bilinmiyor)]
        [TestCase("Sahne_KarakterTest", GameMap.Bilinmiyor)]
        [TestCase("", GameMap.Bilinmiyor)]
        [TestCase(null, GameMap.Bilinmiyor)]
        public void Harita_SahneAdindanTaninir(string sahne, GameMap beklenen) => Assert.AreEqual(beklenen, MapCatalog.Detect(sahne));

        static BoundedPool<object> Havuz(int azami, List<object> yok) => new BoundedPool<object>("t", azami, () => new object(), null, null, x => yok.Add(x), null, 10f);

        [Test]
        public void Havuz_YedekSureylekuculmez_AmaBellekUyarisindaBosalir()
        {
            var yok = new List<object>(); var p = Havuz(8, yok);
            p.Reserve = 4; p.Prewarm(8);
            for (int i = 0; i < 20; i++) p.Tick(10f);
            Assert.AreEqual(4, p.IdleCount);
            p.Trim(0);
            Assert.AreEqual(0, p.IdleCount); Assert.AreEqual(8, yok.Count);
        }

        [Test]
        public void Havuz_YedekVarkenUstSinirAsilmaz()
        {
            var p = Havuz(3, new List<object>()); p.Reserve = 10; p.Prewarm(10);
            Assert.AreEqual(3, p.Total);
            for (int i = 0; i < 10; i++) p.Get();
            Assert.AreEqual(3, p.Total); Assert.AreEqual(7, p.Recycled);
            for (int i = 0; i < 5; i++) p.Tick(10f);
            Assert.AreEqual(3, p.Total);
        }
    }
}
