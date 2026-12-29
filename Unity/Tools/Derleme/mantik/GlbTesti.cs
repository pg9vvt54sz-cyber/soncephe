// Aktarılan bütün GLB'leri Unity'deki okuyucunun kendisiyle açar: yapı, dizin sınırları, sonlu sayılar, ağırlıklar, doku dosyaları.
using System;
using System.Collections.Generic;
using System.IO;
using SonCephe.Map;
using SonCephe.Web;

static class GlbTesti
{
    static int Main(string[] a)
    {
        int kotu = 0, n = 0; long ucgen = 0, kopya = 0;
        foreach (var f in Directory.GetFiles(a[0], "*.glb", SearchOption.AllDirectories))
        {
            n++;
            try
            {
                var g = new GlbBelge(File.ReadAllBytes(f));
                foreach (var u in g.DokuYollari()) if (!File.Exists(Path.Combine(Path.GetDirectoryName(f), u))) throw new Exception("doku yok: " + u);
                int kemik = 0;
                foreach (var s in g.Liste("skins")) { kemik = SCJson.L(SCJson.O(s)["joints"]).Count; if (g.Ondalik(SCJson.I(SCJson.O(s)["inverseBindMatrices"]), out _).Length != kemik * 16) throw new Exception("bağ matrisi sayısı"); }
                foreach (var m in g.Liste("meshes"))
                    foreach (var o in SCJson.L(SCJson.O(m)["primitives"]))
                    {
                        var p = SCJson.O(o); var t = SCJson.O(p["attributes"]);
                        var v = g.Ondalik(SCJson.I(t["POSITION"]), out _); int say = v.Length / 3;
                        foreach (var x in v) if (float.IsNaN(x) || float.IsInfinity(x)) throw new Exception("sonsuz konum");
                        foreach (var k in new[] { "NORMAL", "TEXCOORD_0", "TEXCOORD_1", "COLOR_0", "WEIGHTS_0" })
                            if (t.ContainsKey(k)) { var d = g.Ondalik(SCJson.I(t[k]), out int b); if (d.Length / b != say) throw new Exception(k + " sayısı"); }
                        if (t.ContainsKey("JOINTS_0")) foreach (var j in g.Tam(SCJson.I(t["JOINTS_0"]), out _)) if (j < 0 || j >= kemik) throw new Exception("kemik numarası " + j);
                        var ix = g.Tam(SCJson.I(p["indices"]), out _); ucgen += ix.Length / 3;
                        foreach (var i in ix) if (i < 0 || i >= say) throw new Exception("köşe numarası " + i);
                        if (SCJson.I(p["material"]) >= g.Liste("materials").Count) throw new Exception("malzeme numarası");
                    }
                foreach (var d in g.Liste("nodes")) { var e = SCJson.O(SCJson.Get(SCJson.O(SCJson.Get(SCJson.O(d), "extensions")), "EXT_mesh_gpu_instancing")); if (e != null) kopya += g.Ondalik(SCJson.I(SCJson.O(e["attributes"])["TRANSLATION"]), out _).Length / 3; }
            }
            catch (Exception e) { kotu++; Console.WriteLine("HATA " + f + ": " + e.Message); }
        }
        Console.WriteLine("GLB: " + n + " dosya, " + ucgen + " üçgen, " + kopya + " kopya, " + kotu + " hatalı");
        return kotu == 0 && n > 0 ? 0 : 1;
    }
}
