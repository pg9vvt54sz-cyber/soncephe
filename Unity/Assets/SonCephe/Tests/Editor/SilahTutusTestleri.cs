using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SonCephe.Character;
using SonCephe.EditorTools;
using SonCephe.Weapons;
using UnityEditor;
using UnityEngine;

namespace SonCephe.Tests
{
    /// <summary>
    /// Silah tutuş sistemi doğrulaması. "Son Cephe/Kurulumu Çalıştır" (ya da "Araçlar/Silah Tutuşlarını Kur") sonrasında:
    /// Window > General > Test Runner > EditMode > Run All.
    /// Veri (Data/Tutus/tutus_unity.json), tür profilleri, silah prefablarındaki bağlantı noktaları/el hedefleri,
    /// karakterlerin dinlenme pozunun veriyle aynı olduğu ve şarjör eğrisi denetlenir.
    /// Oyun içi görünüş (animasyon + IK birlikte) bu testlerle ölçülmez; onun için Belgeler/TEST_RAPORU.md'deki elle kontrol listesi var.
    /// </summary>
    public class SilahTutusTestleri
    {
        static readonly string[] Karakterler = SCGripBuilder.Characters;
        static IEnumerable<string> Silahlar() => SCPaths.Weapons;
        static IEnumerable<string> Tufekler() => SCPaths.Weapons.Where(w => w != "Bicak" && w != "ElBombasi");

        static SCGripBuilder.Veri Veri()
        {
            var v = SCGripBuilder.Load(true);
            Assert.NotNull(v, "Tutuş verisi yok: " + SCGripBuilder.DataPath);
            return v;
        }

        // ---------------------------------------------------------------- veri
        [Test]
        public void Veri_OnSilahUcKarakterTam()
        {
            var v = Veri();
            CollectionAssert.AreEquivalent(SCPaths.Weapons, v.silahlar.Select(s => s.ad).ToArray(), "Silah listesi SCPaths.Weapons ile aynı olmalı");
            CollectionAssert.AreEquivalent(Karakterler, v.karakterler.Select(k => k.ad).ToArray());
            foreach (string k in Karakterler)
                foreach (string s in SCPaths.Weapons)
                {
                    var e = v.eller.FirstOrDefault(x => x.karakter == k && x.silah == s);
                    Assert.NotNull(e, $"{k} × {s} tutuşu yok");
                    Assert.IsTrue(e.R.gecerli, $"{k} × {s}: sağ el yok");
                    Assert.AreEqual(60, e.R.x.Length, $"{k} × {s}: sağ el 15 parmak dönüşü olmalı");
                    bool ikiEl = s != "Bicak" && s != "ElBombasi";
                    Assert.AreEqual(ikiEl, e.L.gecerli, $"{k} × {s}: sol el");
                    if (ikiEl) Assert.AreEqual(60, e.L.x.Length, $"{k} × {s}: sol el 15 parmak dönüşü olmalı");
                }
        }

        [Test]
        public void Veri_DonuslerBirim()
        {
            foreach (var e in Veri().eller)
                foreach (var h in new[] { e.R, e.L, e.M })
                {
                    if (!h.gecerli) continue;
                    Assert.AreEqual(1f, new Vector4(h.r[0], h.r[1], h.r[2], h.r[3]).magnitude, 0.002f, $"{e.karakter} × {e.silah}: el dönüşü birim değil");
                    for (int i = 0; i + 3 < h.x.Length; i += 4)
                        Assert.AreEqual(1f, new Vector4(h.x[i], h.x[i + 1], h.x[i + 2], h.x[i + 3]).magnitude, 0.002f, $"{e.karakter} × {e.silah}: parmak dönüşü birim değil");
                }
        }

