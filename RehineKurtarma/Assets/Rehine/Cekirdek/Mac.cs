using System;
using System.Collections.Generic;

namespace Rehine
{
    /// <summary>Bir maçın tamamı. Sunucuda ve (tek başına oynarken) telefonda aynı sınıf çalışır.</summary>
    public sealed partial class Mac
    {
        public readonly Harita h; public readonly Gezinme g; readonly Random r; public readonly int zorluk;
        public readonly List<Kisi> hepsi = new List<Kisi>(80), asker = new List<Kisi>(5), terorist = new List<Kisi>(64), rehine = new List<Kisi>(3);
        public readonly List<Olay> olay = new List<Olay>(64); public readonly List<Ucus> ucus = new List<Ucus>(); public readonly List<Alan> alan = new List<Alan>(); readonly List<BombaDurum> bomba = new List<BombaDurum>();
        public AracDurum arac; public float aracCan = Arac.CAN; public int surucu = -1; public readonly List<int> yolcu = new List<int>();
        public V3 kurtarma; public uint an; public float sure; public bool bitti, kazandi; public string sonuc = ""; int yolHakki;
        public int Kurtulan { get { int n = 0; foreach (var k in rehine) if (k.hal == Hal.Kurtuldu) n++; return n; } }
        public int Dusman { get { int n = 0; foreach (var k in terorist) if (k.hal != Hal.Olu) n++; return n; } }

        public Mac(Harita h, Gezinme g, string[] adlar, int zorluk, int tohum)
        {
            this.h = h; this.g = g; this.zorluk = Math.Max(0, Math.Min(2, zorluk)); r = new Random(tohum);
            foreach (var ad in adlar) { var k = Ekle(Tur.Asker); k.ad = ad; k.hak = Kural.CAN_HAKKI; k.gorunus = (byte)(asker.Count % 2); asker.Add(k); Donat(k); }
            Yerlestir(); V3 inis = AcikYer(V3Sifir, 0, 95, 0); Indir(asker, inis, 0);
            V3 a = AcikYer(inis, 14, 45, 0); arac = new AracDurum { p = a, yaw = r.Next(4) * 90 };
            for (int i = 0; i < 30; i++) { V3 k = AcikYer(V3Sifir, 0, 100, 0); if (V3.YatayUzaklik(k, inis) < 60) continue; bool uzak = true; foreach (var e in rehine) if (V3.YatayUzaklik(e.h.p, k) < 45) uzak = false; kurtarma = k; if (uzak) break; }
        }
        static readonly V3 V3Sifir = default;
        Kisi Ekle(Tur t) { var k = new Kisi { no = (byte)hepsi.Count, tur = t }; k.h.yerde = true; k.h.boy = 1.8f; hepsi.Add(k); return k; }
        void Donat(Kisi k)
        {
            k.can = 100; k.kask = 100; k.yelek = 100; k.ilkyardim = 3; k.silah = SilahNo.Tufek; for (int i = 0; i < 3; i++) { k.mermi[i] = Silah.Liste[i].sarjor; k.bomba[i] = 2; }
            k.dolum = k.iyiles = k.bekle = k.kanama = k.etkilesim = 0; k.etkiHedef = -1;
        }
        double R(double a, double b) => a + (b - a) * r.NextDouble();

        /// <summary>Üstü açık, çevresi boş, ulaşılabilir bir sokak noktası.</summary>
        public V3 AcikYer(V3 merkez, float enAz, float enCok, int gercek)
        {
            V3 y = Kural.BASLANGIC;
            for (int d = 0; d < 300; d++)
            {
                double a = R(0, Math.PI * 2), u = enAz + (enCok - enAz) * Math.Sqrt(r.NextDouble()); var p = new V3(merkez.x + (float)(Math.Sin(a) * u), 0, merkez.z + (float)(Math.Cos(a) * u));
                if (Math.Abs(p.x) > 108 || Math.Abs(p.z) > 108) continue; int n = g.Bul(p, true); if (n < 0) continue; p = g.Yer(n); if (p.y > .3f) continue; bool ok = true;
                for (int i = 0; i < 9 && ok; i++) { float ex = i == 8 ? 0 : Mat.Sin(i * .785f) * 3.2f, ez = i == 8 ? 0 : Mat.Cos(i * .785f) * 3.2f; if (h.Isin(new V3(p.x + ex, .55f, p.z + ez), new V3(0, 1, 0), 30).var || h.ZeminY(p.x + ex, p.z + ez, 1.2f) > .35f) ok = false; }
                if (ok) return p; y = p;
            }
            return y;
        }
        void Indir(List<Kisi> kim, V3 nokta, float t)
        {
            var u = new Ucus { nokta = nokta, yaw = r.Next(360), bas = t, yolcu = (byte)kim.Count }; ucus.Add(u);
            for (int i = 0; i < kim.Count; i++) { var k = kim[i]; k.hal = Hal.Iniste; k.ucus = ucus.Count - 1; k.ucusSira = i; k.h = new HareketDurum { p = u.Yer(t, out _), yaw = u.yaw, boy = 1.8f, yerde = true }; }
        }

