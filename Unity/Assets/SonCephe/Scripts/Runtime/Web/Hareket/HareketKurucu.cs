using System.Threading.Tasks;
using UnityEngine;

namespace SonCephe.Web.Hareket
{
    /// <summary>Bir karakteri harekete bağlar: denetleyiciyi yükler, bileşenleri ekler. Karakter modeli ve Animator'ı karakter kolundan gelir (Humanoid avatar şart).</summary>
    public static class HareketKurucu
    {
        /// <summary>govde: konumu taşınan kök (Animator'ın kendisi ya da ebeveyni, aynı yerde ve yönde).</summary>
        public static async Task<HareketAnimator> Bagla(Animator a, bool yerel)
        {
            if (a == null) return null; var c = await Icerik.Al<RuntimeAnimatorController>(HareketAdlari.Adres); if (c == null || a == null) return null;
            if (!a.isHuman) { Debug.LogError("[SonCephe] " + a.name + ": Humanoid avatar yok, web hareketleri oynatılamaz"); return null; }
            a.runtimeAnimatorController = c; a.applyRootMotion = false; a.updateMode = AnimatorUpdateMode.Normal; a.cullingMode = yerel ? AnimatorCullingMode.AlwaysAnimate : AnimatorCullingMode.CullUpdateTransforms;
            var g = a.gameObject; var h = g.GetComponent<HareketAnimator>(); if (h == null) h = g.AddComponent<HareketAnimator>(); var k = g.GetComponent<HareketIK>(); if (k == null) k = g.AddComponent<HareketIK>(); k.yerel = yerel; h.Kur(a, k); return h;
        }

        /// <summary>Yerel oyuncu: kok üstüne OyuncuHareket kurar ve kamerayı bağlar. dunya: haritanın kendi sorguları (null: Unity çarpıştırıcıları).</summary>
        public static async Task<OyuncuHareket> Oyuncu(GameObject kok, Animator a, Camera kamera, IHareketDunyasi dunya = null)
        {
            var h = await Bagla(a, true); if (kok == null) return null; var o = kok.GetComponent<OyuncuHareket>(); if (o == null) o = kok.AddComponent<OyuncuHareket>(); o.animator = h;
            if (kamera != null) { var k = kamera.GetComponent<KameraKontrol>(); if (k == null) k = kamera.gameObject.AddComponent<KameraKontrol>(); o.kamera = k; } o.Kur(dunya); return o;
        }

        /// <summary>Ağdaki oyuncu ya da bot.</summary>
        public static async Task<UzakGovde> Uzak(GameObject kok, Animator a) { var h = await Bagla(a, false); if (kok == null) return null; var u = kok.GetComponent<UzakGovde>(); if (u == null) u = kok.AddComponent<UzakGovde>(); u.animator = h; return u; }
    }
}
