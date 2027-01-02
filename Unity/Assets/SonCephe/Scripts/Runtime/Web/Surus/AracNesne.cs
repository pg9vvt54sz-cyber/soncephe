using System;
using SonCephe.Web.Ag;
using SonCephe.Web.Arac;
using SonCephe.Web.Hareket;
using SonCephe.Web.Ses;
using UnityEngine;

namespace SonCephe.Web.Surus
{
    /// <summary>Maçtaki bir araç: sürüş durumu, ağ kaydı, görünümü, sesi ve dumanları. AracYonetici sürer; kendi Update'i yoktur.</summary>
    public sealed class AracNesne
    {
        public const float Kur_ = 520f, Birak_ = 620f; // görünüm bu uzaklıkta yüklenir ve bırakılır (web 500 m'de gizler)
        public readonly AracDurum d = new AracDurum(); public MacAraci ag; public AracGorunum gor;
        /// <summary>Koltuk sırasıyla oturan kişinin maç numarası; boşsa −1.</summary>
        public int[] kisi = Array.Empty<int>(); public bool dolu;
        /// <summary>Taramalının kapağı 0–1 ve nişancının çıkışı 0–1 (tarama83.js).</summary>
        public float kapak, cik; public float kapakT;
        internal string istenen; internal bool yukleniyor; internal double sesDur, duranSn; internal int uyku; internal float enkazSn, dumanT, sesIzT, tozT, egzozT, izT, surTozT; internal bool topToz, surTozSag, bendeydi;
        internal readonly YerIzleri.Uc solUc = new YerIzleri.Uc(), sagUc = new YerIzleri.Uc();
        MotorSesi _motor; SesDongu _ses, _palet, _yol; string _sesGor; Transform _ust; bool _bitti;

        public int No => d.no; public Vector3 Konum => new Vector3(-(float)d.pos.x, (float)d.pos.y, (float)d.pos.z); public Quaternion Donus => Quaternion.Euler(0f, -(float)d.yaw * Mathf.Rad2Deg, 0f);
        public bool Bozuk => d.bozuk;
        internal AracNesne(int no, string ad, string gorunum, Transform ust) { _ust = ust; d.no = no; d.Kur(ad, gorunum); istenen = d.gor; kisi = new int[Math.Max(1, d.bil != null ? d.bil.koltuk.Length : 1)]; for (int i = 0; i < kisi.Length; i++) kisi[i] = -1; }

        /// <summary>Görünüm değişimi (arac.js gorunum): yeni model inene kadar eskisi kalır.</summary>
        public void Gorunum(string g) { if (string.IsNullOrEmpty(g) || istenen == g || AracVeri.Bul(g) == null) return; istenen = g; _sonra = 0f; if (gor != null) Yukle(); else d.Kur(d.ad, g); }

        float _sonra;
        internal async void Yukle()
        {
            if (yukleniyor || _bitti || Time.unscaledTime < _sonra) return; var b = AracVeri.Bul(istenen); if (b == null || !b.Modeli) return; yukleniyor = true;
            while (!_bitti && (gor == null || gor.Bilgi.id != istenen))
            {
                string id = istenen; AracGorunum y = null; try { y = await AracGorunum.Olustur(id, _ust); } catch (Exception e) { Debug.LogException(e); } if (y == null) { _sonra = Time.unscaledTime + 10f; break; } // yüklenemeyen model her karede değil, 10 sn sonra yeniden denenir
                if (_bitti || id != istenen) { UnityEngine.Object.Destroy(y.gameObject); continue; }
                bool ic = gor != null && gor.Iceride; if (gor != null) UnityEngine.Object.Destroy(gor.gameObject); gor = y; if (d.gor != id) { double can = d.canM; d.Kur(d.ad, id); d.canM = can; KaraSurus.LastikGor(d); } y.transform.SetPositionAndRotation(Konum, Donus); if (d.bozuk) y.EnkazYap(); else if (ic) y.Icine(true);
            }
            yukleniyor = false;
        }
        internal void GorunumBirak() { if (gor != null) UnityEngine.Object.Destroy(gor.gameObject); gor = null; }

