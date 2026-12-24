using System;
using SonCephe.Cameras;
using SonCephe.Character;
using SonCephe.Core;
using SonCephe.Items;
using SonCephe.Map;
using UnityEngine;

namespace SonCephe.Vehicles
{
    /// <summary>
    /// Oyuncunun araç etkileşimi. Yakındaki araç için "BİN" istemi (yerdeki eşya ve kapı önceliklidir; F tuşu onlarınsa araca binilmez),
    /// Etkileşim (F) ile bin / in, araçtayken 1-4 ile koltuk değiştirme, sürücüyken araç kontrolleri, nişancıyken araç silahı
    /// (Ateş: makineli/top, Nişan: roket), araç takip kamerası (V: sürücü görüşü / takip), devrik aracı düzeltme.
    /// Mobil kontrol düzeni (Aşama 8) LocalEntered/LocalExited olaylarıyla araç düzenine geçer.
    /// </summary>
    [DisallowMultipleComponent]
    public class VehicleInteractor : MonoBehaviour
    {
        public static VehicleInteractor Local { get; private set; }
        /// <summary>Yerel oyuncu araca bindi (mobil arayüz araç düzenine geçer).</summary>
        public static event Action<Vehicle> LocalEntered;
        /// <summary>Yerel oyuncu araçtan indi / düştü.</summary>
        public static event Action<Vehicle> LocalExited;
        /// <summary>Yerel oyuncunun etkileşim yazısı (HUD); yoksa null.</summary>
        public static string PromptText => Local != null && Local.isActiveAndEnabled ? Local.m_Prompt : null;

        public CharacterMotor motor;
        public CameraRig rig;
        [Tooltip("Aracın gövdesine bu mesafeden binilebilir (m)")] public float reach = 2.6f;
        public float scanInterval = 0.12f;

        public Vehicle Current { get; private set; }
        public int CurrentSeat => Current != null ? Current.SeatOf(motor) : -1;
        public Vehicle Focus { get; private set; }
        public string LastMessage { get; private set; }
        public float LastMessageTime { get; private set; } = -10f;

        string m_Prompt;
        float m_Scan;
        bool m_IsLocal;

        void Awake()
        {
            if (motor == null) motor = GetComponent<CharacterMotor>();
            m_IsLocal = GetComponent<Player.PlayerController>() != null;
            if (m_IsLocal || Local == null) Local = this;
        }

        void Start()
        {
            if (rig == null) rig = FindFirstObjectByType<CameraRig>();
        }

        void OnDisable()
        {
            m_Prompt = null;
            if (Current != null) ClearCamera();
        }

        void OnDestroy()
        {
            if (Local == this) Local = null;
        }

        Vehicle m_EnterOf; string m_EnterText;

        void Update()
        {
            if (motor == null) return;
            if (Current != null) { UpdateInVehicle(); return; }

            // dışarıdan bindirildi (bot/ağ/sahne)?
            var parentVehicle = motor.Mode == MoveMode.Seated ? GetComponentInParent<Vehicle>() : null;
            if (parentVehicle != null && parentVehicle.Contains(motor)) { OnEntered(parentVehicle); return; }

            m_Scan -= Time.deltaTime;
            if (m_Scan <= 0f) { m_Scan = scanInterval; Scan(); }
            m_Prompt = null;
            if (Focus == null || motor.Mode != MoveMode.Normal) return;

            bool otherOwnsKey = ItemPickup.Focus != null || DoorInteractor.Focus != null;
            if (Focus.CanFlipUpright)
            {
                m_Prompt = "ARACI ÇEVİR";
                if (!otherOwnsKey && SCInput.Down(SCAction.Interact)) Focus.FlipUpright();
                return;
            }
            bool can = Focus.CanEnter(motor, out string reason);
            if (can && !ReferenceEquals(m_EnterOf, Focus)) { m_EnterOf = Focus; m_EnterText = "BİN: " + Focus.spec.displayName; }
            m_Prompt = can ? m_EnterText : reason;
            if (can && !otherOwnsKey && SCInput.Down(SCAction.Interact))
            {
                if (Focus.Enter(motor)) OnEntered(Focus);
                else Message(Focus.LastMessage);
            }
        }

        /// <summary>En yakın kullanılabilir araç (gövdeye uzaklık).</summary>
        void Scan()
        {
            Focus = null;
            float best = reach;
            Vector3 p = transform.position + Vector3.up;
            var all = Vehicle.All;
            for (int i = 0; i < all.Count; i++)
            {
                var v = all[i];
                if (v == null || v.IsWrecked) continue;
                // kaba eleme: sınır küresi
                float rough = (v.transform.position - p).magnitude - v.spec.size.magnitude * 0.5f;
                if (rough > reach) continue;
                float d = DistanceToBody(v, p);
                if (d < best) { best = d; Focus = v; }
            }
        }

