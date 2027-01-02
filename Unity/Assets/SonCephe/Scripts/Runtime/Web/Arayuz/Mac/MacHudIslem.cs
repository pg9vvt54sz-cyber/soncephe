using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using SonCephe.Web.Arac;
using SonCephe.Web.Esya;
using SonCephe.Web.Hareket;
using SonCephe.Web.Oyun;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>IOyunIslem'e ek istekler. Maçın yöneticisi isterse uygular; uygulamıyorsa arayüz ilgili düğmeyi göstermez ya da işi sunucuya kendisi yollar.</summary>
    public interface IMacEkIslem
    {
        /// <summary>6x/8x büyütmesi.</summary>
        void Buyut(float kat);
        void ElDurbunu(); void ArkadanBak(bool basili);
        /// <summary>Araç görünümünü çevrim dışında (eğitim) değiştirir.</summary>
        void AracGorunumu(string id);
        /// <summary>Yakındaki sandığın bütün işe yarayanlarını al.</summary>
        void HepsiniAl();
        /// <summary>Havan ve obüs: ateş/doldur, dürbün aç kapa.</summary>
        void AgirSilah(string is_);
        /// <summary>Eğitim: hedefleri, araçları yenile, can doldur, sıfırla.</summary>
        void Egitim(string is_);
    }

    /// <summary>Kişinin dünyadaki yeri ve yönü. false: görünmüyor.</summary>
    public delegate bool KisiYeriBul(int no, out Vector3 yer, out float yon);

    /// <summary>Patlamak üzere olan yakın bomba: yeri ve kalan süresi (sn). false: yok.</summary>
    public delegate bool TehlikeBul(out Vector3 yer, out float kalan);

    // MacHud'un istek yolları: düğme → iş, küçük seçim pencereleri, harita işareti, ses.
    public sealed partial class MacHud
    {
        public readonly MacHaritaDurumu HD = new MacHaritaDurumu(); public IMacEkIslem Ek; /// <summary>Eğitim Alanı'nın hedef sayacı.</summary>
        public Web.Savas.Poligon Poligon; public SesKonusma Ses => Istemci != null ? Istemci.Ses : null;
        /// <summary>Kişinin sahnedeki yeri (UzakGovde). Verilmezse son paketteki yer kullanılır.</summary>
        public KisiYeriBul YerSaglayici;
        /// <summary>İzlenen kişinin numarası; izleme yoksa -1.</summary>
        public int IzlenenKisi = -1;
        public Vector3? Isaretim { get; private set; }
        public int BenimNo { get { var u = M != null ? M.BenUye : null; return u != null && u.TakimNo > 0 ? u.TakimNo : 1; } }
        public int GorulenKisi => Izle && IzlenenKisi >= 0 ? IzlenenKisi : M != null ? M.Ben : -1;
        public int GorulenNo { get { if (!Izle || IzlenenKisi < 0 || M == null) return BenimNo; var u = M.Uye(IzlenenKisi); return u != null ? u.TakimNo : 1; } }
        public Vector3 GorusYeri => Izle && IzlenenKisi >= 0 && KisiYeri(IzlenenKisi, out var y, out _) ? y : D.konum;
        public float GorusYonu => Izle && IzlenenKisi >= 0 && KisiYeri(IzlenenKisi, out _, out float y) ? y : D.yon;
        public bool KisiYeri(int no, out Vector3 yer, out float yon)
        {
            if (YerSaglayici != null) return YerSaglayici(no, out yer, out yon); var k = M != null ? M.AnlikKisi(no) : null; if (k == null || k.SonPaket <= 0) { yer = default; yon = 0; return false; } yer = k.Konum; yon = k.Yon; return true;
        }
        public bool Haritada(Vector3 v) => HD.harita == null || Mathf.Abs(v.x) <= HD.harita.YariX * 1.02f && Mathf.Abs(v.z) <= HD.harita.yariZ * 1.02f;

        HavaHucumu hucum; float hucumT = -999; public bool HucumVar(out HavaHucumu h, out float gecen) { h = hucum; gecen = hucum != null ? hucum.GecenSn + Zaman - hucumT : 0; return hucum != null; }

        // ---------------------------------------------------------------- göstergelerin ortak hesapları
        /// <summary>Mini haritanın yarı genişliği (m); 0: haritanın tamamı (rota.js menzil, game.js 1806).</summary>
        public float MiniMenzil() { if (Arena) return Ambar ? 24 : 36; if (Ucakta || M != null && M.Faz == "bekle" || D.konum.z > 5000) return 0; return Ucus ? Mathf.Min(460, 95 + Mathf.Max(0, D.atlayis.irtifa) * 1.1f) : 85; }
        static readonly string[] iki = new string[3600]; /// <summary>sn → "04:05".</summary>
        public string IkiHaneli(int sn) { if (sn < 0) sn = 0; if (sn >= 3600) return sn / 60 + ":" + (sn % 60).ToString("00"); return iki[sn] ?? (iki[sn] = (sn / 60).ToString("00") + ":" + (sn % 60).ToString("00")); }
        public int GorulenOldurme { get { if (Izle && IzlenenKisi >= 0 && M != null) { var u = M.Uye(IzlenenKisi); return u != null ? u.Oldurme : IzlenenOldurme; } return D.oldurme; } }
        internal int IzlenenOldurme;
        public bool AyniAracta(int no) { if (!Aracta || M == null) return false; var k = M.AnlikKisi(no); return k != null && k.Arac == D.arac.no; }
        readonly Dictionary<int, float> yardim = new Dictionary<int, float>(); public bool YardimIstedi(int no) => yardim.TryGetValue(no, out float t) && Zaman - t < 8;

        // ---------------------------------------------------------------- malzeme ve silah
        static readonly string[] SaglikSira = { "bandaj", "med", "enerji" }, BombaSira = { "nade", "sis" };
        /// <summary>Çantadaki adet; bomba ve sis yuvası durumdan okunur.</summary>
        public int Adet(string id)
        {
            if (id == "nade") return D.bomba; if (id == "sis") return D.sis; int n = 0; for (int i = 0; i < D.canta.Count; i++) if (D.canta[i].id == id) n += D.canta[i].adet; return n;
        }
        /// <summary>Seçili sağlık malzemesi; bittiyse elde kalan ilk tür (iyisec.js secili).</summary>
        public string Iyi() { string k = Yerel.Iyi; if (Array.IndexOf(SaglikSira, k) < 0) k = "bandaj"; if (Adet(k) == 0) foreach (var q in SaglikSira) if (Adet(q) > 0) { k = q; break; } return k; }
        string bombaTur = "nade";
        public string BombaTuru() { if (D.secili == 5) bombaTur = "sis"; else if (D.secili == 4) bombaTur = "nade"; else if (Adet(bombaTur) == 0) { string o = bombaTur == "sis" ? "nade" : "sis"; if (Adet(o) > 0) bombaTur = o; } return bombaTur; }
        internal void TurSec(bool saglik, string id) { if (saglik) Yerel.Iyi = id; else { bombaTur = id; Islem.YuvaSec(id == "sis" ? 5 : 4); } }
        internal static string[] TurSirasi(bool saglik) => saglik ? SaglikSira : BombaSira;
        public static string EsyaAd(string id) { var e = EsyaVeri.Bul(id); if (e != null) return e.ad; if (id.StartsWith("w_", StringComparison.Ordinal)) { var s = SilahVeri.Bul(id.Substring(2)); if (s != null) return s.ad; } if (id.StartsWith("m_", StringComparison.Ordinal)) { var s = SilahVeri.Bul(id.Substring(2)); return s == null ? "Mermi" : s.fuze ? "Füze" : s.kalibre + " mermi"; } var d = SilahVeri.Durbun(id); if (d != null) return d.ad; return id; }
        public string DurbunAdi() { int i = D.secili >= 0 && D.secili < 2 ? D.secili : 0; var d = SilahVeri.Durbun(string.IsNullOrEmpty(D.yuvalar[i].durbun) ? "kirmizi" : D.yuvalar[i].durbun); return d != null ? d.kisaAd : "1x"; }
        static readonly string[] Nisanci = { "Kar98", "M24", "AWM" }, TaarruzDisi = { "Uzi", "R870", "M1911", "Fuzeatar" };
        /// <summary>Dürbün bu silaha takılır mı (web/durbuncanta.js uyar).</summary>
        public static bool DurbunUyar(string silah, string durbun) { if (string.IsNullOrEmpty(silah) || silah == "Fuzeatar") return false; if (durbun == "kirmizi") return true; if (durbun == "x2") return false; bool nis = Array.IndexOf(Nisanci, silah) >= 0; if (durbun == "x8") return nis; return nis || Array.IndexOf(TaarruzDisi, silah) < 0; }
        public float YelekYuzde => D.yelekSeviye > 0 ? D.yelekDayanim : 0;
        internal void Buyut(float v) { var z = D.buyutme; v = Mathf.Clamp(v, z.az, z.cok); if (Ek != null) Ek.Buyut(v); }

        // ---------------------------------------------------------------- ses
        public bool MikAcik => Ses != null && Ses.MikrofonAcik; public bool HopKapali => Ses != null && !Ses.Hoparlor; public bool MikKonusuyor => Ses != null && Ses.BenKonusuyorum;
        public string MikEtiket => Ses != null && Ses.Tur == SesTuru.LiveKit && M != null && M.Acik && Ses.MikrofonAcik ? Ses.Kanal == SesKanali.Tumu ? "Tümü" : "Takım" : null; public string HopEtiket => null;

        /// <summary>Oyuncu başına ses düzeyi (0-2), cihazda saklanır.</summary>
        public float SesDuzeyi(string gid) => float.TryParse(Yerel.Oku("ses." + gid, "1"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v) ? v : 1;
        public void SesDuzeyiKoy(string gid, float v) { Yerel.Yaz("ses." + gid, v.ToString(System.Globalization.CultureInfo.InvariantCulture)); if (Ses != null) Ses.KisiDuzeyi(gid, v); }

        // ---------------------------------------------------------------- ekranlar
        public HudSecimEkrani Secim { get; private set; } public SeritEkrani Serit { get; private set; }
        /// <summary>Ortadaki kısa yazı (web/game.js msg).</summary>
        public void Mesaj(string yazi, float sn = 2.2f) { if (Serit != null) Serit.Mesaj(yazi, sn); }

        // ---------------------------------------------------------------- düğmeler
        readonly Dictionary<string, float> basma = new Dictionary<string, float>(); string yutulan;
        /// <summary>Basılı tutunca başka iş yapan düğmeler: yuva 420 ms (silahı incele), yazışma 350 ms (hazır sözler), mikrofon 600 ms (susturma menüsü) ya da bas-konuş 170 ms.</summary>
        static readonly string[] UzunDugme = { "s1", "s2", "s3", "bMic", "yazB" };
        void UzunBasma()
        {
            foreach (var id in UzunDugme)
            {
                if (!K.basili(id)) { if (basma.TryGetValue(id, out float t0)) { basma.Remove(id); if (id == "bMic" && t0 < 0 && Ses != null && Ses.BasKonusKipi) Ses.Bas(false); } continue; }
                if (!basma.TryGetValue(id, out float t)) { basma[id] = Zaman; continue; } if (t < 0) continue; float s = Zaman - t; if (id == "bMic") { bool bas = Ses != null && Ses.BasKonusKipi; if (s < (bas ? .17f : .6f)) continue; if (bas) Ses.Bas(true); else Secim.SesMenusu(); }
                else if (id == "yazB") { if (s < .35f) continue; var e = Y.Bul<YazismaEkrani>(); if (e != null) e.Kapat(); Pencere(new YazismaEkrani { hazir = true, kisa = true }); }
                else { int y = id[1] - '1'; if (s < .42f || D.secili != y || !D.yuvalar[y].Dolu) continue; Islem.Jest("Silah_Incele"); }
                basma[id] = -1; yutulan = id;
            }
        }
        /// <summary>KontrolMantigi.Dugme: düğmeye dokunuldu ('a' ile başlayanlar ve bMic basınca, ötekiler bırakınca gelir).</summary>
        public void Dugme(string id)
        {
            if (D == null || Duzenleniyor) return; if (yutulan == id) { yutulan = null; return; }
            switch (id)
            {
                case "s1": YuvaDokun(0); break; case "s2": YuvaDokun(1); break; case "s3": YuvaDokun(2); break; case "bKnife": YuvaDokun(3); break;
                case "sMed": { string k = Iyi(); if (D.islem.Acik) Islem.IslemIptal(); else if (Adet(k) > 0) Islem.EsyaKullan(k); else Mesaj("İyileştirme malzemen yok", 1.2f); break; }
                case "sNade": { string k = BombaTuru(); if (Adet(k) == 0) Mesaj(EsyaAd(k) + " yok", 1.2f); else Islem.YuvaSec(D.secili == 4 || D.secili == 5 ? -1 : k == "sis" ? 5 : 4); break; }
                case "bReload": Islem.Doldur(); break; case "bChute": Islem.ParasutAc(); break; case "bAct": { var e = EylemVar(true); if (e.HasValue) Islem.Eylem(e.Value.id); break; } case "bUse": { var e = EylemVar(false); if (e.HasValue) Islem.Eylem(e.Value.id); break; }
                case "bBag": AcKapa<CantaEkrani>(); break; case "bJest": AcKapa<JestCarki>(); break; case "mm": AcKapa<BuyukHaritaEkrani>(); break; case "pauseBtn": Y.Ac(new MacMenusu { H = this }); break; case "yazB": AcKapa<YazismaEkrani>(); break; case "bBil": AcKapa<BildirEkrani>(); break;
                case "bIsr": Isaretle(); break; case "bSpk": Secim.SesAc(false); break; case "bMic": break; case "aGor": Secim.GarajAc(); break; case "bDur": Secim.DurbunAc(); break; case "bElD": if (Ek != null) Ek.ElDurbunu(); break;
                case "aKoltuk": Islem.KoltukDegis(SonrakiKoltuk()); break; case "aIn": Islem.AracIn(); break; case "aKorna": Islem.Korna(true); break; case "aTurbo": Islem.Turbo(true); break;
            }
        }
        /// <summary>KontrolMantigi.DugmeBirak.</summary>
        public void DugmeBirak(string id)
        {
            if (D == null || Duzenleniyor) return; if (id == "aKorna") Islem.Korna(false); else if (id == "aTurbo") Islem.Turbo(false); else if (id == "bMic") { if (yutulan == id) yutulan = null; else Secim.SesAc(true); }
        }
        // eldeki silaha dokununca sırta gider, öbürü ele gelir (game.js 1083)
        void YuvaDokun(int i) { if (D.secili == i) Islem.YuvaSec(-1); else if (D.yuvalar[i].Dolu || i == 3) Islem.YuvaSec(i); else Mesaj("Bu yuva boş", 1.2f); }
        int SonrakiKoltuk() { int n = Math.Max(1, D.arac.koltukSayisi); return (D.arac.koltuk + 1) % n; }
        /// <summary>Açıksa kapatır, değilse açar.</summary>
        public T AcKapa<T>() where T : HudEkrani, new() { var e = Y.Bul<T>(); if (e != null) { e.Kapat(); return null; } return Pencere(new T()); }
        /// <summary>Maç üstünde bir pencere açar; maç bitince kendiliğinden kapanır.</summary>
        public T Pencere<T>(T e) where T : HudEkrani { e.H = this; if (!pencereler.Contains(e)) pencereler.Add(e); Y.Ac(e); return e; }
        readonly List<HudEkrani> pencereler = new List<HudEkrani>();
        void PencereleriKapat() { for (int i = pencereler.Count - 1; i >= 0; i--) if (pencereler[i].Acik) pencereler[i].Kapat(); pencereler.Clear(); }

        /// <summary>Geri tuşu: açık pencereyi kapatır, yoksa maç menüsü.</summary>
        public void GeriTusu() { for (int i = pencereler.Count - 1; i >= 0; i--) if (pencereler[i].Acik && pencereler[i].Kat >= -6 && pencereler[i].GeriKapatir) { pencereler[i].Kapat(); return; } if (!MacBitti) Y.Ac(new MacMenusu { H = this }); }
        /// <summary>Boş yere dokunuldu (düğme ve pencere dışı): küçük seçimler kapanır.</summary>
        public void BosDokunus() { if (Secim != null) Secim.Kapa(); var a = Ekran<ArenaEkrani>(); if (a != null) a.BosDokunus(); }

        // ---------------------------------------------------------------- hazır takım sözleri
        /// <summary>Tek dokunuşla takıma yazılan sözler. Sunucu 10 saniyede 6 yazıya izin verir; burada 5'te durur ki elle yazmaya yer kalsın.</summary>
        public static readonly string[] HazirSozler = { "Düşman gördüm", "Yardım lazım", "Yanıma gelin", "Burada bekle", "Mermi lazım", "Sargı lazım", "Araç buldum", "Tamam" };
        readonly float[] hazirT = { -99, -99, -99, -99, -99 }; int hazirN; public bool TakimaYazilir => M != null && M.Acik && !(Izle && M.Baslangic.Izlenen != null);
        public bool HazirYolla(int i)
        {
            if (!TakimaYazilir) { Mesaj("Takım mesajı maçta çalışır", 1.8f); return false; } float e = hazirT[hazirN]; if (Zaman >= e && Zaman - e < 10) { CokHizli(); return false; }
            hazirT[hazirN] = Zaman; hazirN = (hazirN + 1) % hazirT.Length; M.YaziYaz(HazirSozler[i]); return true;
        }

        // ---------------------------------------------------------------- harita işareti
        public void IsaretKoy(Vector3? v) { Isaretim = v; if (Islem != null) Islem.HaritaIsareti(v); }
        /// <summary>Nişanın değdiği yer (en çok 500 m); gökyüzüyse null. YerY: işaretin dünyadaki etiketi için o noktanın yüksekliği.</summary>
        public Func<Vector3?> BakilanYer; /// <summary>12 m içindeki canlı el bombası (BombaYonetici.YakinTehlike).</summary>
        public TehlikeBul Tehlike; public Func<Vector3, float> YerY;
        /// <summary>İşaret düğmesi: bakılan yere takım işareti koyar; işaretin durduğu yere bakarken basılırsa kaldırır.</summary>
        void Isaretle()
        {
            var v = BakilanYer != null ? BakilanYer() : null; if (!v.HasValue || !Haritada(v.Value)) { Mesaj("İşaret koymak için bir yere bak", 1.4f); return; } var p = v.Value;
            if (Isaretim.HasValue) { float x = Isaretim.Value.x - p.x, z = Isaretim.Value.z - p.z, ux = p.x - D.konum.x, uz = p.z - D.konum.z; if (Mathf.Sqrt(x * x + z * z) < Mathf.Max(5f, .07f * Mathf.Sqrt(ux * ux + uz * uz))) { IsaretKoy(null); Mesaj("İşaret kaldırıldı", 1.2f); return; } }
            IsaretKoy(new Vector3(Mathf.Round(p.x), p.y, Mathf.Round(p.z)));
        }

        // ---------------------------------------------------------------- araç görünümü (aracsec.js)
        public static readonly List<AracBilgi> GarajBos = new List<AracBilgi>(); readonly List<AracBilgi> garaj = new List<AracBilgi>(); string garajAnahtar;
        /// <summary>Bu araca takılabilen görünümler: kendi türündekiler, hakkı olanlar.</summary>
        public List<AracBilgi> GarajListesi()
        {
            if (!Sofor) return GarajBos; string g = D.arac.gorunum; int hak = Istemci != null ? Istemci.Profil.Haklar.Count : 0; string an = g + "|" + hak; if (an == garajAnahtar) return garaj; garajAnahtar = an; garaj.Clear(); AracBilgi b = null; foreach (var a in AracVeri.Hepsi) if (a.id == g) { b = a; break; } if (b == null) return garaj;
            foreach (var a in AracVeri.Hepsi) if (a.sinif == b.sinif && EsyaKatalogu.Bul("a:" + a.id) != null && (!a.ozel || D.harita == "egitim" || Istemci != null && (Istemci.Profil.HakVar("a." + a.id) || a.rp == 0 && Istemci.Hesap.Bilgi != null && Istemci.Hesap.Bilgi.Ozel))) garaj.Add(a); return garaj;
        }
    }
}
