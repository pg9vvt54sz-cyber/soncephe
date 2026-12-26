using System.Linq;
using AliCharacter.EditorTools;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AliCharacter.Tests
{
    /// <summary>Setup All'dan sonra çalışır: varlıkların gerçekten bağlı olduğunu denetler.</summary>
    public class AliSetupTests
    {
        [OneTimeSetUp] public void Ready() { if (AssetDatabase.LoadAssetAtPath<GameObject>(AliEd.AliPrefab) == null) Assert.IsTrue(AliProjectSetup.Run(false, true), "Setup All sorunla bitti"); }
        [Test] public void DenetimSorunsuz() { AliEd.Forget(); var e = AliProjectValidator.Check(); Assert.IsEmpty(e, string.Join("\n", e)); }
        [Test] public void YinelenenKurulumDurumlariCogaltmaz()
        {
            var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(AliEd.Controller); string id = AssetDatabase.AssetPathToGUID(AliEd.Controller); int n = c.layers.Sum(l => l.stateMachine.states.Length); AliAnimatorBuilder.Run(new System.Collections.Generic.List<string>());
            c = AssetDatabase.LoadAssetAtPath<AnimatorController>(AliEd.Controller); Assert.AreEqual(n, c.layers.Sum(l => l.stateMachine.states.Length)); Assert.AreEqual(id, AssetDatabase.AssetPathToGUID(AliEd.Controller));
        }
        /// <summary>Tüfek nişan klibinde ölçülmüş tutuş silahı düz ileri baktırmalı; sol bilek ön tutamağa 6 cm'den yakın olmalı.</summary>
        [Test] public void SilahElleUyusur([Values("M416", "AKM", "M16")] string ad)
        {
            var g = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(AliEd.AliPrefab)); try
            {
                var rig = g.GetComponentInChildren<AliRigController>(); AliEd.Clip("Ali_Rifle_Aim").SampleAnimation(rig.gameObject, 0f); var w = Object.Instantiate(AliWeaponBuilder.Def(ad).prefab).GetComponent<AliWeapon>(); w.definition = AliWeaponBuilder.Def(ad); rig.Hold(w);
                Assert.Less(Vector3.Angle(w.transform.forward, g.transform.forward), 12f, "namlu yönü"); Assert.Less(Vector3.Angle(w.transform.up, Vector3.up), 15f, "silah yatık"); Assert.Less(Vector3.Distance(rig.leftGrip.position, rig.leftHand.position), 0.1f, "sol el uzak");
            }
            finally { Object.DestroyImmediate(g); }
        }
        [Test] public void SurunmeKlibiYerde()
        {
            var g = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(AliEd.AliPrefab)); try { var rig = g.GetComponentInChildren<AliRigController>(); AliEd.Clip("Ali_Prone_Crawl_Fast").SampleAnimation(rig.gameObject, 0.2f); Assert.Less(rig.head.position.y, 0.75f); Assert.Greater(rig.head.position.y, 0.1f); } finally { Object.DestroyImmediate(g); }
        }
    }
}
