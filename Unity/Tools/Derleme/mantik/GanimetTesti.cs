// Yerdeki eşyalar: bütün haritalarda birkaç maçın eşyası çıkarılır; kutunun içinde gömülü kalan, havada duran ve oyuncunun yürüyerek, zıplayarak, tırmanarak ulaşamadığı eşya aranır.
// mantik_calistir.py GanimetTesti.cs <Art/Web/Veri> <harita> [maç sayısı]
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Threading.Tasks; using SonCephe.Web.Harita; using SonCephe.Web.Hareket; using SonCephe.Web.Oyun; using SonCephe.Web.Savas;
static class GanimetTesti
{
    static readonly int Seyrek = int.Parse(Environment.GetEnvironmentVariable("SEYREK") ?? "1");
    static int Main(string[] a)
    {
        string ad = a[1]; int N = a.Length > 2 ? int.Parse(a[2]) : 3; var P = new HaritaPaketi(File.ReadAllBytes(Path.Combine(a[0], "harita_" + ad + ".bytes"))); var C0 = new HaritaCarpisma(P); var sa = System.Diagnostics.Stopwatch.StartNew(); GanimetKurucu.Al(P, C0, 5); Console.WriteLine($"dağıtım {sa.ElapsedMilliseconds} ms"); int asil = P.U1("mat").Length; var yer = new Dictionary<(int, int, int), GanimetEsyasi>(); int top = 0;
        for (uint t = 1; t <= N; t++) foreach (var e in GanimetKurucu.Al(P, C0, t * 7919)) { top++; yer[((int)Math.Round(e.X * 2), (int)Math.Round(e.Y), (int)Math.Round(e.Z * 2))] = e; }
        var L = yer.Values.ToArray(); var S = new SortedDictionary<string, List<string>>(); void Yaz(string t, string s) { lock (S) { if (!S.TryGetValue(t, out var l)) S[t] = l = new List<string>(); l.Add(s); } }
        var is4 = Enumerable.Range(0, 4).Select(t => Task.Run(() =>
        {
            var C = new HaritaCarpisma(P); var H = new HaritaCarpismaKoprusu(C, P); var q = new Nokta(); var h = new HashSet<int>(); const double A = .35;
            bool Dur(double x, double z, double y) { q.x = x; q.y = y; q.z = z; H.Carp(q, .25, y, 1.3); return Math.Abs(q.x - x) + Math.Abs(q.z - z) < .06; }
            for (int i = t; i < L.Length; i += 4 * Seyrek)
            {
                var e = L[i]; h.Clear(); C.KutulariAl(e.X, e.Z, e.X, e.Z, h); string g = $"{e.X:F1},{e.Y:F2},{e.Z:F1}";
                foreach (int k in h) { int j = k * 6; if (C.Ray[k] == 0 && e.X > C.B[j] + .08 && e.X < C.B[j + 1] - .08 && e.Z > C.B[j + 2] + .08 && e.Z < C.B[j + 3] - .08 && e.Y + .12 > C.B[j + 4] && e.Y + .12 < C.B[j + 5]) { Yaz(k < asil ? "gömülü (asıl kutu)" : "gömülü (ek kutu)", $"{g} {e.Tur} üst {C.B[j + 5] - e.Y:F2} {C.MalzemeAdlari[C.Mat[k]]}"); break; } }
                double z0 = H.Zemin(e.X, e.Z, e.Y); if (e.Y - z0 > .6) Yaz("havada", $"{g} {e.Tur} {e.Y - z0:F2} m");
                // ulaşma: eşyanın 1,6 m yakınından 10 m uzağa gidilebiliyor mu
                var V = new HashSet<(int, int, int)>(); var Q = new Queue<(int, int, double)>(); bool ok = false; int n = 0;
                void Ekle(int x, int z, double y) { if (V.Add((x, z, (int)Math.Round(y / .4)))) Q.Enqueue((x, z, y)); }
                for (int x = -4; x <= 4; x++) for (int z = -4; z <= 4; z++) { double y = H.Zemin(e.X + x * A, e.Z + z * A, e.Y + .4); if (Math.Abs(y - e.Y) < 1 && Dur(e.X + x * A, e.Z + z * A, y)) Ekle(x, z, y); }
                bool bas = Q.Count > 0; while (Q.Count > 0 && n++ < 30000)
                {
                    var (x, z, y) = Q.Dequeue(); if (x * x + z * z > 30 * 30) { ok = true; break; }
                    for (int d = 0; d < 4; d++) { int u = x + (d == 0 ? 1 : d == 1 ? -1 : 0), w = z + (d == 2 ? 1 : d == 3 ? -1 : 0); double X = e.X + u * A, Z = e.Z + w * A; double yy = double.NaN; foreach (double yuk in new[] { 0, 1.1, 2 }) { double g2 = H.Zemin(X, Z, y + yuk); if (!Dur(X, Z, g2) || g2 == yy) continue; if (yuk > 0 && H.Tavan(e.X + x * A, e.Z + z * A, y) < g2 + 1) continue; yy = g2; Ekle(u, w, g2); } }
                }
                if (!bas) Yaz("yanında durulamıyor", g + " " + e.Tur); else if (!ok) Yaz("ulaşılamıyor", $"{g} {e.Tur} ({V.Count} kare gezildi)");
            }
        })).ToArray(); Task.WaitAll(is4);
        Console.WriteLine($"{ad}: {N} maç, {top} eşya, {L.Length} ayrı yer"); foreach (var s in S) { Console.WriteLine($"  {s.Key}: {s.Value.Count}"); foreach (var l in s.Value.OrderBy(v => v).Where((v, i) => i % Math.Max(1, s.Value.Count / 14) == 0).Take(16)) Console.WriteLine("      " + l); } return S.Count == 0 ? 0 : 1;
    }
}
