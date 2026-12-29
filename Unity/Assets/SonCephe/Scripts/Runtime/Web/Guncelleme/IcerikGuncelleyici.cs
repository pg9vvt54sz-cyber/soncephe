using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace SonCephe.Web.Guncelleme
{
    /// <summary>
    /// Oyun içi içerik güncellemesinin oyuna açılan yüzü. Açılışta hiçbir içerik yüklenmeden çalışır: sunucuya bakar, yalnız değişen dosyaları indirir,
    /// Addressables'ı inen katalog ve dosyalara yönlendirir. Icerik.Al bu iş bitene kadar bekler (Icerik.Hazirlik).
    /// Uzak adres ayarlanmamış derlemede (SC_ICERIK_ADRES boş) hiçbir şey yapmaz; bütün içerik uygulamanın içindedir.
    /// </summary>
    public static class IcerikGuncelleyici
    {
        public enum Asama { Kapali, Denetim, Onay, Indirme, Duraklatildi, Hata, Yukleme, Bitti }

        public static Asama Durum { get; private set; } = Asama.Kapali;
        public static string HataYazisi { get; private set; } = "";
        /// <summary>İnmesi gereken dosyalar olmadan oyun açılamıyor ("Sonra" seçilemez).</summary>
        public static bool Zorunlu { get; private set; }
        /// <summary>Sunucudaki içerik daha yeni bir uygulama istiyor (App Store / Google Play güncellemesi).</summary>
        public static bool UygulamaGerek { get; private set; }
        public static string SurumAdi => s_M == null ? "" : s_M.Etkin.ad.Length > 0 ? s_M.Etkin.ad : s_M.Etkin.surum;
        public static bool Etkin => s_M != null;

        public static long Toplam => s_Beklenen > 0 && Durum == Asama.Onay ? s_Beklenen : s_M == null ? 0 : s_M.Indirme.Toplam;
        public static long Inen => s_M == null || Durum == Asama.Onay ? 0 : s_M.Indirme.Inen;
        public static float Yuzde => Toplam > 0 ? Mathf.Clamp01((float)((double)Inen / Toplam)) : 0f;
        /// <summary>Bayt/sn.</summary>
        public static double Hiz => s_Hiz.Hiz(Time.realtimeSinceStartupAsDouble);
        /// <summary>Saniye; bilinmiyorsa -1.</summary>
        public static double KalanSure => s_Hiz.Kalan(Toplam - Inen, Time.realtimeSinceStartupAsDouble);

        /// <summary>Açılışta sunucu bu sürede cevap vermezse eldeki içerikle açılır.</summary>
        const int AcilisBeklemeMs = 6000;
        /// <summary>Bu boyuta kadar olan güncelleme sorulmadan iner.</summary>
        const long SormadanBayt = 20L << 20;

        static GuncellemeMotoru s_M;
        static readonly HizOlcer s_Hiz = new HizOlcer();
        static CancellationTokenSource s_Dur;
        static TaskCompletionSource<int> s_Karar;
        static long s_Beklenen;
        static bool s_Hazir;
        static IResourceLocator s_Katalog;
        static readonly Dictionary<string, string> s_Yol = new Dictionary<string, string>(StringComparer.Ordinal);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla()
        {
            s_M = null; s_Dur = null; s_Karar = null; s_Beklenen = 0; s_Hazir = false; s_Katalog = null; s_Yol.Clear(); s_Hiz.Sifirla();
            Durum = Asama.Kapali; HataYazisi = ""; Zorunlu = UygulamaGerek = false; Icerik.Hazirlik = Task.CompletedTask;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Baslat()
        {
#if !UNITY_EDITOR && !UNITY_WEBGL
            Icerik.Hazirlik = Acilis();
#endif
        }

        /// <summary>Uygulamanın kendi listesi (Android'de StreamingAssets paketin içindedir, dosya gibi açılamaz).</summary>
        static async Task<string> IcListe()
        {
            string y = Addressables.RuntimePath + "/" + PaketListesi.DosyaAdi;
            if (!y.Contains("://")) return File.Exists(y) ? File.ReadAllText(y) : null;
            using (var q = UnityWebRequest.Get(y))
            {
                var b = new TaskCompletionSource<bool>();
                q.SendWebRequest().completed += _ => b.TrySetResult(true);
                await b.Task;
                return q.result == UnityWebRequest.Result.Success ? q.downloadHandler.text : null;
            }
        }

        static async Task Acilis()
        {
            try
            {
                string j = await IcListe();
                if (j == null) return;
                var ic = PaketListesi.Oku(j);
                string taban = PaketListesi.Taban(ic.adres);
                if (taban.Length == 0) return;
                s_M = new GuncellemeMotoru(new UnityIndirici(), new IcerikDeposu(Path.Combine(Application.persistentDataPath, "icerik")), ic, taban + ic.platform + "/")
                { Gunluk = m => Debug.LogWarning("[SonCephe] içerik: " + m) };
                s_M.Acilis();
                Addressables.InternalIdTransformFunc = Yonlendir;
                var go = new GameObject("IcerikGuncelleme");
                UnityEngine.Object.DontDestroyOnLoad(go);
                go.AddComponent<GuncellemePaneli>();
                await Guncelle();
                Durum = Asama.Yukleme;
                await KatalogAc();
            }
            catch (Exception e) { Debug.LogError("[SonCephe] içerik güncellemesi: " + e); }   // güncelleme bozulsa da oyun eldeki içerikle açılır
            finally { if (Durum != Asama.Kapali) Durum = Asama.Bitti; }
        }

        static async Task Guncelle()
        {
            while (true)
            {
                Zorunlu = s_M.Eksik(s_M.Etkin).Count > 0;
                Durum = Asama.Denetim; HataYazisi = "";
                GuncellemeMotoru.Denetim d;
                using (s_Dur = new CancellationTokenSource())
                {
                    if (!Zorunlu) s_Dur.CancelAfter(AcilisBeklemeMs);
                    try { d = await s_M.Denetle(s_Dur.Token); }
                    catch (GuncellemeHatasi e)
                    {
                        Debug.LogWarning("[SonCephe] içerik denetimi: " + e.Message);
                        if (!Zorunlu) return;                       // bağlantı yok: eldeki içerikle açılır
                        HataYazisi = GuncellemeHatasi.Yazi(e); Durum = Asama.Hata;
                        await Karar(); continue;
                    }
                }
                UygulamaGerek = d.sonuc == GuncellemeMotoru.Sonuc.UygulamaGerek;
                if (UygulamaGerek && Zorunlu) { HataYazisi = "Bu sürüm artık desteklenmiyor. Mağazadan oyunu güncelle."; Durum = Asama.Hata; await Karar(); continue; }
                if (d.sonuc != GuncellemeMotoru.Sonuc.Var) return;
                s_Beklenen = d.boyut;
                if (d.boyut > SormadanBayt) { Durum = Asama.Onay; if (await Karar() == 0 && !Zorunlu) return; }
                while (true)
                {
                    s_Hiz.Sifirla(); Durum = Asama.Indirme; HataYazisi = "";
                    try
                    {
                        using (s_Dur = new CancellationTokenSource()) await s_M.Guncelle(d.liste, s_Dur.Token);
                        s_M.Gec(); s_Yol.Clear();
                        return;
                    }
                    catch (GuncellemeHatasi e)
                    {
                        HataYazisi = GuncellemeHatasi.Yazi(e); Durum = e.Tur == HataTuru.Durduruldu ? Asama.Duraklatildi : Asama.Hata;
                        if (e.Tur != HataTuru.Durduruldu) Debug.LogWarning("[SonCephe] içerik indirme: " + e.Message);
                    }
                    if (await Karar() == 0 && !Zorunlu) return;     // Sonra: inen kısım durur, sonraki açılışta sürer
                }
            }
        }

        static Task<int> Karar() { s_Karar = new TaskCompletionSource<int>(); return s_Karar.Task; }

        /// <summary>İndir / Sürdür / Yeniden dene.</summary>
        public static void Surdur() { if (s_Karar != null) s_Karar.TrySetResult(1); }
        /// <summary>İndirmeyi duraklatır; inen kısım saklanır.</summary>
        public static void Duraklat() { if (Durum == Asama.Indirme && s_Dur != null) s_Dur.Cancel(); }
        /// <summary>Bu açılışta eldeki içerikle devam et.</summary>
        public static void Sonra() { if (!Zorunlu && s_Karar != null) s_Karar.TrySetResult(0); }

        /// <summary>Panel hız örneklerini buradan verir (saniyede birkaç kez).</summary>
        internal static void HizOrnegi() { if (s_M != null && Durum == Asama.Indirme) s_Hiz.Ekle(Time.realtimeSinceStartupAsDouble, s_M.Indirme.Inen); }

        /// <summary>İnmiş sürümün kataloğu uygulamanınkinden farklıysa onu açar, eskisini kaldırır. Açılamazsa son çalışan sürüme dönülür.</summary>
        static async Task KatalogAc()
        {
            var ilk = Addressables.InitializeAsync(false);
            await ilk.Task;
            if (s_Katalog == null) s_Katalog = ilk.Result;
            Addressables.Release(ilk);
            for (int k = 0; k < 3; k++)
            {
                var c = s_M.Etkin.Katalog;
                if (s_M.Icteki(c) != null) return;                  // uygulamanın kendi kataloğu zaten açık
                var h = Addressables.LoadContentCatalogAsync(s_M.Depo.DepoYolu(c), false);
                await h.Task;
                bool ok = h.Status == AsyncOperationStatus.Succeeded && h.Result != null;
                if (ok) { if (s_Katalog != null) Addressables.RemoveResourceLocator(s_Katalog); s_Katalog = h.Result; }
                Addressables.Release(h);
                if (ok) return;
                Debug.LogError("[SonCephe] içerik kataloğu açılamadı: " + s_M.Etkin.surum);
                s_M.Basarisiz(); s_Yol.Clear();
            }
        }

        /// <summary>Addressables bir paketi açarken: inmişse depodaki dosya, uygulamadaysa oradaki dosya, hiçbiri değilse sunucudaki adresi.</summary>
        static string Yonlendir(IResourceLocation l)
        {
            string id = l.InternalId;
            if (s_M == null || !id.EndsWith(".bundle", StringComparison.Ordinal)) return id;
            if (s_Yol.TryGetValue(id, out var y)) return y;
            int i = Math.Max(id.LastIndexOf('/'), id.LastIndexOf('\\'));
            if (!s_M.Etkin.dosyalar.TryGetValue(id.Substring(i + 1), out var d)) return id;
            var ic = s_M.Icteki(d);
            if (ic != null) y = Addressables.RuntimePath + "/" + ic.yol;
            else if (s_M.Depo.Var(d)) y = s_M.Depo.DepoYolu(d);
            else return IndirmeCekirdegi.Adres(PaketListesi.Taban(s_M.Ic.adres) + s_M.Ic.platform + "/", d);   // saklanmaz: birim sonradan inebilir
            s_Yol[id] = y;
            return y;
        }

        /// <summary>Oyun içerikle birlikte çalışıyor: yeni sürüm sağlam sayılır. Lobi açılınca çağrılır; çağrılmazsa panel açılıştan bir süre sonra kendisi çağırır.</summary>
        public static async void Hazir()
        {
            if (s_M == null || s_Hazir || Durum != Asama.Bitti) return;
            s_Hazir = true;
            try
            {
                s_M.Hazir();
                int n = await s_M.TamDenetim(false, CancellationToken.None);
                if (n > 0) Debug.LogWarning("[SonCephe] içerik: " + n + " bozuk dosya silindi, sonraki açılışta yeniden iner");
            }
            catch (Exception e) { Debug.LogWarning("[SonCephe] içerik denetimi: " + e.Message); }
        }

        // ---- isteğe bağlı birimler (birim adları paket_listesi.json "istege"; ör. haritalar)
        public static bool PaketHazir(string birim) => s_M == null || s_M.PaketHazir(birim);
        /// <summary>İnmesi gereken bayt; hazırsa 0.</summary>
        public static long PaketBoyutu(string birim) => s_M == null ? 0 : s_M.PaketBoyutu(birim);

        /// <summary>Birimleri indirir (harita kartındaki "İndir"). true: hazır. Duraklatılırsa ya da hata olursa false; HataYazisi dolar, yeniden çağrılınca kaldığı yerden sürer.</summary>
        public static async Task<bool> PaketIndir(params string[] birimler)
        {
            if (s_M == null) return true;
            if (Durum != Asama.Bitti) return false;
            s_Hiz.Sifirla(); Durum = Asama.Indirme; HataYazisi = "";
            try { using (s_Dur = new CancellationTokenSource()) await s_M.PaketIndir(birimler, s_Dur.Token); return true; }
            catch (GuncellemeHatasi e) { HataYazisi = GuncellemeHatasi.Yazi(e); return false; }
            finally { Durum = Asama.Bitti; }
        }

        public static void PaketSil(string birim) { if (s_M != null) { s_M.PaketSil(birim); s_Yol.Clear(); } }
    }
}
