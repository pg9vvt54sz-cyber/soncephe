using System.Collections.Generic;
using SonCephe.Core;
using SonCephe.Drop;
using SonCephe.Map;
using UnityEngine;
using UnityEngine.UI;

namespace SonCephe.UI
{
    /// <summary>
    /// Uçak/serbest düşüş/paraşüt ekranı (uGUI, kodla kurulur, güvenli alana oturur):
    /// yükseklik çubuğu ve değeri, düşüş ve yatay hız, ATLA / PARAŞÜT AÇ butonu, uçakta kalan oyuncu sayısı,
    /// lider/arkadaş takibi, köşede rota haritası (dokununca veya M ile tam ekran harita: rota, uçak, oyuncu, takım).
    /// </summary>
    public class DropHud : MonoBehaviour
    {
        public int sortingOrder = 45;
        public float altitudeScale = 700f;

        DropDirector m_Dir;
        RectTransform m_Root;
        GameObject m_Panel;
        Text m_Phase, m_Hint, m_Aboard, m_Notice;
        float m_NoticeT;
        RectTransform m_AltFill, m_AltOpenMark;
        Text m_AltValue, m_FallValue, m_HorizValue;
        GameObject m_Meter;
        Button m_Action; Text m_ActionText; Image m_ActionImg;
        Button m_FollowLeader, m_FollowMate; Text m_FollowLeaderText, m_FollowMateText;
        MapView m_Mini, m_Full;
        GameObject m_FullRoot;
        float m_HideAt = -1f;

        void Awake() { Build(); }

        void Build()
        {
            m_Root = UIKit.Canvas("AtlamaHUD_Tuval", sortingOrder, transform);
            m_Panel = UIKit.Stretch(m_Root, "Panel").gameObject;
            var p = m_Panel.transform;

            m_Phase = UIKit.Txt(p, "Evre", "", 44, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(1100f, 60f), true);
            m_Hint = UIKit.Txt(p, "Ipucu", "", 28, TextAnchor.MiddleCenter, UIKit.TextCol, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -118f), new Vector2(1200f, 40f));
            m_Aboard = UIKit.Txt(p, "UcaktaKalan", "", 26, TextAnchor.MiddleCenter, UIKit.TextCol, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -160f), new Vector2(700f, 36f));
            m_Notice = UIKit.Txt(p, "Bildirim", "", 34, TextAnchor.MiddleCenter, Color.white, new Vector2(0.5f, 0.66f), new Vector2(0.5f, 0.66f), Vector2.zero, new Vector2(1200f, 50f), true);

