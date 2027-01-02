using System.Collections.Generic;
using SonCephe.Web.Ag;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Uçak ve atlayış (web/ucakui.js, takip.js): uçaktaki oyuncu sayısı, ATLA, uçağı izleyen rütbe kartı ve takım numaraları, serbest düşüşte irtifa/hız çubukları, paraşüt düğmesi, takip devretme sorusu.</summary>
    public sealed class UcakEkrani : HudEkrani
    {
        public static readonly string[] Desen = { "Alev Kanat", "Okyanus", "Altın Kartal", "Neon Fırtına", "Bozkurt" };
        public override int Kat => -8; int hal = -1, kapi = -1, oto = -1, kisi = -2, im, sonM = -1, sonH = -1, sonN; Dugum say, sayac, sim, yazi, kart, nolar, irtB, hizB; TakipDevri devir; float devirT = -99; Dugum devirC; string devirK = "";
        public void DevirGeldi(TakipDevri d) { if (d.Sn <= 0) { devirT = -99; if (d.Durum != "sure") H.Mesaj("Devretme isteği artık geçerli değil", 1.8f); } else { devir = d; devirT = H.Zaman; } Yenile(); }
        bool DevirVar => H.M != null && H.Zaman - devirT < devir.Sn && (H.Ucus || H.M.Faz == "bekle");
        int Hal() => H.MacBitti || H.Revirde ? 0 : D.atlayis.ucakta ? 1 : D.atlayis.dususte ? 2 : D.atlayis.parasutte ? 3 : 0;
        public override Dugum Ciz()
        {
            hal = Hal(); kapi = oto = sonM = sonH = -1; kisi = -2; kart = nolar = devirC = null; var y = Yuzey(); if (DevirVar) y.Ekle(Devir()); devirK = DevirVar ? devir.Gid : "";
            if (hal == 1)
            {
                float ust = Mathf.Max(150, H.Y.Boy * .41f); say = Dugum.Yaz("Uçaktaki oyuncu: 100", 14, Tip.C6, "#fff").Tek().YOrta().Lh(19 / 14f).YGolge("0 1px 3px rgba(0,0,0,.85)").Ic(0, 9).Zemin("linear-gradient(90deg,rgba(8,12,17,.28),rgba(8,12,17,.66) 18%,rgba(8,12,17,.66) 82%,rgba(8,12,17,.28))"); say.sonuk = true;
                sim = Dugum.Sim("atla", 54); sayac = Dugum.Yaz("", 32, Tip.C7, "#fff").Tek().YOrta().Lh(1).Mutlak(23, 0, float.NaN, 0); yazi = Dugum.Yaz("Atla", 15, Tip.C7, "#fff").Tek().Lh(1).YGolge("0 1px 3px rgba(0,0,0,.85)");
                y.Ekle(Dugum.Sutun(say, Dugum.Satir(sim, sayac).Ortala().Kare(78).Kose(39).Zemin("radial-gradient(circle,rgba(24,29,36,.8) 58%,rgba(10,13,18,.72))").Kenar(1.5f, "rgba(255,255,255,.16)").Tikla(() => H.Islem.Atla(), true).Ad("ucAtla"), yazi).Diz(Hiza.Orta).Bosluk(5).En(200).Mutlak(ust, float.NaN, float.NaN, 32 + H.Y.GS)); Kart(y);
            }
            else if (hal >= 2)
            {
                float t = H.Y.Boy * .29f, b = H.Y.Boy * .41f; const string g = "0 1px 3px #000"; Dugum Cz(float x, bool parlak) => new Dugum().Mutlak(t, float.NaN, float.NaN, H.Y.En * x).En(2).Boy(b).Zemin(parlak ? "rgba(255,255,255,.92)" : "rgba(255,255,255,.55)").Golge("0 0 3px rgba(0,0,0,.45)"); Dugum Uc(string s) => Dugum.Yaz(s, 13, Tip.C6, "#fff").Tek().YOrta().Lh(1).YGolge(g).Mutlak(b + 7, float.NaN, float.NaN, -39).En(80);
                var A = Cz(.36f, true).Ekle(new Dugum().Mutlak(0, float.NaN, float.NaN, 0).En(7).Boy(2).Zemin("#fff"), new Dugum().Mutlak(b - 2, float.NaN, float.NaN, 0).En(7).Boy(2).Zemin("#fff"), new Dugum().Mutlak(b * (1 - 88 / 1500f) - 2, float.NaN, float.NaN, -4).En(10).Boy(2).Zemin("#ffc94d"), Uc("İrtifa"), irtB = Dugum.Yaz("", 15, Tip.C7, "#fff").Tek().YSag().Lh(1).YGolge(g).Ic(3, 6).Zemin("rgba(10,15,21,.42)").Mutlak(0, 11)); 
                var Hz = Cz(.655f, false).Ekle(Uc("Hız"), hizB = Dugum.Yaz("", 15, Tip.C7, "#fff").Tek().Lh(1).YGolge(g).Ic(3, 6).Zemin("rgba(10,15,21,.42)").Mutlak(0, float.NaN, float.NaN, 14)); for (int i = 0; i <= 12; i++) Hz.Ekle(new Dugum().Mutlak(b - b * i / 12f - 1.5f, float.NaN, float.NaN, -5).En(12).Boy(1.5f).Zemin("rgba(255,255,255,.9)")); y.Ekle(A, Hz);
                if (hal == 2 && H.Gorunur("bChute")) { float cx = H.Y.En - H.Y.GR - 82, cy = H.Y.Boy - H.Y.GA - 84, s = 1; if (H.Duzen.Ozel("bChute")) H.YerBul("bChute", out cx, out cy, out s, out _); y.Ekle(Dugum.Sutun(Dugum.Sim("parasut", 40, "#ffe3a0"), Dugum.Yaz("Aç", 15, Tip.C7, "#ffe3a0").Tek().Lh(1)).Ortala().Mutlak(cy - 38, float.NaN, float.NaN, cx - 38).Kare(76).Kose(38).Olcek(s).Zemin("rgba(12,15,18,.7)").Kenar(1.5f, "rgba(255,207,87,.85)").Tikla(() => H.Islem.ParasutAc(), true).Ad("bChute")); }
            }
            return y;
        }
        // kartı sunucu en yüksek rütbeli yolcudan seçer: { n: ad, kd: kademe, kp: puan, ul: ülke }
        void Kart(Dugum y)
        {
            var u = H.M != null && H.M.Baslangic != null ? H.M.Baslangic.Giris.UcakKarti : null; if (u != null && Sayi(u, "kd") is int kd && SonCephe.Web.Ag.Kademe.Grup(kd) >= 4) { bool f = kd >= SonCephe.Web.Ag.Kademe.Fatih; int sz = H.Istemci != null ? H.Istemci.Rutbe.SezonNo : 0; string ad = u.TryGetValue("n", out var n) ? n as string : ""; string ul = u.TryGetValue("ul", out var l) ? l as string : ""; const string g = "0 1px 2px rgba(0,0,0,.8)";
                kart = Dugum.Sutun(Dugum.Yaz("SNCH " + (sz > 0 ? "S" + sz + " " : "") + SonCephe.Web.Ag.Kademe.Ad(kd), 12, Tip.C7, "#fff").Tek().Ara(.36f).Lh(16 / 12f).YGolge("0 1px 1px rgba(40,0,0,.8)").Ic(0, 20, 0, 16).EnAz(104).Kendi(Hiza.Bas).Dis(0, 0, 5, 16).Egik(9).Zemin(f ? "linear-gradient(90deg,#4c0508,#8f1015 34%,#c3191f 80%,#a11318)" : "linear-gradient(90deg,#232c38,#3d4c60 60%,#52647c)"),
                    Dugum.Sutun(Dugum.Satir(Oge.Bayrak(ul, 13), Dugum.Yaz(ad, 15, Tip.C6, "#fff").Tek().Lh(22 / 15f).YGolge(g).EnCok(150), Oge.Rozet(kd, 22), Dugum.Satir(Dugum.Sim("yildiz_kp", 15), Dugum.Yaz(Kit.Sayi(Sayi(u, "kp") ?? 0), 15, Tip.C7, "#ffe08a").Tek().Lh(1).YGolge(g)).Diz(Hiza.Orta).Bosluk(4).Dis(0, 0, 0, 5)).Diz(Hiza.Orta).Bosluk(6), Dugum.Yaz(D.atlayis.ucakDeseni == SonCephe.Web.Surus.UcusHesap.Askeri ? "Askerî Nakliye Uçağı" : Desen[Mathf.Clamp(D.atlayis.ucakDeseni, 0, 4)] + " Uçak Kaplaması", 13, Tip.C6, "#f1f4f7").Tek().Lh(15 / 13f).YGolge(g).Dis(2, 0, 0, 0)).Ic(4, 10, 5, 9).Kendi(Hiza.Bas).Zemin("linear-gradient(90deg,rgba(9,14,20,.74),rgba(9,14,20,.55))")).Mutlak(0, float.NaN, float.NaN, 0); kart.sonuk = true; y.Ekle(kart); }
            sonN = 0; if (H.M != null) { var s = Dugum.Satir().Bosluk(7); var N = new List<int>(); foreach (var q in H.M.Uyeler) { bool ucta = q.No == H.M.Ben || Ucakta(q); if (ucta) N.Add(q.TakimNo); } N.Sort(); foreach (int no in N) { s.Ekle(Dugum.Yaz(Sayilar.Al(no), 14, Tip.C7, "#14120a").Tek().YOrta().Lh(20 / 14f).Kare(20).Kose(10).Duz(HaritaCizimi.TakimRengi(no)).Golge("0 1px 3px rgba(0,0,0,.55)")); sonN++; } nolar = s.Mutlak(0, float.NaN, float.NaN, 0); nolar.sonuk = true; if (sonN > 0) y.Ekle(nolar); else nolar = null; } im = Imza();
        }
        bool Ucakta(MacUyesi u) { if (!u.Sag) return false; var k = H.M.AnlikKisi(u.No); return k == null || k.Yer == MacYeri.Ucak; }
        int Imza() { int h = 0; if (H.M != null) foreach (var q in H.M.Uyeler) if (q.No == H.M.Ben || Ucakta(q)) h |= 1 << q.TakimNo; return h; }
        static int? Sayi(Dictionary<string, object> d, string k) => d.TryGetValue(k, out var v) ? v is double x ? (int)x : v is int i ? i : v is long q ? (int)q : (int?)null : null;
        Dugum Devir()
        {
            string gid = devir.Gid; string ad = "Takım arkadaşın"; foreach (var u in H.M.Uyeler) if (u.Gid == gid) ad = u.Ad; void Y_(bool k) { devirT = -99; H.M.Takip.DevirYanitla(k); Yenile(); } Dugum Bt(string t, bool e) => Dugum.Yaz(t, 16, Tip.C7, e ? "#15181c" : "#fff").Tek().YOrta().Lh(36 / 16f).Esne().Kose(4).Zemin(e ? "#e2b23c" : "rgba(255,255,255,.13)").Tikla(() => Y_(e)).Ad(e ? "dvrE" : "dvrH");
            return Dugum.Sutun(Dugum.Yaz(16, Tip.C6, "#fff", Dugum.P(ad, "#ffd777", 16, Tip.C7), Dugum.P(" takip liderliğini sana devretmek istiyor", "#fff", 16, Tip.C6)).YOrta().Lh(19 / 16f), Dugum.Satir(Bt("Reddet", false), Bt("Kabul et", true)).Bosluk(8).Dis(6, 0, 0, 0), new Dugum().Mutlak(float.NaN, 0, 0, 0).Boy(3).Zemin("rgba(255,255,255,.12)").Ekle(devirC = new Dugum().Mutlak(0, float.NaN, 0, 0).En(292).Zemin("#e2b23c"))).En(292).Ic(7, 10, 10, 10).Kose(5).Kirp().Zemin("rgba(12,15,18,.92)").Mutlak(122 + H.Y.GU, float.NaN, float.NaN, H.Y.En / 2 - 146);
        }
        public override void Kare(float dt)
        {
            if (dt > 0 && (hal != Hal() || (DevirVar ? devir.Gid : "") != devirK || hal == 1 && im != Imza())) { Yenile(); return; } if (devirC != null) devirC.EnKoy(292 * Mathf.Clamp01(1 - (H.Zaman - devirT) / devir.Sn)); var a = D.atlayis;
            if (hal == 1)
            {
                int k = Mathf.CeilToInt(a.kapiSn), o = Mathf.CeilToInt(a.otoSn); if (o > 10) o = 0; if (k != kapi) { kapi = k; sayac.YaziKoy(k > 0 ? Sayilar.Al(k) : ""); sim.solma = k > 0 ? .22f : 1; sim.Tasi(); } if (o != oto) { oto = o; yazi.YaziKoy(o > 0 ? "Atla · " + Sayilar.Al(o) : "Atla"); } if (a.ucaktakiler != kisi) { kisi = a.ucaktakiler; say.Gorun(kisi >= 0); if (kisi >= 0) say.YaziKoy("Uçaktaki Oyuncu: " + kisi); }
                if (kart != null) { bool v = a.ucakKarti && H.Ekrana(a.kartYeri, out float ex, out float ey); kart.Gorun(v); if (v) { H.Ekrana(a.kartYeri, out ex, out ey); float kx = Mathf.Max(230, Mathf.Min(H.Y.En - 14 - kart.w, ex + 12)), ky = Mathf.Max(kx + kart.w > H.Y.En - 160 ? 146 : 64, Mathf.Min(H.Y.Boy - 110, ey - 8)); kart.YerKoy(kx, ky); } }
                if (nolar != null) { bool v = a.ucakKarti && H.Ekrana(a.numaraYeri, out _, out _); nolar.Gorun(v); if (v) { H.Ekrana(a.numaraYeri, out float nx, out float ny); nolar.YerKoy(nx - 30 - nolar.w / 2, ny); } }
            }
            else if (hal >= 2 && irtB != null)
            {
                float t = H.Y.Boy * .41f; int m = Mathf.RoundToInt(a.irtifa), h = Mathf.RoundToInt(a.hizKmS); if (m != sonM) { sonM = m; irtB.YaziKoy(Sayilar.Metre(m)); irtB.YerKoy(irtB.x, t * (1 - Mathf.Clamp01(a.irtifa / (a.enCokIrtifa > 0 ? a.enCokIrtifa : 1500))) - 10.5f); } if (h != sonH) { sonH = h; hizB.YaziKoy(h + " km/sa"); hizB.YerKoy(hizB.x, t * (1 - Mathf.Clamp01(a.hizKmS / 260)) - 10.5f); }
            }
        }
    }
}
