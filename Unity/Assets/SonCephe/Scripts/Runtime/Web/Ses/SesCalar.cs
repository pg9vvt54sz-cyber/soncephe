using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Arac;
using SonCephe.Web.Performans;
using UnityEngine;

namespace SonCephe.Web.Ses
{
    /// <summary>Sürekli çalan ses (yağmur, füze ıslığı, motor). Her karede ya da değer değişince Ayarla; bitince Dur.</summary>
    public sealed class SesDongu
    {
        internal AudioSource a; internal AudioLowPassFilter f; internal SesGrubu grup; internal float refU, vol, hedef, hiz = 1f, hizHedef = 1f, kesim = SesKurallari.ACIK, kesHedef = SesKurallari.ACIK, duvarT, tau = .08f; internal bool uc, bitti, boguk; internal Vector3 yer;
        public bool Caliyor => !bitti;
        public void Ayarla(Vector3 konum, float ses, float hizi = 1f) { yer = konum; hedef = ses; hizHedef = hizi; }
        public void Ayarla(float ses, float hizi = 1f) { hedef = ses; hizHedef = hizi; }
        /// <summary>Sesi boğar (kapalı yer, sığınak).</summary>
        public void Boguk(bool ac) { boguk = ac; }
        /// <summary>Yumuşakça susar.</summary>
        public void Dur() { bitti = true; hedef = 0f; tau = .06f; }
    }

    /// <summary>Araç motoru: ailesinin 3-4 devir kaydı birbirine karışarak çalar (motorses.js).</summary>
    public sealed class MotorSesi
    {
        internal AudioSource[] a; internal AudioLowPassFilter[] f; internal MotorAilesi aile; internal float perde, refU, vol, volH, kes = 2000f, kesH = 2000f, duvar = 1f, duvarT; internal float[] pay, hiz, payS, hizS; internal bool bitti; internal Vector3 yer; /// <summary>Oyuncunun içinde olduğu araç: kamerayla arasına giren duvar motoru boğuklaştırmaz.</summary>
        public bool ben;
        public bool Caliyor => !bitti;
        /// <summary>vol: uzaktan ya da içeriden dinleme payı; devir ve yuk 0..1.</summary>
        public void Ayarla(Vector3 konum, float ses, float devir, float yuk)
        {
            yer = konum; SesKurallari.Karisim(aile.frekans, aile.devirAz, aile.devirCok, devir, perde, pay, hiz);
            volH = ses * SesKurallari.MotorSes(aile.sesAz, aile.sesCok, devir, yuk); kesH = SesKurallari.MotorKesim(aile.kesAz, aile.kesCok, devir, yuk);
        }
        public void Dur() { bitti = true; volH = 0f; }
    }

    /// <summary>
    /// Oyunun ses kapısı: sesler.json tablosunu okur. Tek atımlık sesler SesHavuzu'ndan çalar (öncelik, sınır, gecikme, duvar orada); döngü, motor, müzik, oda yankısı ve
    /// grup düzeyleri buradadır (sesler.js, motorses.js). Sürekli seslerin kaynakları yeniden kullanılır.
    /// </summary>
    [DefaultExecutionOrder(90)]
    public class SesCalar : MonoBehaviour
    {
        static SesCalar s_Ben; static bool s_Kapaniyor;
        static readonly Dictionary<string, AudioClip> s_Klip = new Dictionary<string, AudioClip>(48); static readonly HashSet<string> s_Yolda = new HashSet<string>();   // yalnız sürekli sesler
        static readonly float[] s_Duzey = { 1f, 1f, 1f, 1f, 1f, 1f }; static float s_Ana = 1f, s_Efekt = 1f; static bool s_Sessiz, s_DuzeyKuruldu; static AnimationCurve s_Duz; static readonly System.Random s_R = new System.Random();

        /// <summary>Nokta bina içinde mi; içerideyse yankı açılır. Harita bağlar. Duvar için SesHavuzu.Engel.</summary>
        public static Func<Vector3, bool> Icerde;
        /// <summary>Yakında son ateş ve son yabancı ayak sesi zamanı (Time.time); fon müziği buna göre kısılır.</summary>
        public static float SonAtes { get; private set; } = -99f;
        public static float SonAdim { get; private set; } = -99f;

