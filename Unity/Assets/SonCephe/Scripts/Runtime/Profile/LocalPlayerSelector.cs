using System.Collections.Generic;
using SonCephe.Performance;
using UnityEngine;

namespace SonCephe.Profile
{
    /// <summary>Lobide seçilen karakteri (Erkek / Aşkım) sahnede etkinleştirir; kamera, köpek ve harita akışını ona bağlar.</summary>
    [DefaultExecutionOrder(-1000)]
    public class LocalPlayerSelector : MonoBehaviour
    {
        public GameObject erkek, askim;
        public SonCephe.Cameras.CameraRig rig;
        public Map.MapStreamer streamer;
        public Dog.DogCompanion dog;

        void Awake()
        {
            bool wantAskim = PlayerProfile.Current.character == "Askim" && askim != null;
            var chosen = wantAskim ? askim : erkek;
            var other = wantAskim ? erkek : askim;
            if (other != null) other.SetActive(false);
            if (chosen == null) return;
            if (other != null) chosen.transform.SetPositionAndRotation(other.transform.position, other.transform.rotation);
            chosen.SetActive(true);
            if (rig != null) rig.target = chosen.transform;
            if (streamer != null) streamer.target = chosen.transform;
            if (dog != null) dog.owner = chosen.transform;
            var di = chosen.GetComponent<Map.DoorInteractor>();
            if (di != null && rig != null && rig.cam != null) di.view = rig.cam.transform;
        }
    }
}
