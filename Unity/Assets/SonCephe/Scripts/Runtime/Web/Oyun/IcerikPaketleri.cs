using System.Threading.Tasks;
using SonCephe.Web.Arayuz;
using SonCephe.Web.Guncelleme;

namespace SonCephe.Web.Oyun
{
    /// <summary>Lobinin indirilenler sayfası için sonradan inen içerik birimleri; işi IcerikGuncelleyici yapar.</summary>
    public sealed class IcerikPaketleri : IPaketler
    {
        string _birim = "", _hata = "";
        public long Eksik(string birim) => IcerikGuncelleyici.PaketHazir(birim) ? 0 : IcerikGuncelleyici.PaketBoyutu(birim);
        public bool Iniyor { get; private set; } public string InenBirim => Iniyor ? _birim : ""; public long Inen => Iniyor ? IcerikGuncelleyici.Inen : 0; public long Toplam => Iniyor ? IcerikGuncelleyici.Toplam : 0; public string Hata => _hata;
        public async Task<bool> Indir(params string[] birimler)
        {
            if (Iniyor) return false; Iniyor = true; _hata = ""; try { foreach (var b in birimler) { _birim = b; if (Eksik(b) <= 0) continue; if (!await IcerikGuncelleyici.PaketIndir(b)) { _hata = IcerikGuncelleyici.HataYazisi; return false; } } return true; } finally { Iniyor = false; _birim = ""; }
        }
        public void Dur() => IcerikGuncelleyici.Duraklat();
    }
}