        [Test]
        public void Veri_SagElSagdaSolElOnde()
        {
            // Unity'de +X sağ: tüfeklerde sol el (ön tutamak) sağ elden (kabza) daha önde olmalı; ayna hatası burada yakalanır
            foreach (var e in Veri().eller)
            {
                // iki elli tutuşta sağ bilek silahın sağında (+X), sol bilek solunda: yalnız ellerde yapılacak bir ayna hatası burada yakalanır
                if (e.L.gecerli)
                {
                    Assert.Greater(e.R.p[0], 0.01f, $"{e.karakter} × {e.silah}: sağ el silahın sağında değil");
                    Assert.Less(e.L.p[0], -0.01f, $"{e.karakter} × {e.silah}: sol el silahın solunda değil");
                }
                if (!e.L.gecerli || e.silah == "M1911") continue;
                Assert.Greater(e.L.p[2], e.R.p[2] + 0.05f, $"{e.karakter} × {e.silah}: sol el sağ elin önünde değil");
            }
            foreach (var s in Veri().silahlar.Where(x => x.tur != "bicak" && x.tur != "bomba"))
            {
                Assert.Greater(s.namlu[2], 0.05f, s.ad + ": namlu kabzanın önünde değil");
                if (s.dipcikVar) Assert.Less(s.dipcik[2], -0.05f, s.ad + ": dipçik kabzanın arkasında değil");
            }
        }

        // ---------------------------------------------------------------- profiller
        [Test]
        public void Profil_SekizTurVarsayilanlari()
        {
            foreach (GripType t in System.Enum.GetValues(typeof(GripType)))
            {
                if (t == GripType.None) continue;
                var p = ScriptableObject.CreateInstance<WeaponGripProfile>();
                p.ApplyDefaults(t);
                Assert.AreEqual(t, p.gripType);
                bool elEsyasi = t == GripType.Knife || t == GripType.Grenade;
                Assert.AreEqual(!elEsyasi, p.twoHanded, t + ": iki el");
                Assert.AreEqual(elEsyasi, p.IsHandItem, t + ": el eşyası");
                if (!elEsyasi)
                {
                    Assert.AreNotEqual(p.ready.euler, p.aim.euler, t + ": hazır ve nişan pozu aynı");
                    Assert.AreNotEqual(p.run.euler, p.sprint.euler, t + ": koşu ve depar pozu aynı");
                    Assert.Greater(p.ready.euler.x, 5f, t + ": hazırda namlu aşağı bakmalı");
                    // tabancada sapma küçüktür (kavrama.js tabanca.hazir: 0,03 rad = 1,7°)
                    Assert.Less(p.ready.euler.y, t == GripType.Pistol ? -1f : -3f, t + ": hazırda namlu sola dönük olmalı (Unity'de sola = eksi)");
                    Assert.AreNotEqual(ReloadStyle.None, p.reloadStyle, t + ": şarjör biçimi");
                    Assert.Less(p.rightElbowHint.y, 0f); Assert.Greater(p.rightElbowHint.x, 0f); Assert.Less(p.leftElbowHint.x, 0f);
                }
                Object.DestroyImmediate(p);
            }
            Assert.AreEqual(HoldType.Pistol, Varsayilan(GripType.Pistol).holdType);
            Assert.AreEqual(ReloadStyle.Shell, Varsayilan(GripType.Shotgun).reloadStyle);
            Assert.AreEqual(ReloadStyle.Belt, Varsayilan(GripType.LMG).reloadStyle);
            Assert.IsFalse(Varsayilan(GripType.SMG).portArms, "Hafif makineli deparda çapraz taşınmaz");
        }

        static WeaponGripProfile Varsayilan(GripType t)
        {
            var p = ScriptableObject.CreateInstance<WeaponGripProfile>();
            p.ApplyDefaults(t);
            return p;
        }

