using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Kurulumda kodla üretilen dokuların PNG olarak kaydedildiği TEK yer. Editör betikleri EncodeToPNG'yi doğrudan çağırmaz
    /// (Tools/Derleme/kaynak_denetimi.py bakar).
    /// Sıra: piksel kopyası okunabilirken kodla → geçici dokuyu her durumda sil → dosyaya yaz → içe aktar.
    /// Diskteki doku Read/Write kapalı içe aktarılır; telefonda ikinci bir CPU kopyası tutulmaz.
    /// </summary>
    public static class SCDokuYazici
    {
        /// <summary>Dokuyu PNG'ye kodlar ve geçici dokuyu (hata olsa bile) siler. Doku okunamıyorsa nedenini yazan istisna atar.</summary>
        public static byte[] Kodla(Texture2D gecici)
        {
            if (gecici == null) throw new ArgumentNullException(nameof(gecici));
            string ad = string.IsNullOrEmpty(gecici.name) ? "adsız doku" : gecici.name;
            try
            {
                if (!gecici.isReadable)
                    throw new InvalidOperationException("'" + ad + "' PNG'ye çevrilemez: piksel kopyası silinmiş. Dokuyu üreten kod Apply(…, true) çağırıyor; kaydedilecek dokuda ikinci değer false olmalı.");
                byte[] png = gecici.EncodeToPNG();
                if (png == null || png.Length == 0) throw new InvalidOperationException("'" + ad + "' PNG'ye çevrilemedi (" + gecici.format + ").");
                return png;
            }
            finally { UnityEngine.Object.DestroyImmediate(gecici); }
        }

        /// <summary>Kodlar, yazar, içe aktarır ve diskteki dokuyu döndürür. ayar: içe aktarma ayarları (sarma, saydamlık, mipmap).</summary>
        public static Texture2D Kaydet(Texture2D gecici, string yol, Action<TextureImporter> ayar = null)
        {
            byte[] png = Kodla(gecici);
            Directory.CreateDirectory(Path.GetDirectoryName(yol));
            File.WriteAllBytes(yol, png);
            AssetDatabase.ImportAsset(yol, ImportAssetOptions.ForceSynchronousImport);
            if (!(AssetImporter.GetAtPath(yol) is TextureImporter ti)) throw new InvalidOperationException(yol + " içe aktarılamadı.");
            if (ayar != null)
            {
                ayar(ti);
                ti.isReadable = false;
                ti.SaveAndReimport();
            }
            var t = AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
            if (t == null) throw new InvalidOperationException(yol + " kaydedildi ama doku olarak açılamadı.");
            return t;
        }
    }
}
