using System;
using UnityEngine;

namespace AliCharacter
{
    /// <summary>
    /// Silahlar: çekme, takma, ateş, nişan, şarjör, bıçak, bomba. Üst gövde işlemi (Action) aynı anda tektir ve yürümeyi durdurmaz.
    /// Yüzme, tırmanma, paraşüt ve sürücülükte silah sırta gider; bitince aynı silah kendiliğinden ele döner.
    /// </summary>
    public class AliWeaponController : AliModule
    {
        public const int Long1 = 0, Long2 = 1, Side = 2, Melee = 3, Grenade = 4;
        public AliWeaponDefinition[] startWeapons = new AliWeaponDefinition[0]; public AliWeaponDefinition startGrenade; public int grenades = 3, medkits = 3;
        [Header("Efekt (havuzdan)")] public GameObject tracerPrefab, impactPrefab, grenadePrefab, blastPrefab; public ParticleSystem muzzleFlash;
        public readonly AliWeapon[] Slots = new AliWeapon[5];
        public AliWeapon Current => m_Index >= 0 ? Slots[m_Index] : null;
        public int Index => m_Index;
        public int BagLevel { get; set; }
        public int ActionId { get; private set; }
        public float ActionLength { get; private set; } = 1f;
        public float ActionProgress => C.S.Reloading ? m_Reload.Progress : Mathf.Clamp01(m_ActionTime / ActionLength);
        /// <summary>Son atıştan sonra silahın omuzda kaldığı süre.</summary>
        public float FireHold { get; private set; }
        public bool MagazineInHand => m_Reload.MagInHand;
        public Vector3 AimPoint { get; private set; }
        public bool ScopeRequested { get; private set; }
        public float Zoom => Current != null ? AliScope.Zoom(Current.Scope) : 1f;
        public float CurrentSpread { get; private set; }
        public event Action Fired, DryFired, Changed; public event Action<IAliDamageable> Hit;

        readonly AliReload m_Reload = new AliReload(); int m_Index = -1, m_Next = -2; float m_ActionTime, m_EventAt, m_Cool; Action m_Event; bool m_Stowed, m_AimWanted, m_HandHidden, m_ShotWaits; static readonly Collider[] s_Hits = new Collider[24];

        public override void Init(AliContext c)
        {
            base.Init(c); foreach (var d in startWeapons) if (d != null) Give(d, false); if (startGrenade != null) Give(startGrenade, false);
            for (int i = 0; i < Slots.Length; i++) if (Slots[i] != null && i != Melee && i != Grenade) { Attach(i); break; }
        }

        // ---------------- envanter ----------------
        static int SlotFor(WeaponClass k) => k == WeaponClass.Pistol ? Side : k == WeaponClass.Melee ? Melee : k == WeaponClass.Throwable ? Grenade : Long1;
        /// <summary>Silahı envantere koyar. Yer doluysa eldeki (uzunlarda) ya da aynı türdeki silah döner, çağıran yere bırakır.</summary>
        public AliWeaponDefinition Give(AliWeaponDefinition d, bool equip)
        {
            if (d == null || d.prefab == null) { Debug.LogError("Silah tanımında prefab yok.", this); return null; }
            int s = SlotFor(d.weaponClass); if (s == Long1 && Slots[Long1] != null) s = Slots[Long2] == null ? Long2 : m_Index == Long2 ? Long2 : Long1; AliWeaponDefinition old = null;
            if (Slots[s] != null) { if (s == Grenade) { grenades++; Changed?.Invoke(); return null; } old = Slots[s].definition; if (m_Index == s) { if (C.Rig != null) C.Rig.Hold(null); m_Index = -1; C.S.Weapon = WeaponClass.Unarmed; Stop(); } Destroy(Slots[s].gameObject); Slots[s] = null; }
            var w = Instantiate(d.prefab).GetComponent<AliWeapon>(); w.definition = d; w.Setup(); AliLayers.SetRecursive(w.gameObject, LayerMask.NameToLayer(AliLayers.Character)); Slots[s] = w; Stow(s); if (equip) { if (C.S.Action == UpperAction.None) Select(s); else m_Next = s; } Changed?.Invoke(); return old;
        }
        public void AddAmmo(int n) { var w = Current ?? Slots[Long1] ?? Slots[Long2] ?? Slots[Side]; if (w == null) return; w.Ammo.reserve += n; Changed?.Invoke(); }
        public bool MountScope(AliScopeType t) { var w = Current != null && Current.definition.canMountScope ? Current : Slots[Long1] ?? Slots[Long2]; if (w == null || !w.definition.canMountScope) return false; w.Mount(t); Changed?.Invoke(); return true; }

