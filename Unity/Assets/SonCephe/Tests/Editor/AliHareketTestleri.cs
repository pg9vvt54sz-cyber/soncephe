using NUnit.Framework;
using SonCephe.Character;
using SonCephe.EditorTools;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace SonCephe.Tests
{
    /// <summary>Ali'nin akıcı hareketi: gövde yönü hesabı, blend tree'ler, gövde katmanı ve prefab bağlantıları.</summary>
    public class AliHareketTestleri
    {
        [TestCase(0f, 0f)]
        [TestCase(90f, 42f)]
        [TestCase(-90f, -53f)]
        [TestCase(45f, 21f)]
        [TestCase(-135f, -26.5f)]
        [TestCase(180f, 0f)]
        public void GovdeAcisi_GidilenYone(float gidis, float beklenen) => Assert.AreEqual(beklenen, AliMovement.TurnFor(gidis, 53f, 42f), 0.01f);

        [Test]
        public void GovdeAcisi_HicbirYondeSicramaz()
        {
            float once = AliMovement.TurnFor(-180f, 53f, 42f);
            for (int a = -179; a <= 180; a++)
            {
                float t = AliMovement.TurnFor(a, 53f, 42f);
                Assert.Less(Mathf.Abs(t - once), 0.7f, a + "°");
                once = t;
            }
        }

        [Test]
        public void Joystick_OluBolgeSinirindaHizSicramaz()
        {
            Assert.AreEqual(Vector2.zero, AliMovement.DeadZone(new Vector2(0.08f, 0.05f), 0.12f));
            Assert.Less(AliMovement.DeadZone(new Vector2(0f, 0.13f), 0.12f).magnitude, 0.03f);
            Assert.AreEqual(1f, AliMovement.DeadZone(new Vector2(0.6f, 0.8f), 0.12f).magnitude, 1e-4f);
        }

        [Test]
        public void Govde_YanaGiderkenDonerAtesteKarsiyaBakar()
        {
            var go = new GameObject("Ali");
            try
            {
                var a = go.AddComponent<AliMovement>();
                for (int i = 0; i < 30; i++) a.Tick(Vector2.right, false, true, Stance.Stand, 1f / 30f);
                Assert.AreEqual(a.turnRight, a.BodyOffset, 0.5f);
                Assert.AreEqual(1f, a.BodyFollow, 0.01f);
                for (int i = 0; i < 12; i++) a.Tick(Vector2.right, true, true, Stance.Stand, 1f / 30f);
                Assert.AreEqual(0f, a.BodyOffset, 0.5f);
                Assert.AreEqual(1f, a.Combat, 0.01f);
            }
            finally { Object.DestroyImmediate(go); }
        }

        static AnimatorController Ali()
        {
            var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(SCAnimatorBuilder.AliControllerPath);
            Assert.IsNotNull(c, "SC_Ali yok — Son Cephe/Ali/Hareket Sistemini Kur");
            return c;
        }

        static AnimatorState Durum(AnimatorController c, int katman, string ad) => System.Array.Find(c.layers[katman].stateMachine.states, s => s.state.name == ad).state;

        [TestCase("Ayakta")]
        [TestCase("Comelme")]
        [TestCase("Yatma")]
        public void Agac_IkiBoyutluVeDortYonlu(string ad)
        {
            var s = Durum(Ali(), 0, ad);
            Assert.AreEqual(SCAnim.TagLocomotion, s.tag);
            var t = (BlendTree)s.motion;
            Assert.AreEqual(BlendTreeType.FreeformDirectional2D, t.blendType);
            bool orta = false, on = false, arka = false, sol = false, sag = false;
            foreach (var ch in t.children)
            {
                Assert.IsNotNull(ch.motion);
                Vector2 p = ch.position;
                orta |= p.sqrMagnitude < 1e-6f;
                on |= p.y > 0.05f && Mathf.Abs(p.x) < 0.1f * p.y; arka |= p.y < -0.05f && Mathf.Abs(p.x) < -0.1f * p.y;
                sag |= p.x > 0.05f && Mathf.Abs(p.y) < 0.1f * p.x; sol |= p.x < -0.05f && Mathf.Abs(p.y) < -0.1f * p.x;
            }
            Assert.IsTrue(orta && on && arka && sol && sag, $"{ad}: orta {orta} ön {on} arka {arka} sol {sol} sağ {sag}");
        }

        [Test]
        public void Comelme_YanKayitlarDogruYonde()
        {
            // kayıtlar ters adlandırılmış: _L klibi sağa, _R klibi sola adım atar (Tools/Animasyon/ali77/yon.py)
            foreach (var ch in ((BlendTree)Durum(Ali(), 0, "Comelme").motion).children)
            {
                if (ch.motion.name.EndsWith("Crouch_Walk_L")) Assert.Greater(ch.position.x, 0f);
                if (ch.motion.name.EndsWith("Crouch_Walk_R")) Assert.Less(ch.position.x, 0f);
            }
        }

        [Test]
        public void GovdeKatmani_YalnizAlide_YalnizOmurgaVeBas()
        {
            var c = Ali();
            Assert.Greater(c.layers.Length, SCAnim.AliTorsoLayer);
            var m = c.layers[SCAnim.AliTorsoLayer].avatarMask;
            Assert.IsNotNull(m);
            for (int i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++)
            {
                var p = (AvatarMaskBodyPart)i;
                Assert.AreEqual(p == AvatarMaskBodyPart.Body || p == AvatarMaskBodyPart.Head, m.GetHumanoidBodyPartActive(p), p.ToString());
            }
            var ortak = AssetDatabase.LoadAssetAtPath<AnimatorController>(SCAnimatorBuilder.HumanControllerPath);
            Assert.AreEqual(2, ortak.layers.Length, "ortak insan denetleyicisi değişmemeli");
            foreach (var p in ortak.parameters) Assert.AreNotEqual(SCAnim.P_ClimbType, p.name);
        }

        [Test]
        public void Inis_ComelikAliAyagaKalkmaz()
        {
            var c = Ali();
            var ayakta = Durum(c, 0, "Ayakta");
            foreach (string ad in new[] { "Inis", "Canlandirma" })
            {
                var s = Durum(c, 0, ad);
                if (s == null) continue;
                bool comelmeOnce = false;
                foreach (var t in s.transitions)
                {
                    if (t.destinationState != null && t.destinationState.name == "Comelme") comelmeOnce = true;
                    if (t.destinationState != ayakta) continue;
                    Assert.IsTrue(comelmeOnce || System.Array.Exists(t.conditions, k => k.parameter == SCAnim.P_Stance), ad + " → Ayakta duruşa bakmıyor");
                }
            }
        }

        [Test]
        public void Kurulum_BaglantilarTam() => Assert.IsEmpty(SCAliMovementSetup.Validate());

        [Test]
        public void Prefab_AgacHizlariAliye()
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.PlayerPrefabPath("Erkek"));
            Assert.IsNotNull(go);
            var d = go.GetComponent<CharacterAnimatorDriver>();
            float enCok = 0f;
            foreach (var ch in ((BlendTree)Durum(Ali(), 0, "Yatma").motion).children) enCok = Mathf.Max(enCok, ch.position.y);
            Assert.AreEqual(enCok, d.proneMaxTreeSpeed, 0.01f, "sürünme hızı eski kalırsa klip fazla hızlı oynar");
            var esma = AssetDatabase.LoadAssetAtPath<GameObject>(SCPrefabBuilder.PlayerPrefabPath("Askim"));
            if (esma != null) Assert.IsNull(esma.GetComponent<AliMovement>(), "yalnız Ali");
        }
    }
}
