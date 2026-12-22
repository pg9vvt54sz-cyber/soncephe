using System;
using System.Collections.Generic;
using SonCephe.Cameras;
using SonCephe.Character;
using SonCephe.Core;
using SonCephe.Items;
using SonCephe.Weapons;
using UnityEngine;

namespace SonCephe.Combat
{
    /// <summary>
    /// Anlık isabetli (hitscan) atış: oyuncu, bot ve diğer atıcılar ortak kullanır.
    /// Işın yalnızca çevreye ve isabet kutularına çarpar (karakter kapsülleri değil); atıcının kendi kutuları atlanır.
    /// </summary>
    public static class Ballistics
    {
        static readonly RaycastHit[] s_Hits = new RaycastHit[24];

        public static int ShotMask => SCLayers.EnvironmentMask | (1 << SCLayers.Get(SCLayers.Hitbox));

        /// <summary>Atıcının kendisi ve tetikleyiciler (isabet kutusu olmayan) hariç en yakın isabet.</summary>
        public static bool RaycastClosest(Vector3 origin, Vector3 dir, float range, Transform ignoreRoot, out RaycastHit best)
        {
            best = default;
            int n = Physics.RaycastNonAlloc(origin, dir, s_Hits, range, ShotMask, QueryTriggerInteraction.Collide);
            float bestD = float.MaxValue;
            bool found = false;
            for (int i = 0; i < n; i++)
            {
                var h = s_Hits[i];
                var c = h.collider;
                if (c == null || h.distance >= bestD) continue;
                if (ignoreRoot != null && c.transform.IsChildOf(ignoreRoot)) continue;
                if (c.isTrigger && c.GetComponent<Hitbox>() == null) continue;
                if (h.distance <= 0f && h.point == Vector3.zero) continue;    // başlangıçta içinde: atla
                best = h; bestD = h.distance; found = true;
            }
            return found;
        }

        /// <summary>Koni içinde rastgele yön. rnd: birim daire içinde nokta.</summary>
        public static Vector3 SpreadDirection(Vector3 forward, float spreadDeg, Vector2 rnd)
        {
            if (spreadDeg <= 0f) return forward.normalized;
            var rot = Quaternion.LookRotation(forward);
            float t = Mathf.Tan(spreadDeg * Mathf.Deg2Rad);
            return (rot * new Vector3(rnd.x * t, rnd.y * t, 1f)).normalized;
        }

        /// <summary>
        /// Tam atış: nişan ışını (aimOrigin→aimDir) hedef noktayı bulur, sonra namludan hedefe engel kontrolü yapılır.
        /// Hasar uygulanır, efektler gösterilir. Dönüş: isabet var mı; endPoint mermi izinin bittiği nokta.
        /// </summary>
        public static bool Fire(GunStats stats, Vector3 aimOrigin, Vector3 aimDir, Vector3 muzzlePos, GameObject shooter,
                                bool tracer, out Vector3 endPoint, out IDamageable damaged)
        {
            damaged = null;
            AI.AINoise.Emit(muzzlePos, 130f, shooter);   // botlar ve zombiler atış sesini duyar
            Transform ignore = shooter != null ? shooter.transform : null;
            bool hit = RaycastClosest(aimOrigin, aimDir, stats.maxRange, ignore, out var h);
            Vector3 target = hit ? h.point : aimOrigin + aimDir * stats.maxRange;

            // namlu ile hedef arasında engel (namlu duvarın arkasındaysa, siper kenarı vb.)
            Vector3 md = target - muzzlePos;
            float mdist = md.magnitude;
            if (mdist > 0.05f && RaycastClosest(muzzlePos, md / mdist, mdist - 0.05f, ignore, out var h2))
            {
                h = h2; hit = true; target = h2.point;
            }

            endPoint = target;
            var fx = CombatEffects.Instance;
            if (tracer) fx.Tracer(muzzlePos, target);
            if (!hit) return false;

            var kind = CombatEffects.Classify(h.collider);
            fx.Impact(h.point, h.normal, h.collider, kind);

            var dmg = CombatEvents.FindDamageable(h.collider);
            if (dmg != null && dmg.IsAlive)
            {
                var hb = h.collider.GetComponent<Hitbox>();
                float dist = Vector3.Distance(muzzlePos, h.point);
                dmg.ApplyDamage(new DamageInfo
                {
                    amount = GunStats.DamageAtDistance(stats, dist), type = DamageType.Bullet,
                    zone = hb != null ? hb.zone : HitZone.Body, point = h.point, direction = (h.point - muzzlePos).normalized,
                    instigator = shooter, weaponId = stats.weaponId,
                });
                damaged = dmg;
            }
            return true;
        }
    }

