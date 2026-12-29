using SonCephe.Web.Harita;
using SonCephe.Web.Savas;
using SonCephe.Web.Surus;
using UnityEngine;

namespace SonCephe.Web.Oyun
{
    /// <summary>Merminin, bombanın ve füzenin dünyaya sorduklarını haritanın kendi verisi yanıtlar (sunucuyla aynı kutular). Bekleme alanı (z &gt; 5000) haritanın dışındadır; orada Unity çarpıştırıcılarına bakılır.</summary>
    public sealed class HaritaSavasKoprusu : ISavasDunyasi
    {
        readonly HaritaDunyasi _h; readonly HaritaCarpismaKoprusu _k; readonly FizikSavasDunyasi _f = new FizikSavasDunyasi();
        public HaritaSavasKoprusu(HaritaDunyasi h, HaritaCarpismaKoprusu k) { _h = h; _k = k; }
        public bool Isin(Vector3 o, Vector3 d, float enCok, out SavasVurus v)
        {
            if (o.z > HaritaCarpismaKoprusu.BekZ) return _f.Isin(o, d, enCok, out v); v = default; if (!_h.Isin(o, d, enCok, out var w)) return false;
            v.t = w.Uzaklik; v.nokta = w.Nokta; v.normal = w.Normal; v.malzeme = w.Malzeme; v.sahip = w.Sahip; return true;
        }
        public float Zemin(float x, float z, float y) => (float)_k.Zemin(-x, z, y);
    }

    /// <summary>Çatışmanın araçlara sordukları → AracYonetici.</summary>
    public sealed class AracSavasKoprusu : ISavasAraclari
    {
        readonly AracYonetici _a; public AracSavasKoprusu(AracYonetici a) { _a = a; }
        public int Sayi => _a.Sayi; public bool Yer(int arac, out Vector3 yer) => _a.Yer(arac, out yer); public bool DusmanVar(int arac) => _a.DusmanVar(arac);
        public bool Isin(Vector3 o, Vector3 yon, float enCok, int haric, out float t, out int arac, out int lastik) => _a.Isin(o, yon, enCok, haric, out t, out arac, out lastik);
        public void Vuruldu(int arac, float hasar, Vector3 yon, int lastik) => _a.Vuruldu(arac, hasar, yon, lastik);
    }
}
