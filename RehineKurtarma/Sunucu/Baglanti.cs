using System;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Rehine.Sunucu
{
    /// <summary>Bir telefonun TCP bağlantısı. Okuma ve yazma kendi işinde yürür; oyun tek iş parçacığında kalır.</summary>
    sealed class Baglanti
    {
        static int sayac = 1000; public readonly int id = Interlocked.Increment(ref sayac); readonly Socket s; public readonly string ip; readonly Channel<byte[]> cikis = Channel.CreateBounded<byte[]>(new BoundedChannelOptions(400) { SingleReader = true });
        public readonly ConcurrentQueue<byte[]> gelen = new ConcurrentQueue<byte[]>(); public volatile bool kapali; public long sonDuyulan = Environment.TickCount64; public Oyuncu oyuncu; int kuyrukta; public long giden;
        public Baglanti(Socket s) { this.s = s; s.NoDelay = true; ip = ((IPEndPoint)s.RemoteEndPoint).Address.MapToIPv6().ToString(); }
        public void Basla() { _ = Task.Run(Oku); _ = Task.Run(Yaz); }
        async Task Oku()
        {
            var b = new byte[4096]; int n = 0;
            try
            {
                while (!kapali)
                {
                    int k = await s.ReceiveAsync(new Memory<byte>(b, n, b.Length - n), SocketFlags.None); if (k <= 0) break; n += k; int p = 0; Volatile.Write(ref sonDuyulan, Environment.TickCount64);
                    while (n - p >= 3) { int l = b[p] | b[p + 1] << 8; if (l < 3 || l > 1500) { Kapat(); return; } if (n - p < l) break; if (Interlocked.Increment(ref kuyrukta) > 300) { Kapat(); return; } gelen.Enqueue(b.AsSpan(p + 2, l - 2).ToArray()); p += l; }
                    if (p > 0) { Buffer.BlockCopy(b, p, b, 0, n - p); n -= p; }
                }
            }
            catch { }
            Kapat();
        }
        async Task Yaz() { try { await foreach (var v in cikis.Reader.ReadAllAsync()) { int p = 0; while (p < v.Length) { int k = await s.SendAsync(new ReadOnlyMemory<byte>(v, p, v.Length - p), SocketFlags.None); if (k <= 0) { Kapat(); return; } p += k; } } } catch { } Kapat(); }
        public bool Al(out byte[] v) { if (!gelen.TryDequeue(out v)) return false; Interlocked.Decrement(ref kuyrukta); return true; }
        public void Yolla(byte[] v) { if (kapali) return; giden += v.Length; if (!cikis.Writer.TryWrite(v)) Kapat(); }   // yetişemeyen bağlantı kapanır, oyuncu yeniden bağlanır
        public void Yolla(Yazici y) => Yolla(y.Kopya());
        /// <summary>Kuyruktakiler gittikten sonra kapanır.</summary>
        public void SonunaKadar() => cikis.Writer.TryComplete();
        public void Kapat() { if (kapali) return; kapali = true; cikis.Writer.TryComplete(); try { s.Shutdown(SocketShutdown.Both); } catch { } try { s.Dispose(); } catch { } }
    }
}
