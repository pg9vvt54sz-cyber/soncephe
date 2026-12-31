using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Sockets;
using System.Threading;

namespace Rehine.Sunucu
{
    /// <summary>Gerçek TCP üzerinden deneme: telefonlar gibi bağlanır, oda kurar, maça girer, tahmin hesabını sunucuyla karşılaştırır.</summary>
    static class AgDeneme
    {
        sealed class Tel
        {
            public TcpClient c; public string ad, anahtar = ""; public int id, kod, uye, ben = -1; public bool macta, bitti; public string hata = ""; public readonly AnlikDurum a = new AnlikDurum(); readonly byte[] b = new byte[70000]; int n; public long alinan; public int anlik, olay, sohbet; public string jeton = ""; public int kanal = -1; public float enFark; uint no; public readonly List<(Girdi g, HareketDurum d)> gecmis = new List<(Girdi, HareketDurum)>(); HareketDurum t; bool basladi; readonly Harita h; readonly List<Olay> ol = new List<Olay>();
            public Tel(Harita h, string ad, int kapi) { this.h = h; this.ad = ad; Baglan(kapi); }
            public void Baglan(int kapi) { c?.Close(); n = 0; c = new TcpClient("127.0.0.1", kapi) { NoDelay = true }; basladi = false; gecmis.Clear(); Y(new Yazici().Yeni(Kod.Merhaba).S(Kural.SURUM).Y(ad).Y(anahtar)); }
            public void Y(Yazici y) { var v = y.Kopya(); c.GetStream().Write(v, 0, v.Length); }
            public void Oku()
            {
                var s = c.GetStream(); while (c.Available > 0) { int k = s.Read(b, n, b.Length - n); if (k <= 0) break; n += k; alinan += k; int p = 0; while (n - p >= 3) { int l = b[p] | b[p + 1] << 8; if (n - p < l) break; Isle(b[p + 2], new Okuyucu(b, p + 3, p + l)); p += l; } Buffer.BlockCopy(b, p, b, 0, n - p); n -= p; }
            }
            void Isle(byte kod0, Okuyucu o)
            {
                switch ((Kod)kod0)
                {
                    case Kod.Hosgeldin: id = o.I(); anahtar = o.Y(); break;
                    case Kod.Oda: kod = o.I(); o.B(); o.B(); o.B(); uye = o.B(); break;
                    case Kod.MacBasla: ben = o.B(); macta = true; break;
                    case Kod.SohbetGeldi: sohbet++; break;
                    case Kod.SesJeton: kanal = o.B(); o.Y(); jeton = o.Y(); break;
                    case Kod.Hata: hata = o.Y(); break;
                    case Kod.MacBitti: bitti = true; break;
                    case Kod.Olaylar: ol.Clear(); AnlikDurum.OlayOku(o, ol); olay += ol.Count; if (!o.Bitti) throw new Exception("olay artığı"); break;
                    case Kod.Anlik:
                        a.Oku(o); anlik++; if (!o.Bitti) throw new Exception("anlık artığı"); if (a.hal != Hal.Saglam) { basladi = false; gecmis.Clear(); return; }
                        if (!basladi) { t = a.h; basladi = true; gecmis.Clear(); return; }
                        while (gecmis.Count > 0 && gecmis[0].g.no < a.sonGirdi) gecmis.RemoveAt(0);
                        if (gecmis.Count > 0 && gecmis[0].g.no == a.sonGirdi) { float f = V3.Uzaklik(gecmis[0].d.p, a.h.p); if (f > enFark) enFark = f; if (f > .01f) { t = a.h; for (int i = 1; i < gecmis.Count; i++) { Hareket.Adim(ref t, gecmis[i].g, h, Kural.DT); gecmis[i] = (gecmis[i].g, t); } } }
                        break;
                }
            }
            public void Oyna(int adim)
            {
                var g = Paket.Yuvarla(new Girdi { no = ++no, iz = 127, ix = (sbyte)(Mat.Sin(adim * .05f + id) * 60), yaw = (adim * 1.3f + id * 70) % 360, tus = (adim / 40 % 3 == 0 ? Tus.Kos : 0) | (adim % 90 < 20 ? Tus.Ates : 0) | (adim % 170 == 5 ? Tus.Zipla : 0) | (adim % 400 == 9 ? Tus.Bomba : 0), bomba = (BombaTur)(adim / 400 % 3), gorulenAn = a.an });
                if (basladi) { Hareket.Adim(ref t, g, h, Kural.DT); gecmis.Add((g, t)); } var y = new Yazici().Yeni(Kod.Girdi); Paket.Yaz(y, g); Y(y);
            }
        }
        public static int Calistir(Harita h, Gezinme g, int odaSayi, int sn)
        {
            const int KP = 17777; var s = new Salon(h, g, 600, 100, 600); _ = s.Dinle(KP); new Thread(s.Dongu) { IsBackground = true }.Start(); Thread.Sleep(200); int hata = 0; void Bak(bool d, string m) { Console.WriteLine((d ? "  tamam  " : "  HATA   ") + m); if (!d) hata++; }
            var hep = new List<Tel>(); void Bekle(int ms) { var w = Stopwatch.StartNew(); while (w.ElapsedMilliseconds < ms) { foreach (var t in hep) t.Oku(); Thread.Sleep(5); } }
            for (int i = 0; i < odaSayi * 5; i++) hep.Add(new Tel(h, "Tel" + i, KP)); Bekle(400); Bak(hep.TrueForAll(t => t.id > 0), $"{hep.Count} telefon bağlandı");
            for (int i = 0; i < odaSayi; i++) hep[i * 5].Y(new Yazici().Yeni(Kod.OdaKur).B(i % 3).B(i == 0 ? 1 : 0)); Bekle(300); Bak(hep[0].kod >= 1000, "oda kuruldu, kod " + hep[0].kod);
            for (int i = 0; i < odaSayi; i++) for (int j = 1; j < 5; j++) hep[i * 5 + j].Y(new Yazici().Yeni(Kod.OdaGir).I(hep[i * 5].kod)); Bekle(300); Bak(hep[0].uye == 5, "kodla giriş: odada " + hep[0].uye + " kişi");
            hep[0].Y(new Yazici().Yeni(Kod.Sohbet).Y("selam <b>tim</b>")); hep[2].Y(new Yazici().Yeni(Kod.SesIste)); Bekle(200); Bak(hep[4].sohbet == 1 && (odaSayi < 2 || hep[5].sohbet == 0), "oda sohbeti yalnız kendi odasına gitti"); Bak(SesJetonu.Acik ? hep[2].kanal == 1 && hep[2].jeton.Split('.').Length == 3 : hep[2].kanal == 255, "ses jetonu: " + (SesJetonu.Acik ? "üretildi" : "LiveKit anahtarı yok, 'kapalı' yanıtı geldi"));
            hep[0].Y(new Yazici().Yeni(Kod.Basla)); Bekle(150); Bak(hep[0].hata.Contains("hazır"), "herkes hazır olmadan başlamıyor"); foreach (var t in hep) t.Y(new Yazici().Yeni(Kod.Hazir).B(1)); Bekle(200); for (int i = 0; i < odaSayi; i++) hep[i * 5].Y(new Yazici().Yeni(Kod.Basla)); Bekle(500); Bak(hep.TrueForAll(t => t.macta), "bütün odalarda maç başladı"); foreach (var t in hep) t.alinan = 0;
            var w2 = Stopwatch.StartNew(); int ad = 0; bool kop = false; long cpu0 = (long)Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds; while (w2.Elapsed.TotalSeconds < sn) { while (ad < w2.Elapsed.TotalSeconds * 30) { ad++; foreach (var t in hep) t.Oyna(ad); } foreach (var t in hep) t.Oku(); if (!kop && w2.Elapsed.TotalSeconds > sn * .75) { kop = true; hep[1].macta = false; hep[1].Baglan(KP); } Thread.Sleep(3); }
            long cpu = (long)Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds - cpu0; float ef = 0; long ab = 0; int az = 9999; foreach (var t in hep) { ef = Math.Max(ef, t.enFark); ab += t.alinan; az = Math.Min(az, t.anlik); }
            Bak(hep[1].macta, "kopan telefon aynı askere geri bağlandı"); Bak(az > sn * 15 * .85, $"anlık görüntü sayısı en az {az} ({sn} sn)"); Bak(ef < .35f, $"tahmin ile sunucu arasındaki en büyük fark {ef:0.000} m"); Console.WriteLine($"  telefon başına {ab / hep.Count / sn / 1024.0:0.0} KB/sn, sunucu+deneme işlemci %{cpu / 10.0 / sn:0} (tek çekirdek), en uzun adım {s.enUzun:0.0} ms");
            hep[0].Y(new Yazici().Yeni(Kod.OdaCik)); Bekle(300); Bak(hep[3].uye == 4, "çıkan oyuncu odadan düştü"); var kotu = new TcpClient("127.0.0.1", KP); kotu.GetStream().Write(new byte[] { 255, 255, 9, 9, 9, 9 }, 0, 6); var kotu2 = new TcpClient("127.0.0.1", KP); kotu2.GetStream().Write(new byte[] { 4, 0, 99, 1 }, 0, 4); Bekle(400); int o1 = -1; try { kotu.ReceiveTimeout = 500; o1 = kotu.GetStream().Read(new byte[8], 0, 8); } catch { o1 = 0; } Bak(o1 == 0 && hep[7 % hep.Count].c.Connected, "bozuk veri yollayan bağlantı kapatıldı, sunucu ayakta"); int once = hep[2].anlik; Bekle(500); Bak(hep[2].anlik > once, "maç sürüyor"); Console.WriteLine(hata == 0 ? "BÜTÜN AĞ DENEMELERİ GEÇTİ" : hata + " HATA"); return hata;
        }
    }
}
