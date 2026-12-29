using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using SonCephe.Core;
using SonCephe.Performance;

namespace SonCephe.Tests
{
    /// <summary>
    /// Mobil performans sisteminin saf kuralları: cihaz sınıfı, %1 düşük FPS, dinamik çözünürlük, kalite basamağı, ısınma, havuz sınırı,
    /// harita akışı, uzaklık ayrıntısı, kısa ölçüm, CSV. Bu dosya bilerek UnityEngine kullanmaz: Unity dışında (dotnet) da çalıştırılır.
    /// </summary>
    public class Asama7PerformansTestleri
    {
        static DeviceInfo Iphone(string model, int ram, int w, int h) => new DeviceInfo
        { os = DeviceOs.IOS, osMajor = 17, model = model, gpu = "Apple GPU", cores = 6, ramMb = ram, api = DeviceGfxApi.Metal, computeShaders = true, width = w, height = h, refreshHz = 60 };
        static DeviceInfo Android(string gpu, int cores, int mhz, int ram, int w = 1080, int h = 2400, DeviceGfxApi api = DeviceGfxApi.Vulkan) => new DeviceInfo
        { os = DeviceOs.Android, osMajor = 31, model = "Marka Model", gpu = gpu, cores = cores, cpuMhz = mhz, ramMb = ram, api = api, computeShaders = true, width = w, height = h, refreshHz = 60 };
        static FrameSample Pencere(float kare, float cpu, float gpu) => new FrameSample { frames = 30, seconds = 0.5f, frameMs = kare, cpuMs = cpu, gpuMs = gpu, hasCpu = cpu > 0f, hasGpu = gpu > 0f };

        // ------------------------------------------------------------ cihaz sınıfı
        [Test]
        public void Sinif_Iphone()
        {
            Assert.AreEqual(DeviceTier.Dusuk, DeviceClassifier.Classify(Iphone("iPhone10,2", 2900, 1080, 1920)).tier, "iPhone 8 Plus (en düşük hedef)");
            Assert.AreEqual(DeviceTier.Orta, DeviceClassifier.Classify(Iphone("iPhone12,1", 3800, 828, 1792)).tier, "iPhone 11");
            Assert.AreEqual(DeviceTier.Orta, DeviceClassifier.Classify(Iphone("iPhone13,2", 3800, 1170, 2532)).tier, "iPhone 12");
            Assert.AreEqual(DeviceTier.Yuksek, DeviceClassifier.Classify(Iphone("iPhone14,5", 3700, 1170, 2532)).tier, "iPhone 13");
            Assert.AreEqual(DeviceTier.CokYuksek, DeviceClassifier.Classify(Iphone("iPhone16,1", 7600, 1179, 2556)).tier, "iPhone 15 Pro");
        }

        [Test]
        public void Sinif_Android()
        {
            Assert.AreEqual(DeviceTier.CokDusuk, DeviceClassifier.Classify(Android("PowerVR Rogue GE8320", 8, 2000, 2800, 720, 1600, DeviceGfxApi.GLES3)).tier);
            Assert.AreEqual(DeviceTier.Orta, DeviceClassifier.Classify(Android("Adreno (TM) 619", 8, 2200, 5600)).tier);
            Assert.AreEqual(DeviceTier.CokYuksek, DeviceClassifier.Classify(Android("Adreno (TM) 740", 8, 3200, 11500)).tier);
            Assert.GreaterOrEqual((int)DeviceClassifier.Classify(Android("Mali-G78 MC14", 8, 2900, 7600)).tier, (int)DeviceTier.Yuksek);
        }

        [Test]
        public void Sinif_RamTekBasinaKararVermez()
        {
            // 12 GB RAM'li zayıf GPU yüksek sınıfa çıkamaz; 4 GB'lı güçlü GPU en alta inmez
            Assert.LessOrEqual((int)DeviceClassifier.Classify(Android("Mali-G52 MC2", 8, 2000, 11500)).tier, (int)DeviceTier.Orta);
            Assert.Greater((int)DeviceClassifier.Classify(Android("Adreno (TM) 640", 8, 2840, 3800)).tier, (int)DeviceTier.Dusuk);
            // aynı donanım, daha yüksek çözünürlük → puan düşer
            Assert.Less(DeviceClassifier.Classify(Android("Adreno (TM) 640", 8, 2840, 7600, 1440, 3200)).score, DeviceClassifier.Classify(Android("Adreno (TM) 640", 8, 2840, 7600)).score);
            // tanınmayan GPU ölçümden önce en çok Orta
            var r = DeviceClassifier.Classify(Android("Bilinmeyen GPU 9000", 8, 3200, 15000));
            Assert.IsFalse(r.gpuKnown); Assert.LessOrEqual((int)r.tier, (int)DeviceTier.Orta);
        }

