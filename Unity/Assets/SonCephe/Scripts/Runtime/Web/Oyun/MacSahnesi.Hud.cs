using SonCephe.Web.Arayuz;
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
            MacArayuzu.Al().Basla(new MacArayuzBagi { istemci = istemci, mac = mac, durum = durum, islem = islem, oyuncu = oyuncu.hareket, harita = harita, surus = arac.surucu.kontrol, poligon = savas.egitimSavas != null ? savas.egitimSavas.poligon : null, kisiYeri = KisiYeri, lobi = () => Bit(null) });
            var u = MacArayuzu.Al(); u.Kamera = kamera; savas.oyuncuSavas.toplama.Cevrimici = mac != null;
        }
        void HudBirak() { var u = MacArayuzu.Aktif; if (u != null) u.Bitir(); }
        bool KisiYeri(int no, out Vector3 yer, out float yon) { if (uzak != null) return uzak.Yer(no, out yer, out yon); yer = default; yon = 0f; return false; }
    }
}
