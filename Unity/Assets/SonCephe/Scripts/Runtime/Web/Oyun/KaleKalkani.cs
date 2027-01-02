using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using SonCephe.Web.Ag;
using SonCephe.Web.Harita;
using SonCephe.Web.Savas;
using SonCephe.Web.Ses;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Oyun
{
    /// <summary>
    /// Çanakkale'de ele geçirilen kalenin yeri ve kalkanı (web/kale56ui.js). Kalkansız kalede (KALE15, sunucu d=1 ile başlar) yalnız yer bilgisi kullanılır; kubbenin görüntüsü, kalkışı ve engeli sunucu kilitli derse çalışır. Durum sunucudan gelir; yazılar ve düğmeler HUD'dadır (KaleEkrani).
    /// </summary>
    public sealed class KaleKalkani
    {
        const string Adres = "Malzeme/Kalkan"; const float KalkSn = 2.6f; public readonly KalkanHesabi hesap; readonly HaritaDunyasi H; readonly Mac M; readonly OyunDurumu D; readonly Vector3 _o; Material _m; Mesh _ag; float _kalk; double _acT; bool _bitti, _istendi; static readonly int Uz = Shader.PropertyToID("_Uz"), K = Shader.PropertyToID("_K"), Uy = Shader.PropertyToID("_Uy");
        /// <summary>Haritada kale yoksa (KALE15, eski adıyla kale) null.</summary>
        public static KaleKalkani Kur(HaritaDunyasi h, Mac m, OyunDurumu d)
        {
            var o = m != null ? SCJson.Get(h.Veri.Bilgi, "KALE15") : null; if (o == null && m != null) o = SCJson.Get(h.Veri.Bilgi, "kale"); if (o == null) return null; var k = SCJson.O(o); double r = HaritaPaketi.Sayi(SCJson.Get(k, "r")); return new KaleKalkani(h, m, d, new KalkanHesabi(HaritaPaketi.Sayi(k["x"]), HaritaPaketi.Sayi(k["y"]), HaritaPaketi.Sayi(k["z"]), r > 0 ? r : 62));
        }
        KaleKalkani(HaritaDunyasi h, Mac m, OyunDurumu d, KalkanHesabi k)
        {
            H = h; M = m; D = d; hesap = k; _o = new Vector3(-(float)k.X, (float)k.Y, (float)k.Z); D.haritaNoktalari.Add(new HaritaNoktasi { tur = "kale", konum = _o, sonuk = true }); // KaleEkrani yeri buradan öğrenir
            M.KaleDegisti += Degisti; if (M.Kale != null) Degisti(M.Kale); SavasDunyasi.BombaSek = Sek;
        }
        async Task Yukle()
        {
            try { var m = await Icerik.Al<Material>(Adres); if (m == null) return; if (_bitti) { Icerik.Birak<Material>(Adres); return; } _m = new Material(m) { hideFlags = HideFlags.DontSave }; _ag = Kubbe(); } catch (Exception e) { Debug.LogException(e); }
        }
        void Degisti(KaleBilgisi b)
        {
            bool once = hesap.Kapali; hesap.Kapali = b.Durum == KaleDurumu.Kilitli; _acT = Time.unscaledTimeAsDouble + b.AcilisSn; if (hesap.Kapali && !_istendi) { _istendi = true; _ = Yukle(); } if (b.Olay == "acildi" && once) { _kalk = 1f; SesCalar.Cal("fuze_islik", _o, .9f, .55f, 900f, 60f); }
        }
        public void Kare(float dt)
        {
            hesap.Dt = Mathf.Min(.05f, dt); hesap.Havada = D.atlayis.dususte || D.atlayis.parasutte; if (_kalk > 0f) _kalk = Mathf.Max(0f, _kalk - dt / KalkSn); if (_m == null || !hesap.Kapali && _kalk <= 0f) return; var c = Performans.KareYonetici.Kamera; if (c == null) return; var p = c.transform.position; float uz = Mathf.Min(c.farClipPlane, 1400f); if (Vector3.Distance(p, _o) - (float)hesap.R > uz) return;
            _m.SetFloat(Uz, uz); _m.SetFloat(K, _kalk > 0f ? 1f - _kalk : 0f); _m.SetFloat(Uy, hesap.Kapali && _acT - Time.unscaledTimeAsDouble <= 10 ? 1f : 0f);
            Graphics.RenderMesh(new RenderParams(_m) { worldBounds = new Bounds(_o, Vector3.one * (float)hesap.R * 2.1f), layer = H.gameObject.layer, shadowCastingMode = ShadowCastingMode.Off }, _ag, 0, Matrix4x4.TRS(_o, Quaternion.identity, Vector3.one * (float)hesap.R));
        }
        bool Sek(ref Vector3 p, ref Vector3 v)
        {
            double x = -p.x, y = p.y, z = p.z, a = -v.x, b = v.y, c = v.z; if (!hesap.Sek(ref x, ref y, ref z, ref a, ref b, ref c)) return false; p = new Vector3(-(float)x, (float)y, (float)z); v = new Vector3(-(float)a, (float)b, (float)c); return true;
        }
        // yarıçapı 1 olan kürenin tepeden 1,78 radyana kadarı
        static Mesh Kubbe()
        {
            const int En = 48, Boy = 20; var v = new Vector3[(En + 1) * (Boy + 1)]; var t = new int[En * Boy * 6]; int n = 0; for (int j = 0; j <= Boy; j++) for (int i = 0; i <= En; i++) { float a = i * 2f * Mathf.PI / En, b = j * 1.78f / Boy; v[n++] = new Vector3(Mathf.Sin(b) * Mathf.Sin(a), Mathf.Cos(b), Mathf.Sin(b) * Mathf.Cos(a)); }
            n = 0; for (int j = 0; j < Boy; j++) for (int i = 0; i < En; i++) { int a = j * (En + 1) + i, b = a + En + 1; t[n++] = a; t[n++] = b; t[n++] = a + 1; t[n++] = a + 1; t[n++] = b; t[n++] = b + 1; } var m = new Mesh { name = "kalkan", hideFlags = HideFlags.DontSave, vertices = v, triangles = t }; m.UploadMeshData(true); return m;
        }
        public void Kapat()
        {
            if (_bitti) return; _bitti = true; M.KaleDegisti -= Degisti; hesap.Kapali = false; SavasDunyasi.BombaSek = null; if (_m != null) { UnityEngine.Object.Destroy(_m); Icerik.Birak<Material>(Adres); } if (_ag != null) UnityEngine.Object.Destroy(_ag);
        }
    }
}
