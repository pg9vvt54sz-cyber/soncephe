using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace AliCharacter.EditorTools
{
    /// <summary>Ali.prefab ve oyunda kullanılan küçük prefablar (mermi izi, isabet, bomba, kubbe, kamera).</summary>
    public static class AliPrefabBuilder
    {
        static string P(string n) => AliEd.Prefabs + "/" + n + ".prefab";
        public static Material AliMaterial()
        {
            var m = AliEd.Mat("Ali", Color.white, 0f, 0.32f, false, false, true); if (m == null) return null; m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(AliEd.Materials + "/T_Ali_BaseColor.jpg")); var n = AssetDatabase.LoadAssetAtPath<Texture2D>(AliEd.Materials + "/T_Ali_Normal.jpg"); m.SetTexture("_BumpMap", n); if (n != null) m.EnableKeyword("_NORMALMAP"); m.enableInstancing = false; EditorUtility.SetDirty(m); return m;
        }

        static GameObject Tracer() { var g = new GameObject("Tracer"); var l = g.AddComponent<LineRenderer>(); l.positionCount = 2; l.startWidth = 0.008f; l.endWidth = 0.028f; l.sharedMaterial = AliEd.Mat("Tracer", new Color(1f, .86f, .5f), 0, 0, false, true); l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; l.receiveShadows = false; g.AddComponent<AliTracer>(); return AliEd.Save(g, P("Tracer")); }
        static ParticleSystem Burst(GameObject g, Material m, int count, float life, float speed, float size, Color c, float gravity, float angle)
        {
            var ps = g.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); var a = ps.main; a.duration = 0.5f; a.loop = false; a.playOnAwake = true; a.startLifetime = new ParticleSystem.MinMaxCurve(life * .6f, life); a.startSpeed = new ParticleSystem.MinMaxCurve(speed * .4f, speed); a.startSize = new ParticleSystem.MinMaxCurve(size * .5f, size); a.startColor = c; a.gravityModifier = gravity; a.simulationSpace = ParticleSystemSimulationSpace.World; a.maxParticles = count * 3; var e = ps.emission; e.rateOverTime = 0f; e.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) }); var s = ps.shape; s.shapeType = ParticleSystemShapeType.Cone; s.angle = angle; s.radius = 0.01f; var z = ps.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f)); var r = g.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return ps;
        }
        static GameObject Impact() { var g = new GameObject("Impact"); Burst(g, AliEd.Mat("Spark", new Color(.75f, .68f, .55f), 0, 0, false, true), 10, .4f, 3.5f, .035f, Color.white, 1.4f, 38f); g.AddComponent<AliPooled>().life = 0.7f; return AliEd.Save(g, P("Impact")); }
        static GameObject Blast() { var g = new GameObject("Blast"); g.transform.rotation = Quaternion.Euler(-90f, 0f, 0f); Burst(g, AliEd.Mat("Blast", new Color(1f, .55f, .18f), 0, 0, false, true), 40, .7f, 9f, .55f, Color.white, .5f, 80f); g.AddComponent<AliPooled>().life = 1.4f; return AliEd.Save(g, P("Blast")); }
        static GameObject Grenade()
        {
            var g = new GameObject("GrenadeThrown"); var d = AliWeaponBuilder.Def("ElBombasi"); if (d != null && d.prefab != null) { var v = (GameObject)PrefabUtility.InstantiatePrefab(d.prefab, g.transform); Object.DestroyImmediate(v.GetComponent<AliWeapon>()); } var c = g.AddComponent<SphereCollider>(); c.radius = 0.045f; c.sharedMaterial = Bounce(); var b = g.AddComponent<Rigidbody>(); b.mass = 0.4f; b.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic; b.interpolation = RigidbodyInterpolation.Interpolate; g.AddComponent<AliThrowable>(); return AliEd.Save(g, P("GrenadeThrown"));
        }
        static PhysicsMaterial Bounce() { string p = AliEd.Materials + "/Bounce.physicMaterial"; var m = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(p); if (m == null) { m = new PhysicsMaterial(); AssetDatabase.CreateAsset(m, p); } m.bounciness = .35f; m.dynamicFriction = .6f; m.staticFriction = .6f; return m; }

        static GameObject Canopy()
        {
            const int N = 24; const float Span = 7f, Chord = 2.6f, High = 6.2f; var v = new List<Vector3>(); var t = new List<int>(); Vector3 At(int i, float z, float y) { float a = Mathf.Lerp(-62f, 62f, i / (float)N) * Mathf.Deg2Rad, r = Span * .5f / Mathf.Sin(62f * Mathf.Deg2Rad); return new Vector3(Mathf.Sin(a) * r, High - r * .5f + Mathf.Cos(a) * r * .75f + y - r * .25f, z); }
            for (int i = 0; i <= N; i++) { float bulge = i % 3 == 0 ? 0f : .1f; v.Add(At(i, Chord * .5f, bulge)); v.Add(At(i, 0f, .16f + bulge)); v.Add(At(i, -Chord * .5f, bulge * .5f)); v.Add(At(i, Chord * .5f, -.22f)); v.Add(At(i, 0f, -.16f)); v.Add(At(i, -Chord * .5f, -.02f)); }
            for (int i = 0; i < N; i++) for (int r = 0; r < 2; r++) for (int k = 0; k < 2; k++) { int a = i * 6 + r * 3 + k, b = a + 1, c = a + 6, d = b + 6; if (r == 0) t.AddRange(new[] { a, b, c, b, d, c }); else t.AddRange(new[] { a, c, b, b, c, d }); }
            string mp = AliEd.Models("Canopy.asset"); var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(mp); if (mesh == null) { mesh = new Mesh(); AssetDatabase.CreateAsset(mesh, mp); } mesh.Clear(); mesh.SetVertices(v); mesh.SetTriangles(t, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds(); EditorUtility.SetDirty(mesh);
            var g = new GameObject("Canopy"); var dome = AliEd.Child(g.transform, "Dome"); dome.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh; dome.gameObject.AddComponent<MeshRenderer>().sharedMaterial = AliEd.Mat("Canopy", new Color(.86f, .42f, .14f), 0f, .15f, false, false, true); var can = g.AddComponent<AliCanopy>(); can.dome = dome; var lines = new List<LineRenderer>(); var tops = new List<Transform>(); var lm = AliEd.Mat("Cord", new Color(.85f, .85f, .8f), 0, 0, false, true);
            for (int i = 0; i < 12; i++) { int col = (i / 2) * 2 + 1; int idx = i % 2 == 0 ? col : N - col; tops.Add(AliEd.Child(dome, "LineTop" + i, At(idx, i % 4 < 2 ? Chord * .4f : -Chord * .4f, -.2f))); var l = AliEd.Child(g.transform, "Line" + i).gameObject.AddComponent<LineRenderer>(); l.positionCount = 2; l.startWidth = l.endWidth = .012f; l.sharedMaterial = lm; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; lines.Add(l); } can.lines = lines.ToArray(); can.lineTops = tops.ToArray(); return AliEd.Save(g, P("Canopy"));
        }

        public static GameObject Camera() { var g = new GameObject("AliCamera") { tag = "MainCamera" }; var c = g.AddComponent<Camera>(); c.nearClipPlane = 0.08f; c.farClipPlane = 1500f; c.fieldOfView = 62f; g.AddComponent<AudioListener>(); g.AddComponent<AliCamera>(); g.AddComponent<AliUnderwaterFx>(); return AliEd.Save(g, AliEd.CameraPrefab); }

        /// <summary>Uzak ağlar: Ali_LOD.fbx içindeki LOD1 ve LOD2, ana iskeletin aynı adlı kemiklerine bağlanır (ikinci iskelet kurulmaz).</summary>
        static void Lods(GameObject m, Material mat, List<string> log)
        {
            var near = m.GetComponentInChildren<SkinnedMeshRenderer>(true); var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(AliEd.Lod); if (near == null || fbx == null) { log.Add("LOD YOK: " + AliEd.Lod); return; }
            var bones = new Dictionary<string, Transform>(); foreach (var t in m.GetComponentsInChildren<Transform>(true)) bones[t.name] = t; var far = new List<Renderer>();
            foreach (string n in new[] { "Ali_LOD1", "Ali_LOD2" })
            {
                SkinnedMeshRenderer src = null; foreach (var r in fbx.GetComponentsInChildren<SkinnedMeshRenderer>(true)) if (r.name == n) src = r; if (src == null) { log.Add("LOD AĞI YOK: " + n); return; }
                var b = new Transform[src.bones.Length]; for (int i = 0; i < b.Length; i++) if (src.bones[i] == null || !bones.TryGetValue(src.bones[i].name, out b[i])) { log.Add("LOD KEMİĞİ YOK: " + n + " " + i); return; }
                var go = new GameObject(n); go.transform.SetParent(near.transform.parent, false); go.transform.localPosition = near.transform.localPosition; go.transform.localRotation = near.transform.localRotation; go.transform.localScale = near.transform.localScale;
                var s = go.AddComponent<SkinnedMeshRenderer>(); s.sharedMesh = src.sharedMesh; s.bones = b; s.rootBone = near.rootBone; s.localBounds = near.localBounds; s.sharedMaterial = mat; s.updateWhenOffscreen = false; s.quality = n == "Ali_LOD2" ? SkinQuality.Bone2 : SkinQuality.Bone4; if (n == "Ali_LOD2") s.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; far.Add(s);
            }
            var g = m.AddComponent<LODGroup>(); g.fadeMode = LODFadeMode.None; g.SetLODs(new[] { new LOD(.28f, new Renderer[] { near }), new LOD(.09f, new[] { far[0] }), new LOD(.008f, new[] { far[1] }) }); g.RecalculateBounds(); log.Add("LOD: 3 kademe (yakın, orta, uzak).");
        }

        /// <summary>Yalnız model + malzeme (Ali ve eğitim alanındaki arkadaş ortak kullanır).</summary>
        public static GameObject Model(Transform parent, List<string> log)
        {
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(AliEd.Model); if (fbx == null) { log.Add("MODEL YOK: " + AliEd.Model); return null; } var m = (GameObject)PrefabUtility.InstantiatePrefab(fbx, parent); m.name = "Model"; m.transform.localPosition = Vector3.zero; m.transform.localRotation = Quaternion.identity; var mat = AliMaterial(); foreach (var r in m.GetComponentsInChildren<Renderer>(true)) { var a = new Material[Mathf.Max(1, r.sharedMaterials.Length)]; for (int i = 0; i < a.Length; i++) a[i] = mat; r.sharedMaterials = a; if (r is SkinnedMeshRenderer s) { s.updateWhenOffscreen = false; s.localBounds = new Bounds(s.localBounds.center, s.localBounds.size * 1.6f); } } Lods(m, mat, log);
            var an = m.GetComponent<Animator>(); if (an == null) an = m.AddComponent<Animator>(); an.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<AnimatorController>(AliEd.Controller); an.applyRootMotion = false; an.updateMode = AnimatorUpdateMode.Normal; an.cullingMode = AnimatorCullingMode.CullUpdateTransforms; if (an.avatar == null || !an.avatar.isValid) log.Add("AVATAR GEÇERSİZ: Ali modeli"); return m;
        }

        public static GameObject Run(List<string> log)
        {
            GameObject tracer = Tracer(), impact = Impact(), blast = Blast(), grenade = Grenade(), canopy = Canopy(); Camera(); var root = new GameObject("Ali") { tag = "Player" }; var body = root.AddComponent<CharacterController>(); body.height = 1.78f; body.radius = .28f; body.center = new Vector3(0f, .9f, 0f); body.skinWidth = .03f; body.minMoveDistance = 0f; var input = root.AddComponent<AliInputHub>(); var c = root.AddComponent<AliCharacterController>();
            root.AddComponent<AliStance>(); root.AddComponent<AliMotor>(); root.AddComponent<AliParkour>(); root.AddComponent<AliLadderClimb>(); root.AddComponent<AliLean>(); root.AddComponent<AliAnimatorDriver>(); root.AddComponent<AliSwim>(); root.AddComponent<AliParachute>().canopyPrefab = canopy; root.AddComponent<AliVehicleOccupant>(); root.AddComponent<AliInteractor>(); root.AddComponent<AliAudio>().bank = AssetDatabase.LoadAssetAtPath<AliAudioBank>(AliEd.AudioBank); var health = root.AddComponent<AliHealth>(); var w = root.AddComponent<AliWeaponController>();
            var m = Model(root.transform, log); if (m == null) { Object.DestroyImmediate(root); return null; } c.input = input; c.model = m.transform; c.animator = m.GetComponent<Animator>(); c.tuning = AssetDatabase.LoadAssetAtPath<AliTuning>(AliEd.Tuning); c.animator.cullingMode = AnimatorCullingMode.AlwaysAnimate; m.AddComponent<AliFootIK>(); AliRigBuilder.Build(m, log); int layer = LayerMask.NameToLayer(AliLayers.Character); AliLayers.SetRecursive(root, layer); health.ragdoll = AliRigBuilder.Ragdoll(m, log);
            w.startWeapons = new[] { AliWeaponBuilder.Def("M416"), AliWeaponBuilder.Def("M1911"), AliWeaponBuilder.Def("Bicak") }; w.startGrenade = AliWeaponBuilder.Def("ElBombasi"); w.tracerPrefab = tracer; w.impactPrefab = impact; w.grenadePrefab = grenade; w.blastPrefab = blast; var flash = AliEd.Child(root.transform, "MuzzleFlash"); w.muzzleFlash = Burst(flash.gameObject, AliEd.Mat("Flash", new Color(1f, .8f, .4f), 0, 0, false, true), 5, .06f, 4f, .09f, Color.white, 0f, 14f); var fm = w.muzzleFlash.main; fm.playOnAwake = false;
            var p = AliEd.Save(root, AliEd.AliPrefab); log.Add("Prefab: Ali (denetleyici, IK, silahlar, ragdoll), kamera, mermi izi, isabet, bomba, patlama, paraşüt."); return p;
        }
    }
}
