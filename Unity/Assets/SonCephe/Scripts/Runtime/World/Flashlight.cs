using UnityEngine;

namespace SonCephe.World
{
    /// <summary>El feneri (L tuşu / HUD butonu): kameraya bağlı spot ışık; gece otomatik hatırlatma yok, oyuncu açar.</summary>
    public class Flashlight : MonoBehaviour
    {
        public Light spot;
        public float range = 38f, angle = 52f, intensity = 6f;
        public bool IsOn => spot != null && spot.enabled;
        public static Flashlight Local { get; private set; }

        void Awake()
        {
            if (spot == null)
            {
                var go = new GameObject("ElFeneri");
                spot = go.AddComponent<Light>();
                spot.type = LightType.Spot; spot.range = range; spot.spotAngle = angle; spot.innerSpotAngle = angle * 0.45f;
                spot.intensity = intensity; spot.color = new Color(1f, 0.95f, 0.85f);
                spot.shadows = LightShadows.Soft;
                spot.enabled = false;
            }
            if (GetComponent<Player.PlayerController>() != null) Local = this;
        }

        void OnDestroy() { if (Local == this) Local = null; if (spot != null) Destroy(spot.gameObject); }

        public void Toggle() { if (spot != null) spot.enabled = !spot.enabled; }

        void LateUpdate()
        {
            if (Core.SCInput.Down(Core.SCAction.Flashlight)) Toggle();
            if (spot == null || !spot.enabled) return;
            var cam = Camera.main;
            if (cam == null) return;
            // kameranın biraz sağ altından (silah/omuz feneri hissi)
            spot.transform.SetPositionAndRotation(cam.transform.position + cam.transform.right * 0.25f - cam.transform.up * 0.2f, cam.transform.rotation);
        }
    }
}
