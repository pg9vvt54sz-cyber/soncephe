using UnityEngine;

namespace AliCharacter
{
    /// <summary>Zeminin cinsi: adım ve mermi sesi buna göre seçilir. Yoksa beton sayılır.</summary>
    public class AliSurface : MonoBehaviour
    {
        public AliGround ground = AliGround.Concrete;
        public static AliGround Of(Collider c) { if (c == null) return AliGround.Concrete; var s = c.GetComponentInParent<AliSurface>(); return s != null ? s.ground : c is TerrainCollider ? AliGround.Grass : AliGround.Concrete; }
    }
}
