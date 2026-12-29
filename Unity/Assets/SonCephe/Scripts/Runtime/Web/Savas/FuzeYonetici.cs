using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Hareket;
using SonCephe.Web.Performans;
using SonCephe.Web.Ses;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Omuz füzesi (fuzeatar52.js): uçan füzeler, duman izi, alevi, ıslığı; araçtakine kilit ve füze uyarısı. Çevrim içinde patlama yeri sunucudan gelir, buradaki uçuş aynı güdümü izleyen görüntüdür.
    /// </summary>
    public sealed class FuzeYonetici
    {
        sealed class Fuze { public int no, atan, hedef, sira, n; public bool ben, gizli; public Vector3 x, d; public float t, izT, bek; public GameObject g; public SesDongu ses; }
        const int FN = 5, PN = 44, KN = 8; const string MODEL = "Silah/Fuze_Ucan";
        /// <summary>Kendi füzesinin numarası sunucudan gelene kadar bu değerdedir.</summary>
        const int BEKLE = int.MinValue;
        readonly List<Fuze> _l = new List<Fuze>(); readonly Transform _kok; EfektAgi _iz, _alev; GameObject _model; float _z = 1f, _bos; int _sira; bool _kapandi;
        /// <summary>Çevrim dışında füze bitti: yer, çarptığı araç (−1 yok), bir yere değdi mi.</summary>
        public event Action<Vector3, int> CevrimdisiPatladi;
        public KameraKontrol Kamera; public bool Cevrimici;
        /// <summary>0 yok, 1 "FÜZE KİLİTLENDİ", 2 "FÜZE GELİYOR".</summary>
        public int Uyari { get; private set; }
        float _uyT, _uyB; public int Sayi => _l.Count;

        public FuzeYonetici(Transform kok) { _kok = kok; }
        public async Task Hazirla()
        {
            if (_iz != null) return; var m = await EfektAgi.MalzemeAl("FuzeIzi"); var s = await EfektAgi.MalzemeAl("Serit"); var g = await Icerik.Al<GameObject>(MODEL); if (_kapandi || _iz != null || m == null || s == null || g == null) return;
            var sab = new EfektKosesi[PN * 2]; var u = new int[(PN - 1) * 6]; for (int i = 0, n = 0; i < PN - 1; i++) { int o = i * 2; u[n++] = o; u[n++] = o + 1; u[n++] = o + 2; u[n++] = o + 1; u[n++] = o + 3; u[n++] = o + 2; }
            _iz = new EfektAgi("FuzeIzi", m, FN, sab, _kok, u); _iz.Bosalt(); _alev = new EfektAgi("FuzeAlevi", s, FN * KN, EfektAgi.Dortgen, _kok); _alev.Malzeme.SetFloat("_Hedef", 1f); _model = g; HavuzYonetici.Isit(g, 1, FN + 1);
        }

        // ------------------------------------------------------------------ atış
        /// <summary>Namluda kısa parlama, arkadan duman ve toz; yakındakinin kamerası sarsılır.</summary>
        public void AtisGor(Vector3 o, Vector3 d, bool ben)
        {
            var ar = o - d * 1.5f; if (ben) SesCalar.Cal("fuze_atis", .95f, 1.02f); else SesCalar.Cal("fuze_atis", o, 1.3f, .98f, 420f, 20f);
            EfektYonetici.Parlama(o + d * .3f, .9f, .1f, 3f); EfektYonetici.Parlama(ar, ben ? .55f : 1.5f, ben ? .09f : .13f, 3f); var c = new Color32(0xb9, 0xae, 0x9c, 255);
            for (int i = 0; i < 6; i++) EfektYonetici.DumanAt(ar - d * (.35f + i * .55f) + new Vector3((UnityEngine.Random.value - .5f) * .3f, -.05f * i, (UnityEngine.Random.value - .5f) * .3f), .5f + i * .16f, .8f + i * .14f, c, 1.7f, .35f, (.75f + i * .1f) * (ben ? .4f : 1f));
            if (Kamera == null) return; float u = Vector3.Distance(o, Kamera.transform.position); if (u < 14f) Kamera.Sars(.34f * (1f - u / 14f), .28f);
        }
        /// <summary>Kendi atışı: görüntüsüyle birlikte uçurur. hedef: kilitli araç, −1 yok.</summary>
        public void BenAttim(Vector3 o, Vector3 d, int hedef) { AtisGor(o, d, true); Ekle(Cevrimici ? BEKLE : -1, -1, o, d, hedef, true); }
        /// <summary>Sunucudan atış (Mac.FuzeAtildi). ben: atan benim; o zaman yalnız numarası yazılır.</summary>
        public void Atildi(int no, int atan, Vector3 o, Vector3 d, int hedef, bool ben)
        {
            if (ben) { for (int i = 0; i < _l.Count; i++) if (_l[i].ben && _l[i].no == BEKLE) { _l[i].no = no; _l[i].hedef = hedef; return; } return; }
            d.Normalize(); if (Kamera == null || Vector3.Distance(o, Kamera.transform.position) < 520f) AtisGor(o, d, false); Ekle(no, atan, o, d, hedef, false);
        }
        /// <summary>Sunucudan patlama (Mac.FuzePatladi).</summary>
        public void Patladi(int no, Vector3 yer, float yaricap)
        {
            for (int i = _l.Count - 1; i >= 0; i--) if (_l[i].no == no) { _l[i].x = yer; IzEkle(_l[i]); Sil(i); break; }
            EfektYonetici.Patlama(yer, yaricap > 0f ? yaricap : SilahVeri.Fuze.yaricap, Kamera != null && Vector3.Distance(yer, Kamera.transform.position) < 70f ? 4 : 1);
        }

        void Ekle(int no, int atan, Vector3 o, Vector3 d, int hedef, bool ben)
        {
            if (_iz == null) return; int y = _sira = (_sira + 1) % FN; for (int i = _l.Count - 1; i >= 0; i--) if (_l[i].sira == y) Sil(i);
            var m = new Fuze { no = no, atan = atan, hedef = hedef, sira = y, x = o, d = d, ben = ben }; m.g = HavuzYonetici.Al(_model, o, Quaternion.LookRotation(d), 0f, _kok); _l.Add(m);
            for (int j = y * PN * 2, s = j + PN * 2; j < s; j++) _iz.K[j].a = new Vector4(0f, 0f, 0f, -9f);
            IzEkle(m); _iz.Acik = true; m.ses = SesCalar.Dongu("fuze_islik", .7f, true, 14f); if (m.ses != null) m.ses.Ayarla(o, .7f, 1.1f);
        }
        // şeride nokta: doluysa en eskisi düşer; boş noktalar son noktaya yapışık durur
        void IzEkle(Fuze m)
        {
            var K = _iz.K; int o = m.sira * PN * 2; if (m.n >= PN) { Array.Copy(K, o + 2, K, o, (PN - 1) * 2); m.n = PN - 1; }
            var a = new Vector4(m.x.x, m.x.y, m.x.z, _z); for (int i = m.n; i < PN; i++) for (int s = 0; s < 2; s++) { ref var k = ref K[o + i * 2 + s]; k.a = a; k.b = new Vector4(m.d.x, m.d.y, m.d.z, s == 1 ? 1f : -1f); }
            m.n++; _iz.Degisti(m.sira);
        }
        void Sil(int i) { var m = _l[i]; _l.RemoveAt(i); if (m.g != null) HavuzYonetici.Birak(m.g); m.g = null; if (m.ses != null) m.ses.Dur(); m.ses = null; AlevGizle(m.sira); }
        void AlevGizle(int y) { for (int i = y * KN; i < (y + 1) * KN; i++) _alev.Yaz(i, default, default, default, default); }

        public void Kare(float dt)
        {
            if (_iz == null) return; _z += dt;
            for (int i = _l.Count - 1; i >= 0; i--)
            {
                var m = _l[i]; m.t += dt; if (m.gizli) { m.bek += dt; if (m.ses != null) m.ses.Ayarla(m.x, 0f); if (m.bek > 1f) Sil(i); continue; }
                if (SavasAraclari.Orta(m.hedef, out var h)) m.d = FuzeMotoru.Gudum(m.d, m.x, h, dt);
                float L = SilahVeri.Fuze.hiz * dt, r = SavasDunyasi.Isin(m.x, m.d, L), at = L; int arac = -1; bool ar = m.t > .05f && SavasAraclari.Isin(m.x, m.d, L, -1, out at, out arac, out _);
                m.x += m.d * Mathf.Min(r, ar ? at : L); bool bit = r < L || ar || m.x.y < SavasDunyasi.Aktif.Zemin(m.x.x, m.x.z, m.x.y + 1.5f);
                var q = Quaternion.LookRotation(m.d); if (m.g != null) m.g.transform.SetPositionAndRotation(m.x, q); Alev(m, q); if ((m.izT -= dt) <= 0f) { m.izT = .04f; IzEkle(m); } if (m.ses != null) m.ses.Ayarla(m.x, .8f, 1.1f);
                if (!bit && m.t <= SilahVeri.Fuze.omur) continue;
                IzEkle(m); if (Cevrimici) { m.gizli = true; if (m.g != null) m.g.SetActive(false); AlevGizle(m.sira); continue; }   // çevrim içinde patlama sunucudan gelir
                var v = m.x; Sil(i); if (bit) { EfektYonetici.Patlama(v, SilahVeri.Fuze.yaricap, 4); if (CevrimdisiPatladi != null) CevrimdisiPatladi(v, ar ? arac : -1); }
            }
            _iz.Zaman = _z; _iz.Gonder(); _alev.Gonder(); _alev.Acik = _l.Count > 0; if (_l.Count > 0) _bos = 0f; else if (_iz.Acik && (_bos += dt) > 2.6f) { _iz.Acik = false; _bos = 0f; _z = 1f; _iz.Bosalt(); }
            if (_uyT > 0f) { _uyT -= dt; if ((_uyB -= dt) <= 0f) { _uyB = Uyari == 2 ? .16f : .42f; SesCalar.Cal("fuze_bip", .6f, Uyari == 2 ? 1.9f : 1.35f); } if (_uyT <= 0f) UyariYaz(0); }
        }
        // web: ConeGeometry(.07, .9, 8) arkaya bakar, boyu her karede .8–1,3 kat titrer
        void Alev(Fuze m, Quaternion q)
        {
            float k = .8f + UnityEngine.Random.value * .5f; Vector4 c = ((Color)new Color32(0xff, 0xb3, 0x5a, 255)).linear; c.w = .85f; Vector4 uc = m.x + q * new Vector3(0f, 0f, -1.4f * k); uc.w = 0f;
            for (int i = 0; i < KN; i++)
            {
                int j = (m.sira * KN + i) * 4; float a = i * Mathf.PI * 2f / KN, b = (i + 1) * Mathf.PI * 2f / KN; Vector4 A = m.x + q * new Vector3(Mathf.Cos(a) * .07f, Mathf.Sin(a) * .07f, -.5f * k), B = m.x + q * new Vector3(Mathf.Cos(b) * .07f, Mathf.Sin(b) * .07f, -.5f * k); A.w = B.w = 0f;
                _alev.K[j].a = A; _alev.K[j + 1].a = B; _alev.K[j + 2].a = uc; _alev.K[j + 3].a = uc; for (int s = 0; s < 4; s++) _alev.K[j + s].b = c; _alev.Degisti(m.sira * KN + i);
            }
        }

        /// <summary>Araçtakine uyarı (Mac.FuzeUyarisi): 6 sn; "füze geliyor" "kilitlendi"nin üstündedir. Araçtan inince 0 yazılır.</summary>
        public void UyariYaz(int s) { if (s == 1 && Uyari == 2 && _uyT > 0f) return; if (s != Uyari) _uyB = 0f; Uyari = s; _uyT = s > 0 ? 6f : 0f; }
        public void Temizle() { for (int i = _l.Count - 1; i >= 0; i--) Sil(i); if (_iz != null) { _iz.Acik = _alev.Acik = false; } UyariYaz(0); }
        public void Kapat() { _kapandi = true; Temizle(); if (_iz != null) { _iz.Sil(); _alev.Sil(); _iz = _alev = null; } if (_model != null) { _model = null; Icerik.Birak<GameObject>(MODEL); } }
    }
}