        readonly List<SesDongu> _d = new List<SesDongu>(16); readonly List<MotorSesi> _m = new List<MotorSesi>(16);
        readonly Stack<AudioSource> _bos = new Stack<AudioSource>(); AudioSource _muzik; string _muzikAd = ""; float _muzikH, _muzikV; AudioReverbZone _yanki; float _icT, _yankiS, _yankiH; AudioListener _dinL;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Ben = null; s_Kapaniyor = false; s_Klip.Clear(); s_Yolda.Clear(); s_Duz = null; Icerde = null; SonAtes = SonAdim = -99f; s_DuzeyKuruldu = false; s_Sessiz = false; }

        static SesCalar Ben()
        {
            if (s_Ben != null || s_Kapaniyor) return s_Ben;
            var g = new GameObject("SesCalar"); DontDestroyOnLoad(g); return s_Ben = g.AddComponent<SesCalar>();
        }

        void Awake()
        {
            s_Duz = AnimationCurve.Constant(0f, 1f, 1f);
            // oda yankısı (sesler.js yanki: 0,7 sn, kazanç 0,34)
            var y = new GameObject("Yanki"); y.transform.SetParent(transform, false); _yanki = y.AddComponent<AudioReverbZone>(); _yanki.minDistance = 90000f; _yanki.maxDistance = 100000f; _yanki.reverbPreset = AudioReverbPreset.User; _yanki.decayTime = .7f; _yanki.decayHFRatio = .45f; _yanki.room = -10000; _yanki.roomHF = -600; _yanki.reflections = -1200; _yanki.reverb = 0; _yanki.enabled = false;
        }

        AudioSource Yeni(string ad)
        {
            var g = new GameObject(ad); g.transform.SetParent(transform, false); var a = g.AddComponent<AudioSource>(); var f = g.AddComponent<AudioLowPassFilter>(); f.enabled = false;
            a.playOnAwake = false; a.dopplerLevel = 0f; a.rolloffMode = AudioRolloffMode.Custom; a.SetCustomCurve(AudioSourceCurveType.CustomRolloff, s_Duz); a.maxDistance = 5000f; a.bypassReverbZones = true; g.SetActive(false); return a;
        }

        // ---- düzeyler
        /// <summary>Ayar ekranı: grup düzeyi 0..1.</summary>
        public static void Duzey(SesGrubu g, float v) { DuzeyKur(); s_Duzey[(int)g] = Mathf.Clamp01(v); DuzeyYaz(); }
        /// <summary>Genel ses, efekt sesi (silah, adım, araç, ortam gruplarını çarpar) ve sessiz.</summary>
        public static void Genel(float ana, float efekt, bool sessiz) { DuzeyKur(); s_Ana = Mathf.Clamp01(ana); s_Efekt = Mathf.Clamp01(efekt); s_Sessiz = sessiz; DuzeyYaz(); }
        static void DuzeyKur() { if (s_DuzeyKuruldu || !SesVeri.Hazir) return; s_DuzeyKuruldu = true; for (int i = 0; i < 6; i++) s_Duzey[i] = SesVeri.Varsayilan((SesGrubu)i); s_Ana = SesVeri.VarsayilanAna; s_Efekt = SesVeri.VarsayilanEfekt; DuzeyYaz(); }
        static void DuzeyYaz() { for (int i = 0; i < 6; i++) SesHavuzu.Duzey[i] = SesKurallari.GrupSes(i, s_Duzey[i], s_Ana, s_Efekt, s_Sessiz); }
        static float GrupSes(SesGrubu g) => SesHavuzu.Duzey[(int)g];

        // ---- yükleme
        /// <summary>Tek atımlık sesleri önceden açar (yükleme ekranı). adlar boşsa lobide de duranlar (onyuk) açılır.</summary>
        public static async Task Hazirla(IEnumerable<string> adlar = null)
        {
            await SesVeri.Yukle(); DuzeyKur(); if (!SesVeri.Hazir) return;
            if (adlar == null) { var L = new List<string>(); foreach (var s in SesVeri.Sesler.Values) if (s.onyuk) L.Add(s.ad); adlar = L; }
            await SesHavuzu.Hazirla(adlar);
        }

        static async Task Yukle(string ad)
        {
            if (s_Klip.ContainsKey(ad) || !s_Yolda.Add(ad)) return;
            var c = await Icerik.Al<AudioClip>("Ses/" + ad); s_Yolda.Remove(ad); s_Klip[ad] = c;   // null: yok, yeniden istenmez
        }
        static AudioClip Klip(string ad) { if (s_Klip.TryGetValue(ad, out var c)) return c; if (!s_Yolda.Contains(ad)) _ = Yukle(ad); return null; }

