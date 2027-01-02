using System.Collections.Generic;
using System.IO;
using System.Text;
using SonCephe.Web.Hareket;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace SonCephe.EditorTools.WebHareket
{
    /// <summary>
    /// Web'den aktarılan kliplerden (Art/Web/Klip/*.glb) tek Animator denetleyicisi kurar. Gidiş ağaçları 2 boyutlu (Freeform Cartesian) ve konumları kliplerin gerçek hızıdır;
    /// bütün gidiş ağaçları zamanını "evre" parametresinden alır, bu yüzden bacaklar, silah kolları ve gövdenin yolu aynı adımda kalır. Durum geçişleri HareketAnimator'dadır.
    /// </summary>
    public static class HareketKurulumu
    {
        const string KlipKok = "Assets/SonCephe/Art/Web/Klip/", Surum = "3";
        static readonly string[] Dosyalar = { "ali", "comel", "yat", "zip", "tir", "yuz", "hava", "dans", "olum", "el", "eski_temel", "eski_sosyal", "eski_anim51" };
        static readonly string[] Yon = { "I", "IS", "S", "GS", "G", "GL", "L", "IL" };

        static Dictionary<string, AnimationClip> _k; static AnimatorController _c; static List<string> _eksik;

        [WebKurulum(200, "Web hareketi: Animator")]
        static void Kur(StringBuilder gunluk)
        {
            string ozet = Ozet(); var im = AssetImporter.GetAtPath(HareketAdlari.Denetleyici);
            if (im != null && im.userData == ozet && AssetDatabase.LoadAssetAtPath<AvatarMask>(HareketAdlari.Maske) != null) { gunluk.AppendLine("Web hareketi: klipler değişmemiş, denetleyici olduğu gibi kaldı"); return; }
            _eksik = new List<string>(); _k = Klipler(); _c = Bosalt(HareketAdlari.Denetleyici);
            try
            {
                foreach (var p in HareketAdlari.Parametreler) _c.AddParameter(p, AnimatorControllerParameterType.Float);
                GovdeKatmani(_c.layers[0].stateMachine);
                var maske = UstMaske(); SilahKatmani(Katman("Silah", maske)); EylemKatmani(Katman("Eylem", maske));
            }
            finally { _k = null; }
            if (_eksik.Count > 0) throw new System.InvalidOperationException("Animator için " + _eksik.Count + " klip bulunamadı: " + string.Join(", ", _eksik));
            EditorUtility.SetDirty(_c); AssetDatabase.SaveAssets(); im = AssetImporter.GetAtPath(HareketAdlari.Denetleyici); if (im != null) { im.userData = ozet; EditorUtility.SetDirty(im); AssetDatabase.WriteImportSettingsIfDirty(HareketAdlari.Denetleyici); }
            gunluk.AppendLine("Web hareketi: " + _c.layers.Length + " katman, " + Say(_c) + " durum kuruldu");
        }

        static string Ozet()
        {
            var b = new StringBuilder(Surum); foreach (var f in Dosyalar) b.Append(AssetDatabase.GetAssetDependencyHash(KlipKok + f + ".glb")); foreach (var f in HareketAdlari.SilahAile) b.Append(AssetDatabase.GetAssetDependencyHash(KlipKok + "silah_" + f + ".glb"));
            return "sc:" + Hash128.Compute(b.ToString());
        }

        static int Say(AnimatorController c) { int n = 0; foreach (var l in c.layers) n += l.stateMachine.states.Length; return n; }

        static Dictionary<string, AnimationClip> Klipler()
        {
            var d = new Dictionary<string, AnimationClip>(); var L = new List<string>(Dosyalar); foreach (var f in HareketAdlari.SilahAile) L.Add("silah_" + f);
            foreach (var f in L) foreach (var o in AssetDatabase.LoadAllAssetsAtPath(KlipKok + f + ".glb")) if (o is AnimationClip a) d[f + "|" + a.name] = a;
            return d;
        }

        static AnimationClip Klip(string aile, string ad) { if (_k.TryGetValue(aile + "|" + ad, out var c)) return c; string s = aile + "|" + ad; if (!_eksik.Contains(s)) _eksik.Add(s); return null; }

        /// <summary>Var olan denetleyici silinmez, yerinde boşaltılır: GUID'i ve prefablardaki başvurusu korunur.</summary>
        static AnimatorController Bosalt(string yol)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(yol)); AssetDatabase.Refresh(); var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(yol);
            if (c == null) return AnimatorController.CreateAnimatorControllerAtPath(yol);
            for (int i = c.layers.Length - 1; i >= 0; i--) c.RemoveLayer(i);
            c.parameters = new AnimatorControllerParameter[0];
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(yol)) if (o != null && o != c) Object.DestroyImmediate(o, true);
            c.AddLayer("Base Layer"); return c;
        }

        static AnimatorStateMachine Katman(string ad, AvatarMask maske)
        {
            var m = new AnimatorStateMachine { name = ad, hideFlags = HideFlags.HideInHierarchy }; AssetDatabase.AddObjectToAsset(m, _c);
            _c.AddLayer(new AnimatorControllerLayer { name = ad, stateMachine = m, avatarMask = maske, defaultWeight = 0f, blendingMode = AnimatorLayerBlendingMode.Override }); return m;
        }

        static AnimatorState Durum(AnimatorStateMachine m, string ad, Motion h, string zaman = null, float hiz = 1f)
        {
            // iKOnFeet kapalı: ayağı HareketIK basar, Unity'nin ayak düzeltmesi ikinci kez oynatmasın
            var s = m.AddState(ad); s.motion = h; s.writeDefaultValues = true; s.iKOnFeet = false; s.speed = hiz; if (zaman != null) { s.timeParameterActive = true; s.timeParameter = zaman; } return s;
        }

        static BlendTree Agac(string ad, BlendTreeType tur, string x, string y = null)
        {
            var t = new BlendTree { name = ad, blendType = tur, blendParameter = x, hideFlags = HideFlags.HideInHierarchy, useAutomaticThresholds = false }; if (y != null) t.blendParameterY = y; AssetDatabase.AddObjectToAsset(t, _c); return t;
        }

        static void Ekle(BlendTree t, Motion m, float esik) { if (m != null) t.AddChild(m, esik); }
        static void Ekle(BlendTree t, Motion m, Vector2 yer) { if (m != null) t.AddChild(m, yer); }

        // sekiz yönlü hız halkaları: her klip kendi gerçek hızının noktasında [sağ, ileri] m/sn
        static BlendTree Gidis(string ad, string aile, AnimationClip dur, Halka[] L)
        {
            var t = Agac(ad, BlendTreeType.FreeformCartesian2D, HareketAdlari.Sag, HareketAdlari.Ileri); Ekle(t, dur, Vector2.zero);
            foreach (var h in L)
            {
                string on = h.ad.Substring(h.ad.IndexOf('|') + 1);
                for (int i = 0; i < 8; i++) { if (double.IsNaN(h.hiz[i])) continue; double a = i * System.Math.PI / 4; Ekle(t, Klip(aile, on + "_" + Yon[i]), new Vector2((float)(System.Math.Sin(a) * h.hiz[i]), (float)(System.Math.Cos(a) * h.hiz[i]))); }
            }
            return t;
        }

        static void GovdeKatmani(AnimatorStateMachine m)
        {
            // ayakta ↔ çömelik: ayrı durum değil, "com" payıyla karışan tek ağaç; yana koşunca ya da depara basınca çömelik duruş bozulmaz
            var yer = Agac("Yer", BlendTreeType.Simple1D, HareketAdlari.Com); Ekle(yer, Gidis("Ayakta", "ali", Klip("ali", "Bekle"), HareketVeri.Dik), 0f); Ekle(yer, Gidis("Comelik", "comel", Klip("comel", "ComBekle"), HareketVeri.Com), 1f);
            m.defaultState = Durum(m, HareketAdlari.Yer, yer, HareketAdlari.Evre);

            // sürünme: normal ve hızlı aynı ağaçta; depar yalnız hızı büyütür
            var sur = Gidis("Surun", "yat", Klip("yat", "YatBek"), HareketVeri.Sur); Durum(m, HareketAdlari.Surun, sur, HareketAdlari.Evre);

            foreach (var (ad, ek) in new[] { (HareketAdlari.ZipCokus, "_K"), (HareketAdlari.ZipUcus, "_U") })
            {
                var t = Agac(ad, BlendTreeType.FreeformDirectional2D, HareketAdlari.ZipX, HareketAdlari.ZipY); Ekle(t, Klip("zip", "Dur" + ek), Vector2.zero); Ekle(t, Klip("zip", "Ileri" + ek), Vector2.up); Ekle(t, Klip("zip", "Geri" + ek), Vector2.down); Ekle(t, Klip("zip", "Yan_S" + ek), Vector2.right); Ekle(t, Klip("zip", "Yan_L" + ek), Vector2.left);
                Durum(m, ad, t, ek == "_K" ? HareketAdlari.ZipK : HareketAdlari.ZipT);
            }
            Durum(m, HareketAdlari.Dusme, Klip("zip", "Dusme"));

            var ust = Agac("SuUstu", BlendTreeType.Simple1D, HareketAdlari.YuzGit); foreach (var (k, v) in new[] { ("Yuz_Bekle", 0f), ("Yuz_Yavas", 2.5f), ("Yuz", (float)YuzmeHareketi.Hiz), ("Yuz_Hizli", (float)YuzmeHareketi.Hizli) }) Ekle(ust, Klip("yuz", k), v);
            var alt = Agac("SuAlti", BlendTreeType.FreeformDirectional2D, HareketAdlari.YuzDik, HareketAdlari.YuzGit); Ekle(alt, Klip("yuz", "Dal_Bekle"), Vector2.zero); Ekle(alt, Klip("yuz", "Dal"), new Vector2(0f, (float)YuzmeHareketi.Hiz)); Ekle(alt, Klip("yuz", "Dal_In"), new Vector2(-(float)DalisMotoru.InHiz, 0f)); Ekle(alt, Klip("yuz", "Dal_Cik"), new Vector2((float)DalisMotoru.CikHiz, 0f));
            var yuz = Agac("Yuzme", BlendTreeType.Simple1D, HareketAdlari.YuzDal); Ekle(yuz, ust, 0f); Ekle(yuz, alt, 1f); Durum(m, HareketAdlari.Yuzme, yuz, HareketAdlari.YuzT);

            var dus = Agac("Dusus", BlendTreeType.FreeformCartesian2D, HareketAdlari.HavaX, HareketAdlari.HavaY); foreach (var (k, x, y) in new[] { ("Dusus", 0f, 0f), ("Dusus_Ileri", 0f, 1f), ("Dusus_Dalis", 0f, 2f), ("Dusus_Fren", 0f, -1f), ("Dusus_Sag", 1f, 0f), ("Dusus_Sol", -1f, 0f) }) Ekle(dus, Klip("hava", k), new Vector2(x, y)); Durum(m, HareketAdlari.Dusus, dus);
            var par = Agac("Parasut", BlendTreeType.FreeformCartesian2D, HareketAdlari.HavaX, HareketAdlari.HavaY); foreach (var (k, x, y) in new[] { ("Parasut", 0f, 0f), ("Parasut_Fren", 0f, -1f), ("Parasut_Sag", 1f, 0f), ("Parasut_Sol", -1f, 0f) }) Ekle(par, Klip("hava", k), new Vector2(x, y)); Durum(m, HareketAdlari.Parasut, par);
            Durum(m, HareketAdlari.Merdiven, Klip("tir", "Merdiven"), HareketAdlari.MerT);

            var yar = Agac("Yarali", BlendTreeType.Simple1D, HareketAdlari.Hiz); Ekle(yar, Klip("el", "Yarali_Bekle"), 0f); Ekle(yar, Klip("el", "Yarali_Surun"), .35f); Durum(m, HareketAdlari.Yarali, yar, HareketAdlari.Evre);
            foreach (var g in HareketAdlari.Zamanli) for (int i = 2; i < g.Length; i++) Durum(m, g[i], Klip(g[1], g[i]), g[0]);
            foreach (var g in HareketAdlari.Serbest) for (int i = 1; i < g.Length; i++) Durum(m, g[i], Klip(g[0], g[i]), null, g[0] == "olum" ? 1.12f : 1f); // aliOlum.js HIZ
        }

        static void SilahKatmani(AnimatorStateMachine m)
        {
            m.defaultState = Durum(m, HareketAdlari.Bos, null);
            for (int s = 0; s < HareketAdlari.SilahAile.Length; s++)
            {
                string a = HareketAdlari.SilahAile[s], f = "silah_" + a; AnimationClip K(string ad) => Klip(f, ad);
                // indirilmiş ↔ nişanda; ikisi de hıza ve çömelmeye göre
                var rahat = Agac(a + "_rahat", BlendTreeType.Simple1D, HareketAdlari.Hiz); Ekle(rahat, K("Bekle"), 0f); Ekle(rahat, K("Yuru"), 1.4f); Ekle(rahat, K("Kos"), (float)YuruyusHareketi.Kosu); Ekle(rahat, K("Depar"), (float)YuruyusHareketi.HizliKosu);
                var com = Agac(a + "_com", BlendTreeType.Simple1D, HareketAdlari.Com); Ekle(com, rahat, 0f); Ekle(com, K("Comel"), 1f);
                var nis = Agac(a + "_nisan", BlendTreeType.Simple1D, HareketAdlari.Hiz); Ekle(nis, K("Nisan"), 0f); Ekle(nis, K("NisanYuru"), (float)YuruyusHareketi.Nisan);
                var t = Agac(a, BlendTreeType.Simple1D, HareketAdlari.Nisan); Ekle(t, com, 0f); Ekle(t, nis, 1f); Durum(m, a, t, HareketAdlari.Evre);
                var y = Agac(a + "_yer", BlendTreeType.Simple1D, HareketAdlari.Hiz); Ekle(y, K("Yat"), 0f); Ekle(y, K("Surun"), 1f); Durum(m, a + HareketAdlari.SilahYat, y, HareketAdlari.Evre);
                foreach (var i in HareketAdlari.SilahIs) { if (a == "fuze" && i == "Incele" && !_k.ContainsKey(f + "|Incele")) continue; Durum(m, a + "_" + i, K(i), HareketAdlari.SilT); }
            }
        }

        static void EylemKatmani(AnimatorStateMachine m)
        {
            m.defaultState = Durum(m, HareketAdlari.Bos, null);
            foreach (var g in HareketAdlari.Eylemler) for (int i = 1; i < g.Length; i++) Durum(m, g[i], Klip(g[0], g[i]), HareketAdlari.EylemT);
        }

        // omurga, baş ve kollar; kök, bacaklar ve Unity'nin IK hedefleri gövde katmanında kalır
        static AvatarMask UstMaske()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(HareketAdlari.Maske)); AssetDatabase.Refresh(); var k = AssetDatabase.LoadAssetAtPath<AvatarMask>(HareketAdlari.Maske); if (k == null) { k = new AvatarMask(); AssetDatabase.CreateAsset(k, HareketAdlari.Maske); }
            for (int i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++) { var b = (AvatarMaskBodyPart)i; k.SetHumanoidBodyPartActive(b, b == AvatarMaskBodyPart.Body || b == AvatarMaskBodyPart.Head || b == AvatarMaskBodyPart.LeftArm || b == AvatarMaskBodyPart.RightArm || b == AvatarMaskBodyPart.LeftFingers || b == AvatarMaskBodyPart.RightFingers); }
            EditorUtility.SetDirty(k); return k;
        }

        [WebDenetim]
        static void Denetle(List<string> s)
        {
            var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(HareketAdlari.Denetleyici); if (c == null) { s.Add(HareketAdlari.Denetleyici + ": denetleyici yok (HareketKurulumu.Kur çalışmadı)"); return; }
            if (c.layers.Length != 3) s.Add(HareketAdlari.Denetleyici + ": 3 katman beklenir, " + c.layers.Length + " var"); var par = new HashSet<string>(); foreach (var p in c.parameters) par.Add(p.name); foreach (var p in HareketAdlari.Parametreler) if (!par.Contains(p)) s.Add(HareketAdlari.Denetleyici + " → parametre " + p + ": yok");
            foreach (var l in c.layers) foreach (var d in l.stateMachine.states) { if (d.state.name != HareketAdlari.Bos) Bak(d.state.motion, l.name + "/" + d.state.name, s); if (d.state.iKOnFeet) s.Add(l.name + "/" + d.state.name + ": Foot IK açık (HareketIK ile çakışır)"); }
            foreach (var h in new[] { HareketVeri.Dik, HareketVeri.Com, HareketVeri.Sur }) foreach (var k in h) for (int i = 0; i < 8; i++) if (!double.IsNaN(k.hiz[i]) && !(k.hiz[i] > .3 && k.sure[i] > .2)) s.Add("HareketVeri.cs → " + k.ad + "_" + Yon[i] + ": hız ya da süre geçersiz (is_hareket.mjs yeniden çalıştırılmalı)");
        }

        static void Bak(Motion m, string yol, List<string> s)
        {
            if (m == null) { s.Add(HareketAdlari.Denetleyici + " → " + yol + ": klip yok"); return; }
            if (m is BlendTree t) { if (t.children.Length < 2) s.Add(HareketAdlari.Denetleyici + " → " + yol + "/" + t.name + ": ağaçta " + t.children.Length + " klip var"); foreach (var k in t.children) Bak(k.motion, yol + "/" + t.name, s); }
            else if (m is AnimationClip a && !a.humanMotion) s.Add(HareketAdlari.Denetleyici + " → " + yol + "/" + a.name + ": klip Humanoid değil (Avatar kurulamamış)");
        }
    }
}
