using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Performance;
using UnityEngine;

namespace SonCephe.Web.Performans
{
    public enum SesGrubu { Silah, Adim, Arac, Ortam, Arayuz, Muzik }

    /// <summary>
    /// Tek atımlık seslerin tek kapısı (sesler.js S.cal): öncelik ve aynı anda çalan ses sınırı, uzaklıkla azalma ve gecikme, duvar arkası boğukluk, grup düzeyleri.
    /// Kaynaklar bir kez kurulur, sonra bellek ayrılmaz. Klip adresi "Ses/&lt;ad&gt;"; ilk istenen ses yüklenir, o ana kadar çalmaz (web'deki gibi).
    /// </summary>
    public static class SesHavuzu
    {
        sealed class Kaynak { public AudioSource a; public AudioLowPassFilter f; public Transform t; public float bitis, ses, menzil, yakin; public bool uc; public SesGrubu g; }

        // sesler.js CESIT: aynı sesin çeşitleri (ad_1 … ad_n)
        static readonly Dictionary<string, int> s_Cesit = new Dictionary<string, int>
        {
            ["ad_asfalt"] = 4, ["ad_beton"] = 4, ["ad_toprak"] = 4, ["ad_cimen"] = 4, ["ad_metal"] = 4, ["ad_tahta"] = 4, ["ad_moloz"] = 4, ["ad_su"] = 4, ["su_kulac"] = 2, ["ekipman"] = 3, ["surun"] = 2,
            ["sekme"] = 2, ["uzak_ates"] = 2, ["gok_gurultu"] = 2, ["kopek_havla"] = 2, ["ilk_yardim"] = 2, ["yardim_et"] = 2, ["cam_kir"] = 3, ["kapi_ahsap_ac"] = 2, ["kapi_ahsap_kapa"] = 2, ["kapi_metal_ac"] = 1, ["kapi_metal_kapa"] = 1,
        };
        static readonly Dictionary<string, string[]> s_Adlar = new Dictionary<string, string[]>(32);
        static readonly Dictionary<string, AudioClip> s_Klip = new Dictionary<string, AudioClip>(160);
        static readonly HashSet<string> s_Yolda = new HashSet<string>();
        static Kaynak[] s_K; static int s_Calan; static float s_Saat; static AnimationCurve s_Duz;

        /// <summary>Ayar ekranının ses düzeyleri (0..1): grup sırasıyla silah, adım, araç, ortam, arayüz, müzik.</summary>
        public static readonly float[] Duzey = { 1f, 1f, 1f, 1f, 1f, 1f };
        /// <summary>0 düşük, 1 normal, 2 en yüksek (sesKal).</summary>
        public static int Kalite = 1;
        /// <summary>İki nokta arasında duvar var mı. Harita kolu bağlar; boşsa boğukluk uygulanmaz.</summary>
        public static Func<Vector3, Vector3, bool> Engel;
        public static int Calan => s_Calan;
        public static int Atlanan { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_K = null; s_Calan = 0; s_Saat = 0f; s_Klip.Clear(); s_Yolda.Clear(); Engel = null; Atlanan = 0; Kalite = 1; }

        /// <summary>Yükleme ekranında: sesleri önceden açar. Bulunmayan ses oyunu durdurmaz.</summary>
        public static async Task Hazirla(IEnumerable<string> adlar)
        {
            foreach (var ad in new List<string>(adlar))
                if (s_Cesit.ContainsKey(ad)) { foreach (var x in Adlar(ad)) await Yukle(x); } else await Yukle(ad);
        }

        static async Task Yukle(string ad)
        {
            if (s_Klip.ContainsKey(ad) || !s_Yolda.Add(ad)) return;
            var c = await Icerik.Al<AudioClip>("Ses/" + ad);
            s_Klip[ad] = c;   // null: yok; yeniden istenmez
            s_Yolda.Remove(ad);
        }

        /// <summary>Maç seslerini bellekten çıkarır (lobiye dönüş; sesler.js S.birak). kalsin: tutulacak adlar.</summary>
        public static void Birak(HashSet<string> kalsin = null)
        {
            Sustur();
            foreach (var ad in new List<string>(s_Klip.Keys)) if (kalsin == null || !kalsin.Contains(ad)) { if (s_Klip[ad] != null) Icerik.Birak<AudioClip>("Ses/" + ad); s_Klip.Remove(ad); }
        }

        static string[] Adlar(string ad)
        {
            if (s_Adlar.TryGetValue(ad, out var L)) return L;
            L = new string[s_Cesit[ad]]; for (int i = 0; i < L.Length; i++) L[i] = ad + "_" + (i + 1);
            return s_Adlar[ad] = L;
        }

        static void Kur()
        {
            KareYonetici.Uyandir();
            s_Duz = AnimationCurve.Constant(0f, 1f, 1f);
            s_K = new Kaynak[SesKurali.Sinir(2, false) + 12];
        }

