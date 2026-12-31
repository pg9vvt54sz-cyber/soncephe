using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;

namespace Rehine
{
    /// <summary>Oyunun sunucuyla konuştuğu yol. Çevrimiçi TCP ya da tek başına oynarken telefonun içindeki maç.</summary>
    public interface IKanal { bool Acik { get; } string Hata { get; } void Yolla(Yazici y); bool Al(out byte[] v); void Guncelle(float dt); void Kapat(); }

    /// <summary>Kendi sunucuna doğrudan TCP bağlantısı. Tarayıcı ya da web isteği kullanmaz.</summary>
    public sealed class TcpKanal : IKanal
    {
        TcpClient c; readonly ConcurrentQueue<byte[]> gelen = new ConcurrentQueue<byte[]>(); readonly BlockingCollection<byte[]> giden = new BlockingCollection<byte[]>(600); volatile bool kapali, acik; volatile string hata = ""; public bool Acik => acik && !kapali; public bool Bitti => kapali; public string Hata => hata; float sonra;
        public TcpKanal(string adres, int kapi) { new Thread(() => Baglan(adres, kapi)) { IsBackground = true, Name = "ag" }.Start(); }
        void Baglan(string adres, int kapi)
        {
            try
            {
                c = new TcpClient(AddressFamily.InterNetworkV6); c.Client.DualMode = true; c.NoDelay = true;
            }
            catch { c = new TcpClient(AddressFamily.InterNetwork) { NoDelay = true }; }
            try
            {
                var i = c.BeginConnect(adres, kapi, null, null); if (!i.AsyncWaitHandle.WaitOne(8000)) throw new TimeoutException(); c.EndConnect(i); acik = true; new Thread(Yaz) { IsBackground = true, Name = "ag-yaz" }.Start(); Oku(c.GetStream());
            }
            catch (Exception) { hata = acik ? "Bağlantı koptu" : "Sunucuya ulaşılamadı"; }
            Kapat();
        }
        void Oku(NetworkStream s)
        {
            var bas = new byte[2]; while (!kapali) { Tam(s, bas, 0, 2); int l = bas[0] | bas[1] << 8; if (l < 3) throw new FormatException(); var v = new byte[l - 2]; Tam(s, v, 0, l - 2); gelen.Enqueue(v); }
        }
        static void Tam(NetworkStream s, byte[] b, int p, int n) { while (n > 0) { int k = s.Read(b, p, n); if (k <= 0) throw new SocketException(); p += k; n -= k; } }
        void Yaz() { try { var s = c.GetStream(); foreach (var v in giden.GetConsumingEnumerable()) s.Write(v, 0, v.Length); } catch (Exception) { if (hata == "") hata = "Bağlantı koptu"; Kapat(); } }
        public void Yolla(Yazici y) { if (!kapali) { try { giden.TryAdd(y.Kopya()); } catch (InvalidOperationException) { } } }
        public bool Al(out byte[] v) => gelen.TryDequeue(out v);
        public void Guncelle(float dt) { if (Acik && (sonra -= dt) < 0) { sonra = 2; Yolla(new Yazici().Yeni(Kod.Yokla).U((uint)Environment.TickCount)); } }
        public void Kapat() { if (kapali) return; kapali = true; if (hata == "") hata = "Bağlantı kapandı"; try { giden.CompleteAdding(); } catch (ObjectDisposedException) { } try { if (c != null) c.Close(); } catch (Exception) { } }
    }

    /// <summary>Tek başına: sunucunun aynısı telefonda çalışır; iletiler aynı biçimdedir.</summary>
    public sealed class YerelKanal : IKanal
    {
        readonly Queue<byte[]> gelen = new Queue<byte[]>(); readonly Mac m; readonly Kisi ben; float t; readonly Yazici y = new Yazici(); public bool Acik => true; public string Hata => ""; public bool durdur;
        public YerelKanal(string ad, int zorluk)
        {
            m = new Mac(Varlik.harita, Varlik.gezinme, new[] { ad }, zorluk, Environment.TickCount); ben = m.asker[0]; var p = new Yazici().Yeni(Kod.MacBasla).B(ben.no).B(zorluk).B(m.hepsi.Count); foreach (var k in m.hepsi) p.B(k.no).B((byte)k.tur).B(k.gorunus).Y(k.ad).I(k == ben ? 1 : 0); Ver(p);
        }
        void Ver(Yazici p) { p.Kapat(); var v = new byte[p.n - 2]; Buffer.BlockCopy(p.b, 2, v, 0, v.Length); gelen.Enqueue(v); }
        public void Yolla(Yazici p)
        {
            p.Kapat(); var o = new Okuyucu(p.b, 3, p.n); switch ((Kod)p.b[2]) { case Kod.Girdi: if (ben.kuyruk.Count < 12) ben.kuyruk.Enqueue(Paket.GirdiOku(o)); break; case Kod.Ifade: Ver(new Yazici().Yeni(Kod.IfadeGeldi).I(1).B(ben.no).B(o.B())); break; case Kod.Sohbet: Ver(new Yazici().Yeni(Kod.SohbetGeldi).I(1).Y(ben.ad).Y(o.Y())); break; }
        }
        public bool Al(out byte[] v) { if (gelen.Count > 0) { v = gelen.Dequeue(); return true; } v = null; return false; }
        public void Guncelle(float dt)
        {
            if (durdur || m.bitti) return; t = Math.Min(t + dt, .2f); while (t >= Kural.DT)
            {
                t -= Kural.DT; m.Adim(); if (m.olay.Count > 0) { AnlikDurum.OlayYaz(y, m.olay, ben); if (y.n > 0) Ver(y); } if (m.an % 2 == 0) { AnlikDurum.Yaz(y, m, ben); Ver(y); }
                if (m.bitti) { var p = new Yazici().Yeni(Kod.MacBitti).B(m.kazandi ? 1 : 0).Y(m.sonuc).F(m.sure).B(m.Kurtulan).B(1).B(ben.no).S(ben.oldurme).B(ben.kurtardi); Ver(p); }
            }
        }
        public void Kapat() { }
    }
}
