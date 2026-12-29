using System;

namespace SonCephe.Web.Silah
{
    /// <summary>Silahın hareketli parçalarının süre eğrileri (kavrama.js).</summary>
    public static class SilahHareket
    {
        static float Yumusak(float a, float b, float x) { x = Math.Min(1f, Math.Max(0f, (x - a) / (b - a))); return x * x * (3f - 2f * x); }
        /// <summary>Pompalı tüfeğin el kundağı: atıştan t sn sonra kaç metre geride (kavrama.js pompa()).</summary>
        public static float Pompa(float t) => t < .16f ? 0f : .075f * (t < .30f ? Yumusak(.16f, .30f, t) : 1f - Yumusak(.32f, .46f, t));
    }
}
