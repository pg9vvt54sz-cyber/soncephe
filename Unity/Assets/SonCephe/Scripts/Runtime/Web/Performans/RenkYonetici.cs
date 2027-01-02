using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
#if SC_URP
using UnityEngine.Rendering.Universal;
#endif

namespace SonCephe.Web.Performans
{
    /// <summary>
    /// Ekranın son rengi: web oyununun pozlaması, ton eşlemesi (ACES), HDR görünümü, gece görüşü ve renk stilleri (gece.js, game.js applyQuality).
    /// Sahnelerdeki son işleme hacimlerinin üstünde tek genel hacim kurar: Neutral ton eşleme + 32'lik renk tablosu (TonEgrisi). Ek çizim geçişi yoktur.
    /// Tablo kare bütçesiyle hazırlanır ve hazır olunca değişir; gece görüşü yarım saniyede geçer.
    /// </summary>
    public static class RenkYonetici
    {
        public const string ProfilYolu = "Performans/RenkHacmi";
        const string KStil = "renkStil", KParlak = "renkParlak";
        const int B = TonEgrisi.Boy, N = B * B * B * 4;

        static bool s_Lobi = true, s_Buyuk, s_Hdr, s_Gece, s_Kuruldu; static int s_Duzey = 2; static float s_Taban = 1.15f, s_GeceK, s_YazilanK = -1f;
        static ushort[] s_Gunduz, s_GeceT, s_Ara; static int s_Hazir = -1, s_Istenen = -1; static bool s_GunHazir;
        static Texture2D s_Doku;
#if SC_URP
        static Volume s_Hacim; static ColorAdjustments s_Ayar; static ColorLookup s_Tablo;
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla()
        {
            s_Lobi = true; s_Buyuk = s_Hdr = s_Gece = s_Kuruldu = s_GunHazir = false; s_Duzey = 2; s_Taban = 1.15f; s_GeceK = 0f; s_YazilanK = -1f; s_Hazir = s_Istenen = -1; s_Gunduz = s_GeceT = s_Ara = null; s_Doku = null;
#if SC_URP
            s_Hacim = null; s_Ayar = null; s_Tablo = null;
#endif
        }

        // ------------------------------------------------------------ dışarıdan
        /// <summary>Oyuncunun seçtiği renk stili (Ayarlar › Grafik › Stil; web'de başlangıç Renkli).</summary>
        public static TonEgrisi.Stil RenkStili { get => (TonEgrisi.Stil)Mathf.Clamp(PlayerPrefs.GetInt(KStil, 1), 0, 5); set { PlayerPrefs.SetInt(KStil, (int)value); Yenile(); } }
        public static readonly string[] StilAdlari = { "Klasik", "Renkli", "Gerçekçi", "Yumuşak", "Sinematik" };
        static readonly TonEgrisi.Stil[] s_Menu = { TonEgrisi.Stil.Klasik, TonEgrisi.Stil.Renkli, TonEgrisi.Stil.Gercekci, TonEgrisi.Stil.Yumusak, TonEgrisi.Stil.Sinematik };
        public static int StilNo { get => Mathf.Max(0, Array.IndexOf(s_Menu, RenkStili)); set => RenkStili = s_Menu[Mathf.Clamp(value, 0, s_Menu.Length - 1)]; }

        /// <summary>Parlaklık ayarı (Ayarlar › Grafikler › Parlaklık; web settings.bright, başlangıç 1,15). AyarKoprusu yazar.</summary>
        public static float Parlaklik { get => PlayerPrefs.GetFloat(KParlak, 1.15f); set { PlayerPrefs.SetFloat(KParlak, value); PozlamaYaz(); } }

        /// <summary>Maç görüntüsü. buyukHarita: Renkli stil fotoğraf dokulu haritada daha ölçülüdür. gunduz: 0 gece, 1 öğle (pozlama 1,0-1,3).</summary>
        public static void Savas(bool buyukHarita, float gunduz) { s_Lobi = false; s_Buyuk = buyukHarita; KareYonetici.Savas = true; Pozlama(1f + 0.3f * Mathf.Clamp01(gunduz)); Yenile(); }
        public static void Lobi() { s_Lobi = true; s_Gece = false; s_GeceK = 0f; KareYonetici.Savas = false; Pozlama(1.15f); Yenile(); }

