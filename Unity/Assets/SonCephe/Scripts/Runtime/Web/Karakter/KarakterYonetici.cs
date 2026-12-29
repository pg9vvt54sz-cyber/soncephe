using System.Collections.Generic;
using SonCephe.Performance;
using SonCephe.Web.Performans;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace SonCephe.Web.Karakter
{
    /// <summary>
    /// Bütün karakterlerin, köpeklerin ve paraşütlerin tek LateUpdate'i: ayrıntı düzeyi, kumaş, kanat, boy ve ortak gölgelendirici sayıları.
    /// Animator ve el/ayak IK'sinden sonra çalışması gerektiği için KareYonetici'nin (kare başı) dışındadır; kamera, dürbün ve yük oradan okunur. İlk karakterle kendiliğinden kurulur.
    /// </summary>
    [DefaultExecutionOrder(1000)]
    public sealed class KarakterYonetici : MonoBehaviour
    {
        static KarakterYonetici _tek;
        static readonly List<KarakterGorunum> Kisiler = new List<KarakterGorunum>(128);
        static readonly List<KopekGorunum> Kopekler = new List<KopekGorunum>(8);
        static readonly int RimK = Shader.PropertyToID("_SCRimK"), RimZ = Shader.PropertyToID("_SCRimZ"), Zaman = Shader.PropertyToID("_SCZaman"), TonTersi = Shader.PropertyToID("_SCTonTersi");

        /// <summary>Maç ekranı (HUD) açıkken true: karakter ortamdan ayrılsın diye kenar ışığı (game.js › RIMK). Lobide false yapılır.</summary>
        public static bool Mac = true;
        /// <summary>0, 1, 2: cihaz yükü (AnimatorEleme.Yuk); uzak karakterler sadeleşir.</summary>
        internal static int Yuk;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { _tek = null; Kisiler.Clear(); Kopekler.Clear(); Mac = true; Yuk = 0; }

        static void Hazirla()
        {
            if (_tek != null) return;
            var o = new GameObject("KarakterYonetici"); DontDestroyOnLoad(o); _tek = o.AddComponent<KarakterYonetici>();
        }
        internal static void Ekle(KarakterGorunum g) { Hazirla(); if (!Kisiler.Contains(g)) Kisiler.Add(g); }
        internal static void Cikar(KarakterGorunum g) => Kisiler.Remove(g);
        internal static void Ekle(KopekGorunum g) { Hazirla(); if (!Kopekler.Contains(g)) Kopekler.Add(g); }
        internal static void Cikar(KopekGorunum g) => Kopekler.Remove(g);

        Camera _ana; float _bak;

        void LateUpdate()
        {
            float t = Time.unscaledTime;
            if (t >= _bak)
            {
                _bak = t + 1f; _ana = Camera.main;
                // RP malzemesinin renk kilidi, ekrandaki ton eşlemesinin tersini alır
                var y = VolumeManager.instance.isInitialized ? VolumeManager.instance.stack : null; var ton = y != null ? y.GetComponent<Tonemapping>() : null;
                var tb = y != null ? y.GetComponent<ColorLookup>() : null; bool web = tb != null && tb.IsActive() && ton != null && ton.mode.value == TonemappingMode.Neutral;
                Shader.SetGlobalFloat(TonTersi, web ? 2f : ton != null && ton.active && ton.mode.value == TonemappingMode.ACES ? 1f : 0f); Yuk = AnimatorEleme.Yuk;
            }
            Shader.SetGlobalFloat(RimK, Mac ? 1f : 0f); Shader.SetGlobalFloat(RimZ, KarakterLod.KenarUzaklik(PerfState.Zoom)); Shader.SetGlobalFloat(Zaman, Time.time);
            var kam = KareYonetici.Kamera != null ? KareYonetici.Kamera : _ana; if (kam == null) return;
            var yer = kam.transform.position; float olcek = KarakterLod.Olcek(kam.pixelHeight, kam.fieldOfView, PerfState.Zoom), dt = Time.deltaTime;
            for (int i = 0; i < Kisiler.Count; i++) Kisiler[i].Kare(dt, yer, olcek);
            for (int i = 0; i < Kopekler.Count; i++) Kopekler[i].Kare(yer, olcek);
        }
    }
}
