using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;
using SonCephe.Web.Silah;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Savas
{
    /// <summary>Ölenin ya da yardım uçağının bıraktığı sandık.</summary>
    public sealed class OlumSandigi
    {
        public string id = "", ad = "", desen = ""; public Vector3 yer; public float yon; public readonly List<YerdekiEsya> esya = new List<YerdekiEsya>();
        /// <summary>Yardım sandığının modeli YardimSandigi'ndadır; burada yalnız içindekiler durur.</summary>
        public bool bos, yardim;
        internal double t0, acT, acikT = -1; /* kapağı bu ana kadar açık durur */ internal float isik = 1f, uzak, olcum = 1e9f; internal Quaternion don = Quaternion.identity; internal bool istendi; internal GameObject uzakModel; internal KutuGorunum yakinModel;
    }

    /// <summary>
    /// Ölüm sandıkları (sandik.js): içindekiler, yeşil ya da desen renkli ışığı, yakında öldürenin sandığı, uzakta sade kutu. Açık pencerede uzanılan bütün sandıkların eşyaları birlikte görünür.
    /// </summary>
    public sealed class OlumSandiklari
    {
        const int ISIK = 16; const double ISIK_SN = 6.2; public const float AcUzak = 2.3f, PencereUzak = 3.4f;
        public readonly List<OlumSandigi> L = new List<OlumSandigi>(); readonly HashSet<string> _alinan = new HashSet<string>(); readonly Transform _kok; readonly List<OlumSandigi> _ac = new List<OlumSandigi>();
        EfektAgi _isik; Material _uzakM; Mesh _renkli, _sade; double _t; bool _kapandi, _isikli; MaterialPropertyBlock _mpb; Dictionary<string, object> _tur; float _bak; OlumSandigi _acik; int _imza;
        static readonly int Renk = Shader.PropertyToID("_BaseColor");
        /// <summary>Pencerede açık sandık; kapalıysa null.</summary>
        public OlumSandigi Acik => _acik;
        /// <summary>Açık penceredeki sandıklar: açılan başta.</summary>
        public IReadOnlyList<OlumSandigi> Penceredekiler => _ac;
        /// <summary>Pencerenin içeriği değişti (açıldı, kapandı, eşya eksildi).</summary>
        public event Action Degisti;
        public OlumSandiklari(Transform kok) { _kok = kok; }

        public async Task Hazirla()
        {
            if (_isik != null) return; await Task.WhenAll(KutuVeri.Yukle(), DesenVeri.Yukle()); var m = await EfektAgi.MalzemeAl("SandikIsigi"); var u = await EfektAgi.MalzemeAl("SandikUzak"); string v = await WebTablo.Metin("Veri/sandik_isik");
            if (_kapandi || _isik != null || m == null || u == null || v == null) return; _tur = WebTablo.Alt(WebTablo.Coz(v), "isik"); _uzakM = u; _isik = new EfektAgi("SandikIsigi", m, ISIK, IsikSablon(), _kok); _isik.Bosalt(); for (int i = 0; i < _isik.K.Length; i++) _isik.K[i].a = default;
            Kutu(out _renkli, out _sade); _mpb = new MaterialPropertyBlock();
        }

        // sandik.js isikGeo: iki dik huzme, yer halkası, 22 parıltı
        static EfektKosesi[] IsikSablon()
        {
            var o = new EfektKosesi[25 * 4]; double k = 7; double R() { k = k * 16807 % 2147483647; return k / 2147483647; }
            for (int i = 0; i < 25; i++)
            {
                var d = i < 2 ? default : i == 2 ? new Vector4(1f, 0f, 0f, 0f) : new Vector4(2f, (float)R(), (float)R(), (float)R());
                for (int j = 0; j < 4; j++)
                {
                    var q = EfektAgi.Dortgen[j]; float x = q.k.x, y = q.k.y;
                    o[i * 4 + j] = new EfektKosesi { uv = q.uv, d = d, k = i == 0 ? new Vector3(x * .8f, y * 9f + 4.9f, 0f) : i == 1 ? new Vector3(0f, y * 9f + 4.9f, x * .8f) : i == 2 ? new Vector3(x * 2.3f, .05f, y * 2.3f) : new Vector3(x, y, 0f) };
                }
            }
            return o;
        }
        // sandik.js geo: uzaktan görünen sade kutu
        static void Kutu(out Mesh renkli, out Mesh sade)
        {
            var V = new List<Vector3>(); var N = new List<Vector3>(); var C = new List<Color>(); var U = new List<int>();
            void K(float w, float h, float d, float x, float y, float z, int renk)
            {
                Color c = ((Color)new Color32((byte)(renk >> 16), (byte)(renk >> 8), (byte)renk, 255)).linear;
                for (int e = 0; e < 3; e++) for (int s = -1; s < 2; s += 2)
                    {
                        Vector3 n = default, a = default, b = default; n[e] = s; a[(e + 1) % 3] = 1f; b[(e + 2) % 3] = 1f; int o = V.Count; var y2 = new Vector3(w, h, d) * .5f;
                        for (int j = 0; j < 4; j++) { V.Add(new Vector3(x, y, z) + Vector3.Scale(n + a * ((j == 1 || j == 2) ? 1f : -1f) + b * (j > 1 ? 1f : -1f), y2)); N.Add(n); C.Add(c); }
                        if (s > 0) { U.Add(o); U.Add(o + 1); U.Add(o + 2); U.Add(o); U.Add(o + 2); U.Add(o + 3); } else { U.Add(o); U.Add(o + 2); U.Add(o + 1); U.Add(o); U.Add(o + 3); U.Add(o + 2); }
                    }
            }
            const int Y = 0x59653c, KY = 0x3a4228, M = 0x8b8f86, S = 0x24271f; K(.96f, .34f, .54f, 0f, .2f, 0f, Y); K(1f, .1f, .58f, 0f, .42f, 0f, KY);
            foreach (float x in new[] { -.36f, .36f }) { K(.07f, .37f, .57f, x, .2f, 0f, KY); K(.08f, .03f, .6f, x, .475f, 0f, S); }
            foreach (float x in new[] { -.2f, .2f }) K(.07f, .1f, .03f, x, .37f, .285f, M); foreach (float x in new[] { -.495f, .495f }) K(.03f, .035f, .22f, x, .27f, 0f, S);
            foreach (float x in new[] { -.4f, .4f }) foreach (float z in new[] { -.2f, .2f }) K(.1f, .04f, .08f, x, .02f, z, S); K(.3f, .012f, .16f, 0f, .474f, 0f, 0x9bd48a);
            renkli = AgKur("SandikUzak", V, N, C, U); for (int i = 0; i < C.Count; i++) C[i] = Color.white; sade = AgKur("SandikUzakDesen", V, N, C, U);
        }
        static Mesh AgKur(string ad, List<Vector3> v, List<Vector3> n, List<Color> c, List<int> u) { var m = new Mesh { name = ad, hideFlags = HideFlags.HideAndDontSave }; m.SetVertices(v); m.SetNormals(n); m.SetColors(c); m.SetTriangles(u, 0); m.RecalculateBounds(); m.UploadMeshData(true); return m; }

        /// <summary>
        /// Sandık koyar. yer: sandığın kendi yeri (sahibinin yeri için SahibindenYer). icerik sırası sunucudakiyle aynı kalmalıdır: tanınmayan tür (null) atlanır ama sırası sayılır. desen: "" askerî sandık, "-" yardım sandığı.
        /// </summary>
        public OlumSandigi Ekle(string id, Vector3 yer, string ad, IReadOnlyList<(string tur, int adet)> icerik, string desen, bool yardim = false)
        {
            for (int i = 0; i < L.Count; i++) if (L[i].id == id) return null;
            var s = new OlumSandigi { id = id, ad = ad, yer = yer, desen = desen ?? "", yardim = yardim, t0 = _t, yon = -Mathf.Repeat(-yer.x * 7.3f + yer.z * 3.1f, 6.28f) * Mathf.Rad2Deg };
            for (int i = 0; i < icerik.Count; i++) { var (tur, adet) = icerik[i]; string e = id + "_" + i; if (string.IsNullOrEmpty(tur) || _alinan.Contains(e)) continue; s.esya.Add(new YerdekiEsya { id = e, tur = SavasCantasi.YerelAd(tur), adet = adet, yer = yer, sandik = id }); }
            L.Add(s); if (yardim) { s.isik = 0f; } else { Oturt(s); UzakModel(s); } if (s.esya.Count == 0) Bosalt(s); return s;
        }
        /// <summary>Sahibinin öldüğü yere göre sandığın yeri: yanına, zemine (web/mac.js sandik: x+0,7 z+0,3).</summary>
        public static Vector3 SahibindenYer(Vector3 y)
        {
            // çatı, balkon ve duvar kenarında kutunun yarısı boşlukta kalmasın: dört köşesi de basan ilk yer
            var en = Vector3.zero; int enN = -1; for (int i = 0; i < Yan.Length; i++) { float x = y.x + Yan[i].x, z = y.z + Yan[i].y, h = SavasDunyasi.Aktif.Zemin(x, z, y.y); int n = Basan(x, z, h, .42f, .26f, out _); if (n == 4) return new Vector3(x, h, z); if (n > enN) { enN = n; en = new Vector3(x, h, z); } }
            return en;
        }
        static readonly Vector2[] Yan = { new Vector2(-.7f, .3f), new Vector2(0f, 0f), new Vector2(.7f, -.3f), new Vector2(.3f, .7f), new Vector2(-.3f, -.7f), new Vector2(-1.2f, 0f), new Vector2(1.2f, 0f), new Vector2(0f, 1.2f), new Vector2(0f, -1.2f) };
        /// <summary>Kutunun köşelerinden kaçı zemine basıyor ve zeminin eğimi. en, boy: yarım ölçü (m).</summary>
        internal static int Basan(float x, float z, float y, float en, float boy, out Vector3 normal)
        {
            float a = SavasDunyasi.Aktif.Zemin(x - en, z, y), b = SavasDunyasi.Aktif.Zemin(x + en, z, y), c = SavasDunyasi.Aktif.Zemin(x, z - boy, y), e = SavasDunyasi.Aktif.Zemin(x, z + boy, y), p = en * .75f, q = boy * .75f; int n = 0; if (Mathf.Abs(a - y) < p) n++; if (Mathf.Abs(b - y) < p) n++; if (Mathf.Abs(c - y) < q) n++; if (Mathf.Abs(e - y) < q) n++;
            normal = n == 4 ? new Vector3((a - b) / (2f * en), 1f, (c - e) / (2f * boy)).normalized : Vector3.up; return n;
        }
        /// <summary>Kutuyu zemine oturtur ve yamaca yatırır. Uzaktayken konan kutu, yanına gelinirken yeniden ölçülür: havada ya da toprağın içinde kalmaz.</summary>
        void Oturt(OlumSandigi s)
        {
            float h = SavasDunyasi.Aktif.Zemin(s.yer.x, s.yer.z, s.yer.y); if (h > s.yer.y - 200f) s.yer.y = h; Basan(s.yer.x, s.yer.z, s.yer.y, .42f, .26f, out var n); s.don = Quaternion.FromToRotation(Vector3.up, n) * Quaternion.Euler(0f, s.yon, 0f);
            if (s.uzakModel != null) s.uzakModel.transform.SetPositionAndRotation(s.yer, s.don); if (s.yakinModel != null) s.yakinModel.transform.SetPositionAndRotation(s.yer, s.don);
        }

        /// <summary>Oyunda karşılığı olan eşya türü mü (web/game.js esyaGecer).</summary>
        public static bool Gecer(string k) => k == "fuze" || (SavasCantasi.SilahMi(k) || SavasCantasi.MermiMi(k) ? SilahVeri.Bul(k.Substring(2)) != null : Esya.EsyaVeri.Yer(k) != null);
        /// <summary>Sunucudan gelen sandık deseni (desen.js kasaDesen): efektli desenin kimliği ya da sandık harfi.</summary>
        public static string Desen(string h) => string.IsNullOrEmpty(h) || h == "-" ? "" : DesenVeri.Efekt(h) != null ? h : h.Length == 1 ? DesenVeri.Sandik("--------" + h) : "";
        /// <summary>Sunucunun bildirdiği bot ya da oyuncu sandığı (web/mac.js sandik). Botun içindekiler maç tohumundan çıkar: herkes aynı eşyaları görür.</summary>
        public OlumSandigi Ekle(SonCephe.Web.Ag.MacSandigi s, bool cnk)
        {
            var L2 = new List<(string, int)>(); string ad;
            if (s.Tur == SonCephe.Web.Ag.SandikTuru.Bot) { string g = SonCephe.Web.Ag.AgTablo.SilahAdi(s.Silah); L2.AddRange(Ganimet.BotIcerik(g, new WebRastgele(s.IcerikTohumu), cnk)); string d = string.IsNullOrEmpty(g) ? null : Ganimet.BotDurbun(s.Kisi, g, cnk); if (d != null) L2.Add((d, 1)); ad = "Düşman · sandık"; }
            else { foreach (var (t, n) in s.Icerik) L2.Add((Gecer(t) ? t : null, n)); ad = (s.Ad.Length > 0 ? s.Ad : "Oyuncu") + " · sandık"; }
            return Ekle(s.Id, SahibindenYer(s.Konum), ad, L2, Desen(s.Desen));
        }

        void UzakModel(OlumSandigi s)
        {
            if (_uzakM == null) return; var g = new GameObject("Sandik " + s.id); g.transform.SetParent(_kok, false); g.transform.SetPositionAndRotation(s.yer, s.don); g.AddComponent<MeshFilter>().sharedMesh = s.desen.Length > 0 ? _sade : _renkli; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = _uzakM; s.uzakModel = g;
            if (s.desen.Length > 0) { Renkler(s.desen, out var a, out var b, out _); _mpb.Clear(); _mpb.SetColor(Renk, Color.Lerp(b, a, .45f)); r.SetPropertyBlock(_mpb); }
        }
        void Renkler(string desen, out Color a, out Color b, out float tur)
        {
            a = new Color32(0x28, 0xeb, 0x3c, 255); b = new Color32(0x63, 0xff, 0x6a, 255); tur = -1f; if (string.IsNullOrEmpty(desen) || _tur == null) return;
            var l = SCJson.L(SCJson.Get(_tur, desen)); if (l.Count >= 3) { tur = SCJson.F(l[0]); a = WebTablo.Renk(SCJson.S(l[1])); b = WebTablo.Renk(SCJson.S(l[2])); } else { tur = 0f; a = new Color32(0xc9, 0xd2, 0xda, 255); b = new Color32(0x1a, 0x1f, 0x24, 255); }
        }

        /// <summary>Eşya alındı (herhangi birince). Bulunduysa true.</summary>
        public bool Cikar(string esyaId)
        {
            _alinan.Add(esyaId);
            for (int i = 0; i < L.Count; i++) { var s = L[i]; for (int j = 0; j < s.esya.Count; j++) if (s.esya[j].id == esyaId) { s.esya.RemoveAt(j); if (s.esya.Count == 0) Bosalt(s); Pencere(true); return true; } }
            return false;
        }
        public YerdekiEsya Bul(string esyaId) { for (int i = 0; i < L.Count; i++) for (int j = 0; j < L[i].esya.Count; j++) if (L[i].esya[j].id == esyaId) return L[i].esya[j]; return null; }
        public bool AlindiMi(string esyaId) => _alinan.Contains(esyaId);
        void Bosalt(OlumSandigi s) { s.bos = true; s.isik = 0f; if (s.yakinModel != null) s.yakinModel.Bosalt(); }

        static float Yatay(OlumSandigi s, Vector3 p) { float x = s.yer.x - p.x, z = s.yer.z - p.z; return Mathf.Sqrt(x * x + z * z); }
        /// <summary>Uzanılabilen en yakın dolu sandık.</summary>
        public OlumSandigi Yakin(Vector3 p, float d = AcUzak) { OlumSandigi b = null; for (int i = 0; i < L.Count; i++) { var s = L[i]; if (s.bos || Mathf.Abs(s.yer.y - p.y) > 2f) continue; float q = Yatay(s, p); if (q < d) { d = q; b = s; } } return b; }
        public void Ac(OlumSandigi s) { if (s == null || s.bos) return; _acik = s; Pencere(true); }
        public void PencereKapat() { if (_acik == null) return; _acik = null; _ac.Clear(); _imza = 0; if (Degisti != null) Degisti(); }
        /// <summary>Başında biri var: kapak el değdiği anda kalkar, o gidince iner.</summary>
        void Acil(OlumSandigi s) { if (_t >= s.acikT) s.acT = _t + .32; s.acikT = _t + .3; }
        /// <summary>Uzaktaki oyuncu bir sandığın başında diz çöktü.</summary>
        internal void UzakAcik(Vector3 p) { OlumSandigi b = null; float d = AcUzak; for (int i = 0; i < L.Count; i++) { var s = L[i]; if (Mathf.Abs(s.yer.y - p.y) > 2f) continue; float q = Yatay(s, p); if (q < d) { d = q; b = s; } } if (b != null) Acil(b); }
        Vector3 _oyuncu;
        void Pencere(bool zorla)
        {
            if (_acik == null) return; _ac.Clear(); if (!_acik.bos) _ac.Add(_acik); int ilk = _ac.Count; for (int i = 0; i < L.Count; i++) { var s = L[i]; if (s != _acik && !s.bos && Mathf.Abs(s.yer.y - _oyuncu.y) < 2f && (s.uzak = Yatay(s, _oyuncu)) < PencereUzak) _ac.Add(s); }
            for (int i = ilk + 1; i < _ac.Count; i++) { var s = _ac[i]; int j = i - 1; while (j >= ilk && _ac[j].uzak > s.uzak) { _ac[j + 1] = _ac[j]; j--; } _ac[j + 1] = s; }
            if (_ac.Count == 0) { PencereKapat(); return; } _acik = _ac[0]; int im = 17; for (int i = 0; i < _ac.Count; i++) im = im * 31 + _ac[i].id.GetHashCode(); if (!zorla && im == _imza) return; _imza = im; if (Degisti != null) Degisti();
        }

        /// <param name="uygun">Oyuncu sağ, ayakta ve araçsız; değilse açık pencere kapanır.</param>
        public void Kare(float dt, Vector3 oyuncu, bool uygun)
        {
            _oyuncu = oyuncu; if (L.Count == 0) return; _t += dt; if (_acik != null) Acil(_acik); int n = 0;
            for (int i = 0; i < L.Count; i++)
            {
                var s = L[i]; float d = Yatay(s, oyuncu); s.uzak = d; if (s.yardim) continue; bool g = d < (s.bos ? 60f : 260f), yakin = s.yakinModel != null && d < 38f;
                if (d < 90f && d < s.olcum * .5f) { s.olcum = d; Oturt(s); }
                if (d < 34f && !s.istendi) { s.istendi = true; YakinKur(s); }
                if (s.uzakModel != null && s.uzakModel.activeSelf != (g && !yakin)) s.uzakModel.SetActive(g && !yakin); if (s.yakinModel != null && s.yakinModel.gameObject.activeSelf != yakin) s.yakinModel.gameObject.SetActive(yakin);
                if (s.yakinModel != null) s.yakinModel.KapakKare(dt, _t < s.acikT && _t > s.acT);
                if (s.isik <= 0f) continue; s.isik = Mathf.Clamp01((float)(ISIK_SN - _t + s.t0) / 1.2f); if (s.isik <= 0f || !g || n >= ISIK || _isik == null) continue;
                Renkler(s.desen, out var a, out var b, out float tur); float e = d > 60f ? Mathf.Min(2.6f, d / 60f) : 1f; Vector4 A = a.linear, B = b.linear; A.w = tur; B.w = e; var y = new Vector4(s.yer.x, s.yer.y, s.yer.z, s.isik);
                for (int j = n * 100, w = j + 100; j < w; j++) { ref var k = ref _isik.K[j]; k.a = y; k.b = A; k.c = B; } _isik.Degisti(n++);
            }
            if (_isik != null && (n > 0 || _isikli)) { _isikli = n > 0; _isik.Zaman = (float)(_t % 3600); _isik.Gonder(n); _isik.Acik = n > 0; }
            if (_acik == null) return; if (!uygun) { PencereKapat(); return; } if ((_bak -= dt) > 0f) return; _bak = .3f; bool uz = true; for (int i = 0; i < _ac.Count; i++) if (_ac[i].uzak <= PencereUzak) { uz = false; break; }
            if (uz) { PencereKapat(); return; } if (_acik.uzak > PencereUzak && _ac.Count > 1) _acik = _ac[1]; Pencere(false);
        }
        async void YakinKur(OlumSandigi s) { var k = await KutuGorunum.Olustur(s.desen, _kok); if (k == null) return; if (_kapandi || !L.Contains(s)) { UnityEngine.Object.Destroy(k.gameObject); return; } k.transform.SetPositionAndRotation(s.yer, s.don); s.yakinModel = k; if (s.bos) k.Bosalt(); }

        public void Temizle() { foreach (var s in L) { if (s.uzakModel != null) UnityEngine.Object.Destroy(s.uzakModel); if (s.yakinModel != null) UnityEngine.Object.Destroy(s.yakinModel.gameObject); } L.Clear(); _alinan.Clear(); PencereKapat(); if (_isik != null) _isik.Acik = false; _isikli = false; }
        /// <summary>Maça dönüşte: önceden alınmış eşyalar.</summary>
        public void AlinanYaz(IEnumerable<string> l) { foreach (var i in l) _alinan.Add(i); }
        public void Kapat() { _kapandi = true; Temizle(); if (_isik != null) { _isik.Sil(); _isik = null; } if (_renkli != null) UnityEngine.Object.Destroy(_renkli); if (_sade != null) UnityEngine.Object.Destroy(_sade); }
    }
}
