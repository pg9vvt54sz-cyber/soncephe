// Ünvan kartı, çerçeveli fotoğraf ve bağlantısı kopan kişi: lobi (1, 2, 4 kişi) ve iki profil (gerçek sunucu, dört oyuncu). Kartlar ekrandan, üst çubuktan ve birbirinden taşmaz.
using System; using System.Linq; using System.Threading.Tasks; using SonCephe.Web.Ag; using SonCephe.Web.Arayuz;
static partial class ArayuzTesti
{
    static void UnvanBak(string ad, SinamaUygulamasi a, string[] gid)
    {
        var K = a.Y.Bul<LobiEkrani>().Kok; var o = new LobiOlcu(a.Y); var L = gid.Select(g => K.Bul("unvan_" + g)).ToArray(); D(ad + ": kart var", L.All(d => d != null && d.resim != null && !d.gizli)); if (L.Any(d => d == null)) return;
        // ekrandaki yer: YerKoy noktası + öteleme
        (float s, float u, float r, float p) R(Dugum d) { float s = d.x + d.oteX / 100 * d.w, u = d.y + d.oteY / 100 * d.h; return (s, u, s + d.w, u + d.h * Oge.UnvanAlt); } var Q = L.Select(R).ToArray();
        string yz = string.Join(" | ", Q.Select(q => $"{q.s:0},{q.u:0} {q.r:0},{q.p:0}")); D(ad + ": üst çubuğun altında", Q.All(q => q.u >= a.Y.GU + 74 * o.K), yz + " çubuk " + (a.Y.GU + 76 * o.K)); D(ad + ": ekranda", Q.All(q => q.s >= a.Y.GS && q.r <= a.Y.En - a.Y.GR), yz);
        for (int i = 0; i < Q.Length; i++) for (int j = 0; j < i; j++) D(ad + ": değmiyor " + i + j, Q[i].r <= Q[j].s + 1 || Q[j].r <= Q[i].s + 1 || Q[i].u + (Q[i].p - Q[i].u) / Oge.UnvanAlt <= Q[j].u || Q[j].u + (Q[j].p - Q[j].u) / Oge.UnvanAlt <= Q[i].u, yz);
    }
    static async Task Bolum_sezon()
    {
        // Geçilmez çerçevesinin plakası sezonla değişir: S1, S2, S10, S128; plakadan taşmaz
        var a = Yeni(844, 390); var e = new SezonSinama(); a.Y.Ac(e); await Cek(a, "se_plaka", 200); int i = 0; foreach (int n in new[] { 1, 2, 10, 128 }) { var c = e.Kok.Bul("s" + n); string T(Dugum d) => (d.resim == "Arayuz/Rutbe/sezon" ? ((int)Math.Round(d.kesit[0] * 11)) + "," : "") + string.Join("", d.cocuk.Select(T)); D("plaka S" + n, T(c) == "10," + string.Join("", n.ToString().Select(x => x + ",")), T(c)); float S(Dugum d) => (d.resim == "Arayuz/Rutbe/sezon" ? d.w : 0) + d.cocuk.Sum(S); D("plakaya sığar S" + n, S(c) < 200 * 1.14f * .16f, S(c)); i++; } await Task.CompletedTask;
    }
    sealed class SezonSinama : Ekran { public override Dugum Ciz() { var s = Dugum.Satir().Ortala().Dolu().Zemin("#26323c"); foreach (int n in new[] { 1, 2, 10, 128 }) s.Ekle(Oge.Avatar(200, Oge.VarsayilanFoto, "", "", "fatih", n, true).Ad("s" + n)); return s; } }
    static async Task Bolum_unvan()
    {
        var L = new[] { await Oyuncu("una"), await Oyuncu("unb"), await Oyuncu("unc"), await Oyuncu("und") }; var a = L[0]; string[] g = L.Select(x => x.O.Ben).ToArray(); D("düşük rütbede kart yok", a.Y.Bul<LobiEkrani>().Kok.Bul("unvan_" + g[0])?.resim == null); D("solda çerçeveli fotoğraf", a.Y.Bul<LobiEkrani>().Kok.Bul("benimCerceve") != null);
        int[] kp = { 6000, 4900, 5100, 2400 }; for (int i = 0; i < 4; i++) await Ver(g[i], RutbeAlan(kp[i], 20, 5)); await Uyu(800); if (await Bekle(() => a.Y.Bul<YukselmeEkrani>() != null, 12000)) { await Uyu(4200); await Bas(a, "yukselme"); await Bekle(() => a.Y.Bul<YukselmeEkrani>() == null); } a.O.Duyur(Konu.Hesap); await Uyu(100); D("Çevrim içi yazısı yok", !Metin(a).Contains("evrim içi") && !Metin(a).Contains("Bağlanıyor")); UnvanBak("tek", a, g.Take(1).ToArray()); await Cek(a, "un_tek", 300);
        for (int i = 1; i < 4; i++) { await Arkadas(a, L[i]); await a.Istemci.Lobi.DavetEt(g[i]); int n = i; await Bekle(() => L[n].Y.Bul<DavetKutusu>() != null); await Bas(L[i], "KATIL"); await Bekle(() => a.Istemci.Lobi.KisiSayisi == n + 1); if (i == 1) { await Uyu(5300); UnvanBak("iki", a, g.Take(2).ToArray()); await Cek(a, "un_iki"); } if (i == 2) { await Uyu(300); UnvanBak("üç", a, g.Take(3).ToArray()); } }
        await Uyu(5300); D("rütbesi yetmeyende kart yok", a.Y.Bul<LobiEkrani>().Kok.Bul("unvan_" + g[3])?.resim == null); UnvanBak("dört", a, g.Take(3).ToArray()); await Cek(a, "un_dort"); for (int i = 1; i < 4; i++) { var x = L[i].Istemci; D("üyenin gördüğü rütbeler " + i, x.Lobi.Uyeler.All(u => Kademe.Grup(u.Kademe) == (u.Gid == g[0] ? 9 : u.Gid == g[3] ? 4 : 7)), x.Profil.Kademe + " | " + string.Join(" ", x.Lobi.Uyeler.Select(u => u.Ad + ":" + u.Kademe))); }
        L[1].Istemci.Dispose(); D("kopan kişi görülür", await Bekle(() => a.Istemci.Lobi.KopukUyeler.Count == 1, 20000), a.Istemci.Lobi.KopukUyeler.Count); await Uyu(5300); D("Çevrim dışı yazısı yok", !Metin(a).Contains("evrim dışı")); await Cek(a, "un_kopuk");
        a.O.Sayfa("profil"); await Uyu(300); D("profilimde kart", a.Y.Bul<ProfilEkrani>().Kok.Bul("unvanKarti") != null); await Cek(a, "un_profil"); await Bas(a, "geri"); a.O.ProfilAc(g[2]); await Bekle(() => a.Y.Bul<ProfilEkrani>()?.baska?.Gid == g[2]); await Uyu(250); { var d = a.Y.Bul<ProfilEkrani>().Kok.Bul("unvanKarti"); D("başkasında kart, çubuğun altında", d != null && d.y >= a.Y.GU + 72 * new LobiOlcu(a.Y).K, d?.y); } await Cek(a, "un_baska"); await Bas(a, "geri"); a.O.ProfilAc(g[3]); await Bekle(() => a.Y.Bul<ProfilEkrani>()?.baska?.Gid == g[3]); D("düşük rütbede profilde yok", a.Y.Bul<ProfilEkrani>().Kok.Bul("unvanKarti") == null);
        await Bas(a, "geri"); await Ver(g[3], RutbeAlan(3900, 21, 6)); await L[3].Istemci.Rutbe.Yenile(); D("takımdayken değişen rütbe arkadaşa gider", await Bekle(() => a.Istemci.Lobi.Uyeler.Any(u => u.Gid == g[3] && Kademe.Grup(u.Kademe) == 5), 6000), string.Join(" ", a.Istemci.Lobi.Uyeler.Select(u => u.Kademe)));
        var c = L[2]; if (c.Y.Bul<YukselmeEkrani>() != null) { await Uyu(4200); await Bas(c, "yukselme"); await Uyu(600); } await Bas(c, "kisi_" + g[2]); await Cek(c, "un_kendi"); await Bas(c, "Ayrıl"); D("odadan ayrıldı", await Bekle(() => !c.O.Takimda && a.Istemci.Lobi.Uyeler.All(u => u.Gid != g[2]))); D("tekken ayrıl yok", Dokun.Bul(c.Y, "Ayrıl") == null);
    }
}