        [Test]
        public void Sinif_OlcumEnCokBirBasamakDuzeltir()
        {
            Assert.AreEqual(-1, DeviceClassifier.MeasuredAdjust(45f, 33.3f, true, true), "yetişemeyen cihaz bir sınıf iner");
            Assert.AreEqual(0, DeviceClassifier.MeasuredAdjust(33.3f, 33.3f, false, false), "kare sınırındaki süreden 'rahat' sonucu çıkmaz");
            Assert.AreEqual(0, DeviceClassifier.MeasuredAdjust(5f, 33.3f, true, true));
            Assert.AreEqual(1, DeviceClassifier.MeasuredAdjust(5f, 33.3f, true, false), "tanınmayan ama rahat GPU");
            Assert.AreEqual(DeviceTier.CokDusuk, DeviceClassifier.Adjust(DeviceTier.CokDusuk, -1));
            Assert.AreEqual(DeviceTier.Yuksek, DeviceClassifier.Adjust(DeviceTier.Orta, 5));
        }

        [Test]
        public void EnDusukGereksinim()
        {
            Assert.IsEmpty(DeviceClassifier.MinimumProblems(Iphone("iPhone10,5", 2900, 1080, 1920)));
            Assert.IsNotEmpty(DeviceClassifier.MinimumProblems(Iphone("iPhone9,4", 2900, 1080, 1920)));
            Assert.IsEmpty(DeviceClassifier.MinimumProblems(Android("Adreno (TM) 506", 8, 1800, 2780)), "3 GB telefon eksik bildirir");
            var d = Android("Adreno (TM) 506", 8, 1800, 1900); d.osMajor = 25;
            Assert.AreEqual(2, DeviceClassifier.MinimumProblems(d).Count);
        }

        // ------------------------------------------------------------ istatistik
        [Test]
        public void YuzdeBirDusukFps()
        {
            var s = new FrameStats(2000);
            for (int i = 0; i < 990; i++) s.Add(10f);
            for (int i = 0; i < 9; i++) s.Add(50f);
            s.Add(100f);
            var r = s.Summarize();
            Assert.AreEqual(1000, r.frames);
            Assert.AreEqual((990 * 10f + 9 * 50f + 100f) / 1000f, r.avgMs, 0.001f);
            Assert.AreEqual(1000f / 55f, r.low1Fps, 0.01f, "en yavaş 10 karenin ortalaması 55 ms");
            Assert.AreEqual(10f, r.low01Fps, 0.01f, "en yavaş 1 kare 100 ms");
            Assert.AreEqual(100f, r.maxMs, 0.001f);
            Assert.AreEqual(10f, r.p95Ms, 0.001f);
            Assert.Greater(r.spikes, 0);
        }

        [Test]
        public void Istatistik_HalkaTamponVeGecersizDeger()
        {
            var s = new FrameStats(16);
            for (int i = 0; i < 100; i++) s.Add(100f);
            for (int i = 0; i < 16; i++) s.Add(20f);
            Assert.AreEqual(16, s.Count);
            Assert.AreEqual(50f, s.Summarize().low1Fps, 0.01f, "eski kareler tampondan çıkar");
            s.Add(float.NaN); s.Add(-1f); s.Add(0f); s.Add(float.PositiveInfinity);
            Assert.AreEqual(20f, s.Summarize().avgMs, 0.001f);
            s.Clear(); Assert.AreEqual(0, s.Summarize().frames);
        }

        [Test]
        public void KisaOlcum_MedyanVeIsSuresi()
        {
            var b = new ShortBenchmark(1f, 2f, 300);
            int bitti = 0;
            for (int i = 0; i < 400 && bitti == 0; i++) if (b.Add(i == 100 ? 400f : 16.7f, 6f, i % 2 == 0 ? 9f : 11f)) bitti = i;
            Assert.Greater(bitti, 0); Assert.IsTrue(b.HasWork); Assert.IsTrue(b.Done);
            Assert.That(b.MedianMs, Is.InRange(9f, 11f), "sıçrama sonucu bozmaz");
            Assert.IsFalse(b.Add(16f, 1f, 1f), "bittikten sonra yeni kare almaz");
        }

