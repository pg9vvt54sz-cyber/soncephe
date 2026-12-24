using System;
using System.Collections.Generic;
using SonCephe.Combat;
using SonCephe.Healing;
using SonCephe.Match;
using SonCephe.Player;
using SonCephe.Throwables;
using SonCephe.Weapons;
using UnityEngine;
using UnityEngine.UI;

namespace SonCephe.UI
{
    /// <summary>
    /// Savaş HUD'u (Aşama 3): can, kask ve zırh dayanıklılığı, silah ve mermi, iyileştirme ilerlemesi ve butonları,
    /// bomba sayısı, yerdeki eşya istemi, kalan oyuncu, ekran kenarı kırmızı hasar efekti ve hasar yönü okları.
    /// Diğer sistemler bağlanabilir alanlarla veri verir (envanter, silah denetleyicisi). Mobil HUD düzeni Aşama 8'de.
    /// </summary>
    public class CombatHud : MonoBehaviour
    {
        public static CombatHud Instance { get; private set; }
        /// <summary>Yerdeki eşya istemi ("AKM al (F)"); boş/null ise gizli. Envanter sistemi bağlar.</summary>
        public static Func<string> PickupPromptProvider;

        [Header("Bağlanabilir veri (boşsa varsayılan okunur)")]
        public GameObject player;
        /// <summary>0..1 dayanıklılık; kask/zırh yoksa negatif.</summary>
        public Func<float> helmetDurability, armorDurability;
        public Func<int> helmetLevel, armorLevel;
        /// <summary>Şarjördeki ve yedekteki mermi; silah mermisizse negatif.</summary>
        public Func<int> magAmmo, reserveAmmo;
        public Func<string> weaponName;

        IHealable m_Health;
        HealingUser m_Heal;
        ThrowController m_Throw;
        WeaponHolder m_Weapons;
        Camera m_Cam;

        RectTransform m_Root, m_HpFill, m_HpLag, m_HelmFill, m_ArmorFill, m_HealFill;
        Text m_HpText, m_Weapon, m_Ammo, m_Alive, m_Prompt, m_Msg, m_HealText, m_Grenade, m_HelmText, m_ArmorText;
        GameObject m_HealBar, m_PromptGo;
        Image m_Vignette, m_LowHp;
        readonly List<Image> m_Arrows = new List<Image>();
        readonly List<float> m_ArrowAngle = new List<float>(), m_ArrowT = new List<float>();
        readonly Text[] m_HealCounts = new Text[3];
        float m_VigA, m_MsgT, m_Lag = 1f;
        string m_LastHealMsg;
        // yazılar yalnızca değer değişince kurulur
        const int Unset = int.MinValue;
        Image m_HpImg, m_HelmImg, m_ArmorImg;
        int m_cHp = Unset, m_cHelm = Unset, m_cArmor = Unset, m_cMag = Unset, m_cRes = Unset, m_cFrag = Unset, m_cSmoke = Unset, m_cAlive = Unset, m_cHeal = Unset;
        readonly int[] m_cCounts = { Unset, Unset, Unset };
        string m_cHealName;
        float m_FindT;

        void Awake()
        {
            Instance = this;
            Build();
            CombatEvents.Damaged += OnDamaged;
        }

        void OnDestroy()
        {
            CombatEvents.Damaged -= OnDamaged;
            if (Instance == this) Instance = null;
        }

        void Start() { FindPlayer(); }

        void FindPlayer()
        {
            if (player == null)
            {
                var mm = MatchManager.Instance;
                if (mm != null && mm.LocalPlayer != null) player = mm.LocalPlayer.gameObject;
                else { var pc = FindFirstObjectByType<PlayerController>(); if (pc != null) player = pc.gameObject; }
            }
            if (player == null) return;
            m_Health = player.GetComponentInChildren<IHealable>();
            m_Heal = player.GetComponent<HealingUser>();
            m_Throw = player.GetComponent<ThrowController>();
            m_Weapons = player.GetComponent<WeaponHolder>();
        }

        public void ShowMessage(string s, float seconds = 2.5f)
        {
            if (string.IsNullOrEmpty(s)) return;
            m_Msg.text = s; m_MsgT = seconds;
        }

        public void SetVisible(bool v) { if (m_Root != null) m_Root.gameObject.SetActive(v); }

