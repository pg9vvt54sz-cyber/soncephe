using System.Collections.Generic;
using System.Linq;
using SonCephe.Match;
using UnityEngine;
using UnityEngine.UI;

namespace SonCephe.UI
{
    /// <summary>
    /// Ölüm ekranı ve izleme çubuğu. Yerel oyuncu ölünce: "ELENDİN", öldüren, sıralama (takım elendiyse) ve
    /// Takım arkadaşını izle / Sonraki oyuncu / Önceki oyuncu / Maç istatistikleri / Lobiye dön.
    /// İzleme modunda üstte izlenen kişinin adı, canı ve silahı gerçek zamanlı.
    /// </summary>
    public class DeathScreen : MonoBehaviour
    {
        public SpectatorController spectator;
        public float showDelay = 1.5f;

        RectTransform m_Root;
        GameObject m_Panel, m_SpecBar, m_Stats;
        Text m_Title, m_Sub, m_Killer, m_SpecName, m_SpecInfo, m_NoMate;
        RectTransform m_SpecHp, m_StatsBody;
        Button m_Watch, m_Next, m_Prev;
        MatchManager m_Match;
        float m_ShowAt = -1f;
        bool m_MatchOver;

        void Awake() { Build(); }

        void Start()
        {
            m_Match = MatchManager.Instance;
            if (spectator == null) spectator = FindFirstObjectByType<SpectatorController>();
            if (m_Match != null)
            {
                m_Match.LocalPlayerDied += OnDied;
                m_Match.LocalMatchEnded += OnEnded;
            }
        }

        void OnDestroy()
        {
            if (m_Match != null) { m_Match.LocalPlayerDied -= OnDied; m_Match.LocalMatchEnded -= OnEnded; }
        }

        void OnDied(MatchParticipant me)
        {
            m_ShowAt = Time.time + showDelay;
            var killer = me.Stats.knockedBy >= 0 ? m_Match.Participants.FirstOrDefault(p => p != null && p.Id == me.Stats.knockedBy) : null;
            m_Killer.text = killer != null ? $"Seni eleyen: {killer.displayName}" + (string.IsNullOrEmpty(me.Stats.killedWith) ? "" : $" ({me.Stats.killedWith})")
                                           : (me.Stats.killedWith == "Dusme" ? "Yüksekten düştün" : "");
            if (CombatHud.Instance != null) CombatHud.Instance.SetVisible(false);
        }

        void OnEnded(int placement, bool won)
        {
            m_MatchOver = true;
            Hide();
        }

        void Hide()
        {
            m_Panel.SetActive(false); m_SpecBar.SetActive(false); m_Stats.SetActive(false);
            m_ShowAt = -1f;
        }

        void ShowPanel()
        {
            if (m_MatchOver) return;
            m_Panel.SetActive(true);
            m_SpecBar.SetActive(false);
            UIKit.SetMenuMode(true);
            var me = m_Match != null ? m_Match.LocalPlayer : null;
            int place = me != null && me.Stats != null ? me.Stats.placement : 0;
            m_Sub.text = place > 0 ? $"Takım sıralaman: #{place} / {m_Match.TotalTeams}" : "Takımın hâlâ savaşıyor";
            bool mates = spectator != null && spectator.HasCandidates;
            m_Watch.interactable = mates; m_Next.interactable = mates; m_Prev.interactable = mates;
            m_NoMate.text = mates ? "" : "İzlenecek hayatta takım arkadaşı yok";
        }

        void Watch()
        {
            if (spectator == null || !spectator.Begin()) { m_NoMate.text = "İzlenecek hayatta takım arkadaşı yok"; return; }
            m_Panel.SetActive(false);
            m_SpecBar.SetActive(true);
        }

        void Next() { if (spectator != null && (spectator.Active ? spectator.Next() : spectator.Begin())) { m_Panel.SetActive(false); m_SpecBar.SetActive(true); } }
        void Prev() { if (spectator != null && (spectator.Active ? spectator.Previous() : spectator.Begin())) { m_Panel.SetActive(false); m_SpecBar.SetActive(true); } }

