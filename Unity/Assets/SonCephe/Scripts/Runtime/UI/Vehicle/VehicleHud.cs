using System.Text;
using SonCephe.Vehicles;
using UnityEngine;
using UnityEngine.UI;

namespace SonCephe.UI
{
    /// <summary>
    /// Araç göstergeleri (yalnız yerel oyuncu araçtayken görünür): hız (km/s), yakıt, dayanıklılık ve hasar durumu,
    /// helikopter/uçakta yükseklik, rotor ve gaz kolu, perdövites uyarısı, araç silahı ısısı ve roket sayısı,
    /// koltuk listesi (kim nerede), kısa mesajlar ve tuş ipuçları. Göstergeler saniyede 10 kez yenilenir.
    /// </summary>
    public class VehicleHud : MonoBehaviour
    {
        public static VehicleHud Instance { get; private set; }

        RectTransform m_Root, m_HealthFill, m_FuelFill, m_HeatFill;
        Text m_Speed, m_SpeedUnit, m_Name, m_Health, m_Fuel, m_Cond, m_Alt, m_Seats, m_Msg, m_Hint, m_Weapon, m_Warn;
        GameObject m_HeatRow;
        float m_Refresh;
        readonly StringBuilder m_Sb = new StringBuilder(256);

        void Awake()
        {
            Instance = this;
            Build();
            m_Root.gameObject.SetActive(false);
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        void Build()
        {
            var safe = UIKit.Canvas("AracHUD_Tuval", 12, transform);
            // sağ alt, ateş butonlarının üstü (mobil düzen Aşama 8'de taşınabilir)
            m_Root = UIKit.Rect(safe, "AracPaneli", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-40f, 300f), new Vector2(430f, 330f), new Vector2(1f, 0f));
            var bg = m_Root.gameObject.AddComponent<Image>();
            bg.sprite = UIKit.White; bg.color = UIKit.Dark; bg.raycastTarget = false;
            UIKit.Img(m_Root, "UstCizgi", UIKit.Gold, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -2f), new Vector2(0f, 4f));

