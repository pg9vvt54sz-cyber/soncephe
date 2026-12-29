#if SC_LIVEKIT
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LiveKit;
using LiveKit.Proto;
using UnityEngine;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// LiveKit odası (resmî SDK: io.livekit.livekit-sdk 2.2.0; kurulum: Belgeler/LIVEKIT.md). Paket projede YOKTUR; eklenince SC_LIVEKIT kendiliğinden tanımlanır ve bu derleme devreye girer.
    /// Yayın ayarları web/sesag.js ile aynıdır: 24 kbit/sn, sessizlikte yayın yok (dtx), 'tumu' dışında yedekli paket (red).
    /// </summary>
    public sealed class LiveKitOda : ISesOda
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Kaydol() => SesKonusma.OdaKur = () => new LiveKitOda();

        sealed class Calan { public GameObject Nesne; public AudioSource Kaynak; public AudioStream Akis; }

        const int BitHizi = 24000;
        readonly Room oda = new Room();
        readonly List<SesYayini> yayinlar = new List<SesYayini>();
        readonly Dictionary<string, SesYayini> yayinNo = new Dictionary<string, SesYayini>();
        readonly Dictionary<SesYayini, RemoteTrackPublication> kaynak = new Dictionary<SesYayini, RemoteTrackPublication>();
        readonly Dictionary<SesYayini, float> duzeyler = new Dictionary<SesYayini, float>();
        readonly Dictionary<string, Calan> calanlar = new Dictionary<string, Calan>();
        readonly List<string> konusan = new List<string>();
        LocalAudioTrack iz;
        MicrophoneSource mik;
        GameObject mikNesne;
        bool kapandi, sus;
        int yayinNesil;

        /// <summary>SDK kısa kopmada kendi yeniden bağlanır; o sırada da bağlı sayılır, bittiyse <see cref="Kapandi"/> gelir.</summary>
        public bool Bagli => !kapandi && oda.IsConnected;
        public event Action<SesOdaSonu> Kapandi;
        public IReadOnlyList<SesYayini> Yayinlar => yayinlar;

        public LiveKitOda()
        {
            oda.TrackPublished += (p, k) => Ekle(p, k);
            oda.TrackUnpublished += (p, k) => Cikar(p.Sid);
            oda.TrackMuted += (p, k) => SessizYaz(p.Sid, true);
            oda.TrackUnmuted += (p, k) => SessizYaz(p.Sid, false);
            oda.TrackSubscribed += (t, p, k) => { if (t is RemoteAudioTrack s) Cal(s, p); };
            oda.TrackUnsubscribed += (t, p, k) => Sustur(p.Sid);
            oda.ActiveSpeakersChanged += l => { konusan.Clear(); foreach (var k in l) konusan.Add(k.Identity); };
            oda.DisconnectedWithReason += (o, n) =>
            {
                if (kapandi) return;
                Temizle();
                Kapandi?.Invoke(n == DisconnectReason.DuplicateIdentity ? SesOdaSonu.BaskaCihaz : n == DisconnectReason.ParticipantRemoved || n == DisconnectReason.RoomDeleted ? SesOdaSonu.Cikarildi : SesOdaSonu.Koptu);
            };
        }

        /// <summary>SDK'nın bekletilen işi (coroutine) Task olarak; ana iş parçacığında sürer.</summary>
        static async Task<bool> Bitsin(LiveKit.Internal.Threading.YieldInstruction y) { while (!y.IsDone) await Task.Yield(); return !y.IsError; }

        public async Task Baglan(string adres, string jeton)
        {
            if (!await Bitsin(oda.Connect(adres, jeton, new LiveKit.RoomOptions { AutoSubscribe = false, AdaptiveStream = false, Dynacast = false }))) throw new AgHata("ses", "Ses odasına bağlanılamadı");
            if (kapandi) { oda.Disconnect(); return; }
            foreach (var k in oda.RemoteParticipants.Values) foreach (var p in k.Tracks.Values) Ekle(p, k);
        }

        void Ekle(RemoteTrackPublication p, RemoteParticipant k)
        {
            if (p.Kind != TrackKind.KindAudio || yayinNo.ContainsKey(p.Sid)) return;
            SesKanali kanal;
            switch (p.Name) { case "takim": kanal = SesKanali.Takim; break; case "yakin": kanal = SesKanali.Yakin; break; case "tumu": kanal = SesKanali.Tumu; break; default: return; }
            var y = new SesYayini { Gid = k.Identity, Kanal = kanal, Sessiz = p.Muted };
            yayinNo[p.Sid] = y;
            kaynak[y] = p;
            yayinlar.Add(y);
        }

        void Cikar(string sid)
        {
            Sustur(sid);
            if (!yayinNo.TryGetValue(sid, out var y)) return;
            yayinNo.Remove(sid);
            kaynak.Remove(y);
            duzeyler.Remove(y);
            yayinlar.Remove(y);
        }

        void SessizYaz(string sid, bool b) { if (yayinNo.TryGetValue(sid, out var y)) y.Sessiz = b; }

        void Cal(RemoteAudioTrack t, RemoteTrackPublication p)
        {
            Sustur(p.Sid);
            var g = new GameObject("Ses " + p.Sid);
            UnityEngine.Object.DontDestroyOnLoad(g);
            var a = g.AddComponent<AudioSource>();
            a.spatialBlend = 0;
            a.bypassReverbZones = true;
            a.volume = yayinNo.TryGetValue(p.Sid, out var y) && duzeyler.TryGetValue(y, out float d) ? Mathf.Clamp01(d) : 0;
            calanlar[p.Sid] = new Calan { Nesne = g, Kaynak = a, Akis = new AudioStream(t, a) };
        }

        void Sustur(string sid)
        {
            if (!calanlar.TryGetValue(sid, out var c)) return;
            calanlar.Remove(sid);
            c.Akis.Dispose();
            UnityEngine.Object.Destroy(c.Nesne);
        }

        /// <summary>AudioSource 1'den yüksek açılamaz: 1-2 arası istenen düzey 1'de kalır.</summary>
        public void Dinle(SesYayini y, bool abone, float duzey)
        {
            if (!kaynak.TryGetValue(y, out var p)) return;
            duzeyler[y] = duzey;
            if (y.Abone != abone) { y.Abone = abone; p.SetSubscribed(abone); if (!abone) Sustur(p.Sid); }
            if (calanlar.TryGetValue(p.Sid, out var c)) c.Kaynak.volume = Mathf.Clamp01(duzey);
        }

        public async Task Yayinla(SesKanali? kanal, float duzey)
        {
            YayinKapat();
            if (kanal == null || !Bagli) return;
            mikNesne = new GameObject("Ses mikrofonu");
            UnityEngine.Object.DontDestroyOnLoad(mikNesne);
            mik = new MicrophoneSource(null, mikNesne, AudioProcessingOptions.Default); // düzeyi otomatik kazanç ayarlar
            string ad = kanal == SesKanali.Takim ? "takim" : kanal == SesKanali.Yakin ? "yakin" : "tumu";
            iz = LocalAudioTrack.CreateAudioTrack(ad, mik, oda);
            int nesil = ++yayinNesil;
            mik.Start(); // izin yoksa hata verir; izni SesKonusma önceden ister
            var benim = iz;
            if (sus) ((ILocalTrack)iz).SetMute(true);
            bool tamam = await Bitsin(oda.LocalParticipant.PublishTrack(iz, new TrackPublishOptions { Source = TrackSource.SourceMicrophone, AudioEncoding = new AudioEncoding { MaxBitrate = BitHizi }, Dtx = true, Red = kanal != SesKanali.Tumu }));
            if (nesil != yayinNesil || iz != benim) return; // bu arada kapandı ya da kanal değişti
            if (tamam) { ((ILocalTrack)iz).SetMute(sus); return; }
            YayinKapat();
            throw new AgHata("ses", "Ses yayını açılamadı");
        }

        public void Sus(bool b) { sus = b; if (iz != null && Bagli) ((ILocalTrack)iz).SetMute(b); }

        void YayinKapat()
        {
            yayinNesil++;
            if (iz != null && Bagli) oda.LocalParticipant.UnpublishTrack(iz, true);
            iz = null;
            if (mik != null) { mik.Stop(); mik.Dispose(); mik = null; }
            if (mikNesne != null) { UnityEngine.Object.Destroy(mikNesne); mikNesne = null; }
        }

        public void Konusanlar(HashSet<string> l) { foreach (var g in konusan) l.Add(g); }

        void Temizle()
        {
            YayinKapat();
            foreach (var s in new List<string>(calanlar.Keys)) Sustur(s);
            yayinlar.Clear(); yayinNo.Clear(); kaynak.Clear(); duzeyler.Clear(); konusan.Clear();
        }

        public void Kapat()
        {
            if (kapandi) return;
            kapandi = true;
            Temizle();
            oda.Disconnect();
            oda.Dispose();
        }
    }
}
#endif
