using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Arac;
using SonCephe.Web.Harita;
using SonCephe.Web.Ses;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Yardım uçağı ve paraşütle inen sandık (drop.js): yeri, saati ve içindekiler sunucudan gelir. İnince yerinden göğe kırmızı duman yükselir; içi OlumSandiklari penceresinde açılır.
    /// </summary>
    public sealed class YardimSandiklari
    {
        public sealed class Sandik
        {
            public int no; public Vector3 yer; public float yon; public double t; /// <summary>Yere indi.</summary>
            public bool indi; public OlumSandigi icerik; internal NakliyeUcagi ucak; internal bool ucakIstendi, inisSesi; internal SesDongu ses; internal GameObject g; internal Transform kutu, kubbe, ip; internal float yas, bosYas = -1f; internal bool duman; internal HaritaCarpisma.EkKutu engel; internal HaritaCarpisma engelH;
            /// <summary>Haritada görünür (web: uçak sandığı bıraktığında).</summary>
            public bool Haritada => t >= Ganimet.YardimGel; public bool Bos => icerik != null && icerik.bos;
        }
        const string MODEL = "Esya/Yardim_Sandigi"; const float DUMAN_SN = 280f; /// <summary>Sandık ve paraşütü web'dekinden büyük çizilir (kullanıcının isteği, 31.12.2026): 1,36 m yerine 2,25 m.</summary>
        public const float Buyutme = 1.65f; const int DN = 2, BN = 110;
        public readonly List<Sandik> L = new List<Sandik>(); readonly Transform _kok; readonly OlumSandiklari _sandik; GameObject _model; EfektAgi _duman; float _z; bool _kapandi;
        public event Action<string, float> Duyuru;
        public YardimSandiklari(Transform kok, OlumSandiklari sandik) { _kok = kok; _sandik = sandik; }

        public async Task Hazirla()
        {
            if (_duman != null) return; var m = await EfektAgi.MalzemeAl("YardimDumani"); var g = await Icerik.Al<GameObject>(MODEL); if (_kapandi || _duman != null || m == null || g == null) return; _model = g;
            var o = new EfektKosesi[BN * 4]; var R = new WebRastgele(77); for (int i = 0; i < BN; i++) { double a = (i + R.Al() * .6) / BN, b = R.Al(), c = R.Al(); for (int j = 0; j < 4; j++) { o[i * 4 + j] = EfektAgi.Dortgen[j]; o[i * 4 + j].d = new Vector4((float)a, (float)b, (float)c, 0f); } }
            _duman = new EfektAgi("YardimDumani", m, DN, o, _kok);
        }

        /// <summary>Uçak yolda (Mac.YardimYolda). gecen: uçuş başlayalı geçen saniye.</summary>
        public void Yolda(int no, Vector3 hedef, float yon, float gecen)
        {
            foreach (var x in L) if (x.no == no) return; var d = new Sandik { no = no, yer = hedef, yon = yon, t = Math.Max(0, gecen) }; L.Add(d);
            if (d.t < Ganimet.YardimGel + 14) UcakKur(d); if (d.t < Ganimet.YardimGel && Duyuru != null) Duyuru("Yardım uçağı geliyor · gökyüzüne bak", 3f); Yerlestir(d);
        }
        async void UcakKur(Sandik d) { d.ucakIstendi = true; d.ses = SesCalar.Dongu("ucak_motor", 0f, true, 34f); var u = await NakliyeUcagi.Olustur(_kok); if (u == null) return; if (_kapandi || !L.Contains(d) || d.t > Ganimet.YardimGel + 14) { UnityEngine.Object.Destroy(u.gameObject); return; } d.ucak = u; Yerlestir(d); }
        void KutuKur(Sandik d) { if (d.g != null || _model == null) return; d.g = UnityEngine.Object.Instantiate(_model, _kok, false); d.g.name = "YardimSandigi"; d.g.transform.localScale = Vector3.one * Buyutme; d.g.transform.rotation = Quaternion.Euler(0f, d.yon, 0f); d.kutu = WebTablo.Bul(d.g.transform, "Sandik"); d.kubbe = WebTablo.Bul(d.g.transform, "Kubbe"); d.ip = WebTablo.Bul(d.g.transform, "Ipler"); }
        void Kubbe(Sandik d, Vector3 yer, Vector3 olcek) { for (int i = 0; i < 2; i++) { var k = i == 0 ? d.kubbe : d.ip; if (k == null) continue; k.localPosition = yer; k.localScale = olcek; } }
        void KubbeSil(Sandik d) { if (d.kubbe != null) UnityEngine.Object.Destroy(d.kubbe.gameObject); if (d.ip != null) UnityEngine.Object.Destroy(d.ip.gameObject); d.kubbe = d.ip = null; }

        void Yerlestir(Sandik d)
        {
            float a = d.yon * Mathf.Deg2Rad; var f = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
            if (d.ses != null || d.ucak != null)
            {
                var p = d.yer + f * (float)((d.t - Ganimet.YardimGel) * Ganimet.YardimHiz) + Vector3.up * (float)Ganimet.YardimY; if (d.ucak != null) d.ucak.transform.SetPositionAndRotation(p, Quaternion.Euler(0f, d.yon, 0f)); if (d.ses != null) d.ses.Ayarla(p, 1.5f);
                if (d.t > Ganimet.YardimGel + 14) { if (d.ucak != null) UnityEngine.Object.Destroy(d.ucak.gameObject); if (d.ses != null) d.ses.Dur(); d.ucak = null; d.ses = null; }
            }
            if (d.indi || d.t < Ganimet.YardimGel) return; KutuKur(d); if (d.g == null) return; float t = (float)d.t, k = Mathf.Min(1f, (float)((d.t - Ganimet.YardimGel) / Ganimet.YardimIn)), ac = Mathf.Min(1f, (float)((d.t - Ganimet.YardimGel) / 1.3));
            var y = d.yer + f * ((k - 1f) * 9f) + Vector3.up * ((float)Ganimet.YardimY * (1f - k)); float sal = 1f - k * .4f, rz = Mathf.Sin(t * 1.5f) * .09f * sal, rx = Mathf.Cos(t * 1.1f) * .07f * sal; if (k >= 1f) rx = rz = 0f;
            d.g.transform.SetPositionAndRotation(y, WebKoordinat.Donus(Quaternion.AngleAxis(rx * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-d.yon, Vector3.up) * Quaternion.AngleAxis(rz * Mathf.Rad2Deg, Vector3.forward)));
            Kubbe(d, Vector3.zero, new Vector3(.15f + .85f * ac, .4f + .6f * ac, .15f + .85f * ac)); if (k >= 1f && !d.inisSesi) { d.inisSesi = true; SesCalar.Cal("carpma_metal", y, 1f, .55f, 90f, 7f); }
        }

        /// <summary>Sandık yerde (Mac.YardimIndi ya da maça dönüş). gecen: indiğinden beri geçen saniye.</summary>
        public void Indi(string id, Vector3 yer, IReadOnlyList<(string tur, int adet)> icerik, float gecen)
        {
            int.TryParse(id.Length > 1 ? id.Substring(1) : "0", out int no); Sandik d = null; foreach (var x in L) if (x.no == no) d = x; double son = Ganimet.YardimGel + Ganimet.YardimIn;
            if (d == null) L.Add(d = new Sandik { no = no, yer = yer, yon = -no * Mathf.Rad2Deg, t = son + 20 + gecen }); if (d.indi) return;
            d.t = Math.Max(d.t, son); d.indi = true; d.yer = new Vector3(yer.x, SavasDunyasi.Aktif.Zemin(yer.x, yer.z, yer.y + .3f), yer.z); d.yas = gecen; KutuKur(d);
            if (d.g != null) { OlumSandiklari.Basan(d.yer.x, d.yer.z, d.yer.y, .72f * Buyutme, .72f * Buyutme, out var egim); d.g.transform.SetPositionAndRotation(d.yer, Quaternion.FromToRotation(Vector3.up, egim) * Quaternion.Euler(0f, d.yon, 0f)); /* yamaçta bir yanı havada kalmaz */ if (d.kutu != null) { var c = d.g.AddComponent<BoxCollider>(); c.center = new Vector3(0f, .41f, 0f); c.size = new Vector3(1.44f, 1.22f, 1.44f); } if (gecen > 3f) KubbeSil(d); }
            var l = new List<(string, int)>(); foreach (var (t, n) in icerik) l.Add((OlumSandiklari.Gecer(t) ? t : null, n)); d.icerik = _sandik.Ekle(id, d.yer, "Yardım sandığı", l, "", true);
            if (gecen < DUMAN_SN && !d.Bos) { d.duman = true; SesCalar.Cal("sis_bomba", d.yer, .8f, .8f, 80f, 6f); } if (gecen < 5f && Duyuru != null) Duyuru("Yardım sandığı indi · haritadaki kırmızı işarete git", 3f);
        }

        // inen sandığın içinden geçilmez, üstüne tırmanılır, mermiyi keser
        static void Engel(Sandik d)
        {
            var h = HaritaDunyasi.Aktif != null ? HaritaDunyasi.Aktif.Carpisma : null; if (d.engelH == h) return; EngelSil(d); d.engelH = h; if (h == null) return; const double r = .70 * Buyutme; double x = -d.yer.x, z = d.yer.z;
            d.engel = new HaritaCarpisma.EkKutu { X0 = x - r, X1 = x + r, Z0 = z - r, Z1 = z + r, Y0 = d.yer.y - .3, H = d.yer.y + 1.05 * Buyutme, Mat = (byte)Mathf.Max(0, Array.IndexOf(h.MalzemeAdlari, "tahta")), Sahip = d }; h.EkleKutu(d.engel);
        }
        static void EngelSil(Sandik d) { if (d.engel != null && d.engelH != null) d.engelH.CikarKutu(d.engel); d.engel = null; d.engelH = null; }

        public void Kare(float dt)
        {
            if (L.Count == 0) return; _z = (_z + dt) % 7200f; int n = 0;
            for (int i = 0; i < L.Count; i++)
            {
                var d = L[i]; d.t += dt; if (!d.indi || d.ucak != null || d.ses != null) Yerlestir(d); if (!d.indi) continue; d.yas += dt; Engel(d);
                if (d.kubbe != null) { float k = Mathf.Min(1f, d.yas / 1.6f), a = d.yon * Mathf.Deg2Rad; Kubbe(d, new Vector3(Mathf.Sin(a) * k * 1.7f, -k * 3.9f, Mathf.Cos(a) * k * 1.7f), new Vector3(1f + k * .1f, 1f - k * .86f, 1f + k * .1f)); if (d.yas > 14f) KubbeSil(d); }
                if (!d.duman) continue; if (d.Bos && d.bosYas < 0f) d.bosYas = d.yas; float g = Mathf.Min(1f, d.yas / 5f) * Mathf.Clamp01((DUMAN_SN - d.yas) / 15f) * (d.bosYas >= 0f ? Mathf.Max(0f, 1f - (d.yas - d.bosYas) / 8f) : 1f);
                if (d.yas > DUMAN_SN || d.bosYas >= 0f && d.yas - d.bosYas > 8f) { d.duman = false; continue; } if (_duman == null || n >= DN) continue;
                var A = new Vector4(d.yer.x, d.yer.y, d.yer.z, g); for (int j = n * BN * 4, s = j + BN * 4; j < s; j++) _duman.K[j].a = A; _duman.Degisti(n++);
            }
            if (_duman == null) return; _duman.Zaman = _z; _duman.Gonder(n); _duman.Acik = n > 0;
        }
        public void Temizle() { foreach (var d in L) { EngelSil(d); if (d.ucak != null) UnityEngine.Object.Destroy(d.ucak.gameObject); if (d.ses != null) d.ses.Dur(); if (d.g != null) UnityEngine.Object.Destroy(d.g); } L.Clear(); if (_duman != null) _duman.Acik = false; }
        public void Kapat() { _kapandi = true; Temizle(); if (_duman != null) { _duman.Sil(); _duman = null; } if (_model != null) { _model = null; Icerik.Birak<GameObject>(MODEL); } }
    }
}
