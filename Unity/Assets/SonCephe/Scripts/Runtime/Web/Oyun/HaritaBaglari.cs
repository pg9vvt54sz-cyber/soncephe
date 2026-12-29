using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Ag;
using SonCephe.Web.Arayuz;
using SonCephe.Web.Harita;
using SonCephe.Web.Performans;
using SonCephe.Web.Savas;
using SonCephe.Web.Ses;
using SonCephe.Web.Surus;
using UnityEngine;

namespace SonCephe.Web.Oyun
{
    /// <summary>
    /// Haritanın canlı parçalarını maça bağlar: kapı, cam, bölge duvarı, ışık saati, ayak ve su izi, ortam sesleri. Çevrim dışında (mac null) kapı ve cam yalnız cihazda değişir.
    /// Kaynak: web/kapi50.js, cam89.js, bolgeciz.js, game.js zeminAd, adimSes, ortamSes.
    /// </summary>
    public sealed class HaritaBaglari
    {
        readonly HaritaDunyasi H; readonly SavasYonetici S; readonly YerelOyuncu Y; readonly AracYonetici A; readonly Mac M; readonly OyunDurumu D; readonly HaritaCarpismaKoprusu K;
        readonly Vector3[] _ben = new Vector3[1]; int _secili = -1; float _secT, _basT = -1f, _camT, _ortT; bool _benim, _bitti, _boguk; readonly List<int> _yol = new List<int>(16), _gidecek = new List<int>(6); readonly Dictionary<int, Vector3> _once = new Dictionary<int, Vector3>(); Vector3 _suYer, _onceYer; float _suYol, _suT; bool _suSag;
        /// <summary>Kapı düğmesi araç düğmesinin yerini almasın: araç yakındaysa kapı gösterilmez (web KAPI.dugme).</summary>
        public Func<bool> AracYakin; /// <summary>Maçın ışık saati (sn): bekleme alanında 0.</summary>
        public Func<double> Saat;
        SesDongu _ruzgar, _gunduz, _savasSesi, _parasut, _atesSesi; float[] _ates;

        public HaritaBaglari(HaritaDunyasi h, HaritaCarpismaKoprusu k, SavasYonetici s, YerelOyuncu y, AracYonetici a, Mac m, OyunDurumu d)
        {
            H = h; K = k; S = s; Y = y; A = a; M = m; D = d; _suYer = _onceYer = y.Yer; S.Zemin = Zemin; S.EylemTopla += KapiDugmesi; S.mermi.DunyaVuruldu += DunyaVuruldu; S.mermi.Gecti += MermiGecti; S.bomba.Bitti += YerelBomba; S.fuze.CevrimdisiPatladi += YerelFuze; y.hareket.Ses += SesYaz; y.hareket.Ayak += Ayak; y.hareket.Ileti += Ileti; SesCalar.Icerde = Icerde;
            if (H.Kapilar != null) { H.Kapilar.Cevrimici = m != null; H.Kapilar.Istendi += KapiIstendi; H.Kapilar.Dondu += KapiDondu; } if (H.Camlar != null) { H.Camlar.Kirildi += CamKirildi; H.Camlar.Ses += CamSesi; }
            if (H.Bilgi.Anahtar == "canakkale") _ = AtesOku(); if (M == null) return; M.TelEzildi += TelEzildi; M.KapiDegisti += KapiDegisti; M.KapilarSifirlandi += KapilarSifirlandi; M.CamKirildi += CamAgdan; M.CamlarSifirlandi += CamlarSifirlandi; M.GeriDonuldu += Yaz; M.Patladi += Patladi; M.FuzePatladi += Patladi; if (M.Baslangic != null) Yaz(M.Baslangic);
        }

        void Yaz(MacBaslangic b) { if (H.Kapilar != null && b.Kapilar != null) H.Kapilar.HepsiniYaz(b.Kapilar.Veri); if (H.Camlar != null && b.Camlar != null) H.Camlar.AgKirik(b.Camlar.Veri, true); if (b.Savas != null) Tel(b.Savas.EzilenTeller, true); }
        void TelEzildi(int[] L) => Tel(L, false); void Tel(int[] L, bool tam) { var A = H.Carpisma.Arazi; if (A != null && A.Siper != null) A.Siper.TelAl(L, tam); }

