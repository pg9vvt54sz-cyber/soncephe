using System.Collections.Generic;
using System.IO;
using System.Linq;
using SonCephe.EditorTools;
using UnityEditor;
using UnityEngine;

namespace AliCharacter.EditorTools
{
    /// <summary>Silah tanımları ve prefabları. El yerleri projedeki ölçülmüş tutuş verisinden (tutus_unity.json) gelir; silah modelleri ve malzemeleri olduğu gibi kullanılır.</summary>
    public static class AliWeaponBuilder
    {
        public static readonly string[] All = { "AKM", "M416", "M16", "KSR29", "R870", "M60", "VZ61", "M1911", "Bicak", "ElBombasi" };
        [System.Serializable] class Part { public string nesne; public string[] malzemeler; } [System.Serializable] class Mod { public string ad; public Part[] parcalar; } [System.Serializable] class Table { public Mod[] modeller; }
        static Table s_Table;

        struct Spec { public WeaponClass Kind; public float Rpm, Damage, Range, Hip, Up, Reload, Empty, Ads; public int Mag, Reserve, Pellets; public bool Auto, Shell, Scope; public AliScopeType Start; }
        static Spec For(string n)
        {
            switch (n)
            {
                case "AKM": return new Spec { Kind = WeaponClass.Rifle, Auto = true, Rpm = 600, Damage = 47, Range = 400, Hip = 2.8f, Ads = .4f, Up = .95f, Mag = 30, Reserve = 120, Reload = 2.4f, Empty = 3.2f, Scope = true };
                case "M416": return new Spec { Kind = WeaponClass.Rifle, Auto = true, Rpm = 700, Damage = 40, Range = 450, Hip = 2.4f, Ads = .3f, Up = .7f, Mag = 30, Reserve = 120, Reload = 2.1f, Empty = 2.9f, Scope = true, Start = AliScopeType.RedDot };
                case "M16": return new Spec { Kind = WeaponClass.Rifle, Auto = true, Rpm = 800, Damage = 41, Range = 480, Hip = 2.5f, Ads = .28f, Up = .75f, Mag = 30, Reserve = 90, Reload = 2.2f, Empty = 3f, Scope = true, Start = AliScopeType.X3 };
                case "KSR29": return new Spec { Kind = WeaponClass.Sniper, Rpm = 45, Damage = 95, Range = 900, Hip = 5f, Ads = .04f, Up = 3.2f, Mag = 5, Reserve = 25, Reload = 3f, Empty = 3.9f, Scope = true, Start = AliScopeType.X6 };
                case "R870": return new Spec { Kind = WeaponClass.Shotgun, Rpm = 65, Damage = 21, Range = 60, Hip = 4f, Ads = 2.6f, Up = 2.8f, Mag = 6, Reserve = 30, Reload = .72f, Empty = .72f, Shell = true, Pellets = 9 };
                case "M60": return new Spec { Kind = WeaponClass.LMG, Auto = true, Rpm = 550, Damage = 45, Range = 500, Hip = 4f, Ads = .6f, Up = .8f, Mag = 100, Reserve = 100, Reload = 5f, Empty = 5.8f, Scope = true };
                case "VZ61": return new Spec { Kind = WeaponClass.SMG, Auto = true, Rpm = 840, Damage = 26, Range = 160, Hip = 2.2f, Ads = .7f, Up = .5f, Mag = 20, Reserve = 120, Reload = 1.9f, Empty = 2.5f, Scope = true };
                case "M1911": return new Spec { Kind = WeaponClass.Pistol, Rpm = 380, Damage = 35, Range = 90, Hip = 2f, Ads = .6f, Up = 1.4f, Mag = 7, Reserve = 35, Reload = 1.7f, Empty = 2.2f };
                case "Bicak": return new Spec { Kind = WeaponClass.Melee, Rpm = 80, Damage = 60 };
                default: return new Spec { Kind = WeaponClass.Throwable, Rpm = 40, Damage = 180 };
            }
        }

