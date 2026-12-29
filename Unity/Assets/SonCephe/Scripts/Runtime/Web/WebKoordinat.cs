using UnityEngine;

namespace SonCephe.Web
{
    /// <summary>
    /// Web oyununun ve sunucunun eksen düzeni (sağ el, +Z ön) ile Unity'nin düzeni (sol el, +Z ön) arasındaki TEK dönüşüm: x'in işareti değişir.
    /// Sunucudan gelen ve sunucuya giden her konum, yön ve açı buradan geçer; başka yerde işaret çevrilmez.
    /// </summary>
    public static class WebKoordinat
    {
        public static Vector3 Nokta(float x, float y, float z) => new Vector3(-x, y, z);
        public static Vector3 Nokta(Vector3 v) => new Vector3(-v.x, v.y, v.z);
        public static Quaternion Donus(float x, float y, float z, float w) => new Quaternion(x, -y, -z, w);
        public static Quaternion Donus(Quaternion q) => new Quaternion(q.x, -q.y, -q.z, q.w);

        /// <summary>Web'de radyan (y ekseni, sağ el) → Unity'de derece.</summary>
        public static float Yon(float rad) => -rad * Mathf.Rad2Deg;
        /// <summary>Unity'de derece → web'de radyan.</summary>
        public static float WebYon(float derece) => -derece * Mathf.Deg2Rad;

        public static Matrix4x4 Matris(Matrix4x4 m)
        {
            m.m01 = -m.m01; m.m02 = -m.m02; m.m03 = -m.m03;
            m.m10 = -m.m10; m.m20 = -m.m20; m.m30 = -m.m30;
            return m;
        }
    }
}