        void Stats()
        {
            m_Stats.SetActive(!m_Stats.activeSelf);
            if (m_Stats.activeSelf && m_Match != null && m_Match.LocalPlayer != null)
                MatchEndScreen.FillTeamTable(m_StatsBody, m_Match, m_Match.LocalPlayer.team);
        }

        void Lobby() { UIKit.SetMenuMode(false); if (m_Match != null) m_Match.ReturnToLobby(); }

        string m_cSpecName, m_cSpecWeapon; int m_cSpecHp = int.MinValue;

        void Update()
        {
            if (m_ShowAt > 0f && Time.time >= m_ShowAt) { m_ShowAt = -1f; ShowPanel(); }
            if (m_SpecBar.activeSelf && spectator != null)
            {
                if (!spectator.Active) { m_SpecBar.SetActive(false); ShowPanel(); return; }
                if (UIKit.Changed(ref m_cSpecName, spectator.TargetName)) m_SpecName.text = "İZLENİYOR: " + m_cSpecName;
                bool hpCh = UIKit.Changed(ref m_cSpecHp, Mathf.CeilToInt(spectator.TargetHealth));
                if (UIKit.Changed(ref m_cSpecWeapon, spectator.TargetWeapon) || hpCh) m_SpecInfo.text = $"Can: {m_cSpecHp}   Silah: {m_cSpecWeapon}";
                UIKit.SetBar(m_SpecHp, spectator.TargetHealth / Mathf.Max(1f, spectator.TargetMaxHealth));
            }
        }