        readonly float[] _kapi = new float[4]; readonly int[] _kapiKare = new int[4]; bool _kapiAcik;
        /// <summary>Binen ya da inen her karede yazar (açı, radyan); yazan kalmayınca kapı kendisi kapanır.</summary>
        internal void KapiAc(int i, float a) { if (i < 0 || i > 3) return; _kapi[i] = a; _kapiKare[i] = Time.frameCount; _kapiAcik = true; if (gor != null) gor.KapiKoy(_kapi); }
        void KapiKare(float dt) { if (!_kapiAcik) return; bool ac = false; for (int i = 0; i < 4; i++) { if (_kapi[i] != 0f && Time.frameCount > _kapiKare[i] + 1) _kapi[i] = Mathf.MoveTowards(_kapi[i], 0f, dt * 4f); ac |= _kapi[i] > 0f; } _kapiAcik = ac; gor.KapiKoy(_kapi); }
        /// <summary>Hesaplanan pozu görünüme yazar.</summary>
        internal void Ciz(float dt)
        {
            if (gor == null) return; gor.transform.SetPositionAndRotation(Konum, Donus); if (gor.Enkaz) { if (d.Hava) EnkazEgim(); return; } gor.Poz(d, dt); KapiKare(dt);
            if (d.bil.makineli) { bool ac = kapakT > 0f || kisi.Length > 1 && kisi[1] >= 0; if (kapakT > 0f) kapakT -= dt; float h = ac ? 1f : 0f, e = Mathf.MoveTowards(kapak, h, dt / .7f); if (e != kapak) { kapak = e; gor.KapakKoy(kapak); } }
        }
        // düşmüş hava aracı yana yatık durur (hava51.js patla)
        void EnkazEgim() { var y = gor.Yatma; if (y == null) return; float cg = (float)HavaSurus.AgirlikY(d); y.localRotation = Quaternion.AngleAxis(-(float)d.pi * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)d.ro * Mathf.Rad2Deg, Vector3.forward); var m = new Vector3(0f, cg, 0f); y.localPosition = m - y.localRotation * m; }

        // ---- sesler
        internal void SesSus() { if (_motor != null) { _motor.Dur(); _motor = null; } if (_ses != null) { _ses.Dur(); _ses = null; } if (_palet != null) { _palet.Dur(); _palet = null; } if (_yol != null) { _yol.Dur(); _yol = null; } }
        /// <summary>Motor sesi (arac.js A.ses, tank52.js K.ses, hava51.js H.ses). gaz: 0–1; surucu: direksiyonda biri var.</summary>
        internal void SesKare(float dt, double gaz, bool ben, bool iceride, bool surucu, float uzak)
        {
            if (_sesGor != d.gor) { SesSus(); _sesGor = d.gor; } var yer = Konum; if (d.bozuk || d.bil == null) { SesSus(); return; }
            if (d.Hava)
            {
                MotorDevri.Hava(d, ben, out double s, out double p); if (d.rot < .03) { if (_ses != null) { _ses.Dur(); _ses = null; } return; } if (uzak > 520f && !ben) { if (_ses != null) _ses.Ayarla(yer, 0f); return; }
                if (_ses == null || !_ses.Caliyor) _ses = SesCalar.Dongu(d.bil.ses, 0f, true, HavaRef(d.bil)); if (_ses != null) _ses.Ayarla(yer, (float)s, (float)p); return;
            }
            if (!surucu || !ben && uzak > 420f) { if (_motor != null || _ses != null) { sesDur += dt; if (_motor != null) _motor.Ayarla(yer, 0f, .5f, 0f); if (_ses != null) _ses.Ayarla(yer, 0f); if (_palet != null) _palet.Ayarla(yer, 0f); if (_yol != null) _yol.Ayarla(yer, 0f); if (sesDur > 1.0) SesSus(); } return; } sesDur = 0;
            if (d.Siper)
            {
                MotorDevri.Tank(d, dt, gaz, ben, iceride, out double s, out double p, out double pp, out double ps); if (_ses == null || !_ses.Caliyor) _ses = SesCalar.Dongu(d.bil.makineli ? "motor_sipertankimg" : "siper_motor", 0f, true, 13f); if (_palet == null || !_palet.Caliyor) _palet = SesCalar.Dongu("siper_palet", 0f, true, 11f);
                if (_ses != null) _ses.Ayarla(yer, (float)s, (float)p); if (_palet != null) _palet.Ayarla(yer, (float)ps, (float)pp); return;
            }
            var aile = AracVeri.Motor(d.bil.motorAile); MotorDevri.Kara(d, dt, gaz, aile != null ? aile.vites : 5, ben); if (_motor == null || !_motor.Caliyor) _motor = SesCalar.Motor(d.bil); if (_motor != null) { _motor.ben = ben; _motor.Ayarla(yer, 1f, (float)d.devir, (float)d.yuk); }
            // yol ve rüzgâr: hızla artar, havadayken kesilir
            float hz = Mathf.Abs((float)d.speed), yv = d.havaT > .12 ? 0f : Mathf.Clamp01((hz - 2f) / 24f); if (_yol == null || !_yol.Caliyor) { if (yv > .02f && uzak < 90f) _yol = SesCalar.Dongu("arac_yol", 0f, true, 7f, SonCephe.Web.Performans.SesGrubu.Arac); } else _yol.Ayarla(yer, (ben ? .42f : .30f) * yv * (.35f + .65f * yv), .72f + .5f * yv);
        }
        static float HavaRef(AracBilgi b) => b.hava == 1 ? 26f : b.jet ? 60f : 20f;

        internal void Sil() { _bitti = true; SesSus(); GorunumBirak(); }
    }
}
