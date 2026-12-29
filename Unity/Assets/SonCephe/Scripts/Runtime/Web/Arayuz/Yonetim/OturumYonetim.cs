using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    public sealed partial class Oturum
    {
        /// <summary>Beğeni, bildirme, yetki ve yönetici hediyesi olaylarını ekrana bağlar.</summary>
        void BaglanYonetim(AgIstemci a)
        {
            a.Istatistik.BegeniGeldi += (ad, n) => { if (a != Istemci) return; Y.Bul<ProfilEkrani>()?.Begenildi(n); if (Lobide) Y.Uyari(ad + " profilini beğendi"); };
            a.Istatistik.HediyeGeldi += (ad, h, pop) => { if (a != Istemci) return; Y.Bul<ProfilEkrani>()?.Populer(pop); if (Lobide) Y.Uyari(ad + " sana hediye gönderdi"); };
            a.Bildirme.YeniBildirim += (ad, n, s) => { if (a != Istemci) return; Y.Bul<AyarlarEkrani>()?.YonetimYeni(); if (Lobide) Y.Uyari($"Yeni bildirim: {ad} · Ayarlar › Yönetim", 4); };
            a.Bildirme.YetkiDegisti += v => { if (a != Istemci) return; Y.Bul<AyarlarEkrani>()?.YetkiDegisti(); Y.Uyari(v ? "Sana yetki verildi: Ayarlar › Yönetim bölümünden bildirimlere bakabilirsin" : "Yönetim yetkin kaldırıldı", 5); Duyur(Konu.Hesap); };
            a.Bildirme.HediyeGeldi += L =>
            {
                if (a != Istemci || L == null || L.Length == 0) return; string s = ""; int n = 0; foreach (var k in L) { string ad = EsyaAdi(k); if (ad.Length == 0) continue; if (n < 3) s += (n > 0 ? ", " : "") + ad; n++; }
                if (n > 0) Y.Uyari(n == 1 ? $"Yönetici sana {s} gönderdi · envanterinde açıldı" : $"Yönetici sana {n} eşya gönderdi: {s}{(n > 3 ? "…" : "")}", 5); Duyur(Konu.Hesap | Konu.Cuzdan);
            };
        }
        static string EsyaAdi(string hak) { foreach (var x in HesapYonetimi.Esyalar()) if (x.k == hak) return x.ad; return ""; }
    }
}
