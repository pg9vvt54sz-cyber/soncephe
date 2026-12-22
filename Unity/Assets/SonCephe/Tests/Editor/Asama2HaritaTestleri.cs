using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using SonCephe.EditorTools;
using SonCephe.Map;
using UnityEditor;
using UnityEngine;
using static SonCephe.Map.SCJson;

namespace SonCephe.Tests
{
    /// <summary>
    /// Aşama 2 harita doğrulaması. Veri testleri kurulumdan önce de çalışır; "Kurulum" testleri
    /// "Son Cephe/Harita/Haritayı Kur" sonrasında anlamlıdır (kurulmamışsa atlanır).
    /// Window > General > Test Runner > EditMode > Run All.
    /// </summary>
    public class Asama2HaritaTestleri
    {
        const string Duzen = SCMapBuilder.ArtMap + "/Duzen/_harita_duzeni.json";

        static Dictionary<string, object> Json(string p) => O(Parse(File.ReadAllText(p)));

        static string ModelFile(string kind, string asset)
        {
            switch (kind)
            {
                case "bina": return $"{SCMapBuilder.ArtMap}/Binalar/{asset}.fbx";
                case "prop": return $"{SCMapBuilder.ArtMap}/Proplar/{asset}.fbx";
                case "tripo": return $"{SCMapBuilder.ArtMap}/Tripo/{asset}/{asset}.fbx";
                case "zip": return SCPrefabBuilder.PropPrefabPath(asset);
            }
            return null;
        }

        [Test]
        public void Duzen_YerlesimlerinModelleriVar()
        {
            var lay = Json(Duzen);
            var missing = new HashSet<string>();
            int n = 0;
            foreach (var o in L(Get(lay, "yerlesimler")))
            {
                var p = O(o);
                string f = ModelFile(S(Get(p, "kind")), S(Get(p, "asset")));
                if (f == null || !File.Exists(f)) missing.Add(S(Get(p, "kind")) + "/" + S(Get(p, "asset")));
                n++;
            }
            Assert.Greater(n, 1000, "Yerleşim sayısı beklenenden az");
            Assert.IsEmpty(missing, "Modeli olmayan yerleşimler: " + string.Join(", ", missing));
        }

        [Test]
        public void Duzen_YerlesimlerHaritaIcindeVeHucreDogru()
        {
            var lay = Json(Duzen);
            float size = F(Get(lay, "harita_m")); int cell = I(Get(lay, "hucre_m"));
            foreach (var o in L(Get(lay, "yerlesimler")))
            {
                var p = O(o);
                float x = F(Get(p, "x")), y = F(Get(p, "y"));
                Assert.That(x >= 0 && x <= size && y >= 0 && y <= size, $"{S(Get(p, "asset"))} harita dışında: {x},{y}");
                if (Mathf.Abs(x / cell - Mathf.Round(x / cell)) * cell < 0.5f || Mathf.Abs(y / cell - Mathf.Round(y / cell)) * cell < 0.5f) continue; // hücre sınırı
                var c = L(Get(p, "cell"));
                Assert.AreEqual(Mathf.Clamp((int)(x / cell), 0, (int)(size / cell) - 1), I(c[0]), "hücre x");
                Assert.AreEqual(Mathf.Clamp((int)(y / cell), 0, (int)(size / cell) - 1), I(c[1]), "hücre y");
            }
        }

        [Test]
        public void Arazi_YukseklikVeSplatBoyutlari()
        {
            var lay = Json(Duzen);
            var ar = O(Get(lay, "arazi"));
            int res = I(Get(ar, "cozunurluk"));
            var raw = new FileInfo(SCMapBuilder.ArtMap + "/Duzen/" + S(Get(ar, "yukseklik_raw")));
            Assert.AreEqual(res * res * 2, raw.Length, "RAW boyutu çözünürlükle uyuşmuyor");
            var tex = new Texture2D(2, 2);
            Assert.IsTrue(tex.LoadImage(File.ReadAllBytes(SCMapBuilder.ArtMap + "/Duzen/" + S(Get(ar, "splat")))));
            Assert.AreEqual(tex.width, tex.height);
            Object.DestroyImmediate(tex);
        }

        [Test]
        public void Malzemeler_DokuKayitlariVar()
        {
            var reg = Json(SCMapBuilder.ArtMap + "/Textures/_map_materials.json");
            var defs = Json(SCMapBuilder.ArtMap + "/_malzemeler.json");
            foreach (var kv in defs)
            {
                var t = Get(O(kv.Value), "tex");
                if (t == null) continue;
                Assert.IsTrue(reg.ContainsKey(S(t)), $"{kv.Key}: doku kaydı yok ({S(t)})");
                var e = O(reg[S(t)]);
                Assert.IsTrue(File.Exists(SCMapBuilder.ArtMap + "/Textures/" + S(Get(e, "baseColor"))), $"{kv.Key}: renk dokusu dosyası yok");
            }
        }

