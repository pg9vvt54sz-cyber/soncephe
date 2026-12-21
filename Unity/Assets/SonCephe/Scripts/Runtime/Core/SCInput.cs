using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SonCephe.Core
{
    /// <summary>Oyuncu eylemleri (klavye/fare, gamepad ve dokunmatik sanal kontroller aynı eylemlere bağlanır).</summary>
    public enum SCAction
    {
        Fire, Aim, Jump, Crouch, Prone, Sprint, Reload, Interact,
        NextWeapon, Primary, Secondary, Pistol, Knife, Grenade,
        CameraToggle, LeanLeft, LeanRight, ShoulderSwap, Inventory, Map, Pause, AutoRun, FreeLook, Walk, Flashlight
    }

    /// <summary>
    /// Tek giriş noktası. Dokunmatik kontroller (joystick, butonlar, bakış alanı) değerleri buraya yazar,
    /// oyun kodu yalnızca buradan okur. Böylece aynı kod klavye, gamepad ve mobilde çalışır.
    /// Çoklu dokunma: her sanal kontrol kendi parmağını (pointerId) takip eder, değerler birbirini ezmez.
    /// </summary>
    public static class SCInput
    {
        static Vector2 s_VirtualMove;
        static Vector2 s_VirtualLook;
        static int s_VirtualLookFrame = -1;
        static readonly HashSet<SCAction> s_VirtualHeld = new HashSet<SCAction>();
        static readonly HashSet<SCAction> s_VirtualDown = new HashSet<SCAction>();

        public static bool CursorLookEnabled = true;     // masaüstünde fareyle bakış
        /// <summary>IMGUI panellerinin ekran alanı (GUI koordinatları, sol üst köşe). Buraya tıklamak imleci kilitlemez.</summary>
        public static Rect ImguiBlockRect;
        public static bool BlockGameplay;                // menü açıkken oyun girişlerini kapat

        // ---------------- sanal (dokunmatik) kontrol API'si
        public static void SetVirtualMove(Vector2 v) { s_VirtualMove = Vector2.ClampMagnitude(v, 1f); }
        public static void AddVirtualLook(Vector2 deltaPixels)
        {
            if (s_VirtualLookFrame != Time.frameCount) { s_VirtualLook = Vector2.zero; s_VirtualLookFrame = Time.frameCount; }
            s_VirtualLook += deltaPixels;
        }
        public static void PressVirtual(SCAction a) { if (s_VirtualHeld.Add(a)) s_VirtualDown.Add(a); }
        public static void ReleaseVirtual(SCAction a) { s_VirtualHeld.Remove(a); }
        public static void TapVirtual(SCAction a) { s_VirtualDown.Add(a); }
        public static void ClearVirtual() { s_VirtualHeld.Clear(); s_VirtualDown.Clear(); s_VirtualMove = Vector2.zero; s_VirtualLook = Vector2.zero; }

        // ---------------- okuma
        public static Vector2 Move
        {
            get
            {
                if (BlockGameplay) return Vector2.zero;
                Vector2 v = s_VirtualMove;
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
                var kb = Keyboard.current;
                if (kb != null)
                {
                    v.x += (kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0);
                    v.y += (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0);
                }
                var gp = Gamepad.current;
                if (gp != null) v += gp.leftStick.ReadValue();
#elif ENABLE_LEGACY_INPUT_MANAGER
                v.x += (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
                v.y += (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0);
#endif
                return Vector2.ClampMagnitude(v, 1f);
            }
        }

        /// <summary>Bu karedeki bakış değişimi (piksel benzeri birim). Hassasiyet çarpanı kamera tarafında uygulanır.</summary>
        public static Vector2 LookDelta
        {
            get
            {
                if (BlockGameplay) return Vector2.zero;
                Vector2 v = s_VirtualLookFrame == Time.frameCount ? s_VirtualLook : Vector2.zero;
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
                var m = Mouse.current;
                if (m != null && CursorLookEnabled && (Cursor.lockState == CursorLockMode.Locked || m.rightButton.isPressed))
                    v += m.delta.ReadValue();
                var gp = Gamepad.current;
                if (gp != null) v += gp.rightStick.ReadValue() * (600f * Time.unscaledDeltaTime);
#elif ENABLE_LEGACY_INPUT_MANAGER
                if (CursorLookEnabled && (Cursor.lockState == CursorLockMode.Locked || Input.GetMouseButton(1)))
                    v += new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y")) * 10f;
#endif
                return v;
            }
        }

        public static bool Held(SCAction a)
        {
            if (BlockGameplay) return false;
            if (s_VirtualHeld.Contains(a)) return true;
            return DeviceHeld(a);
        }

        /// <summary>Basıldığı kare (sanal basışlar okununca tüketilir).</summary>
        public static bool Down(SCAction a)
        {
            if (BlockGameplay) { s_VirtualDown.Remove(a); return false; }
            if (s_VirtualDown.Remove(a)) return true;
            return DeviceDown(a);
        }

        static bool DeviceHeld(SCAction a)
        {
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            var kb = Keyboard.current; var m = Mouse.current;
            if (kb == null) return false;
            switch (a)
            {
                case SCAction.Fire: return m != null && m.leftButton.isPressed && Cursor.lockState == CursorLockMode.Locked;
                case SCAction.Aim: return m != null && m.rightButton.isPressed && Cursor.lockState == CursorLockMode.Locked;
                case SCAction.Sprint: return kb.leftShiftKey.isPressed;
                case SCAction.LeanLeft: return kb.qKey.isPressed;
                case SCAction.LeanRight: return kb.eKey.isPressed;
                case SCAction.FreeLook: return kb.leftAltKey.isPressed;
                case SCAction.Walk: return kb.leftCtrlKey.isPressed;
                                default: return false;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            switch (a)
            {
                case SCAction.Fire: return Input.GetMouseButton(0) && Cursor.lockState == CursorLockMode.Locked;
                case SCAction.Aim: return Input.GetMouseButton(1) && Cursor.lockState == CursorLockMode.Locked;
                case SCAction.Sprint: return Input.GetKey(KeyCode.LeftShift);
                case SCAction.LeanLeft: return Input.GetKey(KeyCode.Q);
                case SCAction.LeanRight: return Input.GetKey(KeyCode.E);
                case SCAction.FreeLook: return Input.GetKey(KeyCode.LeftAlt);
                case SCAction.Walk: return Input.GetKey(KeyCode.LeftControl);
                default: return false;
            }
#else
            return false;
#endif
        }

        static bool DeviceDown(SCAction a)
        {
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb == null) return false;
            var ms = Mouse.current;
            bool locked = Cursor.lockState == CursorLockMode.Locked;
            switch (a)
            {
                case SCAction.Fire: return ms != null && locked && ms.leftButton.wasPressedThisFrame;
                case SCAction.Aim: return ms != null && locked && ms.rightButton.wasPressedThisFrame;
                case SCAction.Jump: return kb.spaceKey.wasPressedThisFrame;
                case SCAction.Crouch: return kb.cKey.wasPressedThisFrame;
                case SCAction.Prone: return kb.zKey.wasPressedThisFrame;
                case SCAction.Reload: return kb.rKey.wasPressedThisFrame;
                case SCAction.Interact: return kb.fKey.wasPressedThisFrame;
                case SCAction.Primary: return kb.digit1Key.wasPressedThisFrame;
                case SCAction.Secondary: return kb.digit2Key.wasPressedThisFrame;
                case SCAction.Pistol: return kb.digit3Key.wasPressedThisFrame;
                case SCAction.Knife: return kb.digit4Key.wasPressedThisFrame;
                case SCAction.Grenade: return kb.gKey.wasPressedThisFrame;
                case SCAction.NextWeapon: return Mouse.current != null && Mouse.current.scroll.ReadValue().y < -0.1f;
                case SCAction.CameraToggle: return kb.vKey.wasPressedThisFrame;
                case SCAction.ShoulderSwap: return kb.xKey.wasPressedThisFrame;
                case SCAction.Inventory: return kb.tabKey.wasPressedThisFrame;
                case SCAction.Map: return kb.mKey.wasPressedThisFrame;
                case SCAction.Flashlight: return kb.lKey.wasPressedThisFrame;
                case SCAction.Pause: return kb.escapeKey.wasPressedThisFrame;
                case SCAction.AutoRun: return kb.tKey.wasPressedThisFrame;
                default: return false;
            }
#elif ENABLE_LEGACY_INPUT_MANAGER
            bool locked = Cursor.lockState == CursorLockMode.Locked;
            switch (a)
            {
                case SCAction.Fire: return locked && Input.GetMouseButtonDown(0);
                case SCAction.Aim: return locked && Input.GetMouseButtonDown(1);
                case SCAction.Jump: return Input.GetKeyDown(KeyCode.Space);
                case SCAction.Crouch: return Input.GetKeyDown(KeyCode.C);
                case SCAction.Prone: return Input.GetKeyDown(KeyCode.Z);
                case SCAction.Reload: return Input.GetKeyDown(KeyCode.R);
                case SCAction.Interact: return Input.GetKeyDown(KeyCode.F);
                case SCAction.Primary: return Input.GetKeyDown(KeyCode.Alpha1);
                case SCAction.Secondary: return Input.GetKeyDown(KeyCode.Alpha2);
                case SCAction.Pistol: return Input.GetKeyDown(KeyCode.Alpha3);
                case SCAction.Knife: return Input.GetKeyDown(KeyCode.Alpha4);
                case SCAction.Grenade: return Input.GetKeyDown(KeyCode.G);
                case SCAction.NextWeapon: return Input.mouseScrollDelta.y < -0.1f;
                case SCAction.CameraToggle: return Input.GetKeyDown(KeyCode.V);
                case SCAction.ShoulderSwap: return Input.GetKeyDown(KeyCode.X);
                case SCAction.Inventory: return Input.GetKeyDown(KeyCode.Tab);
                case SCAction.Map: return Input.GetKeyDown(KeyCode.M);
                case SCAction.Flashlight: return Input.GetKeyDown(KeyCode.L);
                case SCAction.Pause: return Input.GetKeyDown(KeyCode.Escape);
                case SCAction.AutoRun: return Input.GetKeyDown(KeyCode.T);
                default: return false;
            }
#else
            return false;
#endif
        }

        /// <summary>Masaüstünde sol tık ile imleci kilitle, Esc ile bırak (editörde test için).</summary>
        public static void UpdateCursorLock()
        {
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            var m = Mouse.current; var kb = Keyboard.current;
            if (m != null && m.leftButton.wasPressedThisFrame && !IsPointerOverUI()) Cursor.lockState = CursorLockMode.Locked;
            if (kb != null && kb.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetMouseButtonDown(0) && !IsPointerOverUI()) Cursor.lockState = CursorLockMode.Locked;
            if (Input.GetKeyDown(KeyCode.Escape)) Cursor.lockState = CursorLockMode.None;
#endif
            Cursor.visible = Cursor.lockState != CursorLockMode.Locked;
        }

        static bool IsPointerOverUI()
        {
            Vector2 mp;
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            mp = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#elif ENABLE_LEGACY_INPUT_MANAGER
            mp = Input.mousePosition;
#else
            mp = Vector2.zero;
#endif
            if (ImguiBlockRect.width > 0f && ImguiBlockRect.Contains(new Vector2(mp.x, Screen.height - mp.y))) return true;
            var es = UnityEngine.EventSystems.EventSystem.current;
            return es != null && es.IsPointerOverGameObject();
        }
    }
}
