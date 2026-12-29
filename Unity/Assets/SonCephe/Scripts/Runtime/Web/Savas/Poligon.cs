using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>Eğitim alanının hedefleri, isabeti ve puanı (web/egitim.js HEDEF/KUKLA/MASA, web/egitimui.js). Yerler web ekseninde yazılır, dışarıya Unity ekseninde verilir.</summary>
    public sealed class Poligon
    {
        public const double Atis = 40; public const float MasaY = .82f;
        public sealed class Hedef { public string tur; public double x0, x, z, uzak, r, cy, yari, hiz, f, yat, t; public Vector3 Yer => new Vector3(-(float)x, 0f, (float)z); /// <summary>Çelik hedefin yatışı (derece, geriye).</summary>
            public float Aci => (float)(yat * 1.5 * 180 / Math.PI); }
        public struct Vurus { public float t; public Hedef h; public bool kafa, orta; public double q, x, y; }
        public struct Sonuc { public int metre, puan; public string yer; /// <summary>Kafa ya da tam merkez: işaret kırmızı olur.</summary>
            public bool tam; public string Yazi => yer.Length > 0 ? metre + " m · " + yer + " · " + puan + " puan" : metre + " m · " + puan + " puan"; }
        public readonly List<Hedef> Hedefler = new List<Hedef>(); public int AtisSayisi, Isabet, Puan; public string Son = "";
        /// <summary>Hedef askerlerin yeri ve yönü (Unity): vurulur ama ölmez.</summary>
        public static readonly (Vector3 yer, float yon)[] Kuklalar = Kur();
        static (Vector3, float)[] Kur()
        {
            double[,] k = { { -13, 20 }, { 13, 35 }, { 15, 55 }, { 28, 110 }, { -74, 14 }, { -84, 26 } }; var L = new (Vector3, float)[6];
            for (int i = 0; i < 6; i++) { double x = k[i, 0], u = k[i, 1]; bool ev = x < -40; L[i] = (new Vector3(-(float)x, 0f, (float)(ev ? u : Atis - u)), ev ? -45f : 0f); } return L;
        }
        public struct MasaEsyasi { public string tur; public Vector3 yer; public float yon; }
        /// <summary>Masalardaki silah, eklenti, koruma ve mermiler: [tür, x, y, z, dönüş] (egitim.js MASA).</summary>
        public static List<MasaEsyasi> Masalar()
        {
            var L = new List<MasaEsyasi>(); void E(string k, double x, double z, double a) => L.Add(new MasaEsyasi { tur = k, yer = new Vector3(-(float)x, MasaY, (float)z), yon = -(float)(a * 180 / Math.PI) });
            string[] s = { "M416", "AKM", "M16", "AUG", "Groza", "M249", "Uzi", "UMP", "R870", "Kar98", "M24", "AWM", "M1911", "Fuzeatar" }; for (int i = 0; i < s.Length; i++) E("w_" + s[i], -10.4 + i * 1.6, 54, Math.PI / 2);
            string[] e = { "kirmizi", "yan", "x3", "x4", "x6", "x8", "susturucu", "telafi", "alev", "dikey", "acili", "genis", "hizli", "dipcik" }; for (int i = 0; i < e.Length; i++) E(e[i], -17, 48.8 + i, 0);
            string[] k = { "armor", "armor3", "helmet1", "helmet2", "helmet3", "canta2", "canta3", "kamo_t", "kamo_y", "med", "bandaj", "enerji", "nade", "sis" }; for (int i = 0; i < k.Length; i++) E(k[i], 17, 48.8 + i, 0);
            string[] m = { "M416", "AKM", "AWM", "Uzi", "UMP", "R870", "Fuzeatar" }; for (int i = 0; i < m.Length; i++) E("m_" + m[i], -3.6 + i * 1.2, 60, Math.PI / 2); return L;
        }
        /// <summary>Bitmeyen mermi: yedek bunun yarısının altına inince buna tamamlanır.</summary>
        public static int Yedek(string g) => g == "R870" || g == "Kar98" || g == "M24" ? 60 : g == "M249" ? 300 : g == "AWM" ? 40 : g == "Fuzeatar" ? 6 : 180;

        public Poligon()
        {
            void D(double x, double u, double r) => Hedefler.Add(new Hedef { tur = "daire", x0 = x, x = x, z = Atis - u, uzak = u, r = r, cy = Math.Max(1.4, r + .5) });
            void C(double x, double u) => Hedefler.Add(new Hedef { tur = "celik", x0 = x, x = x, z = Atis - u, uzak = u });
            void K(double x, double u, double y, double h) => Hedefler.Add(new Hedef { tur = "kayan", x0 = x, x = x, z = Atis - u, uzak = u, yari = y, hiz = h, f = u });
            D(-31, 10, .5); D(-28, 25, .5); D(-25, 50, .6); D(-21, 75, .7); D(-16, 100, .8); D(-10, 150, 1); D(-3, 200, 1.2); C(-6, 15); C(-2, 25); C(2, 40); C(6, 60); C(10, 90); C(3, 130); K(21, 30, 8, 2.2); K(22, 70, 9, 4);
        }

        /// <summary>Mermi yolu (Unity) ile hedefler: en yakın isabet.</summary>
        public bool Isin(Vector3 o, Vector3 d, float enCok, out Vurus v)
        {
            v = default; if (Math.Abs(d.z) < 1e-4f) return false; bool var_ = false; double ox = -(double)o.x, dx = -(double)d.x;
            for (int i = 0; i < Hedefler.Count; i++)
            {
                var h = Hedefler[i]; if (h.yat > .3) continue; double t = (h.z - o.z) / d.z; if (t < .2 || t > enCok || var_ && t > v.t) continue; double x = ox + dx * t - h.x, y = o.y + (double)d.y * t;
                if (h.tur == "daire") { double q = Math.Sqrt(x * x + (y - h.cy) * (y - h.cy)) / h.r; if (q <= 1) { v = new Vurus { t = (float)t, h = h, q = q, x = x, y = y }; var_ = true; } continue; }
                bool kf = Math.Sqrt(x * x + (y - 1.64) * (y - 1.64)) < .145;
                if (kf || Math.Abs(x) < .25 && y > .76 && y < 1.48 || Math.Abs(x) < .17 && y > .47 && y <= .76) { v = new Vurus { t = (float)t, h = h, kafa = kf, x = x, y = y, orta = Math.Abs(x) < .1 && y > 1.05 && y < 1.31 }; var_ = true; }
            }
            return var_;
        }
        public Sonuc Vuruldu(in Vurus v, Vector3 oyuncu)
        {
            var h = v.h; double a = h.x + oyuncu.x, b = h.z - oyuncu.z; var s = new Sonuc { metre = (int)Math.Floor(Math.Sqrt(a * a + b * b) + .5), yer = "" };
            if (h.tur == "daire") { s.puan = Math.Max(1, 10 - (int)Math.Floor(v.q * 10)); s.tam = s.puan == 10; } else { h.t = 1.8; s.puan = v.kafa ? 10 : v.orta ? 8 : 5; s.yer = v.kafa ? "KAFA" : v.orta ? "merkez" : "gövde"; s.tam = v.kafa; }
            Yaz(s.Yazi, s.puan); return s;
        }
        public void KuklaVuruldu(int metre, float hasar, bool kafa) => Yaz(metre + " m · asker" + (kafa ? " KAFA" : "") + " · " + (int)Math.Floor(hasar + .5) + " hasar", kafa ? 10 : 5);
        void Yaz(string t, int puan) { Isabet++; Puan += puan; Son = t; }
        public void Kare(double dt)
        {
            for (int i = 0; i < Hedefler.Count; i++)
            {
                var h = Hedefler[i]; if (h.tur == "daire") continue; h.t -= dt; double hd = h.t > 0 ? 1 : 0; h.yat += Math.Max(-dt * 3, Math.Min(dt * 7, hd - h.yat));
                if (h.tur == "kayan") { if (hd == 0) h.f += dt * h.hiz / h.yari; h.x = h.x0 + Math.Sin(h.f) * h.yari; }
            }
        }
        public void Sifirla() { AtisSayisi = Isabet = Puan = 0; Son = ""; }
        public string Ozet => "Atış " + AtisSayisi + " · İsabet " + Isabet + (AtisSayisi > 0 ? " (%" + Math.Min(100, (int)Math.Floor(Isabet * 100.0 / AtisSayisi + .5)) + ")" : "") + " · Puan " + Puan + "  " + Son;
    }
}