        void Yerlestir()
        {
            var oda = new List<Nokta>(); var pen = new List<Nokta>(); var cat = new List<Nokta>();
            foreach (var n in h.noktalar)
            {
                if (n.tur == 1) { if (Math.Abs(h.ZeminY(n.p.x, n.p.z, n.p.y + .5f) - n.p.y) < .3f && !h.Dolu(n.p.x, n.p.z, n.p.y + .5f, n.p.y + 1.7f, .3f)) cat.Add(n); continue; }
                if (n.tur != 0 && n.tur != 3) continue; int d = g.Bul(n.p, true); if (d < 0) continue; V3 y = g.Yer(d); if (Math.Abs(y.y - n.p.y) > .5f || V3.YatayUzaklik(y, n.p) > 1f) continue; (n.tur == 0 ? oda : pen).Add(n);
            }
            Karistir(oda); Karistir(pen); Karistir(cat);
            // rehineler: birbirinden uzak, kapalı odalar
            for (int gec = 0; gec < 2 && rehine.Count < Kural.REHINE; gec++) foreach (var o in oda)
                {
                    if (rehine.Count >= Kural.REHINE) break; bool uy = Math.Abs(o.p.x) < 105 && Math.Abs(o.p.z) < 105; foreach (var e in rehine) if (V3.YatayUzaklik(e.h.p, o.p) < (gec == 0 ? 55 : 20)) uy = false; if (!uy) continue;
                    var k = Ekle(Tur.Rehine); k.hal = Hal.Bagli; k.gorunus = (byte)(rehine.Count % 2); k.ad = k.gorunus == 0 ? "Gazeteci" : "Yardım görevlisi"; k.h.p = g.Yer(g.Bul(o.p, true)); k.h.yaw = o.yaw + 180; k.h.durus = Durus.Egik; rehine.Add(k);
                }
            foreach (var e in rehine) for (int i = 0; i < 3; i++) if (g.Rastgele(r, e.h.p, i == 0 ? 2.4f : 6f, out V3 p) && Math.Abs(p.y - e.h.p.y) < 1f) Koy(Gorev.Muhafiz, p, (float)R(0, 360));
            for (int i = 0; i < Kural.SOKAKTA; i++) { V3 p = AcikYer(V3Sifir, 0, 100, 0); Koy(Gorev.Devriye, p, (float)R(0, 360)); }
            int c = 0; foreach (var n in cat) if (c < 12) { Koy(Gorev.Cati, n.p, n.yaw); c++; }
            c = 0; foreach (var n in pen) if (c < 18) { if (Yakin(n.p, 3)) continue; Koy(Gorev.Pencere, g.Yer(g.Bul(n.p, true)), n.yaw); c++; }
            foreach (var n in oda) { if (terorist.Count >= Kural.TERORIST) break; if (Yakin(n.p, 3)) continue; Koy(Gorev.Nobet, g.Yer(g.Bul(n.p, true)), n.yaw + r.Next(4) * 90); }
        }
        bool Yakin(V3 p, float d) { foreach (var k in hepsi) if (k.tur != Tur.Asker && V3.Uzaklik(k.h.p, p) < d) return true; return false; }
        void Koy(Gorev gv, V3 p, float yaw)
        {
            if (terorist.Count >= Kural.TERORIST) return; var k = Ekle(Tur.Terorist); k.gorev = gv; k.h.p = k.yuva = p; k.h.yaw = k.yuvaYaw = k.hedefYaw = yaw; k.gorunus = (byte)(terorist.Count % 2); k.can = zorluk == 0 ? 70 : zorluk == 1 ? 90 : 110; k.mermi[0] = 30; k.algi = (float)R(0, .25);
            if (r.Next(100) < 30) k.bomba[(int)BombaTur.Molotof] = 1; if (r.Next(100) < 22) k.bomba[(int)BombaTur.El] = 1; if (r.Next(100) < 12) k.bomba[(int)BombaTur.Sis] = 1; terorist.Add(k);
        }
        void Karistir<T>(List<T> l) { for (int i = l.Count - 1; i > 0; i--) { int j = r.Next(i + 1); T t = l[i]; l[i] = l[j]; l[j] = t; } }

