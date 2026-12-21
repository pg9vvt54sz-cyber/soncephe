using System;
using System.Collections;
using System.Collections.Generic;
using SonCephe.Cameras;
using SonCephe.Character;
using SonCephe.Core;
using SonCephe.Dog;
using SonCephe.Healing;
using SonCephe.Items;
using SonCephe.Map;
using SonCephe.Match;
using SonCephe.Player;
using SonCephe.Throwables;
using UnityEngine;

namespace SonCephe.Drop
{
    /// <summary>Uçak/atlama sırasında askıya alınması gereken bileşenler (ör. yapay zekâ beyni) bunu uygular.</summary>
    public interface IDropSuspendable { void SetDropSuspended(bool suspended); }

    public enum DropState { None = 0, Aboard = 1, Freefall = 2, Parachute = 3, Landed = 4 }

    /// <summary>
    /// Maç başlangıcı (sahnede tek): katılımcıları nakliye uçağına bindirir, uçağı tohumlu rastgele hatta uçurur,
    /// ATLA ile karakteri arka rampadan serbest düşüşe bırakır, hat sonunda içeride kalanları otomatik atar.
    /// Takım lideri/arkadaşı takibi ve yapay zekâ (yerel oyuncu olmayan) katılımcıların atlama/iniş planı buradadır.
    /// Yalnız gerçekten kayıtlı katılımcılarla çalışır; sahte oyuncu üretmez.
    /// </summary>
    [DefaultExecutionOrder(10)]
    public class DropDirector : MonoBehaviour
    {
        public static DropDirector Instance { get; private set; }

        [Tooltip("Oyun başında uçakla başla (kapalıysa oyuncular yerde başlar)")] public bool autoStart = true;
        [Tooltip("Hat tohumu (0 = her maç rastgele). Çevrim içi maçta sunucu verir.")] public int seed;
        public float planeSpeed = 70f;
        public float altitude = 600f;
        [Tooltip("Hattın harita dışında başladığı/bittiği mesafe (m)")] public float outsideMargin = 400f;
        [Tooltip("Harita çıkışına bu kadar kala içeridekiler otomatik atlar (m)")] public float ejectMargin = 150f;
        [Tooltip("Haritaya girdikten bu kadar sonra kapı açılır (m)")] public float entryMargin = 60f;

        public DropPlane plane;
        public MapInfoAsset mapInfo;
        public float fallbackWorldSize = 2048f;
        [Tooltip("Takım liderini dışarıdan atamak için (çevrim içi lobi); -1 = takımın ilk kaydolan üyesi")]
        public int leaderOverrideId = -1;

        public class Entry
        {
            public MatchParticipant participant;   // MatchManager yoksa null olabilir (yalnız yerel oyuncu)
            public Transform transform;
            public CharacterMotor motor;
            public ParachuteController chute;
            public DropState state;
            public bool local;
            public bool ai;
            public Vector3 aiTarget;
            public float aiJumpT;
            public Transform originalParent;
            internal readonly List<Renderer> hidden = new List<Renderer>();
            internal readonly List<Behaviour> disabled = new List<Behaviour>();
            public int Id => participant != null ? participant.Id : -1;
            public string Name => participant != null ? participant.displayName : (transform != null ? transform.name : "?");
        }

        readonly List<Entry> m_Entries = new List<Entry>();
        public IReadOnlyList<Entry> Entries => m_Entries;
        public Entry LocalEntry { get; private set; }
        public bool Running { get; private set; }
        public float WorldSize { get; private set; }
        public DropRoute Route => plane != null ? plane.Route : default;
        public int AboardCount { get { int n = 0; foreach (var e in m_Entries) if (e.state == DropState.Aboard) n++; return n; } }

        public FollowMode Follow { get; private set; }
        public Entry FollowTarget { get; private set; }
        public bool HasTeammates { get { if (LocalEntry == null) return false; foreach (var e in m_Entries) if (e != LocalEntry && SameTeam(e, LocalEntry)) return true; return false; } }
        public bool LocalIsLeader => LocalEntry != null && LocalEntry.participant != null && LeaderId() == LocalEntry.Id;

