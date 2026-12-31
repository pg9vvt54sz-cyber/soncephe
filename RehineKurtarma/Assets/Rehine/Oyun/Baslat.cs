using UnityEngine;

namespace Rehine
{
    /// <summary>Sahnede duran tek nesne; oyunun geri kalanını kurar.</summary>
    public sealed class Baslat : MonoBehaviour { void Awake() { if (Oyun.b == null) new GameObject("Oyun").AddComponent<Oyun>(); Destroy(gameObject); } }
}