        [Test]
        public void Profil_VarliklarKurulmus()
        {
            foreach (GripType t in System.Enum.GetValues(typeof(GripType)))
            {
                if (t == GripType.None) continue;
                var p = AssetDatabase.LoadAssetAtPath<WeaponGripProfile>(SCGripBuilder.ProfilePath(t));
                Assert.NotNull(p, "Profil yok: " + SCGripBuilder.ProfilePath(t));
                Assert.AreEqual(t, p.gripType);
            }
            foreach (string k in Karakterler)
            {
                var m = AssetDatabase.LoadAssetAtPath<CharacterGripMetrics>(SCGripBuilder.MetricsPath(k));
                Assert.NotNull(m, "Karakter ölçüsü yok: " + k);
                Assert.Greater(m.ArmLength, 0.4f, k + ": kol boyu");
                Assert.Less(m.ArmLength, 0.7f, k + ": kol boyu");
                Assert.Greater(m.shoulderPocket.x, 0.05f, k + ": omuz cebi sağda olmalı");
                Assert.IsTrue(m.HasFront, k + ": gövde ön yüzeyi yok");
            }
        }

        // ---------------------------------------------------------------- şarjör eğrisi
        [Test]
        public void SarjorEgrisi_KutuSarjor()
        {
            var p = Varsayilan(GripType.AssaultRifle);
            WeaponHolder.ReloadCurve(p, 0f, out float a, out float d, out float k, out bool takili, out bool gorunur);
            Assert.AreEqual(0f, a, 1e-4f); Assert.AreEqual(0f, d, 1e-4f); Assert.AreEqual(0f, k, 1e-4f); Assert.IsTrue(takili); Assert.IsTrue(gorunur);
            WeaponHolder.ReloadCurve(p, p.reloadAtPouch, out a, out d, out k, out takili, out gorunur);
            Assert.AreEqual(1f, a, 1e-3f, "Kesede el şarjör tutuşunda"); Assert.AreEqual(1f, d, 1e-3f); Assert.AreEqual(1f, k, 1e-3f, "El kesede");
            Assert.IsFalse(takili, "Kesedeyken şarjör silahta olamaz"); Assert.IsFalse(gorunur, "Kesede eski şarjör yenisiyle değişir");
            WeaponHolder.ReloadCurve(p, 1f, out a, out d, out k, out takili, out gorunur);
            Assert.AreEqual(0f, a, 1e-4f, "Sonunda sol el ön tutamağa dönmeli"); Assert.AreEqual(0f, d, 1e-4f); Assert.AreEqual(0f, k, 1e-4f); Assert.IsTrue(takili); Assert.IsTrue(gorunur);
            // süreklilik: el aniden sıçramaz
            float oa = 0f, od = 0f, ok = 0f;
            for (int i = 0; i <= 200; i++)
            {
                WeaponHolder.ReloadCurve(p, i / 200f, out a, out d, out k, out takili, out gorunur);
                Assert.Less(Mathf.Abs(a - oa), 0.09f, "a sıçradı, t=" + i / 200f); Assert.Less(Mathf.Abs(d - od), 0.09f, "d sıçradı"); Assert.Less(Mathf.Abs(k - ok), 0.09f, "k sıçradı");
                if (!takili) Assert.Greater(a, 0.5f, "Şarjör çıkmışken el şarjörde olmalı, t=" + i / 200f);
                oa = a; od = d; ok = k;
            }
            // Animator şarjör durumundan exitTime 0,9 + kısa geçişle çıkar: sol el o ana kadar ön tutamağa dönmüş olmalı
            foreach (GripType t in new[] { GripType.AssaultRifle, GripType.Sniper, GripType.SMG, GripType.LMG, GripType.Pistol })
            {
                WeaponHolder.ReloadCurve(Varsayilan(t), 0.94f, out a, out d, out k, out takili, out gorunur);
                Assert.AreEqual(0f, a, 1e-3f, t + ": durum biterken sol el hâlâ şarjörde"); Assert.IsTrue(takili, t + ": durum biterken şarjör takılı değil");
            }
        }

