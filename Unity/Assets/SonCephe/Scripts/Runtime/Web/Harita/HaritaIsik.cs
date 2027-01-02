using System;
using SonCephe.Map;
using SonCephe.Web.Performans;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Haritanın güneşi, yarım küre ışığı, sisi ve gökyüzü. Sayılar IsikHesap'tan (web'in updateSky'ı) gelir; saniyede dört kez, maç saati ilerledikçe yazılır.
    /// Web'de sis ve gök ton eşlemeden geçmediği için renkler ton eşlemenin tersiyle yazılır (RenkYonetici.SisRengi, SCHaritaTon.hlsl).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HaritaIsik : MonoBehaviour
    {
        [NonSerialized] public IsikHesap Hesap;
        /// <summary>Maçın saniyesi (sunucudan). Güneş buna göre döner.</summary>
        [NonSerialized] public double MacSn;
        /// <summary>Dürbün büyütmesi, görüş uzaklığı ayarı, yağmur ve oyuncunun havada (uçak/paraşüt) oluşu.</summary>
        [NonSerialized] public float Buyut = 1f, Gorus = 1f, Yagmur; [NonSerialized] public bool Havada;
        /// <summary>Tünel içi karartma 0..1 (siper tünelleri).</summary>
        [NonSerialized] public float TunelKoyu;

        Light _gunes; Material _gok; Camera _kam; HaritaDunyasi _d; float _t, _zaman; bool _kendiGunes; double _oncekiKoyu = -1, _oncekiBuyut = -1;
        Material _eskiGok; AmbientMode _eskiOrtam; bool _eskiSis; Color _eskiSisR; float _eskiSisA, _eskiSisB; FogMode _eskiSisM; SphericalHarmonicsL2 _eskiSonda; Light _eskiGunes; DefaultReflectionMode _eskiYm; Texture _eskiYt; float _eskiYg;
        static readonly int Poz = Shader.PropertyToID("_HaritaPoz"), Zaman = Shader.PropertyToID("_HaritaZaman"), Ust = Shader.PropertyToID("_Ust"), Orta = Shader.PropertyToID("_Orta"), Alt = Shader.PropertyToID("_Alt"), GunesYon = Shader.PropertyToID("_GunesYon"), GunesRenk = Shader.PropertyToID("_GunesRenk"), Pus = Shader.PropertyToID("_Pus"), Dag = Shader.PropertyToID("_Dag"), Dag2 = Shader.PropertyToID("_Dag2"), Huz = Shader.PropertyToID("_Huz"), Ck = Shader.PropertyToID("_CK"), Yon = Shader.PropertyToID("_Yon"), Br = Shader.PropertyToID("_Br"), Bk = Shader.PropertyToID("_Bk"), Ton = Shader.PropertyToID("_Ton");

        /// <summary>Harita gölgelendiricilerinin saati (sn, 3600'de başa döner; _HaritaZaman).</summary>
        internal static float Saat { get; private set; } /// <summary>Gölgelendiricilerin saati (_HaritaZaman, sn).</summary>
        public static float Zaman15 => Saat;
        public Light Gunes => _gunes;

        double[] _dagin; // küçük haritada oda ortamının dağınık ışığı
        internal void Kur(HaritaDunyasi d, HaritaBilgi b, Material gok, Cubemap yansima, double[] dagin)
        {
            _dagin = dagin;
            _d = d; Hesap = new IsikHesap(b.Anahtar, b.Sis, b.Gorus, b.Gunduz);
            _eskiGok = RenderSettings.skybox; _eskiOrtam = RenderSettings.ambientMode; _eskiSis = RenderSettings.fog; _eskiSisR = RenderSettings.fogColor; _eskiSisA = RenderSettings.fogStartDistance; _eskiSisB = RenderSettings.fogEndDistance; _eskiSisM = RenderSettings.fogMode; _eskiSonda = RenderSettings.ambientProbe; _eskiGunes = RenderSettings.sun; _eskiYm = RenderSettings.defaultReflectionMode; _eskiYt = RenderSettings.customReflectionTexture; _eskiYg = RenderSettings.reflectionIntensity;
            // sahnede başka yön ışığı varsa o kullanılmaz: haritanın kendi güneşi tektir
            var g = new GameObject("Gunes"); g.transform.SetParent(transform, false); _gunes = g.AddComponent<Light>(); _gunes.type = LightType.Directional; _gunes.shadows = LightShadows.Soft; _gunes.shadowStrength = 1f; _gunes.useColorTemperature = false; _kendiGunes = true;
            if (gok != null) { _gok = new Material(gok) { name = "HaritaGok (çalışan)", hideFlags = HideFlags.DontSave }; RenderSettings.skybox = _gok; }
            RenderSettings.sun = _gunes; RenderSettings.ambientMode = AmbientMode.Custom; RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
            if (yansima != null) { RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom; RenderSettings.customReflectionTexture = yansima; RenderSettings.reflectionIntensity = .28f; } // game.js dunyaKur: envMapIntensity .28
            RenkYonetici.Savas(b.Buyuk, 1f); Yaz();
        }

        void Update()
        {
            _zaman += Time.deltaTime; if (_zaman >= 3600f) _zaman -= 3600f; Saat = _zaman; Shader.SetGlobalFloat(Zaman, _zaman);
            float ah = AcikHedef(), a0 = _acik; _acik = ah > _acik ? ah : Mathf.MoveTowards(_acik, ah, Time.deltaTime * .8f); // havada açılır, inince yumuşakça yerdeki görüşe döner
            _t -= Time.deltaTime; if (_t > 0f && Mathf.Abs(_acik - a0) < .0005f && Math.Abs(_oncekiKoyu - TunelKoyu) < .004 && Math.Abs(_oncekiBuyut - Buyut) < .01) return;
            _t = .25f; Yaz();
        }

        // Büyük haritada uçakta, düşerken ve paraşütte hava açıktır: pus evleri örtmez, bütün ada görünür. 0 yer · 1 yüksek
        float _acik; const float AcikUzak = 6000f; float AcikHedef() => Hesap != null && Havada && Yagmur <= 0 && Hesap.Tur != IsikHesap.Kubbe.Kucuk && _kam != null ? Mathf.Clamp01((_kam.transform.position.y - 30f) / 170f) : 0f;
        /// <summary>Nesnelerin çizildiği en büyük uzaklık (m).</summary>
        public float CizimUzak { get; private set; } = 660f;
        static Vector4 V(double[] r, float w = 0) => new Vector4((float)r[0], (float)r[1], (float)r[2], w);

        void Yaz()
        {
            if (_kam == null) _kam = Camera.main; float y = _kam != null ? _kam.transform.position.y : 0f; _oncekiKoyu = TunelKoyu; _oncekiBuyut = Buyut;
            Hesap.Hesapla(new IsikHesap.Durum { MacSn = MacSn, OyuncuY = y, Buyut = Buyut, Gorus = Gorus, Yagmur = Yagmur, TunelKoyu = TunelKoyu, Havada = Havada }); var h = Hesap; RenkYonetici.Pozlama((float)h.Pozlama); float poz = (float)h.Pozlama * RenkYonetici.Parlaklik;
            Shader.SetGlobalFloat(Poz, poz);
            if (_kendiGunes) { _gunes.transform.rotation = Quaternion.LookRotation(-new Vector3((float)-h.Yon[0], (float)h.Yon[1], (float)h.Yon[2])); Renk(_gunes, h.Gun, h.GunG); }
            // yarım küre: ışınım = karışım(alt, üst, n.y·½+½) × güç / π; sonda sabit + y terimiyle birebir yazılır
            var s = new SphericalHarmonicsL2(); for (int i = 0; i < 3; i++) { double u = h.Ust[i] * h.HemiG / Math.PI, a = h.Alt[i] * h.HemiG / Math.PI; s[i, 0] = (float)((u + a) * .5); s[i, 1] = (float)((u - a) * .5); if (_dagin != null) for (int k = 0; k < 9; k++) s[i, k] += (float)(_dagin[k] * .28); } RenderSettings.ambientProbe = s;
            RenderSettings.fogColor = RenkYonetici.SisRengi(new Color((float)h.Sis[0], (float)h.Sis[1], (float)h.Sis[2]).gamma); // Karayel'de sis web'de 106 m'de başlar ve uzaktaki kişileri örter: açık havada yarı görüşe kadar hava berrak
            float sb = (float)h.SisUzak, sa = h.Tur == IsikHesap.Kubbe.Foto && Yagmur <= 0 ? Mathf.Max((float)h.SisYakin, sb * .55f) : (float)h.SisYakin; if (_acik > 0f) { sb = Mathf.Lerp(sb, Mathf.Max(sb, AcikUzak), _acik); sa = Mathf.Lerp(sa, Mathf.Max(sa, sb * .7f), _acik); }
            RenderSettings.fogStartDistance = sa; RenderSettings.fogEndDistance = sb; CizimUzak = Mathf.Max((float)h.KameraUzak, _acik > 0f ? sb + 90f : 0f); Kirpma(sb);
            if (_gok != null)
            {
                _gok.SetVector(Pus, V(h.Sis));
                if (h.Tur == IsikHesap.Kubbe.Canakkale) { _gok.SetVector(Dag, V(h.Dag)); _gok.SetVector(Dag2, V(h.Dag2)); _gok.SetVector(Huz, V(h.Huzme)); _gok.SetVector(Ck, new Vector4((float)h.Aksam, (float)h.GunesGor, (float)h.GunesRes, (float)h.HuzmeG)); _gok.SetVector(Br, V(h.Br)); _gok.SetVector(Bk, V(h.Bk)); _gok.SetVector(Ton, V(h.Ton, h.Kip)); _gok.SetFloat(Yon, (float)(IsikHesap.CanakkaleYon * 180 / Math.PI)); }
                else { _gok.SetVector(Ust, V(h.GokUst)); _gok.SetVector(Orta, V(h.GokOrta)); _gok.SetVector(Alt, V(h.GokAlt)); _gok.SetVector(GunesYon, V(h.GunesYon, (float)h.Yildiz)); _gok.SetVector(GunesRenk, V(h.GunesRenk)); }
            }
        }

        // three.js ışığı π'ye bölünmüş yansıtma kullanır: Unity gücü = I / π. Renk doğrusal; Light.color sRGB beklediği için çevrilir
        static void Renk(Light l, double[] c, double g) { l.color = new Color((float)c[0], (float)c[1], (float)c[2]).gamma; l.intensity = (float)(g / Math.PI); }

        /// <summary>Oyuncu kamerasının kırpma uzaklıkları (web: ufuk = görüş + 20 m; büyük haritada uzak katmanla birlikte sis sonuna kadar).</summary>
        public void KameraAyarla(Camera k)
        {
            if (k == null || Hesap == null) return; _kam = k; _oyuncuKam = k; k.nearClipPlane = .1f; Kirpma(Mathf.Max(RenderSettings.fogEndDistance, (float)Hesap.SisUzak)); k.clearFlags = CameraClearFlags.Skybox; RenkYonetici.KameraHazirla(k);
        }

        // Web'de her kare güncellenir (updateSky): uçakta görüş uzamazsa ada kırpılır, yalnız pus görünür
        Camera _oyuncuKam; bool _yakinUzak; void Kirpma(float sis)
        {
            if (_oyuncuKam == null) return; float u = _d.Bilgi.Buyuk ? Mathf.Max(sis + 60f, CizimUzak) : (float)Hesap.KameraUzak + 200f; if (Mathf.Abs(_oyuncuKam.farClipPlane - u) > 1f) _oyuncuKam.farClipPlane = u; if (_acik <= 0f && !_yakinUzak) return; _yakinUzak = _acik > 0f; _oyuncuKam.nearClipPlane = Mathf.Lerp(.1f, .5f, _acik); // yerde dokunulmaz: birinci şahıs silahı kendi yakın sınırını yazar
        }

        void OnDestroy()
        {
            if (Hesap == null) return; RenderSettings.skybox = _eskiGok; RenderSettings.ambientMode = _eskiOrtam; RenderSettings.ambientProbe = _eskiSonda; RenderSettings.fog = _eskiSis; RenderSettings.fogColor = _eskiSisR; RenderSettings.fogStartDistance = _eskiSisA; RenderSettings.fogEndDistance = _eskiSisB; RenderSettings.fogMode = _eskiSisM; RenderSettings.sun = _eskiGunes; RenderSettings.defaultReflectionMode = _eskiYm; RenderSettings.customReflectionTexture = _eskiYt; RenderSettings.reflectionIntensity = _eskiYg;
            if (_gok != null) Destroy(_gok);
        }
    }
}