        // ---------------------------------------------------------------- adım
        public void Adim()
        {
            olay.Clear(); if (bitti) return; an++; sure = an * Kural.DT; yolHakki = 2; float dt = Kural.DT;
            foreach (var k in asker) Oyuncu(k, dt); Ayir();
            AracAdim(dt); foreach (var k in terorist) if (k.hal != Hal.Olu) Yapay(k, dt); foreach (var k in rehine) RehineAdim(k, dt);
            for (int i = bomba.Count - 1; i >= 0; i--) { var b = bomba[i]; if (Bomba.Adim(ref b, h, dt)) { bomba.RemoveAt(i); Patla(b); } else bomba[i] = b; }
            for (int i = alan.Count - 1; i >= 0; i--) { var a = alan[i]; if (sure > a.bitis) { alan.RemoveAt(i); continue; } if (a.tur == BombaTur.Molotof && an % 6 == 0) foreach (var k in hepsi) if (k.Vurulur && V3.YatayUzaklik(k.h.p, a.p) < Kural.ALEV_YARI && Math.Abs(k.h.p.y - a.p.y) < 1.8f && !(k.tur == Tur.Rehine && Dost(a.atan) == false)) Hasar(k, k.tur == Tur.Terorist ? 9f : 4.6f, a.atan, 0, a.p); }
            int s = (int)(an % 32); foreach (var k in hepsi) { k.iz[s] = k.h.p; k.izYaw[s] = k.h.yaw; k.izDurus[s] = k.h.durus; }
            Durum();
        }
        /// <summary>Üst üste binen askerleri yavaşça ayırır; duvarın içine itmez, basamaktan düşürmez.</summary>
        void Ayir()
        {
            const float R = .56f, HIZ = .035f;
            for (int i = 0; i < asker.Count; i++) for (int j = i + 1; j < asker.Count; j++)
            {
                Kisi a = asker[i], b = asker[j]; if (a.hal != Hal.Saglam || b.hal != Hal.Saglam || Math.Abs(a.h.p.y - b.h.p.y) > 1.2f) continue; float dx = b.h.p.x - a.h.p.x, dz = b.h.p.z - a.h.p.z, l = (float)Math.Sqrt(dx * dx + dz * dz); if (l >= R) continue;
                if (l < .01f) { dx = Mat.Cos(i * 2.4f + j); dz = Mat.Sin(i * 2.4f + j); l = 1; } float m = Math.Min(HIZ, (R - Math.Min(l, R)) * .5f + .004f) / l; Kaydir(a, -dx * m, -dz * m); Kaydir(b, dx * m, dz * m);
            }
        }
        void Kaydir(Kisi k, float dx, float dz)
        {
            float x = k.h.p.x + dx, z = k.h.p.z + dz, y = k.h.p.y; h.It(ref x, ref z, y, y + Kural.Boy(k.h.durus), .3f, .35f); if (Math.Abs(x - k.h.p.x) > .08f || Math.Abs(z - k.h.p.z) > .08f || (k.h.yerde && Math.Abs(h.ZeminY(x, z, y + .4f) - y) > .4f)) return; k.h.p = new V3(x, y, z);
        }
        bool Dost(int no) => no >= 0 && no < hepsi.Count && hepsi[no].tur == Tur.Asker;

        void Durum()
        {
            int kal = 0, kur = 0; foreach (var k in rehine) { if (k.hal == Hal.Kurtuldu) kur++; else if (k.hal != Hal.Olu) kal++; }
            if (kal == 0) { Bit(kur >= 2, kur == 3 ? "Bütün rehineler kurtarıldı" : kur == 2 ? "İki rehine kurtarıldı" : "Rehineler kaybedildi"); return; }
            bool var_ = false; foreach (var k in asker) if (k.bagli && (k.hal != Hal.Olu || k.hak > 0)) var_ = true; if (!var_) { Bit(false, "Tim etkisiz kaldı"); return; }
            if (sure > Kural.MAC_SURESI) Bit(kur >= 2, "Süre doldu");
        }
        void Bit(bool k, string s) { bitti = true; kazandi = k; sonuc = s; }

