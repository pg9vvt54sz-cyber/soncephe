using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Çanakkale siperleri (siperciz52.js planı): uzakta 256 m'lik sade şeritler, 140 m içinde 128 m'lik kareler, 24 m içinde 32 m'lik ayrıntılı kareler, dibimizde 8 m'lik göz.
    /// Kaba ağ, yerine geçen ince parça hazır olmadan çizimden çıkmaz; gölge haritasına sade parçalar gider.
    /// </summary>
    internal sealed class SiperAkisi
    {
        internal const int Y = 2000, Bn = 16; /* haritanın yarısı (m) ve 256 m'lik bölge sayısı (canakkale.json W) */ const float R0 = 1.5f, R1 = 24f, R2 = 140f;

        internal sealed class Kare : AkisIsi
        {
            internal SiperAkisi S; internal int Tur, I, J; internal SiperBolgesi B; internal bool Uygun; internal uint Durumu = uint.MaxValue, Istenen; // Tur 0: 8 m göz, 1: 32 m, 2: 128 m
            internal GameObject G; internal readonly Mesh[] Ag = new Mesh[3]; internal readonly MeshRenderer[] R = new MeshRenderer[3]; int _adim; int[] _dilim; int[][] _ara; ushort[] _ik16, _is16; int[] _ik32, _is32; static readonly List<int> AraL = new List<int>(64);
            float[] _merkez;
            internal double Boy => Tur == 0 ? 8 : Tur == 1 ? 32 : 128;

            internal override void Hesapla()
            {
                var p = B.Paket; var o = T.Siper; o.Sifir(); int kn = Tur == 2 ? 128 : 32, ki = (Tur == 0 ? I >> 2 : I) * kn + kn / 2 - Y, kj = (Tur == 0 ? J >> 2 : J) * kn + kn / 2 - Y, kare = -1; var K = Tur == 2 ? p.Kare2 : p.Kare; for (int i = 0; i < K.Length; i += 4) if (K[i] == ki && K[i + 2] == kj) { kare = i / 4; break; }
                _dilim = null; if (kare < 0) return; _merkez = new[] { K[kare * 4], K[kare * 4 + 1], K[kare * 4 + 2] };
                // dilim sırası: [tür][göz] → paket sırası
                var d = new int[9 * 17]; for (int i = 0; i < d.Length; i++) d[i] = -1; for (int i = 0; i < p.DilimSayi; i++) { int t = p.Dilim[i * 23 + 2]; if (p.Dilim[i * 23] == kare && (t == SiperPaketi.L2) == (Tur == 2)) d[t * 17 + p.Dilim[i * 23 + 1]] = i; }
                int ni(int k) => o.K[k].Ni; void yaz(int t, int g) { int i = d[t * 17 + g]; if (i >= 0) o.Yaz(p, i, K); }
                if (Tur == 0) { int g = (J & 3) * 4 + (I & 3); yaz(SiperPaketi.L0, g); int a = ni(0); yaz(SiperPaketi.L0G, g); _ara = new[] { new[] { 0, a, ni(0) } }; }
                else if (Tur == 1)
                {
                    _ara = new int[17][]; yaz(SiperPaketi.Tel, 16); int tk = ni(0), ts = ni(1); var q = new int[16][]; for (int g = 0; g < 16; g++) { var r = q[g] = new int[8]; r[0] = ni(0); r[4] = ni(1); yaz(SiperPaketi.L1, g); r[1] = ni(0); r[5] = ni(1); yaz(SiperPaketi.Torba, g); r[2] = ni(0); yaz(SiperPaketi.TorbaY, g); r[3] = ni(0); }
                    int ana = ni(0); yaz(SiperPaketi.TelG, 16); int tg = ni(0); for (int g = 0; g < 16; g++) { q[g][6] = ni(0); yaz(SiperPaketi.L1G, g); q[g][7] = ni(0); _ara[g] = q[g]; } _ara[16] = new[] { tk, ts, ana, tg };
                }
                else { _ara = new int[16][]; for (int g = 0; g < 16; g++) { int a = ni(0), b = ni(1); yaz(SiperPaketi.L2, g); _ara[g] = new[] { a, ni(0), b, ni(1) }; } }
                _dilim = d; if (Tur != 0) { Ayir(o.K[0], out _ik16, out _ik32); Ayir(o.K[1], out _is16, out _is32); } _adim = 0;
            }
            static void Ayir(SiperOrucu.Katman w, out ushort[] a, out int[] b) { a = null; b = null; if (w.Nv < 65536) { a = new ushort[w.Ni]; for (int i = 0; i < w.Ni; i++) a[i] = (ushort)w.I[i]; } else { b = new int[w.Ni]; Array.Copy(w.I, b, w.Ni); } }

            internal override bool Yukle()
            {
                if (_dilim == null) return true; if (G == null) { G = new GameObject("siper " + Tur) { hideFlags = HideFlags.DontSave }; G.transform.SetParent(S._kok, false); G.transform.localPosition = new Vector3(-_merkez[0], _merkez[1], _merkez[2]); G.SetActive(false); }
                int k = _adim++; if (k < 3) { var w = T.Siper.K[k]; if (w.Ni > 0) { var m = Ag[k] = S.AgYap(w, "siper"); var h = new GameObject(k == 0 ? "kati" : k == 1 ? "kesme" : "tel") { hideFlags = HideFlags.DontSave }; h.transform.SetParent(G.transform, false); h.AddComponent<MeshFilter>().sharedMesh = m; var r = R[k] = h.AddComponent<MeshRenderer>(); r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.shadowCastingMode = ShadowCastingMode.Off; if (k == 0 && Tur < 2) r.sharedMaterials = Tur == 0 ? S._yakin : S._kati; else r.sharedMaterial = k == 0 ? S._kati[0] : k == 1 ? S.Kesme : S.Tel; } return false; }
                if (Tur == 0) { if (Ag[0] != null) { var a = _ara[0]; IkiAlt(Ag[0], a[1], a[2] - a[1]); } } else { Durumu = uint.MaxValue; Dizin(Tur == 1 ? 0x55555555u : 0xffff); } return true;
            }
            static void IkiAlt(Mesh m, int a, int b) { m.subMeshCount = 2; var s = m.bounds; m.SetSubMesh(0, new SubMeshDescriptor(0, a) { bounds = s, vertexCount = m.vertexCount }, AgPaketi.Hizli); m.SetSubMesh(1, new SubMeshDescriptor(a, b) { bounds = s, vertexCount = m.vertexCount }, AgPaketi.Hizli); }

            /// <summary>Görünen gözleri yeniden dizer. Tur 1: göz başına iki bit (0 ince göz çiziliyor, 1 sade torba, 2 ayrıntılı torba); Tur 2: 32 m'lik kare başına bir bit (1: bu ağdan çizilir).</summary>
            internal void Dizin(uint d)
            {
                if (d == Durumu || _dilim == null) return; Durumu = d;
                if (Ag[0] != null)
                {
                    AraL.Clear(); int gb; if (Tur == 1) { var s = _ara[16]; Ekle(0, s[0]); for (int g = 0; g < 16; g++) { uint u = d >> g * 2 & 3; if (u == 0) continue; var q = _ara[g]; Ekle(q[0], q[1]); if (u == 1) Ekle(q[1], q[2]); else Ekle(q[2], q[3]); } gb = AraL.Count; Ekle(s[2], s[3]); for (int g = 0; g < 16; g++) if ((d >> g * 2 & 3) != 0) Ekle(_ara[g][6], _ara[g][7]); }
                    else { for (int g = 0; g < 16; g++) if ((d >> g & 1) != 0) Ekle(_ara[g][0], _ara[g][1]); gb = AraL.Count; }
                    int a = 0, b = 0; for (int i = 0; i < AraL.Count; i += 2) if (i < gb) a += AraL[i + 1] - AraL[i]; else b += AraL[i + 1] - AraL[i]; Yaz(Ag[0], _ik16, _ik32); if (Tur == 1) IkiAlt(Ag[0], a, b); else Tek(Ag[0], a); R[0].enabled = a + b > 0;
                }
                if (Ag[1] != null) { AraL.Clear(); if (Tur == 1) { Ekle(0, _ara[16][1]); for (int g = 0; g < 16; g++) if ((d >> g * 2 & 3) != 0) Ekle(_ara[g][4], _ara[g][5]); } else for (int g = 0; g < 16; g++) if ((d >> g & 1) != 0) Ekle(_ara[g][2], _ara[g][3]); int a = 0; for (int i = 0; i < AraL.Count; i += 2) a += AraL[i + 1] - AraL[i]; Yaz(Ag[1], _is16, _is32); Tek(Ag[1], a); R[1].enabled = a > 0; }
            }
            static void Ekle(int a, int b) { if (b > a) { AraL.Add(a); AraL.Add(b); } }
            static void Tek(Mesh m, int n) => m.SetSubMesh(0, new SubMeshDescriptor(0, n) { bounds = m.bounds, vertexCount = m.vertexCount }, AgPaketi.Hizli);
            // komşu aralıklar birleştirilir, kaynak diziden doğrudan yüklenir: ara dizi ayrılmaz
            static void Yaz(Mesh m, ushort[] a, int[] b) { int o = 0; for (int i = 0; i < AraL.Count;) { int x = AraL[i], y = AraL[i + 1]; i += 2; while (i < AraL.Count && AraL[i] == y) { y = AraL[i + 1]; i += 2; } if (a != null) m.SetIndexBufferData(a, x, o, y - x, AgPaketi.Hizli); else m.SetIndexBufferData(b, x, o, y - x, AgPaketi.Hizli); o += y - x; } }

            internal override void Sil() { for (int k = 0; k < 3; k++) { if (Ag[k] != null) UnityEngine.Object.Destroy(Ag[k]); Ag[k] = null; R[k] = null; } if (G != null) UnityEngine.Object.Destroy(G); G = null; _dilim = null; _ara = null; _ik16 = _is16 = null; _ik32 = _is32 = null; Durumu = uint.MaxValue; }
            internal void Goster(bool g) { if (G != null && G.activeSelf != g) G.SetActive(g); }
        }

        /// <summary>Örülmüş katmandan ağ: çalışırken dizini değiştiği için okunur tutulmaz ama güncellenebilir bırakılır.</summary>
        internal Mesh AgYap(SiperOrucu.Katman w, string ad)
        {
            var m = new Mesh { name = ad, hideFlags = HideFlags.DontSave }; m.SetVertexBufferParams(w.Nv, AgPaketi.D1); m.SetVertexBufferData(w.P, 0, 0, w.Nv * 3, 0, AgPaketi.Hizli); m.SetVertexBufferData(w.B, 0, 0, w.Nv * 8, 1, AgPaketi.Hizli); m.SetVertexBufferData(w.U, 0, 0, w.Nv * 2, 2, AgPaketi.Hizli);
            bool kisa = w.Nv < 65536; m.SetIndexBufferParams(w.Ni, kisa ? IndexFormat.UInt16 : IndexFormat.UInt32); if (kisa) { if (_kisa.Length < w.Ni) _kisa = new ushort[w.Ni * 5 / 4]; for (int i = 0; i < w.Ni; i++) _kisa[i] = (ushort)w.I[i]; m.SetIndexBufferData(_kisa, 0, 0, w.Ni, AgPaketi.Hizli); } else m.SetIndexBufferData(w.I, 0, 0, w.Ni, AgPaketi.Hizli);
            Vector3 a = new Vector3(1e9f, 1e9f, 1e9f), b = -a; for (int i = 0; i < w.Nv; i++) { float x = w.P[i * 3], y = w.P[i * 3 + 1], z = w.P[i * 3 + 2]; if (x < a.x) a.x = x; if (x > b.x) b.x = x; if (y < a.y) a.y = y; if (y > b.y) b.y = y; if (z < a.z) a.z = z; if (z > b.z) b.z = z; }
            m.bounds = new Bounds((a + b) / 2, b - a); m.subMeshCount = 1; m.SetSubMesh(0, new SubMeshDescriptor(0, w.Ni) { bounds = m.bounds, vertexCount = w.Nv }, AgPaketi.Hizli); return m;
        }
        ushort[] _kisa = new ushort[65536];

        readonly AkisKuyrugu _k; readonly Transform _kok; readonly SiperBolgesi[] _b = new SiperBolgesi[Bn * Bn]; readonly Dictionary<int, Kare> _d = new Dictionary<int, Kare>(256); readonly List<int> _at = new List<int>(); readonly Material[] _kati, _yakin; internal readonly Material Kesme, Tel, UzakM, YakinM; int _sira; double _x, _z; float _hv;
        sealed class Uzak { internal GameObject G; internal Mesh[] Ag; } readonly Uzak[] _uzak = new Uzak[Bn * Bn];

        internal SiperAkisi(AkisKuyrugu k, Transform kok, HaritaMalzemeleri m)
        {
            _k = k; _kok = kok; for (int i = 0; i < _b.Length; i++) _b[i] = new SiperBolgesi(i % Bn, i / Bn); var golge = m.Al("siper_golge"); _kati = new[] { m.Al("siper"), golge }; YakinM = m.Al("siper_yakin"); _yakin = new[] { YakinM, golge }; Kesme = m.Al("siper_kesme"); Tel = m.Al("siper_tel"); UzakM = m.Al("siper_uzak");
        }

        /// <summary>140 m'den uzakta çizilen sade şeritler bütün harita için baştan kurulur (hepsi 300 bin köşe).</summary>
        internal async Task UzakKur(SiperParcalari q, AraziVeri a)
        {
            const string ad = "Veri/harita_canakkale_uzak"; var t = await Icerik.Al<TextAsset>(ad); if (t == null) return; var b = t.bytes; Icerik.Birak<TextAsset>(ad); var p = await Task.Run(() => new SiperPaketi(new HaritaPaketi(b))); var o = new SiperOrucu(q, a);
            for (int d = 0; d < p.DilimSayi && _kok != null; d++)
            {
                await Task.Run(() => { o.Sifir(); o.Yaz(p, d, p.Kare); }); if (_kok == null) return; int kn = p.Dilim[d * 23]; float cx = p.Kare[kn * 4], cy = p.Kare[kn * 4 + 1], cz = p.Kare[kn * 4 + 2]; int i = (int)Math.Floor((cx + Y) / 256), j = (int)Math.Floor((cz + Y) / 256); var g = new GameObject("siper uzak") { hideFlags = HideFlags.DontSave }; g.transform.SetParent(_kok, false); g.transform.localPosition = new Vector3(-cx, cy, cz); g.SetActive(false); var u = new Uzak { G = g, Ag = new Mesh[3] };
                for (int k = 0; k < 3; k++) { var w = o.K[k]; if (w.Ni == 0) continue; var m = u.Ag[k] = AgYap(w, "siper uzak"); m.UploadMeshData(true); var h = new GameObject("k" + k) { hideFlags = HideFlags.DontSave }; h.transform.SetParent(g.transform, false); h.AddComponent<MeshFilter>().sharedMesh = m; var r = h.AddComponent<MeshRenderer>(); r.sharedMaterial = k == 0 ? UzakM : k == 1 ? Kesme : Tel; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; }
                _uzak[j * Bn + i] = u;
            }
        }

        internal SiperBolgesi Bolge(double x, double z) { int i = (int)Math.Floor((x + Y) / 256), j = (int)Math.Floor((z + Y) / 256); if (i < 0 || j < 0 || i >= Bn || j >= Bn) return null; var b = _b[j * Bn + i]; b.Son = _sira; b.Ac(); return b; }
        float Uz(double boy, int i, int j) { double x0 = i * boy - Y, z0 = j * boy - Y, dx = Math.Max(Math.Max(x0 - _x, 0), _x - x0 - boy), dz = Math.Max(Math.Max(z0 - _z, 0), _z - z0 - boy); return (float)Math.Sqrt(dx * dx + dz * dz); }
        Kare Al(int tur, int i, int j) { int k = tur << 28 | i << 14 | j; if (!_d.TryGetValue(k, out var n)) _d[k] = n = new Kare { S = this, Tur = tur, I = i, J = j }; n.Son = _sira; return n; }
        bool Iste(Kare n, float u) { if (n.Durum == AkisIsi.Hazir) return true; if (n.B == null) { double b = n.Boy; n.B = Bolge(n.I * b - Y + .5, n.J * b - Y + .5); } if (n.B == null) return true; n.B.Son = _sira; if (n.B.Paket != null) _k.Iste(n, u * .3f + (n.Tur == 0 ? 0 : n.Tur == 1 ? 3 : 14)); else n.B.Ac(); return false; }

        /// <summary>Kamera (web), havadan yükseklik, görüş. gizli: tünelin içinde, dışarısı görünmüyor. true: yakındaki her şey hazır.</summary>
        internal bool Planla(double x, double z, float hava, float gorus, bool gizli)
        {
            _x = x; _z = z; _hv = hava; _sira++; bool tam = true; float dy = Mathf.Max(0, hava - 6), r = hava > 700 || gizli ? 0 : hava > 150 ? Mathf.Min(gorus, 900) : gorus;
            foreach (var n in _d.Values) n.Uygun = false;
            for (int j = 0; j < Bn; j++) for (int i = 0; i < Bn; i++)
                {
                    var uz = _uzak[j * Bn + i]; float u = Uz(256, i, j); bool ince = r > 0 && u <= r && hava < 200 && Hip(u, dy) < R2, on = r > 0 && hava < 200 && u < R2 + 40, hep = true;
                    if (on) for (int q = 0; q < 4; q++) { int a = i * 2 + (q & 1), b = j * 2 + (q >> 1); if (a * 128 >= 2 * Y || b * 128 >= 2 * Y) continue; float v = Uz(128, a, b); var n = Al(2, a, b); if (!ince && v >= R2 + 40) continue; if (!Iste(n, v)) { hep = false; if (ince && v < R2) tam = false; } }
                    if (ince && hep) for (int q = 0; q < 4; q++) { int a = i * 2 + (q & 1), b = j * 2 + (q >> 1); if (a * 128 < 2 * Y && b * 128 < 2 * Y) tam &= Yakin(Al(2, a, b), dy); }
                    if (uz != null) { bool g = r > 0 && u <= r && !(ince && hep); if (uz.G.activeSelf != g) uz.G.SetActive(g); }
                }
            foreach (var kv in _d) { var n = kv.Value; n.Goster(n.Uygun && n.Durum == AkisIsi.Hazir); if (_sira - n.Son > (n.Tur == 0 ? 20 : 40)) _at.Add(kv.Key); }
            foreach (int k in _at) { var n = _d[k]; _k.Birak(n); if (n.Durum == AkisIsi.Bos) _d.Remove(k); } _at.Clear();
            foreach (var b in _b) if (b.Paket != null && _sira - b.Son > 60) b.Birak();
            return tam;
        }
        static float Hip(float a, float b) => Mathf.Sqrt(a * a + b * b);

        // 128 m'lik kare: yakınındaki 32 m'lik kareler hazır oldukça kendi dizininden çıkar
        bool Yakin(Kare n, float dy)
        {
            n.Uygun = true; if (n.Durum != AkisIsi.Hazir) return false; if (n.B != null) n.B.Son = _sira; uint m = 0; bool tam = true;
            for (int g = 0; g < 16; g++) { int a = n.I * 4 + (g & 3), b = n.J * 4 + (g >> 2); float u = Hip(Uz(32, a, b), dy); if (u < R1) { var q = Al(1, a, b); if (Iste(q, u)) { q.Uygun = true; Goz(q, dy); continue; } tam = false; } m |= 1u << g; }
            n.Dizin(m); return tam;
        }
        void Goz(Kare q, float dy)
        {
            uint d = 0; for (int h = 0; h < 16; h++) { int a = q.I * 4 + (h & 3), b = q.J * 4 + (h >> 2); float u = Hip(Uz(8, a, b), dy); uint k = u < 9 ? 2u : 1u; if (u < R0) { var e = Al(0, a, b); if (Iste(e, u)) { e.Uygun = true; k = 0; GolgeAyar(e, 0); } } d |= k << h * 2; }
            q.Dizin(d); float uk = Uz(32, q.I, q.J); GolgeAyar(q, uk); if (q.R[0] != null) { var m = uk < 9 ? _yakin : _kati; if (q.R[0].sharedMaterial != m[0]) q.R[0].sharedMaterials = m; }
        }
        static void GolgeAyar(Kare q, float u) { if (q.R[0] == null) return; var g = u < 40 ? ShadowCastingMode.On : ShadowCastingMode.Off; if (q.R[0].shadowCastingMode != g) q.R[0].shadowCastingMode = g; }

        /// <summary>Tank teli ezdi: o teli taşıyan yakın kareler yeniden örülür (uzak karelerde ezik tel bir sonraki kurulumda yatar).</summary>
        internal void Ezildi(double x, double z) { foreach (var n in _d.Values) if (n.Durum == AkisIsi.Hazir && Math.Abs(n.I * n.Boy + n.Boy / 2 - Y - x) < n.Boy / 2 + 6 && Math.Abs(n.J * n.Boy + n.Boy / 2 - Y - z) < n.Boy / 2 + 6) _k.Birak(n); }
        internal void Bosalt() { foreach (var n in _d.Values) _k.Birak(n); foreach (var u in _uzak) if (u != null) { foreach (var m in u.Ag) if (m != null) UnityEngine.Object.Destroy(m); UnityEngine.Object.Destroy(u.G); } }
    }
}
