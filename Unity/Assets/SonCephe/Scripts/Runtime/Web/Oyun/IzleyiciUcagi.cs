using System;
using SonCephe.Web.Ag;
using SonCephe.Web.Arac;
using SonCephe.Web.Hareket;
using SonCephe.Web.Surus;
using UnityEngine;

namespace SonCephe.Web.Oyun
{
    /// <summary>Arkadaşın maçı izlenirken uçaktakiler için görünen nakliye uçağı (web/izle.js): izleyen kendisi binmez, uçağı arkadan görür.</summary>
    public sealed class IzleyiciUcagi
    {
        const double SonraSn = 20; readonly UcusHesap _u; readonly Transform _kok; readonly Nokta _p = new Nokta(); NakliyeUcagi _g; float _boy = 30f; bool _bitti;
        public IzleyiciUcagi(Transform ust, MacBaslangic b) { _u = new UcusHesap(b.Giris.Yol, BeklemeVeri.UcakHizi(b.Harita)); _kok = new GameObject("IzlenenUcak").transform; _kok.SetParent(ust, false); int d = b.Giris.Ham.Var ? b.Giris.Ham["ds"].Tam(-1) : -1; Yukle(d >= 0 && d < UcusHesap.DesenSayisi ? d : (int)(Math.Abs(b.MacNo) % UcusHesap.DesenSayisi)); }
        async void Yukle(int boya)
        {
            try { var g = await NakliyeUcagi.Olustur(_kok, boya); if (g == null) return; if (_bitti || _kok == null) { UnityEngine.Object.Destroy(g.gameObject); return; } _g = g; float en = 0f; foreach (var r in g.GetComponentsInChildren<Renderer>()) en = Mathf.Max(en, r.bounds.size.x, r.bounds.size.z); if (en > 5f) _boy = en; g.gameObject.SetActive(false); }
            catch (Exception e) { Debug.LogException(e); }
        }
        public void Kare(double t)
        {
            if (_bitti || _kok == null) return; bool v = t >= 0 && t < _u.oto + SonraSn; if (_g != null && _g.gameObject.activeSelf != v) _g.gameObject.SetActive(v); if (!v) return; _u.Konum(t, _p); UcusHesap.Salinim(t, out double x, out double z);
            _kok.SetPositionAndRotation(new Vector3(-(float)_p.x, (float)_p.y, (float)_p.z), Quaternion.Euler((float)x * Mathf.Rad2Deg, WebKoordinat.Yon((float)_u.r[2]), -(float)z * Mathf.Rad2Deg));
        }
        /// <summary>Uçaktaki kişi izlenirken kamera: uçağın arkasında ve biraz üstünde.</summary>
        public bool Kamera(double t, AgKisi k, out Vector3 yer, out Quaternion don) { var ileri = new Vector3(-(float)_u.yonX, 0f, (float)_u.yonZ); yer = _kok != null ? _kok.position - ileri * (_boy * 1.4f) + Vector3.up * (_boy * .5f) : default; don = Quaternion.identity; if (_kok == null || t < 0) return false; don = Quaternion.LookRotation(_kok.position + Vector3.up * (_boy * .05f) - yer); return true; }
        public void Sil() { if (_bitti) return; _bitti = true; if (_kok != null) UnityEngine.Object.Destroy(_kok.gameObject); }
    }
}
