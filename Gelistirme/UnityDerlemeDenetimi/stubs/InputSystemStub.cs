// DERLEME KONTROLU ICIN STUB - Unity projesine dahil DEGIL
using UnityEngine;
namespace UnityEngine.InputSystem.Controls {
    public class ButtonControl { public bool isPressed => false; public bool wasPressedThisFrame => false; public bool wasReleasedThisFrame => false; public float ReadValue() => 0; }
    public class KeyControl : ButtonControl { }
    public class Vector2Control { public Vector2 ReadValue() => default; public ButtonControl up = new ButtonControl(); }
    public class StickControl : Vector2Control { }
    public class TouchControl { }
}
namespace UnityEngine.InputSystem {
    using UnityEngine.InputSystem.Controls;
    public class InputDevice { public bool added => true; }
    public class Keyboard : InputDevice {
        public static Keyboard current { get; }
        public KeyControl aKey { get; } = new KeyControl();
        public KeyControl bKey { get; } = new KeyControl();
        public KeyControl cKey { get; } = new KeyControl();
        public KeyControl dKey { get; } = new KeyControl();
        public KeyControl eKey { get; } = new KeyControl();
        public KeyControl fKey { get; } = new KeyControl();
        public KeyControl gKey { get; } = new KeyControl();
        public KeyControl hKey { get; } = new KeyControl();
        public KeyControl iKey { get; } = new KeyControl();
        public KeyControl jKey { get; } = new KeyControl();
        public KeyControl kKey { get; } = new KeyControl();
        public KeyControl lKey { get; } = new KeyControl();
        public KeyControl mKey { get; } = new KeyControl();
        public KeyControl nKey { get; } = new KeyControl();
        public KeyControl oKey { get; } = new KeyControl();
        public KeyControl pKey { get; } = new KeyControl();
        public KeyControl qKey { get; } = new KeyControl();
        public KeyControl rKey { get; } = new KeyControl();
        public KeyControl sKey { get; } = new KeyControl();
        public KeyControl tKey { get; } = new KeyControl();
        public KeyControl uKey { get; } = new KeyControl();
        public KeyControl vKey { get; } = new KeyControl();
        public KeyControl wKey { get; } = new KeyControl();
        public KeyControl xKey { get; } = new KeyControl();
        public KeyControl yKey { get; } = new KeyControl();
        public KeyControl zKey { get; } = new KeyControl();
        public KeyControl digit0Key { get; } = new KeyControl();
        public KeyControl digit1Key { get; } = new KeyControl();
        public KeyControl digit2Key { get; } = new KeyControl();
        public KeyControl digit3Key { get; } = new KeyControl();
        public KeyControl digit4Key { get; } = new KeyControl();
        public KeyControl digit5Key { get; } = new KeyControl();
        public KeyControl digit6Key { get; } = new KeyControl();
        public KeyControl digit7Key { get; } = new KeyControl();
        public KeyControl digit8Key { get; } = new KeyControl();
        public KeyControl digit9Key { get; } = new KeyControl();
        public KeyControl spaceKey { get; } = new KeyControl();
        public KeyControl escapeKey { get; } = new KeyControl();
        public KeyControl tabKey { get; } = new KeyControl();
        public KeyControl leftShiftKey { get; } = new KeyControl();
        public KeyControl rightShiftKey { get; } = new KeyControl();
        public KeyControl leftCtrlKey { get; } = new KeyControl();
        public KeyControl leftAltKey { get; } = new KeyControl();
        public KeyControl enterKey { get; } = new KeyControl();
        public KeyControl backspaceKey { get; } = new KeyControl();
        public KeyControl f1Key { get; } = new KeyControl();
        public KeyControl upArrowKey { get; } = new KeyControl();
        public KeyControl downArrowKey { get; } = new KeyControl();
        public KeyControl leftArrowKey { get; } = new KeyControl();
        public KeyControl rightArrowKey { get; } = new KeyControl();
    }
    public class Mouse : InputDevice {
        public static Mouse current { get; }
        public ButtonControl leftButton { get; } = new ButtonControl();
        public ButtonControl rightButton { get; } = new ButtonControl();
        public ButtonControl middleButton { get; } = new ButtonControl();
        public Vector2Control delta { get; } = new Vector2Control();
        public Vector2Control scroll { get; } = new Vector2Control();
        public Vector2Control position { get; } = new Vector2Control();
    }
    public class Gamepad : InputDevice {
        public static Gamepad current { get; }
        public StickControl leftStick { get; } = new StickControl();
        public StickControl rightStick { get; } = new StickControl();
        public ButtonControl buttonSouth { get; } = new ButtonControl();
        public ButtonControl rightTrigger { get; } = new ButtonControl();
        public ButtonControl leftTrigger { get; } = new ButtonControl();
    }
    public class Gyroscope : InputDevice { public static Gyroscope current { get; } public Vector3Control angularVelocity { get; } = new Vector3Control(); }
    public class Vector3Control { public Vector3 ReadValue() => default; }
    public static class InputSystem { public static void EnableDevice(InputDevice d) { } public static void DisableDevice(InputDevice d) { } }
}
namespace UnityEngine.InputSystem.EnhancedTouch {
    public static class EnhancedTouchSupport { public static void Enable() { } public static bool enabled => false; }
}