        /// <summary>Taban pozlama (game.js baseExposure). Maçta gün ışığı değiştikçe harita kolu yazar.</summary>
        public static void Pozlama(float taban) { if (Mathf.Abs(taban - s_Taban) < 0.0005f && s_Kuruldu) return; s_Taban = taban; PozlamaYaz(); }

        /// <summary>Gece görüş gözlüğü; yarım saniyede geçer.</summary>
        public static void GeceGorus(bool acik) => s_Gece = acik;
        /// <summary>Gözlük geçişi 0..1 (gece görüş ışığı da bununla ölçeklenir).</summary>
        public static float GeceOrani => s_GeceK;

        /// <summary>
        /// Web'de sis, ton eşlemeden SONRA ekrana karışır; Unity'de önce karışır. Web'in sis rengi için RenderSettings.fogColor'a yazılacak değer.
        /// Tam sislenen yerde renk web ile aynıdır, yarı sisli yerde geçiş biraz farklıdır.
        /// </summary>
        public static Color SisRengi(Color ekran)
        {
            double r = ekran.r, g = ekran.g, b = ekran.b;
            TonEgrisi.EkranTers(ref r, ref g, ref b, s_Taban * Parlaklik);
            return new Color((float)r, (float)g, (float)b, ekran.a).gamma;   // fogColor sRGB saklanır, çizimde doğrusala çevrilir
        }

        /// <summary>Kodla kurulan oyun kamerası: son işleme ve HDR tampon açık olmalı, yoksa renk web'e benzemez.</summary>
        public static void KameraHazirla(Camera k)
        {
            if (k == null) return;
            k.allowHDR = true;
#if SC_URP
            var d = k.GetComponent<UniversalAdditionalCameraData>();
            if (d == null) d = k.gameObject.AddComponent<UniversalAdditionalCameraData>();
            d.renderPostProcessing = true;
#endif
        }

        internal static void DuzeyDegisti(int duzey, bool hdr) { s_Duzey = duzey; s_Hdr = hdr; if (Application.isPlaying) Yenile(); }

        // ------------------------------------------------------------ karar (saf)
        /// <summary>game.js applyQuality: uygulanacak stil ve maç görüntüsünün düzeyi (0 yok, 1 Akıcı … 5 Ultra HD).</summary>
        public static void Sec(TonEgrisi.Stil secili, bool lobi, bool buyuk, int duzey, out TonEgrisi.Stil stil, out int mac)
        {
            stil = secili == TonEgrisi.Stil.Renkli && (buyuk || lobi) ? TonEgrisi.Stil.Savas : secili;
            mac = !lobi && (duzey < 2 || secili == TonEgrisi.Stil.Renkli) ? Math.Min(5, Math.Max(1, duzey)) : 0;
        }

        static int Anahtar() { Sec(RenkStili, s_Lobi, s_Buyuk, s_Duzey, out var st, out int mac); return (int)st | (s_Hdr ? 8 : 0) | mac << 4; }

        // ------------------------------------------------------------ tablo
        sealed class TabloIsi : IKareIsi
        {
            readonly int m_A; readonly ushort[] m_G = new ushort[N], m_N = new ushort[N]; int m_J;
            public TabloIsi(int a) { m_A = a; }
            public bool Adim()
            {
                if (m_A != s_Istenen) return true;   // bu arada başka stil istendi
                bool gece = m_J >= B; int j = gece ? m_J - B : m_J;
                TonEgrisi.Tablo(gece ? m_N : m_G, (TonEgrisi.Stil)(m_A & 7), m_A >> 4, (m_A & 8) != 0, gece ? 1 : 0, j, j + 1);
                if (++m_J < 2 * B) { if (m_J == B) { s_Gunduz = m_G; s_GunHazir = true; s_Hazir = m_A; s_GeceT = null; s_YazilanK = -1f; } return false; }
                s_GeceT = m_N; s_YazilanK = -1f;
                return true;
            }
        }

        static void Yenile()
        {
            Kur();
            int a = Anahtar(); if (a == s_Istenen) return;
            s_Istenen = a;
            var i = new TabloIsi(a);
            if (!s_GunHazir) { for (int j = 0; j < B; j++) i.Adim(); TabloYaz(); }   // ilk tablo hemen: ilk kare yanlış renkte görünmesin
            KareYonetici.Ekle(i, IsOnceligi.Yuksek);
        }

