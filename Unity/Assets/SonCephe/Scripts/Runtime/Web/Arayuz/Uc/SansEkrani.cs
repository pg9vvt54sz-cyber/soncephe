using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Mağaza (web/sans.js): solda seçili eşyanın büyük görünümü (Buz Diyarı tasarımdaki resmiyle, ötekiler 3B), sağda eşya kartları, olasılıklar, 1 (60 UC) ve 5 (250 UC) açma, ışığın dolaştığı sahne ve sonuç. Çıkan eşya sunucudan gelir.
    /// Lobideki alışveriş arabası, "Mağaza" kartı ve envanterdeki "MAĞAZAYA GİT" açar.
    /// </summary>
    public sealed class SansEkrani : MagazaTabani
    {
        static readonly (string k, string ad)[] Kat_ = { ("", "Tümü"), ("o", "Silah"), ("y", "Kıyafet"), ("e", "Eldiven") };
        static readonly string[] Renk = { "#7d8a94", "#a9bac8", "#4fb3ff", "#c77dff", "#ffb02e", "#ff3b3b" };
        public string sec = ""; string kat = "", hata = ""; public override Konu Konular => Konu.Cuzdan | Konu.Hesap;
        // çevirme: 0 yok, 1 dönüyor, 2 yavaşlıyor, 3 sonuç
        int asama, isik, adet, kalanAdim, toplamAdim; double sonraki, bas; bool atla; SansSonucu[] sonuc; (Esya e, int uc)[] halka;
        Sans S => A.Sans; bool Hazir => S.TekFiyat > 0;
        public override void Acildi() => Cek();
        async void Cek() { hata = ""; if (!A.Baglanti.Bagli) hata = "Mağaza oyun sunucusuna bağlıyken çalışır."; else try { await S.Yenile(); } catch (AgHata h) { hata = Hata(h); } if (Acik) Yenile(); }
        public override void Geri() { if (asama == 1 || asama == 2) { atla = true; return; } if (asama == 3) { asama = 0; Yenile(); return; } if (olas) { olas = false; Yenile(); return; } if (tam) { tam = false; Yenile(); return; } Kapat(); }

        static double Say(object o) => o is double d ? d : 0;
        double Oran(int sn) => S.Tablolar.TryGetValue("oran", out var o) ? o is List<object> l ? sn < l.Count ? Say(l[sn]) : 0 : o is Dictionary<string, object> d && d.TryGetValue(sn.ToString(), out var v) ? Say(v) : 0 : 0;
        double Iade(int sn) => S.Tablolar.TryGetValue("iade", out var o) ? o is List<object> l ? sn < l.Count ? Say(l[sn]) : 0 : o is Dictionary<string, object> d && d.TryGetValue(sn.ToString(), out var v) ? Say(v) : 0 : 0;
        string Yuz(double p) => "%" + (p * 100 / S.Pay).ToString("0.###", Kit.Tr);
        List<(Esya e, int sn, double p)> Esyalar() { var L = new List<(Esya, int, double)>(); foreach (var x in S.Liste) if (x is List<object> l && l.Count > 1) { var e = EsyaKatalogu.Hak(l[0] as string); if (e != null) L.Add((e, (int)Say(l[1]), l.Count > 2 ? Say(l[2]) : 0)); } return L; }
        int Adet(int sn) { int n = 0; foreach (var x in S.Liste) if (x is List<object> l && l.Count > 1 && (int)Say(l[1]) == sn) n++; return n; }
        int Fiyat(int n) => n == 1 ? S.TekFiyat : S.BesFiyat;

        // tasarımdaki kart resimleri ve adları: eşya anahtarı → Arayuz/Magaza/e_<ad>; sıraları da tasarımdaki gibidir
        static readonly (string k, string r, string ad)[] Kart = { (Buz, "buzdiyari", "Buz Diyarı"), ("o.M416.5", "maskara", "Maskara"), ("y.canta.turk", "turk", "Ay Yıldız Çantası"), ("y.kostum.atesperisi", "atesperisi", "Ateş Perisi"), ("y.kostum.gecekralicesi", "gecekralicesi", "Gece Kraliçesi"), ("y.kostum.zumrutfiravun", "zumrutfiravun", "Zümrüt Firavun"), ("y.kostum.buzkuzgunu", "buzkuzgunu", "Buz Kuzgunu"), ("e.fatih", "fatih", "Fatih Eldiven") };
        const string Buz = "o.M416.1"; const float IzBoy = 241;
        static int KartNo(string h) { for (int i = 0; i < Kart.Length; i++) if (Kart[i].k == h) return i; return -1; }
        static string Adi(Esya e) { int i = KartNo(e.Hak); if (i >= 0) return Kart[i].ad; string a = e.Ad; return a.StartsWith("M416 - ", StringComparison.Ordinal) ? a.Substring(7) : a.StartsWith("M416 ", StringComparison.Ordinal) ? a.Substring(5) : a; }
        bool tam, olas, cevrik, ilk = true; float cekilen;
        List<(Esya e, int sn, double p)> Sirali()
        {
            var l = Esyalar(); if (kat.Length > 0) l.RemoveAll(x => x.e.Hak[0] != kat[0]); var sira = new Dictionary<Esya, int>(); foreach (var x in l) sira[x.e] = sira.Count; int N(Esya e) { int i = KartNo(e.Hak); return i < 0 ? 99 : i; }
            l.Sort((a, b) => { int x = N(a.e), y = N(b.e); return x != y ? x - y : b.sn != a.sn ? b.sn - a.sn : b.p != a.p ? b.p.CompareTo(a.p) : sira[a.e] - sira[b.e]; }); return l;
        }
        void Goster(int i, int toplam) { float s = i / 4 * IzBoy * u, pen = 488 * u, k = kayma.TryGetValue("iz", out float v) ? v : 0, en = Math.Max(0, (toplam + 3) / 4 * IzBoy * u + 2 * u - pen); if (s < k) k = s; else if (s + IzBoy * u > k + pen) k = s + IzBoy * u - pen; kayma["iz"] = Math.Max(0, Math.Min(en, k)); }
        void Git(int y) { var l = Sirali(); if (l.Count == 0) return; int i = l.FindIndex(x => x.e.Hak == sec); i = (i + y + l.Count) % l.Count; sec = l[i].e.Hak; cevrik = false; Goster(i, l.Count); Yenile(); }

        public override Dugum Ciz()
        {
            Hesapla(); var serit = Serit_(Bas_("MAĞAZA"), UcKutu(0, () => { if (asama == 0) O.Sayfa("uc"); })); if (!Hazir) return new Dugum().Dolu().Zemin(Gece).Ekle(hata.Length > 0 ? Bekle(hata, Cek) : Dugum.Sutun(Kit.Halka(30, "#ffcf6a"), T("Mağaza açılıyor…", 34, "#fff", Tip.C6)).Ortala().Bosluk(16 * u).Dolu(), serit);
            var hep = Esyalar(); if (hep.Count == 0) return new Dugum().Dolu().Zemin(Gece).Ekle(Zemin_("magaza", "#050d1a", "rgba(5,13,26,0)"), Dugum.Sutun(T("Mağazada şu an satılan eşya yok.", 38, "#fff", Tip.C6)).Ortala().Dolu(), serit); if (!hep.Exists(x => x.e.Hak == sec)) { var l = Sirali(); sec = l.Count > 0 ? l[0].e.Hak : ""; } if (ilk) { ilk = false; var l = Sirali(); Goster(Math.Max(0, l.FindIndex(x => x.e.Hak == sec)), l.Count); } var s = hep.Find(x => x.e.Hak == sec);
            var k = new Dugum().Dolu(); if (tam) k.Zemin("#050d1a").Ekle(Q(Rs("magaza").Kesit(0, 0, .472f, 1), 464, 0, 870, 853), Q(new Dugum().Zemin("linear-gradient(90deg,#050d1a,rgba(5,13,26,0))"), 463, 0, 170, 853), Q(new Dugum().Zemin("linear-gradient(90deg,rgba(5,13,26,0),#050d1a)"), 1165, 0, 170, 853)); else k.Ekle(Zemin_("magaza", "#050d1a", "rgba(5,13,26,0)"));
            if (s.e != null) Vitrin(k, s.e, s.sn); if (!tam) k.Ekle(Pano_(hep)); k.Ekle(serit); if (olas) k.Ekle(Olasilik(s)); if (asama == 1 || asama == 2) k.Ekle(Sahne_()); else if (asama == 3) k.Ekle(Sonuc()); return k;
        }

        // ---------------------------------------------------------------- soldaki büyük görünüm
        static readonly string[] AdUst = { "#fff", "#fff", "#eaf4ff", "#f6eaff", "#fff6dc", "#ffe9e0" }, AdAlt = { "#7d90a8", "#8fa2b8", "#4b9cf2", "#ab66f2", "#eea028", "#e63c30" };
        void Vitrin(Dugum k, Esya e, int sn)
        {
            bool buz = e.Hak == Buz, uc3 = EsyaResim.UcBoyutlu(e.Hak) && O.Onizleme != null && (!buz || cevrik || tam), boyda = uc3 && e.Hak.StartsWith("y.", StringComparison.Ordinal) && !e.Hak.StartsWith("y.parasut", StringComparison.Ordinal);
            float x = tam ? 322 : boyda ? 68 : 78, y = tam ? boyda ? 84 : 120 : boyda ? 212 : 218, w = tam ? 1200 : boyda ? 780 : 760, h = tam ? boyda ? 640 : 520 : boyda ? 428 : 372; string kim = "sade:" + e.Hak;
            if (!boyda) k.Ekle(Q(Dugum.Sutun(Dugum.Yaz("360°", 27 * q, Tip.C7, "#fff").Lh(1.18f).Tek().YOrta().YGolge("0 1px 2px #000"), Dugum.Sim("mz_don", 100 * q, "#fff").Boy(40 * q).Dis(-11 * q, 0, 0, 0)).Diz(Hiza.Orta), (tam ? 464 : 0) + 408, 562, 100, 72));
            float kay = tam ? 464 : 0; Dugum g; if (uc3) g = Q(Onizle(kim, w * q, h * q, () => EsyaResim.Hak(e.Hak, w * .62f * q, h * .9f * q)), x, y, w, h);
            else if (buz) g = Q(Rs("silah", Sigdir.Icer), 60 + kay, 190, 820, 380); else g = Q(Dugum.Satir(EsyaResim.Hak(e.Hak, 600 * q, 380 * q)).Ortala(), 60 + kay, 205, 800, 420);
            if (!uc3) g.Cek(c => { if (c.basladi) cekilen = 0; cekilen += Math.Abs(c.dx) + Math.Abs(c.dy); if (cekilen > 14 && !cevrik && O.Onizleme != null && EsyaResim.UcBoyutlu(sec)) { cevrik = true; Yenile(); } }).Ad("onizleme"); k.Ekle(g);
            k.Ekle(Dugum.Satir(Rs("yildiz").En(42 * q).Boy(40 * q).Kucul(0).Boya(sn == 5 ? "#fff" : Renk[sn]), Dugum.Yaz(EsyaKatalogu.Nadirlik[sn], 33 * q, Tip.C6, "#f7dd9c").Italik().Lh(1).Tek().YGolge("0 1px 3px #000")).Diz(Hiza.Orta).Bosluk(8 * q).Boy(46 * q).Mutlak(qy + 92 * q, float.NaN, float.NaN, 189 * q));
            if (buz) k.Ekle(Q(Rs("buzad"), 160, 132, 392, 94)); else { string a = Kit.Buyuk(Adi(e)); float b = Math.Min(78, 78 * 15f / Math.Max(15, a.Length)); k.Ekle(Dugum.Yaz(a, b * q, Tip.C7, AdUst[sn]).YGecis(AdAlt[sn]).Italik().Lh(1).Tek().YGolge("0 2px 3px rgba(0,0,0,.8)").Mutlak(qy + (138 + (78 - b) / 2) * q, float.NaN, float.NaN, 165 * q)); }
            Dugum Ok(int yon) => Dugum.Satir(Dugum.Sim("so_sol", 64 * q, "#fff3d2").Don(yon > 0 ? 180 : 0)).Ortala().Tikla(() => Git(yon)).Ad(yon < 0 ? "onceki" : "sonraki"); float oe = Math.Max(44, 72 * q), ob = Math.Max(48, 92 * q), oy = qy + 397 * q - ob / 2;
            k.Ekle(Ok(-1).En(oe).Boy(ob).Mutlak(oy, float.NaN, float.NaN, Math.Max(olcu.Sol - 6, 18 * q)), tam ? Ok(1).En(oe).Boy(ob).Mutlak(oy, Math.Max(olcu.Sag - 6, 18 * q)) : Ok(1).En(oe).Boy(ob).Mutlak(oy, float.NaN, float.NaN, 862 * q - oe));
            Dugum B(string sim, string ad, float bx, float bw, Action a, string n) => Q(Ks(Dugum.Satir(Dugum.Sim(sim, 35 * q, "#f9efd8"), Dugum.Yaz(ad, 31 * q, Tip.C6, "#f9efd8").Lh(1).Tek()).Ortala().Bosluk(12 * q), 12, "rgba(10,16,26,.82)", "rgba(214,198,164,.62)").Tikla(a).Ad(n), (tam ? 464 : 0) + bx, 754, bw, 58);
            k.Ekle(B("mz_bilgi", "Olasılıklar", 203, 245, () => { olas = true; Yenile(); }, "olasilik"), B("mz_tam", tam ? "Kapat" : "Ön İzleme", 486, 250, () => { if (!tam && !EsyaResim.UcBoyutlu(sec)) { Y.Uyari("Bu eşyanın 3B görünümü yok"); return; } tam = !tam; cevrik = false; Yenile(); }, "tamekran"));
        }

        // ---------------------------------------------------------------- sağdaki pano
        static readonly string[] KatSim = { "mz_izgara", "mz_tufek", "mz_ceket", "mz_el" };
        static string KartZemin(int sn) { string[] a = { "#39434f", "#66717c", "#31709f", "#7a50a0", "#a07227", "#9c2a2c" }, b = { "#10161f", "#1c2531", "#112336", "#26193a", "#2d2216", "#2b121a" }; return $"radial-gradient(60% 60% at 50% 46%,{a[sn]},{b[sn]})"; }
        /// <summary>Kartın resmi: tasarımdaki resmi varsa kutuyu doldurur, yoksa eşyanın küçük resmi ışıklı zeminde durur.</summary>
        Dugum KartResim(Esya e, int sn, float w, float h, float r)
        {
            int i = e != null ? KartNo(e.Hak) : -1; if (i >= 0) return Rs("e_" + Kart[i].r, Sigdir.Kapla).En(w).Boy(h).Kose(r, r, 0, 0);
            return Dugum.Satir(e != null ? EsyaResim.Hak(e.Hak, w * .86f, h * .86f) : Dugum.Sim("uc_yildiz", h * .5f)).Ortala().En(w).Boy(h).Kose(r, r, 0, 0).Zemin(KartZemin(Math.Max(0, Math.Min(5, sn))));
        }
        Dugum Pano_(List<(Esya e, int sn, double p)> hep)
        {
            var l = Sirali(); int var = 0; foreach (var x in hep) if (O.Dolap.Acik(x.e)) var++; Dugum P(Dugum d, float x, float y, float w, float h) => d.En(w * u).Boy(h * u).Mutlak(y * u, float.NaN, float.NaN, x * u);
            var nav = Dugum.Satir().Diz(Hiza.Orta).Ic(0, 22 * u, 0, 18 * u); for (int i = 0; i < Kat_.Length; i++) { string kk = Kat_[i].k; bool on = kat == kk; if (i > 0) nav.Ekle(Dikme(26, "#9a7a45")); nav.Ekle(Dugum.Satir(Dugum.Sim(KatSim[i], (i == 1 ? 62 : 33) * u, "#f2cf86").Boy(33 * u), T(Kat_[i].ad, 31, "#f4e7c8", Tip.C6).Lh(1)).Ortala().Bosluk(15 * u).Boy(62 * u).Esne().Tikla(() => { kat = kk; kayma["iz"] = 0; Yenile(); }).Ad("kat-" + kk).Ekle(on ? new Dugum().Boy(Math.Max(2, 6 * u)).Kose(3 * u).Zemin("linear-gradient(#ffd84f,#ffab17)").Golge("0 0 6px #ff9d00").Mutlak(float.NaN, 30 * u, -1, 38 * u) : null)); }
            float ce = (910 - 24) / 4f; var iz = new Dugum().Izgara(ce * u, ce * u, ce * u, ce * u).Bosluk(8 * u, 10 * u).Ic(4 * u, 4 * u, 8 * u, 4 * u).Kaydir("iz"); foreach (var x in l) iz.Ekle(EsyaKarti(x.e, x.sn, ce, 231));
            var ilerleme = new Dugum().Ekle(Dugum.Satir(Dugum.Sim("mz_yigin", 39 * u, "#f2cb7c"), T($"{var}/{hep.Count} eşya sende", 34, "#fff2d4", Tip.C6).Lh(1)).Diz(Hiza.Orta).Bosluk(19 * u).Boy(39 * u), new Dugum().Boy(24 * u).Kose(12 * u).Kenar(Math.Max(1, 2 * u), "#c29145").Zemin("#131824").Mutlak(float.NaN, 0, 0, 0).Ekle(var == 0 ? null : new Dugum().Mutlak(2 * u, float.NaN, 2 * u, 2 * u).En(Math.Max(16, 346 * (float)var / Math.Max(1, hep.Count)) * u).Kose(8 * u).Zemin("linear-gradient(#ffd873,#f5a21c)")));
            return R(new Dugum().Kenar(1, "rgba(160,186,216,.28)").Kose(20 * u).Zemin("linear-gradient(rgba(9,19,34,.78),rgba(7,15,27,.5))").Ekle(P(nav, 0, 0, 940, 62), new Dugum().Mutlak(62 * u, 0, float.NaN, 0).Boy(1).Zemin("rgba(160,186,216,.22)"), P(iz, 4, 78, 918, 488), P(KaydirmaCubugu(iz), 925, 82, 7, 480), P(ilerleme, 8, 611, 354, 80), P(AcDugme(1), 384, 597, 264, 108), P(AcDugme(5), 665, 597, 264, 108)), 16, 94, 940, 727);
        }
        Dugum EsyaKarti(Esya e, int sn, float w, float h)
        {
            bool on = e.Hak == sec, sende = O.Dolap.Acik(e); string hk = e.Hak; float r = 14 * u; return new Dugum().Boy(h * u).Kose(r).Zemin("#0a101b").Golge(on ? "0 0 9px rgba(255,190,60,.8)" : "").Tikla(() => { if (sec == hk) return; sec = hk; cevrik = false; Yenile(); }).Ad("esya-" + hk).Ekle(
                KartResim(e, sn, w * u, (h - 44) * u, r), new Dugum().Mutlak(float.NaN, 0, 43 * u, 0).Boy(1).Zemin("rgba(210,216,226,.3)"), Dugum.Yaz(Adi(e), Math.Max(11, 28 * u), Tip.C6, "#fff6e4").Lh(1).Tek().YOrta().Boy(44 * u).Ic(0, 6 * u).Mutlak(float.NaN, 0, 0, 0),
                sende ? Dugum.Satir(Dugum.Sim("mz_tik", 22 * u, "#fff")).Ortala().Kare(32 * u).Kose(16 * u).Zemin("radial-gradient(50% 50% at 50% 50%,#2fb344,#158a2c)").Mutlak(6 * u, 11 * u) : null, new Dugum().Dolu().Kose(r).Kenar(on ? Math.Max(1.6f, 3.2f * u) : Math.Max(1, 1.8f * u), on ? "#ffe29a" : "rgba(196,204,214,.5)"));
        }
        Dugum AcDugme(int n)
        {
            bool az = A.Cuzdan.Uc < Fiyat(n) && S.Belirsiz != n, on = n == 5; var d = Dugum.Sutun(T(n + " AÇ", 42, "#fff3d6").Italik().Lh(1), Dugum.Satir(Dugum.Sim("uc_yildiz", 34 * u), T(Kit.Sayi(Fiyat(n)) + " UC", 34, "#fff3d6", Tip.C6).Lh(1)).Diz(Hiza.Orta).Bosluk(10 * u)).Ortala().Bosluk(10 * u).Saydam(az ? .62f : 1);
            return Ks(Dugum.Sutun(d).Ortala(), 14, on ? "linear-gradient(160deg,#c9281b,#8d0d0d 52%,#b81c12)" : "linear-gradient(#1a2434,#0c131f)", on ? "#ffbf6c" : "#dfb469", 2.8f).Golge(on ? "0 0 8px rgba(255,50,20,.65)" : "").Tikla(() => Cevir(n)).Ad("cevir" + n);
        }

        // ---------------------------------------------------------------- olasılıklar
        Dugum Olasilik((Esya e, int sn, double p) s)
        {
            float b = Math.Max(12, 27 * u); Dugum H(string y) => Dugum.Yaz(y, Math.Max(13, 28 * u), Tip.C7, "#ffd98a").Lh(1.2f).Dis(14 * u, 0, 4 * u, 0).Kucul(0); Dugum P(string y) => Dugum.Yaz(y, b, Tip.C6, "#d5dbe4").Lh(1.38f).Dis(10 * u, 0, 0, 0).Kucul(0);
            var t = Dugum.Sutun().Kucul(0); void Sr(string a, string o, string c, string r) => t.Ekle(Dugum.Satir(Dugum.Yaz(a, b, Tip.C6, r ?? "#d5dbe4").Lh(1.2f).Tek().Esne(), Dugum.Yaz(o ?? "", b, Tip.C6, "#d5dbe4").Lh(1.2f).Tek().Esne(), Dugum.Yaz(c, b, Tip.C7, "#fff").Lh(1.2f).Tek().YSag().Esne(.8f)).Ic(4 * u, 6 * u).KenarA(1, "rgba(255,255,255,.08)")); for (int n = 5; n > 0; n--) Sr(EsyaKatalogu.Nadirlik[n], Adet(n) + " eşya", Yuz(Oran(n)), Renk[n]);
            if (S.Tablolar.TryGetValue("teselli", out var te) && te is List<object> tl) foreach (var x in tl) if (x is List<object> l && l.Count > 1) Sr(Kit.Sayi(Say(l[0])) + " UC teselli", null, Yuz(Say(l[1])), null); double gun = S.Tablolar.TryGetValue("kazanc", out var kz) && kz is Dictionary<string, object> kd && kd.TryGetValue("gun", out var gv) ? Say(gv) : 0;
            var ic = Dugum.Sutun(s.e == null ? null : Dugum.Satir(Dugum.Yaz(Adi(s.e), 31 * u, Tip.C7, "#fff").Lh(1.2f).Tek(), Dugum.Yaz(EsyaKatalogu.Nadirlik[s.sn], 31 * u, Tip.C6, Renk[s.sn]).Lh(1.2f).Tek(), Dugum.Bos(), Dugum.Yaz("çıkma şansı " + Yuz(s.p), 31 * u, Tip.C6, "#ffe2a0").Lh(1.2f).Tek()).Diz(Hiza.Orta).Bosluk(18 * u).Ic(12 * u, 18 * u).Zemin("rgba(255,255,255,.06)").KenarS(Math.Max(2, 5 * u), Renk[s.sn]).Dis(4 * u, 0, 6 * u, 0).Kucul(0),
                H("HER AÇILIŞTA"), t, P($"Her eşyanın kendi şansı vardır; eşyayı seçip buraya gelince en üstte yazar. Sende olan bir eşya yeniden çıkarsa UC iadesi alırsın: Sıradan {Iade(1)}, Nadir {Iade(2)}, Destansı {Iade(3)}, Efsane {Iade(4)}, Kızıl Efsane {Iade(5)}."), H("UC NASIL KAZANILIR"), P($"Oyuna her gün girince {gun} UC. RP ödüllerinde de UC var. Maçlar UC vermez.")).Ic(0, 40 * u, 30 * u, 40 * u).Kaydir("olas").Esne().BoyAz(0);
            void Kp() { olas = false; Yenile(); }
            return Dugum.Sutun(Ks(Dugum.Sutun(Dugum.Satir(Dugum.Yaz("OLASILIKLAR", 40 * u, Tip.C7, "#ffe3a3").Lh(1.2f).Tek(), Dugum.Bos(), Dugum.Satir(Dugum.Sim("carpi", 36 * u, "#ffd890")).Ortala().En(Math.Max(44, 72 * u)).Boy(Math.Max(40, 62 * u)).Tikla(Kp).Ad("olaskapat")).Diz(Hiza.Orta).Ic(14 * u, 22 * u, 6 * u, 40 * u).Kucul(0), ic).En(Math.Min(1010 * u, Y.En * .92f)).Boy(Math.Min(Y.Boy * .88f, 760 * u)), 22, "linear-gradient(#111c2e,#0a111d)", Cer, 2.4f).Tikla(() => { }, true)).Ortala().Dolu().Zemin("rgba(3,7,14,.72)").Tikla(Kp, true).Ad("olaspano");
        }
        /// <summary>Açılış sahnesinin ve sonucun kartı.</summary>
        Dugum Kutu(Esya e, int uc, int sn, float en, float boy, string et = null, string etZ = null, string etR = null, float yazi = 12)
        {
            float ab = yazi * 1.5f, r = 12 * u; return new Dugum().En(en).Boy(boy).Kose(r).Zemin("#0a101b").Ekle(KartResim(e, sn, en, boy - ab, r), Dugum.Yaz(e != null ? Adi(e) : uc + " UC", yazi, Tip.C6, "#fff6e4").Lh(1).Tek().YOrta().Boy(ab).Ic(0, 4).Mutlak(float.NaN, 0, 0, 0), new Dugum().Dolu().Kose(r).Kenar(1, sn == 5 ? "rgba(255,80,70,.75)" : "rgba(196,204,214,.45)"), et == null ? null : Dugum.Yaz(et, 10.5f, Tip.C7, etR).Lh(1.43f).Tek().Ic(0, 5).Kose(3).Mutlak(3, 3).Zemin(etZ));
        }

        // ---------------------------------------------------------------- çevirme
        void Cevir(int n)
        {
            if (asama == 1 || asama == 2) return; if (!A.Baglanti.Bagli) { Y.Uyari("Sunucuya bağlı değilsin"); return; } if (A.Cuzdan.Uc < Fiyat(n) && S.Belirsiz != n) { Y.Uyari($"Yeterli UC yok: {Kit.Sayi(A.Cuzdan.Uc)}/{Kit.Sayi(Fiyat(n))}"); return; }
            var r = new Random(); // halkada iki kırmızı silah ve dört kıyafet hep görünür, kalanı rastgele
            int On(Esya e, int sn) => sn == 5 ? 2 : e.Hak.StartsWith("y.kostum.", StringComparison.Ordinal) ? 1 : 0; void Kar<T>(List<T> l) { for (int i = l.Count - 1; i > 0; i--) { int j = r.Next(i + 1); (l[i], l[j]) = (l[j], l[i]); } }
            var L = Esyalar(); Kar(L); var hav = new List<Esya>(); for (int o = 2; o >= 0; o--) foreach (var x in L) if (On(x.e, x.sn) == o && hav.Count < 11) hav.Add(x.e); Kar(hav); halka = new (Esya, int)[14]; for (int i = 0, k = 0; i < 14; i++) halka[i] = i % 4 == 3 || k >= hav.Count ? (null, new[] { 5, 10, 15, 20 }[i >> 2]) : (hav[k++], 0); adet = n; asama = 1; atla = false; sonuc = null; isik = 0; bas = sonraki = Y.Zaman; Yenile(); Iste(n);
        }
        async void Iste(int n) { try { sonuc = await S.Cevir(n); } catch (AgHata h) { asama = 0; Y.Uyari(Hata(h)); if (Acik) Cek(); return; } }
        int Sinif(SansSonucu s) => s.Sinif;
        public override void Kare(double dt)
        {
            if (asama != 1 && asama != 2) return; double t = Y.Zaman; if (sonuc != null && atla) { Bitti(); return; } if (t < sonraki) return;
            if (asama == 1) { if (sonuc != null && t - bas > 1.1) { asama = 2; var r = new Random(); int son = (isik + 15 + r.Next(10)) % 14; SansSonucu en = sonuc[0]; foreach (var x in sonuc) if (x.Sinif > en.Sinif) en = x; halka[son] = (en.Esya != null ? EsyaKatalogu.Hak(en.Esya) : null, en.Uc); kalanAdim = toplamAdim = (son - isik + 14) % 14 + 14; Yenile(); } else { isik = (isik + 1) % 14; sonraki = t + .055; Isik(); } return; }
            if (kalanAdim == 0) { if (t - bas > .65) Bitti(); return; } isik = (isik + 1) % 14; kalanAdim--; double o = 1 - (double)kalanAdim / toplamAdim; sonraki = t + .05 + .26 * o * o * o; if (kalanAdim == 0) bas = t; Isik();
        }
        void Isik() { if (isik % 2 == 0) Y.Cihaz.Ses("ui_tik"); if (Kok == null) return; for (int i = 0; i < 14; i++) { var h = Kok.Bul("h" + i); if (h != null) h.SolmaKoy(i == isik ? 1 : .6f); var y = Kok.Bul("hy" + i); if (y != null) y.Gorun(i == isik); } }
        void Bitti() { asama = 3; bool yeni = false; foreach (var x in sonuc) if (x.Esya != null && x.Iade == 0) yeni = true; if (yeni) Y.Cihaz.Ses("esya_al"); Y.Cihaz.Titret(yeni ? 40 : 15); Yenile(); }
        Dugum Sahne_()
        {
            float en = Math.Min(860, Y.En - 24), boy = Math.Min(430, Y.Boy - 16), g = (en - 5 * 7) / 6, h = (boy - 2 * 7) / 3; var k = new Dugum().En(en).Boy(boy); int[] kx = { 0, 1, 2, 3, 4, 5, 5, 5, 4, 3, 2, 1, 0, 0 }, ky = { 0, 0, 0, 0, 0, 0, 1, 2, 2, 2, 2, 2, 2, 1 };
            for (int i = 0; i < 14; i++) k.Ekle(new Dugum().Mutlak(ky[i] * (h + 7), float.NaN, float.NaN, kx[i] * (g + 7)).En(g).Boy(h).Solar(i == isik ? 1 : .6f).Ad("h" + i).Ekle(Kutu(halka[i].e, halka[i].uc, halka[i].e != null ? halka[i].e.Sn : 0, g, h), new Dugum().Dolu().Kenar(3, "#ffe08a").Kose(12 * u).Ad("hy" + i).Sonuk(i != isik)));
            k.Ekle(Dugum.Sutun(Dugum.Sim("sans_sandik", Math.Min(h * 1.1f, 150)), Dugum.Yaz("Geçmek için dokun", 12, Tip.B5, "#cfd5da").Lh(1)).Ortala().Bosluk(4).Mutlak(h + 7, g + 7, h + 7, g + 7)); return Dugum.Sutun(k).Ortala().Dolu().Zemin("radial-gradient(60% 75% at 50% 46%,rgba(28,58,96,.94),rgba(4,9,18,.98) 74%)").Tikla(() => atla = true, true).Ad("sahne");
        }
        // ---------------------------------------------------------------- sonuç penceresi: 1 AÇ'ta ödül kürsünün üstünde, 5 AÇ'ta beş kart
        /// <summary>Kesilmiş resmi olan eşyalar ve tasarımdaki kart renkleri; ötekiler nadirlik renginde kartta küçük resmiyle durur.</summary>
        static (string r, int kart) Kesilmis(string h) => h switch { Buz => ("buzdiyari", 2), "o.M416.5" => ("maskara", 5), "y.canta.turk" => ("turk", 4), "y.kostum.atesperisi" => ("atesperisi", 4), "y.kostum.gecekralicesi" => ("gecekralicesi", 3), "y.kostum.zumrutfiravun" => ("zumrutfiravun", 6), "y.kostum.buzkuzgunu" => ("buzkuzgunu", 2), "e.fatih" => ("fatih", 3), "y.pantolon.bordo" => ("bordo", 2), _ => (null, 0) };
        /// <summary>Ödülün resmi: w × h kutusunda, altı kürsüye oturur.</summary>
        static Dugum OdulResmi(Esya e, float w, float h, bool kart)
        {
            var d = Dugum.Satir().Dagit(Dagit.Orta).Diz(Hiza.Son).En(w).Boy(h); if (e == null) return d.Ekle(Pencere.R("para", Sigdir.Icer).En(kart ? w * .56f : w).Boy(kart ? h * .62f : h).Dis(0, 0, kart ? h * .09f : 0, 0)); var (r, _) = Kesilmis(e.Hak);
            return d.Ekle(r != null ? Pencere.R("k_" + r, Sigdir.Icer).ResimYer(.5f, 1).En(w).Boy(h) : EsyaResim.Hak(e.Hak, kart ? w * .84f : w, kart ? h * .88f : h).Dis(0, 0, kart ? h * .04f : 0, 0));
        }
        Dugum SonucKarti(Pencere d, SansSonucu r, int i)
        {
            var e = r.Esya != null ? EsyaKatalogu.Hak(r.Esya) : null; int z = e == null ? 1 : Kesilmis(e.Hak).kart; if (z == 0) z = Math.Max(1, Math.Min(5, r.Sinif)); float p = d.p, w = 266 * p, h = 354 * p;
            return new Dugum().Canlandir(Canli.Buyu, .28f, i * .08f).Ekle(Pencere.R("kart" + z).Dolu(), OdulResmi(e, w, h * .76f, true).Mutlak(h * .02f, float.NaN, float.NaN, 0), Dugum.Satir(d.T(e != null ? Adi(e) : r.Uc + " UC", 38, "#fff6e4", Tip.C6)).Ortala().Boy(h * .14f).Mutlak(float.NaN, w * .04f, h * .05f, w * .04f),
                e == null ? null : r.Iade > 0 ? Dugum.Satir(d.T("SENDE VAR", 25, "#fff").Lh(1)).Ortala().Boy(36 * p).Ic(0, 14 * p, 0, 18 * p).Zemin("linear-gradient(#64748a,#3a4657)").Cokgen((a, c) => new[] { 16 * p, 0, a, 0, a - 10 * p, c, 0, c, 0, 16 * p }).Mutlak(h * .02f, float.NaN, float.NaN, w * .025f) : Pencere.R("kurdele", Sigdir.Icer).En(w * .46f).Boy(w * .46f * .7213f).ResimYer(0, 0).Mutlak(-h * .014f, float.NaN, float.NaN, -w * .015f));
        }
        Dugum Sonuc()
        {
            int yeni = 0, top = 0; foreach (var x in sonuc) { top += x.Esya == null ? x.Uc : x.Iade; if (x.Esya != null && x.Iade == 0) yeni++; } bool tek = sonuc.Length == 1; int n = adet; var d = new Pencere(Y, tek ? "s1" : "s10"); float p = d.p; bool az = A.Cuzdan.Uc < Fiyat(n);
            if (tek)
            {
                var r = sonuc[0]; var e = r.Esya != null ? EsyaKatalogu.Hak(r.Esya) : null; d.Koy(d.Sira(0, d.Krem(e == null ? "BU SEFER EŞYA ÇIKMADI" : r.Iade > 0 ? "BU EŞYA SENDE VAR" : "YENİ EŞYA KAZANDIN", 77)), 480, 104, 884, 92);
                if (e == null) d.Koy(OdulResmi(null, 268 * p, 254 * p, false), 780, 184, 268, 254); else d.Koy(OdulResmi(e, 420 * p, 246 * p, false), 703, 190, 420, 246);
                d.Koy(e != null && r.Iade == 0 ? d.Sira(20, d.Altin(Adi(e), 64), d.Krem(EsyaKatalogu.Nadirlik[r.Sinif], 48)) : d.Sira(20, d.Altin(Kit.Sayi(top) + " UC", 98), d.Krem("iade edildi", 78)), 480, 480, 884, 92); d.Koy(d.Bakiye(A.Cuzdan.Uc, 52), 700, 576, 428, 56);
            }
            else
            {
                d.Koy(d.Sira(0, yeni > 0 ? d.Altin(yeni + " YENİ EŞYA KAZANDIN", 96) : d.Krem("BU SEFER EŞYA ÇIKMADI", 96)), 440, 94, 964, 100); for (int i = 0; i < sonuc.Length && i < 5; i++) d.Koy(SonucKarti(d, sonuc[i], i), 242 + i * 274.4f, 211, 266, 354);
                d.Koy(d.Sira(14, d.Resim("parak", 54, 54), d.T(top > 0 ? Kit.Sayi(top) + " UC iade edildi" : "UC iadesi yok", 44, "#fdf3d8", Tip.C6)), 490, 574, 424, 62); d.Koy(d.Bakiye(A.Cuzdan.Uc, 58), 936, 574, 424, 62);
            }
            d.Koy(d.Sira(18, d.Sim("mz_tik", 48, "#f3deb0"), d.Krem("TAMAM", 52)).Kose(12 * p).Tikla(Geri), tek ? 528 : 468, 654, tek ? 357 : 427, 114);
            d.Koy(Dugum.Sutun(d.T(n + " AÇ", 49).Italik().Lh(1), d.Sira(14, d.Resim("parak", 48, 48), d.T(Kit.Sayi(Fiyat(n)) + " UC", 42).Lh(1))).Ortala().Bosluk(3 * p).Kose(12 * p).Saydam(az ? .62f : 1).Tikla(() => Cevir(n)), tek ? 956 : 948, 654, tek ? 360 : 425, 114).Ad("yeniden" + n);
            return d.Bitir("#04101f", () => { });
        }
    }
}
