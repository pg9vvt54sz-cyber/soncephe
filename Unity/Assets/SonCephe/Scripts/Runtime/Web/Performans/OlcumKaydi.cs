using System;
using System.Collections.Generic;
using System.IO;
using SonCephe.Performance;
using SonCephe.Profile;
using UnityEngine;

namespace SonCephe.Web.Performans
{
    /// <summary>
    /// Uzun süreli akıcılık ve ısınma kaydı. Maç boyunca dakika dakika: ortalama FPS, en yavaş %1, takılma, ısı, geçici kalite basamağı, bellek.
    /// Ayarlar'dan metin olarak kopyalanır; dosyası persistentDataPath/performans/olcum_*.txt (en çok beş). Yolla bağlanırsa her dakika web'deki olcum.js ile aynı
    /// alanlar oyun sunucusuna gider (ad, kimlik, konum yok). Sürücüsü MobilePerformanceManager'dır.
    /// </summary>
    public sealed class OlcumKaydi
    {
        /// <summary>Ağ kolu bağlar: ('olc' iletisinin alanları) → sunucu. Bağlanmamışsa hiçbir şey gönderilmez.</summary>
        public static Action<Dictionary<string, object>> Yolla;

        readonly OlcumOzeti m_O = new OlcumOzeti();
        bool m_Mac; float m_MacSn; string m_Dosya; int m_Yazilan;

        public OlcumOzeti Ozet => m_O;

        public void MacDurumu(bool mac)
        {
            if (mac == m_Mac) return;
            if (m_Mac) Kapat(true);
            m_Mac = mac; m_MacSn = 0f;
            if (mac) { m_O.Sifirla(); m_Dosya = null; m_Yazilan = 0; }
        }

        /// <summary>Sahne geçişi ya da arka plandan dönüş: iki saniye ölçülmez.</summary>
        public void Ara() => m_O.Ara(2f);

        /// <summary>Her kare; bellek ayırmaz.</summary>
        public void Kare(float ms, float isMs, int isi, int basamak, float olcek)
        {
            if (!m_Mac) return;
            m_MacSn += ms * 0.001f;
            if (m_O.Kare(ms, isMs, isi, basamak, olcek)) Kapat(false);
        }

        void Kapat(bool son)
        {
            if (m_O.YarimSn < (son ? 8f : 1f)) return;   // olcum.js: 8 sn'den kısa parça anlamlı değildir
            var m = MobilePerformanceManager.Instance;
            int duzey = PerfState.Mobile && m != null ? m.Quality.Level : (int)GraphicsManager.Level;
            var d = m_O.Kapat(Application.targetFrameRate, duzey, Mathf.RoundToInt(MemoryOptimizationManager.AllocatedMb), m != null ? m.Memory.AvailableMb : 0);
            Yaz();
            if (Yolla == null || d.kare < 120) return;
            try
            {
                Yolla(new Dictionary<string, object>
                {   // sunucu/olcum.js SAYI ve YAZI
                    ["fps"] = Y(d.fps), ["dus"] = Y(1000f / d.p99), ["dus1"] = Y(1000f / d.p999), ["p95"] = Y(d.p95), ["is"] = Y(d.isMs), ["takilma"] = d.takilma, ["sn"] = Mathf.RoundToInt(d.sn),
                    ["mac"] = Mathf.RoundToInt(m_MacSn), ["d"] = duzey, ["olcek"] = Y(d.olcek), ["hedef"] = GraphicsManager.UserFps(), ["isi"] = d.isi, ["en"] = Screen.width, ["boy"] = Screen.height,
                    ["gpu"] = SystemInfo.graphicsDeviceName, ["ist"] = Application.platform == RuntimePlatform.IPhonePlayer ? "unity-ios" : Application.platform == RuntimePlatform.Android ? "unity-android" : "unity", ["sur"] = Application.version,
                });
            }
            catch (Exception e) { Debug.LogWarning("[Performans] ölçüm gönderilemedi: " + e.Message); }
        }

        static double Y(float v) => Math.Round(v, 2);

        public string Metin() => m_O.Metin("Son Cephe " + Application.version + " · " + SystemInfo.deviceModel + " · " + SystemInfo.graphicsDeviceName + " · " + SystemInfo.operatingSystem + " · " + Screen.width + "×" + Screen.height + " " + Mathf.RoundToInt(UnityApi.RefreshHz) + " Hz");

        /// <summary>Metni panoya koyar (oyuncu istediği yere yapıştırır).</summary>
        public string Kopyala() { string s = Metin(); GUIUtility.systemCopyBuffer = s; return s; }

        /// <summary>Kapanan dakikalar dosyaya yazılır (dakikada bir, arka plana geçerken, çıkarken).</summary>
        public void Yaz()
        {
            if (m_O.Dakikalar.Count == 0 || m_O.Dakikalar.Count == m_Yazilan) return;
            try
            {
                if (m_Dosya == null)
                {
                    string kl = Path.Combine(Application.persistentDataPath, "performans"); Directory.CreateDirectory(kl);
                    var eski = Directory.GetFiles(kl, "olcum_*.txt"); Array.Sort(eski, StringComparer.Ordinal);
                    for (int i = 0; i <= eski.Length - 5; i++) File.Delete(eski[i]);   // yalnız bu sınıfın eski kayıtları
                    m_Dosya = Path.Combine(kl, "olcum_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt");
                }
                File.WriteAllText(m_Dosya, Metin()); m_Yazilan = m_O.Dakikalar.Count;
            }
            catch (Exception e) { m_Yazilan = m_O.Dakikalar.Count; Debug.LogWarning("[Performans] ölçüm yazılamadı: " + e.Message); }
        }
    }
}