        // ------------------------------------------------------------ darboğaz ve kare hızı
        [Test]
        public void Darbogaz()
        {
            Assert.AreEqual(Bottleneck.Gpu, FramePacing.Find(Pencere(40f, 15f, 38f), 33.3f));
            Assert.AreEqual(Bottleneck.Cpu, FramePacing.Find(Pencere(40f, 38f, 15f), 33.3f));
            Assert.AreEqual(Bottleneck.None, FramePacing.Find(Pencere(33.3f, 15f, 20f), 33.3f));
            Assert.AreEqual(Bottleneck.Unknown, FramePacing.Find(Pencere(45f, 0f, 0f), 33.3f));
            Assert.AreEqual(Bottleneck.Gpu, FramePacing.Find(Pencere(45f, 12f, 0f), 33.3f), "CPU rahat, kare geç: GPU");
        }

        [Test]
        public void AltKareHizi_EkranBoleni()
        {
            Assert.AreEqual(30, FramePacing.LowerCadence(60, 60f));
            Assert.AreEqual(60, FramePacing.LowerCadence(120, 120f));
            Assert.AreEqual(40, FramePacing.LowerCadence(60, 120f));
            Assert.AreEqual(45, FramePacing.LowerCadence(90, 90f));
            Assert.AreEqual(30, FramePacing.LowerCadence(30, 60f), "30'un altına inmez");
            Assert.AreEqual(60, FramePacing.Supported(new[] { 30, 45, 60 }, 120), "ekranın desteklemediği hız istenmez");
        }

        // ------------------------------------------------------------ dinamik çözünürlük
        static ResolutionController Cozunurluk(float min, float max)
        {
            var c = new ResolutionController(); c.SetRange(min, max, true); return c;
        }

        [Test]
        public void Cozunurluk_GpuDarbogazindaDuserSinirdaDurur()
        {
            var c = Cozunurluk(0.6f, 0.75f);
            for (int i = 0; i < 200; i++) c.Evaluate(Pencere(45f, 12f, 44f), 33.3f);
            Assert.AreEqual(0.6f, c.Scale, 1e-4f);
            Assert.IsTrue(c.Exhausted, "en altta ve hâlâ yavaş: kalite basamağı devreye girebilir");
        }

        [Test]
        public void Cozunurluk_CpuDarbogazindaDusmez()
        {
            var c = Cozunurluk(0.65f, 0.9f);
            for (int i = 0; i < 200; i++) Assert.IsFalse(c.Evaluate(Pencere(45f, 44f, 12f), 33.3f));
            Assert.AreEqual(0.9f, c.Scale, 1e-4f);
            Assert.IsFalse(c.Exhausted);
        }

        [Test]
        public void Cozunurluk_OlcumsuzCihazdaDenemeFaydasizsaGeriAlir()
        {
            // GPU/CPU süresi okunamıyor; ölçek düşse de kare süresi değişmiyor (aslında CPU darboğazı)
            var c = Cozunurluk(0.65f, 0.9f); float enAlt = 1f;
            for (int i = 0; i < 40; i++) { c.Evaluate(Pencere(45f, 0f, 0f), 33.3f); if (c.Scale < enAlt) enAlt = c.Scale; }
            Assert.AreEqual(0.85f, enAlt, 1e-3f, "yalnızca tek deneme adımı");
            Assert.AreEqual(0.9f, c.Scale, 1e-3f, "fayda yoksa geri alınır");
            Assert.AreEqual(Bottleneck.Cpu, c.Last);
        }

        [Test]
        public void Cozunurluk_Histerezis_GidipGelmez()
        {
            // GPU süresi ölçeğin karesiyle değişen örnek cihaz: 1.0 ölçekte bütçeyi az aşar
            var c = Cozunurluk(0.75f, 1f); int degisim = 0;
            for (int i = 0; i < 1200; i++)   // 10 dakika
            {
                float gpu = 17.6f * c.Scale * c.Scale;
                if (c.Evaluate(Pencere(gpu > 16.67f ? gpu : 16.67f, 8f, gpu), 16.67f)) degisim++;
            }
            Assert.Less(c.Scale, 1f);
            Assert.LessOrEqual(degisim, 3, "bütçeye oturunca ölçek sabit kalır");
        }

