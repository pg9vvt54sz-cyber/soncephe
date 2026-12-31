using System;
using System.Collections.Generic;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Bir ekran ya da açılır pencere (Unity'den bağımsız). <see cref="Ciz"/> düğüm ağacını kurar; <see cref="Yenile"/> çağrılınca karede bir kez yeniden kurulur ve yalnız farklar uygulanır.
    /// Her ekranın kendi Canvas'ı vardır; değişmeyen ekran hiç iş yapmaz.
    /// </summary>
    public abstract class Ekran
    {
        public ArayuzYonetici Y { get; internal set; }
        public bool Acik { get; internal set; }
        internal bool kirli = true;
        /// <summary>Bu ekran bütün yüzeyi örter: alttakiler çizilmez.</summary>
        public virtual bool Kaplar => true;
        /// <summary>Üst üste sırası: büyük olan üsttedir. 0 ekran, 100 pencere, 200 uyarı.</summary>
        public virtual int Kat => 0;
        /// <summary>Açılış canlandırması.</summary>
        public virtual Canli Giris => Canli.SolukBelir;
        /// <summary>Kaydırılan kutuların yeri (kutunun adına göre).</summary>
        public readonly Dictionary<string, float> kayma = new Dictionary<string, float>();
        public Dugum Kok { get; internal set; }

        public abstract Dugum Ciz();
        public virtual void Acildi() { }
        public virtual void Kapandi() { }
        /// <summary>Ağaç yerleştirildi ve çizildi: sonradan canlı değiştirilen yerler burada konur.</summary>
        public virtual void Cizildi() { }
        /// <summary>Üstündeki ekran kapandı, yeniden görünür oldu.</summary>
        public virtual void Dondu() { }
        /// <summary>Saniyede bir (açıkken).</summary>
        public virtual void Saniye() { }
        /// <summary>Her kare (açıkken; canlandırması olan ekranlar kullanır).</summary>
        public virtual void Kare(double sn) { }
        /// <summary>Geri tuşu ya da kapat düğmesi.</summary>
        public virtual void Geri() => Kapat();
        public void Yenile() => kirli = true;
        public void Kapat() { if (Y != null) Y.Kapat(this); }

        /// <summary>Boyu ekranla büyüyen birim (web'deki --u: min(100vh / 461, 100vw / 1000)).</summary>
        protected float U => Y.U;
        /// <summary>Ekran düğümü: güvenli alanın içi kadar iç boşlukla.</summary>
        protected Dugum Tam(params Dugum[] c) => Dugum.Sutun(c).Ic(Y.GU, Y.GR, Y.GA, Y.GS);

        /// <summary>Sunucu işini yürütür: süren işte ikinci dokunuş sayılmaz, hata sunucunun yazısıyla gösterilir.</summary>
        public async void Is(Func<System.Threading.Tasks.Task> f, Action<string> hata = null)
        {
            if (Mesgul) return; Mesgul = true; Yenile();
            try { await f(); }
            catch (Ag.AgHata h) { if (hata != null) hata(Hata(h)); else Y.Uyari(Hata(h)); }
            finally { Mesgul = false; Yenile(); }
        }
        public bool Mesgul { get; private set; }
        /// <summary>Oyuncuya gösterilecek hata yazısı.</summary>
        public static string Hata(Ag.AgHata h) => h.Belirsiz ? "Sunucuya ulaşılamadı. İnternetini denetleyip tekrar dene." : h.Message;
    }

    /// <summary>Arayüzün dışarıdan istedikleri: ses, titreşim, pano. Unity'de ArayuzCizici yerine getirir.</summary>
    public interface IArayuzCihaz
    {
        void Tik();
        void Titret(int ms);
        /// <summary>Arayüz sesi çalar (Ses/SesListesi anahtarı).</summary>
        void Ses(string ad) { }
        /// <summary>Kodda üretilen sesi çalar (tek kanal, -1…1).</summary>
        void SesCal(float[] ornek, int hz) { }
        void SesSus() { }
        void PanoYaz(string s);
        string PanoOku();
        /// <summary>Yerel kayıt (gizli olmayan küçük değerler).</summary>
        string Oku(string ad, string yoksa);
        void Yaz(string ad, string deger);
        bool InternetVar { get; }
    }

    /// <summary>Ağacı gerçek görsellere döken taraf: Unity'de ArayuzCizici, sınamada PNG dökümü.</summary>
    public interface ICizici
    {
        void Uygula(Ekran e, Dugum kok);
        void Kaldir(Ekran e);
        void Goster(Ekran e, bool gorunur);
        /// <summary>Bu adla yazılan alandaki odağı kaldırır, klavyeyi kapatır.</summary>
        void OdakBirak();
    }

    /// <summary>Ekran yığını, geri tuşu, uyarı şeridi ve pencereler.</summary>
    public sealed class ArayuzYonetici
    {
        readonly List<Ekran> L = new List<Ekran>(); readonly ICizici ciz; double saniye;
        public readonly IArayuzCihaz Cihaz;
        /// <summary>Ekranların paylaştığı oturum (bkz. Oturum); çekirdek içine bakmaz.</summary>
        public object Baglam;
        public float En { get; private set; } = 844; public float Boy { get; private set; } = 390;
        /// <summary>Güvenli alan boşlukları: üst, sağ, alt, sol (px).</summary>
        public float GU, GR, GA, GS; /// <summary>Sol kenardaki çentiğin derinliği; çentik sağdaysa ya da yoksa 0 (iPhone iki yana da aynı güvenli payı verir).</summary>
        public float CentikS { get; private set; }
        /// <summary>Web'deki --u birimi.</summary>
        public float U => Math.Min(Boy / 461f, En / 1000f);
        /// <summary>Açılıştan beri geçen süre (sn).</summary>
        public double Zaman { get; private set; }
        public IReadOnlyList<Ekran> Yigin => L;
        /// <summary>En üstteki tam ekran (pencere ve uyarılar sayılmaz).</summary>
        public Ekran Ust { get { for (int i = L.Count - 1; i >= 0; i--) if (L[i].Kat < 100) return L[i]; return null; } }
        public event Action Degisti;
        /// <summary>Bir ekran çizilemedi: öteki ekranlar çizilmeyi sürdürür. Dinleyen yoksa hata yukarı gider.</summary>
        public Action<Ekran, Exception> CizimHatasi;

        public ArayuzYonetici(ICizici c, IArayuzCihaz cihaz) { ciz = c; Cihaz = cihaz; }

        public void Boyut(float en, float boy, float gu, float gr, float ga, float gs, float centikS = 0)
        {
            if (en == En && boy == Boy && gu == GU && gr == GR && ga == GA && gs == GS && centikS == CentikS) return;
            En = en; Boy = boy; GU = gu; GR = gr; GA = ga; GS = gs; CentikS = centikS; foreach (var e in L) e.Yenile();
        }

        public T Ac<T>(T e) where T : Ekran
        {
            if (e.Acik) { L.Remove(e); Yerlestir(e); e.Yenile(); Gorunurluk(); return e; }
            e.Y = this; e.Acik = true; e.kirli = true; Yerlestir(e); e.Acildi(); Gorunurluk(); if (Degisti != null) Degisti(); return e;
        }
        void Yerlestir(Ekran e) { int i = L.Count; while (i > 0 && L[i - 1].Kat > e.Kat) i--; L.Insert(i, e); }
        public void Kapat(Ekran e)
        {
            int i = L.IndexOf(e); if (i < 0) return; L.RemoveAt(i); e.Acik = false; ciz.OdakBirak(); ciz.Kaldir(e); e.Kok = null; e.Kapandi(); Gorunurluk();
            var u = Ust; if (u != null && e.Kat < 100 && !Perdeli(u)) u.Dondu(); if (Degisti != null) Degisti();
        }
        /// <summary>Verilen türde açık ekran, yoksa null.</summary>
        public T Bul<T>() where T : Ekran { for (int i = L.Count - 1; i >= 0; i--) if (L[i] is T t) return t; return null; }
        /// <summary>Geri tuşu: en üstteki pencere ya da ekran karar verir.</summary>
        public void Geri() { for (int i = L.Count - 1; i >= 0; i--) if (L[i].Kat < 200) { L[i].Geri(); return; } }
        public void HepsiniKapat(Predicate<Ekran> hangi = null) { for (int i = L.Count - 1; i >= 0; i--) if (i < L.Count && (hangi == null || hangi(L[i]))) Kapat(L[i]); }

        Predicate<Ekran> perde;
        /// <summary>Verilen ekranlar kapanmadan gizlenir ve altındakini örtmez (lobide düğme düzeni açıkken lobi sayfaları). null: hepsi geri gelir.</summary>
        public void Perdele(Predicate<Ekran> hangi) { perde = hangi; Gorunurluk(); }
        bool Perdeli(Ekran e) => perde != null && perde(e);
        void Gorunurluk() { bool ortulu = false; for (int i = L.Count - 1; i >= 0; i--) { bool p = Perdeli(L[i]); ciz.Goster(L[i], !ortulu && !p); if (L[i].Kaplar && !p) ortulu = true; } }
        bool Ortulu(int i) { if (Perdeli(L[i])) return true; for (i++; i < L.Count; i++) if (L[i].Kaplar && !Perdeli(L[i])) return true; return false; }

        /// <summary>Her karede bir kez. Yalnız kirli ve görünen ekranları yeniden kurar.</summary>
        public void Guncelle(double sn)
        {
            Zaman += sn; saniye += sn; if (saniye >= 1) { saniye %= 1; for (int i = L.Count - 1; i >= 0; i--) if (i < L.Count) L[i].Saniye(); }
            for (int i = L.Count - 1; i >= 0; i--) if (i < L.Count) L[i].Kare(sn);
            for (int i = 0; i < L.Count; i++)
            {
                var e = L[i]; if (!e.kirli || Ortulu(i)) continue; e.kirli = false;
                var once = e.Kok; try { var k = e.Ciz(); Kaymalar(e, k); Yerlesim.Coz(k, En, Boy); if (Sinirla(e, k)) { } e.Kok = k; ciz.Uygula(e, k); e.Cizildi(); }
                catch (Exception h) when (CizimHatasi != null) { e.Kok = once; CizimHatasi(e, h); }
            }
        }
        static void Kaymalar(Ekran e, Dugum d) { if (d.kaydir != 0 && d.ad != null && e.kayma.TryGetValue(d.ad, out var k)) d.kayma = k; for (int i = 0; i < d.cocuk.Count; i++) Kaymalar(e, d.cocuk[i]); }
        /// <summary>İçerik kısaldıysa kaymayı sınırına çeker.</summary>
        static bool Sinirla(Ekran e, Dugum d)
        {
            bool r = false;
            if (d.kaydir != 0) { float c = Math.Max(0, d.kaydir == 1 ? d.icerikBoy - d.h : d.icerikEn - d.w); if (d.kayma > c) { d.kayma = c; if (d.ad != null) e.kayma[d.ad] = c; if (d.dizim == Dizim.Liste) Yerlesim.ListeDoldur(d); r = true; } }
            for (int i = 0; i < d.cocuk.Count; i++) r |= Sinirla(e, d.cocuk[i]); return r;
        }

        // ---------------------------------------------------------------- uyarı ve pencere
        UyariSeridi serit;
        /// <summary>Kısa süre görünen yazı (web/game.js toast).</summary>
        /// <summary>Kısa uyarının ekrandaki yatay yeri (yüzde): açık yan panel üstünü kapatmasın.</summary>
        public float UyariYeri = 50;
        public void Uyari(string yazi, float sn = 2.8f)
        {
            if (string.IsNullOrEmpty(yazi)) return; if (serit == null) serit = new UyariSeridi();
            serit.yazi = yazi; serit.bit = Zaman + sn; if (!serit.Acik) Ac(serit); serit.Yenile();
        }
        /// <summary>Onay penceresi (web/game.js onayla): is bitene dek düğmeler kapanır, hata pencerede yazılır.</summary>
        public OnayPenceresi Onayla(string baslik, string evet, Func<System.Threading.Tasks.Task> isi, string alt = null) => Ac(new OnayPenceresi { baslik = baslik, evet = evet, isi = isi, alt = alt });
    }

    sealed class UyariSeridi : Ekran
    {
        public string yazi = ""; public double bit;
        public override bool Kaplar => false; public override int Kat => 300; public override Canli Giris => Canli.Yok;
        public override void Saniye() { if (Y.Zaman >= bit) Kapat(); }
        public override Dugum Ciz() => new Dugum().Ekle(Dugum.Yaz(yazi, 14, Tip.B7, "#eef0f2").Lh(1.4f).Zemin("rgba(16,18,21,.92)").Kenar(1, Tema.Cizgi).KenarS(3, Tema.Altin).Ic(10, 18)
            .Yer(new Olcu(0, 14), default, default, new Olcu(0, Y.UyariYeri)).Otele(-50, 0).EnCok(new Olcu(0, 50)).Canlandir(Canli.YukaridanGel, .25f).Anahtar(yazi));
    }

    /// <summary>Web'deki .onay penceresi.</summary>
    public sealed class OnayPenceresi : Ekran
    {
        public string baslik, evet = "TAMAM", hayir = "İptal", alt, hata; public Func<System.Threading.Tasks.Task> isi, hayirIsi;
        public override bool Kaplar => false; public override int Kat => 150;
        public override Dugum Ciz() => Tam(Dugum.Sutun(
                Dugum.Yaz(baslik, 16, Tip.B7, "#fff").Lh(1.35f).YOrta(),
                hata != null ? Dugum.Yaz(hata, 13, Tip.B5, "#ff9d8f").YOrta() : alt != null ? Dugum.Yaz(alt, 13, Tip.B5, "rgba(238,240,242,.7)").YOrta() : null,
                Dugum.Satir(Kit.Dugme(hayir, Hayir).Ad("onay_hayir").Esne().Etkin(!Mesgul), Kit.AltinDugme(evet, Evet).Ad("onay_evet").Esne().Etkin(!Mesgul)).Bosluk(10).Dis(8, 0, 0, 0))
            .Bosluk(8).Ic(18).Zemin("#15181c").Kenar(1, Tema.Cizgi).Kose(12).En(380).EnCok(new Olcu(0, 92)).Golge("0 20px 60px rgba(0,0,0,.6)").Tikla(() => { }, true)).Ortala().Zemin("rgba(0,0,0,.6)").Tikla(() => { if (!Mesgul) Kapat(); }, true);
        void Hayir() { hata = null; if (hayirIsi == null) { Kapat(); return; } Is(async () => { await hayirIsi(); Kapat(); }, h => hata = h); }
        void Evet() { hata = null; if (isi == null) { Kapat(); return; } Is(async () => { await isi(); Kapat(); }, h => hata = h); }
    }
}