        // ---------------------------------------------------------------- oyuncu
        void Oyuncu(Kisi k, float dt)
        {
            if (k.hal == Hal.Olu) { if (k.hak > 0 && k.bagli && (k.dogus -= dt) <= 0) { k.hak--; Donat(k); Indir(new List<Kisi> { k }, AcikYer(V3Sifir, 0, 95, 0), sure); } k.kuyruk.Clear(); return; }
            if (k.hal == Hal.Iniste)
            {
                var u = ucus[k.ucus]; if (!u.Yolcu(k.ucusSira, sure, h.ZeminY(k.h.p.x, k.h.p.z, 1.2f), out V3 p, out _)) { k.hal = Hal.Saglam; k.h.yerde = true; k.h.p = p; k.h.v = default; }
                else { k.h.p = p; while (k.kuyruk.Count > 0) { var gi = k.kuyruk.Dequeue(); k.sonGirdi = gi.no; k.son = gi; } k.h.yaw = k.son.no > 0 ? k.son.yaw : u.yaw; k.h.pitch = k.son.pitch; }
                return;
            }
            if (k.hal == Hal.Yarali) { k.kanama -= dt; if (k.kanama <= 0) Oldur(k, 255); while (k.kuyruk.Count > 0) { k.son = k.kuyruk.Dequeue(); k.sonGirdi = k.son.no; } return; }
            int n = k.kuyruk.Count > 6 ? 3 : k.kuyruk.Count > 2 ? 2 : k.kuyruk.Count > 0 ? 1 : 0; for (int i = 0; i < n; i++) { var gi = k.kuyruk.Dequeue(); GirdiIsle(k, gi, dt); k.son = gi; k.sonGirdi = gi.no; if (k.hal != Hal.Saglam && k.hal != Hal.Aracta) break; }
        }

        void GirdiIsle(Kisi k, in Girdi gi, float dt)
        {
            bool bin = (gi.tus & Tus.Bin) != 0; if (bin && !k.binBasili) BinIn(k); k.binBasili = bin;
            if (k.hal == Hal.Aracta) { if (surucu == k.no) Arac.Adim(ref arac, gi.ix, gi.iz, h, dt); k.h.p = arac.p; k.h.yaw = gi.yaw; k.h.pitch = gi.pitch; return; }
            Hareket.Adim(ref k.h, gi, h, dt); k.bekle -= dt; k.atisIzi -= dt;
            if (gi.silah != k.silah) { k.silah = gi.silah; k.dolum = 0; k.bekle = .45f; }
            int s = (int)k.silah; var w = Silah.Liste[s]; bool ates = (gi.tus & Tus.Ates) != 0, etki = (gi.tus & Tus.Etkiles) != 0;
            if (k.dolum > 0) { k.dolum -= dt; if (k.dolum <= 0) k.mermi[s] = w.sarjor; }   // mermi sınırsızdır; şarjörü oyuncu kendi doldurur
            else if (w.sarjor > 0 && k.mermi[s] < w.sarjor && (gi.tus & Tus.Sarjor) != 0) { k.dolum = w.dolum; Yay(OlayTur.Dolum, k.no, k.no, k.h.p, default, (byte)s); }
            // iyileşme
            if ((gi.tus & Tus.Iyiles) != 0 && k.iyiles <= 0 && k.ilkyardim > 0 && k.can < 99) k.iyiles = Kural.IYILES;
            if (k.iyiles > 0) { if (ates || k.h.kosuyor || etki) k.iyiles = 0; else if ((k.iyiles -= dt) <= 0) { k.iyiles = 0; k.ilkyardim--; k.can = Math.Min(100, k.can + 65); Yay(OlayTur.Iyilesti, k.no, k.no, k.h.p); } }
            // bomba
            bool bb = (gi.tus & Tus.Bomba) != 0; int bt = (int)gi.bomba; if (bb && !k.bombaBasili && k.bomba[bt] > 0 && k.bekle <= .1f) { k.bomba[bt]--; k.bekle = .7f; BombaAt(k, gi.yaw, gi.pitch, gi.bomba, 15.5f); } k.bombaBasili = bb;
            // ateş
            if (ates && k.dolum <= 0 && k.bekle <= 0 && !k.h.kosuyor && (w.oto && (gi.tus & Tus.TekAtis) == 0 || !k.atesBasili))
            {
                if (k.silah == SilahNo.Bicak) { k.bekle = w.aralik; BicakVur(k); }
                else if (k.mermi[s] > 0) { k.mermi[s]--; k.bekle = Math.Max(-dt, k.bekle) + w.aralik; k.tetik = Math.Min(1, k.tetik + .13f); k.atisIzi = .12f; OyuncuAtes(k, gi, w); }
            }
            k.tetik = Math.Max(0, k.tetik - dt * 1.4f); k.atesBasili = ates;
            Etkilesim(k, etki, dt); Topla(k);
        }