            m_Name = UIKit.Txt(m_Root, "Ad", "", 24, TextAnchor.UpperLeft, UIKit.Gold, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -22f), new Vector2(-28f, 30f), true);
            m_Speed = UIKit.Txt(m_Root, "Hiz", "0", 64, TextAnchor.MiddleLeft, UIKit.TextCol, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(105f, -78f), new Vector2(180f, 70f), true);
            m_SpeedUnit = UIKit.Txt(m_Root, "HizBirim", "km/s", 22, TextAnchor.LowerLeft, UIKit.TextCol, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(225f, -88f), new Vector2(80f, 30f));
            m_Alt = UIKit.Txt(m_Root, "Yukseklik", "", 22, TextAnchor.MiddleRight, UIKit.TextCol, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-100f, -78f), new Vector2(180f, 60f));

            m_Health = UIKit.Txt(m_Root, "CanYazi", "DAYANIKLILIK", 18, TextAnchor.MiddleLeft, UIKit.TextCol, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -128f), new Vector2(-28f, 24f));
            m_HealthFill = UIKit.Bar(m_Root, "Can", new Color(0.35f, 0.85f, 0.4f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -152f), new Vector2(-28f, 14f));
            m_Fuel = UIKit.Txt(m_Root, "YakitYazi", "YAKIT", 18, TextAnchor.MiddleLeft, UIKit.TextCol, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -176f), new Vector2(-28f, 24f));
            m_FuelFill = UIKit.Bar(m_Root, "Yakit", UIKit.Gold, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -200f), new Vector2(-28f, 14f));
            m_Cond = UIKit.Txt(m_Root, "Durum", "", 18, TextAnchor.MiddleRight, UIKit.TextCol, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -128f), new Vector2(-28f, 24f), true);

            m_HeatRow = UIKit.Rect(m_Root, "SilahSatiri", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -228f), new Vector2(-28f, 26f)).gameObject;
            m_Weapon = UIKit.Txt(m_HeatRow.transform, "Silah", "", 17, TextAnchor.MiddleLeft, UIKit.TextCol, new Vector2(0f, 0f), new Vector2(0.6f, 1f), Vector2.zero, Vector2.zero);
            m_HeatFill = UIKit.Bar(m_HeatRow.transform, "Isi", new Color(1f, 0.55f, 0.2f), new Vector2(0.6f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(0f, 12f));

            m_Seats = UIKit.Txt(m_Root, "Koltuklar", "", 17, TextAnchor.UpperLeft, UIKit.TextCol, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 50f), new Vector2(-28f, 84f));
            // ipuçları panelin üstünde, yukarı doğru satır satır
            m_Hint = UIKit.Txt(m_Root, "Ipucu", "", 16, TextAnchor.LowerLeft, new Color(0.8f, 0.8f, 0.76f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 40f), new Vector2(-8f, 70f));

            m_Warn = UIKit.Txt(safe, "AracUyari", "", 40, TextAnchor.MiddleCenter, UIKit.Red, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 200f), new Vector2(900f, 60f), true);
            m_Msg = UIKit.Txt(safe, "AracMesaj", "", 28, TextAnchor.MiddleCenter, UIKit.Gold, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 140f), new Vector2(900f, 40f), true);
        }

        void Update()
        {
            var it = VehicleInteractor.Local;
            // mesajlar araç dışında da görünür (ör. "Araç dolu")
            bool msg = it != null && Time.time - it.LastMessageTime < 2f;
            m_Msg.text = msg ? it.LastMessage : "";

            var v = it != null ? it.Current : null;
            bool show = v != null;
            if (m_Root.gameObject.activeSelf != show) m_Root.gameObject.SetActive(show);
            if (!show) { m_Warn.text = ""; return; }

            m_Refresh -= Time.unscaledDeltaTime;
            if (m_Refresh > 0f) return;
            m_Refresh = 0.1f;
            Refresh(it, v);
        }

        void Refresh(VehicleInteractor it, Vehicle v)
        {
            m_Name.text = v.spec.displayName;
            m_Speed.text = Mathf.RoundToInt(v.SpeedKmh).ToString();
            float hp = v.Health / v.MaxHealth;
            UIKit.SetBar(m_HealthFill, hp);
            m_HealthFill.GetComponent<Image>().color = hp > 0.5f ? new Color(0.35f, 0.85f, 0.4f) : hp > 0.2f ? new Color(0.95f, 0.7f, 0.2f) : UIKit.Red;
            m_Health.text = "DAYANIKLILIK " + Mathf.CeilToInt(v.Health) + "/" + Mathf.CeilToInt(v.MaxHealth);
            UIKit.SetBar(m_FuelFill, v.Fuel / v.FuelCapacity);
            m_Fuel.text = "YAKIT " + v.Fuel.ToString("0") + " L  (~" + VehicleMath.RangeKm(v.Fuel, v.spec.fuelPerKm).ToString("0") + " km)";
            var c = v.Condition;
            m_Cond.text = VehicleMath.ConditionText(c);
            m_Cond.color = c == VehicleCondition.Intact ? UIKit.TextCol : c == VehicleCondition.Damaged ? new Color(0.95f, 0.7f, 0.2f) : UIKit.Red;

            // hava araçları
            m_Sb.Clear();
            if (v.IsAircraft)
            {
                m_Sb.Append("YÜKSEKLİK ").Append(Mathf.RoundToInt(v.Altitude)).Append(" m");
                if (v is HelicopterVehicle h) m_Sb.Append("\nROTOR %").Append(Mathf.RoundToInt(h.Rotor01 * 100f));
                if (v is AirplaneVehicle a) m_Sb.Append("\nGAZ %").Append(Mathf.RoundToInt(a.Throttle01 * 100f));
            }
            else if (v is WheeledVehicle w) m_Sb.Append(w.Gear < 0 ? "GERİ" : w.Gear == 0 ? "BOŞ" : "İLERİ");
            m_Alt.text = m_Sb.ToString();

            // uyarılar
            string warn = "";
            if (c == VehicleCondition.Burning) warn = "ARAÇ YANIYOR! HEMEN İN";
            else if (v is AirplaneVehicle ap && ap.IsStalled) warn = "PERDÖVİTES! BURNU İNDİR";
            else if (v.Fuel <= 0f) warn = "YAKIT BİTTİ";
            else if (v.Fuel / v.FuelCapacity < 0.1f) warn = "YAKIT AZ";
            m_Warn.text = warn;

            // silah
            int seat = it.CurrentSeat;
            var wp = v.Weapon;
            bool gun = wp != null && wp.CanOperate(seat, out _);
            if (m_HeatRow.activeSelf != gun) m_HeatRow.SetActive(gun);
            if (gun)
            {
                m_Sb.Clear();
                m_Sb.Append(wp.displayName);
                if (wp.rockets) m_Sb.Append("  Roket: ").Append(wp.RocketsLeft);
                if (wp.Overheated) m_Sb.Append("  AŞIRI ISINDI");
                m_Weapon.text = m_Sb.ToString();
                UIKit.SetBar(m_HeatFill, wp.Heat01);
            }

            // koltuklar
            m_Sb.Clear();
            for (int i = 0; i < v.SeatCount; i++)
            {
                if (i > 0) m_Sb.Append(i % 2 == 0 ? "\n" : "    ");
                m_Sb.Append(i == seat ? "> " : "  ").Append(i + 1).Append(' ').Append(Vehicle.RoleName(v.SeatRoleOf(i))).Append(": ").Append(v.OccupantName(i));
            }
            m_Seats.text = m_Sb.ToString();

            // ipuçları
            bool driver = seat >= 0 && v.SeatRoleOf(seat) == SeatRole.Driver;
            string h1 = "F: İn   1-4: Koltuk   V: Kamera";
            const string nl = "\n";
            if (driver)
            {
                switch (v.spec.kind)
                {
                    case VehicleKind.Helicopter: h1 += nl + "W/S/A/D: Eğim   Q/E: Dön   Shift/Space: Yüksel   Ctrl: Alçal"; break;
                    case VehicleKind.Airplane: h1 += nl + "W/S: Burun   A/D: Yatış   Q/E: Dön   Shift/Ctrl: Gaz   Space: Fren"; break;
                    default: h1 += nl + "Space: El freni   Shift: Turbo"; break;
                }
            }
            if (gun) h1 += nl + (wp.rockets ? "Sol tık: Ateş   Sağ tık: Roket" : "Sol tık: Ateş");
            m_Hint.text = h1;
        }
    }
}
