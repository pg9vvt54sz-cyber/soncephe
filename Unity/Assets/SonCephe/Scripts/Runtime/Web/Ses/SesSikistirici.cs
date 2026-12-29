using UnityEngine;

namespace SonCephe.Web.Ses
{
    /// <summary>Dinleyicinin üstündeki sıkıştırıcı. SesCalar kendiliğinden ekler.</summary>
    [RequireComponent(typeof(AudioListener)), DisallowMultipleComponent]
    public class SesSikistirici : MonoBehaviour
    {
        readonly Sikistirici _s = new Sikistirici(); int _hz = 48000;
        void Awake() { _hz = Mathf.Max(8000, AudioSettings.outputSampleRate); }
        void OnAudioFilterRead(float[] d, int kanal) { _s.Isle(d, kanal, _hz); }
    }
}
