// Göz denetimi için: Unity'nin okuyacağı paketlerden bir bakış noktasının çevresi C# örücülerle kurulur ve ikili dosyaya yazılır (Tools/Aktarim/canakkale_kiyas.mjs oyunun kendi sahnesiyle yan yana çizer).
// a: Veri klasörü, harita, x, z (web), çıktı. Dosya: başlık satırı (JSON: [malzeme, köşe, dizin]…), sonra yığın başına konum, normal, uv, uv1, renk (f4; web koordinatı) ve dizin (i4)
using System; using System.Collections.Generic; using System.IO; using System.Text; using SonCephe.Map; using SonCephe.Web.Harita;
static class SahneDokumu
{
    sealed class Yigin { public readonly List<float> V = new List<float>(1 << 16); public readonly List<int> I = new List<int>(1 << 16); public int N => V.Count / 14; public void Ekle(double x, double y, double z, double nx, double ny, double nz, float u, float v, float u1, float v1, float r, float g, float b, float a) { V.Add((float)x); V.Add((float)y); V.Add((float)z); V.Add((float)nx); V.Add((float)ny); V.Add((float)nz); V.Add(u); V.Add(v); V.Add(u1); V.Add(v1); V.Add(r); V.Add(g); V.Add(b); V.Add(a); } }
    static readonly Dictionary<string, Yigin> Y = new Dictionary<string, Yigin>(); static Yigin Al(string ad) { if (!Y.TryGetValue(ad, out var y)) Y[ad] = y = new Yigin(); return y; }
    static HaritaPaketi Oku(string f) => new HaritaPaketi(File.ReadAllBytes(f)); static float S(byte b) => (sbyte)b / 127f;
    static int Main(string[] a)
    {
        string v = a[0], ad = a[1]; double x = double.Parse(a[2]), z = double.Parse(a[3]); var c = new HaritaCarpisma(Oku($"{v}/harita_{ad}.bytes")); var t = c.Arazi; double W = t.W / 2;
        var B = new Dictionary<int, SiperPaketi>(); SiperPaketi Bol(double px, double pz) { int i = (int)Math.Floor((px + W) / 256), j = (int)Math.Floor((pz + W) / 256), k = j * 100 + i; if (!B.TryGetValue(k, out var p)) { string f = $"{v}/harita_{ad}_b{i:x}{j:x}.bytes"; B[k] = p = File.Exists(f) ? new SiperPaketi(Oku(f)) : null; } return p; }
        double Uz(double px, double pz, double b) { double dx = Math.Max(Math.Max(px - x, 0), x - px - b), dz = Math.Max(Math.Max(pz - z, 0), z - pz - b); return Math.Sqrt(dx * dx + dz * dz); }
        // arazi: dörtlü ağaç, C# AraziOrucu
        var o = new AraziOrucu(t); void Parca(int d, int i, int j)
        {
            double b = 512 >> d, x0 = i * b - W, z0 = j * b - W, u = Uz(x0, z0, b); if (u > 1500 || x0 >= W || z0 >= W) return; double[] es = ad == "ada" ? new double[] { 900, 170 } : new double[] { 1000, 170, 30 }; if (d < es.Length && u < es[d]) { for (int k = 0; k < 4; k++) Parca(d + 1, i * 2 + (k & 1), j * 2 + (k >> 1)); return; }
            var p = ad == "canakkale" && d >= 2 ? Bol(x0 + 1, z0 + 1) : null; int ks = -1; if (p != null) for (int k = 0; k < p.Kesik.Length / 8; k++) { int adm = p.Kesik[k * 8], ka = p.Kesik[k * 8 + 1], kb = p.Kesik[k * 8 + 2]; if (adm == (d == 3 ? 2 : 4) && ka == (int)Math.Round((x0 + W - p.Bi * 256) / b) && kb == (int)Math.Round((z0 + W - p.Bj * 256) / b)) ks = k; }
            o.Kur(x0, z0, b / AraziOrucu.N, p, ks); var y = Al(u > 100 ? "arazi_uzak" : "arazi"); int n0 = y.N; for (int k = 0; k < o.Nv; k++) y.Ekle(o.Cx - o.P[k * 3], o.P[k * 3 + 1] + o.Cy, o.P[k * 3 + 2] + o.Cz, -o.Nr[k * 4] / 32767.0, o.Nr[k * 4 + 1] / 32767.0, o.Nr[k * 4 + 2] / 32767.0, 0, 0, 0, 0, 1, 1, 1, 1); for (int k = 0; k < o.Ni; k += 3) { y.I.Add(n0 + o.I[k]); y.I.Add(n0 + o.I[k + 2]); y.I.Add(n0 + o.I[k + 1]); }
        }
        int kn = (int)Math.Ceiling(t.W / 512.0); for (int j = 0; j < kn; j++) for (int i = 0; i < kn; i++) Parca(0, i, j);
        if (ad == "canakkale")
        {
            var q = new SiperOrucu(new SiperParcalari(Oku($"{v}/harita_{ad}_parca.bytes")), t); string[] km = { "siper", "siper_kesme", "siper_tel" };
            for (int j = 0; j < kn * 2; j++) for (int i = 0; i < kn * 2; i++)
                {
                    if (Uz(i * 256 - W, j * 256 - W, 256) > 140) continue; var p = Bol(i * 256 - W + 1, j * 256 - W + 1); if (p == null) continue;
                    for (int d = 0; d < p.DilimSayi; d++)
                    {
                        int tur = p.Dilim[d * 23 + 2]; var K = tur == SiperPaketi.L2 ? p.Kare2 : p.Kare; int k = p.Dilim[d * 23] * 4; double b = tur == SiperPaketi.L2 ? 128 : 32, u = Uz(K[k] - b / 2, K[k + 2] - b / 2, b); bool yakin = u < 6; // 32 m'lik kare
                        if (tur == SiperPaketi.L2 || tur == SiperPaketi.L0G || tur == SiperPaketi.L1G || tur == SiperPaketi.TelG || u > 140 || tur == SiperPaketi.L0 && !yakin || tur == SiperPaketi.L1 && yakin || tur == SiperPaketi.Torba && yakin || tur == SiperPaketi.TorbaY && !yakin) { if (!(tur == SiperPaketi.TorbaY && yakin)) continue; }
                        q.Sifir(); q.Yaz(p, d, K); for (int l = 0; l < 3; l++) { var w = q.K[l]; if (w.Ni == 0) continue; var y = Al(l == 0 && yakin ? "siper_yakin" : km[l]); int n0 = y.N; for (int e = 0; e < w.Nv; e++) y.Ekle(K[k] - w.P[e * 3], w.P[e * 3 + 1] + K[k + 1], w.P[e * 3 + 2] + K[k + 2], -S(w.B[e * 8]), S(w.B[e * 8 + 1]), S(w.B[e * 8 + 2]), w.U[e * 2], w.U[e * 2 + 1], 0, 0, w.B[e * 8 + 4] / 255f, w.B[e * 8 + 5] / 255f, w.B[e * 8 + 6] / 255f, w.B[e * 8 + 7] / 255f); for (int e = 0; e < w.Ni; e += 3) { y.I.Add(n0 + w.I[e]); y.I.Add(n0 + w.I[e + 2]); y.I.Add(n0 + w.I[e + 1]); } }
                    }
                }
        }
        Nesneler(Oku($"{v}/harita_{ad}_nesne.bytes"), x, z); foreach (string f in Directory.GetFiles(v, $"harita_{ad}_e*_*.bytes")) { var hc = Path.GetFileNameWithoutExtension(f).Substring($"harita_{ad}_e".Length).Split('_'); if (Uz((int.Parse(hc[0]) - 16) * 128, (int.Parse(hc[1]) - 16) * 128, 128) < 560) Nesneler(Oku(f), x, z); }
        using (var w = new BinaryWriter(File.Create(a[4]))) { var h = new StringBuilder("["); foreach (var k in Y) { if (h.Length > 1) h.Append(','); h.Append($"[\"{k.Key}\",{k.Value.N},{k.Value.I.Count}]"); } h.Append(']'); while ((h.Length + 4) % 4 != 0) h.Append(' '); var hb = Encoding.ASCII.GetBytes(h.ToString()); w.Write(hb.Length); w.Write(hb); foreach (var k in Y) { foreach (float e in k.Value.V) w.Write(e); foreach (int e in k.Value.I) w.Write(e); } }
        foreach (var k in Y) Console.WriteLine($"{k.Key}: {k.Value.N} köşe, {k.Value.I.Count / 3} üçgen"); if (s_kit > 0) Console.WriteLine(s_kit + " yapı takımı parçası atlandı"); return 0;
    }
    // NesneAkisi.Coz + Planla ile aynı seçim (telefon ayrıntısı, çarpan 1)
    static int s_kit;
    static void Nesneler(HaritaPaketi p, double x, double z)
    {
        var P = SiperPaketi.Sutun(p.I4("ny"), 3); var Q = p.I2("nq"); var O = p.F4("no"); var C = p.F4("nr"); var ap = p.F4("ay"); var ab = p.U1("ab"); var au = p.F4("au"); var a1 = p.F4("au1"); var i2 = p.U2("ai"); var i4 = p.U4("ai4"); var ag = p.L("ag"); var ml = p.L("mal");
        foreach (var gg in p.L("grup"))
        {
            var g = SCJson.O(gg); double F(string k, double y) { var e = SCJson.Get(g, k); return e == null ? y : SCJson.F(e); } int n0 = (int)F("n0", 0), n = (int)F("n", 0), olc = (int)F("olc", 0); double yari = F("yari", 0), hx = F("hx", 0), hz = F("hz", 0), enuz = F("enuz", 1e6);
            for (int i = n0; i < n0 + n; i++)
            {
                double px = P[i * 3] * .001, py = P[i * 3 + 1] * .001, pz = P[i * 3 + 2] * .001, s = Math.Max(O[i * 3], Math.Max(O[i * 3 + 1], O[i * 3 + 2])), dx = Math.Max(0, Math.Abs(px - x) - hx), dz = Math.Max(0, Math.Abs(pz - z) - hz), u = Math.Max(0, Math.Sqrt(dx * dx + dz * dz) - yari); if (u > Math.Min(1200, olc == 1 ? enuz * Math.Max(.6, s) : enuz)) continue; double m = olc == 2 ? s : 1;
                double qx = Q[i * 4] / 32767.0, qy = -Q[i * 4 + 1] / 32767.0, qz = -Q[i * 4 + 2] / 32767.0, qw = Q[i * 4 + 3] / 32767.0; void Don(double vx, double vy, double vz, out double rx, out double ry, out double rz) { double tx = 2 * (qy * vz - qz * vy), ty = 2 * (qz * vx - qx * vz), tz = 2 * (qx * vy - qy * vx); rx = vx + qw * tx + qy * tz - qz * ty; ry = vy + qw * ty + qz * tx - qx * tz; rz = vz + qw * tz + qx * ty - qy * tx; }
                foreach (var kk in SCJson.L(g["K"]))
                {
                    var k = SCJson.L(kk); if (SCJson.I(k[2]) == 2 || u < SCJson.F(k[0]) * m || u >= SCJson.F(k[1]) * m) continue; foreach (var pp in SCJson.L(k[3]))
                    {
                        var pr = SCJson.L(pp); var A = SCJson.L(ag[SCJson.I(pr[0])]); int v0 = SCJson.I(A[1]), vn = SCJson.I(A[2]), i0 = SCJson.I(A[3]), tn = SCJson.I(A[4]), u1 = SCJson.I(A[5]); if (u1 == -2) { s_kit++; continue; } /* 1915 yapı takımının sıkışık köşeleri burada çizilmez: yalnız arazi, siper, kaya ve yol karşılaştırılır */ var y = Al(SCJson.S(ml[SCJson.I(pr[1])])); int b = y.N;
                        for (int e = v0; e < v0 + vn; e++) { Don(ap[e * 3] * O[i * 3], ap[e * 3 + 1] * O[i * 3 + 1], ap[e * 3 + 2] * O[i * 3 + 2], out double rx, out double ry, out double rz); Don(S(ab[e * 8]) / O[i * 3], S(ab[e * 8 + 1]) / O[i * 3 + 1], S(ab[e * 8 + 2]) / O[i * 3 + 2], out double nx, out double ny, out double nz); double l = Math.Sqrt(nx * nx + ny * ny + nz * nz) + 1e-9; int e1 = u1 < 0 ? 0 : (u1 + e - v0) * 2; y.Ekle(px - rx, py + ry, pz + rz, -nx / l, ny / l, nz / l, au[e * 2], au[e * 2 + 1], u1 < 0 ? 0 : a1[e1], u1 < 0 ? 0 : a1[e1 + 1], ab[e * 8 + 4] / 255f * C[i * 4], ab[e * 8 + 5] / 255f * C[i * 4 + 1], ab[e * 8 + 6] / 255f * C[i * 4 + 2], ab[e * 8 + 7] / 255f); }
                        for (int e = i0; e < i0 + tn; e += 3) { int f(int w) => b + (vn > 65535 ? (int)i4[w] : i2[w]); y.I.Add(f(e)); y.I.Add(f(e + 2)); y.I.Add(f(e + 1)); }
                    }
                }
            }
        }
    }
}