    /// <summary>
    /// Oyuncunun silah oynanışı: ateş hızı, atış modları (otomatik/seri/tek), şarjör, envanterden mermi (IAmmoSource),
    /// yayılma, geri tepme deseni, bıçak saldırısı. Görsel geri tepme ve animasyon WeaponHolder.FireVisual ile korunur.
    /// </summary>
    [DisallowMultipleComponent]
    public class WeaponController : MonoBehaviour
    {
        public WeaponHolder weapons;
        public CharacterMotor motor;
        public CharacterAnimatorDriver animDriver;
        public CameraRig rig;
        public AudioSource audioSource;

        [Tooltip("Silah istatistikleri. Listede olmayan silahlar için kod içi varsayılan değerler kullanılır.")]
        public GunStats[] stats;
        [Tooltip("Envanter (IAmmoSource) yoksa yedek mermi sınırsız sayılır (test sahnesi).")]
        public bool infiniteReserveIfNoSource = true;
        public bool startWithFullMagazine = true;

        [Header("Bıçak")]
        public float knifeDamage = 55f;
        public float knifeRange = 1.7f;
        public float knifeRadius = 0.3f;
        public float knifeHitDelay = 0.22f;
        public float knifeCooldown = 0.75f;

        /// <summary>(silah id, kalan şarjör)</summary>
        public event Action<string, int> Fired;
        public event Action AmmoChanged;
        public event Action<string> ReloadStarted;
        public event Action<string> ReloadFinished;

        readonly Dictionary<string, GunStats> m_Stats = new Dictionary<string, GunStats>();
        readonly Dictionary<WeaponModel, int> m_Mag = new Dictionary<WeaponModel, int>();
        readonly Dictionary<WeaponModel, int> m_Mode = new Dictionary<WeaponModel, int>();
        IAmmoSource m_Ammo;
        float m_NextShot;
        int m_BurstLeft;
        int m_ShotIndex;
        float m_LastShot = -10f;
        float m_Bloom;
        bool m_Reloading, m_ReloadSawAnim;
        float m_ReloadStart, m_ReloadMaxT;
        WeaponModel m_ReloadWeapon;
        float m_MeleeAt = -1f, m_NextMelee;
        static readonly RaycastHit[] s_Melee = new RaycastHit[12];

        public bool IsReloading => m_Reloading;
        public WeaponModel Current => weapons != null ? weapons.CurrentWeapon : null;
        public GunStats CurrentStats => StatsFor(Current);
        public int MagazineAmmo => Current != null && m_Mag.TryGetValue(Current, out var m) ? m : 0;
        public int ReserveAmmo
        {
            get
            {
                var s = CurrentStats;
                if (s == null) return 0;
                var src = AmmoSource;
                if (src == null) return infiniteReserveIfNoSource ? 999 : 0;
                return src.CountAmmo(s.ammoId);
            }
        }
        public FireMode CurrentFireMode
        {
            get
            {
                var s = CurrentStats;
                if (s == null || s.fireModes == null || s.fireModes.Length == 0) return FireMode.Single;
                m_Mode.TryGetValue(Current, out int i);
                return s.fireModes[Mathf.Clamp(i, 0, s.fireModes.Length - 1)];
            }
        }
        public float CurrentSpreadDegrees { get; private set; }

        IAmmoSource AmmoSource
        {
            get
            {
                if (m_Ammo == null) m_Ammo = GetComponent<IAmmoSource>();
                return m_Ammo;
            }
        }

        void Awake()
        {
            if (weapons == null) weapons = GetComponent<WeaponHolder>();
            if (motor == null) motor = GetComponent<CharacterMotor>();
            if (animDriver == null) animDriver = GetComponent<CharacterAnimatorDriver>();
            if (audioSource == null) audioSource = GetComponent<AudioSource>();
            if (stats != null) foreach (var s in stats) if (s != null) m_Stats[s.weaponId] = s;
            if (weapons != null) weapons.Equipped += OnEquipped;
        }

