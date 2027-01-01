using System;
using SonCephe.Web.Silah;

namespace SonCephe.Web.Savas
{
    /// <summary>Atış denetiminin her kare aldığı durum.</summary>
    public struct AtisGirdi
    {
        /// <summary>Ateş düğmesi basılı ve silah ateş edebilir durumda (elde, menü kapalı, yaralı değil…).</summary>
        public bool tetik;
        /// <summary>Düğme gerçekten kaldırıldı (menü ya da silah değişimi kesmedi).</summary>
        public bool kaldirildi;
        /// <summary>Ayar: kurmalı tüfekte ve pompalıda parmak kalkınca ateş.</summary>
        public bool birakinca;
        public bool tekli, aracta, engel, nisanda, fpp, hareketli, yerde; public int durus; public double buyutme;
    }
    public enum AtisSonuc { Yok, Ates, Bos }

    /// <summary>
    /// Ateş hızı, tek ve seri atış, sürgü, şarjör değiştirme, saçılma ve toparlanma (web/game.js updatePlayer "ateş", birakAtes, spreadMul, reloadGun).
    /// </summary>
    public sealed class AtisMotoru
    {
        /// <summary>Atıştan sonra kalan bekleme; eksi değer sonraki atışa sayılır: ateş hızı kare hızına bağlı değildir.</summary>
        public double Bekleme;
        /// <summary>Seri ateşte büyüyen dağılma (0–1,5).</summary>
        public double Dagilma { get; private set; }
        public double DolumKalan { get; private set; }
        public double DolumSuresi { get; private set; }
        /// <summary>Şarjör boşken mi değiştiriliyor (sürgü geride).</summary>
        public bool BosDolum { get; private set; }
        /// <summary>Silah ele alınırken kalan süre: bitmeden ateş edilmez.</summary>
        public double CekKalan;
        /// <summary>Silah omuzda kalma ve atış hareketinin süreleri.</summary>
        public double NisT, AtisT;
        public bool Dolduruyor => DolumKalan > 0;
        double _brkB, _erken; string _brkP = ""; bool _tkB, _tetikOnce;
        /// <summary>Sürgü bitmeden bu kadar erken dokunulursa atış kaybolmaz, silah hazır olur olmaz çıkar (sn).</summary>
        public const double ErkenDokunus = .35;
        /// <summary>Seri ateşte tetik basılı mı: tepme toparlanmasını durdurur.</summary>
        public bool Basili { get; private set; }

        public static double KurmaSn(string g) => g == "R870" ? .3 : g == "Kar98" ? .5 : g == "M24" ? .45 : g == "AWM" ? .5 : 0;

        // her silahın atış arası kendinedir: Kar98 atıp tabancaya geçen beklemez, Kar98'e dönen sürgüsünü bekler
        readonly System.Collections.Generic.Dictionary<string, double> _hazir = new System.Collections.Generic.Dictionary<string, double>(); double _saat; string _silah;
        /// <summary>Silah değişti ya da kınına girdi. yeni: ele gelen silah; null: aynı silah.</summary>
        public void SilahDegisti(double cek, string yeni = null)
        {
            DolumKalan = 0; AtisT = 0; CekKalan = cek; _tkB = false; _erken = 0; _brkB = 0; if (yeni == null || yeni == _silah) return; if (_silah != null) _hazir[_silah] = _saat + Math.Max(0, Bekleme); _silah = yeni; Bekleme = _hazir.TryGetValue(yeni, out double h) ? Math.Max(0, h - _saat) : 0;
        }
        public void DolumIptal() => DolumKalan = 0;

        /// <summary>Şarjör değiştirmeyi başlatır; dolu şarjörde ve yedek yokken başlamaz.</summary>
        public bool DolumBasla(SilahDegeri d, SilahMermisi m)
        {
            if (d == null || m == null || DolumKalan > 0 || m.sarjor >= d.Sarjor || m.Yedek <= 0) return false;
            BosDolum = m.sarjor <= 0; int n = d.Sarjor - Math.Max(0, m.sarjor); DolumFisek = Math.Min(n, m.Yedek); DolumKalan = DolumSuresi = d.Dolum * Kisalma(d, m.sarjor, DolumFisek); return true;
        }
        /// <summary>Bu dolumda girecek fişek.</summary>
        public int DolumFisek { get; private set; }
        /// <summary>Tek tek dolan silahta (Kar98, M24, R870) süre girecek fişek kadardır; şarjörlüde içinde mermi varken sürgü çekilmez, biraz kısa sürer. Boş silahta web'in süresi. Dolum hep sonuna varır: sunucunun atış sayacı %55'i görmeden sıfırlanmaz.</summary>
        static double Kisalma(SilahDegeri d, int sarjor, int fisek) { var g = d.Bilgi; return g != null && (g.ustenDolum || g.parca > 1) ? DolumEgrisi.Pay(fisek, d.Sarjor) : sarjor > 0 ? .88 : 1; }