        public event Action Started;
        public event Action Finished;
        public event Action<Entry> Jumped;
        public event Action<Entry> Landed;
        public event Action<string> Notice;

        CameraRig m_Rig;
        DropPlaneCamera m_PlaneCam;
        DogCompanion m_Dog;
        bool m_DogWasActive;
        System.Random m_AiRng;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;
            m_PlaneCam = GetComponent<DropPlaneCamera>();
            if (m_PlaneCam == null) m_PlaneCam = gameObject.AddComponent<DropPlaneCamera>();
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        IEnumerator Start()
        {
            if (!autoStart) yield break;
            yield return null;   // katılımcıların kaydı ve oyuncu/kamera Start'ları bitsin
            Begin(seed);
        }

        /// <summary>Karakter uçakta veya havada mı (yapay zekâ ve diğer sistemler için).</summary>
        public static bool IsInDrop(GameObject go)
        {
            if (Instance == null || go == null) return false;
            foreach (var e in Instance.m_Entries)
                if (e.transform == go.transform) return e.state != DropState.Landed && e.state != DropState.None;
            return false;
        }

        // ------------------------------------------------------------ başlatma
        public void Begin() => Begin(seed);

        public void Begin(int routeSeed)
        {
            if (Running) return;
            if (routeSeed == 0) routeSeed = Environment.TickCount & 0x7fffffff;
            m_AiRng = new System.Random(routeSeed ^ 0x5C3E);
            if (mapInfo == null && MapRuntime.Instance != null) mapInfo = MapRuntime.Instance.info;
            WorldSize = mapInfo != null ? mapInfo.worldSize : fallbackWorldSize;

            if (plane == null)
            {
                var go = new GameObject("NakliyeUcagi");
                plane = go.AddComponent<DropPlane>();
            }
            plane.speed = planeSpeed;
            var route = DropRoute.Generate(routeSeed, WorldSize, altitude, outsideMargin);
            plane.Begin(route, WorldSize, entryMargin, ejectMargin);
            plane.EnteredMap -= OnEnteredMap; plane.EnteredMap += OnEnteredMap;
            plane.Finished -= OnPlaneFinished; plane.Finished += OnPlaneFinished;

            CollectAndBoard();
            if (m_Entries.Count == 0) { plane.Stop(); Debug.LogWarning("[Atlama] Uçağa binecek katılımcı yok."); return; }
            Running = true;

            if (LocalEntry != null)
            {
                m_Rig = FindFirstObjectByType<CameraRig>();
                if (m_Rig != null)
                {
                    m_Rig.enabled = false;
                    m_PlaneCam.Activate(m_Rig.cam != null ? m_Rig.cam : Camera.main, plane.transform, plane.Heading);
                }
                else if (Camera.main != null) m_PlaneCam.Activate(Camera.main, plane.transform, plane.Heading);
                HideDog(LocalEntry.transform);
            }
            Started?.Invoke();
            Notice?.Invoke("Nakliye uçağı haritaya yaklaşıyor");
        }

        void CollectAndBoard()
        {
            m_Entries.Clear();
            LocalEntry = null;
            var mm = MatchManager.Instance;
            if (mm != null)
                foreach (var p in mm.Participants)
                    if (p != null && !p.IsDead) TryAdd(p.transform, p);
            if (m_Entries.Count == 0)
            {
                var pc = FindFirstObjectByType<PlayerController>();
                if (pc != null) TryAdd(pc.transform, pc.GetComponent<MatchParticipant>());
            }
            int seat = 0;
            foreach (var e in m_Entries) Board(e, seat++);
        }

