using System;
using System.Collections.Generic;
using SonCephe.Performance;
using SonCephe.Web.Ag;
using SonCephe.Web.Hareket;
using SonCephe.Web.Karakter;
using SonCephe.Web.Performans;
using SonCephe.Web.Savas;
using SonCephe.Web.Surus;
using UnityEngine;

namespace SonCephe.Web.Oyun
{
    /// <summary>
    /// Başka oyuncuların gövdeleri (web/mac.js sec, kisi): kim çizilecek, gövdeleri kurma sırası, kıyafet, havuz. Yeri, silahı, atışı ve ölümü UzakSavas; koltuğu AracYonetici; paraşütü UcakAtlayis yürütür.
    /// Seçim 0,25 sn'de bir yapılır; aynı anda en çok iki gövde kurulur, kapsama dışındaki gövde aynı karaktere yeniden verilmek üzere bekletilir.
    /// </summary>
    public sealed class UzakOyuncular
    {
        const float SecimSn = .25f, OluSn = 7f, Oncelik = 14f, SinirPay = 25f; const double PaketMs = 3600; const int EnCokBos = 14, AyniAnda = 2;
        sealed class Beden { public GameObject o; public KarakterGorunum g; public UzakGovde u; public UzakSavas s; public KisiGiyimi giyim; public int no = -1; public bool hazir; }
        struct Aday { public int no; public float d; }
        readonly SavasYonetici S; readonly AracYonetici A; readonly UcakAtlayis U; readonly Mac M; readonly KarakterKatalog K; readonly Transform _ust; readonly Dictionary<int, Beden> _var = new Dictionary<int, Beden>(); readonly List<Beden> _bos = new List<Beden>(); readonly List<Aday> _aday = new List<Aday>(); readonly HashSet<int> _secili = new HashSet<int>(); readonly List<int> _cik = new List<int>(); readonly Queue<int> _sira = new Queue<int>(); float _t; int _kuruluyor; bool _kapandi, _tazele;
        static readonly Comparison<Aday> Yakindan = (a, b) => a.d.CompareTo(b.d);
        /// <summary>İzlenen kişi; −1: yok. Her zaman çizilir.</summary>
        public int Izlenen = -1;
        /// <summary>Tören kamerasında çizilmeyecekler (numara → gizli); null: hepsi görünür.</summary>
        public Func<int, bool> Gizli;
        /// <summary>Kurulu gövde sayısı · sırada bekleyen (yükleme ekranı bunun boşalmasını bekler).</summary>
        public int Sayi => _var.Count; public int Bekleyen => _sira.Count + _kuruluyor;

        public UzakOyuncular(SavasYonetici s, AracYonetici a, UcakAtlayis u, Mac m, KarakterKatalog k, Transform ust)
        {
            S = s; A = a; U = u; M = m; K = k; _ust = ust; S.KisiGitti += Gitti; M.KisilerDegisti += Kisiler; M.KamuflajDegisti += Deger; M.KaskDegisti += Deger; M.ArenaDegisti += ArenaDegisti; M.SavasBasladi += SavasBasladi; if (U != null) U.uzakDesen = Parasut;
        }

        string Parasut(int no) { if (!_var.TryGetValue(no, out var b) || b.giyim.eq == null) return null; return b.giyim.eq["parasut"]; }
        void Gitti(UzakSavas u) { if (_var.TryGetValue(u.No, out var b) && b.s == u) Birak(b); }
        void Kisiler(IReadOnlyList<MacKisi> l) => _tazele = true; void Deger(KisiDegeri d) => _tazele = true; void SavasBasladi(SavasBilgisi b) => _tazele = true; int _sav = -1; void ArenaDegisti(ArenaFazi f) { if (f.Savunan == _sav) return; _sav = f.Savunan; _tazele = true; }

        /// <summary>Kişinin ekrandaki yeri: arayüz etiketleri bunu kullanır.</summary>
        public bool Yer(int no, out Vector3 yer, out float yon)
        {
            var k = M.AnlikKisi(no); if (k == null || k.SonPaket <= 0) { yer = default; yon = 0f; return false; } var u = S.Kisi(no); if (u != null && !u.Olu && S.Ms - k.SonPaket < PaketMs) { yer = u.Yer; yon = u.Yon; return true; } yer = k.Konum; yon = k.Yon; return true;
        }

