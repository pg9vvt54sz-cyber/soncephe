using System;
using System.Collections;
using NUnit.Framework;
using SonCephe.Web.Arayuz;
using SonCephe.Web.Oyun;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace SonCephe.Tests
{
    /// <summary>
    /// Oyunun kendisini açan sınamalar (Play Mode): Web_Acilis → giriş ekranı. Sunucu gerekmez; maçın kendisi sunucuyla oynanır (Tools/Derleme/mantik/AkisTesti.cs).
    /// Sahnelerin üretilmiş (SCSetup) ve derleme listesinde olması gerekir.
    /// </summary>
    public class WebAkisTestleri
    {
        static IEnumerator Bekle(Func<bool> f, float sn, string ne) { float son = Time.realtimeSinceStartup + sn; while (!f()) { if (Time.realtimeSinceStartup > son) Assert.Fail(sn + " sn içinde olmadı: " + ne); yield return null; } }
        static AkisHali Hal => UygulamaAkisi.Aktif != null && UygulamaAkisi.Aktif.Makine != null ? UygulamaAkisi.Aktif.Makine.Hal : AkisHali.Acilis;

        [UnityTest, Timeout(240000)]
        public IEnumerator GirisEkraniAcilirAyarlarBagli()
        {
            Assert.IsTrue(Application.CanStreamedLevelBeLoaded(SCOyunAyar.Acilis), "Web_Acilis derleme listesinde yok"); SceneManager.LoadScene(SCOyunAyar.Acilis); yield return null; yield return Bekle(() => Hal == AkisHali.Kapi || Hal == AkisHali.Lobi, 60f, "giriş ekranı");
            AyarlarBagliMi();
            Assert.AreEqual(1, UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length, "ses dinleyicisi tek olmalı"); Assert.IsNull(MacSahnesi.Aktif);
        }

        // giriş yapılmamışken de ayar ekranı ile oyunun ayarları aynı kaydı kullanır (AyarKoprusu)
        static void AyarlarBagliMi()
        {
            var K = UygulamaAkisi.Aktif.Oturum.Ayar; Assert.IsInstanceOf<AyarKoprusu>(MacAyarlari.Grafik, "grafik ayarı bağlı değil"); float eski = MacAyarlari.Sayi("vol");
            try { MacAyarlari.Yaz("vol", .35f); Assert.AreEqual(.35, K.Sayi("vol"), .002, "oyunda değişen ses kayda geçmedi"); K.Yaz("vol", .55); Assert.AreEqual(.55f, MacAyarlari.Sayi("vol"), .002f, "ekranda değişen ses oyuna geçmedi"); } finally { K.Yaz("vol", (double)eski); }
        }
    }
}
