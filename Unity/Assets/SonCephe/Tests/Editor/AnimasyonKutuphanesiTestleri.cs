using System.IO;
using NUnit.Framework;
using SonCephe.Character;
using SonCephe.EditorTools;
using UnityEditor;
using UnityEngine;

namespace SonCephe.Tests
{
    /// <summary>Ortak animasyon kütüphanesi (Quaternius CC0 + CMU mocap): dosya, rapor, hızlar, avatar ve Animator bağlantıları.</summary>
    public class AnimasyonKutuphanesiTestleri
    {
        static readonly string[] Gerekli =
        {
            "Idle", "Walk_F", "Walk_B", "Walk_L", "Walk_R", "Walk_FL", "Walk_FR", "Walk_BL", "Walk_BR", "Run_F", "Sprint_F",
            "Hit_Front", "Hit_Back", "Hit_Left", "Hit_Right",
            "Crouch_Idle", "Crouch_Walk_F",
            "Jump_Start", "Jump_Air", "Jump_Land", "Climb_1m", "Roll",
            "Pistol_Hold", "Pistol_Aim", "Pistol_Aim_Up", "Pistol_Aim_Down", "Pistol_Fire", "Pistol_Reload",
            "Death_Back", "Death_Forward", "Hit_Chest", "Hit_Head", "Get_Up_Prone",
            "Vehicle_Driver", "Vehicle_Passenger", "Seat_Enter", "Seat_Exit", "Revive_Kneel", "Heal_Use", "Pickup",
        };

        [Test]
        public void KutuphaneVeRaporVar()
        {
            Assert.IsTrue(File.Exists(SCAnimLibrary.ModelPath), SCAnimLibrary.ModelPath);
            Assert.IsTrue(File.Exists(SCAnimLibrary.ReportPath), SCAnimLibrary.ReportPath);
            SCAnimLibrary.ClearCache();
            foreach (var n in Gerekli) Assert.IsNotNull(SCAnimLibrary.Find(n), "raporda yok: " + n);
        }

        [Test]
        public void HasarYonuDogruCesidiSecer()
        {
            // yön kaynaktan kurbana doğrudur: önden vurulan karakterde yerel yön geriye bakar
            Assert.AreEqual(SCAnim.HitFront, CharacterAnimatorDriver.HitVariant(Vector3.back));
            Assert.AreEqual(SCAnim.HitBack, CharacterAnimatorDriver.HitVariant(Vector3.forward));
            Assert.AreEqual(SCAnim.HitLeft, CharacterAnimatorDriver.HitVariant(Vector3.right));
            Assert.AreEqual(SCAnim.HitRight, CharacterAnimatorDriver.HitVariant(Vector3.left));
            Assert.AreEqual(SCAnim.HitFront, CharacterAnimatorDriver.HitVariant(Vector3.zero));
        }

        [Test]
        public void YuruyusHizlariMantikli()
        {
            SCAnimLibrary.ClearCache();
            Assert.That(SCAnimLibrary.NaturalVelocity("Walk_F").z, Is.InRange(0.6f, 1.8f));
            Assert.Less(SCAnimLibrary.NaturalVelocity("Walk_B").z, -0.5f);
            Assert.Less(SCAnimLibrary.NaturalVelocity("Walk_L").x, -0.4f);
            Assert.Greater(SCAnimLibrary.NaturalVelocity("Walk_R").x, 0.4f);
            Assert.Greater(SCAnimLibrary.NaturalVelocity("Sprint_F").z, SCAnimLibrary.NaturalVelocity("Run_F").z);
            Assert.Greater(SCAnimLibrary.NaturalVelocity("Run_F").z, SCAnimLibrary.NaturalVelocity("Walk_F").z);
            Assert.IsTrue(SCAnimLibrary.IsLoop("Walk_F"));
            Assert.IsFalse(SCAnimLibrary.IsLoop("Climb_1m"));
        }