        /// <summary>Maç seslerini bırakır; lobide duranlar ve müzik kalır.</summary>
        public static void Birak()
        {
            var kalsin = new HashSet<string>(); foreach (var b in SesVeri.Sesler.Values) if (b.onyuk) kalsin.Add(b.ad);
            SesHavuzu.Birak(kalsin); if (s_Ben == null) return;
            foreach (var d in s_Ben._d) s_Ben.Koy(d.a); foreach (var m in s_Ben._m) { m.bitti = true; foreach (var a in m.a) s_Ben.Koy(a); }
            foreach (var d in s_Ben._d) d.bitti = true; s_Ben._d.Clear(); s_Ben._m.Clear();
            foreach (var ad in new List<string>(s_Klip.Keys)) if (s_Ben._muzikAd != ad) { if (s_Klip[ad] != null) Icerik.Birak<AudioClip>("Ses/" + ad); s_Klip.Remove(ad); }
        }

        // ---- tek atımlık
        static SesGrubu Grup(string ad) { var b = SesVeri.Sec(ad, 0f); return b != null ? b.grup : SesGrubu.Ortam; }
        static bool Kurulu() { if (SesVeri.Hazir) { DuzeyKur(); return true; } _ = SesVeri.Yukle(); return false; }
        /// <summary>Oyuncunun kendisinden gelen ya da arayüz sesi (3B değil); grubu tablodan bulunur.</summary>
        public static bool Cal(string ad, float vol = 1f, float hiz = 1f) { if (!Kurulu()) return false; var g = Grup(ad); if (g == SesGrubu.Silah) SonAtes = Time.time; return SesHavuzu.Cal(ad, g, vol, hiz); }
        /// <summary>Dünyadaki bir noktadan ses. uzak: duyulduğu en uzak mesafe, refU: tam ses mesafesi.</summary>
        public static bool Cal(string ad, Vector3 yer, float vol = 1f, float hiz = 1f, float uzak = 120f, float refU = 4f, SesGrubu? grup = null)
        {
            if (!Kurulu()) return false;
            var g = grup ?? Grup(ad); if (!SesHavuzu.Cal(ad, yer, g, vol, hiz, uzak, refU)) return false;
            if (g == SesGrubu.Silah && KareYonetici.Kulak(out var c) && (yer - c).sqrMagnitude < 19600f) SonAtes = Time.time;
            return true;
        }
        /// <summary>Olayın sesini web'deki sabit düzey, hız ve uzaklığıyla çalar (sesler.json "calmalar"). Değeri hesaplanan olaylarda Cal kullanılır.</summary>
        public static bool Olay(string ad, Vector3 yer) { if (!Kurulu()) return false; var o = SesVeri.Olay(ad); return o != null ? o.yerde ? Cal(ad, yer, o.vol, o.hiz, o.uzak) : Cal(ad, o.vol, o.hiz) : Cal(ad, yer); }

        /// <summary>Ayak sesi. zemin: asfalt, beton, toprak, cimen, metal, tahta, moloz, su. tur: 0 eğilerek, 1 yürüme, 2 koşu, 3 depar.</summary>
        public static void Adim(Vector3 yer, string zemin, int tur, bool ben)
        {
            tur = Mathf.Clamp(tur, 0, 3); SesKurallari.Adim(tur, ben, (float)s_R.NextDouble(), out float v, out float h, out float u);
            if (!ben && tur > 0 && KareYonetici.Kulak(out var c) && (yer - c).sqrMagnitude < 576f) SonAdim = Time.time;
            Cal(AdimAdi(zemin), yer, v, h, u, 2.6f);
            if (tur >= 2 && s_R.NextDouble() < .3) Cal("ekipman", yer, (ben ? .1f : .2f) * (tur - 1), .95f + .1f * (float)s_R.NextDouble(), 18f, 2f);
        }
        static string AdimAdi(string z) { switch (z) { case "asfalt": return "ad_asfalt"; case "beton": return "ad_beton"; case "cimen": return "ad_cimen"; case "metal": return "ad_metal"; case "tahta": return "ad_tahta"; case "moloz": return "ad_moloz"; case "su": return "ad_su"; default: return "ad_toprak"; } }

