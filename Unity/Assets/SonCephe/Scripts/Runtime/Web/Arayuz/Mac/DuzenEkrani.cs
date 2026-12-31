using System;
using System.Collections.Generic;
using SonCephe.Web.Hareket;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    public sealed partial class MacHud
    {
        /// <summary>Düzenleyici açılırken ve kapanırken (kaydet?) dokunuşun sahibine haber verilir; boşsa düzen doğrudan değiştirilir.</summary>
        public Action DuzenBasla; public Action<bool> DuzenBitti; /// <summary>Düzenleyicide yaya ↔ araç düğmeleri değişti.</summary>
        public Action<bool> DuzenArac;
    }

    /// <summary>Düğme düzenleyicisi (web/game.js #hudEd): ögeye dokun ve sürükle, boy, saydamlık, gizle, sıfırla, yedek, paylaşım kodu. Sürükleme ve iki parmakla boy DokunmatikGiris'tedir.</summary>
    public sealed class DuzenEkrani : HudEkrani
    {
        public override int Kat => 9; public override bool Kaplar => false; float px = float.NaN, py, tx, ty; bool kod, geri; string kodYazi = "", secim = ""; double sonS = -1, sonA = -1; Dugum panel, sy, ay; int sonBoyut = -1; HudDuzeni Z => arac ? H.AracDuzeni : H.Duzen; /// <summary>Araç düğmeleri düzenleniyor.</summary>
        public bool arac; float W => H.Y.En; float He => H.Y.Boy;

        public override void Acildi() { H.Duzenleniyor = true; if (H.DuzenBasla != null) H.DuzenBasla(); if (H.Duzen.taslak == null) H.Duzen.Ac(); if (H.AracDuzeni.taslak == null) H.AracDuzeni.Ac(); AracSec(arac); }
        void AracSec(bool a) { arac = H.AracDuzenleniyor = a; if (H.DuzenArac != null) H.DuzenArac(a); geri = kod = false; H.HepsiniYenile(); }
        public override void Kapandi() { if (!H.Duzenleniyor) return; Kapat_(false); }
        public override void Geri() => H.Y.Onayla("Değişiklikler kaydedilmeden çıkılsın mı?", "ÇIK", () => { Kapat_(false); Kapat(); return System.Threading.Tasks.Task.CompletedTask; });
        void Kapat_(bool kaydet) { H.Duzenleniyor = H.AracDuzenleniyor = false; if (H.DuzenBitti != null) H.DuzenBitti(kaydet); else if (kaydet) { H.Duzen.Kaydet(); H.AracDuzeni.Kaydet(); } else { H.Duzen.Vazgec(); H.AracDuzeni.Vazgec(); } if (kaydet && H.AyarKaydet != null) H.AyarKaydet(); H.HepsiniYenile(); }

        static string Ad_(string id) { var o = HudDuzeni.Oge(id); return o != null ? o.ad : id; }
        bool Durum(out double s, out double a, out bool gizli) { s = 1; a = 1; gizli = false; if (Z.secili == null) return false; gizli = !Z.YerBul(Z.secili, W, He, out _, out _, out s, out a); return true; }
        Dugum Dg(string t, Action a, bool altin = false) => Dugum.Yaz(t, 11, Tip.C7, altin ? "#1b1305" : "#eef0f2").Tek().YOrta().Ara(.2f).Lh(23 / 11f).Ic(0, 7).Kose(4).Kenar(1, altin ? "#ffe39b" : "rgba(232,178,58,.35)").Zemin(altin ? Tema.AltinZemin : "rgba(255,255,255,.07)").Tikla(a);
        void Yaz(double s, double a, bool boy) { if (Z.secili == null) { H.Mesaj("Önce bir butona dokun", 1.5f); return; } if (boy) Z.Boy(Z.secili, s, W, He); else Z.Saydam(Z.secili, a, W, He); geri = false; }
        Dugum Satir(string ad, double v, double az, double cok, Action<double> koy, ref Dugum yuzde)
        {
            Dugum K(string t, double d) => Dugum.Yaz(t, 15, Tip.C7, "#fff").Tek().YOrta().Lh(22 / 15f).En(24).Kose(4).Zemin("rgba(255,255,255,.1)").Tikla(() => { koy(Math.Max(az, Math.Min(cok, Math.Round((v + d) * 20) / 20))); Yenile(); });
            return Dugum.Satir(Dugum.Yaz(ad, 11, Tip.C6, "#cfd4d8").Tek().En(56), K("−", -.05), Kit.Surgu((float)((v - az) / (cok - az)), t => koy(Math.Round((az + t * (cok - az)) * 20) / 20), t => { koy(Math.Round((az + t * (cok - az)) * 20) / 20); Yenile(); }).Esne().EnAz(0), K("+", .05), yuzde = Dugum.Yaz(Yuzde(v), 11, Tip.C7, "#ffd36b").Tek().YSag().En(32)).Diz(Hiza.Orta).Bosluk(4).Boy(26).Saydam(Z.secili == null ? .45f : 1);
        }
        static string Yuzde(double v) => Math.Round(v * 100) + "%";

        public override Dugum Ciz()
        {
            secim = Z.secili; bool var = Durum(out double s, out double a, out bool gizli); sonS = s; sonA = a; bool kalan = var && HudDuzeni.Kalanlar.Contains(Z.secili); if (float.IsNaN(px)) { px = (W - 262) / 2; py = 6 + H.Y.GU; } sy = ay = null; var y = Yuzey();
            panel = Dugum.Sutun(
                Dugum.Satir(Dugum.Yaz("⠿", 16, Tip.C7, "#ffd36b").Tek().YOrta().Lh(25 / 16f).En(30).Cek(c => { if (c.basladi) { tx = px; ty = py; } px = Mathf.Clamp(tx + c.dx, 4, W - 266); py = Mathf.Clamp(ty + c.dy, 4, He - 60); if (panel != null) panel.YerKoy(px, py); if (c.bitti) Yenile(); }).Ad("edTut"), Dugum.Bos(), Dg(geri ? "GERİ AL" : "SIFIRLA", Sifirla).Ad("edReset"), Dg("KAYDET", Kaydet, true).Ad("edSave")).Diz(Hiza.Orta).Bosluk(5),
                Dugum.Satir(Dg("YAYA BUTONLARI", () => { if (arac) AracSec(false); }, !arac).Buyu(1).Ad("edYaya"), Dg("ARAÇ BUTONLARI", () => { if (!arac) AracSec(true); }, arac).Buyu(1).Ad("edArac")).Bosluk(4).Dis(4, 0, 0, 0),
                Dugum.Satir(Dugum.Yaz(var ? Ad_(Z.secili) : "Bir butona dokun", 13, Tip.C7, "#fff").Tek().Esne().EnAz(0), var && !kalan ? Dg(gizli ? "GÖSTER" : "GİZLE", () => { Z.Gizle(Z.secili, W, He); geri = false; Yenile(); }).Ad("edGiz") : null).Diz(Hiza.Orta).Bosluk(5).BoyAz(25).Dis(4, 0, 0, 0),
                Satir("Boyut", s, .5, 2, v => Yaz(v, 0, true), ref sy), Satir("Saydamlık", a, .15, 1, v => Yaz(0, v, false), ref ay),
                Dugum.Satir(Dg("YEDEKTEN YÜKLE", Yedek).Buyu(1).Ad("edYed"), arac ? null : Dg("KODU KOPYALA", () => { H.Y.Cihaz.PanoYaz(Z.Kod()); H.Mesaj("Kod kopyalandı", 2); }).Buyu(1).Ad("edKop"), arac ? null : Dg("KOD YÜKLE", () => { kod = !kod; Yenile(); }).Buyu(1).Ad("edKodB")).Bosluk(4).Dis(4, 0, 0, 0),
                kod ? Dugum.Satir(Kit.Alan("edKodI", kodYazi, "Kodu buraya yapıştır", v => kodYazi = v, 1200, GirisTuru.Yazi, v => { kodYazi = v; KodYukle(); }).Boy(30).Esne().EnAz(0), Dg("TAMAM", KodYukle, true).Ad("edKodT")).Diz(Hiza.Orta).Bosluk(4).Dis(4, 0, 0, 0) : null
            ).En(262).Ic(4, 6).Kose(6).Kenar(1, "rgba(232,178,58,.45)").Zemin("rgba(18,21,25,.94)").Golge("0 4px 16px rgba(0,0,0,.5)").Mutlak(py, float.NaN, float.NaN, px).Tikla(() => { }, true).Ad("hudEd"); return y.Ekle(panel);
        }
        void Kaydet()
        {
            bool bos = Z.taslak == null || Z.taslak.Count == 0; void Bitir() { Kapat_(true); Kapat(); H.Mesaj(bos ? "Butonlar sıfırlandı. Eski düzenin yedekte" : "Buton düzeni kaydedildi ve yedeklendi", 2.5f); }
            if (!bos || Z.kullanilan == null || Z.kullanilan.Count == 0) { Bitir(); return; } H.Y.Onayla("Butonların yeri sıfırlansın mı?", "Sıfırla", () => { Bitir(); return System.Threading.Tasks.Task.CompletedTask; }, "İptal edersen SIFIRLA yerine çıkan GERİ AL ile eski düzenin geri gelir.");
        }
        void Sifirla()
        {
            if (geri) { Z.SifirlaYaDaGeriAl(); geri = false; H.Mesaj("Eski düzenin geri geldi", 2); Yenile(); return; }
            Z.SifirlaYaDaGeriAl(); geri = true; Yenile();
        }
        void Yedek() { bool v = Z.YedekYukle(); H.Mesaj(v ? "Yedekteki düzen geldi. Kalması için KAYDET" : "Yedekte başka düzen yok", 2.5f); geri = false; Yenile(); }
        void KodYukle()
        {
            string k = (kodYazi ?? "").Trim(); if (k.Length == 0) { H.Mesaj("Önce kodu yapıştır", 2); return; } if (k.StartsWith("SCH1.", StringComparison.Ordinal)) { H.Mesaj("Bu bir hassasiyet kodu: Hassasiyet bölümüne yapıştır", 3); return; }
            if (!Z.KodYukle(k)) { H.Mesaj("Kod geçersiz ya da eksik kopyalanmış", 2.5f); return; } kod = false; kodYazi = ""; geri = false; H.Mesaj("Kod yüklendi. Kalması için KAYDET", 2.5f); Yenile();
        }
        public override void Kare(float dt)
        {
            if (dt <= 0) return; if (Z.secili != secim) { Yenile(); return; } if (!Durum(out double s, out double a, out _)) return; if (s != sonS && sy != null) { sonS = s; sy.YaziKoy(Yuzde(s)); } if (a != sonA && ay != null) { sonA = a; ay.YaziKoy(Yuzde(a)); }
        }
    }
}
