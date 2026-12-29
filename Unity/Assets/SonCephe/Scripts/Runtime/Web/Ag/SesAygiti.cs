using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

namespace SonCephe.Web.Ag
{
    /// <summary>Sunucu üzerinden aktarılan takım konuşmasının mikrofonu ve hoparlörü (LiveKit kendi aygıtını kullanır).</summary>
    [DisallowMultipleComponent]
    public sealed class SesAygiti : MonoBehaviour, ISesAygiti
    {
        sealed class Calan
        {
            public AudioSource Kaynak; public SesKuyrugu Kuyruk; public AudioClip Klip;
            public void Oku(float[] v) => Kuyruk.Oku(v, v.Length, 1); // ses iş parçacığı
        }

        readonly Dictionary<string, Calan> calanlar = new Dictionary<string, Calan>();
        readonly float[] parca = new float[SesKodek.Parca];
        Action<float[]> alici;
        AudioClip mik;
        float[] ham;
        int okunan, parcaN;
        double kesir, toplam;
        int toplamN;

        public async Task<bool> IzinIste()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (Permission.HasUserAuthorizedPermission(Permission.Microphone)) return true;
            var s = new TaskCompletionSource<bool>();
            var g = new PermissionCallbacks();
            g.PermissionGranted += _ => s.TrySetResult(true);
            g.PermissionDenied += _ => s.TrySetResult(false);
            Permission.RequestUserPermission(Permission.Microphone, g);
            return await s.Task;
#else
            if (Application.HasUserAuthorization(UserAuthorization.Microphone)) return true;
            var s = new TaskCompletionSource<bool>();
            var i = Application.RequestUserAuthorization(UserAuthorization.Microphone);
            i.completed += _ => s.TrySetResult(true);
            await s.Task;
            return Application.HasUserAuthorization(UserAuthorization.Microphone);
#endif
        }

        public bool MikrofonAc(Action<float[]> a)
        {
            if (Microphone.devices.Length == 0) return false;
            Microphone.GetDeviceCaps(null, out int enAz, out int enCok);
            int hz = enAz == 0 && enCok == 0 ? SesKodek.Hz : Mathf.Clamp(SesKodek.Hz, enAz, enCok);
            mik = Microphone.Start(null, true, 1, hz);
            if (mik == null) return false;
            alici = a;
            okunan = parcaN = toplamN = 0;
            kesir = toplam = 0;
            enabled = true;
            return true;
        }

        public void MikrofonKapat()
        {
            alici = null;
            if (mik == null) return;
            Microphone.End(null);
            Destroy(mik);
            mik = null;
        }

        void Awake() { enabled = false; }

        // Yalnız mikrofon açıkken çalışır: aygıtın hızından 16 kHz'e ortalamayla indirir (web/ses.js sc-mik)
        void Update()
        {
            if (mik == null || alici == null) { enabled = false; return; }
            int yer = Microphone.GetPosition(null), boy = mik.samples;
            int n = (yer - okunan + boy) % boy;
            if (n == 0) return;
            if (ham == null || ham.Length != n * mik.channels) ham = new float[Mathf.Min(n, boy) * mik.channels];
            if (!mik.GetData(ham, okunan)) return;
            int kn = mik.channels;
            double oran = mik.frequency / (double)SesKodek.Hz;
            okunan = yer;
            for (int k = 0; k < n; k++)
            {
                toplam += ham[k * kn]; toplamN++; kesir++;
                if (kesir < oran) continue;
                kesir -= oran;
                parca[parcaN++] = (float)(toplam / toplamN);
                toplam = 0; toplamN = 0;
                if (parcaN < SesKodek.Parca) continue;
                parcaN = 0;
                if (alici != null) alici(parca);
            }
        }

        public void Cal(string gid, SesKuyrugu kuyruk)
        {
            Kaldir(gid);
            var g = new GameObject("Ses " + gid);
            g.transform.SetParent(transform, false);
            var k = g.AddComponent<AudioSource>();
            var c = new Calan { Kaynak = k, Kuyruk = kuyruk };
            c.Klip = AudioClip.Create("ses", SesKodek.Hz, 1, SesKodek.Hz, true, c.Oku);
            k.clip = c.Klip;
            k.loop = true;
            k.spatialBlend = 0;
            k.bypassReverbZones = true;
            k.Play();
            calanlar[gid] = c;
        }

        /// <summary>AudioSource 1'den yüksek açılamaz: 1-2 arası istenen düzey 1'de kalır.</summary>
        public void Duzey(string gid, float duzey) { if (calanlar.TryGetValue(gid, out var c)) c.Kaynak.volume = Mathf.Clamp01(duzey); }

        void Kaldir(string gid)
        {
            if (!calanlar.TryGetValue(gid, out var c)) return;
            calanlar.Remove(gid);
            c.Kaynak.Stop();
            Destroy(c.Kaynak.gameObject);
            Destroy(c.Klip);
        }

        public void HepsiniSustur()
        {
            foreach (var g in new List<string>(calanlar.Keys)) Kaldir(g);
        }

        void OnDestroy() { MikrofonKapat(); HepsiniSustur(); }
    }
}
