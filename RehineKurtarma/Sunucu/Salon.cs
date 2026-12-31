using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Rehine.Sunucu
{
    sealed class Oyuncu { public Hesap h; public int durum = -1; public readonly Dictionary<int, double> davet = new Dictionary<int, double>(); public string anahtar, ad; public int id; public Baglanti b; public Oda oda; public bool hazir; public Kisi kisi; public double koptu = -1, sohbetHak = 5; public int sesKanal = -1; }
    sealed class Oda { public int kod, zorluk; public bool gizli; public string sesOda; public readonly List<Oyuncu> o = new List<Oyuncu>(); public Mac mac; public double bitis; public Oyuncu Kurucu => o.Count > 0 ? o[0] : null; }

    /// <summary>Odalar, sohbet, ses jetonları ve maç döngüsü. Hepsi tek iş parçacığında döner.</summary>
    sealed class Salon
    {
        readonly Harita h; readonly Gezinme g; readonly List<Baglanti> bag = new List<Baglanti>(); readonly Dictionary<string, Oyuncu> oyuncu = new Dictionary<string, Oyuncu>(); readonly Dictionary<int, Oda> oda = new Dictionary<int, Oda>(); readonly List<Baglanti> yeni = new List<Baglanti>(); readonly Random r = new Random(); readonly Yazici y = new Yazici(); readonly Defter defter; readonly Dictionary<int, Oyuncu> noyla = new Dictionary<int, Oyuncu>(); readonly HashSet<int> listeBekle = new HashSet<int>(); readonly Dictionary<string, int> yeniHesap = new Dictionary<string, int>(); double saatlik; int tik;
        public readonly int encokBaglanti, encokOda, ipBasina; public volatile bool dur; double an; public double enUzun; readonly Stopwatch saat = Stopwatch.StartNew();
        public Salon(Harita h, Gezinme g, int baglanti = 400, int odaSayi = 60, int ip = 24, string veri = null) { defter = new Defter(veri); this.h = h; this.g = g; encokBaglanti = baglanti; encokOda = odaSayi; ipBasina = ip; }

        public async Task Dinle(int kapi)
        {
            Socket d; try { d = new Socket(AddressFamily.InterNetworkV6, SocketType.Stream, ProtocolType.Tcp) { DualMode = true }; d.Bind(new IPEndPoint(IPAddress.IPv6Any, kapi)); } catch (SocketException e) when (e.SocketErrorCode == SocketError.AddressFamilyNotSupported) { d = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp); d.Bind(new IPEndPoint(IPAddress.Any, kapi)); }
            d.Listen(128); while (!dur) { try { var s = await d.AcceptAsync(); Baglanti b; try { b = new Baglanti(s); } catch { s.Dispose(); continue; } lock (yeni) { if (yeni.Count > 100) { b.Kapat(); continue; } yeni.Add(b); } } catch (Exception e) { Console.WriteLine("dinleme: " + e.Message); await Task.Delay(200); } }
        }
        public void Dongu()
        {
            double sira = saat.Elapsed.TotalSeconds, rapor = 60;
            while (!dur)
            {
                double t = saat.Elapsed.TotalSeconds; if (t < sira) { Thread.Sleep(Math.Max(1, (int)((sira - t) * 1000))); continue; }
                sira += Kural.DT; if (t - sira > 1) sira = t; an = t; try { Adim(); } catch (Exception e) { Console.WriteLine("HATA: " + e); } double ms = (saat.Elapsed.TotalSeconds - t) * 1000; if (ms > enUzun) enUzun = ms;
                if (t > rapor) { rapor = t + 300; int m = 0; foreach (var x in oda.Values) if (x.mac != null) m++; Console.WriteLine($"oyuncu {oyuncu.Count}, oda {oda.Count}, maç {m}, en uzun adım {enUzun:0.0} ms, bellek {GC.GetTotalMemory(false) >> 20} MB"); enUzun = 0; }
            }
        }

        /// <summary>Kapanışta: döngü durunca kalan kayıtlar yazılır.</summary>
        public void Kaydet() => defter.Yaz(true);
        static int Hal_(Oyuncu o) => o == null || o.b == null ? 0 : o.oda == null ? 1 : o.oda.mac == null ? 2 : 3;
        void Arkadaslik()
        {
            if (++tik % 30 != 0) return; foreach (var o in oyuncu.Values) { int hl = Hal_(o); if (hl == o.durum) continue; o.durum = hl; foreach (int a in o.h.arkadas) listeBekle.Add(a); }
            foreach (int no in listeBekle) if (noyla.TryGetValue(no, out var o) && o.b != null) ArkadasYolla(o); listeBekle.Clear(); if (tik % 300 == 0) defter.Yaz(); if (an > saatlik) { saatlik = an + 3600; yeniHesap.Clear(); }
        }
        void ArkadasYolla(Oyuncu o)
        {
            var p = new Yazici().Yeni(Kod.Arkadaslar).I(o.id).B(o.h.arkadas.Count); foreach (int a in o.h.arkadas) { noyla.TryGetValue(a, out var x); p.I(a).Y(defter.No(a)?.ad ?? "?").B(Hal_(x)); } p.B(o.h.istek.Count); foreach (int a in o.h.istek) p.I(a).Y(defter.No(a)?.ad ?? "?"); o.b?.Yolla(p);
        }
        void Bilgi(int no, string s) { if (noyla.TryGetValue(no, out var o)) o.b?.Yolla(new Yazici().Yeni(Kod.Bilgi).Y(s)); }
        void ArkadasEt(Hesap a, Hesap b) { a.istek.Remove(b.no); b.istek.Remove(a.no); if (!a.arkadas.Contains(b.no)) a.arkadas.Add(b.no); if (!b.arkadas.Contains(a.no)) b.arkadas.Add(a.no); defter.Degisti(); listeBekle.Add(a.no); listeBekle.Add(b.no); Bilgi(a.no, b.ad + " artık arkadaşın"); Bilgi(b.no, a.ad + " artık arkadaşın"); }

        void Adim()
        {
            lock (yeni) { foreach (var b in yeni) { int ay = 0; foreach (var x in bag) if (x.ip == b.ip) ay++; if (bag.Count >= encokBaglanti || ay >= ipBasina) { b.Kapat(); continue; } bag.Add(b); b.Basla(); } yeni.Clear(); }
            long ms = Environment.TickCount64;
            for (int i = bag.Count - 1; i >= 0; i--)
            {
                var b = bag[i]; if (!b.kapali && ms - Volatile.Read(ref b.sonDuyulan) > (b.oyuncu == null ? 8000 : 20000)) b.Kapat();
                try { while (b.Al(out var v)) Isle(b, v); } catch (Exception e) when (e is FormatException || e is ArgumentException || e is IndexOutOfRangeException) { b.Kapat(); }
                if (b.kapali) { bag.RemoveAt(i); var o = b.oyuncu; if (o != null && o.b == b) { o.b = null; o.koptu = an; if (o.kisi != null) o.kisi.bagli = false; if (o.oda != null) OdaYolla(o.oda); } }
            }
            List<Oyuncu> git = null; foreach (var o in oyuncu.Values) { o.sohbetHak = Math.Min(5, o.sohbetHak + Kural.DT * .7); if (o.b == null && an - o.koptu > (o.oda?.mac != null ? 90 : 20)) (git ??= new List<Oyuncu>()).Add(o); }
            if (git != null) foreach (var o in git) { Cik(o); oyuncu.Remove(o.anahtar); noyla.Remove(o.id); foreach (int a in o.h.arkadas) listeBekle.Add(a); }
            Arkadaslik();
            foreach (var od in new List<Oda>(oda.Values)) if (od.mac != null) MacAdim(od);
        }
        void MacAdim(Oda od)
        {
            var m = od.mac; if (m.bitti) { if (an > od.bitis) { od.mac = null; foreach (var o in od.o) { o.kisi = null; o.hazir = false; } OdaYolla(od); } return; }
            m.Adim();
            foreach (var o in od.o) if (o.b != null && o.kisi != null) { if (m.olay.Count > 0) { AnlikDurum.OlayYaz(y, m.olay, o.kisi); if (y.n > 0) o.b.Yolla(y); } if (m.an % 2 == 0) { AnlikDurum.Yaz(y, m, o.kisi); o.b.Yolla(y); } }
            if (m.bitti) { od.bitis = an + 6; y.Yeni(Kod.MacBitti).B(m.kazandi ? 1 : 0).Y(m.sonuc).F(m.sure).B(m.Kurtulan).B(m.asker.Count); foreach (var k in m.asker) y.B(k.no).S(k.oldurme).B(k.kurtardi); Hepsine(od, y.Kopya()); }
        }
        void Hepsine(Oda od, byte[] v) { foreach (var o in od.o) o.b?.Yolla(v); }
        static string Temiz(string s, int boy) { var c = new System.Text.StringBuilder(); foreach (char k in s ?? "") if (k >= ' ' && k != '<' && k != '>' && !char.IsControl(k) && c.Length < boy) c.Append(k); return c.ToString().Trim(); }
        void Hata(Baglanti b, string s) => b.Yolla(new Yazici().Yeni(Kod.Hata).Y(s));

        void Isle(Baglanti b, byte[] v)
        {
            var r0 = new Okuyucu(v, 1, v.Length); var kod = (Kod)v[0]; var o = b.oyuncu;
            if (kod == Kod.Yokla) { b.Yolla(new Yazici().Yeni(Kod.YoklaYanit).U(r0.U())); return; }
            if (o == null)
            {
                if (kod != Kod.Merhaba) { b.Kapat(); return; } int surum = r0.S(); string ad = Temiz(r0.Y(), 16), an0 = r0.Y(); if (surum != Kural.SURUM) { Hata(b, "Oyunun sürümü sunucuyla uyuşmuyor. Güncelle."); b.SonunaKadar(); return; }
                if (an0.Length == 32 && oyuncu.TryGetValue(an0, out o)) { if (o.b != null) { o.b.oyuncu = null; o.b.Kapat(); } } else
                {
                    var he = defter.Bul(an0); if (he == null) { yeniHesap.TryGetValue(b.ip, out int kac); if (kac >= ipBasina * 4) { Hata(b, "Çok fazla yeni kayıt. Bir saat sonra dene."); b.SonunaKadar(); return; } yeniHesap[b.ip] = kac + 1; he = defter.Yeni(out an0); if (he == null) { Hata(b, "Sunucu dolu."); b.SonunaKadar(); return; } }
                    o = new Oyuncu { h = he, anahtar = an0, id = he.no, ad = he.ad }; oyuncu[an0] = o; noyla[o.id] = o;
                }
                if (ad.Length > 0) o.ad = ad; if (string.IsNullOrEmpty(o.ad)) o.ad = "Asker" + o.id; o.h.gorulen = Defter.Simdi; if (o.h.ad != o.ad) { o.h.ad = o.ad; foreach (int a in o.h.arkadas) listeBekle.Add(a); } defter.Degisti(); listeBekle.Add(o.id); o.b = b; b.oyuncu = o; o.koptu = -1; b.Yolla(y.Yeni(Kod.Hosgeldin).I(o.id).Y(o.anahtar).B(SesJetonu.Acik ? 1 : 0).S(oyuncu.Count));
                if (o.oda != null) { if (o.kisi != null && o.oda.mac != null) { o.kisi.bagli = true; o.kisi.kuyruk.Clear(); b.Yolla(Baslik(o.oda, o)); } OdaYolla(o.oda); } else Liste(b); return;
            }
            switch (kod)
            {
                case Kod.OdaListe: Liste(b); break;
                case Kod.OdaKur: { int z = r0.B(); bool gz = r0.B() != 0; if (o.oda != null) break; if (oda.Count >= encokOda) { Hata(b, "Sunucu dolu, biraz sonra dene."); break; } Gir(o, Kur(z, gz)); break; }
                case Kod.OdaGir: { int k = r0.I(); if (o.oda != null) break; if (!oda.TryGetValue(k, out var od)) Hata(b, "Oda bulunamadı."); else if (od.o.Count >= Kural.ENCOK_OYUNCU) Hata(b, "Oda dolu."); else if (od.mac != null) Hata(b, "Maç başlamış, bitince gir."); else Gir(o, od); break; }
                case Kod.HizliOyna: { if (o.oda != null) break; Oda en = null; foreach (var od in oda.Values) if (!od.gizli && od.mac == null && od.o.Count < Kural.ENCOK_OYUNCU && (en == null || od.o.Count > en.o.Count)) en = od; if (en == null) { if (oda.Count >= encokOda) { Hata(b, "Sunucu dolu, biraz sonra dene."); break; } en = Kur(1, false); } Gir(o, en); break; }
                case Kod.OdaCik: Cik(o); Liste(b); break;
                case Kod.ArkadasListe: ArkadasYolla(o); break;
                case Kod.ArkadasEkle:
                {
                    int no = r0.I(); if (o.sohbetHak < 1) { Hata(b, "Biraz yavaş."); break; } o.sohbetHak--; var h2 = defter.No(no); if (no == o.id) Hata(b, "Bu senin kodun."); else if (h2 == null) Hata(b, "Bu kodda bir oyuncu yok."); else if (o.h.arkadas.Contains(no)) Hata(b, h2.ad + " zaten arkadaşın.");
                    else if (o.h.arkadas.Count >= Defter.ARKADAS || h2.arkadas.Count >= Defter.ARKADAS) Hata(b, "Arkadaş listesi dolu."); else if (o.h.istek.Contains(no)) ArkadasEt(o.h, h2); else if (h2.istek.Contains(o.id)) Hata(b, "İstek zaten yollandı."); else if (h2.istek.Count >= Defter.ISTEK) Hata(b, "Bu oyuncunun istek kutusu dolu.");
                    else { h2.istek.Add(o.id); defter.Degisti(); listeBekle.Add(no); Bilgi(o.id, h2.ad + " kişisine istek yollandı"); Bilgi(no, o.ad + " arkadaşın olmak istiyor"); } break;
                }
                case Kod.ArkadasYanit: { int no = r0.I(); bool kabul = r0.B() != 0; if (!o.h.istek.Contains(no)) break; var h2 = defter.No(no); if (kabul && h2 != null) { if (o.h.arkadas.Count >= Defter.ARKADAS || h2.arkadas.Count >= Defter.ARKADAS) Hata(b, "Arkadaş listesi dolu."); else ArkadasEt(o.h, h2); } else { o.h.istek.Remove(no); defter.Degisti(); listeBekle.Add(o.id); } break; }
                case Kod.ArkadasSil: { int no = r0.I(); if (o.h.arkadas.Remove(no)) { defter.No(no)?.arkadas.Remove(o.id); defter.Degisti(); listeBekle.Add(no); listeBekle.Add(o.id); } break; }
                case Kod.ArkadasDavet:
                {
                    int no = r0.I(); if (!o.h.arkadas.Contains(no)) break; if (o.sohbetHak < 1) { Hata(b, "Biraz yavaş."); break; } o.sohbetHak--; noyla.TryGetValue(no, out var x); if (x == null || x.b == null) { Hata(b, "Arkadaşın çevrim dışı."); break; } if (x.oda?.mac != null) { Hata(b, x.ad + " şu an maçta."); break; } if (o.oda != null && x.oda == o.oda) { Hata(b, x.ad + " zaten odanda."); break; } if (o.oda?.mac != null) { Hata(b, "Maç sürerken davet edilemez."); break; }
                    if (o.oda == null) { if (oda.Count >= encokOda) { Hata(b, "Sunucu dolu, biraz sonra dene."); break; } Gir(o, Kur(1, true)); } if (o.oda.o.Count >= Kural.ENCOK_OYUNCU) { Hata(b, "Oda dolu."); break; } x.davet[o.oda.kod] = an + 60; x.b.Yolla(new Yazici().Yeni(Kod.DavetGeldi).I(o.id).Y(o.ad).I(o.oda.kod)); Bilgi(o.id, x.ad + " davet edildi"); break;
                }
                case Kod.DavetKabul: { int k = r0.I(); if (!o.davet.TryGetValue(k, out double bit) || bit < an) { Hata(b, "Davetin süresi doldu."); break; } o.davet.Remove(k); if (o.oda?.mac != null || (o.oda != null && o.oda.kod == k)) break; if (!oda.TryGetValue(k, out var od)) Hata(b, "Oda kapanmış."); else if (od.o.Count >= Kural.ENCOK_OYUNCU) Hata(b, "Oda dolu."); else if (od.mac != null) Hata(b, "Maç başlamış, bitince gir."); else { Cik(o); Gir(o, od); } break; }
                case Kod.Hazir: o.hazir = r0.B() != 0; if (o.oda != null) OdaYolla(o.oda); break;
                case Kod.Basla: { var od = o.oda; if (od == null || od.mac != null || od.Kurucu != o) break; bool hepsi = true; foreach (var x in od.o) if (x != o && !x.hazir && x.b != null) hepsi = false; if (!hepsi) { Hata(b, "Herkes hazır değil."); break; } MacBaslat(od); break; }
                case Kod.Girdi: { var gi = Paket.GirdiOku(r0); var k = o.kisi; if (k != null && o.oda?.mac != null && gi.no > k.sonGirdi && k.kuyruk.Count < 12) k.kuyruk.Enqueue(gi); break; }
                case Kod.Sohbet: { string m = Temiz(r0.Y(), 120); if (m.Length == 0) break; if (o.sohbetHak < 1) { Hata(b, "Çok hızlı yazıyorsun."); break; } o.sohbetHak--; var p = new Yazici().Yeni(Kod.SohbetGeldi).I(o.id).Y(o.ad).Y(m).Kopya(); if (o.oda != null) Hepsine(o.oda, p); else foreach (var x in oyuncu.Values) if (x.oda == null) x.b?.Yolla(p); break; }
                case Kod.Ifade: { int f = r0.B(); if (o.oda == null || f > 7 || o.sohbetHak < .5) break; o.sohbetHak -= .5; Hepsine(o.oda, new Yazici().Yeni(Kod.IfadeGeldi).I(o.id).B(o.kisi != null ? o.kisi.no : 255).B(f).Kopya()); break; }
                case Kod.SesIste: { if (!SesJetonu.Acik) { b.Yolla(y.Yeni(Kod.SesJeton).B(255).Y("").Y("")); break; } if (o.sohbetHak < .4) break; o.sohbetHak -= .4; bool od = o.oda != null; b.Yolla(y.Yeni(Kod.SesJeton).B(od ? 1 : 0).Y(SesJetonu.Url).Y(SesJetonu.Uret("rk-" + o.id, o.ad, od ? o.oda.sesOda : "rk-lobi"))); break; }   // oda adını telefon seçemez: hangi odadaysa ona girer
                default: b.Kapat(); break;
            }
        }
        Oda Kur(int z, bool gizli) { int k; do k = r.Next(1000, 10000); while (oda.ContainsKey(k)); var od = new Oda { kod = k, zorluk = Math.Min(2, z), gizli = gizli, sesOda = "rk-" + k + "-" + Convert.ToHexString(RandomNumberGenerator.GetBytes(5)) }; oda[k] = od; return od; }
        void Gir(Oyuncu o, Oda od) { od.o.Add(o); o.oda = od; o.hazir = false; OdaYolla(od); }
        void Cik(Oyuncu o)
        {
            var od = o.oda; if (od == null) return; if (o.kisi != null && od.mac != null) { var k = o.kisi; k.bagli = false; k.hak = 0; k.kuyruk.Clear(); od.mac.Ayril(k); }
            od.o.Remove(o); o.oda = null; o.kisi = null; o.hazir = false; if (od.o.Count == 0) oda.Remove(od.kod); else OdaYolla(od);
        }
        void OdaYolla(Oda od) { var p = new Yazici().Yeni(Kod.Oda).I(od.kod).B(od.zorluk).B(od.mac != null ? 1 : 0).B(od.gizli ? 1 : 0).B(od.o.Count); foreach (var x in od.o) p.I(x.id).Y(x.ad).B(x.hazir ? 1 : 0).B(x == od.Kurucu ? 1 : 0).B(x.b != null ? 1 : 0); Hepsine(od, p.Kopya()); }
        void Liste(Baglanti b) { var p = new Yazici().Yeni(Kod.Odalar); var l = new List<Oda>(); foreach (var od in oda.Values) if (!od.gizli && l.Count < 40) l.Add(od); p.S(oyuncu.Count).B(l.Count); foreach (var od in l) p.I(od.kod).Y(od.Kurucu.ad).B(od.o.Count).B(od.zorluk).B(od.mac != null ? 1 : 0); b.Yolla(p); }
        byte[] Baslik(Oda od, Oyuncu o) { var m = od.mac; var p = new Yazici().Yeni(Kod.MacBasla).B(o.kisi.no).B(od.zorluk).B(m.hepsi.Count); foreach (var k in m.hepsi) { int id = 0; foreach (var x in od.o) if (x.kisi == k) id = x.id; p.B(k.no).B((byte)k.tur).B(k.gorunus).Y(k.ad).I(id); } return p.Kopya(); }
        void MacBaslat(Oda od)
        {
            for (int i = od.o.Count - 1; i >= 0; i--) if (od.o[i].b == null) { var x = od.o[i]; od.o.RemoveAt(i); x.oda = null; }
            var ad = new string[od.o.Count]; for (int i = 0; i < ad.Length; i++) ad[i] = od.o[i].ad; od.mac = new Mac(h, g, ad, od.zorluk, r.Next()); for (int i = 0; i < ad.Length; i++) od.o[i].kisi = od.mac.asker[i]; foreach (var o in od.o) o.b.Yolla(Baslik(od, o)); OdaYolla(od);
        }
    }
}