        void Start()
        {
            // kamera yalnız oyuncuya aittir: botta bıçak yönü oyuncunun nişan noktasına dönmesin
            if (rig == null && GetComponent<SonCephe.Player.PlayerController>() != null) rig = FindFirstObjectByType<CameraRig>();
        }

        void OnDestroy() { if (weapons != null) weapons.Equipped -= OnEquipped; }

        void OnEquipped(WeaponSlot slot, WeaponModel w)
        {
            CancelReload();
            m_BurstLeft = 0;
            EnsureMag(w);
            AmmoChanged?.Invoke();
        }

        public GunStats StatsFor(WeaponModel w)
        {
            if (w == null || w.Hold == HoldType.Knife || w.Hold == HoldType.Grenade || w.Hold == HoldType.None) return null;
            string id = w.weaponId;
            if (m_Stats.TryGetValue(id, out var s)) return s;
            // varlık yoksa kod içi tablo; bilinmeyen silah için türüne göre genel değerler
            s = GunStats.CreateDefault(id);
            if (s == null)
            {
                s = GunStats.CreateDefault(w.Hold == HoldType.Pistol ? "Tabanca" : ItemIds.AKM);
                s.weaponId = id;
            }
            m_Stats[id] = s;
            return s;
        }

        void EnsureMag(WeaponModel w)
        {
            if (w == null || m_Mag.ContainsKey(w)) return;
            var s = StatsFor(w);
            if (s == null) return;
            m_Mag[w] = startWithFullMagazine ? s.magazineSize : 0;
        }

        /// <summary>Envanterden atılan/bırakılan silahın şarjörünü bilmek için (yere düşen silah mermisini korur).</summary>
        public int GetMagazine(WeaponModel w) => w != null && m_Mag.TryGetValue(w, out var m) ? m : 0;
        /// <summary>Silahın şarjör sayısı biliniyor mu (hiç kuşanılmamış silah için GetMagazine 0 döndürür, oysa şarjörü doludur).</summary>
        public bool HasMagazine(WeaponModel w) => w != null && m_Mag.ContainsKey(w);
        public void SetMagazine(WeaponModel w, int rounds) { if (w != null) { m_Mag[w] = Mathf.Max(0, rounds); AmmoChanged?.Invoke(); } }

        public void CycleFireMode()
        {
            var s = CurrentStats;
            if (s == null || s.fireModes == null || s.fireModes.Length < 2) return;
            m_Mode.TryGetValue(Current, out int i);
            m_Mode[Current] = (i + 1) % s.fireModes.Length;
            m_BurstLeft = 0;
        }

        // ---------------------------------------------------------------- tetik (her kare PlayerController çağırır)
        /// <param name="pressed">Bu karede basıldı.</param>
        /// <param name="held">Basılı tutuluyor.</param>
        public void Tick(bool pressed, bool held)
        {
            var w = Current;
            if (w == null || weapons.IsSwitching) return;
            if (w.Hold == HoldType.Knife) { if (pressed) MeleeAttack(); return; }
            // silah sırtta/kılıftayken (yuvarlanma: eller serbest) ateş edilmez; namlu o sırada sırttadır
            if (weapons.UsesGripSystem && weapons.BackWeight > 0.1f) { m_BurstLeft = 0; return; }
            var s = StatsFor(w);
            if (s == null) return;
            EnsureMag(w);
            if (m_Reloading || (animDriver != null && animDriver.IsReloading)) return;
            if (motor != null && motor.IsSprinting) { m_BurstLeft = 0; return; }

            var mode = CurrentFireMode;
            bool want;
            if (mode == FireMode.Auto) want = held;
            else if (mode == FireMode.Burst)
            {
                if (pressed && m_BurstLeft == 0) m_BurstLeft = Mathf.Max(1, s.burstCount);
                want = m_BurstLeft > 0;
            }
            else want = pressed;
            if (!want || Time.time < m_NextShot) return;

            if (MagazineAmmo <= 0)
            {
                m_BurstLeft = 0;
                if (pressed && audioSource != null && s.dryFireSound != null) audioSource.PlayOneShot(s.dryFireSound);
                if (pressed) TryReload();
                return;
            }
            m_NextShot = Time.time + s.SecondsPerShot;
            if (m_BurstLeft > 0) m_BurstLeft--;
            Shoot(w, s);
        }

