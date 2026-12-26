using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

namespace AliCharacter.Tests
{
    /// <summary>Motordan bağımsız kural testleri. Unity Test Runner'da ve Gelistirme/AliTest ile Editor olmadan çalışır.</summary>
    public class AliLogicTests
    {
        const float Tol = 1e-3f;
        static AliSnapshot Snap(Stance st = Stance.Stand, Gait g = Gait.Idle, WeaponClass w = WeaponClass.Unarmed, float x = 0, float y = 0, float v = 0) =>
            new AliSnapshot { Stance = st, Gait = g, Weapon = w, DirX = x, DirY = y, Speed = v, Grounded = true, Mode = MoveMode.Ground };

        // ---------------- joystick
        static JoystickLogic Stick(JoystickKind k = JoystickKind.Floating) => new JoystickLogic { Kind = k, Radius = 100f };

        [Test] public void Joystick_LightPushWalks_FullPushRuns()
        {
            var j = Stick(); j.Down(1, 500, 300, 0, 0);
            j.Drag(1, 500, 330); Assert.AreEqual(Gait.Walk, j.Gait);
            j.Drag(1, 500, 398); Assert.AreEqual(Gait.Run, j.Gait);
            j.Drag(1, 598, 300); Assert.AreEqual(Gait.Run, j.Gait);
        }
        [Test] public void Joystick_DeadZoneGivesNoMovement() { var j = Stick(); j.Down(1, 0, 0, 0, 0); j.Drag(1, 5, 5); Assert.AreEqual(0f, j.Magnitude); Assert.AreEqual(Gait.Idle, j.Gait); }
        [Test] public void Joystick_EveryDirectionIsUnitLength()
        {
            var j = Stick(); j.Down(1, 0, 0, 0, 0);
            for (int a = 0; a < 360; a += 3)
            {
                j.Drag(1, 100f * (float)Math.Sin(a * Math.PI / 180), 100f * (float)Math.Cos(a * Math.PI / 180));
                Assert.AreEqual(1f, Math.Sqrt(j.X * j.X + j.Y * j.Y), Tol); Assert.LessOrEqual(j.Magnitude, 1f);
                double got = Math.Atan2(j.X, j.Y) * 180 / Math.PI; Assert.AreEqual(0, Math.IEEERemainder(got - a, 360), 0.01);
            }
        }
        [Test] public void Joystick_AutoRunLocksOnlyAtNotch()
        {
            var j = Stick(); j.Down(1, 0, 0, 0, 0); j.Drag(1, 0, 60); j.Up(1); Assert.IsFalse(j.AutoRun, "yarım çekiş kilitlememeli");
            j.Down(1, 0, 0, 0, 0); j.Drag(1, 0, 125); j.Up(1); Assert.IsFalse(j.AutoRun, "çentiğe varmadan kilitlememeli");
            j.Down(1, 0, 0, 0, 0); j.Drag(1, 0, 150); Assert.AreEqual(Gait.Sprint, j.Gait); j.Up(1); Assert.IsTrue(j.AutoRun); Assert.AreEqual(1f, j.Y); Assert.AreEqual(Gait.Sprint, j.Gait);
        }
        [Test] public void Joystick_PullDownCancelsAutoRun() { var j = Stick(); j.SetAutoRun(true); j.Down(2, 0, 0, 0, 0); Assert.IsTrue(j.AutoRun, "yalnız dokunmak bozmamalı"); j.Drag(2, 0, -40); Assert.IsFalse(j.AutoRun); j.Up(2); Assert.AreEqual(0f, j.Magnitude); }
        [Test] public void Joystick_SidewaysPullIsNotSprint() { var j = Stick(); j.Down(1, 0, 0, 0, 0); j.Drag(1, 160, 40); Assert.AreEqual(Gait.Run, j.Gait); }
        [Test] public void Joystick_OtherFingersCannotDisturb()
        {
            var j = Stick(); j.Down(7, 0, 0, 0, 0); j.Drag(7, 80, 0);
            Assert.IsFalse(j.Down(8, 900, 900, 0, 0)); Assert.IsFalse(j.Drag(8, -50, 0)); Assert.IsFalse(j.Up(8));
            Assert.IsTrue(j.Held); Assert.AreEqual(1f, j.X, Tol); j.Up(7); Assert.IsFalse(j.Held); Assert.AreEqual(Gait.Idle, j.Gait);
        }
        [Test] public void Joystick_CancelLeavesNothingStuck() { var j = Stick(); j.Down(1, 0, 0, 0, 0); j.Drag(1, 0, 160); j.Cancel(); Assert.IsFalse(j.Held); Assert.IsFalse(j.AutoRun); Assert.AreEqual(0f, j.Y); }
        [Test] public void Joystick_FixedUsesHome_DynamicFollows()
        {
            var f = Stick(JoystickKind.Fixed); f.Down(1, 150, 100, 100, 100); Assert.AreEqual(1f, f.X, Tol); Assert.AreEqual(100f, f.BaseX);
            var d = Stick(JoystickKind.Dynamic); d.Down(1, 0, 0, 0, 0); d.Drag(1, 400, 0); Assert.Greater(d.BaseX, 200f); d.Drag(1, 300, 0); Assert.Greater(d.X, 0f);
            d.Drag(1, 100, 0); Assert.Less(d.X, 0f, "geri çekince yön hemen değişmeli");
        }
        [Test] public void Joystick_ResolutionIndependent()
        {
            foreach (float s in new[] { 1f, 2f, 3.5f }) { var j = Stick(); j.Radius = 100 * s; j.Down(1, 0, 0, 0, 0); j.Drag(1, 30 * s, 40 * s); Assert.AreEqual((0.5f - 0.08f) / 0.92f, j.Magnitude, Tol); }
        }