        [Test]
        public void KutuphaneHumanoidVeKlipleriIceAktarildi()
        {
            var avatar = SCAvatarTools.LoadAvatar(SCAnimLibrary.ModelPath);
            Assert.IsNotNull(avatar, "avatar yok — Son Cephe/Araçlar/Animasyon Kütüphanesini Kur");
            Assert.IsTrue(avatar.isValid && avatar.isHuman);
            var clips = SCAnimatorBuilder.LoadClips(SCAnimLibrary.ModelPath);
            foreach (var n in Gerekli) Assert.IsTrue(clips.ContainsKey(n), "klip içe aktarılmadı: " + n);
            // klip adı yetmez: hareketli klibin eğrileri gerçekten değişmeli (boş/sabit dışa aktarma yakalanır)
            foreach (var n in new[] { "Walk_F", "Run_F", "Sprint_F", "Climb_1m", "Death_Back" })
            {
                float range = 0f;
                foreach (var b in AnimationUtility.GetCurveBindings(clips[n]))
                {
                    var c = AnimationUtility.GetEditorCurve(clips[n], b);
                    float lo = float.MaxValue, hi = float.MinValue;
                    foreach (var k in c.keys) { lo = Mathf.Min(lo, k.value); hi = Mathf.Max(hi, k.value); }
                    range = Mathf.Max(range, hi - lo);
                }
                Assert.Greater(range, 0.2f, "klip hareketsiz: " + n);
            }
        }

        [Test]
        public void AnimatorKutuphaneDurumlariniIceriyor()
        {
            // denetleyici burada yeniden kurulmaz (test yan etkisiz olmalı): kurulumun ürettiği varlık denetlenir
            var fromLibrary = new System.Collections.Generic.List<string>();
            SCAnimLibrary.MergedHumanClips(fromLibrary);
            Assert.Greater(fromLibrary.Count, 30);
            var c = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(SCAnimatorBuilder.HumanControllerPath);
            Assert.IsNotNull(c);
            bool climb = false, roll = false;
            foreach (var st in c.layers[0].stateMachine.states)
            {
                climb |= st.state.name == "Tirmanma";
                roll |= st.state.name == "Yuvarlanma";
            }
            Assert.IsTrue(climb, "Tirmanma durumu yok");
            Assert.IsTrue(roll, "Yuvarlanma durumu yok");
            foreach (var p in new[] { SCAnim.P_AimPitch, SCAnim.P_ClimbSpeed, SCAnim.P_ReloadSpeed, SCAnim.P_UseType, SCAnim.T_Use, SCAnim.T_Roll })
                Assert.IsTrue(System.Array.Exists(c.parameters, x => x.name == p), "parametre yok: " + p);
        }

        [Test]
        public void AliYanaHareketRaporu()
        {
            Assert.IsTrue(File.Exists(SCAnimLibrary.AliPath), SCAnimLibrary.AliPath);
            SCAnimLibrary.ClearCache();
            foreach (var n in SCAnimatorBuilder.AliClips) { Assert.IsNotNull(SCAnimLibrary.Find(n), "raporda yok: " + n); Assert.IsTrue(SCAnimLibrary.IsLoop(n), n); }
            foreach (var t in new[] { "Walk", "Jog", "Run" })
            {
                float l = SCAnimLibrary.NaturalVelocity("Ali_" + t + "_L").x, r = SCAnimLibrary.NaturalVelocity("Ali_" + t + "_R").x;
                Assert.Less(l, -1f); Assert.Greater(r, 1f);
                Assert.AreEqual(-l, r, 0.01f, "sağ ve sol hızı eşit olmalı: " + t);
            }
        }

        [Test]
        public void AliDenetleyicisiKendiKayitlariniKullanir()
        {
            var c = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(SCAnimatorBuilder.AliControllerPath);
            Assert.IsNotNull(c, "SC_Ali yok — Son Cephe/Araçlar/Animasyon Kütüphanesini Kur");
            Assert.AreEqual(SCAnimatorBuilder.AliControllerPath, SCAnimatorBuilder.ControllerFor(SCAnimatorBuilder.AliModel));
            Assert.AreEqual(SCAnimatorBuilder.HumanControllerPath, SCAnimatorBuilder.ControllerFor("Askim"));
            var tree = System.Array.Find(c.layers[0].stateMachine.states, s => s.state.name == "Ayakta").state.motion as UnityEditor.Animations.BlendTree;
            Assert.IsNotNull(tree);
            Assert.AreEqual(UnityEditor.Animations.BlendTreeType.FreeformDirectional2D, tree.blendType);
            float sol = 0f, sag = 0f;
            var adlar = new System.Collections.Generic.HashSet<string>();
            foreach (var ch in tree.children)
            {
                adlar.Add(ch.motion.name);
                if (ch.motion.name.StartsWith("Ali_") && ch.motion.name.EndsWith("_L")) { Assert.Less(ch.position.x, 0f, ch.motion.name); sol = Mathf.Max(sol, -ch.position.x); }
                if (ch.motion.name.StartsWith("Ali_") && ch.motion.name.EndsWith("_R")) { Assert.Greater(ch.position.x, 0f, ch.motion.name); sag = Mathf.Max(sag, ch.position.x); }
            }
            foreach (var n in SCAnimatorBuilder.AliClips) Assert.IsTrue(adlar.Contains(n), "ağaçta yok: " + n);
            foreach (var n in new[] { "Run_F", "Sprint_F", "Walk_L", "Walk_R" }) Assert.IsFalse(adlar.Contains(n), "ortak klip kalmış: " + n);
            Assert.AreEqual(sol, sag, 0.02f, "yana hızlar eşit olmalı");
        }