        /// <summary>Atış sapması: telefon da aynı sayıları hesaplayıp mermi izini anında çizer.</summary>
        public static V3 AtisYonu(in Girdi gi, byte no, Silah w, in HareketDurum d, float tetik)
        {
            bool nisan = (gi.tus & Tus.Nisan) != 0; float y = (nisan ? w.nisanYayilma : w.yayilma) * (1 + tetik * 1.4f) * (d.durus == Durus.Yatik ? .55f : d.durus == Durus.Egik ? .75f : 1f) * (d.yerde ? 1f : 2.5f) + d.v.YatayBoy * (nisan ? .12f : .22f);
            float a = Mat.Karma(gi.no, no) * 6.2832f, u = (float)Math.Sqrt(Mat.Karma(gi.no, no + 91u)) * y; return Mat.Yon(gi.yaw + Mat.Cos(a) * u, gi.pitch + Mat.Sin(a) * u);
        }
        void OyuncuAtes(Kisi k, in Girdi gi, Silah w)
        {
            V3 a = Hareket.Goz(k.h), d = AtisYonu(gi, k.no, w, k.h, k.tetik); int geri = gi.gorulenAn == 0 ? 0 : (int)Math.Max(0, Math.Min(18, (long)an - gi.gorulenAn));
            V3 son = MermiIz(k, a, d, w, geri); Yay(OlayTur.Ates, k.no, 255, a, son, (byte)k.silah); Ses(a, 48, k.no);
        }
        /// <summary>Mermiyi izler, vurduğuna hasar verir, bittiği yeri döner.</summary>
        V3 MermiIz(Kisi k, V3 a, V3 d, Silah w, int geri, float carpan = 1)
        {
            float t = h.Isin(a, d, w.menzil) is var i && i.var ? i.t : w.menzil; Kisi v = null; int bolge = 0; int s = (int)((an - 1 - geri) % 32);
            if (AracIsin(a, d, t, out float ta) && !(k.hal == Hal.Aracta)) { t = ta; if (k.tur == Tur.Terorist && surucu >= 0) AracHasar(4); }
            foreach (var o in hepsi)
            {
                if (o == k || !o.Vurulur || (k.tur == Tur.Terorist && o.tur != Tur.Asker)) continue; V3 p = o.h.p; float yw = o.h.yaw; Durus du = o.h.durus; if (geri > 0 && o.tur != Tur.Asker && an > 32) { p = o.iz[s]; yw = o.izYaw[s]; du = o.izDurus[s]; }
                if (o.hal == Hal.Yarali) du = Durus.Yatik; V3 f = p - a; float yak = V3.Nokta(f, d); if (yak < -2 || yak > t + 2 || (f - d * yak).Kare > 6) continue;
                int b = Hareket.Vurus(a, d, p, yw, du, o.h.yana, t, out float t2); if (b > 0) { t = t2; v = o; bolge = b; }
            }
            V3 son = a + d * t; if (v != null && !(v.tur == Tur.Asker && k.tur == Tur.Asker)) Hasar(v, w.hasar * carpan * (t > 60 ? Math.Max(.55f, 1 - (t - 60) / 180) : 1), k.no, bolge, a); return son;
        }
        bool AracIsin(V3 a, V3 d, float enUzak, out float t)
        {
            t = 0; if (aracCan <= 0) return false; float cs = Mat.Cos(arac.yaw * Mat.DER), sn = Mat.Sin(arac.yaw * Mat.DER); V3 f = a - arac.p - new V3(0, 1.25f, 0); float ox = f.x * cs - f.z * sn, oz = f.x * sn + f.z * cs, dx = d.x * cs - d.z * sn, dz = d.x * sn + d.z * cs, t0 = 0, t1 = enUzak;
            for (int i = 0; i < 3; i++) { float o = i == 0 ? ox : i == 1 ? f.y : oz, v = i == 0 ? dx : i == 1 ? d.y : dz, b = i == 0 ? 1.15f : i == 1 ? 1.1f : 2.7f; if (Math.Abs(v) < 1e-7f) { if (Math.Abs(o) > b) return false; continue; } float p = (-b - o) / v, q = (b - o) / v; if (p > q) { float z = p; p = q; q = z; } if (p > t0) t0 = p; if (q < t1) t1 = q; if (t0 > t1) return false; }
            t = t0; return t0 > .01f;
        }
        void BicakVur(Kisi k)
        {
            Yay(OlayTur.Bicak, k.no, 255, k.h.p); V3 y = Mat.Yon(k.h.yaw, 0);
            foreach (var o in terorist) if (o.hal == Hal.Saglam) { V3 f = o.h.p - k.h.p; if (f.Boy < 2.1f && V3.Nokta(f.Birim, y) > .5f) { bool arka = Math.Abs(Mat.AciFark(o.h.yaw, k.h.yaw)) < 70; Hasar(o, arka ? 200 : 75, k.no, 1, k.h.p); return; } }
        }
        void BombaAt(Kisi k, float yaw, float pitch, BombaTur t, float hiz) { var b = Bomba.At(Hareket.Goz(k.h), yaw, pitch, t, k.no, hiz); bomba.Add(b); Yay(OlayTur.BombaAtildi, k.no, 255, b.p, b.v, (byte)t); }