        // ------------------------------------------------------------ kapı
        bool Uygun => S.oyuncuSavas.sag && !S.oyuncuSavas.yarali && !Y.hareket.baglam.aracta && !Y.hareket.baglam.havada && !Y.hareket.Govde.suda && Y.hareket.Mantik.hal == Hareket.HareketHali.Yer;
        Vector3 Ileri { get { float a = (180f - (float)Y.hareket.Govde.yaw * Mathf.Rad2Deg) * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); } }
        void KapiDugmesi(List<EylemDugmesi> L)
        {
            _secili = -1; if (H.Kapilar == null || !Uygun || AracYakin != null && AracYakin()) return; _secili = H.Kapilar.Sec(Y.Yer, Ileri); if (_secili < 0) return; bool acik = H.Kapilar.Durum(_secili) != 0; L.Add(new EylemDugmesi { id = acik ? "kapi_kapa" : "kapi_ac", yazi = acik ? "Kapat" : "Kapıyı aç" });
        }
        /// <summary>Kapı düğmesine basıldı; kapı yoksa false.</summary>
        public bool KapiBas()
        {
            if (H.Kapilar == null || !Uygun) return false; int k = H.Kapilar.Sec(Y.Yer, Ileri); if (k < 0) return false; if (Time.unscaledTime - _basT < .18f) return true; _basT = Time.unscaledTime; _ben[0] = Y.Yer; int d = H.Kapilar.Karsit(k, Y.Yer); _benim = true; bool oldu = H.Kapilar.Iste(k, d, _ben); _benim = false; if (!oldu && d == 0) S.Duyur("Kapının ağzı dolu", 1.2f); return true;
        }
        void KapiIstendi(int no, int durum) { if (M != null) M.KapiYaz(no, durum); }
        void KapiDegisti(KapiDegisimi k) { _benim = k.Kisi == M.Ben; H_AgDurum(k.Kapi, k.Durum); _benim = false; } void H_AgDurum(int no, int d) { if (H.Kapilar != null) H.Kapilar.AgDurum(no, d); }
        void KapilarSifirlandi() { if (H.Kapilar != null) H.Kapilar.HepsiniYaz(null); }
        void KapiDondu(int no, int durum, Vector3 yer, bool metal)
        {
            if (durum == 3) { SesCalar.Cal("carpma", yer, .55f); return; } bool ben = _benim; string ad = (metal ? "kapi_metal_" : "kapi_ahsap_") + (durum != 0 ? "ac" : "kapa"); float v = (ben ? .55f : .95f) * (metal ? .9f : 1f), h = UnityEngine.Random.Range(.94f, 1.06f);
            if (ben) SesCalar.Cal(ad, v, h); else { SesCalar.Cal(ad, yer, v, h, 34f, 3f); if (M != null) D.SesYaz(new SesIzi { tur = "adim", konum = yer, siddet = 1f }); }
        }
        void DunyaVuruldu(SavasVurus v, Vector3 o, Vector3 yon) { if (!(v.sahip is KapiVeri k)) return; if (M != null) M.KapiVuruldu(k.No, o, yon); else H_AgDurum(k.No, 3); }

        // ------------------------------------------------------------ cam
        void MermiGecti(Vector3 a, Vector3 b, bool ben) { if (H.Camlar != null && (ben || M == null)) H.Camlar.Mermi(a, b, ben); }
        void CamKirildi(int no) { if (M != null) _yol.Add(no); }
        void CamSesi(Vector3 y) => SesCalar.Cal("cam_kir", y, .95f, UnityEngine.Random.Range(.94f, 1.06f), 90f);
        void CamAgdan(int[] L) { if (H.Camlar != null) H.Camlar.AgKirik(L); } void CamlarSifirlandi() { if (H.Camlar != null) H.Camlar.AgKirik(null, true); }
        void Patladi(PatlamaOlayi o) => CamPatla(o.Konum, o.Yaricap > 0f ? o.Yaricap : 8f); void YerelBomba(Vector3 y, bool sis, int atan, bool yerel) { if (!sis && M == null) CamPatla(y, 8f); } void YerelFuze(Vector3 y, int arac) => CamPatla(y, 7f);
        void CamPatla(Vector3 y, float r) { if (H.Camlar != null) H.Camlar.Patla(y, r, false); }