        // ---------------- hız ve duruş
        [Test] public void Speeds_MatchSpec()
        {
            var t = new AliSpeedTable();
            Assert.AreEqual(6.3f, t.Ground(Stance.Stand, Gait.Sprint, false, false, LifeState.Healthy, 0, 1), Tol); Assert.AreEqual(5.7f, t.Ground(Stance.Stand, Gait.Sprint, true, false, LifeState.Healthy, 0, 1), Tol);
            Assert.AreEqual(4.2f, t.Ground(Stance.Stand, Gait.Run, false, false, LifeState.Healthy, 0, 1), Tol); Assert.AreEqual(1.8f, t.Ground(Stance.Stand, Gait.Walk, false, false, LifeState.Healthy, 0, 1), Tol);
            Assert.AreEqual(2.8f, t.Ground(Stance.Stand, Gait.Run, false, false, LifeState.Healthy, 0, -1), Tol); Assert.AreEqual(1.8f, t.Ground(Stance.Crouch, Gait.Run, false, false, LifeState.Healthy, 0, 1), Tol);
            Assert.AreEqual(0.7f, t.Ground(Stance.Prone, Gait.Run, false, false, LifeState.Healthy, 0, 1), Tol); Assert.AreEqual(1.2f, t.Ground(Stance.Prone, Gait.Sprint, false, false, LifeState.Healthy, 0, 1), Tol);
        }
        [Test] public void Speeds_DiagonalNeverFasterThanStraight()
        {
            var t = new AliSpeedTable();
            foreach (Stance s in Enum.GetValues(typeof(Stance))) foreach (Gait g in Enum.GetValues(typeof(Gait))) foreach (bool a in new[] { false, true })
            {
                float f = t.Ground(s, g, a, false, LifeState.Healthy, 0, 1);
                for (int d = 0; d < 360; d += 5) Assert.LessOrEqual(t.Ground(s, g, a, false, LifeState.Healthy, (float)Math.Sin(d * Math.PI / 180) * 3f, (float)Math.Cos(d * Math.PI / 180) * 3f), f + Tol, $"{s} {g} {d}°");
            }
        }
        [Test] public void SprintNeverChangesStance()
        {
            foreach (Stance s in Enum.GetValues(typeof(Stance))) foreach (Stance room in Enum.GetValues(typeof(Stance)))
                if (s >= room) foreach (AliButton b in new[] { AliButton.Sprint, AliButton.AutoRun, AliButton.FireRight, AliButton.Aim, AliButton.LeanLeft, AliButton.Reload }) Assert.AreEqual(s, AliRules.Press(s, b, room));
        }
        [Test] public void StanceButtonsAndCeiling()
        {
            Assert.AreEqual(Stance.Crouch, AliRules.Press(Stance.Stand, AliButton.Crouch, Stance.Stand)); Assert.AreEqual(Stance.Stand, AliRules.Press(Stance.Crouch, AliButton.Crouch, Stance.Stand));
            Assert.AreEqual(Stance.Crouch, AliRules.Press(Stance.Crouch, AliButton.Crouch, Stance.Crouch), "alçak tavanda ayağa kalkmamalı"); Assert.AreEqual(Stance.Prone, AliRules.Press(Stance.Prone, AliButton.Prone, Stance.Prone));
            Assert.AreEqual(Stance.Crouch, AliRules.Press(Stance.Prone, AliButton.Crouch, Stance.Stand));
        }
        [Test] public void SidewaysInCrouchKeepsCrouchAnimation() { for (int d = 0; d < 360; d += 15) { var s = Snap(Stance.Crouch, Gait.Run, WeaponClass.Rifle, (float)Math.Sin(d), (float)Math.Cos(d), 1.8f); Assert.AreEqual(AliAnim.Loco_Crouch, AliAnimResolver.Loop(s)); } }

