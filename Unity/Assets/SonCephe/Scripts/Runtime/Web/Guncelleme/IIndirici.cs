using System;
using System.Threading;
using System.Threading.Tasks;

namespace SonCephe.Web.Guncelleme
{
    /// <summary>İnen baytları alan taraf. Çağrılar tek dosya için hep sırayladır.</summary>
    public interface IIndirmeAlici
    {
        /// <summary>Yanıt başlığı geldi. aralikBasi: 206 yanıtında Content-Range başlangıcı, yoksa -1. false: gövde istenmiyor.</summary>
        bool Basla(int durum, long aralikBasi);
        /// <summary>false: indirme kesilsin.</summary>
        bool Veri(byte[] b, int n);
    }

    /// <summary>
    /// HTTP istemcisi. Oyunda UnityWebRequest (UnityIndirici), testte HttpClient. bas &gt; 0 ise "Range: bytes=bas-" ister.
    /// Bağlantı hatasında istisna atar; HTTP durumu hata olsa da istisna atmaz (alıcıya bildirir).
    /// </summary>
    public interface IIndirici
    {
        Task Al(string adres, long bas, IIndirmeAlici alici, CancellationToken dur);
    }

    /// <summary>Küçük metin (içerik listesi) toplayan alıcı.</summary>
    public sealed class MetinAlici : IIndirmeAlici
    {
        readonly System.IO.MemoryStream _m = new System.IO.MemoryStream();
        readonly long _sinir;
        public int Durum { get; private set; }
        public bool Tasti { get; private set; }
        public MetinAlici(long sinir) { _sinir = sinir; }
        public bool Basla(int durum, long aralikBasi) { Durum = durum; _m.SetLength(0); return durum == 200; }
        public bool Veri(byte[] b, int n) { if (_m.Length + n > _sinir) { Tasti = true; return false; } _m.Write(b, 0, n); return true; }
        public byte[] Bayt => _m.ToArray();
    }
}
