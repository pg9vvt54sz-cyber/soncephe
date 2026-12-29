using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Resimlerin yüklenmesi. "yerel:ad" uygulamanın içindeki Resources/Arayuz/ad (içerik inmeden gereken giriş görselleri); gerisi Icerik adresidir ("Arayuz/Esya/tufek_AKM").
    /// Bir resim son kullananı bırakınca biraz daha tutulur: aynı ekrana dönünce yeniden yüklenmez.
    /// </summary>
    sealed class ArayuzDokulari
    {
        const int Bekleyen = 48;
        readonly Dictionary<string, int> sayi = new Dictionary<string, int>(); readonly LinkedList<string> bos = new LinkedList<string>(); readonly Texture2D[] atlas = new Texture2D[2];

        public Texture2D Atlas(int i) { if (atlas[i] == null) { atlas[i] = Resources.Load<Texture2D>(Simgeler.Dosya(i)); if (atlas[i] == null) Debug.LogError("[SonCephe] simge atlası yok: " + Simgeler.Dosya(i)); } return atlas[i]; }

        public async void Iste(ResimTabani g, string adres)
        {
            Birak(g); g.adres = adres; if (string.IsNullOrEmpty(adres)) return;
            if (adres.StartsWith("yerel:", System.StringComparison.Ordinal)) { var y = Resources.Load<Texture2D>("Arayuz/" + adres.Substring(6)); if (y != null) g.Doku(y, y.width, y.height); else Debug.LogError("[SonCephe] resim yok: " + adres); return; }
            sayi.TryGetValue(adres, out int n); sayi[adres] = n + 1; if (n == 0) bos.Remove(adres);
            var t = Icerik.Hazir<Texture2D>(adres); if (t == null || !tutulan.Contains(adres)) { t = await Icerik.Al<Texture2D>(adres); if (!tutulan.Add(adres)) Icerik.Birak<Texture2D>(adres); }
            if (g != null && g.adres == adres && t != null) g.Doku(t, t.width, t.height);
        }
        readonly HashSet<string> tutulan = new HashSet<string>(); // Icerik sayacı bizim için 1'dir

        public void Birak(ResimTabani g)
        {
            var a = g.adres; g.adres = null; g.Doku(null, 0, 0); if (string.IsNullOrEmpty(a) || !sayi.TryGetValue(a, out int n)) return;
            if (n > 1) { sayi[a] = n - 1; return; }
            sayi.Remove(a); bos.AddLast(a);
            while (bos.Count > Bekleyen) { var e = bos.First.Value; bos.RemoveFirst(); if (tutulan.Remove(e)) Icerik.Birak<Texture2D>(e); }
        }
        public void Birak() { foreach (var a in tutulan) Icerik.Birak<Texture2D>(a); tutulan.Clear(); sayi.Clear(); bos.Clear(); }
    }
}
