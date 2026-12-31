using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Rehine
{
    public struct Q4
    {
        public float x, y, z, w; public Q4(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; }
        public static readonly Q4 Birim = new Q4(0, 0, 0, 1);
        public static Q4 operator *(Q4 a, Q4 b) => new Q4(a.w * b.x + a.x * b.w + a.y * b.z - a.z * b.y, a.w * b.y - a.x * b.z + a.y * b.w + a.z * b.x, a.w * b.z + a.x * b.y - a.y * b.x + a.z * b.w, a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z);
        public static V3 operator *(Q4 q, V3 v) { float tx = 2 * (q.y * v.z - q.z * v.y), ty = 2 * (q.z * v.x - q.x * v.z), tz = 2 * (q.x * v.y - q.y * v.x); return new V3(v.x + q.w * tx + q.y * tz - q.z * ty, v.y + q.w * ty + q.z * tx - q.x * tz, v.z + q.w * tz + q.x * ty - q.y * tx); }
        public Q4 Ters => new Q4(-x, -y, -z, w);
        public Q4 Duzgun { get { float l = (float)Math.Sqrt(x * x + y * y + z * z + w * w); if (l < 1e-9f) return Birim; l = 1 / l; return new Q4(x * l, y * l, z * l, w * l); } }
        public static Q4 Eksen(float ax, float ay, float az, float der) { float a = der * .5f * Mat.DER, s = Mat.Sin(a); return new Q4(ax * s, ay * s, az * s, Mat.Cos(a)); }
        /// <summary>Bakış dönüşü: yaw sağa artı, pitch yukarı artı.</summary>
        public static Q4 Bakis(float yaw, float pitch) => Eksen(0, 1, 0, yaw) * Eksen(1, 0, 0, -pitch);
        public static Q4 Ara(Q4 a, Q4 b, float t) { float n = a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w, u = 1 - t; if (n < 0) t = -t; return new Q4(a.x * u + b.x * t, a.y * u + b.y * t, a.z * u + b.z * t, a.w * u + b.w * t).Duzgun; }
        public static Q4 Fark(V3 a, V3 b) { a = a.Birim; b = b.Birim; float d = V3.Nokta(a, b); if (d < -.9999f) return new Q4(1, 0, 0, 0); var c = new V3(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x); return new Q4(c.x, c.y, c.z, 1 + d).Duzgun; }
    }

    public sealed class Klip { public string ad; public bool dongu; public int kare; public float sure; public V3[] kalca; public short[] q; }

    /// <summary>Askerlerin iskeleti ve hareketleri (Araclar/Karakter/disa.py üretir).</summary>
    public sealed class Iskelet
    {
        public string[] ad; public int[] ata; public V3[][] yerDunya = new V3[2][], yer = new V3[2][]; public Q4[] donDunya; public readonly Dictionary<string, Klip> klip = new Dictionary<string, Klip>(); public int Say => ad.Length;
        static string Y(BinaryReader r) => Encoding.UTF8.GetString(r.ReadBytes(r.ReadByte()));
        public int No(string s) { for (int i = 0; i < ad.Length; i++) if (ad[i] == s) return i; throw new ArgumentException("kemik yok: " + s); }
        public static Iskelet Oku(byte[] isk, byte[] har)
        {
            var s = new Iskelet(); using (var r = new BinaryReader(new MemoryStream(isk)))
            {
                if (r.ReadInt32() != 0x31534B52) throw new InvalidDataException("iskelet"); int n = r.ReadInt32(); s.ad = new string[n]; s.ata = new int[n]; for (int i = 0; i < n; i++) { s.ad[i] = Y(r); s.ata[i] = r.ReadInt16(); }
                for (int g = 0; g < 2; g++)
                {
                    var p = new V3[n]; var q = new Q4[n]; for (int i = 0; i < n; i++) { p[i] = new V3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); q[i] = new Q4(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); }
                    s.yerDunya[g] = p; if (g == 0) s.donDunya = q; var l = new V3[n]; for (int i = 0; i < n; i++) { int a = s.ata[i]; l[i] = a < 0 ? p[i] : q[a].Ters * (p[i] - p[a]); } s.yer[g] = l;
                }
            }
            using (var r = new BinaryReader(new MemoryStream(har)))
            {
                if (r.ReadInt32() != 0x31484B52) throw new InvalidDataException("hareket"); int k = r.ReadInt32();
                for (int j = 0; j < k; j++) { var c = new Klip { ad = Y(r), dongu = r.ReadByte() != 0, kare = r.ReadInt32(), sure = r.ReadSingle() }; c.kalca = new V3[c.kare]; c.q = new short[c.kare * s.Say * 4]; for (int f = 0; f < c.kare; f++) { c.kalca[f] = new V3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); for (int i = 0; i < s.Say * 4; i++) c.q[f * s.Say * 4 + i] = r.ReadInt16(); } s.klip[c.ad] = c; }
            }
            return s;
        }
    }

    public enum Ust : byte { Yok, Sarjor, Bomba, Bicak, Etkiles, Kaldir, Iyiles, Evet, Salla, Zafer, Dans }

    /// <summary>Bir karakterin bu karedeki isteği. Hız kendi yönüne göredir (x sağ, z ileri).</summary>
    public struct DurusIstek
    {
        public float hx, hz, pitch, yana; public Durus durus; public Hal hal; public bool kosuyor, yerde, nisan, sivil, halat, surucu; public SilahNo silah; public Ust ust; public float ustSure, tepme; public int olumYon;
    }

    /// <summary>
    /// Asker duruşu: hareket klipleri + nişan eğimi + yana eğilme + silahın omuza yerleşmesi + iki kol için ters kinematik.
    /// Unity'den bağımsızdır; sonuç 'yerel' dönüşler, 'kalca' ve silahın yeridir.
    /// </summary>
    public sealed class AskerDurus
    {
        readonly Iskelet I; readonly int govde, n; public readonly Q4[] yerel; public V3 kalca; public V3 silahP; public Q4 silahQ; public bool silahVar;
        readonly Q4[] dq; readonly V3[] dp; readonly Q4[] a, b, tq; V3 ka, kb; readonly V3[] ofs;
        readonly Dictionary<Klip, float> agirlik = new Dictionary<Klip, float>(); readonly List<Klip> liste = new List<Klip>(); readonly Dictionary<Klip, float> hedef = new Dictionary<Klip, float>(); readonly Dictionary<Klip, float> zaman = new Dictionary<Klip, float>();
        float evre, ustK, pit, yan, olum = -1, silahK = 1, yat; bool ilk = true, havada; float havaSure, inis; Ust sonUst;
        readonly int KAL, SIRT0, SIRT1, SIRT2, BAS, BOYUN; readonly int[] KOL = new int[2], ONKOL = new int[2], EL = new int[2]; readonly bool[] ustte, parmak;
        sealed class Sabit { public Q4[] rR = new Q4[2], pR = new Q4[2]; public V3[] avuc = new V3[2]; public Q4[] tufekP, tabancaP; }
        static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Iskelet, Sabit> onbellek = new System.Runtime.CompilerServices.ConditionalWeakTable<Iskelet, Sabit>(); readonly Sabit S;
        static readonly V3 T_YER = new V3(.095f, -.045f, .30f), T_YAT = new V3(.06f, .06f, .36f), T_SAG = new V3(.012f, 0, -.02f), T_SOL = new V3(-.012f, -.030f, .285f), P_YER = new V3(.02f, .02f, .50f), P_SAG = new V3(.018f, -.02f, -.012f), P_SOL = new V3(-.026f, -.035f, .012f);
        static readonly string[] YON8 = { "F", "FR", "R", "BR", "B", "BL", "L", "FL" };

        public AskerDurus(Iskelet i, int govde)
        {
            I = i; this.govde = govde; n = i.Say; yerel = new Q4[n]; dq = new Q4[n]; dp = new V3[n]; a = new Q4[n]; b = new Q4[n]; tq = new Q4[n]; ofs = i.yer[govde]; ustte = new bool[n]; parmak = new bool[n];
            KAL = i.No("Hips"); SIRT0 = i.No("Spine"); SIRT1 = i.No("Chest"); SIRT2 = i.No("UpperChest"); BAS = i.No("Head"); BOYUN = i.No("Neck"); string[] y = { "Right_", "Left_" }; for (int k = 0; k < 2; k++) { KOL[k] = i.No(y[k] + "UpperArm"); ONKOL[k] = i.No(y[k] + "LowerArm"); EL[k] = i.No(y[k] + "Hand"); }
            for (int k = 0; k < n; k++) { ustte[k] = k == SIRT0 || (i.ata[k] >= 0 && ustte[i.ata[k]]); string s = i.ad[k]; parmak[k] = s.Contains("Thumb") || s.Contains("Index") || s.Contains("Middle") || s.Contains("Ring") || s.Contains("Pinky"); }
            lock (onbellek) if (!onbellek.TryGetValue(i, out S))
                {
                    S = new Sabit(); int[] o = { i.No("Right_MiddleProximal"), i.No("Left_MiddleProximal") }; Ornek(i.klip["T_Dur"], .3f, tq, out V3 h); ofs = i.yer[0]; Dunya(tq, h); for (int k = 0; k < 2; k++) { S.rR[k] = dq[EL[k]]; S.avuc[k] = dq[EL[k]].Ters * (dp[o[k]] - dp[EL[k]]) * .8f; } S.tufekP = (Q4[])tq.Clone(); Ornek(i.klip["P_Nisan"], .5f, tq, out h); Dunya(tq, h); for (int k = 0; k < 2; k++) S.pR[k] = dq[EL[k]]; S.tabancaP = (Q4[])tq.Clone(); ofs = i.yer[govde]; onbellek.Add(i, S);
                }
        }
        void Ornek(Klip c, float oran, Q4[] o, out V3 h)
        {
            float f = oran * (c.kare - 1); int i = (int)f; if (i > c.kare - 2) i = Math.Max(0, c.kare - 2); float t = f - i; int j = Math.Min(c.kare - 1, i + 1); h = V3.Ara(c.kalca[i], c.kalca[j], t); int p = i * n * 4, r = j * n * 4; const float K = 1f / 32767f;
            for (int k = 0; k < n; k++, p += 4, r += 4) o[k] = Q4.Ara(new Q4(c.q[p] * K, c.q[p + 1] * K, c.q[p + 2] * K, c.q[p + 3] * K), new Q4(c.q[r] * K, c.q[r + 1] * K, c.q[r + 2] * K, c.q[r + 3] * K), t);
        }
        void Dunya(Q4[] l, V3 h) { for (int k = 0; k < n; k++) { int u = I.ata[k]; if (u < 0) { dq[k] = l[k]; dp[k] = h; } else { dq[k] = dq[u] * l[k]; dp[k] = dp[u] + dq[u] * ofs[k]; } } }
        void Alt(int kok) { for (int k = kok + 1; k < n; k++) { int u = I.ata[k]; if (u < kok) { if (u < 0 || !Altinda(k, kok)) continue; } dq[k] = dq[u] * yerel[k]; dp[k] = dp[u] + dq[u] * ofs[k]; } }
        bool Altinda(int k, int kok) { while (k >= 0) { if (k == kok) return true; k = I.ata[k]; } return false; }
        void Cevir(int k, Q4 r) { dq[k] = (r * dq[k]).Duzgun; int u = I.ata[k]; yerel[k] = u < 0 ? dq[k] : (dq[u].Ters * dq[k]).Duzgun; Alt(k); }

        void Iste(string ad, float w) { if (w <= .001f || !I.klip.TryGetValue(ad, out var c)) return; hedef.TryGetValue(c, out float v); hedef[c] = v + w; }
        void Yurut(string on, float hx, float hz, float w) { float aci = (float)Math.Atan2(hx, hz) / (Mat.PI / 4); if (aci < 0) aci += 8; int i = (int)aci % 8; float t = aci - (int)aci; Iste(on + YON8[i], w * (1 - t)); Iste(on + YON8[(i + 1) % 8], w * t); }

        public void Hesapla(in DurusIstek g, float dt)
        {
            // ---- alt gövde: hangi klipler
            hedef.Clear(); float hiz = (float)Math.Sqrt(g.hx * g.hx + g.hz * g.hz), adim = 1.5f; bool canli = g.hal == Hal.Saglam || g.hal == Hal.Bagli || g.hal == Hal.Iniste || g.hal == Hal.Kurtuldu || g.hal == Hal.Aracta; bool kosma = false, hareketli = false;
            if (!g.yerde && canli && !g.halat) { havaSure += dt; if (!havada && havaSure > .05f) havada = true; } else { if (havada && havaSure > .35f) inis = .28f; havada = false; havaSure = 0; } inis -= dt;
            if (g.hal == Hal.Olu) { if (olum < 0) olum = 0; olum += dt; Iste(g.olumYon > 0 ? "Olum_On" : "Olum_Arka", 1); }
            else
            {
                olum = -1; float w = Mat.Kis(hiz / .5f, 0, 1);
                if (g.hal == Hal.Yarali) Iste("Yarali", 1);
                else if (g.surucu) Iste("Surucu", 1);
                else if (g.halat) Iste("T_Dus", 1);
                else if (g.sivil) { if (g.hal == Hal.Bagli || g.durus != Durus.Ayakta) { Iste("S_Egil", 1); } else { float ko = Mat.Kis((hiz - 1.8f) / 1.6f, 0, 1); Iste("S_Dur", 1 - w); Iste("S_Yuru_F", w * (1 - ko)); Iste("S_Kos_F", w * ko); adim = 1.4f + 1.1f * ko; hareketli = w > .1f; } }
                else if (havada) Iste(havaSure < .32f ? "T_Zipla" : "T_Dus", 1);
                else if (g.durus == Durus.Yatik) { Iste("T_Yat", 1 - w); Iste(g.hz >= -.05f ? "T_Surun_F" : "T_Surun_B", w); adim = 1.15f; hareketli = w > .1f; }
                else if (g.durus == Durus.Egik) { Iste("T_Egil", 1 - w); Yurut("T_EgilYuru_", g.hx, g.hz, w); adim = 1.45f; hareketli = w > .1f; }
                else
                {
                    if (inis > 0 && w < .3f) Iste("T_Inis", 1);
                    else if (g.kosuyor && hiz > 4.6f) { kosma = true; float x = Mat.Kis(g.hx / Math.Max(.1f, g.hz) * 1.6f, -1, 1); Iste("T_Depar_F", 1 - Math.Abs(x)); Iste(x > 0 ? "T_Depar_FR" : "T_Depar_FL", Math.Abs(x)); adim = 3.5f; hareketli = true; }
                    else { float ko = Mat.Kis((hiz - 2.1f) / 1.5f, 0, 1); Iste("T_Dur", 1 - w); Yurut("T_Yuru_", g.hx, g.hz, w * (1 - ko)); Yurut("T_Kos_", g.hx, g.hz, w * ko); adim = 1.6f + 1.25f * ko; hareketli = w > .1f; }
                }
            }
            if (hareketli) { evre += hiz / adim * dt; evre -= (float)Math.Floor(evre); }
            // ---- ağırlıklar yumuşak geçer
            float k0 = ilk ? 1 : 1 - (float)Math.Exp(-dt * (g.hal == Hal.Olu ? 16 : havada ? 14 : 10)); liste.Clear(); foreach (var c in agirlik.Keys) liste.Add(c); foreach (var c in hedef.Keys) if (!agirlik.ContainsKey(c)) { agirlik[c] = 0; zaman[c] = 0; liste.Add(c); }
            float top = 0; bool bas = true; foreach (var c in liste)
            {
                hedef.TryGetValue(c, out float h); float v = agirlik[c] + (h - agirlik[c]) * k0; if (v < .004f && h <= 0) { agirlik.Remove(c); zaman.Remove(c); continue; } agirlik[c] = v; float t;
                bool ev = c.ad.IndexOf("Yuru", StringComparison.Ordinal) > 0 || c.ad.IndexOf("Kos", StringComparison.Ordinal) > 0 || c.ad.IndexOf("Depar", StringComparison.Ordinal) > 0 || c.ad.IndexOf("Surun", StringComparison.Ordinal) > 0; float z = zaman[c] + dt; zaman[c] = z;
                if (ev) t = evre; else if (c.dongu) t = z / c.sure % 1; else t = Math.Min(1, z / c.sure); Ornek(c, t, a, out ka);
                if (bas) { Array.Copy(a, b, n); kb = ka; top = v; bas = false; } else { top += v; float o = v / top; for (int k = 0; k < n; k++) b[k] = Q4.Ara(b[k], a[k], o); kb = V3.Ara(kb, ka, o); }
            }
            Array.Copy(b, yerel, n); kalca = kb; ilk = false;
            // ---- üst gövde hareketi (şarjör, bomba, bıçak, el sallama...)
            string ua = null; switch (g.ust) { case Ust.Sarjor: ua = g.silah == SilahNo.Tabanca ? "P_Sarjor" : "T_Sarjor"; break; case Ust.Bomba: ua = "T_Bomba"; break; case Ust.Bicak: ua = "B_Vur1"; break; case Ust.Etkiles: case Ust.Iyiles: ua = "Etkiles"; break; case Ust.Kaldir: ua = "Kaldir"; break; case Ust.Evet: ua = "E_Evet"; break; case Ust.Salla: ua = "E_Salla"; break; case Ust.Zafer: ua = "E_Zafer"; break; case Ust.Dans: ua = "E_Dans"; break; }
            bool ustVar = ua != null && canli && g.durus != Durus.Yatik; if (ustVar) sonUst = g.ust; ustK = Mat.Yaklas(ustK, ustVar ? 1 : 0, dt * 7);
            if (ustK > .01f && ua != null && I.klip.TryGetValue(ua, out var uc)) { float t = g.ust == Ust.Etkiles || g.ust == Ust.Iyiles || g.ust == Ust.Kaldir || g.ust == Ust.Dans ? g.ustSure / uc.sure % 1 : Mat.Kis(g.ustSure / (g.ust == Ust.Sarjor ? Silah.Liste[(int)g.silah].dolum : g.ust == Ust.Bomba ? .8f : g.ust == Ust.Bicak ? .55f : uc.sure), 0, 1); Ornek(uc, t, a, out ka); bool tum = (g.ust == Ust.Dans || g.ust == Ust.Kaldir || g.ust == Ust.Etkiles) && hiz < .5f && g.durus != Durus.Yatik; for (int k = 0; k < n; k++) if (ustte[k] || tum) yerel[k] = Q4.Ara(yerel[k], a[k], ustK); if (tum) kalca = V3.Ara(kalca, ka, ustK); }
            Dunya(yerel, kalca); silahVar = false; if (!canli) { yat = 0; return; }
            // ---- nişan eğimi ve yana eğilme
            bool yatik = g.durus == Durus.Yatik; pit += (Mat.Kis(g.pitch, -60, 65) - pit) * (1 - (float)Math.Exp(-dt * 20)); yan += (g.yana - yan) * (1 - (float)Math.Exp(-dt * 14)); float ek = (g.durus == Durus.Egik && hareketli ? 16 : 0), pe = yatik || g.surucu ? 0 : (kosma ? pit * .3f : pit) * (1 - ustK * .5f) + ek; int[] sr = { SIRT0, SIRT1, SIRT2 };
            if (!g.sivil && !g.halat) foreach (int s in sr) Cevir(s, Q4.Eksen(1, 0, 0, -pe / 3) * Q4.Eksen(0, 0, 1, -yan * 26 / 3));
            bool silahli = !g.sivil && !g.surucu && !g.halat && g.hal == Hal.Saglam; silahK = Mat.Yaklas(silahK, silahli && ustK < .5f && g.silah != SilahNo.Bicak ? 1 : 0, dt * 8);
            if (!g.surucu && !g.halat && ustK < .9f) { V3 bp = dp[BAS]; Q4 hd = Q4.Bakis(0, yatik ? Math.Max(0, pit) : kosma ? pit * .5f : g.sivil ? pit * .5f : pit) * Q4.Eksen(0, 0, 1, -yan * 12) * I.donDunya[BAS]; dq[BAS] = Q4.Ara(dq[BAS], hd, (g.sivil ? .5f : 1f) * (1 - ustK)); yerel[BAS] = (dq[I.ata[BAS]].Ters * dq[BAS]).Duzgun; Alt(BAS); }
            if (!silahli) return; silahVar = true; bool tb = g.silah == SilahNo.Tabanca; var rR = tb ? S.pR : S.rR; V3 sag = tb ? P_SAG : T_SAG, sol = tb ? P_SOL : T_SOL, yer = tb ? P_YER : yatik ? T_YAT : T_YER;
            // koşarken silah çapraz taşınır; tepme geri iter
            float kos = kosma && !tb ? 1 : 0; yat += (kos - yat) * (1 - (float)Math.Exp(-dt * 10)); yer.z -= g.tepme * .035f; if (!g.nisan && !yatik) { yer.y -= .045f; yer.z -= .01f; }
            Q4 R = Q4.Bakis(0, kosma ? pit * .3f : pit) * Q4.Eksen(0, 0, 1, -yan * 14) * Q4.Bakis(-38 * yat, -26 * yat + g.tepme * 1.6f); V3 om = (dp[KOL[0]] + dp[KOL[1]]) * .5f, gp = om + R * (yer + new V3(.02f, -.06f, .02f) * yat);
            if (silahK > .01f)
            {
                Array.Copy(yerel, tq, n); var pr = tb ? S.tabancaP : S.tufekP; for (int k = 0; k < n; k++) if (parmak[k]) yerel[k] = pr[k];
                for (int k = 0; k < 2; k++) { Q4 hr = R * rR[k]; Kol(k, gp + R * (k == 0 ? sag : sol) - hr * S.avuc[k], hr, R * (k == 0 ? new V3(.55f, -1, -.15f) : new V3(-.45f, -1, -.15f))); }
                if (silahK < .999f) { for (int k = 0; k < n; k++) if (ustte[k]) yerel[k] = Q4.Ara(tq[k], yerel[k], silahK); Dunya(yerel, kalca); }
            }
            if (g.silah == SilahNo.Bicak) { silahQ = dq[EL[0]] * S.rR[0].Ters; silahP = dp[EL[0]] + dq[EL[0]] * S.avuc[0]; return; }
            // silah sağ elde kalır (şarjörde, bomba atarken de)
            silahQ = Q4.Ara(dq[EL[0]] * rR[0].Ters, R, silahK); silahP = V3.Ara(dp[EL[0]] + dq[EL[0]] * S.avuc[0] - silahQ * sag, gp, silahK);
        }
        void Kol(int k, V3 T, Q4 HR, V3 dir)
        {
            int u = KOL[k], o = ONKOL[k], e = EL[k]; V3 A = dp[u]; float la = (dp[o] - A).Boy, lb = (dp[e] - dp[o]).Boy; V3 d = T - A; float L = Math.Min(d.Boy, (la + lb) * .999f); V3 bi = d.Birim; T = A + bi * L; float x = (la * la - lb * lb + L * L) / (2 * L), h = (float)Math.Sqrt(Math.Max(0, la * la - x * x)); V3 v = (dir - bi * V3.Nokta(dir, bi)).Birim, E = A + bi * x + v * h;
            Cevir(u, Q4.Fark(dp[o] - A, E - A)); Cevir(o, Q4.Fark(dp[e] - dp[o], T - dp[o])); Cevir(e, HR * dq[e].Ters);
        }
        public V3 KemikP(int k) => dp[k]; public Q4 KemikQ(int k) => dq[k];
    }
}