        void Build()
        {
            m_Root = UIKit.Canvas("OlumEkrani", 30, transform);
            // ana panel
            var dim = UIKit.Img(m_Root.parent, "Karartma", new Color(0f, 0f, 0f, 0.55f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            dim.transform.SetAsFirstSibling();
            m_Panel = UIKit.Rect(m_Root, "Panel", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
            dim.transform.SetParent(m_Panel.transform, true);
            dim.rectTransform.anchorMin = new Vector2(-1f, -1f); dim.rectTransform.anchorMax = new Vector2(2f, 2f);
            m_Title = UIKit.Txt(m_Panel.transform, "Baslik", "ELENDİN", 96, TextAnchor.MiddleCenter, UIKit.Red, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 300f), new Vector2(1000f, 120f), true);
            m_Sub = UIKit.Txt(m_Panel.transform, "Alt", "", 36, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 215f), new Vector2(1000f, 50f), true);
            m_Killer = UIKit.Txt(m_Panel.transform, "Olduren", "", 28, TextAnchor.MiddleCenter, UIKit.TextCol, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 165f), new Vector2(1000f, 40f));
            float y = 80f;
            m_Watch = UIKit.Btn(m_Panel.transform, "Izle", "Takım arkadaşını izle", Watch, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, y), new Vector2(520f, 70f), true);
            m_Next = UIKit.Btn(m_Panel.transform, "Sonraki", "Sonraki oyuncu", Next, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(135f, y - 85f), new Vector2(250f, 64f));
            m_Prev = UIKit.Btn(m_Panel.transform, "Onceki", "Önceki oyuncu", Prev, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-135f, y - 85f), new Vector2(250f, 64f));
            UIKit.Btn(m_Panel.transform, "Istatistik", "Maç istatistikleri", Stats, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, y - 170f), new Vector2(520f, 64f));
            UIKit.Btn(m_Panel.transform, "Lobi", "Lobiye dön", Lobby, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, y - 255f), new Vector2(520f, 64f));
            m_NoMate = UIKit.Txt(m_Panel.transform, "Bilgi", "", 24, TextAnchor.MiddleCenter, UIKit.TextCol, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, y - 320f), new Vector2(800f, 34f));
            m_Panel.SetActive(false);

            // izleme çubuğu
            var bar = UIKit.Img(m_Root, "IzlemeCubugu", UIKit.Dark, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(760f, 110f), true);
            m_SpecBar = bar.gameObject;
            m_SpecName = UIKit.Txt(bar.transform, "Ad", "", 30, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -22f), new Vector2(0f, 36f), true);
            m_SpecInfo = UIKit.Txt(bar.transform, "Bilgi", "", 24, TextAnchor.MiddleCenter, UIKit.TextCol, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -56f), new Vector2(0f, 30f));
            m_SpecHp = UIKit.Bar(bar.transform, "Can", new Color(0.93f, 0.93f, 0.9f), new Vector2(0.15f, 0f), new Vector2(0.85f, 0f), new Vector2(0f, 16f), new Vector2(0f, 12f));
            var sb = UIKit.Rect(m_Root, "IzlemeButonlari", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 60f), new Vector2(1100f, 70f));
            UIKit.Btn(sb, "Onceki", "◄ Önceki", Prev, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(110f, 0f), new Vector2(210f, 64f));
            UIKit.Btn(sb, "Sonraki", "Sonraki ►", Next, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(340f, 0f), new Vector2(210f, 64f));
            UIKit.Btn(sb, "Istatistik", "İstatistikler", Stats, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(600f, 0f), new Vector2(260f, 64f));
            UIKit.Btn(sb, "Lobi", "Lobiye dön", Lobby, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(880f, 0f), new Vector2(240f, 64f));
            sb.SetParent(bar.transform, true);
            m_SpecBar.SetActive(false);

            // istatistik paneli
            var st = UIKit.Img(m_Root, "IstatistikPaneli", UIKit.Dark, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(1200f, 560f), true);
            m_Stats = st.gameObject;
            UIKit.Txt(st.transform, "Baslik", "MAÇ İSTATİSTİKLERİ", 40, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -40f), new Vector2(0f, 60f), true);
            m_StatsBody = UIKit.Rect(st.transform, "Tablo", new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, -30f), new Vector2(-60f, -180f));
            UIKit.Btn(st.transform, "Kapat", "Kapat", () => m_Stats.SetActive(false), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 50f), new Vector2(240f, 60f));
            m_Stats.SetActive(false);
        }
    }

    /// <summary>Maç sonu: "KAZANAN TAKIM!" ya da "#N", takım sıralaması ve oyuncu istatistikleri, kazanılan XP.</summary>
    public class MatchEndScreen : MonoBehaviour
    {
        public float showDelay = 2.5f;

        GameObject m_Panel;
        Text m_Title, m_Sub, m_Xp, m_Ranking;
        RectTransform m_Table;
        MatchManager m_Match;
        float m_ShowAt = -1f;
        int m_Place; bool m_Won;

        /// <summary>Son gösterilen sonuç (testler ve diğer sistemler için).</summary>
        public int ShownPlacement => m_Place;

        void Awake() { Build(); }

        void Start()
        {
            m_Match = MatchManager.Instance;
            if (m_Match != null) m_Match.LocalMatchEnded += OnEnded;
        }

        void OnDestroy() { if (m_Match != null) m_Match.LocalMatchEnded -= OnEnded; }

        void OnEnded(int placement, bool won)
        {
            m_Place = placement; m_Won = won;
            m_ShowAt = Time.time + showDelay;
        }

        void Update()
        {
            if (m_ShowAt > 0f && Time.time >= m_ShowAt) { m_ShowAt = -1f; Show(); }
        }

        void Show()
        {
            if (CombatHud.Instance != null) CombatHud.Instance.SetVisible(false);
            UIKit.SetMenuMode(true);
            m_Panel.SetActive(true);
            m_Title.text = m_Won ? "KAZANAN TAKIM!" : $"#{m_Place}";
            m_Title.color = m_Won ? UIKit.Gold : UIKit.TextCol;
            m_Sub.text = m_Won ? "Bu maçta hayatta kalan son takım sizsiniz" : $"{m_Match.TotalTeams} takım arasında {m_Place}. oldunuz";
            var me = m_Match.LocalPlayer;
            m_Xp.text = me != null ? $"Kazanılan XP: +{m_Match.XpFor(me)}" : "";
            FillTeamTable(m_Table, m_Match, me != null ? me.team : 1);
            m_Ranking.text = TeamRanking(m_Match);
        }

        public static string TeamRanking(MatchManager m)
        {
            var teams = m.Participants.Where(p => p != null).Select(p => p.team).Distinct().ToList();
            var lines = new List<(int place, string line)>();
            foreach (int t in teams)
            {
                int pl = m.Teams.PlacementOf(t);
                var mem = m.TeamMembers(t);
                int kills = mem.Sum(p => p.Stats != null ? p.Stats.kills : 0);
                string who = mem.Count == 1 ? mem[0].displayName : $"Takım {t}";
                lines.Add((pl > 0 ? pl : 0, (pl > 0 ? $"#{pl}" : "Hayatta") + $"  {who}  —  {kills} öldürme"));
            }
            return "TAKIM SIRALAMASI\n" + string.Join("\n", lines.OrderBy(l => l.place == 0 ? 0 : l.place).Take(8).Select(l => l.line));
        }

        /// <summary>Takım üyelerinin istatistik tablosunu verilen alana yazar (ölüm ekranı da kullanır).</summary>
        public static void FillTeamTable(RectTransform area, MatchManager m, int team)
        {
            for (int i = area.childCount - 1; i >= 0; i--) Destroy(area.GetChild(i).gameObject);
            string[] head = { "Oyuncu", "Skor", "Öldürme", "Verilen hasar", "Hayatta kalma", "XP" };
            float[] col = { 0f, 0.30f, 0.43f, 0.57f, 0.75f, 0.90f };
            for (int c = 0; c < head.Length; c++)
                UIKit.Txt(area, "B" + c, head[c], 26, TextAnchor.MiddleLeft, UIKit.Gold, new Vector2(col[c], 1f), new Vector2(col[c] + 0.15f, 1f), new Vector2(0f, -20f), new Vector2(0f, 40f), true);
            int row = 1;
            foreach (var p in m.TeamMembers(team))
            {
                var s = p.Stats;
                if (s == null) continue;
                string[] v =
                {
                    p.displayName + (p.IsDead ? "" : " (hayatta)"), m.ScoreFor(p).ToString(), s.kills.ToString(), Mathf.RoundToInt(s.damageDealt).ToString(),
                    MatchRules.FormatTime(s.SurvivalSeconds(Time.time)), "+" + m.XpFor(p),
                };
                for (int c = 0; c < v.Length; c++)
                    UIKit.Txt(area, $"S{row}_{c}", v[c], 26, TextAnchor.MiddleLeft, p.isLocalPlayer ? Color.white : UIKit.TextCol,
                        new Vector2(col[c], 1f), new Vector2(c == 0 ? col[1] - 0.01f : col[c] + 0.15f, 1f), new Vector2(0f, -20f - 52f * row), new Vector2(0f, 40f), p.isLocalPlayer);
                row++;
            }
        }

        void Build()
        {
            var root = UIKit.Canvas("MacSonuEkrani", 40, transform);
            var bg = UIKit.Img(root.parent, "Arka", new Color(0.03f, 0.035f, 0.04f, 0.93f), new Vector2(-1f, -1f), new Vector2(2f, 2f), Vector2.zero, Vector2.zero, true);
            m_Panel = UIKit.Rect(root, "Panel", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
            bg.transform.SetParent(m_Panel.transform, true);
            bg.transform.SetAsFirstSibling();
            m_Title = UIKit.Txt(m_Panel.transform, "Baslik", "", 110, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(1400f, 140f), true);
            m_Sub = UIKit.Txt(m_Panel.transform, "Alt", "", 30, TextAnchor.MiddleCenter, UIKit.TextCol, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -200f), new Vector2(1400f, 44f));
            m_Xp = UIKit.Txt(m_Panel.transform, "XP", "", 44, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -265f), new Vector2(1000f, 60f), true);
            var tbl = UIKit.Img(m_Panel.transform, "TabloArka", UIKit.Dark2, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-230f, -90f), new Vector2(1180f, 460f));
            m_Table = UIKit.Rect(tbl.transform, "Tablo", Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-40f, -30f));
            var rk = UIKit.Img(m_Panel.transform, "SiralamaArka", UIKit.Dark2, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(620f, -90f), new Vector2(500f, 460f));
            m_Ranking = UIKit.Txt(rk.transform, "Siralama", "", 26, TextAnchor.UpperLeft, UIKit.TextCol, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-40f, -40f));
            UIKit.Btn(m_Panel.transform, "Lobi", "LOBİYE DÖN", () => { UIKit.SetMenuMode(false); if (m_Match != null) m_Match.ReturnToLobby(); },
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 80f), new Vector2(420f, 84f), true);
            m_Panel.SetActive(false);
        }
    }
}