        // ---------------- izinler
        [Test] public void KnockedCannotFightJumpOrSprint()
        {
            var s = Snap(w: WeaponClass.Rifle, y: 1, v: 1); s.Life = LifeState.Knocked;
            Assert.IsFalse(AliRules.CanFire(s) || AliRules.CanJump(s) || AliRules.CanSprint(s) || AliRules.CanReload(s) || AliRules.CanAim(s) || AliRules.CanParkour(s) || AliRules.CanLean(s) || AliRules.CanPickUp(s)); Assert.IsTrue(AliRules.CanMove(s));
        }
        [Test] public void DeadCanDoNothing()
        {
            var s = Snap(w: WeaponClass.Rifle, y: 1); s.Life = LifeState.Dead;
            foreach (MoveMode m in Enum.GetValues(typeof(MoveMode))) { s.Mode = m; Assert.IsFalse(AliRules.CanMove(s) || AliRules.CanFire(s) || AliRules.CanJump(s) || AliRules.CanSprint(s) || AliRules.CanHeal(s) || AliRules.CanSwitch(s)); Assert.AreEqual(AliState.Dead, AliRules.Describe(s)); }
        }
        [Test] public void NoWeaponInWaterAirDropOrDriving()
        {
            foreach (MoveMode m in new[] { MoveMode.Swim, MoveMode.Dive, MoveMode.Freefall, MoveMode.Parachute, MoveMode.Plane, MoveMode.Parkour, MoveMode.Ladder }) { var s = Snap(w: WeaponClass.Rifle); s.Mode = m; Assert.IsFalse(AliRules.CanFire(s) || AliRules.CanReload(s) || AliRules.WeaponVisibleInHand(s), m.ToString()); Assert.IsTrue(AliRules.MustStow(m, false)); }
            var v = Snap(w: WeaponClass.Rifle); v.Mode = MoveMode.Vehicle; v.Driver = true; Assert.IsFalse(AliRules.CanFire(v)); v.Driver = false; Assert.IsTrue(AliRules.CanFire(v));
        }
        [Test] public void ReloadAndFireExcludeEachOther() { var s = Snap(w: WeaponClass.Rifle); s.Action = UpperAction.Reload; Assert.IsFalse(AliRules.CanFire(s)); Assert.IsFalse(AliRules.CanReload(s)); Assert.IsTrue(AliRules.CanMove(s)); }