        [Test]
        public void Cozunurluk_RahatlayincaYavasDoner()
        {
            var c = Cozunurluk(0.6f, 0.8f);
            for (int i = 0; i < 60; i++) c.Evaluate(Pencere(45f, 10f, 44f), 33.3f);
            Assert.AreEqual(0.6f, c.Scale, 1e-4f);
            float t = 0f; while (c.Scale < 0.799f && t < 600f) { c.Evaluate(Pencere(33.3f, 10f, 12f), 33.3f); t += 0.5f; }
            Assert.AreEqual(0.8f, c.Scale, 1e-3f);
            Assert.Greater(t, 15f, "dönüş inişten yavaştır");
        }

        // ------------------------------------------------------------ kalite basamağı
        [Test]
        public void Kalite_BasamakSinirVeGeriDonus()
        {
            var g = new QualityGovernor(); g.settings = QualityGovernor.Settings.Default; var s = g.settings; s.maxDrop = 2; g.settings = s;
            var kotu = Pencere(45f, 44f, 10f); var iyi = Pencere(33.3f, 12f, 10f);
            Assert.IsFalse(g.Evaluate(kotu, 33.3f, Bottleneck.Cpu, false, true), "tek pencere yetmez");
            for (int i = 0; i < 200; i++) g.Evaluate(kotu, 33.3f, Bottleneck.Cpu, false, true);
            Assert.AreEqual(2, g.Drop, "oyuncunun seçtiği seviyede en çok izin verilen basamak");
            int n = 0; while (g.Drop > 0 && n++ < 1000) g.Evaluate(iyi, 33.3f, Bottleneck.None, false, true);
            Assert.AreEqual(0, g.Drop);
            Assert.Greater(n * 0.5f, 10f, "geri çıkış yavaş");
        }

        [Test]
        public void Kalite_GpuDarbogazindaOnceCozunurluk()
        {
            var g = new QualityGovernor(); var s = Pencere(45f, 10f, 44f);
            for (int i = 0; i < 100; i++) g.Evaluate(s, 33.3f, Bottleneck.Gpu, false, false);
            Assert.AreEqual(0, g.Drop, "çözünürlük payı varken kalite düşmez");
            for (int i = 0; i < 20; i++) g.Evaluate(s, 33.3f, Bottleneck.Gpu, true, false);
            Assert.Greater(g.Drop, 0);
        }

        [Test]
        public void Kalite_IsinmaTabani()
        {
            var g = new QualityGovernor();
            Assert.IsTrue(g.SetFloor(1)); Assert.AreEqual(1, g.Drop);
            for (int i = 0; i < 500; i++) g.Evaluate(Pencere(33.3f, 5f, 5f), 33.3f, Bottleneck.None, false, true);
            Assert.AreEqual(1, g.Drop, "ısı sürerken tabanın üstüne çıkılmaz");
            Assert.IsFalse(g.SetFloor(0));
            for (int i = 0; i < 500; i++) g.Evaluate(Pencere(33.3f, 5f, 5f), 33.3f, Bottleneck.None, false, true);
            Assert.AreEqual(0, g.Drop);
        }

        [Test]
        public void Profil_BaslangicDegerleri()
        {
            var l = QualityRow.Defaults();
            Assert.AreEqual(6, l.Length);
            // zayıf telefon satırı: gölge kapalı, çimen %15, dekor 100 m, parçacık %30
            Assert.AreEqual(0f, l[0].shadowDistance); Assert.AreEqual(0.15f, l[0].grassDensity); Assert.AreEqual(100f, l[0].decorDistance); Assert.AreEqual(0.3f, l[0].particles);
            Assert.AreEqual(0.5f, l[2].grassDensity); Assert.AreEqual(200f, l[2].decorDistance); Assert.AreEqual(0.6f, l[2].particles);
            Assert.AreEqual(1f, l[4].grassDensity); Assert.AreEqual(400f, l[4].decorDistance); Assert.AreEqual(1f, l[4].particles);
            // görüntü net: her düzey tam çözünürlükte başlar; sınırlı iniş %70'in altına geçmez, Ultra HD'de hiç yoktur
            foreach (var r in l) { Assert.AreEqual(1f, r.scaleStart); Assert.AreEqual(1f, r.scaleMax); Assert.GreaterOrEqual(r.scaleMin, 0.7f); }
            Assert.AreEqual(1f, l[5].scaleMin); Assert.AreEqual("Akıcı", l[0].name); Assert.AreEqual("Akıcı", l[1].name);
            foreach (var r in l)
            {
                Assert.LessOrEqual(r.scaleMin, r.scaleStart); Assert.LessOrEqual(r.scaleStart, r.scaleMax);
                Assert.Less(r.charNear, r.charMid); Assert.Less(r.charMid, r.charFar);
                float oncekiGolge = r.shadowDistance, oncekiParcacik = r.particles;
                for (int d = 1; d <= 4; d++)
                {
                    var x = r.Reduced(d);
                    Assert.LessOrEqual(x.shadowDistance, oncekiGolge); Assert.LessOrEqual(x.particles, oncekiParcacik);
                    Assert.AreEqual(r.grassDensity, x.grassDensity, "oyun sırasında çimen yoğunluğu değişmez");
                    Assert.AreEqual(r.textureMipLimit, x.textureMipLimit);
                    oncekiGolge = x.shadowDistance; oncekiParcacik = x.particles;
                }
            }
        }

