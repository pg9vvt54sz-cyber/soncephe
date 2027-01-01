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
        readonly YankiHatti yanki = new YankiHatti(); readonly Seyreltici seyrelt = new Seyreltici();
        Action<float[]> alici;
        AudioClip mik;
        float[] ham;
        int okunan; long an = -1, atla; // son okunuşta hoparlöre yazılan örnek · uzun takılmada geçilen mikrofon örnekleri (16 kHz)
        // süzgeç ana iş parçacığını meşgul etmez: gelen örnekler arka planda temizlenir, sonraki karede gönderilir
        readonly List<float> gelen = new List<float>(4096); readonly Queue<float[]> hazir = new Queue<float[]>(); Task isi; Action isle;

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
            mik = Microphone.Start(null, true, 4, hz);
            if (mik == null) return false;
            alici = a;
            okunan = 0; an = -1; atla = 0;
            seyrelt.Kur(mik.frequency); gelen.Clear(); hazir.Clear(); yanki.Basla(); HoparlorKaydi.Acik = true; if (isle == null) isle = () => yanki.Isle(p => hazir.Enqueue((float[])p.Clone()));
            enabled = true;
            return true;
        }

        public void MikrofonKapat()
        {
            alici = null; HoparlorKaydi.Acik = false;
            if (isi != null) { try { isi.Wait(500); } catch (AggregateException) { } isi = null; }
            if (mik == null) return;
            Microphone.End(null);
            Destroy(mik);
            mik = null;
        }

        void Awake() { enabled = false; }

        // Yalnız mikrofon açıkken çalışır: aygıtın hızından 16 kHz'e indirir, yankıyı siler
        void Update()
        {
            if (mik == null || alici == null) { enabled = false; return; }
            int yer = Microphone.GetPosition(null), boy = mik.samples;
            int n = (yer - okunan + boy) % boy;
            if (isi == null || isi.IsCompleted)
            {
                if (isi != null && isi.IsFaulted) { Debug.LogException(isi.Exception); yanki.Basla(); }
                while (hazir.Count > 0 && alici != null) alici(hazir.Dequeue());
                if (alici == null) return; // gönderirken kapandı
                if (atla > 0) { yanki.Atla((int)atla); atla = 0; } yanki.An = an; for (int i = 0; i < gelen.Count; i++) yanki.Ekle(gelen[i]); isi = gelen.Count > 0 ? Task.Run(isle) : null; gelen.Clear();
            }
            if (n == 0) return; an = HoparlorKaydi.Yazilan;
            int enCok = mik.frequency / 2; if (n > enCok) { int g = n - enCok; okunan = (okunan + g) % boy; n = enCok; atla += gelen.Count + (long)g * SesKodek.Hz / mik.frequency; gelen.Clear(); } // oyun yarım saniyeden uzun takıldı: eskisi gönderilmez, zamanı sayılır
            if (ham == null || ham.Length != n * mik.channels) ham = new float[n * mik.channels];
            if (!mik.GetData(ham, okunan)) return;
            int kn = mik.channels;
            okunan = yer;
            for (int k = 0; k < n; k++) if (seyrelt.Ver(ham[k * kn], out float v)) gelen.Add(v);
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