        [Test]
        public void SarjorEgrisi_Fisek()
        {
            var p = Varsayilan(GripType.Shotgun);
            int keseyeGidis = 0; bool kesede = false;
            for (int i = 0; i <= 400; i++)
            {
                WeaponHolder.ReloadCurve(p, i / 400f, out float a, out float d, out float k, out bool takili, out bool gorunur);
                Assert.That(a, Is.InRange(0f, 1f)); Assert.That(d, Is.InRange(0f, 1f)); Assert.That(k, Is.InRange(0f, 1f));
                Assert.IsTrue(takili, "Pompalıda şarjör çıkmaz");
                if (k > 0.9f && !kesede) { kesede = true; keseyeGidis++; }
                if (k < 0.2f) kesede = false;
            }
            Assert.AreEqual(4, keseyeGidis, "Dört fişek tek tek sürülmeli");
            // Animator durumdan exitTime 0,9'da çıkar: sol el o ana kadar kundağa dönmüş olmalı (yoksa tek karede atlar)
            WeaponHolder.ReloadCurve(p, 0.9f, out float sa, out float sd, out float sk, out _, out _);
            Assert.AreEqual(0f, sa, 1e-4f, "Durum biterken sol el hâlâ fişek yuvasında"); Assert.AreEqual(0f, sd, 1e-4f); Assert.AreEqual(0f, sk, 1e-4f);
        }

        // ---------------------------------------------------------------- el erişimi
        [Test]
        public void ElErisimi_KundakBoyuncaKaydirma()
        {
            Vector3 omuz = new Vector3(0.1f, 1.4f, 0f), geri = Vector3.back;
            // erişim içinde: kaydırma yok
            Assert.AreEqual(0f, WeaponHolder.SlideToReach(omuz + new Vector3(0f, 0f, 0.4f), geri, omuz, 0.5f, 0.3f), 1e-5f);
            // eksen üzerinde 0,7 m ileride, kol 0,5 m: 0,2 m geri kayar; sınır varsa sınır kadar
            Assert.AreEqual(0.2f, WeaponHolder.SlideToReach(omuz + new Vector3(0f, 0f, 0.7f), geri, omuz, 0.5f, 0.3f), 1e-4f);
            Assert.AreEqual(0.1f, WeaponHolder.SlideToReach(omuz + new Vector3(0f, 0f, 0.7f), geri, omuz, 0.5f, 0.1f), 1e-5f);
            // yandan: kaydırılmış nokta tam erişim uzaklığında kalır
            Vector3 p = omuz + new Vector3(0.3f, -0.1f, 0.6f);
            float s = WeaponHolder.SlideToReach(p, geri, omuz, 0.5f, 1f);
            Assert.Greater(s, 0f);
            Assert.AreEqual(0.5f, (p + geri * s - omuz).magnitude, 1e-4f);
            // eksen omuzdan uzaklaştırıyorsa kaydırma yok
            Assert.AreEqual(0f, WeaponHolder.SlideToReach(omuz + new Vector3(0f, 0f, 0.7f), Vector3.forward, omuz, 0.5f, 0.3f), 1e-5f);
            // eksen omzun 0,6 m yanından geçiyor (hiç erişilemez): omuza en yakın noktaya kadar
            Assert.AreEqual(0.4f, WeaponHolder.SlideToReach(omuz + new Vector3(0.6f, 0f, 0.4f), geri, omuz, 0.5f, 1f), 1e-4f);
        }

        // ---------------------------------------------------------------- gövde ön yüzeyi
        [Test]
        public void OnYuzey_IkiDogrusalAradeger()
        {
            var m = ScriptableObject.CreateInstance<CharacterGripMetrics>();
            m.frontX0 = -0.1f; m.frontY0 = 0f; m.frontCell = 0.1f; m.frontCols = 3; m.frontRows = 2;
            m.front = new[] { 0f, 0.1f, 0.2f, 0.2f, 0.3f, -9f };
            Assert.AreEqual(0.05f, m.FrontSurface(-0.05f, 0f), 1e-4f);
            Assert.AreEqual(0.15f, m.FrontSurface(-0.05f, 0.05f), 1e-4f);
            Assert.Less(m.FrontSurface(0.05f, 0.05f), -5f, "Verisi olmayan hücre");
            Assert.Less(m.FrontSurface(0.5f, 0f), -5f, "Izgara dışı");
            Object.DestroyImmediate(m);
        }

