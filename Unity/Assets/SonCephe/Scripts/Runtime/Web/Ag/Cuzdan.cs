using System;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// UC bakiyesi ve hesaba açılmış eşyalar. Değer yalnız sunucu yanıtından yazılır; satın alma, çevirme, görev ve onay yanıtlarının hepsi buraya uğrar.
    /// </summary>
    public sealed class Cuzdan
    {
        readonly Profil profil;
        internal Cuzdan(Profil p) { profil = p; }
        public long Uc { get; private set; }
        /// <summary>Sunucudan bakiye en az bir kez geldi.</summary>
        public bool Biliniyor { get; private set; }
        public event Action Degisti;

        /// <summary>Yanıttaki 'uc' (sayıysa) ve 'hk' (diziyse) alanlarını alır.</summary>
        internal void Al(JsonDeger d)
        {
            bool y = false;
            if (d["uc"].SayiMi) { long v = d["uc"].Uzun(); y = !Biliniyor || v != Uc; Uc = v; Biliniyor = true; }
            if (d["hk"].Tur == JsonTur.Dizi) { int n = profil.Haklar.Count; profil.HaklarYaz(d["hk"]); y |= n != profil.Haklar.Count; }
            if (y) Degisti?.Invoke();
        }
        internal void Cikis() { Uc = 0; Biliniyor = false; Degisti?.Invoke(); }
    }
}
