using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace SonCephe.Web.Harita
{
    /// <summary>
    /// Haritanın kapıları (kapi50.js): Karayel Adası'nın evleri, Kum Kale'nin geçitleri. Yalnız çevredeki kapılar instancing ile çizilir; çarpışma kutuları HaritaCarpisma'dadır (oyuncu, mermi, kamera ve görüş aynı kutuyu okur).
    /// Ağ: Iste → sunucuya {k:'kapi', i, d}; sunucudan gelen {k:'kp', L} → AgDurum.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HaritaKapilari : MonoBehaviour
    {
        const float Izgara = 32f, Uzan = 1.9f, OtoEt = 1.55f, UzakTur = 26f, KasaUz = 34f, DisUz = 150f, IcUz = 55f; const int EnCok = 420;
        sealed class Kapi { public KapiVeri V; public int d, sd, yer = -1; public OrnekListesi liste; public bool doner; public float o, o0, o1, t; public HaritaCarpisma.EkKutu[] B; public Vector4 renk, kasa; }
        /// <summary>Kapı dönmeye başladı: numara, yeni durum, konum, metal mi (ses için).</summary>
        public event Action<int, int, Vector3, bool> Dondu;
        /// <summary>Oyuncunun isteği: numara, durum. Çok oyunculuda ağ kolu sunucuya yollar.</summary>
        public event Action<int, int> Istendi;
        /// <summary>true: kendi isteğimiz sunucu yanıtlayana kadar geçicidir (1,8 sn içinde gelmezse geri döner).</summary>
        public bool Cevrimici;

        Kapi[] _k = Array.Empty<Kapi>(); readonly Dictionary<long, List<Kapi>> _iz = new Dictionary<long, List<Kapi>>(); readonly List<Kapi> _donen = new List<Kapi>(), _cizili = new List<Kapi>(); readonly Dictionary<int, float> _bekleyen = new Dictionary<int, float>(); readonly List<int> _sil = new List<int>();
        HaritaDunyasi _d; OrnekListesi[] _l; Vector3 _son = new Vector3(1e9f, 0, 0); Quaternion _sonYon; bool _kirli, _kitVar; Camera _kam;
        public int Sayi => _k.Length;
        public int Durum(int i) => _k[i].d;
        public string Ozet { get; private set; } = "";

        internal async Task Kur(HaritaDunyasi d)
        {
            _d = d; var L = d.Veri.L("kapi"); if (L.Count == 0) { enabled = false; return; } var V = KapiVeri.Oku(L); Ozet = KapiVeri.Ozet(V); _k = new Kapi[V.Length];
            for (int i = 0; i < V.Length; i++)
            {
                var v = V[i]; var k = _k[i] = new Kapi { V = v, d = v.Ilk, sd = v.Ilk, B = new HaritaCarpisma.EkKutu[v.KanatSayisi], renk = Renk(v, false), kasa = Renk(v, true) };
                if (v.Ilk != 3) for (int j = 0; j < k.B.Length; j++) { double r = v.W + .2; var b = k.B[j] = new HaritaCarpisma.EkKutu { X0 = v.X - r, X1 = v.X + r, Z0 = v.Z - r, Z1 = v.Z + r, Y0 = v.Yb, H = v.Y + v.H, Mat = (byte)Mathf.Max(0, Array.IndexOf(d.Carpisma.MalzemeAdlari, v.Ce == 2 ? "metal" : "tahta")), Sahip = v }; d.Carpisma.EkleKutu(b); } // ızgaraya kanadın gidebileceği bütün yerle girer
                KutuYaz(k, k.d); long h = Hucre(v.X, v.Z); if (!_iz.TryGetValue(h, out var q)) _iz[h] = q = new List<Kapi>(); q.Add(k);
            }
            const string adres = "Veri/harita_kapi"; var t = await Icerik.Al<TextAsset>(adres); if (t == null) return; var kit = new AgPaketi(new HaritaPaketi(t.bytes)); Icerik.Birak<TextAsset>(adres); if (this == null) return;
            Material yakin = d.Malzemeler != null ? d.Malzemeler.Al("kapi") : null, uzak = d.Malzemeler != null ? d.Malzemeler.Al("kapi_uzak") : null; if (yakin == null || uzak == null) return;
            _l = new OrnekListesi[5]; for (int i = 0; i < 5; i++) { _ag[i] = kit.Al(Kalip[i]); if (_ag[i] == null) { Debug.LogError("[SonCephe] kapı kalıbı eksik: " + Kalip[i]); return; } _l[i] = new OrnekListesi(_ag[i], i == 4 ? uzak : yakin, EnCok); } _kitVar = true; _kirli = true;
        }
        static readonly string[] Kalip = { "kapi_tablali", "kapi_kalas", "kapi_metal", "kapi_kasa", "kapi_uzak" };
        readonly Mesh[] _ag = new Mesh[5]; void OnDestroy() { foreach (var m in _ag) if (m != null) Destroy(m); }

        static long Hucre(double x, double z) => ((long)Math.Floor(x / Izgara) + 4096) * 8192 + (long)Math.Floor(z / Izgara) + 4096;
        void KutuYaz(Kapi k, int durum) { for (int j = 0; j < k.B.Length; j++) { var b = k.B[j]; if (b == null) continue; b.Acik = k.V.Kutu(durum, j, out var x0, out var x1, out var z0, out var z1, out var y0, out var y1); if (b.Acik) { b.X0 = x0; b.X1 = x1; b.Z0 = z0; b.Z1 = z1; b.Y0 = y0; b.H = y1; } } if (_d.Havuz != null) _d.Havuz.Kirlet(); }
        static float Aci(int d) => d == 1 ? 1f : d == 2 ? -1f : 0f;
        static float Aci(Kapi k) => k.doner ? k.o : k.d == 4 ? Aci(k.V.Yon) * .92f : Aci(k.d);

        // ------------------------------------------------------------ renk (kapi50.js RENK)
        static readonly int[] RAhsap = { 0x8a5f3b, 0xa67a4d, 0x6d4a30, 0x54705c, 0x4c667f, 0x7f423c, 0xc9bfae, 0x59412f, 0x83857f, 0x93714c }, RIc = { 0xa98358, 0xcdc3b2, 0x8b633f, 0xd8d0c1, 0x97795a, 0xb59367 }, RKalas = { 0x8d7a63, 0x75624d, 0x9b8a74, 0x6b5c4c }, RMetal = { 0x5f6f77, 0x6f6454, 0x4a5a5e, 0x81473b, 0x8d938f, 0x46523f, 0x3e566d }, RKor = { 0xa9bdb6, 0xcfcbbb, 0x9eb0b8 };
        static Vector4 Renk(KapiVeri k, bool kasa) { int[] L = kasa ? RIc : k.Ce == 2 ? k.Ic ? RKor : RMetal : k.Ce == 1 ? RKalas : k.Ic ? RIc : RAhsap; double v = kasa ? k.Renk * 7.3 % 1 : k.Renk, c = kasa ? k.Tur == "koridor" ? .8 : .86 : .9 + .2 * (k.Renk * 91.7 % 1); int h = L[Math.Min(L.Length - 1, (int)(v * L.Length))]; return new Vector4((float)(IsikHesap.Dogrusal((h >> 16 & 255) / 255.0) * c), (float)(IsikHesap.Dogrusal((h >> 8 & 255) / 255.0) * c), (float)(IsikHesap.Dogrusal((h & 255) / 255.0) * c), k.Ce); }

        // ------------------------------------------------------------ çizim
        // web dizeyi (x ters) → Unity: M' = S M S, S = diag(-1,1,1); kalıbın kendi ağı da aktarımda x'te aynalanmıştır
        static Matrix4x4 Kanat(Kapi k, int j, float o)
        {
            var v = k.V; v.Kanat(j, out var hx, out var hz, out var dx, out var dz, out var L); double nx = v.Eks != 0 ? 1 : 0, nz = v.Eks != 0 ? 0 : 1, u = o * Math.PI / 2, c = Math.Cos(u), n = Math.Sin(u), X = dx * c + nx * n, Z = dz * c + nz * n, h = v.H, eg = k.d == 4 ? .075 : 0, kn = KapiVeri.Kalin;
            var m = new Matrix4x4(); m.m00 = (float)(X * L); m.m10 = (float)(eg * L); m.m20 = (float)(-Z * L); m.m01 = (float)(-X * eg * h); m.m11 = (float)h; m.m21 = (float)(Z * eg * h); m.m02 = (float)Z; m.m12 = 0; m.m22 = (float)X; m.m03 = (float)-(hx + dx * kn / 2 - X * kn / 2); m.m13 = (float)(v.Y + eg * L * .5); m.m23 = (float)(hz + dz * kn / 2 - Z * kn / 2); m.m33 = 1; return m;
        }
        static Matrix4x4 Kasa(KapiVeri k) { double X = k.Eks != 0 ? 0 : 1, Z = k.Eks != 0 ? 1 : 0; var m = new Matrix4x4(); m.m00 = (float)(X * k.Wb); m.m20 = (float)(-Z * k.Wb); m.m11 = (float)k.Hb; m.m02 = (float)Z; m.m22 = (float)X; m.m03 = (float)-(k.X - X * k.Wb / 2); m.m13 = (float)k.Yb; m.m23 = (float)(k.Z - Z * k.Wb / 2); m.m33 = 1; return m; }

        void Liste(Vector3 p)
        {
            _son = p; _kirli = false; for (int i = 0; i < _cizili.Count; i++) _cizili[i].yer = -1; _cizili.Clear(); for (int i = 0; i < 5; i++) _l[i].Sifirla(); if (p.y > 420f) return; double x = -p.x, z = p.z; int R = Mathf.CeilToInt(DisUz / Izgara);
            // yakından uzağa halka halka: liste dolarsa en uzaktakiler dışarıda kalır
            int hx = (int)Math.Floor(x / Izgara), hz = (int)Math.Floor(z / Izgara);
            for (int r = 0; r <= R; r++) for (int b = -r; b <= r; b++) for (int a = -r; a <= r; a++)
            {
                if (Math.Max(Math.Abs(a), Math.Abs(b)) != r || !_iz.TryGetValue(((long)hx + a + 4096) * 8192 + hz + b + 4096, out var L)) continue;
                for (int i = 0; i < L.Count; i++)
                {
                    var k = L[i]; var v = k.V; double u = Math.Sqrt((v.X - x) * (v.X - x) + (v.Z - z) * (v.Z - z)); if (u > (v.Ic ? IcUz : DisUz)) continue;
                    if (k.d != 3) { bool uz = u > UzakTur && !k.doner; k.liste = _l[uz ? 4 : v.Ce]; float o = Aci(k); for (int j = 0; j < v.KanatSayisi; j++) { int y = k.liste.Ekle(Kanat(k, j, o), uz ? k.renk : new Vector4(k.renk.x, k.renk.y, k.renk.z, 1)); if (j == 0) k.yer = y; } _cizili.Add(k); }
                    if (v.Ic && u < KasaUz) _l[3].Ekle(Kasa(v), k.kasa);
                }
            }
        }

        void LateUpdate()
        {
            if (!_kitVar) return; if (_kam == null) _kam = Camera.main; if (_kam == null) return; var p = _kam.transform.position; float dt = Time.deltaTime;
            for (int i = _donen.Count - 1; i >= 0; i--)
            {
                var k = _donen[i]; k.t += dt / (float)KapiVeri.Sure; float t = Mathf.Min(1f, k.t); k.o = k.o0 + (k.o1 - k.o0) * (1f - Mathf.Pow(1f - t, 2.4f));
                if (k.yer >= 0) for (int j = 0; j < k.V.KanatSayisi; j++) k.liste.Yaz(k.yer + j, Kanat(k, j, k.o)); if (t >= 1f) { k.doner = false; _donen.RemoveAt(i); KutuYaz(k, k.d); }
            }
            if (_bekleyen.Count > 0) { _sil.Clear(); foreach (var kv in _bekleyen) if (Time.unscaledTime - kv.Value > 1.8f) _sil.Add(kv.Key); foreach (int i in _sil) { _bekleyen.Remove(i); var k = _k[i]; if (k.d != k.sd) Degis(k, k.sd); } }
            if (_kirli || (p - _son).sqrMagnitude > 25f) Liste(p); var b = new Bounds(p, Vector3.one * 2f * DisUz); for (int i = 0; i < 5; i++) _l[i].Ciz(b, gameObject.layer);
        }

        // ------------------------------------------------------------ davranış
        void Degis(Kapi k, int d)
        {
            if (k.d == 3) return; var yer = WebKoordinat.Nokta((float)k.V.X, (float)k.V.Y + 1f, (float)k.V.Z);
            if (d == 3) { k.d = k.sd = 3; k.doner = false; _donen.Remove(k); _bekleyen.Remove(k.V.No); _kirli = true; KutuYaz(k, 3); Dondu?.Invoke(k.V.No, 3, yer, k.V.Ce == 2); return; }
            if (k.d == d && !k.doner) return; float o = Aci(k); k.d = d; k.o0 = k.o = o; k.o1 = Aci(d); k.t = 0; k.doner = true; KutuYaz(k, -1); if (!_donen.Contains(k)) _donen.Add(k); if (k.liste != null && _l != null && k.liste == _l[4]) _kirli = true; Dondu?.Invoke(k.V.No, d, yer, k.V.Ce == 2);
        }

        /// <summary>Sunucudan gelen durum ({k:'kp', L:[[kapı, durum, açan]]}).</summary>
        public void AgDurum(int kapi, int durum) { if ((uint)kapi >= (uint)_k.Length || durum < 0 || durum > 3) return; var k = _k[kapi]; if (k.V.Ilk > 2) return; k.sd = durum; _bekleyen.Remove(kapi); if (k.d != durum) Degis(k, durum); }
        /// <summary>Maç başı ya da yeniden bağlanınca bütün durumlar: [kapı, durum, kapı, durum…]; listede olmayan ilk hâline döner.</summary>
        public void HepsiniYaz(IReadOnlyList<int> cift)
        {
            foreach (var k in _k) { if (k.V.Ilk > 2) continue; k.sd = k.V.Ilk; } if (cift != null) for (int i = 0; i + 1 < cift.Count; i += 2) if ((uint)cift[i] < (uint)_k.Length && _k[cift[i]].V.Ilk <= 2) _k[cift[i]].sd = cift[i + 1];
            foreach (var k in _k) if (k.V.Ilk <= 2 && (k.d != k.sd || k.doner)) { k.doner = false; k.d = k.sd; KutuYaz(k, k.d); } _donen.Clear(); _bekleyen.Clear(); _kirli = true;
        }
        /// <summary>Oyuncu kapıyı açar/kapatır; kapının ağzı doluysa false (yalnız kapatırken). durum: 0 kapat, 1/2 aç.</summary>
        public bool Iste(int kapi, int durum, IReadOnlyList<Vector3> kisiler)
        {
            var k = _k[kapi]; if (k.d == 3 || k.V.Ilk > 2) return false; if (durum == 0 && kisiler != null) for (int i = 0; i < kisiler.Count; i++) if (k.V.Arada(-kisiler[i].x, kisiler[i].y, kisiler[i].z)) return false;
            Degis(k, durum); if (Cevrimici) _bekleyen[kapi] = Time.unscaledTime; else k.sd = durum; Istendi?.Invoke(kapi, durum); return true;
        }
        /// <summary>Oyuncunun kullanabileceği kapı; yoksa -1. ileri: bakış yönü (yatay).</summary>
        public int Sec(Vector3 p, Vector3 ileri)
        {
            double x = -p.x, z = p.z, fx = -ileri.x, fz = ileri.z, fl = Math.Sqrt(fx * fx + fz * fz); if (fl > 1e-6) { fx /= fl; fz /= fl; } int en = -1; double enS = 1e9;
            foreach (var k in Yakin(x, z)) { var v = k.V; if (k.d == 3 || v.Ilk > 2 || Math.Abs(v.Yb - p.y) > 1.5) continue; double dx = v.X - x, dz = v.Z - z, d = Math.Sqrt(dx * dx + dz * dz), q = d; if (k.d != 0 && !k.doner) foreach (var b in k.B) if (b != null) { double ux = (b.X0 + b.X1) / 2 - x, uz = (b.Z0 + b.Z1) / 2 - z; q = Math.Min(q, Math.Sqrt(ux * ux + uz * uz)); } if (q > Uzan + (v.Iki ? .5 : 0)) continue; double bak = (dx * fx + dz * fz) / (d > 0 ? d : 1); if (bak < .25 && d > .95) continue; double s = d + (1 - bak) * 1.1; if (s < enS) { enS = s; en = v.No; } }
            return en;
        }
        /// <summary>Koşarak kapalı kapıya gelen oyuncu için kendiliğinden açar (Ayarlar › otomatik kapı). hiz: yatay hız vektörü.</summary>
        public void OtoAc(Vector3 p, Vector3 hiz)
        {
            double h = Math.Sqrt(hiz.x * hiz.x + hiz.z * hiz.z); if (h <= 2.7) return; double X = -hiz.x / h, Z = hiz.z / h, x = -p.x, z = p.z;
            foreach (var k in Yakin(x, z)) { var v = k.V; if (k.d != 0 || k.doner || v.Ilk > 2) continue; double n = v.Eks != 0 ? v.X - x : v.Z - z, u = v.Eks != 0 ? v.Z - z : v.X - x, vn = v.Eks != 0 ? X : Z, vu = v.Eks != 0 ? Z : X; if (n * vn <= 0 || Math.Abs(vn) < .5 || Math.Abs(n) > OtoEt + h * .06) continue; if (Math.Abs(vu * n / vn - u) > v.W / 2 + .12 || Math.Abs(v.Yb - p.y) > 1.1) continue; Iste(v.No, v.AcYonu(x, z), null); }
        }
        /// <summary>Oyuncunun durduğu yere göre açma/kapama durumu (Sec'in verdiği kapı için).</summary>
        public int Karsit(int kapi, Vector3 p) => _k[kapi].d != 0 ? 0 : _k[kapi].V.AcYonu(-p.x, p.z);
        readonly List<Kapi> _yakin = new List<Kapi>();
        List<Kapi> Yakin(double x, double z) { _yakin.Clear(); for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) if (_iz.TryGetValue(Hucre(x + a * 7, z + b * 7), out var L)) foreach (var k in L) if (Math.Abs(k.V.X - x) < 7 && Math.Abs(k.V.Z - z) < 7 && !_yakin.Contains(k)) _yakin.Add(k); return _yakin; }
    }
}