        // ---- döngü ve motor
        /// <summary>Sürekli ses başlatır; ses henüz yüklenmediyse null (sonra yeniden istenir). uc false: 3B değil.</summary>
        public static SesDongu Dongu(string ad, float vol, bool uc = true, float refU = 8f, SesGrubu? grup = null)
        {
            if (!Kurulu()) return null;
            var b = SesVeri.Sec(ad, (float)s_R.NextDouble()); var kl = b != null ? Klip(b.ad) : null; var s = Ben(); if (kl == null || s == null) return null;
            var a = s.Al(kl, uc); var d = new SesDongu { a = a, f = a.GetComponent<AudioLowPassFilter>(), grup = grup ?? b.grup, refU = refU, vol = vol, hedef = vol, uc = uc, yer = Dinleyen() };
            a.time = (float)s_R.NextDouble() * kl.length * .98f; a.volume = 0f; a.Play(); s._d.Add(d); return d;
        }

        /// <summary>Aracın motorunu başlatır (AracVeri tablosu); kayıtlar yüklenene kadar null döner. Taramalı tank, helikopter ve uçakta tek döngü için Dongu(bilgi.ses) kullanılır.</summary>
        public static MotorSesi Motor(AracBilgi arac)
        {
            var ai = arac != null ? AracVeri.Motor(arac.motorAile) : null; var s = Ben(); if (ai == null || s == null) return null;
            int n = ai.frekans.Length; var kl = new AudioClip[n]; bool hz = true;
            for (int i = 0; i < n; i++) { kl[i] = Klip("motor_" + ai.id + i); if (kl[i] == null) hz = false; }
            if (!hz) return null;
            var m = new MotorSesi { aile = ai, perde = SesKurallari.Perde(arac.id), refU = arac.tip == "agir" ? 12f : 8f, a = new AudioSource[n], f = new AudioLowPassFilter[n], pay = new float[n], hiz = new float[n], payS = new float[n], hizS = new float[n], yer = Dinleyen() };
            for (int i = 0; i < n; i++) { m.a[i] = s.Al(kl[i], true); m.f[i] = m.a[i].GetComponent<AudioLowPassFilter>(); m.hizS[i] = m.hiz[i] = 1f; m.a[i].time = (float)s_R.NextDouble() * kl[i].length * .98f; m.a[i].volume = 0f; m.a[i].Play(); }
            s._m.Add(m); return m;
        }

        AudioSource Al(AudioClip c, bool uc) { var a = _bos.Count > 0 ? _bos.Pop() : Yeni("Dongu"); a.gameObject.SetActive(true); a.clip = c; a.loop = true; a.spatialBlend = uc ? 1f : 0f; a.priority = 100; a.pitch = 1f; a.bypassReverbZones = true; return a; }
        void Koy(AudioSource a) { if (a == null) return; a.Stop(); a.clip = null; a.gameObject.SetActive(false); _bos.Push(a); }

        // ---- müzik
        /// <summary>Müziği değiştirir; null ya da "" yumuşakça susturur. Dosyadan akar.</summary>
        public static async void Muzik(string ad, float vol = .5f)
        {
            var s = Ben(); if (s == null) return;
            if (string.IsNullOrEmpty(ad)) { s._muzikH = 0f; return; }
            if (s._muzikAd == ad && s._muzik != null) { s._muzikH = vol; if (!s._muzik.isPlaying) s._muzik.Play(); return; }
            await SesVeri.Yukle(); DuzeyKur(); s._muzikAd = ad; await Yukle(ad);
            if (s == null || s._muzikAd != ad || !s_Klip.TryGetValue(ad, out var c)) return;
            if (s._muzik == null) { s._muzik = s.Yeni("Muzik"); s._muzik.gameObject.SetActive(true); s._muzik.spatialBlend = 0f; s._muzik.priority = 0; s._muzik.bypassReverbZones = true; }
            s._muzik.clip = c; s._muzik.loop = true; s._muzikV = 0f; s._muzikH = vol; s._muzik.volume = 0f; s._muzik.Play();
        }

        // ---- kare
        static Vector3 Dinleyen() => KareYonetici.Kulak(out var c) ? c : Vector3.zero;
        void DinleyiciKur() { _dinL = FindFirstObjectByType<AudioListener>(); if (_dinL != null && _dinL.GetComponent<SesSikistirici>() == null) _dinL.gameObject.AddComponent<SesSikistirici>(); }