        [Test]
        public void AliTirmanmaKayitlari()
        {
            Assert.IsTrue(File.Exists(SCAnimLibrary.AliClimbPath), SCAnimLibrary.AliClimbPath);
            var imp = AssetImporter.GetAtPath(SCAnimLibrary.AliClimbPath) as ModelImporter;
            Assert.IsNotNull(imp);
            Assert.AreEqual(ModelImporterAnimationType.Human, imp.animationType, "rig Humanoid olmalı");
            SCAnimLibrary.ClearCache();
            var c = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(SCAnimatorBuilder.AliControllerPath);
            Assert.IsNotNull(c);
            for (int i = 0; i < SCAnimatorBuilder.AliClimbClips.Length; i++)
            {
                string n = SCAnimatorBuilder.AliClimbClips[i];
                Assert.IsNotNull(SCAnimLibrary.Find(n), "raporda yok: " + n); Assert.IsFalse(SCAnimLibrary.IsLoop(n), n);
                var s = System.Array.Find(c.layers[0].stateMachine.states, x => x.state.name == n).state;
                Assert.IsNotNull(s, "durum yok: " + n); Assert.IsTrue(s.timeParameterActive);
                var clip = s.motion as AnimationClip;
                Assert.IsNotNull(clip); Assert.IsTrue(clip.isHumanMotion, n);
                Assert.AreEqual(AliClimbPath.Get((ClimbKind)i).Last / AliClimbPath.Fps, clip.length, 0.02f, n);
            }
        }

        [TestCase(ClimbKind.Vault, 0.7f, false)] [TestCase(ClimbKind.Vault, 1.2f, false)] [TestCase(ClimbKind.Vault, 1f, true)]
        [TestCase(ClimbKind.Onto, 0.6f, false)] [TestCase(ClimbKind.Onto, 1.6f, false)] [TestCase(ClimbKind.Wall, 1.8f, false)] [TestCase(ClimbKind.Wall, 2.3f, false)]
        public void AliTirmanmaYoluEngeleUyar(ClimbKind kind, float h, bool drop)
        {
            foreach (float basla in new[] { -0.35f, -0.9f })
            {
                float son = kind == ClimbKind.Vault ? 0.75f : 0.42f;
                var p = AliClimbPath.Make(kind, h, basla, son, kind == ClimbKind.Vault ? 0f : h, drop);
                Assert.Greater(p.duration, 0.3f); Assert.Less(p.duration, 2.2f);
                Vector2 a = p.Root(0f), b = p.Root(1f), onceki = a;
                Assert.AreEqual(basla, a.x, 0.001f); Assert.AreEqual(0f, a.y, 0.02f);
                Assert.AreEqual(son, b.x, 0.001f);
                if (!drop) Assert.AreEqual(kind == ClimbKind.Vault ? 0f : h, b.y, 0.02f);
                for (int i = 1; i <= 120; i++)
                {
                    Vector2 k = p.Root(i / 120f);
                    float hiz = (k - onceki).magnitude / (p.duration / 120f);
                    Assert.Less(hiz, 8f, $"{kind} {h} m {basla}: {i}. adımda sıçrama");
                    onceki = k;
                }
            }
        }

        [Test]
        public void TirmanmaModuSirali()
        {
            Assert.AreEqual(5, (int)MoveMode.Climb);
            Assert.Greater(SCAnim.ClimbClipLength, 0.3f);
        }
    }
}