        void Stow(int i)
        {
            var w = Slots[i]; if (w == null) return; if (C.Rig == null) { w.gameObject.SetActive(false); return; } bool hide = w.definition.stow == AliStowSlot.Hidden; w.gameObject.SetActive(!hide); w.ShowBody(true);
            AliRigController.Stow(w, w.definition.stow == AliStowSlot.Hip ? C.Rig.hip : i == Long2 ? C.Rig.backB : C.Rig.backA);
        }
        void Attach(int i) { m_Index = i; C.S.Weapon = Slots[i].definition.weaponClass; ToHand(Slots[i]); Changed?.Invoke(); }
        void ToHand(AliWeapon w) { if (w == null) return; w.gameObject.SetActive(true); if (C.Rig != null) C.Rig.Hold(w); }
        void HideHand(bool on)
        {
            if (on == m_HandHidden) return; m_HandHidden = on; if (m_Index < 0 || Current == null) return; if (on) { if (C.Rig != null) C.Rig.Hold(null); Stow(m_Index); } else ToHand(Current);
        }

        // ---------------- üst gövde işlemi ----------------
        /// <summary>Tek seferlik üst gövde hareketi. eventAt oranında olay bir kez çalışır; önce kesilirse hiç çalışmaz.</summary>
        public bool Begin(UpperAction a, float length, float eventAt, Action ev, bool freeHands = false)
        {
            if (C.S.Action != UpperAction.None) return false; C.S.Action = a; ActionLength = Mathf.Max(0.05f, length); m_ActionTime = 0f; m_EventAt = eventAt; m_Event = ev; ActionId++; if (freeHands) HideHand(true); return true;
        }
        /// <summary>Yarıda keser; mermi ve eşya kaybolmaz.</summary>
        public void Stop()
        {
            m_Reload.Cancel(); m_Event = null; C.S.Action = UpperAction.None; m_ActionTime = 0f; m_ShotWaits = false; if (m_HandHidden) HideHand(false);
        }

        public void Select(int i)
        {
            if (i == m_Index || (i >= 0 && Slots[i] == null) || !AliRules.CanSwitch(C.S) || m_Stowed) return; Stop(); m_AimWanted = false; ScopeRequested = false;
            if (m_Index >= 0) { m_Next = i; int from = m_Index; Begin(UpperAction.Holster, Current.definition.holsterTime, 0.7f, () => { if (C.Rig != null) C.Rig.Hold(null); Stow(from); }); }
            else Draw(i);
        }
        void Draw(int i) { if (i < 0 || Slots[i] == null) return; m_Index = i; C.S.Weapon = Slots[i].definition.weaponClass; Begin(UpperAction.Equip, Slots[i].definition.equipTime, 0.35f, () => ToHand(Slots[i])); Changed?.Invoke(); }
        public void Cycle() { for (int k = 1; k <= 5; k++) { int i = (Mathf.Max(-1, m_Index) + k) % 5; if (i != Grenade && Slots[i] != null) { Select(i); return; } } }

        public override void OnModeChanged(MoveMode from, MoveMode to) => Refresh();
        public void Refresh()
        {
            bool must = AliRules.MustStow(C.S.Mode, C.S.Driver) || !C.S.Able || C.S.Reviving; if (must == m_Stowed) return;
            if (must) { Stop(); if (m_Next >= 0) { if (m_Index >= 0) Stow(m_Index); m_Index = m_Next; } m_Next = -2; m_Stowed = true; if (C.Rig != null) C.Rig.Hold(null); if (m_Index >= 0) Stow(m_Index); C.S.Weapon = WeaponClass.Unarmed; C.S.Firing = C.S.Aiming = false; m_AimWanted = ScopeRequested = false; FireHold = 0f; }
            else { m_Stowed = false; if (m_Index >= 0) Draw(m_Index); }
        }