        // ---------------- şarjör
        [Test] public void Reload_AppliesOnceAndConservesAmmo()
        {
            var a = new AmmoState { mag = 7, magSize = 30, reserve = 40 }; var r = new AliReload(); Assert.IsTrue(r.Start(a, 2.1f, 3f, false)); int applied = 0; float t = 0;
            while (r.Running) { if (r.Tick(0.016f)) { applied++; Assert.AreEqual(AliReload.MagInTactical * 2.1f, t + 0.016f, 0.03f); } t += 0.016f; Assert.AreEqual(47, a.mag + a.reserve); }
            Assert.AreEqual(1, applied); Assert.AreEqual(30, a.mag); Assert.AreEqual(17, a.reserve); Assert.AreEqual(2.1f, t, 0.03f);
        }
        [Test] public void Reload_CancelAtAnyMomentIsSafe()
        {
            for (int stop = 0; stop < 200; stop++)
            {
                var a = new AmmoState { mag = 0, magSize = 30, reserve = 45 }; var r = new AliReload(); r.Start(a, 2.1f, 2.9f, false); bool got = false;
                for (int i = 0; i < stop && r.Running; i++) got |= r.Tick(1f / 60f);
                r.Cancel(); Assert.IsFalse(r.Running); Assert.AreEqual(45, a.mag + a.reserve); Assert.AreEqual(got ? 30 : 0, a.mag);
                r.Tick(10f); Assert.AreEqual(got ? 30 : 0, a.mag, "iptalden sonra mermi gelmemeli");
            }
        }
        [Test] public void Reload_RepeatedPressDoesNotDuplicate() { var a = new AmmoState { mag = 1, magSize = 10, reserve = 5 }; var r = new AliReload(); r.Start(a, 1f, 1f, false); r.Tick(0.5f); Assert.IsFalse(r.Start(a, 1f, 1f, false)); while (r.Running) r.Tick(0.05f); Assert.AreEqual(6, a.mag); Assert.AreEqual(0, a.reserve); Assert.IsFalse(r.Start(a, 1f, 1f, false)); }
        [Test] public void Reload_ShotgunShellByShell()
        {
            var a = new AmmoState { mag = 2, magSize = 5, reserve = 9 }; var r = new AliReload(); r.Start(a, 0.6f, 0.6f, true); int n = 0; while (r.Running) if (r.Tick(0.02f)) n++; Assert.AreEqual(3, n); Assert.AreEqual(5, a.mag); Assert.AreEqual(6, a.reserve);
            a = new AmmoState { mag = 0, magSize = 5, reserve = 9 }; r.Start(a, 0.6f, 0.6f, true); r.Tick(0.4f); r.StopAfterShell(); while (r.Running) r.Tick(0.02f); Assert.AreEqual(1, a.mag);
        }
        [Test] public void Ammo_CannotGoNegative() { var a = new AmmoState { mag = 1, reserve = 0 }; Assert.IsTrue(a.TryFire()); Assert.IsFalse(a.TryFire()); Assert.AreEqual(0, a.mag); Assert.AreEqual(0, a.Transfer(10)); }

        // ---------------- merdiven
        [Test] public void Ladder_HandsStayOnRungsAndNeverJump()
        {
            foreach (bool left in new[] { true, false })
            {
                float last = LadderRules.Hand(0f, left, out _); for (float h = 0f; h < 6f; h += 0.002f)
                {
                    float y = LadderRules.Hand(h, left, out float swing); Assert.IsTrue(y >= last - 1e-4f && y - last < 0.03f, "el sıçradı " + h); last = y; Assert.IsTrue(y - h > 0.95f && y - h < 1.42f, "el erişilmez yerde " + (y - h));
                    if (swing == 0f) Assert.AreEqual(Math.Round(y / LadderRules.Rung) * LadderRules.Rung, y, 1e-3, "el basamakta değil");
                }
            }
            for (float h = 0f; h < 3f; h += 0.01f) { LadderRules.Hand(h, true, out float a); LadderRules.Hand(h, false, out float b); Assert.IsTrue(a == 0f || b == 0f, "iki el birden bırakmamalı"); }
        }
        [Test] public void Ladder_SpeedAndPhaseLock()
        {
            var r = new LadderRules(); Assert.AreEqual(0f, r.Speed(0.1f, false)); Assert.AreEqual(r.up, r.Speed(1f, false)); Assert.AreEqual(r.upFast, r.Speed(1f, true)); Assert.AreEqual(-r.down, r.Speed(-1f, false)); Assert.AreEqual(0f, r.Top(1f));
            const float len = 1.2333f; float h = 0.3f, clip = 0f; foreach (float v in new[] { 1.05f, 0f, -1.2f, 1.6f, 0f }) for (int i = 0; i < 120; i++) { h += v / 60f; clip += LadderRules.Rate(v, len, LadderRules.Phase(h), LadderRules.Phase(clip * LadderRules.Cycle), 1f / 60f) / len / 60f; if (i > 60) { float e = LadderRules.Phase(h) - (clip - (float)Math.Floor(clip)); e -= (float)Math.Round(e); Assert.AreEqual(0f, e, 0.03f, "klip evresi kaydı"); } }
        }
        [Test] public void Ladder_Permissions()
        {
            var s = Snap(w: WeaponClass.Rifle); Assert.IsTrue(AliRules.CanLadder(s)); s.Mode = MoveMode.Swim; Assert.IsTrue(AliRules.CanLadder(s)); s.Mode = MoveMode.Vehicle; Assert.IsFalse(AliRules.CanLadder(s)); s.Mode = MoveMode.Ground; s.Life = LifeState.Knocked; Assert.IsFalse(AliRules.CanLadder(s));
            s.Life = LifeState.Healthy; s.Mode = MoveMode.Ladder; Assert.IsFalse(AliRules.CanMove(s)); Assert.IsFalse(AliRules.CanLadder(s)); Assert.AreEqual(AliState.Climbing, AliRules.Describe(s)); Assert.AreEqual(AliAnim.Ladder, AliAnimResolver.Loop(s));
        }

