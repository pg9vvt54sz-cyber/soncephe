using System.Collections.Generic;
using SonCephe.Web.Hareket;
using SonCephe.Web.Oyun;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Dokunmatik düğmeler, silah yuvaları ve alt çubuk (web/index.html #hud, stil*.css). Dokunuşun sahibi DokunmatikGiris'tir; burası çizer. Yuvaların üstündeki küçük sekmeler (atış modu, dürbün, tür seçimi) kendi dokunuşunu alır.
    /// Ağaç yalnız görünen düğmeler, yerleri ya da eldeki silah değişince kurulur; basılı hâl, mermi ve çubuklar düğüme yazılır.
    /// </summary>
    public sealed class HudDugmeEkrani : HudEkrani
    {
        public override int Kat => -8;
        const string Alt = "#ffcf57", Hz = "rgba(13,16,20,.4)", Hc = "rgba(255,255,255,.26)", YG = "0 1px 2px #000";

        /// <summary>Bir düğmenin canlı tarafı.</summary>
        sealed class Dg { public string id; public Dugum acik, simge, halka; public bool kos; public int son = -1; }
        readonly List<Dg> D_ = new List<Dg>(); readonly Dugum[] mermi = new Dugum[3]; Dugum can, zirh, kask, yelek, kaskKap, yelekKap, iyi, bomba, iyiKap, bombaKap, zoom; ulong anahtar;

        /// <summary>id, simge, simgenin payı. Boy HudVeri'dedir.</summary>
        static readonly (string id, string sim, float oran)[] Yuvarlak =
        {
            ("bFire2", "ates", .72f), ("bFire", "ates", .72f), ("bAim", "nisan", .8f), ("bJump", "zipla", .76f), ("bCrouch", "comel", .76f), ("bProne", "yat", .76f), ("bLeanL", "egil", .76f), ("bLeanR", "egil", .76f), ("bKnife", "bicak", .76f), ("bKos", "kos", .7f), ("bJest", "jest", .6f), ("bBag", "canta", .76f), ("bReload", "sarjor", .54f)
        };
        static readonly (string id, string sim)[] Kucuk = { ("pauseBtn", "dur"), ("bBil", "bil"), ("yazB", "yaz"), ("bSpk", "spk"), ("bMic", "mik_off"), ("aGor", "gor") };

        ulong Anahtar()
        {
            ulong h = 1469598103934665603; void K(ulong v) { h = (h ^ v) * 1099511628211; } var o = HudVeri.Ogeler;
            for (int i = 0; i < o.Length; i++) { var id = o[i].id; if (id == "joy" || id == "mm" || id == "compass" || id == "pick") continue; bool g = H.Gorunur(id); if (g) { g = H.YerBul(id, out float x, out float y, out float s, out float a) || H.Duzenleniyor; if (g) K((ulong)(i + 1) * 7919 ^ (ulong)(long)(x * 64) << 40 ^ (ulong)(long)(y * 64) << 20 ^ (ulong)(long)(s * 100) << 8 ^ (ulong)(long)(a * 100)); } }
            K((ulong)H.Elindeki + 11); K((ulong)(D.secili + 9)); K((ulong)D.esyaSurumu + 77); K((ulong)D.eylemSurumu + 7777); K((H.Suda ? 1ul : 0) | (H.Havanda ? 2ul : 0) | (H.Top ? 4ul : 0) | (H.Hava ? 8ul : 0) | (H.Sofor ? 16ul : 0) | (H.K.fpp ? 32ul : 0) | (H.AltCubuk ? 64ul : 0) | (H.Duzenleniyor ? 128ul : 0) | (H.Yolcu ? 256ul : 0)); K((ulong)(H.D.bomba > 0 ? 1 : 0) + (ulong)(H.D.sis > 0 ? 2 : 0));
            for (int i = 0; i < 3; i++) K((ulong)(D.yuvalar[i].tek ? 3 : 5) + (ulong)D.yuvalar[i].id.GetHashCode()); if (H.Havanda) K((ulong)(D.havan.dugme ?? "").GetHashCode()); if (H.Duzenleniyor && H.Duzen.secili != null) K((ulong)H.Duzen.secili.GetHashCode()); K((ulong)H.Iyi().GetHashCode() + (ulong)H.BombaTuru().GetHashCode() * 3); return h;
        }

        bool Yer(string id, out float x, out float y, out float s, out float a, float varsayilan)
        {
            if (!H.Gorunur(id)) { x = y = s = a = 0; return false; } bool v = H.YerBul(id, out x, out y, out s, out a); if (varsayilan > 0 && !H.Duzen.Ozel(id)) a = varsayilan; if (!v) a *= .3f; return v || H.Duzenleniyor;
        }
        /// <summary>Ögenin kutusu: ortası, ölçeği ve saydamlığı oyuncunun düzeninden. Düzenleyicide kesik çerçeve, seçilide altın çerçeve.</summary>
        Dugum Oge(string id, float w, float h, float varsayilanSaydam, bool yuvarlak)
        {
            if (!Yer(id, out float x, out float y, out float s, out float a, varsayilanSaydam)) return null;
            var d = Kutu(x - w / 2, y - h / 2, w, h).Olcek(s).Saydam(a).Ad(id);
            if (H.Duzenleniyor) d.Ekle(new Dugum().Mutlak(-3, -3, -3, -3).Kenar(H.Duzen.secili == id ? 2 : 1, H.Duzen.secili == id ? "#ffd36b" : "rgba(255,211,107,.55)").Kose(yuvarlak ? w : 3)); return d;
        }

        public override Dugum Ciz()
        {
            D_.Clear(); anahtar = Anahtar(); var k = Yuzey(); System.Array.Clear(mermi, 0, 3); can = zirh = kask = yelek = iyi = bomba = null;
            foreach (var (id, sim, oran) in Yuvarlak) k.Ekle(Daire(id, sim, oran)); k.Ekle(Kamera(), Durbun());
            foreach (var (id, sim) in Kucuk) k.Ekle(Ust(id, sim, 30, 18)); k.Ekle(Ust("bElD", "eldurbun", 34, 22), Ust("bGoz", "serbest", 34, 22), Ust("bIsr", "hr_isr", 34, 21));
            k.Ekle(Silah(0), Silah(1), Silah(2), Kap("sMed", H.Iyi(), true), Kap("sNade", H.BombaTuru(), false), AltCubuk(), Eylem(true), Eylem(false), Yakinlastir()); return k;
        }

        // ---------------------------------------------------------------- yuvarlak düğmeler
        Dugum Daire(string id, string sim, float oran)
        {
            var o = HudDuzeni.Oge(id); float b = (float)o.en; bool ates = id == "bFire" || id == "bFire2"; if (id == "bFire" && H.Havanda) b = 84; var d = Oge(id, b, b, 0, true); if (d == null) return null; string renk = "#fff";
            if (id == "bFire" && H.Top && H.Sofor && !H.Hava) { b = 68; d.Mutlak(H.Y.Boy - H.Y.GA - 188 - 34, float.NaN, float.NaN, H.Y.En - H.Y.GR - 214 - 34).Kare(b); } // body.a-top.a-sof #bFire
            if (id == "bAim" && H.Top && H.Sofor) { b = 58; d.Mutlak(H.Y.Boy - H.Y.GA - 188 - 29, float.NaN, float.NaN, H.Y.En - H.Y.GR - 292 - 29).Kare(b); }
            if (id == "bLeanL" || id == "bLeanR") { } // iki yan aynı resmin aynasıdır
            if (!H.Duzenleniyor)
            {
                if (ates) { if (H.Elindeki == MacHud.Elde.Yumruk) { sim = "yumruk"; oran = .62f; } else if (H.Elindeki == MacHud.Elde.Bicak) sim = "bicak"; else if (H.Elindeki == MacHud.Elde.Bomba) sim = "bomba"; }
                if (id == "bAim") { if (H.Elindeki == MacHud.Elde.Bicak) { sim = "nisan_dur"; oran = .7f; } else if (H.Elindeki == MacHud.Elde.Bomba) { sim = "nisan_kapat"; renk = "#ff6a5c"; } }
            }
            if (H.Top && ates) { sim = "ates"; oran = .72f; }
            var g = new Dg { id = id, kos = id == "bKos" }; D_.Add(g); string kn = ates ? "rgba(255,255,255,.55)" : Hc; float kp = ates ? 1.5f : 1;
            d.Ekle(new Dugum().Dolu().Kose(b).Zemin(Hz).Kenar(kp, kn), g.acik = new Dugum { sonuk = true }.Dolu().Kose(b).Zemin(g.kos ? "rgba(24,92,52,.8)" : "rgba(60,46,12,.5)").Kenar(kp, g.kos ? "#6fdc6a" : Alt));
            if (id == "bFire" && H.Havanda) { d.saydam = 1; d.Ekle(Dugum.Yaz(D.havan.dugme ?? "", 21, Tip.C7, "#fff").Lh(20 / 21f).YOrta().YGolge("0 1px 2px #000").Mutlak((b - 20 * Satir(D.havan.dugme)) / 2, 0, float.NaN, 0)); return d; }
            float sb = b * oran; g.simge = Dugum.Sim(sim, sb, renk).Mutlak((b - sb) / 2 - (id == "bKos" ? 4 : 0), float.NaN, float.NaN, (b - sb) / 2); if (id == "bLeanL") g.simge.ayna = true;
            if (id == "bReload") d.Ekle(Dugum.Sim("sarjor_hal", b * .9f).Mutlak(b * .05f, float.NaN, float.NaN, b * .05f)); d.Ekle(g.simge);
            if (id == "bKos") d.Ekle(Dugum.Yaz("Koş", 9.5f, Tip.C6, "#fff").Tek().YOrta().Ara(.3f).Lh(1).Mutlak(float.NaN, 0, 4, 0));
            if (H.Suda && (id == "bJump" || id == "bCrouch")) d.Ekle(new Dugum().Mutlak(-2, -2, -2, -2).Kose(b).Kenar(2, "rgba(127,208,255,.75)"), Dugum.Yaz(id == "bJump" ? "Çık" : "Dal", 11, Tip.C6, "#fff").Tek().YOrta().Lh(1).YGolge("0 0 3px #000,0 1px 2px #000").Mutlak(b + 1, -10, float.NaN, -10));
            return d;
        }
        static int Satir(string s) { int n = 1; if (s != null) foreach (char c in s) if (c == '\n') n++; return n; }

        Dugum Kamera()
        {
            var d = Oge("bCam", 40, 40, 0, true); if (d == null) return null; var g = new Dg { id = "bCam" }; D_.Add(g);
            return d.Ekle(new Dugum().Dolu().Kose(20).Zemin(Hz).Kenar(1, Hc), g.acik = new Dugum { sonuk = true }.Dolu().Kose(20).Zemin("rgba(60,46,12,.5)").Kenar(1, Alt), g.simge = Dugum.Sim("kamera", 35).Mutlak(2.5f, float.NaN, float.NaN, 2.5f).Saydam(.8f),
                Dugum.Yaz(H.K.fpp ? "1. Şahıs" : "3. Şahıs", 10, Tip.C6, "#fff").Tek().YOrta().Lh(1).YGolge(YG).Mutlak(17, -10, float.NaN, -10));
        }
        /// <summary>Ambar'daki dürbün düğmesi (#bDur).</summary>
        Dugum Durbun()
        {
            var d = Oge("bDur", 40, 40, 0, true); if (d == null) return null; var g = new Dg { id = "bDur" }; D_.Add(g);
            return d.Ekle(new Dugum().Dolu().Kose(20).Zemin(Hz).Kenar(1, Hc), g.acik = new Dugum { sonuk = true }.Dolu().Kose(20).Zemin("rgba(60,46,12,.5)").Kenar(1, Alt), g.simge = Dugum.Sim("durbun", 26).Mutlak(2.5f, float.NaN, float.NaN, 7), Dugum.Yaz(H.DurbunAdi(), 11, Tip.C7, "#ffd777").Tek().YOrta().Lh(1).Mutlak(float.NaN, 0, 4, 0));
        }

        /// <summary>Üstteki küçük düğmeler (.ib): çerçevesiz.</summary>
        Dugum Ust(string id, string sim, float b, float sb)
        {
            var d = Oge(id, b, b, 1, true); if (d == null) return null; var g = new Dg { id = id }; D_.Add(g); string az = id == "bMic" ? "rgba(52,170,84,.8)" : id == "aGor" ? "rgba(176,64,255,.55)" : "rgba(217,161,42,.5)";
            d.Ekle(new Dugum().Dolu().Kose(b).Zemin(Hz), g.acik = new Dugum { sonuk = true }.Dolu().Kose(b).Zemin(az)); if (id == "bMic") d.Ekle(g.halka = new Dugum { sonuk = true }.Mutlak(-2, -2, -2, -2).Kose(b).Kenar(2, "#7dff9a").Golge("0 0 12px rgba(90,255,130,.7)"));
            if (id == "bMic" && H.MikAcik) sim = "mik"; if (id == "bSpk" && H.HopKapali) sim = "spk_off"; g.simge = Dugum.Sim(sim, sb, id == "bSpk" && H.HopKapali ? "#ff9c90" : "#fff").Mutlak((b - sb) / 2, float.NaN, float.NaN, (b - sb) / 2); d.Ekle(g.simge);
            string et = id == "bMic" ? H.MikEtiket : id == "bSpk" ? H.HopEtiket : null; if (!string.IsNullOrEmpty(et)) d.Ekle(Dugum.Yaz(et, 10, Tip.C6, "#e9e6da").Tek().Lh(1).YGolge(YG).Mutlak((b - 10) / 2, b + 4)); return d;
        }

        // ---------------------------------------------------------------- silah yuvaları
        Dugum Silah(int i)
        {
            string id = i == 0 ? "s1" : i == 1 ? "s2" : "s3"; float w = i == 2 ? 38 : 81, h = i == 2 ? 29 : 43; var d = Oge(id, w, h, 1, false); if (d == null) return null; var y = D.yuvalar[i]; bool dolu = y.Dolu, sec = dolu && D.secili == i; float so = sec || H.Duzenleniyor ? 1 : .75f;
            var wp = new Dugum().Mutlak(float.NaN, 0, 0, 0).Boy(29).Kirp().Zemin(sec ? "linear-gradient(180deg,rgba(70,60,30,.55),rgba(16,18,21,.72))" : "linear-gradient(180deg,rgba(38,43,48,.5),rgba(13,16,20,.62))").KenarA(sec ? 2 : 1, sec ? Alt : "rgba(255,255,255,.16)"); // PUBG Mobile: silah yuvayı boydan boya doldurur, mermi sağ altta üstüne yazılır
            if (dolu)
            {
                var r = MacResim.SilahKirpik(y.id).Mutlak(1, float.NaN, float.NaN, i == 2 ? 4 : 2).En(i == 2 ? w - 8 : w - 5).Boy(i == 2 ? 17 : 23).Saydam(so); r.parlak = true;
                mermi[i] = Dugum.Yaz(i == 2 ? 11 : 12.5f, Tip.C7, "#fff", Dugum.P(Sayilar.Al(y.mermi)), Dugum.P(" / "), Dugum.P(Sayilar.Al(y.yedek))).Tek().Lh(1).YGolge("0 1px 2px #000,0 0 3px #000").Saydam(so); if (i == 2) mermi[i].YOrta().Mutlak(float.NaN, 0, 2, 0); else mermi[i].YSag().Mutlak(float.NaN, 4, 3, 0);
                wp.Ekle(r, mermi[i]);
            }
            else wp.Ekle(Dugum.Yaz("Boş", 13, Tip.C6, "rgba(255,255,255,.55)").Tek().YOrta().Lh(1).Mutlak(8, 0, float.NaN, 0));
            d.Ekle(wp); if (i == 2 || !dolu) return d; string mod = y.tek ? "Tekli" : "Oto";
            var fm = Dugum.Yaz(10.5f, Tip.C6, "#fff", Dugum.P(mod + " "), Dugum.P("⇢", "rgba(255,255,255,.7)")).Tek().YOrta().Lh(14 / 10.5f).Boy(14).Zemin("rgba(13,16,20,.5)");
            if (sec)
            {
                fm.Mutlak(0, float.NaN, float.NaN, 0).En(w * .54f); var dr = Dugum.Yaz(H.DurbunAdi(), 11, Tip.C7, "#ffd777").Tek().YOrta().Lh(14 / 11f).Boy(14).Zemin("rgba(13,16,20,.62)").Mutlak(0, 0).En(w * .44f); d.Ekle(fm, dr);
                if (!H.Duzenleniyor) d.Ekle(Alan(() => H.Islem.AtisModu(), w * .54f, 0), Alan(() => H.Secim.DurbunAc(), w * .44f, w * .56f));
            }
            else d.Ekle(fm.Mutlak(0, float.NaN, float.NaN, w * .16f).En(w * .68f).Saydam(so).Cokgen((en, boy) => new[] { en * .09f, 0, en * .91f, 0, en, boy, 0, boy })); return d;
        }
        /// <summary>Sekmenin görünmez dokunma alanı: 10 px yukarı, 2 px aşağı taşar.</summary>
        static Dugum Alan(System.Action a, float w, float x) => new Dugum().Mutlak(-10, float.NaN, float.NaN, x).En(w).Boy(26).Tikla(a);

        /// <summary>Sağlık ve bomba yuvası, üstünde tür seçme oku (iyisec.js).</summary>
        Dugum Kap(string id, string esya, bool saglik)
        {
            var d = Oge(id, 38, 42, 0, false); if (d == null) return null; int n = H.Adet(esya); bool sec = !saglik && H.Elindeki == MacHud.Elde.Bomba;
            if (saglik && H.Aracta && !H.Duzenleniyor && H.Sofor) { float x = H.Hava ? H.Y.En / 2 - 78 - 19 : System.Math.Max(H.Y.En / 2 - 206, 214 + H.Y.GS), al = H.Y.GA + 14; if (H.Y.En <= 760) { al = H.Y.GA + 6; if (!H.Hava) x = 130 + H.Y.GS; } d.Mutlak(H.Y.Boy - al - 42, float.NaN, float.NaN, x).Saydam(.9f); } // body.a-sof #sMed
            var kutu = new Dugum().Dolu().Kose(2).Zemin("rgba(13,16,20,.5)").Kenar(1, sec ? "#ff5140" : "rgba(255,255,255,.14)"); if (sec) kutu.Golge("inset 0 0 0 1px #ff5140");
            var say = Dugum.Yaz(Sayilar.Al(n), 12, Tip.C6, "#fff").Tek().Lh(1).YSag().Mutlak(float.NaN, 4, 2, 0); var r = Dugum.Res(MacResim.Esya(esya), Sigdir.Icer).Mutlak(3.5f, float.NaN, float.NaN, 3.5f).Kare(31); var kap = new Dugum().Dolu().Ekle(r).Solar(n > 0 ? 1 : .4f); if (saglik) { iyi = say; iyiKap = kap; } else { bomba = say; bombaKap = kap; }
            d.Ekle(kutu, kap, say, Dugum.Satir(new Dugum().Kare(9).KenarS(2, "#fff").KenarU(2, "#fff").Don(45).Otele(0, 0, 0, 2)).Ortala().Mutlak(-16, 1, float.NaN, 1).Boy(15).Kose(3, 3, 0, 0).Zemin("linear-gradient(rgba(12,15,18,.42),rgba(12,15,18,.72))"));
            if (!H.Duzenleniyor) d.Ekle(new Dugum().Mutlak(-32, -8, float.NaN, -8).Boy(31).Tikla(() => H.Secim.TurAc(saglik))); return d;
        }

        /// <summary>Zırh, can, kask ve yelek (#altBar).</summary>
        Dugum AltCubuk()
        {
            if (!H.AltCubuk) return null; float x = (H.Y.En - H.Y.GS - H.Y.GR) / 2 + H.Y.GS - 103, y = H.Y.Boy - 16; // ekranın en altı
            kask = Dugum.Yaz("0", 11, Tip.C6, "#fff").Tek().Lh(1).YGolge(YG).Mutlak(1, float.NaN, float.NaN, 15).En(24); yelek = Dugum.Yaz("0", 11, Tip.C6, "#fff").Tek().Lh(1).YGolge(YG).Mutlak(1, float.NaN, float.NaN, 15).En(24);
            return Kutu(x, y, 206, 13).Ekle(new Dugum().Mutlak(0, float.NaN, float.NaN, 0).En(136).Boy(2.5f).Zemin("rgba(0,0,0,.4)").Ekle(zirh = new Dugum().Mutlak(0, float.NaN, float.NaN, 0).En(136).Boy(2.5f).Zemin("#6db4ff")),
                new Dugum().Mutlak(6.5f, float.NaN, float.NaN, 0).En(136).Boy(7).Zemin("rgba(0,0,0,.45)").Ekle(can = new Dugum().Mutlak(0, float.NaN, float.NaN, 0).En(136).Boy(7).Zemin(D.can < 30 ? "#e5483b" : "#eef0f2")),
                kaskKap = new Dugum().Mutlak(0, float.NaN, float.NaN, 142).En(34).Boy(13).Ekle(Dugum.Sim("kask", 13).Mutlak(0, float.NaN, float.NaN, 0), kask).Solar(1), yelekKap = new Dugum().Mutlak(0, float.NaN, float.NaN, 177).En(34).Boy(13).Ekle(Dugum.Sim("yelek", 13).Mutlak(0, float.NaN, float.NaN, 0), yelek).Solar(1));
        }

        /// <summary>Duruma göre çıkan düğme: ortada kaldır/topa geç (bAct), solunda kapı/bin (bUse).</summary>
        Dugum Eylem(bool orta)
        {
            var e = H.EylemVar(orta); if (e == null || !H.Gorunur(orta ? "bAct" : "bUse")) return null; var v = e.Value; bool kapi = v.id.StartsWith("kapi", System.StringComparison.Ordinal); float b = orta ? 62 : 54; var d = Oge(orta ? "bAct" : "bUse", b, b, 1, true); if (d == null) return null;
            if (orta && H.Havanda) d.Mutlak(H.Y.Boy - H.Y.GA - 30 - b, float.NaN, float.NaN, H.Y.En - H.Y.GR - (H.Y.En <= 820 ? 204 : 212) - b); // body.havanda #bAct
            var g = new Dg { id = orta ? "bAct" : "bUse" }; D_.Add(g); string renk = orta || kapi ? "#ffe3a0" : "#fff"; g.acik = new Dugum { sonuk = true }.Dolu().Kose(b).Zemin("rgba(60,46,12,.5)");
            d.Ekle(new Dugum().Dolu().Kose(b).Zemin("rgba(13,16,20,.62)").Kenar(1.5f, orta || kapi ? "rgba(255,207,87,.85)" : "rgba(255,255,255,.55)"), g.acik);
            return d.Ekle(Dugum.Sutun(orta && string.IsNullOrEmpty(v.simge) ? null : Dugum.Sim(string.IsNullOrEmpty(v.simge) ? "kullan" : v.simge, 23, renk).Kendi(Hiza.Orta), Dugum.Yaz(v.yazi, orta ? 13 : kapi ? 10.5f : 12, Tip.C7, renk).Lh(1.05f).YOrta()).Bosluk(1).Dagit(Dagit.Orta).Dolu().Ic(0, 5));
        }

        /// <summary>6x/8x büyütme sürgüsü (optik.js #zmK).</summary>
        Dugum Yakinlastir()
        {
            var o = Oge("zmK", 44, 234, 1, false); if (o == null) return null; var z = D.buyutme; float az = z.var ? z.az : 1, cok = z.var ? z.cok : 6; if (H.Y.En <= 844 && H.Y.Boy <= 450 && !H.Duzen.Ozel("zmK")) o.ust = .42f * H.Y.Boy - 117;
            zoom = Dugum.Yaz(Buyutme(z.var ? z.simdi : az), 17, Tip.O7, "#fff").Tek().YOrta().Lh(1).Ic(3, 0).Zemin("rgba(10,13,16,.72)").Kenar(1, "rgba(255,207,87,.45)").Kose(4).Mutlak(0, 0, float.NaN, 0); float ray = 234 - 23 - 5 - 27 - 5 - 9 - 9 - 5 - 27; float t = z.var && cok > az ? (z.simdi - az) / (cok - az) : 0;
            Dugum Bt(string yz, float yy, float k) => Dugum.Yaz(yz, 20, Tip.C7, "#fff").Tek().YOrta().Lh(1.2f).Zemin("rgba(10,13,16,.6)").Kenar(1, "rgba(255,255,255,.22)").Kose(6).Mutlak(yy, float.NaN, float.NaN, 3).En(38).Boy(27).Tikla(() => H.Buyut(D.buyutme.simdi + k));
            zoomTopuz = new Dugum().Mutlak(ray * (1 - t) - 8, float.NaN, float.NaN, 7).En(30).Boy(16).Kose(5).Zemin("linear-gradient(#f4f6f8,#b9c0c8)").Golge("0 1px 5px rgba(0,0,0,.65)").Ekle(new Dugum().Mutlak(7, 7, float.NaN, 7).Boy(2).Kose(1).Zemin("#59616a"));
            zoomDolu = new Dugum().Mutlak(ray * (1 - t), float.NaN, float.NaN, 19).En(6).Boy(ray * t + 3).Kose(4).Zemin(Alt); zoomRay = ray; var r = new Dugum().Mutlak(23 + 5 + 27 + 5 + 9, float.NaN, float.NaN, 0).En(44).Boy(ray).Cek(c => { float k = 1 - c.y / c.boy; k = k < 0 ? 0 : k > 1 ? 1 : k; H.Buyut(D.buyutme.az + (D.buyutme.cok - D.buyutme.az) * k); }).Ekle(new Dugum().Mutlak(-3, float.NaN, -3, 19).En(6).Kose(4).Zemin("rgba(10,13,16,.72)").Kenar(1, "rgba(255,255,255,.28)"), zoomDolu);
            for (int i = (int)az; i <= (int)cok; i++) r.Ekle(Dugum.Yaz(Sayilar.Al(i), 11, Tip.C6, "rgba(255,255,255,.8)").Tek().YSag().Lh(1).YGolge(YG).Mutlak(ray * (1 - (cok > az ? (i - az) / (cok - az) : 0)) - 5.5f, 31).En(12)); return o.Ekle(zoom, Bt("+", 28, 1), r.Ekle(zoomTopuz), Bt("−", 207, -1));
        }
        Dugum zoomTopuz, zoomDolu; float zoomRay, sonZoom = -1;
        static string Buyutme(float v) { int k = (int)(v * 10 + .5f); return k % 10 == 0 ? Sayilar.Al(k / 10) + "x" : Sayilar.Al(k / 10) + "," + Sayilar.Al(k % 10) + "x"; }

        // ---------------------------------------------------------------- her kare
        public override void Kare(float dt)
        {
            if (Anahtar() != anahtar) { Yenile(); if (dt > 0) return; }
            for (int i = 0; i < D_.Count; i++)
            {
                var g = D_[i]; int v = Acik(g.id) ? 1 : 0; if (g.halka != null) g.halka.Gorun(H.MikKonusuyor); if (v == g.son) continue; g.son = v; g.acik.Gorun(v == 1); if (g.simge != null && g.id[0] == 'b' && g.id != "bSpk" && g.id != "bMic") g.simge.BoyaKoy(v == 0 ? Bosken(g.id) : g.kos ? "#dcffd8" : g.id == "bGoz" || g.id == "bElD" ? "#ffe9ae" : Alt);
            }
            for (int i = 0; i < 3; i++) { var m = mermi[i]; if (m == null) continue; var y = D.yuvalar[i]; string a = Sayilar.Al(y.mermi), b = Sayilar.Al(y.yedek); if (ReferenceEquals(m.yazi[0].yazi, a) && ReferenceEquals(m.yazi[2].yazi, b)) continue; m.yazi[0].yazi = a; m.yazi[2].yazi = b; m.Tazele(); }
            if (iyi != null) { int n = H.Adet(H.Iyi()); iyi.YaziKoy(Sayilar.Al(n)); iyiKap.SolmaKoy(n > 0 ? 1 : .4f); } if (bomba != null) { int n = H.Adet(H.BombaTuru()); bomba.YaziKoy(Sayilar.Al(n)); bombaKap.SolmaKoy(n > 0 ? 1 : .4f); }
            if (can != null)
            {
                bool az = D.can < 30; if (az != canAz) { canAz = az; Yenile(); } can.EnKoy(136 * Ora(D.can)); zirh.EnKoy(136 * Ora(H.YelekYuzde)); bool kv = D.kaskSeviye > 0 && D.kaskDayanim > 0, yv = H.YelekYuzde > 0; int kd = kv ? (int)(D.kaskDayanim + .5f) : 0, yd = yv ? (int)(H.YelekYuzde + .5f) : 0;
                kask.YaziKoy(Sayilar.Al(kd)); yelek.YaziKoy(Sayilar.Al(yd)); kask.RenkKoy(kv && kd < 35 ? "#ff8a78" : "#fff"); yelek.RenkKoy(yv && yd < 35 ? "#ff8a78" : "#fff"); kaskKap.SolmaKoy(kv ? 1 : .35f); yelekKap.SolmaKoy(yv ? 1 : .35f);
            }
            if (zoom != null && D.buyutme.var && D.buyutme.simdi != sonZoom) { sonZoom = D.buyutme.simdi; var z = D.buyutme; float t = z.cok > z.az ? (z.simdi - z.az) / (z.cok - z.az) : 0; zoom.YaziKoy(Buyutme(z.simdi)); zoomTopuz.YerKoy(zoomTopuz.x, zoomRay * (1 - t) - 8); zoomDolu.h = zoomRay * t + 3; zoomDolu.YerKoy(zoomDolu.x, zoomRay * (1 - t)); zoomDolu.Tazele(); }
        }
        bool canAz; static float Ora(float v) => v < 0 ? 0 : v > 100 ? 1 : v / 100;
        Renk Bosken(string id) => id == "bAim" && H.Elindeki == MacHud.Elde.Bomba ? "#ff6a5c" : Renk.Beyaz;
        bool Acik(string id)
        {
            var k = H.K; if (H.Duzenleniyor) return false; if (k.basili(id)) return id != "bMic" && id != "bSpk"; switch (id)
            {
                case "bFire": return k.ates && !k.basili("bFire2"); case "bAim": return k.nisan; case "bCrouch": return k.durus == 1 && !H.Suda; case "bProne": return k.durus == 2 && !H.Suda; case "bLeanL": return k.egil < 0; case "bLeanR": return k.egil > 0; case "bKos": return k.kos; case "bGoz": return k.goz; case "bElD": return D.elDurbunu; case "bIsr": return H.Isaretim.HasValue; case "bMic": return H.MikAcik; case "aGor": return H.Secim.GarajAcik; default: return false;
            }
        }
    }
}
