using System;
using SonCephe.Web.Guncelleme;
using UnityEditor.Build;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>Addressables adımından (sıra 1) hemen sonra: paket listesi uygulamanın içine kesin girer.</summary>
    public sealed class SCIcerikListeAdimi : BuildPlayerProcessor
    {
        public override int callbackOrder => 2;

        public override void PrepareForBuild(BuildPlayerContext b)
        {
            // Addressables klasörü dosya dosya ekler; sonradan yazılan liste bu yüzden ayrıca eklenir (aynı kaynak ikinci kez eklenirse sorun olmaz)
            string y = SCIcerikKurulumu.ListeHazirla(DateTime.UtcNow.AddHours(-3));
            if (y == null) { Debug.LogError("[SonCephe] İçerik listesi yok: oyun içi güncelleme bu pakette çalışmaz"); return; }
            b.AddAdditionalPathToStreamingAssets(y, "aa/" + PaketListesi.DosyaAdi);
            Debug.Log("[SonCephe] İçerik listesi pakete eklendi: " + y);
        }
    }
}