        void Etkilesim(Kisi k, bool bas, float dt)
        {
            if (!bas) { k.etkilesim = 0; k.etkiHedef = -1; return; }
            Kisi o = null; float en = 2.1f; foreach (var x in asker) if (x != k && x.hal == Hal.Yarali && V3.Uzaklik(x.h.p, k.h.p) < en) { o = x; en = V3.Uzaklik(x.h.p, k.h.p); }
            if (o == null) foreach (var x in rehine) if (x.hal == Hal.Bagli && V3.Uzaklik(x.h.p, k.h.p) < en) { o = x; en = V3.Uzaklik(x.h.p, k.h.p); }
            if (o == null || k.h.v.YatayBoy > 1.5f) { k.etkilesim = 0; k.etkiHedef = -1; return; }
            if (k.etkiHedef != o.no) { k.etkiHedef = o.no; k.etkilesim = 0; } k.etkilesim += dt;
            if (k.etkilesim < (o.tur == Tur.Rehine ? Kural.COZME : Kural.KALDIRMA)) return; k.etkilesim = 0; k.etkiHedef = -1;
            if (o.tur == Tur.Rehine) { o.hal = Hal.Saglam; o.hedef = k.no; o.h.durus = Durus.Ayakta; k.kurtardi++; Yay(OlayTur.RehineCozuldu, k.no, o.no, o.h.p); } else { o.hal = Hal.Saglam; o.can = 35; o.h.durus = Durus.Egik; Yay(OlayTur.Kaldirildi, k.no, o.no, o.h.p); }
        }
        /// <summary>Üstünden geçilen ölü teröristin cephanesi kendiliğinden alınır.</summary>
        void Topla(Kisi k)
        {
            if (an % 5 != 0) return;
            foreach (var o in terorist) if (o.hal == Hal.Olu && !o.toplandi && V3.Uzaklik(o.h.p, k.h.p) < 1.3f)
                { o.toplandi = true; int e = 0; for (int i = 0; i < 3; i++) if (o.bomba[i] > 0 && k.bomba[i] < 4) { k.bomba[i]++; e = i + 1; } if (r.Next(5) == 0 && k.ilkyardim < 5) { k.ilkyardim++; e |= 8; } Yay(OlayTur.Toplandi, k.no, o.no, o.h.p, default, (byte)e); }
        }

