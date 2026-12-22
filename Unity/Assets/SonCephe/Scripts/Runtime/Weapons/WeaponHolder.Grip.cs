using SonCephe.Character;
using SonCephe.Core;
using UnityEngine;

namespace SonCephe.Weapons
{
    /// <summary>
    /// Tutuş sistemi (WeaponGripProfile + WeaponGripSet): silah dipçiğinden omuz cebine (tabanca kol boyu kadar ileride)
    /// oturur, eller silah modelinin gerçek yüzeyi için hesaplanmış bağlantı noktalarına gider.
    /// Tarayıcı sürümündeki kavrama.js'in karşılığıdır; orada 3 karakter × 8 silah × 13 hareket ölçülmüştür.
    /// Eski yol (WeaponPoseProfile, PoseWeapon) profili/bağlantısı olmayan silahlar için yerinde durur.
    /// </summary>
    public partial class WeaponHolder
    {
        [Tooltip("Lobi/önizleme: silah göğüs önünde çapraz, sabit duruş.")]
        [System.NonSerialized] public bool lobbyPose;
        [Tooltip("Bu hızın üstünde koşu taşıma pozu kullanılır (m/sn).")]
        public float runPoseSpeed = 2.2f;

        GripPose m_Pose;
        bool m_PoseInit, m_HasStock, m_MagWantDetach, m_MagVisible = true;
        float m_GripScale = 1f, m_ArmLen = 0.54f;
        float m_PitchW, m_NisW, m_DepW, m_YawS, m_BackW, m_PumpT = 9f;
        Transform m_HandBoneL, m_Pump;
        Vector3 m_PumpRest, m_MagLocalPos, m_MuzzleLocal;
        Quaternion m_MagLocalRot = Quaternion.identity;
        Vector4[] m_Inner = new Vector4[0];
        CharacterGripMetrics m_DefaultMetrics;

        public GripType CurrentGrip => m_Current != null ? m_Current.Grip : GripType.None;
        /// <summary>Karakterin kol boyunun, tutuş verisinin hesaplandığı ölçüye oranı; silah bu oranda ölçeklenir.</summary>
        public float GripScale => m_GripScale;
        /// <summary>0 silah elde, 1 sırtta/kılıfta (tırmanma, paraşüt gibi eller serbestken).</summary>
        public float BackWeight => m_BackW;
        public GripPose CurrentPose => m_Pose;

        CharacterGripMetrics Metrics
        {
            get
            {
                if (metrics != null) return metrics;
                if (m_DefaultMetrics == null) m_DefaultMetrics = ScriptableObject.CreateInstance<CharacterGripMetrics>();
                return m_DefaultMetrics;
            }
        }

        static float SS(float a, float b, float x)
        {
            float t = Mathf.Clamp01((x - a) / (b - a));
            return t * t * (3f - 2f * t);
        }

        public static SocketId SlotSocket(WeaponSlot slot)
        {
            switch (slot)
            {
                case WeaponSlot.Primary: return SocketId.BackPrimary;
                case WeaponSlot.Secondary: return SocketId.BackSecondary;
                case WeaponSlot.Pistol: return SocketId.PistolHolster;
                case WeaponSlot.Knife: return SocketId.KnifeSheath;
                default: return SocketId.GrenadeBelt;
            }
        }

        // ------------------------------------------------------------ bağlama

