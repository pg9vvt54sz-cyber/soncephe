using SonCephe.Cameras;
using SonCephe.Character;
using SonCephe.Combat;
using SonCephe.Core;
using SonCephe.Items;
using SonCephe.Weapons;
using UnityEngine;

namespace SonCephe.Throwables
{
    /// <summary>
    /// Oyuncunun bomba atması. Elde bomba (HoldType.Grenade) varken:
    ///  - Ateş tuşu basılı: yörünge önizlemesi (LineRenderer, gerçek fizik benzetimi, çarpma noktası halkası)
    ///  - Nişan tuşu basılıyken: alttan, yavaş atış (yuvarlama)
    ///  - Bırakınca: atış animasyonu, animasyonun bırakma anında (releaseDelay) bomba elden çıkar
    ///  - Basılı tutma "pimi çekme": 1 sn'den uzun tutulursa fünye o kadar kısalır (en az 1 sn kalır)
    /// Bomba IConsumableSource'tan düşer (ElBombasi / SisBombasi); envanter yoksa test için sınırsız.
    /// NOT: PlayerController.HandleFire içindeki Grenade satırı ateş tuşunda PlayThrow çağırır; bu bileşen varken o satır atlanmalı.
    /// </summary>
    public class ThrowController : MonoBehaviour
    {
        public WeaponHolder weapons;
        public CharacterAnimatorDriver animDriver;
        public CharacterMotor motor;
        public CameraRig rig;
        [Tooltip("Boşsa eldeki bomba modelinin kopyası kullanılır")] public GameObject fragPrefab, smokePrefab;

        public ThrowableKind selected = ThrowableKind.Frag;
        public float overhandSpeed = 19f;
        public float underhandSpeed = 9f;
        public float upAngle = 12f;
        public float releaseDelay = 0.38f;
        public float cookStart = 1f;
        public float throwCooldown = 0.9f;
        public bool unlimitedWithoutSource = true;
        public int trajectorySteps = 45;
        public LayerMask collisionMask = ~0;

        public bool IsAiming { get; private set; }
        public float FuseLeft => m_Cook > cookStart ? Mathf.Max(1f, Fuse - (m_Cook - cookStart)) : Fuse;
        public float Fuse => 4.5f;

        IConsumableSource m_Source;
        LineRenderer m_Line;
        Transform m_Ring;
        float m_Cook, m_Release = -1f, m_Cooldown;
        bool m_Underhand;
        GameObject m_HeldVisual;

        void Awake()
        {
            if (weapons == null) weapons = GetComponent<WeaponHolder>();
            if (animDriver == null) animDriver = GetComponent<CharacterAnimatorDriver>();
            if (motor == null) motor = GetComponent<CharacterMotor>();
            m_Source = GetComponentInChildren<IConsumableSource>();
            BuildPreview();
        }

        void Start() { if (rig == null) rig = FindFirstObjectByType<CameraRig>(); }

        string ItemId(ThrowableKind k) => k == ThrowableKind.Frag ? ItemIds.ElBombasi : ItemIds.SisBombasi;

        public int Count(ThrowableKind k)
        {
            if (m_Source == null) m_Source = GetComponentInChildren<IConsumableSource>();
            if (m_Source == null) return unlimitedWithoutSource ? 99 : 0;
            return m_Source.Count(ItemId(k));
        }

        /// <summary>El bombası ↔ sis bombası (elde olan varsa).</summary>
        public void SelectNext()
        {
            var other = selected == ThrowableKind.Frag ? ThrowableKind.Smoke : ThrowableKind.Frag;
            if (Count(other) > 0) selected = other;
        }

        bool Holding => weapons != null && weapons.CurrentHold == HoldType.Grenade && !weapons.IsSwitching
                        && (motor == null || motor.Mode == MoveMode.Normal);

