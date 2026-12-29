using SonCephe.Combat;
using SonCephe.Core;
using SonCephe.Throwables;
using UnityEngine;

namespace SonCephe.Vehicles
{
    /// <summary>
    /// Araç silahı: zırhlı aracın kulesi (Kule/Namlu) ve helikopterin burun topu.
    /// Nişancı kamerayla nişan alır; kule sınırlı hızla döner, mermi namlu yönünde çıkar (Ballistics.RaycastClosest,
    /// aracın kendisi ve içindekiler hariç). Isınma: sürekli ateşte ısınır, aşırı ısınınca soğuyana kadar susar.
    /// İsteğe bağlı roketler alan hasarı verir (Explosion.Apply). Kule modeli yoksa (ZIP modellerinde gövdeyle birleşik)
    /// yalnız atış yönü döner, görsel sabit kalır.
    /// </summary>
    [DisallowMultipleComponent]
    public class VehicleWeapon : MonoBehaviour
    {
        public Vehicle vehicle;
        [Tooltip("Kule (yatay döner). Yoksa yalnız atış yönü hesaplanır.")] public Transform turret;
        [Tooltip("Namlu (dikey döner). Kuleye bağlı olabilir.")] public Transform barrel;

        [Header("Değerler")]
        public string weaponId = VehicleCatalog.Makineli127;
        public string displayName = "12.7 mm Makineli";
        public SeatRole operatorRole = SeatRole.Gunner;
        public float damage = 60f;
        public float rpm = 500f;
        public float range = 1200f;
        [Tooltip("Yayılma (derece)")] public float spread = 0.35f;
        public float heatPerShot = 0.025f;
        public float coolPerSecond = 0.3f;
        [Tooltip("Aşırı ısınınca bu değerin altına inene kadar ateş edilemez")] public float overheatResume = 0.35f;
        public int tracerEvery = 2;

        [Header("Kule sınırları")]
        [Tooltip("Sağa/sola en fazla dönüş (180 = tam tur)")] public float yawLimit = 180f;
        public float pitchMin = -12f, pitchMax = 40f;
        public float turnSpeed = 90f;

        [Header("Roket")]
        public bool rockets;
        public int rocketCount;
        public float rocketDamage = 180f, rocketRadius = 7f, rocketCooldown = 1f, rocketSpeed = 130f;

        [Header("Ses")]
        public AudioClip fireClip;
        public AudioClip rocketClip;

        public float Heat01 { get; private set; }
        public bool Overheated { get; private set; }
        public int RocketsLeft { get; private set; }
        public float Yaw { get; private set; }
        public float Pitch { get; private set; }

        Vector3 m_PivotV, m_MuzzleV, m_BarrelPosV;
        Quaternion m_TurretRotV, m_BarrelRotV;
        Vector3 m_TurretPosV;
        float m_NextShot, m_NextRocket;
        int m_Shots;
        AudioSource m_Audio;

        public void ApplyPreset(in VehicleWeaponPreset p)
        {
            weaponId = p.id; displayName = p.displayName; damage = p.damage; rpm = p.rpm; range = p.range; spread = p.spread;
            heatPerShot = p.heatPerShot; yawLimit = p.yawLimit; pitchMin = p.pitchMin; pitchMax = p.pitchMax; turnSpeed = p.turnSpeed;
            rockets = p.rockets; rocketCount = p.rocketCount; rocketDamage = p.rocketDamage; rocketRadius = p.rocketRadius;
            rocketCooldown = p.rocketCooldown; rocketSpeed = p.rocketSpeed; operatorRole = p.operatorRole;
        }

        void Awake()
        {
            if (vehicle == null) vehicle = GetComponent<Vehicle>();
            RocketsLeft = rockets ? rocketCount : 0;
            m_Audio = gameObject.AddComponent<AudioSource>();
            m_Audio.spatialBlend = 1f; m_Audio.playOnAwake = false; m_Audio.maxDistance = 250f;
        }

        void Start()
        {
            var s = vehicle != null ? vehicle.spec : null;
            Transform root = transform;
            m_PivotV = s != null ? s.turretPivot : Vector3.zero;
            m_MuzzleV = s != null && s.muzzle.sqrMagnitude > 0f ? s.muzzle : m_PivotV + Vector3.forward;
            if (turret != null) { m_TurretPosV = root.InverseTransformPoint(turret.position); m_TurretRotV = Quaternion.Inverse(root.rotation) * turret.rotation; }
            if (barrel != null) { m_BarrelPosV = root.InverseTransformPoint(barrel.position); m_BarrelRotV = Quaternion.Inverse(root.rotation) * barrel.rotation; }
            else m_BarrelPosV = m_PivotV;
        }