        public void Kare(float dt)
        {
            if (_kapandi) return; if (_tazele) { _tazele = false; Tazele(); } if ((_t -= dt) <= 0f) { _t = SecimSn; Sec(); } while (_kuruluyor < AyniAnda && _sira.Count > 0) { int no = _sira.Dequeue(); if (!_secili.Contains(no) || _var.ContainsKey(no)) continue; var u = S.Kisi(no); if (u != null) Kur(u); }
        }

        /// <summary>Kimin çizileceğini beklemeden yeniden seçer.</summary>
        public void HemenSec() => _t = 0f;
        void Sec()
        {
            var kam = KareYonetici.Kamera; var goz = kam != null ? kam.transform.position : S.oyuncu.transform.position; float sinir = (kam != null ? kam.farClipPlane : 480f) + SinirPay; _aday.Clear();
            foreach (var kv in S.Kisiler)
            {
                var u = kv.Value; var k = M.AnlikKisi(kv.Key); if (Gizli != null && Gizli(kv.Key) || k == null || k.SonPaket <= 0 || k.Yer == MacYeri.Ucak || u.Olu && u.OluSn > OluSn) continue; bool yakin = kv.Key == Izlenen || !M.Dusman(kv.Key) && !Bekleme; if (!u.Olu && S.Ms - k.SonPaket > PaketMs) continue;
                var y = u.Yer == Vector3.zero ? k.Konum : u.Yer; float d = Vector3.Distance(y, goz); bool var = _var.ContainsKey(kv.Key); if (var) d -= Oncelik; if (yakin) d = d * .001f - 1f; else if (d > sinir) continue; _aday.Add(new Aday { no = kv.Key, d = d });
            }
            _aday.Sort(Yakindan); int n = Mathf.Min(_aday.Count, PerfState.Mobile ? 60 : 99); _secili.Clear(); for (int i = 0; i < n; i++) _secili.Add(_aday[i].no); _cik.Clear(); foreach (var kv in _var) if (!_secili.Contains(kv.Key)) _cik.Add(kv.Key); for (int i = 0; i < _cik.Count; i++) Birak(_var[_cik[i]]);
            _sira.Clear(); for (int i = 0; i < n; i++) if (!_var.ContainsKey(_aday[i].no)) _sira.Enqueue(_aday[i].no); foreach (var kv in _var) { var b = kv.Value; if (!b.hazir) continue; var k = M.AnlikKisi(b.no); if (k == null) continue; b.g.MacBoyu = k.Arac < 0; b.g.GeceGozlugu = k.GeceGorusu && k.Sag; }
        }
        bool Bekleme => M.Faz == "bekle";

        async void Kur(UzakSavas u)
        {
            int no = u.No; var g = MacGiyimi.Baskasi(M, no, K); var b = Al(g); b.no = no; b.s = u; b.giyim = g; b.hazir = false; _var[no] = b; _kuruluyor++; try
            {
                b.o.transform.position = u.Yer; b.o.SetActive(true); bool oldu = await b.g.Kur(g.karakter, g.eq, g.durum); if (!Gecerli(b, u)) return; if (!oldu || b.g.Animator == null) { Birak(b, true); return; }
                if (b.u == null || b.u.animator == null || b.u.animator.Anim != b.g.Animator) { b.u = await HareketKurucu.Uzak(b.o, b.g.Animator); if (!Gecerli(b, u)) return; if (b.u == null || b.u.animator == null) { Birak(b, true); return; } }
                b.u.Sifirla(); b.u.enabled = true; var gg = b.g; u.GovdeBagla(b.u, gg.Kok, gg.Kemik, gg.Karakter, () => gg != null ? gg.SirtEk : 0f); if (A != null) A.GovdeKaydet(no, b.u, gg.Karakter); if (U != null) U.GovdeKaydet(no, gg.Kok); b.hazir = true;
            }
            catch (Exception e) { Debug.LogException(e); if (Gecerli(b, u)) Birak(b, true); }
            finally { _kuruluyor--; }
        }
        // beklerken gövde bırakılmış, başkasına verilmiş ya da maç kapanmış olabilir
        bool Gecerli(Beden b, UzakSavas u) => !_kapandi && b.o != null && b.s == u && _var.TryGetValue(u.No, out var q) && q == b;

