using UnityEngine;

namespace SonCephe.Core
{
    /// <summary>Proje katmanları. "Son Cephe/Kurulumu Çalıştır" bu katmanları TagManager'a ekler.</summary>
    public static class SCLayers
    {
        public const string Player = "Player";
        public const string Character = "Character";
        public const string Environment = "Environment";
        public const string FirstPerson = "FirstPerson";
        public const string Vehicle = "Vehicle";
        public const string Hitbox = "Hitbox";
        public const string Pickup = "Pickup";
        public const string Companion = "Companion";

        /// <summary>Kurulumun yazdığı sabit katman numaraları (8..15).</summary>
        public static readonly string[] All = { Player, Character, Environment, FirstPerson, Vehicle, Hitbox, Pickup, Companion };
        public const int FirstLayerIndex = 8;

        public static int Get(string name)
        {
            int l = LayerMask.NameToLayer(name);
            return l < 0 ? 0 : l;
        }

        static int s_EnvMask = int.MinValue;

        /// <summary>Zemin/duvar sorguları için maske: karakterler, isabet kutuları, eşyalar ve köpek hariç.</summary>
        public static int EnvironmentMask
        {
            get
            {
                if (s_EnvMask != int.MinValue) return s_EnvMask;
                int m = ~0;
                foreach (var n in new[] { Player, Character, FirstPerson, Hitbox, Pickup, Companion })
                {
                    int l = LayerMask.NameToLayer(n);
                    if (l >= 0) m &= ~(1 << l);
                }
                m &= ~(1 << 2); // Ignore Raycast
                m &= ~(1 << 5); // UI
                s_EnvMask = m;
                return m;
            }
        }

        /// <summary>
        /// Katman çarpışma matrisi: isabet kutuları, yerdeki eşyalar ve birinci şahıs kolları hiçbir katmanla fiziksel eşleşmez.
        /// Bu katmanlardaki çarpıştırıcılar yalnızca ışın/alan sorgusu içindir ve projede OnTrigger dinleyen betik yoktur; sorgular bu
        /// matristen etkilenmez. 50 karakterde 13'er isabet kutusunun her adımda zemin ve araçlarla eşlenmesi önlenir.
        /// Oyun açılırken (AppBootstrap) ve performans kurulumunda uygulanır.
        /// </summary>
        public static void ApplyCollisionMatrix()
        {
            foreach (var n in new[] { Hitbox, Pickup, FirstPerson })
            {
                int l = LayerMask.NameToLayer(n);
                if (l < 0) continue;
                for (int i = 0; i < 32; i++) Physics.IgnoreLayerCollision(l, i, true);
            }
        }

        public static void SetLayerRecursive(GameObject go, int layer)
        {
            go.layer = layer;
            foreach (Transform c in go.transform) SetLayerRecursive(c.gameObject, layer);
        }
    }
}
