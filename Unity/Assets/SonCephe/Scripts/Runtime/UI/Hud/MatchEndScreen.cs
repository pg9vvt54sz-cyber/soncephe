using System.Collections.Generic;
using System.Linq;
using SonCephe.Match;
using UnityEngine;
using UnityEngine.UI;

namespace SonCephe.UI
{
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
