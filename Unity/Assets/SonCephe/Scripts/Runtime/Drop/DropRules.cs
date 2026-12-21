using System;
using System.Collections.Generic;
using SonCephe.Character;
using UnityEngine;

namespace SonCephe.Drop
{
    /// <summary>
    /// Nakliye uçağının uçuş hattı (XZ düzleminde doğru parçası, sabit irtifa).
    /// Hat harita karesinin dışında başlar ve dışında biter; ortası haritanın iç bölgesinden geçer.
    /// </summary>
    [Serializable]
    public struct DropRoute
    {
        public Vector2 start;      // dünya XZ (x, z)
        public Vector2 end;
        public float altitude;     // dünya Y

        public Vector2 Delta => end - start;
        public float Length => Delta.magnitude;
        public Vector2 Dir => Length > 1e-4f ? Delta / Length : Vector2.up;
        /// <summary>Uçuş yönü (derece, +Z = 0, saat yönünde).</summary>
        public float Heading => Mathf.Atan2(Dir.x, Dir.y) * Mathf.Rad2Deg;

        public Vector2 PointAt(float t) => Vector2.LerpUnclamped(start, end, t);
        public Vector3 WorldAt(float t) { var p = PointAt(t); return new Vector3(p.x, altitude, p.y); }

        /// <summary>Noktanın hat üzerindeki izdüşüm parametresi (0 = başlangıç, 1 = bitiş; sınırlanmaz).</summary>
        public float ParamOf(Vector2 p)
        {
            Vector2 d = Delta; float l2 = d.sqrMagnitude;
            return l2 < 1e-6f ? 0f : Vector2.Dot(p - start, d) / l2;
        }

        /// <summary>Hattın [min,max]² karesi içinde kalan parametre aralığı (Liang–Barsky).</summary>
        public bool ClipToSquare(float min, float max, out float t0, out float t1)
        {
            t0 = 0f; t1 = 1f;
            Vector2 d = Delta;
            if (!Clip(-d.x, start.x - min, ref t0, ref t1)) return false;
            if (!Clip(d.x, max - start.x, ref t0, ref t1)) return false;
            if (!Clip(-d.y, start.y - min, ref t0, ref t1)) return false;
            if (!Clip(d.y, max - start.y, ref t0, ref t1)) return false;
            return t1 >= t0;
        }

        static bool Clip(float p, float q, ref float t0, ref float t1)
        {
            if (Mathf.Abs(p) < 1e-7f) return q >= 0f;
            float r = q / p;
            if (p < 0f) { if (r > t1) return false; if (r > t0) t0 = r; }
            else { if (r < t0) return false; if (r < t1) t1 = r; }
            return true;
        }

        /// <summary>Hattın harita içindeki uzunluğu (m).</summary>
        public float LengthInside(float worldSize)
            => ClipToSquare(0f, worldSize, out float a, out float b) ? (b - a) * Length : 0f;

        /// <summary>
        /// Tohumlu rastgele hat: haritanın ortadaki <paramref name="centerFraction"/> bölgesinden rastgele bir noktadan,
        /// rastgele bir yönde geçer; uçları haritanın <paramref name="outside"/> m dışındadır.
        /// Orta bölgeden geçtiği için harita içindeki uzunluk en az worldSize·(1-centerFraction)·√2/2'dir.
        /// </summary>
        public static DropRoute Generate(int seed, float worldSize, float altitude, float outside = 400f, float centerFraction = 0.5f)
        {
            var rng = new System.Random(seed);
            centerFraction = Mathf.Clamp(centerFraction, 0f, 0.9f);
            float cx = worldSize * (0.5f + ((float)rng.NextDouble() - 0.5f) * centerFraction);
            float cz = worldSize * (0.5f + ((float)rng.NextDouble() - 0.5f) * centerFraction);
            float ang = (float)(rng.NextDouble() * Math.PI * 2.0);
            var dir = new Vector2(Mathf.Sin(ang), Mathf.Cos(ang));
            var c = new Vector2(cx, cz);
            // sonsuz doğruyu genişletilmiş kareye kırp
            var probe = new DropRoute { start = c - dir * worldSize * 4f, end = c + dir * worldSize * 4f, altitude = altitude };
            probe.ClipToSquare(-outside, worldSize + outside, out float t0, out float t1);
            return new DropRoute { start = probe.PointAt(t0), end = probe.PointAt(t1), altitude = altitude };
        }
    }

    /// <summary>Paraşüt ve serbest düşüş kuralları (saf mantık, testlerde doğrulanır).</summary>
    public static class ParachuteRules
    {
        public const float DefaultAutoOpenHeight = 150f;

        /// <summary>Serbest düşüşte yere bu yüksekliğe inildiyse paraşüt kendiliğinden açılır.</summary>
        public static bool ShouldAutoOpen(MoveMode mode, float heightAboveGround, float autoOpenHeight)
            => mode == MoveMode.Freefall && heightAboveGround <= autoOpenHeight;

        /// <summary>Elle açma: yalnız serbest düşüşte ve yerden biraz yüksekteyken.</summary>
        public static bool CanOpenManually(MoveMode mode, float heightAboveGround, float minHeight = 3f)
            => mode == MoveMode.Freefall && heightAboveGround > minHeight;

        public static float ToKmh(float metersPerSecond) => metersPerSecond * 3.6f;

        /// <summary>Uçaktan atlama yalnız uçak harita üzerindeyken.</summary>
        public static bool CanJump(float planeT, float entryT, float ejectT) => planeT >= entryT && planeT <= ejectT;

        /// <summary>Hattın sonuna (harita çıkışından <paramref name="margin"/> m önce) gelindi mi.</summary>
        public static float EjectParam(DropRoute r, float worldSize, float margin)
        {
            if (!r.ClipToSquare(0f, worldSize, out float t0, out float t1)) return 1f;
            float l = Mathf.Max(1f, r.Length);
            return Mathf.Max(t0, t1 - margin / l);
        }