        static Vector3 V(float[] a) => a != null && a.Length >= 3 ? new Vector3(a[0], a[1], a[2]) : Vector3.zero;
        static Quaternion Q(float[] a, int i = 0) => a != null && a.Length >= i + 4 ? new Quaternion(a[i], a[i + 1], a[i + 2], a[i + 3]).normalized : Quaternion.identity;
        static Quaternion[] Qs(float[] a) { if (a == null || a.Length < 4) return new Quaternion[0]; var r = new Quaternion[a.Length / 4]; for (int i = 0; i < r.Length; i++) r[i] = Q(a, i * 4); return r; }
        static AliHandGrip Grip(SCGripBuilder.ElKaydi e) => e == null || !e.gecerli ? new AliHandGrip { rotation = Quaternion.identity, fingers = new Quaternion[0], indexOff = new Quaternion[0] } : new AliHandGrip { valid = true, wrist = V(e.p), rotation = Q(e.r), fingers = Qs(e.x), indexOff = Qs(e.d) };

        public static AliWeaponDefinition Def(string n) => AssetDatabase.LoadAssetAtPath<AliWeaponDefinition>(AliEd.WeaponDefs + "/" + n + ".asset");

        public static void Run(List<string> log)
        {
            var data = SCGripBuilder.Load(true); if (data == null) { log.Add("SİLAH VERİSİ YOK: tutus_unity.json"); return; } string tp = "Assets/SonCephe/Data/Tutus/silah_modelleri.json"; s_Table = File.Exists(tp) ? JsonUtility.FromJson<Table>(File.ReadAllText(tp)) : new Table { modeller = new Mod[0] }; int ok = 0;
            foreach (string n in All)
            {
                var s = data.silahlar.FirstOrDefault(x => x.ad == n); if (s == null) { log.Add("SİLAH VERİSİ YOK: " + n); continue; } var e = data.eller.FirstOrDefault(x => x.silah == n && x.karakter == "Erkek"); string path = AliEd.WeaponDefs + "/" + n + ".asset"; bool fresh = !File.Exists(path); var d = AliEd.LoadOrCreate<AliWeaponDefinition>(path); var k = For(n);
                if (fresh) { d.displayName = string.IsNullOrEmpty(s.gorunenAd) ? n : s.gorunenAd; d.weaponClass = k.Kind; d.automatic = k.Auto; d.roundsPerMinute = k.Rpm; d.damage = k.Damage; d.range = k.Range; d.hipSpread = k.Hip; d.aimSpread = k.Ads; d.recoilUp = k.Up; d.recoilSide = k.Up * .35f; d.magazine = Mathf.Max(1, k.Mag); d.startReserve = k.Reserve; d.reloadTime = k.Reload; d.reloadEmptyTime = k.Empty; d.perShell = k.Shell; d.pellets = Mathf.Max(1, k.Pellets); d.canMountScope = k.Scope; d.scope = k.Start; d.stow = k.Kind == WeaponClass.Pistol || k.Kind == WeaponClass.Melee ? AliStowSlot.Hip : k.Kind == WeaponClass.Throwable ? AliStowSlot.Hidden : AliStowSlot.Back; if (k.Kind == WeaponClass.Melee) d.stowOffset = new Vector3(-0.38f, 0f, 0f); }      // sonradan elle yapılan ayar korunur
                Sounds(n, d); d.right = Grip(e?.R); d.left = Grip(e?.L); d.magazineHand = Grip(e?.M); if (!d.right.valid) d.right = Default(n);
                Vector3 c = (V(s.kutuMin) + V(s.kutuMax)) * 0.5f; if (fresh && d.stow == AliStowSlot.Back) d.stowOffset = new Vector3(0f, -c.y, -c.z); d.prefab = Build(n, s, d, log); EditorUtility.SetDirty(d); if (d.prefab != null) ok++;
            }
            log.Add($"Silahlar: {ok}/{All.Length} tanım ve prefab.");
        }

