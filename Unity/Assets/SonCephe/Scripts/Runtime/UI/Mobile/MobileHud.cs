using System;
using System.Collections.Generic;
using SonCephe.AI;
using SonCephe.Cameras;
using SonCephe.Core;
using SonCephe.Match;
using SonCephe.UI.Hud;
using SonCephe.Vehicles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SonCephe.UI.Mobile
{
    /// <summary>Bir dokunmatik kontrolün düzen kaydı (güvenli alan içinde normalize konum, ölçek, şeffaflık).</summary>
    [Serializable] public struct HudItemLayout { public string id; public float x, y, scale, alpha; }
    [Serializable] public class HudLayout { public int fingers = 4; public List<HudItemLayout> items = new List<HudItemLayout>(); }

    /// <summary>Kontrol düzenleri: 2-3-4-5 parmak hazır düzenleri ve 3 kayıt yuvası (cihazda kalıcı).</summary>
    public static class HudLayouts
    {
        public const int Slots = 3;
        public static int ActiveSlot { get => PlayerPrefs.GetInt("hudSlot", 0); set { PlayerPrefs.SetInt("hudSlot", Mathf.Clamp(value, 0, Slots - 1)); PlayerPrefs.Save(); } }

        public static HudLayout Load(int slot)
        {
            string json = PlayerPrefs.GetString("hudLayout" + slot, "");
            if (!string.IsNullOrEmpty(json)) { try { var l = JsonUtility.FromJson<HudLayout>(json); if (l != null && l.items.Count > 0) return l; } catch { } }
            return Preset(4);
        }

        public static void Save(int slot, HudLayout l) { PlayerPrefs.SetString("hudLayout" + slot, JsonUtility.ToJson(l)); PlayerPrefs.Save(); }

        static HudItemLayout I(string id, float x, float y, float s = 1f, float a = 0.8f) => new HudItemLayout { id = id, x = x, y = y, scale = s, alpha = a };

        /// <summary>Hazır düzenler. 2 parmak: başparmaklar (sağda ateş+nişan); 3: sol ateş eklenir; 4: eğilme sol üstte; 5: yana eğilme.</summary>
        public static HudLayout Preset(int fingers)
        {
            fingers = Mathf.Clamp(fingers, 2, 5);
            var l = new HudLayout { fingers = fingers };
            var it = l.items;
            it.Add(I("joy", 0.14f, 0.24f, 1f, 0.6f));
            it.Add(I("otokos", 0.14f, 0.52f, 0.8f));
            it.Add(I("canta", 0.04f, 0.08f, 0.8f));
            it.Add(I("ates", 0.86f, 0.26f, 1.25f));
            it.Add(I("nisan", 0.95f, 0.43f, 0.9f));
            it.Add(I("zipla", 0.95f, 0.24f, 0.85f));
            it.Add(I("egil", 0.82f, 0.08f, 0.85f));
            it.Add(I("yat", 0.91f, 0.08f, 0.85f));
            it.Add(I("sarjor", 0.73f, 0.12f, 0.8f));
            it.Add(I("bomba", 0.75f, 0.42f, 0.8f));
            it.Add(I("bicak", 0.68f, 0.28f, 0.75f));
            it.Add(I("etkilesim", 0.62f, 0.5f, 0.85f));
            it.Add(I("kamera", 0.97f, 0.62f, 0.7f));
            it.Add(I("durbun", 0.86f, 0.46f, 0.8f));
            it.Add(I("saglik", 0.62f, 0.08f, 0.8f));
            it.Add(I("silah1", 0.42f, 0.13f, 0.9f));
            it.Add(I("silah2", 0.5f, 0.13f, 0.9f));
            it.Add(I("tabanca", 0.58f, 0.18f, 0.7f));
            if (fingers >= 3) it.Add(I("ates2", 0.08f, 0.6f, 0.85f));
            if (fingers >= 4) { Move(it, "egil", 0.88f, 0.6f); Move(it, "zipla", 0.8f, 0.62f); }
            if (fingers >= 5) { it.Add(I("sol", 0.3f, 0.66f, 0.75f)); it.Add(I("sag", 0.4f, 0.66f, 0.75f)); }
            if (fingers == 2) Move(it, "nisan", 0.78f, 0.3f);
            // araç düzeni (araçtayken görünür)
            it.Add(I("in", 0.62f, 0.5f, 0.9f));
            it.Add(I("arac_bosluk", 0.93f, 0.25f, 1f));
            it.Add(I("arac_turbo", 0.82f, 0.15f, 1f));
            it.Add(I("arac_alcal", 0.93f, 0.08f, 0.9f));
            it.Add(I("koltuk", 0.7f, 0.62f, 0.8f));
            return l;
        }

        static void Move(List<HudItemLayout> it, string id, float x, float y)
        {
            for (int i = 0; i < it.Count; i++) if (it[i].id == id) { var v = it[i]; v.x = x; v.y = y; it[i] = v; }
        }
    }

    public enum HudGroup { Foot, Vehicle, Always }

    /// <summary>
    /// Mobil oyun ekranı: çoklu dokunma (her parmak ayrı), sol joystick (yukarı itince otomatik koşu), sağ tarafta kaydırarak
    /// bakma, ateş butonuyla aynı anda bakma, eylem butonları, silah yuvaları, araç düzenine otomatik geçiş, jiroskop,
    /// yuvarlak mini harita + pusula + atış yönü işaretleri + takım konumları, tam ekran harita ve işaretleme, takım listesi,
    /// kalan oyuncu sayısı, ayarlar ve HUD düzenleme modu.
    /// </summary>
    public class MobileHud : MonoBehaviour
    {
        public static MobileHud Instance { get; private set; }
        [Tooltip("Editörde/masaüstünde de göster (test için)")] public bool forceShow;
        public Map.MapInfoAsset mapInfo;

        RectTransform m_Safe, m_Root;
        readonly Dictionary<string, HudControl> m_Controls = new Dictionary<string, HudControl>();
        HudLayout m_Layout;
        bool m_InVehicle, m_Editing;
        GameObject m_EditBar;
        HudControl m_Selected;
        Slider m_SizeSlider, m_AlphaSlider;
        Text m_SlotText;
        MiniMap m_Mini;
        TeamPanel m_Team;
        Text m_Alive;

        public static bool ShouldShow => Application.isMobilePlatform || (Instance != null && Instance.forceShow);

        void Awake()
        {
            Instance = this;
            if (!Application.isMobilePlatform && !forceShow) { enabled = false; return; }
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
                es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                es.AddComponent<StandaloneInputModule>();
#endif
            }
            Input.multiTouchEnabled = true;
            SCInput.CursorLookEnabled = false;
            Build();
            VehicleInteractor.LocalEntered += OnEntered;
            VehicleInteractor.LocalExited += OnExited;
            SCSettings.Changed += ApplyLayout;
            Combat.CombatEvents.Damaged += OnDamaged;
        }

        void OnDamaged(GameObject victim, Combat.DamageInfo d, float applied)
        {
            if (!SCSettings.Vibration || applied < 8f || victim == null) return;
            var mp = victim.GetComponent<MatchParticipant>();
            if (mp == null || !mp.isLocalPlayer) return;
#if UNITY_IOS || UNITY_ANDROID
            Handheld.Vibrate();
#endif
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            VehicleInteractor.LocalEntered -= OnEntered;
            VehicleInteractor.LocalExited -= OnExited;
            SCSettings.Changed -= ApplyLayout;
            Combat.CombatEvents.Damaged -= OnDamaged;
            SCInput.ClearVirtual();
        }

        void OnEntered(Vehicle v) { m_InVehicle = true; RefreshVehicleLabels(v); UpdateGroups(); }
        void OnExited(Vehicle v) { m_InVehicle = false; UpdateGroups(); }

        // ------------------------------------------------------------ kurulum
        void Build()
        {
            m_Safe = UIKit.Canvas("MobilHUD", 30, transform);
            m_Root = UIKit.Stretch(m_Safe, "Kontroller");

            // bakış alanı: ekranın sağ %60'ı (butonların altında)
            var look = UIKit.Img(m_Root, "BakisAlani", new Color(0, 0, 0, 0), new Vector2(0.4f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero, true);
            look.rectTransform.offsetMin = look.rectTransform.offsetMax = Vector2.zero;
            look.gameObject.AddComponent<TouchLookArea>();

            var joy = new GameObject("joy", typeof(RectTransform)).AddComponent<TouchJoystick>();
            Register(joy.Build(m_Root), HudGroup.Always);

            Btn("otokos", "OTO\nKOŞU", SCAction.AutoRun, false, HudGroup.Foot);
            Btn("canta", "ÇANTA", SCAction.Inventory, false, HudGroup.Always);
            var fire = Btn("ates", "ATEŞ", SCAction.Fire, true, HudGroup.Always, 150f);
            fire.lookWhileHeld = true;
            var fire2 = Btn("ates2", "ATEŞ", SCAction.Fire, true, HudGroup.Foot, 120f);
            fire2.lookWhileHeld = true;
            Btn("nisan", "NİŞAN", SCAction.Aim, true, HudGroup.Foot);
            Btn("zipla", "ZIPLA", SCAction.Jump, true, HudGroup.Foot);
            Btn("egil", "EĞİL", SCAction.Crouch, false, HudGroup.Foot);
            Btn("yat", "YAT", SCAction.Prone, false, HudGroup.Foot);
            Btn("sarjor", "ŞARJÖR", SCAction.Reload, false, HudGroup.Foot);
            Btn("bomba", "BOMBA", SCAction.Grenade, false, HudGroup.Foot);
            Btn("bicak", "BIÇAK", SCAction.Knife, false, HudGroup.Foot);
            Btn("etkilesim", "AL / AÇ", SCAction.Interact, false, HudGroup.Foot);
            Btn("kamera", "FPP\nTPP", SCAction.CameraToggle, false, HudGroup.Always);
            Btn("durbun", "DÜRBÜN", SCAction.Aim, false, HudGroup.Foot);
            Btn("sol", "◄ EĞİL", SCAction.LeanLeft, true, HudGroup.Foot);
            Btn("sag", "EĞİL ►", SCAction.LeanRight, true, HudGroup.Foot);
            Btn("silah1", "1", SCAction.Primary, false, HudGroup.Foot, 96f);
            Btn("silah2", "2", SCAction.Secondary, false, HudGroup.Foot, 96f);
            Btn("tabanca", "TABANCA", SCAction.Pistol, false, HudGroup.Foot, 80f);
            var heal = Btn("saglik", "SAĞLIK", SCAction.Pause, false, HudGroup.Foot);
            heal.onTap = () => { var h = FindLocal<Healing.HealingUser>(); if (h != null) h.UseBest(); };
            Btn("in", "İN", SCAction.Interact, false, HudGroup.Vehicle);
            Btn("arac_bosluk", "EL FRENİ", SCAction.Jump, true, HudGroup.Vehicle);
            Btn("arac_turbo", "TURBO", SCAction.Sprint, true, HudGroup.Vehicle);
            Btn("arac_alcal", "ALÇAL", SCAction.Crouch, true, HudGroup.Vehicle);
            var seat = Btn("koltuk", "KOLTUK", SCAction.Pause, false, HudGroup.Vehicle);
            seat.onTap = () =>
            {
                var vi = VehicleInteractor.Local;
                if (vi == null || vi.Current == null) return;
                int n = vi.Current.Seats.Count, cur = vi.Current.SeatOf(vi.motor);
                for (int k = 1; k < n; k++) if (vi.RequestSeat((cur + k) % n)) break;
            };

            // üst bilgi: mini harita (sağ üst), takım (sol üst), kalan oyuncu, ayarlar
            m_Mini = new GameObject("MiniHarita", typeof(RectTransform)).AddComponent<MiniMap>();
            m_Mini.Build(m_Safe, mapInfo);
            m_Team = new GameObject("Takim", typeof(RectTransform)).AddComponent<TeamPanel>();
            m_Team.Build(m_Safe);
            m_Alive = UIKit.Txt(m_Safe, "Kalan", "", 24, TextAnchor.MiddleRight, UIKit.TextCol, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-300f, -40f), new Vector2(180f, 34f), true);
            UIKit.Btn(m_Safe, "Ayarlar", "⚙", () => SettingsScreen.Open(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -300f), new Vector2(64f, 64f));

            BuildEditBar();
            m_Layout = HudLayouts.Load(HudLayouts.ActiveSlot);
            ApplyLayout();
            UpdateGroups();
        }

        Player.PlayerController m_Pc; CameraRig m_RigC; float m_PcT, m_RigT;
        // sahne araması pahalıdır: bulunan nesne kapanana kadar saklanır, bulunamazsa saniyede en çok dört kez aranır
        internal Player.PlayerController Pc() { if ((m_Pc == null || !m_Pc.isActiveAndEnabled) && Time.unscaledTime >= m_PcT) { m_PcT = Time.unscaledTime + 0.25f; m_Pc = FindFirstObjectByType<Player.PlayerController>(); } return m_Pc; }
        CameraRig Rig() { if (m_RigC == null && Time.unscaledTime >= m_RigT) { m_RigT = Time.unscaledTime + 0.25f; m_RigC = FindFirstObjectByType<CameraRig>(); } return m_RigC; }

        static T FindLocal<T>() where T : Component
        {
            var mm = MatchManager.Instance;
            if (mm != null) foreach (var p in mm.Participants) if (p != null && p.isLocalPlayer) { var c = p.GetComponent<T>(); if (c != null) return c; }
            var pc = FindFirstObjectByType<Player.PlayerController>();
            return pc != null ? pc.GetComponent<T>() : null;
        }

        HudButton Btn(string id, string label, SCAction action, bool hold, HudGroup g, float size = 104f)
        {
            var b = new GameObject(id, typeof(RectTransform)).AddComponent<HudButton>();
            b.Build(m_Root, label, action, hold, size);
            Register(b, g);
            return b;
        }

        void Register(HudControl c, HudGroup g) { c.id = c.gameObject.name; c.group = g; c.hud = this; m_Controls[c.id] = c; }

        void RefreshVehicleLabels(Vehicle v)
        {
            bool air = v != null && (v.spec.kind == VehicleKind.Helicopter || v.spec.kind == VehicleKind.Airplane);
            if (m_Controls.TryGetValue("arac_bosluk", out var a)) ((HudButton)a).SetLabel(v != null && v.spec.kind == VehicleKind.Helicopter ? "YÜKSEL" : "EL FRENİ");
            if (m_Controls.TryGetValue("arac_turbo", out var b)) ((HudButton)b).SetLabel(air ? (v.spec.kind == VehicleKind.Airplane ? "GAZ" : "YÜKSEL") : "TURBO");
            if (m_Controls.TryGetValue("arac_alcal", out var c)) c.gameObject.SetActive(air);
        }

        public void ApplyLayout()
        {
            if (m_Layout == null) return;
            foreach (var c in m_Controls.Values) c.present = false;
            foreach (var it in m_Layout.items)
                if (m_Controls.TryGetValue(it.id, out var c)) { c.present = true; c.SetLayout(it); }
            UpdateGroups();
        }

        void UpdateGroups()
        {
            bool inDrop = false;
            var pc = Pc();
            if (pc != null) inDrop = Drop.DropDirector.IsInDrop(pc.gameObject);
            foreach (var c in m_Controls.Values)
            {
                bool show = c.present && !inDrop && (m_Editing || c.group == HudGroup.Always || (c.group == HudGroup.Vehicle) == m_InVehicle);
                if (c.id == "arac_alcal" && m_InVehicle && !m_Editing)
                {
                    var v = VehicleInteractor.Local != null ? VehicleInteractor.Local.Current : null;
                    show &= v != null && (v.spec.kind == VehicleKind.Helicopter || v.spec.kind == VehicleKind.Airplane);
                }
                if (c.gameObject.activeSelf != show) { c.gameObject.SetActive(show); if (!show) c.ReleaseAll(); }
            }
        }

        float m_GroupTimer;
        int m_cAlive = int.MinValue;

        void Update()
        {
            if ((m_GroupTimer -= Time.unscaledDeltaTime) <= 0f) { m_GroupTimer = 0.25f; UpdateGroups(); }
            if (!m_Editing && !SCInput.BlockGameplay) SCInput.CursorLookEnabled = false;   // dokunmatikte fare bakışı kapalı
            UpdateGyro();
            var mm = MatchManager.Instance;
            if (UIKit.Changed(ref m_cAlive, mm != null ? mm.AliveCount : -1)) m_Alive.text = mm != null ? "Kalan: " + m_cAlive : "";
            if (m_Controls.TryGetValue("otokos", out var ar))
            {
                var pc = Pc();
                ((HudButton)ar).SetActiveLook(pc != null && pc.AutoRun);
            }
        }

        // ------------------------------------------------------------ jiroskop
        bool m_GyroOn;
        void UpdateGyro()
        {
            var mode = SCSettings.Gyro;
            var rig = Rig();
            bool want = mode == GyroMode.Always || (mode == GyroMode.AimOnly && rig != null && rig.Aiming);
            Vector3 rate = Vector3.zero;
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            var g = UnityEngine.InputSystem.Gyroscope.current;
            if (g != null)
            {
                if (want && !g.enabled) UnityEngine.InputSystem.InputSystem.EnableDevice(g);
                if (!want && g.enabled && m_GyroOn) UnityEngine.InputSystem.InputSystem.DisableDevice(g);
                if (want && g.enabled) rate = g.angularVelocity.ReadValue();
            }
#else
            if (SystemInfo.supportsGyroscope)
            {
                Input.gyro.enabled = want;
                if (want) rate = Input.gyro.rotationRateUnbiased;
            }
#endif
            m_GyroOn = want;
            if (!want || rig == null) return;
            // rad/sn → piksel eşdeğeri (kamera hassasiyeti ile çarpılmadan önce): yatay telefonda y ekseni sağa-sola
            float k = Mathf.Rad2Deg * Time.deltaTime * SCSettings.GyroSensitivity / Mathf.Max(0.0001f, rig.degreesPerPixel * Mathf.Max(0.05f, SCSettings.CameraSensitivity));
            SCInput.AddVirtualLook(new Vector2(-rate.y, rate.x) * k);
        }

        // ------------------------------------------------------------ HUD düzenleme
        public bool Editing => m_Editing;

        public void BeginEdit()
        {
            m_Editing = true; m_EditBar.SetActive(true);
            UIKit.SetMenuMode(true);
            RefreshSlotText();
            UpdateGroups();
        }

        void EndEdit(bool save)
        {
            if (save) { CollectLayout(); HudLayouts.Save(HudLayouts.ActiveSlot, m_Layout); }
            else m_Layout = HudLayouts.Load(HudLayouts.ActiveSlot);
            m_Editing = false; m_EditBar.SetActive(false); m_Selected = null;
            UIKit.SetMenuMode(false);
            SCInput.CursorLookEnabled = false;
            ApplyLayout();
        }

        void CollectLayout()
        {
            m_Layout.items.Clear();
            foreach (var c in m_Controls.Values) if (c.present) m_Layout.items.Add(c.GetLayout());
        }

        public void Select(HudControl c)
        {
            m_Selected = c;
            if (c == null) return;
            m_SizeSlider.SetValueWithoutNotify(c.Scale);
            m_AlphaSlider.SetValueWithoutNotify(c.Alpha);
        }

        void RefreshSlotText() { m_SlotText.text = "Düzen " + (HudLayouts.ActiveSlot + 1) + " · " + m_Layout.fingers + " parmak"; }

        void BuildEditBar()
        {
            var bar = UIKit.Img(m_Safe, "DuzenlemeCubugu", UIKit.Dark, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(1500f, 130f), true);
            m_EditBar = bar.gameObject;
            var r = bar.rectTransform;
            m_SlotText = UIKit.Txt(r, "Yuva", "", 22, TextAnchor.MiddleLeft, UIKit.Gold, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(150f, -30f), new Vector2(280f, 40f), true);
            float x = 320f;
            for (int i = 0; i < HudLayouts.Slots; i++)
            {
                int s = i;
                UIKit.Btn(r, "Yuva" + (i + 1), "DÜZEN " + (i + 1), () => { CollectLayout(); HudLayouts.Save(HudLayouts.ActiveSlot, m_Layout); HudLayouts.ActiveSlot = s; m_Layout = HudLayouts.Load(s); ApplyLayout(); RefreshSlotText(); },
                    new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, -30f), new Vector2(120f, 44f)); x += 130f;
            }
            for (int f = 2; f <= 5; f++)
            {
                int ff = f;
                UIKit.Btn(r, "Parmak" + f, f + " PARMAK", () => { m_Layout = HudLayouts.Preset(ff); ApplyLayout(); RefreshSlotText(); },
                    new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, -30f), new Vector2(120f, 44f)); x += 130f;
            }
            UIKit.Btn(r, "Kaydet", "KAYDET", () => EndEdit(true), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-230f, -30f), new Vector2(140f, 44f), true);
            UIKit.Btn(r, "Iptal", "İPTAL", () => EndEdit(false), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-80f, -30f), new Vector2(140f, 44f));
            UIKit.Txt(r, "BoyutY", "Boyut", 20, TextAnchor.MiddleLeft, UIKit.TextCol, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(80f, 32f), new Vector2(120f, 30f));
            m_SizeSlider = SettingsScreen.MakeSlider(r, "Boyut", new Vector2(0f, 0f), new Vector2(380f, 32f), 0.5f, 2f, v => { if (m_Selected != null) m_Selected.SetScale(v); });
            UIKit.Txt(r, "SeffafY", "Şeffaflık", 20, TextAnchor.MiddleLeft, UIKit.TextCol, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(680f, 32f), new Vector2(140f, 30f));
            m_AlphaSlider = SettingsScreen.MakeSlider(r, "Seffaflik", new Vector2(0f, 0f), new Vector2(980f, 32f), 0.15f, 1f, v => { if (m_Selected != null) m_Selected.SetAlpha(v); });
            m_EditBar.SetActive(false);
        }
    }

    /// <summary>Düzenlenebilir HUD öğesi (konum/boyut/şeffaflık; düzenleme modunda sürüklenir).</summary>
    public abstract class HudControl : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [NonSerialized] public string id;
        [NonSerialized] public HudGroup group;
        [NonSerialized] public MobileHud hud;
        [NonSerialized] public bool present;
        protected RectTransform m_Rt;
        protected CanvasGroup m_Cg;
        public float Scale { get; private set; } = 1f;
        public float Alpha => m_Cg != null ? m_Cg.alpha : 1f;

        protected void InitRect(RectTransform parent, float size)
        {
            m_Rt = (RectTransform)transform;
            m_Rt.SetParent(parent, false);
            m_Rt.anchorMin = m_Rt.anchorMax = Vector2.zero;
            m_Rt.pivot = new Vector2(0.5f, 0.5f);
            m_Rt.sizeDelta = new Vector2(size, size);
            m_Cg = gameObject.AddComponent<CanvasGroup>();
        }

        public void SetLayout(HudItemLayout l)
        {
            var parent = (RectTransform)m_Rt.parent;
            Vector2 ps = parent.rect.size;
            m_Rt.anchorMin = m_Rt.anchorMax = new Vector2(l.x, l.y);
            m_Rt.anchoredPosition = Vector2.zero;
            SetScale(l.scale <= 0f ? 1f : l.scale);
            SetAlpha(l.alpha <= 0f ? 0.8f : l.alpha);
        }

        public HudItemLayout GetLayout()
        {
            var parent = (RectTransform)m_Rt.parent;
            Vector2 ps = parent.rect.size;
            Vector2 a = m_Rt.anchorMin + new Vector2(ps.x > 0 ? m_Rt.anchoredPosition.x / ps.x : 0f, ps.y > 0 ? m_Rt.anchoredPosition.y / ps.y : 0f);
            return new HudItemLayout { id = id, x = Mathf.Clamp01(a.x), y = Mathf.Clamp01(a.y), scale = Scale, alpha = Alpha };
        }

        public void SetScale(float s) { Scale = s; m_Rt.localScale = Vector3.one * s; }
        public void SetAlpha(float a) { if (m_Cg != null) m_Cg.alpha = a; }
        public virtual void ReleaseAll() { }

        public void OnPointerDown(PointerEventData e) { if (hud != null && hud.Editing) { hud.Select(this); return; } Down(e); }
        public void OnPointerUp(PointerEventData e) { if (hud != null && hud.Editing) return; Up(e); }
        public void OnDrag(PointerEventData e)
        {
            if (hud != null && hud.Editing)
            {
                var canvas = GetComponentInParent<Canvas>();
                m_Rt.anchoredPosition += e.delta / (canvas != null ? canvas.scaleFactor : 1f);
                return;
            }
            Drag(e);
        }
        protected abstract void Down(PointerEventData e);
        protected abstract void Up(PointerEventData e);
        protected virtual void Drag(PointerEventData e) { }
    }

    /// <summary>Basılı tutulan veya dokunulan eylem butonu. Ateş butonu basılıyken kaydırma bakış verir.</summary>
    public class HudButton : HudControl
    {
        public SCAction action;
        public bool hold;
        public bool lookWhileHeld;
        public Action onTap;
        Image m_Bg; Text m_Label; int m_Pointer = int.MinValue;

        public void Build(RectTransform parent, string label, SCAction a, bool isHold, float size)
        {
            InitRect(parent, size);
            action = a; hold = isHold;
            m_Bg = gameObject.AddComponent<Image>();
            m_Bg.sprite = MiniMap.CircleSprite; m_Bg.color = new Color(0.08f, 0.09f, 0.1f, 0.55f);
            var ring = UIKit.Img(m_Rt, "Halka", new Color(UIKit.Gold.r, UIKit.Gold.g, UIKit.Gold.b, 0.5f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            ring.sprite = MiniMap.RingSprite; ring.rectTransform.offsetMin = ring.rectTransform.offsetMax = Vector2.zero;
            m_Label = UIKit.Txt(m_Rt, "Yazi", label, Mathf.RoundToInt(size * 0.2f), TextAnchor.MiddleCenter, UIKit.TextCol, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            m_Label.rectTransform.offsetMin = m_Label.rectTransform.offsetMax = Vector2.zero;
        }

        public void SetLabel(string s) { if (m_Label != null) m_Label.text = s; }
        public void SetActiveLook(bool on) { if (m_Bg != null) m_Bg.color = on ? new Color(0.6f, 0.45f, 0.1f, 0.75f) : new Color(0.08f, 0.09f, 0.1f, 0.55f); }

        protected override void Down(PointerEventData e)
        {
            if (m_Pointer != int.MinValue) return;
            m_Pointer = e.pointerId;
            m_Bg.color = new Color(0.45f, 0.35f, 0.1f, 0.75f);
            if (onTap != null) { onTap(); return; }
            if (hold) SCInput.PressVirtual(action); else SCInput.TapVirtual(action);
            if (SCSettings.Vibration && Application.isMobilePlatform && action == SCAction.Fire) { /* ateşte titreşim yok: pil */ }
        }

        protected override void Up(PointerEventData e)
        {
            if (e.pointerId != m_Pointer) return;
            ReleaseAll();
        }

        protected override void Drag(PointerEventData e)
        {
            if (!lookWhileHeld || e.pointerId != m_Pointer) return;
            float ratio = SCSettings.FireSensitivity / Mathf.Max(0.05f, SCSettings.CameraSensitivity);
            SCInput.AddVirtualLook(e.delta * ratio);
        }

        public override void ReleaseAll()
        {
            if (m_Pointer == int.MinValue) return;
            m_Pointer = int.MinValue;
            if (m_Bg != null) m_Bg.color = new Color(0.08f, 0.09f, 0.1f, 0.55f);
            if (hold && onTap == null) SCInput.ReleaseVirtual(action);
        }

        void OnDisable() => ReleaseAll();
    }

    /// <summary>Sol alt hareket joystick'i: dokunulan yerde belirir; yukarı sınırın ötesine itince otomatik koşu açılır.</summary>
    public class TouchJoystick : HudControl
    {
        RectTransform m_Base, m_Knob;
        int m_Pointer = int.MinValue;
        Vector2 m_Start;
        const float Radius = 110f;

        public TouchJoystick Build(RectTransform parent)
        {
            InitRect(parent, 300f);
            var hit = gameObject.AddComponent<Image>(); hit.color = new Color(0, 0, 0, 0);
            m_Base = UIKit.Img(m_Rt, "Taban", new Color(1f, 1f, 1f, 0.18f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(Radius * 2f, Radius * 2f)).rectTransform;
            m_Base.GetComponent<Image>().sprite = MiniMap.RingSprite;
            m_Knob = UIKit.Img(m_Base, "Topuz", new Color(0.96f, 0.76f, 0.26f, 0.6f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(90f, 90f)).rectTransform;
            m_Knob.GetComponent<Image>().sprite = MiniMap.CircleSprite;
            return this;
        }

        protected override void Down(PointerEventData e)
        {
            if (m_Pointer != int.MinValue) return;
            m_Pointer = e.pointerId;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Rt, e.position, e.pressEventCamera, out m_Start);
            m_Base.anchoredPosition = m_Start;
            var pc = AliPlayer();
            // yeni dokunuş koşu kilidini bırakır (yatarken kilit yalnız sürünme hızıdır, kalır)
            if (pc != null && pc.AutoRun && pc.motor.Stance != Character.Stance.Prone) SCInput.TapVirtual(SCAction.AutoRun);
            Drag(e);
        }

        protected override void Drag(PointerEventData e)
        {
            if (e.pointerId != m_Pointer) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Rt, e.position, e.pressEventCamera, out var p);
            Vector2 d = (p - m_Start) / Scale;
            Vector2 v = Vector2.ClampMagnitude(d / Radius, 1f);
            m_Knob.anchoredPosition = v * Radius;
            SCInput.SetVirtualMove(v);
            if (AliPlayer() != null)
            {
                // Ali: topuz yukarıdaki çentiğe itilince koşar; yarım itiş koşturmaz
                float edge = Radius * (m_Notch ? 1.2f : 1.35f);
                SetNotch(d.y > edge && Mathf.Abs(d.x) < d.y * 0.75f);
                return;
            }
            if (d.y > Radius * 1.6f && Mathf.Abs(d.x) < Radius)
            {
                var pc = (MobileHud.Instance != null ? MobileHud.Instance.Pc() : null);
                if (pc != null && !pc.AutoRun) SCInput.TapVirtual(SCAction.AutoRun);
            }
        }

        protected override void Up(PointerEventData e)
        {
            if (e.pointerId != m_Pointer) return;
            // çentikte bırakılırsa hızlı koşu kilitlenir (sıyırıp geçme sayılmaz)
            var pc = AliPlayer();
            if (NotchHeld && pc != null && !pc.AutoRun && pc.motor.Stance != Character.Stance.Prone) SCInput.TapVirtual(SCAction.AutoRun);
            ReleaseAll();
        }

        bool m_Notch, m_NotchPressed;
        /// <summary>Çentikte kısa süre tutulunca koşar; değip geçmek koşturmaz.</summary>
        bool NotchHeld => m_Notch && Time.unscaledTime - m_NotchAt > 0.18f;
        float m_NotchAt;

        /// <summary>Yerel oyuncu Ali ise denetleyicisi, değilse null (öteki karakterlerde joystick eskisi gibi).</summary>
        static Player.PlayerController AliPlayer()
        {
            var pc = MobileHud.Instance != null ? MobileHud.Instance.Pc() : null;
            return pc != null && pc.motor != null && pc.motor.ali != null ? pc : null;
        }

        void SetNotch(bool on)
        {
            if (on == m_Notch) return;
            m_Notch = on;
            if (on) m_NotchAt = Time.unscaledTime;
            else if (m_NotchPressed) { m_NotchPressed = false; SCInput.ReleaseVirtual(SCAction.Sprint); }
        }

        void Update()
        {
            // başka bir düğme koşuyu zaten basılı tutuyorsa ona dokunulmaz
            if (m_NotchPressed || !NotchHeld || SCInput.Held(SCAction.Sprint)) return;
            m_NotchPressed = true;
            SCInput.PressVirtual(SCAction.Sprint);
        }

        public override void ReleaseAll()
        {
            m_Pointer = int.MinValue;
            SetNotch(false);
            if (m_Knob != null) m_Knob.anchoredPosition = Vector2.zero;
            if (m_Base != null) m_Base.anchoredPosition = Vector2.zero;
            SCInput.SetVirtualMove(Vector2.zero);
        }

        void OnDisable() => ReleaseAll();
    }

    /// <summary>Ekranın sağ tarafında kaydırarak etrafa bakma (her parmak ayrı izlenir).</summary>
    public class TouchLookArea : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        readonly HashSet<int> m_Pointers = new HashSet<int>();
        public void OnPointerDown(PointerEventData e) { if (MobileHud.Instance != null && MobileHud.Instance.Editing) { MobileHud.Instance.Select(null); return; } m_Pointers.Add(e.pointerId); }
        public void OnPointerUp(PointerEventData e) => m_Pointers.Remove(e.pointerId);
        public void OnDrag(PointerEventData e) { if (m_Pointers.Contains(e.pointerId)) SCInput.AddVirtualLook(e.delta); }
    }

    /// <summary>Yuvarlak mini harita (yukarıdan ortografik kamera), pusula, atış yönü işaretleri, takım arkadaşları; dokununca tam ekran harita ve işaret koyma.</summary>
    public class MiniMap : MonoBehaviour, IPointerClickHandler
    {
        static Sprite s_Circle, s_Ring;
        public static Sprite CircleSprite => s_Circle ??= MakeCircle(false);
        public static Sprite RingSprite => s_Ring ??= MakeCircle(true);
        public static Vector3? Marker { get; set; }

        Camera m_Cam; RenderTexture m_Rt; RawImage m_Img; Text m_Compass; RectTransform m_Root, m_Dots, m_Full;
        Map.MapInfoAsset m_Info;
        readonly List<Image> m_DotPool = new List<Image>();
        readonly List<AINoise.Noise> m_Noises = new List<AINoise.Noise>();
        const float Size = 260f, Range = 120f;

        static Sprite MakeCircle(bool ring)
        {
            const int n = 128;
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                    float a = ring ? Mathf.Clamp01(1f - Mathf.Abs(d - 0.93f) * 25f) : Mathf.Clamp01((1f - d) * 40f);
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
        }

        public void Build(RectTransform safe, Map.MapInfoAsset info)
        {
            m_Info = info;
            m_Root = (RectTransform)transform;
            m_Root.SetParent(safe, false);
            m_Root.anchorMin = m_Root.anchorMax = new Vector2(1f, 1f); m_Root.pivot = new Vector2(1f, 1f);
            m_Root.anchoredPosition = new Vector2(-20f, -20f); m_Root.sizeDelta = new Vector2(Size, Size);
            var mask = gameObject.AddComponent<Image>(); mask.sprite = CircleSprite; mask.color = Color.white;
            gameObject.AddComponent<Mask>().showMaskGraphic = false;
            m_Rt = new RenderTexture(256, 256, 16) { name = "MiniHarita" };
            m_Img = UIKit.Stretch(m_Root, "Goruntu").gameObject.AddComponent<RawImage>();
            m_Img.texture = m_Rt; m_Img.raycastTarget = true;
            m_Dots = UIKit.Stretch(m_Root, "Isaretler");
            var frame = UIKit.Img(safe, "MiniCerceve", UIKit.Gold, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20f - Size / 2f, -20f - Size / 2f), new Vector2(Size + 8f, Size + 8f));
            frame.sprite = RingSprite;
            m_Compass = UIKit.Txt(safe, "Pusula", "", 22, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20f - Size / 2f, -Size - 40f), new Vector2(Size, 30f), true);

            var cg = new GameObject("MiniHaritaKamerasi");
            cg.transform.SetParent(transform, false);
            m_Cam = cg.AddComponent<Camera>();
            m_Cam.orthographic = true; m_Cam.orthographicSize = Range; m_Cam.targetTexture = m_Rt;
            m_Cam.clearFlags = CameraClearFlags.SolidColor; m_Cam.backgroundColor = new Color(0.12f, 0.13f, 0.12f);
            m_Cam.farClipPlane = 400f; m_Cam.useOcclusionCulling = false;
            m_Cam.cullingMask = Core.SCLayers.EnvironmentMask;
            // yukarıdan küçük görüntüde gölge, son işleme ve derinlik kopyası görünmez; mobilde ikinci kameranın yükü azalır
            if (Performance.PerfState.Mobile) Performance.UrpAccess.StripCamera(m_Cam);

            m_Full = UIKit.Stretch(safe, "TamHarita");
            var bg = m_Full.gameObject.AddComponent<Image>(); bg.color = new Color(0f, 0f, 0f, 0.85f);
            var fullImg = UIKit.Rect(m_Full, "Harita", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900f, 900f)).gameObject.AddComponent<RawImage>();
            fullImg.texture = info != null && info.mapTexture != null ? (Texture)info.mapTexture : m_Rt;
            fullImg.gameObject.AddComponent<FullMapClick>().Init(this, info);
            UIKit.Btn(m_Full, "Kapat", "KAPAT", () => m_Full.gameObject.SetActive(false), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-110f, -50f), new Vector2(160f, 56f), true);
            UIKit.Btn(m_Full, "IsaretSil", "İŞARETİ SİL", () => Marker = null, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-110f, -120f), new Vector2(200f, 56f));
            UIKit.Txt(m_Full, "Ipucu", "Haritaya dokunarak işaret koyun", 22, TextAnchor.MiddleCenter, UIKit.TextCol, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(600f, 30f));
            m_Full.gameObject.SetActive(false);
        }

        public void OnPointerClick(PointerEventData e) { if (MobileHud.Instance == null || !MobileHud.Instance.Editing) m_Full.gameObject.SetActive(true); }

        void OnDestroy() { if (m_Rt != null) m_Rt.Release(); }

        int m_Frame, m_cYaw = int.MinValue;
        float m_NextShot, m_ShotYaw; Vector3 m_ShotPos; bool m_Static;
        const float Margin = 1.08f;   // seyrek çizimde kaydırma payı: çember kenarında boşluk görünmesin

        /// <summary>
        /// Harita görüntüsü. Masaüstünde önceki gibi 3 karede bir çizilir. Mobilde saniyede PerfState.MinimapHz kez çizilir;
        /// aradaki karelerde son görüntü kaydırılıp döndürülür, böylece seyrek çizim gözle fark edilmez.
        /// Profilde açılırsa (minimapTextureUpToLevel) kamera hiç kullanılmaz, hazır harita görselinin ilgili parçası gösterilir.
        /// </summary>
        void UpdateImage(Vector3 p, float yaw)
        {
            bool still = Performance.PerfState.Mobile && Performance.PerfState.MinimapTexture && m_Info != null && m_Info.mapTexture != null;
            if (still != m_Static)
            {
                m_Static = still; m_Img.texture = still ? (Texture)m_Info.mapTexture : m_Rt;
                m_Img.uvRect = new Rect(0f, 0f, 1f, 1f); m_NextShot = 0f;
            }
            var rt = m_Img.rectTransform;
            if (still)
            {
                m_Cam.enabled = false;
                float w = Mathf.Max(1f, m_Info.worldSize), s = Range * 2f * 1.42f / w;   // dönünce köşeler boş kalmasın: köşegen kadar geniş parça
                m_Img.uvRect = new Rect(p.x / w - s * 0.5f, p.z / w - s * 0.5f, s, s);
                rt.localScale = Vector3.one * 1.42f; rt.anchoredPosition = Vector2.zero; rt.localRotation = Quaternion.Euler(0f, 0f, yaw);
                return;
            }
            float hz = Performance.PerfState.MinimapHz;
            if (!Performance.PerfState.Mobile || hz <= 0f)
            {
                m_Cam.enabled = (m_Frame++ % 3) == 0;
                m_Cam.transform.SetPositionAndRotation(new Vector3(p.x, p.y + 150f, p.z), Quaternion.Euler(90f, yaw, 0f));
                return;
            }
            bool shoot = Time.unscaledTime >= m_NextShot || (p - m_ShotPos).sqrMagnitude > 12f * 12f;
            m_Cam.enabled = shoot;
            if (shoot)
            {
                m_NextShot = Time.unscaledTime + 1f / hz;
                m_ShotPos = p; m_ShotYaw = yaw;
                m_Cam.orthographicSize = Range * Margin; rt.localScale = Vector3.one * Margin;
                m_Cam.transform.SetPositionAndRotation(new Vector3(p.x, p.y + 150f, p.z), Quaternion.Euler(90f, yaw, 0f));
            }
            Vector3 d = Quaternion.Euler(0f, -yaw, 0f) * (m_ShotPos - p);
            rt.anchoredPosition = new Vector2(d.x, d.z) / Range * (Size * 0.5f);
            rt.localRotation = Quaternion.Euler(0f, 0f, yaw - m_ShotYaw);
        }

        void LateUpdate()
        {
            var view = Camera.main;
            if (view == null || m_Cam == null) return;
            float yaw = view.transform.eulerAngles.y;
            Vector3 p = view.transform.position;
            UpdateImage(p, yaw);
            if (UIKit.Changed(ref m_cYaw, Mathf.RoundToInt(Mathf.Repeat(yaw, 360f)))) m_Compass.text = CompassText(yaw);

            int used = 0;
            var mm = MatchManager.Instance;
            MatchParticipant me = null;
            if (mm != null) foreach (var q in mm.Participants) if (q != null && q.isLocalPlayer) me = q;
            if (mm != null && me != null)
                foreach (var q in mm.Participants)
                    if (q != null && q != me && q.team == me.team && !q.IsDead) Dot(ref used, q.transform.position, p, yaw, new Color(0.3f, 0.8f, 1f), 14f);
            AINoise.Recent(2.5f, m_Noises);
            foreach (var n in m_Noises)
                if (n.source != null && (me == null || n.source != me.gameObject) && n.radius >= 100f && (n.position - p).sqrMagnitude < 250f * 250f)
                    Dot(ref used, n.position, p, yaw, new Color(1f, 0.25f, 0.2f), 12f, true);
            if (Marker.HasValue) Dot(ref used, Marker.Value, p, yaw, UIKit.Gold, 18f, true);
            Dot(ref used, p, p, yaw, Color.white, 16f);
            for (int i = used; i < m_DotPool.Count; i++) m_DotPool[i].enabled = false;
        }

        void Dot(ref int used, Vector3 world, Vector3 center, float yaw, Color c, float size, bool clampToEdge = false)
        {
            Vector3 d = Quaternion.Euler(0f, -yaw, 0f) * (world - center);
            Vector2 uv = new Vector2(d.x, d.z) / Range * (Size * 0.5f);
            if (uv.magnitude > Size * 0.47f) { if (!clampToEdge) return; uv = uv.normalized * Size * 0.47f; }
            if (used >= m_DotPool.Count)
            {
                var img = UIKit.Img(m_Dots, "Nokta", c, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size));
                img.sprite = CircleSprite; m_DotPool.Add(img);
            }
            var im = m_DotPool[used++];
            im.enabled = true; im.color = c; im.rectTransform.sizeDelta = new Vector2(size, size); im.rectTransform.anchoredPosition = uv;
        }

        static readonly string[] s_Yon = { "K", "KD", "D", "GD", "G", "GB", "B", "KB" };
        /// <summary>Yön adı (saf): 0 K, 90 D, 180 G, 270 B.</summary>
        public static string CompassText(float yaw)
        {
            var names = s_Yon;
            int i = Mathf.RoundToInt(Mathf.Repeat(yaw, 360f) / 45f) % 8;
            return names[i] + "  " + Mathf.RoundToInt(Mathf.Repeat(yaw, 360f)) + "°";
        }

        public void PlaceMarkerUV(Vector2 uv)
        {
            float size = m_Info != null ? m_Info.worldSize : 2048f;
            Marker = new Vector3(uv.x * size, 0f, uv.y * size);
        }
    }

    /// <summary>Tam ekran haritaya dokununca işaret koyar.</summary>
    public class FullMapClick : MonoBehaviour, IPointerClickHandler
    {
        MiniMap m_Map; Map.MapInfoAsset m_Info;
        public void Init(MiniMap m, Map.MapInfoAsset info) { m_Map = m; m_Info = info; }
        public void OnPointerClick(PointerEventData e)
        {
            if (m_Info == null || m_Info.mapTexture == null) return;   // harita görseli yoksa koordinat bilinemez
            var rt = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out var lp)) return;
            Vector2 uv = Rect.PointToNormalized(rt.rect, lp);
            m_Map.PlaceMarkerUV(uv);
        }
    }

    /// <summary>Sol üst: takım arkadaşları (numara, isim, can barı, durum).</summary>
    public class TeamPanel : MonoBehaviour
    {
        readonly List<(Text name, RectTransform bar)> m_Rows = new List<(Text, RectTransform)>();
        RectTransform m_Root;

        public void Build(RectTransform safe)
        {
            m_Root = (RectTransform)transform;
            m_Root.SetParent(safe, false);
            m_Root.anchorMin = m_Root.anchorMax = new Vector2(0f, 1f); m_Root.pivot = new Vector2(0f, 1f);
            m_Root.anchoredPosition = new Vector2(20f, -20f); m_Root.sizeDelta = new Vector2(320f, 200f);
            for (int i = 0; i < 4; i++)
            {
                var name = UIKit.Txt(m_Root, "Ad" + i, "", 20, TextAnchor.MiddleLeft, UIKit.TextCol, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(150f, -18f - i * 46f), new Vector2(300f, 26f), true);
                var bar = UIKit.Bar(m_Root, "Can" + i, new Color(0.9f, 0.9f, 0.9f, 0.9f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(150f, -38f - i * 46f), new Vector2(280f, 6f));
                m_Rows.Add((name, bar));
            }
        }

        float m_T;
        void Update()
        {
            if ((m_T -= Time.unscaledDeltaTime) > 0f) return;
            m_T = 0.2f;
            var mm = MatchManager.Instance;
            MatchParticipant me = null;
            if (mm != null) foreach (var q in mm.Participants) if (q != null && q.isLocalPlayer) me = q;
            int row = 0;
            if (mm != null && me != null)
                foreach (var q in mm.Participants)
                {
                    if (q == null || q.team != me.team || row >= m_Rows.Count) continue;
                    var (name, bar) = m_Rows[row];
                    name.text = (row + 1) + "  " + q.displayName + (q.IsDead ? "  (öldü)" : "");
                    name.color = q.IsDead ? new Color(0.6f, 0.6f, 0.6f) : q == me ? UIKit.Gold : UIKit.TextCol;
                    UIKit.SetBar(bar, q.MaxHealth > 0f ? q.Health / q.MaxHealth : 0f);
                    name.gameObject.SetActive(true); bar.parent.gameObject.SetActive(true);
                    row++;
                }
            for (int i = row; i < m_Rows.Count; i++) { m_Rows[i].name.gameObject.SetActive(false); m_Rows[i].bar.parent.gameObject.SetActive(false); }
        }
    }
}
