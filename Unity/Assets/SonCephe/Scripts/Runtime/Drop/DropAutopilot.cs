using SonCephe.Character;
using UnityEngine;

namespace SonCephe.Drop
{
    /// <summary>
    /// Havada bir hedefe (takip edilen arkadaş veya yapay zekânın iniş noktası) yönlendirme.
    /// Girişi CharacterMotor'a oyuncu girişi gibi verir; fizik yine motorun serbest düşüş/paraşüt modelindedir.
    /// </summary>
    public static class DropAutopilot
    {
        /// <summary>Serbest düşüş: hedefe dön, mesafeye göre dalış/süzülme.</summary>
        public static void SteerFreefall(CharacterMotor motor, Vector3 target, bool instantFace)
        {
            Vector3 to = target - motor.transform.position; to.y = 0f;
            float dist = to.magnitude;
            if (dist < 0.5f) { motor.SetMoveInput(Vector3.zero, false, false); return; }
            float yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
            motor.FaceYaw(yaw, instantFace);
            float push = Mathf.Clamp01(dist / 40f);
            motor.SetMoveInput(to / dist * push, false, false);
        }

        /// <summary>Paraşüt: yönü yan girişle çevir, uzaksa ileri bas, yakınsa frenle.</summary>
        public static void SteerParachute(CharacterMotor motor, Vector3 target)
        {
            var tr = motor.transform;
            Vector3 to = target - tr.position; to.y = 0f;
            float dist = to.magnitude;
            float desired = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
            float diff = Mathf.DeltaAngle(tr.eulerAngles.y, desired);
            float side = dist < 1f ? 0f : Mathf.Clamp(diff / 35f, -1f, 1f);
            float push = dist > 60f ? 1f : dist > 15f ? 0.35f : -0.6f;
            if (Mathf.Abs(diff) > 100f) push = Mathf.Min(push, 0f);
            Vector3 input = tr.forward * push + tr.right * side;
            motor.SetMoveInput(input, false, false);
        }

        /// <summary>Takip ofseti: hedefin arkasında ve yanında, çarpışmasın.</summary>
        public static Vector3 FollowPoint(Transform leader, int slot)
        {
            float side = slot % 2 == 0 ? 1f : -1f;
            float back = 7f + 4f * (slot / 2);
            return leader.position - leader.forward * back + leader.right * (5f * side);
        }
    }
}
