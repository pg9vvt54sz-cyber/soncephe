using System;
using System.Collections.Generic;

namespace Rehine
{
    /// <summary>Bir kişinin ağdan gelen görünümü.</summary>
    public struct Gorunum { public byte no; public Tur tur; public Hal hal; public V3 p; public float yaw, pitch, yana; public Durus durus; public bool kosuyor, yerde, nisan, dolum; public SilahNo silah; public byte etki; public float can; }

    /// <summary>Maçın telefona gönderilen anlık hâli. Kendi hareketi tam duyarlıkla gider (telefondaki tahmin bununla düzeltilir).</summary>
    public sealed class AnlikDurum
    {
        public uint an, sonGirdi; public byte ben; public HareketDurum h; public Hal hal; public float can, kask, yelek, kanama, dogus, iyiles, dolum, etkilesim, bekle, tetik; public int etkiHedef, ilkyardim, hak, oldurme; public SilahNo silah;
        public readonly int[] mermi = new int[3], yedek = new int[3], bomba = new int[3]; public AracDurum arac; public float aracCan; public int surucu; public int dusman, kurtulan; public V3 kurtarma;
        public readonly List<Ucus> ucus = new List<Ucus>(); public int ucusNo, ucusSira; public readonly List<Gorunum> kisi = new List<Gorunum>(80);
        public float Sure => an * Kural.DT;

        static Gorunum Gor(Kisi k) => new Gorunum { no = k.no, tur = k.tur, hal = k.hal, p = k.h.p, yaw = k.h.yaw, pitch = k.h.pitch, yana = k.h.yana, durus = k.h.durus, kosuyor = k.h.kosuyor, yerde = k.h.yerde, nisan = k.tur == Tur.Asker ? (k.son.tus & Tus.Nisan) != 0 : k.farkinda >= 1, dolum = k.dolum > 0, silah = k.silah, etki = (byte)(k.etkilesim > 0 ? 1 : k.iyiles > 0 ? 2 : k.tur == Tur.Terorist && k.suphe ? 3 : 0), can = k.can };

