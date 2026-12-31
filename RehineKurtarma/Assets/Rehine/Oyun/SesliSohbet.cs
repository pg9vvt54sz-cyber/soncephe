using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if REHINE_LIVEKIT
using LiveKit;
using LiveKit.Proto;
#endif

namespace Rehine
{
    /// <summary>
    /// Kendi sunucundaki LiveKit ile sesli sohbet. Lobideyken lobi kanalı, odada ve maçta yalnız takım kanalı. Oda jetonunu oyun sunucusu kısa ömürlü üretir;
    /// telefon hangi kanala gireceğini seçemez. Opus, yankı giderme, gürültü azaltma ve otomatik kazanç SDK'nın kendi ses işleyicisindendir.
    /// </summary>
    public sealed class SesliSohbet : MonoBehaviour
    {
        public static SesliSohbet b; public bool MikrofonAcik { get; private set; } public bool HoparlorAcik => Ayar.Hoparlor; public string Durum { get; private set; } = "Kapalı"; public bool SunucudaVar;
        string kanal = "", bagliKanal = ""; float sonrakiDeneme; int deneme; bool istendi; readonly HashSet<string> konusan = new HashSet<string>(); public readonly Dictionary<int, string> adlar = new Dictionary<int, string>();
        void Awake() { b = this; }
        static string Kim(int id) => "rk-" + id;
        /// <summary>Kişi ayarı takma adla saklanır (kimlik numarası her girişte değişir).</summary>
        string Ad(string kim) { return kim.StartsWith("rk-") && int.TryParse(kim.Substring(3), out int i) && adlar.TryGetValue(i, out var a) ? a : kim; }
        /// <summary>"" bağlantı yok, "lobi" ya da oda numarası.</summary>
        public void Kanal(string k) { if (k == kanal) return; kanal = k; Kopar(); deneme = 0; sonrakiDeneme = 0; if (k == "") Durum = "Kapalı"; }
        public bool Konusuyor(int id) => id != 0 && konusan.Contains(Kim(id));
        public void HoparlorDegis() { Ayar.Hoparlor = !Ayar.Hoparlor; Duzeyler(); }
        public void MikrofonDegis() { if (MikrofonAcik) { MikrofonAcik = false; Yayin(); return; } StartCoroutine(MikrofonAc()); }
        IEnumerator MikrofonAc()
        {
            if (!SunucudaVar) { Oyun.b.Not("Sesli sohbet bu sunucuda kurulu değil"); yield break; }
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone)) { UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Microphone); float t = 0; while (t < 20 && !UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone)) { t += Time.unscaledDeltaTime; yield return null; } }
            if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Microphone)) { Oyun.b.Not("Mikrofon izni verilmedi"); yield break; }
#else
            yield return Application.RequestUserAuthorization(UserAuthorization.Microphone); if (!Application.HasUserAuthorization(UserAuthorization.Microphone)) { Oyun.b.Not("Mikrofon izni verilmedi. Telefonun Ayarlar bölümünden açabilirsin"); yield break; }
#endif
            MikrofonAcik = true; Yayin();
        }
        void Update()
        {
            if (kanal == "" || Bagli || istendi && Time.unscaledTime < sonrakiDeneme) return; if (Time.unscaledTime < sonrakiDeneme || !SunucudaVar || Baglaniyor) return; istendi = true; deneme++; sonrakiDeneme = Time.unscaledTime + Mathf.Min(20, 2 + deneme * 2); Durum = "Bağlanıyor…"; Oyun.b.Yolla(new Yazici().Yeni(Kod.SesIste));
        }
        public void Jeton(int tur, string url, string jeton)
        {
            istendi = false; if (tur == 255) { SunucudaVar = false; Durum = "Sunucuda kapalı"; return; } if (kanal == "" || (tur == 0) != (kanal == "lobi")) { sonrakiDeneme = Time.unscaledTime + 1; return; } StartCoroutine(Baglan(url, jeton, kanal));
        }
        void OnApplicationPause(bool dur)
        {
            // arka planda mikrofon kapanır; dönünce bağlantı yoklanır, kopmuşsa yeniden kurulur
            if (dur) { YayinKapat(); return; } if (kanal == "") return; if (!Bagli) { Kopar(); deneme = 0; sonrakiDeneme = Time.unscaledTime + .5f; } else Yayin();
        }
        void OnDestroy() { Kopar(); }

