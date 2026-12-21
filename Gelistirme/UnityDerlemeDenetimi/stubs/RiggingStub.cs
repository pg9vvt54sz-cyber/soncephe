// DERLEME KONTROLU ICIN STUB
using System.Collections.Generic;
namespace UnityEngine.Animations.Rigging {
    public class Rig : MonoBehaviour { public float weight { get; set; } }
    public class RigLayer { public RigLayer(Rig rig, bool active = true) { } public Rig rig => null; public bool active { get; set; } }
    public class RigBuilder : MonoBehaviour { public List<RigLayer> layers { get; set; } = new List<RigLayer>(); public bool Build() => true; public void Clear() { } }
    public struct TwoBoneIKConstraintData {
        public Transform root { get; set; } public Transform mid { get; set; } public Transform tip { get; set; }
        public Transform target { get; set; } public Transform hint { get; set; }
        public float targetPositionWeight { get; set; } public float targetRotationWeight { get; set; } public float hintWeight { get; set; }
        public bool maintainTargetPositionOffset { get; set; } public bool maintainTargetRotationOffset { get; set; }
    }
    public class TwoBoneIKConstraint : MonoBehaviour { TwoBoneIKConstraintData m; public ref TwoBoneIKConstraintData data => ref m; public float weight { get; set; } }
}
