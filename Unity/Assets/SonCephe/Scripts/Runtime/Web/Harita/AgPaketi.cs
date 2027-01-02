using System;
using System.Collections.Generic;
using SonCephe.Map;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Paketteki hazır ağlar (sayfa/ag.js): x ekseni aktarımda Unity'ye çevrilmiştir, köşe düzeni doğrudan ekran kartına yüklenir.
    /// Akış 0: konum; 1: normal + renk (doğrusal, alfa gölgelendiriciye özel); 2: uv (isteğe bağlı ikinci uv).
    /// </summary>
    public sealed class AgPaketi
    {
        public sealed class Ag { public string Ad; public int V0, VN, I0, IN; public bool Genis, Uv1, Kit; public int[] Alt; public Bounds Sinir; public string[] Malzeme; }
        public readonly List<Ag> Aglar = new List<Ag>();
        readonly float[] _p, _u, _u1; readonly byte[] _b, _kk; readonly int _kkBas; readonly ushort[] _i; readonly uint[] _i4;
        internal static readonly VertexAttributeDescriptor[] D1 = { new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3, 0), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4, 1), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4, 1), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2, 2) };
        static readonly VertexAttributeDescriptor[] D2 = { D1[0], D1[1], D1[2], D1[3], new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 2, 3) };
        /// <summary>Çanakkale 1915 yapı takımı (ag.js kit): köşe 20 bayt, tek akış. Konum -1…1 (kopyanın ölçeği büyütür), w katman / 32767; uv'nin çarpanı kopya rengindedir.</summary>
        internal static readonly VertexAttributeDescriptor[] D15 = { new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.SNorm16, 4, 0), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4, 0), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4, 0), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.SNorm16, 2, 0) };
        static VertexAttributeDescriptor Dort(VertexAttribute a) => new VertexAttributeDescriptor(a, VertexAttributeFormat.Float32, 4);
        static readonly VertexAttributeDescriptor[] Kare = { D1[0] }, KopukD = { D1[0], Dort(VertexAttribute.TexCoord0) }, IsildakD = { D1[0], Dort(VertexAttribute.TexCoord0), Dort(VertexAttribute.TexCoord1) }, DenizD = { D1[0], new VertexAttributeDescriptor(VertexAttribute.Normal) };
        /// <summary>Harita malzemesinin çizildiği ağın köşe düzeni. Ön ısıtma bununla çizer: düzen ekran kartının çizim durumunun parçasıdır, başka düzenle ısıtılan malzeme ilk görünüşte yine takılır.</summary>
        internal static VertexAttributeDescriptor[] Duzen(string malzeme)
        {
            switch (malzeme)
            {
                case "kit15_kaldirim": return D1; case "su15": return D2; case "arazi": case "arazi_uzak": return AraziAkisi.Duzen; case "deniz15": return DenizD; case "kopuk15": return KopukD; case "isildak15": return IsildakD;
                case "duman15": case "hale15": case "ayakizi": case "toz": return Kare;
            }
            return malzeme.StartsWith("kit15", StringComparison.Ordinal) ? D15 : D1;
        }
        internal const MeshUpdateFlags Hizli = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers | MeshUpdateFlags.DontResetBoneBounds;

        /// <summary>Ağ oluşturmaz, yalnız dizileri çıkarır (iş parçacığında çağrılabilir).</summary>
        public AgPaketi(HaritaPaketi p)
        {
            foreach (var o in p.L("ag"))
            {
                var l = SCJson.L(o); var s = HaritaPaketi.Dizi(l[7]); var alt = HaritaPaketi.Dizi(l[6]); var a = new Ag { Ad = SCJson.S(l[0]), V0 = SCJson.I(l[1]), VN = SCJson.I(l[2]), I0 = SCJson.I(l[3]), IN = SCJson.I(l[4]), Uv1 = SCJson.I(l[5]) >= 0, Alt = Array.ConvertAll(alt, x => (int)x), Sinir = new Bounds(new Vector3((float)s[0], (float)s[1], (float)s[2]), new Vector3((float)s[3], (float)s[4], (float)s[5])) };
                a.Genis = a.VN > 65535; a.Kit = SCJson.I(l[5]) == -2; _uv1Bas[a.Ad] = SCJson.I(l[5]); var m = l.Count > 8 ? SCJson.L(l[8]) : null; a.Malzeme = new string[a.Alt.Length / 2]; for (int i = 0; i < a.Malzeme.Length; i++) a.Malzeme[i] = m != null && i < m.Count ? SCJson.S(m[i]) : ""; Aglar.Add(a);
            }
            _p = p.F4("ay"); _b = p.U1("ab"); _u = p.F4("au"); _u1 = p.F4("au1"); _kk = p.Ham("kk", out _kkBas); /* en büyük dizi (34 MB): ikinci kopyası çıkarılmaz, köşeler paketten doğrudan yüklenir */ _i = p.U2("ai"); _i4 = p.U4("ai4");
        }
        readonly Dictionary<string, int> _uv1Bas = new Dictionary<string, int>();

        public Ag Bul(string ad) { for (int i = 0; i < Aglar.Count; i++) if (Aglar[i].Ad == ad) return Aglar[i]; return null; }
        public Mesh Al(string ad) { var a = Bul(ad); return a == null ? null : Olustur(a); }
        public Mesh Olustur(Ag a)
        {
            var m = new Mesh { name = a.Ad, hideFlags = HideFlags.DontSave };
            if (a.Kit) { m.SetVertexBufferParams(a.VN, D15); m.SetVertexBufferData(_kk, _kkBas + a.V0 * 20, 0, a.VN * 20, 0, Hizli); }
            else { m.SetVertexBufferParams(a.VN, a.Uv1 ? D2 : D1); m.SetVertexBufferData(_p, a.V0 * 3, 0, a.VN * 3, 0, Hizli); m.SetVertexBufferData(_b, a.V0 * 8, 0, a.VN * 8, 1, Hizli); m.SetVertexBufferData(_u, a.V0 * 2, 0, a.VN * 2, 2, Hizli); if (a.Uv1) m.SetVertexBufferData(_u1, _uv1Bas[a.Ad] * 2, 0, a.VN * 2, 3, Hizli); }
            m.SetIndexBufferParams(a.IN, a.Genis ? IndexFormat.UInt32 : IndexFormat.UInt16); if (a.Genis) m.SetIndexBufferData(_i4, a.I0, 0, a.IN, Hizli); else m.SetIndexBufferData(_i, a.I0, 0, a.IN, Hizli);
            m.subMeshCount = a.Alt.Length / 2; for (int i = 0; i < m.subMeshCount; i++) m.SetSubMesh(i, new SubMeshDescriptor(a.Alt[i * 2], a.Alt[i * 2 + 1]) { bounds = a.Sinir, vertexCount = a.VN }, Hizli);
            m.bounds = a.Sinir; m.UploadMeshData(true); return m;
        }
    }
}
