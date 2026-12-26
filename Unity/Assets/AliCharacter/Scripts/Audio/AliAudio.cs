using UnityEngine;

namespace AliCharacter
{
    /// <summary>
    /// Ali'nin bütün sesleri. Oyun kodu ses bilmez: olaylar dinlenir, hâl değişimleri izlenir. Adımlar ayak kemiklerinden bulunur, bu yüzden her hızda basma anına denk gelir.
    /// </summary>
    public class AliAudio : AliModule
    {
        public AliAudioBank bank; public bool footsteps = true;
        readonly StepDetector m_Steps = new StepDetector(); Transform m_L, m_R; AudioSource m_Reload, m_Wind, m_Under; int m_Action = -1, m_Grab; UpperAction m_Last; float m_Crawl, m_Stroke, m_Run, m_CycleIn = -1f; AliSound m_Cycle; MoveMode m_Mode; Vector3 m_LastPos;

        public override void Init(AliContext c)
        {
            base.Init(c); if (bank != null) AliSfx.Bank = bank; if (c.Animator != null && c.Animator.isHuman) { m_L = c.Animator.GetBoneTransform(HumanBodyBones.LeftFoot); m_R = c.Animator.GetBoneTransform(HumanBodyBones.RightFoot); }
            m_Reload = AliSfx.Source(AliSound.Reload_Rifle, transform); m_Wind = AliSfx.Source(AliSound.Air_Wind, transform); m_Under = AliSfx.Source(AliSound.Underwater, transform); foreach (var a in new[] { m_Reload, m_Wind, m_Under }) a.transform.localPosition = Vector3.up * 1.2f;
            m_LastPos = transform.position; m_Mode = c.S.Mode; m_Action = c.Weapons.ActionId; c.Weapons.Fired += Fired; c.Weapons.DryFired += Dry; c.Motor.Landed += Landed; c.Motor.Jumped += Jumped; c.Health.Damaged += Hurt;
        }
        void OnDestroy() { if (C == null) return; C.Weapons.Fired -= Fired; C.Weapons.DryFired -= Dry; C.Motor.Landed -= Landed; C.Motor.Jumped -= Jumped; C.Health.Damaged -= Hurt; }

        Vector3 Feet => C.Root.position + Vector3.up * 0.05f; Vector3 Chest => C.Root.position + Vector3.up * 1.1f;
        void Fired() { var w = C.Weapons.Current; if (w == null) return; var d = w.definition; AliSfx.Play(d.fireSound, w.Muzzle.position); if (d.cycleSound != AliSound.None && w.Ammo.mag > 0) { m_Cycle = d.cycleSound; m_CycleIn = 0.32f; } }
        void Dry() => AliSfx.Play(AliSound.Dry, Chest);
        void Jumped() => AliSfx.Play(AliSound.Jump, Feet);
        void Landed(LandKind k, float h) { if (k == LandKind.None) { if (h > 0.25f) Step(0.8f); return; } AliSfx.Play(k == LandKind.Light ? AliSound.Land : AliSound.Land_Hard, Feet, k == LandKind.Light ? Mathf.Clamp(h / 1.5f, 0.55f, 1f) : 1f); Step(0.7f); m_Steps.Reset(); }
        void Hurt(float d) { if (d >= 4f) AliSfx.Play(AliSound.Hit_Body, Chest, Mathf.Clamp(d / 40f, 0.5f, 1f)); }

        void Step(float volume)
        {
            float depth = C.Swim.Depth; AliGround g = depth > 0.04f ? AliGround.Water : AliSurface.Of(C.Motor.GroundCollider); AliSfx.Play(AliSoundTable.Step(g), Feet, volume, depth > 0.45f ? 0.85f : 1f);
        }

        public override void OnModeChanged(MoveMode from, MoveMode to)
        {
            m_Steps.Reset(); m_Crawl = m_Stroke = 0f; bool wet = from == MoveMode.Swim || from == MoveMode.Dive, water = to == MoveMode.Swim || to == MoveMode.Dive;
            if (water && !wet) AliSfx.Play(AliSound.Splash, C.Root.position + Vector3.up * C.Swim.Depth, from == MoveMode.Ground || from == MoveMode.Ladder ? 0.4f : 1f); else if (from == MoveMode.Swim && to == MoveMode.Dive) AliSfx.Play(AliSound.Splash, C.Root.position + Vector3.up * C.Swim.Depth, 0.55f, 0.85f); else if (from == MoveMode.Dive && to == MoveMode.Swim) { AliSfx.Play(AliSound.Splash, C.Root.position + Vector3.up * C.Swim.Depth, 0.45f, 1.15f); if (C.T.oxygen.Ratio < 0.6f) AliSfx.Play(AliSound.Breath, Chest, 1.4f); } else if (wet && to == MoveMode.Ground) Step(1f);
            if (to == MoveMode.Parkour) AliSfx.Play(AliSound.Climb, Chest); if (to == MoveMode.Parachute) AliSfx.Play(AliSound.Chute_Open, Chest); if (from == MoveMode.Parachute && to == MoveMode.Ground) AliSfx.Play(AliSound.Land, Feet);
            if (to == MoveMode.Vehicle || from == MoveMode.Vehicle) AliSfx.Play(AliSound.Car_Door, Chest); if (to == MoveMode.Ladder) m_Grab = LadderRules.Grab(C.Ladder.Height);
        }