        Beden Al(in KisiGiyimi g)
        {
            int en = -1; for (int i = _bos.Count - 1; i >= 0; i--) { var q = _bos[i]; if (q.o == null) { _bos.RemoveAt(i); if (en > i) en--; continue; } if (q.giyim.karakter != g.karakter) continue; if (en < 0) en = i; if (q.giyim.eq != null && q.giyim.eq.Equals(g.eq) && q.giyim.durum.Equals(g.durum)) { en = i; break; } }
            if (en >= 0) { var b = _bos[en]; _bos.RemoveAt(en); return b; } var o = new GameObject("Kisi"); o.transform.SetParent(_ust, false); return new Beden { o = o, g = o.AddComponent<KarakterGorunum>() };
        }

        void Birak(Beden b, bool at = false)
        {
            if (b.no >= 0) { _var.Remove(b.no); if (b.hazir) { if (b.s != null) b.s.GovdeBirak(); if (A != null) A.GovdeSil(b.no); if (U != null) U.GovdeSil(b.no); } } bool yarim = !b.hazir; b.no = -1; b.s = null; b.hazir = false; if (b.o == null) return;
            if (at || yarim || _bos.Count >= EnCokBos) { UnityEngine.Object.Destroy(b.o); return; } b.g.MacBoyu = false; b.o.SetActive(false); _bos.Add(b);
        }

        void Tazele()
        {
            _cik.Clear(); foreach (var kv in _var) if (kv.Value.hazir) _cik.Add(kv.Key); for (int i = 0; i < _cik.Count; i++) { var b = _var[_cik[i]]; var g = MacGiyimi.Baskasi(M, b.no, K); if (g.karakter != b.giyim.karakter) { Birak(b); continue; } if (g.eq.Equals(b.giyim.eq) && g.durum.Equals(b.giyim.durum)) continue; b.giyim = g; Giydir(b, g); }
        }
        static async void Giydir(Beden b, KisiGiyimi g) { try { await b.g.Giy(g.eq, g.durum); } catch (Exception e) { Debug.LogException(e); } }

        public void Kapat()
        {
            if (_kapandi) return; if (U != null && U.uzakDesen == (Func<int, string>)Parasut) U.uzakDesen = null; S.KisiGitti -= Gitti; M.KisilerDegisti -= Kisiler; M.KamuflajDegisti -= Deger; M.KaskDegisti -= Deger; M.ArenaDegisti -= ArenaDegisti; M.SavasBasladi -= SavasBasladi; _cik.Clear(); foreach (var kv in _var) _cik.Add(kv.Key); for (int i = 0; i < _cik.Count; i++) Birak(_var[_cik[i]], true); _kapandi = true;
            foreach (var b in _bos) if (b.o != null) UnityEngine.Object.Destroy(b.o); _bos.Clear(); _sira.Clear(); _secili.Clear();
        }
    }

    /// <summary>Ölünce ya da arkadaş izlenirken kamera (web/gosterge.js kamera): izlenenin omzunun arkasından, duvara girmeden, yumuşatılarak.</summary>
    public sealed class IzlemeKamerasi
    {
        Vector3 _p; Quaternion _q = Quaternion.identity; bool _ilk = true; public void Sifirla() => _ilk = true;
        public void Kare(KameraKontrol k, AgKisi g, Vector3 yer, float fov, float dt)
        {
            float egim = Mathf.Clamp(g.Egim, -34.4f, 20f) - 6.9f; bool yat = g.Yarali || g.Durus == 2; var bas = yer + Vector3.up * (yat ? .8f : 1.6f); var Q = Quaternion.Euler(-egim, g.Yon, 0f); var of = Q * new Vector3(.5f, .3f, g.Arac >= 0 ? -5.5f : -3f); float L = of.magnitude; var d = of / L; float r = SavasDunyasi.Isin(bas, d, L); var w = bas + d * Mathf.Max(.5f, r - .25f);
            float s = _ilk ? 1f : 1f - Mathf.Exp(-dt * 8f); _ilk = false; _p = Vector3.Lerp(_p, w, s); _q = Quaternion.Slerp(_q, Q, s); k.DisaridanYaz(_p, _q, _p, _q * Vector3.forward, false, dt); if (Mathf.Abs(k.Fov - fov) > .1f) k.Fov = fov;
        }
    }
}