        void Update()
        {
            float dt = Time.deltaTime;
            if (m_Cooldown > 0f) m_Cooldown -= dt;
            if (m_Release >= 0f)
            {
                m_Release -= dt;
                if (m_Release < 0f) ReleaseNow();
            }
            if (!Holding || SCInput.BlockGameplay || m_Release >= 0f || m_Cooldown > 0f)
            {
                if (IsAiming && !Holding) { IsAiming = false; m_Cook = 0f; }
                ShowPreview(false);
                return;
            }
            if (Count(selected) <= 0 && Count(selected == ThrowableKind.Frag ? ThrowableKind.Smoke : ThrowableKind.Frag) > 0) SelectNext();
            if (Count(selected) <= 0) { ShowPreview(false); return; }

            if (SCInput.Held(SCAction.Fire))
            {
                IsAiming = true;
                m_Cook += dt;
                m_Underhand = SCInput.Held(SCAction.Aim);
                SimulatePreview();
                // elde patlama: pim çekilip tutulmaya devam edilirse
                if (selected == ThrowableKind.Frag && m_Cook - cookStart >= Fuse - 1f)
                    StartThrow();
            }
            else if (IsAiming)
            {
                StartThrow();
            }
            else ShowPreview(false);
        }

        void StartThrow()
        {
            IsAiming = false;
            ShowPreview(false);
            animDriver?.PlayThrow();
            m_Release = releaseDelay;
        }

        void ReleaseNow()
        {
            var kind = selected;
            bool ok = m_Source == null ? unlimitedWithoutSource : m_Source.Consume(ItemId(kind), 1);
            float fuseLeft = FuseLeft;
            m_Cook = 0f;
            m_Cooldown = throwCooldown;
            if (!ok) return;
            Vector3 origin = ThrowOrigin();
            Vector3 vel = ThrowVelocity();
            var visual = MakeVisual(kind);
            visual.transform.position = origin;
            visual.transform.rotation = Random.rotation;
            var proj = ThrowableProjectile.Build(visual, kind);
            proj.Launch(vel, Random.insideUnitSphere * 8f, gameObject, kind == ThrowableKind.Frag ? fuseLeft : 2.2f);
            HideHeld(Count(kind) <= 0 && Count(kind == ThrowableKind.Frag ? ThrowableKind.Smoke : ThrowableKind.Frag) <= 0);
        }

        void HideHeld(bool none)
        {
            if (weapons == null) return;
            var w = weapons.CurrentWeapon;
            if (none)
            {
                // bomba bitti: ana silaha (yoksa sıradaki silaha) geç
                if (!weapons.Equip((int)WeaponSlot.Primary)) weapons.CycleNext();
                return;
            }
            if (w != null) StartCoroutine(Blink(w));
        }

        System.Collections.IEnumerator Blink(WeaponModel w)
        {
            foreach (var r in w.Renderers) r.enabled = false;
            yield return new WaitForSeconds(throwCooldown * 0.8f);
            if (w != null) foreach (var r in w.Renderers) r.enabled = true;
        }