        void Shoot(WeaponModel w, GunStats s)
        {
            m_Mag[w] = m_Mag[w] - 1;
            if (Time.time - m_LastShot > 0.35f) m_ShotIndex = 0;
            m_LastShot = Time.time;

            Camera cam = rig != null ? rig.cam : null;
            Vector3 muzzle = w.muzzle != null ? w.muzzle.position : (cam != null ? cam.transform.position : transform.position + Vector3.up * 1.5f);
            Vector3 origin, fwd;
            if (cam != null)
            {
                Transform ct = cam.transform;
                float startOffset = rig.Mode == CameraMode.TPP ? Mathf.Max(0f, Vector3.Dot(transform.position + Vector3.up * 1.4f - ct.position, ct.forward)) : 0f;
                origin = ct.position + ct.forward * startOffset;
                fwd = ct.forward;
            }
            else { origin = muzzle; fwd = w.muzzle != null ? w.muzzle.forward : transform.forward; }

            float spread = ComputeSpread(s);
            Vector3 dir = Ballistics.SpreadDirection(fwd, spread, UnityEngine.Random.insideUnitCircle);
            bool tracer = s.tracerEvery <= 1 || m_ShotIndex % s.tracerEvery == 0;
            Ballistics.Fire(s, origin, dir, muzzle, gameObject, tracer, out _, out _);

            CombatEffects.Instance.MuzzleFlash(muzzle, w.muzzle != null ? w.muzzle.forward : fwd);
            if (audioSource != null && s.fireSound != null) audioSource.PlayOneShot(s.fireSound);

            // geri tepme: silah (görsel + animasyon) ve kamera deseni
            weapons.FireVisual();
            if (rig != null)
            {
                Vector2 r = s.RecoilForShot(m_ShotIndex);
                float mul = motor != null && motor.IsAiming ? s.aimRecoilMultiplier : 1f;
                if (motor != null) mul *= motor.Stance == Stance.Prone ? 0.55f : motor.Stance == Stance.Crouch ? 0.8f : 1f;
                rig.AddRecoil(r.x * mul, (r.y + UnityEngine.Random.Range(-s.recoilRandomYaw, s.recoilRandomYaw)) * mul);
                rig.AddShake(0.05f);
            }
            m_Bloom = Mathf.Min(s.maxShotSpread, m_Bloom + s.spreadPerShot);
            m_ShotIndex++;
            Fired?.Invoke(s.weaponId, m_Mag[w]);
            AmmoChanged?.Invoke();
        }

        /// <summary>Saf yayılma hesabı (derece). Testlerde de kullanılır.</summary>
        public static float SpreadFor(GunStats s, bool aiming, float speed01, bool airborne, Stance stance, float bloom)
        {
            float a = (aiming ? s.aimSpread : s.hipSpread) + s.moveSpread * Mathf.Clamp01(speed01) + (airborne ? s.airSpread : 0f) + bloom;
            if (stance == Stance.Crouch) a *= s.crouchMultiplier;
            else if (stance == Stance.Prone) a *= s.proneMultiplier;
            return a;
        }

        float ComputeSpread(GunStats s)
        {
            if (motor == null) return s.hipSpread;
            Vector3 v = motor.Velocity; v.y = 0f;
            return CurrentSpreadDegrees = SpreadFor(s, motor.IsAiming, v.magnitude / 5f, !motor.IsGrounded, motor.Stance, m_Bloom);
        }

        // ---------------------------------------------------------------- şarjör değiştirme
        public bool TryReload()
        {
            var w = Current;
            var s = StatsFor(w);
            if (s == null || m_Reloading) return false;
            EnsureMag(w);
            if (MagazineAmmo >= s.magazineSize || ReserveAmmo <= 0) return false;
            if (!weapons.Reload(s.reloadTime)) return false;
            m_Reloading = true; m_ReloadSawAnim = false; m_ReloadMaxT = 0f; m_ReloadStart = Time.time; m_ReloadWeapon = w; m_BurstLeft = 0;
            if (audioSource != null && s.reloadSound != null) audioSource.PlayOneShot(s.reloadSound);
            ReloadStarted?.Invoke(s.weaponId);
            return true;
        }

        void CancelReload() { m_Reloading = false; m_ReloadWeapon = null; }

