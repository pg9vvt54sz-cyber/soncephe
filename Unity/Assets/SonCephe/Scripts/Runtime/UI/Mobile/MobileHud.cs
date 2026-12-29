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
#if ENABLE_LEGACY_INPUT_MANAGER
            Input.multiTouchEnabled = true;   // yalnız yeni girdi sistemi açıkken bu sınıf istisna atar
#endif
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
}
