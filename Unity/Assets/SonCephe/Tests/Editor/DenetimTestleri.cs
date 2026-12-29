using System.IO;
using System.Linq;
using NUnit.Framework;
using SonCephe.Combat;
using SonCephe.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SonCephe.Tests
{
    /// <summary>
    /// Derleme öncesi denetimin (SCDenetim) kendisi: bozuk nesneyi yakalıyor, sağlamı geçiriyor mu?
    /// Son iki test projenin içe aktarma ayarlarına ve kurulmuş hâline bakar.
    /// </summary>
    public class DenetimTestleri
    {
        GameObject m_Go;

        [TearDown] public void Temizle() { if (m_Go != null) Object.DestroyImmediate(m_Go); }

        SCDenetim.Sonuc Denetle()
        {
            var r = new SCDenetim.Sonuc();
            SCDenetim.NesneDenetle(r, "deneme.prefab", m_Go);
            return r;
        }

        [Test]
        public void SaglamNesne_Temiz()
        {
            m_Go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            m_Go.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            var r = Denetle();
            Assert.IsTrue(r.Temiz, r.ToString());
        }

        [Test]
        public void MalzemesiEksikYuva_Yakalanir()
        {
            m_Go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            m_Go.GetComponent<Renderer>().sharedMaterials = new Material[] { new Material(Shader.Find("Universal Render Pipeline/Lit")), null };
            var r = Denetle();
            Assert.IsTrue(r.sorun.Any(s => s.Contains("malzeme eksik")), r.ToString());
        }

        [Test]
        public void DenetleyicisizAnimator_Yakalanir()
        {
            m_Go = new GameObject("Karakter", typeof(Animator));
            var r = Denetle();
            Assert.IsTrue(r.sorun.Any(s => s.StartsWith("deneme.prefab → Karakter") && s.Contains("Animator denetleyicisi yok")), r.ToString());
        }

        [Test]
        public void SessizSilah_Yakalanir()
        {
            m_Go = new GameObject("Silahci", typeof(WeaponController));
            var r = Denetle();
            Assert.IsTrue(r.sorun.Any(s => s.Contains("audioSource bağlı değil")), r.ToString());
        }

        /// <summary>
        /// Derleme #3'ün hatası: GetComponent() ?? AddComponent() bileşeni eklemiyordu. Bot kurulumu, hiçbir bileşeni olmayan
        /// nesnede eksiksiz çalışmalı ve tekrarında ikinci kopya eklememelidir.
        /// </summary>
        [Test]
        public void BotKurulumu_BilesenleriEkler_VeYinelemez()
        {
            m_Go = new GameObject("Bot");
            SCPhase5Integration.InstallOnBot(m_Go);
            SCPhase5Integration.InstallOnBot(m_Go);
            Assert.AreEqual(1, m_Go.GetComponents<AudioSource>().Length);
            Assert.AreEqual(1, m_Go.GetComponents<WeaponController>().Length);
            Assert.AreEqual(1, m_Go.GetComponents<AI.BotBrain>().Length);
            Assert.AreSame(m_Go.GetComponent<AudioSource>(), m_Go.GetComponent<WeaponController>().audioSource);
        }

        /// <summary>Derleme #4'ün hatası: PNG'ye çevrilecek dokunun piksel kopyası silinmişti.</summary>
        [TestCase(false)]
        [TestCase(true)]
        public void EfektDokusu_KurulumdaPngOlur_OyundaKopyaTutmaz(bool delik)
        {
            byte[] png = SCDokuYazici.Kodla(CombatEffects.SoftDot(delik, true));
            var geri = new Texture2D(2, 2);
            var oyun = CombatEffects.SoftDot(delik);
            try
            {
                Assert.IsTrue(geri.LoadImage(png));
                Assert.AreEqual(64, geri.width);
                Assert.Greater(geri.GetPixel(32, 32).a, 0.9f, "ortası görünür");
                Assert.Less(geri.GetPixel(0, 0).a, 0.05f, "köşesi saydam");
                Assert.IsFalse(oyun.isReadable, "oyunda CPU kopyası kalmamalı");
            }
            finally { Object.DestroyImmediate(geri); Object.DestroyImmediate(oyun); }
        }

        [Test]
        public void OkunamayanDoku_AnlasilirHataVerir_VeSilinir()
        {
            var t = CombatEffects.SoftDot(false);
            var e = Assert.Throws<System.InvalidOperationException>(() => SCDokuYazici.Kodla(t));
            StringAssert.Contains("SC_YumusakNokta", e.Message);
            Assert.IsTrue(t == null, "geçici doku hata olsa da silinir");
        }

        [Test]
        public void EfektMalzemeleri_DokuluKurulur()
        {
            SCCombatSetup.BuildEffectMaterials(out var iz, out var parcacik, out var delik);
            foreach (var m in new[] { iz, parcacik, delik })
            {
                Assert.IsNotNull(m);
                Assert.IsNotNull(m.GetTexture("_BaseMap"), m.name);
                Assert.IsFalse(m.GetTexture("_BaseMap").isReadable, m.name);
            }
        }

        /// <summary>Prefab örneğine kodla yazılan bağlantı, sahne kaydedilip yeniden açılınca yerinde kalmalıdır.</summary>
        [Test]
        public void PrefabOrnegindekiBaglanti_SahneKaydindaKaybolmaz()
        {
            const string prefabYolu = "Assets/_SCDeneme.prefab", sahneYolu = "Assets/_SCDeneme.unity";
            string acik = EditorSceneManager.GetActiveScene().path;
            if (EditorSceneManager.GetActiveScene().isDirty) Assert.Ignore("Açık sahnede kaydedilmemiş değişiklik var.");
            try
            {
                var kok = new GameObject("Kopek", typeof(AudioSource));
                var prefab = PrefabUtility.SaveAsPrefabAsset(kok, prefabYolu);
                Object.DestroyImmediate(kok);
                var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                ((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<AudioSource>().maxDistance = 37f;
                SCSahneKayit.Kaydet(sahne, sahneYolu);
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                sahne = EditorSceneManager.OpenScene(sahneYolu, OpenSceneMode.Single);
                Assert.AreEqual(37f, sahne.GetRootGameObjects()[0].GetComponent<AudioSource>().maxDistance);
            }
            finally
            {
                if (string.IsNullOrEmpty(acik)) EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                else EditorSceneManager.OpenScene(acik, OpenSceneMode.Single);
                AssetDatabase.DeleteAsset(sahneYolu);
                AssetDatabase.DeleteAsset(prefabYolu);
            }
        }

        /// <summary>Uçak modeli malzemesiz içe aktarılır; sahneye konurken gövde, parça ve enkaz malzemeleri atanmalıdır.</summary>
        [Test]
        public void NakliyeUcagi_MalzemeleriyleKurulur()
        {
            m_Go = new GameObject("NakliyeUcagi");
            var ucak = m_Go.AddComponent<Drop.DropPlane>();
            Assert.IsTrue(SCDropSetup.ConfigurePlaneModel(ucak));
            var r = Denetle();
            Assert.IsTrue(r.Temiz, r.ToString());
        }

        [Test]
        public void ButunDokular_IkiBoyutlu_VeNormallerDogruTurde()
        {
            foreach (var g in AssetDatabase.FindAssets("t:Texture2D t:Cubemap", new[] { SCPaths.Root }))
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                if (!(AssetImporter.GetAtPath(p) is TextureImporter ti)) continue;
                Assert.AreEqual(TextureImporterShape.Texture2D, ti.textureShape, p);
                Assert.AreEqual(Path.GetFileNameWithoutExtension(p).EndsWith("_Normal"), ti.textureType == TextureImporterType.NormalMap, p);
            }
        }

        [Test]
        public void KurulmusProje_DenetimdenGecer()
        {
            if (!File.Exists(SCPaths.TestScene)) Assert.Ignore("Kurulum henüz çalışmamış: önce 'Son Cephe/Kurulumu Çalıştır' menüsünü kullanın.");
            var r = SCDenetim.Calistir();
            Assert.IsTrue(r.Temiz, r.ToString());
        }
    }
}