        void LateUpdate()
        {
            if (C == null) return; float dt = Time.deltaTime; if (dt <= 0f) return; ref AliSnapshot s = ref C.S; Vector3 moved = C.Root.position - m_LastPos; m_LastPos = C.Root.position; float flat = moved.Flat().magnitude; if (flat > 1.5f) flat = 0f;       // ışınlanma adım sayılmaz
            if (m_CycleIn > 0f && (m_CycleIn -= dt) <= 0f && s.Gun) AliSfx.Play(m_Cycle, Chest); Actions(); Loops(dt);
            if (s.Mode == MoveMode.Ladder) { int g = LadderRules.Grab(C.Ladder.Height); if (g != m_Grab) { m_Grab = g; AliSfx.Play(AliSound.Step_Metal, Feet, 0.6f, 1.05f); } return; }
            if (s.Mode == MoveMode.Swim || s.Mode == MoveMode.Dive) { if (!s.Alive || C.Wish == Vector2.zero) return; m_Stroke -= dt * Mathf.Max(0.6f, C.Swim.Rate); if (m_Stroke <= 0f) { m_Stroke = s.Gait == Gait.Sprint ? 0.6f : 0.95f; AliSfx.Play(AliSound.Stroke, Chest, s.Mode == MoveMode.Dive ? 0.5f : 1f, s.Mode == MoveMode.Dive ? 0.75f : 1f); } return; }
            if (!footsteps || s.Mode != MoveMode.Ground || !s.Alive) return;
            if (s.Stance == Stance.Prone || s.Life == LifeState.Knocked) { m_Crawl += flat; if (m_Crawl > 0.62f) { m_Crawl = 0f; AliSfx.Play(AliSound.Crawl, Feet, s.Gait == Gait.Sprint ? 1f : 0.7f); } return; }
            if (m_L == null || m_R == null || flat / dt < 0.5f) { m_Steps.Reset(); return; }
            Vector3 dir = moved.Flat().normalized; if (m_Steps.Tick(Vector3.Dot(m_L.position - m_R.position, dir), dt) != 0) { Step(AliSoundTable.StepVolume(s.Stance, s.Gait)); if (s.Gait == Gait.Sprint && Random.value < 0.35f) AliSfx.Play(AliSound.Gear, Chest, 0.6f); }
            m_Run = s.Gait == Gait.Sprint && s.Stance == Stance.Stand ? m_Run + dt : Mathf.Max(0f, m_Run - dt * 2f); if (m_Run > 9f) { m_Run = 4.5f; AliSfx.Play(AliSound.Breath, Chest + Vector3.up * 0.5f); }
        }

        /// <summary>Üst gövde işlemi başlayınca sesi; şarjör yarıda kesilirse sesi de kesilir.</summary>
        void Actions()
        {
            var w = C.Weapons; ref AliSnapshot s = ref C.S; if (!s.Reloading && m_Reload.isPlaying) m_Reload.Stop(); bool again = s.Action != UpperAction.None && w.ActionId != m_Action, changed = s.Action != m_Last; m_Last = s.Action; m_Action = w.ActionId; if (!(again || changed)) return;
            switch (s.Action)
            {
                case UpperAction.Reload: case UpperAction.ReloadEmpty: var d = w.Current != null ? w.Current.definition : null; var e = d != null && AliSfx.Bank != null ? AliSfx.Bank.Get(d.reloadSound) : null; if (e == null || e.clips.Length == 0) break; m_Reload.clip = e.clips[0]; m_Reload.volume = Mathf.Clamp01(e.volume); m_Reload.pitch = Mathf.Clamp(e.clips[0].length / Mathf.Max(0.2f, w.ActionLength), 0.8f, 1.35f); m_Reload.Play(); break;
                case UpperAction.Equip: AliSfx.Play(AliSound.Draw, Chest); break; case UpperAction.Holster: AliSfx.Play(AliSound.Gear, Chest); break; case UpperAction.Heal: AliSfx.Play(AliSound.Heal, Chest); break; case UpperAction.MeleeSlash: case UpperAction.MeleeStab: case UpperAction.MeleeAttack: AliSfx.Play(AliSound.Knife, Chest); break; case UpperAction.Throw: AliSfx.Play(AliSound.Throw, Chest); break;
            }
        }
        void Loops(float dt)
        {
            MoveMode m = C.S.Mode; bool fall = m == MoveMode.Freefall, chute = m == MoveMode.Parachute; float v = C.Velocity.magnitude; AliSfx.Fade(m_Wind, AliSound.Air_Wind, fall ? Mathf.Clamp(v / 45f, 0.35f, 1.2f) : chute ? 0.4f : m == MoveMode.Air ? Mathf.InverseLerp(9f, 25f, -C.S.VerticalSpeed) : 0f, fall ? Mathf.Lerp(0.9f, 1.3f, v / 60f) : 0.9f, dt, 2f); AliSfx.Fade(m_Under, AliSound.Underwater, m == MoveMode.Dive ? 1f : 0f, 1f, dt, 2.5f);
        }
    }
}
