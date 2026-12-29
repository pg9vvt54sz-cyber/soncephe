using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>UC ile RP seviyesi alma: adet, toplam fiyat, bakiye ve açılacak ödüller. Seviye ve UC yalnız sunucu yanıtıyla değişir; yanıt yolda kaybolursa yeniden denemek ikinci kez UC çekmez.</summary>
    public sealed class RpSeviyeEkrani : Sayfa
    {
        int adet = 1;
        public override bool Kaplar => false; public override int Kat => 105; public override Canli Giris => Canli.Buyu; public override Konu Konular => Konu.Rp | Konu.Cuzdan;
        Rp R => A.Rp; int EnCok => Math.Max(0, R.EnSeviye - R.Seviye);
        public override void Acildi() { if (R.BelirsizSeviye > 0) adet = R.BelirsizSeviye; }
        void Sec(int n) { adet = Math.Max(1, Math.Min(EnCok, n)); Y.Cihaz.Tik(); Yenile(); }

        List<(RpOdulu o, int sv)> Acilacak()
        {
            var L = new List<(RpOdulu, int)>(); for (int i = R.Seviye + 1; i <= R.Seviye + adet && i <= R.EnSeviye; i++) { if (i < R.UcretsizOduller.Length && R.UcretsizOduller[i] != null) L.Add((R.UcretsizOduller[i], i)); if (R.Premium && i < R.PremiumOduller.Length && R.PremiumOduller[i] != null) L.Add((R.PremiumOduller[i], i)); }
            return L;
        }
        public override Dugum Ciz()
        {
            float u = K; if (EnCok == 0) { adet = 1; return Kap(u, Dugum.Yaz("En yüksek seviyedesin.", 17 * u, Tip.C6, "#fff4f8").Lh(1.3f).YOrta(), RpParca.Dugme("TAMAM", Kapat, u, false, 40, 16)); }
            adet = Math.Min(adet, EnCok); long tutar = (long)adet * R.SeviyeFiyati; bool belirsiz = R.BelirsizSeviye == adet, yeter = A.Cuzdan.Uc >= tutar || belirsiz; string foto = Oge.Foto(A.Profil.Metin("foto"));
            Dugum Ay(string s, int n) => Dugum.Satir(Dugum.Yaz(s, 22 * u, Tip.O7, "#fff").Lh(1)).Ortala().Kare(38 * u).Kose(4 * u).Zemin(RpParca.Mor).Tikla(() => Sec(adet + n)).Etkin(adet + n >= 1 && adet + n <= EnCok).Ad(n > 0 ? "arti" : "eksi");
            var hiz = Dugum.Satir().Bosluk(6 * u); foreach (int n in new[] { 1, 5, 10, 100 }) { int m = Math.Min(n, EnCok); if (n > 1 && m < n && n != 100) continue; bool s = adet == m && (n != 100 || adet == EnCok); hiz.Ekle(Dugum.Yaz(n == 100 ? $"En çok ({EnCok})" : n.ToString(), 14 * u, Tip.C7, s ? "#fff" : "#e9c9df").Lh(1).Tek().YOrta().Ic(0, 6 * u).Boy(30 * u).Esne(n == 100 ? 1.8f : 1).Kose(4 * u).Zemin(s ? "rgba(255,95,176,.45)" : "rgba(60,16,72,.8)").Kenar(1, s ? RpParca.Pm : "rgba(255,190,226,.25)").Tikla(() => Sec(m)).Ad("n" + n)); }
            var L = Acilacak(); var od = Dugum.Satir().Bosluk(6 * u).Kaydir("acilacak", 2).Kucul(0).BoyAz(94 * u); foreach (var x in L) od.Ekle(RpParca.Kart(x.o, u, foto, x.sv)); if (L.Count == 0) od.Ekle(Dugum.Yaz("Bu seviyelerde ücretsiz ödül yok.", 14 * u, Tip.C6, "#e2c6dc").Lh(1.3f));
            var sol = Dugum.Sutun(Dugum.Satir(RpParca.Rozet(R.Seviye.ToString(), u), Dugum.Sim("so_sol", 22 * u, "#ffb9dd").Don(180), RpParca.Rozet((R.Seviye + adet).ToString(), u)).Ortala().Bosluk(12 * u), Dugum.Satir(Ay("−", -1), Dugum.Yaz(adet + " seviye", 22 * u, Tip.C7, "#fff").Lh(1).Tek().YOrta().Esne(), Ay("+", 1)).Diz(Hiza.Orta), hiz).Bosluk(11 * u).En(260 * u).Kucul(0);
            Dugum S(string a, Dugum b) => Dugum.Satir(Dugum.Yaz(a, 15 * u, Tip.C6, "#f0bfdb").Lh(1.2f).Tek(), b).Dagit(Dagit.Arasi).Diz(Hiza.Orta);
            var sag = Dugum.Sutun(S("Toplam", Oge.Uc(tutar, 19 * u, "#ffd76a")), S("Bakiyen", Oge.Uc(A.Cuzdan.Uc, 16 * u, yeter ? "#fff" : "#ff8a7e")), Dugum.Yaz($"Açılacak ödüller ({L.Count})", 13 * u, Tip.C7, "#ffb9dd").Lh(1.2f).Tek(), od, R.Premium ? null : Dugum.Yaz("RP açık değil: yalnız ücretsiz ödüller açılır. RP’yi sonradan açarsan bu seviyelerin premium ödüllerini de alırsın.", 12.5f * u, Tip.C6, "#f3cfe4").Lh(1.25f)).Bosluk(7 * u).Esne().EnAz(0);
            Dugum dug = !yeter ? RpParca.Dugme("UC AL", () => { Kapat(); O.Sayfa("uc"); }, u, false, 42, 17) : RpParca.Dugme(Mesgul ? "Alınıyor…" : belirsiz ? "YENİDEN DENE" : "SATIN AL", SatinAl, u, false, 42, 17).Etkin(!Mesgul).Ad("satinal");
            return Kap(u, Dugum.Satir(sol, sag).Bosluk(18 * u).Diz(Hiza.Esnet), belirsiz ? Dugum.Yaz("Önceki isteğin sonucu gelmedi. Yeniden denersen ikinci kez UC çekilmez.", 13 * u, Tip.C6, "#ffd76a").Lh(1.25f).YOrta() : !yeter ? Dugum.Yaz($"UC yetmiyor: {Kit.Sayi(tutar - A.Cuzdan.Uc)} UC daha gerekli.", 14 * u, Tip.C6, "#ff9a8f").Lh(1.2f).YOrta() : null, Dugum.Satir(RpParca.Dugme("İPTAL", Kapat, u, true, 42, 17).Esne(), dug.Esne(1.4f)).Bosluk(10));
        }
        Dugum Kap(float u, params Dugum[] c) => Dugum.Sutun(Dugum.Sutun(Dugum.Yaz("SEVİYE SATIN AL", 19 * u, Tip.C7, "#ffc0e0").Lh(1.1f).Ara(.9f).YOrta()).Ekle(c).Bosluk(11 * u).Ic(16 * u, 20 * u).En(Math.Min(640 * u, Y.En - 24)).BoyCok(Y.Boy - 16).Zemin("linear-gradient(160deg,#4d1a58,#2a0d38)").Kenar(1, "rgba(255,190,226,.45)").Kose(6 * u).Tikla(() => { }, true)).Ortala().Zemin("rgba(16,3,26,.74)").Tikla(() => { if (!Mesgul) Kapat(); }, true);
        void SatinAl() => Is(async () => { int s0 = R.Seviye; int s = await R.SeviyeAl(adet); Kapat(); Y.Cihaz.Titret(40); if (s > s0) RpEkrani.SeviyeGoster(O, s0, s); }, s => { Y.Uyari(R.BelirsizSeviye > 0 ? "Sonuç gelmedi. Yeniden denersen ikinci kez UC çekilmez." : s); if (Acik) Yenile(); });
    }
}
