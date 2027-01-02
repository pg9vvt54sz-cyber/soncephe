using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using SonCephe.Web.Hareket;
using SonCephe.Web.Harita;
using SonCephe.Web.Oyun;
using UnityEngine;

namespace SonCephe.Web.Surus
{
    /// <summary>Savaş gemisi ile tünel roketatarının ortak yanı: silahı sırta alma, oyuncuyu tutma, kamera, ertelenen işler (web setTimeout), nişan halkası.</summary>
    public abstract class AgirOrtak
    {
        protected readonly AracYonetici Y; protected Mac M => Y.mac; protected OyuncuHareket O => Y.oyuncu; protected Nisan15 N => Y.nisan; internal HaritaAkisi Harita => HaritaDunyasi.Aktif != null ? HaritaDunyasi.Aktif.Akis : null;
        protected double _t0, _cikT = -1e9, _basT = -1e9, _sonY, _sonP; protected bool _basili, _sirtli; protected readonly Nokta _p = new Nokta(), _q = new Nokta(); protected readonly AgirMermi _s = new AgirMermi(); protected bool _sVar; protected float _es, _fov = 60f; internal AgirNisan _nisan;
        struct Is { public float t; public Action a; } readonly List<Is> _is = new List<Is>();
        protected AgirOrtak(AracYonetici y) { Y = y; }
        protected double Simdi => Y.simdi / 1000; protected static Vector3 U(Nokta p) => new Vector3(-(float)p.x, (float)p.y, (float)p.z); protected static Vector3 U(double x, double y, double z) => new Vector3(-(float)x, (float)y, (float)z); protected void Yazi(string s, float t) { if (Y.durum != null) Y.durum.DuyuruYaz(s, t); }
        /// <summary>Yalnız birinci şahıs maçı.</summary>
        protected bool Fpp => Y.agir != null && Y.agir.yalnizFpp; protected Action<bool> Sirtla => Y.agir != null ? Y.agir.sirtla : null; protected bool Sirtta => Y.agir == null || Y.agir.sirtta == null || Y.agir.sirtta();
        protected void Sonra(float sn, Action a) { if (sn <= 0f) a(); else _is.Add(new Is { t = sn, a = a }); }
        protected void Isler(float dt) { for (int i = _is.Count - 1; i >= 0; i--) { var s = _is[i]; s.t -= dt; if (s.t > 0f) _is[i] = s; else { _is.RemoveAt(i); s.a(); } } }
        protected void IsleriSil() => _is.Clear();

        protected void Basla(Func<float, HareketDurumu, HareketDurumu> tut, bool sabit)
        {
            _t0 = Simdi; _basili = O.Kontrol.Ates; _sVar = false; _sirtli = Sirtta; if (!_sirtli && Sirtla != null) Sirtla(true); O.Kontrol.Birakti(); O.Govde.durus = 0; _fov = O.kamera != null ? O.kamera.Fov : 60f; if (O.kamera != null) O.kamera.disKamera = true; if (_nisan == null) _nisan = new AgirNisan(Y.transform); O.tutulu = tut; O.tutuluSabit = sabit; Y.gostergeT = 0f;
        }
        protected void Bitir(bool geri)
        {
            _cikT = Simdi; N.Kapat(); if (_nisan != null) _nisan.Gizle(); O.tutulu = null; O.tutuluSabit = false; if (O.kamera != null) O.kamera.disKamera = false; Y.surucu.oturus.BasGizle(false); O.KameraM.Sifirla(); if (geri && !_sirtli && Sirtla != null) Sirtla(false); if (Y.durum != null) Y.durum.havan = default; Y.gostergeT = 0f;
        }
        protected void Koy(Vector3 p, Quaternion q, double fov, bool gizli, float dt) { var K = O.kamera; if (K == null) return; _fov = (float)fov; K.Fov = _fov; K.DisaridanYaz(p, q, p, q * Vector3.forward, gizli, dt); }
        protected float Isin(Vector3 o, Vector3 d, float en) => (float)Math.Min(en, Y.dunya.Isin(-o.x, o.y, o.z, -d.x, d.y, d.z, en));
        protected float Uzak => O.kamera != null ? O.kamera.Kamera.farClipPlane : 1000f;
        /// <summary>Çizim sınırının ötesindeki nokta aynı doğrultuda sınırın içine alınır; dönen oran büyüklüğü de küçültür (kurulu56.js icine).</summary>
        protected float Icine(ref Vector3 v) { var c = SurusEfekt.KameraYeri; float u = Vector3.Distance(v, c), en = Uzak * .82f; if (u <= en) return 1f; v = c + (v - c) * (en / u); return en / u; }
        /// <summary>Merminin düşeceği yerin halkası; işaretin duracağı yeri döndürür.</summary>
        protected Vector3 Halka(double yaricap, float dt) { var h = U(_s.tx, _s.ty + .2, _s.tz); float or = Icine(ref h), uz = _nisan.Halka(h, SurusEfekt.KameraYeri, _fov, (float)yaricap * or, dt); return h + Vector3.up * (uz * .012f + 1f); }
        /// <summary>Kameranın yükselişi: namlunun açısı, düşeceği yer görüşten çıkmayacak biçimde.</summary>
        protected double Yukselis(Vector3 kam, double e) => _sVar ? N.Egim(e, Math.Atan2(_s.ty - kam.y, HM.Boy(-_s.tx - kam.x, _s.tz - kam.z))) : e;
        protected void Sil_() { IsleriSil(); if (_nisan != null) _nisan.Sil(); _nisan = null; }
    }
}
