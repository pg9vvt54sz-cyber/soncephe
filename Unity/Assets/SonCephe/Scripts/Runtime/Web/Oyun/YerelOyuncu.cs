using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;
using SonCephe.Web.Hareket;
using SonCephe.Web.Harita;
using SonCephe.Web.Karakter;
using SonCephe.Web.Savas;
using SonCephe.Web.Silah;
using SonCephe.Web.Surus;
using UnityEngine;

namespace SonCephe.Web.Oyun
{
    /// <summary>
    /// Yerel oyuncunun gövdesi: karakter, hareket, kamera, birinci şahıs kolu. Maç da Eğitim de bunu kurar; sunucuya gidecek durumu <see cref="DurumOku"/> verir (alanlar web/mac.js gonder ile aynı).
    /// </summary>
    public sealed class YerelOyuncu
    {
        public readonly GameObject kok; public KarakterGorunum gorunum { get; private set; } public KarakterGorunum kol { get; private set; } public OyuncuHareket hareket { get; private set; } public KameraKontrol kamera { get; private set; }
        public HaritaCarpismaKoprusu kopru { get; private set; } public KisiGiyimi giyim { get; private set; }
        KisiGiyimi _asil; SavasYonetici _savas; bool _gizli, _kamGizli, _tumGizli, _kapandi; string _canta = ""; int _kask, _kamuflaj; string _jest = ""; double _inceSon; readonly List<Renderer> _r = new List<Renderer>();
        public Vector3 Yer => kok.transform.position; public bool Gizli => _gizli;

        YerelOyuncu(GameObject g) { kok = g; }

        /// <summary>Gövdeyi kurar; karakter ya da hareket denetleyicisi yüklenemezse null döner.</summary>
        public static async Task<YerelOyuncu> Olustur(HaritaDunyasi h, HaritaCarpismaKoprusu kopru, Camera kam, KisiGiyimi g, Vector3 yer, float yon, Transform ust, Func<bool> iptal)
        {
            var o = new GameObject("Oyuncu"); o.transform.SetParent(ust, false); o.transform.SetPositionAndRotation(yer, Quaternion.Euler(0f, yon, 0f)); var y = new YerelOyuncu(o) { kopru = kopru, _asil = g, giyim = g };
            var k = o.AddComponent<KarakterGorunum>(); y.gorunum = k; k.AnimatorSeyrek = false; k.SabitDuzey = 0; k.MacBoyu = true; bool oldu = await k.Kur(g.karakter, g.eq, g.durum); if (iptal() || o == null) return null; if (!oldu || k.Animator == null) { UnityEngine.Object.Destroy(o); return null; }
            var hr = await HareketKurucu.Oyuncu(o, k.Animator, kam, kopru); if (iptal() || o == null || hr == null) return null; if (hr.animator == null) { Debug.LogError("[SonCephe] oyuncunun hareket denetleyicisi yüklenemedi: " + HareketAdlari.Adres); UnityEngine.Object.Destroy(o); return null; }
            y.hareket = hr; y.kamera = hr.kamera; kopru.kenarEk = (p, once, dt) => { var e = hr.Fizik.kenar; if (e != null) e(p, once, dt); }; HaritaCarpismaKoprusu.Merdivenler(h.Carpisma, h.Veri, hr.Mantik.merdiven.liste); hr.Fizik.derin = kopru.Derin;
            hr.Isinlan(yer, yon); k.Giyildi += y.GiyimYenilendi; if (y.kamera != null) y.kamera.GovdeGizle += y.Gizle; h.Hedef = o.transform; return y;
        }

        // ------------------------------------------------------------ silah ve birinci şahıs kolu
        public async Task SavasBagla(SavasYonetici s)
        {
            _savas = s; var o = s.oyuncuSavas; o.GovdeKur(gorunum.Karakter, gorunum.Kemik, hareket.animator.ik, gorunum.Animator, gorunum.Kok); o.tasiyici.SirtEk = () => gorunum != null ? gorunum.SirtEk : 0f; string c = giyim.eq != null ? giyim.eq[KarakterEq.Canta] : ""; s.CantaTuru = c.StartsWith("ayi", StringComparison.Ordinal) ? "ayi" : c.StartsWith("firavun", StringComparison.Ordinal) ? "firavun" : c == "turk" ? "turk" : ""; s.GiyimDegisti += Bulunan;
            var g = new GameObject("GozKolu"); g.transform.SetParent(kok.transform, false); var k = g.AddComponent<KarakterGorunum>(); k.AnimatorSeyrek = false; k.SabitDuzey = 0; k.GorusSec(KarakterGorus.Birinci); bool oldu = await k.Kur(giyim.karakter, giyim.eq, giyim.durum); if (_kapandi || k == null) { if (g != null) UnityEngine.Object.Destroy(g); return; } if (!oldu) { UnityEngine.Object.Destroy(g); return; }
            kol = k; o.goz.KolKoy(g, k.Animator, gorunum.Kok, gorunum.Animator, gorunum.Karakter); o.goz.UzunKol = u => { if (kol != null) kol.GorusSec(u ? KarakterGorus.BirinciUzunKol : KarakterGorus.Birinci); };
        }

