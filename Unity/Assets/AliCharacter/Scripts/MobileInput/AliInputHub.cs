using UnityEngine;
using UnityEngine.InputSystem;

namespace AliCharacter
{
    /// <summary>
    /// Bütün girdilerin toplandığı yer. Dokunmatik düğmeler, klavye/fare ve oyun kolu buraya yazar; oyun yalnız buradan okur.
    /// Her düğme ayrı tutulur: bir düğmeye basmak joystick'i ya da başka bir düğmeyi etkilemez.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class AliInputHub : MonoBehaviour
    {
        const int N = (int)AliButton.Count;
        readonly int[] m_Touch = new int[N];                   // aynı düğmeye basan parmak sayısı
        readonly bool[] m_Held = new bool[N], m_Down = new bool[N], m_Up = new bool[N], m_PendingDown = new bool[N];
        Vector2 m_LookPending;

        [Tooltip("Bilgisayarda deneme: WASD, fare, Shift …")] public bool desktop = true;
        public float mouseLook = 1.1f, padLook = 900f;
        public JoystickLogic Stick { get; } = new JoystickLogic();
        public Vector2 Move { get; private set; }
        public Gait Gait { get; private set; }
        /// <summary>Bu karedeki bakış farkı (referans çözünürlük pikseli).</summary>
        public Vector2 Look { get; private set; }
        public bool AutoRun => Stick.AutoRun;

        public bool Held(AliButton b) => m_Held[(int)b];
        public bool Down(AliButton b) => m_Down[(int)b];
        public bool Up(AliButton b) => m_Up[(int)b];
        public bool Fire => Held(AliButton.FireRight) || Held(AliButton.FireLeft);
        public bool FireDown => Down(AliButton.FireRight) || Down(AliButton.FireLeft);

        public void Press(AliButton b) { m_Touch[(int)b]++; m_PendingDown[(int)b] = true; }
        public void Release(AliButton b) { if (m_Touch[(int)b] > 0) m_Touch[(int)b]--; }
        /// <summary>Tek dokunuşluk istek (arayüz, test).</summary>
        public void Tap(AliButton b) => m_PendingDown[(int)b] = true;
        public void AddLook(Vector2 delta) => m_LookPending += delta;

        void Update()
        {
            Keyboard k = desktop ? Keyboard.current : null; Mouse m = desktop ? Mouse.current : null; Gamepad p = Gamepad.current;
            for (int i = 0; i < N; i++)
            {
                bool now = m_Touch[i] > 0 || Desktop((AliButton)i, k, m, p);
                m_Down[i] = m_PendingDown[i] || (now && !m_Held[i]); m_Up[i] = m_Held[i] && !now; m_Held[i] = now || m_PendingDown[i]; m_PendingDown[i] = false;
            }
            if (Down(AliButton.AutoRun)) Stick.SetAutoRun(!Stick.AutoRun);
            Vector2 mv = new Vector2(Stick.X, Stick.Y); Gait g = Stick.Gait;
            if (!Stick.Held)
            {
                Vector2 kb = Vector2.zero;
                if (k != null) kb = new Vector2((k.dKey.isPressed ? 1 : 0) - (k.aKey.isPressed ? 1 : 0), (k.wKey.isPressed ? 1 : 0) - (k.sKey.isPressed ? 1 : 0));
                if (kb != Vector2.zero) { mv = kb.normalized; g = k.leftAltKey.isPressed ? Gait.Walk : Gait.Run; if (kb.y < 0f) Stick.SetAutoRun(false); }
                else if (p != null && p.leftStick.ReadValue().sqrMagnitude > 0.03f) { Vector2 s = p.leftStick.ReadValue(); mv = s.normalized; g = s.magnitude < 0.55f ? Gait.Walk : Gait.Run; Stick.SetAutoRun(false); }
            }
            if (g != Gait.Idle && Held(AliButton.Sprint)) g = Gait.Sprint;
            else if (g == Gait.Idle && Held(AliButton.Sprint) && m_Touch[(int)AliButton.Sprint] > 0) { g = Gait.Sprint; mv = Vector2.up; }     // ekrandaki depar düğmesi tek başına ileri koşturur
            Move = mv; Gait = g;
            Vector2 look = m_LookPending; m_LookPending = Vector2.zero;
            if (m != null && Cursor.lockState == CursorLockMode.Locked) look += m.delta.ReadValue() * mouseLook;
            if (p != null) look += p.rightStick.ReadValue() * (padLook * Time.deltaTime);
            Look = look;
            if (m != null && k != null && Application.isEditor && k.tabKey.wasPressedThisFrame) Cursor.lockState = Cursor.lockState == CursorLockMode.Locked ? CursorLockMode.None : CursorLockMode.Locked;
        }

        static bool Desktop(AliButton b, Keyboard k, Mouse m, Gamepad p)
        {
            if (k != null)
                switch (b)
                {
                    case AliButton.Sprint: if (k.leftShiftKey.isPressed) return true; break;
                    case AliButton.AutoRun: if (k.equalsKey.isPressed) return true; break;
                    case AliButton.FireRight: if (m != null && m.leftButton.isPressed && Cursor.lockState == CursorLockMode.Locked) return true; break;
                    case AliButton.Aim: if (m != null && m.rightButton.isPressed && Cursor.lockState == CursorLockMode.Locked) return true; break;
                    case AliButton.Scope: if (k.vKey.isPressed) return true; break;
                    case AliButton.Crouch: if (k.cKey.isPressed) return true; break;
                    case AliButton.Prone: if (k.zKey.isPressed) return true; break;
                    case AliButton.Jump: if (k.spaceKey.isPressed) return true; break;
                    case AliButton.Climb: if (k.bKey.isPressed) return true; break;
                    case AliButton.LeanLeft: if (k.qKey.isPressed) return true; break;
                    case AliButton.LeanRight: if (k.eKey.isPressed) return true; break;
                    case AliButton.Reload: if (k.rKey.isPressed) return true; break;
                    case AliButton.SwitchWeapon: if (k.digit1Key.isPressed) return true; break;
                    case AliButton.Holster: if (k.xKey.isPressed) return true; break;
                    case AliButton.PickUp: if (k.fKey.isPressed) return true; break;
                    case AliButton.Vehicle: if (k.gKey.isPressed) return true; break;
                    case AliButton.ChangeSeat: if (k.hKey.isPressed) return true; break;
                    case AliButton.Dive: if (k.leftCtrlKey.isPressed) return true; break;
                    case AliButton.Surface: if (k.spaceKey.isPressed) return true; break;
                    case AliButton.Parachute: if (k.pKey.isPressed) return true; break;
                    case AliButton.FreeLook: if (k.leftAltKey.isPressed && k.vKey.isPressed == false && m != null && m.middleButton.isPressed) return true; break;
                    case AliButton.Heal: if (k.digit4Key.isPressed) return true; break;
                    case AliButton.Throw: if (k.digit3Key.isPressed) return true; break;
                    case AliButton.Melee: if (k.digit2Key.isPressed) return true; break;
                    case AliButton.Revive: if (k.tKey.isPressed) return true; break;
                    case AliButton.ShoulderSwap: if (k.nKey.isPressed) return true; break;
                }
            if (p != null)
                switch (b)
                {
                    case AliButton.FireRight: return p.rightTrigger.isPressed;
                    case AliButton.Aim: return p.leftTrigger.isPressed;
                    case AliButton.Jump: case AliButton.Surface: return p.buttonSouth.isPressed;
                    case AliButton.Crouch: case AliButton.Dive: return p.buttonEast.isPressed;
                    case AliButton.Reload: return p.buttonWest.isPressed;
                    case AliButton.SwitchWeapon: return p.buttonNorth.isPressed;
                    case AliButton.Sprint: return p.leftStickButton.isPressed;
                    case AliButton.LeanLeft: return p.leftShoulder.isPressed;
                    case AliButton.LeanRight: return p.rightShoulder.isPressed;
                }
            return false;
        }

        /// <summary>Telefon araması, bildirim, uygulama değişimi: hiçbir düğme ya da çubuk basılı kalmaz.</summary>
        public void CancelAll()
        {
            Stick.Cancel(); m_LookPending = Vector2.zero;
            for (int i = 0; i < N; i++) { m_Touch[i] = 0; m_Held[i] = m_Down[i] = m_Up[i] = m_PendingDown[i] = false; }
            Cancelled?.Invoke();
        }
        public event System.Action Cancelled;
        void OnApplicationFocus(bool f) { if (!f) CancelAll(); }
        void OnApplicationPause(bool p) { if (p) CancelAll(); }
        void OnDisable() => CancelAll();
    }
}