        [Test]
        public void Binalar_KapiVeYagmaVerisi()
        {
            var bin = Json(SCMapBuilder.ArtMap + "/Binalar/_binalar.json");
            Assert.GreaterOrEqual(bin.Count, 10);
            foreach (var kv in bin)
            {
                var d = O(kv.Value);
                bool acikYapi = S(Get(d, "cat")) == "otopark" || S(Get(d, "cat")) == "kule";   // kapısız açık yapılar
                if (!acikYapi) Assert.Greater(L(Get(d, "doors")).Count, 0, kv.Key + ": kapı yok");
                if (S(Get(d, "cat")) != "otopark") Assert.Greater(L(Get(d, "loot")).Count, 0, kv.Key + ": yağma noktası yok");
                var walk = O(Get(d, "walk"));
                if (walk != null) Assert.IsEmpty(L(Get(walk, "bad_rooms")), kv.Key + ": ulaşılamayan oda var");
            }
        }

        // ---- kurulum sonrası
        static void RequireBuilt()
        {
            if (!File.Exists(SCMapBuilder.MasterScene)) Assert.Ignore("Harita henüz kurulmadı (Son Cephe/Harita/Haritayı Kur).");
        }

        [Test]
        public void Kurulum_BinaPrefablariLodVeColliderli()
        {
            RequireBuilt();
            var bin = Json(SCMapBuilder.ArtMap + "/Binalar/_binalar.json");
            foreach (var name in bin.Keys)
            {
                var pf = AssetDatabase.LoadAssetAtPath<GameObject>(SCMapBuilder.PrefabPath("bina", name));
                Assert.IsNotNull(pf, name + " prefabı yok");
                var lg = pf.GetComponent<LODGroup>();
                Assert.IsNotNull(lg, name + ": LODGroup yok");
                Assert.GreaterOrEqual(lg.lodCount, 2, name + ": LOD seviyesi az");
                Assert.IsNotNull(pf.GetComponentInChildren<MeshCollider>(true), name + ": collider yok");
                Assert.AreEqual(L(Get(O(bin[name]), "doors")).Count, pf.GetComponentsInChildren<MapDoor>(true).Length, name + ": kapı bileşeni sayısı");
                Assert.AreEqual(L(Get(O(bin[name]), "loot")).Count, pf.GetComponentsInChildren<MapLootPoint>(true).Length, name + ": yağma noktası sayısı");
                foreach (var r in pf.GetComponentsInChildren<Renderer>(true))
                    foreach (var m in r.sharedMaterials)
                    {
                        Assert.IsNotNull(m, $"{name}/{r.name}: boş malzeme");
                        Assert.AreNotEqual("Hidden/InternalErrorShader", m.shader.name, $"{name}/{r.name}: shader hatası");
                    }
            }
        }

        [Test]
        public void Kurulum_HucreSahneleriVeAkisliYukleme()
        {
            RequireBuilt();
            var cells = Directory.GetFiles(SCMapBuilder.CellSceneDir, "*.unity");
            Assert.Greater(cells.Length, 20, "Hücre sahnesi az");
            var inBuild = new HashSet<string>(EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path));
            Assert.IsTrue(inBuild.Contains(SCMapBuilder.MasterScene), "Ana harita sahnesi derleme listesinde değil");
            foreach (var c in cells) Assert.IsTrue(inBuild.Contains(c.Replace('\\', '/')), Path.GetFileName(c) + " derleme listesinde değil");
            var info = AssetDatabase.LoadAssetAtPath<MapInfoAsset>(SCMapBuilder.DataDir + "/HaritaBilgisi.asset");
            Assert.IsNotNull(info);
            Assert.Greater(info.zones.Count, 0);
            Assert.Greater(info.botPatrol.Count, 0);
            Assert.Greater(info.zombieZones.Count, 0);
            Assert.IsNotNull(info.mapTexture, "Mini harita dokusu yok");
        }

        [Test]
        public void Kurulum_AraziAgaclariVar()
        {
            RequireBuilt();
            var td = AssetDatabase.LoadAssetAtPath<TerrainData>(SCMapBuilder.DataDir + "/Harita_Arazi.asset");
            Assert.IsNotNull(td);
            Assert.AreEqual(4, td.terrainLayers.Length);
            Assert.Greater(td.treeInstanceCount, 1000);
            Assert.Greater(td.treePrototypes.Length, 3);
        }
    }
}