        /// <summary>Eldeki silahın bu karaktere ait bağlantılarını ve ölçülerini hazırlar (silah her değiştiğinde).</summary>
        void BindGrip()
        {
            m_Grip = null; m_TR = m_TL = m_TM = null; m_Mag = null; m_Pump = null;
            m_PoseInit = false; m_LeftOnMagazine = false; m_MagWantDetach = false; m_MagVisible = true; MagazineDetached = false;
            m_MagEvents = false; m_MagEventOut = false; m_EventR = m_EventL = m_EventRTarget = m_EventLTarget = 1f;
            WeaponModel w = m_Current;
            if (w == null) return;

            CharacterGripMetrics mt = Metrics;
            m_ArmLen = m_ArmReach / 0.985f;
            m_GripScale = mt.ArmLength > 0.1f ? Mathf.Clamp(m_ArmLen / mt.ArmLength, 0.85f, 1.2f) : 1f;

            if (w.grips != null) m_Grip = w.grips.Find(characterId);
            if (m_Grip == null) return;
            m_TR = w.HandTarget(characterId, WeaponModel.TargetRight);
            m_TL = w.HandTarget(characterId, WeaponModel.TargetLeft);
            m_TM = w.HandTarget(characterId, WeaponModel.TargetMagazine);

            Transform wt = w.transform;
            m_GripLocal = w.grip != null ? wt.InverseTransformPoint(w.grip.position) : Vector3.zero;
            m_HasStock = w.stock != null;
            m_StockLocal = m_HasStock ? wt.InverseTransformPoint(w.stock.position) : new Vector3(0f, m_GripLocal.y + 0.03f, m_GripLocal.z - 0.17f);
            m_SightLocal = w.sight != null ? wt.InverseTransformPoint(w.sight.position) : new Vector3(0f, w.sightHeight, m_GripLocal.z + 0.05f);
            m_MuzzleLocal = w.muzzle != null ? wt.InverseTransformPoint(w.muzzle.position) : new Vector3(0f, w.sightHeight - 0.05f, w.boundsMax.z);

            if (w.magazineMesh != null)
            {
                m_Mag = w.magazineMesh.transform;
                m_MagLocalPos = m_Mag.localPosition; m_MagLocalRot = m_Mag.localRotation;
                m_MagRestPos = wt.InverseTransformPoint(m_Mag.position);
                m_MagRestRot = Quaternion.Inverse(wt.rotation) * m_Mag.rotation;
            }
            if (w.pump != null) { m_Pump = w.pump; m_PumpRest = m_Pump.localPosition; }

            // gövdeye girme denetimi için silah üzerindeki örnek noktalar (xyz silah uzayı, w pay)
            if (m_HasStock)
            {
                float[,] yz = { { 0.05f, 0.012f }, { -0.07f, 0.012f }, { 0f, 0.1f }, { 0f, 0.2f }, { -0.03f, 0.3f } };
                m_Inner = new Vector4[10];
                for (int i = 0; i < 5; i++)
                    for (int j = 0; j < 2; j++)
                    {
                        float z = yz[i, 1];
                        m_Inner[i * 2 + j] = new Vector4(j == 0 ? -0.018f : 0.018f, m_StockLocal.y + yz[i, 0] * (z < 0.05f ? 1f : 0.4f), m_StockLocal.z + z, z < 0.05f ? 0f : 0.008f);
                    }
            }
            else m_Inner = new[] { new Vector4(0f, m_GripLocal.y + 0.06f, w.boundsMin.z, 0.03f) };
        }

        /// <summary>Şarjörü ve el kundağını silahtaki yerine geri koyar (silah bırakılırken / değişirken).</summary>
        void ReleaseMagazine()
        {
            if (m_Mag != null)
            {
                m_Mag.localPosition = m_MagLocalPos; m_Mag.localRotation = m_MagLocalRot;
                if (!m_Mag.gameObject.activeSelf) m_Mag.gameObject.SetActive(true);
            }
            if (m_Pump != null) m_Pump.localPosition = m_PumpRest;
            MagazineDetached = false; m_MagWantDetach = false; m_MagVisible = true; m_LeftOnMagazine = false;
        }

        // ------------------------------------------------------------ Animation Event girişleri

        /// <summary>Animation Event: bir elin IK ağırlığı (0 animasyon sürer, 1 el silahtaki bağlantı noktasında).</summary>
        public void SetEventHandIK(bool right, float weight)
        {
            if (right) m_EventRTarget = Mathf.Clamp01(weight); else m_EventLTarget = Mathf.Clamp01(weight);
            m_EventIdle = 0f;
            // üst gövde aksiyonunda (eşya alma vb.) aksiyon bitince hemen; taban katmanı klibinde (yuvarlanma vb.) klip süresi kadar beklenir
            m_EventHold = animDriver != null && animDriver.IsUpperBodyBusy ? 0.25f : 1.6f;
        }

        /// <summary>Animation Event: şarjörün çıktığı / takıldığı kare. Olay gelmezse profildeki zamanlar kullanılır.</summary>
        public void OnMagazineEvent(bool detach)
        {
            m_MagEvents = true; m_MagEventOut = detach; m_EventIdle = 0f;
        }

        // ------------------------------------------------------------ poz

