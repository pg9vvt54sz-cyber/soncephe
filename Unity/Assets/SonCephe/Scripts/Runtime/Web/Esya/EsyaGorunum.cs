using System.Threading.Tasks;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Esya
{
    /// <summary>
    /// Yerdeki eşya: silah yan yatık, öteki eşyalar web'deki büyüklüğünde durur. Kök, eşyanın altındaki zemin noktasıdır. Üzerinde Update yoktur.
    /// </summary>
    [DisallowMultipleComponent]
    public class EsyaGorunum : MonoBehaviour
    {
        /// <summary>Bu uzaklıktan sonra (metre) çizilmez.</summary>
        const float UZAK = 60f;
        public string Tur { get; private set; }
        string _adres;

        /// <summary>tur: silah adı ("M416"), "med", "ammo", "canta2", "x4", "susturucu", "mermi:5.56 mm" …</summary>
        public static async Task<EsyaGorunum> Olustur(string tur, Vector3 zemin, float yon, Transform ebeveyn = null)
        {
            await EsyaVeri.Yukle(); await SilahVeri.Yukle();
            var g = new GameObject("Esya " + tur); if (ebeveyn != null) g.transform.SetParent(ebeveyn, false);
            g.transform.SetPositionAndRotation(zemin, Quaternion.Euler(0f, yon, 0f));
            var e = g.AddComponent<EsyaGorunum>(); e.Tur = tur;
            var s = SilahVeri.Bul(tur);
            if (s != null)
            {
                // game.js: silah sol yanı üstte yatar, gövdenin en alt noktası zeminden 1,2 cm yukarıdadır
                var w = await SilahGorunum.Olustur(tur, g.transform, "", "kirmizi");   // yerdeki silahta kırmızı nokta takılıdır
                if (e == null) return null;
                if (w == null) { Destroy(g); return null; }
                w.transform.localRotation = Quaternion.Euler(0f, 0f, -90f); w.transform.localPosition = new Vector3(0f, .012f + s.kutu.max.x, 0f); w.Golge(false);
            }
            else
            {
                var y = EsyaVeri.Yer(tur); GameObject p = null;
                if (y != null) p = await Icerik.Al<GameObject>(y.model);
                if (p == null) { if (g != null) Destroy(g); return null; }
                if (e == null) { Icerik.Birak<GameObject>(y.model); return null; }
                e._adres = y.model; var m = Instantiate(p, g.transform, false).transform; m.localScale = Vector3.one * y.olcek; m.localPosition = y.kay;
            }
            var L = g.GetComponentsInChildren<Renderer>(false); var l = g.AddComponent<LODGroup>(); l.fadeMode = LODFadeMode.None; l.SetLODs(new[] { new LOD(.01f, L) }); l.RecalculateBounds();
            l.SetLODs(new[] { new LOD(Mathf.Clamp(l.size / (UZAK * 1.1547f), .003f, .5f), L) });
            return e;
        }

        void OnDestroy() { if (_adres != null) { Icerik.Birak<GameObject>(_adres); _adres = null; } }
    }
}
