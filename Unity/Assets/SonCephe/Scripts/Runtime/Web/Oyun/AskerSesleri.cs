using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;
using SonCephe.Web.Arayuz;
using SonCephe.Web.Hareket;
using SonCephe.Web.Performans;
using SonCephe.Web.Savas;
using SonCephe.Web.Ses;
using SonCephe.Web.Surus;
using UnityEngine;

namespace SonCephe.Web.Oyun
{
    /// <summary>
    /// Çanakkale'de asker sesleri (web/haykir126.js): saniyede 4 kez oyunun hâline bakar. Aynı anda tek ses çıkar; önemli olan ötekini keser, ötekiler en çok 3 sn sırada bekler.
    /// Sözler ve sıklıkları Veri/sesler.json "haykiris" bölümündedir.
    /// </summary>
    public sealed class AskerSesleri
    {
        /// <summary>Kullanıcının isteği (31.12.2026): Çanakkale'de yalnız "Düşman vuruldu" sesi kalır; ötekiler ne çalar ne yazar.</summary>
        const string Kalan = "bayilt";
        const float Adim = .25f, YaziSn = 2.6f; readonly MacSahnesi S; readonly Dictionary<string, AudioClip> _klip = new Dictionary<string, AudioClip>(); readonly Dictionary<string, double> _son = new Dictionary<string, double>(); readonly Dictionary<string, int> _sira = new Dictionary<string, int>();
        struct Bekleyen { public string t, ek; public double z; } struct Dusen { public Vector3 yer; public float r; public double son; } struct Hucum { public HavaHucumu h; public double bas; }
        readonly List<Bekleyen> _bek = new List<Bekleyen>(); readonly List<Dusen> _dus = new List<Dusen>(); readonly List<Hucum> _huc = new List<Hucum>(); AudioSource _a; bool _kapandi, _yatS, _oncVar, _oncYere, _oncDol, _gorVar; float _t; double _z, _acildi = -1, _bitti = -99, _bit, _ar, _arT, _uc, _gorZ; string _kon, _oncSilah; int _oncMermi; float _oncCan, _yur; Vector3 _gor, _ey; bool _eyVar; double _konO;

        public AskerSesleri(MacSahnesi s)
        {
            S = s; var o = new GameObject("AskerSesleri"); o.transform.SetParent(s.transform, false); _a = o.AddComponent<AudioSource>(); _a.playOnAwake = false; _a.spatialBlend = 0f; _a.priority = 40;
            var m = s.mac; m.SahraAtesi += Sahra; m.HavanAtti += Havan; m.ObusAtti += Obus; m.KirmiziBomba += Kirmizi; m.HavaHucumuBasladi += Hava; m.Isabet += Isabet; m.Oldu += Oldu; _ = Yukle();
        }
        async Task Yukle()
        {
            if (!SesVeri.Haykiris.TryGetValue(Kalan, out var d)) return; foreach (var ad in d.sesler) { if (_kapandi) return; try { var c = await Icerik.Al<AudioClip>("Ses/" + ad); if (c == null) continue; if (_kapandi) { Icerik.Birak<AudioClip>("Ses/" + ad); return; } _klip[ad] = c; } catch (Exception e) { Debug.LogException(e); } }
        }
        public void Kapat()
        {
            if (_kapandi) return; _kapandi = true; var m = S.mac; if (m != null) { m.SahraAtesi -= Sahra; m.HavanAtti -= Havan; m.ObusAtti -= Obus; m.KirmiziBomba -= Kirmizi; m.HavaHucumuBasladi -= Hava; m.Isabet -= Isabet; m.Oldu -= Oldu; } if (_a != null) { _a.Stop(); _a.clip = null; UnityEngine.Object.Destroy(_a.gameObject); } foreach (var ad in _klip.Keys) Icerik.Birak<AudioClip>("Ses/" + ad); _klip.Clear();
        }
        public void Sus() { if (_a != null) _a.Stop(); _kon = null; Sifirla(); }

