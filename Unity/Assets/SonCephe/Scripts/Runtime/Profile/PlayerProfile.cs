using System;
using System.Collections.Generic;
using System.IO;
using SonCephe.Match;
using UnityEngine;

namespace SonCephe.Profile
{
    [Serializable] public class MatchRecord { public string date; public string map; public string mode; public int placement; public int kills; public int damage; public int survivalSec; public int xp; }

    [Serializable] public class QuestState { public string id; public int progress; public bool claimed; }

    /// <summary>
    /// Yerel oyuncu profili (cihazda kalıcı JSON): kullanıcı adı, yerel ID, seviye, XP, istatistikler, maç geçmişi,
    /// seçili karakter ve silah, günlük görevler. Çevrim içi hesap (Aşama 7) bağlandığında sunucu profiliyle eşitlenecek.
    /// </summary>
    [Serializable]
    public class PlayerProfile
    {
        public string username = "Asker";
        public string localId;
        public int level = 1;
        public int xp;
        public int matches, wins, kills, top10;
        public float damage, survivalSeconds;
        public string character = "Erkek";
        public string lobbyWeapon = "AKM";
        public string questDay;
        public List<QuestState> quests = new List<QuestState>();
        public List<MatchRecord> history = new List<MatchRecord>();

        static PlayerProfile s_Current;
        public static event Action Changed;
        static string FilePath => Path.Combine(Application.persistentDataPath, "profil.json");

        public static PlayerProfile Current
        {
            get
            {
                if (s_Current != null) return s_Current;
                try { if (File.Exists(FilePath)) s_Current = JsonUtility.FromJson<PlayerProfile>(File.ReadAllText(FilePath)); }
                catch (Exception e) { Debug.LogWarning("[SonCephe] Profil okunamadı: " + e.Message); }
                s_Current ??= new PlayerProfile();
                if (string.IsNullOrEmpty(s_Current.localId)) s_Current.localId = NewLocalId();
                s_Current.EnsureQuests(DateTime.Now);
                return s_Current;
            }
        }

        /// <summary>9 haneli yerel oyuncu numarası (çevrim içi hesap bağlanınca sunucu ID'si kullanılır).</summary>
        public static string NewLocalId() => UnityEngine.Random.Range(100000000, 999999999).ToString();

        public void Save()
        {
            try { File.WriteAllText(FilePath, JsonUtility.ToJson(this)); } catch (Exception e) { Debug.LogWarning("[SonCephe] Profil yazılamadı: " + e.Message); }
            Changed?.Invoke();
        }

        // ------------------------------------------------------------ seviye
        /// <summary>Bir seviyeden sonrakine gereken XP (saf).</summary>
        public static int XpForLevel(int level) => 400 + (Mathf.Max(1, level) - 1) * 150;

        public float LevelProgress => Mathf.Clamp01((float)xp / XpForLevel(level));

        public void AddXp(int amount)
        {
            xp += Mathf.Max(0, amount);
            while (xp >= XpForLevel(level) && level < 100) { xp -= XpForLevel(level); level++; }
        }

        // ------------------------------------------------------------ görevler
        public struct QuestDef { public string id, title; public int target, reward; }
        public static readonly QuestDef[] QuestDefs =
        {
            new QuestDef { id = "oldur", title = "3 düşman etkisiz hale getir", target = 3, reward = 150 },
            new QuestDef { id = "hasar", title = "500 hasar ver", target = 500, reward = 120 },
            new QuestDef { id = "hayatta", title = "Toplam 10 dakika hayatta kal", target = 600, reward = 120 },
            new QuestDef { id = "mac", title = "2 maç oyna", target = 2, reward = 100 },
            new QuestDef { id = "ilk10", title = "İlk 10'a gir", target = 1, reward = 200 },
        };

        public void EnsureQuests(DateTime now)
        {
            string day = now.ToString("yyyy-MM-dd");
            if (questDay == day && quests.Count == QuestDefs.Length) return;
            questDay = day; quests.Clear();
            foreach (var d in QuestDefs) quests.Add(new QuestState { id = d.id });
        }

        public QuestState Quest(string id) { foreach (var q in quests) if (q.id == id) return q; return null; }

        public bool ClaimQuest(string id)
        {
            var q = Quest(id);
            foreach (var d in QuestDefs)
                if (d.id == id && q != null && !q.claimed && q.progress >= d.target) { q.claimed = true; AddXp(d.reward); Save(); return true; }
            return false;
        }

        // ------------------------------------------------------------ maç sonucu
        public void RecordMatch(string map, string mode, int placement, int matchKills, float matchDamage, float survival, int earnedXp, bool won)
        {
            matches++; kills += matchKills; damage += matchDamage; survivalSeconds += survival;
            if (won) wins++;
            if (placement > 0 && placement <= 10) top10++;
            AddXp(earnedXp);
            EnsureQuests(DateTime.Now);
            Bump("oldur", matchKills); Bump("hasar", Mathf.RoundToInt(matchDamage)); Bump("hayatta", Mathf.RoundToInt(survival));
            Bump("mac", 1); if (placement > 0 && placement <= 10) Bump("ilk10", 1);
            history.Insert(0, new MatchRecord
            {
                date = DateTime.Now.ToString("dd.MM.yyyy HH:mm"), map = map, mode = mode, placement = placement, kills = matchKills,
                damage = Mathf.RoundToInt(matchDamage), survivalSec = Mathf.RoundToInt(survival), xp = earnedXp
            });
            if (history.Count > 30) history.RemoveRange(30, history.Count - 30);
            Save();
        }

        void Bump(string id, int v) { var q = Quest(id); if (q != null) q.progress += Mathf.Max(0, v); }
    }

    /// <summary>Maç sonunda yerel oyuncunun sonucunu profile yazar (MatchManager.LocalMatchEnded).</summary>
    public class MatchProfileRecorder : MonoBehaviour
    {
        public string mapName = "Yıkık Şehir";
        MatchManager m_M; bool m_Done;

        void Start()
        {
            m_M = MatchManager.Instance;
            if (m_M != null) m_M.LocalMatchEnded += OnEnded;
        }

        void OnDestroy() { if (m_M != null) m_M.LocalMatchEnded -= OnEnded; }

        void OnEnded(int placement, bool won)
        {
            if (m_Done || m_M == null) return;
            m_Done = true;
            MatchParticipant local = null;
            foreach (var p in m_M.Participants) if (p != null && p.isLocalPlayer) local = p;
            var s = local != null ? local.Stats : null;
            int kills = s != null ? s.kills : 0;
            float dmg = s != null ? s.damageDealt : 0f;
            float surv = s != null ? s.SurvivalSeconds(Time.time) : 0f;
            int xp = MatchRules.ComputeXp(surv, kills, dmg, placement, Mathf.Max(1, m_M.TotalTeams));
            PlayerProfile.Current.RecordMatch(mapName, LobbyChoice.ModeName, placement, kills, dmg, surv, xp, won);
        }
    }

    /// <summary>Lobide yapılan seçimler (sahne geçişinde taşınır).</summary>
    public static class LobbyChoice
    {
        public static string ModeName = "Tek kişilik";
        public static int TeamSize = 1;
        public static string MapScene = "Harita_SonCephe";
    }
}