        [Test]
        public void Cozunurluk_YalnizIsinmadaYaDaBasamaklarBitince()
        {
            Assert.IsFalse(DynamicResolutionManager.Inebilir(false, 0, 4, ThermalLevel.Isiniyor), "ılık telefonda çözünürlüğe dokunulmaz");
            Assert.IsFalse(DynamicResolutionManager.Inebilir(false, 3, 4, ThermalLevel.Normal));
            Assert.IsTrue(DynamicResolutionManager.Inebilir(false, 4, 4, ThermalLevel.Normal)); Assert.IsTrue(DynamicResolutionManager.Inebilir(false, 0, 4, ThermalLevel.Ciddi));
            Assert.IsFalse(DynamicResolutionManager.Inebilir(true, 4, 4, ThermalLevel.Kritik), "ayardan kapatıldı");
        }

        [Test]
        public void Duzey_FpsSiniriVeSecenekler()
        {
            Assert.AreEqual(5, Profile.GraphicsManager.DuzeySinir(60)); Assert.AreEqual(3, Profile.GraphicsManager.DuzeySinir(90)); Assert.AreEqual(2, Profile.GraphicsManager.DuzeySinir(120));
            Assert.AreEqual(5, Profile.GraphicsManager.Secenekler.Length);
            Assert.AreEqual(Profile.GraphicsLevel.UltraAkici, Profile.GraphicsManager.SecenekDuzeyi(0, Profile.GraphicsLevel.UltraAkici)); Assert.AreEqual(Profile.GraphicsLevel.Akici, Profile.GraphicsManager.SecenekDuzeyi(0, Profile.GraphicsLevel.HD));
            Assert.AreEqual(Profile.GraphicsLevel.Dengeli, Profile.GraphicsManager.SecenekDuzeyi(1, Profile.GraphicsLevel.HD)); Assert.AreEqual(Profile.GraphicsLevel.UltraHD, Profile.GraphicsManager.SecenekDuzeyi(4, Profile.GraphicsLevel.HD));
        }

        // ------------------------------------------------------------ ısınma
        [Test]
        public void Isinma_YukselirBeklerKademeliIner()
        {
            var t = new ThermalPolicy();
            Assert.IsFalse(t.Read(ThermalLevel.Ciddi, 5f), "tek okuma yetmez");
            Assert.IsTrue(t.Read(ThermalLevel.Ciddi, 5f)); Assert.AreEqual(ThermalLevel.Ciddi, t.Level);
            Assert.AreEqual(30, t.FpsCap(60, 60f)); Assert.AreEqual(60, t.FpsCap(120, 120f)); Assert.AreEqual(0, t.FpsCap(30, 60f), "30 FPS'e sınır uygulanmaz");
            Assert.IsTrue(t.Read(ThermalLevel.Kritik, 5f), "kritik uyarı beklemez"); Assert.AreEqual(30, t.FpsCap(120, 120f));
            float s = 0f; while (t.Level != ThermalLevel.Normal && s < 1000f) { t.Read(ThermalLevel.Normal, 5f); s += 5f; }
            Assert.GreaterOrEqual(s, 3 * 45f, "her basamak için ayrı sakin süre");
            Assert.AreEqual(0, t.FpsCap(60, 60f)); Assert.AreEqual(0f, t.ScaleCut); Assert.AreEqual(0, t.MinDrop);
        }