        // ---------------- ses
        [Test] public void Steps_OnePerFootAndNoneWhenStill()
        {
            foreach (int fps in new[] { 30, 60, 120 })
            {
                var d = new StepDetector(); int l = 0, r = 0, last = 0; for (int i = 0; i < fps * 6; i++) { int f = d.Tick(0.6f * (float)Math.Sin(i / (double)fps * 2 * Math.PI / 0.6), 1f / fps); if (f == 0) continue; Assert.AreNotEqual(last, f, "aynı ayak iki kez bastı"); last = f; if (f < 0) l++; else r++; }
                Assert.IsTrue(l >= 9 && l <= 10 && r >= 9 && r <= 10, l + "/" + r); for (int i = 0; i < fps * 2; i++) Assert.AreEqual(0, i > fps / 5 ? d.Tick(0.1f + 0.004f * (float)Math.Sin(i), 1f / fps) : d.Tick(0.1f, 1f / fps) * 0);
            }
        }
        [Test] public void Sounds_TableIsComplete()
        {
            Assert.AreEqual((int)AliSound.Count, AliSoundTable.All.Length); for (int i = 1; i < AliSoundTable.All.Length; i++) { var e = AliSoundTable.All[i]; Assert.IsTrue(e.Files != null && e.Files.Length > 0 && e.Volume > 0f && e.Range > 1f, ((AliSound)i).ToString()); }
            foreach (AliGround g in Enum.GetValues(typeof(AliGround))) Assert.AreEqual("Step_" + g, AliSoundTable.Step(g).ToString()); Assert.IsTrue(AliSoundTable.StepVolume(Stance.Crouch, Gait.Walk) < AliSoundTable.StepVolume(Stance.Stand, Gait.Walk) && AliSoundTable.StepVolume(Stance.Stand, Gait.Walk) < AliSoundTable.StepVolume(Stance.Stand, Gait.Sprint));
        }

