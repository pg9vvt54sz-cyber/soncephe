using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Yeraltı tünelleri (siperciz52.js tunSec, tunAra, kapaliBak): lamba ışığı köşelere pişmiştir. Tünel boyunca 2 m'lik dilimlerden yalnız görünenler çizilir; kıvrımın arkasında dışarısı hiç çizilmez.
    /// </summary>
    internal sealed class TunelAkisi
    {
        sealed class Tunel { internal int No; internal SiperSorgu.Tunel T; internal double X0, X1, Z0, Z1, Boy; internal bool Aciliyor, Gorunur; internal int Son, Ana, Kp, ilk = -1, say = -1; internal int[] Bas; internal GameObject G; internal readonly List<Mesh> Ag = new List<Mesh>(); internal readonly Agiz[] A = new Agiz[2]; internal Vector3[] AgizMerkez; internal Bounds Tam; }
        internal struct Agiz { internal double X, Y, Z, Dx, Dz; internal int N; }
        readonly List<Tunel> _t = new List<Tunel>(); internal readonly Agiz[] Agizlar; readonly SiperSorgu _sp; readonly Transform _kok; readonly Material _ic, _icKes; readonly Vector4[] _yakin = new Vector4[6]; bool _bitti; int _kSay;
        internal bool Icerde { get; private set; }
        /// <summary>Tünelin içinden dışarısı görünmüyor: arazi, siper ve nesneler çizilmez.</summary>
        internal bool Kapali { get; private set; }
        static readonly int AgizNo = Shader.PropertyToID("_HaritaAgiz");

        internal TunelAkisi(SiperSorgu sp, Transform kok, HaritaMalzemeleri m)
        {
            _sp = sp; _kok = kok; _ic = m.Al("siper_ic"); _icKes = m.Al("siper_icKes"); Agizlar = new Agiz[sp.Tuneller.Length * 2];
            for (int n = 0; n < sp.Tuneller.Length; n++)
            {
                var t = sp.Tuneller[n]; var a = t.P[0]; var b = t.P[t.P.Count - 1]; var q = new Tunel { No = n, T = t, X0 = 1e9, Z0 = 1e9, X1 = -1e9, Z1 = -1e9 }; Agizlar[n * 2] = q.A[0] = new Agiz { N = n, X = a.Ax, Y = a.Da, Z = a.Az, Dx = -a.Ux, Dz = -a.Uz }; Agizlar[n * 2 + 1] = q.A[1] = new Agiz { N = n, X = b.Bx, Y = b.Db, Z = b.Bz, Dx = b.Ux, Dz = b.Uz };
                foreach (var s in t.P) { q.X0 = Math.Min(q.X0, Math.Min(s.Ax, s.Bx)); q.X1 = Math.Max(q.X1, Math.Max(s.Ax, s.Bx)); q.Z0 = Math.Min(q.Z0, Math.Min(s.Az, s.Bz)); q.Z1 = Math.Max(q.Z1, Math.Max(s.Az, s.Bz)); } foreach (var o in t.O) { q.X0 = Math.Min(q.X0, o.X - 5); q.X1 = Math.Max(q.X1, o.X + 5); q.Z0 = Math.Min(q.Z0, o.Z - 5); q.Z1 = Math.Max(q.Z1, o.Z + 5); }
                _t.Add(q);
            }
        }

        static double Hip(double a, double b) => Math.Sqrt(a * a + b * b);
        async void Ac(Tunel q)
        {
            if (q.Aciliyor || q.G != null) return; q.Aciliyor = true; string a = "Veri/harita_canakkale_t" + q.No;
            try
            {
                var t = await Icerik.Al<TextAsset>(a); if (t == null) return; var b = t.bytes; Icerik.Birak<TextAsset>(a); if (_bitti) return;
                var (p, K) = await Task.Run(() => { var h = new HaritaPaketi(b); return (h, Coz(h)); }); if (_bitti || _kok == null) return;
                q.Boy = p.S("boy"); q.Ana = (int)p.S("ana"); q.Kp = (int)p.S("kp"); var bl = p.L("bas"); q.Bas = new int[bl.Count]; for (int i = 0; i < bl.Count; i++) q.Bas[i] = (int)HaritaPaketi.Sayi(bl[i]); var o = HaritaPaketi.Dizi(p.L("orta"));
                var g = new GameObject("tunel " + q.No) { hideFlags = HideFlags.DontSave }; g.transform.SetParent(_kok, false); g.transform.localPosition = new Vector3((float)-o[0], (float)o[1], (float)o[2]); g.SetActive(false);
                foreach (var k in K)
                {
                    var m = new Mesh { name = "tunel", hideFlags = HideFlags.DontSave }; q.Ag.Add(m); m.SetVertexBufferParams(k.Nv, AgPaketi.D1); m.SetVertexBufferData(k.P, 0, 0, k.Nv * 3, 0, AgPaketi.Hizli);
                    await Task.Yield(); if (_bitti || _kok == null) return; // büyük tünel 268 bin köşe (10 MB): yükleme karelere bölünür
                    m.SetVertexBufferData(k.B, 0, 0, k.Nv * 8, 1, AgPaketi.Hizli); m.SetVertexBufferData(k.U, 0, 0, k.Nv * 2, 2, AgPaketi.Hizli);
                    await Task.Yield(); if (_bitti || _kok == null) return;
                    m.SetIndexBufferParams(k.Ni, IndexFormat.UInt32); m.SetIndexBufferData(k.I, 0, 0, k.Ni, AgPaketi.Hizli); m.bounds = k.Sinir; m.subMeshCount = 1; m.SetSubMesh(0, new SubMeshDescriptor(0, k.Kes ? k.Ni : q.Ana) { bounds = k.Sinir, vertexCount = k.Nv }, AgPaketi.Hizli); if (!k.Kes) q.Tam = k.Sinir;
                    var h = new GameObject(k.Kes ? "kesme" : "kati") { hideFlags = HideFlags.DontSave }; h.transform.SetParent(g.transform, false); h.AddComponent<MeshFilter>().sharedMesh = m; var r = h.AddComponent<MeshRenderer>(); r.sharedMaterial = k.Kes ? _icKes : _ic; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off;
                }
                q.G = g; q.ilk = q.say = -1;
            }
            finally { q.Aciliyor = false; }
        }
        sealed class Kat { internal float[] P, U; internal byte[] B; internal int[] I; internal int Nv, Ni; internal bool Kes; internal Bounds Sinir; }
        static List<Kat> Coz(HaritaPaketi p)
        {
            var L = new List<Kat>(); double olc = 1 / p.S("olc"); foreach (string t in new[] { "k", "s" })
            {
                if (!p.Var(t + "p")) continue; var P = SiperPaketi.Sutun(p.I2(t + "p"), 3); var N = SiperPaketi.Sutun(p.S1(t + "n"), 3); var U = p.F4(t + "u"); var C = SiperPaketi.Sutun(p.U1(t + "c"), 4); var I = SiperPaketi.Sutun(p.I4(t + "i"), 1); int n = P.Length / 3; var k = new Kat { Nv = n, Ni = I.Length, P = new float[n * 3], U = U, B = new byte[n * 8], I = I, Kes = t == "s" }; Vector3 a = new Vector3(1e9f, 1e9f, 1e9f), b = -a;
                for (int i = 0; i < n; i++) { var v = new Vector3((float)(-P[i * 3] * olc), (float)(P[i * 3 + 1] * olc), (float)(P[i * 3 + 2] * olc)); a = Vector3.Min(a, v); b = Vector3.Max(b, v); k.P[i * 3] = v.x; k.P[i * 3 + 1] = v.y; k.P[i * 3 + 2] = v.z; k.B[i * 8] = unchecked((byte)-N[i * 3]); k.B[i * 8 + 1] = unchecked((byte)N[i * 3 + 1]); k.B[i * 8 + 2] = unchecked((byte)N[i * 3 + 2]); for (int c = 0; c < 4; c++) k.B[i * 8 + 4 + c] = C[i * 4 + c]; }
                for (int i = 0; i + 2 < I.Length; i += 3) (I[i + 1], I[i + 2]) = (I[i + 2], I[i + 1]); k.Sinir = new Bounds((a + b) / 2, b - a); L.Add(k);
            }
            return L;
        }
        void Kapat(Tunel q) { if (q.G != null) UnityEngine.Object.Destroy(q.G); foreach (var m in q.Ag) UnityEngine.Object.Destroy(m); q.Ag.Clear(); q.G = null; q.Bas = null; }

        double TunelUzak(Tunel q, double x, double z) { double u = 1e9; foreach (var s in q.T.P) { double px = x - s.Ax, pz = z - s.Az, t = WebSayi.Kis(px * s.Ux + pz * s.Uz, 0, s.L); u = Math.Min(u, Hip(px - s.Ux * t, pz - s.Uz * t)); } return u; }

        /// <summary>Saniyede birkaç kez: hangi tüneller açık ve görünür, en yakın altı ağız.</summary>
        internal bool Planla(double x, double y, double z, float hava)
        {
            Icerde = _sp.Yeralti(x, z, y - 1.5); bool tam = true;
            for (int i = 0; i < 6; i++) _yakin[i] = new Vector4(0, -999, 0, 0); double alt = -1; for (int i = 0; i < 6; i++) { int en = -1; double eu = 90; for (int k = 0; k < Agizlar.Length; k++) { double u = Hip(Agizlar[k].X - x, Agizlar[k].Z - z) + k * 1e-9; if (u > alt && u < eu) { eu = u; en = k; } } if (en < 0) break; alt = eu; var e = Agizlar[en]; _yakin[i] = new Vector4((float)-(e.X + e.Dx * .6), (float)(e.Y + 1.5), (float)(e.Z + e.Dz * .6), 1); } Shader.SetGlobalVectorArray(AgizNo, _yakin);
            foreach (var q in _t)
            {
                double kutu = Hip(Math.Max(Math.Max(q.X0 - x, 0), x - q.X1), Math.Max(Math.Max(q.Z0 - z, 0), z - q.Z1)); if (kutu > 95) { if (q.G != null && ++q.Son > 40) Kapat(q); else if (q.G != null && q.G.activeSelf) q.G.SetActive(false); continue; }
                double uA = Math.Min(Hip(q.A[0].X - x, q.A[0].Z - z), Hip(q.A[1].X - x, q.A[1].Z - z)), uT = Icerde ? TunelUzak(q, x, z) : 99; bool onde = false; foreach (var a in q.A) onde |= (x - a.X) * a.Dx + (z - a.Z) * a.Dz > -2; bool gor = Icerde ? uT < 4 || uA < 60 : uA < 62 && hava < 30 && onde;
                if (gor || uA < 80 || uT < 80) q.Son = 0; q.Gorunur = gor; if (q.G != null) { if (q.G.activeSelf != gor) q.G.SetActive(gor); } else if (uA < 85 || uT < 4) { Ac(q); if (gor) tam = false; }
            }
            return tam;
        }

        /// <summary>Her kare: içerideyken bakılan yöndeki dilimler, dışarıdayken ağızdan 20 m.</summary>
        internal void Kare(double x, double y, double z, double yx, double yz)
        {
            if (++_kSay % 5 == 0 || _kSay < 6) KapaliBak(x, y, z);
            foreach (var q in _t)
            {
                if (q.G == null || !q.Gorunur) continue; int nb = q.Bas.Length - 1, k = q.Kp, a = k, b = q.Ana - k; int D3(double v) => k + q.Bas[(int)WebSayi.Kis(Math.Floor(v / 2), 0, nb)] * 3; double uA = Hip(q.A[0].X - x, q.A[0].Z - z), uB = Hip(q.A[1].X - x, q.A[1].Z - z);
                if (Icerde) { double u = 1e9, m = 0; SiperSorgu.Parca S = null; foreach (var s in q.T.P) { double px = x - s.Ax, pz = z - s.Az, t = WebSayi.Kis(px * s.Ux + pz * s.Uz, 0, s.L), d = Hip(px - s.Ux * t, pz - s.Uz * t); if (d < u) { u = d; m = s.Bas + t; S = s; } } double c = yx * S.Ux + yz * S.Uz; if (c > -.5) a = D3(m - (c > .5 ? 7 : 16)); if (c < .5) b = Math.Max(a, D3(m + (c < -.5 ? 9 : 18))); }
                else if (k > 0 && Math.Min(uA, uB) > 13) { if (uA < uB) { a = 0; b = D3(20); } else { a = D3(q.Boy - 20); b = q.Ana; } }
                if (a == q.ilk && b - a == q.say) continue; q.ilk = a; q.say = b - a; var ag = q.Ag[0]; ag.SetSubMesh(0, new SubMeshDescriptor(a, Math.Max(0, b - a)) { bounds = q.Tam, vertexCount = ag.vertexCount }, AgPaketi.Hizli);
            }
        }
        void KapaliBak(double x, double y, double z)
        {
            bool k = _sp.Yeralti(x, z, y - 1.5); if (k) foreach (var a in Agizlar)
                {
                    double u = Hip(a.X - x, a.Z - z); if (u > 110) continue; if (u < 9) { k = false; break; }
                    for (int q = 0; q < 6 && k; q++) { double v = (q % 3 - 1) * 1.25, dx = a.X + a.Dx * .4 - a.Dz * v - x, dy = a.Y + (q < 3 ? .5 : 2.6) - y, dz = a.Z + a.Dz * .4 + a.Dx * v - z, l = Math.Sqrt(dx * dx + dy * dy + dz * dz); if (_sp.Isin(x, y, z, dx / l, dy / l, dz / l, l) > l - .5) k = false; } if (!k) break;
                }
            Kapali = k;
        }
        /// <summary>Ağızlardan 45 m'den uzakta, yer altında.</summary>
        internal bool Derinde(double x, double z) { foreach (var a in Agizlar) if (Hip(a.X - x, a.Z - z) < 45) return false; return true; }
        /// <summary>0 dışarısı … 1 tünelin derini (siperciz52.js loslug).</summary>
        internal double Losluk(double x, double y, double z) { if (!_sp.Yeralti(x, z, y)) return 0; double u = 99; foreach (var a in Agizlar) { double dx = a.X - x, dz = a.Z - z, dy = (a.Y - y) * .5; u = Math.Min(u, Math.Sqrt(dx * dx + dy * dy + dz * dz)); } return 1 - Math.Exp(-u / 4); }
        internal void Bosalt() { _bitti = true; foreach (var q in _t) Kapat(q); }
    }
}