        void FinishReload()
        {
            var w = m_ReloadWeapon;
            var s = StatsFor(w);
            m_Reloading = false; m_ReloadWeapon = null;
            if (s == null || w == null) return;
            int have = GetMagazine(w);
            int need = s.magazineSize - have;
            if (need <= 0) return;
            var src = AmmoSource;
            int got = src != null ? src.TakeAmmo(s.ammoId, need) : (infiniteReserveIfNoSource ? need : 0);
            m_Mag[w] = have + Mathf.Max(0, got);
            AmmoChanged?.Invoke();
            ReloadFinished?.Invoke(s.weaponId);
        }

        // ---------------------------------------------------------------- bıçak
        public void MeleeAttack()
        {
            if (Time.time < m_NextMelee) return;
            m_NextMelee = Time.time + knifeCooldown;
            animDriver?.PlayKnifeAttack();
            m_MeleeAt = Time.time + knifeHitDelay;
        }

        void DoMeleeHit()
        {
            Vector3 chest = transform.position + Vector3.up * 1.3f;
            Vector3 dir = rig != null ? rig.AimPoint - chest : transform.forward;
            dir.y = Mathf.Clamp(dir.y, -0.6f * dir.magnitude, 0.6f * dir.magnitude);
            if (dir.sqrMagnitude < 0.001f) dir = transform.forward;
            dir.Normalize();
            int n = Physics.SphereCastNonAlloc(chest - dir * 0.2f, knifeRadius, dir, s_Melee, knifeRange, Ballistics.ShotMask, QueryTriggerInteraction.Collide);
            float best = float.MaxValue; int bi = -1;
            for (int i = 0; i < n; i++)
            {
                var c = s_Melee[i].collider;
                if (c == null || c.transform.IsChildOf(transform)) continue;
                if (c.isTrigger && c.GetComponent<Hitbox>() == null) continue;
                if (s_Melee[i].distance < best) { best = s_Melee[i].distance; bi = i; }
            }
            if (bi < 0) return;
            var h = s_Melee[bi];
            var dmg = CombatEvents.FindDamageable(h.collider);
            Vector3 p = h.point == Vector3.zero ? h.collider.bounds.center : h.point;
            if (dmg != null && dmg.IsAlive)
            {
                var hb = h.collider.GetComponent<Hitbox>();
                dmg.ApplyDamage(new DamageInfo
                {
                    amount = knifeDamage, type = DamageType.Melee, zone = hb != null ? hb.zone : HitZone.Body, point = p,
                    direction = dir, instigator = gameObject, weaponId = ItemIds.Bicak,
                });
                CombatEffects.Instance.Impact(p, -dir, h.collider, SurfaceKind.Flesh);
            }
            else CombatEffects.Instance.Impact(p, -dir, h.collider, CombatEffects.Classify(h.collider));
        }

        // ---------------------------------------------------------------- güncelleme
        void Update()
        {
            float dt = Time.deltaTime;
            var s = CurrentStats;
            if (s != null) m_Bloom = Mathf.MoveTowards(m_Bloom, 0f, s.spreadRecovery * dt);

            if (m_MeleeAt > 0f && Time.time >= m_MeleeAt) { m_MeleeAt = -1f; DoMeleeHit(); }

            if (m_Reloading)
            {
                if (Current != m_ReloadWeapon || (motor != null && motor.Mode == MoveMode.Dead)) { CancelReload(); return; }
                float elapsed = Time.time - m_ReloadStart;
                var rs = StatsFor(m_ReloadWeapon);
                float fallback = rs != null ? rs.reloadTime : 2.4f;
                if (animDriver != null && animDriver.IsReloading)
                {
                    m_ReloadSawAnim = true;
                    m_ReloadMaxT = Mathf.Max(m_ReloadMaxT, animDriver.ReloadNormalizedTime);
                }
                if (m_ReloadSawAnim)
                {
                    // animasyonun %90'ında mermi aktarılır. Animasyon o ana varmadan kesildiyse (silah değiştirme, isabet tepkisi,
                    // eşya kullanma) şarjör dolmuş sayılmaz: iptal edilir. 0,8: uzun bir karede %90 eşiği atlanmış olabilir.
                    if (animDriver.ReloadNormalizedTime >= 0.9f || elapsed > fallback * 2f) FinishReload();
                    else if (!animDriver.IsReloading) { if (m_ReloadMaxT >= 0.8f) FinishReload(); else CancelReload(); }
                }
                else if (elapsed >= fallback) FinishReload();   // Animator'da şarjör durumu yoksa sabit süre
            }
        }
    }
}
