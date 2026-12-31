using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Yalnız iOS, yalnız Unity Build Automation: Xcode projesini imzalamadan önce yapıya ekler ve GitHub'daki işi başlatır;
    /// imzasız IPA'yı onun Mac makinesi üretir (unity-xcode-ipa.yml).
    ///
    /// Panelde alan doldurmak GEREKMEZ: aktarımı SCXcodeKancasi proje üretilir üretilmez çağırır. (Yapı #4'te yalnız paneldeki
    /// "Post-export method" alanına bağlıydı; alan etkin olmayınca hiçbir uyarı vermeden atlandı ve imzalamaya geçildi.)
    /// Alan doluysa da sorun yok, ikinci çağrı yeniden yüklemez: SonCephe.EditorTools.SCXcodeAktar.PostExport
    /// Ortam değişkenleri: SC_UNITY_KEY_ID, SC_UNITY_KEY_SECRET, SC_GITHUB_TOKEN, SC_ZIP_PAROLA; SC_IMZALA=1 ise Xcode aşaması da sürer.
    /// </summary>
    public static class SCXcodeAktar
    {
        const string Yuklendi = "SonCephe.XcodeYuklendi";
        static readonly string[] Degerler = { "SC_UNITY_KEY_ID", "SC_UNITY_KEY_SECRET", "SC_GITHUB_TOKEN", "SC_ZIP_PAROLA" };

        static string Ortam(string ad) => (Environment.GetEnvironmentVariable(ad) ?? "").Trim();
        static bool Imzala => Ortam("SC_IMZALA") == "1";

        /// <summary>
        /// Hiç anahtar girilmemişse aktarım kapalıdır: Xcode projesini Unity Cloud'un kendi "uploadXcodeProject" ayarı yapıya ekler.
        /// Biri girilmiş, öteki unutulmuşsa bu kural işlemez; ön denetim eksik olanı söyleyip durur.
        /// </summary>
        static bool Yerlesik { get { foreach (var ad in Degerler) if (Ortam(ad) != "") return false; return true; } }

        public static bool Bulutta => Ortam("UCB_BUILD_NUMBER") != "" || Ortam("TARGET_ID") != "";

        /// <summary>Değişkenlerin yalnız dolu/boş oldukları yazılır, değerleri asla.</summary>
        static string Durum()
        {
            var b = new StringBuilder("SC_IMZALA=" + (Imzala ? "1 (Xcode aşaması sürer)" : "kapalı (yükleme bitince durulur)"));
            foreach (var ad in Degerler) b.Append(" | ").Append(ad).Append(Ortam(ad) == "" ? ": BOŞ" : ": dolu");
            return b.ToString();
        }

        /// <summary>SCBulut.OnExport'un ilk işi: sahneler üretilmeden anahtarlar denenir, eksikse derleme burada durur.</summary>
        public static void OnDenetim()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS || !Bulutta) return;
            if (Yerlesik) { Debug.Log("[SonCephe] Anahtar yok: Xcode projesini Unity Cloud'un kendi ayarı (uploadXcodeProject) yükleyecek."); return; }
            Debug.Log("[SonCephe] Xcode aktarımı ön denetimi. " + Durum());
            if (Ortam("SC_ON_DENETIM") == "1") { Debug.Log("[SonCephe] Ön denetim derleme başlamadan geçti."); return; }   // xcode_on_denetim.sh yazar
            if (Imzala && Ortam("SC_UNITY_KEY_ID") == "") return;
            int kod = Calistir("deneme", null, out string cikti);
            Debug.Log("[SonCephe] Ön denetim sonucu:\n" + cikti);
            if (kod != 0) throw new BuildFailedException("[SonCephe] Xcode aktarımı hazır değil, derleme başlamadan durduruldu:\n" + cikti);
        }

        public static void PostExport(string exportPath)
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS) return;
            Aktar(exportPath);
        }

        internal static void Aktar(string yol)
        {
            if (Yerlesik) { Debug.Log("[SonCephe] Xcode projesini Unity Cloud'un kendi ayarı yükleyecek; ek aktarım yok."); return; }
            Debug.Log("[SonCephe] Xcode aktarımı çağrıldı: " + yol + ". " + Durum());
            if (Imzala && Ortam("SC_UNITY_KEY_ID") == "") return;

            if (SessionState.GetBool(Yuklendi, false)) Debug.Log("[SonCephe] Xcode projesi bu yapıda zaten yüklendi.");
            else
            {
                string klasor = Path.GetFullPath(yol).TrimEnd('/', '\\');
                if (klasor.EndsWith(".xcodeproj")) klasor = Path.GetDirectoryName(klasor);
                int kod = Calistir("yukle", klasor, out string cikti);
                Debug.Log("[SonCephe] Xcode projesi aktarımı:\n" + cikti);
                if (kod != 0) throw new BuildFailedException("[SonCephe] Xcode projesi yüklenemedi (kod " + kod + "); neden yukarıda.");
                SessionState.SetBool(Yuklendi, true);
            }

            // Ücretsiz Apple hesabının profiliyle imzalama başarısız olacağı için Xcode aşaması başlatılmaz: Mac dakikası boşa gitmez.
            // BuildFailedException: başka istisna türlerini Unity yalnız günlüğe yazıp derlemeyi sürdürebilir.
            if (!Imzala) throw new BuildFailedException("[SonCephe] XCODE PROJESİ YÜKLENDİ. Yapı bilerek burada durduruldu; kırmızı görünmesi beklenen sonuçtur. Sıradaki adım yukarıda yazıyor.");
        }

        static int Calistir(string komut, string klasor, out string cikti)
        {
            string betik = Path.GetFullPath(Path.Combine(Application.dataPath, "../Tools/Derleme/xcode_aktar.py"));
            var b = new StringBuilder();
            var bilgi = new ProcessStartInfo("/usr/bin/env", "python3 \"" + betik + "\" " + komut + (klasor == null ? "" : " \"" + klasor + "\""))
            {
                UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8,
            };
            bilgi.EnvironmentVariables["PYTHONIOENCODING"] = "utf-8";
            using (var p = new Process { StartInfo = bilgi })
            {
                DataReceivedEventHandler al = (s, e) => { if (e.Data != null) lock (b) b.AppendLine(e.Data); };
                p.OutputDataReceived += al;
                p.ErrorDataReceived += al;
                p.Start();
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();
                p.WaitForExit();
                lock (b) cikti = b.ToString();
                return p.ExitCode;
            }
        }
    }

    /// <summary>Unity, Xcode projesini yazdıktan sonra kendisi çağırır; paneldeki ayardan bağımsızdır. Android'de ve bulut dışında iş yapmaz.</summary>
    sealed class SCXcodeKancasi : IPostprocessBuildWithReport
    {
        public int callbackOrder => int.MaxValue;   // Burst, Addressables gibi projeye ekleme yapanlar bitmiş olsun
        public void OnPostprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.iOS || !SCXcodeAktar.Bulutta) return;
            SCXcodeAktar.Aktar(report.summary.outputPath);
        }
    }
}
