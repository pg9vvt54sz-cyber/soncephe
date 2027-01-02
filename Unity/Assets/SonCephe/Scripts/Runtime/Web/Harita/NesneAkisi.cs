using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using SonCephe.Web.Performans;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Büyük haritada tekrar eden ve tekil nesneler (yıkıntı, kaya, ağaç, siper eşyası, karargâh, yol): benzersiz ağ + yer listesi (sayfa/nesne.js).
    /// Ayrıntı düzeyi saniyede birkaç kez uzaklığa göre seçilir (web'in uzaklıkları); her karede yalnız görüş alanına girenler GPU instancing ile çizilir. Nesne başına GameObject ya da Update yoktur.
    /// </summary>
    internal sealed class NesneAkisi
    {
        sealed class Kademe { internal float D0, D1; internal bool Golge, YalnizGolge; internal int[] AgNo; internal Mesh[] Ag; internal Material[] M; internal int[] Sec = Array.Empty<int>(); internal int N; internal readonly List<int> Kos = new List<int>(); internal OrnekListesi L, U; }
        sealed class Grup { internal string Ad; internal int Olc, N0, N, H0, Hn; internal float Yari, Hx, Hz, Hava, Enuz, R, HavaPay; internal bool Uygun, Kabuk, Tam, Gokten, Yaprakli; internal float WebEn; internal float HavaAlt; internal int Hi = int.MinValue, Hj; internal Kademe[] K; internal float[] Don; }
        readonly List<Grup> _g = new List<Grup>(); readonly HaritaMalzemeleri _m; Matrix4x4[] _x; Vector4[] _renk; Vector3[] _yer; float[] _s; int[] _h; Vector4[] _hk; Mesh[] _aglar; AgPaketi _ap; int _kurulan; bool _bitti; readonly int _katman; bool _degisti;
        const int Kos3 = 3; const float GolgePay = 14f;
        internal NesneAkisi(HaritaMalzemeleri m, int katman) { _m = m; _katman = katman; }
        /// <summary>Paketteki adlı ağ (sahibi bu sınıftır; yoksa null).</summary>
        internal Mesh Ag(string ad) { if (_agAd == null) return null; int i = Array.IndexOf(_agAd, ad); if (i < 0) return null; if (_aglar[i] == null) _aglar[i] = _ap.Olustur(_ap.Aglar[i]); return _aglar[i]; }
        string[] _agAd;
        /// <summary>Ağların hepsi ekran kartında.</summary>
        internal bool Hazir => _aglar != null && _kurulan >= _aglar.Length;

        /// <summary>Uzak ev paketi: hücrenin kendi evi çiziliyor mu (hücre no). Çizilmiyorsa kabuk yakında da görünür.</summary>
        internal Func<int, int, bool> HucreAcik;
        /// <summary>Hücre paketindeki ev kabukları (k0, k1…) bu yükseklikten sonra çizilmez: yüksekte birleşik ağ görünür.</summary>
        internal float KabukHava = 1e6f;
        /// <summary>Paketin yanındaki hücre listesi (Karayel Adası'nın evleri).</summary>
        internal Vector2Int[] Hucreler = Array.Empty<Vector2Int>();
        internal async Task Yukle(string adres)
        {
            var t = await Icerik.Al<TextAsset>(adres); if (t == null || _bitti) return; var b = t.bytes; Icerik.Birak<TextAsset>(adres);
            var p = await Task.Run(() => { var q = new HaritaPaketi(b); Coz(q); _ap = new AgPaketi(q); return q; }); if (_bitti) return;
            var hc = SCJson.Get(p.Bilgi, "hucre"); if (hc != null) { var hl = SCJson.L(hc); Hucreler = new Vector2Int[hl.Count]; for (int i = 0; i < hl.Count; i++) { var h = SCJson.L(hl[i]); Hucreler[i] = new Vector2Int(SCJson.I(h[0]), SCJson.I(h[1])); } } var ml = p.L("mal"); var yp = ml.ConvertAll(a => { var q = SCJson.S(a); return q == "kit15_yaprak" || q == "kit15_cali" || q == "kit15_ot"; }); var M = new Material[ml.Count]; for (int i = 0; i < M.Length; i++) { M[i] = _m.Al(SCJson.S(ml[i])); if (M[i] == null) Debug.LogError("[SonCephe] harita malzemesi yok: " + ml[i]); }
            foreach (var o in p.L("grup")) _g.Add(GrupOku(SCJson.O(o), M, yp)); _aglar = new Mesh[_ap.Aglar.Count]; _agAd = _ap.Aglar.ConvertAll(a => a.Ad).ToArray(); KareYonetici.Ekle(new Kurucu { S = this }, IsOnceligi.Yuksek);
        }
        sealed class Kurucu : IKareIsi { internal NesneAkisi S; public bool Adim() { if (S._bitti || S._ap == null) return true; if (S._kurulan < S._aglar.Length) { int i = S._kurulan; if (S._aglar[i] == null) S._aglar[i] = S._ap.Olustur(S._ap.Aglar[i]); S._kurulan++; if (S._kurulan < S._aglar.Length) return false; } S._ap = null; foreach (var g in S._g) foreach (var k in g.K) for (int i = 0; i < k.Ag.Length; i++) k.Ag[i] = S._aglar[k.AgNo[i]]; S._degisti = true; return true; } }

        static Grup GrupOku(Dictionary<string, object> o, Material[] M, List<bool> yaprak)
        {
            float F(string k, float y = 0) { var v = SCJson.Get(o, k); return v == null ? y : SCJson.F(v); }
            var kl = SCJson.L(o["K"]); var g = new Grup { Ad = SCJson.S(o["ad"]), Olc = (int)F("olc"), N0 = (int)F("n0"), N = (int)F("n"), H0 = (int)F("h0"), Hn = (int)F("hn"), Yari = F("yari"), Hx = F("hx"), Hz = F("hz"), Hava = F("hava", 1e6f), HavaAlt = F("havaAlt", -1), HavaPay = F("hp", 6), Enuz = F("enuz", 1e6f), R = F("r"), K = new Kademe[kl.Count] }; g.Tam = F("tam") > 0; g.Kabuk = g.Ad.Length > 1 && g.Ad[0] == 'k' && char.IsDigit(g.Ad[1]); var hc = SCJson.Get(o, "hucre"); if (hc != null) { var hl = SCJson.L(hc); g.Hi = SCJson.I(hl[0]); g.Hj = SCJson.I(hl[1]); } var dn = SCJson.Get(o, "don"); if (dn != null) g.Don = Array.ConvertAll(HaritaPaketi.Dizi(dn), v => (float)v);
            for (int i = 0; i < g.K.Length; i++) { var l = SCJson.L(kl[i]); var pr = SCJson.L(l[3]); var k = g.K[i] = new Kademe { D0 = SCJson.F(l[0]), D1 = SCJson.F(l[1]), Golge = SCJson.I(l[2]) > 0, YalnizGolge = SCJson.I(l[2]) == 2, AgNo = new int[pr.Count], Ag = new Mesh[pr.Count], M = new Material[pr.Count] }; for (int j = 0; j < pr.Count; j++) { var q = SCJson.L(pr[j]); k.AgNo[j] = SCJson.I(q[0]); int mn = SCJson.I(q[1]); k.M[j] = M[mn]; if (i == 0 && yaprak[mn]) g.Yaprakli = true; } }
            g.WebEn = g.Enuz; g.Gokten = g.Ad.StartsWith("u_", StringComparison.Ordinal) && g.Yari > 3 * .55f && g.K.Length > 0 && !g.Yaprakli; // yarıçapı 3 m'den büyük, yapraksız yapı
            // Kaybolma uzaklığı: web'in sayısı (140-700 m) büyük nesneyi göz önünde siler. En az boyunun 22 katı uzaktan görünür (en çok 900 m); ağaç, çalı, çukur, kaya, merdiven ve ev kabuğunun kendi geçişi vardır.
            if (!g.Kabuk && g.Enuz >= 100 && g.Enuz < 2000 && g.K.Length > 0 && Array.FindIndex(s_kendi, a => g.Ad.StartsWith(a, StringComparison.Ordinal)) < 0) { var son = g.K[g.K.Length - 1]; if (son.D1 >= g.Enuz * .99f) { son.D1 = 1e6f; g.Enuz = Mathf.Max(g.Enuz, Mathf.Min(900, 2 * g.R / .045f)); } }
            return g;
        }
        static readonly string[] s_kendi = { "agac", "cali", "cukur", "merdiven", "kaya" };
        // yerler: konum mm (64 m hücre içinde artışlı), dönüş i16, ölçek f4; web → Unity burada
        void Coz(HaritaPaketi p)
        {
            var P = SiperPaketi.Sutun(p.I4("ny"), 3); var Q = p.I2("nq"); var S = p.F4("no"); var C = p.F4("nr"); _h = p.I4("nh"); int n = P.Length / 3; _x = new Matrix4x4[n]; _yer = new Vector3[n]; _s = new float[n]; _renk = new Vector4[n]; bool renk = C.Length == n * 4;
            for (int i = 0; i < n; i++)
            {
                var y = _yer[i] = new Vector3(-P[i * 3] * .001f, P[i * 3 + 1] * .001f, P[i * 3 + 2] * .001f); float a = Q[i * 4] / 32767f, b = -Q[i * 4 + 1] / 32767f, c = -Q[i * 4 + 2] / 32767f, d = Q[i * 4 + 3] / 32767f, l = 1f / Mathf.Sqrt(a * a + b * b + c * c + d * d); _x[i] = Matrix4x4.TRS(y, new Quaternion(a * l, b * l, c * l, d * l), new Vector3(S[i * 3], S[i * 3 + 1], S[i * 3 + 2]));
                _s[i] = Mathf.Max(S[i * 3], Mathf.Max(S[i * 3 + 1], S[i * 3 + 2])); _renk[i] = renk ? new Vector4(C[i * 4], C[i * 4 + 1], C[i * 4 + 2], C[i * 4 + 3]) : Vector4.one;
            }
            _hk = new Vector4[_h.Length / 2]; for (int h = 0; h < _hk.Length; h++) { int a = _h[h * 2], m = _h[h * 2 + 1]; Vector3 e = _yer[a], u = e; float s = 0; for (int i = a; i < a + m; i++) { e = Vector3.Min(e, _yer[i]); u = Vector3.Max(u, _yer[i]); s = Mathf.Max(s, _s[i]); } var o = (e + u) / 2; _hk[h] = new Vector4(o.x, o.y, o.z, (u - e).magnitude / 2); _hs.Add(s); }
        }
        readonly List<float> _hs = new List<float>();

        /// <summary>x, z: kamera (Unity). hava: yerden yükseklik. carpan: grafik kalitesinin ayrıntı payı × dürbün.</summary>
        /// <summary>Yerden yükseldikçe büyük yapıların görünme uzaklığı artar (cnk1915.js yenile hk): uçaktan ve paraşütle bakınca kale ve evler uzaktan görünür; o uzaklıkta hep en düşük ayrıntıyla çizilirler.</summary>
        internal static float GoktenKat(float hava, bool az) => 1 + (az ? 1.1f : 1.5f) * Mathf.Clamp01((hava - 60) / 240);

        internal void Planla(float x, float z, float hava, float gorus, float carpan, bool gizli)
        {
            if (_h == null) return; _degisti = true; float hk = GoktenKat(hava, QualitySettings.lodBias < .8f), hkEn = 1500 * Mathf.Min(hk, 1.4f);
            foreach (var g in _g)
            {
                foreach (var k in g.K) { k.N = 0; k.Kos.Clear(); } g.Uygun = !gizli && hava < (g.Kabuk ? Mathf.Min(g.Hava, KabukHava) : g.Hava) && hava >= g.HavaAlt; bool bos = g.Hi != int.MinValue && HucreAcik != null && !HucreAcik(g.Hi, g.Hj); if (!g.Uygun) continue; float hv = Mathf.Max(0, hava - g.HavaPay), en = g.Enuz * (g.Enuz < 2000 ? Mathf.Max(1, carpan) : 1); /* düşük grafik yalnız ayrıntıyı kısar, nesneyi silmez */ if (hk > 1 && g.Gokten) en = Mathf.Max(en, Mathf.Min(hkEn, g.WebEn * hk * Mathf.Max(1, carpan))); float gr = g.Tam ? en : gorus + 30 /* Tam: gemi gibi görüş uzaklığından bağımsız */, lim = Mathf.Min(gr, en);
                for (int h = g.H0; h < g.H0 + g.Hn; h++)
                {
                    var c = _hk[h]; float hs = _hs[h], pay = c.w + g.Yari + g.Hx + g.Hz, dx = c.x - x, dz = c.z - z, ym = Mathf.Sqrt(dx * dx + dz * dz) - pay, sl = g.Olc == 1 ? Mathf.Min(gr, en * Mathf.Max(.6f, hs)) : lim; if (ym > sl) continue;
                    int a = _h[h * 2], m = _h[h * 2 + 1]; foreach (var k in g.K) { k.Kos.Add(h); k.Kos.Add(k.N); }
                    for (int i = a; i < a + m; i++)
                    {
                        float px = Mathf.Abs(_yer[i].x - x), pz = Mathf.Abs(_yer[i].z - z), s = _s[i], u; if (g.Hx > 0) { px = Mathf.Max(0, px - g.Hx); pz = Mathf.Max(0, pz - g.Hz); u = Mathf.Sqrt(px * px + pz * pz); } else u = Mathf.Max(0, Mathf.Sqrt(px * px + pz * pz) - g.Yari);
                        if (u > (g.Olc == 1 ? Mathf.Min(gr, en * Mathf.Max(.6f, s)) : lim)) continue; float d = Mathf.Sqrt(u * u + hv * hv), q = g.Olc == 2 ? carpan * s : carpan;
                        foreach (var k in g.K) if ((bos || d >= k.D0 * q) && (d < k.D1 * q || k.D1 > 9e5f)) { if (k.N >= k.Sec.Length) Array.Resize(ref k.Sec, Mathf.Max(64, k.N * 2)); k.Sec[k.N++] = i; }
                    }
                    foreach (var k in g.K) { int j = k.Kos.Count - 1; if (k.Kos[j] == k.N) k.Kos.RemoveRange(j - 1, 2); else k.Kos.Add(k.N); }
                }
            }
        }

        internal void Ciz(KameraSuzgeci f, bool kamera)
        {
            if (!Hazir) return; bool yeni = _degisti || kamera; _degisti = false;
            foreach (var g in _g) if (g.Uygun) foreach (var k in g.K)
                    {
                        if (k.N == 0) { if (yeni) { if (k.L != null) k.L.Sifirla(); if (k.U != null) k.U.Sifirla(); } continue; } if (k.L == null || k.L.EnCok < k.N) { k.L = new OrnekListesi(null, null, Mathf.Min(g.N, Mathf.Max(32, k.N * 3 / 2))); k.U = null; yeni = true; }
                        if (yeni || g.Don != null)
                        {
                            // L: gölgesi görünen kopyalar (gölge haritasına da çizilir). U: gölgesi görünen hiçbir yere düşmeyenler; yalnız ekrana çizilir.
                            k.L.Sifirla(); if (k.U != null) k.U.Sifirla(); float pay = k.Golge ? GolgePay : 0; for (int c = 0; c < k.Kos.Count; c += Kos3) { int h = k.Kos[c]; var o = _hk[h]; float hr = o.w + g.R * _hs[h]; int s = f.Kure(o.x, o.y, o.z, hr + pay); if (s == 0) continue; for (int j = k.Kos[c + 1]; j < k.Kos[c + 2]; j++) { int i = k.Sec[j]; var y = _yer[i]; float yr = g.R * _s[i]; if (s == 1 && f.Kure(y.x, y.y, y.z, yr + pay) == 0) continue; var hedef = k.L;
                                    if (k.Golge && !f.GolgeDuser(y.x, y.y, y.z, yr)) { if (k.YalnizGolge || f.Kure(y.x, y.y, y.z, yr) == 0) continue; if (k.U == null) k.U = new OrnekListesi(null, null, k.L.EnCok); hedef = k.U; }
                                    hedef.Ekle(g.Don == null ? _x[i] : _x[i] * Matrix4x4.TRS(new Vector3(0, g.Don[0], g.Don[1]), Quaternion.Euler(0, 0, -(Time.time * g.Don[2] + -_yer[i].x % 7f) * Mathf.Rad2Deg), Vector3.one), _renk[i]); } }
                        }
                        for (int j = 0; j < k.Ag.Length; j++) k.L.Ciz(f.Sinir, _katman, k.Ag[j], k.M[j], k.YalnizGolge ? ShadowCastingMode.ShadowsOnly : k.Golge ? ShadowCastingMode.On : ShadowCastingMode.Off, !k.YalnizGolge);
                        if (k.U != null && k.U.Sayi > 0) for (int j = 0; j < k.Ag.Length; j++) k.U.Ciz(f.Sinir, _katman, k.Ag[j], k.M[j], ShadowCastingMode.Off, true);
                    }
        }
        internal void Bosalt() { _bitti = true; if (_aglar != null) foreach (var a in _aglar) if (a != null) UnityEngine.Object.Destroy(a); _g.Clear(); _aglar = null; }
        /// <summary>Çizilen kopya sayısı (denetim ve ölçüm).</summary>
        internal int Cizilen { get { int n = 0; foreach (var g in _g) if (g.Uygun) foreach (var k in g.K) { if (k.L != null) n += k.L.Sayi; if (k.U != null) n += k.U.Sayi; } return n; } }
    }
}