        // ---------------- her kare ----------------
        public void Tick(float dt)
        {
            Refresh(); m_Cool -= dt; FireHold -= dt; UpdateAimPoint(); RunAction(dt); var i = C.Input; if (i == null || m_Stowed) { C.S.Firing = false; return; }
            ref AliSnapshot s = ref C.S;
            if (i.Down(AliButton.SwitchWeapon)) Cycle(); if (i.Down(AliButton.Holster)) Select(m_Index >= 0 ? -1 : Slots[Long1] != null ? Long1 : Slots[Long2] != null ? Long2 : Side);
            if (i.Down(AliButton.Reload)) TryReload(); if (i.Down(AliButton.Heal)) TryHeal(); if (i.Down(AliButton.Throw)) TryThrow(); if (i.Down(AliButton.Melee) || (s.Weapon == WeaponClass.Melee && i.FireDown)) TryMelee();
            Aim(i); Fire(i, dt);
        }

        void RunAction(float dt)
        {
            if (C.S.Action == UpperAction.None) return; if (C.S.Reloading) { float before = m_Reload.Progress; if (m_Reload.Tick(dt)) Changed?.Invoke(); if (!m_Reload.Running) C.S.Action = UpperAction.None; else if (m_Reload.Progress < before) ActionId++; return; }
            if (C.S.Action == UpperAction.Heal && C.Input != null && (C.Input.FireDown || C.Input.Down(AliButton.Aim) || C.Input.Down(AliButton.Jump) || C.S.Gait == Gait.Sprint)) { Stop(); return; }
            m_ActionTime += dt; if (m_Event != null && m_ActionTime >= ActionLength * m_EventAt) { var e = m_Event; m_Event = null; e(); }
            if (m_ActionTime < ActionLength) return; UpperAction a = C.S.Action; C.S.Action = UpperAction.None; HideHand(false);
            if (a == UpperAction.Holster) { int n = m_Next; m_Next = -2; m_Index = -1; C.S.Weapon = WeaponClass.Unarmed; Changed?.Invoke(); if (n >= 0) Draw(n); } else if (m_Next >= 0) { int n = m_Next; m_Next = -2; Select(n); }
        }

        public bool TryReload()
        {
            var w = Current; if (w == null || !AliRules.CanReload(C.S)) return false; var d = w.definition; if (!m_Reload.Start(w.Ammo, d.reloadTime, d.reloadEmptyTime, d.perShell)) return false;
            C.S.Action = m_Reload.Empty && !d.perShell ? UpperAction.ReloadEmpty : UpperAction.Reload; ActionLength = m_Reload.Duration; ActionId++; ScopeRequested = false; return true;
        }
        void TryHeal() { if (C.S.Action == UpperAction.Heal) { Stop(); return; } if (medkits <= 0 || !AliRules.CanHeal(C.S) || C.Health.Logic.hp >= C.Health.Logic.max) return; Begin(UpperAction.Heal, C.T.healTime, 0.96f, () => { medkits--; C.Health.Heal(C.T.healAmount); Changed?.Invoke(); }, true); }

