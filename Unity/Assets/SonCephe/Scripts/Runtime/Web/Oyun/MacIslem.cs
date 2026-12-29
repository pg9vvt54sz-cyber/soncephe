using System;
using SonCephe.Web.Ag;
using SonCephe.Web.Arayuz;
using SonCephe.Web.Savas;
using SonCephe.Web.Surus;
using UnityEngine;

namespace SonCephe.Web.Oyun
{
    /// <summary>Arayüzden gelen isteklerin tek kapısı: silah ve eşya SavasIslem'de; araç, uçak, paraşüt, kapı, harita işareti ve maçtan çıkış burada ilgili yöneticiye gider.</summary>
    public sealed class MacIslem : SavasIslem, IMacEkIslem
    {
        readonly AracYonetici A; readonly UcakAtlayis U; readonly HaritaBaglari H; readonly YerelOyuncu Y; readonly Mac M;
        /// <summary>Eğitim'den çıkış (maçta sunucuya bildirilir, lobiye dönüşü arayüz ister).</summary>
        public Action EgitimdenCik;

        public MacIslem(SavasYonetici s, AracYonetici a, UcakAtlayis u, HaritaBaglari h, YerelOyuncu y, Mac m) : base(s) { A = a; U = u; H = h; Y = y; M = m; s.EylemIstendi += Istendi; }
        public void Kapat() => S.EylemIstendi -= Istendi;

        // sürüş, dokunulan düğmeyi KontrolMantigi'ndan kendisi işler; aynı dokunuş arayüzden yeniden gelir
        bool Islendi => A != null && A.surucu.dugmeKare == Time.frameCount;
        void Istendi(string id)
        {
            if (id == AracYonetici.BinEylemi && Islendi) return; if (id.StartsWith("kapi", StringComparison.Ordinal)) H.KapiBas(); else if (A != null) A.Eylem(id);
        }

        public override void Atla() { if (U != null) U.Atla(); }
        public override void ParasutAc() { if (U != null) U.ParasutAc(); else S.oyuncu.Mantik.KanatAc(); }
        public override void KoltukDegis(int koltuk) { if (A != null && !Islendi) A.KoltukDegis(koltuk); }
        public override void AracIn() { if (A != null && !Islendi) A.AracIn(); }
        public override void Korna(bool basili) { if (A != null) A.Korna(basili); }
        public override void Turbo(bool basili) { if (A != null) A.Turbo(basili); }
        public override void HaritaIsareti(Vector3? yer) { if (M != null) M.IsaretYaz(yer); }
        public override void MactanCik() { if (M != null) M.Ayril(); else if (EgitimdenCik != null) EgitimdenCik(); }
        public override void Jest(string id) { if (id == "Silah_Incele") { S.oyuncuSavas.Incele(); Y.InceBasladi(); } else Y.Jest(id); }

        // ---- IMacEkIslem
        public void Buyut(float kat) { var o = S.oyuncuSavas.optik; o.Ayarla(o.Tur, kat); }
        public void ElDurbunu() => S.oyuncuSavas.ElDurbunuBas();
        public void ArkadanBak(bool basili) { var k = S.oyuncu.Kontrol; if (basili) k.GozBas(); else k.GozBirak(); }
        public void AracGorunumu(string id) { if (A != null) A.surucu.GorunumDegis(id); }
        public void HepsiniAl() => S.oyuncuSavas.HepsiniAl();
        /// <summary>Havan ve obüsün ateşi ve nişanı düğmelerden (KontrolMantigi) yürür; buradan yalnız başına geçilir ya da bırakılır.</summary>
        public void AgirSilah(string is_) { if (A != null) A.Eylem(AgirSilahlar.EylemAdi); }
        public void Egitim(string is_) { if (S.egitimSavas != null) S.egitimSavas.Yenile(); }
    }
}