        /// <summary>Bu kişi silahı kullanabilir mi. Helikopterde nişancı yoksa pilot topu sabit ileri ateşler.</summary>
        public bool CanOperate(int seat, out bool fixedForward)
        {
            fixedForward = false;
            if (vehicle == null || vehicle.IsWrecked || seat < 0 || seat >= vehicle.SeatCount) return false;
            var role = vehicle.SeatRoleOf(seat);
            if (role == operatorRole) return true;
            if (role == SeatRole.Driver && vehicle.spec.kind == VehicleKind.Helicopter)
            {
                int g = vehicle.Seats.FirstIndexOf(operatorRole);
                if (g < 0 || vehicle.Seats.IsFree(g)) { fixedForward = true; return true; }
            }
            return false;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            float cool = coolPerSecond * (Overheated ? 1.3f : 1f);
            Heat01 = Mathf.Max(0f, Heat01 - cool * dt);
            if (Overheated && Heat01 <= overheatResume) Overheated = false;
        }

        /// <summary>
        /// Nişancının karesi: kule hedefe döner, fire basılıysa ateş eder, rocket basıldığı karede roket atar.
        /// aimOrigin/aimDir: kamera ışını. Dönüş: bu karede ateş edildi mi.
        /// </summary>
        public bool Tick(bool fire, bool rocket, Vector3 aimOrigin, Vector3 aimDir, GameObject gunner, bool fixedForward, float dt)
        {
            if (vehicle == null || vehicle.IsWrecked) return false;
            Transform root = vehicle.transform;

            // ---- hedef ve kule dönüşü
            float wantYaw = 0f, wantPitch = 0f;
            if (!fixedForward)
            {
                Vector3 target = Ballistics.RaycastClosest(aimOrigin, aimDir, range, root, out var ah) ? ah.point : aimOrigin + aimDir * range;
                Vector3 pivotW = root.TransformPoint(m_PivotV);
                Vector3 local = root.InverseTransformDirection(target - pivotW);
                wantYaw = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
                wantPitch = Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg;
            }
            if (yawLimit < 180f) wantYaw = Mathf.Clamp(wantYaw, -yawLimit, yawLimit);
            wantPitch = Mathf.Clamp(wantPitch, pitchMin, pitchMax);
            Yaw = yawLimit >= 180f ? Mathf.MoveTowardsAngle(Yaw, wantYaw, turnSpeed * dt) : Mathf.MoveTowards(Yaw, wantYaw, turnSpeed * dt);
            Pitch = Mathf.MoveTowards(Pitch, wantPitch, turnSpeed * dt);
            PoseTurret(root);

            bool fired = false;
            // ---- makineli / top
            if (fire && !Overheated && Time.time >= m_NextShot)
            {
                m_NextShot = Time.time + 60f / Mathf.Max(1f, rpm);
                FireBullet(root, gunner);
                Heat01 += heatPerShot;
                if (Heat01 >= 1f) { Heat01 = 1f; Overheated = true; }
                fired = true;
            }
            // ---- roket
            if (rocket && rockets && RocketsLeft > 0 && Time.time >= m_NextRocket)
            {
                m_NextRocket = Time.time + rocketCooldown;
                RocketsLeft--;
                Vector3 mz = MuzzleWorld(root);
                Vector3 dir = BarrelDirWorld(root);
                VehicleRocket.Launch(mz + dir * 0.5f, dir, rocketSpeed, rocketDamage, rocketRadius, gunner, root);
                if (rocketClip != null) m_Audio.PlayOneShot(rocketClip);
                fired = true;
            }
            return fired;
        }

        public void Rearm() { RocketsLeft = rockets ? rocketCount : 0; }

        Quaternion YawRot => Quaternion.Euler(0f, Yaw, 0f);
        Quaternion PitchRot => Quaternion.AngleAxis(-Pitch, Vector3.right);

        Vector3 BarrelDirWorld(Transform root) => root.TransformDirection(YawRot * PitchRot * Vector3.forward);

        Vector3 MuzzleWorld(Transform root)
        {
            // namlu ucu (kule sıfır konumunda ölçülür): önce namlu pivotu etrafında eğim, sonra kule pivotu etrafında dönüş
            Vector3 m = m_BarrelPosV + PitchRot * (m_MuzzleV - m_BarrelPosV);
            return root.TransformPoint(m_PivotV + YawRot * (m - m_PivotV));
        }

