using System.Collections;
using System.Collections.Generic;
using SonCephe.Profile;
using SonCephe.UI.Hud;
using SonCephe.UI.Mobile;
using SonCephe.Weapons;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SonCephe.UI.Lobby
{
    /// <summary>
    /// SON CEPHE lobisi (referans: Lobi.PNG): sol üst logo, sol menü (Envanter, Karakter, Mesajlar, Görevler, İstatistikler),
    /// sağ üst profil kartı ve ayarlar, sol alt arkadaşlar, sağ alt harita/mod/takım seçimi ve altın BAŞLAT.
    /// Ortada gerçek zamanlı 3D asker (parmakla döndürülür), köpek ve elde seçili silah.
    /// Çevrim içi gerektiren bölümler (arkadaşlar, mesajlar, takımlı modlar) hizmet bağlanana kadar durumu dürüstçe söyler.
    /// </summary>
    public class LobbyController : MonoBehaviour
    {
        public GameObject erkek, askim;
        public Transform stage;
        public string mapScene = "Harita_SonCephe";
        public string testScene = "Sahne_KarakterTest";

        RectTransform m_Safe, m_Panel, m_PanelBody;
        Text m_Name, m_Level, m_Id, m_MapName, m_ModeName;
        RectTransform m_XpBar;
        int m_Map;
        static readonly string[] MapNames = { "Yıkık Şehir", "Eğitim Alanı" };

        void Start()
        {
            UIKit.SetMenuMode(true);
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
                es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                es.AddComponent<StandaloneInputModule>();
#endif
            }
            Build();
            ShowCharacter(PlayerProfile.Current.character);
            PlayerProfile.Changed += RefreshProfile;
            RefreshProfile();
        }

        void OnDestroy() { PlayerProfile.Changed -= RefreshProfile; }

        // ------------------------------------------------------------ yerleşim
        void Build()
        {
            m_Safe = UIKit.Canvas("LobiArayuz", 20, transform);
            // döndürme alanı (orta, butonların altında)
            var rot = UIKit.Img(m_Safe, "DondurmeAlani", new Color(0, 0, 0, 0), new Vector2(0.3f, 0.15f), new Vector2(0.7f, 0.95f), Vector2.zero, Vector2.zero, true);
            rot.rectTransform.offsetMin = rot.rectTransform.offsetMax = Vector2.zero;
            rot.gameObject.AddComponent<StageRotator>().target = stage;

            // logo
            UIKit.Txt(m_Safe, "Logo", "SON CEPHE", 64, TextAnchor.MiddleLeft, Color.white, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(290f, -70f), new Vector2(520f, 90f), true);
            UIKit.Img(m_Safe, "LogoCizgi", UIKit.Gold, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, -70f), new Vector2(8f, 70f));

            // sol menü
            string[] menu = { "ENVANTER", "KARAKTER", "MESAJLAR", "GÖREVLER", "İSTATİSTİKLER" };
            for (int i = 0; i < menu.Length; i++)
            {
                int k = i;
                MenuButton(m_Safe, menu[i], () => OpenPanel(k), new Vector2(0f, 1f), new Vector2(200f, -190f - i * 84f), new Vector2(330f, 70f));
            }

            // sağ üst profil
            var card = UIKit.Img(m_Safe, "Profil", UIKit.Dark, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-280f, -70f), new Vector2(400f, 104f), true).rectTransform;
            card.gameObject.AddComponent<Button>().onClick.AddListener(() => OpenPanel(5));
            var av = UIKit.Img(card, "Avatar", UIKit.Gold, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(52f, 0f), new Vector2(84f, 84f));
            av.sprite = MiniMap.CircleSprite;
            m_Name = UIKit.Txt(card, "Ad", "", 28, TextAnchor.MiddleLeft, Color.white, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(250f, -26f), new Vector2(280f, 36f), true);
            m_Level = UIKit.Txt(card, "Sv", "", 20, TextAnchor.MiddleLeft, UIKit.TextCol, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(160f + 40f, -60f), new Vector2(120f, 28f));
            m_XpBar = UIKit.Bar(card, "XP", UIKit.Gold, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(330f, -60f), new Vector2(170f, 10f));
            m_Id = UIKit.Txt(card, "ID", "", 16, TextAnchor.MiddleLeft, new Color(0.7f, 0.7f, 0.7f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(250f, -86f), new Vector2(280f, 22f));
            UIKit.Btn(m_Safe, "Ayarlar", "⚙", () => SettingsScreen.Open(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -70f), new Vector2(72f, 72f));

            // sol alt arkadaşlar
            var fr = UIKit.Img(m_Safe, "Arkadaslar", UIKit.Dark, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(250f, 140f), new Vector2(460f, 220f), true).rectTransform;
            UIKit.Txt(fr, "Baslik", "● ARKADAŞLAR", 24, TextAnchor.MiddleLeft, new Color(0.4f, 0.9f, 0.4f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(130f, -28f), new Vector2(240f, 36f), true);
            UIKit.Btn(fr, "Ekle", "+ EKLE", () => OpenPanel(6), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-75f, -28f), new Vector2(130f, 42f));
            UIKit.Txt(fr, "Durum", "Çevrim içi hizmet bağlı değil.\nArkadaş listesi hesap bağlanınca görünür.", 18, TextAnchor.MiddleCenter, new Color(0.75f, 0.75f, 0.72f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -20f), new Vector2(420f, 100f));

            // sağ alt: harita, mod, BAŞLAT
            var mapCard = UIKit.Img(m_Safe, "HaritaKart", UIKit.Dark, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-260f, 300f), new Vector2(460f, 110f), true).rectTransform;
            mapCard.gameObject.AddComponent<Button>().onClick.AddListener(() => { m_Map = (m_Map + 1) % MapNames.Length; RefreshMode(); });
            UIKit.Txt(mapCard, "Etiket", "HARİTA", 18, TextAnchor.MiddleLeft, UIKit.TextCol, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(110f, -26f), new Vector2(180f, 26f));
            m_MapName = UIKit.Txt(mapCard, "Ad", "", 34, TextAnchor.MiddleLeft, Color.white, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(200f, 36f), new Vector2(360f, 44f), true);
            UIKit.Txt(mapCard, "Ok", "›", 52, TextAnchor.MiddleCenter, Color.white, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-34f, 0f), new Vector2(50f, 80f), true);
            var modeCard = UIKit.Img(m_Safe, "ModKart", UIKit.Dark, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-260f, 215f), new Vector2(460f, 52f), true).rectTransform;
            modeCard.gameObject.AddComponent<Button>().onClick.AddListener(() => OpenPanel(7));
            m_ModeName = UIKit.Txt(modeCard, "Mod", "", 22, TextAnchor.MiddleCenter, UIKit.Gold, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            m_ModeName.rectTransform.offsetMin = m_ModeName.rectTransform.offsetMax = Vector2.zero;
            var start = UIKit.Btn(m_Safe, "Baslat", "BAŞLAT  »", StartMatch, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-260f, 100f), new Vector2(460f, 130f), true);
            var st = start.GetComponentInChildren<Text>(); st.fontSize = 60; st.color = new Color(0.08f, 0.07f, 0.05f); st.fontStyle = FontStyle.BoldAndItalic;
            start.GetComponent<Image>().color = UIKit.Gold;

            // açılır panel
            m_Panel = UIKit.Img(m_Safe, "Panel", new Color(0.04f, 0.05f, 0.06f, 0.94f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(120f, 0f), new Vector2(1300f, 820f), true).rectTransform;
            UIKit.Btn(m_Panel, "Kapat", "KAPAT", () => m_Panel.gameObject.SetActive(false), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-100f, -45f), new Vector2(160f, 56f), true);
            m_PanelBody = UIKit.Rect(m_Panel, "Icerik", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            m_PanelBody.offsetMin = new Vector2(40f, 30f); m_PanelBody.offsetMax = new Vector2(-40f, -90f);
            m_Panel.gameObject.SetActive(false);
            RefreshMode();
        }

        static Button MenuButton(RectTransform parent, string label, UnityEngine.Events.UnityAction a, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var b = UIKit.Btn(parent, label, label, a, anchor, anchor, pos, size);
            var t = b.GetComponentInChildren<Text>(); t.alignment = TextAnchor.MiddleLeft; t.fontSize = 28; t.fontStyle = FontStyle.Bold;
            t.rectTransform.offsetMin = new Vector2(34f, 0f);
            UIKit.Img(b.transform, "Kenar", UIKit.Gold, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(3f, 0f), new Vector2(6f, 0f));
            return b;
        }

        void RefreshProfile()
        {
            var p = PlayerProfile.Current;
            m_Name.text = p.username; m_Level.text = "Sv. " + p.level; m_Id.text = "ID: " + p.localId;
            UIKit.SetBar(m_XpBar, p.LevelProgress);
        }

        void RefreshMode()
        {
            m_MapName.text = MapNames[m_Map];
            m_ModeName.text = "MOD: " + LobbyChoice.ModeName + "   ·   değiştir";
        }

        // ------------------------------------------------------------ karakter
        void ShowCharacter(string id)
        {
            bool a = id == "Askim" && askim != null;
            if (erkek != null) erkek.SetActive(!a);
            if (askim != null) askim.SetActive(a);
            // lobide silah göğüs önünde çapraz, sabit durur (WeaponGripProfile.lobby pozu)
            var holder = ActiveHolder();
            if (holder != null) holder.lobbyPose = true;
            var dog = FindFirstObjectByType<Dog.DogCompanion>();
            if (dog != null) dog.owner = a ? askim.transform : erkek != null ? erkek.transform : null;
        }

        WeaponHolder ActiveHolder()
        {
            var go = askim != null && askim.activeSelf ? askim : erkek;
            return go != null ? go.GetComponent<WeaponHolder>() : null;
        }

        // ------------------------------------------------------------ paneller
        void ClearPanel() { for (int i = m_PanelBody.childCount - 1; i >= 0; i--) Destroy(m_PanelBody.GetChild(i).gameObject); }

        Text Title(string s) => UIKit.Txt(m_PanelBody, "Baslik", s, 38, TextAnchor.MiddleLeft, UIKit.Gold, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(300f, -10f), new Vector2(600f, 56f), true);
        Text Line(string s, float y, int size = 24, Color? c = null, float x = 600f, float w = 1180f) =>
            UIKit.Txt(m_PanelBody, "Satir", s, size, TextAnchor.MiddleLeft, c ?? UIKit.TextCol, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(x, y), new Vector2(w, 34f));

        void OpenPanel(int k)
        {
            ClearPanel();
            m_Panel.gameObject.SetActive(true);
            var p = PlayerProfile.Current;
            switch (k)
            {
                case 0: // envanter
                    Title("ENVANTER");
                    Line("Lobide elde tutulan silah:", -90f);
                    var holder = ActiveHolder();
                    string[] names = { "ANA SİLAH", "İKİNCİ SİLAH", "TABANCA", "BIÇAK" };
                    for (int i = 0; i < names.Length; i++)
                    {
                        int s = i;
                        var b = UIKit.Btn(m_PanelBody, "Silah" + i, names[i], () => { var h = ActiveHolder(); if (h != null) h.Equip(s); },
                            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(140f + i * 250f, -150f), new Vector2(230f, 60f));
                        b.interactable = holder != null;
                    }
                    Line("Maçta ekipman (kask, zırh, çanta, silahlar) haritadan toplanır; envanter oyunda Çanta butonuyla açılır.", -240f, 22);
                    Line("Kask görünümü: " + (Core.SCSettings.HideHelmet ? "gizli" : "görünür") + " (Ayarlar → Oynanış). Gizliyken koruma devam eder.", -290f, 22);
                    break;
                case 1: // karakter
                    Title("KARAKTER");
                    Line("Oyunda kullanılacak karakteri seçin:", -90f);
                    CharButton("ASKER (ERKEK)", "Erkek", 0);
                    CharButton("AŞKIM", "Askim", 1);
                    Line("Seçili: " + (p.character == "Askim" ? "Aşkım" : "Asker"), -260f, 24, UIKit.Gold);
                    break;
                case 2: // mesajlar
                    Title("MESAJLAR");
                    Line("Özel mesajlaşma çevrim içi hesap gerektirir.", -100f);
                    Line("Durum: çevrim içi hizmet (Unity Gaming Services) bu sürümde bağlı değil.", -150f, 22, new Color(1f, 0.6f, 0.4f));
                    break;
                case 3: // görevler
                    Title("GÜNLÜK GÖREVLER");
                    p.EnsureQuests(System.DateTime.Now);
                    for (int i = 0; i < PlayerProfile.QuestDefs.Length; i++)
                    {
                        var d = PlayerProfile.QuestDefs[i]; var q = p.Quest(d.id);
                        float y = -100f - i * 90f;
                        Line(d.title + "   (" + Mathf.Min(q.progress, d.target) + "/" + d.target + ")   +" + d.reward + " XP", y, 24, q.claimed ? new Color(0.5f, 0.5f, 0.5f) : UIKit.TextCol, 520f, 1000f);
                        string id = d.id;
                        var b = UIKit.Btn(m_PanelBody, "Al" + i, q.claimed ? "ALINDI" : "ÖDÜLÜ AL", () => { if (p.ClaimQuest(id)) OpenPanel(3); },
                            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-140f, y), new Vector2(220f, 56f), !q.claimed);
                        b.interactable = !q.claimed && q.progress >= d.target;
                    }
                    break;
                case 4: // istatistikler
                case 5: // profil
                    Title(k == 5 ? "PROFİL" : "İSTATİSTİKLER");
                    Line("Kullanıcı adı: " + p.username + "    ID: " + p.localId + "    Seviye: " + p.level + "  (" + p.xp + "/" + PlayerProfile.XpForLevel(p.level) + " XP)", -90f);
                    float kd = p.matches > 0 ? (float)p.kills / Mathf.Max(1, p.matches - p.wins) : 0f;
                    Line("Maç: " + p.matches + "   Galibiyet: " + p.wins + "   İlk 10: " + p.top10 + "   Etkisiz: " + p.kills + "   K/D: " + kd.ToString("0.00"), -140f);
                    Line("Toplam hasar: " + Mathf.RoundToInt(p.damage) + "   Hayatta kalma: " + Mathf.RoundToInt(p.survivalSeconds / 60f) + " dk", -185f);
                    if (k == 5) NameEditor(-240f);
                    Line("MAÇ GEÇMİŞİ", -300f, 26, UIKit.Gold);
                    if (p.history.Count == 0) Line("Henüz maç oynanmadı.", -345f, 22);
                    for (int i = 0; i < Mathf.Min(8, p.history.Count); i++)
                    {
                        var h = p.history[i];
                        Line(h.date + "   " + h.map + "   #" + h.placement + "   " + h.kills + " etkisiz   " + h.damage + " hasar   " + (h.survivalSec / 60) + " dk   +" + h.xp + " XP", -345f - i * 40f, 21);
                    }
                    break;
                case 6: // arkadaş ekle
                    Title("ARKADAŞ EKLE");
                    Line("ID ya da isimle arkadaş arama, istekler, takıma davet ve çevrim içi durum çevrim içi hesap gerektirir.", -100f, 22);
                    Line("Durum: çevrim içi hizmet bu sürümde bağlı değil (Aşama 7).", -150f, 22, new Color(1f, 0.6f, 0.4f));
                    Line("Sizin ID'niz: " + p.localId, -210f, 26, UIKit.Gold);
                    break;
                case 7: // oyun modu
                    Title("OYUN MODU");
                    ModeButton("TEK KİŞİLİK", 1, true, -110f);
                    ModeButton("4 KİŞİLİK TAKIM", 4, false, -190f);
                    ModeButton("8 KİŞİLİK TAKIM", 8, false, -270f);
                    ModeButton("ÖZEL ODA", 0, false, -350f);
                    ModeButton("ARKADAŞLARLA OYNA", -1, false, -430f);
                    Line("Takımlı modlar, özel oda ve arkadaşlarla oynama gerçek çok oyunculu sunucu gerektirir; bu sürümde kapalıdır.", -520f, 22, new Color(1f, 0.6f, 0.4f));
                    break;
            }
        }

        void CharButton(string label, string id, int i)
        {
            UIKit.Btn(m_PanelBody, "Karakter" + i, label, () => { PlayerProfile.Current.character = id; PlayerProfile.Current.Save(); ShowCharacter(id); OpenPanel(1); },
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(180f + i * 330f, -170f), new Vector2(300f, 70f), PlayerProfile.Current.character == id);
        }

        void ModeButton(string label, int size, bool available, float y)
        {
            var b = UIKit.Btn(m_PanelBody, label, label, () => { LobbyChoice.ModeName = label.ToLower(new System.Globalization.CultureInfo("tr-TR")); LobbyChoice.TeamSize = size; RefreshMode(); m_Panel.gameObject.SetActive(false); },
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(250f, y), new Vector2(440f, 62f), available);
            b.interactable = available;
        }

        void NameEditor(float y)
        {
            Line("Kullanıcı adı:", y, 24, null, 150f, 260f);
            var bg = UIKit.Img(m_PanelBody, "AdKutusu", new Color(1f, 1f, 1f, 0.1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(520f, y), new Vector2(420f, 50f), true);
            var txt = UIKit.Txt(bg.rectTransform, "Yazi", PlayerProfile.Current.username, 24, TextAnchor.MiddleLeft, Color.white, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            txt.rectTransform.offsetMin = new Vector2(12f, 0f); txt.rectTransform.offsetMax = Vector2.zero;
            var field = bg.gameObject.AddComponent<InputField>();
            field.textComponent = txt; field.text = PlayerProfile.Current.username; field.characterLimit = 16;
            field.onEndEdit.AddListener(s =>
            {
                s = (s ?? "").Trim();
                if (s.Length >= 3) { PlayerProfile.Current.username = s; PlayerProfile.Current.Save(); }
            });
        }

        // ------------------------------------------------------------ başlat
        void StartMatch()
        {
            string scene = m_Map == 0 ? mapScene : testScene;
            // büyük harita pakette değilse (ilk bulut derlemeleri) test sahnesi açılır
            if (!Application.CanStreamedLevelBeLoaded(scene) && Application.CanStreamedLevelBeLoaded(testScene)) scene = testScene;
            LobbyChoice.MapScene = scene;
            if (Application.CanStreamedLevelBeLoaded(scene)) StartCoroutine(Load(scene));
            else { OpenPanel(-1); Title("HATA"); Line("Sahne derleme listesinde yok: " + scene + ". Unity'de kurulumu çalıştırın.", -100f, 22, new Color(1f, 0.5f, 0.4f)); }
        }

        IEnumerator Load(string scene)
        {
            var cover = UIKit.Img(m_Safe, "Yukleniyor", new Color(0f, 0f, 0f, 0.92f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            cover.rectTransform.offsetMin = cover.rectTransform.offsetMax = Vector2.zero;
            var t = UIKit.Txt(cover.rectTransform, "Yazi", "YÜKLENİYOR…", 40, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800f, 80f), true);
            var bar = UIKit.Bar(cover.rectTransform, "Ilerleme", UIKit.Gold, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -70f), new Vector2(700f, 14f));
            yield return null;   // yükleme ekranı çizilsin
            Performance.MobilePerformanceManager.LoadingScreen();   // lobiden kalanlar yeni sahneden önce bırakılır (bellek tepe değeri düşer)
            var op = SceneManager.LoadSceneAsync(scene);
            while (!op.isDone) { UIKit.SetBar(bar, op.progress / 0.9f); t.text = "YÜKLENİYOR… %" + Mathf.RoundToInt(op.progress / 0.9f * 100f); yield return null; }
            UIKit.SetMenuMode(false);
        }
    }

    /// <summary>Lobideki karakteri parmakla/fareyle döndürür; bırakınca yavaşça öne döner.</summary>
    public class StageRotator : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
    {
        public Transform target;
        float m_Yaw, m_Vel; bool m_Held; float m_Idle;
        public void OnPointerDown(PointerEventData e) { m_Held = true; }
        public void OnPointerUp(PointerEventData e) { m_Held = false; m_Idle = 0f; }
        public void OnDrag(PointerEventData e) { m_Vel = -e.delta.x * 0.35f; m_Yaw += m_Vel; }
        void Update()
        {
            if (target == null) return;
            if (!m_Held) { m_Yaw += m_Vel; m_Vel = Mathf.Lerp(m_Vel, 0f, Time.deltaTime * 4f); m_Idle += Time.deltaTime; if (m_Idle > 4f) m_Yaw = Mathf.LerpAngle(m_Yaw, 0f, Time.deltaTime * 1.5f); }
            target.localRotation = Quaternion.Euler(0f, m_Yaw, 0f);
        }
    }
}
