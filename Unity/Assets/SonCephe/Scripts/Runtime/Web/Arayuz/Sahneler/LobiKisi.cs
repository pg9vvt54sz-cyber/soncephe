using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Karakter;
using SonCephe.Web.Savas;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>
    /// Maç dışı sahnelerdeki kişi: karakter, kıyafet, silah (elde ya da sırtta), hareketler. Lobi, envanter, garaj ve RP sahnesi aynı sınıfı kullanır.
    /// Kare Update'te, SonKare animasyondan sonra (LateUpdate) çağrılır.
    /// </summary>
    public sealed class LobiKisi
    {
        /// <summary>Kişinin durduğu yer; döndürülür, köpek ve sandık da buna bağlanır.</summary>
        public readonly Transform Yer; public readonly KarakterGorunum G; public readonly LobiOynatici A = new LobiOynatici(); public readonly SilahTasiyici T = new SilahTasiyici(); readonly LobiTutus _tut = new LobiTutus();
        string _kar, _kusam, _silah = "", _hareket, _bicak; KarakterEq _eq; GiyimDurum _durum; int _s; bool _gizli, _bitti, _uyku; float _kalan, _sure, _elde = 1f, _firavun = -1f; Action<bool> _son;
        /// <summary>Karakter giyinik ve duruyor.</summary>
        public bool Hazir { get; private set; }
        public string Hareket => _hareket; public float HareketZamani => _hareket == null ? 0f : _sure - _kalan;
        /// <summary>Boş durma klibi; null: lobi duruşu.</summary>
        public string Bekleme = LobiKlipleri.Bekle; public bool SilahGizli;
        /// <summary>Bağlantısı koptu: kişi hafif kırmızı görünür.</summary>
        public bool Kopuk; bool _kirmizi; MaterialPropertyBlock _kb; static readonly List<Renderer> s_r = new List<Renderer>(); static readonly List<Material> s_m = new List<Material>(); static readonly int TabanRenk = Shader.PropertyToID("_BaseColor");
        public event Action Degisti;

        public LobiKisi(Transform ust, string ad) { Yer = new GameObject(ad).transform; Yer.SetParent(ust, false); var o = new GameObject("Karakter"); o.transform.SetParent(Yer, false); G = o.AddComponent<KarakterGorunum>(); G.SabitDuzey = 0; G.AnimatorSeyrek = false; G.MacBoyu = false; T.SirtEk = () => G.SirtEk; }

        /// <summary>Kişiyi yazar; değişmeyen parça yeniden kurulmaz. silah null: silahsız.</summary>
        public void Yaz(string kar, string kusam, string silah, string silahDeseni, string eldiven) { KarakterEq e = null; if (kusam != _kusam || _eq == null) { var k = KarakterKatalog.Hazir; if (k == null) { _ = Bekle(kar, kusam, silah, silahDeseni, eldiven); return; } e = KarakterEq.Coz(kusam ?? "", k); } _kusam = kusam; Yaz(kar, e ?? _eq, silah, silahDeseni, eldiven); }
        async Task Bekle(string kar, string kusam, string silah, string d, string e) { int s = ++_s; if (await KarakterKatalog.Yukle() != null && !_bitti && s == _s) Yaz(kar, kusam, silah, d, e); }

        public void Yaz(string kar, KarakterEq eq, string silah, string silahDeseni, string eldiven)
        {
            if (_bitti) return; var d = new GiyimDurum { lobi = true, eldiven = eldiven ?? "" }; bool yeni = kar != _kar, giy = yeni || !d.Equals(_durum) || !eq.Equals(_eq); _silah = silah ?? ""; T.Yaz(0, silah, silahDeseni ?? "");
            if (!giy) return; _kar = kar; _eq = eq; _durum = d; int s = ++_s; _ = Kur(kar, eq, d, s);
        }
        async Task Kur(string kar, KarakterEq eq, GiyimDurum d, int s)
        {
            await LobiTutus.Yukle(); if (!await A.Yukle(LobiKlipleri.Bekle) || _bitti || s != _s) return; if (Bekleme != LobiKlipleri.Bekle) await A.Yukle(Bekleme); if (_bitti || s != _s) return; var eski = G.Kok;
            if (eski != null && G.Karakter != KarakterKatalog.Hazir.KarTemiz(kar)) T.Ayir();   // eski iskelet gidiyor: silah kurtarılır
            bool ol = await G.Kur(kar, new KarakterEq(eq), d); if (_bitti || s != _s) return; if (G.Kok == null) return;
            if (G.Kok != eski) { A.Bagla(G.Animator); A.Oyna(Bekleme, 0f); _hareket = null; _tut.Kur(G); if (_uyku) G.Animator.enabled = false; } if (G.Kok != eski || !Hazir) T.Kur(G.Karakter, G.Kemik, null); T.Ele(_hareket != null && !LobiKlipleri.SilahElde(_hareket) || _bicak != null ? -1 : 0, true); T.Gizle(_gizli || SilahGizli);
            Hazir = ol || Hazir; Degisti?.Invoke();
        }

        /// <summary>Hareket yapar; sure 0: klip boyu. son: bitince (true) ya da yarıda kesilince (false) çağrılır.</summary>
        public async Task<bool> Oyna(string ad, float sure = 0f, float gecis = .2f, Action<bool> son = null)
        {
            if (!Hazir || !await A.Yukle(ad) || _bitti || !Hazir) return false; if (!A.Oyna(ad, gecis)) return false; var e = _son; _son = null; _hareket = ad; _sure = _kalan = sure > 0f ? sure : Mathf.Max(.2f, A.Sure(ad) - .12f); _son = son; _firavun = ad == "Firavun_Selami" ? 0f : -1f; T.Ele(LobiKlipleri.SilahElde(ad) && _bicak == null ? 0 : -1); e?.Invoke(false); return true;
        }
        public void Dur(float gecis = .35f) { if (_hareket == null) return; _hareket = null; if (_firavun >= 0f) G.FiravunSelami(-1f, 1f); _firavun = -1f; A.Oyna(Bekleme, gecis); T.Ele(_bicak == null ? 0 : -1); var e = _son; _son = null; e?.Invoke(_kalan <= 0f); }
        /// <summary>Elde bıçak; silah sırta gider. null: silah ele döner.</summary>
        public void Bicak(string tur, string desen) { if (tur != _bicak) { _bicak = tur; T.Ele(tur == null && (_hareket == null || LobiKlipleri.SilahElde(_hareket)) ? 0 : -1); } T.Bicak(tur != null, tur, desen ?? ""); }
        public void Bomba(bool var_, bool sis, string desen) => T.Bomba(var_, sis, desen ?? "");
        public void Goster(bool g) { if (_gizli == !g) return; _gizli = !g; G.gameObject.SetActive(g); T.Gizle(!g || SilahGizli); if (g && G.Kok != null) { A.Bagla(G.Animator); A.Oyna(Bekleme, 0f); _hareket = null; } }
        /// <summary>Sahne görünmezken canlandırma hesaplanmaz; duruş kalır.</summary>
        public void Uyut(bool u) { if (G.Animator != null) G.Animator.enabled = !u; _uyku = u; }
        public void SilahSakla(bool g) { SilahGizli = g; T.Gizle(_gizli || g); }

        float _onar = .5f;
        public void Kare(float dt)
        {
            if (!Hazir || _gizli) return; A.Kare(dt); if (_hareket != null) { _kalan -= dt; if (_firavun >= 0f) { _firavun += dt; G.FiravunSelami(_firavun, _sure); } if (_kalan <= 0f) Dur(); }
            if ((_onar -= dt) <= 0f) { _onar = .5f; T.Onar(); }
            bool elde = T.Eldeki == 0; _elde = Mathf.MoveTowards(_elde, elde ? 1f : 0f, dt / .34f);
        }
        /// <summary>Renk, giysinin kendi ayarlarının (parça başına blok) üstüne malzeme başına blokla yazılır; bağlantı gelince o bloklar kalkar.</summary>
        void Kizart()
        {
            if (!Kopuk && !_kirmizi || G.Kok == null) return; _kirmizi = Kopuk; if (_kb == null) _kb = new MaterialPropertyBlock(); G.GetComponentsInChildren(true, s_r);
            foreach (var r in s_r)
            {
                r.GetSharedMaterials(s_m); for (int i = 0; i < s_m.Count; i++)
                {
                    var m = s_m[i]; if (m == null || !m.HasProperty(TabanRenk)) continue; if (!Kopuk) { r.SetPropertyBlock(null, i); continue; }
                    r.GetPropertyBlock(_kb); var c = _kb.HasColor(TabanRenk) || _kb.HasVector(TabanRenk) ? (Color)_kb.GetVector(TabanRenk) : m.GetColor(TabanRenk).linear; _kb.SetVector(TabanRenk, new Vector4(c.r * 1.25f, c.g * .42f, c.b * .4f, c.a)); r.SetPropertyBlock(_kb, i);
                }
            }
            s_r.Clear(); s_m.Clear();
        }
        public void SonKare(float dt)
        {
            if (!Hazir || _gizli) return; Kizart(); bool dol = _hareket == "Reload_Rifle"; float t = dol ? Mathf.Clamp01(HareketZamani / Mathf.Max(.5f, _sure - .3f)) : -1f; T.Kare(dt, t, _hareket == "Fire_Rifle" ? HareketZamani % .12f : 9f); if (_silah.Length == 0 || SilahGizli || _elde <= 0f) return;
            float w = _elde * _elde * (3f - 2f * _elde), sol = dol ? Mathf.Max(1f - Mathf.Clamp01(t / .12f), Mathf.Clamp01((t - .88f) / .12f)) : 1f; _tut.Kare(_silah, w, sol);
        }
        public void Kapat() { _bitti = true; _s++; Hazir = false; A.Kapat(); T.Kapat(); if (Yer != null) UnityEngine.Object.Destroy(Yer.gameObject); }
    }
}