        // ---- düşen mermiler
        void Ekle(Vector3 y, float r) { if (_dus.Count > 60) _dus.RemoveAt(0); _dus.Add(new Dusen { yer = y, r = r, son = _z + 12 }); }
        void Sahra(SahraMermisi o) => Ekle(o.Hedef, 16f); void Kirmizi(DusenBomba o) => Ekle(o.Konum, 26f); void Hava(HavaHucumu h) => _huc.Add(new Hucum { h = h, bas = _z - h.GecenSn });
        void Havan(HavanAtisi o) { var a = S.arac != null ? S.arac.agir : null; if (a != null && o.Kullanan != S.mac.Ben && a.MermiHedefi(o.MermiNo, out var h)) Ekle(h, 20f); } void Obus(ObusAtisi o) { var a = S.arac != null ? S.arac.agir : null; if (a != null && o.Nisanci != S.mac.Ben && a.MermiHedefi(o.MermiNo, out var h)) Ekle(h, 20f); }
        void Isabet(IsabetOlayi i) { if (i.Bayiltti) Vuruldu(); }
        // "Düşman vuruldu!": bayılmadan ölende de (mac.js olum)
        void Oldu(OlumOlayi o) { var m = S.mac; if (o.Olduren == m.Ben && o.Kisi != m.Ben && m.Uye(o.Kisi) == null) Vuruldu(); }
        void Vuruldu() { if (S.savas == null) return; var o = S.savas.oyuncuSavas; if (o.sag && !o.yarali) De("bayilt"); }

        // ---- söz
        double Son(string t, double yoksa = -999) => _son.TryGetValue(t, out double v) ? v : yoksa;
        bool De(string t, string ek = null)
        {
            if (t != Kalan || !SesVeri.Haykiris.TryGetValue(t, out var T) || _z - Son(t) < T.yine) return false; double o = T.oncelik;
            if (_kon != null && (o < 5 || o <= _konO)) { if (o >= 4 && !Sirada(t)) _bek.Add(new Bekleyen { t = t, ek = ek, z = _z }); return false; } if (o < 4 && _z - _bitti < 4.5) return false;
            _son[t] = _z; int n = T.sesler.Length, i = 0; if (n > 1) { _sira.TryGetValue(t, out i); _sira[t] = (i + 1) % n; } _kon = t; _konO = o; _bit = _z + 3.6; if (i < T.metin.Length) S.durum.DuyuruYaz("“" + T.metin[i] + "”", YaziSn);
            for (int j = _bek.Count - 1; j >= 0; j--) if (_bek[j].t == t) _bek.RemoveAt(j); if (ek != null) _bek.Add(new Bekleyen { t = ek, z = _z + 2.5 });
            if (_klip.TryGetValue(T.sesler[i], out var c) && c != null && _a != null) { _a.Stop(); _a.clip = c; _a.panStereo = T.baskasi ? UnityEngine.Random.Range(.2f, .6f) * (UnityEngine.Random.value < .5f ? -1f : 1f) : 0f; _a.volume = SesVeri.HaykirisSes * SesHavuzu.Duzey[(int)SesGrubu.Ortam]; _a.Play(); _bit = _z + c.length; }
            return true;
        }
        bool Sirada(string t) { for (int i = 0; i < _bek.Count; i++) if (_bek[i].t == t) return true; return false; }
        string Kac() { if (S.oyuncu.hareket.Govde.durus == 2) return "siper"; _yatS = !_yatS; return _yatS ? "yat" : "siper"; }
        void Sifirla() { _bek.Clear(); _oncVar = _oncYere = _gorVar = _eyVar = false; _yur = 0f; }

