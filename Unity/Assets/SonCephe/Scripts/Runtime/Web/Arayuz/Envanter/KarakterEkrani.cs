using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Karakter ve envanter sayfalarının ortak sol yanı: hangarda duran karakter, seçilen araç, ayak altındaki dönüş okları ve yuvarlak düğmeler. 3B sahne yoksa yerlerine resimleri konur.</summary>
    public abstract class VitrinEkrani : TasarimEkrani
    {
        protected IVitrinSahne V => O.Vitrin;
        /// <summary>Arka plan, karakter ve araç; sag: panonun sol kenarı (parmakla çevirme alanı oraya kadardır). resim: 3B sahne yokken karakterin yerine çizilen.</summary>
        protected Dugum Zemin_(float sag, Dugum resim, bool oklar = true, bool arac = true)
        {
            var k = new Dugum().Dolu(); float cx = olcu.SayfaX, ayak = olcu.SayfaAyak, by = ayak - olcu.SayfaBas;
            if (V == null) k.Ekle(Arka("Arayuz/Lobi/tas_hangar"), !arac ? null : EsyaResim.Hak("a." + O.LobiArac, olcu.SayfaAracEn, olcu.SayfaAracBoy * 1.25f).En(olcu.SayfaAracEn).Boy(olcu.SayfaAracBoy * 1.25f).Mutlak(olcu.SayfaAracY - olcu.SayfaAracBoy * 1.2f, float.NaN, float.NaN, olcu.SayfaAracX - olcu.SayfaAracEn / 2),
                resim == null ? null : resim.En(by * .78f).Boy(by).Mutlak(olcu.SayfaBas, float.NaN, float.NaN, cx - by * .39f));
            if (oklar) k.Ekle(Dugum.Res("Arayuz/Lobi/tas_don", Sigdir.Doldur).En(400 * u).Boy(90 * u).Mutlak(ayak - 61 * u, float.NaN, float.NaN, cx - 200 * u)); return k.Ekle(new Dugum().Mutlak(Ust * u, float.NaN, 0, 0).En(sag * u).Cek(c => { if (V != null) V.Cevir(c.dx); }));
        }
        /// <summary>Karakterin solundaki yuvarlak düğme; y: düğmenin ortası (tasarım px, alttan hizalı).</summary>
        protected Dugum Yuvarlak(string sim, float y, float r, Action a, string ad, bool on = false)
        {
            float d = Math.Max(33, 2 * r * u), o = Y.Boy - (853 - y) * u; return Dugum.Satir(Dugum.Sim(sim, d * .54f, on ? "#1a1206" : Krem)).Ortala().Kare(d).Kose(d / 2).Zemin(on ? SariZemin : "rgba(10,14,18,.78)").Kenar(Math.Max(1.2f, 2.2f * u), on ? "#ffe0a0" : "#d8b47c").Mutlak(o - d / 2, float.NaN, float.NaN, Math.Max(4, (X0 - 20) * u - d / 2)).Tikla(a).Ad(ad);
        }
    }

    /// <summary>Karakter seçimi (web/sayfalar.js karakter): Can ve Elif herkese açıktır, kişisel karakteri yalnız sahibi görür.</summary>
    public sealed class KarakterEkrani : VitrinEkrani
    {
        static readonly HashSet<string> Resimli = new HashSet<string> { "asker", "elif", "ali", "askim", "ahu", "aysun", "kumru" };
        public override Konu Konular => Konu.Hesap;
        public override void Acildi() { if (V != null) V.Bakis("char", false); }
        public override void Kapandi() { if (V == null) return; var e = Y.Bul<EnvanterEkrani>(); if (e != null && e != (Ekran)this) e.Dondu(); else V.Bakis(null, false); }
        public override Dugum Ciz()
        {
            Olc(); var L = new List<Esya>(); foreach (var e in EsyaKatalogu.Bolum("c:")) if (O.Dolap.Acik(e)) L.Add(e); string secili = ""; foreach (var e in L) if (e.Id == A.Profil.Karakter) secili = e.Bolum;
            float sol = X1 - 922, en = X1 + 4 - sol, kb = Math.Min(594, Alt - 97 - 114), ust = Math.Max(114, H - 853 + 114) > 114 ? (H - 96 - kb + Ust - 30) / 2 : 114, ken = 296, ara = 15, top = L.Count * ken + (L.Count - 1) * ara;
            var g = Dugum.Satir().Bosluk(ara * u).Diz(Hiza.Esnet); foreach (var e in L) g.Ekle(Kart(e, e.Bolum == secili, ken, kb)); g.Ic(8 * u, 8 * u);
            var alan = new Dugum().Ekle(g.Mutlak(0, float.NaN, 0, 0)); if (top <= en + 1) g.Mutlak(0, float.NaN, 0, (en - top) / 2 * u); else { g.Mutlak(0, 0, 0, 0).Kaydir("kar", 2); }
            return new Dugum().Dolu().Ekle(Zemin_(sol - 14, secili.Length > 0 ? Dugum.Res("Arayuz/Esya/kar_" + secili, Sigdir.Icer).ResimYer(.5f, 1) : null), UstSerit("Karakter"), V == null ? null : Yuvarlak("tas_arti", 528, 38, () => V.Yakin(1.18f), "arti"), V == null ? null : Yuvarlak("tas_eksi", 613, 38, () => V.Yakin(1 / 1.18f), "eksi"), V == null ? null : Yuvarlak("tas_sifir", 700, 38, () => V.Yakin(0), "sifir"),
                Koy(alan, sol - 8, ust - 8, en + 16, kb + 16), Koy(Dugum.Satir(Dugum.Sim("tas_kaydir", 78 * u, Krem), Dugum.Sutun(T("Çevirmek için sürükle. Yakınlaştırmak için iki parmağını veya + / − tuşlarını kullan.", 26.5f, Krem, Tip.C6), T("Seçimin lobiye hemen yansır.", 26.5f, Krem, Tip.C6)).Bosluk(4 * u).Esne().EnAz(0)).Diz(Hiza.Orta).Bosluk(16 * u), sol - 14, ust + kb + 24, en + 22, 78));
        }
        Dugum Kart(Esya e, bool s, float w, float h)
        {
            var d = new Dugum().En(w * u).Boy(h * u).Kucul(0).Ekle(Dugum.Res("Arayuz/Lobi/tas_kar_" + (Resimli.Contains(e.Bolum) ? e.Bolum : "bos"), Sigdir.Kapla).Dolu().Cokgen(Kesik(22 * u)), Resimli.Contains(e.Bolum) ? null : Dugum.Res("Arayuz/Esya/kar_" + e.Bolum, Sigdir.Icer).ResimYer(.5f, 1).Mutlak(60 * u, 6 * u, 150 * u, 6 * u),
                new Dugum().Dolu().Kenar(Math.Max(s ? 2 : 1.2f, (s ? 5.5f : 2.4f) * u), s ? "#ff9a2a" : "#d9bf8c").Golge(s ? "0 0 12px rgba(255,120,20,.85)" : "").Cokgen(Kesik(22 * u)), s ? new Dugum().Dolu().Dis(2.2f * u).Kenar(Math.Max(.8f, 1.6f * u), "#ffe2a8").Cokgen(Kesik(21 * u)) : null,
                Dugum.Sutun(Dugum.Yaz(e.Ad, 47 * u, Tip.C7, Krem).Lh(1.0f).Satirlar(2).YGolge(G2), Dugum.Yaz(e.Harf, 29 * u, Tip.C6, Krem).Lh(1.12f).Satirlar(2).YGolge(G2)).Bosluk(8 * u).Mutlak(float.NaN, 16 * u, 24 * u, 32 * u),
                s ? Dugum.Satir(Dugum.Sim("onay", 30 * u, "#fff"), T("SEÇİLİ", 29, "#fff").Italik().Lh(1)).Ortala().Bosluk(8 * u).En(132 * u).Boy(43 * u).Zemin("linear-gradient(#ff5a22,#d92c08)").Kenar(Math.Max(1, 2 * u), "#ffb070").Cokgen((a, b) => new[] { a * .03f, 0, a, 0, a, b, 0, b }).Mutlak(18 * u, 19 * u)
                  : Dugum.Satir(T("SEÇ", 27).Lh(1)).Ortala().En(88 * u).Boy(43 * u).Zemin("rgba(8,16,20,.8)").Kenar(Math.Max(1, 2 * u), "#d9bf8c").Cokgen(Kesik(7 * u)).Mutlak(18 * u, 18 * u));
            return d.Tikla(() => { O.Dolap.KarakterSec(e.Id); O.Duyur(Konu.Hesap); }).Ad("kar:" + e.Id);
        }
    }
}