        void PoseWithGrip(float dt)
        {
            WeaponModel w = m_Current; WeaponGripProfile gp = w.gripProfile; Transform wt = w.transform;
            Quaternion rootRot = transform.rotation;
            float k = m_GripScale;
            bool pistol = gp.gripType == GripType.Pistol, fpp = fppCamera != null, first = !m_PoseInit;

            float ret = w.pose != null ? w.pose.recoilReturn : 13f;
            m_RecoilPos = Vector3.Lerp(m_RecoilPos, Vector3.zero, 1f - Mathf.Exp(-ret * dt));
            m_RecoilRot = Vector3.Lerp(m_RecoilRot, Vector3.zero, 1f - Mathf.Exp(-ret * 0.8f * dt));
            m_PumpT += dt;

            // ---- duruş
            MoveMode mode = animDriver != null ? animDriver.EffectiveMode : (motor != null ? motor.Mode : MoveMode.Normal);
            // eller serbest: tırmanma/düşüş/paraşüt ya da Animation Event sağ eli silahtan aldıysa (silah havada kalmasın diye sırta gider)
            bool handsFree = (mode != MoveMode.Normal && mode != MoveMode.Seated) || m_EventRTarget < 0.5f;
            bool prone = motor != null && motor.Stance == Stance.Prone;
            bool reloading = animDriver != null && animDriver.IsReloading;
            float reloadT = reloading ? animDriver.ReloadNormalizedTime : -1f;
            bool sprint = m_SprintW > 0.5f && !reloading && !prone;
            bool aiming = m_AimW > 0.5f || m_FireTimer > 0f || reloading;
            float speed = motor != null ? new Vector2(motor.Velocity.x, motor.Velocity.z).magnitude : 0f;

            GripPose target; float pitchTarget;
            if (lobbyPose) { target = gp.lobby; pitchTarget = 0f; }
            else if (prone) { target = gp.prone; pitchTarget = 1f; }
            else if (sprint) { target = gp.sprint; pitchTarget = 0f; }
            else if (aiming) { target = gp.aim; pitchTarget = 1f; }
            else if (speed > runPoseSpeed) { target = gp.run; pitchTarget = 0.5f; }
            else { target = gp.ready; pitchTarget = 0.85f; }
            float r = first ? 1f : 1f - Mathf.Exp(-(aiming ? 14f : 9f) * dt);
            float r9 = first ? 1f : 1f - Mathf.Exp(-9f * dt);
            m_Pose = GripPose.Lerp(m_Pose, target, r);
            m_PitchW = Mathf.Lerp(m_PitchW, pitchTarget, r9);
            m_NisW = Mathf.Lerp(m_NisW, !lobbyPose && !sprint && (aiming || prone) ? 1f : 0f, r);
            m_DepW = Mathf.Lerp(m_DepW, !lobbyPose && sprint ? 1f : 0f, r);
            m_PoseInit = true;

            Vector3 wpos; Quaternion wrot; float yawDeg;
            if (fpp) PlaceFirstPerson(w, k, speed, dt, out wpos, out wrot, out yawDeg);
            else PlaceThirdPerson(w, gp, k, pistol, first, dt, out wpos, out wrot, out yawDeg);
            Quaternion yawW = rootRot * Quaternion.Euler(0f, yawDeg, 0f);

            // ---- eller serbestken (tırmanma, paraşüt, düşüş) silah sırta / kılıfa gider: havada kalmaz
            bool haveBack = HolsterPose(w, out Vector3 backPos, out Quaternion backRot);
            m_BackW = Mathf.MoveTowards(m_BackW, handsFree && haveBack ? 1f : 0f, first ? 9f : dt * 2.8f);
            if (m_BackW > 0.001f && haveBack)
            {
                float t = Mathf.SmoothStep(0f, 1f, m_BackW);
                wpos = Vector3.Lerp(wpos, backPos, t) + transform.up * (Mathf.Sin(t * Mathf.PI) * 0.12f);
                wrot = Quaternion.Slerp(wrot, backRot, t);
            }

            float parentScale = wt.parent != null ? Mathf.Max(1e-4f, wt.parent.lossyScale.x) : 1f;
            wt.localScale = Vector3.one * (k / parentScale);
            wt.SetPositionAndRotation(wpos, wrot);

            // ---- pompalı: atıştan sonra el kundağı geri-ileri
            float pd = 0f;
            if (m_Pump != null)
            {
                float t = m_PumpT, a = t < 0.16f ? 0f : t < 0.30f ? SS(0.16f, 0.30f, t) : 1f - SS(0.32f, 0.46f, t);
                pd = -0.075f * a * k;
                Vector3 rest = m_Pump.parent != null ? m_Pump.parent.TransformPoint(m_PumpRest) : m_PumpRest;
                m_Pump.position = rest + wrot * new Vector3(0f, 0f, pd);
            }

            // ---- şarjör değiştirme eğrisi
            float ra = 0f, rd = 0f, rk = 0f; bool attached = true, visible = true;
            bool path = reloadT >= 0f && m_BackW < 0.1f && gp.reloadStyle != ReloadStyle.None;
            if (path) ReloadCurve(gp, reloadT, out ra, out rd, out rk, out attached, out visible);
            if (path && m_MagEvents && gp.reloadStyle != ReloadStyle.Shell) attached = !m_MagEventOut;
            m_MagWantDetach = path && !attached;
            m_MagVisible = !path || visible;

            // ---- el hedefleri
            HandGrip gr = m_Grip.right, gl = m_Grip.left, gm = m_Grip.magazine.valid ? m_Grip.magazine : null;
            bool two = gp.twoHanded && gl.valid;

            // yetişmeyen el varsa silah o kadar geri çekilir: eller boşta kalmaz
            if (!fpp && m_HaveShoulders && m_BackW < 0.01f && !lobbyPose)
            {
                for (int pass = 0; pass < 2; pass++)
                {
                    Vector3 shift = Vector3.zero;
                    if (two && !pistol && !path)
                    {
                        Vector3 to = LeftWrist(wt, gl) + wrot * new Vector3(0f, 0f, pd) - m_ShoulderL.position;
                        float over = to.magnitude - m_ArmReach * (1f + 0.04f * m_ProneW);
                        if (over > 0f) shift -= to.normalized * over;
                    }
                    Vector3 tr = (m_TR != null ? m_TR.position : wt.TransformPoint(gr.wrist)) + shift - m_ShoulderR.position;
                    float overR = tr.magnitude - m_ArmReach;
                    if (overR > 0f) shift -= tr.normalized * overR;
                    if (shift.sqrMagnitude < 1e-8f) break;
                    wpos += shift; wt.position = wpos;
                }
            }

            Vector3 wristR = m_TR != null ? m_TR.position : wt.TransformPoint(gr.wrist);
            Quaternion goalR = m_TR != null ? m_TR.rotation : wrot * gr.rotation;
            m_RHand.SetPositionAndRotation(wristR, goalR);
            m_RHandRig.SetPositionAndRotation(wristR, goalR * m_RestLocalR);
            RightGoalRotation = goalR;

            m_LeftOnMagazine = false;
            if (two)
            {
                Vector3 lp = LeftWrist(wt, gl) + wrot * new Vector3(0f, 0f, pd);
                Quaternion lq = m_TL != null ? m_TL.rotation : wrot * gl.rotation;
                if (ra > 0f && gm != null)
                {
                    Vector3 mp = (m_TM != null ? m_TM.position : wt.TransformPoint(gm.wrist)) + wrot * (gp.magazinePull * (rd * k));
                    Quaternion mq = m_TM != null ? m_TM.rotation : wrot * gm.rotation;
                    lp = Vector3.Lerp(lp, mp, ra); lq = Quaternion.Slerp(lq, mq, ra);
                    m_LeftOnMagazine = ra > 0.5f;
                }
                if (rk > 0f && m_Hips != null)
                {
                    // yedek şarjör kesesi: sol kalça önü
                    Vector3 pp = m_Hips.position + yawW * (gp.pouchOffset * k);
                    Quaternion pq = yawW * Quaternion.Euler(51.6f, 28.6f, -11.5f) * (gm != null ? gm.rotation : gl.rotation);
                    lp = Vector3.Lerp(lp, pp, rk); lq = Quaternion.Slerp(lq, pq, rk * 0.55f);
                }
                m_LHand.SetPositionAndRotation(lp, lq);
                m_LHandRig.SetPositionAndRotation(lp, lq * m_RestLocalL);
                LeftGoalRotation = lq;
            }

            // ---- dirsek ipuçları
            if (m_HaveShoulders)
            {
                // yatarken dirsekler yana açılır (yere dayanır), geriye gitmez
                Vector3 rh = gp.rightElbowHint, lh = gp.leftElbowHint;
                rh.x *= Mathf.Lerp(1f, 1.21f, m_ProneW); lh.x *= Mathf.Lerp(1f, 1.5f, m_ProneW);
                rh.z *= 1f - m_ProneW; lh.z *= 1f - m_ProneW;
                m_RHint.position = m_ShoulderR.position + yawW * (rh * k);
                m_LHint.position = m_ShoulderL.position + yawW * (lh * k);
            }

            // ---- IK ağırlıkları: silah değişimi, Animation Event'ler ve sırta alma ile denetlenir
            float rTarget = (1f - m_SwitchW) * m_EventR;
            float lTarget = two ? (1f - m_SwitchW) * m_EventL : 0f;
            if (haveBack) { rTarget *= 1f - SS(0.35f, 0.8f, m_BackW); lTarget *= 1f - SS(0.02f, 0.4f, m_BackW); }
            else if (handsFree) { rTarget = 0f; lTarget = 0f; }
            m_RightW = first ? rTarget : Mathf.MoveTowards(m_RightW, rTarget, dt * 8f);
            m_LeftW = first ? lTarget : Mathf.MoveTowards(m_LeftW, lTarget, dt * 8f);
            m_FingerR = m_RightW; m_FingerL = m_LeftW;
            m_Trigger = Mathf.MoveTowards(m_Trigger, aiming && !reloading ? 1f : 0f, dt * 10f);
        }

