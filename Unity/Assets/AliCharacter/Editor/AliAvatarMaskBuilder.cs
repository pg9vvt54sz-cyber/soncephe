using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace AliCharacter.EditorTools
{
    public static class AliAvatarMaskBuilder
    {
        public static void Run(List<string> log)
        {
            Make(AliEd.MaskUpper, false); Make(AliEd.MaskNoLegs, true); log.Add("Avatar maskeleri: üst gövde (kol+gövde+baş), bacaksız (geri tepme, eğilme, nişan).");
        }
        static void Make(string path, bool handIK)
        {
            var m = AssetDatabase.LoadAssetAtPath<AvatarMask>(path); if (m == null) { AliEd.Folder(path); m = new AvatarMask(); AssetDatabase.CreateAsset(m, path); }
            for (AvatarMaskBodyPart p = 0; p < AvatarMaskBodyPart.LastBodyPart; p++) m.SetHumanoidBodyPartActive(p, p == AvatarMaskBodyPart.Body || p == AvatarMaskBodyPart.Head || p == AvatarMaskBodyPart.LeftArm || p == AvatarMaskBodyPart.RightArm || p == AvatarMaskBodyPart.LeftFingers || p == AvatarMaskBodyPart.RightFingers || (handIK && (p == AvatarMaskBodyPart.LeftHandIK || p == AvatarMaskBodyPart.RightHandIK))); EditorUtility.SetDirty(m);
        }
    }
}
