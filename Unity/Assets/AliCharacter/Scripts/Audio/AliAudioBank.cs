using UnityEngine;

namespace AliCharacter
{
    /// <summary>Ses klipleri (AliSound sırasıyla). Kurulum AliSoundTable'dan doldurur; klipler Inspector'dan değiştirilebilir.</summary>
    public class AliAudioBank : ScriptableObject
    {
        [System.Serializable] public class Entry { public string name; public AudioClip[] clips = new AudioClip[0]; [Range(0f, 1.5f)] public float volume = 1f; public float range = 30f, jitter; public bool loop; }
        public Entry[] entries = new Entry[0];
        public Entry Get(AliSound s) => (int)s > 0 && (int)s < entries.Length ? entries[(int)s] : null;
    }
}