        Vector3 LeftWrist(Transform wt, HandGrip gl) => m_TL != null ? m_TL.position : wt.TransformPoint(gl.wrist);

        /// <summary>Üçüncü şahıs: dipçik omuz cebinde (tabanca kol boyu kadar ileride), deparda göğüs önünde çapraz.</summary>
        void PlaceThirdPerson(WeaponModel w, WeaponGripProfile gp, float k, bool pistol, bool first, float dt, out Vector3 wpos, out Quaternion wrot, out float yawDeg)
        {
            CharacterGripMetrics mt = Metrics;
            Quaternion rootRot = transform.rotation, rootInv = Quaternion.Inverse(rootRot);

            // gövde (kök uzayı): önceki karenin animasyon + IK sonrası pozu
            Vector3 chestL = m_Chest != null ? transform.InverseTransformPoint(m_Chest.position) : new Vector3(0f, 1.3f * k, 0f);
            Quaternion chestD = m_Chest != null ? rootInv * m_Chest.rotation * Quaternion.Inverse(m_RestChest) : Quaternion.identity;
            Vector3 headL = m_Head != null ? transform.InverseTransformPoint(m_Head.position) : chestL + Vector3.up * 0.25f;
            Quaternion headD = m_Head != null ? rootInv * m_Head.rotation * Quaternion.Inverse(m_RestHead) : Quaternion.identity;
            Vector3 shR = m_HaveShoulders ? transform.InverseTransformPoint(m_ShoulderR.position) : chestL + new Vector3(0.17f, 0.08f, 0f);
            Vector3 shL = m_HaveShoulders ? transform.InverseTransformPoint(m_ShoulderL.position) : chestL + new Vector3(-0.17f, 0.08f, 0f);

            // nişan yönü: yükseliş nişandan, sapma gövdeye göre sınırlı
            Vector3 pocket = chestL + chestD * (mt.shoulderPocket * k);
            Vector3 toAim = rootInv * (aimPoint - transform.TransformPoint(pocket));
            if (toAim.sqrMagnitude < 4f) toAim = Vector3.forward;
            toAim.Normalize();
            float pitchUp = Mathf.Clamp(Mathf.Asin(Mathf.Clamp(toAim.y, -0.95f, 0.95f)) * Mathf.Rad2Deg, -55f, 55f);
            float yaw = Mathf.Clamp(Mathf.Atan2(toAim.x, toAim.z) * Mathf.Rad2Deg, -50f, 50f);
            m_YawS = first ? yaw : Mathf.LerpAngle(m_YawS, yaw, 1f - Mathf.Exp(-20f * dt));
            yawDeg = m_YawS;
            float pt = pitchUp * m_PitchW;
            Quaternion yawQ = Quaternion.Euler(0f, m_YawS, 0f);

            // yatarken omuz cebi: omuz ekleminin önü
            if (m_ProneW > 0.001f) pocket = Vector3.Lerp(pocket, shR + yawQ * (new Vector3(-0.045f, 0.05f, 0.125f) * k), m_ProneW);

            // deparda silah göğüsle birlikte salınır
            float gy = 0f;
            if (m_DepW > 0.01f)
            {
                Vector3 cf = chestD * Vector3.forward;
                gy = Mathf.Clamp(Mathf.DeltaAngle(m_YawS, Mathf.Atan2(cf.x, cf.z) * Mathf.Rad2Deg), -40f, 40f) * 0.8f * m_DepW;
            }
            Quaternion rot = Quaternion.Euler(m_Pose.euler.x - pt, m_Pose.euler.y + m_YawS + gy, m_Pose.euler.z);

            Vector3 anchor, anchorLocal, portPoint = Vector3.zero; float portZ = 0f; bool port = false;
            if (pistol)
            {
                // tabanca: kabza göz hizasının altında, kol boyuna göre ileride
                Vector3 neck = m_Neck != null ? transform.InverseTransformPoint(m_Neck.position) : chestL + Vector3.up * 0.12f;
                float eyeY = headL.y + mt.eye.y * k * 0.9f;
                Vector3 fwd = Quaternion.Euler(-pt, 0f, 0f) * new Vector3(0f, 0f, m_ArmLen * 0.80f * m_Pose.offset.z);
                anchor = new Vector3(neck.x, eyeY - (m_SightLocal.y - m_GripLocal.y) * k, neck.z) + yawQ * fwd + yawQ * new Vector3(m_Pose.offset.x * k, m_Pose.offset.y * k, 0f);
                anchorLocal = m_GripLocal;
            }
            else
            {
                anchor = pocket + yawQ * (m_Pose.offset * k);
                if (m_NisW > 0.01f)
                {
                    // nişangâh göz hizasına yaklaşır; yüz silahın içine girmez (silah yanağın sağında kalır)
                    Vector3 eye = headL + headD * (mt.eye * k);
                    anchor.y += Mathf.Clamp(eye.y - (anchor.y + (m_SightLocal.y - m_StockLocal.y) * k), -0.05f, 0.05f) * m_NisW;
                    Vector3 left = yawQ * Vector3.left;
                    float kay = Vector3.Dot(headL - anchor, left) - Mathf.Lerp(0.05f, 0.075f, m_ProneW);
                    if (kay < 0f) anchor += left * (Mathf.Max(kay, -0.09f) * m_NisW);
                }
                if (m_DepW > 0.01f && gp.portArms && m_Grip.left.valid)
                {
                    // depar: iki omuza göre kurulur (sol el sol omzun önünde, dipçik sağ belin önünde) → her kol boyunda ulaşılır
                    float sc = m_ArmLen / 0.54f, f = gp.portArmsForward;
                    Vector3 lp = shL + yawQ * (new Vector3(-0.03f, -0.21f, 0.27f + f) * sc);
                    Vector3 bp = shR + yawQ * (new Vector3(0.05f, -0.43f, 0.17f + f) * sc);
                    Vector3 b = (lp - bp).normalized;
                    Quaternion pr = Quaternion.Euler(Mathf.Asin(Mathf.Clamp(-b.y, -1f, 1f)) * Mathf.Rad2Deg, Mathf.Atan2(b.x, b.z) * Mathf.Rad2Deg, m_Pose.euler.z);
                    rot = Quaternion.Slerp(rot, pr, m_DepW);
                    portPoint = lp - b * (0.105f * k);
                    portZ = (m_Grip.left.wrist.z + m_GripLocal.z) * 0.5f;
                    port = true;
                }
                anchorLocal = m_StockLocal;
            }

            // geri tepme, şarjör eğimi, silah değiştirme
            anchor += rot * m_RecoilPos;
            rot *= Quaternion.Euler(m_RecoilRot);
            if (m_ReloadW > 0.001f)
            {
                rot *= Quaternion.Euler(gp.reloadEuler * m_ReloadW);
                anchor += yawQ * (gp.reloadOffset * (m_ReloadW * k));
            }
            if (m_SwitchW > 0.001f)
            {
                anchor += yawQ * (new Vector3(0f, -0.25f, -0.05f) * m_SwitchW);
                rot *= Quaternion.Euler(35f * m_SwitchW, 0f, 0f);
            }

            // duvara yaklaşınca namlu aşağı (alçak hazır) iner
            float len = Mathf.Max(0.2f, (m_MuzzleLocal.z - anchorLocal.z) * k + 0.08f);
            Vector3 fw = rootRot * (Quaternion.Euler(-pt, m_YawS, 0f) * Vector3.forward);
            float lowTarget = 0f;
            if (!lobbyPose && Physics.SphereCast(transform.TransformPoint(anchor), wallCheckRadius, fw, out RaycastHit hit, len, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore))
                lowTarget = Mathf.Clamp01(1f - (hit.distance - 0.15f) / Mathf.Max(0.05f, len - 0.15f));
            m_LowerW = Mathf.MoveTowards(m_LowerW, lowTarget, dt * 5f);
            if (m_LowerW > 0.001f) rot *= Quaternion.Euler(new Vector3(45f, -18f, 0f) * m_LowerW);

            Vector3 origin = anchor - rot * (anchorLocal * k);
            if (port) origin = Vector3.Lerp(origin, portPoint - rot * (new Vector3(0f, m_StockLocal.y, portZ) * k), m_DepW);

            // yatarken silah zemine girmez
            if (m_ProneW > 0.5f)
            {
                float mn = 9f;
                for (int i = 0; i < 2; i++)
                    for (int j = 0; j < 2; j++)
                        mn = Mathf.Min(mn, (rot * (new Vector3(0f, w.boundsMin.y, (i == 0 ? w.boundsMin.z : w.boundsMax.z) * (j == 0 ? 1f : 0.5f)) * k)).y);
                if (origin.y + mn < 0.012f) origin.y = 0.012f - mn;
            }

            // dipçik/gövde göğse girmez: karakterin ölçülmüş ön yüzeyine göre öne itilir
            if (m_ProneW < 0.98f && mt.HasFront)
            {
                float g = 0f; Quaternion chestInv = Quaternion.Inverse(chestD);
                for (int i = 0; i < m_Inner.Length; i++)
                {
                    Vector4 n = m_Inner[i];
                    Vector3 c = chestInv * (origin + rot * (new Vector3(n.x, n.y, n.z) * k) - chestL) / k;
                    if (c.z <= -0.12f) continue;
                    float s = mt.FrontSurface(c.x, c.y);
                    if (s > -5f) g = Mathf.Max(g, s + n.w + 0.035f * m_DepW - c.z);
                }
                if (g > 0f) origin += chestD * new Vector3(0f, 0f, Mathf.Min(g, 0.22f) * k * (1f - m_ProneW));
            }

            wpos = transform.TransformPoint(origin);
            wrot = rootRot * rot;
        }