        // ------------------------------------------------------------ zemin, adım, ses
        bool Icerde(Vector3 p) => p.z < HaritaCarpismaKoprusu.BekZ && H != null && H.Tavan(p + Vector3.up * .3f) < p.y + 9f;
        /// <summary>Ayağın bastığı yüzey (game.js zeminAd). Kutunun üstünde kutunun malzemesi, evin içinde beton/tahta, yerde haritanın zemini.</summary>
        public string Zemin(Vector3 p)
        {
            if (p.z > HaritaCarpismaKoprusu.BekZ) return "beton"; string ad = H.Bilgi.Anahtar; if (H.Suda(p) && p.y < H.SuYuksekligi(p) + .25f) return "su"; float yer = H.Yukseklik(p.x, p.z); bool ic = Icerde(p);
            if (p.y - yer > .3f) { if (H.Isin(p + Vector3.up * .3f, Vector3.down, .8f, out var v)) switch (v.Malzeme) { case "metal": case "tahta": case "toprak": return v.Malzeme; } return ic ? "tahta" : "beton"; } if (ic) return "beton"; float x = -p.x, z = p.z;
            switch (ad)
            {
                case "ambar": return "beton"; case "arena": return Kum(x, z) ? "toprak" : "beton"; case "egitim": return EgitimBeton(x, z) ? "beton" : "toprak"; case "canakkale": return "toprak";
                default: return H.Isin(p + Vector3.up * .3f, Vector3.down, .8f, out var w) && !string.IsNullOrEmpty(w.Malzeme) && w.Malzeme != "yer" ? w.Malzeme : "cimen";
            }
        }
        static float Ab(float v) => Mathf.Abs(v);
        // web/arena.js dose
        static bool Kum(float x, float z) => !(Ab(x) < 26 && Ab(z) < 14 || Ab(x) < 42 && z > 30 && z < 38 && Ab(x) > 12 || Ab(x) > 14 && Ab(x) < 28 && Ab(z) > 14.4f && Ab(z) < 25 || Ab(x) < 2.5f && Ab(z) < 20 || Ab(x) < 12 && Ab(z) > 24 && Ab(z) < 38);
        // web/egitim.js zeminTur: pist, araç parkı, sürüş yolu, bağlantılar, masaların önü
        static bool EgitimBeton(float x, float z)
        {
            float kz = Mathf.Max(0, Ab(z + 60) - 70), d = Mathf.Sqrt((x - 122) * (x - 122) + kz * kz); return Ab(x + 150) < 12 && Ab(z) < 190 || Ab(x) < 72 && z > 86 && z < 146 || d > 36 && d < 48 || x > 72 && x < 86 && z > 96 && z < 110 || x > 78 && x < 90 && z > -10 && z < 110 || x < -72 && x > -150 && z > 104 && z < 116 || Ab(x) < 22 && z > 40 && z < 70;
        }
        void Ayak(Vector3 p, float hiz) { int tur = hiz > 6f ? 3 : hiz > 3.2f ? 2 : 1; SesCalar.Adim(p, Zemin(p), tur, true); if (H.Akis != null) H.Akis.AyakIzi(p, tur); }
        void Ileti(string s) => S.Duyur(s, 1.4f);
        void SesYaz(string ad, float v)
        {
            float h = 1f; switch (ad) { case "parasut": ad = "parasut_ac"; v = .9f; break; case "su_sicrama": h = UnityEngine.Random.Range(.95f, 1.08f); if (H.Akis != null) H.Akis.SuIzi(Y.Yer, 1.2f); break; case "su_kulac": h = v < .2f ? UnityEngine.Random.Range(.6f, .72f) : UnityEngine.Random.Range(.92f, 1.1f); break; case "tirman": h = 1.05f; break; } SesCalar.Cal(ad, v, h);
        }

