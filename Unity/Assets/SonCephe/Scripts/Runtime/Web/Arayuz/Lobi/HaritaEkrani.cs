using System;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Tam ekran harita sayfası (web/haritasayfa.js): rütbe, Klasik / Ambar / Eğitim sekmeleri, bakış, Tekli / İkili / 4’lü ve büyük harita kartları.</summary>
    public sealed class HaritaEkrani : OyunEkrani
    {
        string sek; bool liste;
        public override Konu Konular => Konu.Lobi | Konu.Rutbe;
        public override void Acildi() { sek = O.Harita.Grup; A.Rutbe.Yenile().Yut(); }
        public override void Geri() { if (liste) { liste = false; Yenile(); } else Kapat(); }
        public override Dugum Ciz() => null;
    }
}
