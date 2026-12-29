using UnityEngine;

namespace SonCephe.Web.Karakter
{
    /// <summary>İçe aktarılan karakter/kıyafet ağının ayrıntı düzeyleri ve birinci şahıs kolu (üretici: SCWebAgEk). Hesap yapmaz; KarakterGorunum okur.</summary>
    public sealed class KarakterAg : MonoBehaviour
    {
        /// <summary>govde, elif, kostum, rp, sivil, uniforma, kamo, doktor, esya, rpesya, kopek, parasut</summary>
        public string tur;
        /// <summary>Web'deki ölçeksiz birimin metre karşılığı.</summary>
        public float birim = 1f;
        /// <summary>0: tam · sonrakiler web'in lod.bin düzeyleri (yalnız kullandığı köşelerle ayrı ağ).</summary>
        public Mesh[] lod;
        /// <summary>1. şahıs: ön kol ve el · üst kolla birlikte.</summary>
        public Mesh kol, kolUzun;
        /// <summary>Parçanın yarıçapı (m): uzakta küçük parça çizilmez (karlod.js › KUCUK).</summary>
        public float yaricap;

        public Mesh Duzey(int s) => lod == null || lod.Length == 0 ? null : lod[Mathf.Min(s, lod.Length - 1)];
    }
}