        // ------------------------------------------------------------ kare
        public void Kare(float dt)
        {
            if (_bitti || H == null) return; var p = Y.Yer; bool aracta = Y.hareket.baglam.aracta, sag = S.oyuncuSavas.sag;
            if (H.Isik != null) { H.Isik.MacSn = Saat != null ? Saat() : 0; H.Isik.Havada = D.atlayis.ucakta || D.atlayis.dususte || D.atlayis.parasutte; H.Isik.Buyut = Y.kamera != null ? Mathf.Max(1f, (float)Y.kamera.buyutme) : 1f; }
            if (H.Bolge != null) { var b = D.bolge; if (b.var && p.z < HaritaCarpismaKoprusu.BekZ) H.Bolge.Goster(new Vector3(b.merkez.x, 0f, b.merkez.y), b.yaricap); else H.Bolge.Gizle(); }
            if (H.Kapilar != null && Uygun && Y.hareket.Govde.durus == 0 && MacAyarlari.Acik("otoKapi")) { var hz = (p - _onceYer) / Mathf.Max(dt, .001f); if (Y.hareket.Govde.hiz > 2.7 && hz.sqrMagnitude < 400f) { _benim = true; H.Kapilar.OtoAc(p, hz); _benim = false; } } _onceYer = p;
            if (H.Camlar != null && H.Camlar.Sayi > 0) { CamGecis(p, aracta, sag); if (_yol.Count > 0 && (_camT -= dt) <= 0f) { _camT = .06f; int n = Mathf.Min(6, _yol.Count); _gidecek.Clear(); for (int i = 0; i < n; i++) _gidecek.Add(_yol[i]); _yol.RemoveRange(0, n); M.CamKir(_gidecek); } }
            if (H.Bilgi.Buyuk && H.Akis != null) SuIzi(p, dt); if ((_ortT -= dt) <= 0f) { _ortT = .25f; Ortam(p); }
        }
        void CamGecis(Vector3 p, bool aracta, bool sag)
        {
            if (sag && !aracta && _once.TryGetValue(-1, out var o)) H.Camlar.Gecis(o, p, true, .3f); _once[-1] = p; foreach (var kv in S.Kisiler) { var u = kv.Value; if (u.Olu || u.Govde == null) continue; var q = u.Yer; if ((q - p).sqrMagnitude > 14400f) continue; if (_once.TryGetValue(kv.Key, out o)) H.Camlar.Gecis(o, q, false, .1f); _once[kv.Key] = q; }
        }
        // game.js suIz: yüzerken kulaçla, sığda adımda, dururken seyrek
        void SuIzi(Vector3 p, float dt)
        {
            float m = new Vector2(p.x - _suYer.x, p.z - _suYer.z).magnitude; _suYer = p; _suT -= dt; if (p.y > .1f || p.y < -2.1f || p.z > HaritaCarpismaKoprusu.BekZ || !H.Suda(p) || m > 3f || Y.hareket.baglam.aracta) return; bool yuz = Y.hareket.Govde.suda; _suYol += m;
            if (_suYol > (yuz ? .85f : 1.05f)) { _suYol = 0; _suT = 1.1f; var i = Ileri; float k = (_suSag = !_suSag) ? .28f : -.28f; H.Akis.SuIzi(p + new Vector3(-i.z, 0, i.x) * k + i * (yuz ? .5f : .1f), yuz ? 1f : .8f); if (!yuz) SesCalar.Cal("su_kulac", .16f, UnityEngine.Random.Range(1.15f, 1.4f)); } else if (_suT <= 0f && p.y < -.3f) { _suT = 1.3f; H.Akis.SuIzi(p, .45f); }
        }
        // game.js ortamSes; Çanakkale'de sürekli ortam sesi yoktur, oyunda gece olmadığı için gece sesi de çalmaz
        void Ortam(Vector3 p)
        {
            bool hv = D.atlayis.ucakta || D.atlayis.dususte || D.atlayis.parasutte, bek = M != null && M.Faz == "bekle", ic = Icerde(p); if (H.Bilgi.Anahtar != "canakkale")
            {
                Calsin(ref _ruzgar, "ruzgar", hv ? .3f : Y.hareket.baglam.aracta ? 0f : ic ? .06f : .14f, 1f); Calsin(ref _gunduz, "gunduz_ortam", hv ? 0f : .24f * (ic ? .4f : 1f), 1f); Calsin(ref _savasSesi, "uzak_savas", hv || bek ? 0f : .12f, 1f);
                if (ic != _boguk) { _boguk = ic; if (_ruzgar != null) _ruzgar.Boguk(ic); if (_gunduz != null) _gunduz.Boguk(ic); if (_savasSesi != null) _savasSesi.Boguk(ic); }
            }
            bool par = D.atlayis.parasutte, dus = D.atlayis.dususte; Calsin(ref _parasut, "parasut_ruzgar", par ? .4f : dus ? .7f : 0f, par ? .9f : 1.15f); AtesSesi(p, bek || p.z > HaritaCarpismaKoprusu.BekZ);
        }
        // yanan yıkıntıların yerleri [x, y, z, büyüklük] (web)
        async Task AtesOku()
        {
            const string y = "Veri/harita_canakkale_yangin"; try { var t = await Icerik.Al<TextAsset>(y); if (t == null) return; if (!_bitti) _ates = new HaritaPaketi(t.bytes).F4("ates"); Icerik.Birak<TextAsset>(y); } catch (Exception e) { Debug.LogException(e); }
        }
        void AtesSesi(Vector3 p, bool bek)
        {
            if (_ates == null) return; int en = -1; float m = 34f * 34f; if (!bek) for (int i = 0; i + 3 < _ates.Length; i += 4) { float a = -_ates[i] - p.x, b = _ates[i + 2] - p.z, d = a * a + b * b; if (d < m) { m = d; en = i; } }
            if (en < 0) { if (_atesSesi != null) _atesSesi.Ayarla(0f); return; } var yer = new Vector3(-_ates[en], _ates[en + 1] + 1f, _ates[en + 2]); if (_atesSesi == null || !_atesSesi.Caliyor) { _atesSesi = SesCalar.Dongu("ates_yanma", 0f, true, 5f, SesGrubu.Ortam); if (_atesSesi == null) return; } _atesSesi.Ayarla(yer, .7f);
        }
        static void Calsin(ref SesDongu d, string ad, float v, float hiz) { if (d == null || !d.Caliyor) { if (v <= .005f) return; d = SesCalar.Dongu(ad, 0f, false, 5f, SesGrubu.Ortam); if (d == null) return; } d.Ayarla(v, hiz); }