        // ---------------------------------------------------------------- hasar
        void Yay(OlayTur t, int kim, int hedef, V3 p, V3 q = default, byte a = 0) => olay.Add(new Olay { tur = t, kim = (byte)kim, hedef = (byte)hedef, p = p, q = q, a = a });
        void Hasar(Kisi k, float m, int kim, int bolge, V3 nereden)
        {
            if (!k.Vurulur) return;
            if (k.tur == Tur.Asker)
            {
                if (bolge == 2) { m *= k.kask > 0 ? 1.5f : 3f; k.kask = Math.Max(0, k.kask - 40); } else if (bolge == 3) m *= .7f; else if (k.yelek > 0) { m *= .62f; k.yelek = Math.Max(0, k.yelek - m * 1.4f); }
                k.iyiles = 0; k.can -= m; Yay(OlayTur.Hasar, kim, k.no, nereden, default, (byte)Math.Min(255, m)); if (k.hal == Hal.Yarali) { k.can = 1; k.kanama -= m * .25f; return; }
                if (k.can > 0) return; k.can = 0; bool dost = false; foreach (var o in asker) if (o != k && (o.hal == Hal.Saglam || o.hal == Hal.Aracta) && o.bagli) dost = true;
                if (dost) { k.hal = Hal.Yarali; k.can = 1; k.kanama = Kural.KANAMA; k.dolum = 0; k.h.v = default; k.h.durus = Durus.Yatik; k.h.p.y = h.ZeminY(k.h.p.x, k.h.p.z, k.h.p.y + .4f); Yay(OlayTur.Yaralandi, kim, k.no, k.h.p); } else Oldur(k, kim); return;
            }
            m *= bolge == 2 ? 4f : bolge == 3 ? .7f : 1f; k.can -= m; if (Dost(kim)) Yay(OlayTur.Vurdun, kim, k.no, k.h.p, default, (byte)(bolge | (k.can <= 0 ? 16 : 0)));
            if (k.tur == Tur.Terorist) { k.pus = (float)R(.6, 1.6); if (Dost(kim)) { k.sonYer = hepsi[kim].h.p; k.suphe = true; k.karar = 0; k.hedefYaw = Mat.YawBul(k.sonYer - k.h.p); k.farkinda = Math.Max(k.farkinda, .8f); } }
            if (k.can <= 0) Oldur(k, kim);
        }
        void Oldur(Kisi k, int kim)
        {
            k.hal = Hal.Olu; k.can = 0; k.dogus = Kural.DOGUS; k.h.v = default; k.yol.Clear(); k.h.p.y = h.ZeminY(k.h.p.x, k.h.p.z, k.h.p.y + .3f); if (k.tur == Tur.Terorist && Dost(kim)) hepsi[kim].oldurme++;
            Yay(k.tur == Tur.Rehine ? OlayTur.RehineOldu : OlayTur.Olum, kim, k.no, k.h.p);
        }
        void Patla(BombaDurum b)
        {
            Yay(OlayTur.Patlama, b.atan, 255, b.p, default, (byte)b.tur); Ses(b.p, b.tur == BombaTur.El ? 70 : 22, b.atan);
            if (b.tur == BombaTur.Sis) { alan.Add(new Alan { p = b.p, tur = b.tur, bitis = sure + Kural.SIS_SURE, atan = b.atan }); return; }
            if (b.tur == BombaTur.Molotof) { b.p.y = h.ZeminY(b.p.x, b.p.z, b.p.y + .2f); alan.Add(new Alan { p = b.p, tur = b.tur, bitis = sure + Kural.ALEV_SURE, atan = b.atan }); return; }
            Dalga(b.p, Kural.PATLAMA_YARI, 160, b.atan);
        }
        void Dalga(V3 p, float yari, float guc, int kim)
        {
            p.y += .25f; foreach (var k in hepsi) { if (!k.Vurulur) continue; V3 g0 = k.h.p + new V3(0, Kural.Boy(k.h.durus) * .55f, 0); float d = V3.Uzaklik(p, g0); if (d > yari || (d > 1.2f && !h.Gorur(p, g0))) continue; if (k.tur != Tur.Terorist && k.no != kim && Dost(kim)) continue; if (k.tur != Tur.Asker && !Dost(kim)) continue; Hasar(k, guc * (1 - d / yari), kim, 1, p); }
            if (aracCan > 0 && V3.Uzaklik(p, arac.p) < yari * .8f && !Dost(kim)) AracHasar(160);
        }

