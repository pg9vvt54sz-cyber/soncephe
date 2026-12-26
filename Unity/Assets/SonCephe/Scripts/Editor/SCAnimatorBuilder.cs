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
        /// <summary>Ali'nin (Erkek modeli) denetleyicisi: SC_Insan ile aynı, yalnız koşu ve sağa/sola hareket kendi kayıtlarından.</summary>
        public const string AliControllerPath = SCPaths.Animation + "/SC_Ali.controller";
        public const string AliModel = "Erkek";

        /// <summary>Modelin denetleyicisi. Ali'ninki kurulmamışsa ortak insan denetleyicisi.</summary>
        public static string ControllerFor(string model)
        {
            if (model == "Zombi") return ZombieControllerPath;
            return model == AliModel && File.Exists(AliControllerPath) ? AliControllerPath : HumanControllerPath;
        }
        public const string ZombieControllerPath = SCPaths.Animation + "/SC_Zombi.controller";
        public const string DogControllerPath = SCPaths.Animation + "/SC_Kopek.controller";
        public const string UpperMaskPath = SCPaths.Animation + "/SC_UstGovde.mask";
        /// <summary>Yalnız Ali: gövde ve baş (AliGovde katmanı).</summary>
        public const string AliTorsoMaskPath = SCPaths.Animation + "/SC_AliGovde.mask";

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
            /// <summary>Ortak animasyon kütüphanesinden (gerçek mocap / elle animasyon) gelen klipler.</summary>
            public List<string> fromLibrary;
        }

        public static Dictionary<string, AnimationClip> LoadClips(string modelPath)
        {
            var d = new Dictionary<string, AnimationClip>();
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(modelPath))
                if (o is AnimationClip c && !c.name.StartsWith("__preview__"))
                    d[SCImportPostprocessor.CleanName(c.name)] = c;
            return d;
        }

        /// <summary>Humanoid normalize birimi (Erkek avatarının humanScale'i): m/sn → blend tree birimi.</summary>
        static float s_Norm = 1f;

        static Vector3 Speed(Dictionary<string, AnimationClip> clips, string name)
        {
            if (clips.TryGetValue(name, out var c))
            {
                Vector3 v = c.averageSpeed;
                if (v.sqrMagnitude > 1e-4f) return v;
            }
            Vector3 lib = SCAnimLibrary.NaturalVelocity(name);
            if (lib.sqrMagnitude > 1e-4f) return lib / s_Norm;
            return FallbackSpeed.TryGetValue(name, out var f) ? f : Vector3.zero;
        }

        /// <summary>Avatar.humanScale (Unity sürümüne göre özellik olmayabilir: yansıma ile okunur, yoksa 1).</summary>
        static float HumanScale(Avatar a)
        {
            if (a == null || !a.isHuman) return 1f;
            var p = typeof(Avatar).GetProperty("humanScale");
            if (p != null && p.GetValue(a) is float f && f > 0.01f) return f;
            return 1f;
        }

        static AnimationClip Opt(Dictionary<string, AnimationClip> clips, string name) => clips.TryGetValue(name, out var c) ? c : null;

        static LocomotionProfile Profile()
        {
            foreach (var g in AssetDatabase.FindAssets("t:LocomotionProfile"))
            {
                var p = AssetDatabase.LoadAssetAtPath<LocomotionProfile>(AssetDatabase.GUIDToAssetPath(g));
                if (p != null) return p;
            }
            return ScriptableObject.CreateInstance<LocomotionProfile>();
        }

        /// <summary>Klibi oyunun hızına yerleştirir; oynatma hızı doğal hızına oranlanır → ayak kaymaz.</summary>
        static void AddAtSpeed(BlendTree tree, AnimationClip clip, Vector2 dir, float gameSpeed, float naturalSpeed, bool mirror = false)
        {
            if (clip == null || naturalSpeed < 0.05f) return;
            float ts = Mathf.Clamp(gameSpeed / naturalSpeed, 0.4f, 2.6f);
            AddChild(tree, clip, dir.normalized * gameSpeed, ts, mirror);
        }

        static AnimatorController NewController(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var c = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (c == null) return AnimatorController.CreateAnimatorControllerAtPath(path);
            // var olan denetleyici silinmez, yerinde boşaltılır: silinirse GUID değişir ve prefablardaki Animator başvurusu kopar
            for (int i = c.layers.Length - 1; i >= 0; i--) c.RemoveLayer(i);
            c.parameters = new AnimatorControllerParameter[0];
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(path))
                if (o != null && o != c) Object.DestroyImmediate(o, true);
            c.AddLayer("Base Layer");
            EditorUtility.SetDirty(c);
            return c;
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

        /// <summary>
        /// Adım evresi (0..1): sol ayağın en yüksekte olduğu an, FBX eğrilerinden ölçüldü (Tools/Animasyon/ali77/evre.py).
        /// Blend tree bütün klipleri aynı normalize zamanda oynatır; evreler farklıysa çapraz karışımda bacaklar birbirine girer.
        /// </summary>
        static readonly Dictionary<string, float> StepPhase = new Dictionary<string, float>
        {
            { "Walk_F", 0.726f }, { "Walk_FL", 0.791f }, { "Walk_FR", 0.291f }, { "Walk_BL", 0.707f }, { "Walk_BR", 0.207f },
            { "Ali_Run_F", 0.922f }, { "Ali_Sprint_F", 0.913f },
            { "Ali_Crouch_Walk_F", 0.966f }, { "Ali_Crouch_Walk_L", 0.966f }, { "Ali_Crouch_Walk_R", 0.966f },
        };
        const float StepRef = 0.03f;   // Ali'nin sağ/sol/geri kayıtlarının ortak evresi

        /// <summary>Ağaçtaki kliplerin adım evresini StepRef'e getirir (ters oynayan düğüme dokunmaz).</summary>
        static void AlignSteps(BlendTree tree)
        {
            var ch = tree.children;
            for (int i = 0; i < ch.Length; i++)
                if (ch[i].motion != null && ch[i].timeScale > 0f && StepPhase.TryGetValue(ch[i].motion.name, out float p))
                    ch[i].cycleOffset = Mathf.Repeat(p - StepRef, 1f);
            tree.children = ch;
        }

        /// <summary>Klibi verilen hızdaki düğüme koyar (Ali). Geri düğümde ters oynatılır; maxScale üstünde tempo artmaz.</summary>
        static void AddPaced(BlendTree tree, AnimationClip clip, Vector2 dir, float speed, float natural, bool reverse = false, float maxScale = 2.6f)
        {
            if (clip == null || natural < 0.02f) return;
            float ts = Mathf.Min(speed / natural, maxScale);
            AddChild(tree, clip, dir * speed, reverse ? -ts : ts);
        }

        static BlendTree Tree(AnimatorController c, string name, BlendTreeType type, string px, string py = null)
        {
            var t = new BlendTree { name = name, blendType = type, blendParameter = px, useAutomaticThresholds = false, hideFlags = HideFlags.HideInHierarchy };
            if (py != null) t.blendParameterY = py;
            AssetDatabase.AddObjectToAsset(t, c);
            return t;
        }

        /// <summary>Türe özel şarjör değiştirme durumları: (durum adı, silah türü, klip hızı).</summary>
        public static readonly (string state, SonCephe.Weapons.GripType grip, float speed)[] GripReloads =
        {
            ("Keskin_Sarjor", SonCephe.Weapons.GripType.Sniper, 0.85f),
            ("Pompali_Sarjor", SonCephe.Weapons.GripType.Shotgun, 0.55f),
            ("Agir_Sarjor", SonCephe.Weapons.GripType.LMG, 0.62f),
        };

        public static AvatarMask UpperMask() => Mask(UpperMaskPath, AvatarMaskBodyPart.LeftArm, AvatarMaskBodyPart.RightArm,
            AvatarMaskBodyPart.LeftFingers, AvatarMaskBodyPart.RightFingers, AvatarMaskBodyPart.LeftHandIK, AvatarMaskBodyPart.RightHandIK);

        /// <summary>Ali'nin gövde katmanı: omurga, göğüs ve baş. Kök, bacaklar, kollar ve IK hedefleri temel katmanda kalır.</summary>
        public static AvatarMask AliTorsoMask() => Mask(AliTorsoMaskPath, AvatarMaskBodyPart.Body, AvatarMaskBodyPart.Head);

        static AvatarMask Mask(string path, params AvatarMaskBodyPart[] active)
        {
            var mask = AssetDatabase.LoadAssetAtPath<AvatarMask>(path);
            if (mask == null)
            {
                Directory.CreateDirectory(SCPaths.Animation);
                mask = new AvatarMask { name = Path.GetFileNameWithoutExtension(path) };
                AssetDatabase.CreateAsset(mask, path);
            }
            for (int i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++)
            {
                var part = (AvatarMaskBodyPart)i;
                mask.SetHumanoidBodyPartActive(part, System.Array.IndexOf(active, part) >= 0);
            }
            EditorUtility.SetDirty(mask);
            return mask;
        }

        // ================================================================== İNSAN
        public static Result BuildHuman() => BuildHuman(HumanControllerPath, false);

        /// <summary>
        /// Ali: Humanoid avatar, katmanlar ve öteki durumlar ortak; "Ayakta" ağacında koşu, depar ve sağa/sola hareket kendi kayıtları.
        /// Kayıtlar içe aktarılmamışsa denetleyici kurulmaz, Ali ortak denetleyicide kalır.
        /// </summary>
        public static bool BuildAli(List<string> missing)
        {
            var clips = File.Exists(SCAnimLibrary.AliPath) ? LoadClips(SCAnimLibrary.AliPath) : new Dictionary<string, AnimationClip>();
            bool ok = true;
            foreach (var n in AliClips)
                if (!clips.ContainsKey(n)) { ok = false; if (!missing.Contains(n)) missing.Add(n); }
            var library = SCAnimLibrary.MergedHumanClips();
            foreach (var n in new[] { "Ali_Jump_Start", "Ali_Jump_Air", "Ali_Jump_Land",
                "Ali_Walk_B", "Ali_Crouch_Idle", "Ali_Crouch_Walk_F", "Ali_Crouch_Walk_L",
                "Ali_Crouch_Walk_R", "Ali_Prone_Idle", "Ali_Prone_Crawl_F",
                "Ali_Climb_Onto", "Ali_Climb_Wall", "Ali_Climb_Vault" })
                if (!library.ContainsKey(n)) { ok = false; if (!missing.Contains(n)) missing.Add(n); }
            if (!ok) return false;
            AliResult = BuildHuman(AliControllerPath, true);
            foreach (var n in AliResult.missing) if (!missing.Contains(n)) missing.Add(n);
            return true;
        }

        /// <summary>Son BuildAli sonucu: Ali prefablarına kendi ağaç hızları yazılır (ortak hızlar yazılırsa sürünme klibi olduğundan hızlı oynar).</summary>
        public static Result AliResult { get; private set; }

        /// <summary>PUBG Mobile düzeyinde akıcılık için kaydı bulunmayan hareketler: (hareket, şimdi yerine ne oynuyor).</summary>
        public static readonly (string ad, string yerine)[] AliMissingMoves =
        {
            ("Ali_Run_FL / Ali_Run_FR (çapraz koşu)", "ileri ve yana koşu karışımı + gövde dönüşü"),
            ("Ali_Run_B, Ali_Run_BL / Ali_Run_BR (geri koşu)", "Ali_Walk_B hızlandırılmış"),
            ("Ali_Crouch_Walk_B (çömelerek geri)", "Ali_Crouch_Walk_F ters oynatılıyor"),
            ("Ali_Crouch_Run_F / L / R / B (çömelerek hızlı gidiş)", "ayakta koşu kaydı, kalça IK ile alçaltılmış"),
            ("Ali_Crouch_Walk_FL / FR / BL / BR (çömelerek çapraz)", "ileri ve yan kayıtların karışımı"),
            ("Ali_Prone_Crawl_B / L / R (sürünerek geri ve yana)", "Ali_Prone_Crawl_F (geride ters) + gövde dönüşü"),
            ("Ali_Turn_L90 / R90 / 180 (yerinde dönüş)", "küçük yan adım"),
            ("Ali_Start / Ali_Stop / Ali_Pivot180 (kalkış, duruş, ters dönüş)", "yumuşatılmış hız geçişi"),
            ("Ali_Stand_To_Crouch, Crouch_To_Prone ve tersleri (duruş geçişleri)", "0,25–0,45 sn çapraz geçiş"),
            ("Ali_Idle, Ali_Walk_F, Ali_Rifle_Idle, Ali_Rifle_Walk_F", "ortak kütüphanenin Idle ve Walk_F kayıtları"),
            ("Ali_Prone_Fire / Ali_Prone_Reload (yatarken ateş ve şarjör)", "ayakta kullanılan üst gövde kayıtları + el IK"),
        };

        /// <summary>Sol ve sağ için üç tempo: yürüme, hafif koşu, koşu. Oyun hızına göre ağaç aradaki iki tempoyu karıştırır.</summary>
        public static readonly string[] AliClips = { "Ali_Run_F", "Ali_Sprint_F", "Ali_Walk_L", "Ali_Jog_L", "Ali_Run_L", "Ali_Walk_R", "Ali_Jog_R", "Ali_Run_R" };

        /// <summary>Sıra ClimbKind ile aynı.</summary>
        public static readonly string[] AliClimbClips = { "Ali_Climb_Onto", "Ali_Climb_Wall", "Ali_Climb_Vault" };

        static Result BuildHuman(string controllerPath, bool ali)
        {
            var res = new Result { missing = new List<string>(), fromLibrary = new List<string>() };
            var clips = SCAnimLibrary.MergedHumanClips(res.fromLibrary);
            var erkekAvatar = SCAvatarTools.LoadAvatar(SCPaths.ModelPath("Erkek"));
            s_Norm = HumanScale(erkekAvatar);
            var prof = Profile();
            var miss = res.missing;
            var c = NewController(controllerPath);
            string own = ali ? "Ali_" : "";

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
            P(c, SCAnim.P_AimPitch, AnimatorControllerParameterType.Float);
            P(c, SCAnim.P_Variant, AnimatorControllerParameterType.Int);
            P(c, SCAnim.P_GripType, AnimatorControllerParameterType.Int);
            P(c, SCAnim.P_UseType, AnimatorControllerParameterType.Int);
            P(c, SCAnim.P_EmoteId, AnimatorControllerParameterType.Int);
            P(c, SCAnim.P_Reviving, AnimatorControllerParameterType.Bool);
            P(c, SCAnim.P_ClimbSpeed, AnimatorControllerParameterType.Float, 1f);
            if (ali)
            {
                P(c, SCAnim.P_ClimbType, AnimatorControllerParameterType.Int);
                P(c, SCAnim.P_ClimbTime, AnimatorControllerParameterType.Float);
            }
            P(c, SCAnim.P_ReloadSpeed, AnimatorControllerParameterType.Float, 1f);
            foreach (var trig in new[] { SCAnim.T_Jump, SCAnim.T_Reload, SCAnim.T_Switch, SCAnim.T_Knife, SCAnim.T_Throw, SCAnim.T_Hit, SCAnim.T_LookAround, SCAnim.T_Fire, SCAnim.T_Revive, SCAnim.T_Use, SCAnim.T_Emote, SCAnim.T_Roll })
                P(c, trig, AnimatorControllerParameterType.Trigger);

            // ---------------- temel katman
            var layers = c.layers;
            layers[0].name = "Temel";
            layers[0].iKPass = true;
            c.layers = layers;
            var sm = c.layers[0].stateMachine;

            Vector3 walkF = Speed(clips, "Walk_F"), walkL = Speed(clips, own + "Walk_L"), runF = Speed(clips, own + "Run_F");
            Vector3 cwF = Speed(clips, own + "Crouch_Walk_F"), cwL = Speed(clips, own + "Crouch_Walk_L"), crawl = Speed(clips, own + "Prone_Crawl_F");
            Vector2 XZ(Vector3 v) => new Vector2(v.x, v.z);
            const float sprintMul = 1.3f, sideRunMul = 1.8f;

            var stand = Tree(c, "Ayakta", BlendTreeType.FreeformDirectional2D, SCAnim.P_MoveX, SCAnim.P_MoveZ);
            AddChild(stand, C(clips, "Idle", miss), Vector2.zero);
            var walkClip = C(clips, "Walk_F", miss); var strafeClip = C(clips, own + "Walk_L", miss); var runClip = C(clips, own + "Run_F", miss);
            var strafeR = Opt(clips, own + "Walk_R"); var walkB = Opt(clips, own + "Walk_B"); var sprintClip = Opt(clips, own + "Sprint_F");
            Vector3 walkR = strafeR != null ? Speed(clips, own + "Walk_R") : new Vector3(-walkL.x, 0f, walkL.z);
            Vector3 walkBk = walkB != null ? Speed(clips, own + "Walk_B") : -walkF;
            // yürüme hızları: klibin kendi (ayak kaymayan) hızı
            AddChild(stand, walkClip, XZ(walkF));
            if (walkB != null) AddChild(stand, walkB, XZ(walkBk)); else AddChild(stand, walkClip, -XZ(walkF), -1f);
            AddChild(stand, strafeClip, XZ(walkL));
            if (strafeR != null) AddChild(stand, strafeR, XZ(walkR)); else AddChild(stand, strafeClip, XZ(walkR), 1f, true);
            // çapraz yürüme (varsa gerçek klip; yoksa ağaç komşu yönleri karıştırır)
            foreach (var d in new[] { "Walk_FL", "Walk_FR", "Walk_BL", "Walk_BR" })
                if (Opt(clips, d) != null) AddChild(stand, Opt(clips, d), XZ(Speed(clips, d)));
            // koşu/depar: oyunun hızlarında (LocomotionProfile), oynatma hızı doğal hıza oranlı
            float runG = prof.runSpeed / s_Norm, sprintG = prof.sprintSpeed / s_Norm;
            AddAtSpeed(stand, runClip, Vector2.up, runG, runF.magnitude);
            if (sprintClip != null) AddAtSpeed(stand, sprintClip, Vector2.up, sprintG, Speed(clips, own + "Sprint_F").magnitude);
            else AddChild(stand, runClip, XZ(runF) * sprintMul, sprintMul);
            float sideG = runG * prof.strafeMultiplier, backG = runG * prof.backwardMultiplier;
            if (ali)
            {
                // sağ ve sol aynı oyun hızında, silahlı ve silahsız aynı düğümler; bütün tempoların adım evresi eşit → karışırken ayak kaymaz
                foreach (var s in new[] { "_L", "_R" })
                {
                    Vector3 jog = Speed(clips, "Ali_Jog" + s), side = Speed(clips, "Ali_Run" + s);
                    if (jog.magnitude < sideG * 0.95f) AddChild(stand, C(clips, "Ali_Jog" + s, miss), XZ(jog));
                    AddAtSpeed(stand, C(clips, "Ali_Run" + s, miss), XZ(side), sideG, side.magnitude);
                }
            }
            else AddAtSpeed(stand, strafeClip, XZ(walkL), sideG, walkL.magnitude);
            if (ali) { }
            else if (strafeR != null) AddAtSpeed(stand, strafeR, XZ(walkR), sideG, walkR.magnitude);
            else AddAtSpeed(stand, strafeClip, XZ(walkR), sideG, walkL.magnitude, true);
            if (ali && walkBk.magnitude > .01f)
                AddChild(stand, walkB, Vector2.down * backG, backG / walkBk.magnitude);
            else if (walkB != null) AddAtSpeed(stand, walkB, XZ(walkBk), backG, walkBk.magnitude);
            else AddChild(stand, walkClip, -XZ(walkF) * sideRunMul, -sideRunMul);
            if (ali) AlignSteps(stand);
            res.standMax = sprintClip != null ? sprintG : runF.magnitude * sprintMul;

            var crouch = Tree(c, "Comelme", BlendTreeType.FreeformDirectional2D, SCAnim.P_MoveX, SCAnim.P_MoveZ);
            var cw = C(clips, own + "Crouch_Walk_F", miss); var cl = C(clips, own + (ali ? "Crouch_Walk_R" : "Crouch_Walk_L"), miss);
            // Ali'nin iki yan çömelme kaydı ters adlandırılmış: _L klibinde basan ayak sola kayar, yani gövde SAĞA gider (_R tersi).
            // Ölçüm: Tools/Animasyon/ali77/yon.py. Ağaçta doğru yöne konur; hızları eşittir.
            var cr2 = Opt(clips, own + (ali ? "Crouch_Walk_L" : "Crouch_Walk_R")); var cb = ali ? null : Opt(clips, "Crouch_Walk_B");
            Vector3 cwR = cr2 != null ? Speed(clips, own + "Crouch_Walk_R") : new Vector3(-cwL.x, 0f, cwL.z);
            Vector3 cwB = cb != null ? Speed(clips, "Crouch_Walk_B") : -cwF;
            AddChild(crouch, C(clips, own + "Crouch_Idle", miss), Vector2.zero);
            AddChild(crouch, cw, XZ(cwF));
            if (cb != null) AddChild(crouch, cb, XZ(cwB)); else AddChild(crouch, cw, -XZ(cwF), -1f);
            AddChild(crouch, cl, XZ(cwL));
            if (cr2 != null) AddChild(crouch, cr2, XZ(cwR)); else AddChild(crouch, cl, XZ(cwR), 1f, true);
            float crouchG = prof.crouchSpeed / s_Norm;
            if (ali)
            {
                // yavaşta çömelme kaydı; normal koşu hızında bacaklar koşu kaydından gelir, kalçayı HumanoidIK alçakta tutar (AliMovement.CrouchClipMax)
                float cn = cwF.magnitude, mid = AliMovement.CrouchClipMax / s_Norm;
                AddPaced(crouch, cw, Vector2.up, mid, cn);
                AddPaced(crouch, cw, Vector2.down, mid, cn, true);
                AddPaced(crouch, cl, Vector2.left, mid, cn);
                AddPaced(crouch, cr2, Vector2.right, mid, cn);
                AddPaced(crouch, runClip, Vector2.up, runG, runF.magnitude);
                AddPaced(crouch, walkB, Vector2.down, backG, walkBk.magnitude, false, 3.4f);
                AddPaced(crouch, Opt(clips, "Ali_Run_L"), Vector2.left, sideG, Speed(clips, "Ali_Run_L").magnitude);
                AddPaced(crouch, Opt(clips, "Ali_Run_R"), Vector2.right, sideG, Speed(clips, "Ali_Run_R").magnitude);
                AlignSteps(crouch);
                crouchG = runG;
            }
            else if (crouchG > cwF.magnitude * 1.15f)
            {
                AddAtSpeed(crouch, cw, Vector2.up, crouchG, cwF.magnitude);
                AddAtSpeed(crouch, cl, XZ(cwL), crouchG * prof.strafeMultiplier, cwL.magnitude);
                if (cr2 != null) AddAtSpeed(crouch, cr2, XZ(cwR), crouchG * prof.strafeMultiplier, cwR.magnitude);
                if (cb != null) AddAtSpeed(crouch, cb, XZ(cwB), crouchG * prof.backwardMultiplier, cwB.magnitude);
            }
            res.crouchMax = Mathf.Max(crouchG, cwF.magnitude, 0.1f);

            var prone = ali ? Tree(c, "Yatma", BlendTreeType.FreeformDirectional2D, SCAnim.P_MoveX, SCAnim.P_MoveZ)
                            : Tree(c, "Yatma", BlendTreeType.Simple1D, SCAnim.P_MoveZ);
            var cr = C(clips, own + "Prone_Crawl_F", miss);
            float proneSpeed = prof.proneSpeed / s_Norm;
            res.proneMax = Mathf.Max(crawl.magnitude, 0.05f);
            if (ali)
            {
                // tek sürünme kaydı: geride ters oynar, yanda aynı kayıt (gövde zaten gidilen yöne döner)
                float cn = crawl.magnitude, fast = proneSpeed * AliMovement.ProneSprintMul;
                AddChild(prone, C(clips, "Ali_Prone_Idle", miss), Vector2.zero);
                foreach (float g in new[] { cn, proneSpeed, fast })
                {
                    AddPaced(prone, cr, Vector2.up, g, cn, false, 3.2f);
                    AddPaced(prone, cr, Vector2.down, g * prof.backwardMultiplier, cn, true, 3.2f);
                    AddPaced(prone, cr, Vector2.left, g * prof.strafeMultiplier, cn, false, 3.2f);
                    AddPaced(prone, cr, Vector2.right, g * prof.strafeMultiplier, cn, false, 3.2f);
                }
                res.proneMax = fast;
            }
            else if (cr != null) { prone.AddChild(cr, -crawl.magnitude); var ch = prone.children; ch[0].timeScale = -1f; prone.children = ch; }
            if (!ali)
            {
                var pIdle = C(clips, "Prone_Idle", miss);
                if (pIdle != null) prone.AddChild(pIdle, 0f);
                if (cr != null) prone.AddChild(cr, crawl.magnitude);
            }

            var sStand = S(sm, "Ayakta", stand, new Vector2(300, 0));
            var sCrouch = S(sm, "Comelme", crouch, new Vector2(300, 120));
            var sProne = S(sm, "Yatma", prone, new Vector2(300, 240));
            foreach (var st in new[] { sStand, sCrouch, sProne }) { st.speedParameterActive = true; st.speedParameter = SCAnim.P_LocoMul; }
            if (ali) sStand.tag = sCrouch.tag = sProne.tag = SCAnim.TagLocomotion;
            sm.defaultState = sStand;

            var sJumpStart = S(sm, "Zipla_Basla", C(clips, own + "Jump_Start", miss), new Vector2(600, -120));
            if (!ali && res.fromLibrary.Contains("Jump_Start"))
            {
                // Quaternius Jump_Start hazırlık çömelmesiyle başlar; zıplama kuvveti anında uygulandığı için kalkıştan başlat
                sJumpStart.cycleOffset = 0.22f;
                sJumpStart.speed = 1.3f;
            }
            var sAir = S(sm, "Havada", C(clips, own + "Jump_Air", miss), new Vector2(850, -120));
            var sLand = S(sm, "Inis", C(clips, own + "Jump_Land", miss), new Vector2(850, 0));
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

            // Ali: geçiş bitmeden yeni duruş istenirse beklemeden döner
            if (ali)
                foreach (var st in new[] { sStand, sCrouch, sProne })
                    foreach (var t in st.transitions) t.interruptionSource = TransitionInterruptionSource.Destination;

            // zıplama / düşme
            T(sStand, sJumpStart, 0.08f).AddCondition(AnimatorConditionMode.If, 0, SCAnim.T_Jump);
            if (ali)
            {
                // Aynı kaydın bitişik bölümleri. Teması motor bildirir.
                float flight = 2f * Mathf.Sqrt(2f * prof.jumpHeight / -prof.gravity);
                float rate = (sJumpStart.motion.averageDuration + sAir.motion.averageDuration) / Mathf.Max(.1f, flight);
                sJumpStart.speed = sAir.speed = rate;
                sLand.speed = 1.35f;
                T(sJumpStart, sAir, .03f, true, .95f);
                T(sLand, sJumpStart, .07f).AddCondition(AnimatorConditionMode.If, 0, SCAnim.T_Jump);
            }
            else T(sJumpStart, sAir, 0.1f, true, res.fromLibrary.Contains("Jump_Start") ? 0.55f : 0.85f);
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
            var tLandRun = T(sLand, sStand, 0.12f, ali, .4f);
            tLandRun.AddCondition(AnimatorConditionMode.Greater, 1.5f, SCAnim.P_Speed);
            tLandRun.AddCondition(AnimatorConditionMode.Equals, 0, SCAnim.P_Mode);
            if (ali) tLandRun.AddCondition(AnimatorConditionMode.Equals, 0, SCAnim.P_Stance);   // çömelik inen Ali ayağa kalkmasın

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
            var seatEnter = Opt(clips, "Seat_Enter");
            if (seatEnter != null)
            {
                // koltuğa oturma hareketi (Quaternius Sitting_Enter), sonra koltuk pozu
                var sEnter = S(sm, "Koltuga_Otur", seatEnter, new Vector2(0, 480));
                sEnter.speed = 1.6f;
                // Any State değil: koltuk pozundayken (Seated sürerken) oturma hareketi tekrar başlamasın
                foreach (var from in new[] { sStand, sCrouch, sProne, sAir, sLand, sJumpStart, sLook, sFree, sChute })
                    T(from, sEnter, 0.15f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Seated, SCAnim.P_Mode);
                T(sEnter, sDriver, 0.2f, true, 0.8f).AddCondition(AnimatorConditionMode.Equals, 0, SCAnim.P_Seat);
                T(sEnter, sPass, 0.2f, true, 0.8f).AddCondition(AnimatorConditionMode.Equals, 1, SCAnim.P_Seat);
                T(sEnter, sStand, 0.2f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Normal, SCAnim.P_Mode);
            }
            else
            {
                var tDrv = Any(sm, sDriver, 0.3f);
                tDrv.AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Seated, SCAnim.P_Mode);
                tDrv.AddCondition(AnimatorConditionMode.Equals, 0, SCAnim.P_Seat);
                var tPas = Any(sm, sPass, 0.3f);
                tPas.AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Seated, SCAnim.P_Mode);
                tPas.AddCondition(AnimatorConditionMode.Equals, 1, SCAnim.P_Seat);
            }
            var deaths = new List<AnimatorState> { sDeath };
            var tDeath0 = Any(sm, sDeath, 0.15f);
            tDeath0.AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Dead, SCAnim.P_Mode);
            var deathBack = Opt(clips, "Death_Back"); var knock = Opt(clips, "Hit_Knockback");
            if (deathBack != null || knock != null) tDeath0.AddCondition(AnimatorConditionMode.Equals, 0, SCAnim.P_DeathType);
            int di = 1;
            foreach (var (clip, name) in new[] { (deathBack, "Olum_Arkaya"), (knock ?? deathBack, "Olum_Patlama") })
            {
                if (clip == null) { di++; continue; }
                var sd = S(sm, name, clip, new Vector2(600, 240 + di * 60));
                var td = Any(sm, sd, 0.12f);
                td.AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Dead, SCAnim.P_Mode);
                td.AddCondition(AnimatorConditionMode.Equals, di, SCAnim.P_DeathType);
                deaths.Add(sd);
                di++;
            }
            // canlanma: yüzüstü yatıştan kalkma (CMU mocap), yoksa doğrudan ayağa
            var getUp = Opt(clips, "Get_Up_Prone");
            AnimatorState sGetUp = null;
            if (getUp != null)
            {
                sGetUp = S(sm, "Yerden_Kalk", getUp, new Vector2(850, 240));
                sGetUp.speed = 2.2f;
                T(sGetUp, sStand, 0.3f, true, 0.9f);
                T(sGetUp, sStand, 0.2f).AddCondition(AnimatorConditionMode.Greater, 0.5f, SCAnim.P_Speed);
            }
            foreach (var sd in deaths) T(sd, sGetUp ?? sStand, 0.4f).AddCondition(AnimatorConditionMode.If, 0, SCAnim.T_Revive);
            T(sFree, sChute, 0.4f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Parachute, SCAnim.P_Mode);
            T(sFree, sLand, 0.1f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Normal, SCAnim.P_Mode);
            T(sChute, sLand, 0.15f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Normal, SCAnim.P_Mode);
            var seatExit = Opt(clips, "Seat_Exit");
            AnimatorState sExit = null;
            if (seatExit != null)
            {
                sExit = S(sm, "Koltuktan_Kalk", seatExit, new Vector2(250, 540));
                sExit.speed = 1.7f;
                T(sExit, sStand, 0.2f, true, 0.75f);
                T(sExit, sStand, 0.15f).AddCondition(AnimatorConditionMode.Greater, 0.5f, SCAnim.P_Speed);
            }
            T(sDriver, sExit ?? sStand, 0.25f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Normal, SCAnim.P_Mode);
            T(sPass, sExit ?? sStand, 0.25f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Normal, SCAnim.P_Mode);

            // ---- tırmanma / engel aşma (Quaternius ClimbUp_1m). Hareketi CharacterMotor yapar (kod sürüşlü kök),
            //      klip hızı tırmanma süresine eşlenir (ClimbSpeed). Üst gövde katmanı kapanır: silah tırmanırken askıda.
            var climb = ali ? null : C(clips, "Climb_1m", miss);
            if (ali)
            {
                // Ali: üç gerçek kayıt. Klibin yeri doğrudan ClimbTime'dan okunur: kökün yolu ile kare kare aynı kalır, el kaymaz
                for (int i = 0; i < AliClimbClips.Length; i++)
                {
                    var s = S(sm, AliClimbClips[i], C(clips, AliClimbClips[i], miss), new Vector2(-250, -120 + i * 60));
                    s.timeParameterActive = true; s.timeParameter = SCAnim.P_ClimbTime;
                    s.iKOnFeet = false;
                    var t = Any(sm, s, 0.12f);
                    t.AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Climb, SCAnim.P_Mode);
                    t.AddCondition(AnimatorConditionMode.Equals, i, SCAnim.P_ClimbType);
                    var fall = T(s, sAir, 0.12f);
                    fall.AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Normal, SCAnim.P_Mode);
                    fall.AddCondition(AnimatorConditionMode.IfNot, 0, SCAnim.P_Grounded);
                    T(s, sStand, 0.2f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Normal, SCAnim.P_Mode);
                }
            }
            if (climb != null)
            {
                var sClimb = S(sm, "Tirmanma", climb, new Vector2(-250, 0));
                sClimb.speedParameterActive = true; sClimb.speedParameter = SCAnim.P_ClimbSpeed;
                Any(sm, sClimb, 0.08f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Climb, SCAnim.P_Mode);
                T(sClimb, sStand, 0.15f).AddCondition(AnimatorConditionMode.Equals, (int)MoveMode.Normal, SCAnim.P_Mode);
            }

            // ---- sert inişte yuvarlanma
            var roll = Opt(clips, "Roll");
            if (roll != null)
            {
                var sRoll = S(sm, "Yuvarlanma", roll, new Vector2(1100, 0));
                sRoll.speed = 1.25f;
                foreach (var from in new[] { sLand, sAir, sStand })
                {
                    var tr = T(from, sRoll, 0.05f);
                    tr.AddCondition(AnimatorConditionMode.If, 0, SCAnim.T_Roll);
                    tr.AddCondition(AnimatorConditionMode.If, 0, SCAnim.P_Grounded);
                }
                T(sRoll, sStand, 0.2f, true, 0.88f);
            }

            // ---- takım arkadaşını kaldırma (Quaternius Fixing_Kneeling)
            var revive = Opt(clips, "Revive_Kneel");
            if (revive != null)
            {
                var sRevive = S(sm, "Canlandirma", revive, new Vector2(0, 240));
                foreach (var from in new[] { sStand, sCrouch })
                    T(from, sRevive, 0.25f).AddCondition(AnimatorConditionMode.If, 0, SCAnim.P_Reviving);
                if (ali)
                {
                    // çömelerek kaldıran Ali çömelmeye döner (önce eklenen geçiş önceliklidir)
                    var tc = T(sRevive, sCrouch, 0.3f);
                    tc.AddCondition(AnimatorConditionMode.IfNot, 0, SCAnim.P_Reviving);
                    tc.AddCondition(AnimatorConditionMode.Equals, 1, SCAnim.P_Stance);
                    T(sRevive, sCrouch, 0.3f, true, 0.97f).AddCondition(AnimatorConditionMode.Equals, 1, SCAnim.P_Stance);
                }
                T(sRevive, sStand, 0.3f).AddCondition(AnimatorConditionMode.IfNot, 0, SCAnim.P_Reviving);
                T(sRevive, sStand, 0.3f, true, 0.97f);
            }

            // ---- lobi / maç içi hareketler (emote)
            var emotes = new[] { ("Emote_Dance", SCAnim.EmoteDance, true), ("Emote_Yes", SCAnim.EmoteYes, false), ("Lobby_FoldArms", SCAnim.EmoteFoldArms, true),
                ("El_Salla", SCAnim.EmoteWave, false), ("Zafer", SCAnim.EmoteVictory, false), ("Dans_Tavuk", SCAnim.EmoteChicken, false), ("Dans_Salsa", SCAnim.EmoteSalsa, false), ("Perende", SCAnim.EmoteCartwheel, false), ("Icecek", SCAnim.EmoteDrink, false) };
            int ei = 0;
            foreach (var (clipName, id, looping) in emotes)
            {
                var ec = Opt(clips, clipName);
                if (ec == null) continue;
                var se = S(sm, "Hareket_" + clipName, ec, new Vector2(-250, 120 + ei++ * 60));
                var te = T(sStand, se, 0.25f);
                te.AddCondition(AnimatorConditionMode.If, 0, SCAnim.T_Emote);
                te.AddCondition(AnimatorConditionMode.Equals, id, SCAnim.P_EmoteId);
                te.AddCondition(AnimatorConditionMode.Less, 0.1f, SCAnim.P_Speed);
                T(se, sStand, 0.2f).AddCondition(AnimatorConditionMode.Greater, 0.2f, SCAnim.P_Speed);
                T(se, sCrouch, 0.25f).AddCondition(AnimatorConditionMode.Equals, 1, SCAnim.P_Stance);
                if (!looping) T(se, sStand, 0.3f, true, 0.95f);
            }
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
                (S(up, "Tabanca_Nisan", PistolAim(c, clips, miss), new Vector2(300, 400)), 2, 1, -1),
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

            // (durum, tetik, üst üste tetiklenebilir mi, ek koşullar)
            var actions = new List<(AnimatorState state, string trigger, bool self, (AnimatorConditionMode mode, float value, string param)[] extra)>();
            AnimatorState Act(string name, AnimationClip clip, string tag, string trigger, bool self, params (AnimatorConditionMode, float, string)[] extra)
            {
                if (clip == null) return null;
                var st = S(up, name, clip, new Vector2(700, actions.Count * 70), tag);
                actions.Add((st, trigger, self, extra));
                return st;
            }
            var pistolReload = Opt(clips, "Pistol_Reload");
            var rifleReload = C(clips, "Reload_Rifle", miss);
            // silah türüne göre şarjör değiştirme (GripType): pompalıda fişekler tek tek, makinelide şerit kutusu → daha uzun.
            // Eller IK ile silahtaki şarjör yolunu izler (WeaponHolder); klip gövdeyi ve süreyi verir, olaylar şarjörün çıkış/takılış karesini.
            foreach (var (stateName, grip, speed) in GripReloads)
            {
                var st = Act(stateName, rifleReload, SCAnim.TagReload, SCAnim.T_Reload, false, (AnimatorConditionMode.Equals, (int)grip, SCAnim.P_GripType));
                if (st != null) st.speed = speed;
            }
            var general = new List<(AnimatorConditionMode, float, string)>();
            foreach (var (_, grip, _) in GripReloads) general.Add((AnimatorConditionMode.NotEqual, (int)grip, SCAnim.P_GripType));
            if (pistolReload != null)
            {
                Act("Tabanca_Sarjor", pistolReload, SCAnim.TagReload, SCAnim.T_Reload, false, (AnimatorConditionMode.Equals, 2, SCAnim.P_WeaponType));
                general.Add((AnimatorConditionMode.NotEqual, 2, SCAnim.P_WeaponType));
            }
            Act("Sarjor_Degistir", rifleReload, SCAnim.TagReload, SCAnim.T_Reload, false, general.ToArray());
            Act("Silah_Degistir", C(clips, "Weapon_Switch", miss), SCAnim.TagSwitch, SCAnim.T_Switch, false);
            // silahsızken bıçak tuşu = yumruk (Quaternius Punch_Jab / Punch_Cross)
            var jab = Opt(clips, "Punch_Jab"); var cross = Opt(clips, "Punch_Cross");
            if (jab != null)
            {
                Act("Yumruk_Duz", jab, SCAnim.TagAction, SCAnim.T_Knife, true, (AnimatorConditionMode.Equals, 0, SCAnim.P_WeaponType), (AnimatorConditionMode.Equals, 0, SCAnim.P_Variant));
                Act("Yumruk_Capraz", cross ?? jab, SCAnim.TagAction, SCAnim.T_Knife, true, (AnimatorConditionMode.Equals, 0, SCAnim.P_WeaponType), (AnimatorConditionMode.Equals, 1, SCAnim.P_Variant));
                Act("Bicak_Saldiri", C(clips, "Knife_Attack", miss), SCAnim.TagAction, SCAnim.T_Knife, true, (AnimatorConditionMode.NotEqual, 0, SCAnim.P_WeaponType));
            }
            else Act("Bicak_Saldiri", C(clips, "Knife_Attack", miss), SCAnim.TagAction, SCAnim.T_Knife, true);
            Act("Bomba_At", C(clips, "Grenade_Throw", miss), SCAnim.TagAction, SCAnim.T_Throw, true);
            // hasar: göğüs / baş (Quaternius), yoksa eski klip
            var hitChest = Opt(clips, "Hit_Chest"); var hitHead = Opt(clips, "Hit_Head");
            var hitDir = new[] { Opt(clips, "Hit_Front"), Opt(clips, "Hit_Back"), Opt(clips, "Hit_Left"), Opt(clips, "Hit_Right") };
            if (System.Array.TrueForAll(hitDir, h => h != null))
            {
                // yönlü hasar: 0 ön, 1 arka, 2 sol, 3 sağ, 4 baş (CharacterAnimatorDriver.PlayHit)
                string[] ad = { "Hasar_On", "Hasar_Arka", "Hasar_Sol", "Hasar_Sag" };
                for (int i = 0; i < 4; i++) Act(ad[i], hitDir[i], SCAnim.TagAction, SCAnim.T_Hit, true, (AnimatorConditionMode.Equals, i, SCAnim.P_Variant));
                Act("Hasar_Bas", hitHead ?? hitChest ?? hitDir[0], SCAnim.TagAction, SCAnim.T_Hit, true, (AnimatorConditionMode.Equals, SCAnim.HitHead, SCAnim.P_Variant));
            }
            else if (hitChest != null)
            {
                Act("Hasar_Govde", hitChest, SCAnim.TagAction, SCAnim.T_Hit, true, (AnimatorConditionMode.Less, SCAnim.HitHead, SCAnim.P_Variant));
                Act("Hasar_Bas", hitHead ?? hitChest, SCAnim.TagAction, SCAnim.T_Hit, true, (AnimatorConditionMode.Equals, SCAnim.HitHead, SCAnim.P_Variant));
            }
            else Act("Hasar", C(clips, "Hit_React", miss), SCAnim.TagAction, SCAnim.T_Hit, true);
            // tabanca atışı (geri tepme): eylem etiketi yok, ateş etmeyi engellemez
            Act("Tabanca_Ates", Opt(clips, "Pistol_Fire"), null, SCAnim.T_Fire, true, (AnimatorConditionMode.Equals, 2, SCAnim.P_WeaponType));
            // eşya kullanımı
            Act("Esya_Al", Opt(clips, "Pickup"), SCAnim.TagAction, SCAnim.T_Use, false, (AnimatorConditionMode.Equals, SCAnim.UsePickup, SCAnim.P_UseType));
            Act("Saglik_Kullan", Opt(clips, "Heal_Use"), SCAnim.TagAction, SCAnim.T_Use, false, (AnimatorConditionMode.Equals, SCAnim.UseHeal, SCAnim.P_UseType));
            Act("Sandik_Ac", Opt(clips, "Loot_Open"), SCAnim.TagAction, SCAnim.T_Use, false, (AnimatorConditionMode.Equals, SCAnim.UseLoot, SCAnim.P_UseType));
            Act("Kapi_Ac", Opt(clips, "Interact"), SCAnim.TagAction, SCAnim.T_Use, false, (AnimatorConditionMode.Equals, SCAnim.UseDoor, SCAnim.P_UseType));

            foreach (var a in actions)
            {
                // şarjör durumları: hız çarpanı çalışma anında silahın şarjör süresine eşlenir (CharacterAnimatorDriver.UpdateReloadSpeed)
                if (a.state.tag == SCAnim.TagReload) { a.state.speedParameterActive = true; a.state.speedParameter = SCAnim.P_ReloadSpeed; }
                var t = Any(up, a.state, a.trigger == SCAnim.T_Fire ? 0.04f : 0.1f, a.self);
                t.AddCondition(AnimatorConditionMode.If, 0, a.trigger);
                if (a.extra != null) foreach (var (mode, value, param) in a.extra) t.AddCondition(mode, value, param);
                float exit = a.trigger == SCAnim.T_Fire ? 0.8f : 0.9f;
                foreach (var to in holds) Conds(T(a.state, to.state, 0.2f, true, exit), to.weapon, to.aim, to.sprint);
            }

            if (ali) BuildAliTorsoLayer(c, clips, miss);

            EditorUtility.SetDirty(c);
            AssetDatabase.SaveAssets();
            return res;
        }

        /// <summary>
        /// Ali'nin gövde katmanı (SCAnim.AliTorsoLayer): omurga ve baş bekleme pozundan, bacaklar temel katmandan. Ağırlığı
        /// CharacterAnimatorDriver.UpdateAliTorso yazar. Çömelmede de ayaktaki dik omurga kullanılır: çömelme kaydının omurgası
        /// öne 47°, sağa 32° bükülür; dik omurgayla 4° ve 2–5° kalır (Tools/Animasyon/ali77 ölçümü).
        /// </summary>
        static void BuildAliTorsoLayer(AnimatorController c, Dictionary<string, AnimationClip> clips, List<string> miss)
        {
            c.AddLayer("AliGovde");
            var layers = c.layers;
            var l = layers[SCAnim.AliTorsoLayer];
            l.avatarMask = AliTorsoMask();
            l.blendingMode = AnimatorLayerBlendingMode.Override;
            l.defaultWeight = 0f;
            l.iKPass = false;
            c.layers = layers;
            var sm = c.layers[SCAnim.AliTorsoLayer].stateMachine;
            var up = S(sm, "Dik", C(clips, "Idle", miss), new Vector2(300, 0));
            var prone = S(sm, "Yatik", C(clips, "Ali_Prone_Idle", miss), new Vector2(300, 100));
            sm.defaultState = up;
            T(up, prone, 0.4f).AddCondition(AnimatorConditionMode.Equals, 2, SCAnim.P_Stance);
            T(prone, up, 0.4f).AddCondition(AnimatorConditionMode.NotEqual, 2, SCAnim.P_Stance);
        }

        /// <summary>Tabanca nişanı: aşağı / düz / yukarı (Quaternius) AimPitch ile karışır; yoksa tek poz.</summary>
        static Motion PistolAim(AnimatorController c, Dictionary<string, AnimationClip> clips, List<string> miss)
        {
            var mid = C(clips, "Pistol_Aim", miss);
            var upC = Opt(clips, "Pistol_Aim_Up"); var downC = Opt(clips, "Pistol_Aim_Down");
            if (mid == null || upC == null || downC == null) return mid;
            var t = Tree(c, "Tabanca_Nisan_Yukseklik", BlendTreeType.Simple1D, SCAnim.P_AimPitch);
            t.AddChild(downC, -1f);
            t.AddChild(mid, 0f);
            t.AddChild(upC, 1f);
            return t;
        }

        // ================================================================== ZOMBİ
        public static void BuildZombie(List<string> missing)
        {
            var zc = LoadClips(SCPaths.ModelPath("Zombi"));
            var hc = SCAnimLibrary.MergedHumanClips();
            // kütüphanedeki zombi klipleri (Quaternius) Zombi modelinin kendi kliplerinden sonra gelir
            foreach (var n in new[] { "Zombie_Idle", "Zombie_Attack" }) if (!zc.ContainsKey(n) && hc.TryGetValue(n, out var zclip)) zc[n] = zclip;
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
            var idle = Opt(zc, "Zombie_Idle") ?? C(hc, "Idle", missing);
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
            var atk = S(up, "Saldir", Opt(zc, "Zombie_Attack") ?? C(hc, "Knife_Attack", missing), new Vector2(600, 0), SCAnim.TagAction);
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