        /// <summary>Birinci şahıs: silah kameraya göre durur, nişanda gez kamera eksenindedir; eller yine bağlantı noktalarındadır.</summary>
        void PlaceFirstPerson(WeaponModel w, float k, float speed, float dt, out Vector3 wpos, out Quaternion wrot, out float yawDeg)
        {
            WeaponPoseProfile p = w.pose != null ? w.pose : (w.pose = ScriptableObject.CreateInstance<WeaponPoseProfile>());
            m_BobPhase += dt * Mathf.Lerp(0f, 11f, Mathf.Clamp01(speed / 5f)) + dt * 1.2f;
            float bobAmp = p.bobAmount * Mathf.Clamp01(speed / 4f) * (1f - m_AimW * 0.8f) + 0.0015f;

            Vector3 hipE = p.fppHipEuler;
            Quaternion rotL = Quaternion.Euler(Vector3.Lerp(hipE, hipE + p.sprintEuler, m_SprintW));
            // eski profiller kabzaya göre yazılmıştı: kabza noktası o konuma gelir
            Vector3 gripPos = Vector3.Lerp(p.fppHipPosition, p.fppHipPosition + (p.sprintPosition - p.hipPosition), m_SprintW);
            Vector3 posL = gripPos - rotL * (m_GripLocal * k);
            posL = Vector3.Lerp(posL, new Vector3(0f, 0f, p.fppAdsEyeDistance) - m_SightLocal * k, m_AimW);
            rotL = Quaternion.Slerp(rotL, Quaternion.identity, m_AimW);
            posL += p.reloadWeaponOffset * m_ReloadW + new Vector3(0f, -0.25f, -0.05f) * m_SwitchW;
            rotL *= Quaternion.Euler(p.reloadWeaponEuler * m_ReloadW + new Vector3(35f, 0f, 0f) * m_SwitchW);
            posL += new Vector3(Mathf.Sin(m_BobPhase) * bobAmp, Mathf.Abs(Mathf.Cos(m_BobPhase)) * bobAmp * 1.4f, 0f) + rotL * m_RecoilPos;
            rotL *= Quaternion.Euler(m_RecoilRot);

            UpdateWallLower(fppCamera.position, fppCamera.rotation, posL + rotL * (m_GripLocal * k), dt);
            posL += new Vector3(0f, -0.12f, -0.18f) * m_LowerW;
            rotL *= Quaternion.Euler(new Vector3(-55f, 25f, 0f) * m_LowerW);

            wpos = fppCamera.position + fppCamera.rotation * posL;
            wrot = fppCamera.rotation * rotL;
            Vector3 f = Quaternion.Inverse(transform.rotation) * (fppCamera.rotation * Vector3.forward);
            yawDeg = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
        }