        void TryMelee()
        {
            var k = Slots[Melee]; if (k == null || C.S.Action != UpperAction.None || !C.S.Able || C.S.Stance == Stance.Prone || C.S.Mode != MoveMode.Ground) return; bool stab = C.S.Speed > 3f; m_Combo = !stab && !m_Combo; // yürürken/dururken arka arkaya iki ayrı vuruş, koşarken saplama
            Begin(stab ? UpperAction.MeleeStab : m_Combo ? UpperAction.MeleeSlash : UpperAction.MeleeAttack, 0.75f, 0.42f, () =>
            {
                var d = k.definition; Vector3 o = C.Root.position + Vector3.up * (C.S.Stance == Stance.Crouch ? 0.95f : 1.3f); int n = Physics.OverlapSphereNonAlloc(o + C.YawRotation * Vector3.forward * (d.meleeRange * 0.6f), d.meleeRange * 0.5f, s_Hits, AliLayers.Shoot, QueryTriggerInteraction.Ignore); IAliDamageable one = null; Collider at = null;
                for (int i = 0; i < n && one == null; i++) if (!s_Hits[i].transform.IsChildOf(C.Root)) { one = s_Hits[i].GetComponentInParent<IAliDamageable>(); at = s_Hits[i]; }
                if (one != null) { Vector3 p = at.bounds.ClosestPoint(o); one.TakeHit(new AliHit { Damage = d.damage, Point = p, Normal = (o - p).normalized, Direction = (p - o).normalized, Source = gameObject }); AliSfx.Play(one is AliHealth || one is AliRevivable ? AliSound.Hit_Body : AliSoundTable.Impact(AliSurface.Of(at)), p); Hit?.Invoke(one); }
            }, m_Index != Melee);
            if (m_Index != Melee) { m_KnifeOut = true; ToHand(k); }
        }
        bool m_KnifeOut, m_Combo;
        void LateUpdate() { if (C == null) return; if (m_KnifeOut && C.S.Action != UpperAction.MeleeSlash && C.S.Action != UpperAction.MeleeStab && C.S.Action != UpperAction.MeleeAttack) { m_KnifeOut = false; Stow(Melee); if (m_Index < 0 && C.Rig != null) C.Rig.Hold(null); } if (Current != null && !m_HandHidden) Current.ShowBody(!(C.Camera != null && C.Camera.Scoped && AliScope.FullScreen(Current.Scope))); }

        void TryThrow()
        {
            if (grenades <= 0 || Slots[Grenade] == null || grenadePrefab == null || C.S.Action != UpperAction.None || !C.S.Able || C.S.Stance == Stance.Prone || !(C.S.Mode == MoveMode.Ground || C.S.Mode == MoveMode.Air)) return; var d = Slots[Grenade].definition;
            Begin(UpperAction.Throw, 1.15f, 0.48f, () =>
            {
                grenades--; Changed?.Invoke(); Vector3 from = C.Rig != null && C.Rig.rightHand != null ? C.Rig.rightHand.position : C.Root.position + Vector3.up * 1.6f; Vector3 dir = (Quaternion.Euler(C.Pitch - 12f, C.Yaw, 0f) * Vector3.forward);
                var g = AliPool.Get(grenadePrefab, from + dir * 0.25f, UnityEngine.Random.rotation).GetComponent<AliThrowable>(); g.Launch(dir * d.throwSpeed + C.Velocity * 0.5f, d, gameObject, blastPrefab, C.Body);
            }, true);
        }

        void Aim(AliInputHub i)
        {
            ref AliSnapshot s = ref C.S; bool gun = s.Gun;
            if (C.T.aimToggle) { if (i.Down(AliButton.Aim)) { m_AimWanted = !m_AimWanted; ScopeRequested = false; } } else m_AimWanted = i.Held(AliButton.Aim) || ScopeRequested;
            if (i.Down(AliButton.Scope) && gun) { ScopeRequested = !ScopeRequested; m_AimWanted = ScopeRequested; }
            if (!gun || s.Gait == Gait.Sprint && !i.Fire && C.WishGait == Gait.Sprint && !i.Down(AliButton.Aim) && !i.Down(AliButton.Scope)) { m_AimWanted = false; ScopeRequested = false; }
            s.Aiming = m_AimWanted && AliRules.CanAim(s); if (!m_AimWanted) ScopeRequested = false;
        }

        void Fire(AliInputHub i, float dt)
        {
            ref AliSnapshot s = ref C.S; var w = Current; CurrentSpread = 0f; if (w == null || !s.Gun) { s.Firing = false; m_ShotWaits = false; return; } var d = w.definition;
            CurrentSpread = Mathf.Lerp(d.hipSpread, d.aimSpread, C.Anim.AimBlend * (s.Aiming ? 1f : 0f)) + d.moveSpread * Mathf.InverseLerp(0.3f, 5f, s.Speed) * (s.Aiming ? 0.6f : 1f) + (s.Mode == MoveMode.Air ? 2.5f : 0f); if (s.Stance != Stance.Stand) CurrentSpread *= 0.8f;
            if (i.FireDown) { m_ShotWaits = true; if (s.Reloading && d.perShell && w.Ammo.mag > 0) m_Reload.StopAfterShell(); } bool want = (d.automatic && i.Fire) || m_ShotWaits; if (!i.Fire && s.Action != UpperAction.None) m_ShotWaits = false;
            s.Firing = i.Fire && AliRules.CanFire(s) && w.Ammo.mag > 0;
            if (!want || !AliRules.CanFire(s)) return; if (w.Ammo.mag <= 0) { bool press = m_ShotWaits; m_ShotWaits = false; if (!TryReload() && press) DryFired?.Invoke(); return; }
            s.Firing = true; FireHold = 0.45f; int guard = 3; while (m_Cool <= 0f && want && guard-- > 0 && w.Ammo.TryFire()) { m_Cool = Mathf.Max(m_Cool, -dt) + 60f / Mathf.Max(1f, d.roundsPerMinute); m_ShotWaits = false; Shoot(w); want = d.automatic && i.Fire; }
        }

