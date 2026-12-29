using System;
using System.Collections.Generic;
using SonCephe.Core;
using SonCephe.Performance;
using SonCephe.Profile;
using SonCephe.UI.Hud;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SonCephe.UI.Mobile
{
    /// <summary>
    /// Ayarlar ekranı (oyun içi ve lobi): Hassasiyet (kamera, ateş, nişan, her dürbün, jiroskop, yatay/dikey), Jiroskop modu,
    /// Görüntü (grafik seviyesi, FPS – yalnız desteklenenler, otomatik grafik, görüş açısı), Oynanış (titreşim, otomatik toplama,
    /// otomatik kapı, kask gizleme, nişanı basılı tut), HUD düzenleme. Bütün değerler cihazda kalıcıdır.
    /// </summary>
    public class SettingsScreen : MonoBehaviour
    {
        static SettingsScreen s_Instance;
        RectTransform m_Root, m_Body;
        readonly List<Action> m_Refresh = new List<Action>();
        bool m_WasMenu;

        public static void Open()
        {
            if (s_Instance == null) s_Instance = new GameObject("AyarlarEkrani").AddComponent<SettingsScreen>();
            s_Instance.Show();
        }

        void Show()
        {
            if (m_Root == null) Build();
            m_Root.parent.gameObject.SetActive(true);
            m_WasMenu = SCInput.BlockGameplay;
            UIKit.SetMenuMode(true);
            Tab(0);
        }

        void Close()
        {
            SCSettings.Save(); PlayerPrefs.Save();
            m_Root.parent.gameObject.SetActive(false);
            if (!m_WasMenu) UIKit.SetMenuMode(false);
        }

        void Build()
        {
            var safe = UIKit.Canvas("AyarlarTuval", 90, transform);
            m_Root = (RectTransform)safe;
            var bg = UIKit.Img(m_Root, "Arka", new Color(0.04f, 0.05f, 0.06f, 0.95f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            bg.rectTransform.offsetMin = bg.rectTransform.offsetMax = Vector2.zero;
            UIKit.Txt(m_Root, "Baslik", "AYARLAR", 40, TextAnchor.MiddleLeft, UIKit.Gold, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(200f, -50f), new Vector2(360f, 60f), true);
            UIKit.Btn(m_Root, "Kapat", "KAPAT", Close, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-120f, -50f), new Vector2(180f, 60f), true);
            string[] tabs = { "HASSASİYET", "JİROSKOP", "GÖRÜNTÜ", "OYNANIŞ", "KONTROLLER" };
            for (int i = 0; i < tabs.Length; i++)
            {
                int t = i;
                UIKit.Btn(m_Root, "Sekme" + i, tabs[i], () => Tab(t), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(160f, -150f - i * 80f), new Vector2(260f, 64f));
            }
            m_Body = UIKit.Rect(m_Root, "Icerik", new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            m_Body.offsetMin = new Vector2(330f, 40f); m_Body.offsetMax = new Vector2(-60f, -110f);
        }

        void Clear()
        {
            m_Refresh.Clear();
            for (int i = m_Body.childCount - 1; i >= 0; i--) Destroy(m_Body.GetChild(i).gameObject);
        }

        float m_Y;
        void Tab(int t)
        {
            Clear(); m_Y = -30f;
            switch (t)
            {
                case 0:
                    Row("Kamera hassasiyeti", 0.05f, 3f, () => SCSettings.CameraSensitivity, v => SCSettings.CameraSensitivity = v);
                    Row("Ateş ederken hassasiyet", 0.05f, 3f, () => SCSettings.FireSensitivity, v => SCSettings.FireSensitivity = v);
                    Row("Nişan hassasiyeti", 0.05f, 3f, () => SCSettings.AimSensitivity, v => SCSettings.AimSensitivity = v);
                    foreach (int z in new[] { 2, 3, 4, 6, 8 })
                    { int zz = z; Row(zz + "x dürbün hassasiyeti", 0.05f, 3f, () => SCSettings.ScopeSensitivity(zz), v => SCSettings.SetScopeSensitivity(zz, v)); }
                    Row("Dikey / yatay oranı", 0.2f, 3f, () => SCSettings.VerticalMultiplier, v => SCSettings.VerticalMultiplier = v);
                    Toggle("Dikey ekseni ters çevir", () => SCSettings.InvertY, v => SCSettings.InvertY = v);
                    break;
                case 1:
                    Choice("Jiroskop", new[] { "Kapalı", "Sadece nişan alırken", "Her zaman açık" }, () => (int)SCSettings.Gyro, v => SCSettings.Gyro = (GyroMode)v);
                    Row("Jiroskop hassasiyeti", 0.05f, 3f, () => SCSettings.GyroSensitivity, v => SCSettings.GyroSensitivity = v);
                    Note(SystemInfo.supportsGyroscope ? "Cihazınızda jiroskop var." : "Bu cihazda jiroskop algılanmadı.");
                    break;
                case 2:
                    Choice("Grafik", GraphicsManager.Secenekler, () => GraphicsManager.SecenekNo, GraphicsManager.SecenekSec);
                    var fps = GraphicsManager.FpsOptions();
                    var labels = fps.ConvertAll(f => f + " FPS").ToArray();
                    Choice("Kare hızı", labels, () => Mathf.Max(0, fps.IndexOf(GraphicsManager.Fps)), v => GraphicsManager.Fps = fps[v]);
                    Note("Yalnızca ekranınızın desteklediği kare hızları gösterilir. Önerilen grafik: " + GraphicsManager.LevelName(GraphicsManager.Recommended()));
                    Note("120 FPS'te en çok Dengeli, 90 FPS'te en çok HD kullanılır; seçiminiz saklanır, kare hızı düşürülünce geri gelir.");
                    Choice("Renk stili", Web.Performans.RenkYonetici.StilAdlari, () => Web.Performans.RenkYonetici.StilNo, v => Web.Performans.RenkYonetici.StilNo = v);
                    Row("Parlaklık", 0.6f, 1.6f, () => Web.Performans.RenkYonetici.Parlaklik, v => Web.Performans.RenkYonetici.Parlaklik = v);
                    Toggle("Çözünürlük hiç düşmesin (telefon ısınsa bile)", () => GraphicsManager.NetGoruntu, v => GraphicsManager.NetGoruntu = v);
                    Toggle("Otomatik grafik ayarı (ilk açılışta)", () => GraphicsManager.Auto, v => GraphicsManager.Auto = v);
                    Row("Görüş açısı (FOV)", 70f, 103f, () => SCSettings.FieldOfView, v => SCSettings.FieldOfView = v);
                    Row("Üçüncü şahıs kamera uzaklığı", 0.7f, 1.6f, () => SCSettings.TppDistance, v => SCSettings.TppDistance = v);
                    // Son maçın dakika dakika kare hızı, ısınma ve bellek kaydı: metin panoya kopyalanır
                    Button kop = null;
                    kop = UIKit.Btn(m_Body, "OlcumKopyala", "AKICILIK ÖLÇÜMÜNÜ KOPYALA", () =>
                    {
                        var pm = MobilePerformanceManager.Instance; if (pm == null) return;
                        bool var_ = pm.Olcum.Ozet.Dakikalar.Count > 0; if (var_) pm.Olcum.Kopyala();
                        kop.GetComponentInChildren<Text>().text = var_ ? "KOPYALANDI" : "ÖNCE BİR MAÇ OYNAYIN";
                    }, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(260f, m_Y - 6f), new Vector2(500f, 48f));
                    m_Y -= 66f;
                    break;
                case 3:
                    Toggle("Titreşim", () => SCSettings.Vibration, v => SCSettings.Vibration = v);
                    Toggle("Otomatik eşya toplama", () => SCSettings.AutoPickup, v => SCSettings.AutoPickup = v);
                    Toggle("Otomatik kapı açma", () => SCSettings.AutoDoor, v => SCSettings.AutoDoor = v);
                    Toggle("Kaskı gizle (koruma devam eder)", () => SCSettings.HideHelmet, v => SCSettings.HideHelmet = v);
                    Toggle("Nişanı basılı tut (kapalı: dokun-aç)", () => SCSettings.AimHold, v => SCSettings.AimHold = v);
                    break;
                case 4:
                    Note("Butonların yerini, boyutunu ve şeffaflığını değiştirin; 2-5 parmak düzenleri ve 3 kayıt yuvası.");
                    var b = UIKit.Btn(m_Body, "HudDuzenle", "HUD DÜZENLE", () =>
                    {
                        Close();
                        if (MobileHud.Instance != null && MobileHud.Instance.enabled) MobileHud.Instance.BeginEdit();
                    }, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(200f, m_Y - 40f), new Vector2(320f, 70f), true);
                    b.interactable = MobileHud.Instance != null && MobileHud.Instance.enabled;
                    if (!b.interactable) { m_Y -= 100f; Note("HUD düzenleme oyun içinde ve dokunmatik cihazda açılır."); }
                    break;
            }
        }

        void Note(string s)
        {
            UIKit.Txt(m_Body, "Not", s, 22, TextAnchor.MiddleLeft, new Color(0.75f, 0.75f, 0.72f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(560f, m_Y), new Vector2(1100f, 40f));
            m_Y -= 56f;
        }

        void Row(string label, float min, float max, Func<float> get, Action<float> set)
        {
            UIKit.Txt(m_Body, label, label, 24, TextAnchor.MiddleLeft, UIKit.TextCol, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(230f, m_Y), new Vector2(440f, 40f));
            Text val = UIKit.Txt(m_Body, label + "_d", "", 24, TextAnchor.MiddleRight, UIKit.Gold, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(1180f, m_Y), new Vector2(120f, 40f), true);
            var s = MakeSlider(m_Body, label + "_s", new Vector2(0f, 1f), new Vector2(820f, m_Y), min, max, v => { set(v); val.text = v.ToString(max > 10f ? "0" : "0.00"); });
            s.SetValueWithoutNotify(get()); val.text = get().ToString(max > 10f ? "0" : "0.00");
            m_Y -= 62f;
        }

        void Toggle(string label, Func<bool> get, Action<bool> set)
        {
            UIKit.Txt(m_Body, label, label, 24, TextAnchor.MiddleLeft, UIKit.TextCol, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(330f, m_Y), new Vector2(640f, 40f));
            Button btn = null;
            btn = UIKit.Btn(m_Body, label + "_b", get() ? "AÇIK" : "KAPALI", () => { set(!get()); btn.GetComponentInChildren<Text>().text = get() ? "AÇIK" : "KAPALI"; },
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(820f, m_Y), new Vector2(180f, 48f));
            m_Y -= 62f;
        }

        void Choice(string label, string[] options, Func<int> get, Action<int> set)
        {
            UIKit.Txt(m_Body, label, label, 24, TextAnchor.MiddleLeft, UIKit.TextCol, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(230f, m_Y), new Vector2(440f, 40f));
            var buttons = new List<Button>();
            for (int i = 0; i < options.Length; i++)
            {
                int k = i;
                var b = UIKit.Btn(m_Body, label + i, options[i], () => { set(k); Paint(buttons, get()); }, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(560f + i * 220f, m_Y), new Vector2(210f, 48f));
                buttons.Add(b);
            }
            Paint(buttons, get());
            m_Y -= 66f;
        }

        static void Paint(List<Button> bs, int sel)
        {
            for (int i = 0; i < bs.Count; i++) { var img = bs[i].GetComponent<Image>(); if (img != null) img.color = i == sel ? UIKit.Gold : UIKit.Dark2; }
        }

        /// <summary>Kodla kaydırıcı (sprite gerektirmez).</summary>
        public static Slider MakeSlider(RectTransform parent, string name, Vector2 anchor, Vector2 pos, float min, float max, UnityAction<float> onChange)
        {
            var root = UIKit.Rect(parent, name, anchor, anchor, pos, new Vector2(520f, 36f));
            var bg = UIKit.Img(root, "Arka", new Color(1f, 1f, 1f, 0.15f), new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(0f, 10f));
            var fillArea = UIKit.Rect(root, "DoluAlan", new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(-20f, 10f));
            var fill = UIKit.Img(fillArea, "Dolu", UIKit.Gold, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            fill.rectTransform.offsetMin = fill.rectTransform.offsetMax = Vector2.zero;
            var handleArea = UIKit.Rect(root, "TutamakAlan", Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-20f, 0f));
            var handle = UIKit.Img(handleArea, "Tutamak", Color.white, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(30f, 30f), true);
            handle.sprite = MiniMap.CircleSprite;
            var s = root.gameObject.AddComponent<Slider>();
            s.fillRect = fill.rectTransform; s.handleRect = handle.rectTransform; s.targetGraphic = handle;
            s.minValue = min; s.maxValue = max; s.direction = Slider.Direction.LeftToRight;
            s.onValueChanged.AddListener(onChange);
            return s;
        }
    }
}
