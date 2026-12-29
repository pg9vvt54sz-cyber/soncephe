using System;
using System.Collections.Generic;
using System.Text;
using SonCephe.Map;

namespace SonCephe.Web
{
    /// <summary>
    /// Tools/Aktarim'in ürettiği GLB'nin (glTF 2.0, sıkıştırmasız) okuyucusu. Unity nesnesi üretmez; yalnız veriyi açar.
    /// Sıkıştırılmış (meshopt, draco) dosya desteklenmez: aktarıcı onları önceden çözer.
    /// </summary>
    public sealed class GlbBelge
    {
        public readonly Dictionary<string, object> J;
        readonly byte[] _b;
        readonly int _bin;

        public GlbBelge(byte[] b)
        {
            if (b == null || b.Length < 20 || BitConverter.ToUInt32(b, 0) != 0x46546C67) throw new FormatException("GLB değil");
            if (BitConverter.ToUInt32(b, 4) != 2) throw new FormatException("GLB sürümü 2 değil");
            if (BitConverter.ToUInt32(b, 8) != b.Length) throw new FormatException("GLB yarım (başlıkta " + BitConverter.ToUInt32(b, 8) + ", dosyada " + b.Length + " bayt)");
            int n = (int)BitConverter.ToUInt32(b, 12);
            if (BitConverter.ToUInt32(b, 16) != 0x4E4F534A) throw new FormatException("GLB'nin ilk bölümü JSON değil");
            J = SCJson.O(SCJson.Parse(Encoding.UTF8.GetString(b, 20, n)));
            _b = b;
            _bin = 28 + n;
            foreach (var x in Liste("extensionsRequired")) throw new FormatException("desteklenmeyen glTF eki: " + x);
        }

        public List<object> Liste(string k) => SCJson.L(SCJson.Get(J, k));
        public Dictionary<string, object> Oge(string k, int i) => SCJson.O(Liste(k)[i]);
        /// <summary>extras.sc alanı; yoksa null.</summary>
        public static Dictionary<string, object> Sc(Dictionary<string, object> o) => SCJson.O(SCJson.Get(SCJson.O(SCJson.Get(o, "extras")), "sc"));
        /// <summary>Belgenin kendi bilgisi: ad, insan, …</summary>
        public Dictionary<string, object> Bilgi => Sc(SCJson.O(SCJson.Get(J, "asset")));

        static int Bilesen(string tip)
        {
            switch (tip) { case "SCALAR": return 1; case "VEC2": return 2; case "VEC3": return 3; case "VEC4": return 4; case "MAT4": return 16; default: throw new FormatException("bilinmeyen tip " + tip); }
        }

        void Yer(int no, out int o, out int adet, out int k, out int ct, out int adim)
        {
            var a = Oge("accessors", no);
            var v = Oge("bufferViews", SCJson.I(SCJson.Get(a, "bufferView")));
            k = Bilesen(SCJson.S(SCJson.Get(a, "type")));
            ct = SCJson.I(SCJson.Get(a, "componentType"));
            adet = SCJson.I(SCJson.Get(a, "count"));
            int boy = ct == 5126 || ct == 5125 ? 4 : ct == 5123 || ct == 5122 ? 2 : 1;
            adim = SCJson.I(SCJson.Get(v, "byteStride"));
            if (adim == 0) adim = boy * k;
            o = _bin + SCJson.I(SCJson.Get(v, "byteOffset")) + SCJson.I(SCJson.Get(a, "byteOffset"));
        }

        public float[] Ondalik(int no, out int bilesen)
        {
            Yer(no, out int o, out int n, out bilesen, out int ct, out int adim);
            var d = new float[n * bilesen];
            if (ct != 5126)
            {
                // sıkı yazım: normalize edilmiş kısa tam sayı (glTF kuralı)
                if (!SCJson.B(SCJson.Get(Oge("accessors", no), "normalized"))) throw new FormatException("ondalık veri bekleniyordu (" + ct + ")");
                for (int i = 0; i < n; i++)
                    for (int c = 0; c < bilesen; c++)
                    {
                        int p = o + i * adim;
                        d[i * bilesen + c] = ct == 5121 ? _b[p + c] / 255f : ct == 5123 ? BitConverter.ToUInt16(_b, p + c * 2) / 65535f
                            : ct == 5120 ? Math.Max(-1f, (sbyte)_b[p + c] / 127f) : ct == 5122 ? Math.Max(-1f, BitConverter.ToInt16(_b, p + c * 2) / 32767f) : throw new FormatException("bilinmeyen sayı türü " + ct);
                    }
                return d;
            }
            if (adim == bilesen * 4) Buffer.BlockCopy(_b, o, d, 0, d.Length * 4);
            else for (int i = 0; i < n; i++) Buffer.BlockCopy(_b, o + i * adim, d, i * bilesen * 4, bilesen * 4);
            return d;
        }

        public int[] Tam(int no, out int bilesen)
        {
            Yer(no, out int o, out int n, out bilesen, out int ct, out int adim);
            var d = new int[n * bilesen];
            for (int i = 0; i < n; i++)
                for (int c = 0; c < bilesen; c++)
                {
                    int p = o + i * adim;
                    d[i * bilesen + c] = ct == 5125 ? (int)BitConverter.ToUInt32(_b, p + c * 4) : ct == 5123 ? BitConverter.ToUInt16(_b, p + c * 2) : ct == 5121 ? _b[p + c] : throw new FormatException("tam sayı bekleniyordu (" + ct + ")");
                }
            return d;
        }

        /// <summary>Dokunun dosyaya göreli yolu; yoksa null.</summary>
        public string DokuYolu(int doku)
        {
            var im = Oge("images", SCJson.I(SCJson.Get(Oge("textures", doku), "source")));
            return SCJson.S(SCJson.Get(im, "uri"), null);
        }

        public IEnumerable<string> DokuYollari()
        {
            foreach (var im in Liste("images")) { string u = SCJson.S(SCJson.Get(SCJson.O(im), "uri"), null); if (!string.IsNullOrEmpty(u)) yield return u; }
        }
    }
}
