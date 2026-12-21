using System.Collections.Generic;
using SonCephe.Combat;
using UnityEngine;

namespace SonCephe.Vehicles
{
    /// <summary>Aracın hasar durumu (HUD ve efektler bu duruma göre).</summary>
    public enum VehicleCondition { Intact = 0, Damaged = 1, Burning = 2, Wrecked = 3 }

    /// <summary>
    /// Araç sisteminin saf hesapları (Unity sahnesi gerektirmez, EditMode testleriyle doğrulanır):
    /// hız dönüşümü, yakıt tüketimi, hasar çarpanları, çarpma hasarı, hasar eşikleri.
    /// </summary>
    public static class VehicleMath
    {
        /// <summary>Can bu oranın altına inince duman çıkar.</summary>
        public const float SmokeThreshold = 0.5f;
        /// <summary>Can bu oranın altına inince araç yanar ve kendiliğinden can kaybeder (sonunda patlar).</summary>
        public const float FireThreshold = 0.2f;
        /// <summary>Yanan araç saniyede en çok canın bu oranı kadar kaybeder.</summary>
        public const float BurnPerSecond = 0.015f;
        /// <summary>Çarpışmada araca giden hasarın içindekilere geçen payı.</summary>
        public const float OccupantCrashShare = 0.08f;
        /// <summary>Bu hızın (m/s, çarpışma normali yönünde) altındaki çarpmalar hasar vermez.</summary>
        public const float CrashSafeSpeed = 6f;
        /// <summary>Yayaya çarpma: bu hızın (m/s) altında hasar yok.</summary>
        public const float PedestrianSafeSpeed = 3f;
        /// <summary>Hareket halindeki araçtan inerken bu hızın (km/s) üstünde düşme hasarı alınır.</summary>
        public const float SafeExitKmh = 30f;

        public static float MsToKmh(float ms) => ms * 3.6f;
        public static float KmhToMs(float kmh) => kmh / 3.6f;

        public static bool IsAircraft(VehicleKind k) => k == VehicleKind.Helicopter || k == VehicleKind.Airplane;
        public static bool IsWheeled(VehicleKind k) => k == VehicleKind.Car || k == VehicleKind.Truck || k == VehicleKind.Armored;

        /// <summary>Gidilen yol (metre) için harcanan yakıt (litre).</summary>
        public static float FuelForDistance(float meters, float fuelPerKm) => Mathf.Max(0f, meters) * 0.001f * Mathf.Max(0f, fuelPerKm);

        /// <summary>Motor çalışırken (duran araçta da) saniyelik yakıt. Hava araçları havada kalmak için sürekli yakar.</summary>
        public static float IdleFuelPerSecond(VehicleKind k, float fuelPerKm)
            => Mathf.Max(0f, fuelPerKm) * (IsAircraft(k) ? 0.02f : 0.002f);

        /// <summary>Kalan yakıtla gidilebilecek yol (km).</summary>
        public static float RangeKm(float fuel, float fuelPerKm) => fuelPerKm <= 0f ? float.PositiveInfinity : Mathf.Max(0f, fuel) / fuelPerKm;

        public static VehicleCondition Condition(float health, float maxHealth)
        {
            if (health <= 0f) return VehicleCondition.Wrecked;
            float r = maxHealth > 0f ? health / maxHealth : 0f;
            if (r <= FireThreshold) return VehicleCondition.Burning;
            if (r <= SmokeThreshold) return VehicleCondition.Damaged;
            return VehicleCondition.Intact;
        }

        public static string ConditionText(VehicleCondition c)
        {
            switch (c)
            {
                case VehicleCondition.Intact: return "Sağlam";
                case VehicleCondition.Damaged: return "Hasarlı";
                case VehicleCondition.Burning: return "YANIYOR!";
                default: return "Kullanılamaz";
            }
        }

        /// <summary>Hasar türüne ve araç türüne göre çarpan: mermi zırhlıya az, patlama hava araçlarına çok işler.</summary>
        public static float DamageMultiplier(VehicleKind kind, DamageType type)
        {
            switch (type)
            {
                case DamageType.Bullet:
                    switch (kind)
                    {
                        case VehicleKind.Armored: return 0.08f;
                        case VehicleKind.Truck: return 0.3f;
                        case VehicleKind.Helicopter:
                        case VehicleKind.Airplane: return 0.4f;
                        default: return 0.35f;
                    }
                case DamageType.Explosion:
                    switch (kind)
                    {
                        case VehicleKind.Armored: return 0.6f;
                        case VehicleKind.Truck: return 1f;
                        case VehicleKind.Helicopter:
                        case VehicleKind.Airplane: return 1.5f;
                        default: return 1.2f;
                    }
                case DamageType.Vehicle: return 1f;
                case DamageType.Fall: return 1f;
                case DamageType.Fire: return 0.5f;
                default: return 0f;   // bıçak, bölge: araca işlemez
            }
        }

