using System;
using System.Threading.Tasks;
using UnityEngine;

namespace SonCephe.Web.Harita
{
    /// <summary>Büyük haritaların görüntüsü: hedefin çevresi önceden hazırlanır, kare bütçesiyle yenilenir, uzaklaşan bırakılır.</summary>
    [DisallowMultipleComponent]
    public sealed class HaritaAkisi : MonoBehaviour
    {
        internal Task<bool> Kur(HaritaDunyasi d, Vector3 merkez, IProgress<float> ilerleme) => Task.FromResult(true);
        internal void Bosalt() { }
    }
}
