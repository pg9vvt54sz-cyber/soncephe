using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using SonCephe.Map;

namespace SonCephe.Web.Harita
{
    /// <summary>is_harita*.mjs'in yazdığı harita verisi (.bytes): 'SCH1', JSON, ardından hizalı ikili diziler (sayfa/harita.js paket()).</summary>
    public sealed class HaritaPaketi
    {
        public readonly Dictionary<string, object> Bilgi;
        byte[] _b;
        readonly int _bas;
        readonly Dictionary<string, object> _dizi;

        public HaritaPaketi(byte[] b)
        {
            if (b != null && b.Length > 18 && b[0] == 0x1f && b[1] == 0x8b) b = Ac(b);
            if (b == null || b.Length < 8 || b[0] != 'S' || b[1] != 'C' || b[2] != 'H' || b[3] != '1') throw new FormatException("harita paketi değil");
            int n = BitConverter.ToInt32(b, 4);
            _b = b; _bas = 8 + n;
            Bilgi = SCJson.O(SCJson.Parse(Encoding.UTF8.GetString(b, 8, n)));
            _dizi = SCJson.O(SCJson.Get(Bilgi, "dizi")) ?? new Dictionary<string, object>();
        }

        // gzip: son dört bayt açılmış boydur
        static byte[] Ac(byte[] b)
        {
            var o = new byte[BitConverter.ToInt32(b, b.Length - 4)]; int k = 0;
            using (var z = new GZipStream(new MemoryStream(b), CompressionMode.Decompress)) while (k < o.Length) { int n = z.Read(o, k, o.Length - k); if (n <= 0) throw new FormatException("harita paketi eksik"); k += n; }
            return o;
        }

        public bool Var(string ad) => _dizi.ContainsKey(ad);

        /// <summary>Dizinin paketteki ham baytları, kopyasız: bas ilk baytın yeri. Dizi yoksa boş.</summary>
        internal byte[] Ham(string ad, out int bas)
        {
            var d = SCJson.L(SCJson.Get(_dizi, ad)); if (d.Count != 3) { bas = 0; return Array.Empty<byte>(); }
            if (_b == null) throw new InvalidOperationException(ad + ": paketin dizileri bırakıldı"); bas = _bas + SCJson.I(d[1]); return _b;
        }
        /// <summary>Diziler okunup yerlerine dağıtıldı: açılmış paketin belleği geri verilir. Bilgi (JSON) durur; bundan sonra dizi istenirse hata verir.</summary>
        public void DizileriBirak() => _b = null;

        T[] Al<T>(string ad, string tur, int boy) where T : struct
        {
            var d = SCJson.L(SCJson.Get(_dizi, ad));
            if (d.Count != 3) return Array.Empty<T>();
            if (SCJson.S(d[0]) != tur) throw new FormatException(ad + ": beklenen tür " + tur + ", gelen " + d[0]);
            if (_b == null) throw new InvalidOperationException(ad + ": paketin dizileri bırakıldı");
            var o = new T[SCJson.I(d[2])];
            Buffer.BlockCopy(_b, _bas + SCJson.I(d[1]), o, 0, o.Length * boy);
            return o;
        }

        public float[] F4(string ad) => Al<float>(ad, "f4", 4);
        public double[] F8(string ad) => Al<double>(ad, "f8", 8);
        public int[] I4(string ad) => Al<int>(ad, "i4", 4);
        public uint[] U4(string ad) => Al<uint>(ad, "u4", 4);
        public short[] I2(string ad) => Al<short>(ad, "i2", 2);
        public ushort[] U2(string ad) => Al<ushort>(ad, "u2", 2);
        public byte[] U1(string ad) => Al<byte>(ad, "u1", 1);
        public sbyte[] S1(string ad) => Al<sbyte>(ad, "s1", 1);

        public List<object> L(string ad) => SCJson.L(SCJson.Get(Bilgi, ad));
        public double S(string ad, double yok = 0) => Sayi(SCJson.Get(Bilgi, ad), yok);
        public string Yazi(string ad, string yok = "") => SCJson.S(SCJson.Get(Bilgi, ad), yok);
        public static double Sayi(object o, double yok = 0) => o == null ? yok : Convert.ToDouble(o, System.Globalization.CultureInfo.InvariantCulture);
        public static double[] Dizi(object o)
        {
            var l = SCJson.L(o); var r = new double[l.Count];
            for (int i = 0; i < r.Length; i++) r[i] = Sayi(l[i]);
            return r;
        }
    }
}
