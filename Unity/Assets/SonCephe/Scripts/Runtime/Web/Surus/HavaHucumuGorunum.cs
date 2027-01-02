using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;
using SonCephe.Web.Arac;
using SonCephe.Web.Hareket;
using SonCephe.Web.Harita;
using SonCephe.Web.Oyun;
using SonCephe.Web.Ses;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace SonCephe.Web.Surus
{
    /// <summary>
    /// Çanakkale'nin hava saldırısı (hucum52.js): savaş uçağı kolu geçer, füzeler duman izi bırakarak ya da bombalar düşerek iner, toprak fışkırır; vurulan uçak yanarak düşer. Rota ve her merminin anı sunucudan gelir, hasarı da sunucu verir.
    /// Bütün füze izleri tek, bütün toprak bulutları tek çizimdir.
    /// </summary>
    public sealed class HavaHucumuGorunum
    {
        const int FN = 12, PF = 16, YUVA = 14, B = 28; const float Gir = 11f, Yan = 45f; const string Jet = "SavasUcagi";
        struct IzKose { public Vector3 p, q; public Vector4 a, b; } struct TpKose { public Vector3 p; public Vector2 q; public Vector4 a, r; }
        sealed class Ucak { public Transform g; public AracGorunum gor; public SesDongu ses; public Vector3 onceki; public float d0; public bool bos, yandi, cift; }
        sealed class Hucum { public HavaHucumu h; public double x, z, yon; public float t, bit, son, dumT; public Ucak[] uc = Array.Empty<Ucak>(); public byte[] d; public int dus; public bool bitti; public float egim, donus; public double vx, vz; }
        readonly AracYonetici Y; readonly List<Hucum> L = new List<Hucum>(); readonly Nokta _n = new Nokta(), _m = new Nokta(); GameObject _iz, _tp; Mesh _izA, _tpA; readonly IzKose[] _izK = new IzKose[FN * ((B + 1) * 2 + 4)]; readonly TpKose[] _tpK = new TpKose[YUVA * PF * 4]; MeshRenderer _izR, _tpR; Material _izM, _tpM; float _saat, _sonIz = -99f, _sonTp = -99f; int _fz, _yv; readonly Transform[] _fuze = new Transform[FN], _bomba = new Transform[FN]; GameObject _fuzeK, _bombaK; bool _kuruldu, _silindi; static readonly int Saat = Shader.PropertyToID("_Saat");
        public bool Suruyor => L.Count > 0;

        internal HavaHucumuGorunum(AracYonetici y) { Y = y; SurusEfekt.Toprak = Toprak; if (y.mac != null) { y.mac.HavaHucumuBasladi += Baslat; y.mac.SavasBasladi += Savas; if (y.mac.Baslangic != null && y.mac.Baslangic.Savas != null) Savas(y.mac.Baslangic.Savas); } }
        internal void Sil()
        {
            _silindi = true; if (Y.mac != null) { Y.mac.HavaHucumuBasladi -= Baslat; Y.mac.SavasBasladi -= Savas; } if (SurusEfekt.Toprak == Toprak) SurusEfekt.Toprak = null; foreach (var s in L) UcakSil(s); L.Clear(); if (!_kuruldu) return; UnityEngine.Object.Destroy(_iz); UnityEngine.Object.Destroy(_tp); UnityEngine.Object.Destroy(_izA); UnityEngine.Object.Destroy(_tpA); if (_izM != null) UnityEngine.Object.Destroy(_izM); if (_tpM != null) UnityEngine.Object.Destroy(_tpM);
            for (int i = 0; i < FN; i++) { if (_fuze[i] != null) UnityEngine.Object.Destroy(_fuze[i].gameObject); if (_bomba[i] != null) UnityEngine.Object.Destroy(_bomba[i].gameObject); } if (_fuzeK != null) Icerik.Birak<GameObject>("Agir/Hucum_Fuze"); if (_bombaK != null) Icerik.Birak<GameObject>("Agir/Ucak_Bombasi");
        }
        void Savas(SavasBilgisi s) { if (s.Hucum != null) Baslat(s.Hucum); }

        // ---- ağlar
        void Kur()
        {
            if (_kuruldu) return; _kuruldu = true; int kn = (B + 1) * 2 + 4; var I = new int[FN * (B * 6 + 6)]; int n = 0; for (int f = 0; f < FN; f++)
            {
                int o = f * kn; for (int i = 0; i <= B; i++) { _izK[o + i * 2].q = new Vector3(i / (float)B, 1f, 0f); _izK[o + i * 2 + 1].q = new Vector3(i / (float)B, -1f, 0f); if (i == B) break; int q = o + i * 2; I[n++] = q; I[n++] = q + 1; I[n++] = q + 2; I[n++] = q + 1; I[n++] = q + 3; I[n++] = q + 2; }
                int u = o + (B + 1) * 2; _izK[u].q = new Vector3(-1, -1, 1); _izK[u + 1].q = new Vector3(1, -1, 1); _izK[u + 2].q = new Vector3(1, 1, 1); _izK[u + 3].q = new Vector3(-1, 1, 1); I[n++] = u; I[n++] = u + 1; I[n++] = u + 2; I[n++] = u; I[n++] = u + 2; I[n++] = u + 3;
            }
            for (int i = 0; i < _izK.Length; i++) { _izK[i].a = new Vector4(0, 0, 0, -99f); _izK[i].b = Vector4.one; } for (int i = 0; i < _tpK.Length; i++) { _tpK[i].a = new Vector4(0, 0, 0, -99f); int j = i & 3; _tpK[i].q = new Vector2(j == 0 || j == 3 ? -1 : 1, j < 2 ? -1 : 1); }
            _izA = new Mesh { name = "HucumIzi" }; _izA.SetVertexBufferParams(_izK.Length, new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.TexCoord0), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.Float32, 4)); _izA.SetVertexBufferData(_izK, 0, 0, _izK.Length); _izA.SetIndices(I, MeshTopology.Triangles, 0, false);
            I = new int[YUVA * PF * 6]; for (int i = 0; i < YUVA * PF; i++) { int q = i * 4, j = i * 6; I[j] = q; I[j + 1] = q + 2; I[j + 2] = q + 1; I[j + 3] = q; I[j + 4] = q + 3; I[j + 5] = q + 2; }
            _tpA = new Mesh { name = "HucumToprak" }; _tpA.SetVertexBufferParams(_tpK.Length, new VertexAttributeDescriptor(VertexAttribute.Position), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.Float32, 4)); _tpA.SetVertexBufferData(_tpK, 0, 0, _tpK.Length); _tpA.SetIndices(I, MeshTopology.Triangles, 0, false);
            _izA.bounds = _tpA.bounds = new Bounds(Vector3.zero, Vector3.one * 1e5f); _iz = Ciz("HucumIzi", _izA, out _izR); _tp = Ciz("HucumToprak", _tpA, out _tpR); _ = Yukle();
        }
        GameObject Ciz(string ad, Mesh m, out MeshRenderer r) { var g = new GameObject(ad); g.transform.SetParent(Y.transform, false); g.AddComponent<MeshFilter>().sharedMesh = m; r = g.AddComponent<MeshRenderer>(); r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.enabled = false; return g; }
        async Task Yukle()
        {
            var a = await Icerik.Al<Material>("Malzeme/Surus_FuzeIzi"); if (a != null && !_silindi) { _izM = new Material(a); _izR.sharedMaterial = _izM; } Icerik.Birak<Material>("Malzeme/Surus_FuzeIzi"); a = await Icerik.Al<Material>("Malzeme/Surus_Toprak"); if (a != null && !_silindi) { _tpM = new Material(a); _tpR.sharedMaterial = _tpM; } Icerik.Birak<Material>("Malzeme/Surus_Toprak");
            var f = await Icerik.Al<GameObject>("Agir/Hucum_Fuze"); var b = await Icerik.Al<GameObject>("Agir/Ucak_Bombasi"); if (_silindi) { if (f != null) Icerik.Birak<GameObject>("Agir/Hucum_Fuze"); if (b != null) Icerik.Birak<GameObject>("Agir/Ucak_Bombasi"); return; } _fuzeK = f; _bombaK = b;
        }

        /// <summary>Yerden fışkıran toprak: patlamalar, tank topu ve düşen uçak kullanır.</summary>
        public void Toprak(Vector3 p)
        {
            if (_silindi) return; Kur(); _sonTp = _saat; int o = _yv * PF; _yv = (_yv + 1) % YUVA; var a = new Vector4(p.x, p.y, p.z, _saat); for (int i = 0; i < PF; i++) { var r = new Vector4(i < 7 ? 0 : i < 13 ? 1 : 2, (i * .381966f + Random.value * .1f) % 1f, Random.value, Random.value); for (int j = 0; j < 4; j++) { ref var k = ref _tpK[(o + i) * 4 + j]; k.a = a; k.r = r; } }
            _tpA.SetVertexBufferData(_tpK, o * 4, o * 4, PF * 4, 0, (MeshUpdateFlags)15);
        }
        void Iz(in HavaHucumu.Mermi f, float an) { int kn = (B + 1) * 2 + 4, o = _fz * kn; _fz = (_fz + 1) % FN; var a = new Vector4(f.Baslangic.x, f.Baslangic.y, f.Baslangic.z, an); var b = new Vector4(f.Hedef.x, f.Hedef.y, f.Hedef.z, f.UcusSn); for (int i = 0; i < kn; i++) { _izK[o + i].a = a; _izK[o + i].b = b; } _izA.SetVertexBufferData(_izK, o, o, kn, 0, (MeshUpdateFlags)15); _sonIz = _saat; }

        // ---- saldırı
        public void Baslat(HavaHucumu h)
        {
            for (int i = 0; i < L.Count; i++) if (L[i].h.No == h.No) return; Kur(); var s = new Hucum { h = h, x = -h.Hedef.x, z = h.Hedef.z, yon = WebKoordinat.WebYon(h.Yon), t = h.GecenSn, d = new byte[h.Mermiler.Length], bit = h.HedefSn + (float)HucumHesap.Cik }; s.son = h.DusenUcak >= 0 ? Mathf.Max(s.bit, h.DususSn + (float)HucumHesap.DusSure + Yan) : s.bit; L.Add(s);
            var p = Y.oyuncu != null ? Y.oyuncu.Govde : null; if (s.t < h.HedefSn && s.t < 3f && p != null && p.yasiyor && Y.durum != null) { bool yk = HM.Boy(p.pos.x - s.x, p.pos.z - s.z) < 130; Y.durum.DuyuruYaz(yk ? "HAVA SALDIRISI · Sipere gir!" : "Hava saldırısı · uçaklar yaklaşıyor", yk ? 4f : 2.6f); }
        }
        void UcakKoy(Hucum s)
        {
            s.uc = new Ucak[Mathf.Min(s.h.UcakSayisi, HucumHesap.Kol.Length)]; for (int i = 0; i < s.uc.Length; i++) { var g = new GameObject("HucumUcagi"); g.transform.SetParent(Y.transform, false); g.SetActive(false); var u = s.uc[i] = new Ucak { g = g.transform, cift = Cift(g.transform, 1f) }; if (i < 2) u.ses = SesCalar.Dongu(u.cift ? "ucak_motor" : "jet_motor", 0f, true, 80f); if (!u.cift) _ = Model(s, u); }
        }
        // Çanakkale 1915: haritanın kendi çift kanatlısı
        static bool Cift(Transform ata, float koyu) { var h = HaritaDunyasi.Aktif; return h != null && h.Akis != null && h.Akis.UcakKoy(ata, koyu); }
        static void CiftYak(Ucak u) { if (!u.cift) return; for (int i = u.g.childCount - 1; i >= 0; i--) { var r = u.g.GetChild(i).GetComponent<MeshRenderer>(); if (r == null) continue; var b = new MaterialPropertyBlock(); r.GetPropertyBlock(b); var v = b.GetVector(OrnekRenk); b.SetVector(OrnekRenk, new Vector4(.16f, .16f, .16f, v.w)); r.SetPropertyBlock(b); } }
        static readonly int OrnekRenk = Shader.PropertyToID("_OrnekRenk");
        async Task Model(Hucum s, Ucak u)
        {
            var a = await AracGorunum.Olustur(Jet, u.g); if (a == null) return; if (_silindi || u.g == null) { UnityEngine.Object.Destroy(a.gameObject); return; } u.gor = a; a.transform.localPosition = Vector3.zero; a.transform.localRotation = Quaternion.identity; a.Ucus(3f, 1f, 1f, 0f, 0f); foreach (var r in a.GetComponentsInChildren<Renderer>(true)) r.shadowCastingMode = ShadowCastingMode.Off; if (u.bos) YukGizle(u); if (u.yandi) a.EnkazYap();
        }
        static void YukGizle(Ucak u) { u.bos = true; if (u.gor == null) return; foreach (var t in u.gor.GetComponentsInChildren<Transform>(true)) if (t.name.StartsWith("fuzeler_LOD", StringComparison.Ordinal) && !t.name.EndsWith("_ag", StringComparison.Ordinal)) t.gameObject.SetActive(false); }
        static void UcakSil(Hucum s) { foreach (var u in s.uc) { if (u.ses != null) u.ses.Dur(); if (u.g != null) UnityEngine.Object.Destroy(u.g.gameObject); } s.uc = Array.Empty<Ucak>(); }
        // çizim sınırının ötesindeki uçak küçültülüp sınırda çizilir: görünüşü aynıdır
        static void Koy(Ucak u, Vector3 p, Quaternion q, Vector3 c) { float d = Vector3.Distance(p, c), k = d > 620f ? 620f / d : 1f; if (k < 1f) p = c + (p - c) * k; u.g.SetPositionAndRotation(p, q); u.g.localScale = Vector3.one * k; bool g = d < 1500f; if (u.g.gameObject.activeSelf != g) u.g.gameObject.SetActive(g); }
        static Vector3 U(Nokta p) => new Vector3(-(float)p.x, (float)p.y, (float)p.z);
        static Quaternion Don(double x, double y, double z) => Quaternion.Euler((float)x * Mathf.Rad2Deg, -(float)y * Mathf.Rad2Deg, -(float)z * Mathf.Rad2Deg);

        internal void Kare(float dt)
        {
            if (!_kuruldu) return; _saat += dt; var c = SurusEfekt.KameraYeri; int gf = 0, gb = 0; for (int q = L.Count - 1; q >= 0; q--)
            {
                var s = L[q]; var h = s.h; s.t += dt; float t = s.t; if (t > h.HedefSn - Gir && t < s.son && s.uc.Length == 0 && !s.bitti) UcakKoy(s);
                for (int i = 0; i < s.uc.Length; i++)
                {
                    var u = s.uc[i]; if (h.DusenUcak == i && t >= h.DususSn) { Dusen(s, u, dt, c); continue; } if (t > s.bit) { if (u.g.gameObject.activeSelf) u.g.gameObject.SetActive(false); if (u.ses != null) { u.ses.Dur(); u.ses = null; } continue; }
                    HucumHesap.Ucak(s.x, s.z, s.yon, h.UcusYuksekligi, h.HedefSn, i, t, _n); var p = U(_n); float d = Vector3.Distance(p, c), r = t > h.HedefSn + .4f ? Mathf.Min(.5f, (t - h.HedefSn - .4f) * .35f) * (i == 1 ? 1f : -1f) : 0f; if (t > h.HedefSn && !u.bos) YukGizle(u); Koy(u, p, Don(-.02 - Math.Abs(r) * .12, s.yon, -r), c);
                    if (u.ses != null) { float v = dt > 0f && u.d0 > 0f ? (d - u.d0) / dt : 0f; u.ses.Ayarla(p, d < 1400f ? 3f : 0f, 1.3f * 343f / (343f + Mathf.Clamp(v, -170f, 170f))); } u.d0 = d;
                }
                for (int i = 0; i < s.d.Length; i++) { ref readonly var f = ref h.Mermiler[i]; float y = t - f.AtisSn; if (y >= 0f && s.d[i] < 3) Mermi(s, i, f, y, c, ref gf, ref gb); }
                if (Y.durum != null) { if (t < h.HedefSn + 2.5f) Y.durum.kirmiziBolge = new Vector3(h.Hedef.x, h.Hedef.z, 78f); else if (Y.durum.kirmiziBolge.z == 78f && Y.durum.kirmiziBolge.x == h.Hedef.x) Y.durum.kirmiziBolge = default; }
                if (t > s.son) { UcakSil(s); s.bitti = true; bool tum = true; foreach (byte b in s.d) tum &= b == 3; if (tum) L.RemoveAt(q); }
            }
            for (int i = gf; i < FN; i++) Kapat(_fuze[i]); for (int i = gb; i < FN; i++) Kapat(_bomba[i]); bool iz = _saat - _sonIz < 12f && _izM != null, tp = _saat - _sonTp < 7f && _tpM != null; if (_izR.enabled != iz) _izR.enabled = iz; if (_tpR.enabled != tp) _tpR.enabled = tp; if (iz) _izM.SetFloat(Saat, _saat); if (tp) _tpM.SetFloat(Saat, _saat);
        }
        static void Kapat(Transform t) { if (t != null && t.gameObject.activeSelf) t.gameObject.SetActive(false); }
        void Mermi(Hucum s, int i, in HavaHucumu.Mermi f, float y, Vector3 c, ref int gf, ref int gb)
        {
            bool bom = s.h.Bomba; if (y < f.UcusSn)
            {
                Vector3 yn; if (bom) { HucumHesap.Bomba(f.Baslangic.x, f.Baslangic.y, f.Baslangic.z, f.Hedef.x, f.Hedef.y, f.Hedef.z, y, f.UcusSn, _n); yn = new Vector3(-(float)(Math.Sin(s.yon) * HucumHesap.Hiz), -(float)(HucumHesap.G * y), (float)(Math.Cos(s.yon) * HucumHesap.Hiz)); if (s.d[i] == 0) s.d[i] = 1; }
                else { HucumHesap.Fuze(f.Baslangic.x, f.Baslangic.y, f.Baslangic.z, f.Hedef.x, f.Hedef.y, f.Hedef.z, y / f.UcusSn, _n); yn = f.Hedef - f.Baslangic; if (s.d[i] == 0) { s.d[i] = 1; Iz(f, _saat - y); if (y < .4f) SesCalar.Cal("fuze_atis", f.Baslangic, 1.5f, Random.Range(.92f, 1.08f), 900f, 45f); } }
                if (s.d[i] == 1 && f.UcusSn - y < (bom ? 2.5f : 1.1f)) { s.d[i] = 2; if (Vector3.Distance(f.Hedef, c) < (bom ? 260f : 150f)) { if (bom) SesCalar.Cal("bomba_islik", f.Hedef, 1.1f, Random.Range(.94f, 1.06f), 320f, 22f); else SesCalar.Cal("fuze_islik", f.Hedef, .9f, 1.25f, 190f, 12f); } }
                int n = bom ? gb++ : gf++; if (n >= FN) return; var D = bom ? _bomba : _fuze; var K = bom ? _bombaK : _fuzeK; if (D[n] == null) { if (K == null) return; D[n] = UnityEngine.Object.Instantiate(K, Y.transform, false).transform; } if (!D[n].gameObject.activeSelf) D[n].gameObject.SetActive(true); D[n].SetPositionAndRotation(new Vector3((float)_n.x, (float)_n.y, (float)_n.z), Quaternion.LookRotation(yn)); return;
            }
            if (!bom && s.d[i] == 0 && y < f.UcusSn + 5f) Iz(f, _saat - y); s.d[i] = 3; if (y - f.UcusSn >= 1.5f) return; if (Vector3.Distance(f.Hedef, c) < 560f) { var e = SurusEfekt.Al(); if (e != null) e.BombaPatlama(f.Hedef + Vector3.up * .2f); } else SesCalar.Cal("patlama", f.Hedef, bom ? 1.1f : 1f, bom ? .7f : .8f, 1100f, bom ? 50f : 45f);
        }

        // vurulan uçak: ateş alır, eğrilerek ve dönerek düşer, yerde yanar
        void Yer(Hucum s, double k, Nokta o) { var h = s.h; HucumHesap.Ucak(s.x, s.z, s.yon, h.UcusYuksekligi, h.HedefSn, h.DusenUcak, h.DususSn, _m); HucumHesap.Dusus(_m.x, _m.z, s.yon, h.UcusYuksekligi, -h.DususYeri.x, h.DususYeri.y, h.DususYeri.z, k, o); }
        void Dusen(Hucum s, Ucak u, float dt, Vector3 c)
        {
            var h = s.h; float y = s.t - h.DususSn, T = (float)HucumHesap.DusSure, k = Mathf.Min(1f, y / T); var E = SurusEfekt.Al(); Yer(s, k, _n); var p = U(_n); if (s.dus == 0) { s.dus = 1; u.onceki = p; if (y < 1.5f) { if (E != null) E.Patlama(p, 2, false, 0f); SesCalar.Cal("patlama", p, 1.2f, .9f, 1200f, 60f); if (Vector3.Distance(p, c) < 420f && Y.durum != null) Y.durum.DuyuruYaz("Uçak vuruldu, düşüyor!", 2.4f); } }
            float d = Vector3.Distance(p, c); s.dumT -= dt; if (k < 1f)
            {
                Yer(s, Math.Min(1, k + .02), _n); double dx = -_n.x - p.x, dy = _n.y - p.y, dz = _n.z - p.z; s.donus = (float)Math.Atan2(-dx, dz); s.egim = -(float)Math.Atan2(dy, HM.Boy(dx, dz)); Koy(u, p, Don(s.egim, s.donus, k * 2 + k * k * 15), c);
                if (E != null && d < 1100f && s.dumT <= 0f) { s.dumT = .05f; var o = (u.onceki - p) * .5f; E.Duman(SurusGoz.Alev, p, 3.4f, .35f, new Color(1f, .62f, .28f), 1f, 0f, 1f, true); E.Duman(SurusGoz.Duman, p + o, 2.6f, 2.6f, new Color(.03f, .028f, .025f), .9f, .8f, .9f); } u.onceki = p;
            }
            else
            {
                double z0 = Y.dunya.Zemin(-h.DususYeri.x, h.DususYeri.z, h.DususYeri.y + 6); p = new Vector3(h.DususYeri.x, Mathf.Max(h.DususYeri.y, (float)z0 - .5f) + .55f, h.DususYeri.z); d = Vector3.Distance(p, c);
                if (s.dus == 1) { s.dus = 2; u.yandi = true; if (u.ses != null) { u.ses.Dur(); u.ses = null; } if (u.gor != null) u.gor.EnkazYap(); CiftYak(u); if (y - T < 1.5f) { var v = h.DususYeri; Toprak(v); Toprak(v + new Vector3(-3f, 0f, 1f)); Toprak(v + new Vector3(2f, 0f, 3f)); if (E != null) E.Patlama(v + Vector3.up * .8f, d < 130f ? 2 : 0, false, 0f); SesCalar.Cal("patlama", v, 1.6f, .7f, 1600f, 90f); } }
                Koy(u, p, Don(.34, s.donus, .42), c); if (E != null && y - T < Yan - 5f && d < 620f && s.dumT <= 0f) { s.dumT = .12f; var o = new Vector3(Random.Range(-1.2f, 1.2f), .3f, Random.Range(-1.2f, 1.2f)); E.Duman(SurusGoz.Alev, p + o, Random.Range(1.8f, 3f), .5f, new Color(1f, .62f, .28f), .3f, 2.4f, .9f, true); if (Random.value < .6f) E.Duman(SurusGoz.Duman, p + o + Vector3.up * 1.6f, 2.2f, 3.4f, new Color(.03f, .028f, .025f), .7f, 2.4f, .85f); }
            }
            if (!u.bos) YukGizle(u); if (u.ses != null) u.ses.Ayarla(p, d < 1400f ? 3f : 0f, 1.3f + k * .7f);
        }
    }
}