        void TryAdd(Transform t, MatchParticipant p)
        {
            var motor = t.GetComponent<CharacterMotor>();
            if (motor == null || motor.Mode == MoveMode.Dead) return;
            foreach (var x in m_Entries) if (x.transform == t) return;
            var pc = t.GetComponent<PlayerController>();
            bool local = (p != null && p.isLocalPlayer) || (pc != null && pc.enabled);
            var chute = t.GetComponent<ParachuteController>();
            if (chute == null) chute = t.gameObject.AddComponent<ParachuteController>();
            var e = new Entry
            {
                participant = p, transform = t, motor = motor, chute = chute,
                local = local && LocalEntry == null,
                ai = !local,
            };
            if (e.local) LocalEntry = e;
            m_Entries.Add(e);
        }

        void Board(Entry e, int seat)
        {
            e.state = DropState.Aboard;
            e.originalParent = e.transform.parent;
            foreach (var r in e.transform.GetComponentsInChildren<Renderer>())
                if (r.enabled) { r.enabled = false; e.hidden.Add(r); }
            Suspend(e, true);
            e.motor.SetMode(MoveMode.Seated);
            e.transform.SetParent(plane.Cabin, false);
            e.transform.localPosition = new Vector3(seat % 2 == 0 ? -0.8f : 0.8f, 0f, 6f - (seat / 2) * 0.9f);
            e.transform.localRotation = Quaternion.identity;
            if (e.ai) PlanAi(e);
        }

        void Suspend(Entry e, bool suspend)
        {
            if (suspend)
            {
                e.disabled.Clear();
                AddDisable(e, e.transform.GetComponent<PlayerController>());
                AddDisable(e, e.transform.GetComponent<HealingUser>());
                AddDisable(e, e.transform.GetComponent<ThrowController>());
                AddDisable(e, e.transform.GetComponent<DoorInteractor>());
                AddDisable(e, e.transform.GetComponent<ItemPickup>());
                AddDisable(e, e.transform.GetComponent<UnityEngine.AI.NavMeshAgent>());
            }
            else
            {
                foreach (var b in e.disabled) if (b != null) b.enabled = true;
                e.disabled.Clear();
            }
            foreach (var s in e.transform.GetComponents<IDropSuspendable>()) s.SetDropSuspended(suspend);
        }

        static void AddDisable(Entry e, Behaviour b)
        {
            if (b == null || !b.enabled) return;
            b.enabled = false;
            e.disabled.Add(b);
        }

        /// <summary>Yerel oyuncu olmayan katılımcı için iniş noktası ve atlama anı (tohumlu).</summary>
        void PlanAi(Entry e)
        {
            var r = plane.Route;
            float tAlong = Mathf.Lerp(plane.EntryT + 0.03f, plane.EjectT - 0.03f, (float)m_AiRng.NextDouble());
            Vector2 along = r.PointAt(tAlong);
            Vector2 perp = new Vector2(-r.Dir.y, r.Dir.x);
            float lateral = ((float)m_AiRng.NextDouble() * 2f - 1f) * 450f;
            Vector2 target = along + perp * lateral;
            target.x = Mathf.Clamp(target.x, 120f, WorldSize - 120f);
            target.y = Mathf.Clamp(target.y, 120f, WorldSize - 120f);
            e.aiTarget = new Vector3(target.x, 0f, target.y);
            e.aiJumpT = Mathf.Clamp(r.ParamOf(target), plane.EntryT, plane.EjectT);
        }

        // ------------------------------------------------------------ atlama
        /// <summary>Yerel oyuncu ATLA (buton veya Boşluk). Uçak harita üzerinde değilse reddedilir.</summary>
        public bool RequestLocalJump()
        {
            if (LocalEntry == null || LocalEntry.state != DropState.Aboard) return false;
            if (!plane.OverMap) { Notice?.Invoke("Kapı henüz açılmadı: uçak haritaya giriyor"); return false; }
            Jump(LocalEntry);
            return true;
        }

        /// <summary>Yerel oyuncu PARAŞÜT AÇ.</summary>
        public bool RequestLocalParachute()
        {
            if (LocalEntry == null || LocalEntry.state != DropState.Freefall) return false;
            return LocalEntry.chute.Open();
        }

