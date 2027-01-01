using System;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// Sunucunun 'duz' iletisi (kabul ettiğim son yer burası) ne zaman uygulanır. Hemen uygulamak doğrudur, iki durum dışında:
    /// hat takılıp yeni açıldıysa biriken paketler hız sınırına bir an takılır ve sunucu kendiliğinden yetişir, oyuncu boşuna geri çekilmesin;
    /// düzeltmeden sonra yoldaki eski paketler yüzünden gelen ikinci 'duz' da oyuncuyu bir daha geri çekmesin.
    /// </summary>
    public sealed class YerDuzeltme
    {
        const double TakilmaMs = 3000, SabirMs = 1100, UnutMs = 1000;
        double bekT = -1, sonDuz = -1e9, uygT = -1e9;
        public int Sayi { get; private set; }

        /// <param name="ms">Şimdi (AgSaat.Ms).</param>
        /// <param name="uzak">Benim yerimle sunucunun bildirdiği yer arası, metre.</param>
        /// <param name="yakin">Bu uzaklığa kadar sunucunun yetişmesi beklenir (yaya 8, araç 14 m).</param>
        /// <param name="takilma">Hattın en son takılıp açıldığı an (AgBaglanti.SonTakilma).</param>
        public bool Uygula(double ms, double uzak, double yakin, double takilma, int ping)
        {
            if (ms - uygT < Math.Max(250, Math.Min(900, ping + 150))) return false;
            if (ms - sonDuz > UnutMs) bekT = -1; sonDuz = ms;
            if (uzak < yakin && ms - takilma < TakilmaMs) { if (bekT < 0) bekT = ms; if (ms - bekT < SabirMs) return false; }
            bekT = -1; uygT = ms; Sayi++; return true;
        }
    }
}
