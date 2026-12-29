using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    /// <summary>Arka plandan ana iş parçacığına geçen tek olay.</summary>
    struct AgGelen
    {
        public enum Tur : byte { Acildi, Yazi, Ikili, Kapandi, Is }
        public Tur T;
        public AgHat Hat;
        public JsonBelge Belge;
        public byte[] Bayt;     // havuzdan; işlenince geri verilir
        public int Uz;
        public double Ms;       // paketin cihaza vardığı an (AgSaat.Ms)
        public Action Yap;
        public string Neden;
    }

    /// <summary>
    /// Tek WebSocket bağlantısı. Bağlanma, okuma, JSON çözme ve gönderme arka plandadır; sonuçlar kuyruğa yazılır
    /// (web'de bu işi ws-isci.js iş parçacığı yapar).
    /// </summary>
    sealed class AgHat
    {
        const int EnBuyuk = 8 * 1024 * 1024;
        struct Giden { public byte[] B; public int N; public bool Ikili; }

        readonly ClientWebSocket ws = new ClientWebSocket();
        readonly CancellationTokenSource iptal = new CancellationTokenSource();
        readonly ConcurrentQueue<Giden> giden = new ConcurrentQueue<Giden>();
        readonly SemaphoreSlim var_ = new SemaphoreSlim(0);
        readonly ConcurrentQueue<AgGelen> gelen;
        int bekleyen, kapandi;

        /// <summary>Henüz gönderilmemiş bayt (WebSocket.bufferedAmount karşılığı).</summary>
        public int Bekleyen => Volatile.Read(ref bekleyen);

        public AgHat(string adres, ConcurrentQueue<AgGelen> gelen)
        {
            this.gelen = gelen;
            ws.Options.KeepAliveInterval = TimeSpan.Zero; // canlılığı uygulamanın kendi ping'i ölçer
            Task.Run(() => Calis(new Uri(adres)));
        }

        async Task Calis(Uri adres)
        {
            string neden = "";
            try
            {
                await ws.ConnectAsync(adres, iptal.Token).ConfigureAwait(false);
                gelen.Enqueue(new AgGelen { T = AgGelen.Tur.Acildi, Hat = this, Ms = AgSaat.Ms });
                var g = Gonderici();
                neden = await Okuyucu().ConfigureAwait(false);
                iptal.Cancel();
                await g.ConfigureAwait(false);
            }
            catch (Exception e) { neden = e.GetBaseException().Message; }
            Kapat();
            gelen.Enqueue(new AgGelen { T = AgGelen.Tur.Kapandi, Hat = this, Neden = neden, Ms = AgSaat.Ms });
        }

        async Task<string> Okuyucu()
        {
            var b = ArrayPool<byte>.Shared.Rent(16384);
            int n = 0;
            try
            {
                while (true)
                {
                    if (n == b.Length)
                    {
                        if (n >= EnBuyuk) return "ileti çok büyük";
                        var y = ArrayPool<byte>.Shared.Rent(n * 2);
                        Buffer.BlockCopy(b, 0, y, 0, n);
                        ArrayPool<byte>.Shared.Return(b);
                        b = y;
                    }
                    var r = await ws.ReceiveAsync(new ArraySegment<byte>(b, n, b.Length - n), iptal.Token).ConfigureAwait(false);
                    if (r.MessageType == WebSocketMessageType.Close) return "sunucu kapattı (" + (int)(ws.CloseStatus ?? 0) + ")";
                    n += r.Count;
                    if (!r.EndOfMessage) continue;
                    double ms = AgSaat.Ms;
                    if (r.MessageType == WebSocketMessageType.Binary)
                    {
                        var k = ArrayPool<byte>.Shared.Rent(Math.Max(1, n));
                        Buffer.BlockCopy(b, 0, k, 0, n);
                        gelen.Enqueue(new AgGelen { T = AgGelen.Tur.Ikili, Hat = this, Bayt = k, Uz = n, Ms = ms });
                    }
                    else
                    {
                        JsonBelge j = null;
                        try { j = JsonBelge.Coz(b, 0, n); }
                        catch (FormatException) { } // bozuk ileti atlanır, hat sürer (net-vps.js onmessage)
                        if (j != null) gelen.Enqueue(new AgGelen { T = AgGelen.Tur.Yazi, Hat = this, Belge = j, Ms = ms });
                    }
                    n = 0;
                }
            }
            finally { ArrayPool<byte>.Shared.Return(b); }
        }

        async Task Gonderici()
        {
            try
            {
                while (true)
                {
                    await var_.WaitAsync(iptal.Token).ConfigureAwait(false);
                    while (giden.TryDequeue(out var p))
                    {
                        try { await ws.SendAsync(new ArraySegment<byte>(p.B, 0, p.N), p.Ikili ? WebSocketMessageType.Binary : WebSocketMessageType.Text, true, iptal.Token).ConfigureAwait(false); }
                        finally { Interlocked.Add(ref bekleyen, -p.N); ArrayPool<byte>.Shared.Return(p.B); }
                    }
                }
            }
            catch (Exception) { Kapat(); } // okuyucu da düşer ve kapanışı bildirir
        }

        /// <summary>Dizi havuzdan alınmış olmalı; gönderilince geri verilir.</summary>
        public void Gonder(byte[] b, int n, bool ikili)
        {
            if (Volatile.Read(ref kapandi) != 0) { ArrayPool<byte>.Shared.Return(b); return; }
            Interlocked.Add(ref bekleyen, n);
            giden.Enqueue(new Giden { B = b, N = n, Ikili = ikili });
            var_.Release();
        }

        /// <summary>Hattı hemen bırakır. Mobil ağda düzgün kapanış dakikalarca sürebilir, beklenmez.</summary>
        public void Kapat()
        {
            if (Interlocked.Exchange(ref kapandi, 1) != 0) return;
            try { iptal.Cancel(); } catch (ObjectDisposedException) { }
            ws.Abort();
            ws.Dispose();
        }
    }
}