        public void Jump(Entry e)
        {
            if (e == null || e.state != DropState.Aboard) return;
            int idx = m_Entries.IndexOf(e);
            Vector3 exit = plane.ExitPoint + plane.transform.right * ((idx % 3) - 1) * 1.6f;
            e.transform.SetParent(e.originalParent, true);
            e.motor.Teleport(exit, plane.Heading);
            foreach (var r in e.hidden) if (r != null) r.enabled = true;
            e.hidden.Clear();
            Suspend(e, false);
            e.motor.SetMode(MoveMode.Freefall);
            e.state = DropState.Freefall;
            if (e.local)
            {
                m_PlaneCam.Deactivate();
                if (m_Rig != null)
                {
                    m_Rig.enabled = true;
                    m_Rig.Bind(e.transform);
                    m_Rig.Pitch = 25f;
                }
            }
            Jumped?.Invoke(e);
        }

        void OnEnteredMap() => Notice?.Invoke("Kapı açıldı: ATLA ile atlayabilirsin");

        void OnPlaneFinished()
        {
            // hat bitti: içeride kalan varsa (çıkış payı çok küçükse) son noktadan at
            foreach (var e in m_Entries) if (e.state == DropState.Aboard) Jump(e);
        }

        // ------------------------------------------------------------ takip
        List<FollowCandidate> Candidates()
        {
            var list = new List<FollowCandidate>();
            foreach (var e in m_Entries)
                if (e.participant != null) list.Add(new FollowCandidate(e.Id, e.participant.team, e.participant.IsDead || e.motor.Mode == MoveMode.Dead));
            return list;
        }

        int LeaderId()
        {
            if (LocalEntry == null || LocalEntry.participant == null) return -1;
            return DropFollow.LeaderId(Candidates(), LocalEntry.participant.team, leaderOverrideId);
        }

        static bool SameTeam(Entry a, Entry b) => a.participant != null && b.participant != null && a.participant.team == b.participant.team;

        Entry EntryById(int id)
        {
            foreach (var e in m_Entries) if (e.Id == id) return e;
            return null;
        }

        /// <summary>Takip modunu ayarla. Takip edilecek gerçek bir arkadaş yoksa takip kapanır.</summary>
        public void SetFollow(FollowMode mode)
        {
            if (LocalEntry == null || LocalEntry.participant == null) { Follow = FollowMode.None; FollowTarget = null; return; }
            int id = DropFollow.SelectTarget(Candidates(), LocalEntry.Id, mode, FollowTarget != null ? FollowTarget.Id : -1, leaderOverrideId);
            var t = id >= 0 ? EntryById(id) : null;
            if (mode != FollowMode.None && t == null)
            {
                Notice?.Invoke(mode == FollowMode.Leader ? "Takip edilecek lider yok" : "Takip edilecek takım arkadaşı yok");
                mode = FollowMode.None;
            }
            Follow = mode;
            FollowTarget = mode == FollowMode.None ? null : t;
            Notice?.Invoke(FollowTarget != null ? "Takip: " + FollowTarget.Name : "Takip kapalı");
        }

        /// <summary>Sıradaki takım arkadaşını takip et.</summary>
        public void CycleFollowTeammate()
        {
            if (LocalEntry == null || LocalEntry.participant == null) return;
            int next = DropFollow.NextTeammate(Candidates(), LocalEntry.Id, FollowTarget != null ? FollowTarget.Id : -1);
            var t = next >= 0 ? EntryById(next) : null;
            if (t == null) { Notice?.Invoke("Takip edilecek takım arkadaşı yok"); return; }
            Follow = FollowMode.Teammate;
            FollowTarget = t;
            Notice?.Invoke("Takip: " + t.Name);
        }