        static Kaynak Bos()
        {
            for (int i = 0; i < s_K.Length; i++)
            {
                var k = s_K[i];
                if (k != null && k.a != null) { if (k.bitis <= 0f) return k; continue; }
                var go = new GameObject("Ses"); go.transform.SetParent(ObjectPoolManager.Root, false);
                var a = go.AddComponent<AudioSource>(); a.playOnAwake = false; a.dopplerLevel = 0f; a.rolloffMode = AudioRolloffMode.Custom; a.maxDistance = 1000f;
                a.SetCustomCurve(AudioSourceCurveType.CustomRolloff, s_Duz);   // azalma aşağıda web'in formülüyle hesaplanır; Unity yalnız yön verir
                var f = go.AddComponent<AudioLowPassFilter>(); f.enabled = false;
                return s_K[i] = new Kaynak { a = a, f = f, t = go.transform };
            }
            return null;
        }

        /// <summary>Konumdan çalar. menzil: bundan uzakta duyulmaz; yakin: tam duyulduğu uzaklık (refDistance).</summary>
        public static bool Cal(string ad, Vector3 konum, SesGrubu g, float ses = 1f, float hiz = 1f, float menzil = 120f, float yakin = 4f) => Cal(ad, konum, true, g, ses, hiz, menzil, yakin);
        /// <summary>Oyuncunun kendisinden gelir (3B değil).</summary>
        public static bool Cal(string ad, SesGrubu g, float ses = 1f, float hiz = 1f) => Cal(ad, default, false, g, ses, hiz, 1f, 1f);

        static bool Cal(string ad, Vector3 konum, bool uc, SesGrubu g, float ses, float hiz, float menzil, float yakin)
        {
            if (s_K == null) Kur();
            float m = 0f; Vector3 goz = default;
            if (uc) { if (!KareYonetici.Kulak(out goz)) return false; m = Vector3.Distance(goz, konum); }
            int onem = SesKurali.Onem(ad);
            if (!SesKurali.Calinir(onem, m, uc ? menzil : float.MaxValue, s_Calan, SesKurali.Sinir(Kalite, PerfState.Mobile))) { Atlanan++; return false; }
            if (s_Cesit.ContainsKey(ad)) { var L = Adlar(ad); ad = L[UnityEngine.Random.Range(0, L.Length)]; }
            if (!s_Klip.TryGetValue(ad, out var klip)) { _ = Yukle(ad); return false; }
            if (klip == null) return false;
            var k = Bos(); if (k == null) { Atlanan++; return false; }
            bool duvar = uc && m > 3f && Engel != null && Engel(goz, konum);
            float kes = uc ? SesKurali.Kesim(m, duvar) : 20000f;
            k.uc = uc; k.menzil = menzil; k.yakin = yakin; k.g = g; k.ses = duvar ? ses * .62f : ses;
            if (uc) k.t.position = konum;
            k.a.spatialBlend = uc ? 1f : 0f; k.a.bypassReverbZones = g >= SesGrubu.Arayuz; k.a.clip = klip; k.a.pitch = hiz; k.a.priority = onem == 3 ? 64 : onem == 2 ? 128 : 192;
            k.f.enabled = kes < 16000f; if (k.f.enabled) k.f.cutoffFrequency = kes;
            k.a.volume = k.ses * Azalma(uc, m, yakin) * Duzey[(int)g];
            float gec = uc ? SesKurali.Gecikme(m) : 0f;
            if (gec > 0f) k.a.PlayDelayed(gec); else k.a.Play();
            k.bitis = s_Saat + gec + klip.length / Mathf.Max(.05f, Mathf.Abs(hiz)) + .05f;
            s_Calan++;
            return true;
        }

        /// <summary>Web Audio "inverse" azalması, rolloffFactor 1,1 (saf).</summary>
        public static float Azalma(bool uc, float m, float yakin) => uc ? yakin / (yakin + 1.1f * (Mathf.Max(m, yakin) - yakin)) : 1f;

        public static void Sustur() { if (s_K == null) return; for (int i = 0; i < s_K.Length; i++) { var k = s_K[i]; if (k == null || k.bitis <= 0f) continue; k.bitis = 0f; if (k.a != null) { k.a.Stop(); k.a.clip = null; } } s_Calan = 0; }

        /// <summary>Saniyede 20 kez (web'de dinleyici de böyledir): biten kaynak boşalır, süren sesin uzaklığı güncellenir.</summary>
        internal static void Tik(float dt)
        {
            s_Saat += dt; if (s_K == null || s_Calan == 0) return;
            bool kulak = KareYonetici.Kulak(out var goz); int n = 0;
            for (int i = 0; i < s_K.Length; i++)
            {
                var k = s_K[i]; if (k == null || k.bitis <= 0f) continue;
                if (k.a == null) { k.bitis = 0f; continue; }
                if (s_Saat >= k.bitis) { k.bitis = 0f; k.a.Stop(); k.a.clip = null; continue; }
                n++;
                if (k.uc && kulak) k.a.volume = k.ses * Azalma(true, Vector3.Distance(goz, k.t.position), k.yakin) * Duzey[(int)k.g];
            }
            s_Calan = n;
        }
    }
}