        static void Kur()
        {
            if (s_Kuruldu || !Application.isPlaying) return;
            s_Kuruldu = true;
#if SC_URP
            var go = new GameObject("RenkHacmi"); UnityEngine.Object.DontDestroyOnLoad(go);
            var kaynak = Resources.Load<VolumeProfile>(ProfilYolu);
            var p = kaynak != null ? UnityEngine.Object.Instantiate(kaynak) : ScriptableObject.CreateInstance<VolumeProfile>();
            if (kaynak != null) for (int i = 0; i < p.components.Count; i++) p.components[i] = UnityEngine.Object.Instantiate(p.components[i]);
            ProfilKur(p, out s_Ayar, out s_Tablo);
            s_Hacim = go.AddComponent<Volume>(); s_Hacim.isGlobal = true; s_Hacim.priority = 100f; s_Hacim.weight = 1f; s_Hacim.sharedProfile = p;
            bool yarim = SystemInfo.IsFormatSupported(GraphicsFormat.R16G16B16A16_SFloat, GraphicsFormatUsage.Linear);
            s_Doku = new Texture2D(B * B, B, yarim ? TextureFormat.RGBAHalf : TextureFormat.RGBA32, false, true) { name = "RenkTablosu", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, anisoLevel = 0, hideFlags = HideFlags.HideAndDontSave };
            s_Tablo.texture.Override(s_Doku); s_Tablo.contribution.Override(1f);
            PozlamaYaz();
#endif
        }

#if SC_URP
        /// <summary>Hacmin bileşenleri. Editor aynı işlevle Resources/Performans/RenkHacmi varlığını üretir: URP, kullanılmayan son işleme varyantlarını varlıklara bakarak atar.</summary>
        public static void ProfilKur(VolumeProfile p, out ColorAdjustments ayar, out ColorLookup tablo)
        {
            if (!p.TryGet(out Tonemapping ton)) ton = p.Add<Tonemapping>();
            ton.active = true; ton.mode.Override(TonemappingMode.Neutral);
            if (!p.TryGet(out ayar)) ayar = p.Add<ColorAdjustments>();
            // eski sahne hacimlerinin karşıtlık ve doygunluğu renk tablosuna karışmasın
            ayar.active = true; ayar.postExposure.Override(0f); ayar.contrast.Override(0f); ayar.saturation.Override(0f); ayar.hueShift.Override(0f); ayar.colorFilter.Override(Color.white);
            if (!p.TryGet(out tablo)) tablo = p.Add<ColorLookup>();
            tablo.active = true; tablo.contribution.Override(1f);
        }
#endif

        static void PozlamaYaz()
        {
            Kur();
#if SC_URP
            if (s_Ayar != null) s_Ayar.postExposure.Override(Mathf.Log(Mathf.Max(0.05f, s_Taban * Parlaklik), 2f));
#endif
        }

        internal static void Kare(float dt)
        {
            if (!s_Kuruldu) return;
            float h = s_Gece ? 1f : 0f;
            if (s_GeceK != h) s_GeceK = Mathf.MoveTowards(s_GeceK, h, dt / 0.5f);
            if (s_YazilanK != s_GeceK) TabloYaz();
        }

        static void TabloYaz()
        {
            if (s_Doku == null || s_Gunduz == null || (s_GeceK > 0f && s_GeceT == null)) return;   // gece tablosu birkaç kare sonra hazır olur
            var t = s_GeceK <= 0f ? s_Gunduz : s_GeceK >= 1f ? s_GeceT : s_Ara ??= new ushort[N];
            if (t == s_Ara && s_Ara != null && s_GeceK > 0f && s_GeceK < 1f)
            {   // yarım duyarlıklı sayıların bit sırası büyüklük sırasıdır: geçişte ara değer tamsayıyla alınır
                int k = (int)(s_GeceK * 256f); var g = s_Gunduz; var n = s_GeceT;
                for (int i = 0; i < N; i++) t[i] = (ushort)(g[i] + ((n[i] - g[i]) * k >> 8));
            }
            if (s_Doku.format == TextureFormat.RGBAHalf) s_Doku.SetPixelData(t, 0);
            else { var c = new byte[N]; for (int i = 0; i < N; i++) c[i] = (byte)Math.Round(TonEgrisi.YarimCoz(t[i]) * 255); s_Doku.SetPixelData(c, 0); }
            s_Doku.Apply(false, false); s_YazilanK = s_GeceK;
        }
    }
}
