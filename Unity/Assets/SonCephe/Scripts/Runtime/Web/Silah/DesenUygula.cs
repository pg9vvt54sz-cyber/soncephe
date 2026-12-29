using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace SonCephe.Web.Silah
{
    /// <summary>
    /// Desenin malzemesi (desen.js malzeme()): asıl malzemenin dokuları kalır, üstüne ortak desen dokusu işlenir. Aynı asıl + desen + sınır için tek malzeme vardır,
    /// bütün silahlar onu paylaşır. Maç bitince Birak() ile başkalarının desenleri bellekten çıkar.
    /// </summary>
    public static class DesenUygula
    {
        // gölgelendiricinin paketlenen dört türü: normal ve metal haritası var/yok. Şablonsuz bir tür pakette bulunmaz (pembe görünür).
        const string SABLON = "Malzeme/Silah_Desen";
        static readonly string[] s_Fazla = { "_OCCLUSIONMAP", "_EMISSION", "_SURFACE_TYPE_TRANSPARENT" };
        readonly struct Anahtar : IEquatable<Anahtar>
        {
            readonly int asil; readonly string id; readonly Vector4 k; readonly bool kasa, uv2;
            public Anahtar(int a, string i, Vector4 s, bool ks, bool u) { asil = a; id = i; k = s; kasa = ks; uv2 = u; }
            public string Id => id;
            public bool Equals(Anahtar o) => asil == o.asil && kasa == o.kasa && uv2 == o.uv2 && k == o.k && id == o.id;
            public override bool Equals(object o) => o is Anahtar a && Equals(a);
            public override int GetHashCode() => (asil * 397 ^ id.GetHashCode()) * 31 + k.GetHashCode() + (kasa ? 1 : 0) + (uv2 ? 2 : 0);
        }

        static readonly Dictionary<Anahtar, Material> s_M = new Dictionary<Anahtar, Material>();
        static readonly Dictionary<string, int> s_Doku = new Dictionary<string, int>();   // desen başına tutulan doku sayısı (Icerik sayacı için)
        static readonly int DesenP = Shader.PropertyToID("_Desen"), DesenK = Shader.PropertyToID("_DesenK"), DesenT = Shader.PropertyToID("_DesenT"), DesenM = Shader.PropertyToID("_DesenM"),
            Efekt = Shader.PropertyToID("_Efekt"), Kasa = Shader.PropertyToID("_Kasa"), Uv2 = Shader.PropertyToID("_Uv2"), Harita = Shader.PropertyToID("_Harita"), BaseMap = Shader.PropertyToID("_BaseMap");

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_M.Clear(); s_Doku.Clear(); }

        /// <summary>
        /// Desenli malzemeyi verir (ilk istekte doku yüklenir). sinir: DesenVeri.Sinir. kasa: ölüm sandığı görünümü. uv2: koordinat ağın UV2'sinde (bombalar, sandıklar).
        /// Desen yoksa ya da yüklenemezse asıl malzeme döner.
        /// </summary>
        public static async Task<Material> Al(Material asil, string desen, Vector4 sinir, bool kasa = false, bool uv2 = false)
        {
            if (asil == null || string.IsNullOrEmpty(desen)) return asil;
            await DesenVeri.Yukle();
            var b = DesenVeri.Bul(desen);
            if (b == null) return asil;
            var a = new Anahtar(asil.GetInstanceID(), desen, sinir, kasa, uv2);
            if (s_M.TryGetValue(a, out var m) && m != null) return m;
            bool nm = asil.IsKeywordEnabled("_NORMALMAP"), mt = asil.IsKeywordEnabled("_METALLICSPECGLOSSMAP");
            var sablon = await Icerik.Al<Material>(SABLON + (nm && mt ? "_NM" : nm ? "_N" : mt ? "_M" : ""));
            var doku = await Icerik.Al<Texture2D>(b.Doku);
            if (sablon == null || doku == null || asil == null) { if (doku != null) Icerik.Birak<Texture2D>(b.Doku); return asil; }
            if (s_M.TryGetValue(a, out m) && m != null) { Icerik.Birak<Texture2D>(b.Doku); return m; }   // beklerken başkası kurdu
            m = new Material(sablon) { name = asil.name + "+" + desen };
            m.CopyMatchingPropertiesFromMaterial(asil); foreach (var k in s_Fazla) m.DisableKeyword(k);
            m.SetTexture(DesenP, doku); m.SetVector(DesenK, sinir);
            m.SetVector(DesenT, new Vector4(kasa ? Mathf.Max(b.supurme, .8f) : b.supurme, b.nabiz, b.akis, 0f));
            m.SetVector(DesenM, new Vector4(b.metal, b.puruz, b.isima, 0f));
            m.SetFloat(Efekt, b.hareket); m.SetFloat(Kasa, kasa ? 1f : 0f); m.SetFloat(Uv2, uv2 ? 1f : 0f); m.SetFloat(Harita, asil.GetTexture(BaseMap) != null ? 1f : 0f);
            s_M[a] = m; s_Doku.TryGetValue(desen, out int n); s_Doku[desen] = n + 1;
            return m;
        }

        /// <summary>Kullanılmayan desenleri bellekten çıkarır; kalsin: oyuncunun kendi desenleri. Sahnede o desenle duran nesne kalmamışken çağrılır (maç sonu).</summary>
        public static void Birak(HashSet<string> kalsin)
        {
            var sil = new List<Anahtar>();
            foreach (var kv in s_M) if (kalsin == null || !kalsin.Contains(kv.Key.Id)) sil.Add(kv.Key);
            foreach (var a in sil) { var m = s_M[a]; s_M.Remove(a); if (m != null) UnityEngine.Object.Destroy(m); }
            var ids = new List<string>(s_Doku.Keys);
            foreach (var id in ids) if (kalsin == null || !kalsin.Contains(id)) { for (int i = s_Doku[id]; i > 0; i--) Icerik.Birak<Texture2D>("Desen/" + id); s_Doku.Remove(id); }
        }
    }
}
