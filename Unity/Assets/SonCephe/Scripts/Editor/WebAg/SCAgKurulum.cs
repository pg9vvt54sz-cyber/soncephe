using System;
using System.Collections.Generic;
using System.Text;
using SonCephe.Web.Ag;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Ağ istemcisinin proje ayarları.
    /// Bağlantı .NET soketleriyle kurulur: iOS ATS ve Android'in şifresiz trafik ayarı bu yolu denetlemez, bu yüzden istisna açılmaz; şifresiz adresi yayın yapısında AgAdres.Coz reddeder.
    /// </summary>
    public static class SCAgKurulum
    {
        /// <summary>Oyuncu paketinin bağlanacağı sunucu, örnek: https://alan.adi</summary>
        const string AdresDegiskeni = "SC_SUNUCU";
        const string Klasor = "Assets/SonCephe/Resources", Dosya = Klasor + "/" + AgAyar.Kaynak + ".asset";

        [WebKurulum(700, "Ağ ayarları")]
        public static void Kur(StringBuilder gunluk)
        {
            PlayerSettings.Android.forceInternetPermission = true; // soket kullanımı Unity'nin otomatik denetimine bırakılmaz
            PlayerSettings.insecureHttpOption = InsecureHttpOption.NotAllowed; // UnityWebRequest yalnız https
            if (string.IsNullOrEmpty(PlayerSettings.iOS.microphoneUsageDescription))
                PlayerSettings.iOS.microphoneUsageDescription = "Takım arkadaşlarınla sesli konuşabilmen için mikrofon kullanılır. Mikrofon yalnızca sen açtığında çalışır.";

            // iPhone mikrofon açılınca sesi kulaklık hoparlörüne almasın (bu ayarın açık bir C# karşılığı yok)
            var pl = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (pl.Length > 0)
            {
                var so = new SerializedObject(pl[0]);
                var p = so.FindProperty("Force IOS Speakers When Recording");
                if (p == null) gunluk.AppendLine("Ağ: 'Force IOS Speakers When Recording' ayarı bulunamadı");
                else if (p.propertyType == SerializedPropertyType.Boolean) { p.boolValue = true; so.ApplyModifiedPropertiesWithoutUndo(); }
                else { p.intValue = 1; so.ApplyModifiedPropertiesWithoutUndo(); }
            }

            if (AssetDatabase.LoadAssetAtPath<AgAyar>(Dosya) == null)
            {
                if (!AssetDatabase.IsValidFolder(Klasor)) AssetDatabase.CreateFolder("Assets/SonCephe", "Resources");
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<AgAyar>(), Dosya);
                gunluk.AppendLine("Ağ: " + Dosya + " oluşturuldu");
            }
            // Yayın adresi depoda durmaz; Unity Cloud yapılandırmasının ortam değişkeninden gelir
            var ayar = AssetDatabase.LoadAssetAtPath<AgAyar>(Dosya);
            string adres = (Environment.GetEnvironmentVariable(AdresDegiskeni) ?? "").Trim();
            if (adres.Length > 0)
            {
                if (!AgAdres.Coz(adres, false, out _, out string neden)) throw new InvalidOperationException("[SonCephe] " + AdresDegiskeni + ": " + neden);
                if (ayar.sunucu != adres) { ayar.sunucu = adres; EditorUtility.SetDirty(ayar); AssetDatabase.SaveAssetIfDirty(ayar); }
            }
            Debug.Log(string.IsNullOrWhiteSpace(ayar.sunucu) ? "[SonCephe] SUNUCU ADRESİ YOK (" + AdresDegiskeni + " boş): paket yalnız çevrim dışı Eğitim'i açar." : "[SonCephe] Sunucu adresi pakete yazıldı.");
        }

        [WebDenetim]
        public static void Denetle(List<string> sorunlar)
        {
            var a = AssetDatabase.LoadAssetAtPath<AgAyar>(Dosya);
            if (a == null) { sorunlar.Add(Dosya + " → AgAyar: ağ ayarı varlığı yok"); return; }
            if (!string.IsNullOrWhiteSpace(a.sunucu) && !AgAdres.Coz(a.sunucu, false, out _, out string neden)) sorunlar.Add(Dosya + " → sunucu: " + neden);
            // geliştirme adresi yalnız yerel ağ olabilir: canlı sunucuya yanlışlıkla bağlanılmaz
            if (!string.IsNullOrWhiteSpace(a.gelistirmeSunucusu) && !(Uri.TryCreate(a.gelistirmeSunucusu, UriKind.Absolute, out var u) && Yerel(u.Host))) sorunlar.Add(Dosya + " → gelistirmeSunucusu: yalnız yerel ağ adresi olabilir");
        }

        static bool Yerel(string h)
        {
            if (h == "localhost" || h.EndsWith(".local", StringComparison.Ordinal)) return true;
            if (!System.Net.IPAddress.TryParse(h, out var ip)) return false;
            if (System.Net.IPAddress.IsLoopback(ip)) return true;
            var b = ip.GetAddressBytes();
            return b.Length == 4 && (b[0] == 10 || b[0] == 192 && b[1] == 168 || b[0] == 172 && b[1] >= 16 && b[1] < 32);
        }
    }
}
