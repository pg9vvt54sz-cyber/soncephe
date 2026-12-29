using System;
using System.Buffers;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    /// <summary>
    /// Sunucu adresi. Tek adresten hem HTTP (/api/) hem WebSocket (/ws) yolu çıkar.
    /// Şifresiz adres (http, ws) yalnız geliştirme yapılarında kabul edilir.
    /// </summary>
    public readonly struct AgAdres
    {
        public readonly string Api, Ws;
        AgAdres(string api, string ws) { Api = api; Ws = ws; }

        public static bool Coz(string s, bool sifresizOlur, out AgAdres a, out string neden)
        {
            a = default;
            neden = "";
            s = (s ?? "").Trim().TrimEnd('/');
            if (s.Length == 0) { neden = "Sunucu adresi yok"; return false; }
            if (s.EndsWith("/ws", StringComparison.Ordinal)) s = s.Substring(0, s.Length - 3);
            if (!Uri.TryCreate(s, UriKind.Absolute, out var u) || u.Host.Length == 0) { neden = "Sunucu adresi geçersiz"; return false; }
            bool guvenli = u.Scheme == "https" || u.Scheme == "wss";
            if (!guvenli && u.Scheme != "http" && u.Scheme != "ws") { neden = "Sunucu adresi geçersiz"; return false; }
            if (!guvenli && !sifresizOlur) { neden = "Şifresiz sunucu adresi yalnız geliştirme yapısında kullanılabilir"; return false; }
            string kok = u.Authority + u.AbsolutePath.TrimEnd('/');
            a = new AgAdres((guvenli ? "https://" : "http://") + kok + "/api/", (guvenli ? "wss://" : "ws://") + kok + "/ws");
            return true;
        }
    }

    /// <summary>Hesap istekleri (sunucu/hesap.js, /api/...). Yanıt ana iş parçacığında döner.</summary>
    public sealed class AgHttp
    {
        static readonly HttpClient H = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
        readonly Action<Action> anada;
        public string Kok;

        public AgHttp(Action<Action> anada) { this.anada = anada; }

        /// <param name="govde">null ise GET, doluysa JSON gövdeli POST.</param>
        public Task<JsonDeger> Cagir(string ad, Ileti govde, int sureMs = 12000)
        {
            var s = new TaskCompletionSource<JsonDeger>();
            byte[] b = null;
            int n = 0;
            if (govde != null) b = govde.Ek("uyg", 1).Bitir(out n); // uygulama: yenileme anahtarı çerez yerine gövdede döner
            if (string.IsNullOrEmpty(Kok))
            {
                if (b != null) ArrayPool<byte>.Shared.Return(b);
                return Task.FromException<JsonDeger>(new AgHata(AgHata.Yok, "Sunucu adresi yok"));
            }
            string adres = Kok + ad;
            Task.Run(async () =>
            {
                JsonDeger v = default;
                AgHata h = null;
                try { v = await Istek(adres, b, n, sureMs).ConfigureAwait(false); }
                catch (AgHata e) { h = e; }
                catch (Exception) { h = new AgHata(AgHata.Yok, "Sunucuya ulaşılamadı"); }
                finally { if (b != null) ArrayPool<byte>.Shared.Return(b, true); } // gövdede şifre olabilir: dizi temizlenir
                anada(() => { if (h != null) s.TrySetException(h); else s.TrySetResult(v); });
            });
            return s.Task;
        }

        static async Task<JsonDeger> Istek(string adres, byte[] b, int n, int sureMs)
        {
            using (var iptal = new CancellationTokenSource(sureMs))
            using (var i = new HttpRequestMessage(b == null ? HttpMethod.Get : HttpMethod.Post, adres))
            {
                if (b != null)
                {
                    i.Content = new ByteArrayContent(b, 0, n);
                    i.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                }
                using (var r = await H.SendAsync(i, iptal.Token).ConfigureAwait(false))
                {
                    var c = await r.Content.ReadAsByteArrayAsync().ConfigureAwait(false);
                    JsonDeger v;
                    try { v = JsonBelge.Coz(c, 0, c.Length).Kok; }
                    catch (FormatException) { throw new AgHata(AgHata.Yok, "Sunucu yanıt vermedi", (int)r.StatusCode); }
                    if (r.IsSuccessStatusCode) return v;
                    int d = (int)r.StatusCode;
                    string mesaj = v["msj"].Metin();
                    var h = new AgHata(d >= 500 && mesaj.Length == 0 ? AgHata.Yok : v["hata"].Metin("hata"), mesaj, d);
                    if (v["ban"].Var) { h.BanBitis = v["ban"]["bit"].Uzun(); h.BanNeden = v["ban"]["neden"].Metin(); }
                    throw h;
                }
            }
        }
    }
}