        [Test]
        public void Isinma_SistemDegerleri()
        {
            Assert.AreEqual(ThermalLevel.Normal, ThermalPolicy.FromAndroidStatus(0)); Assert.AreEqual(ThermalLevel.Isiniyor, ThermalPolicy.FromAndroidStatus(2));
            Assert.AreEqual(ThermalLevel.Ciddi, ThermalPolicy.FromAndroidStatus(3)); Assert.AreEqual(ThermalLevel.Kritik, ThermalPolicy.FromAndroidStatus(5));
            Assert.AreEqual(ThermalLevel.Normal, ThermalPolicy.FromHeadroom(float.NaN)); Assert.AreEqual(ThermalLevel.Ciddi, ThermalPolicy.FromHeadroom(1f));
            Assert.AreEqual(ThermalLevel.Ciddi, ThermalPolicy.FromIos(2)); Assert.AreEqual(ThermalLevel.Kritik, ThermalPolicy.FromIos(3));
        }

        [Test]
        public void Isinma_TahminYalnizAyniKosuldaKarsilastirir()
        {
            var e = new ThermalEstimator();
            for (int i = 0; i < 240; i++) e.Add(15f, 1f, 1);
            Assert.AreEqual(ThermalLevel.Normal, e.Level);
            for (int i = 0; i < 120; i++) e.Add(24f, 1f, 1);
            Assert.AreEqual(ThermalLevel.Ciddi, e.Level, "aynı iş aynı ayarda %60 uzadı");
            e.Clear();
            for (int i = 0; i < 240; i++) e.Add(15f, 1f, 1);
            for (int i = 0; i < 120; i++) e.Add(24f, 1f, 2);
            Assert.AreEqual(ThermalLevel.Normal, e.Level, "kalite değiştiyse eski ortalamayla karşılaştırılmaz");
        }

        // ------------------------------------------------------------ havuz
        sealed class Nesne { public bool etkin, yok; public int sifirlama; }

        static BoundedPool<Nesne> Havuz(int sinir, List<Nesne> hepsi) => new BoundedPool<Nesne>("deneme", sinir,
            () => { var n = new Nesne(); hepsi.Add(n); return n; }, n => n.etkin = true, n => { n.etkin = false; n.sifirlama++; }, n => n.yok = true, n => !n.yok, 10f);

        [Test]
        public void Havuz_SinirAsilmazEnEskiGeriAlinir()
        {
            var hepsi = new List<Nesne>(); var h = Havuz(4, hepsi);
            var ilk = h.Get(); for (int i = 0; i < 3; i++) h.Get();
            var besinci = h.Get();
            Assert.AreSame(ilk, besinci, "sınırda en eski etkin nesne yeniden kullanılır");
            Assert.AreEqual(1, ilk.sifirlama, "yeniden verilmeden önce durumu sıfırlanır"); Assert.IsTrue(ilk.etkin);
            for (int i = 0; i < 100; i++) h.Get();
            Assert.AreEqual(4, h.Created); Assert.AreEqual(4, h.Total); Assert.AreEqual(101, h.Recycled);
        }

        [Test]
        public void Havuz_CiftBirakmaVeYokEdilmisNesne()
        {
            var hepsi = new List<Nesne>(); var h = Havuz(4, hepsi);
            var a = h.Get();
            Assert.IsTrue(h.Release(a)); Assert.IsFalse(h.Release(a), "çift bırakma yok sayılır"); Assert.IsFalse(h.Release(new Nesne()));
            Assert.AreEqual(1, h.IdleCount);
            a.yok = true;   // sahne kapanınca yok edildi
            Assert.AreNotSame(a, h.Get(), "yok edilmiş nesne verilmez");
            Assert.AreEqual(0, h.IdleCount);
        }

        [Test]
        public void Havuz_KullanilmayaniKademeliBirakir()
        {
            var hepsi = new List<Nesne>(); var h = Havuz(32, hepsi);
            var l = new List<Nesne>(); for (int i = 0; i < 32; i++) l.Add(h.Get());
            foreach (var n in l) h.Release(n);
            h.Tick(10f); Assert.AreEqual(32, h.IdleCount, "yoğun dönemin hemen ardından küçülmez");
            h.Tick(10f); Assert.AreEqual(16, h.IdleCount);
            for (int i = 0; i < 10; i++) h.Tick(10f);
            Assert.AreEqual(0, h.IdleCount);
            h.Get(); h.ReleaseAll(); Assert.AreEqual(0, h.ActiveCount); Assert.AreEqual(1, h.IdleCount);
        }