        public void Kapat()
        {
            if (_bitti) return; _bitti = true; if (SesCalar.Icerde == (Func<Vector3, bool>)Icerde) SesCalar.Icerde = null; if (_ruzgar != null) _ruzgar.Dur(); if (_gunduz != null) _gunduz.Dur(); if (_savasSesi != null) _savasSesi.Dur(); if (_parasut != null) _parasut.Dur(); if (_atesSesi != null) _atesSesi.Dur();
            S.EylemTopla -= KapiDugmesi; S.mermi.DunyaVuruldu -= DunyaVuruldu; S.mermi.Gecti -= MermiGecti; S.bomba.Bitti -= YerelBomba; S.fuze.CevrimdisiPatladi -= YerelFuze; if (Y.hareket != null) { Y.hareket.Ses -= SesYaz; Y.hareket.Ayak -= Ayak; Y.hareket.Ileti -= Ileti; }
            if (H != null) { if (H.Kapilar != null) { H.Kapilar.Istendi -= KapiIstendi; H.Kapilar.Dondu -= KapiDondu; } if (H.Camlar != null) { H.Camlar.Kirildi -= CamKirildi; H.Camlar.Ses -= CamSesi; } }
            if (M == null) return; M.TelEzildi -= TelEzildi; M.KapiDegisti -= KapiDegisti; M.KapilarSifirlandi -= KapilarSifirlandi; M.CamKirildi -= CamAgdan; M.CamlarSifirlandi -= CamlarSifirlandi; M.GeriDonuldu -= Yaz; M.Patladi -= Patladi; M.FuzePatladi -= Patladi;
        }
    }
}