        /// <summary>Parmak kalkınca ateş ayarı: basılıyken yalnız nişan alınır. true: bu silahta geçerli.</summary>
        bool Birak(SilahBilgi g, in AtisGirdi i, double dt)
        {
            if (g.atis != "tek" || g.fuze || i.aracta || !i.birakinca) { _brkB = 0; _brkP = ""; return false; }
            if (_brkB > 0) _brkB -= dt;
            if (i.tetik) { if (_brkP == "") _brkP = g.id; } else { if (_brkP == g.id && i.kaldirildi) _brkB = .35; _brkP = ""; }
            return true;
        }

        /// <summary>Her karede. Ates dönerse mermi düşülmüş, bekleme yazılmıştır; Bos: tetik çekildi, şarjör boş (şarjör değiştirilir).</summary>
        public AtisSonuc Kare(double dt, SilahDegeri d, SilahMermisi m, in AtisGirdi i, out bool dolumBitti)
        {
            dolumBitti = false; _saat += dt; Bekleme -= dt; if (d != null && _silah == null) _silah = d.Bilgi.id; Dagilma = Math.Max(0, Dagilma - dt * 3);
            if (DolumKalan > 0)
            {
                DolumKalan -= dt;
                if (DolumKalan <= 0) { DolumKalan = 0; if (d != null && m != null) { int al = Math.Min(Math.Max(0, d.Sarjor - m.sarjor), m.Yedek); m.sarjor += al; m.Yedek -= al; } dolumBitti = true; }
            }
            if (CekKalan > 0) CekKalan -= dt;
            var g = d != null ? d.Bilgi : null; bool tet = i.tetik && g != null && !(CekKalan > 0), brk = false;
            if (g != null) { var q = i; q.tetik = tet; brk = Birak(g, q, dt); }
            bool trig = brk ? _brkB > 0 : tet, tek = g != null && g.atis != "seri";
            if (SilahVeri.GercekHiz && !brk && g != null && !g.fuze && (tek || i.tekli))
            {   // erken dokunuş: parmak kalksa da sürgü bitince ateş edilir; silah değişir, dolum başlar ya da el başka işe geçerse unutulur
                if (tet && !_tetikOnce && DolumKalan <= 0 && Bekleme > 0 && Bekleme <= ErkenDokunus) _erken = Bekleme + .05;
                else if (!tet && _erken > 0) { _erken -= dt; if (!i.kaldirildi || i.engel || DolumKalan > 0 || _erken <= 0) _erken = 0; else trig = true; }
            }
            else _erken = 0;
            bool ates = trig && DolumKalan <= 0 && !i.engel;
            if (ates && (tek || i.tekli)) ates = _tkB = brk || _tkB || !_tetikOnce;
            if (!trig) _tkB = false;
            if (trig || tet) NisT = .9;
            if (AtisT > 0) AtisT -= dt; if (NisT > 0) NisT -= dt;
            _tetikOnce = trig; Basili = trig && !(g != null && g.atis == "tek"); Tetik = trig;
            if (g == null || g.fuze || !ates || Bekleme > 0) return AtisSonuc.Yok;
            _tkB = false; _brkB = 0; _erken = 0;
            if (m == null || m.sarjor <= 0) { Bekleme = .3; return AtisSonuc.Bos; }
            m.sarjor--; Bekleme = Math.Max(Bekleme, -Math.Min(dt, .04)) + SilahDegeri.Tam(g.aralik); AtisT = .45; return AtisSonuc.Ates;
        }
        /// <summary>Tetiğin bu karedeki durumu (füzeatar da kullanır).</summary>
        public bool Tetik { get; private set; }
        /// <summary>Atıştan sonra dağılma büyür; saçılma hesaplandıktan sonra çağrılır.</summary>
        public void AtisSonrasi() => Dagilma = Math.Min(1.5, Dagilma + .15);

        /// <summary>Saçılma çarpanı: duran oyuncunun ilk mermisi nişangâhın gösterdiği yere gider.</summary>
        public double SacilmaCarpani(SilahBilgi g, in AtisGirdi i)
        {
            var K = SilahVeri.Kural; double T(float f) => SilahDegeri.Tam(f);
            return (i.nisanda ? (i.buyutme >= 2 ? T(K.sacNisanDurbun) : T(K.sacNisan)) : i.fpp ? T(K.sacFpp) : 1) * (i.hareketli ? T(K.sacHareket) : 1) * (i.durus > 0 ? T(K.sacComelik) : 1) * (i.yerde ? 1 : T(K.sacHavada))
                * (1 + Dagilma) * (g.parca > 1 ? 1 : !i.hareketli && Dagilma < T(K.sacIlkEsik) ? T(K.sacIlk) : T(K.sacNormal));
        }
        /// <summary>Yönü saçılma kadar oynatır (web ekseninde değil: dağılım bakışa göre simetriktir).</summary>
        public static UnityEngine.Vector3 Sac(UnityEngine.Vector3 d, double sacilma)
        {
            d.x += (float)Zar.Arasi(-sacilma, sacilma); d.y += (float)Zar.Arasi(-sacilma, sacilma); d.z += (float)Zar.Arasi(-sacilma, sacilma); return d.normalized;
        }
    }
}