        // ------------------------------------------------------------ güncelleme
        void Update()
        {
            if (!Running) return;
            var L = LocalEntry;

            if (L != null && L.state == DropState.Aboard)
            {
                if (!Application.isMobilePlatform) SCInput.UpdateCursorLock();
                if (SCInput.Down(SCAction.Jump)) RequestLocalJump();
                if (Follow != FollowMode.None && FollowTarget != null && FollowTarget.state != DropState.Aboard && plane.OverMap) Jump(L);
            }

            bool eject = plane.PastEject;
            for (int i = 0; i < m_Entries.Count; i++)
            {
                var e = m_Entries[i];
                if (e.transform == null) { e.state = DropState.Landed; continue; }
                switch (e.state)
                {
                    case DropState.Aboard:
                        if (eject)
                        {
                            Jump(e);
                            if (e.local) Notice?.Invoke("Uçak harita dışına çıkıyor: otomatik atladın");
                        }
                        else if (e.ai && plane.T >= e.aiJumpT) Jump(e);
                        break;
                    case DropState.Freefall:
                    case DropState.Parachute:
                        UpdateAirborne(e);
                        break;
                }
            }

            bool any = false;
            foreach (var e in m_Entries) if (e.state != DropState.Landed) { any = true; break; }
            if (!any)
            {
                Running = false;
                Follow = FollowMode.None; FollowTarget = null;
                Finished?.Invoke();
            }
        }

        void UpdateAirborne(Entry e)
        {
            var m = e.motor.Mode;
            if (m == MoveMode.Parachute && e.state == DropState.Freefall)
            {
                e.state = DropState.Parachute;
                if (e.local && e.chute.AutoOpened) Notice?.Invoke("Paraşüt otomatik açıldı");
            }
            if (m == MoveMode.Normal || m == MoveMode.Dead || m == MoveMode.Seated)
            {
                e.state = DropState.Landed;
                if (e.ai) e.motor.SetMoveInput(Vector3.zero, false, false);   // otopilot girişi yerde sürmesin
                if (e.local)
                {
                    RestoreDog(e.transform);
                    Follow = FollowMode.None; FollowTarget = null;
                    if (m == MoveMode.Normal) Notice?.Invoke("Yere indin");
                }
                Landed?.Invoke(e);
                return;
            }

            if (e.ai)
            {
                if (m == MoveMode.Freefall) DropAutopilot.SteerFreefall(e.motor, e.aiTarget, false);
                else DropAutopilot.SteerParachute(e.motor, e.aiTarget);
                return;
            }

            if (e.local && Follow != FollowMode.None && FollowTarget != null && FollowTarget.transform != null)
            {
                // oyuncu kendi yönlendirirse takip bırakılır
                if (SCInput.Move.sqrMagnitude > 0.12f) { Follow = FollowMode.None; FollowTarget = null; Notice?.Invoke("Takip bırakıldı"); return; }
                var t = FollowTarget;
                if (t.state == DropState.Landed) return;
                if (t.state == DropState.Parachute && m == MoveMode.Freefall) { e.chute.Open(); return; }
                int slot = Mathf.Max(0, m_Entries.IndexOf(e));
                Vector3 goal = DropAutopilot.FollowPoint(t.transform, slot);
                if (m == MoveMode.Freefall) DropAutopilot.SteerFreefall(e.motor, goal, true);
                else DropAutopilot.SteerParachute(e.motor, goal);
            }
        }

        // ------------------------------------------------------------ köpek
        void HideDog(Transform owner)
        {
            foreach (var d in FindObjectsByType<DogCompanion>(FindObjectsSortMode.None))
                if (d.owner == owner) { m_Dog = d; break; }
            if (m_Dog == null) return;
            m_DogWasActive = m_Dog.gameObject.activeSelf;
            m_Dog.gameObject.SetActive(false);
        }

        void RestoreDog(Transform owner)
        {
            if (m_Dog == null || !m_DogWasActive) return;
            m_Dog.gameObject.SetActive(true);
            m_Dog.SetOwner(owner);
            m_Dog.SendMessage("WarpNearOwner", SendMessageOptions.DontRequireReceiver);   // sahibin yanına ışınla
            m_Dog = null;
        }
    }
}