        bool HolsterPose(WeaponModel w, out Vector3 pos, out Quaternion rot)
        {
            pos = default; rot = Quaternion.identity;
            if (sockets == null || m_CurrentSlot < 0) return false;
            Transform s = sockets.Get(SlotSocket((WeaponSlot)m_CurrentSlot));
            if (s == null) return false;
            WeaponPoseProfile p = w.pose;
            pos = s.TransformPoint(p != null ? p.holsterPosition : Vector3.zero);
            rot = s.rotation * (p != null ? Quaternion.Euler(p.holsterEuler) : Quaternion.identity);
            return true;
        }

        /// <summary>
        /// Şarjör değiştirme yolu (t: klibin normalize zamanı). a: sol el ön tutamaktan şarjöre, d: şarjör yuvadan çekili,
        /// k: el kesede, attached: şarjör silahta, visible: şarjör görünür (kesedeyken yenisiyle değişir).
        /// </summary>
        public static void ReloadCurve(WeaponGripProfile gp, float t, out float a, out float d, out float k, out bool attached, out bool visible)
        {
            attached = true; visible = true;
            if (gp.reloadStyle == ReloadStyle.Shell)
            {
                // her fişek: kemer → yükleme ağzı → içeri (4 fişek)
                const float a0 = 0.06f, a1 = 0.92f;
                float u = Mathf.Clamp((t - a0) / (a1 - a0), 0f, 0.9999f) * 4f;
                int i = (int)u; float s = u - i;
                a = SS(0f, a0 + 0.06f, t) * (1f - SS(0.92f, 1f, t));
                k = (i == 0 ? SS(0f, 0.34f, s) : 1f) * (1f - SS(0.42f, 0.74f, s));
                if (i > 0 && s < 0.3f) k = SS(0f, 0.28f, s);
                d = 1f - SS(0.72f, 0.92f, s);
                return;
            }
            float off = gp.reloadLeftOff, mo = gp.reloadMagOut, po = gp.reloadAtPouch, mi = gp.reloadMagIn, on = gp.reloadLeftOn;
            a = SS(off - 0.08f, off + 0.05f, t) * (1f - SS(on - 0.06f, on + 0.07f, t));
            d = SS(mo - 0.06f, mo + 0.06f, t) * (1f - SS(mi - 0.06f, mi + 0.05f, t));
            k = SS(po - 0.20f, po - 0.04f, t) * (1f - SS(po + 0.04f, po + 0.20f, t));
            attached = t < mo - 0.06f || t > mi + 0.05f;
            visible = Mathf.Abs(t - po) >= 0.07f;
        }

