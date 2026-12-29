using System.Collections.Generic;
using SonCephe.Web.Performans;
using UnityEngine;

namespace SonCephe.Web
{
    /// <summary>Kare başına iş isteyen görünüm (dönen sandık, öldürme sahnesi, araç parçaları). false dönerse listeden çıkar.</summary>
    public interface IGorunumKare { bool Kare(float dt, Vector3 kamera); }

    /// <summary>Görünümlerin ortak kare sürücüsü: nesne başına Update yerine tek Update. İlk kayıtta kendiliğinden kurulur.</summary>
    [DefaultExecutionOrder(50)]
    public class GorunumKaresi : MonoBehaviour
    {
        static GorunumKaresi s_Ben; static bool s_Kapaniyor;
        static readonly List<IGorunumKare> s_L = new List<IGorunumKare>(64);
        static readonly HashSet<IGorunumKare> s_Var = new HashSet<IGorunumKare>();
        public static int Sayi => s_L.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Ben = null; s_Kapaniyor = false; s_L.Clear(); s_Var.Clear(); }

        public static void Ekle(IGorunumKare g)
        {
            if (g == null || s_Kapaniyor || !s_Var.Add(g)) return;
            s_L.Add(g);
            if (s_Ben == null) { var o = new GameObject("GorunumKaresi"); DontDestroyOnLoad(o); s_Ben = o.AddComponent<GorunumKaresi>(); }
        }

        void Update()
        {
            KareYonetici.Kulak(out var k);
            float dt = Time.deltaTime;
            for (int i = s_L.Count - 1; i >= 0; i--)
            {
                var g = s_L[i];
                bool kal = !(g is Object o && o == null) && g.Kare(dt, k);
                if (kal) continue;
                int n = s_L.Count - 1; s_L[i] = s_L[n]; s_L.RemoveAt(n); s_Var.Remove(g);
            }
        }

        void OnApplicationQuit() { s_Kapaniyor = true; }
    }
}
