using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace SonCephe.Web
{
    /// <summary>
    /// Oyun içeriğinin tek yükleme kapısı (Addressables). Adres = Art/Web altındaki yol, uzantısız: "Karakter/Ali", "Silah/AKM", "Kostum/buzperisi", "Harita/ambar", "Ses/ates_akm", "Veri/silahlar".
    /// Alt varlık (klip) adresi: "Klip/ali[Yuru_I]". Aynı içerik bir kez yüklenir; her Al bir Birak ile dengelenir, son bırakan belleği boşaltır.
    /// </summary>
    public static class Icerik
    {
        sealed class Kayit { public AsyncOperationHandle h; public int sayi; }
        static readonly Dictionary<(string, Type), Kayit> K = new Dictionary<(string, Type), Kayit>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() => K.Clear();

        /// <summary>Açılıştaki içerik güncellemesi (IcerikGuncelleyici). Bitmeden hiçbir içerik yüklenmez; Addressables'ı doğrudan kullanan kod da önce bunu bekler.</summary>
        public static Task Hazirlik = Task.CompletedTask;

        /// <summary>İçeriği yükler; bulunamazsa null döner ve hatayı bir kez yazar.</summary>
        public static async Task<T> Al<T>(string adres) where T : UnityEngine.Object
        {
            if (!Hazirlik.IsCompleted) await Hazirlik;
            var a = (adres, typeof(T));
            if (!K.TryGetValue(a, out var k)) K[a] = k = new Kayit { h = Addressables.LoadAssetAsync<T>(adres) };
            k.sayi++;
            if (!k.h.IsDone) await k.h.Task;
            if (k.h.IsValid() && k.h.Status == AsyncOperationStatus.Succeeded) return (T)k.h.Result;
            // başarısız kayıt tutulmaz: ağ gelince yeniden denenebilsin
            if (K.TryGetValue(a, out var s) && s == k) { K.Remove(a); Debug.LogError("[SonCephe] içerik yüklenemedi: " + adres); if (k.h.IsValid()) Addressables.Release(k.h); }
            return null;
        }

        /// <summary>Daha önce yüklenmişse hemen verir, yoksa null (yükleme başlatmaz, sayacı artırmaz).</summary>
        public static T Hazir<T>(string adres) where T : UnityEngine.Object =>
            K.TryGetValue((adres, typeof(T)), out var k) && k.h.IsValid() && k.h.IsDone && k.h.Status == AsyncOperationStatus.Succeeded ? (T)k.h.Result : null;

        public static void Birak<T>(string adres) where T : UnityEngine.Object
        {
            var a = (adres, typeof(T));
            if (!K.TryGetValue(a, out var k) || --k.sayi > 0) return;
            K.Remove(a);
            if (k.h.IsValid()) Addressables.Release(k.h);
        }
    }
}
