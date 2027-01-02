using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SonCephe.Web.Oyun;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Yeni oyunun üç sahnesi: Web_Acilis (UygulamaAkisi), Web_Lobi ve Web_Mac (MacSahnesi). İçerik çalışırken Addressables'tan gelir; sahnelerde yalnız kökler, kamera ve ışık durur.
    /// Kurulum her seferinde baştan üretir. Bir şey eksikse açık nedenle durur.
    /// </summary>
    public static class OyunSahneKurulumu
    {
        const string LobiPrefab = "Assets/SonCephe/Prefabs/Web/WebLobi.prefab"; static readonly Color Koyu = new Color(.031f, .039f, .047f);

        [WebKurulum(950, "Oyun sahneleri")]
        static void Kur(StringBuilder gunluk)
        {
            var S = SCOyunAyar.Sahneler;
            Sahne(S[0], () => { Kamera("AcilisKamerasi", Koyu); new GameObject("Uygulama").AddComponent<UygulamaAkisi>(); });
            Sahne(S[1], () =>
            {   // 3B lobi, garaj ve önizlemeler: LobiKurulumu'nun (sıra 800) prefabı
                var k = Kamera("LobiKamerasi", Koyu); var p = AssetDatabase.LoadAssetAtPath<GameObject>(LobiPrefab); if (p == null) throw new InvalidOperationException("lobi prefabı yok: " + LobiPrefab); var l = (GameObject)PrefabUtility.InstantiatePrefab(p); l.GetComponent<Web.Arayuz.Sahneler.LobiSahnesi>().kamera = k; SCSahneKayit.OrnekleriIsaretle(l);
            });
            Sahne(S[2], () => { var m = new GameObject("Mac").AddComponent<MacSahnesi>(); var k = Kamera("OyunKamerasi", Koyu); k.transform.SetParent(m.transform, false); m.kamera = k; });
            Listele(); foreach (var y in S) if (!File.Exists(y)) throw new InvalidOperationException("sahne diske yazılamadı: " + y);
            gunluk.AppendLine("Oyun sahneleri: " + string.Join(", ", S.Select(Path.GetFileNameWithoutExtension)) + (SCOyunAyar.YeniAkis ? " (paket bunlarla açılır)" : " (paket eski Lobi ile açılır)"));
        }

        static void Sahne(string yol, Action kur)
        {
            var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); RenderSettings.skybox = null; RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(.35f, .36f, .38f); RenderSettings.fog = false;
            kur(); SCSahneKayit.Kaydet(s, yol);
        }
        static Camera Kamera(string ad, Color zemin)
        {
            var o = new GameObject(ad) { tag = "MainCamera" }; var k = o.AddComponent<Camera>(); k.clearFlags = CameraClearFlags.SolidColor; k.backgroundColor = zemin; k.nearClipPlane = .05f; k.fieldOfView = 58f; o.AddComponent<AudioListener>(); return k;
        }

        /// <summary>Derleme listesi SCOyunAyar.YeniAkis'e göre: açıkken yalnız yeni sahneler (açılış ilk); kapalıyken eski sahneler başta, yeniler sonda. Dosyası olmayan kayıt girmez.</summary>
        public static void Listele()
        {
            var yeni = SCOyunAyar.Sahneler; var L = new List<string>(); if (SCOyunAyar.YeniAkis) L.AddRange(yeni);
            else { L.Add(SCPhase6Integration.LobbyScene); L.Add(SCPaths.TestScene); foreach (var s in EditorBuildSettings.scenes) if (s.enabled && !L.Contains(s.path) && !yeni.Contains(s.path)) L.Add(s.path); L.AddRange(yeni); }
            EditorBuildSettings.scenes = L.Where(File.Exists).Select(y => new EditorBuildSettingsScene(y, true)).ToArray();
        }
        /// <summary>Paketin açılacağı sahne.</summary>
        public static string IlkSahne => SCOyunAyar.YeniAkis ? SCOyunAyar.Sahneler[0] : SCPhase6Integration.LobbyScene;
        public static bool Eksik => SCOyunAyar.Sahneler.Any(y => !File.Exists(y));

        [WebDenetim]
        static void Denetle(List<string> sorunlar)
        {
            var S = SCOyunAyar.Sahneler; foreach (var y in S) if (!EditorBuildSettings.scenes.Any(s => s.enabled && s.path == y)) sorunlar.Add("ProjectSettings/EditorBuildSettings.asset → " + y + ": derleme listesinde yok");
            Ac(S[0], sorunlar, () => { Tek<UygulamaAkisi>(S[0], sorunlar); }); Ac(S[1], sorunlar, () => { var l = Tek<Web.Arayuz.Sahneler.LobiSahnesi>(S[1], sorunlar); if (l != null && l.kamera == null) sorunlar.Add(S[1] + " → " + l.name + ": kamera bağlı değil"); }); Ac(S[2], sorunlar, () => { var m = Tek<MacSahnesi>(S[2], sorunlar); if (m != null && m.kamera == null) sorunlar.Add(S[2] + " → " + m.name + ": kamera bağlı değil"); });
            Adresler(sorunlar);
        }
        static void Ac(string yol, List<string> sorunlar, Action bak)
        {
            if (!File.Exists(yol)) { sorunlar.Add(yol + ": sahne üretilmemiş"); return; } var s = EditorSceneManager.OpenScene(yol, OpenSceneMode.Single); int dinleyen = 0, kamera = 0;
            foreach (var k in s.GetRootGameObjects()) foreach (var t in k.GetComponentsInChildren<Transform>(true))
                {
                    int n = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject); if (n > 0) sorunlar.Add(yol + " → " + t.name + ": " + n + " eksik betik"); if (t.GetComponent<AudioListener>() != null) dinleyen++; if (t.GetComponent<Camera>() != null) kamera++;
                    foreach (var c in t.GetComponents<MonoBehaviour>()) if (c != null) BosBasvuru(yol, c, sorunlar);
                }
            if (kamera != 1) sorunlar.Add(yol + ": " + kamera + " kamera var, 1 olmalı"); if (dinleyen != 1) sorunlar.Add(yol + ": " + dinleyen + " ses dinleyicisi var, 1 olmalı"); bak();
        }
        // silinmiş varlığa kalan başvuru: kimliği dolu, nesnesi yok
        static void BosBasvuru(string yol, MonoBehaviour c, List<string> sorunlar) { var so = new SerializedObject(c); var p = so.GetIterator(); while (p.NextVisible(true)) if (p.propertyType == SerializedPropertyType.ObjectReference && p.objectReferenceValue == null && p.objectReferenceInstanceIDValue != 0) sorunlar.Add(yol + " → " + c.name + "." + p.propertyPath + ": başvuru kopuk"); }
        static T Tek<T>(string yol, List<string> sorunlar) where T : Component { var l = UnityEngine.Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None); if (l.Length != 1) sorunlar.Add(yol + ": " + typeof(T).Name + " sayısı " + l.Length + ", 1 olmalı"); return l.Length > 0 ? l[0] : null; }

        /// <summary>Akışın her maçta istediği içerik adresleri. Haritalar, araçlar ve silahlar kendi denetimlerinde ayrıca sayılır.</summary>
        static readonly string[] Gerekli =
        {
            "Veri/harita_katalog", "Veri/harita_canakkale", "Harita/mini_canakkale", "Harita/kart_canakkale", "Veri/kiyafet", "Veri/aski", "Veri/silahlar", "Veri/esyalar", "Veri/esya_yer", "Veri/tutus", "Veri/desenler", "Veri/desen_sinir", "Veri/sesler", "Veri/araclar", "Veri/surus",
            "Veri/bekleme", "Veri/goz_silahi", "Veri/efekt_atlas", "Veri/harita_kapi", "Ucus/Bekleme", "Performans/Varyantlar", "Malzeme/Surus_Parca", "Malzeme/Surus_Iz", "Malzeme/Kalkan", "Malzeme/Zafer_Bayrak", "Aksesuar/zafer_bayragi", "Malzeme/Lobi_Golge", "Malzeme/Surus_Nisan"
        };
        static void Adresler(List<string> sorunlar)
        {
            var a = AddressableAssetSettingsDefaultObject.Settings; if (a == null) { sorunlar.Add("Assets/AddressableAssetsData: Addressables ayarı yok"); return; } var var_ = new HashSet<string>(StringComparer.Ordinal);
            foreach (var g in a.groups) if (g != null) foreach (var e in g.entries) var_.Add(e.address); foreach (var y in Gerekli) if (!var_.Contains(y)) sorunlar.Add("Addressables: gerekli adres yok: " + y);
        }
    }
}
