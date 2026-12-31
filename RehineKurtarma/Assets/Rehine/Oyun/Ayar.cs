using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Rehine
{
    /// <summary>Telefonda saklanan ayarlar.</summary>
    public static class Ayar
    {
        public const string SUNUCU = "agsohbet.app";
        static float F(string k, float v) => PlayerPrefs.GetFloat("rk." + k, v); static void F2(string k, float v) { PlayerPrefs.SetFloat("rk." + k, v); }
        static string S(string k, string v) => PlayerPrefs.GetString("rk." + k, v); static void S2(string k, string v) { PlayerPrefs.SetString("rk." + k, v); }
        public static string Ad { get => S("ad", ""); set => S2("ad", value); }
        public static string Sunucu { get { var s = S("sunucu", ""); return s == "" ? SUNUCU : s; } set => S2("sunucu", value.Trim()); }
        public static string Anahtar { get => S("anahtar", ""); set => S2("anahtar", value); }
        public static float Hassas { get => F("hassas", 1); set => F2("hassas", value); }
        public static float NisanHassas { get => F("nhassas", 1); set => F2("nhassas", value); }
        public static float Ses { get => F("ses", .9f); set { F2("ses", value); SesCal.Genel = value; } }
        public static float SohbetSes { get => F("sohbetses", 1); set => F2("sohbetses", value); }
        public static bool Hoparlor { get => F("hop", 1) > .5f; set => F2("hop", value ? 1 : 0); }
        public static bool Birinci { get => F("birinci", 0) > .5f; set => F2("birinci", value ? 1 : 0); }
        public static bool Titresim { get => F("titresim", 1) > .5f; set => F2("titresim", value ? 1 : 0); }
        public static bool SolAtes { get => F("solates", 1) > .5f; set => F2("solates", value ? 1 : 0); }
        public static bool BasNisan { get => F("basnisan", 0) > .5f; set => F2("basnisan", value ? 1 : 0); }
        public static int Zorluk { get => (int)F("zorluk", 1); set => F2("zorluk", value); }
        /// <summary>0 akıcı, 1 dengeli, 2 yüksek.</summary>
        public static int Grafik { get => (int)F("grafik", SystemInfo.systemMemorySize > 5200 ? 2 : SystemInfo.systemMemorySize > 3400 ? 1 : 0); set { F2("grafik", value); Uygula(); } }
        public static float KisiSes(string kim) => F("ks." + kim, 1); public static void KisiSes(string kim, float v) => F2("ks." + kim, v);
        public static bool KisiSus(string kim) => F("sus." + kim, 0) > .5f; public static void KisiSus(string kim, bool v) => F2("sus." + kim, v ? 1 : 0);
        public static string Yerlesim { get => S("yerlesim", ""); set => S2("yerlesim", value); }
        public static void Kaydet() { PlayerPrefs.Save(); }
        public static void Uygula()
        {
            int g = Grafik; Application.targetFrameRate = 60; QualitySettings.vSyncCount = 0; var u = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset; if (u != null) { u.renderScale = g == 0 ? .72f : g == 1 ? .88f : 1f; u.shadowDistance = g == 0 ? 32 : g == 1 ? 48 : 70; u.msaaSampleCount = g == 2 ? 4 : g == 1 ? 2 : 1; } QualitySettings.anisotropicFiltering = g == 0 ? AnisotropicFiltering.Disable : AnisotropicFiltering.Enable; SesCal.Genel = Ses;
        }
    }
}