        /// <summary>Araca çarpma hasarı (darbe hızı m/s, çarpışma normali yönünde).</summary>
        public static float CollisionDamage(float impactSpeed)
        {
            float v = impactSpeed - CrashSafeSpeed;
            return v <= 0f ? 0f : 6f * Mathf.Pow(v, 1.5f);
        }

        /// <summary>Yayaya araç çarpması hasarı (araç hızının yayaya doğru bileşeni, m/s). ~18 km/s: 9, ~36 km/s: 67, ~54 km/s: 160.</summary>
        public static float PedestrianDamage(float speedToward)
        {
            float v = speedToward - PedestrianSafeSpeed;
            return v <= 0f ? 0f : 3f * Mathf.Pow(v, 1.6f);
        }

        /// <summary>Hareket halindeki araçtan inme hasarı.</summary>
        public static float ExitDamage(float speedKmh) => speedKmh <= SafeExitKmh ? 0f : (speedKmh - SafeExitKmh) * 0.9f;

        /// <summary>Hız arttıkça direksiyon açısı daralır (yüksek hızda savrulmayı önler).</summary>
        public static float SteerAngle(float speedMs, float maxSpeedMs, float lowAngle = 32f, float highAngle = 9f)
            => Mathf.Lerp(lowAngle, highAngle, maxSpeedMs > 0f ? Mathf.Clamp01(Mathf.Abs(speedMs) / maxSpeedMs) : 0f);

        /// <summary>Çekiş kuvveti (N): düşük hızda tam, azami hıza yaklaştıkça azalır, azami hızda sıfır.</summary>
        public static float DriveForce(float maxForce, float speedMs, float maxSpeedMs)
        {
            if (maxSpeedMs <= 0f || speedMs >= maxSpeedMs) return 0f;
            return maxForce * Mathf.Lerp(1f, 0.35f, Mathf.Clamp01(speedMs / maxSpeedMs));
        }
    }

    /// <summary>
    /// Koltuk tablosu: koltuk rolleri ve kimin oturduğu. Saf mantık (sahnesiz test edilir).
    /// Sürücü koltuğu boşsa yeni binen önce sürücü olur; değilse sıradaki boş koltuğa oturur.
    /// </summary>
    public sealed class SeatTable<T> where T : class
    {
        readonly T[] m_Occ;
        readonly SeatRole[] m_Roles;

        public SeatTable(IList<SeatRole> roles)
        {
            int n = roles != null ? roles.Count : 0;
            m_Occ = new T[n];
            m_Roles = new SeatRole[n];
            for (int i = 0; i < n; i++) m_Roles[i] = roles[i];
        }

        public int Count => m_Occ.Length;
        public T this[int i] => i >= 0 && i < m_Occ.Length ? m_Occ[i] : null;
        public SeatRole Role(int i) => m_Roles[i];
        public bool IsFree(int i) => i >= 0 && i < m_Occ.Length && m_Occ[i] == null;

        public int OccupiedCount
        {
            get { int c = 0; for (int i = 0; i < m_Occ.Length; i++) if (m_Occ[i] != null) c++; return c; }
        }

        public int IndexOf(T o)
        {
            if (o == null) return -1;
            for (int i = 0; i < m_Occ.Length; i++) if (ReferenceEquals(m_Occ[i], o)) return i;
            return -1;
        }

        public int FirstIndexOf(SeatRole r)
        {
            for (int i = 0; i < m_Roles.Length; i++) if (m_Roles[i] == r) return i;
            return -1;
        }

        public T Driver { get { int i = FirstIndexOf(SeatRole.Driver); return i >= 0 ? m_Occ[i] : null; } }

        /// <summary>Boş koltuk: preferDriver ise önce sürücü, sonra sıradaki. Hiç yoksa -1.</summary>
        public int FirstFree(bool preferDriver)
        {
            if (preferDriver)
                for (int i = 0; i < m_Roles.Length; i++) if (m_Roles[i] == SeatRole.Driver && m_Occ[i] == null) return i;
            for (int i = 0; i < m_Occ.Length; i++) if (m_Occ[i] == null) return i;
            return -1;
        }

        public bool Assign(T o, int i)
        {
            if (o == null || !IsFree(i) || IndexOf(o) >= 0) return false;
            m_Occ[i] = o;
            return true;
        }

        public bool Release(T o)
        {
            int i = IndexOf(o);
            if (i < 0) return false;
            m_Occ[i] = null;
            return true;
        }

        /// <summary>Oturan kişiyi boş bir koltuğa geçirir.</summary>
        public bool Move(T o, int to)
        {
            int from = IndexOf(o);
            if (from < 0 || from == to || !IsFree(to)) return false;
            m_Occ[from] = null;
            m_Occ[to] = o;
            return true;
        }
    }
}