        // ------------------------------------------------------------ kurulum
        void Build()
        {
            m_Root = UIKit.Canvas("SavasHUD", 10, transform);
            var full = m_Root.parent;   // vinyet güvenli alanın dışına da taşsın
            m_Vignette = UIKit.Img(full, "HasarVinyeti", new Color(1f, 1f, 1f, 0f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var vt = UIKit.Vignette(new Color(0.75f, 0.02f, 0.02f, 1f));
            m_Vignette.sprite = Sprite.Create(vt, new Rect(0, 0, vt.width, vt.height), new Vector2(0.5f, 0.5f));
            m_Vignette.transform.SetAsFirstSibling();
            m_LowHp = UIKit.Img(full, "DusukCan", new Color(1f, 1f, 1f, 0f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            m_LowHp.sprite = m_Vignette.sprite;
            m_LowHp.transform.SetSiblingIndex(1);

            // hasar yönü okları
            var arrowSprite = UIKit.Arrow();
            var arrows = UIKit.Rect(m_Root, "HasarYonu", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            for (int i = 0; i < 6; i++)
            {
                var a = UIKit.Img(arrows, "Ok" + i, new Color(0.95f, 0.15f, 0.1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(70f, 46f));
                a.sprite = arrowSprite;
                m_Arrows.Add(a); m_ArrowAngle.Add(0f); m_ArrowT.Add(0f);
            }

            // alt orta: can + kask + zırh
            var bottom = UIKit.Rect(m_Root, "AltOrta", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 26f), new Vector2(620f, 120f), new Vector2(0.5f, 0f));
            m_HpLag = UIKit.Bar(bottom, "CanGecikme", new Color(0.85f, 0.25f, 0.2f, 0.9f), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 14f), new Vector2(0f, 22f));
            m_HpFill = UIKit.Bar(m_HpLag.parent.parent, "Can", new Color(0.93f, 0.93f, 0.9f, 1f), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 14f), new Vector2(0f, 22f));
            m_HpFill.parent.GetComponent<Image>().color = new Color(0, 0, 0, 0);
            m_HpImg = m_HpFill.GetComponent<Image>();
            m_HpText = UIKit.Txt(bottom, "CanYazi", "100", 22, TextAnchor.MiddleCenter, Color.black, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 14f), new Vector2(0f, 22f), true);
            m_HpText.GetComponent<Shadow>().enabled = false;
            m_HelmFill = UIKit.Bar(bottom, "Kask", new Color(0.55f, 0.75f, 0.95f, 1f), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(60f, 46f), new Vector2(120f, 10f));
            m_HelmText = UIKit.Txt(bottom, "KaskYazi", "Kask", 18, TextAnchor.MiddleLeft, UIKit.TextCol, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(200f, 46f), new Vector2(150f, 24f));
            m_ArmorFill = UIKit.Bar(bottom, "Zirh", new Color(0.55f, 0.75f, 0.95f, 1f), new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-60f, 46f), new Vector2(120f, 10f));
            m_ArmorText = UIKit.Txt(bottom, "ZirhYazi", "Zırh", 18, TextAnchor.MiddleRight, UIKit.TextCol, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-200f, 46f), new Vector2(150f, 24f));
            m_HelmImg = m_HelmFill.GetComponent<Image>(); m_ArmorImg = m_ArmorFill.GetComponent<Image>();
            m_Weapon = UIKit.Txt(bottom, "Silah", "", 26, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 84f), new Vector2(300f, 32f), true);
            m_Ammo = UIKit.Txt(bottom, "Mermi", "", 34, TextAnchor.MiddleCenter, UIKit.TextCol, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 54f), new Vector2(300f, 36f), true);
            m_Grenade = UIKit.Txt(bottom, "Bomba", "", 20, TextAnchor.MiddleLeft, UIKit.TextCol, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(120f, 84f), new Vector2(220f, 30f));

