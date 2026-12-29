using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Harita
{
    /// <summary>Haritanın kodla çizilen parçalarının hazır malzemeleri (HaritaKurulum, web'den dökülen Veri/harita_malzeme*.json'dan üretir). Adres: "Harita/malzemeler_&lt;ad&gt;".</summary>
    public sealed class HaritaMalzemeleri : ScriptableObject
    {
        public string[] adlar = new string[0];
        public Material[] malzemeler = new Material[0];
        Dictionary<string, Material> _d;

        public Material Al(string ad)
        {
            if (_d == null) { _d = new Dictionary<string, Material>(adlar.Length); for (int i = 0; i < adlar.Length; i++) _d[adlar[i]] = malzemeler[i]; }
            return ad != null && _d.TryGetValue(ad, out var m) ? m : null;
        }
    }
}