        public static void Yaz(Yazici y, Mac m, Kisi b)
        {
            y.Yeni(Kod.Anlik).U(m.an).U(b.sonGirdi).B(b.no).F(b.h.p.x).F(b.h.p.y).F(b.h.p.z).F(b.h.v.x).F(b.h.v.y).F(b.h.v.z).F(b.h.yana).F(b.h.ziplamaSoguma).B((byte)b.h.durus | (b.h.yerde ? 4 : 0)).B((byte)b.hal);
            y.B((int)Mat.Kis(b.can + .99f, 0, 100)).B((int)b.kask).B((int)b.yelek).M(b.kanama).M(b.dogus).M(b.iyiles).M(b.dolum).M(b.etkilesim).F(b.bekle).F(b.tetik).B(b.etkiHedef).B(b.ilkyardim).B(b.hak).S(b.oldurme).B((byte)b.silah); for (int i = 0; i < 3; i++) y.S(b.mermi[i]).S(b.yedek[i]).B(b.bomba[i]);
            y.F(m.arac.p.x).F(m.arac.p.y).F(m.arac.p.z).F(m.arac.yaw).F(m.arac.hiz).F(m.arac.direksiyon).S((int)Math.Ceiling(m.aracCan)).B(m.surucu).B(m.Dusman).B(m.Kurtulan).P(m.kurtarma);
            int n = 0; foreach (var u in m.ucus) if (m.sure < u.Sonu) n++; y.B(n); int no = 0, bn = 255; for (int i = 0; i < m.ucus.Count; i++) { var u = m.ucus[i]; if (m.sure >= u.Sonu) continue; if (i == b.ucus && b.hal == Hal.Iniste) bn = no; y.P(u.nokta).A(u.yaw).F(u.bas).B(u.yolcu); no++; } y.B(bn).B(b.ucusSira);
            int yer = y.n; y.B(0); int c = 0;
            foreach (var k in m.hepsi)
            {
                if (k == b) continue; float d = V3.YatayUzaklik(k.h.p, b.h.p); if (k.tur == Tur.Terorist && d > 55 && (m.an / 2 + k.no) % (k.hal == Hal.Olu ? 20u : d > 110 ? 8u : 3u) != 0) continue; if (k.tur == Tur.Terorist && k.hal == Hal.Olu && (m.an / 2 + k.no) % 5 != 0) continue;
                var g = Gor(k); y.B(k.no).B((byte)g.tur | (byte)g.hal << 2 | (byte)g.silah << 5).P(g.p).A(g.yaw).B((int)Math.Round(g.pitch) + 90).B((byte)g.durus | (g.kosuyor ? 4 : 0) | (g.yerde ? 8 : 0) | (g.nisan ? 16 : 0) | (g.dolum ? 32 : 0) | g.etki << 6).B((int)Math.Round(g.yana * 100) + 100).B((int)Mat.Kis(g.can + .99f, 0, 255)); c++;
            }
            y.b[yer] = (byte)c;
        }
        public void Oku(Okuyucu o)
        {
            an = o.U(); sonGirdi = o.U(); ben = (byte)o.B(); h.p = new V3(o.F(), o.F(), o.F()); h.v = new V3(o.F(), o.F(), o.F()); h.yana = o.F(); h.ziplamaSoguma = o.F(); int f = o.B(); h.durus = (Durus)(f & 3); h.yerde = (f & 4) != 0; h.boy = Kural.Boy(h.durus); hal = (Hal)o.B();
            can = o.B(); kask = o.B(); yelek = o.B(); kanama = o.M(); dogus = o.M(); iyiles = o.M(); dolum = o.M(); etkilesim = o.M(); bekle = o.F(); tetik = o.F(); etkiHedef = o.B(); ilkyardim = o.B(); hak = o.B(); oldurme = o.S(); silah = (SilahNo)o.B(); for (int i = 0; i < 3; i++) { mermi[i] = o.S(); yedek[i] = o.S(); bomba[i] = o.B(); }
            arac.p = new V3(o.F(), o.F(), o.F()); arac.yaw = o.F(); arac.hiz = o.F(); arac.direksiyon = o.F(); aracCan = o.S(); surucu = o.B(); if (surucu == 255) surucu = -1; dusman = o.B(); kurtulan = o.B(); kurtarma = o.P();
            ucus.Clear(); int n = o.B(); for (int i = 0; i < n; i++) ucus.Add(new Ucus { nokta = o.P(), yaw = o.A(), bas = o.F(), yolcu = (byte)o.B() }); ucusNo = o.B(); if (ucusNo == 255) ucusNo = -1; ucusSira = o.B();
            kisi.Clear(); n = o.B(); for (int i = 0; i < n; i++)
            {
                var g = new Gorunum { no = (byte)o.B() }; int t = o.B(); g.tur = (Tur)(t & 3); g.hal = (Hal)(t >> 2 & 7); g.silah = (SilahNo)(t >> 5); g.p = o.P(); g.yaw = o.A(); g.pitch = o.B() - 90; f = o.B(); g.durus = (Durus)(f & 3); g.kosuyor = (f & 4) != 0; g.yerde = (f & 8) != 0; g.nisan = (f & 16) != 0; g.dolum = (f & 32) != 0; g.etki = (byte)(f >> 6); g.yana = (o.B() - 100) / 100f; g.can = o.B(); kisi.Add(g);
            }
        }
        public static void OlayYaz(Yazici y, List<Olay> l, Kisi b)
        {
            y.Yeni(Kod.Olaylar); int yer = y.n, c = 0; y.B(0);
            foreach (var o in l) { if (c > 250) break; if ((o.tur == OlayTur.Vurdun && o.kim != b.no) || (o.tur == OlayTur.Hasar && o.hedef != b.no) || (o.tur == OlayTur.Ates && o.kim != b.no && V3.Uzaklik(o.p, b.h.p) > 160)) continue; y.B((byte)o.tur).B(o.kim).B(o.hedef).P(o.p).P(o.q).B(o.a); c++; }
            y.b[yer] = (byte)c; if (c == 0) y.n = 0;
        }
        public static void OlayOku(Okuyucu o, List<Olay> l) { int n = o.B(); for (int i = 0; i < n; i++) l.Add(new Olay { tur = (OlayTur)o.B(), kim = (byte)o.B(), hedef = (byte)o.B(), p = o.P(), q = o.P(), a = (byte)o.B() }); }
    }
}