            // iyileştirme ilerlemesi (orta alt)
            m_HealBar = UIKit.Rect(m_Root, "Iyilestirme", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 260f), new Vector2(360f, 60f)).gameObject;
            m_HealText = UIKit.Txt(m_HealBar.transform, "Yazi", "", 24, TextAnchor.MiddleCenter, UIKit.TextCol, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -14f), new Vector2(0f, 28f), true);
            m_HealFill = UIKit.Bar(m_HealBar.transform, "Cubuk", UIKit.Gold, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 10f), new Vector2(0f, 14f));
            m_HealBar.SetActive(false);

            // iyileştirme butonları (sağ alt, alt satır üstü)
            string[] ids = { HealingRules.Bandaj.id, HealingRules.IlkYardim.id, HealingRules.SaglikCantasi.id };
            string[] names = { "Bandaj", "İlk Yardım", "Sağlık Ç." };
            for (int i = 0; i < 3; i++)
            {
                string id = ids[i];
                var b = UIKit.Btn(m_Root, "Iyilestir_" + id, names[i], () => { if (m_Heal != null && !m_Heal.Begin(id)) ShowMessage(m_Heal.LastMessage); },
                    new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(400f + i * 150f, 60f), new Vector2(140f, 56f));
                b.GetComponentInChildren<Text>().fontSize = 20;
                m_HealCounts[i] = UIKit.Txt(b.transform, "Adet", "", 18, TextAnchor.UpperRight, UIKit.Gold, Vector2.zero, Vector2.one, new Vector2(-6f, -2f), Vector2.zero, true);
            }

            // sağ üst: kalan oyuncu
            var alive = UIKit.Img(m_Root, "Kalan", UIKit.Dark, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-110f, -300f), new Vector2(200f, 44f));
            m_Alive = UIKit.Txt(alive.transform, "Yazi", "", 24, TextAnchor.MiddleCenter, UIKit.TextCol, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);

            // eşya istemi (orta sağ)
            var pr = UIKit.Img(m_Root, "EsyaIstemi", UIKit.Dark, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(330f, -60f), new Vector2(380f, 54f));
            m_PromptGo = pr.gameObject;
            m_Prompt = UIKit.Txt(pr.transform, "Yazi", "", 24, TextAnchor.MiddleCenter, UIKit.TextCol, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            m_PromptGo.SetActive(false);

            // mesaj satırı
            m_Msg = UIKit.Txt(m_Root, "Mesaj", "", 26, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -200f), new Vector2(900f, 40f), true);
        }

        // ------------------------------------------------------------ olaylar
        bool IsMine(GameObject victim)
        {
            if (player == null || victim == null) return false;
            return victim == player || victim.transform.IsChildOf(player.transform);
        }

        void OnDamaged(GameObject victim, DamageInfo d, float applied)
        {
            if (!IsMine(victim) || applied <= 0f) return;
            m_VigA = Mathf.Clamp01(Mathf.Max(m_VigA, 0.35f + applied / 45f));
            if (d.type == DamageType.Fall || d.type == DamageType.Zone || d.direction.sqrMagnitude < 0.001f) return;
            Vector3 from = -d.direction;
            if (d.instigator != null) from = d.instigator.transform.position - player.transform.position;
            from.y = 0f;
            if (from.sqrMagnitude < 0.0001f) return;
            // en eski oku kullan
            int k = 0;
            for (int i = 1; i < m_ArrowT.Count; i++) if (m_ArrowT[i] < m_ArrowT[k]) k = i;
            m_ArrowAngle[k] = Mathf.Atan2(from.x, from.z) * Mathf.Rad2Deg;
            m_ArrowT[k] = 1.6f;
        }

        // ------------------------------------------------------------ güncelleme
        void Update()
        {
            float dt = Time.deltaTime;
            if ((m_Health == null || player == null) && (m_FindT -= Time.unscaledDeltaTime) <= 0f) { m_FindT = 0.25f; FindPlayer(); }
            if (m_Cam == null) m_Cam = Camera.main;

            float hp = m_Health != null ? m_Health.Health : 0f, max = m_Health != null ? Mathf.Max(1f, m_Health.MaxHealth) : 100f;
            float v = hp / max;
            UIKit.SetBar(m_HpFill, v);
            m_Lag = Mathf.MoveTowards(m_Lag, v, dt * (m_Lag > v ? 0.35f : 5f));
            if (m_Lag < v) m_Lag = v;
            UIKit.SetBar(m_HpLag, m_Lag);
            m_HpImg.color = v < 0.25f ? new Color(0.95f, 0.3f, 0.25f) : new Color(0.93f, 0.93f, 0.9f);
            if (UIKit.Changed(ref m_cHp, Mathf.CeilToInt(hp))) m_HpText.text = m_cHp.ToString();

            Durability(m_HelmFill, m_HelmImg, m_HelmText, helmetDurability, helmetLevel, "Kask", ref m_cHelm);
            Durability(m_ArmorFill, m_ArmorImg, m_ArmorText, armorDurability, armorLevel, "Zırh", ref m_cArmor);

            string wn = weaponName != null ? weaponName() : (m_Weapons != null && m_Weapons.CurrentWeapon != null ? m_Weapons.CurrentWeapon.displayName : "Yumruk");
            m_Weapon.text = wn;
            int mag = magAmmo != null ? magAmmo() : -1, res = reserveAmmo != null ? reserveAmmo() : -1;
            bool magCh = UIKit.Changed(ref m_cMag, mag), resCh = UIKit.Changed(ref m_cRes, res);
            if (magCh || resCh)
            {
                m_Ammo.text = mag >= 0 ? (res >= 0 ? $"{mag} / {res}" : mag.ToString()) : "";
                m_Ammo.color = mag == 0 ? UIKit.Red : UIKit.TextCol;
            }
            if (m_Throw != null)
            {
                bool f = UIKit.Changed(ref m_cFrag, m_Throw.Count(ThrowableKind.Frag)), s = UIKit.Changed(ref m_cSmoke, m_Throw.Count(ThrowableKind.Smoke));
                if (f || s) m_Grenade.text = $"El bombası: {m_cFrag}   Sis: {m_cSmoke}";
            }

            // iyileştirme
            if (m_Heal != null)
            {
                m_HealBar.SetActive(m_Heal.IsHealing);
                if (m_Heal.IsHealing)
                {
                    UIKit.SetBar(m_HealFill, m_Heal.Progress);
                    float left = m_Heal.Current.duration * (1f - m_Heal.Progress);
                    bool nameCh = UIKit.Changed(ref m_cHealName, m_Heal.Current.displayName);
                    if (UIKit.Changed(ref m_cHeal, Mathf.RoundToInt(left * 10f)) || nameCh) m_HealText.text = $"{m_cHealName}  {left:0.0} sn";
                }
                HealCount(0, HealingRules.Bandaj.id); HealCount(1, HealingRules.IlkYardim.id); HealCount(2, HealingRules.SaglikCantasi.id);
                if (m_Heal.LastMessage != m_LastHealMsg) { m_LastHealMsg = m_Heal.LastMessage; if (!m_Heal.IsHealing) ShowMessage(m_LastHealMsg); }
            }

            // kalan
            var mm = MatchManager.Instance;
            if (UIKit.Changed(ref m_cAlive, mm != null ? mm.AliveCount : -1)) m_Alive.text = mm != null ? $"Kalan: {m_cAlive}" : "";
            m_Alive.transform.parent.gameObject.SetActive(mm != null);

            // eşya istemi
            string prompt = PickupPromptProvider != null ? PickupPromptProvider() : null;
            if (string.IsNullOrEmpty(prompt)) prompt = SonCephe.Map.DoorInteractor.FocusText;
            m_PromptGo.SetActive(!string.IsNullOrEmpty(prompt));
            if (!string.IsNullOrEmpty(prompt)) m_Prompt.text = prompt;

            // mesaj
            if (m_MsgT > 0f) { m_MsgT -= dt; m_Msg.color = new Color(UIKit.Gold.r, UIKit.Gold.g, UIKit.Gold.b, Mathf.Clamp01(m_MsgT)); }
            else m_Msg.text = "";

            // vinyet
            m_VigA = Mathf.MoveTowards(m_VigA, 0f, dt * 0.9f);
            m_Vignette.color = new Color(1f, 1f, 1f, m_VigA);
            float low = hp > 0f && v < 0.25f ? (0.35f + 0.25f * Mathf.Sin(Time.time * 5f)) * (1f - v / 0.25f) : 0f;
            m_LowHp.color = new Color(1f, 1f, 1f, low);

            // oklar: kameraya göre
            float camYaw = m_Cam != null ? m_Cam.transform.eulerAngles.y : (player != null ? player.transform.eulerAngles.y : 0f);
            for (int i = 0; i < m_Arrows.Count; i++)
            {
                if (m_ArrowT[i] <= 0f) { if (m_Arrows[i].color.a > 0f) m_Arrows[i].color = new Color(0.95f, 0.15f, 0.1f, 0f); continue; }
                m_ArrowT[i] -= dt;
                float rel = Mathf.DeltaAngle(camYaw, m_ArrowAngle[i]) * Mathf.Deg2Rad;
                var rt = m_Arrows[i].rectTransform;
                rt.anchoredPosition = new Vector2(Mathf.Sin(rel), Mathf.Cos(rel)) * 230f;
                rt.localRotation = Quaternion.Euler(0f, 0f, -rel * Mathf.Rad2Deg);
                m_Arrows[i].color = new Color(0.95f, 0.15f, 0.1f, Mathf.Clamp01(m_ArrowT[i]) * 0.9f);
            }
        }

        void HealCount(int i, string id) { if (UIKit.Changed(ref m_cCounts[i], m_Heal.CountOf(id))) m_HealCounts[i].text = m_cCounts[i].ToString(); }

        static void Durability(RectTransform fill, Image img, Text label, Func<float> dur, Func<int> lvl, string name, ref int cache)
        {
            float d = dur != null ? dur() : -1f;
            bool has = d >= 0f;
            fill.parent.gameObject.SetActive(has);
            label.gameObject.SetActive(has);
            if (!has) return;
            UIKit.SetBar(fill, d);
            int l = lvl != null ? lvl() : 0;
            if (UIKit.Changed(ref cache, l)) label.text = l > 0 ? $"{name} {l}" : name;
            img.color = d < 0.3f ? new Color(0.95f, 0.45f, 0.3f) : new Color(0.55f, 0.75f, 0.95f);
        }
    }
}
