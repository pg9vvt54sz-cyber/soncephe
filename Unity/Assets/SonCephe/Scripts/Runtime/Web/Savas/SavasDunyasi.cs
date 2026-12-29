using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>Işının dünyaya değdiği yer (Unity ekseni). malzeme: web'in kutu adları ("metal", "tahta", "toprak", "beton"…); sahip: kapı, cam, araç gibi vurulan nesne.</summary>
    public struct SavasVurus { public float t; public Vector3 nokta, normal; public string malzeme; public object sahip; }

    /// <summary>
    /// Merminin, bombanın ve füzenin dünyaya sordukları. Varsayılanı Unity çarpıştırıcılarıdır (<see cref="FizikSavasDunyasi"/>); harita kendi kutu listesiyle yanıtlayacaksa <see cref="Aktif"/>'i değiştirir.
    /// </summary>
    public interface ISavasDunyasi
    {
        /// <summary>d birim yön. Değmezse false.</summary>
        bool Isin(Vector3 o, Vector3 d, float enCok, out SavasVurus v);
        /// <summary>(x, z) üstünde y + 0,45'ten yüksek olmayan en üst yüzey.</summary>
        float Zemin(float x, float z, float y);
    }

    public static class SavasDunyasi
    {
        static ISavasDunyasi _aktif;
        public static ISavasDunyasi Aktif { get { if (_aktif == null) _aktif = new FizikSavasDunyasi(); return _aktif; } set => _aktif = value; }
        /// <summary>a ile b arasında duvar yok (web/game.js los: 30 cm pay).</summary>
        public static bool Gorur(Vector3 a, Vector3 b) { var d = b - a; float l = d.magnitude; return l < .05f || !Aktif.Isin(a, d / l, l - .3f, out _); }
        public delegate bool BombaSekmesi(ref Vector3 yer, ref Vector3 hiz);
        /// <summary>Uçan bombanın ayrıca sekeceği yüzey (karargâh kalkanı); yoksa null. Dönen: değdi.</summary>
        public static BombaSekmesi BombaSek;
        public static float Isin(Vector3 o, Vector3 d, float en) => Aktif.Isin(o, d, en, out var v) ? v.t : en;
    }
}
