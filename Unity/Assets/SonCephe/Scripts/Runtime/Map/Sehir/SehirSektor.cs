using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Map
{
    /// <summary>
    /// Şehrin 115 m'lik sektör kökü ("Sektor_i_j"). Üç alt kök:
    ///  - Sabit: yol, çizgi, kaldırım, duvar, özel yapılar (her zaman açık; ucuz birleşik ağlar)
    ///  - Ana: binalar, orta/büyük proplar, lambalar (uzakta kapanır)
    ///  - Ayrinti: çim, ot, küçük eşya, zemin izleri (yakında açılır)
    /// Örnek renkleri (aynı model + aynı malzeme, örnek başına renk) MaterialPropertyBlock ile uygulanır;
    /// MPB sahneye kaydedilmediği için renkler burada saklanır ve etkinleşince yazılır.
    /// </summary>
    [ExecuteAlways]
    public class SehirSektor : MonoBehaviour
    {
        public Vector2Int koordinat;
        [Tooltip("Sektörün yatay sınırı (dünya uzayı)")] public Bounds sinir;
        public GameObject sabit, ana, ayrinti;
        [Tooltip("Rengi beyazdan farklı örneklerin çizicileri (bütün LOD'lar)")] public Renderer[] renkliler = new Renderer[0];
        public Color32[] renkler = new Color32[0];
        public int ornekSayisi, evSayisi;

        static MaterialPropertyBlock s_Blok;
        static readonly int s_BaseColor = Shader.PropertyToID("_BaseColor");

        void OnEnable() => RenkleriUygula();

        public void RenkleriUygula()
        {
            if (renkliler == null || renkler == null) return;
            if (s_Blok == null) s_Blok = new MaterialPropertyBlock();
            int n = Mathf.Min(renkliler.Length, renkler.Length);
            for (int i = 0; i < n; i++)
            {
                var r = renkliler[i];
                if (r == null) continue;
                r.GetPropertyBlock(s_Blok);
                s_Blok.SetColor(s_BaseColor, renkler[i]);
                r.SetPropertyBlock(s_Blok);
            }
        }

        /// <summary>Noktanın sektör dikdörtgenine yatay uzaklığı (içindeyse 0).</summary>
        public float Uzaklik(Vector3 p) => Uzaklik(sinir, p);

        public static float Uzaklik(Bounds b, Vector3 p)
        {
            float dx = Mathf.Max(0f, Mathf.Max(b.min.x - p.x, p.x - b.max.x));
            float dz = Mathf.Max(0f, Mathf.Max(b.min.z - p.z, p.z - b.max.z));
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
    }
}
