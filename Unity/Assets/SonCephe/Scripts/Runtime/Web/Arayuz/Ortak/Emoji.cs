using System;
using System.Collections.Generic;
using System.Text;

namespace SonCephe.Web.Arayuz
{
    /// <summary>İçinde yüz ifadesi geçen yazılar. Unity'nin yazı çizicisi renkli harf çizemez: ifadeler atlastan resim, sözcükler yazı olarak dizilir.</summary>
    public static class Emoji
    {
        static Dictionary<int, int> no; const int Tr = 0x1f1f9;
        static void Kur()
        {
            no = new Dictionary<int, int>(); var L = EmojiVerisi.Kod.Split(' ');
            for (int i = 0; i < L.Length; i++) { int t = L[i].IndexOf('-'); no[Convert.ToInt32(t < 0 ? L[i] : L[i].Substring(0, t), 16)] = i; }
        }
        // ifade kod noktası mı: atlasta olan ya da ifade aralığında kalan (birleştirici ve ten rengi yutulur)
        static bool Araliktan(int c) => c >= 0x1f000 && c <= 0x1faff || c >= 0x2600 && c <= 0x27bf || c >= 0x2b00 && c <= 0x2bff || c == 0x23f0 || c == 0x23f3 || c == 0x200d || c == 0xfe0f || c == 0x20e3;
        static bool Yutulur(int c) => c == 0x200d || c == 0xfe0f || c == 0x20e3 || c >= 0x1f3fb && c <= 0x1f3ff;
        /// <summary>Yazıda ifade var mı.</summary>
        public static bool Var(string s) { if (s == null) return false; for (int i = 0; i < s.Length; i++) { char h = s[i]; if (h < 0x2000) continue; int c = char.IsHighSurrogate(h) && i + 1 < s.Length ? char.ConvertToUtf32(h, s[++i]) : h; if (Araliktan(c)) return true; } return false; }

        /// <summary>Tek ifadenin resmi; atlasta yoksa null.</summary>
        public static Dugum Resim(string e, float boy) { if (no == null) Kur(); int c = e.Length > 1 && char.IsHighSurrogate(e[0]) ? char.ConvertToUtf32(e[0], e[1]) : e[0]; return no.TryGetValue(c, out int i) ? Hucre(i, boy) : null; }
        static Dugum Hucre(int i, float b) => Dugum.Res("Arayuz/Kart/emoji", Sigdir.Doldur).Kesit(i % EmojiVerisi.Kolon / (float)EmojiVerisi.Kolon, i / EmojiVerisi.Kolon / (float)EmojiVerisi.Satir, 1f / EmojiVerisi.Kolon, 1f / EmojiVerisi.Satir).Kare(b).Kucul(0);

        /// <summary>Yazı düğümü; tek: tek satır (sığmayan kesilir). İfade yoksa düz yazıdır.</summary>
        public static Dugum Yazi(string s, float boy, Tip tip, string renk, float lh = 1.35f, bool tek = false)
        {
            if (!Var(s)) { var y = Dugum.Yaz(s, boy, tip, renk).Lh(lh); return tek ? y.Tek() : y; }
            if (no == null) Kur(); var d = Dugum.Satir().Diz(Hiza.Orta).Bosluk(boy * .24f, 0); if (tek) d.Kirp(); else d.Sar(); var b = new StringBuilder(); Dugum grup = null; int cizilen = -1;
            void Bitir() { if (b.Length > 0) { Kat(Dugum.Yaz(b.ToString(), boy, tip, renk).Lh(lh).Tek()); b.Length = 0; } if (grup != null) { d.Ekle(grup); grup = null; } }
            void Kat(Dugum x) { if (grup == null) grup = Dugum.Satir().Diz(Hiza.Orta).Kucul(tek ? 0 : 1); grup.Ekle(x); }
            for (int i = 0; i < s.Length; i++)
            {
                char h = s[i]; if (h == ' ' || h == '\n') { Bitir(); cizilen = -1; continue; } int c = char.IsHighSurrogate(h) && i + 1 < s.Length ? char.ConvertToUtf32(h, s[++i]) : h;
                if (c < 0x2000 || !Araliktan(c)) { if (c > 0xffff) b.Append(char.ConvertFromUtf32(c)); else b.Append((char)c); cizilen = -1; continue; }
                if (Yutulur(c) || c >= 0x1f1e6 && c <= 0x1f1ff && c != Tr) { if (c == 0x200d) i = Atla(s, i); continue; } // bayrağın ikinci harfi, birleşik ifadenin devamı
                if (b.Length > 0) { Kat(Dugum.Yaz(b.ToString(), boy, tip, renk).Lh(lh).Tek()); b.Length = 0; }
                if (no.TryGetValue(c, out int n)) cizilen = n; else if (c == Tr) cizilen = no[Tr]; else cizilen = no[0x1f642]; Kat(Hucre(cizilen, boy * 1.3f));
            }
            Bitir(); return d;
        }
        // birleştiricinin bağladığı ifade ayrıca çizilmez
        static int Atla(string s, int i) => i + 1 < s.Length ? char.IsHighSurrogate(s[i + 1]) ? Math.Min(s.Length - 1, i + 2) : i + 1 : i;
    }
}
