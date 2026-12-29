using System;
using System.Threading.Tasks;
using SonCephe.Web.Arac;
using SonCephe.Web.Hareket;
using SonCephe.Web.Performans;
using SonCephe.Web.Ses;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace SonCephe.Web.Surus
{
    /// <summary>Atlastaki gözler (Efekt/surus_atlas): 0–7 turbo biçimleri, sonrası duman, alev, tank tozu, bulut.</summary>
    public static class SurusGoz { public const int Duman = 8, Alev = 9, Toz = 10, Bulut = 11; }

    /// <summary>
    /// Araç, uçak ve ağır silah kolunun bütün duman, toz, egzoz, alev ve kıvılcımı: tek ağ, tek malzeme, tek çizim (game.js sprite, tank52.js toz, turboiz.js tanecik).
    /// Parça sayısı sabittir; yer dolunca en eskisi yenisine yer açar. Yere yapışan izler ve patlama ışığı da buradadır.
    /// </summary>
    [DefaultExecutionOrder(60)]
    public sealed class SurusEfekt : MonoBehaviour
    {
        const int N = 420; enum Tur : byte { Yok, Duman, Toz, Turbo }
        struct Parca { public Tur tur; public byte goz; public Vector3 p, h; public float t, omur, boy, buy, vy, op, ekle, a, w, golge; public Color c; }
        struct Kose { public Vector3 p; public Color c; public Vector4 k, e; }
        static readonly VertexAttributeDescriptor[] s_Bicim = { new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4) };
        static readonly Vector2[] s_K = { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1) };
        static SurusEfekt s_O; static bool s_Kapaniyor;

        readonly Parca[] _p = new Parca[N]; int _i, _canli; readonly Kose[] _k = new Kose[N * 4]; readonly float[] _uz = new float[N]; readonly int[] _sira = new int[N]; Mesh _ag; MeshRenderer _ciz; Light _isik; float _isikT;
        public readonly YerIzleri izler = new YerIzleri(); public readonly TurboIzleri turbo = new TurboIzleri();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Baslat() { s_O = null; s_Kapaniyor = false; Application.quitting += () => s_Kapaniyor = true; }
        /// <summary>Oynatma dışında ya da kapanırken null döner.</summary>
        public static SurusEfekt Al() { if (s_O == null && Application.isPlaying && !s_Kapaniyor) { var g = new GameObject("SurusEfekt"); DontDestroyOnLoad(g); s_O = g.AddComponent<SurusEfekt>(); } return s_O; }
        /// <summary>Zayıf cihaz düzeyi: parça sayısı ve ömrü azalır (game.js gfxDuzey).</summary>
        public static bool Az => QualitySettings.GetQualityLevel() < 1;
        public static Vector3 KameraYeri { get { var k = KareYonetici.Kamera; return k != null ? k.transform.position : Vector3.zero; } }
        public static Color Hex(uint h) => new Color((h >> 16 & 255) / 255f, (h >> 8 & 255) / 255f, (h & 255) / 255f).linear;

        void Awake()
        {
            s_O = this; _ag = new Mesh { name = "SurusParca", bounds = new Bounds(Vector3.zero, Vector3.one * 1e5f) }; _ag.MarkDynamic(); _ag.SetVertexBufferParams(N * 4, s_Bicim); var I = new ushort[N * 6];
            for (int i = 0; i < N; i++) { int q = i * 4, j = i * 6; I[j] = (ushort)q; I[j + 1] = (ushort)(q + 2); I[j + 2] = (ushort)(q + 1); I[j + 3] = (ushort)q; I[j + 4] = (ushort)(q + 3); I[j + 5] = (ushort)(q + 2); }
            _ag.SetIndexBufferParams(N * 6, IndexFormat.UInt16); _ag.SetIndexBufferData(I, 0, 0, N * 6, (MeshUpdateFlags)15); _ag.subMeshCount = 1;
            gameObject.AddComponent<MeshFilter>().sharedMesh = _ag; _ciz = gameObject.AddComponent<MeshRenderer>(); _ciz.shadowCastingMode = ShadowCastingMode.Off; _ciz.receiveShadows = false; _ciz.lightProbeUsage = LightProbeUsage.Off; _ciz.reflectionProbeUsage = ReflectionProbeUsage.Off; _ciz.enabled = false;
            var g = new GameObject("PatlamaIsigi"); g.transform.SetParent(transform, false); _isik = g.AddComponent<Light>(); _isik.type = LightType.Point; _isik.shadows = LightShadows.None; _isik.color = new Color(1f, .667f, .333f); _isik.range = 40f; _isik.enabled = false;
            izler.Kur(transform); turbo.Kur(this); _ = Yukle();
        }
        async Task Yukle() { var m = await Icerik.Al<Material>("Malzeme/Surus_Parca"); if (this != null) _ciz.sharedMaterial = m; }
        void OnDestroy() { if (_ag != null) Destroy(_ag); izler.Sil(); turbo.Sil(); if (ReferenceEquals(s_O, this)) s_O = null; }

        // ---- parça ekleme
        ref Parca Yer() { for (int i = 0; i < 24; i++) { int q = (_i + i) % N; if (_p[q].tur == Tur.Yok) { _i = (q + 1) % N; return ref _p[q]; } } int s = _i; _i = (_i + 1) % N; return ref _p[s]; }
        /// <summary>game.js sprite: boy (m, tam en), sn, saniyede büyüme oranı, yükselme (m/sn), saydamlık, ekle: ışık gibi eklenir.</summary>
        public void Duman(int goz, Vector3 p, float boy, float omur, Color renk, float buyume = 0f, float yuksel = 0f, float saydam = 1f, bool ekle = false)
        {
            if (Az && omur > .3f && (p - KameraYeri).sqrMagnitude > 6400f) omur *= .6f; ref var q = ref Yer(); q.tur = Tur.Duman; q.goz = (byte)goz; q.p = p; q.t = q.omur = omur; q.boy = boy * .5f; q.buy = buyume; q.vy = yuksel; q.op = saydam; q.ekle = ekle ? 1f : 0f; q.c = renk; q.a = 0f; q.golge = 0f;
        }
        /// <summary>tank52.js tozAt: hız, ilk yarıçap, büyüme, ömür, saydamlık.</summary>
        public void Toz(Vector3 p, Vector3 h, float r, float buyume, float omur, float saydam, Color renk) { ref var q = ref Yer(); q.tur = Tur.Toz; q.goz = SurusGoz.Toz; q.p = p; q.h = h; q.boy = r; q.buy = buyume; q.omur = omur; q.t = 0f; q.op = saydam; q.ekle = 0f; q.c = renk; q.a = Random.value * 7f; q.w = Random.Range(-.5f, .5f); q.golge = 1f; }
        internal void Kivilcim(int bicim, Vector3 p, Vector3 h, float omur, float boy, float aci, float don, Color renk) { ref var q = ref Yer(); q.tur = Tur.Turbo; q.goz = (byte)bicim; q.p = p; q.h = h; q.t = q.omur = omur; q.boy = boy * .5f; q.a = aci; q.w = don; q.c = renk; q.ekle = .2f; q.golge = 0f; }

        static readonly Color CIz = Hex(0xb9b2a6), CDuman = Hex(0x2c2a28), CDuman2 = Hex(0x2a2623), CPatlama = Hex(0x4a4540), CToprak = Hex(0xb0a898), CA1 = Hex(0xff7a28), CA2 = Hex(0xffa642), CK1 = Hex(0x2a2622), CK2 = Hex(0x4b443c);
        /// <summary>Merminin ve bombanın arkasındaki ince iz.</summary>
        public void Iz(Vector3 p, float boy, float omur) => Duman(SurusGoz.Duman, p, boy, omur, CIz, .9f, .2f, .55f);
        /// <summary>Hasarlı aracın kara dumanı (r = 0,9).</summary>
        public void KaraDuman(Vector3 p) => Duman(SurusGoz.Duman, p, .9f, 1.5f, CDuman, 1.1f, 1.5f);
        public void AtesDumani(Vector3 p, float boy, float omur) => Duman(SurusGoz.Duman, p, boy, omur, CIz, .9f, .2f, .55f);
        public void EnkazDumani(Vector3 p, float r) => Duman(SurusGoz.Duman, p, r, 1.8f, CDuman2, .5f);
        /// <summary>Merminin çarptığı yer (game.js impact, toprak ve metal).</summary>
        public void Carpma(Vector3 p, bool metal)
        {
            for (int i = 0; i < 2; i++) Duman(SurusGoz.Duman, p + new Vector3(Random.Range(-.1f, .1f), Random.Range(0f, .2f), Random.Range(-.1f, .1f)), .7f, .5f, CToprak, 1.5f, .3f); SesCalar.Cal(metal ? "carpma_metal" : "carpma_toprak", p, .5f, Random.Range(.9f, 1.15f), 50f); if (metal && Random.value < .22f) SesCalar.Cal("sekme", p, .35f, Random.Range(.9f, 1.15f), 40f);
        }
        /// <summary>Namlu alevi (araç makinelisi ve top): kısa parlak top ve doğrultuda uzayan kıvılcım.</summary>
        public void NamluAlevi(Vector3 p, Vector3 d, float boy) { Duman(SurusGoz.Alev, p + d * (.12f * boy), .55f * boy, .06f, Color.white, 0f, 0f, 1f, true); Duman(SurusGoz.Alev, p + d * (.38f * boy), .34f * boy, .05f, CA2, 0f, 0f, 1f, true); Isik(p, 6f, 14f, .05f); }
        public void Isik(Vector3 p, float guc, float menzil, float sn) { _isik.transform.position = p; _isik.intensity = guc / Mathf.PI; _isik.range = menzil; _isikT = sn; _isik.enabled = true; } // web kandela, URP'de π'ye bölünür
        /// <summary>game.js explosion'ın görüntüsü ve sesi; hasar sunucudan gelir. sikDuman: Çanakkale'de duman göğü kaplamasın.</summary>
        public void Patlama(Vector3 p, int duman = 10, bool sikDuman = false, float ses = 1.3f)
        {
            if (ses > 0f) SesCalar.Cal("patlama", p, ses, Random.Range(.9f, 1.05f), 400f); Duman(SurusGoz.Alev, p + Vector3.up, 9f, .35f, Color.white, 6f, 0f, 1f, true);
            for (int i = 0; i < duman; i++) Duman(SurusGoz.Duman, p + new Vector3(Random.Range(-2f, 2f), Random.Range(.5f, 2.5f), Random.Range(-2f, 2f)), Random.Range(3f, 5f), Random.Range(1.5f, 3f), CPatlama, sikDuman ? .6f : 2f, 1.2f);
            Isik(p + Vector3.up * 2f, 40f, 40f, .25f); var o = HareketYonetici.Oyuncu; if (o != null && o.kamera != null) o.kamera.Patlama(p);
        }
        /// <summary>game.js bombaPatla: uzaktan da seçilen ateş topu, kara duman ve savrulan toprak.</summary>
        public void BombaPatlama(Vector3 p)
        {
            float k = Mathf.Clamp(Vector3.Distance(KameraYeri, p) / 90f, 1f, 3f); bool az = Az; int n = az ? 3 : 5; Patlama(p, az ? 1 : 3); Duman(SurusGoz.Alev, p + Vector3.up * 3f, 15f * k, .32f, Color.white, 3f, 0f, 1f, true);
            for (int i = 0; i < n; i++) Duman(SurusGoz.Alev, p + new Vector3(Random.Range(-4f, 4f), Random.Range(1f, 6f), Random.Range(-4f, 4f)) * (k * .8f), Random.Range(6f, 9f) * k, Random.Range(.5f, 1.05f), (i & 1) == 1 ? CA1 : CA2, 1.1f, 4f, 1f, true);
            for (int i = 0; i < n + 1; i++) Duman(SurusGoz.Duman, p + new Vector3(Random.Range(-3f, 3f), 2f + i * 2.6f, Random.Range(-3f, 3f)) * k, Random.Range(8f, 11f) * k, Random.Range(3.2f, 5f), i < 2 ? CK1 : CK2, .28f, 2.6f); if (Toprak != null) { Toprak(p); Toprak(p + new Vector3(-2.6f, 0f, -1.8f)); Toprak(p + new Vector3(2.2f, 0f, 2.4f)); }
        }
        /// <summary>Yerden fışkıran toprak (hucum52.js): HavaHucumuGorunum bağlar.</summary>
        public static Action<Vector3> Toprak;
        public void Temizle() { for (int i = 0; i < N; i++) _p[i].tur = Tur.Yok; izler.Temizle(); turbo.Temizle(); _ciz.enabled = false; _isik.enabled = false; }

        // ---- kare
        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, .1f); if (dt <= 0f) return; if (_isikT > 0f && (_isikT -= dt) <= 0f) _isik.enabled = false; turbo.Kare(dt); izler.Kare(); Vector3 g = KameraYeri; int n = 0; float s15 = Mathf.Exp(-dt * 1.5f), s07 = Mathf.Exp(-dt * .7f), s05 = Mathf.Exp(-dt * .5f);
            for (int i = 0; i < N; i++)
            {
                ref var q = ref _p[i]; if (q.tur == Tur.Yok) continue;
                if (q.tur == Tur.Duman) { q.t -= dt; if (q.t <= 0f) { q.tur = Tur.Yok; continue; } q.boy *= 1f + q.buy * dt; q.p.y += q.vy * dt; }
                else if (q.tur == Tur.Toz) { q.t += dt; if (q.t >= q.omur) { q.tur = Tur.Yok; continue; } q.h.x *= s15; q.h.z *= s15; q.h.y *= s07; q.p += q.h * dt; q.a += q.w * dt; }
                else { q.t -= dt; if (q.t <= 0f) { q.tur = Tur.Yok; continue; } q.h *= s05; q.p += q.h * dt; q.a += q.w * dt; }
                _uz[n] = -(q.p - g).sqrMagnitude; _sira[n++] = i;
            }
            _canli = n; if (n == 0 || _ciz.sharedMaterial == null) { _ciz.enabled = false; return; } Array.Sort(_uz, _sira, 0, n);
            for (int j = 0; j < n; j++)
            {
                ref var q = ref _p[_sira[j]]; float r, o; Color c = q.c; if (q.tur == Tur.Duman) { r = q.boy; o = Mathf.Clamp01(q.t / q.omur) * q.op; } else if (q.tur == Tur.Toz) { float k = q.t / q.omur; r = q.boy + q.buy * Mathf.Sqrt(k); o = q.op * Mathf.Min(1f, k * 7f) * (1f - k) * (1f - k * .3f); } else { float k = q.t / q.omur; r = q.boy * (q.goz == 0 ? 1.7f - k * .9f : .45f + .75f * k); o = Mathf.Min(1f, k * 2.2f) * (q.goz == 0 ? .55f : 1f); }
                c.a = o; var e = new Vector4(q.goz, q.ekle, q.tur == Tur.Turbo || q.ekle >= 1f ? 0f : 1f, q.golge); float kar = q.golge > 0f ? .86f : 1f; c.r *= kar; c.g *= kar; c.b *= kar; e.w = q.golge * .28f / .86f;
                for (int m = 0; m < 4; m++) { ref var v = ref _k[j * 4 + m]; v.p = q.p; v.c = c; v.k = new Vector4(s_K[m].x, s_K[m].y, r, q.a); v.e = e; }
            }
            _ag.SetVertexBufferData(_k, 0, 0, n * 4, 0, (MeshUpdateFlags)15); _ag.SetSubMesh(0, new SubMeshDescriptor(0, n * 6), (MeshUpdateFlags)15); _ciz.enabled = true;
        }
        public int Canli => _canli;
    }
}