        public void Kare(float dt)
        {
            if ((_t += dt) < Adim || _kapandi) return; float d = Mathf.Min(1.5f, _t); _t = 0f; _z += d; if (_kon != null && _z > _bit + .6) { _kon = null; _bitti = _z; } for (int i = _dus.Count - 1; i >= 0; i--) if (_dus[i].son < _z) _dus.RemoveAt(i);
            var o = S.savas.oyuncuSavas; if (!S.Hazir || S.mac.PerdeAcik || S.mac.Sonuc != null) { Sifirla(); return; } if (o.sag && o.yarali) { if (_oncVar && !_oncYere) { _bek.Clear(); De("yardim"); } _oncVar = _oncYere = true; _gorVar = _eyVar = false; return; }
            if (_acildi < 0) _acildi = _z; /* ekran açıldı: süren maça yerden katılanda açılış sözü bu andan sayılır */ bool ucakta = S.ucak != null && S.ucak.Faz == UcusFazi.Ucak || S.mac.Baslangic != null && S.mac.Baslangic.YerdeDogma && _z - _acildi < 25; if (ucakta && _uc >= 0) { _uc += d; if (_uc > 1.5 && (_klip.ContainsKey("hk_kazamiz") || _uc > 8)) { _uc = -1; De("kazamiz"); } }
            bool on = o.sag && o.arac < 0 && !o.Havada && (S.ucak == null || S.ucak.Faz == UcusFazi.Savas) && S.mac.Faz == "savas"; if (!on) { Sifirla(); return; }
            var q = S.oyuncu.Yer; string g = o.canta.Elde; var M = o.canta.MermiAl(g); int mermi = M != null ? M.sarjor : -1; bool dol = o.atis.Dolduruyor; if (_oncYere) _oncVar = _oncYere = false; if (_arT <= 0) _arT = _z + UnityEngine.Random.Range(14f, 26f);
            if (_oncVar) { if (o.can > 0 && o.can <= 50 && _oncCan > 50) De("vuruldum"); if (g == _oncSilah && mermi == 0 && _oncMermi > 0) De("mermi"); if (dol && !_oncDol && _z - Son("mermi", -99) > 5) De("sarjor"); } _oncVar = true; _oncCan = o.can; _oncSilah = g; _oncMermi = mermi; _oncDol = dol;
            if (S.savas.bomba.YeniYakin(q, 12f)) De("bomba", Kac()); for (int i = _dus.Count - 1; i >= 0; i--) if (Uz(q, _dus[i].yer) < _dus[i].r) { _dus.RemoveAt(i); De(Kac()); }
            for (int i = _huc.Count - 1; i >= 0; i--)
            {
                var h = _huc[i]; double t = _z - h.bas; float ilk = float.MaxValue, son = 0f; foreach (var b in h.h.Mermiler) { ilk = Mathf.Min(ilk, b.AtisSn); son = Mathf.Max(son, b.AtisSn); } if (t < ilk) continue; _huc.RemoveAt(i); float u = Uz(q, h.h.Hedef); if (t < son + 6 && u < 280f) De("hava", u < 130f ? Kac() : null);
            }
            if ((_ar -= d) <= 0) { _ar = _z - Son("dusman", -99) > 28 ? .5 : 1; Ara(q); } var v = _eyVar ? q - _ey : Vector3.zero; v.y = 0f; _ey = q; _eyVar = true; float hh = v.magnitude / d;
            if (_gorVar && _z - _gorZ < 12 && hh > 1.2f && hh < 14f) { var X = _gor - q; X.y = 0f; float u = X.magnitude; _yur = u > 5f && Vector3.Dot(v, X) / (hh * d * u) > .8f ? _yur + d : 0f; if (_yur >= 1f && De("hucum")) _yur = 0f; } else _yur = 0f;
            if (_z > _arT) _arT = De("dayan") ? _z + UnityEngine.Random.Range(70f, 110f) : _z + 3;
            for (int i = _bek.Count - 1; i >= 0; i--) if (_z - _bek[i].z >= 3) _bek.RemoveAt(i); if (_kon == null && _bek.Count > 0) { int en = 0; for (int i = 1; i < _bek.Count; i++) if (SesVeri.Haykiris[_bek[i].t].oncelik > SesVeri.Haykiris[_bek[en].t].oncelik) en = i; var b = _bek[en]; _bek.RemoveAt(en); De(b.t, b.ek); }
        }
        static float Uz(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); }
        // yalnız gerçekten görülen düşman söylenir: duvar ve sis arkasındaki ele verilmez
        void Ara(Vector3 q)
        {
            var k = KareYonetici.Kamera; if (k == null) return; var kp = k.transform.position; var kf = k.transform.forward; SavasHedefi a = null, b = null; float ua = 130f, ub = 130f; var L = SavasHedefi.Hepsi;
            for (int i = 0; i < L.Count; i++) { var u = L[i]; if (u.ben || !u.dusman || !u.yasiyor || u.yarali) continue; float m = Uz(q, u.konum); if (m >= ub || Vector3.Dot((u.konum + Vector3.up * 1.2f - kp).normalized, kf) <= .8f) continue; if (m < ua) { b = a; ub = ua; a = u; ua = m; } else { b = u; ub = m; } }
            for (int i = 0; i < 2; i++) { var u = i == 0 ? a : b; if (u == null) return; var h = u.konum + Vector3.up * (u.durus == 2 ? .3f : 1.4f); if (!SavasDunyasi.Gorur(kp, h) || SisYonetici.Kapali(kp, u.konum)) continue; _gor = u.konum; _gorZ = _z; _gorVar = true; De("dusman"); return; }
        }
    }
}