#if REHINE_LIVEKIT
        sealed class Calan { public GameObject g; public AudioSource a; public AudioStream s; public string kim; }
        Room oda; readonly Dictionary<string, Calan> calan = new Dictionary<string, Calan>(); LocalAudioTrack iz; MicrophoneSource mik; GameObject mikNesne; int nesil; bool Baglaniyor; public bool Bagli => oda != null && !Baglaniyor && oda.IsConnected;

        IEnumerator Baglan(string url, string jeton, string hedef)
        {
            Kopar(); Baglaniyor = true; var o = new Room(); oda = o; o.TrackSubscribed += (t, p, k) => { if (o == oda && t is RemoteAudioTrack s) Cal(s, p.Sid, k.Identity); }; o.TrackUnsubscribed += (t, p, k) => { if (o == oda) Sustur(p.Sid); };
            o.ActiveSpeakersChanged += l => { if (o != oda) return; konusan.Clear(); foreach (var k in l) konusan.Add(k.Identity); }; o.DisconnectedWithReason += (x, n) => { if (o != oda || Baglaniyor) return; Kopar(); Durum = "Koptu, yeniden bağlanıyor…"; sonrakiDeneme = Time.unscaledTime + 1.5f; };
            LiveKit.Internal.Threading.YieldInstruction y = null; try { y = o.Connect(url, jeton, new LiveKit.RoomOptions { AutoSubscribe = true, AdaptiveStream = false, Dynacast = false }); } catch (Exception e) { Debug.LogWarning("Ses: " + e.Message); }
            if (y != null) while (!y.IsDone) yield return null; if (o != oda) { Birak(o); yield break; } Baglaniyor = false; if (y == null || y.IsError || kanal != hedef) { Kopar(); Durum = "Bağlanamadı, yeniden denenecek"; yield break; } bagliKanal = hedef; deneme = 0; Durum = "Bağlı"; Yayin();
        }
        static void Birak(Room o) { try { o.Disconnect(); o.Dispose(); } catch (Exception e) { Debug.LogWarning("Ses: " + e.Message); } }
        void Kopar() { YayinKapat(); foreach (var s in new List<string>(calan.Keys)) Sustur(s); konusan.Clear(); Baglaniyor = false; istendi = false; bagliKanal = ""; if (oda != null) { var o = oda; oda = null; Birak(o); } }
        void Cal(RemoteAudioTrack t, string sid, string kim)
        {
            Sustur(sid); var g = new GameObject("Ses " + kim); g.transform.SetParent(transform, false); var a = g.AddComponent<AudioSource>(); a.spatialBlend = 0; a.bypassEffects = true; a.bypassReverbZones = true; var c = new Calan { g = g, a = a, kim = kim }; calan[sid] = c; Duzey(c); c.s = new AudioStream(t, a);
        }
        void Sustur(string sid) { if (!calan.TryGetValue(sid, out var c)) return; calan.Remove(sid); if (c.s != null) c.s.Dispose(); Destroy(c.g); }
        void Duzey(Calan c) { string a = Ad(c.kim); c.a.volume = !Ayar.Hoparlor || Ayar.KisiSus(a) ? 0 : Mathf.Clamp01(Ayar.SohbetSes * Ayar.KisiSes(a)); }
        public void Duzeyler() { foreach (var c in calan.Values) Duzey(c); }
        void Yayin() { if (MikrofonAcik && Bagli) { if (iz == null) StartCoroutine(YayinAc()); } else YayinKapat(); }
        IEnumerator YayinAc()
        {
            YayinKapat(); int n = ++nesil; LiveKit.Internal.Threading.YieldInstruction y = null; try
            {
                mikNesne = new GameObject("Mikrofon"); mikNesne.transform.SetParent(transform, false); mik = new MicrophoneSource(null, mikNesne, AudioProcessingOptions.Default); iz = LocalAudioTrack.CreateAudioTrack("mikrofon", mik, oda); mik.Start();
                y = oda.LocalParticipant.PublishTrack(iz, new TrackPublishOptions { Source = TrackSource.SourceMicrophone, AudioEncoding = new AudioEncoding { MaxBitrate = 24000 }, Dtx = true, Red = true });
            }
            catch (Exception e) { Debug.LogWarning("Mikrofon: " + e.Message); }
            if (y != null) while (!y.IsDone) yield return null; if (n != nesil) yield break; if (y == null || y.IsError) { YayinKapat(); MikrofonAcik = false; Oyun.b.Not("Mikrofon açılamadı"); }
        }
        void YayinKapat() { nesil++; if (iz != null && oda != null && oda.IsConnected) oda.LocalParticipant.UnpublishTrack(iz, true); iz = null; if (mik != null) { mik.Stop(); mik.Dispose(); mik = null; } if (mikNesne != null) { Destroy(mikNesne); mikNesne = null; } }
#else
        public bool Bagli => false; bool Baglaniyor => false; IEnumerator Baglan(string u, string j, string h) { Durum = "Ses paketi yok"; yield break; } void Kopar() { bagliKanal = ""; } public void Duzeyler() { } void Yayin() { } void YayinKapat() { }
#endif
        public bool DogruKanal => Bagli && bagliKanal == kanal;
    }
}
