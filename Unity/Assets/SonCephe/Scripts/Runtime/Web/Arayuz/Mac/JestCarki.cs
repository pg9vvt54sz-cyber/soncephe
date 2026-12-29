using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Hareket çarkı (web/jest.js): kullanılabilen hareketler daireye dizilir; RP emojileri varsa sağında ayrı pencere. Açıkken oyun sürer.</summary>
    public sealed class JestCarki : HudEkrani
    {
        struct Jest { public string id, ad, simge, kosul; }
        static readonly Jest[] Hepsi = { J("Asker_Selami", "Asker selamı", "selam"), J("El_Salla", "El salla", "el_salla"), J("Zafer", "Zafer", "zafer"), J("Emote_Yes", "Onayla", "onayla"), J("Emote_Dance", "Dans", "dans"), J("Dans_Tavuk", "Tavuk dansı", "tavuk"), J("Dans_Salsa", "Salsa", "salsa"), J("Perende", "Perende", "perende"), J("Firavun_Selami", "Firavun Selamı", "firavun", "firavun"), J("Silah_Incele", "Silahı incele", "silah_incele"), J("Kask", "Kask tak / çıkar", "kask_tak"), J("Mumya_Selami", "Mumya", "mumya", "mumya"), J("Dans_Kelebek", "Kelebek Dansı", "kelebek", "rp") };
        static Jest J(string id, string ad, string simge, string kosul = null) => new Jest { id = id, ad = ad, simge = "jest_" + simge, kosul = kosul };
        public override int Kat => -3; readonly List<int> em = new List<int>();
        // kıyafete özel hareket yalnız o kıyafet giyiliyken (web uygun: eq.kostum), kelebek dansı RP ödülüyle açılır
        bool Uygun(Jest j) { if (j.kosul == null) return true; var a = H.Istemci; if (j.kosul == "rp") return a != null && a.Profil.HakVar("j." + j.id); string k = a != null && a.Profil.Kusam.TryGetValue("kostum", out var o) ? o as string : null; return k != null && (j.kosul == "mumya" ? k.StartsWith("mumya", StringComparison.Ordinal) : k == j.kosul); }
        public override Dugum Ciz()
        {
            em.Clear(); if (H.Istemci != null && H.M != null) for (int i = 0; i < EsyaResim.EmojiSayisi; i++) if (H.Istemci.Profil.HakVar("m." + EsyaResim.EmojiKodu(i))) em.Add(i); var L = new List<Jest>(); foreach (var j in Hepsi) if (Uygun(j)) L.Add(j); float b = Mathf.Min(300, H.Y.Boy * .86f);
            var c = new Dugum().Kare(b).Kucul(0).Kose(b / 2).Zemin("rgba(12,17,24,.72)").Kenar(1, "rgba(255,255,255,.16)").Golge("0 0 0 1px rgba(0,0,0,.5),0 14px 40px rgba(0,0,0,.5)").Tikla(() => { }, true); float d = b * .25f; for (int n = 0; n < L.Count; n++) { var j = L[n]; float a = n / (float)L.Count * 6.28319f - 1.5708f; c.Ekle(Yuv(d, Dugum.Sim(j.simge, d * .46f, "#f3f6fa"), j.ad, () => Yap(j)).Mutlak(b / 2 + Mathf.Sin(a) * b * .37f - d / 2, float.NaN, float.NaN, b / 2 + Mathf.Cos(a) * b * .37f - d / 2).Ad("je:" + j.id)); }
            c.Ekle(Dugum.Satir(Dugum.Sim("carpi", 15)).Ortala().Mutlak(b / 2 - 21, float.NaN, float.NaN, b / 2 - 21).Kare(42).Kose(21).Zemin("rgba(0,0,0,.45)").Kenar(1, "rgba(255,255,255,.25)").Tikla(Kapat).Ad("jeK")); Dugum e = null;
            if (em.Count > 0) { float s = Mathf.Min(58, H.Y.Boy * .17f); e = new Dugum().Izgara(s, s, s).Bosluk(7).Ic(9).Kose(16).Zemin("rgba(62,20,58,.72)").Kenar(1, "rgba(255,176,220,.42)").Golge("0 14px 40px rgba(0,0,0,.5)").Tikla(() => { }, true); foreach (int i in em) { int no = i; e.Ekle(Dugum.Satir(Dugum.Res(EsyaResim.EmojiAdres(i), Sigdir.Icer).EnY(86).BoyY(86)).Ortala().Kare(s).Kose(s / 2).Zemin("rgba(255,255,255,.08)").Kenar(1, "rgba(255,190,226,.3)").Tikla(() => Emoji(no)).Ad("em:" + no)); } }
            return Yuzey(new Dugum().Dolu().Zemin("radial-gradient(circle,rgba(6,9,14,.62),rgba(6,9,14,.12) 58%,rgba(6,9,14,0) 72%)").Tikla(Kapat, true), Dugum.Satir(c, e).Ortala().Bosluk(Mathf.Min(16, H.Y.En * .03f)).Dolu());
        }
        static Dugum Yuv(float d, Dugum simge, string ad, Action a) => Dugum.Sutun(simge, Dugum.Yaz(ad, 9.5f, Tip.B5, "#f3f6fa").YOrta().Lh(1.05f).EnCok(d * .94f)).Ortala().Bosluk(2).Kare(d).Kose(d / 2).Zemin("rgba(255,255,255,.07)").Kenar(1, "rgba(255,255,255,.14)").Tikla(a);
        void Yap(Jest j) { Kapat(); H.Islem.Jest(j.id); }
        void Emoji(int no) { if (H.Zaman - H.emojiT < 2.5f) return; H.emojiT = H.Zaman; H.M.Emoji(no); Kapat(); }
        public override void Kare(float dt) { if (!D.sag || D.yarali || H.Aracta || H.Izle || H.MacBitti) Kapat(); }
    }
}