        // ------------------------------------------------------------ harita akışı
        const float Hucre = 256f;
        static StreamingPlanner.Settings Akis(int sinir) => new StreamingPlanner.Settings { cellSize = Hucre, loadRadius = 300f, unloadRadius = 420f, lookAhead = 3f, maxLookAhead = 220f, minDwell = 12f, maxLoaded = sinir };
        static StreamingPlanner.Cell[] Harita()
        {
            var c = new StreamingPlanner.Cell[64];
            for (int i = 0; i < 64; i++) c[i] = new StreamingPlanner.Cell { x = (i % 8) * Hucre, z = (i / 8) * Hucre, hasScene = true };
            return c;
        }

        /// <summary>Yükleme/boşaltmayı yarım saniyelik gecikmeyle uygulayan küçük benzetim.</summary>
        static void Yurut(StreamingPlanner.Cell[] c, StreamingPlanner.Settings s, System.Func<float, float> x, System.Func<float, float> z, float sure, out int enCok, out int islem, out float altiBos, float hazirlik = 0f)
        {
            enCok = 0; islem = 0; altiBos = 0f; int mesgul = -1; float bitis = 0f;
            for (float t = -hazirlik; t < sure; t += 0.25f)
            {
                float tt = t < 0f ? 0f : t;
                float px = x(tt), pz = z(tt), vx = t < 0f ? 0f : (x(tt + 0.25f) - px) / 0.25f, vz = t < 0f ? 0f : (z(tt + 0.25f) - pz) / 0.25f;
                if (mesgul >= 0 && t >= bitis) { c[mesgul].state = c[mesgul].state == StreamingPlanner.Loading ? StreamingPlanner.Loaded : StreamingPlanner.Empty; c[mesgul].since = t; mesgul = -1; }
                var d = StreamingPlanner.Decide(c, c.Length, px, pz, vx, vz, t, s, 1);
                Assert.IsFalse(d.load >= 0 && d.unload >= 0, "aynı anda yükleme ve boşaltma yok");
                if (d.load >= 0) { c[d.load].state = StreamingPlanner.Loading; mesgul = d.load; bitis = t + 0.5f; islem++; }
                else if (d.unload >= 0) { c[d.unload].state = StreamingPlanner.Unloading; mesgul = d.unload; bitis = t + 0.25f; islem++; }
                int n = 0; for (int i = 0; i < c.Length; i++) if (c[i].state != StreamingPlanner.Empty) n++;
                if (n > enCok) enCok = n;
                if (t >= 0f && !d.underReady) altiBos += 0.25f;
            }
        }

        [Test]
        public void Akis_SinirAsilmazVeZeminHazir()
        {
            // 25 m/s araçla haritayı boydan boya geçiş, en çok 12 hücre
            var c = Harita();
            Yurut(c, Akis(12), t => 130f + 25f * t, t => 900f, 70f, out int enCok, out int islem, out float bos, 15f);
            Assert.LessOrEqual(enCok, 12);
            Assert.AreEqual(0f, bos, "oyuncunun altındaki hücre her an yüklü");
            Assert.Greater(islem, 12, "hücreler gerçekten değişti");
        }

        [Test]
        public void Akis_SinirdaGidipGelinceYenidenYuklemez()
        {
            // oyuncu hücre sınırında 60 saniye ileri geri yürür
            var c = Harita(); var s = Akis(0);
            Yurut(c, s, t => 1024f, t => 1024f, 1f, out _, out _, out _, 60f);
            Yurut(c, s, t => 1024f + 6f * (float)System.Math.Sin(t), t => 1024f, 60f, out _, out int islem, out float bos);
            Assert.AreEqual(0, islem); Assert.AreEqual(0f, bos);
        }

        [Test]
        public void Akis_HareketYonuOnceliklidir()
        {
            var c = Harita(); var s = Akis(0); s.loadRadius = 200f;
            int ben = 3 * 8 + 3; c[ben].state = StreamingPlanner.Loaded;   // x 768..1024, z 768..1024
            var ileri = StreamingPlanner.Decide(c, 64, 896f, 896f, 30f, 0f, 100f, s, 1);
            Assert.AreEqual(ben + 1, ileri.load, "doğuya giderken önce doğudaki hücre");
            var geri = StreamingPlanner.Decide(c, 64, 896f, 896f, -30f, 0f, 100f, s, 1);
            Assert.AreEqual(ben - 1, geri.load);
            c[ben].state = StreamingPlanner.Empty;
            Assert.AreEqual(ben, StreamingPlanner.Decide(c, 64, 896f, 896f, 30f, 0f, 100f, s, 1).load, "ayak altındaki hücre her şeyden önce");
        }

