// DERLEME KONTROLU ICIN STUB (uGUI UnityEngine.UI)
namespace UnityEngine.UI {
    using UnityEngine.EventSystems;
    public class Graphic : UIBehaviour { public virtual Color color { get; set; } public bool raycastTarget { get; set; } public virtual Material material { get; set; } public RectTransform rectTransform => null; public void CrossFadeAlpha(float a, float d, bool i) { } }
    public class MaskableGraphic : Graphic { }
    public class Image : MaskableGraphic {
        public enum Type { Simple, Sliced, Tiled, Filled }
        public enum FillMethod { Horizontal, Vertical, Radial90, Radial180, Radial360 }
        public Sprite sprite { get; set; } public Type type { get; set; } public FillMethod fillMethod { get; set; } public float fillAmount { get; set; } public int fillOrigin { get; set; } public bool preserveAspect { get; set; } public bool fillClockwise { get; set; }
    }
    public class RawImage : MaskableGraphic { public Texture texture { get; set; } }
    public class Text : MaskableGraphic { public string text { get; set; } public Font font { get; set; } public int fontSize { get; set; } public TextAnchor alignment { get; set; } public FontStyle fontStyle { get; set; } public HorizontalWrapMode horizontalOverflow { get; set; } public VerticalWrapMode verticalOverflow { get; set; } public bool resizeTextForBestFit { get; set; } public float lineSpacing { get; set; } }
    public class Selectable : UIBehaviour { public bool interactable { get; set; } public Graphic targetGraphic { get; set; } }
    public class Button : Selectable { public class ButtonClickedEvent : UnityEngine.Events.UnityEvent { } public ButtonClickedEvent onClick { get; set; } = new ButtonClickedEvent(); }
    public class CanvasScaler : UIBehaviour { public enum ScaleMode { ConstantPixelSize, ScaleWithScreenSize, ConstantPhysicalSize } public enum ScreenMatchMode { MatchWidthOrHeight, Expand, Shrink } public ScaleMode uiScaleMode { get; set; } public Vector2 referenceResolution { get; set; } public ScreenMatchMode screenMatchMode { get; set; } public float matchWidthOrHeight { get; set; } }
    public class GraphicRaycaster : UIBehaviour { }
    public class BaseMeshEffect : UIBehaviour { }
    public class Shadow : BaseMeshEffect { public Color effectColor { get; set; } public Vector2 effectDistance { get; set; } }
    public class Outline : Shadow { }
}
namespace UnityEngine.UI
{
    public class RectMask2D : UnityEngine.EventSystems.UIBehaviour { }
    public class Mask : UnityEngine.EventSystems.UIBehaviour { public bool showMaskGraphic { get; set; } }
    public class ScrollRect : UnityEngine.EventSystems.UIBehaviour
    {
        public enum MovementType { Unrestricted, Elastic, Clamped }
        public RectTransform content { get; set; } public RectTransform viewport { get; set; }
        public bool horizontal { get; set; } public bool vertical { get; set; }
        public MovementType movementType { get; set; } public float scrollSensitivity { get; set; }
        public Vector2 normalizedPosition { get; set; } public float verticalNormalizedPosition { get; set; }
    }
}
namespace UnityEngine.UI {
    public class Slider : Selectable {
        public enum Direction { LeftToRight, RightToLeft, BottomToTop, TopToBottom }
        public class SliderEvent : UnityEngine.Events.UnityEvent<float> { }
        public RectTransform fillRect { get; set; } public RectTransform handleRect { get; set; }
        public float minValue { get; set; } public float maxValue { get; set; } public float value { get; set; }
        public Direction direction { get; set; }
        public SliderEvent onValueChanged { get; set; } = new SliderEvent();
        public void SetValueWithoutNotify(float v) { }
    }
}
namespace UnityEngine.UI {
    public class InputField : Selectable {
        public class SubmitEvent : UnityEngine.Events.UnityEvent<string> { }
        public string text { get; set; } public Text textComponent { get; set; } public Graphic placeholder { get; set; }
        public int characterLimit { get; set; }
        public SubmitEvent onEndEdit { get; set; } = new SubmitEvent();
    }
}