        public static float EntryParam(DropRoute r, float worldSize, float margin)
        {
            if (!r.ClipToSquare(0f, worldSize, out float t0, out float t1)) return 0f;
            float l = Mathf.Max(1f, r.Length);
            return Mathf.Min(t1, t0 + margin / l);
        }
    }

    /// <summary>Serbest düşüş/paraşüt hız ayarı. Karakterin hareket profilinin çalışma zamanı kopyasına uygulanır.</summary>
    [Serializable]
    public class DropTuning
    {
        [Tooltip("Normal serbest düşüş hızı (m/sn)")] public float freefallSpeed = 50f;
        [Tooltip("İleri eğilerek dalış hızı (m/sn)")] public float diveSpeed = 75f;
        [Tooltip("Dalışta en yüksek yatay süzülme (m/sn)")] public float horizontal = 50f;
        [Tooltip("Paraşüt açıkken düşüş (m/sn)")] public float parachuteFall = 5.5f;
        [Tooltip("Paraşütle dalış düşüşü (m/sn)")] public float parachuteDive = 10f;
        [Tooltip("Paraşüt ileri hız (m/sn)")] public float parachuteForward = 10f;
        [Tooltip("Paraşüt en yüksek ileri hız (m/sn)")] public float parachuteMaxForward = 16f;

        public const float MinFall = 20f, MaxFall = 80f, MaxDive = 90f, MaxHorizontal = 60f;
        public const float MinChuteFall = 2f, MaxChuteFall = 15f, MaxChuteForward = 25f;

        /// <summary>Değerleri güvenli aralığa sıkıştırıp profile yazar (dalış ≥ normal düşüş, paraşüt dalışı ≥ paraşüt düşüşü).</summary>
        public void ApplyTo(LocomotionProfile p)
        {
            if (p == null) return;
            p.freefallSpeed = Mathf.Clamp(freefallSpeed, MinFall, MaxFall);
            p.freefallDiveSpeed = Mathf.Clamp(diveSpeed, p.freefallSpeed, MaxDive);
            p.freefallHorizontal = Mathf.Clamp(horizontal, 5f, MaxHorizontal);
            p.parachuteFallSpeed = Mathf.Clamp(parachuteFall, MinChuteFall, MaxChuteFall);
            p.parachuteDiveFall = Mathf.Clamp(parachuteDive, p.parachuteFallSpeed, MaxChuteFall);
            p.parachuteForward = Mathf.Clamp(parachuteForward, 1f, MaxChuteForward);
            p.parachuteMaxForward = Mathf.Clamp(parachuteMaxForward, p.parachuteForward, MaxChuteForward);
        }
    }

    public enum FollowMode { None = 0, Leader = 1, Teammate = 2 }

    /// <summary>Takip hedefi seçimi için katılımcı özeti (yalnız gerçek, kayıtlı katılımcılar).</summary>
    public struct FollowCandidate
    {
        public int id;
        public int team;
        public bool dead;
        public FollowCandidate(int id, int team, bool dead) { this.id = id; this.team = team; this.dead = dead; }
    }

    /// <summary>Takım lideri / takım arkadaşı takibi için hedef seçimi.</summary>
    public static class DropFollow
    {
        static bool Find(IList<FollowCandidate> c, int id, out FollowCandidate r)
        {
            for (int i = 0; i < c.Count; i++) if (c[i].id == id) { r = c[i]; return true; }
            r = default; return false;
        }

        /// <summary>Takım lideri: geçerli bir atama varsa o, yoksa takımın ilk kaydolan (en küçük kimlikli) canlı üyesi.</summary>
        public static int LeaderId(IList<FollowCandidate> c, int team, int leaderOverride = -1)
        {
            if (leaderOverride >= 0 && Find(c, leaderOverride, out var o) && o.team == team && !o.dead) return o.id;
            int best = -1;
            for (int i = 0; i < c.Count; i++)
                if (c[i].team == team && !c[i].dead && (best < 0 || c[i].id < best)) best = c[i].id;
            return best;
        }

        /// <summary>Takip edilecek katılımcı kimliği; takip edilecek kimse yoksa -1 (kendini takip etmez).</summary>
        public static int SelectTarget(IList<FollowCandidate> c, int selfId, FollowMode mode, int preferredId = -1, int leaderOverride = -1)
        {
            if (mode == FollowMode.None || !Find(c, selfId, out var self)) return -1;
            if (mode == FollowMode.Leader)
            {
                int l = LeaderId(c, self.team, leaderOverride);
                return l == selfId ? -1 : l;
            }
            if (preferredId >= 0 && preferredId != selfId && Find(c, preferredId, out var p) && p.team == self.team && !p.dead) return p.id;
            int best = -1;
            for (int i = 0; i < c.Count; i++)
                if (c[i].id != selfId && c[i].team == self.team && !c[i].dead && (best < 0 || c[i].id < best)) best = c[i].id;
            return best;
        }

        /// <summary>Sıradaki canlı takım arkadaşı (kimlik sırasıyla döngüsel); yoksa -1.</summary>
        public static int NextTeammate(IList<FollowCandidate> c, int selfId, int currentId)
        {
            if (!Find(c, selfId, out var self)) return -1;
            var ids = new List<int>();
            for (int i = 0; i < c.Count; i++)
                if (c[i].id != selfId && c[i].team == self.team && !c[i].dead) ids.Add(c[i].id);
            if (ids.Count == 0) return -1;
            ids.Sort();
            int idx = ids.IndexOf(currentId);
            return ids[(idx + 1) % ids.Count];
        }
    }
}