        static void Sounds(string n, AliWeaponDefinition d)
        {
            d.cycleSound = AliSound.None; switch (n)
            {
                case "AKM": d.fireSound = AliSound.Shot_AKM; d.reloadSound = AliSound.Reload_Rifle; break; case "M416": d.fireSound = AliSound.Shot_M416; d.reloadSound = AliSound.Reload_Rifle; break; case "M16": d.fireSound = AliSound.Shot_M16; d.reloadSound = AliSound.Reload_Rifle; break;
                case "KSR29": d.fireSound = AliSound.Shot_Sniper; d.reloadSound = AliSound.Reload_Sniper; d.cycleSound = AliSound.Bolt; break; case "R870": d.fireSound = AliSound.Shot_Shotgun; d.reloadSound = AliSound.Reload_Shell; d.cycleSound = AliSound.Pump; break; case "M60": d.fireSound = AliSound.Shot_LMG; d.reloadSound = AliSound.Reload_LMG; break;
                case "VZ61": d.fireSound = AliSound.Shot_SMG; d.reloadSound = AliSound.Reload_Rifle; break; case "M1911": d.fireSound = AliSound.Shot_Pistol; d.reloadSound = AliSound.Reload_Pistol; break; default: d.fireSound = d.reloadSound = AliSound.None; break;
            }
        }

        /// <summary>Bıçak ve bombanın ölçülmüş tutuşu yok; M1911'in sağ el tutuşu taban alınır (yaklaşık).</summary>
        static AliHandGrip Default(string n) { var g = Grip(SCGripBuilder.Load().eller.FirstOrDefault(x => x.silah == "M1911" && x.karakter == "Erkek")?.R); g.wrist = n == "Bicak" ? new Vector3(0.03f, -0.03f, -0.09f) : new Vector3(0.05f, 0f, -0.08f); g.indexOff = new Quaternion[0]; return g; }

        static GameObject Build(string n, SCGripBuilder.SilahVeri s, AliWeaponDefinition d, List<string> log)
        {
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(SCPaths.ModelPath(n)); if (fbx == null) { log.Add("SİLAH MODELİ YOK: " + n); return null; } var root = new GameObject(n); var model = (GameObject)PrefabUtility.InstantiatePrefab(fbx, root.transform); model.name = "Model"; model.transform.localPosition = Vector3.zero; var mod = s_Table.modeller.FirstOrDefault(x => x.ad == n); var rs = model.GetComponentsInChildren<Renderer>(true);
            foreach (var r in rs) { var p = mod?.parcalar.FirstOrDefault(x => x.nesne == r.name); var mats = new Material[Mathf.Max(1, r.sharedMaterials.Length)]; for (int i = 0; i < mats.Length; i++) mats[i] = SCMaterialBuilder.GetOrCreate(p != null && p.malzemeler != null && i < p.malzemeler.Length ? p.malzemeler[i] : n) ?? SCMaterialBuilder.GetOrCreate(n); r.sharedMaterials = mats; }
            Vector3 lo = V(s.kutuMin), hi = V(s.kutuMax); bool any = false; Bounds b = default; foreach (var r in rs) { if (r.name.EndsWith("_LOD1") || r.name.EndsWith("_LOD2")) continue; if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds); }
            if (any && b.size.z > 1e-5f) { float k = (hi.z - lo.z) / b.size.z; model.transform.localScale *= k; model.transform.localPosition = new Vector3((lo.x + hi.x) * 0.5f - b.center.x * k, lo.y - b.min.y * k, (lo.z + hi.z) * 0.5f - b.center.z * k); } else log.Add("SİLAH AĞI YOK: " + n);
            var w = root.AddComponent<AliWeapon>(); w.definition = d; w.muzzle = AliEd.Child(root.transform, "Muzzle", V(s.namlu)); w.sight = AliEd.Child(root.transform, "Sight", new Vector3(0f, s.nisangahY, Mathf.Lerp(lo.z, hi.z, 0.42f))); w.bodyRenderers = rs;
            if (d.magazineHand.valid && s.sarjorVar)
            {
                w.magazine = AliEd.Child(root.transform, "MagazineInHand"); var src = rs.FirstOrDefault(r => r.name.Contains("Sarjor") && !r.name.Contains("LOD1") && !r.name.Contains("LOD2")); var smf = src != null ? src.GetComponent<MeshFilter>() : null;
                if (smf != null) { var g = new GameObject("Magazine"); g.transform.SetParent(w.magazine, false); g.transform.SetPositionAndRotation(src.transform.position, src.transform.rotation); g.transform.localScale = src.transform.lossyScale; g.AddComponent<MeshFilter>().sharedMesh = smf.sharedMesh; g.AddComponent<MeshRenderer>().sharedMaterials = src.sharedMaterials; w.gunMagazine = src; }
                else { Vector3 a = V(s.sarjorMin), z = V(s.sarjorMax); Vector3 size = z - a; size = new Vector3(Mathf.Clamp(size.x, .015f, .05f), Mathf.Clamp(size.y, .05f, .2f), Mathf.Clamp(size.z, .02f, .09f)); AliEd.Prim(PrimitiveType.Cube, w.magazine, "Magazine", (a + z) * 0.5f, size, AliEd.Mat("Gunmetal", new Color(.09f, .09f, .1f), .6f, .45f), false); }
            }
            if (w.magazine != null) w.magazine.gameObject.SetActive(false);
            if (d.canMountScope) Scopes(w, s.nisangahY, Mathf.Lerp(lo.z, hi.z, 0.42f)); return AliEd.Save(root, AliEd.WeaponPrefabs + "/" + n + ".prefab");
        }

