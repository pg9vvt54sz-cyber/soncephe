using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>RP günlük görevleri: dar ve uzun, hep açık panel. Çantanın ve büyük haritanın solunda durur; açık kaldıkça güncellenir.</summary>
    public sealed class GorevPaneli
    {
        public const float En = 134; readonly MacHud H; readonly string ad; Rp rp; bool degisti, isler; float sure;
        public GorevPaneli(MacHud h, string kaydirma) { H = h; ad = kaydirma; }
        public void Ac() { if (H.Istemci == null || H.Arena) return; rp = H.Istemci.Rp; if (rp == null) return; rp.Degisti += Degisti; Tazele(); }
        public void Kapat() { if (rp == null) return; rp.Degisti -= Degisti; rp = null; }
        void Degisti() { degisti = true; }
        /// <summary>Panel yeniden çizilecekse true.</summary>
        public bool Kare(float dt) { if (rp == null) return false; if ((sure -= dt) <= 0f) Tazele(); if (!degisti) return false; degisti = false; return true; }
        async void Tazele() { sure = 20f; var r = rp; if (r == null || isler) return; try { await r.Yenile(); } catch (Exception) { } }
        async void Al(string k) { var r = rp; if (r == null || isler) return; isler = true; try { int n = await r.GorevAl(k); if (n > 0) H.Y.Uyari("+" + n + " RP"); } catch (Exception e) { H.Y.Uyari(e.Message); } isler = false; degisti = true; }

        /// <summary>sag: panelin sağ kenarının x'i. Görev yoksa ya da yer yetmezse null.</summary>
        public Dugum Ciz(float sag, float ust, float boy)
        {
            if (rp == null || rp.Durum != RpDurumu.Acik || rp.Gunluk.Length == 0 || sag - En < H.Y.GU) return null; var L = new List<RpGorev>(rp.Gunluk); int S(RpGorev g) => g.Durum == 1 ? 0 : g.Durum == 0 ? 1 : 2; L.Sort((a, b) => S(a) != S(b) ? S(a) - S(b) : Array.IndexOf(rp.Gunluk, a) - Array.IndexOf(rp.Gunluk, b)); int bit = 0, al = 0; foreach (var g in L) { if (g.Durum > 0) bit++; if (g.Durum == 1) al++; }
            var bas = Dugum.Satir(Dugum.Satir(Dugum.Yaz("RP", 10, Tip.C7, "#1b1305").Tek().Lh(1)).Ortala().En(19).Boy(15).Kucul(0).Kose(2).Zemin("linear-gradient(#ffd45e,#f0a92a)"), Dugum.Yaz("Günlük görev", 12, Tip.C7, "#fff").Tek().Lh(1).Esne().EnAz(0), Dugum.Yaz(bit + "/" + L.Count, 12, Tip.C7, al > 0 ? "#ffd45e" : "#dfe4e8").Tek().Lh(1).Kucul(0)).Diz(Hiza.Orta).Bosluk(4).Ic(0, 6).Boy(26).Kucul(0).Zemin("rgba(18,22,26,.92)").KenarA(2, "#f0b232");
            var li = Dugum.Sutun().Esne().BoyAz(0).Kaydir(ad).Zemin("rgba(18,22,26,.76)");
            foreach (var g in L)
            {
                string k = g.Anahtar; double y(double v) => g.Sure ? Math.Floor(v / 60) : v; bool hazir = g.Durum == 1, son = g.Durum == 2; float o = son || hazir ? 1 : g.Hedef > 0 ? (float)Math.Min(1, g.Deger / g.Hedef) : 0;
                li.Ekle(Dugum.Sutun(Dugum.Yaz(string.IsNullOrEmpty(g.Aciklama) ? g.Ad : g.Aciklama, 11.5f, Tip.C6, son ? "#9aa3ab" : "#fff").Satirlar(3).Lh(1.08f), Kit.Cubuk(o, 4, hazir ? "#ffc83d" : son ? "#5f6a72" : "#5fc9ff", "rgba(255,255,255,.16)"),
                    Dugum.Satir(Dugum.Yaz(Sayilar.Al((int)y(Math.Min(g.Deger, g.Hedef))) + "/" + Sayilar.Al((int)y(g.Hedef)) + (g.Sure ? " dk" : ""), 11, Tip.C7, "#dfe4e8").Tek().Lh(1).Esne(), hazir ? Dugum.Yaz("AL +" + g.Puan, 12, Tip.C7, "#1b1305").Tek().Lh(1).YOrta().Ic(6, 9).Kose(2).Zemin("#f1b62c").Kucul(0).Tikla(() => Al(k)).Ad("fmRpAl:" + k) : Dugum.Yaz(son ? "ALINDI" : "+" + g.Puan + " RP", 11, Tip.C7, son ? "#8ad48c" : "#ffd45e").Tek().Lh(1).Kucul(0)).Diz(Hiza.Orta).Bosluk(4)).Bosluk(4).Ic(7, 7).Kucul(0).KenarA(1, "rgba(255,255,255,.1)"));
            }
            return Dugum.Sutun(bas, li).Mutlak(ust, float.NaN, float.NaN, sag - En).En(En).Boy(boy).Tikla(() => { }, true).Ad("fmRpP");
        }
    }
}
