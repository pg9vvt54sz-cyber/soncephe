using UnityEngine;

namespace AliCharacter
{
    /// <summary>Kısa sesler için 20 kaynaklık halka. Çalarken yeni nesne üretmez; doluysa en eskisi susar.</summary>
    public static class AliSfx
    {
        const int Voices = 20; static AudioSource[] s_Src; static int s_Next; static readonly int[] s_Last = new int[(int)AliSound.Count]; public static AliAudioBank Bank { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { s_Src = null; s_Next = 0; Bank = null; }

        static AudioClip Pick(AliSound s, AliAudioBank.Entry e)
        {
            int n = e.clips.Length; if (n == 0) return null; int i = Random.Range(0, n); if (n > 1 && i == s_Last[(int)s]) i = (i + 1) % n; s_Last[(int)s] = i; return e.clips[i];      // aynı kayıt üst üste gelmez
        }
        static void Shape(AudioSource a, float range) { a.spatialBlend = 1f; a.dopplerLevel = 0f; a.rolloffMode = AudioRolloffMode.Logarithmic; a.minDistance = Mathf.Clamp(range * 0.09f, 1.5f, 26f); a.maxDistance = range; }

        public static void Play(AliSound s, Vector3 at, float volume = 1f, float pitch = 1f)
        {
            var e = Bank != null ? Bank.Get(s) : null; if (e == null || volume <= 0.01f) return; var c = Pick(s, e); if (c == null) return;
            if (s_Src == null || s_Src[0] == null) { var g = new GameObject("AliSfx"); Object.DontDestroyOnLoad(g); s_Src = new AudioSource[Voices]; for (int i = 0; i < Voices; i++) { var t = new GameObject("Voice"); t.transform.SetParent(g.transform, false); s_Src[i] = t.AddComponent<AudioSource>(); s_Src[i].playOnAwake = false; } }
            AudioSource a = null; for (int i = 0; i < Voices && a == null; i++) { var t = s_Src[(s_Next + i) % Voices]; if (!t.isPlaying) { a = t; s_Next = (s_Next + i + 1) % Voices; } } if (a == null) { a = s_Src[s_Next]; s_Next = (s_Next + 1) % Voices; }
            Shape(a, e.range); a.transform.position = at; a.clip = c; a.volume = Mathf.Clamp01(e.volume * volume); a.pitch = pitch * (1f + Random.Range(-e.jitter, e.jitter)); a.Play();
        }

        /// <summary>Döngü ya da yarıda kesilebilen ses için kaynağı sahibine bağlar.</summary>
        public static AudioSource Source(AliSound s, Transform owner)
        {
            var g = new GameObject("Sfx_" + s); g.transform.SetParent(owner, false); var a = g.AddComponent<AudioSource>(); a.playOnAwake = false; a.volume = 0f; var e = Bank != null ? Bank.Get(s) : null; Shape(a, e != null ? e.range : 20f); if (e != null) { a.loop = e.loop; if (e.clips.Length > 0) a.clip = e.clips[0]; } return a;
        }
        /// <summary>Döngünün sesini yumuşak değiştirir; sıfıra inince durdurur.</summary>
        public static void Fade(AudioSource a, AliSound s, float level, float pitch, float dt, float rate = 5f)
        {
            if (a == null || a.clip == null) return; var e = Bank != null ? Bank.Get(s) : null; float want = e != null ? Mathf.Clamp01(e.volume * level) : 0f; a.volume = Mathf.MoveTowards(a.volume, want, rate * dt); a.pitch = Mathf.Lerp(a.pitch, pitch, AliMath.Damp(8f, dt)); if (a.volume > 0.002f) { if (!a.isPlaying) { a.pitch = pitch; a.Play(); } } else if (a.isPlaying) a.Stop();
        }
    }
}
