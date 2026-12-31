using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace Rehine.Sunucu
{
    /// <summary>Oyun kurallarını insan olmadan deneyen basit oyuncu: rehineleri bulur, çözer, kurtarma yerine götürür.</summary>
    static class Deneme
    {
        internal sealed class Bot
        {
            public Kisi k; readonly Mac m; readonly List<V3> yol = new List<V3>(); float plan, tak; uint no; Random r; public Bot(Mac m, Kisi k, int t) { this.m = m; this.k = k; r = new Random(t); }
            public Girdi Karar(float dt)
            {
                var gi = new Girdi { no = ++no, yaw = k.son.yaw, pitch = 0, gorulenAn = m.an }; plan -= dt; if (k.hal != Hal.Saglam) return gi;
                Kisi h = null; float en = 60; V3 g0 = Hareket.Goz(k.h); foreach (var t in m.terorist) if (t.hal == Hal.Saglam) { float d = V3.Uzaklik(t.h.p, k.h.p); if (d < en && m.h.Gorur(g0, t.h.p + new V3(0, Kural.Boy(t.h.durus) * .6f, 0))) { en = d; h = t; } }
                if (k.silah != SilahNo.Bicak && k.mermi[(int)k.silah] == 0) gi.tus |= Tus.Sarjor;
                if (h != null) { V3 d = h.h.p + new V3(0, Kural.Boy(h.h.durus) * .66f, 0) - g0; float hy = Mat.YawBul(d); gi.yaw = Mat.AciYaklas(k.son.yaw, hy, 300 * dt) + (float)(r.NextDouble() - .5) * 1.0f; gi.pitch = Mat.PitchBul(d) + (float)(r.NextDouble() - .5); gi.tus |= Tus.Nisan; if (Math.Abs(Mat.AciFark(gi.yaw, hy)) < 3) gi.tus |= Tus.Ates; return gi; }
                if (k.can < 55 && k.ilkyardim > 0) { gi.tus |= Tus.Iyiles; return gi; }
                V3 hedef = m.kurtarma; bool pesimde = false; foreach (var e in m.rehine) if (e.hal == Hal.Saglam && e.hedef == k.no) pesimde = true; Kisi b = null; if (!pesimde) { float eu = 1e9f; foreach (var e in m.rehine) if (e.hal == Hal.Bagli) { float d = V3.Uzaklik(e.h.p, k.h.p); if (d < eu) { eu = d; b = e; } } foreach (var a in m.asker) if (a != k && a.hal == Hal.Yarali) b = a; if (b != null) hedef = b.h.p; }
                if (b != null && V3.Uzaklik(b.h.p, k.h.p) < 1.9f) { gi.tus |= Tus.Etkiles; return gi; }
                if (plan <= 0 || yol.Count == 0) { plan = 3; m.g.Yol(k.h.p, hedef, yol, 200000); }
                if (yol.Count > 0) { V3 d = yol[0] - k.h.p; if (d.YatayBoy < .35f) yol.RemoveAt(0); else { gi.yaw = Mat.AciYaklas(k.son.yaw, Mat.YawBul(d), 400 * dt); gi.iz = (sbyte)(Math.Abs(Mat.AciFark(gi.yaw, Mat.YawBul(d))) < 40 ? 127 : 20); if (!pesimde) gi.tus |= Tus.Kos; if (k.h.v.YatayBoy < .3f) { tak += dt; if (tak > .6f) { gi.tus |= Tus.Zipla; tak = 0; } } else tak = 0; } }
                return gi;
            }
        }
        public static int Calistir(Harita h, Gezinme g, int adet)
        {
            var top = Stopwatch.StartNew(); double enUzun = 0; long adim = 0; int kaz = 0;
            for (int i = 0; i < adet; i++)
            {
                int kisi = 1 + i % 5; var ad = new string[kisi]; for (int j = 0; j < kisi; j++) ad[j] = "Bot" + j; var m = new Mac(h, g, ad, i % 3, 100 + i); var bot = new List<Bot>(); foreach (var k in m.asker) bot.Add(new Bot(m, k, k.no)); var say = new Dictionary<OlayTur, int>();
                var gor = new Dictionary<Gorev, int>(); foreach (var t in m.terorist) { gor.TryGetValue(t.gorev, out int v); gor[t.gorev] = v + 1; } int isabet = 0;
                while (!m.bitti && m.sure < 1300) { foreach (var b in bot) b.k.kuyruk.Enqueue(Paket.Yuvarla(b.Karar(Kural.DT))); long t0 = Stopwatch.GetTimestamp(); m.Adim(); double ms = (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency; enUzun = Math.Max(enUzun, ms); adim++; foreach (var o in m.olay) { say.TryGetValue(o.tur, out int v); say[o.tur] = v + 1; if (o.tur == OlayTur.Hasar) isabet++; } }
                if (m.kazandi) kaz++; var s = new List<string>(); foreach (var e in say) s.Add(e.Key + ":" + e.Value); var gs = new List<string>(); foreach (var e in gor) gs.Add(e.Key + ":" + e.Value);
                Console.WriteLine($"maç {i} kişi {kisi} zorluk {i % 3} terörist {m.terorist.Count} ({string.Join(" ", gs)}) rehine {m.rehine.Count} → {(m.kazandi ? "KAZANDI" : "kaybetti")} '{m.sonuc}' {m.sure:0} sn, kalan düşman {m.Dusman}, kurtulan {m.Kurtulan} | {string.Join(" ", s)}");
            }
            Console.WriteLine($"toplam {adim} adım, ortalama {top.Elapsed.TotalMilliseconds / adim:0.000} ms, en uzun {enUzun:0.0} ms, kazanılan {kaz}/{adet}"); return 0;
        }
    }
}
