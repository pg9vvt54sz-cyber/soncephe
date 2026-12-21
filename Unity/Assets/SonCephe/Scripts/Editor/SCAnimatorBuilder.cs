using System.Collections.Generic;
using System.IO;
using SonCephe.Character;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Animator kontrolcülerini koddan kurar:
    /// - SC_Insan: Erkek, Aşkım ve Terörist (Humanoid retarget). Temel katman: ayakta/çömelme/yatma blend tree'leri,
    ///   zıplama, serbest düşüş, paraşüt, araç koltukları, ölüm. Üst gövde katmanı (kollar): silah tutuşları, nişan,
    ///   şarjör değiştirme, silah değiştirme, bıçak, bomba, hasar.
    /// - SC_Zombi: zombi yürüyüşü/ölümü + retarget edilmiş koşu ve saldırı.
    /// - SC_Kopek: bekleme, yürüme, koşma, oturma, havlama, etrafa bakma.
    /// Blend tree konumları kliplerin gerçek hızıdır (AnimationClip.averageSpeed) → ayak kayması olmaz.
    /// </summary>
    public static class SCAnimatorBuilder
    {
        public const string HumanControllerPath = SCPaths.Animation + "/SC_Insan.controller";
        public const string ZombieControllerPath = SCPaths.Animation + "/SC_Zombi.controller";
        public const string DogControllerPath = SCPaths.Animation + "/SC_Kopek.controller";
        public const string UpperMaskPath = SCPaths.Animation + "/SC_UstGovde.mask";

        /// <summary>Ölçülen hız (m/sn) yedekleri: averageSpeed okunamazsa kullanılır (Erkek, gerçek boy).</summary>
        static readonly Dictionary<string, Vector3> FallbackSpeed = new Dictionary<string, Vector3>
        {
            { "Walk_F", new Vector3(0, 0, 0.965f) }, { "Walk_L", new Vector3(-0.652f, 0, 0) }, { "Crouch_Walk_F", new Vector3(0, 0, 0.625f) },
            { "Crouch_Walk_L", new Vector3(-0.433f, 0, 0) }, { "Prone_Crawl_F", new Vector3(0, 0, 0.289f) }, { "Run_F", new Vector3(0, 0, 4.2f) },
            { "Zombie_Walk", new Vector3(0, 0, 0.6f) },
        };

        public struct Result
        {
            public float standMax, crouchMax, proneMax;
            public List<string> missing;
        }

        public static Dictionary<string, AnimationClip> LoadClips(string modelPath)
        {
            var d = new Dictionary<string, AnimationClip>();
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(modelPath))
                if (o is AnimationClip c && !c.name.StartsWith("__preview__"))
                    d[SCImportPostprocessor.CleanName(c.name)] = c;
            return d;
        }

        static Vector3 Speed(Dictionary<string, AnimationClip> clips, string name)
        {
            if (clips.TryGetValue(name, out var c))
            {
                Vector3 v = c.averageSpeed;
                if (v.sqrMagnitude > 1e-4f) return v;
            }
            return FallbackSpeed.TryGetValue(name, out var f) ? f : Vector3.zero;
        }

        static AnimatorController NewController(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(path) != null) AssetDatabase.DeleteAsset(path);
            return AnimatorController.CreateAnimatorControllerAtPath(path);
        }

        static void P(AnimatorController c, string name, AnimatorControllerParameterType t, float def = 0f)
        {
            c.AddParameter(name, t);
            if (def == 0f) return;
            var ps = c.parameters;
            for (int i = 0; i < ps.Length; i++)
                if (ps[i].name == name)
                {
                    if (t == AnimatorControllerParameterType.Float) ps[i].defaultFloat = def;
                    else if (t == AnimatorControllerParameterType.Int) ps[i].defaultInt = (int)def;
                    else if (t == AnimatorControllerParameterType.Bool) ps[i].defaultBool = def > 0f;
                }
            c.parameters = ps;
        }

        static AnimatorStateTransition T(AnimatorState from, AnimatorState to, float dur, bool exit = false, float exitTime = 0.9f)
        {
            var t = from.AddTransition(to);
            t.duration = dur;
            t.hasExitTime = exit;
            t.exitTime = exitTime;
            t.hasFixedDuration = true;
            return t;
        }

        static AnimatorStateTransition Any(AnimatorStateMachine sm, AnimatorState to, float dur, bool self = false)
        {
            var t = sm.AddAnyStateTransition(to);
            t.duration = dur;
            t.hasExitTime = false;
            t.canTransitionToSelf = self;
            t.hasFixedDuration = true;
            return t;
        }

        static AnimatorState S(AnimatorStateMachine sm, string name, Motion m, Vector2 pos, string tag = null)
        {
            var s = sm.AddState(name, new Vector3(pos.x, pos.y, 0f));
            s.motion = m;
            s.writeDefaultValues = true;
            if (tag != null) s.tag = tag;
            return s;
        }

        static AnimationClip C(Dictionary<string, AnimationClip> clips, string name, List<string> missing)
        {
            if (clips.TryGetValue(name, out var c)) return c;
            if (!missing.Contains(name)) missing.Add(name);
            return null;
        }

        static void AddChild(BlendTree tree, Motion m, Vector2 pos, float timeScale = 1f, bool mirror = false)
        {
            if (m == null) return;
            tree.AddChild(m, pos);
            var ch = tree.children;
            ch[ch.Length - 1].timeScale = timeScale;
            ch[ch.Length - 1].mirror = mirror;
            tree.children = ch;
        }

        static BlendTree Tree(AnimatorController c, string name, BlendTreeType type, string px, string py = null)
        {
            var t = new BlendTree { name = name, blendType = type, blendParameter = px, useAutomaticThresholds = false, hideFlags = HideFlags.HideInHierarchy };
            if (py != null) t.blendParameterY = py;
            AssetDatabase.AddObjectToAsset(t, c);
            return t;
        }

        public static AvatarMask UpperMask()
        {
            var mask = AssetDatabase.LoadAssetAtPath<AvatarMask>(UpperMaskPath);
            if (mask == null)
            {
                Directory.CreateDirectory(SCPaths.Animation);
                mask = new AvatarMask { name = "SC_UstGovde" };
                AssetDatabase.CreateAsset(mask, UpperMaskPath);
            }
            for (int i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++)
            {
                var part = (AvatarMaskBodyPart)i;
                bool on = part == AvatarMaskBodyPart.LeftArm || part == AvatarMaskBodyPart.RightArm ||
                          part == AvatarMaskBodyPart.LeftFingers || part == AvatarMaskBodyPart.RightFingers ||
                          part == AvatarMaskBodyPart.LeftHandIK || part == AvatarMaskBodyPart.RightHandIK;
                mask.SetHumanoidBodyPartActive(part, on);
            }
            EditorUtility.SetDirty(mask);
            return mask;
        }

        // ================================================================== İNSAN
        public static Result BuildHuman()
        {
            var res = new Result { missing = new List<string>() };
            var clips = LoadClips(SCPaths.ModelPath("Erkek"));
            var miss = res.missing;
            var c = NewController(HumanControllerPath);

            P(c, SCAnim.P_MoveX, AnimatorControllerParameterType.Float);
            P(c, SCAnim.P_MoveZ, AnimatorControllerParameterType.Float);
            P(c, SCAnim.P_Speed, AnimatorControllerParameterType.Float);
            P(c, SCAnim.P_LocoMul, AnimatorControllerParameterType.Float, 1f);
            P(c, SCAnim.P_Stance, AnimatorControllerParameterType.Int);
            P(c, SCAnim.P_Grounded, AnimatorControllerParameterType.Bool, 1f);
            P(c, SCAnim.P_VertSpeed, AnimatorControllerParameterType.Float);
            P(c, SCAnim.P_Mode, AnimatorControllerParameterType.Int);
            P(c, SCAnim.P_Seat, AnimatorControllerParameterType.Int);
            P(c, SCAnim.P_WeaponType, AnimatorControllerParameterType.Int);
            P(c, SCAnim.P_Aim, AnimatorControllerParameterType.Bool);
            P(c, SCAnim.P_Sprint, AnimatorControllerParameterType.Bool);
            P(c, SCAnim.P_Lean, AnimatorControllerParameterType.Float);
            P(c, SCAnim.P_DeathType, AnimatorControllerParameterType.Int);
            foreach (var trig in new[] { SCAnim.T_Jump, SCAnim.T_Reload, SCAnim.T_Switch, SCAnim.T_Knife, SCAnim.T_Throw, SCAnim.T_Hit, SCAnim.T_LookAround, SCAnim.T_Fire, SCAnim.T_Revive })
                P(c, trig, AnimatorControllerParameterType.Trigger);

            // ---------------- temel katman
            var layers = c.layers;
            layers[0].name = "Temel";
            layers[0].iKPass = true;
            c.layers = layers;
            var sm = c.layers[0].stateMachine;

            Vector3 walkF = Speed(clips, "Walk_F"), walkL = Speed(clips, "Walk_L"), runF = Speed(clips, "Run_F");
            Vector3 cwF = Speed(clips, "Crouch_Walk_F"), cwL = Speed(clips, "Crouch_Walk_L"), crawl = Speed(clips, "Prone_Crawl_F");
            Vector2 XZ(Vector3 v) => new Vector2(v.x, v.z);
            const float sprintMul = 1.3f, sideRunMul = 1.8f;

            var stand = Tree(c, "Ayakta", BlendTreeType.FreeformDirectional2D, SCAnim.P_MoveX, SCAnim.P_MoveZ);
            AddChild(stand, C(clips, "Idle", miss), Vector2.zero);
            var walkClip = C(clips, "Walk_F", miss); var strafeClip = C(clips, "Walk_L", miss); var runClip = C(clips, "Run_F", miss);
            AddChild(stand, walkClip, XZ(walkF));
            AddChild(stand, walkClip, -XZ(walkF), -1f);
            AddChild(stand, strafeClip, XZ(walkL));
            AddChild(stand, strafeClip, new Vector2(-walkL.x, walkL.z), 1f, true);
            AddChild(stand, runClip, XZ(runF));
            AddChild(stand, runClip, XZ(runF) * sprintMul, sprintMul);
            AddChild(stand, walkClip, -XZ(walkF) * sideRunMul, -sideRunMul);
            AddChild(stand, strafeClip, XZ(walkL) * sideRunMul, sideRunMul);
            AddChild(stand, strafeClip, new Vector2(-walkL.x, walkL.z) * sideRunMul, sideRunMul, true);
            res.standMax = runF.magnitude * sprintMul;

            var crouch = Tree(c, "Comelme", BlendTreeType.FreeformDirectional2D, SCAnim.P_MoveX, SCAnim.P_MoveZ);
            var cw = C(clips, "Crouch_Walk_F", miss); var cl = C(clips, "Crouch_Walk_L", miss);
            AddChild(crouch, C(clips, "Crouch_Idle", miss), Vector2.zero);
            AddChild(crouch, cw, XZ(cwF));
            AddChild(crouch, cw, -XZ(cwF), -1f);
            AddChild(crouch, cl, XZ(cwL));
            AddChild(crouch, cl, new Vector2(-cwL.x, cwL.z), 1f, true);
            res.crouchMax = Mathf.Max(cwF.magnitude, 0.1f);

            var prone = Tree(c, "Yatma", BlendTreeType.Simple1D, SCAnim.P_MoveZ);
            var cr = C(clips, "Prone_Crawl_F", miss);
            if (cr != null) { prone.AddChild(cr, -crawl.magnitude); var ch = prone.children; ch[0].timeScale = -1f; prone.children = ch; }
            var pIdle = C(clips, "Prone_Idle", miss);
            if (pIdle != null) prone.AddChild(pIdle, 0f);
            if (cr != null) prone.AddChild(cr, crawl.magnitude);
            res.proneMax = Mathf.Max(crawl.magnitude, 0.05f);

            var sStand = S(sm, "Ayakta", stand, new Vector2(300, 0));
            var sCrouch = S(sm, "Comelme", crouch, new Vector2(300, 120));
            var sProne = S(sm, "Yatma", prone, new Vector2(300, 240));
            foreach (var st in new[] { sStand, sCrouch, sProne }) { st.speedParameterActive = true; st.speedParameter = SCAnim.P_LocoMul; }
            sm.defaultState = sStand;

            var sJumpStart = S(sm, "Zipla_Basla", C(clips, "Jump_Start", miss), new Vector2(600, -120));
            var sAir = S(sm, "Havada", C(clips, "Jump_Air", miss), new Vector2(850, -120));
            var sLand = S(sm, "Inis", C(clips, "Jump_Land", miss), new Vector2(850, 0));
            var sLook = S(sm, "Etrafa_Bak", C(clips, "Idle_LookAround", miss), new Vector2(0, -120));
            var sFree = S(sm, "Serbest_Dusus", C(clips, "Freefall", miss), new Vector2(600, 360));
            var sChute = S(sm, "Parasut", C(clips, "Parachute", miss), new Vector2(850, 360));
            var sDriver = S(sm, "Surucu", C(clips, "Vehicle_Driver", miss), new Vector2(0, 360));
            var sPass = S(sm, "Yolcu", C(clips, "Vehicle_Passenger", miss), new Vector2(250, 420));
            var sDeath = S(sm, "Olum", C(clips, "Death_Forward", miss), new Vector2(600, 240));

            // duruş geçişleri
            T(sStand, sCrouch, 0.25f).AddCondition(AnimatorConditionMode.Equals, 1, SCAnim.P_Stance);
            T(sStand, sProne, 0.45f).AddCondition(AnimatorConditionMode.Equals, 2, SCAnim.P_Stance);
            T(sCrouch, sStand, 0.25f).AddCondition(AnimatorConditionMode.Equals, 0, SCAnim.P_Stance);
            T(sCrouch, sProne, 0.4f).AddCondition(AnimatorConditionMode.Equals, 2, SCAnim.P_Stance);
            T(sProne, sStand, 0.45f).AddCondition(AnimatorConditionMode.Equals, 0, SCAnim.P_Stance);
            T(sProne, sCrouch, 0.4f).AddCondition(AnimatorConditionMode.Equals, 1, SCAnim.P_Stance);

            // zıplama / düşme
            T(sStand, sJumpStart, 0.08f).AddCondition(AnimatorConditionMode.If, 0, SCAnim.T_Jump);
            T(sJumpStart, sAir, 0.1f, true, 0.85f);
            var tStandFall = T(sStand, sAir, 0.2f);
            tStandFall.AddCondition(AnimatorConditionMode.IfNot, 0, SCAnim.P_Grounded);
            tStandFall.AddCondition(AnimatorConditionMode.Less, -2.5f, SCAnim.P_VertSpeed);
            var tCrouchFall = T(sCrouch, sAir, 0.2f);
            tCrouchFall.AddCondition(AnimatorConditionMode.IfNot, 0, SCAnim.P_Grounded);
            tCrouchFall.AddCondition(AnimatorConditionMode.Less, -2.5f, SCAnim.P_VertSpeed);
            T(sAir, sLand, 0.06f).AddCondition(AnimatorConditionMode.If, 0, SCAnim.P_Grounded);
            T(sJumpStart, sLand, 0.06f, true, 0.5f).AddCondition(AnimatorConditionMode.If, 0, SCAnim.P_Grounded);
            T(sLand, sStand, 0.15f, true, 0.55f).AddCondition(AnimatorConditionMode.Equals, 0, SCAnim.P_Stance);
            T(sLand, sCrouch, 0.15f, true, 0.4f).AddCondition(AnimatorConditionMode.Equals, 1, SCAnim.P_Stance);
            // koşarken inişi kısalt
            var tLandRun = T(sLand, sStand, 0.12f);
            tLandRun.AddCondition(AnimatorConditionMode.Greater, 1.5f, SCAnim.P_Speed);
            tLandRun.AddCondition(AnimatorConditionMode.Equals, 0, SCAnim.P_Mode);

            // etrafa bakma (bekleme çeşitlemesi)
            var tLook = T(sStand, sLook, 0.3f);
            tLook.AddCondition(AnimatorConditionMode.If, 0, SCAnim.T_LookAround);
            tLook.AddCondition(AnimatorConditionMode.Less, 0.1f, SCAnim.P_Speed);
            T(sLook, sStand, 0.35f, true, 0.92f);
            T(sLook, sStand, 0.2f).AddCondition(AnimatorConditionMode.Greater, 0.2f, SCAnim.P_Speed);
            T(sLook, sCrouch, 0.25f).AddCondition(AnimatorConditionMode.Equals, 1, SCAnim.P_Stance);
            T(sLook, sProne, 0.4f).AddCondition(AnimatorConditionMode.Equals, 2, SCAnim.P_Stance);

            // modlar (Any State)
            Any(sm, sFree, 0.3f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Freefall, SCAnim.P_Mode);
            Any(sm, sChute, 0.4f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Parachute, SCAnim.P_Mode);
            var tDrv = Any(sm, sDriver, 0.3f);
            tDrv.AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Seated, SCAnim.P_Mode);
            tDrv.AddCondition(AnimatorConditionMode.Equals, 0, SCAnim.P_Seat);
            var tPas = Any(sm, sPass, 0.3f);
            tPas.AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Seated, SCAnim.P_Mode);
            tPas.AddCondition(AnimatorConditionMode.Equals, 1, SCAnim.P_Seat);
            Any(sm, sDeath, 0.15f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Dead, SCAnim.P_Mode);
            T(sDeath, sStand, 0.4f).AddCondition(AnimatorConditionMode.If, 0, SCAnim.T_Revive);
            T(sFree, sChute, 0.4f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Parachute, SCAnim.P_Mode);
            T(sFree, sLand, 0.1f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Normal, SCAnim.P_Mode);
            T(sChute, sLand, 0.15f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Normal, SCAnim.P_Mode);
            T(sDriver, sStand, 0.3f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Normal, SCAnim.P_Mode);
            T(sPass, sStand, 0.3f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Normal, SCAnim.P_Mode);
            T(sDriver, sPass, 0.3f).AddCondition(AnimatorConditionMode.Equals, 1, SCAnim.P_Seat);
            T(sPass, sDriver, 0.3f).AddCondition(AnimatorConditionMode.Equals, 0, SCAnim.P_Seat);

            // ---------------- üst gövde katmanı
            c.AddLayer("UstGovde");
            layers = c.layers;
            layers[1].avatarMask = UpperMask();
            layers[1].blendingMode = AnimatorLayerBlendingMode.Override;
            layers[1].defaultWeight = 0f;
            layers[1].iKPass = false;
            c.layers = layers;
            var up = c.layers[1].stateMachine;

            var holds = new List<(AnimatorState state, int weapon, int aim, int sprint)>
            {
                (S(up, "Silahsiz", C(clips, "Unarmed_Arms", miss), new Vector2(300, 0)), 0, -1, -1),
                (S(up, "Tufek", C(clips, "Rifle_Hold", miss), new Vector2(300, 80)), 1, 0, 0),
                (S(up, "Tufek_Nisan", C(clips, "Fire_Rifle", miss), new Vector2(300, 160)), 1, 1, -1),
                (S(up, "Tufek_Kos", C(clips, "Rifle_Sprint", miss), new Vector2(300, 240)), 1, 0, 1),
                (S(up, "Tabanca", C(clips, "Pistol_Hold", miss), new Vector2(300, 320)), 2, 0, -1),
                (S(up, "Tabanca_Nisan", C(clips, "Pistol_Aim", miss), new Vector2(300, 400)), 2, 1, -1),
                (S(up, "Bicak", C(clips, "Knife_Hold", miss), new Vector2(300, 480)), 3, -1, -1),
                (S(up, "Bomba", C(clips, "Grenade_Hold", miss), new Vector2(300, 560)), 4, -1, -1),
            };
            up.defaultState = holds[0].state;

            void Conds(AnimatorStateTransition t, int weapon, int aim, int sprint)
            {
                t.AddCondition(AnimatorConditionMode.Equals, weapon, SCAnim.P_WeaponType);
                if (aim == 1) t.AddCondition(AnimatorConditionMode.If, 0, SCAnim.P_Aim);
                if (aim == 0) t.AddCondition(AnimatorConditionMode.IfNot, 0, SCAnim.P_Aim);
                if (sprint == 1) t.AddCondition(AnimatorConditionMode.If, 0, SCAnim.P_Sprint);
                if (sprint == 0) t.AddCondition(AnimatorConditionMode.IfNot, 0, SCAnim.P_Sprint);
            }

            foreach (var from in holds)
                foreach (var to in holds)
                {
                    if (from.state == to.state) continue;
                    Conds(T(from.state, to.state, 0.2f), to.weapon, to.aim, to.sprint);
                }

            var actions = new List<AnimatorState>
            {
                S(up, "Sarjor_Degistir", C(clips, "Reload_Rifle", miss), new Vector2(700, 0), SCAnim.TagReload),
                S(up, "Silah_Degistir", C(clips, "Weapon_Switch", miss), new Vector2(700, 100), SCAnim.TagSwitch),
                S(up, "Bicak_Saldiri", C(clips, "Knife_Attack", miss), new Vector2(700, 200), SCAnim.TagAction),
                S(up, "Bomba_At", C(clips, "Grenade_Throw", miss), new Vector2(700, 300), SCAnim.TagAction),
                S(up, "Hasar", C(clips, "Hit_React", miss), new Vector2(700, 400), SCAnim.TagAction),
            };
            string[] triggers = { SCAnim.T_Reload, SCAnim.T_Switch, SCAnim.T_Knife, SCAnim.T_Throw, SCAnim.T_Hit };
            for (int i = 0; i < actions.Count; i++)
            {
                bool self = i >= 2; // bıçak/bomba/hasar üst üste tetiklenebilir
                Any(up, actions[i], 0.1f, self).AddCondition(AnimatorConditionMode.If, 0, triggers[i]);
                foreach (var to in holds) Conds(T(actions[i], to.state, 0.2f, true, 0.9f), to.weapon, to.aim, to.sprint);
            }

            EditorUtility.SetDirty(c);
            AssetDatabase.SaveAssets();
            return res;
        }

        // ================================================================== ZOMBİ
        public static void BuildZombie(List<string> missing)
        {
            var zc = LoadClips(SCPaths.ModelPath("Zombi"));
            var hc = LoadClips(SCPaths.ModelPath("Erkek"));
            var c = NewController(ZombieControllerPath);
            P(c, SCAnim.P_Speed, AnimatorControllerParameterType.Float);
            P(c, SCAnim.P_Mode, AnimatorControllerParameterType.Int);
            P(c, SCAnim.P_LocoMul, AnimatorControllerParameterType.Float, 1f);
            P(c, "Attack", AnimatorControllerParameterType.Trigger);
            P(c, SCAnim.T_Hit, AnimatorControllerParameterType.Trigger);
            P(c, SCAnim.T_Revive, AnimatorControllerParameterType.Trigger);
            var layers = c.layers; layers[0].name = "Temel"; layers[0].iKPass = true; c.layers = layers;
            var sm = c.layers[0].stateMachine;

            var loco = Tree(c, "Hareket", BlendTreeType.Simple1D, SCAnim.P_Speed);
            var idle = C(hc, "Idle", missing);
            var walk = C(zc, "Zombie_Walk", missing);
            var run = C(hc, "Run_F", missing);
            float ws = Mathf.Max(0.2f, Speed(zc, "Zombie_Walk").magnitude);
            float rs = Mathf.Max(ws + 0.5f, Speed(hc, "Run_F").magnitude);
            if (idle != null) loco.AddChild(idle, 0f);
            if (walk != null) loco.AddChild(walk, ws);
            if (run != null) loco.AddChild(run, rs);
            var sLoco = S(sm, "Hareket", loco, new Vector2(300, 0));
            sLoco.speedParameterActive = true; sLoco.speedParameter = SCAnim.P_LocoMul;
            sm.defaultState = sLoco;
            var sDeath = S(sm, "Olum", C(zc, "Zombie_Death", missing), new Vector2(600, 0));
            Any(sm, sDeath, 0.15f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Dead, SCAnim.P_Mode);
            T(sDeath, sLoco, 0.3f).AddCondition(AnimatorConditionMode.If, 0, SCAnim.T_Revive);

            c.AddLayer("Saldiri");
            layers = c.layers;
            layers[1].avatarMask = UpperMask();
            layers[1].defaultWeight = 0f;   // CharacterAnimatorDriver saldırı/hasar sırasında 1'e çıkarır
            c.layers = layers;
            var up = c.layers[1].stateMachine;
            var empty = S(up, "Bos", null, new Vector2(300, 0));
            up.defaultState = empty;
            var atk = S(up, "Saldir", C(hc, "Knife_Attack", missing), new Vector2(600, 0), SCAnim.TagAction);
            var hit = S(up, "Hasar", C(hc, "Hit_React", missing), new Vector2(600, 100), SCAnim.TagAction);
            Any(up, atk, 0.1f, true).AddCondition(AnimatorConditionMode.If, 0, "Attack");
            Any(up, hit, 0.1f, true).AddCondition(AnimatorConditionMode.If, 0, SCAnim.T_Hit);
            T(atk, empty, 0.25f, true, 0.9f);
            T(hit, empty, 0.2f, true, 0.9f);
            EditorUtility.SetDirty(c);
        }

        // ================================================================== KÖPEK
        public static void BuildDog(List<string> missing)
        {
            var dc = LoadClips(SCPaths.ModelPath(SCPaths.Dog));
            var c = NewController(DogControllerPath);
            P(c, SCAnim.P_Speed, AnimatorControllerParameterType.Float);
            P(c, SCAnim.P_Sit, AnimatorControllerParameterType.Bool);
            P(c, SCAnim.T_Bark, AnimatorControllerParameterType.Trigger);
            P(c, SCAnim.T_LookAround, AnimatorControllerParameterType.Trigger);
            var layers = c.layers; layers[0].name = "Temel"; c.layers = layers;
            var sm = c.layers[0].stateMachine;

            var loco = Tree(c, "Hareket", BlendTreeType.Simple1D, SCAnim.P_Speed);
            var idle = C(dc, "Dog_Idle", missing);
            var walk = C(dc, "Dog_Walk", missing);
            var run = C(dc, "Dog_Run", missing);
            if (idle != null) loco.AddChild(idle, 0f);
            if (walk != null) loco.AddChild(walk, 1.2f);
            if (run != null)
            {
                loco.AddChild(run, 4.5f);
                var ch = loco.children; ch[ch.Length - 1].timeScale = 1.8f; loco.children = ch; // 31 karelik koşu ~17 kareye
            }
            var sLoco = S(sm, "Hareket", loco, new Vector2(300, 0));
            sm.defaultState = sLoco;
            var sSit = S(sm, "Otur", C(dc, "Dog_Sit", missing), new Vector2(300, 150));
            var sBark = S(sm, "Havla", C(dc, "Dog_Bark", missing), new Vector2(600, 0));
            var sLook = S(sm, "Etrafa_Bak", C(dc, "Dog_LookAround", missing), new Vector2(0, -100));

            var toSit = T(sLoco, sSit, 0.5f);
            toSit.AddCondition(AnimatorConditionMode.If, 0, SCAnim.P_Sit);
            toSit.AddCondition(AnimatorConditionMode.Less, 0.2f, SCAnim.P_Speed);
            T(sSit, sLoco, 0.4f).AddCondition(AnimatorConditionMode.IfNot, 0, SCAnim.P_Sit);
            T(sSit, sLoco, 0.3f).AddCondition(AnimatorConditionMode.Greater, 0.4f, SCAnim.P_Speed);
            Any(sm, sBark, 0.15f, true).AddCondition(AnimatorConditionMode.If, 0, SCAnim.T_Bark);
            T(sBark, sLoco, 0.25f, true, 0.9f).AddCondition(AnimatorConditionMode.IfNot, 0, SCAnim.P_Sit);
            T(sBark, sSit, 0.35f, true, 0.9f).AddCondition(AnimatorConditionMode.If, 0, SCAnim.P_Sit);
            var toLook = T(sLoco, sLook, 0.3f);
            toLook.AddCondition(AnimatorConditionMode.If, 0, SCAnim.T_LookAround);
            toLook.AddCondition(AnimatorConditionMode.Less, 0.2f, SCAnim.P_Speed);
            T(sLook, sLoco, 0.3f, true, 0.92f);
            T(sLook, sLoco, 0.2f).AddCondition(AnimatorConditionMode.Greater, 0.4f, SCAnim.P_Speed);
            EditorUtility.SetDirty(c);
        }
    }
}
