using System;
using System.Collections.Generic;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Yerleşim: CSS'in esnek kutu (flex), ızgara ve mutlak yer kuralları. Unity'den bağımsızdır; sonuç her düğümün x, y (üst kutunun sol üstünden), w, h değeridir.
    /// Web'deki "* { min-width: 0 }" kuralı geçerlidir: satırdaki öğe içeriğinden küçülebilir. Sütunda öğe, kırpılmıyorsa içeriğinden küçülmez (min-height: auto).
    /// </summary>
    public static class Yerlesim
    {
        const float Yok = float.NaN;
        static bool B(float v) => !float.IsNaN(v);   // belli

        public static void Coz(Dugum k, float en, float boy) { Sifirla(k); k.x = k.y = 0; Hesap(k, en, boy, en, true, out _, out _); }

        static void Sifirla(Dugum d) { d.onbellek = 0; var c = d.cocuk; for (int i = 0; i < c.Count; i++) Sifirla(c[i]); }

        static float Kistir(float v, Olcu az, Olcu cok, float ust) { float a = az.Coz(ust), c = cok.Coz(ust); if (B(c) && v > c) v = c; if (B(a) && v < a) v = a; return v; }
        static float IcEn(Dugum d) => d.icS + d.icR + d.kS + d.kR;
        static float IcBoy(Dugum d) => d.icU + d.icA + d.kU + d.kA;

        /// <summary>Dış boyları verilen (NaN: içerikten) düğümü ölçer, yerles ise çocuklarını da yerleştirir.</summary>
        static void Hesap(Dugum d, float w, float h, float avW, bool yerles, out float W, out float H)
        {
            if (B(w)) avW = w;
            if (!yerles)
            {
                if ((d.onbellek & 1) != 0 && Es(d.o0w, w) && Es(d.o0h, h) && Es(d.o0a, avW)) { W = d.o0x; H = d.o0y; return; }
                if ((d.onbellek & 2) != 0 && Es(d.o1w, w) && Es(d.o1h, h) && Es(d.o1a, avW)) { W = d.o1x; H = d.o1y; return; }
                if ((d.onbellek & 4) != 0 && Es(d.o2w, w) && Es(d.o2h, h) && Es(d.o2a, avW)) { W = d.o2x; H = d.o2y; return; }
            }
            float pw = IcEn(d), ph = IcBoy(d), cw, ch;
            if (d.yazi != null) Yazi(d, w, h, avW, yerles, pw, ph, out cw, out ch);
            else if (d.dizim == Dizim.Liste) ListeYerles(d, w, h, yerles, pw, ph, out cw, out ch);
            else if (d.dizim == Dizim.Izgara) Izgara(d, w, avW, yerles, pw, ph, out cw, out ch);
            else Esnek(d, w, h, avW, yerles, pw, ph, out cw, out ch);
            W = B(w) ? w : cw + pw; H = B(h) ? h : ch + ph;
            if (yerles)
            {
                d.w = W; d.h = H; d.icerikEn = cw + pw; d.icerikBoy = ch + ph;
                for (int i = 0; i < d.cocuk.Count; i++) if (d.cocuk[i].mutlak && !d.cocuk[i].gizli) Mutlak(d, d.cocuk[i]);
            }
            else
            {
                d.o2w = d.o1w; d.o2h = d.o1h; d.o2a = d.o1a; d.o2x = d.o1x; d.o2y = d.o1y; d.o1w = d.o0w; d.o1h = d.o0h; d.o1a = d.o0a; d.o1x = d.o0x; d.o1y = d.o0y;
                d.o0w = w; d.o0h = h; d.o0a = avW; d.o0x = W; d.o0y = H; d.onbellek = (byte)(d.onbellek << 1 | 1);
            }
        }
        static bool Es(float a, float b) => a == b || float.IsNaN(a) && float.IsNaN(b);

        static void Yazi(Dugum d, float w, float h, float avW, bool yerles, float pw, float ph, out float cw, out float ch)
        {
            float ic = Math.Max(0, (B(w) ? w : avW) - pw), lh = (d.satirYuk > 0 ? d.satirYuk : 1.4f) * d.yaziBoy;
            if (yerles) { if (d.satirlar == null) d.satirlar = new List<SatirParca>(); else d.satirlar.Clear(); }
            YaziOlcu.Diz(d.yazi, d.tip, d.yaziBoy, lh, d.harfAra, ic, d.tek, d.satirCok, d.yaziHiza, yerles ? d.satirlar : null, out cw, out ch);
            if (!yerles) return;
            float dx = d.icS + d.kS, dy = d.icU + d.kU; if (B(h) && !d.ustte) dy += (h - ph - ch) / 2;
            for (int i = 0; i < d.satirlar.Count; i++) { var s = d.satirlar[i]; s.x += dx; s.taban += dy; d.satirlar[i] = s; }
        }

        /// <summary>Boyu değişmeyen kutudaki yazıyı yeniden dizer (sayaçlar).</summary>
        public static void YaziYenile(Dugum d) { Yazi(d, d.w, d.h, d.w, true, IcEn(d), IcBoy(d), out _, out _); }

        /// <summary>Çocuğun istenen dış boyu (NaN: içerikten); oran öbür eksenden tamamlar.</summary>
        static void Istenen(Dugum c, float ustW, float ustH, out float w, out float h)
        {
            w = c.en.Coz(ustW); h = c.boy.Coz(ustH);
            if (B(w)) w = Kistir(w, c.enAz, c.enCok, ustW); if (B(h)) h = Kistir(h, c.boyAz, c.boyCok, ustH);
            if (c.oran > 0) { if (B(w) && !B(h)) h = w / c.oran; else if (B(h) && !B(w)) w = h * c.oran; }
        }
        static float Sifir(float v) => float.IsNaN(v) ? 0 : v;

        [ThreadStatic] static Stack<float[]> havuz;
        static float[] Al(int n) { if (havuz == null) havuz = new Stack<float[]>(); if (havuz.Count > 0) { var a = havuz.Pop(); if (a.Length >= n) return a; } return new float[Math.Max(32, n)]; }

        static void Esnek(Dugum d, float w, float h, float avW, bool yerles, float pw, float ph, out float cw, out float ch)
        {
            bool sat = d.dizim == Dizim.Satir; var C = d.cocuk; int n = C.Count;
            float iw = B(w) ? Math.Max(0, w - pw) : Yok, ih = B(h) ? Math.Max(0, h - ph) : Yok, av = Math.Max(0, (B(w) ? w : avW) - pw);
            float ana = sat ? iw : ih, anaBos = d.bosluk, capBos = float.IsNaN(d.satirBosluk) ? d.bosluk : d.satirBosluk;
            if (d.dizim == Dizim.Sutun && B(d.satirBosluk)) { anaBos = d.satirBosluk; capBos = d.bosluk; }
            if (n == 0) { cw = ch = 0; return; }
            float[] M = Al(n), X = Al(n), T = Al(n); // ana ve çapraz dış boy (kenar boşluğu hariç), sınırlanmamış ana boy
            float enSat = 0, topCap = 0; int bas = 0; bool ilkSatir = true;
            // her çocuğun ana eksendeki başlangıç boyu
            for (int i = 0; i < n; i++)
            {
                var c = C[i]; if (c.mutlak || c.gizli) continue;
                float mh = Sifir(c.disS) + Sifir(c.disR), mv = Sifir(c.disU) + Sifir(c.disA);
                Istenen(c, B(iw) ? iw : av, ih, out float qw, out float qh);
                bool esnet = (c.kendi != Hiza.Kendiliginden ? c.kendi : d.hiza) == Hiza.Esnet;
                float b = c.taban.var ? c.taban.Coz(ana) : Yok;
                if (sat)
                {
                    if (!B(b) || !B(ana)) b = qw;   // eni içerikten bulunan satırda pay (flex: 1) da içerik kadar sayılır
                    if (!B(b)) { float kh = B(qh) ? qh : esnet && B(ih) && !d.sar ? ih - mv : Yok; if (c.oran > 0 && B(kh)) b = kh * c.oran; else { Hesap(c, Yok, kh, float.PositiveInfinity, false, out b, out _); } }
                    b = Math.Max(b, IcEn(c)); T[i] = b; M[i] = Kistir(b, c.enAz, c.enCok, iw);
                }
                else
                {
                    if (!B(b)) b = qh;
                    float cwid = B(qw) ? qw : esnet && B(iw) && B(c.disS) && B(c.disR) ? Kistir(iw - mh, c.enAz, c.enCok, iw) : Yok;
                    if (!B(b)) { if (!B(cwid)) { Hesap(c, Yok, Yok, Math.Max(0, av - mh), false, out cwid, out _); cwid = Kistir(cwid, c.enAz, c.enCok, av); } if (c.oran > 0 && B(cwid)) b = cwid / c.oran; else Hesap(c, cwid, Yok, av - mh, false, out _, out b); }
                    b = Math.Max(b, IcBoy(c)); T[i] = b; M[i] = Kistir(b, c.boyAz, c.boyCok, ih);
                    X[i] = cwid;
                    if (!c.boyAz.var && !Kesik(c)) { float az = b; if (c.taban.var) { if (!B(cwid)) { Hesap(c, Yok, Yok, Math.Max(0, av - mh), false, out cwid, out _); cwid = Kistir(cwid, c.enAz, c.enCok, av); X[i] = cwid; } Hesap(c, cwid, Yok, av - mh, false, out _, out az); if (B(qh) && qh < az) az = qh; } c.otoAz = Kistir(az, default, c.boyCok, ih); if (M[i] < c.otoAz) M[i] = c.otoAz; }
                }
            }
            float capKon = 0;
            while (bas < n)
            {
                // satırı doldur
                int bit = bas, say = 0; float top = 0, sinir = sat ? av : B(ih) ? ih : float.PositiveInfinity;
                for (; bit < n; bit++)
                {
                    var c = C[bit]; if (c.mutlak || c.gizli) continue;
                    float m = M[bit] + (sat ? Sifir(c.disS) + Sifir(c.disR) : Sifir(c.disU) + Sifir(c.disA));
                    if (d.sar && say > 0 && top + m + anaBos > sinir + .02f) break;
                    top += m + (say > 0 ? anaBos : 0); say++;
                }
                if (say == 0) { bas = bit; continue; }
                float hedef = B(ana) ? ana : sat && top > av && !float.IsInfinity(av) ? av : Yok;
                float kalan = B(hedef) ? hedef - top : 0;
                if (B(hedef) && Math.Abs(kalan) > .01f && (d.kaydir == 0 || d.kaydir == (sat ? 1 : 2) || kalan > 0)) kalan = Paylas(d, M, T, bas, bit, kalan, sat, sat ? iw : ih);
                float satEn = B(hedef) ? hedef : top;
                // çapraz boylar
                float satCap = 0; float icCap = sat ? ih : iw;
                for (int i = bas; i < bit; i++)
                {
                    var c = C[i]; if (c.mutlak || c.gizli) continue;
                    float mh = Sifir(c.disS) + Sifir(c.disR), mv = Sifir(c.disU) + Sifir(c.disA); Istenen(c, B(iw) ? iw : av, ih, out float qw, out float qh);
                    if (sat) { if (!B(qh) || c.oran > 0 && !c.boy.var) { if (c.oran > 0) qh = M[i] / c.oran; else Hesap(c, M[i], Yok, M[i], false, out _, out qh); qh = Kistir(qh, c.boyAz, c.boyCok, ih); } X[i] = qh; satCap = Math.Max(satCap, qh + mv); }
                    else { float q = X[i]; if (!B(q)) { if (c.oran > 0 && B(M[i])) q = M[i] * c.oran; else Hesap(c, Yok, M[i], Math.Max(0, av - mh), false, out q, out _); q = Kistir(q, c.enAz, c.enCok, av); X[i] = q; } satCap = Math.Max(satCap, q + mh); }
                }
                bool sonSatir = bit >= n; if (B(icCap) && !d.sar) satCap = icCap; else if (B(icCap) && ilkSatir && sonSatir) satCap = icCap;
                if (yerles)
                {
                    int oto = 0; for (int i = bas; i < bit; i++) { var c = C[i]; if (c.mutlak || c.gizli) continue; if (sat) { if (!B(c.disS)) oto++; if (!B(c.disR)) oto++; } else { if (!B(c.disU)) oto++; if (!B(c.disA)) oto++; } }
                    float p = 0, ek = 0, otoPay = 0;
                    if (kalan > 0 && oto > 0) otoPay = kalan / oto;
                    else switch (d.dagit)
                        {
                            case Dagit.Orta: p = kalan / 2; break; case Dagit.Son: p = kalan; break;
                            case Dagit.Arasi: if (say > 1 && kalan > 0) ek = kalan / (say - 1); break;
                            case Dagit.Cevre: if (kalan > 0) { ek = kalan / say; p = ek / 2; } break;
                            case Dagit.Esit: if (kalan > 0) { ek = kalan / (say + 1); p = ek; } break;
                        }
                    if (d.kaydir != 0 && p < 0) p = 0;
                    float tabanEn = 0; if (sat && Taban(d, bas, bit)) for (int i = bas; i < bit; i++) { var c = C[i]; if (c.mutlak || c.gizli) continue; Hesap(c, M[i], X[i], M[i], true, out _, out _); tabanEn = Math.Max(tabanEn, Sifir(c.disU) + TabanY(c)); }
                    float ox = d.icS + d.kS, oy = d.icU + d.kU;
                    for (int i = bas; i < bit; i++)
                    {
                        var c = C[i]; if (c.mutlak || c.gizli) continue;
                        float m0 = sat ? c.disS : c.disU, m1 = sat ? c.disR : c.disA, c0 = sat ? c.disU : c.disS, c1 = sat ? c.disA : c.disR;
                        p += B(m0) ? m0 : otoPay; var hz = c.kendi != Hiza.Kendiliginden ? c.kendi : d.hiza; float q = X[i], bosC;
                        if (hz == Hiza.Esnet && B(c0) && B(c1) && !(sat ? c.boy.var : c.en.var) && !(c.oran > 0 && (sat ? c.en.var || c.boy.var : c.boy.var || c.en.var))) q = sat ? Kistir(satCap - c0 - c1, c.boyAz, c.boyCok, ih) : Kistir(satCap - c0 - c1, c.enAz, c.enCok, iw);
                        bosC = satCap - q - Sifir(c0) - Sifir(c1);
                        float cp = Sifir(c0); if (!B(c0) && !B(c1)) cp = bosC / 2; else if (!B(c0)) cp = bosC; else if (!B(c1)) { } else if (hz == Hiza.Orta) cp += bosC / 2; else if (hz == Hiza.Son) cp += bosC; else if (hz == Hiza.Taban && sat) cp = tabanEn - TabanY(c);
                        if (sat) { Hesap(c, M[i], q, M[i], true, out _, out _); c.x = ox + p; c.y = oy + capKon + cp; } else { Hesap(c, q, M[i], q, true, out _, out _); c.x = ox + capKon + cp; c.y = oy + p; }
                        p += M[i] + (B(m1) ? m1 : otoPay) + anaBos + ek;
                    }
                }
                enSat = Math.Max(enSat, B(ana) ? Math.Max(top, 0) : satEn); topCap += satCap + (ilkSatir ? 0 : capBos); capKon += satCap + capBos; ilkSatir = false; bas = bit;
            }
            havuz.Push(M); havuz.Push(X); havuz.Push(T);
            if (sat) { cw = enSat; ch = topCap; } else { cw = topCap; ch = enSat; }
        }

        /// <summary>Boş yeri büyüyenlere, taşmayı küçülenlere dağıtır (CSS "resolve flexible lengths"); kalan boşluğu döner. T: sınırlanmamış boylar, M: sonuç.</summary>
        static float Paylas(Dugum d, float[] M, float[] T, int bas, int bit, float kalan, bool sat, float ust)
        {
            var C = d.cocuk; bool buyut = kalan > 0; float hedef = kalan; int acik = 0; const float Donuk = 1e9f; // T + Donuk: boyu kesinleşti
            for (int i = bas; i < bit; i++)
            {
                var c = C[i]; if (c.mutlak || c.gizli) continue; hedef += M[i]; float k = buyut ? c.buyu : Kuculur(c, sat) ? c.kucul : 0;
                if (k <= 0 || (buyut ? T[i] > M[i] + .001f : T[i] < M[i] - .001f)) T[i] = Donuk; else acik++;
            }
            for (int tur = 0; acik > 0 && tur < 12; tur++)
            {
                float bos = hedef, pay = 0, carpan = 0;
                for (int i = bas; i < bit; i++) { var c = C[i]; if (c.mutlak || c.gizli) continue; if (T[i] == Donuk) { bos -= M[i]; continue; } bos -= T[i]; float k = buyut ? c.buyu : c.kucul; carpan += k; pay += buyut ? k : k * Icerigi(c, T[i], sat); }
                if (carpan < 1) { float b = kalan * carpan; if (Math.Abs(b) < Math.Abs(bos)) bos = b; }
                float ihlal = 0;
                for (int i = bas; i < bit; i++) { var c = C[i]; if (c.mutlak || c.gizli || T[i] == Donuk) continue; float y = T[i] + (pay > 0 ? bos * (buyut ? c.buyu : c.kucul * Icerigi(c, T[i], sat)) / pay : 0), q = Sinir(c, y, sat, ust); M[i] = q; ihlal += q - y; }
                for (int i = bas; i < bit; i++)
                {
                    var c = C[i]; if (c.mutlak || c.gizli || T[i] == Donuk) continue; float y = T[i] + (pay > 0 ? bos * (buyut ? c.buyu : c.kucul * Icerigi(c, T[i], sat)) / pay : 0), f = M[i] - y;
                    if (Math.Abs(ihlal) < .001f || ihlal > 0 && f > .0005f || ihlal < 0 && f < -.0005f) { T[i] = Donuk; acik--; }
                }
            }
            for (int i = bas; i < bit; i++) if (!C[i].mutlak && !C[i].gizli) hedef -= M[i];
            return hedef;
        }
        static float Icerigi(Dugum c, float t, bool sat) => Math.Max(0, t - (sat ? IcEn(c) : IcBoy(c))); // küçülme payı iç boyla orantılıdır
        static float Sinir(Dugum c, float y, bool sat, float ust)
        {
            y = Math.Max(y, sat ? IcEn(c) : IcBoy(c)); if (sat) return Kistir(y, c.enAz, c.enCok, ust);
            y = Kistir(y, c.boyAz, c.boyCok, ust); return !c.boyAz.var && !Kesik(c) && y < c.otoAz ? c.otoAz : y;
        }
        static bool Kesik(Dugum c) => c.kirp || c.tek && c.yazi != null;
        static bool Kuculur(Dugum c, bool sat) => c.kucul > 0;
        static bool Taban(Dugum d, int a, int b) { if (d.hiza == Hiza.Taban) return true; for (; a < b; a++) if (d.cocuk[a].kendi == Hiza.Taban) return true; return false; }
        static float TabanY(Dugum c)
        {
            if (c.satirlar != null && c.satirlar.Count > 0) return c.satirlar[0].taban;
            for (int i = 0; i < c.cocuk.Count; i++) if (!c.cocuk[i].mutlak && !c.cocuk[i].gizli) return c.cocuk[i].y + TabanY(c.cocuk[i]);
            return c.h;
        }

        static void Izgara(Dugum d, float w, float avW, bool yerles, float pw, float ph, out float cw, out float ch)
        {
            float ic = Math.Max(0, (B(w) ? w : avW) - pw), g = d.bosluk, sg = float.IsNaN(d.satirBosluk) ? g : d.satirBosluk;
            float[] K = d.kolonlar; int n;
            if (!B(w) && K != null)
            {
                // eni verilmemiş ızgara: her pay en geniş öğe kadardır
                float pay1 = 0, sab = g * (K.Length - 1); int j = 0;
                foreach (var c in d.cocuk) { if (c.mutlak || c.gizli) continue; float kol = K[j % K.Length]; j++; if (kol >= 0) continue; Istenen(c, Yok, Yok, out float q, out _); if (!B(q)) { Hesap(c, Yok, Yok, float.PositiveInfinity, false, out q, out _); q = Kistir(q, c.enAz, c.enCok, Yok); } pay1 = Math.Max(pay1, (q + Sifir(c.disS) + Sifir(c.disR)) / -kol); }
                foreach (var k0 in K) sab += k0 >= 0 ? k0 : -k0 * pay1; ic = Math.Min(ic, sab);
            }
            if (float.IsInfinity(ic)) ic = 600;
            if (d.kolonAz > 0) { n = Math.Max(1, (int)((ic + g + .01f) / (d.kolonAz + g))); K = new float[n]; for (int i = 0; i < n; i++) K[i] = -1; }
            n = K.Length; var E = Al(n * 2); float sabit = g * (n - 1), pay = 0;
            for (int i = 0; i < n; i++) if (K[i] >= 0) sabit += K[i]; else pay -= K[i];
            float birim = pay > 0 ? Math.Max(0, ic - sabit) / pay : 0, xx = 0;
            for (int i = 0; i < n; i++) { E[i] = K[i] >= 0 ? K[i] : -K[i] * birim; E[n + i] = xx; xx += E[i] + g; }
            float y = 0; int k = 0; bool ilk = true; var C = d.cocuk; int b = 0;
            while (b < C.Count)
            {
                int s = b; k = 0; float yuk = 0; bool var1 = false;
                for (; s < C.Count; s++) { var c = C[s]; if (c.mutlak || c.gizli) continue; int kap = Math.Min(c.kolonKapla, n); if (k + kap > n) break; float hw = Kol(E, n, k, kap, g); Olc(c, hw, out _, out float ch1); yuk = Math.Max(yuk, ch1 + Sifir(c.disU) + Sifir(c.disA)); k += kap; var1 = true; }
                if (!var1) break;
                if (!ilk) y += sg; ilk = false;
                if (yerles)
                {
                    k = 0;
                    for (int i = b; i < s; i++)
                    {
                        var c = C[i]; if (c.mutlak || c.gizli) continue; int kap = Math.Min(c.kolonKapla, n); float hw = Kol(E, n, k, kap, g); Olc(c, hw, out float w1, out float h1);
                        var hz = c.kendi != Hiza.Kendiliginden ? c.kendi : d.hiza; float yk = yuk - Sifir(c.disU) - Sifir(c.disA); if (hz == Hiza.Esnet && !c.boy.var && !(c.oran > 0)) h1 = yk;
                        Hesap(c, w1, h1, w1, true, out _, out _); c.x = d.icS + d.kS + E[n + k] + Sifir(c.disS); c.y = d.icU + d.kU + y + Sifir(c.disU) + (hz == Hiza.Orta ? (yk - h1) / 2 : hz == Hiza.Son ? yk - h1 : 0); k += kap;
                    }
                }
                y += yuk; b = s;
            }
            havuz.Push(E); cw = ic; ch = y;
        }
        static float Kol(float[] E, int n, int k, int kap, float g) { float t = g * (kap - 1); for (int i = 0; i < kap; i++) t += E[k + i]; return t; }
        static void Olc(Dugum c, float hw, out float w, out float h)
        {
            Istenen(c, hw, Yok, out w, out h); if (!B(w)) w = Kistir(hw - Sifir(c.disS) - Sifir(c.disR), c.enAz, c.enCok, hw);
            if (!B(h)) { if (c.oran > 0) h = w / c.oran; else Hesap(c, w, Yok, w, false, out _, out h); h = Kistir(h, c.boyAz, c.boyCok, Yok); }
        }

        static void Mutlak(Dugum d, Dugum c)
        {
            float uw = d.w - d.kS - d.kR, uh = d.h - d.kU - d.kA, l = c.sol.Coz(uw), r = c.sag.Coz(uw), t = c.ust.Coz(uh), a = c.alt.Coz(uh);
            Istenen(c, uw, uh, out float w, out float h); float mh = Sifir(c.disS) + Sifir(c.disR), mv = Sifir(c.disU) + Sifir(c.disA);
            if (!B(w) && B(l) && B(r)) w = Kistir(uw - l - r - mh, c.enAz, c.enCok, uw);
            if (!B(h) && B(t) && B(a)) h = Kistir(uh - t - a - mv, c.boyAz, c.boyCok, uh);
            if (c.oran > 0) { if (B(w) && !B(h)) h = w / c.oran; else if (B(h) && !B(w)) w = h * c.oran; }
            if (!B(w)) { Hesap(c, Yok, h, Math.Max(0, uw - Sifir(l) - Sifir(r) - mh), false, out w, out _); w = Kistir(w, c.enAz, c.enCok, uw); }
            if (!B(h)) { Hesap(c, w, Yok, w, false, out _, out h); h = Kistir(h, c.boyAz, c.boyCok, uh); }
            Hesap(c, w, h, w, true, out _, out _);
            c.x = d.kS + (B(l) ? l + Sifir(c.disS) : B(r) ? uw - r - w - Sifir(c.disR) : d.icS + Sifir(c.disS)); c.y = d.kU + (B(t) ? t + Sifir(c.disU) : B(a) ? uh - a - h - Sifir(c.disA) : d.icU + Sifir(c.disU));
            if (B(l) && B(r) && !B(c.disS) && !B(c.disR)) c.x = d.kS + l + (uw - l - r - w) / 2;
        }

        // ---------------------------------------------------------------- yalnız görüneni kuran liste
        static void ListeYerles(Dugum d, float w, float h, bool yerles, float pw, float ph, out float cw, out float ch)
        {
            int sat = (d.adet + d.listeKolon - 1) / d.listeKolon; float g = d.bosluk;
            if (d.kaydir == 1)
            {
                float ic = (B(w) ? w : 0) - pw; ch = sat > 0 ? sat * (d.ogeBoy + g) - g : 0; cw = ic; if (!yerles) return;
                d.w = B(w) ? w : 0; d.h = B(h) ? h : ch + ph; ListeDoldur(d);
            }
            else
            {
                cw = sat > 0 ? sat * (d.ogeEn + g) - g : 0; ch = d.ogeBoy > 0 ? d.listeKolon * (d.ogeBoy + g) - g : 0; if (!yerles) return;
                d.w = B(w) ? w : cw + pw; d.h = B(h) ? h : ch + ph; ListeDoldur(d);
            }
        }
        /// <summary>Kaymaya göre görünen öğeleri kurar; görünen aralık değişmediyse false döner. zorla: aynı aralık da yeniden kurulur.</summary>
        public static bool ListeDoldur(Dugum d, bool zorla = true)
        {
            bool dik = d.kaydir == 1; int kol = d.listeKolon, sat = (d.adet + kol - 1) / kol; float g = d.bosluk, icW = d.w - IcEn(d), icH = d.h - IcBoy(d), adim = (dik ? d.ogeBoy : d.ogeEn) + g, gor = dik ? d.h : d.w;
            float bas = d.kayma - (dik ? d.icU : d.icS); int ilk = Math.Max(0, (int)Math.Floor(bas / adim) - 1), son = Math.Min(sat - 1, (int)Math.Floor((bas + gor) / adim) + 1);
            if (!zorla && ilk == d.listeIlk && son == d.listeSon) return false;
            d.listeIlk = ilk; d.listeSon = son; d.cocuk.Clear();
            float w = dik ? (d.ogeEn > 0 ? d.ogeEn : (icW - g * (kol - 1)) / kol) : d.ogeEn, h = dik ? d.ogeBoy : d.ogeBoy > 0 ? d.ogeBoy : (icH - g * (kol - 1)) / kol;
            for (int s = ilk; s <= son; s++) for (int k = 0; k < kol; k++)
                {
                    int i = s * kol + k; if (i >= d.adet) break; var c = d.uret(i); if (c == null) continue;
                    if (c.anahtar == null) c.anahtar = "#" + i;
                    Coz(c, w, h); c.x = d.icS + d.kS + (dik ? k : s) * (w + g); c.y = d.icU + d.kU + (dik ? s : k) * (h + g); d.cocuk.Add(c);
                }
            return true;
        }
    }
}
