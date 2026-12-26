using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Ortak animasyon kütüphanesi: SC_AnimKutuphanesi.fbx.
    /// Kaynaklar: Quaternius Universal Animation Library 1+2 (CC0) ve CMU Graphics Lab mocap (BVH, ticari kullanım serbest).
    /// Tools/Animasyon/sc_retarget.py (Blender) bu klipleri Erkek (Ali) iskeletine aktarır; Unity Humanoid avatar ile
    /// Aşkım (Esma), Terörist, botlar ve zombi aynı klipleri kendi vücut ölçülerinde oynatır. Tek dosya: çoğaltma yok.
    /// Aynı adlı bir klip hem Erkek.fbx'te hem burada varsa kütüphanedeki (gerçek mocap/elle animasyon) kullanılır.
    /// </summary>
    public static class SCAnimLibrary
    {
        public const string Folder = SCPaths.Root + "/Art/Animations/Kutuphane";
        public const string ModelPath = Folder + "/SC_AnimKutuphanesi.fbx";
        public const string ReportPath = Folder + "/SC_AnimKutuphanesi_rapor.json";
        /// <summary>İkinci dosya: el sallama, zafer, danslar, perende, içecek içme (CMU mocap).</summary>
        public const string SocialPath = Folder + "/SC_AnimSosyal.fbx";
        public const string SocialReportPath = Folder + "/SC_AnimSosyal_rapor.json";
        /// <summary>
        /// Ali'nin koşusu ve sağa/sola hareketi (kullanıcının Mixamo'dan indirdiği Running ve iki Strafe kaydı; Tools/Animasyon/ali68).
        /// Klip adları Ali_ ile başlar: yalnız SC_Ali denetleyicisi kullanır, öteki karakterlere karışmaz.
        /// </summary>
        public const string AliPath = Folder + "/SC_AnimAli.fbx";
        public const string AliReportPath = Folder + "/SC_AnimAli_rapor.json";
        public const string JumpPath = Folder + "/SC_AliJump.fbx";
        public const string Ali69Path = Folder + "/SC_Ali69.fbx";
        /// <summary>Ali'nin engel aşma ve tırmanma kayıtları (Vault Over Box, Braced Hang To Crouch, Climbing; Tools/Animasyon/ali71). Humanoid.</summary>
        public const string AliClimbPath = Folder + "/SC_AliTirman.fbx";
        public const string AliClimbReportPath = Folder + "/SC_AliTirman_rapor.json";
        public static readonly string[] ModelPaths = { ModelPath, SocialPath, AliPath, JumpPath, Ali69Path, AliClimbPath };

        [Serializable]
        public class Klip
        {
            public string ad, kaynak, cekim;
            public bool dongu, yerinde;
            public float sure_sn, dogal_hiz_m_sn, ayak_hizi_m_sn;
        }

        [Serializable]
        class Rapor { public Klip[] klipler = new Klip[0]; }

        static Rapor s_Rapor;
        static Dictionary<string, Klip> s_ByName;

        /// <summary>
        /// Kütüphanede bulunan ama Animator'da kullanılmayan klipler: CMU çömelme yan/geri kayıtları yeterince çömelik değil
        /// (kalça ~0,45; doğrusu ~0,28), karakter ayağa kalkmış görünür. Yerlerine Erkek.fbx klipleri kullanılır.
        /// </summary>
        public static readonly HashSet<string> Skipped = new HashSet<string> { "Crouch_Walk_B", "Crouch_Walk_L", "Crouch_Walk_R" };

        public static bool Exists => File.Exists(ModelPath);

        static void Load()
        {
            if (s_ByName != null) return;
            s_Rapor = new Rapor();
            try
            {
                if (File.Exists(ReportPath)) s_Rapor = JsonUtility.FromJson<Rapor>(File.ReadAllText(ReportPath)) ?? new Rapor();
            }
            catch (Exception e) { Debug.LogWarning("[SonCephe] Animasyon raporu okunamadı: " + e.Message); }
            s_ByName = new Dictionary<string, Klip>();
            AddReport(s_Rapor);
            try
            {
                if (File.Exists(SocialReportPath)) AddReport(JsonUtility.FromJson<Rapor>(File.ReadAllText(SocialReportPath)));
            }
            catch (Exception e) { Debug.LogWarning("[SonCephe] Sosyal animasyon raporu okunamadı: " + e.Message); }
            try
            {
                const string motionReport = Folder + "/SC_Ali69_rapor.json";
                if (File.Exists(motionReport)) AddReport(JsonUtility.FromJson<Rapor>(File.ReadAllText(motionReport)));
            }
            catch (Exception e) { Debug.LogWarning("[SonCephe] Ali hareket raporu okunamadı: " + e.Message); }
            try
            {
                const string jumpReport = Folder + "/SC_AliJump_rapor.json";
                if (File.Exists(jumpReport)) AddReport(JsonUtility.FromJson<Rapor>(File.ReadAllText(jumpReport)));
                if (File.Exists(AliClimbReportPath)) AddReport(JsonUtility.FromJson<Rapor>(File.ReadAllText(AliClimbReportPath)));
                if (File.Exists(AliReportPath)) AddReport(JsonUtility.FromJson<Rapor>(File.ReadAllText(AliReportPath)));
            }
            catch (Exception e) { Debug.LogWarning("[SonCephe] Ali animasyon raporu okunamadı: " + e.Message); }
        }

        static void AddReport(Rapor r)
        {
            if (r?.klipler == null) return;
            foreach (var k in r.klipler)
                if (k != null && !string.IsNullOrEmpty(k.ad) && !s_ByName.ContainsKey(k.ad)) s_ByName[k.ad] = k;
        }

        public static void ClearCache() { s_Rapor = null; s_ByName = null; }

        public static Klip Find(string name) { Load(); return s_ByName.TryGetValue(name, out var k) ? k : null; }
        public static IEnumerable<Klip> All { get { Load(); return s_ByName.Values; } }
        public static bool IsLoop(string name) => Find(name)?.dongu ?? false;
        public static bool IsLibraryAsset(string assetPath) => Array.IndexOf(ModelPaths, assetPath) >= 0;

        /// <summary>
        /// Klibin ayağı kaymadan oynadığı hız (m/sn, Erkek boyunda), yönüyle. Yerinde döngüler için yere basan ayağın
        /// hızından ölçülür (Blender betiği). Yön ad sonekinden: _L sol (-X), _R sağ (+X), _B geri (-Z), diğerleri ileri.
        /// </summary>
        public static Vector3 NaturalVelocity(string name)
        {
            var k = Find(name);
            if (k == null) return Vector3.zero;
            float v = Mathf.Max(k.ayak_hizi_m_sn, k.dogal_hiz_m_sn);
            if (v < 0.05f) return Vector3.zero;
            float c = v * 0.70711f;
            if (name.EndsWith("_FL")) return new Vector3(-c, 0f, c);
            if (name.EndsWith("_FR")) return new Vector3(c, 0f, c);
            if (name.EndsWith("_BL")) return new Vector3(-c, 0f, -c);
            if (name.EndsWith("_BR")) return new Vector3(c, 0f, -c);
            if (name.EndsWith("_L")) return new Vector3(-v, 0f, 0f);
            if (name.EndsWith("_R")) return new Vector3(v, 0f, 0f);
            if (name.EndsWith("_B")) return new Vector3(0f, 0f, -v);
            return new Vector3(0f, 0f, v);
        }

        /// <summary>Erkek.fbx klipleri + kütüphane (kütüphane öncelikli). fromLibrary: kütüphaneden gelen adlar.</summary>
        public static Dictionary<string, AnimationClip> MergedHumanClips(List<string> fromLibrary = null)
        {
            var d = SCAnimatorBuilder.LoadClips(SCPaths.ModelPath("Erkek"));
            if (!Exists) return d;
            foreach (var path in ModelPaths)
            foreach (var kv in File.Exists(path) ? SCAnimatorBuilder.LoadClips(path) : new Dictionary<string, AnimationClip>())
            {
                // yalnız raporda kaydı olan klipler alınır (kaynağı ve hızı bilinmeyen klip karışmasın)
                if (Find(kv.Key) == null || Skipped.Contains(kv.Key)) continue;
                d[kv.Key] = kv.Value;
                fromLibrary?.Add(kv.Key);
            }
            return d;
        }

        /// <summary>Kütüphanenin içe aktarma durumunu raporlar (avatar, klip sayısı, eksikler).</summary>
        public static string Validate()
        {
            var sb = new StringBuilder();
            if (!Exists) { sb.AppendLine("Animasyon kütüphanesi bulunamadı: " + ModelPath); return sb.ToString(); }
            var avatar = SCAvatarTools.LoadAvatar(ModelPath);
            sb.AppendLine($"Kütüphane avatarı: {(avatar != null && avatar.isValid && avatar.isHuman ? "geçerli ✔" : "GEÇERSİZ ✘")}");
            var clips = SCAnimatorBuilder.LoadClips(ModelPath);
            if (File.Exists(SocialPath)) foreach (var kv in SCAnimatorBuilder.LoadClips(SocialPath)) clips[kv.Key] = kv.Value;
            if (File.Exists(AliPath)) foreach (var kv in SCAnimatorBuilder.LoadClips(AliPath)) clips[kv.Key] = kv.Value;
            int expected = 0, missing = 0;
            foreach (var k in All)
            {
                expected++;
                if (!clips.ContainsKey(k.ad)) { missing++; sb.AppendLine("  eksik klip: " + k.ad); }
            }
            sb.AppendLine($"Klipler: {clips.Count} içe aktarıldı / {expected} beklenen, eksik {missing}");
            return sb.ToString();
        }
    }
}