        void PoseTurret(Transform root)
        {
            if (turret != null)
            {
                Vector3 p = m_PivotV + YawRot * (m_TurretPosV - m_PivotV);
                turret.SetPositionAndRotation(root.TransformPoint(p), root.rotation * YawRot * m_TurretRotV);
            }
            if (barrel != null)
            {
                Vector3 p = m_PivotV + YawRot * (m_BarrelPosV - m_PivotV);
                barrel.SetPositionAndRotation(root.TransformPoint(p), root.rotation * YawRot * PitchRot * m_BarrelRotV);
            }
        }

        void FireBullet(Transform root, GameObject gunner)
        {
            Vector3 mz = MuzzleWorld(root);
            Vector3 dir = Ballistics.SpreadDirection(BarrelDirWorld(root), spread, Random.insideUnitCircle);
            var fx = CombatEffects.Instance;
            fx.MuzzleFlash(mz, dir);
            if (fireClip != null) m_Audio.PlayOneShot(fireClip);
            bool hit = Ballistics.RaycastClosest(mz, dir, range, root, out var h);
            Vector3 end = hit ? h.point : mz + dir * range;
            if (tracerEvery <= 1 || (m_Shots++ % tracerEvery) == 0) fx.Tracer(mz, end);
            if (!hit) return;
            fx.Impact(h.point, h.normal, h.collider, CombatEffects.Classify(h.collider));
            var dmg = CombatEvents.FindDamageable(h.collider);
            if (dmg == null || !dmg.IsAlive) return;
            var hb = h.collider.GetComponent<Hitbox>();
            dmg.ApplyDamage(new DamageInfo
            {
                amount = damage, type = DamageType.Bullet, zone = hb != null ? hb.zone : HitZone.Body,
                point = h.point, direction = dir, instigator = gunner != null ? gunner : vehicle.gameObject, weaponId = weaponId,
            });
        }
    }

    /// <summary>Araç roketi: düz uçar, çarptığı yerde alan hasarı ve patlama efekti.</summary>
    public class VehicleRocket : MonoBehaviour
    {
        Vector3 m_Dir;
        float m_Speed, m_Damage, m_Radius, m_Life;
        GameObject m_Instigator;
        Transform m_Ignore;

        public static VehicleRocket Launch(Vector3 pos, Vector3 dir, float speed, float damage, float radius, GameObject instigator, Transform ignoreRoot)
        {
            var r = Pool.Get();
            r.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(dir) * Quaternion.Euler(90f, 0f, 0f));
            r.m_Trail.Clear();   // eski konumdan namluya çizgi çekilmesin
            r.m_Dir = dir.normalized; r.m_Speed = speed; r.m_Damage = damage; r.m_Radius = radius;
            r.m_Instigator = instigator; r.m_Ignore = ignoreRoot; r.m_Life = 6f;
            return r;
        }

        static Performance.BoundedPool<VehicleRocket> s_Pool;
        static Performance.BoundedPool<VehicleRocket> Pool => s_Pool ??= Performance.ObjectPoolManager.Create("Roket", 48, Create, null, x => x.m_Trail.Clear());
        public static void Warm(int total, int reserve) { Pool.Reserve = reserve; Pool.Prewarm(total); }
        TrailRenderer m_Trail;

        static VehicleRocket Create()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = "Roket";
            go.transform.SetParent(Performance.ObjectPoolManager.Root, false);
            go.SetActive(false);
            var col = go.GetComponent<Collider>();
            if (col != null) Destroy(col);
            go.transform.localScale = new Vector3(0.12f, 0.45f, 0.12f);
            var tr = go.AddComponent<TrailRenderer>();
            tr.time = 0.6f; tr.startWidth = 0.35f; tr.endWidth = 0.05f;
            tr.sharedMaterial = FxUtil.Alpha;
            tr.startColor = new Color(0.85f, 0.82f, 0.78f, 0.7f); tr.endColor = new Color(0.5f, 0.5f, 0.5f, 0f);
            tr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var r = go.AddComponent<VehicleRocket>();
            r.m_Trail = tr;
            return r;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            m_Life -= dt;
            Vector3 p = transform.position;
            float step = m_Speed * dt;
            if (Ballistics.RaycastClosest(p, m_Dir, step, m_Ignore, out var h)) { Detonate(h.point - m_Dir * 0.2f); return; }
            transform.position = p + m_Dir * step;
            if (m_Life <= 0f) Detonate(transform.position);
        }

        void Detonate(Vector3 at)
        {
            ExplosionFx.Play(at, 1.1f);
            Explosion.Apply(at, m_Radius, m_Damage, m_Instigator, "Roket", SCLayers.EnvironmentMask);
            m_Instigator = null; m_Ignore = null;
            s_Pool.Release(this);
        }
    }
}
