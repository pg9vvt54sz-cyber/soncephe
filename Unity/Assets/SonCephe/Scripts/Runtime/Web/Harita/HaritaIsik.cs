using System;
using SonCephe.Map;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Haritanın güneşi, yarım küre ışığı, sisi ve gökyüzü. Sayılar IsikHesap'tan (web'in updateSky'ı) gelir; saniyede dört kez, maç saati ilerledikçe yazılır.
    /// Web'de sis ve gök ton eşlemeden geçmediği için renkler ton eşlemenin tersiyle yazılır (SCHaritaTon.hlsl).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HaritaIsik : MonoBehaviour
    {
        /// <summary>Taban pozlama değişince çağrılır (1 gece … 1,3 öğle): son işleme kolu RenkYonetici.Pozlama'yı buraya bağlar.</summary>
        public static event Action<float> PozlamaDegisti;
        /// <summary>Ekrandaki pozlama = taban × bu çarpan (Ayarlar › Parlaklık; web'de başlangıç 1,15).</summary>
        public static float PozlamaCarpani = 1.15f;

        [NonSerialized] public IsikHesap Hesap;
        /// <summary>Maçın saniyesi (sunucudan). Güneş buna göre döner.</summary>
        [NonSerialized] public double MacSn;
        /// <summary>Dürbün büyütmesi, görüş uzaklığı ayarı, yağmur ve oyuncunun havada (uçak/paraşüt) oluşu.</summary>
        [NonSerialized] public float Buyut = 1f, Gorus = 1f, Yagmur; [NonSerialized] public bool Havada;
        /// <summary>Tünel içi karartma 0..1 (siper tünelleri).</summary>
        [NonSerialized] public float TunelKoyu;

        Light _gunes; Material _gok; Camera _kam; HaritaDunyasi _d; float _t, _zaman, _poz = -1; bool _kendiGunes; double _oncekiKoyu = -1, _oncekiBuyut = -1;
        Material _eskiGok; AmbientMode _eskiOrtam; bool _eskiSis; Color _eskiSisR; float _eskiSisA, _eskiSisB; FogMode _eskiSisM; SphericalHarmonicsL2 _eskiSonda; Light _eskiGunes; DefaultReflectionMode _eskiYm; Texture _eskiYt; float _eskiYg;
        readonly double[] _a = new double[3], _b = new double[3];
        static readonly int Poz = Shader.PropertyToID("_HaritaPoz"), Zaman = Shader.PropertyToID("_HaritaZaman"), Ust = Shader.PropertyToID("_Ust"), Orta = Shader.PropertyToID("_Orta"), Alt = Shader.PropertyToID("_Alt"), GunesYon = Shader.PropertyToID("_GunesYon"), GunesRenk = Shader.PropertyToID("_GunesRenk"), Pus = Shader.PropertyToID("_Pus"), Dag = Shader.PropertyToID("_Dag"), Dag2 = Shader.PropertyToID("_Dag2"), Huz = Shader.PropertyToID("_Huz"), Ck = Shader.PropertyToID("_CK"), Yon = Shader.PropertyToID("_Yon");

        public Light Gunes => _gunes;

        internal void Kur(HaritaDunyasi d, HaritaBilgi b, Material gok, Cubemap yansima)
        {
            _d = d; Hesap = new IsikHesap(b.Anahtar, b.Sis, b.Gorus, b.Gunduz);
            _eskiGok = RenderSettings.skybox; _eskiOrtam = RenderSettings.ambientMode; _eskiSis = RenderSettings.fog; _eskiSisR = RenderSettings.fogColor; _eskiSisA = RenderSettings.fogStartDistance; _eskiSisB = RenderSettings.fogEndDistance; _eskiSisM = RenderSettings.fogMode; _eskiSonda = RenderSettings.ambientProbe; _eskiGunes = RenderSettings.sun; _eskiYm = RenderSettings.defaultReflectionMode; _eskiYt = RenderSettings.customReflectionTexture; _eskiYg = RenderSettings.reflectionIntensity;
            // sahnede başka yön ışığı varsa o kullanılmaz: haritanın kendi güneşi tektir
            var g = new GameObject("Gunes"); g.transform.SetParent(transform, false); _gunes = g.AddComponent<Light>(); _gunes.type = LightType.Directional; _gunes.shadows = LightShadows.Soft; _gunes.shadowStrength = 1f; _gunes.useColorTemperature = false; _kendiGunes = true;
            if (gok != null) { _gok = new Material(gok) { name = "HaritaGok (çalışan)", hideFlags = HideFlags.DontSave }; RenderSettings.skybox = _gok; }
            RenderSettings.sun = _gunes; RenderSettings.ambientMode = AmbientMode.Custom; RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
            if (yansima != null) { RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; RenderSettings.customReflectionTexture = yansima; RenderSettings.reflectionIntensity = .28f; } // game.js dunyaKur: envMapIntensity .28
            Yaz();
        }

        void Update()
        {
            _zaman += Time.deltaTime; if (_zaman >= 3600f) _zaman -= 3600f; Shader.SetGlobalFloat(Zaman, _zaman);
            _t -= Time.deltaTime; if (_t > 0f && Math.Abs(_oncekiKoyu - TunelKoyu) < .004 && Math.Abs(_oncekiBuyut - Buyut) < .01) return;
            _t = .25f; Yaz();
        }

        static Vector4 V(double[] r, float w = 0) => new Vector4((float)r[0], (float)r[1], (float)r[2], w);

        void Yaz()
        {
            if (_kam == null) _kam = Camera.main; float y = _kam != null ? _kam.transform.position.y : 0f; _oncekiKoyu = TunelKoyu; _oncekiBuyut = Buyut;
            Hesap.Hesapla(new IsikHesap.Durum { MacSn = MacSn, OyuncuY = y, Buyut = Buyut, Gorus = Gorus, Yagmur = Yagmur, TunelKoyu = TunelKoyu, Havada = Havada }); var h = Hesap; float poz = (float)h.Pozlama * PozlamaCarpani;
            Shader.SetGlobalFloat(Poz, poz);
            if (_kendiGunes) { _gunes.transform.rotation = Quaternion.LookRotation(-new Vector3((float)-h.Yon[0], (float)h.Yon[1], (float)h.Yon[2])); Renk(_gunes, h.Gun, h.GunG); }
            // yarım küre: ışınım = karışım(alt, üst, n.y·½+½) × güç / π; sonda sabit + y terimiyle birebir yazılır
            var s = new SphericalHarmonicsL2(); for (int i = 0; i < 3; i++) { double u = h.Ust[i] * h.HemiG / Math.PI, a = h.Alt[i] * h.HemiG / Math.PI; s[i, 0] = (float)((u + a) * .5); s[i, 1] = (float)((u - a) * .5); } RenderSettings.ambientProbe = s;
            IsikHesap.TonTersi(h.Sis, poz, _a); RenderSettings.fogColor = new Color((float)_a[0], (float)_a[1], (float)_a[2]).gamma; RenderSettings.fogStartDistance = (float)h.SisYakin; RenderSettings.fogEndDistance = (float)h.SisUzak;
            if (_gok != null)
            {
                _gok.SetVector(Pus, V(h.Sis));
                if (h.Tur == IsikHesap.Kubbe.Canakkale) { _gok.SetVector(Dag, V(h.Dag)); _gok.SetVector(Dag2, V(h.Dag2)); _gok.SetVector(Huz, V(h.Huzme)); _gok.SetVector(Ck, new Vector4((float)h.Aksam, (float)h.GunesGor, (float)h.GunesRes, (float)h.HuzmeG)); _gok.SetFloat(Yon, (float)(IsikHesap.CanakkaleYon * 180 / Math.PI)); }
                else { _gok.SetVector(Ust, V(h.GokUst)); _gok.SetVector(Orta, V(h.GokOrta)); _gok.SetVector(Alt, V(h.GokAlt)); _gok.SetVector(GunesYon, V(h.GunesYon, (float)h.Yildiz)); _gok.SetVector(GunesRenk, V(h.GunesRenk)); }
            }
            if (Mathf.Abs(_poz - (float)h.Pozlama) > .0005f) { _poz = (float)h.Pozlama; PozlamaDegisti?.Invoke(_poz); }
        }

        // three.js ışığı π'ye bölünmüş yansıtma kullanır: Unity gücü = I / π. Renk doğrusal; Light.color sRGB beklediği için çevrilir
        static void Renk(Light l, double[] c, double g) { l.color = new Color((float)c[0], (float)c[1], (float)c[2]).gamma; l.intensity = (float)(g / Math.PI); }

        /// <summary>Oyuncu kamerasının kırpma uzaklıkları (web: ufuk = görüş + 20 m; büyük haritada uzak katmanla birlikte sis sonuna kadar).</summary>
        public void KameraAyarla(Camera k)
        {
            if (k == null || Hesap == null) return; _kam = k; k.nearClipPlane = (float)Hesap.KameraYakin; k.farClipPlane = _d.Bilgi.Buyuk ? Mathf.Max((float)Hesap.SisUzak + 60f, (float)Hesap.KameraUzak) : (float)Hesap.KameraUzak + 200f; k.clearFlags = CameraClearFlags.Skybox;
        }

        void OnDestroy()
        {
            if (Hesap == null) return; RenderSettings.skybox = _eskiGok; RenderSettings.ambientMode = _eskiOrtam; RenderSettings.ambientProbe = _eskiSonda; RenderSettings.fog = _eskiSis; RenderSettings.fogColor = _eskiSisR; RenderSettings.fogStartDistance = _eskiSisA; RenderSettings.fogEndDistance = _eskiSisB; RenderSettings.fogMode = _eskiSisM; RenderSettings.sun = _eskiGunes; RenderSettings.defaultReflectionMode = _eskiYm; RenderSettings.customReflectionTexture = _eskiYt; RenderSettings.reflectionIntensity = _eskiYg;
            if (_gok != null) Destroy(_gok);
        }
    }
}
