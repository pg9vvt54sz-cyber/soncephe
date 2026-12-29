using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Karakter seçimi (web/sayfalar.js karakter): Can ve Elif herkese açıktır, kişisel karakteri yalnız sahibi görür.</summary>
    public sealed class KarakterEkrani : Sayfa
    {
        public override Konu Konular => Konu.Hesap; IVitrinSahne V => O.Uygulama.Vitrin;
        public override void Acildi() { if (V != null) V.Bakis("char", false); }
        public override void Kapandi() { if (V == null) return; var e = Y.Bul<EnvanterEkrani>(); if (e != null && e != (Ekran)this) e.Dondu(); else V.Bakis(null, false); }
        public override Dugum Ciz()
        {
            var L = new List<Esya>(); foreach (var e in EsyaKatalogu.Bolum("c:")) if (O.Dolap.Acik(e)) L.Add(e); float en = Y.En * .46f; int kol = 3, sat = (L.Count + kol - 1) / kol; var g = new Dugum().Izgara(kol).Bosluk(8).Kaydir("kar").Esne().BoyAz(0); float gb = Y.Boy - 98 - Y.GU - Y.GA, kb = Math.Max(146, sat < 1 ? gb : (gb - 8 * (sat - 1)) / sat);
            foreach (var e in L)
            {
                var x = e; bool s = A.Profil.Karakter == e.Id; g.Ekle(new Dugum().Boy(kb).Kirp().Kose(4).Zemin("linear-gradient(rgba(58,64,72,.75),rgba(18,20,24,.92))").Kenar(s ? 2 : 1, s ? "#e8b23a" : "rgba(255,255,255,.14)").Ekle(Dugum.Res("Arayuz/Esya/kar_" + e.Bolum, Sigdir.Icer).ResimYer(.5f, 1).Mutlak(0, 0, 40, 0),
                    Dugum.Sutun(Dugum.Yaz(e.Ad, 18, Tip.O7).Lh(1.1f), Dugum.Yaz(e.Harf, 11, Tip.B5, "rgba(238,240,242,.7)").Lh(1.2f).Tek()).Mutlak(float.NaN, 8, 6, 10), Dugum.Satir(s ? Dugum.Sim("onay", 11, "#1b1305") : null, Dugum.Yaz(s ? "SEÇİLİ" : "SEÇ", 11, Tip.O7, s ? "#1b1305" : "#fff").Lh(1.2f).Tek()).Diz(Hiza.Orta).Bosluk(3).Ic(3, 7).Zemin(s ? "#ffd36b" : "rgba(0,0,0,.5)").Mutlak(8, 8)).Tikla(() => { O.Dolap.KarakterSec(x.Id); O.Duyur(Konu.Hesap); }).Ad("kar:" + e.Id));
            }
            var bas = Kabuk(Baslik("KARAKTER"), null, Dugum.Satir(new Dugum().Esne().Ekle(V == null ? Dugum.Res("Arayuz/Esya/kar_" + Bolum(), Sigdir.Icer).Dolu() : new Dugum().Dolu().Cek(c => V.Cevir(c.dx))), Dugum.Sutun(g, Dugum.Yaz("Karakterini parmağınla çevir, iki parmakla ya da + / − ile yakınlaştır. Seçim lobiye hemen yansır.", 11, Tip.B5, "rgba(238,240,242,.65)").Lh(1.35f).Dis(6, 0, 0, 0)).En(en)).Diz(Hiza.Esnet).Esne().BoyAz(0).Ic(8, 0), V == null ? Zemin : "linear-gradient(90deg,transparent 40%,rgba(12,15,18,.72) 60%)");
            if (V != null) { Dugum B(string s, Action f) => Dugum.Yaz(s, 20, Tip.O7, "#fff").Lh(1).Tek().YOrta().Kare(38).Kose(19).Zemin("rgba(20,26,30,.7)").Kenar(1, "rgba(255,255,255,.4)").Tikla(f); bas.Ekle(Dugum.Sutun(B("+", () => V.Yakin(1.18f)), B("-", () => V.Yakin(1 / 1.18f)), B("⟲", () => V.Yakin(0))).Bosluk(6).Mutlak(float.NaN, float.NaN, 20 + Y.GA, 14 + Y.GS)); } return bas;
        }
        string Bolum() { var e = EsyaKatalogu.Bul("c:" + A.Profil.Karakter); return e != null ? e.Bolum : "asker"; }
    }
}