            // yükseklik göstergesi (sağ orta)
            var meter = UIKit.Img(p, "YukseklikGostergesi", UIKit.Dark, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-120f, 60f), new Vector2(170f, 520f));
            m_Meter = meter.gameObject;
            var mt = meter.transform;
            UIKit.Txt(mt, "Baslik", "YÜKSEKLİK", 22, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -22f), new Vector2(170f, 30f), true);
            var barBg = UIKit.Img(mt, "Cubuk", new Color(0f, 0f, 0f, 0.6f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -205f), new Vector2(26f, 300f));
            var fill = UIKit.Img(barBg.transform, "Dolu", UIKit.Gold, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            m_AltFill = fill.rectTransform; m_AltFill.anchorMin = Vector2.zero; m_AltFill.anchorMax = new Vector2(1f, 1f);
            m_AltFill.offsetMin = new Vector2(3f, 3f); m_AltFill.offsetMax = new Vector2(-3f, -3f);
            var mark = UIKit.Img(barBg.transform, "OtomatikAcilma", UIKit.Red, new Vector2(0f, 0f), new Vector2(1f, 0f), Vector2.zero, new Vector2(16f, 4f));
            m_AltOpenMark = mark.rectTransform;
            m_AltValue = UIKit.Txt(mt, "Deger", "", 32, TextAnchor.MiddleCenter, Color.white, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 128f), new Vector2(170f, 40f), true);
            UIKit.Txt(mt, "DususBaslik", "DÜŞÜŞ HIZI", 18, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 92f), new Vector2(170f, 26f));
            m_FallValue = UIKit.Txt(mt, "Dusus", "", 26, TextAnchor.MiddleCenter, Color.white, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 64f), new Vector2(170f, 32f), true);
            UIKit.Txt(mt, "YatayBaslik", "YATAY HIZ", 18, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 36f), new Vector2(170f, 26f));
            m_HorizValue = UIKit.Txt(mt, "Yatay", "", 22, TextAnchor.MiddleCenter, Color.white, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 12f), new Vector2(170f, 28f));

            // büyük eylem butonu (sağ alt)
            m_Action = UIKit.Btn(p, "AtlaButonu", "ATLA", OnAction, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-250f, 230f), new Vector2(340f, 150f), true);
            m_ActionText = m_Action.GetComponentInChildren<Text>();
            m_ActionText.fontSize = 46;
            m_ActionImg = m_Action.GetComponent<Image>();

            // takip butonları (alt orta)
            m_FollowLeader = UIKit.Btn(p, "LideriTakip", "LİDERİ TAKİP ET", OnFollowLeader, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-210f, 150f), new Vector2(390f, 84f));
            m_FollowLeaderText = m_FollowLeader.GetComponentInChildren<Text>();
            m_FollowLeaderText.fontSize = 26;
            m_FollowMate = UIKit.Btn(p, "ArkadasiTakip", "ARKADAŞI TAKİP ET", OnFollowMate, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(210f, 150f), new Vector2(390f, 84f));
            m_FollowMateText = m_FollowMate.GetComponentInChildren<Text>();
            m_FollowMateText.fontSize = 26;

            // köşe rota haritası (sağ üst) ve tam ekran harita
            var miniBg = UIKit.Img(p, "RotaHaritasi", UIKit.Dark, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-180f, -180f), new Vector2(320f, 320f), true);
            var miniBtn = miniBg.gameObject.AddComponent<Button>();
            miniBtn.targetGraphic = miniBg;
            miniBtn.onClick.AddListener(() => SetFull(true));
            m_Mini = new MapView(miniBg.rectTransform, 300f, false);
            UIKit.Txt(miniBg.transform, "Etiket", "ROTA  (M: harita)", 18, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, -16f), new Vector2(320f, 24f));

            var full = UIKit.Img(m_Root, "TamHarita", new Color(0f, 0f, 0f, 0.82f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            full.rectTransform.offsetMin = Vector2.zero; full.rectTransform.offsetMax = Vector2.zero;
            m_FullRoot = full.gameObject;
            var fullFrame = UIKit.Img(full.transform, "Cerceve", UIKit.Dark2, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(940f, 940f));
            m_Full = new MapView(fullFrame.rectTransform, 900f, true);
            UIKit.Txt(full.transform, "Baslik", "UÇUŞ ROTASI", 36, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -40f), new Vector2(900f, 50f), true);
            UIKit.Btn(full.transform, "Kapat", "KAPAT", () => SetFull(false), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-150f, -60f), new Vector2(220f, 80f));
            m_FullRoot.SetActive(false);

            m_Panel.SetActive(false);
        }

        void SetFull(bool on) { if (m_FullRoot != null) m_FullRoot.SetActive(on); }

        void Bind(DropDirector d)
        {
            if (m_Dir == d) return;
            if (m_Dir != null) m_Dir.Notice -= OnNotice;
            m_Dir = d;
            if (m_Dir != null) m_Dir.Notice += OnNotice;
        }

        void OnDestroy() { if (m_Dir != null) m_Dir.Notice -= OnNotice; }

        void OnNotice(string s)
        {
            if (m_Notice == null) return;
            m_Notice.text = s;
            m_NoticeT = 3f;
        }

        void OnAction()
        {
            if (m_Dir == null || m_Dir.LocalEntry == null) return;
            if (m_Dir.LocalEntry.state == DropState.Aboard) m_Dir.RequestLocalJump();
            else if (m_Dir.LocalEntry.state == DropState.Freefall) m_Dir.RequestLocalParachute();
        }

        void OnFollowLeader()
        {
            if (m_Dir == null) return;
            m_Dir.SetFollow(m_Dir.Follow == FollowMode.Leader ? FollowMode.None : FollowMode.Leader);
        }

        void OnFollowMate()
        {
            if (m_Dir == null) return;
            if (m_Dir.Follow == FollowMode.Teammate) m_Dir.CycleFollowTeammate();
            else m_Dir.SetFollow(FollowMode.Teammate);
        }

        // yalnızca değişince kurulan yazılar
        int m_cAuto = int.MinValue, m_cAboard = int.MinValue, m_cAlt = int.MinValue, m_cFall = int.MinValue, m_cHoriz = int.MinValue;
        string m_AutoHint = "", m_AboardText = "", m_cMate, m_MateText;
        string MateText(string n) { if (UIKit.Changed(ref m_cMate, n)) m_MateText = "TAKİP: " + n.ToUpperInvariant(); return m_MateText; }

        void Update()
        {
            Bind(DropDirector.Instance);
            var d = m_Dir;
            var L = d != null ? d.LocalEntry : null;
            bool inDrop = d != null && L != null && (L.state == DropState.Aboard || L.state == DropState.Freefall || L.state == DropState.Parachute);
            if (inDrop) m_HideAt = -1f;
            else if (m_Panel.activeSelf && m_HideAt < 0f) m_HideAt = Time.time + 2.5f;
            bool show = inDrop || (m_HideAt > 0f && Time.time < m_HideAt);
            if (m_Panel.activeSelf != show) m_Panel.SetActive(show);
            if (!show) { if (m_FullRoot.activeSelf) m_FullRoot.SetActive(false); return; }

            if (m_NoticeT > 0f) { m_NoticeT -= Time.deltaTime; m_Notice.color = new Color(1f, 1f, 1f, Mathf.Clamp01(m_NoticeT / 0.6f)); }
            else m_Notice.text = "";

            if (!inDrop)
            {
                m_Phase.text = "YERE İNDİN"; m_Hint.text = ""; m_Aboard.text = "";
                m_Meter.SetActive(false); m_Action.gameObject.SetActive(false);
                m_FollowLeader.gameObject.SetActive(false); m_FollowMate.gameObject.SetActive(false);
                return;
            }

            if (SCInput.Down(SCAction.Map)) SetFull(!m_FullRoot.activeSelf);

            var plane = d.plane;
            int aboard = d.AboardCount;
            switch (L.state)
            {
                case DropState.Aboard:
                {
                    bool open = plane != null && plane.OverMap;
                    m_Phase.text = open ? "KAPI AÇIK" : "UÇAK HARİTAYA YAKLAŞIYOR";
                    m_Hint.text = open ? "İnmek istediğin yere gelince ATLA (Boşluk)" : "Kapı harita üzerinde açılır";
                    m_ActionText.text = open ? "ATLA" : "KAPI KAPALI";
                    m_Action.interactable = open;
                    m_ActionImg.color = open ? UIKit.Gold : UIKit.Dark2;
                    m_Action.gameObject.SetActive(true);
                    m_Meter.SetActive(false);
                    break;
                }
                case DropState.Freefall:
                    m_Phase.text = "SERBEST DÜŞÜŞ";
                    if (UIKit.Changed(ref m_cAuto, Mathf.RoundToInt(L.chute.autoOpenHeight))) m_AutoHint = "İleri eğil: dalış · Boşluk / PARAŞÜT AÇ · " + m_cAuto + " m'de otomatik açılır";
                    m_Hint.text = m_AutoHint;
                    m_ActionText.text = "PARAŞÜT AÇ";
                    m_Action.interactable = true;
                    m_ActionImg.color = UIKit.Gold;
                    m_Action.gameObject.SetActive(true);
                    m_Meter.SetActive(true);
                    break;
                default:
                    m_Phase.text = "PARAŞÜT AÇIK";
                    m_Hint.text = "Sola/sağa dön · ileri: hızlı süzül · geri: yavaşla";
                    m_Action.gameObject.SetActive(false);
                    m_Meter.SetActive(true);
                    break;
            }
            if (UIKit.Changed(ref m_cAboard, aboard)) m_AboardText = aboard > 0 ? "Uçakta kalan: " + aboard + " oyuncu" : "";
            m_Aboard.text = m_AboardText;

            if (L.state != DropState.Aboard && L.chute != null)
            {
                float h = L.chute.HeightAboveGround;
                if (float.IsInfinity(h)) h = DropGround.HeightAboveGround(L.transform.position);
                float scale = Mathf.Max(altitudeScale, d.altitude + 50f);
                m_AltFill.anchorMax = new Vector2(1f, Mathf.Clamp01(h / scale));
                float mk = Mathf.Clamp01(L.chute.autoOpenHeight / scale);
                m_AltOpenMark.anchorMin = new Vector2(0f, mk); m_AltOpenMark.anchorMax = new Vector2(1f, mk);
                if (UIKit.Changed(ref m_cAlt, Mathf.RoundToInt(h))) m_AltValue.text = m_cAlt + " m";
                if (UIKit.Changed(ref m_cFall, Mathf.RoundToInt(L.chute.FallSpeedKmh))) m_FallValue.text = m_cFall + " km/s";
                if (UIKit.Changed(ref m_cHoriz, Mathf.RoundToInt(L.chute.HorizontalSpeedKmh))) m_HorizValue.text = m_cHoriz + " km/s";
            }

            bool mates = d.HasTeammates && L.state != DropState.Parachute;
            bool canLead = mates && !d.LocalIsLeader;
            m_FollowLeader.gameObject.SetActive(canLead);
            m_FollowMate.gameObject.SetActive(mates);
            m_FollowLeaderText.text = d.Follow == FollowMode.Leader ? "TAKİBİ BIRAK" : "LİDERİ TAKİP ET";
            m_FollowMateText.text = d.Follow == FollowMode.Teammate && d.FollowTarget != null ? MateText(d.FollowTarget.Name) : "ARKADAŞI TAKİP ET";

            m_Mini.Refresh(d);
            if (m_FullRoot.activeSelf) m_Full.Refresh(d);
        }

        // ------------------------------------------------------------ harita görünümü
        /// <summary>Harita dokusu üzerinde rota çizgisi, atlama penceresi, uçak simgesi, oyuncu ve takım işaretleri.</summary>
        class MapView
        {
            readonly RectTransform m_Area;
            readonly float m_Size;
            readonly RawImage m_Map;
            readonly Text m_NoMap;
            readonly RectTransform m_Route, m_Window, m_Plane, m_Self;
            readonly List<RectTransform> m_Mates = new List<RectTransform>();
            readonly RectTransform m_MateRoot;
            Texture m_Tex;

            public MapView(RectTransform frame, float size, bool big)
            {
                m_Size = size;
                m_Area = UIKit.Rect(frame, "Alan", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size));
                m_Area.gameObject.AddComponent<RectMask2D>();
                var mapGo = new GameObject("Harita", typeof(RectTransform));
                var mrt = (RectTransform)mapGo.transform;
                mrt.SetParent(m_Area, false);
                mrt.anchorMin = Vector2.zero; mrt.anchorMax = Vector2.one; mrt.offsetMin = Vector2.zero; mrt.offsetMax = Vector2.zero;
                m_Map = mapGo.AddComponent<RawImage>();
                m_Map.color = new Color(0.16f, 0.17f, 0.17f, 1f);
                m_Map.raycastTarget = false;
                m_NoMap = UIKit.Txt(m_Area, "HaritaYok", "", big ? 26 : 16, TextAnchor.MiddleCenter, new Color(1f, 1f, 1f, 0.5f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                // ızgara (harita görseli yoksa da yön verir)
                for (int i = 1; i < 8; i++)
                {
                    float k = i / 8f - 0.5f;
                    UIKit.Img(m_Area, "IzgaraY", new Color(1f, 1f, 1f, 0.08f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(k * size, 0f), new Vector2(1.5f, size));
                    UIKit.Img(m_Area, "IzgaraX", new Color(1f, 1f, 1f, 0.08f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, k * size), new Vector2(size, 1.5f));
                }
                m_Route = UIKit.Img(m_Area, "Rota", new Color(1f, 1f, 1f, 0.55f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10f, big ? 5f : 3f)).rectTransform;
                m_Window = UIKit.Img(m_Area, "AtlamaPenceresi", UIKit.Gold, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10f, big ? 8f : 5f)).rectTransform;
                m_MateRoot = UIKit.Stretch(m_Area, "Takim");
                var self = UIKit.Img(m_Area, "Ben", new Color(1f, 0.85f, 0.2f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(big ? 26f : 16f, big ? 26f : 16f));
                self.sprite = UIKit.Arrow();
                m_Self = self.rectTransform;
                var pl = UIKit.Img(m_Area, "Ucak", Color.white, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(big ? 40f : 24f, big ? 40f : 24f));
                pl.sprite = UIKit.Arrow();
                m_Plane = pl.rectTransform;
            }

            Vector2 ToUI(Vector2 worldXZ, float worldSize) => (worldXZ / Mathf.Max(1f, worldSize) - new Vector2(0.5f, 0.5f)) * m_Size;

            static void Segment(RectTransform rt, Vector2 a, Vector2 b)
            {
                Vector2 d = b - a;
                rt.anchoredPosition = (a + b) * 0.5f;
                rt.sizeDelta = new Vector2(d.magnitude, rt.sizeDelta.y);
                rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            }

            public void Refresh(DropDirector d)
            {
                MapInfoAsset info = d.mapInfo;
                Texture tex = info != null ? (Texture)info.mapTexture : null;
                if (tex != m_Tex)
                {
                    m_Tex = tex;
                    m_Map.texture = tex;
                    m_Map.color = tex != null ? Color.white : new Color(0.16f, 0.17f, 0.17f, 1f);
                    m_NoMap.text = tex != null ? "" : "Harita görseli yok";
                }
                float ws = d.WorldSize;
                var plane = d.plane;
                if (plane == null) return;
                var r = plane.Route;
                Segment(m_Route, ToUI(r.start, ws), ToUI(r.end, ws));
                Segment(m_Window, ToUI(r.PointAt(plane.EntryT), ws), ToUI(r.PointAt(plane.EjectT), ws));
                bool flying = plane.Flying;
                m_Plane.gameObject.SetActive(flying);
                if (flying)
                {
                    var pp = plane.transform.position;
                    m_Plane.anchoredPosition = ToUI(new Vector2(pp.x, pp.z), ws);
                    m_Plane.localRotation = Quaternion.Euler(0f, 0f, -plane.Heading);
                }
                var L = d.LocalEntry;
                bool selfOn = L != null && L.transform != null && L.state != DropState.Aboard;
                m_Self.gameObject.SetActive(selfOn);
                if (selfOn)
                {
                    var p = L.transform.position;
                    m_Self.anchoredPosition = ToUI(new Vector2(p.x, p.z), ws);
                    m_Self.localRotation = Quaternion.Euler(0f, 0f, -L.transform.eulerAngles.y);
                }
                // takım arkadaşları (yalnız aynı takım, gerçek katılımcılar)
                int n = 0;
                if (L != null && L.participant != null)
                    for (int k = 0; k < d.Entries.Count; k++)
                    {
                        var e = d.Entries[k];
                        if (e == L || e.participant == null || e.participant.team != L.participant.team || e.transform == null || e.state == DropState.Aboard) continue;
                        if (n >= m_Mates.Count)
                            m_Mates.Add(UIKit.Img(m_MateRoot, "Arkadas", new Color(0.3f, 0.9f, 0.45f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(12f, 12f)).rectTransform);
                        var mp = e.transform.position;
                        m_Mates[n].gameObject.SetActive(true);
                        m_Mates[n].anchoredPosition = ToUI(new Vector2(mp.x, mp.z), ws);
                        n++;
                    }
                for (int i = n; i < m_Mates.Count; i++) m_Mates[i].gameObject.SetActive(false);
            }
        }
    }
}