        // ---------------- su, düşme, eğilme, can, paraşüt
        [Test] public void Water_NoFlickerAtShore()
        {
            var w = new WaterRules(); bool swim = false; float since = 1f; int changes = 0; var rnd = new Random(3);
            for (int i = 0; i < 3000; i++) { float depth = 1.24f + (float)(rnd.NextDouble() - 0.5) * 0.2f; bool n = w.Swimming(swim, depth, since); since += 0.016f; if (n != swim) { changes++; since = 0; swim = n; } }
            Assert.LessOrEqual(changes, 1); Assert.IsTrue(w.Swimming(false, 1.5f, 1)); Assert.IsFalse(w.Swimming(true, 0.9f, 1)); Assert.AreEqual(1f, w.WadeFactor(0), Tol); Assert.AreEqual(0.55f, w.WadeFactor(5), Tol);
        }
        [Test] public void Oxygen_DamageOnlyWhenEmpty() { var o = new OxygenLogic { capacity = 2f, left = 2f }; float d = 0; for (int i = 0; i < 100; i++) d += o.Tick(true, 0.02f); Assert.AreEqual(0f, d, 0.01f); for (int i = 0; i < 50; i++) d += o.Tick(true, 0.02f); Assert.AreEqual(9f, d, 0.1f); o.Tick(false, 1f); Assert.Greater(o.left, 1f); }
        [Test] public void Fall_DamageGrows() { var f = new FallRules(); Assert.AreEqual(0f, f.Damage(4.9f)); float last = 0; for (float h = 5.5f; h < 17; h += 0.5f) { Assert.Greater(f.Damage(h), last); last = f.Damage(h); } Assert.Greater(f.Damage(17), 500); Assert.AreEqual(LandKind.None, f.Kind(0.3f, 5)); Assert.AreEqual(LandKind.Light, f.Kind(1.2f, 5)); Assert.AreEqual(LandKind.Roll, f.Kind(4.5f, 5)); Assert.AreEqual(LandKind.Hard, f.Kind(4.5f, 1)); }
        [Test] public void Lean_HoldToggleWallAndFrameRate()
        {
            foreach (float dt in new[] { 1f / 30, 1f / 60, 1f / 120 }) { var l = new LeanLogic(); float t = 0; while (l.Value > -1f && t < 1f) { l.Tick(false, false, true, false, true, 1, 1, dt); t += dt; } Assert.AreEqual(0.15f, t, 0.04f); }
            var g = new LeanLogic { Toggle = true }; g.Tick(false, true, false, true, true, 1, 1, 1); g.Tick(false, false, false, false, true, 1, 1, 1); Assert.AreEqual(1f, g.Value); g.Tick(false, true, false, true, true, 1, 1, 1); Assert.AreEqual(0f, g.Value);
            var w = new LeanLogic(); w.Tick(false, false, false, true, true, 1, 0.3f, 1); Assert.AreEqual(0.3f, w.Value, Tol); w.Tick(false, false, false, true, false, 1, 1, 1); Assert.AreEqual(0f, w.Value);
        }
        [Test] public void Health_KnockBleedReviveDeath()
        {
            var h = new HealthLogic(); h.Reset(); h.Damage(70); Assert.AreEqual(LifeState.Injured, h.state); h.Damage(50); Assert.AreEqual(LifeState.Knocked, h.state); h.Damage(500); Assert.AreEqual(LifeState.Knocked, h.state, "düşme anında kısa koruma");
            h.Tick(1f, true); Assert.AreEqual(100f, h.knockHp); Assert.IsTrue(h.Revive()); Assert.AreEqual(20f, h.hp); h.Damage(30); Assert.AreEqual(50f, h.knockHp, "ikinci düşüşte daha az süre"); for (int i = 0; i < 40; i++) h.Tick(1f, false); Assert.AreEqual(LifeState.Dead, h.state); Assert.IsFalse(h.Revive()); h.Heal(50); Assert.AreEqual(LifeState.Dead, h.state);
            h.Reset(); h.Damage(1000); Assert.AreEqual(LifeState.Dead, h.state);
        }
        [Test] public void Parachute_FlareAndAutoOpen() { var p = new ParachuteRules(); Assert.IsTrue(p.ShouldAutoOpen(90)); Assert.IsFalse(p.ShouldAutoOpen(200)); p.Canopy(1, 50, out float d, out _); p.Canopy(1, 0.2f, out float n, out _); Assert.Greater(d, 9); Assert.Less(n, 2.8f); p.Freefall(-1, 1, out float dive, out _); p.Freefall(1, 1, out float gl, out _); Assert.Greater(dive, gl); }
        [Test] public void Parkour_ChoosesByShape()
        {
            var p = new ParkourRules(); Assert.AreEqual(ParkourKind.None, p.Choose(0.3f, 1, 9, 0, false)); Assert.AreEqual(ParkourKind.Vault, p.Choose(1f, 0.3f, 9, 1f, true)); Assert.AreEqual(ParkourKind.ClimbLow, p.Choose(1f, 3f, 9, -1, false)); Assert.AreEqual(ParkourKind.Window, p.Choose(1f, 0.3f, 1.1f, 1f, false));
            Assert.AreEqual(ParkourKind.ClimbOnto, p.Choose(1.8f, 3, 9, -1, false)); Assert.AreEqual(ParkourKind.ClimbWall, p.Choose(2.5f, 3, 9, -1, false)); Assert.AreEqual(ParkourKind.LedgeHang, p.Choose(3f, 3, 9, -1, false)); Assert.AreEqual(ParkourKind.None, p.Choose(4f, 3, 9, -1, false)); Assert.AreEqual(ParkourKind.None, p.Choose(1.5f, 3, 0.5f, -1, false), "üstü kapalı engele çıkılmaz");
        }

