using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using UnityEngine;

namespace SonCephe.Web.Silah
{
    /// <summary>Özel ölüm sandığının modeli ve hareketi.</summary>
    public sealed class KutuBilgi { public string id, model, hareket, eksen; public float ust; }

    /// <summary>Veri/kutular.json: desene göre ölüm sandıkları (kutu50.js). Desensiz oyuncunun yerinde "Esya/Heykel" durur.</summary>
    public static class KutuVeri
    {
        static readonly Dictionary<string, KutuBilgi> s_K = new Dictionary<string, KutuBilgi>();
        static Task s_Is;
        public static bool Hazir { get; private set; }
        public static IReadOnlyDictionary<string, KutuBilgi> Hepsi => s_K;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Is = null; Hazir = false; }
        public static Task Yukle() => Hazir ? Task.CompletedTask : s_Is ??= YukleIc();
        static async Task YukleIc() { string t = await WebTablo.Metin("Veri/kutular"); if (t != null) Kur(t); else s_Is = null; }
        public static KutuBilgi Bul(string id) => id != null && s_K.TryGetValue(id, out var k) ? k : null;

        public static void Kur(string json)
        {
            s_K.Clear();
            foreach (var kv in WebTablo.Alt(WebTablo.Coz(json), "kutular"))
            {
                var d = SCJson.O(kv.Value);
                s_K[kv.Key] = new KutuBilgi { id = kv.Key, model = WebTablo.S(d, "model"), hareket = WebTablo.S(d, "hareket"), eksen = WebTablo.S(d, "eksen"), ust = WebTablo.F(d, "ust") };
            }
            Hazir = true;
        }
    }
}
