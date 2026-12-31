using System;
using UnityEngine;
using UnityEngine.UI;

namespace Rehine
{
    /// <summary>Arayüz parçaları: kodla kurulan uGUI.</summary>
    public static class Ui
    {
        public static readonly Color SARI = new Color(1f, .77f, .27f), KOYU = new Color(.055f, .066f, .075f, .88f), CIZGI = new Color(1, 1, 1, .30f), ACIK = new Color(.93f, .94f, .92f), SOLUK = new Color(.70f, .73f, .74f), KIRMIZI = new Color(.95f, .33f, .27f), YESIL = new Color(.45f, .88f, .52f);
        public static Canvas Tuval(string ad, int sira, Transform ata)
        {
            var g = new GameObject(ad); g.transform.SetParent(ata, false); var c = g.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = sira; var s = g.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1792, 828); s.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; g.AddComponent<GraphicRaycaster>(); return c;
        }
        public static RectTransform Kutu(string ad, Transform ata) { var g = new GameObject(ad, typeof(RectTransform)); var r = (RectTransform)g.transform; r.SetParent(ata, false); return r; }
        public static RectTransform Yay(RectTransform r, float p = 0) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = new Vector2(p, p); r.offsetMax = new Vector2(-p, -p); return r; }
        /// <summary>Yer, tasarımdaki 1792x828 ekrana göre soldan ve üstten verilir; kenara göre tutturulur.</summary>
        public static RectTransform Koy(RectTransform r, float x, float y, float w, float h)
        {
            float ax = x < 560 ? 0 : x > 1160 ? 1 : .5f, ay = y < 420 ? 1 : 0; r.anchorMin = r.anchorMax = new Vector2(ax, ay); r.pivot = new Vector2(.5f, .5f); r.sizeDelta = new Vector2(w, h); r.anchoredPosition = new Vector2(x - ax * 1792, (828 - y) - ay * 828); return r;
        }
        public static RectTransform Orta(RectTransform r, float x, float y, float w, float h) { r.anchorMin = r.anchorMax = r.pivot = new Vector2(.5f, .5f); r.sizeDelta = new Vector2(w, h); r.anchoredPosition = new Vector2(x, y); return r; }
        public static RectTransform Sol(RectTransform r, float x, float y, float w, float h) { r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1); r.sizeDelta = new Vector2(w, h); r.anchoredPosition = new Vector2(x, -y); return r; }
        public static Image Resim(Transform ata, string ikon, Color c, bool dilim = false, bool dokunur = false) { var r = Kutu(ikon == "" ? "dolgu" : ikon, ata); var i = r.gameObject.AddComponent<Image>(); if (ikon != "") i.sprite = Varlik.Ikon(ikon); i.color = c; i.raycastTarget = dokunur; if (dilim) { i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 1; } else i.preserveAspect = ikon != ""; return i; }
        public static Text Yazi(Transform ata, string s, int boy, Color c, TextAnchor h = TextAnchor.MiddleCenter, bool kalin = false) { var r = Kutu("yazi", ata); var t = r.gameObject.AddComponent<Text>(); t.font = Varlik.yazi; t.text = s; t.fontSize = boy; t.color = c; t.alignment = h; t.fontStyle = kalin ? FontStyle.Bold : FontStyle.Normal; t.raycastTarget = false; t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.supportRichText = false; return t; }
        public static Text Golge(Text t) { var s = t.gameObject.AddComponent<Shadow>(); s.effectColor = new Color(0, 0, 0, .75f); s.effectDistance = new Vector2(1.5f, -1.5f); return t; }
        public static RectTransform Panel(Transform ata, Color? c = null) { var i = Resim(ata, "kutu", c ?? KOYU, true, true); var k = Resim(i.transform, "kutu_cizgi", new Color(1, 1, 1, .16f), true); Yay(k.rectTransform); return i.rectTransform; }
        /// <summary>Menü düğmesi. tur: 0 koyu, 1 sarı, 2 kırmızı.</summary>
        public static Button Tus(Transform ata, string s, int boy, int tur, Action bas)
        {
            var i = Resim(ata, "kutu", tur == 1 ? SARI : tur == 2 ? new Color(.62f, .18f, .15f, .95f) : new Color(.13f, .15f, .165f, .95f), true, true); if (tur != 1) { var k = Resim(i.transform, "kutu_cizgi", CIZGI, true); Yay(k.rectTransform); } var y = Yazi(i.transform, s, boy, tur == 1 ? new Color(.09f, .08f, .05f) : ACIK, TextAnchor.MiddleCenter, true); Yay(y.rectTransform, 6);
            var b = i.gameObject.AddComponent<Button>(); b.targetGraphic = i; var c = b.colors; c.pressedColor = new Color(.72f, .72f, .72f); c.disabledColor = new Color(.5f, .5f, .5f, .6f); c.fadeDuration = .05f; b.colors = c; b.onClick.AddListener(() => { SesCal.Duz("Dugme", .5f); bas(); }); return b;
        }
        public static Text TusYazi(Button b) => b.GetComponentInChildren<Text>();
        public static InputField Giris(Transform ata, string ipucu, int boy, int en)
        {
            var i = Resim(ata, "kutu", new Color(.03f, .035f, .04f, .95f), true, true); Yay(Resim(i.transform, "kutu_cizgi", CIZGI, true).rectTransform); var t = Yazi(i.transform, "", boy, ACIK, TextAnchor.MiddleLeft); Yay(t.rectTransform, 6); t.rectTransform.offsetMin = new Vector2(20, 4); t.horizontalOverflow = HorizontalWrapMode.Wrap; var p = Yazi(i.transform, ipucu, boy, new Color(1, 1, 1, .35f), TextAnchor.MiddleLeft); Yay(p.rectTransform, 6); p.rectTransform.offsetMin = new Vector2(20, 4);
            var f = i.gameObject.AddComponent<InputField>(); f.textComponent = t; f.placeholder = p; f.characterLimit = en; f.lineType = InputField.LineType.SingleLine; f.targetGraphic = i; f.caretColor = SARI; f.customCaretColor = true; return f;
        }
        public static Slider Kaydirac(Transform ata, float en, float cok, float v, Action<float> ne, bool dik = false)
        {
            var r = Kutu("kaydirac", ata); var s = r.gameObject.AddComponent<Slider>(); var z = Resim(r, "hap", new Color(1, 1, 1, .18f), true, true); var za = z.rectTransform; var da = Kutu("dolguAlan", r); var d = Resim(da, "hap", SARI, true); var ta = Kutu("topAlan", r); var t = Resim(ta, "kutu", new Color(.90f, .91f, .93f), true, true);
            if (dik) { za.anchorMin = new Vector2(.5f, 0); za.anchorMax = new Vector2(.5f, 1); za.sizeDelta = new Vector2(16, 0); da.anchorMin = new Vector2(.5f, 0); da.anchorMax = new Vector2(.5f, 1); da.sizeDelta = new Vector2(16, 0); Yay(ta, 0); s.SetDirection(Slider.Direction.BottomToTop, false); d.rectTransform.sizeDelta = Vector2.zero; t.rectTransform.sizeDelta = new Vector2(0, 32); }
            else { za.anchorMin = new Vector2(0, .5f); za.anchorMax = new Vector2(1, .5f); za.sizeDelta = new Vector2(0, 12); da.anchorMin = new Vector2(0, .5f); da.anchorMax = new Vector2(1, .5f); da.sizeDelta = new Vector2(0, 12); Yay(ta, 0); d.rectTransform.sizeDelta = Vector2.zero; t.rectTransform.sizeDelta = new Vector2(28, 0); }
            s.fillRect = d.rectTransform; s.handleRect = t.rectTransform; s.targetGraphic = t; s.minValue = en; s.maxValue = cok; s.value = v; s.onValueChanged.AddListener(x => ne(x)); return s;
        }
        public static void Temizle(Transform t) { for (int i = t.childCount - 1; i >= 0; i--) { var c = t.GetChild(i).gameObject; c.SetActive(false); UnityEngine.Object.Destroy(c); } }
        public static string Sure(float s) { int k = Mathf.Max(0, Mathf.CeilToInt(s)); return k / 60 + ":" + (k % 60).ToString("00"); }
    }
}
