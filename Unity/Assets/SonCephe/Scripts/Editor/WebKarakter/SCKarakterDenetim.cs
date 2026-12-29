using System.Collections.Generic;
using System.IO;
using System.Linq;
using SonCephe.Web.Karakter;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>Paket öncesi: katalogdaki her kaydın dosyası yerinde mi, kıyafetlerin kemikleri gövdede var mı, dokular ve malzemeler doğru mu.</summary>
    public static class SCKarakterDenetim
    {
        const string KOK = "Assets/SonCephe/Art/Web/";

        [WebDenetim]
        public static void Denetle(List<string> sorunlar)
        {
            var a = AssetDatabase.LoadAssetAtPath<TextAsset>(KOK + "Veri/kiyafet.json"); var b = AssetDatabase.LoadAssetAtPath<TextAsset>(KOK + "Veri/aski.json");
            if (a == null || b == null) { sorunlar.Add(KOK + "Veri: kiyafet.json ya da aski.json yok (node is_karakter.mjs)"); return; }
            var K = new KarakterKatalog(a.text, b.text);

            // ---- dosyalar
            var model = new HashSet<string>(); var doku = new HashSet<string>();
            void Ekle(string kim, string ad)
            {
                bool m = File.Exists(KOK + ad + ".glb"), d = File.Exists(KOK + ad + ".png") || File.Exists(KOK + ad + ".jpg");
                if (!m && !d) sorunlar.Add($"{KOK}{ad} → {kim}: dosya yok"); else (m ? model : doku).Add(ad);
            }
            foreach (var e in K.esyalar) foreach (var d in e.dosya) Ekle($"katalog {e.kat}.{e.id}", d);
            foreach (var k in K.kisiler.Keys)
            {
                Ekle("karakter", "Karakter/" + k); Ekle("çanta askısı", "Aksesuar/aski_" + k); Ekle("Çanakkale üniforması", "Kostum/asker55_" + k); Ekle("kamuflaj", "Kostum/kamo1_" + k); Ekle("kamuflaj", "Kostum/kamo2_" + k);
                foreach (var c in K.kostumler.Keys.Append("")) if (K.AskiOlcu(k, c) == null) sorunlar.Add($"{KOK}Veri/aski.json → {k}|{c}: askı ölçüsü yok");
                foreach (var t in K.takmalar) if (!t.Value.kar.ContainsKey(k)) sorunlar.Add($"{KOK}Veri/kiyafet.json → takma {t.Key}: {k} için yer yok");
            }
            foreach (var x in new[] { "Karakter/Kopek", "Kostum/doktor_Elif", "Aksesuar/doktor_kep", "Aksesuar/doktor_band", "Aksesuar/bere", "Aksesuar/canta_aski", "Aksesuar/kask", "Aksesuar/parasut", "Aksesuar/firavun_isik" }) Ekle("sabit", x);
            foreach (var e in K.eldivenler.Values) Ekle("eldiven " + e.id, "KarakterDoku/" + e.doku);
            foreach (var p in K.parasutler.Values) Ekle("paraşüt " + p.id, "KarakterDoku/" + p.doku);
            foreach (var c in K.cantaRenk.Values) Ekle("çanta rengi", "KarakterDoku/" + c);

            // ---- modeller: ağ, malzeme, iskelet
            var kemik = new Dictionary<string, HashSet<string>>();
            foreach (var k in K.kisiler.Keys)
            {
                string yol = KOK + "Karakter/" + k + ".glb"; var g = AssetDatabase.LoadAssetAtPath<GameObject>(yol); if (g == null) { if (File.Exists(yol)) sorunlar.Add(yol + ": içe aktarılmamış"); continue; }
                var an = g.GetComponent<Animator>(); if (an == null || an.avatar == null || !an.avatar.isValid || !an.avatar.isHuman) sorunlar.Add(yol + " → Animator: geçerli insan avatarı yok");
                kemik[k] = new HashSet<string>(g.GetComponentsInChildren<SkinnedMeshRenderer>(true).SelectMany(r => r.bones).Where(t => t != null).Select(t => t.name));
                foreach (var y in new[] { "Kafa", "Sirt", "Bel", "Kilif", "SagEl", "SolEl" }) if (!g.GetComponentsInChildren<Transform>(true).Any(t => t.name == "Yuva_" + y)) sorunlar.Add(yol + " → Yuva_" + y + ": yok");
            }
            foreach (var ad in model)
            {
                string yol = KOK + ad + ".glb"; var g = AssetDatabase.LoadAssetAtPath<GameObject>(yol); if (g == null) { sorunlar.Add(yol + ": içe aktarılmamış"); continue; }
                foreach (var r in g.GetComponentsInChildren<Renderer>(true))
                {
                    if (r.sharedMaterials.Length == 0 || r.sharedMaterials.Any(m => m == null || m.shader == null || m.shader.name == "Hidden/InternalErrorShader")) sorunlar.Add($"{yol} → {r.name}: malzemesi yok ya da gölgelendiricisi bozuk");
                    var s = r as SkinnedMeshRenderer; if (s != null && s.sharedMesh == null) sorunlar.Add($"{yol} → {r.name}: ağ yok");
                    if (s == null || !ad.StartsWith("Kostum/")) continue;
                    string kar = ad.Substring(ad.LastIndexOf('_') + 1); if (!kemik.TryGetValue(kar, out var B)) continue;
                    foreach (var t in s.bones) if (t == null || !B.Contains(t.name)) { sorunlar.Add($"{yol} → {r.name}: {kar} gövdesinde olmayan kemik {(t == null ? "(boş)" : t.name)}"); break; }
                }
            }
            var aski = AssetDatabase.LoadAssetAtPath<GameObject>(KOK + "Aksesuar/canta_aski.glb"); var ag = aski == null ? null : aski.GetComponentInChildren<KarakterAg>(true);
            if (aski != null && (ag == null || ag.lod == null || ag.lod.Length == 0 || ag.lod.Any(m => m == null || !m.isReadable))) sorunlar.Add(KOK + "Aksesuar/canta_aski.glb → RP_aski: köşeleri okunamıyor (ayı çantasının kolçağı bükülemez)");
        }
    }
}
