using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SonCephe.EditorTools;
using SonCephe.Map;
using UnityEditor;
using UnityEngine;

namespace SonCephe.Tests
{
    /// <summary>
    /// Şehir v2 çalışma zamanı bileşenlerinin saf kuralları (sektör yükleyici histerezisi, efekt havuzu seçimi) ve
    /// kurulum sonrası denetim. "Kurulum_" testleri "Son Cephe/Harita/Şehri Kur (v2)" sonrasında anlamlıdır (kurulmamışsa atlanır).
    /// </summary>
    public class SehirV2BilesenTestleri
    {
        [Test]
        public void Yukleyici_Histerezis()
        {
            Assert.IsTrue(SehirSektorYukleyici.Karar(false, 299f, 300f, 345f), "yaklaşınca açılır");
            Assert.IsFalse(SehirSektorYukleyici.Karar(false, 320f, 300f, 345f), "arada: kapalıysa kapalı kalır");
            Assert.IsTrue(SehirSektorYukleyici.Karar(true, 320f, 300f, 345f), "arada: açıksa açık kalır");
            Assert.IsFalse(SehirSektorYukleyici.Karar(true, 346f, 300f, 345f), "uzaklaşınca kapanır");
            // sektör uzaklığı: kutunun içinde 0, dışında yatay uzaklık
            var b = new Bounds(new Vector3(57.5f, 30f, 57.5f), new Vector3(115f, 80f, 115f));
            Assert.AreEqual(0f, SehirSektor.Uzaklik(b, new Vector3(10f, 1.7f, 100f)), 1e-4f);
            Assert.AreEqual(50f, SehirSektor.Uzaklik(b, new Vector3(165f, 1.7f, 60f)), 1e-3f);
            Assert.AreEqual(50f, SehirSektor.Uzaklik(b, new Vector3(-30f, 500f, -40f)), 1e-3f, "yükseklik sayılmaz");
        }


        [Test]
        public void Efekt_EnYakinlarHavuzKadarSecer()
        {
            var n = new SehirEfektHavuzu.Nokta[20];
            for (int i = 0; i < n.Length; i++) n[i] = new SehirEfektHavuzu.Nokta { konum = new Vector3(i * 10f, 0f, 0f), boy = 1f };
            var sonuc = new List<int>(); float[] u = null;
            SehirEfektHavuzu.EnYakinlar(n, new Vector3(52f, 0f, 0f), 35f, 4, sonuc, ref u);
            CollectionAssert.AreEqual(new[] { 5, 6, 4, 7 }, sonuc);
            SehirEfektHavuzu.EnYakinlar(n, new Vector3(52f, 0f, 0f), 9f, 4, sonuc, ref u);
            CollectionAssert.AreEqual(new[] { 5, 6 }, sonuc);
            SehirEfektHavuzu.EnYakinlar(n, new Vector3(1000f, 0f, 0f), 35f, 4, sonuc, ref u);
            Assert.AreEqual(0, sonuc.Count);
        }

        // ------------------------------------------------------------------ kurulum sonrası (Editor)
        [Test]
        public void Kurulum_HerModelinPrefabiVar()
        {
            if (!File.Exists(SCSehirKurucu.Sahne)) Assert.Ignore("Şehir v2 kurulmamış: 'Son Cephe/Harita/Şehri Kur (v2)'.");
            var eksik = new List<string>();
            foreach (string ad in SehirVerisi.Coz(File.ReadAllText(SCSehirKurucu.DuzenYolu)).ornek.Keys)
            {
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(SCSehirKurucu.PrefabYolu(ad));
                if (go == null) { eksik.Add(ad); continue; }
                foreach (var r in go.GetComponentsInChildren<MeshRenderer>(true))
                    foreach (var m in r.sharedMaterials)
                        if (m == null || !m.enableInstancing) eksik.Add(ad + " (GPU instancing kapalı ya da malzeme yok)");
            }
            Assert.IsEmpty(eksik, string.Join("; ", eksik.Distinct()));
            Assert.IsTrue(File.Exists(SCSehirKurucu.SayimYolu), "tekrar kullanım sayımı yazılmamış");
        }
    }
}
