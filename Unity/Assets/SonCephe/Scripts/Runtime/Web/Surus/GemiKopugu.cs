using System;
using System.Collections.Generic;
using SonCephe.Web.Hareket;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Surus
{
    /// <summary>Gemilerin dümen suyu, baş dalgası ve borda boyu köpüğü (web/gemi1915.js kopukKur, kopukCiz): bütün gemiler tek ağdadır, yalnız dolan kısmı gönderilir.</summary>
    internal sealed class GemiKopugu
    {
        const int En = 9000, Omur = 13; struct Kose { public Vector3 p; public Vector4 f; }
        static readonly VertexAttributeDescriptor[] s_Bicim = { new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4) };
        readonly Kose[] _v = new Kose[En]; readonly ushort[] _i = new ushort[En * 3]; int _nv, _ni; Mesh _m;

        public void Basla() { _nv = _ni = 0; }
        int Dik(double x, double y, double z, double a, double b, double c, double d) { ref var k = ref _v[_nv]; k.p = new Vector3(-(float)x, (float)y, (float)z); k.f = new Vector4((float)a, (float)b, (float)c, (float)d); return _nv++; }
        void Dort(int a, int b, int c, int d) { _i[_ni++] = (ushort)a; _i[_ni++] = (ushort)b; _i[_ni++] = (ushort)c; _i[_ni++] = (ushort)b; _i[_ni++] = (ushort)d; _i[_ni++] = (ushort)c; }
        void Serit(ref int p0, int p) { if (p0 >= 0) { Dort(p0, p0 + 1, p, p + 1); Dort(p0 + 1, p0 + 2, p + 1, p + 2); } p0 = p; }

        public void Gemi(Gemi g, double n)
        {
            double v = Math.Abs(g.v), c = Math.Cos(g.yaw), s = Math.Sin(g.yaw), y = .05 + g.i * .001; var iz = g.iz;
            if (v > .5) { g.Duz(0, g.v > 0 ? -31 : 32, out double x, out double z); if (iz.Count == 0 || HM.Boy(iz[iz.Count - 1].x - x, iz[iz.Count - 1].z - z) > 1.8) { iz.Add(new Gemi.Iz { x = x, z = z, yx = c, yz = -s, t = n, v = v }); if (iz.Count > 64) iz.RemoveAt(0); } }
            while (iz.Count > 0 && n - iz[0].t > Omur) iz.RemoveAt(0); if (g.u > 700) return; int dik = (iz.Count + 1) * 9 + 138; if (_nv + dik > En || _ni + dik * 4 > En * 3) return;
            // kıç izi: orta çalkantı ve iki yana açılan kollar
            if (iz.Count > 1)
            {
                g.Duz(0, g.v > 0 ? -30 : 31, out double bx, out double bz); var bas = new Gemi.Iz { x = bx, z = bz, yx = c, yz = -s, t = n, v = v }; for (int q = -1; q <= 1; q++)
                {
                    int p0 = -1; for (int i = 0; i <= iz.Count; i++)
                    {
                        var e = i < iz.Count ? iz[i] : bas; double a = (n - e.t) / Omur, gu = HM.Kis(e.v / 5, 0, 1), m, w, f, t = q == 0 ? 1 : 0; if (q == 0) { m = 0; w = 2.6 + a * 7; f = gu * .95; } else { m = q * (4.2 + a * 24 * Math.Min(1, e.v / 6)); w = 1.1 + a * 2.6; f = gu * .72; }
                        int p = Dik(e.x + e.yx * (m - w), y, e.z + e.yz * (m - w), -1, a, f, t); Dik(e.x + e.yx * m, y, e.z + e.yz * m, 0, a, f, t); Dik(e.x + e.yx * (m + w), y, e.z + e.yz * (m + w), 1, a, f, t); Serit(ref p0, p);
                    }
                }
            }
            // borda boyu: pruvada kabaran dalga kıça doğru açılır
            double gk = HM.Kis(v / 6, 0, 1); bool ge = g.v < 0; for (int q = 1; q >= -1; q -= 2)
            {
                int p0 = -1; for (int i = 0; i <= 22; i++)
                {
                    double k = i / 22.0, b = ge ? -32.6 + k * 64 : 32.9 - k * 64, w = GemiHesap.Yari(b), ac = .35 + gk * (k * 5.2 + .5), f = .30 + gk * .7 * (1 - k * .55), a = .28 * k, yk = y + gk * gk * .75 * Math.Max(0, 1 - k * 5.5);
                    g.Duz(q * Math.Max(0, w - .35), b, out double x0, out double z0); g.Duz(q * (w + ac * .30 + .12), b, out double x1, out double z1); g.Duz(q * (w + ac + .25), b, out double x2, out double z2); int p = Dik(x0, yk, z0, .55, a, f, 0); Dik(x1, yk * .8 + .01, z1, 0, a, f, 0); Dik(x2, y, z2, 1, a, f, 0); Serit(ref p0, p);
                }
            }
        }

        /// <summary>Dolan ağ; çizilecek köpük yoksa null.</summary>
        public Mesh Bitir()
        {
            if (_ni == 0) return null; const MeshUpdateFlags F = (MeshUpdateFlags)15; if (_m == null) { _m = new Mesh { name = "GemiKopugu", hideFlags = HideFlags.DontSave, bounds = new Bounds(Vector3.zero, Vector3.one * 1e5f) }; _m.MarkDynamic(); _m.SetVertexBufferParams(En, s_Bicim); _m.SetIndexBufferParams(En * 3, IndexFormat.UInt16); _m.subMeshCount = 1; }
            _m.SetVertexBufferData(_v, 0, 0, _nv, 0, F); _m.SetIndexBufferData(_i, 0, 0, _ni, F); _m.SetSubMesh(0, new SubMeshDescriptor(0, _ni), F); return _m;
        }
        public void Sil() { if (_m != null) UnityEngine.Object.Destroy(_m); _m = null; }
    }
}