        static float DistanceToBody(Vehicle v, Vector3 p)
        {
            Vector3 local = v.transform.InverseTransformPoint(p);
            Vector3 half = v.spec.size * 0.5f;
            Vector3 c = new Vector3(0f, half.y, 0f);
            Vector3 d = local - c;
            Vector3 q = new Vector3(Mathf.Max(0f, Mathf.Abs(d.x) - half.x), Mathf.Max(0f, Mathf.Abs(d.y) - half.y), Mathf.Max(0f, Mathf.Abs(d.z) - half.z));
            return q.magnitude;
        }

        void UpdateInVehicle()
        {
            var v = Current;
            if (v == null || !v.Contains(motor)) { OnExited(); return; }
            m_Prompt = "ARAÇTAN İN";

            if (SCInput.Down(SCAction.Interact))
            {
                if (v.Exit(motor)) { OnExited(); return; }
                Message(v.LastMessage);
            }

            // koltuk değiştir: 1-4 (sanal butonlar da aynı eylemleri basar)
            int want = SCInput.Down(SCAction.Primary) ? 0 : SCInput.Down(SCAction.Secondary) ? 1 : SCInput.Down(SCAction.Pistol) ? 2 : SCInput.Down(SCAction.Knife) ? 3 : -1;
            if (want >= 0) RequestSeat(want);

            int seat = v.SeatOf(motor);
            if (seat < 0) return;
            if (v.SeatRoleOf(seat) == SeatRole.Driver) v.SetDriverInput(VehicleControls.Read(v.spec.kind));

            var w = v.Weapon;
            if (w != null && w.CanOperate(seat, out bool fixedForward))
            {
                Vector3 o, d;
                if (rig != null && rig.cam != null) { o = rig.cam.transform.position; d = rig.cam.transform.forward; }
                else { o = transform.position + Vector3.up * 1.5f; d = v.transform.forward; }
                bool shot = w.Tick(SCInput.Held(SCAction.Fire), SCInput.Down(SCAction.Aim), o, d, gameObject, fixedForward, Time.deltaTime);
                if (shot && rig != null) rig.AddShake(0.04f);
            }
        }

        /// <summary>Koltuk değiştir (HUD/mobil butonları da çağırır).</summary>
        public bool RequestSeat(int seat)
        {
            var v = Current;
            if (v == null) return false;
            if (seat >= v.SeatCount) { Message("Bu araçta " + (seat + 1) + ". koltuk yok"); return false; }
            if (v.SeatOf(motor) == seat) return false;
            if (v.SwitchSeat(motor, seat)) { Message(Vehicle.RoleName(v.SeatRoleOf(seat)) + " koltuğu"); return true; }
            Message(v.LastMessage);
            return false;
        }

        /// <summary>Araçtan in (HUD/mobil butonu).</summary>
        public bool RequestExit()
        {
            if (Current == null) return false;
            if (Current.Exit(motor)) { OnExited(); return true; }
            Message(Current.LastMessage);
            return false;
        }

        /// <summary>Odaktaki araca bin (mobil BİN butonu).</summary>
        public bool RequestEnter()
        {
            if (Current != null || Focus == null) return false;
            if (Focus.Enter(motor)) { OnEntered(Focus); return true; }
            Message(Focus.LastMessage);
            return false;
        }

        void OnEntered(Vehicle v)
        {
            Current = v;
            Focus = null;
            if (rig != null)
            {
                rig.followOverride = v.transform;
                rig.followHeight = v.spec.cameraOffset.y;
                rig.followDistance = Mathf.Max(3f, Mathf.Abs(v.spec.cameraOffset.z));
                rig.extraIgnoreMask = 1 << v.gameObject.layer;
                rig.Yaw = v.transform.eulerAngles.y;
                rig.Pitch = 12f;
            }
            if (m_IsLocal) LocalEntered?.Invoke(v);
        }

        void OnExited()
        {
            var v = Current;
            Current = null;
            ClearCamera();
            if (m_IsLocal) LocalExited?.Invoke(v);
        }

        void ClearCamera()
        {
            if (rig == null) return;
            rig.followOverride = null;
            rig.extraIgnoreMask = 0;
        }

        void Message(string m)
        {
            if (string.IsNullOrEmpty(m)) return;
            LastMessage = m;
            LastMessageTime = Time.time;
        }
    }
}
