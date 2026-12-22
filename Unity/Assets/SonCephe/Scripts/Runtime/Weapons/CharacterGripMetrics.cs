using UnityEngine;

namespace SonCephe.Weapons
{
    /// <summary>Karakterin tutuşu etkileyen vücut ölçüleri (dinlenme pozunda, karakter uzayı, m).</summary>
    [CreateAssetMenu(menuName = "Son Cephe/Karakter Tutuş Ölçüleri", fileName = "Olcu")]
    public class CharacterGripMetrics : ScriptableObject
    {
        public string character = "Erkek";
        [Tooltip("Omuz cebi: dipçiğin yaslandığı nokta, üst göğüs kemiğine göre.")]
        public Vector3 shoulderPocket = new Vector3(0.12f, 0.114f, 0.141f);
        [Tooltip("Göz hizası, baş kemiğine göre.")]
        public Vector3 eye = new Vector3(0.004f, 0.086f, 0.108f);
        public float upperArm = 0.27f;
        public float foreArm = 0.27f;
        public float shoulderHalfWidth = 0.165f;

        [Header("Gövdenin ön yüzeyi (üst göğüs kemiğine göre ızgara; silah gövdeye girmesin diye)")]
        public float frontX0;
        public float frontY0;
        public float frontCell = 0.03f;
        public int frontCols;
        public int frontRows;
        [Tooltip("Her hücrede ön yüzeyin göğüs kemiğine göre ileri uzaklığı (m); -9 = veri yok.")]
        public float[] front = new float[0];

        public float ArmLength => upperArm + foreArm;
        public bool HasFront => front != null && frontCols > 1 && frontRows > 1 && front.Length >= frontCols * frontRows;

        /// <summary>Göğüs kemiği çerçevesinde (x sağ, y yukarı) ön yüzeyin ileri uzaklığı; veri yoksa -9.</summary>
        public float FrontSurface(float x, float y)
        {
            if (!HasFront) return -9f;
            float i = (x - frontX0) / frontCell, j = (y - frontY0) / frontCell;
            if (i < 0f || j < 0f || i >= frontCols - 1 || j >= frontRows - 1) return -9f;
            int a = (int)i, b = (int)j; float u = i - a, v = j - b; int k = b * frontCols + a;
            float p0 = front[k], p1 = front[k + 1], p2 = front[k + frontCols], p3 = front[k + frontCols + 1];
            if (Mathf.Min(Mathf.Min(p0, p1), Mathf.Min(p2, p3)) < -5f) return -9f;
            return (p0 * (1f - u) + p1 * u) * (1f - v) + (p2 * (1f - u) + p3 * u) * v;
        }
    }
}
