using System.Collections.Generic;
using SonCephe.Web.Ag;
using SonCephe.Web.Arayuz;
using SonCephe.Web.Karakter;
using UnityEngine;

namespace SonCephe.Web.Oyun
{
    /// <summary>Sahne ile maç içi arayüzün (Web/Arayuz/Mac/MacArayuzu) bağı.</summary>
    public sealed partial class MacSahnesi
    {
        /// <summary>Oyuncunun girdisini kesen bir pencere (ayarlar, bildirme, sonuç…) açık.</summary>
        bool PencereAcik { get { var y = ArayuzCizici.Al().Yonetici; if (y == null) return false; var L = y.Yigin; for (int i = 0; i < L.Count; i++) if (L[i].Kaplar && !(L[i] is HudEkrani) && !(L[i] is YuklemeEkrani)) return true; return false; } }
        void HudKur()
        {
            MacArayuzu.Al().Basla(new MacArayuzBagi { istemci = istemci, mac = mac, durum = durum, islem = islem, oyuncu = oyuncu.hareket, harita = harita, surus = arac.surucu.kontrol, poligon = savas.egitimSavas != null ? savas.egitimSavas.poligon : null, kisiYeri = KisiYeri, lobi = () => Bit(null), zaferToreni = TorenBasla });
            var u = MacArayuzu.Al(); u.Kamera = kamera; savas.oyuncuSavas.toplama.Cevrimici = mac != null; if (mac != null) ArayuzCizici.Al().Sahne = _sonuc = new SonucSahnesi(this);
        }
        void HudBirak()
        {
            var u = MacArayuzu.Aktif; if (u != null) u.Bitir(); if (_toren != null) { _toren.Kapat(); _toren = null; } if (_sonuc == null) return; var c = ArayuzCizici.Al(); if (ReferenceEquals(c.Sahne, _sonuc)) c.Sahne = null; _sonuc.Birak(); _sonuc = null;
        }

        // ------------------------------------------------------------ maç sonu: tören ve sonuç sayfası
        SonucSahnesi _sonuc; ZaferToreni _toren; bool _durdu; internal HaritaCarpismaKoprusu Kopru => _kopru; internal bool PencereAcikMi => PencereAcik;
        void TorenBasla()
        {
            if (_toren != null || oyuncu == null || mac == null) return; if (arac.surucu.Aracta) arac.surucu.Birak(); var k = KarakterKatalog.Hazir; var L = new List<KisiGiyimi>(); bool sag = savas.oyuncuSavas.sag; Vector3 yer = oyuncu.Yer; float yon = oyuncu.kok.transform.eulerAngles.y; var b = mac.Baslangic;
            if (b.Arena) { L.Add(oyuncu.giyim); for (int t = 0; t < 2; t++) foreach (var q in b.Kisiler) if (L.Count < 4 && q.Takim == b.Takim && q.No != mac.Ben && q.Bot == (t == 1)) L.Add(MacGiyimi.Baskasi(mac, q.No, k)); } // arenada takımın ilk dördü, önce gerçek oyuncular
            else
            {   // sağ olanlar önce, sonra takım numarası; ilki bayrağı diker
                var U = new List<MacUyesi>(); foreach (var u in mac.Uyeler) if (u.No != mac.Ben) U.Add(u); U.Sort((x, y) => x.Sag != y.Sag ? x.Sag ? -1 : 1 : x.TakimNo - y.TakimNo); int bn = 1; foreach (var u in mac.Uyeler) if (u.No == mac.Ben) bn = u.TakimNo; bool ben = false;
                foreach (var u in U) { if (!ben && (sag && !u.Sag || sag == u.Sag && bn < u.TakimNo)) { ben = true; L.Add(oyuncu.giyim); } if (L.Count == 0 && KisiYeri(u.No, out var q, out float qy)) { yer = q; yon = qy; } L.Add(MacGiyimi.Baskasi(mac, u.No, k)); } if (!ben) L.Add(oyuncu.giyim);
            }
            if (durum.izliyor) IzlemeBitir(); oyuncu.hareket.kilitli = true; if (oyuncu.kamera != null) oyuncu.kamera.disKamera = true; _toren = new ZaferToreni(this, yer, yon, L, b.Arena);
        }
        /// <summary>Törenin kişileri ayrıca kurulduğundan oyundaki gövdeler (arenada bütün takım) gizlenir.</summary>
        internal void TorendeGizle(bool g) { GovdeGizle(g); if (uzak == null) return; bool arena = mac.Baslangic.Arena; uzak.Gizli = !g ? (System.Func<int, bool>)null : no => arena || !mac.Dusman(no); uzak.HemenSec(); }
        /// <summary>Sonuç sayfası açıkken maçın sahnesi ne güncellenir ne çizilir.</summary>
        internal void SahneDurdur(bool d) { if (_durdu == d) return; _durdu = d; if (d && _toren != null) _toren.Sus(); if (kamera != null) kamera.enabled = !d; if (harita != null) harita.gameObject.SetActive(!d); }
        bool KisiYeri(int no, out Vector3 yer, out float yon) { if (uzak != null) return uzak.Yer(no, out yer, out yon); yer = default; yon = 0f; return false; }
    }
}
