using System.Collections.Generic;
using UnityEngine;

namespace Rehine
{
    /// <summary>Oyun sesleri: üç boyutlu tek atımlık sesler ve süren sesler (helikopter, motor, ateş, rüzgâr).</summary>
    public sealed class SesCal : MonoBehaviour
    {
        static SesCal b; readonly List<AudioSource> havuz = new List<AudioSource>(); int sira; readonly Dictionary<string, AudioSource> suren = new Dictionary<string, AudioSource>(); static float genel = 1;
        public static float Genel { get => genel; set { genel = value; } }
        void Awake() { b = this; for (int i = 0; i < 26; i++) havuz.Add(Yeni("s" + i)); }
        AudioSource Yeni(string ad) { var g = new GameObject(ad); g.transform.SetParent(transform, false); var a = g.AddComponent<AudioSource>(); a.playOnAwake = false; a.dopplerLevel = 0; a.rolloffMode = AudioRolloffMode.Linear; return a; }
        public static void Cal(string ad, Vector3 p, float v = 1, float menzil = 60, float perde = 1, float oynama = .05f)
        {
            if (b == null) return; var k = Camera.main; if (k != null && (k.transform.position - p).sqrMagnitude > menzil * menzil) return; var a = b.havuz[b.sira = (b.sira + 1) % b.havuz.Count]; a.transform.position = p; a.spatialBlend = 1; a.minDistance = Mathf.Max(1.5f, menzil * .05f); a.maxDistance = menzil; a.pitch = perde * Random.Range(1 - oynama, 1 + oynama); a.volume = v * genel; a.clip = Varlik.Ses(ad); a.Play();
        }
        public static void Duz(string ad, float v = 1, float perde = 1) { if (b == null) return; var a = b.havuz[b.sira = (b.sira + 1) % b.havuz.Count]; a.spatialBlend = 0; a.pitch = perde; a.volume = v * genel; a.clip = Varlik.Ses(ad); a.Play(); }
        /// <summary>Süren ses: her kare çağrılır; düzey 0 olunca susar.</summary>
        public static void Sur(string no, string ad, Vector3 p, float v, float menzil, float perde = 1, bool uzamsal = true)
        {
            if (b == null) return; if (!b.suren.TryGetValue(no, out var a)) { if (v <= 0) return; a = b.Yeni(no); a.loop = true; a.clip = Varlik.Ses(ad); a.minDistance = menzil * .08f; a.maxDistance = menzil; b.suren[no] = a; } a.transform.position = p; a.spatialBlend = uzamsal ? 1 : 0; a.pitch = perde; a.volume = v * genel; if (v > .001f) { if (!a.isPlaying) a.Play(); } else if (a.isPlaying) a.Stop();
        }
        public static void Sus() { if (b == null) return; foreach (var a in b.suren.Values) a.Stop(); }
    }
}
