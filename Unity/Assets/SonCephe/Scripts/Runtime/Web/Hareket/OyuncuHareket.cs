using System;
using SonCephe.Core;
using UnityEngine;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Yerel oyuncunun gövdesi: dokunuş, klavye ve jiroskopu OyuncuMantigi'na verir, sonucu Unity sahnesine yazar. Yer değiştirmeyi web'in çarpışma kuralları belirler (FizikDunyasi ya da haritanın kendi IHareketDunyasi'si);
    /// CharacterController gövdenin fizik dünyasındaki hacmidir (araçlar, patlama ve tetikleyiciler için) ve duruşa göre boyu değişir.
    /// Sıra: HareketYonetici Update → Kare → Animator → LateUpdate IK → kamera.
    /// </summary>
    [RequireComponent(typeof(CharacterController)), DisallowMultipleComponent]
    public sealed class OyuncuHareket : MonoBehaviour, IHareketOlay
    {
        public HareketAnimator animator; public KameraKontrol kamera;
        public OyuncuMantigi Mantik { get; private set; } public KontrolMantigi Kontrol { get; private set; } public DokunmatikGiris Dokunmatik { get; private set; } public FizikDunyasi Fizik { get; private set; } public KameraMotoru KameraM { get; private set; }
        public readonly Jiroskop jiroskop = new Jiroskop(); public HareketGovde Govde => Mantik.p; public HareketDurumu Durum { get; private set; }

        // ---- oyun ve silah tarafının her karede güncelleyebileceği hâller
        /// <summary>Silahın ve oyunun bağlamı (dürbün, el dürbünü, araç, menü). yaya, havada ve fpp burada doldurulur.</summary>
        public KontrolBaglam baglam = new KontrolBaglam { oyunda = true, durbun = "demir", fovOran = 1, buyutmeOran = 1, aracDuyar = 1 };
        public ElHali el; public SilahSinifi sinif; public bool iyilesiyor, bombaAtiyor, silahHazir, kilitli; public double enerji;
        /// <summary>Bu karede mermi çıktı: üst gövde teper (silah kolu true yapar, kare sonunda sıfırlanır).</summary>
        public bool atisOldu; /// <summary>Araçtaki yolcu elinde silahla oturuyor: üst gövde yaya gibi nişan alır, bacakları Surus kolu oturtur.</summary>
        public bool aracSilahli; /// <summary>Havan ya da obüs başında (Surus kolu): girdi yürütmez; yeri, yönü ve duruşu bu işlev yazar.</summary>
        public Func<float, HareketDurumu, HareketDurumu> tutulu; /// <summary>Tutulan gövde gemidedir: yerçekimi ve zemin hiç işlemez, yerini gemi yazar.</summary>
        public bool tutuluSabit; /// <summary>Bu karenin çubuk ve klavye girdisi (araç sürüşü okur).</summary>
        public OyuncuGirdi Girdi { get; private set; }

        public event Action<string, float> Ses; public event Action<float> Hasar; /// <summary>Ayak basışı: yer, hız (m/sn).</summary>
        public event Action<Vector3, float> Ayak; public event Action<string> Ileti; CharacterController _cc; double _t; bool _kuruldu;

        void Awake() { _cc = GetComponent<CharacterController>(); }
        void OnEnable() { HareketYonetici.OyuncuKoy(this); KontrolAyarlari.Degisti += AyarDegisti; }
        void OnDisable() { HareketYonetici.OyuncuBirak(this); KontrolAyarlari.Degisti -= AyarDegisti; if (Dokunmatik != null) Dokunmatik.motor.Hepsi(); }
        void OnApplicationFocus(bool v) { if (!v && Dokunmatik != null) { Dokunmatik.motor.Hepsi(); Kontrol.Birakti(); } }
        void AyarDegisti() { if (Kontrol != null) Kontrol.Uygula(); }

        /// <summary>dunya verilmezse Unity çarpıştırıcıları kullanılır. Haritanın su, merdiven ve korkuluk sorguları Fizik.derin/kenar/alti ile de bağlanabilir.</summary>
        public void Kur(IHareketDunyasi dunya = null)
        {
            Fizik = new FizikDunyasi { kendi = transform }; Mantik = new OyuncuMantigi(dunya ?? Fizik, this, new HareketGovde()); KameraM = new KameraMotoru(dunya as IKameraDunyasi ?? Fizik); if (dunya != null) Fizik.zemin = dunya.Zemin; var a = KontrolAyarlari.Ayar; var d = new DokunmaMotoru();
            Kontrol = new KontrolMantigi(a, Mantik, KameraM, d); Dokunmatik = new DokunmatikGiris(d, a); Mantik.Ileti += s => { var i = Ileti; if (i != null) i(s); }; Kontrol.KameraDegis += () => { baglam.fpp = !baglam.fpp; }; d.Titre += () => { if (a.vibrate) Titresim.Kisa(); };
            baglam.fpp = a.startCam == "fpp"; _kuruldu = true; Isinlan(transform.position, transform.eulerAngles.y);
        }

        /// <summary>Unity konumu ve bakılan yön (derece, Unity y açısı).</summary>
        public void Isinlan(Vector3 yer, float yon) { Mantik.Sifirla(-yer.x, yer.y, yer.z, HM.PI - yon * Mathf.Deg2Rad); Govde.pitch = 0; Govde.kok = Govde.yaw + HM.PI; KameraM.Sifirla(); if (animator != null) animator.Sifirla(); if (kamera != null) kamera.Sifirla(); Yaz(); }
        /// <summary>Sunucunun yer düzeltmesi (web/mac.js duz): yalnız yer değişir, bakış, duruş ve kamera kalır; tırmanma ve merdiven bırakılır.</summary>
        public void YerDuzelt(Vector3 yer) { var p = Govde; p.pos.x = -yer.x; p.pos.y = yer.y; p.pos.z = yer.z; p.vy = 0; Mantik.yuruyus.tir = null; if (Mantik.hal == HareketHali.Merdiven) { Mantik.merdiven.Birak(); Mantik.hal = HareketHali.Yer; } Yaz(); }
        /// <summary>Bakılan yön (Unity): nişan ve mermi buradan.</summary>
        public Vector3 Bakis => Yon(Govde.yaw, Govde.pitch);
        public static Vector3 Yon(double yaw, double pitch) { double c = Math.Cos(pitch); return new Vector3((float)(Math.Sin(yaw) * c), (float)Math.Sin(pitch), (float)(-Math.Cos(yaw) * c)); }

        internal void Kare(float dt)
        {
            if (!_kuruldu) Kur(); _t += dt; var p = Govde; baglam.havada = Mantik.hal == HareketHali.Hava; baglam.yaya = !baglam.aracta && !baglam.havada; baglam.silahElde = el == ElHali.Silah && !p.suda; Kontrol.b = baglam;
            Dokunmatik.Kare(); Vector2 tus = Dokunmatik.Klavye(Kontrol, out bool sh); jiroskop.Kare(Kontrol.ayar.gyroMode != "kapali", Kontrol.JiroAcik, dt, Kontrol);
            var g = new OyuncuGirdi { silahli = el == ElHali.Silah, bos = el != ElHali.Silah, iyi = iyilesiyor, bombaAt = bombaAtiyor, silahHazir = silahHazir, enerji = enerji, kilitli = kilitli, silahHiz = HareketHizi.Silah(sinif) }; Kontrol.Kare(dt, _t, tus.x, tus.y, sh, ref g); if (baglam.aracta) { g.cubukX = Dokunmatik.motor.cubuk.x; g.cubukY = Dokunmatik.motor.cubuk.y; g.tusX = tus.x; g.tusY = tus.y; } Girdi = g; if (tutulu != null) { g.cubukX = g.cubukY = g.tusX = g.tusY = 0; g.ates = g.nisan = false; g.kilitli = true; }
            if (!baglam.aracta && p.yasiyor && !(tutuluSabit && tutulu != null)) { Mantik.Kare(dt, _t, g); if (tutulu == null) Yaz(); }
            var d = HareketDurumu.Yerel(Mantik); if (tutulu != null) { d = tutulu(dt, d); Yaz(); } if (baglam.aracta && !aracSilahli) d.hal = GovdeHali.Arac; d.el = el; d.sinif = sinif; d.nisan = Kontrol.Nisan || el == ElHali.Silah && (g.ates || silahHazir); d.ads = Kontrol.Nisan; d.atis = atisOldu; Durum = d;
            if (animator != null) { if (animator.ik != null) animator.ik.birinciSahis = baglam.fpp; animator.Kare(d, dt); }
        }
        internal void KareSonu(float dt) { if (!_kuruldu) return; if (kamera != null) kamera.Kare(this, dt); atisOldu = false; Kontrol.KareSonu(); }

        void Yaz()
        {
            var p = Govde; if (_cc != null) { float b = p.suda ? 1.2f : p.yarali ? .7f : (float)OyuncuMantigi.Boy98[p.durus] + .1f; if (Mathf.Abs(_cc.height - b) > .001f) { _cc.height = b; _cc.radius = Mathf.Min((float)p.radius, b * .5f); _cc.center = new Vector3(0f, b * .5f + .02f, 0f); } }
            transform.SetPositionAndRotation(new Vector3(-(float)p.pos.x, (float)p.pos.y, (float)p.pos.z), Quaternion.Euler(0f, -(float)p.kok * Mathf.Rad2Deg, 0f));
        }

        /// <summary>Araçtayken kök de koltukla gider: harita, bölge uyarısı, yakındaki ayrıntılar ve vuruş yönü oyuncunun yerini kökten okur. Oturan gövde bundan sonra dünyada yazılır.</summary>
        internal void AracYeriYaz() => Yaz();

        void IHareketOlay.Ses(string ad, double s) { var o = Ses; if (o != null) o(ad, (float)s); }
        void IHareketOlay.Hasar(double n) { var o = Hasar; if (o != null) o((float)n); }
        void IHareketOlay.Ayak(Nokta p, double h) { var o = Ayak; if (o != null) o(new Vector3(-(float)p.x, (float)p.y, (float)p.z), (float)h); }
    }
}
