using UnityEngine;

namespace SonCephe.Web.Ses
{
    /// <summary>Dinleyicinin üstündeki sıkıştırıcı. SesCalar kendiliğinden ekler.</summary>
    [RequireComponent(typeof(AudioListener)), DisallowMultipleComponent]
    public class SesSikistirici : MonoBehaviour
    {
        readonly Sikistirici _s = new Sikistirici(); int _hz = 48000;
        void Awake() { Olc(false); }
        void OnEnable() { AudioSettings.OnAudioConfigurationChanged += Olc; }
        void OnDisable() { AudioSettings.OnAudioConfigurationChanged -= Olc; }
        void Olc(bool aygit) { _hz = Mathf.Max(8000, AudioSettings.outputSampleRate); } // mikrofon ya da kulaklık açılınca çıkış hızı değişebilir
        void OnAudioFilterRead(float[] d, int kanal) { _s.Isle(d, kanal, _hz); if (Ag.HoparlorKaydi.Acik) Ag.HoparlorKaydi.Yaz(d, kanal, _hz); /* mikrofonun yankı süzgeci hoparlöre gideni bilir */ }
    }
}
