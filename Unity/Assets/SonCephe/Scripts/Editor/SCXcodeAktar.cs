using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Xcode projesini imzalamadan önce yapıya ekler; GitHub'daki işi başlatır, imzasız IPA'yı onun Mac makinesi üretir (unity-xcode-ipa.yml).
    /// Unity Build Automation → YALNIZ iOS yapılandırması → Advanced Settings → "Post-export method": SonCephe.EditorTools.SCXcodeAktar.PostExport
    /// Unity bu yöntemi proje üretildikten sonra, Xcode başlamadan önce çağırır. Android yapılandırması çağırmaz; çağırsa da iş yapmaz.
    /// </summary>
    public static class SCXcodeAktar
    {
        public static void PostExport(string exportPath)
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS) return;

            string betik = Path.GetFullPath(Path.Combine(Application.dataPath, "../Tools/Derleme/xcode_aktar.py"));
            string klasor = Path.GetFullPath(exportPath);
            if (klasor.TrimEnd('/').EndsWith(".xcodeproj")) klasor = Path.GetDirectoryName(klasor.TrimEnd('/'));

            int kod = Calistir(betik, klasor, out string cikti);
            Debug.Log("[SonCephe] Xcode projesi aktarımı:\n" + cikti);
            if (kod != 0) throw new Exception("[SonCephe] Xcode projesi yüklenemedi (kod " + kod + "); neden yukarıda.");

            // Ücretsiz Apple hesabının profiliyle imzalama başarısız olacağı için Xcode aşaması başlatılmaz: Mac dakikası boşa gitmez.
            if (Environment.GetEnvironmentVariable("SC_IMZALA") != "1")
                throw new Exception("[SonCephe] XCODE PROJESİ YÜKLENDİ. Yapı bilerek burada durduruldu; kırmızı görünmesi beklenen sonuçtur. Sıradaki adım yukarıda yazıyor.");
        }

        static int Calistir(string betik, string klasor, out string cikti)
        {
            var b = new StringBuilder();
            var bilgi = new ProcessStartInfo("/usr/bin/env", "python3 \"" + betik + "\" yukle \"" + klasor + "\"")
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
}