        // ---------------- animasyon tablosu
        static string Folder()
        {
            string root = Environment.GetEnvironmentVariable("ALI_ROOT"); return string.IsNullOrEmpty(root) ? "Assets/AliCharacter" : root;
        }
        static Dictionary<string, (float len, float speed, bool loop)> Manifest()
        {
            string t = File.ReadAllText(Path.Combine(Folder(), "Animations/klipler.json")); var d = new Dictionary<string, (float, float, bool)>();
            foreach (Match m in Regex.Matches(t, "\"ad\": \"(\\w+)\".*?\"dongu\": (true|false).*?\"sure\": ([\\d.]+).*?\"hiz\": ([\\d.]+)", RegexOptions.Singleline)) d[m.Groups[1].Value] = (float.Parse(m.Groups[3].Value, System.Globalization.CultureInfo.InvariantCulture), float.Parse(m.Groups[4].Value, System.Globalization.CultureInfo.InvariantCulture), m.Groups[2].Value == "true");
            return d;
        }
        [Test] public void EveryAnimationHasARealClip()
        {
            var m = Manifest(); var missing = AliAnimTable.AllClips().Distinct().Where(c => !m.ContainsKey(c)).ToArray(); Assert.IsEmpty(missing, string.Join(", ", missing));
            foreach (AliAnim a in Enum.GetValues(typeof(AliAnim))) if (a != AliAnim.None) Assert.IsTrue(AliAnimTable.Full.ContainsKey(a), a.ToString());
            foreach (AliUpper a in Enum.GetValues(typeof(AliUpper))) if (a != AliUpper.None) Assert.IsTrue(AliAnimTable.Upper.ContainsKey(a), a.ToString());
            foreach (var k in AliAnimTable.Full) if (k.Value.Loop && !AliAnimTable.Trees.ContainsKey(k.Key)) Assert.IsTrue(m[k.Value.Clip].loop, k.Key + " döngü değil");
            foreach (var t in AliAnimTable.Trees) foreach (var c in t.Value) { Assert.IsTrue(m[c.Clip].loop, c.Clip + " döngü değil"); if (c.Natural) Assert.Greater(m[c.Clip].speed, 0.1f, c.Clip); }
            Assert.IsTrue(m.Values.All(v => v.len > 0.02f));
        }
        [Test] public void EveryStateResolvesToAnAnimation()
        {
            foreach (MoveMode mode in Enum.GetValues(typeof(MoveMode))) foreach (Stance st in Enum.GetValues(typeof(Stance))) foreach (WeaponClass w in Enum.GetValues(typeof(WeaponClass))) foreach (LifeState l in Enum.GetValues(typeof(LifeState))) foreach (UpperAction a in Enum.GetValues(typeof(UpperAction)))
            {
                var s = Snap(st, Gait.Run, w, 0, 1, 2f); s.Mode = mode; s.Life = l; s.Action = a; Assert.IsTrue(AliAnimTable.Full.ContainsKey(AliAnimResolver.Loop(s))); AliUpper u = AliAnimResolver.Upper(s); if (u != AliUpper.None) Assert.IsTrue(AliAnimTable.Upper.ContainsKey(u)); float k = AliAnimResolver.LeftHandWeight(s); Assert.IsTrue(k >= 0 && k <= 1);
            }
        }
        [Test] public void Stride_MatchesSpeedWithoutSliding()
        {
            var m = Manifest(); var t = new AliSpeedTable();
            GaitRing Ring(string p) => new GaitRing(GaitRing.Suffix.Select(s => m[p + "_" + s].speed).ToArray());
            var stand = new GaitMap { walk = Ring("Ali_Walk"), run = Ring("Ali_Run"), sprint = m["Ali_Sprint_F"].speed }; var rifle = new GaitMap { walk = Ring("Ali_Rifle_Walk"), run = Ring("Ali_Rifle_Run"), sprint = m["Ali_Rifle_Sprint_F"].speed };
            var crouch = new GaitMap { walk = Ring("Ali_Crouch_Walk") }; var prone = new GaitMap { walk = Ring("Ali_Prone_Crawl"), sprint = m["Ali_Prone_Crawl_Fast"].speed, sprintPlace = AliAnimTable.FastCrawlPlace };
            foreach (var (g, st) in new[] { (stand, Stance.Stand), (rifle, Stance.Stand), (crouch, Stance.Crouch), (prone, Stance.Prone) }) foreach (Gait gait in new[] { Gait.Walk, Gait.Run, Gait.Sprint }) for (int d = 0; d < 360; d += 15)
            {
                float x = (float)Math.Sin(d * Math.PI / 180), y = (float)Math.Cos(d * Math.PI / 180), v = t.Ground(st, gait, g == rifle, false, LifeState.Healthy, x, y); bool sp = gait == Gait.Sprint;
                g.Sample(v, x, y, sp, out float px, out float py, out float rate); float r = (float)Math.Sqrt(px * px + py * py), natural = sp && g.sprintPlace > 0 && y > 0.7f ? v / rate : r;
                Assert.AreEqual(v, natural * rate, v * 0.06f + 0.02f, $"{st} {gait} {d}° hız {v} oran {rate}"); Assert.AreEqual(0, Math.IEEERemainder(Math.Atan2(px, py) * 180 / Math.PI - d, 360), 0.1);
            }
        }
        [Test] public void TurnPicksDirection() { var s = Snap(); Assert.AreEqual(AliAnim.Turn_L90, AliAnimResolver.Turn(s, -90)); Assert.AreEqual(AliAnim.Turn_R90, AliAnimResolver.Turn(s, 90)); Assert.AreEqual(AliAnim.Turn_R180, AliAnimResolver.Turn(s, 170)); s.Weapon = WeaponClass.Rifle; Assert.AreEqual(AliAnim.Rifle_Turn_L180, AliAnimResolver.Turn(s, -170)); s.Stance = Stance.Crouch; Assert.AreEqual(AliAnim.Crouch_Turn_L90, AliAnimResolver.Turn(s, -80)); s.Stance = Stance.Prone; Assert.AreEqual(AliAnim.None, AliAnimResolver.Turn(s, -80)); }

