using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace SonCephe.Web.Silah
{
    /// <summary>Elde tutulan bıçak, el bombası ya da sis bombası (bicak.js, sis.js) ve deseni. Bıçakta yalnız madeni parçalar desenlenir.</summary>
    [DisallowMultipleComponent]
    public class EldeGorunum : MonoBehaviour
    {
        /// <summary>"Bicak_&lt;tür&gt;", "ElBombasi" ya da "SisBombasi".</summary>
        public string Tur { get; private set; }
        public string Desen { get; private set; } = "";
        readonly List<Renderer> _r = new List<Renderer>(); readonly List<Material> _asil = new List<Material>(); string _adres; int _sira;

        public static Task<EldeGorunum> Bicak(string tur, Transform ebeveyn, string desen = "") => Olustur("Bicak_" + tur, ebeveyn, desen);
        public static Task<EldeGorunum> Bomba(bool sis, Transform ebeveyn, string desen = "") => Olustur(sis ? "SisBombasi" : "ElBombasi", ebeveyn, desen);

        static async Task<EldeGorunum> Olustur(string tur, Transform ebeveyn, string desen)
        {
            string adres = "Silah/" + tur; var p = await Icerik.Al<GameObject>(adres);
            if (p == null) return null;
            var g = Instantiate(p); g.name = tur; if (ebeveyn != null) g.transform.SetParent(ebeveyn, false);
            var e = g.AddComponent<EldeGorunum>(); e.Tur = tur; e._adres = adres;
            foreach (var r in g.GetComponentsInChildren<Renderer>(true)) { e._r.Add(r); e._asil.Add(r.sharedMaterial); }
            await e.DesenKoy(desen);
            return e;
        }

        /// <summary>Deseni giydirir; "" standart görünüm.</summary>
        public async Task DesenKoy(string desen)
        {
            desen = desen ?? "";
            if (desen == Desen) return;
            int sira = ++_sira; Desen = desen; await DesenVeri.Yukle(); bool bicak = Tur.StartsWith("Bicak_");
            bool var = DesenVeri.Bul(desen) != null & DesenVeri.Sinir(Tur, out var k);
            for (int i = 0; i < _r.Count; i++)
            {
                if (this == null || sira != _sira) return;
                var r = _r[i]; if (r == null) continue;
                bool giy = var && (bicak ? !r.name.EndsWith("Bicak_sap") : !r.name.StartsWith("Baslik"));
                Material m = _asil[i];
                if (giy)
                {
                    var q = k;
                    if (bicak) { var o = Kayma(r.transform); q.x -= o.z; q.z -= o.y; }   // kelebeğin kolları kendi milinde durur; desen bıçağın bütününe göre
                    m = await DesenUygula.Al(m, desen, q, false, !bicak);
                    if (this == null || sira != _sira || r == null) return;
                }
                r.sharedMaterial = m;
            }
        }

        Vector3 Kayma(Transform t) { var p = Vector3.zero; while (t != null && t != transform) { p += t.localPosition; t = t.parent; } return p; }

        void OnDestroy() { if (_adres != null) { Icerik.Birak<GameObject>(_adres); _adres = null; } }
    }
}
