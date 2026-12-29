using System;
using System.Collections;
using NUnit.Framework;
using SonCephe.Web.Arayuz;
using SonCephe.Web.Harita;
using SonCephe.Web.Oyun;
using SonCephe.Web.Savas;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace SonCephe.Tests
{
    /// <summary>
    /// Oyunun kendisini açan sınamalar (Play Mode): Web_Acilis → giriş ekranı → çevrim dışı Eğitim → lobiye dönüş → ikinci kez Eğitim. Sunucu gerekmez.
    /// Sahnelerin üretilmiş (SCSetup) ve derleme listesinde olması gerekir.
    /// </summary>
    public class WebAkisTestleri
    {
        static IEnumerator Bekle(Func<bool> f, float sn, string ne) { float son = Time.realtimeSinceStartup + sn; while (!f()) { if (Time.realtimeSinceStartup > son) Assert.Fail(sn + " sn içinde olmadı: " + ne); yield return null; } }
        static AkisHali Hal => UygulamaAkisi.Aktif != null && UygulamaAkisi.Aktif.Makine != null ? UygulamaAkisi.Aktif.Makine.Hal : AkisHali.Acilis;

        [UnityTest, Timeout(240000)]
        public IEnumerator CevrimDisiEgitimAcilirOynanirVeKapanir()
        {
            Assert.IsTrue(Application.CanStreamedLevelBeLoaded(SCOyunAyar.Acilis), "Web_Acilis derleme listesinde yok"); SceneManager.LoadScene(SCOyunAyar.Acilis); yield return null; yield return Bekle(() => Hal == AkisHali.Kapi || Hal == AkisHali.Lobi, 60f, "giriş ekranı");
            AyarlarBagliMi();
            for (int tur = 0; tur < 2; tur++)
            {
                UygulamaAkisi.Aktif.EgitimeGir(); yield return Bekle(() => Hal == AkisHali.Oyun || Hal == AkisHali.Hata, 90f, "Eğitim'in yüklenmesi"); Assert.AreEqual(AkisHali.Oyun, Hal, "Eğitim açılamadı"); var s = MacSahnesi.Aktif; Assert.IsNotNull(s); Assert.IsTrue(s.Hazir); Assert.IsTrue(s.Egitimde); Assert.IsNotNull(s.oyuncu); Assert.IsNotNull(s.savas); Assert.IsNotNull(s.harita); Assert.Greater(s.egitim.AracSayisi, 0); Assert.Greater(s.egitim.AskerSayisi, 0);
                float y0 = s.oyuncu.Yer.y; for (int i = 0; i < 120; i++) yield return null; Assert.Less(Mathf.Abs(s.oyuncu.Yer.y - y0), 1.5f, "oyuncu zeminde durmuyor"); Assert.AreSame(s.kamera, Camera.main, "oyun kamerası ana kamera değil"); Assert.AreEqual(1, UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length, "ses dinleyicisi tek olmalı");
                UygulamaAkisi.Aktif.Makine.LobiyeDon(null); yield return Bekle(() => SceneManager.GetActiveScene().name == SCOyunAyar.Lobi && MacSahnesi.Aktif == null, 30f, "lobi sahnesi"); yield return null; yield return null; Assert.AreEqual(1, UnityEngine.Object.FindObjectsByType<SonCephe.Web.Arayuz.Sahneler.LobiSahnesi>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length, "3B lobi tek olmalı");
                Assert.AreEqual(0, UnityEngine.Object.FindObjectsByType<HaritaDunyasi>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length, "harita bellekte kaldı"); Assert.AreEqual(0, UnityEngine.Object.FindObjectsByType<SavasYonetici>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length, "savaş yöneticisi kaldı"); Assert.AreEqual(0, SavasHedefi.Hepsi.Count, "eski hedefler kaldı");
            }
        }

        // giriş yapılmamışken de ayar ekranı ile oyunun ayarları aynı kaydı kullanır (AyarKoprusu)
        static void AyarlarBagliMi()
        {
            var K = UygulamaAkisi.Aktif.Oturum.Ayar; Assert.IsInstanceOf<AyarKoprusu>(MacAyarlari.Grafik, "grafik ayarı bağlı değil"); float eski = MacAyarlari.Sayi("vol");
            try { MacAyarlari.Yaz("vol", .35f); Assert.AreEqual(.35, K.Sayi("vol"), .002, "oyunda değişen ses kayda geçmedi"); K.Yaz("vol", .55); Assert.AreEqual(.55f, MacAyarlari.Sayi("vol"), .002f, "ekranda değişen ses oyuna geçmedi"); } finally { K.Yaz("vol", (double)eski); }
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator YuklenirkenVazgecilirseGeriDonulur()
        {
            if (UygulamaAkisi.Aktif == null) { SceneManager.LoadScene(SCOyunAyar.Acilis); yield return null; } yield return Bekle(() => Hal == AkisHali.Kapi || Hal == AkisHali.Lobi, 60f, "giriş ekranı"); UygulamaAkisi.Aktif.EgitimeGir(); for (int i = 0; i < 20; i++) yield return null;
            UygulamaAkisi.Aktif.Makine.LobiyeDon(null); yield return Bekle(() => SceneManager.GetActiveScene().name == SCOyunAyar.Lobi && MacSahnesi.Aktif == null, 60f, "lobi sahnesi"); for (int i = 0; i < 60; i++) yield return null; Assert.IsTrue(Hal == AkisHali.Kapi || Hal == AkisHali.Lobi, Hal.ToString()); Assert.AreEqual(0, UnityEngine.Object.FindObjectsByType<HaritaDunyasi>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length, "yarım kalan harita bellekte kaldı");
        }
    }
}
