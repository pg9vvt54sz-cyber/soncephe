using System;
using System.Text;

namespace Rehine
{
    public enum Kod : byte
    {
        Merhaba = 1, OdaKur, OdaGir, HizliOyna, OdaListe, OdaCik, Hazir, Basla, Girdi, Sohbet, Ifade, SesIste, Yokla, AnaMenu, Konusuyor, ArkadasListe, ArkadasEkle, ArkadasYanit, ArkadasSil, ArkadasDavet, DavetKabul,
        Hosgeldin = 64, Oda, Odalar, MacBasla, Anlik, Olaylar, SohbetGeldi, IfadeGeldi, SesJeton, YoklaYanit, MacBitti, Hata, KonusuyorGeldi, Arkadaslar, DavetGeldi, Bilgi
    }
    public enum OlayTur : byte { Ates = 1, Vurdun, Hasar, Olum, Patlama, BombaAtildi, RehineCozuldu, RehineKurtuldu, RehineOldu, Yaralandi, Kaldirildi, Dolum, Bicak, Iyilesti, Toplandi, Bindi, Indi, AracPatladi }

    /// <summary>İkili ileti: [2 bayt boy][1 bayt kod][gövde]. Sayılar küçük uçlu.</summary>
    public sealed class Yazici
    {
        public byte[] b = new byte[512]; public int n = 2;
        public Yazici Yeni(Kod k) { n = 2; B((byte)k); return this; }
        void Yer(int k) { if (n + k > b.Length) Array.Resize(ref b, Math.Max(b.Length * 2, n + k)); }
        public Yazici B(int v) { Yer(1); b[n++] = (byte)v; return this; }
        public Yazici S(int v) { Yer(2); b[n++] = (byte)v; b[n++] = (byte)(v >> 8); return this; }
        public Yazici I(int v) { Yer(4); b[n++] = (byte)v; b[n++] = (byte)(v >> 8); b[n++] = (byte)(v >> 16); b[n++] = (byte)(v >> 24); return this; }
        public Yazici U(uint v) => I(unchecked((int)v));
        public Yazici F(float v) => I(BitConverter.ToInt32(BitConverter.GetBytes(v), 0));
        public Yazici M(float v) => S((int)Math.Round(Mat.Kis(v, -320, 320) * 100));         // santimetre
        public Yazici P(V3 v) => M(v.x).M(v.y).M(v.z);
        public Yazici A(float der) => S((int)Math.Round(der * 65536.0 / 360.0) & 0xFFFF);
        public Yazici Y(string s) { var k = Encoding.UTF8.GetBytes(s ?? ""); int l = Math.Min(k.Length, 2000); S(l); Yer(l); Buffer.BlockCopy(k, 0, b, n, l); n += l; return this; }
        public Yazici Kapat() { if (n > 65535) throw new InvalidOperationException("ileti çok büyük"); b[0] = (byte)n; b[1] = (byte)(n >> 8); return this; }
        public byte[] Kopya() { Kapat(); var k = new byte[n]; Buffer.BlockCopy(b, 0, k, 0, n); return k; }
    }
    public sealed class Okuyucu
    {
        public byte[] b; public int n, son;
        public Okuyucu(byte[] b, int bas, int son) { this.b = b; n = bas; this.son = son; }
        void Var(int k) { if (n + k > son) throw new FormatException("ileti kısa"); }
        public bool Bitti => n >= son;
        public int B() { Var(1); return b[n++]; }
        public int S() { Var(2); int v = (short)(b[n] | b[n + 1] << 8); n += 2; return v; }
        public int I() { Var(4); int v = b[n] | b[n + 1] << 8 | b[n + 2] << 16 | b[n + 3] << 24; n += 4; return v; }
        public uint U() => unchecked((uint)I());
        public float F() { float v = BitConverter.ToSingle(BitConverter.GetBytes(I()), 0); return float.IsNaN(v) || float.IsInfinity(v) ? 0 : v; }
        public float M() => S() / 100f;
        public V3 P() => new V3(M(), M(), M());
        public float A() => (ushort)S() * 360f / 65536f;
        public string Y() { int l = (ushort)S(); Var(l); string s = Encoding.UTF8.GetString(b, n, l); n += l; return s; }
    }

    public static class Paket
    {
        public static void Yaz(Yazici y, in Girdi g) => y.U(g.no).B((byte)g.ix).B((byte)g.iz).A(g.yaw).M(g.pitch).S((short)(ushort)g.tus).B((byte)g.silah | (byte)g.bomba << 4).U(g.gorulenAn);
        public static Girdi GirdiOku(Okuyucu o) => new Girdi { no = o.U(), ix = (sbyte)o.B(), iz = (sbyte)o.B(), yaw = o.A(), pitch = Mat.Kis(o.M(), -85, 85), tus = (Tus)(ushort)o.S(), silah = (SilahNo)Math.Min(2, o.b[o.n] & 15), bomba = (BombaTur)Math.Min(2, o.B() >> 4), gorulenAn = o.U() };
        /// <summary>Telefonun kendi hesabı sunucununkiyle bire bir aynı olsun diye girdi, ağdan geçmiş gibi yuvarlanır.</summary>
        public static Girdi Yuvarla(Girdi g) { var y = new Yazici(); y.n = 0; Yaz(y, g); return GirdiOku(new Okuyucu(y.b, 0, y.n)); }
    }
}
