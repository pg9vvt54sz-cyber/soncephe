using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AliCharacter.Tests
{
    /// <summary>Test sahnesinde gerçek oyun kodunu sanal parmaklarla oynatır. Önce Setup All çalışmış olmalıdır.</summary>
    public class AliPlayTests
    {
        const string ScenePath = "Assets/AliCharacter/Scenes/AliTest.unity"; AliContext C; JoystickLogic Stick => C.Input.Stick;

        [UnitySetUp] public IEnumerator Load()
        {
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
#else
            yield return SceneManager.LoadSceneAsync(ScenePath);
#endif
            C = UnityEngine.Object.FindFirstObjectByType<AliCharacterController>().Context; Stick.Radius = 100f; yield return Wait(0.6f);
        }
        static IEnumerator Wait(float s) { float t = 0f; while (t < s) { t += Mathf.Min(Time.deltaTime, 0.05f); yield return null; } }
        static IEnumerator Until(Func<bool> f, float max) { float t = 0f; while (!f() && t < max) { t += Mathf.Min(Time.deltaTime, 0.05f); yield return null; } }
        void Push(float x, float y) { if (!Stick.Held) Stick.Down(7, 300, 300, 300, 300); Stick.Drag(7, 300 + x * 100f, 300 + y * 100f); }
        void Let() => Stick.Up(7);

        [UnityTest] public IEnumerator SekizYondeAyniHizTablosu()
        {
            for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4f; C.Owner.Teleport(new Vector3(-60f, 0.05f, -60f), 0f); Push(Mathf.Sin(a) * 0.95f, Mathf.Cos(a) * 0.95f); yield return Wait(0.7f); float want = C.T.speeds.Ground(C.S.Stance, C.S.Gait, C.S.Armed, C.S.Aiming, C.S.Life, C.Wish.x, C.Wish.y); Assert.AreEqual(want, C.Velocity.Flat().magnitude, 0.35f, "yön " + i); } Let();
        }
        [UnityTest] public IEnumerator SurunurkenDeparKaldirmaz()
        {
            C.Input.Tap(AliButton.Prone); yield return Wait(2f); Assert.AreEqual(Stance.Prone, C.S.Stance); Push(0f, 1.8f); yield return Wait(1f); Assert.AreEqual(Stance.Prone, C.S.Stance); Assert.AreEqual(C.T.speeds.crawlFast, C.S.Speed, 0.25f); Let();
        }
        [UnityTest] public IEnumerator ComelirkenDeparKaldirmaz() { C.Input.Tap(AliButton.Crouch); yield return Wait(0.6f); Push(0f, 1.8f); yield return Wait(0.8f); Assert.AreEqual(Stance.Crouch, C.S.Stance); Let(); }
        [UnityTest] public IEnumerator AtesHareketiKesmez() { Push(0f, 0.95f); yield return Wait(0.6f); int m = C.Weapons.Current.Ammo.mag; C.Input.Press(AliButton.FireRight); yield return Wait(0.6f); Assert.Greater(C.S.Speed, 2f); Assert.Less(C.Weapons.Current.Ammo.mag, m); C.Input.Release(AliButton.FireRight); Let(); }
        [UnityTest] public IEnumerator YururkenSarjorDegisir() { C.Weapons.Current.Ammo.mag = 5; int total = 5 + C.Weapons.Current.Ammo.reserve; Push(0f, 0.95f); yield return Wait(0.4f); C.Input.Tap(AliButton.Reload); yield return Wait(0.5f); Assert.IsTrue(C.S.Reloading); Assert.Greater(C.S.Speed, 2f); yield return Until(() => !C.S.Reloading, 5f); Assert.AreEqual(C.Weapons.Current.Ammo.magSize, C.Weapons.Current.Ammo.mag); Assert.AreEqual(total, C.Weapons.Current.Ammo.mag + C.Weapons.Current.Ammo.reserve); Let(); }
        [UnityTest] public IEnumerator ZiplarVeIner() { float y = C.Root.position.y; C.Input.Tap(AliButton.Jump); yield return Wait(0.25f); Assert.AreEqual(MoveMode.Air, C.S.Mode); Assert.Greater(C.Root.position.y, y + 0.4f); yield return Until(() => C.S.Mode == MoveMode.Ground, 2f); Assert.AreEqual(y, C.Root.position.y, 0.06f); }
        [UnityTest] public IEnumerator EngeliAsar([Values("LowWall", "WindowSill", "Crate", "Rock", "HighWall")] string ad)
        {
            var g = GameObject.Find(ad); var b = g.GetComponent<Collider>().bounds; C.Owner.Teleport(new Vector3(b.center.x, 0.05f, b.min.z - 0.75f), 0f); yield return Wait(0.3f); WeaponClass w = C.S.Weapon; Push(0f, 0.6f); C.Input.Tap(AliButton.Climb); yield return null; yield return null; Assert.AreEqual(MoveMode.Parkour, C.S.Mode, "başlamadı"); Let(); yield return Until(() => C.S.Mode == MoveMode.Ground, 5f); Assert.AreEqual(MoveMode.Ground, C.S.Mode); yield return Wait(1f);
            if (ad == "LowWall" || ad == "WindowSill") Assert.Greater(C.Root.position.z, b.max.z); else Assert.AreEqual(b.max.y, C.Root.position.y, 0.15f); Assert.AreEqual(w, C.S.Weapon, "silah geri gelmedi");
        }
        [UnityTest] public IEnumerator MerdiveneTirmanirVeIner()
        {
            var l = GameObject.Find("TowerLadder").GetComponent<AliLadder>(); WeaponClass w = C.S.Weapon; C.Owner.Teleport(l.At(0.05f, 0.7f), 0f); yield return Wait(0.4f); Assert.AreEqual(l, C.Ladder.Near); C.Input.Tap(AliButton.Climb); yield return Until(() => C.S.Mode == MoveMode.Ladder && !C.Ladder.Entering, 2f); Assert.AreEqual(MoveMode.Ladder, C.S.Mode); Assert.IsFalse(C.S.Armed);
            Push(0f, 0.95f); yield return Wait(1.5f); yield return new WaitForEndOfFrame(); Assert.Less(Vector3.Distance(C.Animator.GetBoneTransform(HumanBodyBones.LeftHand).position, C.Ladder.LeftHand), 0.12f, "sol el basamakta değil"); Assert.Less(Vector3.Distance(C.Animator.GetBoneTransform(HumanBodyBones.RightHand).position, C.Ladder.RightHand), 0.12f, "sağ el basamakta değil");
            yield return Until(() => C.S.Mode == MoveMode.Ground, 12f); Let(); Assert.AreEqual(l.Edge.y, C.Root.position.y, 0.15f); yield return Wait(1.2f); Assert.AreEqual(w, C.S.Weapon, "silah geri gelmedi");
            C.Owner.Teleport(l.At(l.height + 0.05f, -0.7f), 180f); yield return Wait(0.4f); C.Input.Tap(AliButton.Climb); yield return Until(() => C.S.Mode == MoveMode.Ladder && !C.Ladder.Entering, 2f); Assert.AreEqual(MoveMode.Ladder, C.S.Mode, "tepeden tutunamadı"); Push(0f, -0.95f); yield return Until(() => C.S.Mode == MoveMode.Ground, 10f); Let(); Assert.AreEqual(0f, C.Root.position.y, 0.15f);
        }
        [UnityTest] public IEnumerator MerdivendenAtlar()
        {
            var l = GameObject.Find("TowerLadder").GetComponent<AliLadder>(); C.Owner.Teleport(l.At(0.05f, 0.7f), 0f); yield return Wait(0.4f); C.Input.Tap(AliButton.Climb); yield return Until(() => C.S.Mode == MoveMode.Ladder && !C.Ladder.Entering, 2f); Push(0f, 0.95f); yield return Wait(1f); Let(); C.Input.Tap(AliButton.Jump); yield return Until(() => C.S.Mode == MoveMode.Ground, 4f); Assert.AreEqual(MoveMode.Ground, C.S.Mode); Assert.IsTrue(C.Body.enabled); Assert.Less(C.Root.position.z, l.transform.position.z - 0.8f);
        }
        [UnityTest] public IEnumerator SeslerBagliVeAdimCalar()
        {
            Assert.IsNotNull(AliSfx.Bank); for (int i = 1; i < (int)AliSound.Count; i++) Assert.IsNotEmpty(AliSfx.Bank.Get((AliSound)i).clips, ((AliSound)i).ToString()); C.Owner.Teleport(new Vector3(-60f, 0.05f, -60f), 0f); Push(0f, 0.95f); int n = 0; AudioSource[] all = null; for (float t = 0f; t < 2f; t += Mathf.Min(Time.deltaTime, 0.05f)) { yield return null; all = UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None); foreach (var a in all) if (a.isPlaying && a.clip != null && a.clip.name.StartsWith("ad_cimen")) n++; } Assert.Greater(n, 0, "adım sesi çalmadı"); Let();
        }
        [UnityTest] public IEnumerator YuzerDalarCikar()
        {
            C.Owner.Teleport(new Vector3(55f, -2f, 38f), 0f); yield return Until(() => C.S.Mode == MoveMode.Swim, 3f); Assert.AreEqual(MoveMode.Swim, C.S.Mode); Assert.IsFalse(C.S.Armed); yield return Wait(1.5f); Assert.AreEqual(C.T.water.floatDepth, C.Swim.Depth, 0.15f);
            C.Input.Tap(AliButton.Dive); yield return Wait(1f); Assert.AreEqual(MoveMode.Dive, C.S.Mode); C.Input.Press(AliButton.Surface); yield return Until(() => C.S.Mode == MoveMode.Swim, 6f); C.Input.Release(AliButton.Surface); Assert.AreEqual(MoveMode.Swim, C.S.Mode); C.Yaw = 180f; Push(0f, 0.95f); yield return Until(() => C.S.Mode == MoveMode.Ground, 30f); Assert.AreEqual(MoveMode.Ground, C.S.Mode); yield return Wait(1f); Assert.IsTrue(C.S.Armed); Let();
        }
        [UnityTest] public IEnumerator AracaBinerSurerIner()
        {
            var v = AliVehicle.All[0]; C.Owner.Teleport(v.Driver.entries[0].position + Vector3.up * 0.1f, v.transform.eulerAngles.y); yield return Wait(0.5f); C.Input.Tap(AliButton.Vehicle); yield return Until(() => C.S.Mode == MoveMode.Vehicle && !C.Vehicle.Busy, 4f); Assert.IsTrue(C.S.Driver); Vector3 p = v.transform.position; Push(0f, 0.95f); yield return Wait(2f); Assert.Greater(Vector3.Distance(p, v.transform.position), 2f); Assert.Less(C.Root.localPosition.magnitude, 0.001f); Let(); yield return Until(() => v.Body.linearVelocity.magnitude < 1f, 8f); C.Input.Tap(AliButton.Vehicle); yield return Until(() => C.S.Mode == MoveMode.Ground, 4f); Assert.AreEqual(MoveMode.Ground, C.S.Mode); Assert.IsNull(C.Root.parent);
        }
        [UnityTest] public IEnumerator ParasutKendiligindenAcilirVeIner() { C.Parachute.StartFreefall(new Vector3(-60f, 130f, -60f), Vector3.zero); yield return Until(() => C.S.Mode == MoveMode.Parachute, 6f); Assert.AreEqual(MoveMode.Parachute, C.S.Mode); float hp = C.Health.Logic.hp; yield return Until(() => C.S.Mode == MoveMode.Ground, 40f); Assert.AreEqual(MoveMode.Ground, C.S.Mode); Assert.AreEqual(hp, C.Health.Logic.hp); }
        [UnityTest] public IEnumerator YaralanirKalkarOlur()
        {
            C.Health.Damage(150f, HitDirection.Front); yield return Wait(1.2f); Assert.AreEqual(LifeState.Knocked, C.S.Life); C.Input.Tap(AliButton.Jump); Push(0f, 1.8f); yield return Wait(0.6f); Assert.AreEqual(MoveMode.Ground, C.S.Mode); Assert.Less(C.S.Speed, 1.1f); Let(); C.Health.GetRevived(); yield return Wait(2f); Assert.IsTrue(C.S.Able); Assert.IsTrue(C.S.Armed);
            C.Health.Damage(150f, HitDirection.Front); yield return Wait(1f); C.Health.Damage(500f, HitDirection.Front); yield return Wait(0.5f); Assert.AreEqual(LifeState.Dead, C.S.Life); Vector3 p = C.Root.position; Push(0f, 0.95f); yield return Wait(0.6f); Assert.Less((C.Root.position - p).Flat().magnitude, 0.05f); Let(); C.Health.Respawn(new Vector3(0f, 0.05f, -30f), 0f); yield return Wait(1f); Assert.AreEqual(LifeState.Healthy, C.S.Life);
        }
        [UnityTest] public IEnumerator AyakKaymaz()
        {
            C.Weapons.Select(-1); yield return Wait(1f); C.Owner.Teleport(new Vector3(-60f, 0.05f, -60f), 0f); Push(0f, 0.95f); yield return Wait(1.2f); var a = C.Animator; Transform[] f = { a.GetBoneTransform(HumanBodyBones.LeftToes), a.GetBoneTransform(HumanBodyBones.RightToes) }; Vector3[] last = { f[0].position, f[1].position }; float slip = 0f; int n = 0;
            for (float t = 0f; t < 2f; t += Time.deltaTime) { yield return new WaitForEndOfFrame(); int i = f[0].position.y < f[1].position.y ? 0 : 1; if (f[i].position.y - C.Root.position.y < 0.05f && Time.deltaTime > 0f) { slip += (f[i].position - last[i]).Flat().magnitude / Time.deltaTime; n++; } last[0] = f[0].position; last[1] = f[1].position; } if (n > 0) Assert.Less(slip / n, C.S.Speed * 0.45f, "yerdeki ayak kayıyor"); Let();
        }
        [UnityTest] public IEnumerator UygulamaAltaAlininceTakiliKalmaz() { Push(0f, 1.8f); C.Input.Press(AliButton.FireRight); yield return Wait(0.3f); C.Input.CancelAll(); yield return Wait(0.8f); Assert.IsFalse(C.Input.Fire); Assert.AreEqual(Gait.Idle, C.Input.Gait); Assert.Less(C.S.Speed, 0.1f); }
    }
}