        void Bulunan(int kask, int yelek, int canta, int kamuflaj) { string c = _savas.durum.cantaGorunum; if (c == _canta && kask == _kask && kamuflaj == _kamuflaj) return; _canta = c; _kask = kask; _kamuflaj = kamuflaj; Giydir(); }
        /// <summary>Taban kıyafet değişti (taraf, rol, ayar): bulunan parçalar üstünde kalır.</summary>
        public void GiyimYaz(KisiGiyimi g) { g.karakter = _asil.karakter; _asil = g; Giydir(); }
        async void Giydir()
        {
            var g = _asil; MacGiyimi.Bulunan(ref g, _canta, _kask, _kamuflaj); giyim = g; try { if (gorunum != null) await gorunum.Giy(g.eq, g.durum); if (!_kapandi && kol != null) await kol.Giy(g.eq, g.durum); } catch (Exception e) { Debug.LogException(e); }
        }
        void GiyimYenilendi() { if (_gizli) GizleUygula(); }

        // ------------------------------------------------------------ gövdenin görünürlüğü
        void Gizle(bool g) { _kamGizli = g; Giz(); } void Giz() { bool g = _kamGizli || _tumGizli; if (_gizli == g) return; _gizli = g; GizleUygula(); }
        /// <summary>Eldeki silahın görünürlüğünü SilahTasiyici kendisi yönetir; burada yalnız gövde, giysi ve takılar gizlenir.</summary>
        void GizleUygula()
        {
            if (gorunum == null || gorunum.Kok == null) return; gorunum.Kok.GetComponentsInChildren(true, _r); for (int i = 0; i < _r.Count; i++) { var r = _r[i]; if (r.GetComponentInParent<SilahGorunum>(true) != null || r.GetComponentInParent<EldeGorunum>(true) != null) continue; if (r.forceRenderingOff != _gizli) r.forceRenderingOff = _gizli; } _r.Clear();
        }

        // ------------------------------------------------------------ jest ve silah inceleme: ötekilere klip adıyla gider
        public bool Jest(string ad) { if (hareket.animator == null || !hareket.animator.Jest(ad)) return false; _jest = ad; return true; }
        public void InceBasladi() { if (_savas != null && _savas.oyuncuSavas.El == ElIsi.Silah) _inceSon = Time.timeAsDouble + GozVeri.InceSure; }

        string KlipAdi(OyuncuSavas o)
        {
            var M = hareket.Mantik; var p = M.p; if (M.hal == HareketHali.Hava) return M.parasut ? "Parachute" : "Freefall"; if (M.hal == HareketHali.Merdiven) return "Merdiven_Tirman"; if (p.suda) return M.yuzme.Durum(p);
            if (!p.yarali && M.yuruyus.tir == null && o != null)
            {
                var v = o.yakin.Su; if (v == Vurus.Sag) return "Knife_Attack"; if (v == Vurus.Sol) return "Knife_Slash_L"; if (v == Vurus.Agir) return "Knife_Stab"; if (o.Kaldiriyor) return "Revive_Kneel"; if (hareket.animator != null && hareket.animator.SandikVar) return "Loot_Open"; if (o.iyi.Esya != null && !hareket.baglam.aracta) return o.iyi.Esya == "enerji" ? "Icecek" : "Heal_Use"; if (Time.timeAsDouble < _inceSon) { if (o.El == ElIsi.Silah && !o.Nisan && !o.atis.Dolduruyor) return "Silah_Incele"; _inceSon = 0; }
                if (_jest.Length > 0) { if (hareket.animator.JestVar) return _jest; _jest = ""; }
            }
            return M.yuruyus.Durum(p, o == null || o.Sirtta);
        }

        /// <summary>Sunucuya bildirilecek durum (web/mac.js gonder).</summary>
        public YerelDurum DurumOku(AracYonetici arac, UcakAtlayis ucus)
        {
            var p = hareket.Govde; var M = hareket.Mantik; var o = _savas != null ? _savas.oyuncuSavas : null; double yaw = M.hal == HareketHali.Merdiven && M.merdiven.m != null ? M.merdiven.m.yaw : p.yaw; const float D = Mathf.Rad2Deg;
            var y = new YerelDurum { Yer = MacYeri.Yer, Konum = new Vector3(-(float)p.pos.x, (float)p.pos.y, (float)p.pos.z), Yon = Mathf.DeltaAngle(0f, 180f - (float)yaw * D), Egim = (float)p.pitch * D, BacakYonu = Mathf.DeltaAngle(0f, -(float)p.legYaw * D), Silah = -1, Arac = -1, Egilme = M.egil, GeceGorusu = gorunum.GeceGozlugu };
            if (o != null) o.AgYaz(ref y); y.Klip = AgTablo.KlipNo(KlipAdi(o)); if (ucus != null) ucus.DurumDoldur(ref y); if (arac != null) arac.surucu.DurumDoldur(ref y); if (y.Arac >= 0 && (y.Surucu || arac.surucu.Oturuyor)) y.Klip = AgTablo.KlipNo("Vehicle_Driver"); return y;
        }

        /// <summary>Uçakta, ölünce ve izlerken gövde ile elindekiler hiç çizilmez.</summary>
        public void TumuGizle(bool g) { _tumGizli = g; Giz(); }
        public void Kapat()
        {
            if (_kapandi) return; _kapandi = true; if (kamera != null) { kamera.GovdeGizle -= Gizle; kamera.goz = null; } if (gorunum != null) gorunum.Giyildi -= GiyimYenilendi; if (_savas != null) _savas.GiyimDegisti -= Bulunan; if (kol != null) UnityEngine.Object.Destroy(kol.gameObject); if (kok != null) UnityEngine.Object.Destroy(kok);
        }
    }
}