        // ---------------------------------------------------------------- silah prefabları
        [TestCaseSource(nameof(Silahlar))]
        public void Silah_ProfilBaglantiVeElHedefleri(string id)
        {
            var v = Veri();
            var s = v.silahlar.First(x => x.ad == id);
            string yol = SCPrefabBuilder.WeaponPrefabPath(id);
            Assert.IsTrue(File.Exists(yol), "Silah prefabı yok: " + yol);
            GameObject root = PrefabUtility.LoadPrefabContents(yol);
            try
            {
                var w = root.GetComponent<WeaponModel>();
                Assert.NotNull(w, "WeaponModel yok");
                Assert.NotNull(w.gripProfile, id + ": tutuş profili (WeaponGripProfile) yok");
                Assert.AreEqual(WeaponGripProfile.FromCode(s.tur), w.gripProfile.gripType, id + ": profil türü");
                Assert.AreEqual(WeaponGripProfile.FromCode(s.tur), w.Grip, id + ": silahın tutuş türü");
                Assert.NotNull(w.grips, id + ": el bağlantıları (WeaponGripSet) yok");
                Assert.NotNull(w.grip, id + ": Kabza noktası yok");
                Assert.NotNull(w.muzzle, id + ": NamluUcu noktası yok");
                Assert.NotNull(w.handTargetRoot, id + ": ElHedefleri yok");
                bool tufek = id != "Bicak" && id != "ElBombasi";
                if (tufek)
                {
                    Assert.Greater(root.transform.InverseTransformPoint(w.muzzle.position).z, 0.05f, id + ": namlu ileride değil");
                    Assert.NotNull(w.sight, id + ": Nisangah noktası yok");
                    Assert.AreEqual(s.dipcikVar, w.stock != null, id + ": Dipcik noktası");
                    Assert.AreEqual(s.tetikVar, w.trigger != null, id + ": Tetik noktası");
                }

                // model, tutuş verisinin hesaplandığı kutuya oturmuş olmalı (eller yüzeye denk gelsin)
                Bounds b = new Bounds(); bool any = false;
                foreach (var r in root.GetComponentsInChildren<Renderer>(true))
                {
                    if (r.name.EndsWith("_LOD1") || r.name.EndsWith("_LOD2")) continue;
                    if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds);
                }
                Assert.IsTrue(any, id + ": görünen model yok");
                Vector3 kmin = new Vector3(s.kutuMin[0], s.kutuMin[1], s.kutuMin[2]), kmax = new Vector3(s.kutuMax[0], s.kutuMax[1], s.kutuMax[2]);
                float pay = Mathf.Max(0.012f, (kmax - kmin).magnitude * 0.03f);
                Assert.Less((root.transform.InverseTransformPoint(b.min) - kmin).magnitude, pay * 2.5f, id + ": model kutusu (alt köşe) veriyle uyuşmuyor");
                Assert.Less((root.transform.InverseTransformPoint(b.max) - kmax).magnitude, pay * 2.5f, id + ": model kutusu (üst köşe) veriyle uyuşmuyor");

                foreach (string k in Karakterler)
                {
                    var e = v.eller.First(x => x.karakter == k && x.silah == id);
                    Transform sag = w.HandTarget(k, WeaponModel.TargetRight);
                    Assert.NotNull(sag, $"{id}: {k} için SagEl hedefi yok");
                    Assert.AreEqual(k, sag.parent.name, $"{id}: {k} hedefi başka karakterin");
                    Assert.Less((root.transform.InverseTransformPoint(sag.position) - new Vector3(e.R.p[0], e.R.p[1], e.R.p[2])).magnitude, 0.0015f, $"{id}/{k}: SagEl konumu veriden farklı");
                    Assert.AreEqual(e.L.gecerli, w.HandTarget(k, WeaponModel.TargetLeft) != null && w.HandTarget(k, WeaponModel.TargetLeft).parent.name == k && e.L.gecerli, $"{id}/{k}: SolEl hedefi");
                    // bilek silahın yakınında: el havada kalmaz
                    Bounds genis = new Bounds((kmin + kmax) * 0.5f, kmax - kmin + Vector3.one * 0.30f);
                    Assert.IsTrue(genis.Contains(root.transform.InverseTransformPoint(sag.position)), $"{id}/{k}: sağ bilek silahtan uzak");
                    var kg = w.grips.Find(k);
                    Assert.NotNull(kg, $"{id}: {k} kavraması yok");
                    Assert.AreEqual(k, kg.character);
                    Assert.IsTrue(kg.right.valid && kg.right.HasFingers, $"{id}/{k}: sağ el parmak pozu yok");
                    if (tufek) Assert.IsTrue(kg.left.valid && kg.left.HasFingers, $"{id}/{k}: sol el parmak pozu yok");
                }
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        [TestCaseSource(nameof(Tufekler))]
        public void Silah_SarjorluysaSarjorNoktasi(string id)
        {
            var s = Veri().silahlar.First(x => x.ad == id);
            var w = AssetDatabase.LoadAssetAtPath<WeaponModel>(SCPrefabBuilder.WeaponPrefabPath(id));
            Assert.NotNull(w, "Silah prefabı yok: " + id);
            Assert.AreEqual(s.sarjorVar, w.magazine != null, id + ": Sarjor noktası");
            if (id == "R870") Assert.NotNull(w.pump, "R870: el kundağı (Pompa) parçası bulunamadı");
        }

        // ---------------------------------------------------------------- karakterler
        /// <summary>
        /// El/parmak dönüşleri "dinlenme pozundan fark" olarak saklanır. Unity'ye aktarılan modelin dinlenme pozu,
        /// verinin hesaplandığı pozla aynı olmalı; değilse parmaklar yanlış yere kıvrılır.
        /// </summary>
        [TestCaseSource(nameof(KarakterListesi))]
        public void Karakter_DinlenmePozuVeriyleAyni(string k)
        {
            var veri = Veri().karakterler.First(x => x.ad == k);
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(SCPaths.ModelPath(k));
            Assert.NotNull(fbx, k + " modeli yok");
            var go = (GameObject)Object.Instantiate(fbx);
            try
            {
                var an = go.GetComponent<Animator>();
                Assert.IsTrue(an != null && an.isHuman, k + ": Humanoid değil");
                Denetle(an, go.transform, HumanBodyBones.RightHand, HandGripPoser.RightFingers, veri.sagElKemik, k + " sağ el");
                Denetle(an, go.transform, HumanBodyBones.LeftHand, HandGripPoser.LeftFingers, veri.solElKemik, k + " sol el");
            }
            finally { Object.DestroyImmediate(go); }
        }

        static IEnumerable<string> KarakterListesi() => SCGripBuilder.Characters;

        static void Denetle(Animator an, Transform root, HumanBodyBones elKemik, HumanBodyBones[] parmaklar, float[] veri, string ad)
        {
            Assert.AreEqual(48, veri.Length, ad + ": veri 16 eklem olmalı");
            Transform el = an.GetBoneTransform(elKemik);
            Assert.NotNull(el, ad + ": el kemiği eşlenmemiş");
            Vector3 P(int i) => new Vector3(veri[i * 3], veri[i * 3 + 1], veri[i * 3 + 2]);
            Vector3 elV = P(0), elU = root.InverseTransformPoint(el.position);
            // karakterler Unity'de tarayıcıdakinden %1 kadar farklı ölçekte: el boyuna göre oranlanır
            Transform ortaUc = an.GetBoneTransform(parmaklar[8]);
            Assert.NotNull(ortaUc, ad + ": orta parmak ucu eşlenmemiş (parmak kemikleri Avatar'da yok)");
            float olcek = (P(9) - elV).magnitude / Mathf.Max(1e-5f, (root.InverseTransformPoint(ortaUc.position) - elU).magnitude);
            Assert.That(olcek, Is.InRange(0.9f, 1.1f), ad + ": el ölçeği beklenenden farklı");
            for (int i = 0; i < parmaklar.Length; i++)
            {
                Transform t = an.GetBoneTransform(parmaklar[i]);
                Assert.NotNull(t, ad + ": " + parmaklar[i] + " eşlenmemiş");
                Vector3 u = (root.InverseTransformPoint(t.position) - elU) * olcek, v = P(i + 1) - elV;
                Assert.Less((u - v).magnitude, 0.004f, $"{ad}: {parmaklar[i]} dinlenme pozu veriden {(u - v).magnitude * 1000f:0.0} mm farklı");
            }
        }

        [TestCaseSource(nameof(KarakterListesi))]
        public void Karakter_TutusBilesenleriVar(string k)
        {
            foreach (string on in new[] { "Oyuncu_", "Karakter_" })
            {
                string yol = SCPrefabBuilder.CharDir + "/" + on + k + ".prefab";
                if (!File.Exists(yol)) continue;
                var p = AssetDatabase.LoadAssetAtPath<GameObject>(yol);
                var h = p.GetComponent<WeaponHolder>();
                Assert.NotNull(h, yol + ": WeaponHolder yok");
                Assert.AreEqual(k, h.characterId, yol + ": karakter kimliği");
                Assert.NotNull(h.metrics, yol + ": karakter ölçüleri atanmamış");
                Assert.AreEqual(k, h.metrics.character);
                Assert.NotNull(p.GetComponentInChildren<HandGripPoser>(true), yol + ": HandGripPoser yok");
                Assert.NotNull(p.GetComponentInChildren<WeaponAnimationEvents>(true), yol + ": WeaponAnimationEvents yok");
                Assert.NotNull(p.GetComponentInChildren<HandIKRig>(true), yol + ": HandIKRig yok");
                var an = p.GetComponentInChildren<Animator>(true);
                Assert.AreSame(an.gameObject, p.GetComponentInChildren<WeaponAnimationEvents>(true).gameObject, yol + ": Animation Event alıcısı Animator ile aynı nesnede olmalı");
            }
        }

        // ---------------------------------------------------------------- animasyon olayları ve katmanlar
        [Test]
        public void AnimasyonOlaylari_SarjorVeElBirakma()
        {
            var sarjor = SCGripBuilder.EventsFor("Reload_Rifle");
            Assert.NotNull(sarjor);
            Assert.AreEqual(WeaponAnimationEvents.MagOut, sarjor[0].functionName);
            Assert.AreEqual(WeaponAnimationEvents.MagIn, sarjor[1].functionName);
            Assert.Less(sarjor[0].time, sarjor[1].time);
            var tirman = SCGripBuilder.EventsFor("Climb_1m");
            Assert.AreEqual(WeaponAnimationEvents.HandsOff, tirman[0].functionName);
            Assert.AreEqual(WeaponAnimationEvents.HandsOn, tirman[1].functionName);
            Assert.IsNull(SCGripBuilder.EventsFor("Idle"), "Bekleme klibinde olay olmamalı");
            // olay adları alıcı bileşende gerçekten var mı
            foreach (string ad in new[] { WeaponAnimationEvents.MagOut, WeaponAnimationEvents.MagIn, WeaponAnimationEvents.HandsOff, WeaponAnimationEvents.HandsOn,
                                          WeaponAnimationEvents.LeftOff, WeaponAnimationEvents.LeftOn, WeaponAnimationEvents.RightOff, WeaponAnimationEvents.RightOn })
                Assert.NotNull(typeof(WeaponAnimationEvents).GetMethod(ad), "WeaponAnimationEvents." + ad + " yok");
        }

        [Test]
        public void Animator_TutusTuruParametresiVar()
        {
            var c = AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(SCAnimatorBuilder.HumanControllerPath);
            Assert.NotNull(c, "SC_Insan denetleyicisi yok");
            Assert.IsTrue(c.parameters.Any(p => p.name == SCAnim.P_GripType && p.type == AnimatorControllerParameterType.Int), "GripType parametresi yok");
            Assert.Greater(c.layers.Length, SCAnim.UpperLayer, "Üst gövde katmanı yok");
            Assert.NotNull(c.layers[SCAnim.UpperLayer].avatarMask, "Üst gövde katmanında Avatar Mask yok");
        }
    }
}
