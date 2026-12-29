using System.Collections.Generic;
using SonCephe.Profile;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Ayarlardaki grafik düzeyi ve kare hızı: GraphicsManager uygular ve saklar.</summary>
    public sealed class GrafikAyarBagi : IGrafikAyari
    {
        List<int> _fps;
        public string[] Duzeyler => GraphicsManager.Secenekler;
        public int Duzey { get => Mathf.Min(GraphicsManager.SecenekNo, DuzeySiniri); set => GraphicsManager.SecenekSec(value); }
        public int DuzeySiniri => Mathf.Clamp(GraphicsManager.DuzeySinir(GraphicsManager.Fps) - 1, 0, GraphicsManager.Secenekler.Length - 1);
        public IReadOnlyList<int> FpsSecenekleri { get { if (_fps == null) _fps = GraphicsManager.FpsOptions(); return _fps; } }
        public int Fps { get => GraphicsManager.Fps; set => GraphicsManager.Fps = value; }
    }
}
