using SonCephe.Web.Oyun;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// IOyunIslem'in silah, eşya ve eylem kısmı. Uçak, paraşüt, araç, harita işareti ve maçtan çıkma başka kolların işidir: maç akışı bu sınıftan türetip onları doldurur.
    /// </summary>
    public abstract class SavasIslem : IOyunIslem
    {
        protected readonly SavasYonetici S; protected SavasIslem(SavasYonetici s) { S = s; } OyuncuSavas O => S.oyuncuSavas;
        /// <summary>−1: eldeki sırta · 0–2 silah · 3 bıçak · 4 el bombası · 5 sis.</summary>
        public void YuvaSec(int yuva)
        {
            if (yuva < 0) { if (O.El == ElIsi.Bomba) O.BombaBas(); else if (O.El == ElIsi.Bicak) O.BicakAl(false); else O.Kina(true); return; } if (yuva < 4) { O.YuvaBas(yuva); return; } bool sis = yuva == 5; if (O.El == ElIsi.Bomba && O.bomba.Sis == sis) O.BombaBas(); else { O.BombaDegis(sis ? "sis" : "nade"); if (O.El != ElIsi.Bomba) O.BombaBas(); }
        }
        public void Doldur() => O.Doldur(); public void AtisModu() => O.AtisModu(); public void DurbunDegistir(string id) => O.DurbunSec(id);
        public void EsyaKullan(string id) { if (id == "nade" || id == "sis") YuvaSec(id == "sis" ? 5 : 4); else O.Kullan(id); }
        public void IslemIptal() => O.IyilesmeDur(); public void Al(string anahtar) => O.Al(anahtar); public void Birak(string id, int adet) => O.Birak(id, adet); public void YuvaBirak(int yuva) => O.YuvaBirak(yuva);
        public void EklentiTak(string id, int yuva) => O.EkTak(id, yuva); public void EklentiSok(string id, int yuva) => O.EkSok(id, yuva); public void YuvaDegis(int a, int b) => O.YuvaDegis(a, b);
        public void Eylem(string id) => S.EylemYap(id);
        /// <summary>Jestler; "Silah_Incele" eldeki silahı inceler.</summary>
        public virtual void Jest(string id) { if (id == "Silah_Incele") O.Incele(); else if (S.oyuncu.animator != null) S.oyuncu.animator.Jest(id); }
        public abstract void Atla(); public abstract void ParasutAc(); public abstract void KoltukDegis(int koltuk); public abstract void AracIn(); public abstract void Korna(bool basili); public abstract void Turbo(bool basili); public abstract void HaritaIsareti(Vector3? yer); public abstract void MactanCik();
    }

    public sealed partial class SavasYonetici
    {
        /// <summary>Düğmeleri arayüz (MacHud.Dugme) iletiyorsa kapatılır; yoksa doğrudan buradan işlenir.</summary>
        public bool DugmeAl;
        public void EylemYap(string id) { if (!oyuncuSavas.Eylem(id) && EylemIstendi != null) EylemIstendi(id); }
        void Dugme(string id)
        {
            if (!DugmeAl) return; var o = oyuncuSavas; switch (id)
            {
                case "s1": o.YuvaBas(0); break; case "s2": o.YuvaBas(1); break; case "s3": o.YuvaBas(2); break; case "bKnife": o.YuvaBas(3); break; case "bReload": o.Doldur(); break; case "sNade": o.BombaBas(); break; case "bElD": o.ElDurbunuBas(); break; case "bYan": o.DurbunSec("yan"); break;
                case "sMed": o.Kullan(o.canta.Esya.Al("bandaj") > 0 ? "bandaj" : o.canta.Esya.Al("med") > 0 ? "med" : "enerji"); break; case "bUse": case "bAct": if (durum.eylemler.Count > 0) EylemYap(durum.eylemler[0].id); break;
            }
        }
    }
}
