using System;
using SonCephe.Web.Esya;
using SonCephe.Web.Silah;

namespace SonCephe.Web.Savas
{
    /// <summary>Can, zırh ve kask (yerel hesap yalnız çevrim dışında kullanılır).</summary>
    public struct CanDurumu { public double Can, Yelek, KaskDayanim; public int Kask; public bool Yarali; public double Kan; }

    /// <summary>
    /// Hasar kuralları: menzil, bölge, kask, yelek ve keskin nişancı (web/game.js shoot + Unit.damage; sunucu/mac.js hasar ve vur).
    /// Çevrim içinde sonuç yalnız sunucudan gelir; bu sınıf Eğitim, karşılaştırma ve gösterge içindir.
    /// </summary>
    public static class HasarHesabi
    {
        const string Awm = "AWM";
        /// <summary>Uzaklığın payı: menzilin yarısına kadar tam, sonunda %25 eksik.</summary>
        public static double Menzil(double mesafe, double menzil) => 1 - SilahDegeri.Tam(SilahVeri.Kural.menzilKayip) * Math.Min(1, Math.Max(0, (mesafe / menzil - .5) * 2));
        /// <summary>Merminin zırhtan önceki hasarı.</summary>
        public static double Mermi(double taban, double mesafe, double menzil, bool kafa) => taban * Menzil(mesafe, menzil) * (kafa ? SilahDegeri.Tam(SilahVeri.Kural.kafa) : 1);
        static bool Iki(string silah) => silah == "Kar98" || silah == "M24";
        /// <summary>AWM tek mermi; Kar98 ve M24 kafadan da gövdeden de iki mermi.</summary>
        public static double Keskin(string silah, double n, double can) => silah == Awm ? Math.Max(n, can) : Iki(silah) ? Math.Min(99, Math.Max(50, n)) : n;

        /// <summary>
        /// Hasarı uygular (sunucu/mac.js hasar ile aynı sıra: kask, yelek, keskin nişancı). tur: mermi, bicak, yumruk, patlama, dusme, bolge…; silah: vuran oyuncunun silahı (mermide).
        /// Dönen: canın azaldığı kadar.
        /// </summary>
        public static double Uygula(ref CanDurumu u, double n, string tur, bool kafa, string silah)
        {
            var K = SilahVeri.Kural; if (n <= 0) return 0; string oy = tur == "mermi" ? silah : "";
            if (u.Yarali) { u.Kan -= oy == Awm || Iki(oy) || tur == "kirmizi" ? 999 : n * SilahDegeri.Tam(K.yaraliCarpan); return n; }
            if (kafa && u.KaskDayanim > 0) { double h = n; n *= 1 - SilahDegeri.Tam(EsyaVeri.Kask(u.Kask).kes); u.KaskDayanim = Math.Max(0, u.KaskDayanim - h * SilahDegeri.Tam(K.kaskAsinma)); }
            if (u.Yelek > 0 && tur != "dusme" && tur != "bolge") { double a = Math.Min(u.Yelek, n * SilahDegeri.Tam(K.zirhPay)); u.Yelek -= a; n -= a; }
            n = Math.Min(Keskin(oy, n, u.Can), u.Can); u.Can -= n; return n;
        }
        /// <summary>Patlama: merkezden uzaklaştıkça azalır.</summary>
        public static double Patlama(double d, double r, double en) => d >= r ? 0 : en * Math.Pow(1 - d / r, SilahDegeri.Tam(SilahVeri.Kural.bombaUs));
        /// <summary>Yere çarpma hızından düşme hasarı (web/game.js dus); hız aşağı eksidir.</summary>
        public static double Dusme(double vy) => vy < -11 ? Math.Min(60, (-vy - 11) * 9) : 0;
    }

    /// <summary>Enerji barı ve iyileştirme süreleri (web/enerji.js, game.js useMed).</summary>
    public sealed class IyilesmeMotoru
    {
        /// <summary>Kullanılan eşya; yoksa null.</summary>
        public string Esya { get; private set; }
        public double Gecen { get; private set; }
        public double Sure { get; private set; }
        public double Enerji;

        /// <summary>Bu eşya şimdi işe yarar mı: can tavanın altında ya da enerji dolu değil (web/game.js kullanilir).</summary>
        public static bool Yarar(string k, double can, double enerji)
        {
            if (!EsyaVeri.Iyilestir(k, out var i)) return false; return i.can > 0 ? can < i.tavan : enerji <= 90;
        }
        public bool Basla(string k) { if (!EsyaVeri.Iyilestir(k, out var i)) return false; Esya = k; Gecen = 0; Sure = SilahDegeri.Tam(i.sure); return true; }
        public void Iptal() { Esya = null; Gecen = 0; }
        /// <summary>Bittiyse kullanılan eşyayı döndürür.</summary>
        public string Kare(double dt) { if (Esya == null) return null; Gecen += dt; if (Gecen < Sure) return null; string k = Esya; Iptal(); return k; }

        /// <summary>Eşyanın verdiği can (çevrim dışı).</summary>
        public static double Uygula(string k, double can) => EsyaVeri.Iyilestir(k, out var i) && i.can > 0 ? Math.Max(can, Math.Min(i.tavan, can + i.can)) : can;
        /// <summary>Enerji azalır, can yavaş dolar. Dönen: yeni can.</summary>
        public double EnerjiKare(double dt, double can)
        {
            if (Enerji <= 0) return can; double e = Enerji; Enerji = Math.Max(0, Enerji - dt * SilahDegeri.Tam(EsyaVeri.EnerjiAzal)); return Math.Min(100, can + CanSn(e) * dt);
        }
        public static double CanSn(double enerji) => enerji <= 0 ? 0 : enerji >= 90 ? .7 : enerji >= 60 ? .55 : enerji >= 20 ? .4 : .25;
        public static double Hiz(double enerji) => enerji >= 60 ? 1.06 : enerji >= 20 ? 1.03 : 1;
    }
}
