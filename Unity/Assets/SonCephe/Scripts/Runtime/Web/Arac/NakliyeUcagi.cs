using System.Threading.Tasks;
using UnityEngine;

namespace SonCephe.Web.Arac
{
    /// <summary>Maç başındaki nakliye uçağı ve altı boyası (sonuncusu Çanakkale'nin askerî boyası) (AracVeri.UcakBoyalari). Uçuş yolunu maç sistemi verir.</summary>
    [DisallowMultipleComponent]
    public class NakliyeUcagi : MonoBehaviour
    {
        const string MODEL = "Arac/NakliyeUcagi";
        static readonly int BaseMap = Shader.PropertyToID("_BaseMap"), Parlak = Shader.PropertyToID("_Smoothness");
        MaterialPropertyBlock _mpb; Renderer[] _r; string _doku; bool _bitti;

        public static async Task<NakliyeUcagi> Olustur(Transform ebeveyn, int boya = -1)
        {
            await AracVeri.Yukle(); var p = await Icerik.Al<GameObject>(MODEL);
            if (p == null) return null;
            var g = Instantiate(p); g.name = "NakliyeUcagi"; if (ebeveyn != null) g.transform.SetParent(ebeveyn, false);
            var u = g.AddComponent<NakliyeUcagi>(); u._r = g.GetComponentsInChildren<Renderer>(true); u._mpb = new MaterialPropertyBlock();
            await u.BoyaKoy(boya);
            return u;
        }

        /// <summary>boya: 0-5; −1 özgün. Askerî boya mattır (ucakui.js desenUygula).</summary>
        public async Task BoyaKoy(int boya)
        {
            string a = boya >= 0 && boya < AracVeri.UcakBoyalari.Count ? AracVeri.UcakBoyalari[boya].Value : null;
            if (a == _doku) return;
            string once = _doku; _doku = a; Texture2D d = a != null ? await Icerik.Al<Texture2D>(a) : null;
            if (once != null) Icerik.Birak<Texture2D>(once);
            if (_bitti || this == null) { if (d != null) Icerik.Birak<Texture2D>(a); return; }
            if (d != null) { _mpb.SetTexture(BaseMap, d); _mpb.SetFloat(Parlak, boya == Surus.UcusHesap.Askeri ? .22f : .5f); } else _mpb.Clear();
            foreach (var r in _r) r.SetPropertyBlock(d != null ? _mpb : null);
        }

        void OnDestroy() { _bitti = true; Icerik.Birak<GameObject>(MODEL); if (_doku != null) Icerik.Birak<Texture2D>(_doku); }
    }
}