        void Update()
        {
            float dt = Time.unscaledDeltaTime; if (dt <= 0f) return;
            Vector3 c = Dinleyen();
            for (int i = _d.Count - 1; i >= 0; i--)
            {
                var d = _d[i];
                if (d.bitti && d.vol < .002f || d.a == null) { Koy(d.a); _d.RemoveAt(i); continue; }
                d.vol = SesKurallari.Yaklas(d.vol, d.hedef, dt, d.tau); d.hiz = SesKurallari.Yaklas(d.hiz, d.hizHedef, dt, .1f); float kz = 1f;
                if (d.uc)
                {
                    d.a.transform.position = d.yer; float m = Vector3.Distance(c, d.yer); kz = SesKurallari.DonguAzalma(m, d.refU);
                    if ((d.duvarT -= dt) <= 0f) { d.duvarT = .35f; d.kesHedef = m < 200f && m > 4f && SesHavuzu.Engel != null && SesHavuzu.Engel(c, d.yer) ? 900f : SesKurallari.ACIK; }
                }
                float kh = d.boguk ? Mathf.Min(750f, d.kesHedef) : d.kesHedef; d.kesim = SesKurallari.Yaklas(d.kesim, kh, dt, d.boguk ? .3f : .12f); Suz(d.f, d.kesim);
                d.a.volume = Mathf.Clamp01(d.vol * kz * GrupSes(d.grup)); d.a.pitch = Mathf.Clamp(d.hiz, .05f, 3f);
            }
            for (int i = _m.Count - 1; i >= 0; i--)
            {
                var m = _m[i];
                if (m.bitti && m.vol < .002f) { foreach (var a in m.a) Koy(a); _m.RemoveAt(i); continue; }
                float u = Vector3.Distance(c, m.yer);
                if ((m.duvarT -= dt) <= 0f) { m.duvarT = .35f; m.duvar = !m.ben && u < 200f && u > 4f && SesHavuzu.Engel != null && SesHavuzu.Engel(c, m.yer) ? .35f : 1f; }
                m.vol = SesKurallari.Yaklas(m.vol, m.volH, dt, .06f); m.kes = SesKurallari.Yaklas(m.kes, m.kesH * m.duvar, dt, .08f); float s = m.vol * SesKurallari.DonguAzalma(u, m.refU) * GrupSes(SesGrubu.Arac);
                for (int j = 0; j < m.a.Length; j++)
                {
                    m.payS[j] = SesKurallari.Yaklas(m.payS[j], m.pay[j], dt, .05f); m.hizS[j] = SesKurallari.Yaklas(m.hizS[j], m.hiz[j], dt, .035f);
                    m.a[j].transform.position = m.yer; m.a[j].volume = Mathf.Clamp01(s * m.payS[j]); m.a[j].pitch = m.hizS[j]; Suz(m.f[j], m.kes);
                }
            }
            if (_muzik != null) { _muzikV = SesKurallari.Yaklas(_muzikV, _muzikH, dt, _muzikH > 0f ? .8f : .4f); _muzik.volume = Mathf.Clamp01(_muzikV * GrupSes(SesGrubu.Muzik)); if (_muzikH <= 0f && _muzikV < .003f && _muzik.isPlaying) _muzik.Pause(); }
            if ((_icT -= dt) <= 0f) { _icT = .25f; if (_dinL == null || !_dinL.isActiveAndEnabled) DinleyiciKur(); _yankiH = Icerde != null && Icerde(c) ? .34f : 0f; }
            if (Mathf.Abs(_yankiS - _yankiH) > .002f) { _yankiS = SesKurallari.Yaklas(_yankiS, _yankiH, dt, .15f); bool ac = _yankiS > .01f; if (_yanki.enabled != ac) _yanki.enabled = ac; if (ac) _yanki.room = Mathf.RoundToInt(2000f * Mathf.Log10(_yankiS)); }
        }

        static void Suz(AudioLowPassFilter f, float hz) { bool ac = hz < SesKurallari.SUZGEC_ESIK; if (f.enabled != ac) f.enabled = ac; if (ac) f.cutoffFrequency = hz; }

        void OnApplicationQuit() { s_Kapaniyor = true; }
    }
}