        [Test]
        public void Akis_ModaGore()
        {
            var s = Akis(0);
            Assert.Less(StreamingPlanner.ForMode(s, TravelMode.Ucakta, 0f).loadRadius, s.loadRadius);
            Assert.Greater(StreamingPlanner.ForMode(s, TravelMode.Arac, 0f).lookAhead, s.lookAhead);
            Assert.Greater(StreamingPlanner.ForMode(s, TravelMode.Havada, 300f).lookAhead, StreamingPlanner.ForMode(s, TravelMode.Havada, 40f).lookAhead);
        }

        // ------------------------------------------------------------ uzaklık ayrıntısı
        [Test]
        public void KarakterAyrintisi_HisterezisVeDurbun()
        {
            Assert.AreEqual(0, LodPolicy.CharacterLevel(0, 10f, 1f, 22f, 60f, 130f)); Assert.AreEqual(1, LodPolicy.CharacterLevel(0, 23f, 1f, 22f, 60f, 130f));
            Assert.AreEqual(1, LodPolicy.CharacterLevel(1, 21f, 1f, 22f, 60f, 130f), "sınırda gidip gelmez"); Assert.AreEqual(0, LodPolicy.CharacterLevel(1, 18f, 1f, 22f, 60f, 130f));
            Assert.AreEqual(3, LodPolicy.CharacterLevel(0, 160f, 1f, 22f, 60f, 130f)); Assert.AreEqual(0, LodPolicy.CharacterLevel(3, 150f, 8f, 22f, 60f, 130f), "8x dürbünde yakın sayılır");
            Assert.AreEqual(0.5f, LodPolicy.ScopedBias(0.5f, 1f)); Assert.AreEqual(1f, LodPolicy.ScopedBias(0.5f, 8f), 1e-4f); Assert.AreEqual(1.4f, LodPolicy.ScopedBias(1.4f, 8f));
            Assert.AreEqual(4f, LodPolicy.Zoom(60f, 2f * (float)(System.Math.Atan(System.Math.Tan(System.Math.PI / 6) / 4) * 180 / System.Math.PI)), 0.01f);
        }

        // ------------------------------------------------------------ kayıt ve liste
        [Test]
        public void Csv_OlculmeyenDegerYokYazar()
        {
            var sb = new StringBuilder();
            PerfReport.Append(sb, new PerfReport.Row { scene = "A,B", scale = 0.8f, bottleneck = Bottleneck.Gpu });
            var a = sb.ToString().TrimEnd('\n').Split(','); var b = PerfReport.Header.Split(',');
            Assert.AreEqual(b.Length, a.Length, "sütun sayısı başlıkla aynı");
            Assert.AreEqual("yok", a[System.Array.IndexOf(b, "cpu_ms")]); Assert.AreEqual("yok", a[System.Array.IndexOf(b, "gpu_ms")]); Assert.AreEqual("yok", a[System.Array.IndexOf(b, "bos_ram_mb")]);
            Assert.AreEqual("0.80", a[System.Array.IndexOf(b, "olcek")], "ondalık ayırıcı dilden bağımsız"); Assert.AreEqual("GPU", a[System.Array.IndexOf(b, "darbogaz")]);
        }

        sealed class Kayit : IIndexed { public int ListIndex { get; set; } = -1; }

        [Test]
        public void SabitSureliListe()
        {
            var l = new List<Kayit>(); var o = new Kayit[50]; for (int i = 0; i < 50; i++) { o[i] = new Kayit(); l.AddIndexed(o[i]); }
            l.AddIndexed(o[3]); Assert.AreEqual(50, l.Count, "iki kez eklenmez");
            for (int i = 0; i < 50; i += 2) l.RemoveIndexed(o[i]);
            l.RemoveIndexed(o[0]); Assert.AreEqual(25, l.Count);
            for (int i = 0; i < l.Count; i++) Assert.AreEqual(i, ((IIndexed)l[i]).ListIndex);
            for (int i = 1; i < 50; i += 2) Assert.IsTrue(l.Contains(o[i]));
        }
    }
}