        /// <summary>Basit, özgün dürbün gövdeleri; seçilen takılınca görünür.</summary>
        static void Scopes(AliWeapon w, float y, float z)
        {
            var body = AliEd.Mat("Gunmetal", new Color(.09f, .09f, .1f), .6f, .45f); var glass = AliEd.Mat("ScopeGlass", new Color(.25f, .5f, .6f, .28f), 0f, .95f, true); var root = AliEd.Child(w.transform, "Scopes", new Vector3(0f, y, z)); w.scopeModels = new GameObject[8];
            for (int i = 1; i < 8; i++)
            {
                var g = AliEd.Child(root, ((AliScopeType)i).ToString()); float h = w.scopeRaise; AliEd.Prim(PrimitiveType.Cube, g, "Mount", new Vector3(0f, h * .25f, 0f), new Vector3(.022f, h * .6f, .05f), body, false);
                if (i <= 2) { foreach (float x in new[] { -1f, 1f }) AliEd.Prim(PrimitiveType.Cube, g, "Side", new Vector3(x * .021f, h, 0f), new Vector3(.004f, .042f, .04f), body, false); AliEd.Prim(PrimitiveType.Cube, g, "Top", new Vector3(0f, h + .021f, 0f), new Vector3(.046f, .004f, .04f), body, false); AliEd.Prim(PrimitiveType.Cube, g, "Glass", new Vector3(0f, h, 0f), new Vector3(.038f, .038f, .002f), glass, false); }
                else { float len = .06f + i * .018f, r = .032f + i * .0015f; var q = Quaternion.Euler(90f, 0f, 0f); AliEd.Prim(PrimitiveType.Cylinder, g, "Tube", new Vector3(0f, h, 0f), new Vector3(r, len, r), body, false, q); AliEd.Prim(PrimitiveType.Cylinder, g, "Front", new Vector3(0f, h, len * .9f), new Vector3(r * 1.35f, len * .22f, r * 1.35f), body, false, q); AliEd.Prim(PrimitiveType.Cylinder, g, "Lens", new Vector3(0f, h, len * 1.13f), new Vector3(r * 1.2f, .001f, r * 1.2f), glass, false, q); }
                g.gameObject.SetActive(false); w.scopeModels[i] = g.gameObject;
            }
        }
    }
}