        GameObject MakeVisual(ThrowableKind kind)
        {
            var prefab = kind == ThrowableKind.Frag ? fragPrefab : smokePrefab;
            GameObject go;
            if (prefab != null) go = Instantiate(prefab);
            else if (weapons != null && weapons.CurrentWeapon != null)
            {
                go = Instantiate(weapons.CurrentWeapon.gameObject);
                foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>(true)) Destroy(mb);
                foreach (var r in go.GetComponentsInChildren<Renderer>(true)) r.enabled = true;
                if (kind == ThrowableKind.Smoke)
                {
                    var mpb = new MaterialPropertyBlock();
                    mpb.SetColor("_BaseColor", new Color(0.55f, 0.57f, 0.58f));
                    foreach (var r in go.GetComponentsInChildren<Renderer>(true)) r.SetPropertyBlock(mpb);
                }
            }
            else
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                go.transform.localScale = Vector3.one * 0.09f;
            }
            go.transform.localScale = weapons != null && weapons.CurrentWeapon != null && prefab == null ? weapons.CurrentWeapon.transform.lossyScale : go.transform.localScale;
            return go;
        }

        Vector3 ThrowOrigin()
        {
            if (weapons != null && weapons.CurrentWeapon != null) return weapons.CurrentWeapon.transform.position;
            return transform.position + Vector3.up * 1.6f + transform.forward * 0.3f;
        }

        Vector3 AimForward()
        {
            Transform cam = rig != null && rig.cam != null ? rig.cam.transform : (Camera.main != null ? Camera.main.transform : transform);
            return cam.forward;
        }

        Vector3 ThrowVelocity()
        {
            Vector3 f = AimForward();
            Vector3 flat = new Vector3(f.x, 0f, f.z).normalized;
            if (flat.sqrMagnitude < 0.01f) flat = transform.forward;
            Vector3 right = Vector3.Cross(Vector3.up, flat);
            Vector3 dir = Quaternion.AngleAxis(-(m_Underhand ? 4f : upAngle), right) * f;
            float speed = m_Underhand ? underhandSpeed : overhandSpeed;
            Vector3 carry = motor != null ? motor.Velocity * 0.6f : Vector3.zero;
            return dir.normalized * speed + carry;
        }

        // ------------------------------------------------------------ yörünge önizlemesi
        void BuildPreview()
        {
            var go = new GameObject("BombaYorungesi");
            go.transform.SetParent(transform, false);
            m_Line = go.AddComponent<LineRenderer>();
            m_Line.useWorldSpace = true;
            m_Line.widthMultiplier = 0.035f;
            m_Line.numCapVertices = 2;
            m_Line.sharedMaterial = FxUtil.Additive;
            m_Line.startColor = new Color(1f, 0.85f, 0.3f, 0.9f);
            m_Line.endColor = new Color(1f, 0.55f, 0.15f, 0.5f);
            m_Line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            m_Line.enabled = false;
            var ring = new GameObject("Hedef");
            ring.transform.SetParent(go.transform, false);
            var lr = ring.AddComponent<LineRenderer>();
            lr.useWorldSpace = false; lr.loop = true; lr.widthMultiplier = 0.03f;
            lr.sharedMaterial = FxUtil.Additive;
            lr.startColor = lr.endColor = new Color(1f, 0.4f, 0.1f, 0.9f);
            lr.positionCount = 24;
            for (int i = 0; i < 24; i++)
            {
                float a = i / 24f * Mathf.PI * 2f;
                lr.SetPosition(i, new Vector3(Mathf.Cos(a) * 0.5f, 0.03f, Mathf.Sin(a) * 0.5f));
            }
            m_Ring = ring.transform;
            m_Ring.gameObject.SetActive(false);
        }

        void ShowPreview(bool on)
        {
            if (m_Line != null && m_Line.enabled != on) m_Line.enabled = on;
            if (!on && m_Ring != null && m_Ring.gameObject.activeSelf) m_Ring.gameObject.SetActive(false);
        }

        void SimulatePreview()
        {
            Vector3 p = ThrowOrigin(), v = ThrowVelocity();
            const float step = 0.05f;
            Vector3 g = Physics.gravity;
            m_Line.positionCount = trajectorySteps;
            int n = 0;
            bool hit = false;
            for (int i = 0; i < trajectorySteps; i++)
            {
                m_Line.SetPosition(i, p); n = i + 1;
                Vector3 next = p + v * step + 0.5f * g * step * step;
                if (Physics.Linecast(p, next, out var h, collisionMask, QueryTriggerInteraction.Ignore) && !h.collider.transform.IsChildOf(transform))
                {
                    m_Line.positionCount = n + 1;
                    m_Line.SetPosition(n, h.point);
                    m_Ring.position = h.point;
                    m_Ring.rotation = Quaternion.FromToRotation(Vector3.up, h.normal);
                    m_Ring.localScale = Vector3.one * (selected == ThrowableKind.Frag ? 2f : 1.4f);
                    hit = true;
                    break;
                }
                v += g * step;
                p = next;
            }
            if (!hit) m_Line.positionCount = n;
            ShowPreview(true);
            m_Ring.gameObject.SetActive(hit);
        }
    }
}
