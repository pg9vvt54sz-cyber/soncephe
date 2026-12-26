using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Character
{
    /// <summary>Animator parametre isimleri. SCAnimatorBuilder (editör) aynı isimleri kullanır.</summary>
    public static class SCAnim
    {
        public const string P_MoveX = "MoveX", P_MoveZ = "MoveZ", P_Speed = "Speed", P_LocoMul = "LocoMul";
        public const string P_Stance = "Stance", P_Grounded = "Grounded", P_VertSpeed = "VertSpeed", P_Mode = "Mode", P_Seat = "Seat";
        public const string P_WeaponType = "WeaponType", P_Aim = "Aim", P_Sprint = "Sprint", P_Lean = "Lean";
        /// <summary>Silah türü (SonCephe.Weapons.GripType): türe özel şarjör değiştirme durumlarını seçer.</summary>
        public const string P_GripType = "GripType";
        public static readonly int GripType = Animator.StringToHash(P_GripType);
        public const string T_Jump = "Jump", T_Reload = "Reload", T_Switch = "Switch", T_Knife = "KnifeAttack", T_Throw = "Throw";
        public const string T_Hit = "Hit", T_LookAround = "LookAround", T_Fire = "Fire", T_Revive = "Revive";
        public const string P_DeathType = "DeathType";
        // Animasyon kütüphanesi (Quaternius CC0 + CMU mocap) ile gelenler
        /// <summary>Hasar tepkisi çeşitleri (Variant): hasarın geldiği yön ya da baş.</summary>
        public const int HitFront = 0, HitBack = 1, HitLeft = 2, HitRight = 3, HitHead = 4;
        public const string P_AimPitch = "AimPitch", P_Variant = "Variant", P_UseType = "UseType", P_EmoteId = "EmoteId";
        public const string P_Reviving = "Reviving", P_ClimbSpeed = "ClimbSpeed";
        /// <summary>Yalnız SC_Ali: tırmanma türü (ClimbKind) ve kaydın oynatılacak yeri (0..1).</summary>
        public const string P_ClimbType = "ClimbType", P_ClimbTime = "ClimbTime";
        public static readonly int ClimbType = Animator.StringToHash(P_ClimbType), ClimbTime = Animator.StringToHash(P_ClimbTime);
        /// <summary>Şarjör değiştirme durumlarının hız çarpanı: klip, silahın şarjör süresine (GunStats.reloadTime) eşlenir.</summary>
        public const string P_ReloadSpeed = "ReloadSpeed";
        public static readonly int ReloadSpeed = Animator.StringToHash(P_ReloadSpeed);
        public const string T_Use = "Use", T_Emote = "Emote", T_Roll = "Roll";
        // Köpek
        public const string P_Sit = "Sit", T_Bark = "Bark";

        public static readonly int MoveX = Animator.StringToHash(P_MoveX), MoveZ = Animator.StringToHash(P_MoveZ);
        public static readonly int Speed = Animator.StringToHash(P_Speed), LocoMul = Animator.StringToHash(P_LocoMul);
        public static readonly int StanceP = Animator.StringToHash(P_Stance), Grounded = Animator.StringToHash(P_Grounded);
        public static readonly int VertSpeed = Animator.StringToHash(P_VertSpeed), ModeP = Animator.StringToHash(P_Mode), Seat = Animator.StringToHash(P_Seat);
        public static readonly int WeaponType = Animator.StringToHash(P_WeaponType), Aim = Animator.StringToHash(P_Aim);
        public static readonly int Sprint = Animator.StringToHash(P_Sprint), Lean = Animator.StringToHash(P_Lean);
        public static readonly int Jump = Animator.StringToHash(T_Jump), Reload = Animator.StringToHash(T_Reload), Switch = Animator.StringToHash(T_Switch);
        public static readonly int Knife = Animator.StringToHash(T_Knife), Throw = Animator.StringToHash(T_Throw), Hit = Animator.StringToHash(T_Hit);
        public static readonly int LookAround = Animator.StringToHash(T_LookAround), Fire = Animator.StringToHash(T_Fire), Revive = Animator.StringToHash(T_Revive);
        public static readonly int DeathType = Animator.StringToHash(P_DeathType);
        public static readonly int AimPitch = Animator.StringToHash(P_AimPitch), Variant = Animator.StringToHash(P_Variant);
        public static readonly int UseType = Animator.StringToHash(P_UseType), EmoteId = Animator.StringToHash(P_EmoteId);
        public static readonly int Reviving = Animator.StringToHash(P_Reviving), ClimbSpeed = Animator.StringToHash(P_ClimbSpeed);
        public static readonly int Use = Animator.StringToHash(T_Use), Emote = Animator.StringToHash(T_Emote), Roll = Animator.StringToHash(T_Roll);

        /// <summary>UseType değerleri (üst gövde eylemleri).</summary>
        public const int UsePickup = 0, UseHeal = 1, UseLoot = 2, UseDoor = 3;
        /// <summary>EmoteId değerleri.</summary>
        public const int EmoteDance = 0, EmoteYes = 1, EmoteFoldArms = 2, EmoteWave = 3, EmoteVictory = 4, EmoteChicken = 5, EmoteSalsa = 6, EmoteCartwheel = 7, EmoteDrink = 8;
        /// <summary>Tırmanma klibinin süresi (sn, Climb_1m). Hız çarpanı = bu / gerçek tırmanma süresi.</summary>
        public const float ClimbClipLength = 0.667f;
        public static readonly int Sit = Animator.StringToHash(P_Sit), Bark = Animator.StringToHash(T_Bark);

        // Durum etiketleri (üst gövde katmanı)
        public const string TagReload = "Reload", TagSwitch = "Switch", TagAction = "Action";
        public static readonly int TagReloadHash = Animator.StringToHash(TagReload);
        public static readonly int TagSwitchHash = Animator.StringToHash(TagSwitch);
        public static readonly int TagActionHash = Animator.StringToHash(TagAction);

        /// <summary>Yalnız SC_Ali: temel katmandaki ayakta/çömelme/yatma durumları; üst gövde katmanı yalnız bunlarda açılır.</summary>
        public const string TagLocomotion = "Yurume";
        public static readonly int TagLocomotionHash = Animator.StringToHash(TagLocomotion);

        public const int BaseLayer = 0, UpperLayer = 1;
        /// <summary>Yalnız SC_Ali: gövde ve baş (AliGovde).</summary>
        public const int AliTorsoLayer = 2;
    }

    /// <summary>Animator'da olmayan parametreye yazmayı sessizce atlar (zombi/köpek kontrolcüleri daha az parametre içerir).</summary>
    public sealed class AnimatorParams
    {
        readonly Animator m_Animator;
        readonly HashSet<int> m_Has = new HashSet<int>();

        public AnimatorParams(Animator a)
        {
            m_Animator = a;
            if (a != null && a.runtimeAnimatorController != null)
                foreach (var p in a.parameters) m_Has.Add(p.nameHash);
        }

        public bool Has(int h) => m_Has.Contains(h);
        public void Float(int h, float v) { if (m_Has.Contains(h)) m_Animator.SetFloat(h, v); }
        public void Float(int h, float v, float damp, float dt) { if (m_Has.Contains(h)) m_Animator.SetFloat(h, v, damp, dt); }
        public void Int(int h, int v) { if (m_Has.Contains(h)) m_Animator.SetInteger(h, v); }
        public void Bool(int h, bool v) { if (m_Has.Contains(h)) m_Animator.SetBool(h, v); }
        public void Trigger(int h) { if (m_Has.Contains(h)) m_Animator.SetTrigger(h); }
        public void ResetTrigger(int h) { if (m_Has.Contains(h)) m_Animator.ResetTrigger(h); }
    }
}
