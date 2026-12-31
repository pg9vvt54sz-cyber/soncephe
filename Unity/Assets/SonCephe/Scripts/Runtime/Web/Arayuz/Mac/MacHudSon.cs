using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Maç arayüzünün son bölümü: izleme, sonuç, zafer töreni ve lobiye dönüş (mac.js son, endMatch; zafer55.js; sonuc57.js R).</summary>
    public sealed partial class MacHud
    {
        /// <summary>Tören başlasın (bayrak, selam, kamera): sahne kolu dinler. Tören bitince <see cref="TorenBitti"/> çağrılır; dinleyen yoksa tören atlanır.</summary>
        public event Action ZaferToreni;
        /// <summary>Törenin en uzun süresi (zafer55.js BIT).</summary>
        public const float TorenSn = 12.6f;
        /// <summary>Kişisel sonuç; maç sürerken elenmişsem de dolar.</summary>
        public MacSonucu Sonuc { get; private set; } public TakimSonucu[] TakimSonuclari { get; private set; } = Array.Empty<TakimSonucu>(); public ArenaSatiri[] SonTablo { get; private set; } = Array.Empty<ArenaSatiri>();
        /// <summary>Başkasının maçını baştan seyrediyorum.</summary>
        public bool Seyirci => M != null && M.Baslangic != null && !string.IsNullOrEmpty(M.Baslangic.Izlenen);
        /// <summary>İzlenen gerçek oyuncu bildirilebilir mi (arkadaşının maçını seyreden bildiremez).</summary>
        public bool Bildirilebilir(int no) { var k = M != null && !Seyirci ? M.Kisi(no) : null; return k != null && !k.Bilgisayar && k.Gid.Length > 0; }
        float sonT = -1, torenT = -1, bekT = -1; bool iste; SonucEkrani sayfa; ZaferEkrani zafer;

        void SonBagla() { Sonuc = null; TakimSonuclari = Array.Empty<TakimSonucu>(); SonTablo = Array.Empty<ArenaSatiri>(); sonT = torenT = bekT = -1; iste = false; sayfa = null; zafer = null; if (M == null) return; M.SonucGeldi += SonucAl; M.TakimSonucuGeldi += TakimSonucuAl; M.IzlemeSonu += IzlemeBitti; M.IzlemeDegisti += IzlenenDegisti; M.Kapandi += MacKapandi; M.ArenaTablosu += TabloAl; if (Istemci != null) Istemci.Izleme.Degisti += KisiDegisti; }
        void SonCoz() { if (M == null) return; M.SonucGeldi -= SonucAl; M.TakimSonucuGeldi -= TakimSonucuAl; M.IzlemeSonu -= IzlemeBitti; M.IzlemeDegisti -= IzlenenDegisti; M.Kapandi -= MacKapandi; M.ArenaTablosu -= TabloAl; if (Istemci != null) Istemci.Izleme.Degisti -= KisiDegisti; }

        void SonucAl(MacSonucu s) { Sonuc = s; if (iste || s.Ayrildi) { sonT = Zaman + .2f; return; } sonT = Zaman + (s.Arena ? s.Ayrildi ? 0 : 1.2f : s.Kazandi ? 1.5f : Izle ? .9f : 3.2f); if (Arena) M.ArenaTablosuIste(); }
        void TakimSonucuAl(TakimSonucu[] L) { TakimSonuclari = L ?? Array.Empty<TakimSonucu>(); if (sayfa != null && sayfa.Acik) sayfa.Yenile(); } void TabloAl(ArenaSatiri[] L) => SonTablo = L;
        void KisiDegisti(int no) { IzlenenKisi = no; var u = M != null ? M.Uye(no) : null; int l = u != null ? u.Oldurme : 0; if (u == null && M != null && M.Izlenen != null && M.Izlenen.Uyeler != null) foreach (var q in M.Izlenen.Uyeler) if (q.Kisi == no) l = q.Oldurme; IzlenenOldurme = l; }
        static readonly string[] IzNeden = { "", "Sizi öldüren takım izleniyor", "Onları öldüren takım izleniyor", "Başka bir takım izleniyor" };
        void IzlenenDegisti(IzlenenTakim t) { if (t == null || t.Uyeler == null) return; string y = t.Neden >= 0 && t.Neden < 4 ? IzNeden[t.Neden] : ""; if (y.Length > 0) Mesaj((Sonuc != null && t.Neden == 1 ? "ETKİSİZ HALE GETİRİLDİN · #" + Sonuc.Yer + " · " : "") + y, 3); }
        void IzlemeBitti() { if (Sonuc != null && !MacBitti) sonT = Zaman; }
        void MacKapandi(MacKapanisi n)
        {
            if (Sonuc != null) { if (!MacBitti && sonT < 0) sonT = Zaman; return; } Y.Uyari(n == MacKapanisi.IzlemeBitti ? "İzlediğin maç bitti" : n == MacKapanisi.IzlemeKoptu ? "Bağlantı koptu, izleme kapandı" : n == MacKapanisi.SenYokkenBitti ? "Maç sen yokken sona erdi" : "Maç sona erdi"); if (LobiyeDon != null) LobiyeDon();
        }

        /// <summary>Lobi düğmesi: sonuç belliyse sayfası açılır; maç sürüyorsa ayrılınır ve sunucunun sonucu beklenir (R.iste).</summary>
        public void Lobi()
        {
            if (M == null || Seyirci) { MactanAyril(); if (LobiyeDon != null) LobiyeDon(); return; } if (iste && Sonuc == null) { if (LobiyeDon != null) LobiyeDon(); return; } /* ikinci basış beklemeden döner */ iste = true; if (Sonuc != null) { SayfaAc(); return; } bekT = Zaman + 1.2f; MactanAyril();
        }
        void SonKare()
        {
            if (sonT >= 0 && Zaman >= sonT) { sonT = -1; if (iste || Sonuc.Ayrildi) SayfaAc(); else if (!Sonuc.Kazandi && !Arena && Izle && M.Izlenen != null && M.Izlenen.Uyeler != null) { } /* takım elendi ama başka takım izleniyor: sonuç Lobi düğmesinde bekler */ else if (Sonuc.Kazandi && ZaferToreni != null) { torenT = Zaman; MacBitti = true; zafer = Pencere(new ZaferEkrani { toren = true }); ZaferToreni(); } else Bitti_(); }
            if (torenT >= 0 && Zaman - torenT >= TorenSn) TorenBitti(); if (bekT >= 0 && Zaman >= bekT) { bekT = -1; if (Sonuc == null && LobiyeDon != null) LobiyeDon(); }
        }
        /// <summary>Sahne töreni erken bitirdiyse çağırır.</summary>
        public void TorenBitti() { if (torenT < 0) return; torenT = -1; Bitti_(); }
        void Bitti_() { MacBitti = true; PencereleriKapat(); if (zafer == null || !zafer.Acik) zafer = Pencere(new ZaferEkrani()); else { zafer.toren = false; zafer.Yenile(); } }
        internal void SayfaAc() { if (Sonuc == null || sayfa != null) return; MacBitti = true; torenT = -1; PencereleriKapat(); if (zafer != null && zafer.Acik) zafer.Kapat(); sayfa = Pencere(new SonucEkrani()); }

        public string SonucBasligi() { var s = Sonuc; return s.Kazandi ? "ZAFER" : s.Arena && s.Berabere ? "BERABERE" : s.Ayrildi ? "MAÇTAN AYRILDIN" : s.Arena ? "MAĞLUBİYET" : "ETKİSİZ HALE GETİRİLDİN"; }
        /// <summary>Kazanan takımın adları (tören yazısı).</summary>
        internal string TakimAdlari() { var a = new List<string>(); if (M != null) foreach (var u in M.Uyeler) if (u.No == M.Ben) a.Insert(0, KisiAdi(u.No)); else a.Add(u.Ad); return string.Join(" · ", a); }
    }
}