        /// <summary>Test sahnesindeki engellerin ölçüleri beklenen hareketi seçer (AliTestSceneBuilder ile aynı sayılar).</summary>
        [TestCase(1.0f, 0.4f, 9f, 1.0f, ParkourKind.Vault)] [TestCase(1.1f, 0.2f, 9f, 1.1f, ParkourKind.Vault)] [TestCase(1.0f, 0.4f, 1.25f, 1.0f, ParkourKind.Window)] [TestCase(1.3f, 9f, 9f, -1f, ParkourKind.ClimbLow)]
        [TestCase(1.7f, 9f, 9f, -1f, ParkourKind.ClimbOnto)] [TestCase(2.5f, 0.8f, 9f, 2.5f, ParkourKind.ClimbWall)] [TestCase(3.0f, 9f, 9f, -1f, ParkourKind.LedgeHang)] [TestCase(1.62f, 9f, 9f, -1f, ParkourKind.ClimbOnto)] [TestCase(3.4f, 9f, 9f, -1f, ParkourKind.None)] [TestCase(0.35f, 9f, 9f, -1f, ParkourKind.None)]
        public void TestSahnesiEngelleri(float h, float d, float above, float drop, ParkourKind want) => Assert.AreEqual(want, new ParkourRules().Choose(h, d, above, drop, false));
    }
}
