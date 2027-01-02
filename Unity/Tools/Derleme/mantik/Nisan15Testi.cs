// Ortak nişan dürbününün hesabı web/nisan15.js ile aynı mı.  SC_WEB=… node nisan15_web.mjs cikti.json; python3 mantik_calistir.py mantik/Nisan15Testi.cs cikti.json
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SonCephe.Map;
using SonCephe.Web.Surus;

static class Nisan15Testi
{
    static int Main(string[] a)
    {
        var k = (Dictionary<string, object>)SCJson.Parse(File.ReadAllText(a[0])); double en = 0, tb = 0; int n = 0, kotu = 0; double D(object o) => Convert.ToDouble(o); void F(double x, object y) => en = Math.Max(en, Math.Abs(x - D(y)));
        foreach (Dictionary<string, object> o in (List<object>)k["O"])
        {
            var K = new Nisan15(); K.Ac(D(o["b"]), D(o["en"])); foreach (List<object> d in (List<object>)o["D"])
            {
                string ne = (string)d[0]; if (ne == "dugme") K.Sonraki(); if (ne == "teker") K.Teker(-D(d[1])); K.IkiParmak(ne == "iki" ? D(d[2]) : -1); F(K.Kare(D(d[3])), d[6]); F(K.b, d[7]); F(K.hb, d[8]); F(K.Duy, d[9]); F(K.Egim(D(d[4]), D(d[5])), d[10]); n++;
            }
        }
        foreach (Dictionary<string, object> o in (List<object>)k["T"]) { var p = ((List<object>)o["a"]).Select(D).ToArray(); var L = (List<object>)o["L"]; var M = Nisan15.MesafeTablosu(p[0], p[1], p[2], p[3], p[4]); if (M.Length != L.Count) { kotu++; continue; } for (int i = 0; i < M.Length; i++) for (int j = 0; j < 2; j++) tb = Math.Max(tb, Math.Abs(M[i][j] - D(((List<object>)L[i])[j]))); }
        bool iyi = en < 1e-9 && tb < 1e-9 && kotu == 0 && n > 0; Console.WriteLine($"{(iyi ? "geçti" : "KALDI")} dürbün: {n} kare, en büyük fark {en:g3}; mesafe tabloları {tb:g3}, boyu tutmayan {kotu}"); return iyi ? 0 : 1;
    }
}
