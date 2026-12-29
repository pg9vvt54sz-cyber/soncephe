using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Hareket;
using SonCephe.Web.Karakter;
using SonCephe.Web.Surus;
using UnityEngine;

namespace SonCephe.Web.Oyun
{
    /// <summary>
    /// Sunucusuz Eğitim (web/egitimui.js): araçlar yerinde durur, bozulan 6 sn sonra yenilenir; hedef askerler vurulur ama ölmez; YENİLE her şeyi başa alır.
    /// Masalar, hedefler, bitmeyen mermi ve sayaç EgitimSavas'tadır. Ağ gerektirmez; bir araç ya da asker yüklenemezse alan onsuz oynanır.
    /// </summary>
    public sealed class EgitimSahnesi
    {
        const float YenileSn = 6f; sealed class Arac { public AracNesne v; public Vector3 yer; public float yon, boz; } readonly MacSahnesi S; readonly List<Arac> _l = new List<Arac>(); readonly List<GameObject> _k = new List<GameObject>(); bool _kapandi;
        public int AracSayisi => _l.Count; /// <summary>Gövdesi kurulan hedef asker sayısı.</summary>
        public int AskerSayisi { get; private set; }

        public EgitimSahnesi(MacSahnesi s)
        {
            S = s; foreach (var a in s.harita.Arac) { try { var v = s.arac.AracEkle(a.ad, a.nokta, a.yon); if (v != null) _l.Add(new Arac { v = v, yer = a.nokta, yon = a.yon }); } catch (Exception e) { Debug.LogException(e); } } if (s.savas.egitimSavas != null) s.savas.egitimSavas.Yenilendi += Yenile;
        }
        /// <summary>Oynanış başlayınca: askerler birer birer arkada kurulur, girişi bekletmez.</summary>
        public void Basla() => _ = Askerler();
        async Task Askerler()
        {
            var E = S.savas.egitimSavas; var K = KarakterKatalog.Hazir; if (E == null || K == null) return; for (int i = 0; i < E.Kuklalar.Count && !_kapandi; i++)
            {
                GameObject o = null; try
                {
                    var k = E.Kuklalar[i]; o = new GameObject("HedefAsker" + i); _k.Add(o); o.transform.SetParent(S.transform, false); o.transform.SetPositionAndRotation(k.yer, Quaternion.Euler(0f, k.yon, 0f)); var g = o.AddComponent<KarakterGorunum>();
                    bool oldu = await g.Kur("Can", K.BotEq(i), default); if (_kapandi || o == null) return; if (!oldu || g.Animator == null) { UnityEngine.Object.Destroy(o); continue; } var u = await HareketKurucu.Uzak(o, g.Animator); if (_kapandi || o == null) return; if (u == null || u.animator == null) { UnityEngine.Object.Destroy(o); continue; }
                    E.KuklaBagla(i, u, g.Kok, g.Kemik, g.Karakter); AskerSayisi++;
                }
                catch (Exception e) { Debug.LogException(e); if (o != null) UnityEngine.Object.Destroy(o); }
            }
        }

        void Yenile() { for (int i = 0; i < _l.Count; i++) { var a = _l[i]; if (S.arac.surucu.arac == a.v) continue; var p = a.v.Konum - a.yer; p.y = 0f; if (a.v.d.can >= a.v.d.canM && !a.v.d.bozuk && p.sqrMagnitude < 1f) continue; Yerine(a); } }
        void Yerine(Arac a) { a.boz = 0f; S.arac.Yenile(a.v, a.yer, a.yon); }
        public void Kare(float dt) { if (_kapandi) return; for (int i = 0; i < _l.Count; i++) { var a = _l[i]; if (!a.v.d.bozuk && !a.v.d.patladi) { a.boz = 0f; continue; } if ((a.boz += dt) > YenileSn && S.arac.surucu.arac != a.v) Yerine(a); } }
        public void Kapat() { if (_kapandi) return; _kapandi = true; if (S.savas != null && S.savas.egitimSavas != null) S.savas.egitimSavas.Yenilendi -= Yenile; for (int i = 0; i < _k.Count; i++) if (_k[i] != null) UnityEngine.Object.Destroy(_k[i]); _k.Clear(); _l.Clear(); }
    }
}
