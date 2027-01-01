using System.Collections.Generic;
using SonCephe.Map;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Çatışmanın oyuncu ayarları (web/game.js settings: autoPick, autoHelmet, kurAtes, pomAtes, duvarE) ve kırmızı nokta nişangâhının işareti (nisIsr; yalnız uygulamada). Adları web'deki kayıtla aynıdır: hesaptan gelen ayar nesnesi Oku'ya verilebilir.
    /// </summary>
    public static class SavasAyari
    {
        /// <summary>"nisIsr" ayarının seçenekleri; sıra NisanIsareti numarasıdır.</summary>
        public static readonly string[] Isaretler = { "nokta", "ucgen", "beyaz", "siyah" }, IsaretAdlari = { "Kırmızı Nokta", "Yeşil Üçgen", "Beyaz Nokta", "Siyah Çizgi" };
        /// <summary>Nişan açıkken görünen işaret (Isaretler sırası).</summary>
        public static int NisanIsareti { get { Yukle(); return s_Isr; } }
        static int s_Isr; const string Anahtar = "sc.web.savas"; static bool s_Okundu, s_Oto = true, s_Kask = true, s_Kur, s_Pom, s_Duvar = true;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Okundu = false; s_Oto = s_Kask = s_Duvar = true; s_Kur = s_Pom = false; s_Isr = 0; }
        static void Yukle() { if (s_Okundu) return; s_Okundu = true; int b = PlayerPrefs.GetInt(Anahtar, 0b10011); s_Oto = (b & 1) != 0; s_Kask = (b & 2) != 0; s_Kur = (b & 4) != 0; s_Pom = (b & 8) != 0; s_Duvar = (b & 16) != 0; s_Isr = b >> 5 & 3; }
        static void Yaz(ref bool a, bool v) { Yukle(); if (a == v) return; a = v; Kaydet(); }
        static void Kaydet() { PlayerPrefs.SetInt(Anahtar, (s_Oto ? 1 : 0) | (s_Kask ? 2 : 0) | (s_Kur ? 4 : 0) | (s_Pom ? 8 : 0) | (s_Duvar ? 16 : 0) | s_Isr << 5); PlayerPrefs.Save(); }

        /// <summary>Yakındaki eşyayı kendiliğinden al.</summary>
        public static bool OtoAl { get { Yukle(); return s_Oto; } set => Yaz(ref s_Oto, value); }
        /// <summary>Daha iyi kaskı kendiliğinden al.</summary>
        public static bool OtoKask { get { Yukle(); return s_Kask; } set => Yaz(ref s_Kask, value); }
        /// <summary>Kurmalı tüfekte (Kar98, M24, AWM) parmak kalkınca ateş.</summary>
        public static bool KurmaliBirakinca { get { Yukle(); return s_Kur; } set => Yaz(ref s_Kur, value); }
        /// <summary>Pompalıda parmak kalkınca ateş.</summary>
        public static bool PompaliBirakinca { get { Yukle(); return s_Pom; } set => Yaz(ref s_Pom, value); }
        /// <summary>Namlunun önü kapalıyken nişangâhta kırmızı çarpı.</summary>
        public static bool DuvarEngeli { get { Yukle(); return s_Duvar; } set => Yaz(ref s_Duvar, value); }

        /// <summary>Web'in ayar nesnesinden (hesaptaki "ay.s"): yalnız bulunan ve türü doğru alanlar.</summary>
        public static void Oku(string json) => Oku(SCJson.O(SCJson.Parse(json)));
        public static void Oku(Dictionary<string, object> s)
        {
            if (s == null) return; Yukle(); void B(string k, ref bool h) { if (s.TryGetValue(k, out var v) && v is bool b) h = b; } void D(string k, ref bool h) { if (s.TryGetValue(k, out var v) && v is string t) h = t == "birak"; }
            B("autoPick", ref s_Oto); B("autoHelmet", ref s_Kask); B("duvarE", ref s_Duvar); D("kurAtes", ref s_Kur); D("pomAtes", ref s_Pom); if (s.TryGetValue("nisIsr", out var q) && q is string t) { int i = System.Array.IndexOf(Isaretler, t); if (i >= 0) s_Isr = i; } Kaydet();
        }
        /// <summary>Web kaydına eklenecek alanlar.</summary>
        public static void Yaz(IDictionary<string, object> s) { Yukle(); s["autoPick"] = s_Oto; s["autoHelmet"] = s_Kask; s["duvarE"] = s_Duvar; s["kurAtes"] = s_Kur ? "birak" : "dokun"; s["pomAtes"] = s_Pom ? "birak" : "dokun"; s["nisIsr"] = Isaretler[s_Isr]; }
    }
}
