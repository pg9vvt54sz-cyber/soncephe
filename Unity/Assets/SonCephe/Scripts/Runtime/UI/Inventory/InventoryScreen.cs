using System.Collections.Generic;
using System.Text;
using SonCephe.Core;
using SonCephe.Items;
using SonCephe.Weapons;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SonCephe.UI.InventoryUI
{
    /// <summary>
    /// Envanter ekranı (uGUI, kodla kurulur). Sol: yakındaki yerdeki eşyalar; orta: çanta ve kapasite çubuğu;
    /// sağ: ekipman yuvaları. Sürükle-bırak ve dokunma ile çalışır. Tab / mobil "Çanta" butonu ile açılır.
    /// </summary>
    public class InventoryScreen : MonoBehaviour
    {
        public ItemDatabase database;
        public Inventory target;
        public ItemPickup pickup;
        public int sortingOrder = 60;

        public static InventoryScreen Instance { get; private set; }
        public static bool IsOpen => Instance != null && Instance.m_Open;

        static readonly Color ColBg = new Color(0.05f, 0.06f, 0.07f, 0.86f);
        static readonly Color ColPanel = new Color(0.12f, 0.13f, 0.14f, 0.95f);
        static readonly Color ColRow = new Color(0.19f, 0.2f, 0.21f, 1f);
        static readonly Color ColRowSel = new Color(0.42f, 0.33f, 0.12f, 1f);
        static readonly Color ColGold = new Color(0.96f, 0.76f, 0.26f, 1f);
        static readonly Color ColText = new Color(0.92f, 0.92f, 0.9f, 1f);
        static readonly Color ColDim = new Color(0.6f, 0.62f, 0.62f, 1f);
        static readonly Color ColSlot = new Color(0.16f, 0.17f, 0.18f, 1f);

        const float RowH = 62f;

        Canvas m_Canvas;
        RectTransform m_CanvasRt, m_Root, m_GroundContent, m_BagContent, m_Ghost;
        Image m_CapFill;
        Text m_CapText, m_InfoText;
        Button m_DropButton;
        readonly Dictionary<SlotKind, (Image bg, Image icon, Text label, Text name)> m_Slots = new Dictionary<SlotKind, (Image, Image, Text, Text)>();
        Font m_Font;
        bool m_Open, m_BlockedByMe, m_Dirty = true;
        float m_PollTimer;
        string m_GroundSig = "";
        DragPayload m_Drag, m_Selected;

        static readonly SlotKind[] SlotOrder =
            { SlotKind.Primary, SlotKind.Secondary, SlotKind.Pistol, SlotKind.Knife, SlotKind.Throwable, SlotKind.Helmet, SlotKind.Armor, SlotKind.Backpack };

        public static string SlotTitle(SlotKind k)
        {
            switch (k)
            {
                case SlotKind.Primary: return "ANA SİLAH";
                case SlotKind.Secondary: return "İKİNCİ SİLAH";
                case SlotKind.Pistol: return "TABANCA";
                case SlotKind.Knife: return "BIÇAK";
                case SlotKind.Throwable: return "BOMBA";
                case SlotKind.Helmet: return "KASK";
                case SlotKind.Armor: return "ZIRH";
                default: return "ÇANTA";
            }
        }

        void Awake()
        {
            Instance = this;
            if (database != null) ItemDatabase.Instance = database;
            m_Font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Build();
            m_Root.gameObject.SetActive(false);
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            if (m_BlockedByMe) SCInput.BlockGameplay = false;
            if (target != null) target.Changed -= MarkDirty;
        }

        void MarkDirty() => m_Dirty = true;

        void Bind()
        {
            if (target != null) return;
            if (pickup == null) pickup = ItemPickup.Local;
            if (pickup != null) target = pickup.GetComponent<Inventory>();
            if (target == null) target = FindFirstObjectByType<Inventory>();
            if (target != null) target.Changed += MarkDirty;
            if (pickup == null && target != null) pickup = target.GetComponent<ItemPickup>();
        }

        // ------------------------------------------------------------ aç / kapa
        public void Toggle() { if (m_Open) Close(); else Open(); }

        public void Open()
        {
            Bind();
            if (target == null) return;
            m_Open = true;
            m_Root.gameObject.SetActive(true);
            if (!SCInput.BlockGameplay) { SCInput.BlockGameplay = true; m_BlockedByMe = true; }
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            m_Selected = null;
            m_Dirty = true;
        }

        public void Close()
        {
            m_Open = false;
            EndDrag();
            m_Root.gameObject.SetActive(false);
            if (m_BlockedByMe) { SCInput.BlockGameplay = false; m_BlockedByMe = false; }
        }

        void Update()
        {
            bool toggle;
            if (m_Open && m_BlockedByMe)
            {
                // menü açıkken girişler kapalı: yalnız envanter / geri tuşunu oku
                SCInput.BlockGameplay = false;
                toggle = SCInput.Down(SCAction.Inventory) || SCInput.Down(SCAction.Pause);
                SCInput.BlockGameplay = true;
            }
            else toggle = SCInput.Down(SCAction.Inventory);
            if (toggle) { Toggle(); return; }
            if (!m_Open) return;
            if (target == null) { Close(); return; }

            m_PollTimer -= Time.unscaledDeltaTime;
            if (m_PollTimer <= 0f)
            {
                m_PollTimer = 0.3f;
                string sig = GroundSignature();
                if (sig != m_GroundSig) { m_GroundSig = sig; m_Dirty = true; }
            }
            if (m_Dirty && m_Drag == null) { m_Dirty = false; Refresh(); }   // sürükleme sırasında satırları yeniden kurma
        }

        string GroundSignature()
        {
            if (pickup == null) return "";
            var sb = new StringBuilder();
            foreach (var w in pickup.Nearby) if (w != null) sb.Append(w.GetInstanceID()).Append(':').Append(w.count).Append(',');
            return sb.ToString();
        }

        // ------------------------------------------------------------ kurulum
        void Build()
        {
            var cgo = new GameObject("EnvanterTuvali", typeof(RectTransform));
            cgo.transform.SetParent(transform, false);
            m_Canvas = cgo.AddComponent<Canvas>();
            m_Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            m_Canvas.sortingOrder = sortingOrder;
            var scaler = cgo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.6f;
            cgo.AddComponent<GraphicRaycaster>();
            m_CanvasRt = cgo.GetComponent<RectTransform>();
            EnsureEventSystem();

            var bg = Panel(m_CanvasRt, "Arkaplan", ColBg);
            Stretch(bg.rectTransform, Vector2.zero, Vector2.one);
            m_Root = bg.rectTransform;

            var safe = new GameObject("GuvenliAlan", typeof(RectTransform)).GetComponent<RectTransform>();
            safe.SetParent(m_Root, false);
            Stretch(safe, Vector2.zero, Vector2.one);
            safe.gameObject.AddComponent<SafeAreaFitter>();

            var title = Label(safe, "ENVANTER", 40, ColGold, TextAnchor.MiddleLeft, FontStyle.Bold);
            Place(title.rectTransform, new Vector2(0.02f, 0.91f), new Vector2(0.5f, 0.99f));
            var close = MakeButton(safe, "KAPAT", Close);
            Place(close, new Vector2(0.86f, 0.915f), new Vector2(0.98f, 0.985f));

            // sol: yakındakiler
            var left = Column(safe, "YAKINDAKİLER", new Vector2(0.02f, 0.03f), new Vector2(0.31f, 0.9f), SourceKind.Ground, out m_GroundContent, 0.86f);
            // orta: çanta
            var mid = Column(safe, "ÇANTA", new Vector2(0.33f, 0.03f), new Vector2(0.64f, 0.9f), SourceKind.Bag, out m_BagContent, 0.74f);
            var capBg = Panel(mid, "Kapasite", new Vector2(0.03f, 0.85f), new Vector2(0.97f, 0.885f), new Color(0.08f, 0.08f, 0.08f, 1f));
            m_CapFill = Panel(capBg.rectTransform, "Dolu", ColGold);
            m_CapFill.type = Image.Type.Filled; m_CapFill.fillMethod = Image.FillMethod.Horizontal; m_CapFill.fillAmount = 0f;
            Stretch(m_CapFill.rectTransform, Vector2.zero, Vector2.one);
            m_CapText = Label(capBg.rectTransform, "0 / 50", 22, Color.black, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(m_CapText.rectTransform, Vector2.zero, Vector2.one);
            m_InfoText = Label(mid, "Bir eşyaya dokun ya da sürükle.", 22, ColDim, TextAnchor.MiddleLeft, FontStyle.Normal);
            Place(m_InfoText.rectTransform, new Vector2(0.03f, 0.015f), new Vector2(0.66f, 0.1f));
            var drop = MakeButton(mid, "BIRAK", DropSelected);
            Place(drop, new Vector2(0.69f, 0.02f), new Vector2(0.97f, 0.095f));
            m_DropButton = drop.GetComponent<Button>();
            m_DropButton.interactable = false;

            // sağ: ekipman yuvaları (2 sütun x 4 satır)
            var right = Panel(safe, "Ekipman", new Vector2(0.66f, 0.03f), new Vector2(0.98f, 0.9f), ColPanel).rectTransform;
            var rt = Label(right, "EKİPMAN", 28, ColGold, TextAnchor.MiddleLeft, FontStyle.Bold);
            Place(rt.rectTransform, new Vector2(0.04f, 0.92f), new Vector2(0.96f, 0.99f));
            for (int i = 0; i < SlotOrder.Length; i++)
            {
                int col = i % 2, row = i / 2;
                float x0 = 0.04f + col * 0.48f, y1 = 0.9f - row * 0.225f;
                var s = SlotOrder[i];
                var sbg = Panel(right, "Yuva_" + s, new Vector2(x0, y1 - 0.21f), new Vector2(x0 + 0.44f, y1), ColSlot);
                var zone = sbg.gameObject.AddComponent<InvDropZone>();
                zone.target = SourceKind.Slot; zone.slot = s; zone.screen = this;
                var view = sbg.gameObject.AddComponent<InvItemView>();
                view.screen = this;
                var lab = Label(sbg.rectTransform, SlotTitle(s), 18, ColDim, TextAnchor.UpperLeft, FontStyle.Bold);
                Place(lab.rectTransform, new Vector2(0.05f, 0.72f), new Vector2(0.95f, 0.96f));
                var icon = Panel(sbg.rectTransform, "Ikon", new Vector2(0.25f, 0.28f), new Vector2(0.75f, 0.74f), Color.white);
                icon.preserveAspect = true; icon.raycastTarget = false;
                var nm = Label(sbg.rectTransform, "—", 20, ColText, TextAnchor.LowerCenter, FontStyle.Normal);
                Place(nm.rectTransform, new Vector2(0.03f, 0.03f), new Vector2(0.97f, 0.3f));
                m_Slots[s] = (sbg, icon, lab, nm);
            }
        }

        static void EnsureEventSystem()
        {
            if (EventSystem.current != null || FindFirstObjectByType<EventSystem>() != null) return;
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM && SC_INPUT_SYSTEM
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }

        RectTransform Column(RectTransform parent, string title, Vector2 min, Vector2 max, SourceKind kind, out RectTransform content, float listTop)
        {
            var p = Panel(parent, title, min, max, ColPanel);
            var zone = p.gameObject.AddComponent<InvDropZone>();
            zone.target = kind; zone.screen = this;
            var t = Label(p.rectTransform, title, 28, ColGold, TextAnchor.MiddleLeft, FontStyle.Bold);
            Place(t.rectTransform, new Vector2(0.04f, 0.92f), new Vector2(0.96f, 0.99f));
            // kaydırılabilir liste
            var view = new GameObject("Liste", typeof(RectTransform)).GetComponent<RectTransform>();
            view.SetParent(p.rectTransform, false);
            Place(view, new Vector2(0.03f, kind == SourceKind.Bag ? 0.12f : 0.02f), new Vector2(0.97f, listTop));
            var vimg = view.gameObject.AddComponent<Image>(); vimg.color = new Color(0f, 0f, 0f, 0.01f);
            view.gameObject.AddComponent<RectMask2D>();
            content = new GameObject("Icerik", typeof(RectTransform)).GetComponent<RectTransform>();
            content.SetParent(view, false);
            content.anchorMin = new Vector2(0f, 1f); content.anchorMax = new Vector2(1f, 1f); content.pivot = new Vector2(0.5f, 1f);
            content.offsetMin = Vector2.zero; content.offsetMax = Vector2.zero;
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = view; sr.horizontal = false; sr.vertical = true;
            sr.movementType = ScrollRect.MovementType.Clamped; sr.scrollSensitivity = 30f;
            var vz = view.gameObject.AddComponent<InvDropZone>();
            vz.target = kind; vz.screen = this;
            return p.rectTransform;
        }

        // ------------------------------------------------------------ yenileme
        void Refresh()
        {
            Bind();
            if (target == null) return;
            var m = target.Model;
            // yakındakiler
            Clear(m_GroundContent);
            int i = 0;
            if (pickup != null)
                foreach (var w in pickup.Nearby)
                {
                    if (w == null || w.def == null || !w.gameObject.activeInHierarchy) continue;
                    Row(m_GroundContent, i++, w.def, w.count, new DragPayload { source = SourceKind.Ground, world = w, def = w.def }, w.durability);
                }
            if (i == 0) EmptyRow(m_GroundContent, "Yakında eşya yok");
            SetContentHeight(m_GroundContent, i);

            // çanta
            Clear(m_BagContent);
            i = 0;
            foreach (var s in m.Bag)
            {
                if (s.def == null) continue;
                var p = new DragPayload { source = SourceKind.Bag, stack = s, def = s.def };
                Row(m_BagContent, i++, s.def, s.count, p, -1f, m_Selected != null && m_Selected.stack == s);
            }
            if (i == 0) EmptyRow(m_BagContent, "Çanta boş");
            SetContentHeight(m_BagContent, i);
            float cap = m.Capacity, used = m.UsedWeight;
            m_CapFill.fillAmount = cap > 0f ? Mathf.Clamp01(used / cap) : 0f;
            m_CapText.text = $"{Mathf.CeilToInt(used)} / {Mathf.RoundToInt(cap)}";

            // yuvalar
            foreach (var s in SlotOrder)
            {
                var (bg, icon, _, nm) = m_Slots[s];
                var def = SlotDef(s, out float dur);
                var view = bg.GetComponent<InvItemView>();
                view.payload = def != null ? new DragPayload { source = SourceKind.Slot, slot = s, def = def } : null;
                icon.sprite = def != null ? def.icon : null;
                icon.color = def != null && def.icon != null ? Color.white : new Color(1f, 1f, 1f, 0f);
                string extra = "";
                if (s == SlotKind.Throwable && def != null) extra = " x" + m.Count(def.id);
                if (dur >= 0f && def != null && def.durability > 0f) extra = $"  %{Mathf.RoundToInt(100f * dur / def.durability)}";
                nm.text = def != null ? def.FullName + extra : "—";
                bg.color = ColSlot;
            }
            m_DropButton.interactable = m_Selected != null;
            if (m_Selected == null) m_InfoText.text = "Bir eşyaya dokun ya da sürükle.";
        }

        ItemDefinition SlotDef(SlotKind s, out float durability)
        {
            durability = -1f;
            var m = target.Model;
            switch (s)
            {
                case SlotKind.Primary: return target.WeaponDefIn(WeaponSlot.Primary);
                case SlotKind.Secondary: return target.WeaponDefIn(WeaponSlot.Secondary);
                case SlotKind.Pistol: return target.WeaponDefIn(WeaponSlot.Pistol);
                case SlotKind.Knife: return target.WeaponDefIn(WeaponSlot.Knife);
                case SlotKind.Throwable:
                    var d = (database != null ? database : ItemDatabase.Instance)?.Get(target.selectedThrowable);
                    return d != null && m.Count(d.id) > 0 ? d : null;
                case SlotKind.Helmet: if (m.Helmet != null) durability = m.Helmet.durability; return m.Helmet?.def;
                case SlotKind.Armor: if (m.Armor != null) durability = m.Armor.durability; return m.Armor?.def;
                default: return m.Backpack?.def;
            }
        }

        void Row(RectTransform content, int index, ItemDefinition def, int count, DragPayload payload, float durability, bool selected = false)
        {
            var bg = Panel(content, "Satir", selected ? ColRowSel : ColRow);
            var rt = bg.rectTransform;
            rt.anchorMin = new Vector2(0f, 1f); rt.anchorMax = new Vector2(1f, 1f); rt.pivot = new Vector2(0.5f, 1f);
            rt.offsetMin = new Vector2(0f, -(index + 1) * RowH + 4f);
            rt.offsetMax = new Vector2(0f, -index * RowH);
            var view = bg.gameObject.AddComponent<InvItemView>();
            view.payload = payload; view.screen = this;
            var icon = Panel(rt, "Ikon", Color.white);
            icon.sprite = def.icon; icon.preserveAspect = true; icon.raycastTarget = false;
            if (def.icon == null) icon.color = new Color(1f, 1f, 1f, 0.08f);
            icon.rectTransform.anchorMin = new Vector2(0f, 0f); icon.rectTransform.anchorMax = new Vector2(0f, 1f);
            icon.rectTransform.offsetMin = new Vector2(6f, 4f); icon.rectTransform.offsetMax = new Vector2(56f, -4f);
            var name = Label(rt, def.FullName, 24, ColText, TextAnchor.MiddleLeft, FontStyle.Normal);
            name.rectTransform.anchorMin = Vector2.zero; name.rectTransform.anchorMax = Vector2.one;
            name.rectTransform.offsetMin = new Vector2(66f, 0f); name.rectTransform.offsetMax = new Vector2(-90f, 0f);
            string right = count > 1 ? count.ToString() : "";
            if (durability >= 0f && def.durability > 0f) right = "%" + Mathf.RoundToInt(100f * durability / def.durability);
            var cnt = Label(rt, right, 24, ColGold, TextAnchor.MiddleRight, FontStyle.Bold);
            cnt.rectTransform.anchorMin = new Vector2(1f, 0f); cnt.rectTransform.anchorMax = Vector2.one;
            cnt.rectTransform.offsetMin = new Vector2(-86f, 0f); cnt.rectTransform.offsetMax = new Vector2(-10f, 0f);
        }

        void EmptyRow(RectTransform content, string text)
        {
            var t = Label(content, text, 22, ColDim, TextAnchor.MiddleCenter, FontStyle.Italic);
            var rt = t.rectTransform;
            rt.anchorMin = new Vector2(0f, 1f); rt.anchorMax = new Vector2(1f, 1f); rt.pivot = new Vector2(0.5f, 1f);
            rt.offsetMin = new Vector2(0f, -RowH); rt.offsetMax = Vector2.zero;
        }

        static void SetContentHeight(RectTransform content, int rows)
        {
            content.sizeDelta = new Vector2(content.sizeDelta.x, Mathf.Max(1, rows) * RowH);
        }

        static void Clear(RectTransform content)
        {
            for (int i = content.childCount - 1; i >= 0; i--) Destroy(content.GetChild(i).gameObject);
        }

        // ------------------------------------------------------------ etkileşim
        public void OnItemClicked(DragPayload p)
        {
            if (target == null || p == null) return;
            switch (p.source)
            {
                case SourceKind.Ground:
                    if (p.world != null) target.PickUp(p.world);
                    break;
                case SourceKind.Bag:
                    m_Selected = p;
                    m_InfoText.text = Describe(p.def);
                    break;
                case SourceKind.Slot:
                    var ws = ToWeaponSlot(p.slot);
                    if (ws.HasValue && target.weapons != null) target.weapons.Equip((int)ws.Value);
                    m_InfoText.text = Describe(p.def);
                    break;
            }
            m_Dirty = true;
        }

        static string Describe(ItemDefinition d)
        {
            if (d == null) return "";
            string s = d.FullName;
            if (!string.IsNullOrEmpty(d.description)) s += " — " + d.description;
            return s;
        }

        void DropSelected()
        {
            if (m_Selected != null && m_Selected.stack != null) target.DropFromBag(m_Selected.stack);
            m_Selected = null;
            m_Dirty = true;
        }

        public void BeginDrag(DragPayload p, Vector2 screenPos)
        {
            m_Drag = p;
            if (m_Ghost == null)
            {
                var g = Panel(m_CanvasRt, "Suruklenen", new Color(1f, 1f, 1f, 0.9f));
                g.raycastTarget = false;
                g.preserveAspect = true;
                m_Ghost = g.rectTransform;
                m_Ghost.sizeDelta = new Vector2(90f, 90f);
                m_Ghost.anchorMin = m_Ghost.anchorMax = new Vector2(0.5f, 0.5f);
            }
            var img = m_Ghost.GetComponent<Image>();
            img.sprite = p.def != null ? p.def.icon : null;
            img.color = p.def != null && p.def.icon != null ? Color.white : new Color(0.96f, 0.76f, 0.26f, 0.7f);
            m_Ghost.gameObject.SetActive(true);
            m_Ghost.SetAsLastSibling();
            MoveDrag(screenPos);
        }

        public void MoveDrag(Vector2 screenPos)
        {
            if (m_Ghost == null || !m_Ghost.gameObject.activeSelf) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_CanvasRt, screenPos, null, out var local))
                m_Ghost.anchoredPosition = local;
        }

        public void EndDrag()
        {
            m_Drag = null;
            if (m_Ghost != null) m_Ghost.gameObject.SetActive(false);
        }

        /// <summary>Sürüklenen eşya bir alana bırakıldı.</summary>
        public void HandleDrop(SourceKind targetKind, SlotKind slot)
        {
            var p = m_Drag;
            if (p == null || target == null) return;
            switch (p.source)
            {
                case SourceKind.Ground when p.world != null:
                    if (targetKind == SourceKind.Bag) target.PickUp(p.world);
                    else if (targetKind == SourceKind.Slot)
                    {
                        var ws = ToWeaponSlot(slot);
                        target.PickUp(p.world, ws);
                        if (slot == SlotKind.Throwable && p.def.kind == ItemKind.Throwable) target.SelectThrowable(p.def.id);
                    }
                    break;
                case SourceKind.Bag when p.stack != null:
                    if (targetKind == SourceKind.Ground) target.DropFromBag(p.stack);
                    else if (targetKind == SourceKind.Slot && slot == SlotKind.Throwable && p.def.kind == ItemKind.Throwable) target.SelectThrowable(p.def.id);
                    break;
                case SourceKind.Slot:
                    if (targetKind == SourceKind.Ground) DropSlot(p.slot);
                    else if (targetKind == SourceKind.Slot)
                    {
                        var a = ToWeaponSlot(p.slot); var b = ToWeaponSlot(slot);
                        if (a.HasValue && b.HasValue) target.SwapWeaponSlots(a.Value, b.Value);
                    }
                    break;
            }
            m_Selected = null;
            m_Dirty = true;
        }

        void DropSlot(SlotKind s)
        {
            var ws = ToWeaponSlot(s);
            if (ws.HasValue) { target.DropWeapon(ws.Value); return; }
            switch (s)
            {
                case SlotKind.Helmet: target.DropEquipment(ItemKind.Helmet); break;
                case SlotKind.Armor: target.DropEquipment(ItemKind.Armor); break;
                case SlotKind.Backpack: target.DropEquipment(ItemKind.Backpack); break;
                case SlotKind.Throwable:
                    foreach (var st in target.Model.Bag)
                        if (st.def != null && st.def.id == target.selectedThrowable) { target.DropFromBag(st); break; }
                    break;
            }
        }

        static WeaponSlot? ToWeaponSlot(SlotKind s)
        {
            switch (s)
            {
                case SlotKind.Primary: return WeaponSlot.Primary;
                case SlotKind.Secondary: return WeaponSlot.Secondary;
                case SlotKind.Pistol: return WeaponSlot.Pistol;
                case SlotKind.Knife: return WeaponSlot.Knife;
                default: return null;
            }
        }

        // ------------------------------------------------------------ uGUI yardımcıları
        Image Panel(RectTransform parent, string name, Color c)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = c;
            return img;
        }

        Image Panel(RectTransform parent, string name, Vector2 min, Vector2 max, Color c)
        {
            var img = Panel(parent, name, c);
            Place(img.rectTransform, min, max);
            return img;
        }

        Text Label(RectTransform parent, string text, int size, Color c, TextAnchor anchor, FontStyle style)
        {
            var go = new GameObject("Yazi", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>();
            t.font = m_Font; t.text = text; t.fontSize = size; t.color = c; t.alignment = anchor; t.fontStyle = style;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Truncate;
            t.raycastTarget = false;
            return t;
        }

        RectTransform MakeButton(RectTransform parent, string text, UnityEngine.Events.UnityAction onClick)
        {
            var img = Panel(parent, "Buton_" + text, new Color(0.22f, 0.2f, 0.16f, 1f));
            var b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            b.onClick.AddListener(onClick);
            var t = Label(img.rectTransform, text, 26, ColGold, TextAnchor.MiddleCenter, FontStyle.Bold);
            Stretch(t.rectTransform, Vector2.zero, Vector2.one);
            return img.rectTransform;
        }

        static void Place(RectTransform rt, Vector2 min, Vector2 max)
        {
            rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }

        static void Stretch(RectTransform rt, Vector2 min, Vector2 max) => Place(rt, min, max);
    }
}