        void UpdateAimPoint()
        {
            Transform cam = C.Camera != null ? C.Camera.transform : null; Vector3 dir = C.AimDirection, o = cam != null ? cam.position : C.Root.position + Vector3.up * 1.5f; float skip = cam != null ? Mathf.Max(0f, Vector3.Dot(C.Root.position + Vector3.up * 1.2f - o, dir)) + 0.35f : 0.4f; o += dir * skip;
            AimPoint = Physics.Raycast(o, dir, out RaycastHit h, 600f, AliLayers.Shoot, QueryTriggerInteraction.Ignore) && (C.Vehicle.Seat == null || !h.transform.IsChildOf(C.Vehicle.Seat.vehicle.transform)) ? h.point : o + dir * 600f;
        }

        void Shoot(AliWeapon w)
        {
            var d = w.definition; Vector3 from = w.Muzzle.position, chest = C.Root.position + Vector3.up * (C.S.Stance == Stance.Prone ? 0.35f : C.S.Stance == Stance.Crouch ? 0.95f : 1.4f); if (Physics.Linecast(chest, from, AliLayers.Shoot, QueryTriggerInteraction.Ignore)) from = chest;      // namlu duvarın içindeyse göğüsten
            Vector3 aim = (AimPoint - from).normalized;
            for (int p = 0; p < Mathf.Max(1, d.pellets); p++)
            {
                Vector2 r = UnityEngine.Random.insideUnitCircle * CurrentSpread; Vector3 dir = Quaternion.LookRotation(aim) * Quaternion.Euler(r.y, r.x, 0f) * Vector3.forward, end = from + dir * d.range;
                if (Physics.Raycast(from, dir, out RaycastHit h, d.range, AliLayers.Shoot, QueryTriggerInteraction.Ignore))
                {
                    end = h.point; var t = h.collider.GetComponentInParent<IAliDamageable>(); if (t != null) { t.TakeHit(new AliHit { Damage = d.damage, Point = h.point, Normal = h.normal, Direction = dir, Source = gameObject }); Hit?.Invoke(t); } else if (h.rigidbody != null) h.rigidbody.AddForceAtPosition(dir * d.damage * 0.5f, h.point, ForceMode.Impulse);
                    if (p == 0) AliSfx.Play(t is AliHealth || t is AliRevivable ? AliSound.Hit_Body : AliSoundTable.Impact(AliSurface.Of(h.collider)), h.point);
                    AliPool.Get(impactPrefab, h.point + h.normal * 0.01f, Quaternion.LookRotation(h.normal));
                }
                var tr = AliPool.Get(tracerPrefab, from, Quaternion.identity); if (tr != null) tr.GetComponent<AliTracer>().Show(from, end);
            }
            if (muzzleFlash != null) { muzzleFlash.transform.SetPositionAndRotation(w.Muzzle.position, w.Muzzle.rotation); muzzleFlash.Play(); }
            float k = C.S.Stance == Stance.Prone ? d.proneRecoil : C.S.Stance == Stance.Crouch ? d.crouchRecoil : 1f; if (C.Camera != null) C.Camera.Kick(d.recoilUp * k * UnityEngine.Random.Range(0.85f, 1.15f), UnityEngine.Random.Range(-d.recoilSide, d.recoilSide) * k); C.Anim.FireKick(); Fired?.Invoke(); Changed?.Invoke();
        }
    }
}
