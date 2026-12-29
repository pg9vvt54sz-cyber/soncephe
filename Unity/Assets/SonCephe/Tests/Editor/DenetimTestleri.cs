using System.IO;
using System.Linq;
using NUnit.Framework;
using SonCephe.Combat;
using SonCephe.EditorTools;
using UnityEditor;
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
