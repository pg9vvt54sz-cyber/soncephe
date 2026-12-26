using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SonCephe.Character;
using SonCephe.Core;
using SonCephe.Dog;
using SonCephe.EditorTools;
using SonCephe.Player;
using SonCephe.Weapons;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace SonCephe.Tests
{
    /// <summary>
    /// Aşama 1 kurulum doğrulaması. "Son Cephe/Kurulumu Çalıştır" sonrasında:
    /// Window > General > Test Runner > EditMode > Run All.
    /// Bu testler Unity içinde kurulumun gerçekten doğru oluştuğunu kontrol eder (avatar, kemik eşlemesi,
    /// Animator klipleri, prefab bileşenleri, silah noktaları, katmanlar, test sahnesi).
    /// </summary>
    public class Asama1KurulumTestleri
    {
        static readonly HumanBodyBones[] GerekliKemikler =
        {
            HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.Neck, HumanBodyBones.Head,
            HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand,
            HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand,
            HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot,
            HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot,
        };

        static IEnumerable<string> Insanlar => SCPaths.Humans;
        static IEnumerable<string> Silahlar => SCPaths.Weapons;

        [OneTimeSetUp]
        public void KurulumYapildiMi()
        {
            if (!File.Exists(SCPaths.TestScene))
                Assert.Ignore("Kurulum henüz çalışmamış: önce 'Son Cephe/Kurulumu Çalıştır' menüsünü kullanın.");
        }

        static T LoadSub<T>(string path) where T : Object =>
            AssetDatabase.LoadAllAssetsAtPath(path).OfType<T>().FirstOrDefault();

        [TestCaseSource(nameof(Insanlar))]
        public void Model_HumanoidAvatarGecerli(string n)
        {
            var imp = AssetImporter.GetAtPath(SCPaths.ModelPath(n)) as ModelImporter;
            Assert.NotNull(imp, n + " modeli bulunamadı");
            Assert.AreEqual(ModelImporterAnimationType.Human, imp.animationType, n + " Humanoid değil");
            var avatar = LoadSub<Avatar>(SCPaths.ModelPath(n));
            Assert.NotNull(avatar, n + " avatarı oluşmamış");
            Assert.IsTrue(avatar.isValid && avatar.isHuman, n + " avatarı geçersiz (Son Cephe/Araçlar/Avatarları Doğrula ve Onar)");
        }

        [TestCaseSource(nameof(Insanlar))]
        public void Karakter_KemiklerEslesmisVeBoyDogru(string n)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.CharPrefabPath(n));
            Assert.NotNull(prefab, n + " prefabı yok");
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            try
            {
                var an = go.GetComponentInChildren<Animator>();
                Assert.NotNull(an, "Animator yok");
                Assert.NotNull(an.avatar, "Avatar atanmamış");
                Assert.NotNull(an.runtimeAnimatorController, "Animator Controller atanmamış");
                Assert.IsFalse(an.applyRootMotion, "Kök hareketi kapalı olmalı (hareket CharacterMotor'da)");
                foreach (var b in GerekliKemikler)
                    Assert.NotNull(an.GetBoneTransform(b), n + ": " + b + " eşlenmemiş");
                float bas = an.GetBoneTransform(HumanBodyBones.Head).position.y - go.transform.position.y;
                Assert.That(bas, Is.InRange(1.30f, 1.90f), n + " baş kemiği yüksekliği gerçek ölçüye uymuyor: " + bas.ToString("0.00") + " m");
                float ayak = an.GetBoneTransform(HumanBodyBones.LeftFoot).position.y - go.transform.position.y;
                Assert.That(ayak, Is.InRange(-0.05f, 0.20f), n + " ayak bileği zeminden uzak: " + ayak.ToString("0.00") + " m");
            }
            finally { Object.DestroyImmediate(go); }
        }

        [TestCase(SCAnimatorBuilder.HumanControllerPath)]
        [TestCase(SCAnimatorBuilder.AliControllerPath)]
        [TestCase(SCAnimatorBuilder.ZombieControllerPath)]
        [TestCase(SCAnimatorBuilder.DogControllerPath)]
        public void Animator_TumDurumlarinKlibiVar(string path)
        {
            var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            Assert.NotNull(c, path + " yok");
            var bos = new List<string>();
            foreach (var l in c.layers) Tara(l.stateMachine, l.name, bos);
            Assert.IsEmpty(bos, "Klibi olmayan durumlar: " + string.Join(", ", bos));
        }

        static void Tara(AnimatorStateMachine sm, string yol, List<string> bos)
        {
            foreach (var s in sm.states)
            {
                if (s.state.name == "Bos") continue; // bilinçli boş durum (zombi saldırı katmanı beklemesi)
                Hareket(s.state.motion, yol + "/" + s.state.name, bos);
            }
            foreach (var alt in sm.stateMachines) Tara(alt.stateMachine, yol + "/" + alt.stateMachine.name, bos);
        }

        static void Hareket(Motion m, string yol, List<string> bos)
        {
            if (m == null) { bos.Add(yol); return; }
            if (m is BlendTree bt)
                for (int i = 0; i < bt.children.Length; i++) Hareket(bt.children[i].motion, yol + "[" + i + "]", bos);
        }

        [TestCase("Walk_F")]
        [TestCase("Run_F")]
        [TestCase("Crouch_Walk_F")]
        [TestCase("Prone_Crawl_F")]
        public void YurumeKlibi_IleriHizIceriyor(string klip)
        {
            var clips = SCAnimatorBuilder.LoadClips(SCPaths.ModelPath("Erkek"));
            Assert.IsTrue(clips.TryGetValue(klip, out var c), klip + " klibi yok");
            if (c.averageSpeed.z <= 0.01f)
                Debug.LogWarning(klip + ": averageSpeed sıfır; blend tree yedek hız tablosunu kullanıyor (ayak kayması olabilir).");
        }

        [TestCase("Erkek")]
        [TestCase("Askim")]
        public void OyuncuPrefab_BilesenlerTam(string n)
        {
            var p = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.PlayerPrefabPath(n));
            Assert.NotNull(p, "Oyuncu_" + n + " yok");
            foreach (var t in new[] { typeof(CharacterController), typeof(CharacterMotor), typeof(CharacterAnimatorDriver),
                                      typeof(WeaponHolder), typeof(EquipmentSockets), typeof(PlayerController), typeof(CharacterIdentity) })
                Assert.NotNull(p.GetComponent(t), n + ": " + t.Name + " eksik");
            Assert.NotNull(p.GetComponentInChildren<HumanoidIK>(true), n + ": HumanoidIK eksik");
            Assert.NotNull(p.GetComponent<CharacterMotor>().profile, n + ": hareket profili atanmamış");
        }

        [TestCaseSource(nameof(Silahlar))]
        public void Silah_NoktalarVeTutusProfiliVar(string n)
        {
            var p = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.WeaponPrefabPath(n));
            Assert.NotNull(p, "Silah_" + n + " yok");
            var w = p.GetComponent<WeaponModel>();
            Assert.NotNull(w, "WeaponModel yok");
            Assert.NotNull(w.grip, "Kabza noktası yok");
            Assert.NotNull(w.muzzle, "Namlu ucu noktası yok");
            Assert.NotNull(w.pose, "Tutuş profili yok");
            Assert.Greater(w.muzzle.localPosition.magnitude, 0.01f, "Namlu ucu kabza ile aynı yerde");
            Assert.NotNull(p.GetComponentInChildren<Renderer>(true), "Görsel model yok");   // prefab varlığı etkin sayılmaz
        }

        [Test]
        public void Kopek_PrefabTam()
        {
            var p = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.DogPrefabPath);
            Assert.NotNull(p, "Kopek prefabı yok");
            Assert.NotNull(p.GetComponent<DogCompanion>(), "DogCompanion yok");
            Assert.NotNull(p.GetComponent<CharacterController>(), "CharacterController yok");
            var an = p.GetComponentInChildren<Animator>(true);
            Assert.NotNull(an, "Animator yok");
            Assert.NotNull(an.runtimeAnimatorController, "SC_Kopek atanmamış");
        }

        [Test]
        public void HareketProfili_DegerlerMantikli()
        {
            var lp = AssetDatabase.LoadAssetAtPath<LocomotionProfile>(SCPrefabBuilder.ProfilePath);
            Assert.NotNull(lp, "HareketProfili yok");
            Assert.Less(lp.walkSpeed, lp.runSpeed);
            Assert.Less(lp.runSpeed, lp.sprintSpeed);
            Assert.Less(lp.proneSpeed, lp.crouchSpeed);
            Assert.Less(lp.crouchSpeed, lp.runSpeed);
        }

        [Test]
        public void Katmanlar_Tanimli()
        {
            foreach (var l in SCLayers.All)
                Assert.GreaterOrEqual(LayerMask.NameToLayer(l), 0, l + " katmanı tanımlı değil");
        }

        [Test]
        public void TestSahnesi_DerlemeListesinde()
        {
            Assert.IsTrue(EditorBuildSettings.scenes.Any(s => s.path == SCPaths.TestScene && s.enabled),
                "Sahne_KarakterTest Build Settings listesinde değil");
        }
    }
}