        // ---------------------------------------------------------------- araç
        void BinIn(Kisi k)
        {
            if (k.hal == Hal.Aracta) { Cikar(k); if (surucu == k.no) { surucu = -1; foreach (int n in yolcu) if (hepsi[n].tur == Tur.Asker) { surucu = n; break; } if (surucu >= 0) yolcu.Remove(surucu); else foreach (int n in yolcu.ToArray()) if (hepsi[n].tur == Tur.Rehine) { yolcu.Remove(n); Cikar(hepsi[n]); } } else yolcu.Remove(k.no); return; }
            if (aracCan <= 0 || V3.Uzaklik(k.h.p, arac.p) > 4.2f || 1 + yolcu.Count > Arac.KOLTUK) return; if (surucu < 0) surucu = k.no; else yolcu.Add(k.no); k.hal = Hal.Aracta; k.h.v = default; k.dolum = 0; Yay(OlayTur.Bindi, k.no, 255, arac.p);
        }
        void Cikar(Kisi k)
        {
            k.hal = Hal.Saglam; V3 en = arac.p + Mat.Yon(arac.yaw + 180, 0) * 3.4f; for (int i = 0; i < 12; i++) { V3 p = arac.p + Mat.Yon(arac.yaw + 270 + i * 137 % 360, 0) * (i < 2 ? 2.0f : 3.4f); int n = g.Bul(p, true); if (n >= 0 && V3.Uzaklik(g.Yer(n), p) < .9f && !h.Isin(arac.p + new V3(0, 1.4f, 0), (g.Yer(n) - arac.p).Birim, 1.5f).var) { en = g.Yer(n); break; } }
            k.h.p = en; k.h.p.y = h.ZeminY(en.x, en.z, en.y + .6f); k.h.v = default; k.h.yerde = true; Yay(OlayTur.Indi, k.no, 255, en);
        }
        void AracHasar(float m)
        {
            if (aracCan <= 0) return; aracCan -= m; if (aracCan > 0) return; aracCan = 0; Yay(OlayTur.AracPatladi, 255, 255, arac.p); var l = new List<int>(yolcu); if (surucu >= 0) l.Add(surucu); surucu = -1; yolcu.Clear(); foreach (int n in l) { Cikar(hepsi[n]); if (hepsi[n].tur == Tur.Asker) Hasar(hepsi[n], 70, 255, 0, arac.p); else hepsi[n].can = Math.Max(20, hepsi[n].can - 40); }
        }
        void AracAdim(float dt)
        {
            if (surucu < 0) { if (Math.Abs(arac.hiz) > .01f) Arac.Adim(ref arac, 0, 0, h, dt); }
            else if (hepsi[surucu].kuyruk.Count == 0 && !hepsi[surucu].bagli) { Cikar(hepsi[surucu]); surucu = -1; }
            if (Math.Abs(arac.hiz) > 3.5f) { V3 y = Mat.Yon(arac.yaw, 0); foreach (var k in terorist) if (k.hal == Hal.Saglam) { V3 f = k.h.p - arac.p; if (Math.Abs(f.y) < 1.5f && Math.Abs(V3.Nokta(f, y)) < 3.2f && Math.Abs(f.x * y.z - f.z * y.x) < 1.35f) Hasar(k, 300, surucu >= 0 ? surucu : 255, 1, arac.p); } }
            foreach (int n in yolcu) { hepsi[n].h.p = arac.p; } if (surucu >= 0) { Ses(arac.p, 22, surucu); hepsi[surucu].h.p = arac.p; }
            if (V3.YatayUzaklik(arac.p, kurtarma) < Kural.KURTARMA_YARI) foreach (int n in yolcu.ToArray()) if (hepsi[n].tur == Tur.Rehine) { yolcu.Remove(n); Cikar(hepsi[n]); Kurtar(hepsi[n]); }
        }
        /// <summary>Oyuncu maçtan çıktı: askeri sahadan kalkar, rehinesi başka askere geçer.</summary>
        public void Ayril(Kisi k) { if (k.hal == Hal.Aracta) BinIn(k); k.hak = 0; k.bagli = false; k.hal = Hal.Olu; k.can = 0; k.h.v = default; }
        void Kurtar(Kisi k) { k.hal = Hal.Kurtuldu; Yay(OlayTur.RehineKurtuldu, k.hedef < 0 ? 255 : k.hedef, k.no, k.h.p); }
    }
}