        /// <summary>IK'den sonra: çıkarılmış şarjör sol ele yapışık gider.</summary>
        void LateUpdateGrip()
        {
            if (m_Mag == null || m_Current == null) return;
            bool detach = m_MagWantDetach && m_Grip != null && m_Grip.magazine.valid && m_HandBoneL != null && m_LeftW > 0.5f;
            if (detach)
            {
                HandGrip gm = m_Grip.magazine;
                Quaternion handRest = gm.rotation * m_RestLocalL;   // el şarjördeyken, silah uzayında
                Quaternion inv = Quaternion.Inverse(handRest);
                Vector3 relPos = inv * (m_MagRestPos - gm.wrist);
                Quaternion relRot = inv * m_MagRestRot;
                m_Mag.SetPositionAndRotation(m_HandBoneL.position + m_HandBoneL.rotation * (relPos * m_GripScale), m_HandBoneL.rotation * relRot);
                MagazineDetached = true;
            }
            else if (MagazineDetached)
            {
                m_Mag.localPosition = m_MagLocalPos; m_Mag.localRotation = m_MagLocalRot;
                MagazineDetached = false;
            }
            if (m_Mag.gameObject.activeSelf != m_MagVisible) m_Mag.gameObject.SetActive(m_MagVisible);
        }
    }
}
