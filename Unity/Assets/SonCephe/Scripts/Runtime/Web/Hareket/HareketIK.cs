using SonCephe.Core;
using SonCephe.Web.Arayuz.Sahneler;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Hareket
{
    /// <summary>
    /// Animator pozunun üstüne son düzeltmeler (LateUpdate, HareketYonetici sırayla çağırır): üst gövdenin bakışa ve eğilmeye uyması, silahın nişan çizgisine gelmesi, duvarda geri çekilmesi, sol elin kundakta, ayakların zeminde kalması.
    /// İki kemikli çözüm klibin diz ve dirsek düzlemini korur: diz ters dönmez, titremez. OnAnimatorIK yerine bu kullanılır, çünkü sıra (gövde → sağ el → silah → sol el → ayak) ve seyrek güncellenen Animator burada denetlenir.
    /// Silahın Transform'ları dışarıdan gelir (SilahGorunum.Namlu, SolEl); silah sağ ele bağlı olduğu için sağ el hep kabzadadır.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HareketIK : MonoBehaviour
    {
        /// <summary>Yerel oyuncu: her karede tam ayrıntı.</summary>
        public bool yerel; /// <summary>Kendi gözünden bakıyor: gövde basamakta yükseltilmez, göz oynamaz.</summary>
        public bool birinciSahis; HareketAnimator _a; Transform _govde;
        /// <summary>Namlu ucu (ileri: atış yönü) ve sol bileğin silahtaki yeri. Silah değişince SilahKoy.</summary>
        public Transform namlu, solEl;
        const int Hips = 0, Spine = 1, Chest = 2, Upper = 3, Neck = 4, Head = 5, SolKol = 6, SagKol = 9, SolBacak = 12, SagBacak = 15, N = 20; // 18, 19: köprücükler
        static readonly HumanBodyBones[] Kemikler = { HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.UpperChest, HumanBodyBones.Neck, HumanBodyBones.Head, HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, HumanBodyBones.LeftShoulder, HumanBodyBones.RightShoulder };
        readonly Transform[] _k = new Transform[N]; readonly Quaternion[] _ham = new Quaternion[N], _yaz = new Quaternion[N]; Vector3 _hamP, _yazP; bool _var, _hazir; int _omurga; float _taban; readonly Vector3[] _diz = new Vector3[2];
        readonly float[] _ay = new float[2]; readonly Vector3[] _nr = { Vector3.up, Vector3.up }; float _pel, _cek, _solPay; static readonly RaycastHit[] s_H = new RaycastHit[4];

        internal void Kur(HareketAnimator a)
        {
            _a = a; _govde = a.transform; _hazir = false; var A = a.Anim; if (A == null || !A.isHuman) return; for (int i = 0; i < N; i++) _k[i] = A.GetBoneTransform(Kemikler[i]);
            for (int i = 0; i < N; i++) if (_k[i] == null && i != Chest && i != Upper && i != Neck && i < 18) return; for (int i = 0; i < 2; i++) { int b = i == 0 ? SolBacak : SagBacak; _diz[i] = Quaternion.Inverse(_k[b].rotation) * _govde.right; } _omurga = 1 + (_k[Chest] != null ? 1 : 0) + (_k[Upper] != null ? 1 : 0); _hazir = true; _var = false; _zip = 0f; _yuz = _k[Head].Find("Yuva_Kafa"); _taban = A.leftFeetBottomHeight;
        }
        /// <summary>Silah değişince. silah verilirse tutuş web'deki duruşlardan hesaplanır (LobiTutus.Mac); null: silah yok.</summary>
        public void SilahKoy(Transform namluUcu, Transform solElYeri, SilahBilgi silah = null) { namlu = namluUcu; solEl = solElYeri; _cek = 0f; _silah = silah; _tutus = silah != null ? TutusVeri.Bul(_kar, silah.id) : null; if (_tutus != null && _tutus.sag == null) _tutus = null; _atisT = 9f; _silT = null; }
        /// <summary>Silahın kökü ve eldeki yerel yeri: bilek gevşeyince silah elin içinde ters yönde düzeltilir (LobiTutus.SilahEk…).</summary>
        public void SilahKok(Transform kok) { _silT = kok; _silP = kok.localPosition; _silQ = kok.localRotation; _silEk = false; } Transform _silT; Vector3 _silP; Quaternion _silQ; bool _silEk;
        void SilahEkle(bool tut)
        {
            if (_silT == null) return; if (!tut) { if (_silEk) { _silT.localPosition = _silP; _silT.localRotation = _silQ; _silEk = false; } return; } 
            var c = _tut.SilahEkDonus; float s = Mathf.Max(1e-4f, _silT.parent.lossyScale.x); _silT.localRotation = c * _silQ; _silT.localPosition = c * _silP + _tut.SilahEkYer / s; _silEk = true;
        }
        /// <summary>Silah sırttan ele geçerken yerel yeri her karede değişir (SilahTasiyici).</summary>
        public void SilahYer(Transform n) { if (n != _silT) return; _silP = n.localPosition; _silQ = n.localRotation; if (_silEk) SilahEkle(true); }
        /// <summary>Maç gövdesinin kemikleri (SilahTasiyici.Kur).</summary>
        public void TutusKur(string karakter, System.Func<string, Transform> kemik) { _kar = karakter ?? ""; _elIs.Kur(kemik); if (_govde != null) _tut.Kur(_kar, _govde, kemik); }
        readonly ElIsleri _elIs = new ElIsleri(); readonly LobiTutus _tut = new LobiTutus(); string _kar = ""; SilahBilgi _silah; SilahTutus _tutus; float _atisT = 9f;
        public void Sifirla() { _var = false; _atalet.Sifirla(); _kt = 0f; _tut.MacSifirla(); _zip = 0f; _pel = _cek = _solPay = _sav = _ac = 0f; _ay[0] = _ay[1] = 0f; _nr[0] = _nr[1] = Vector3.up; }
        void OnEnable() { _var = false; _atalet.Sifirla(); _kt = 0f; HareketYonetici.Ekle(this); } void OnDisable() => HareketYonetici.Cikar(this);

        // Animator bu karede yazmadıysa (seyrek güncelleme) düzeltme üst üste binmesin: kemik hâlâ bizim yazdığımız yerdeyse önce ham poz geri konur
        readonly PozAtalet _atalet = new PozAtalet(N);
        /// <summary>Gövde bu karede yeni bir harekete geçti: poz eski hızından akar.</summary>
        internal void Gecis() => _atalet.Gecis();
        bool HamAl()
        {
            bool yeni = !_var; for (int i = 0; i < N; i++) { var k = _k[i]; if (k == null) continue; var q = k.localRotation; if (_var && Ayni(q, _yaz[i])) k.localRotation = _ham[i]; else { _ham[i] = q; yeni = true; } }
            var p = _k[Hips].localPosition; if (_var && (p - _yazP).sqrMagnitude < 1e-14f) _k[Hips].localPosition = _hamP; else _hamP = p; return yeni;
        }
        void YazAl() { for (int i = 0; i < N; i++) if (_k[i] != null) _yaz[i] = _k[i].localRotation; _yazP = _k[Hips].localPosition; _var = true; }
        static bool Ayni(Quaternion a, Quaternion b) => a.x == b.x && a.y == b.y && a.z == b.z && a.w == b.w;
        static Quaternion Aci(double rad, Vector3 e) => Quaternion.AngleAxis((float)(rad * 57.29577951308232), e);
        void Dondur(int i, Quaternion q) { var k = _k[i]; if (k != null) k.rotation = q * k.rotation; }

        /// <summary>detay: 0 yalnız gövdenin eğimi, 1 + eller, 2 + ayaklar ve duvar.</summary>
        internal void Kare(float dt, int detay)
        {
            if (!_hazir || _a == null || _a.Anim == null) return; bool yeni = HamAl(); if (detay >= 1) _atalet.Kare(_k, yeni, dt); else _atalet.Sifirla(); var d = _a.Son; var u = _a.ust; Vector3 yuk = Vector3.up, ile = _govde.forward, sag = _govde.right; bool yer = d.hal == GovdeHali.Yer || d.hal == GovdeHali.Yat;
            if (d.hal == GovdeHali.Olu) { KolGecis(false, dt); YazAl(); return; }
            var kal = _k[Hips]; float bas = yer ? (float)d.basamak : 0f, mer = 0f; if (detay >= 2 && yer && !birinciSahis && _a.AyakPay > 0f && Basamaklar.Aktif != null) { var kp = _govde.position; mer = _a.AyakPay * (float)Basamaklar.Aktif.BasamakPayi(-kp.x, kp.y, kp.z); bas += mer; /* merdivende gövde yarım basamak yukarıda: diz çökük kalmaz */ } if (bas != 0f) kal.position += yuk * bas;
            if (d.hal == GovdeHali.Yuzme && d.yuzRo != 0) Dondur(Hips, Aci(-d.yuzRo, ile));

            // bacaklar yerinde kalırken gövde döner (aliAnim.js bir)
            double b = d.hal == GovdeHali.Yer ? _a.donus.Bacak : 0; if (System.Math.Abs(b) > .002) { var q = Aci(-b, yuk); Dondur(Hips, q); Dondur(Spine, Quaternion.Inverse(q)); }
            bool ayak = detay >= 2 && _a.AyakPay > 0f && Time.timeScale > 0f; Vector3 f0 = default, f1 = default; Quaternion q0 = default, q1 = default; bool egri = System.Math.Abs(u.kalca) > .003;
            Durus(d, u, dt); bool acik = _sav > 0f || _ac > 0f; egri |= acik;
            if (ayak || egri) { f0 = _k[SolBacak + 2].position; f1 = _k[SagBacak + 2].position; q0 = _k[SolBacak + 2].rotation; q1 = _k[SagBacak + 2].rotation; f0.y -= mer; f1.y -= mer; }
            if (egri) { kal.position += sag * (float)(.075 * u.kalca) - yuk * (float)(.018 * System.Math.Abs(u.kalca)); Dondur(Hips, Aci(-.10 * u.kalca, ile)); }

            if (acik)
            {   // nişanda dizler kırık, gövde öne, sol ayak önde; eğilirken bacaklar iki yana açılır: kalça iner, ayaklar yeni yerine basar
                float a = Mathf.SmoothStep(0f, 1f, _sav), c = (float)d.com, e = _ac * (1f - .5f * (1f - c)), s0 = _govde.lossyScale.y; kal.position += s0 * (yuk * -(.075f * a * (1f - c) + .035f * e * (1f - c)) - ile * (.035f * a * (1f - c)));
                var q = Aci(LobiTutus.DikKalca * a * (1f - .7f * c), sag); Dondur(Hips, q); q = Quaternion.Slerp(Quaternion.identity, Quaternion.Inverse(q), .5f); Dondur(Neck, q); Dondur(Head, _k[Neck] != null ? q : q * q);
                float kalk = s0 * .035f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(Mathf.Max(Mathf.Abs(_savH - _sav), .6f * Mathf.Abs(_acH - _ac)))) * (1f - .5f * c); f0 += s0 * (ile * (.15f * a * (1f - c)) - sag * (.13f * _ac + .03f * a)) + yuk * kalk; f1 += s0 * (ile * (-.15f * a * (1f - c)) + sag * (.13f * _ac + .04f * a)) + yuk * kalk;
                q0 = Aci(-.10 * _ac, yuk) * q0; q1 = Aci(.10 * _ac + .30 * a * (1f - c), yuk) * q1;
            }

            if (d.hal == GovdeHali.Yer && _zip < 1f)
            {   // gövde daha dik (aliAnim.js DIK): öne eğimin bir kısmı omurlarda geri alınır, baş aynı açıyla geri döner. Yerde yürürken; zıplama, tırmanma, yüzme ve yatma kendi kliplerinde kalır
                var ust = _k[Neck] != null ? _k[Neck] : _k[Head]; float gd = LobiTutus.GovdeDik(ust.position - _k[Spine].position, yuk, ile, (float)d.com) * (1f - Mathf.SmoothStep(0f, 1f, _zip));
                if (gd > 0f) { var q = Aci(-gd / _omurga, sag); Dondur(Spine, q); Dondur(Chest, q); Dondur(Upper, q); q = Aci(_k[Neck] != null ? gd * .5f : gd, sag); Dondur(Neck, q); Dondur(Head, q); }
            }

            _atisT = d.atis ? 0f : _atisT + dt; _zip = Mathf.MoveTowards(_zip, d.hal == GovdeHali.Yer && _a.zipla.hal != ZiplaHali.Yok ? 1f : 0f, dt / (_a.zipla.hal != ZiplaHali.Yok ? .1f : .3f)); bool atla = _a.AtlaSilahla; float sp = atla ? 1f : Mathf.SmoothStep(0f, 1f, _a.SilahPay); bool tut = detay >= 1 && (yer || atla) && d.el == ElHali.Silah && sp > 0f && _silah != null && _tutus != null && _tut.Hazir;
            if (tut)
            {
                var g = Girdi(dt, detay, d, u, sp); BasDuz(sag, LobiTutus.BasEgik(g, sp), sp); var q = _tut.Gogus(_silah, g, sp * (1f - _a.TamPay)); Quaternion h0 = _k[Head].rotation, p = Quaternion.Slerp(Quaternion.identity, q, 1f / _omurga); Dondur(Spine, p); Dondur(Chest, p); Dondur(Upper, p); if (_k[Neck] != null) Dondur(Neck, Quaternion.Slerp(Quaternion.identity, h0 * Quaternion.Inverse(_k[Head].rotation), .5f)); _k[Head].rotation = h0;   // baş bakılan yönde kalır
                _tut.GogusSon(); var ek = Omurga(u, yuk, ile, sag, LobiTutus.BasEgik(g, sp)); _tut.Mac(_silah, _tutus, g, sp, ek); _solPay = sp; SilahEkle(true); if (atla) SolDayan((float)d.tirEvre);
            }
            else { SilahEkle(false); if (yer && d.el == ElHali.Silah) BasDuz(sag, 0f, sp); Omurga(u, yuk, ile, sag); _tut.MacSifirla(); if (detay >= 1 && yer) { if (d.el == ElHali.Bicak) Bicak(); Eller(dt, detay, d, u); } else _solPay = 0f; _kavPay = Mathf.MoveTowards(_kavPay, _kavra != null && yer && (d.el != ElHali.Silah || _silah == null) ? 1f : 0f, dt * 9f); if (detay >= 1) _tut.Kavra(_kavra, _kavPay); }
            if (!tut && detay >= 1 && _a.ElIsi != ElIs.Yok) _elIs.Kare(_a.ElIsi, _k, _govde, _a.EylemSuresi, _a.EylemEvresi, Mathf.SmoothStep(0f, 1f, _a.EylemPay), (float)d.yerdelik);
            KolGecis(tut, dt); if (!tut && detay >= 1 && d.hal == GovdeHali.Tirman) Kenar(d);
            if (ayak) Ayaklar(dt, f0, f1, q0, q1); else { _pel = Mathf.MoveTowards(_pel, 0f, dt); if (egri) { IkiKemik(SolBacak, f0, 1f); _k[SolBacak + 2].rotation = q0; IkiKemik(SagBacak, f1, 1f); _k[SagBacak + 2].rotation = q1; } }
            if (_ac > 0f) { DizAc(SolBacak, -_ac, (float)d.com); DizAc(SagBacak, _ac, (float)d.com); }
            YazAl();
        }

        // dururken: savaş duruşu (nişan, ateş) ve eğilirken açılan bacaklar; yürüyünce, yatınca, zıplayınca klibin kendi bacakları kalır
        float _sav, _savH, _ac, _acH;
        void Durus(in HareketDurumu d, UstGovde u, float dt)
        {
            bool dur = d.hal == GovdeHali.Yer && d.yerde && d.hazir <= 0 && _a.zipla.hal == ZiplaHali.Yok && _a.AyakPay > 0f && !d.yarali; float k = dur ? (1f - LobiTutus.Yum(.25f, 1.3f, _a.GidisHizi)) * (1f - (float)d.yerdelik) : 0f;
            _savH = k * (d.el == ElHali.Silah ? Mathf.SmoothStep(0f, 1f, _a.NisanPay) : 0f); _sav = Mathf.MoveTowards(_sav, _savH, dt / .14f); _acH = k * Mathf.Min(1f, (float)System.Math.Abs(u.kalca)); _ac = Mathf.MoveTowards(_ac, _acH, dt / .12f);
        }
        // ayak yerinden oynamadan diz dışa döner (kalça–bilek ekseni çevresinde)
        void DizAc(int i, float y, float com) { var e = _k[i + 2]; var q = e.rotation; var x = (e.position - _k[i].position).normalized; _k[i].rotation = Quaternion.AngleAxis(-y * Mathf.Lerp(8f, 20f, com), x) * _k[i].rotation; e.rotation = q; }

        // tırmanırken eller kenara oturur: klipteki yerinden yalnız yüksekliği ve kenara uzaklığı düzeltilir
        void Kenar(in HareketDurumu d)
        {
            float s = _govde.lossyScale.y; var n = new Vector3(-(float)d.kenNx, 0f, (float)d.kenNz); var f = new Vector3(-(float)d.kenX, 0f, (float)d.kenZ); float en = Mathf.Max(.05f, (float)d.kenW - .06f);
            for (int i = 0; i < 2; i++)
            {
                float w = (float)(i == 0 ? d.kenSol : d.kenSag); if (w <= 0f) continue; int k = i == 0 ? SolKol : SagKol; var e = _k[k + 2]; Vector3 p = e.position; var q = e.rotation; float ic = Vector3.Dot(p - f, n);
                p += n * (Mathf.Clamp(ic, Mathf.Min(.045f, en), en) - ic); p.y = (float)d.kenY + .035f * s; IkiKemik(k, p, w); e.rotation = q;
            }
        }
        // engelin üstünden atlarken sol kol klipteki gibi engele uzanır, sonra kundağa döner
        void SolDayan(float e) { float w = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.04f, .2f, e)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.5f, .8f, e))); if (w <= 0f) return; for (int i = SolKol; i < SolKol + 3; i++) _k[i].localRotation = Quaternion.Slerp(_k[i].localRotation, _ham[i], w); }
        // silahın tutuşu başlarken ve biterken (tırmanma, merdiven, sosyal hareket, ölüm) gövde ve kollar bir karede değişmez: son çizilen poz .22 sn'de yenisine akar
        void KolGecis(bool tut, float dt)
        {
            if (tut != _tutSon) { _tutSon = tut; if (_var && PozAtalet.Acik) { _kt = 1f; for (int i = Spine; i < N; i++) if (_k[i] != null && !Bacak(i)) _ko[i] = PozAtalet.Log(_yaz[i] * Quaternion.Inverse(_k[i].localRotation)); } }
            if (_kt <= 0f) return; _kt -= dt / .22f; if (_kt <= 0f) return; float w = Mathf.SmoothStep(0f, 1f, _kt); for (int i = Spine; i < N; i++) if (_k[i] != null && !Bacak(i)) _k[i].localRotation = PozAtalet.Us(_ko[i] * w) * _k[i].localRotation;
        }
        static bool Bacak(int i) => i >= SolBacak && i < SagBacak + 3; readonly Vector3[] _ko = new Vector3[N]; bool _tutSon; float _kt;

        // zıplama ve inişte baş bakılan yöne döner; yarısını boyun alır (LobiTutus.BasDuz)
        void BasDuz(Vector3 sag, float egik, float w)
        {
            if (_yuz == null) return; float a = LobiTutus.BasDuz(_yuz.forward, egik, w * Mathf.SmoothStep(0f, 1f, _zip)); if (Mathf.Abs(a) < .002f) return; if (_k[Neck] == null) { Dondur(Head, Aci(a, sag)); return; } var q = Aci(a * .5f, sag); Dondur(Neck, q); Dondur(Head, q);
        }
        float _zip; /* zıplama payı */ Transform _yuz; // Yuva_Kafa: başta, bağlama duruşunda karakterin eksenleri

        // aliSilah.js ustEk: eğim omurgaya eşit bölünür, kalanını boyun ve baş alır
        Quaternion Omurga(UstGovde u, Vector3 yuk, Vector3 ile, Vector3 sag, float egik = 0f)
        {
            float n = 1f / _omurga; var top = Aci(-u.yan, ile) * Aci(-u.donus, yuk) * Aci(-u.gov + u.oneri, sag); var q = Quaternion.Slerp(Quaternion.identity, top, n); Dondur(Spine, q); Dondur(Chest, q); Dondur(Upper, q);
            double x = -(u.bas - u.gov) - u.oneri * .5 + .10 * u.Ads + egik, y = -u.donus * .7, z = -u.yan * .45 + .13 * u.Ads; float m = _k[Neck] != null ? .5f : 1f; q = Quaternion.Slerp(Quaternion.identity, Aci(-z, ile) * Aci(-y, yuk) * Aci(x, sag), m); Dondur(Neck, q); Dondur(Head, q); return top;
        }

        /// <summary>Eldeki bıçağın tutuşu (SilahTasiyici); ters: karambit.</summary>
        public void BicakKoy(ElTutus t, bool ters) { _bicTut = t; _bicTers = ters; } ElTutus _bicTut, _kavra; bool _bicTers; float _kavPay;
        /// <summary>İyileşirken elde duran eşya ("bandaj", "enerji") ya da null.</summary>
        public string EldeEsya { get { if (!_hazir || _a == null || _a.EylemPay < .35f) return null; var i = _a.ElIsi; return i == ElIs.Sargi ? "bandaj" : i == ElIs.Icecek ? "enerji" : null; } }
        /// <summary>Elde görünen bıçak ya da bomba: parmaklar kapanır; null: bırakıldı, atıldı.</summary>
        public void Kavra(ElTutus t) => _kavra = t;
        // kavrama.js bicakSavur: gövde klibin üstüne döner, sağ kol bıçağın yolunu izler. Vuruş yokken bıçak bacağa girmesin diye kol hafif açılır, bilek dışa döner
        void Bicak()
        {
            if (_bicTut == null) return; int no = _a.BicakVurusu; float w = 0f; if (no > 0)
            {
                Transform A = _k[SagKol], B = _k[SagKol + 1], C = _k[SagKol + 2]; BicakYolu.Poz(no, _a.EylemEvresi, _bicTers, Vector3.Distance(A.position, B.position) + Vector3.Distance(B.position, C.position), out var yer, out var don, out float g, out w);
                var q = Aci(g * w / _omurga, Vector3.up); Dondur(Spine, q); Dondur(Chest, q); Dondur(Upper, q); Dondur(Head, Aci(-g * .8f * w, Vector3.up)); Yana(1f - w);
                yer = A.position + _govde.rotation * yer; yer.y = Mathf.Max(yer.y, _govde.position.y + .05f); BicakYolu.El(_bicTut, yer, _govde.rotation * don, out var el, out var ed); IkiKemik(SagKol, el, w); C.rotation = Quaternion.Slerp(C.rotation, ed, w);
            }
            else Yana(1f);
        }
        void Yana(float w) { w *= Mathf.Lerp(1f, .6f, Mathf.InverseLerp(2f, 4f, _a.GidisHizi)); if (w <= 0f) return; Dondur(SagKol, Aci(.17 * w, _govde.forward)); Dondur(SagKol + 2, Aci(.55 * w, Vector3.up)); }

        LobiTutus.MacGirdi Girdi(float dt, int detay, in HareketDurumu d, UstGovde u, float sp)
        {
            float hiz = _a.GidisHizi, yat = (float)d.yerdelik, nis = Mathf.SmoothStep(0f, 1f, _a.NisanPay), ev = _a.SilahIsEvresi; string s = _a.SilahIsAdi; var z = _a.zipla.hal; Vector3 bak = OyuncuHareket.Yon(d.yaw, d.pitch * _solEg(d));
            if (detay >= 2 && yat < .5f)
            {   // duvar: namlu yüzeye gelince silah gövdeye doğru çekilir
                Vector3 om = _k[SagKol].position, yon = nis > .5f ? bak : namlu.forward; float uz = Mathf.Max(.3f, _silah.namlu.z - (_silah.dipcikVar ? _silah.dipcik.z : _silah.kabza.z - .45f) + .08f), h = 0f; if (Physics.Raycast(om, yon, out var v, uz, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore)) h = DuvarPay(v, uz, nis); _cek += (h - _cek) * (1f - Mathf.Exp(-dt * (h > _cek ? 26f : 9f))); if (_cek < .001f) _cek = 0f;
            }
            else _cek = 0f;
            return new LobiTutus.MacGirdi
            {
                dt = dt, hiz = hiz, yon = _a.GidisYonu, evre = (float)_a.adim.evre, com = (float)d.com, yat = yat, surun = d.hal == GovdeHali.Yat ? LobiTutus.Yum(.08f, .3f, hiz) * LobiTutus.Yum(.6f, .95f, yat) : 0f, hava = z == ZiplaHali.Ucus || z == ZiplaHali.Cokus ? 1f : z == ZiplaHali.Inis ? .6f : 0f, nisan = nis, depar = _a.DeparPay,
                dolum = s == "Doldur" ? ev : -1f, fisek = _a.dolumFisek, cek = s == "Cek" ? ev : -1f, koy = s == "Koy" ? ev : -1f, incele = s == "Incele" ? ev : -1f, eylem = _a.ElPayi(false), eylemSag = _a.ElPayi(true), duvar = _cek, atisGecen = _atisT, savas = Mathf.SmoothStep(0f, 1f, _sav), tetik = d.nisan || _atisT < .3f, ust = u, bak = bak
            };
        }

        void Eller(float dt, int detay, in HareketDurumu d, UstGovde u)
        {
            float pay = _a.SilahPay; if (d.el != ElHali.Silah || pay <= 0f || namlu == null) { _cek = 0f; _solPay = 0f; return; }
            Vector3 om = _k[SagKol].position, el = _k[SagKol + 2].position; Vector3 bak = OyuncuHareket.Yon(d.yaw, d.pitch * _solEg(d)); float nis = Mathf.SmoothStep(0f, 1f, _a.NisanPay) * pay * _a.ElPay;
            // namlu nişan çizgisine: el, omuz çevresinde silahla birlikte döner. İndirilmişken klibin tutuşu kalır, yalnız eğimin bir payı eklenir
            var hed = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(namlu.forward, bak), nis); double fark = (u.sil - u.gov) * (1 - nis) * pay; if (System.Math.Abs(fark) > .001) hed = Aci(-fark, _govde.right) * hed;
            Vector3 p = om + hed * (el - om); var r = hed * _k[SagKol + 2].rotation;
            // tepme
            if (u.kalk != 0 || u.yana != 0) r = Aci(-u.kalk, _govde.right) * Aci(u.yana, Vector3.up) * r; p -= bak * (float)(u.geri * pay);
            // duvar: namlu yüzeye gelince silah gövdeye doğru çekilir, el ve namlu içinden geçmez
            if (detay >= 2)
            {
                float boy = Vector3.Dot(namlu.position - el, namlu.forward), uz = Mathf.Max(.3f, boy + Vector3.Dot(p - om, bak) + .06f), h = 0f; if (Physics.Raycast(om, bak, out var v, uz, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore)) h = DuvarPay(v, uz, nis); _cek += (h - _cek) * (1f - Mathf.Exp(-dt * (h > _cek ? 26f : 9f))); if (_cek < .001f) _cek = 0f;
            }
            if (_cek > 0f) { float a = Mathf.Min(_cek, .22f); p -= bak * a; float k = Mathf.Clamp01((_cek - .22f) / .2f) * 38f; if (k > 0f) { var q = Quaternion.AngleAxis(k, _govde.right); p = om + q * (p - om); r = q * r; } }
            IkiKemik(SagKol, p, 1f); _k[SagKol + 2].rotation = r;
            // sol el kundakta
            float w = solEl != null ? _a.ElPay * pay : 0f; _solPay = w; if (w > 0f) { Vector3 h = solEl.position; var hr = solEl.rotation; IkiKemik(SolKol, h, w); var e = _k[SolKol + 2]; e.rotation = Quaternion.Slerp(e.rotation, hr, w); }
        }
        /// <summary>Silahın duvarda geri çekilmesi (m). Yer, basamak ve yokuş duvar sayılmaz. Nişanda ve ateşte silah yalnız geri çekilir (en çok .22): .22'yi aşan pay namluyu yukarı kaldırır, o zaman silah nişan alınan yere bakmaz.</summary>
        internal static float DuvarPay(in RaycastHit v, float uz, float nis) => v.normal.y > .5f ? 0f : Mathf.Min(uz - v.distance, Mathf.Lerp(.34f, .22f, Mathf.Clamp01(nis * 3f)));
        // yerde namlu yere ve göğe sınırlı döner (aliUst.js NISAN)
        static double _solEg(in HareketDurumu d) => d.yerdelik <= 0 ? 1 : d.pitch == 0 ? 1 : 1 + (HM.Kis(d.pitch, UstGovde.YatAsagi, UstGovde.YatYukari) / d.pitch - 1) * d.yerdelik;

        void Ayaklar(float dt, Vector3 f0, Vector3 f1, Quaternion q0, Quaternion q1)
        {
            float w = _a.AyakPay, y = _govde.position.y, a = Zemin(0, f0, y, dt), b = Zemin(1, f1, y, dt), al = Mathf.Min(0f, Mathf.Min(a, b)); _pel += (Mathf.Max(al, -.38f) - _pel) * (1f - Mathf.Exp(-dt * 14f)); _k[Hips].position += Vector3.up * (_pel * w);
            Bas(SolBacak, f0, q0, a, _nr[0], w); Bas(SagBacak, f1, q1, b, _nr[1], w);
        }
        float Zemin(int i, Vector3 f, float y, float dt)
        {
            float h = 0f; Vector3 n = Vector3.up; if (Physics.Raycast(new Vector3(f.x, y + .5f, f.z), Vector3.down, out var v, 1f, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore) && v.normal.y > .7f) { float u = v.point.y; n = v.normal; var b = Basamaklar.Aktif; if (b != null) { float q = (float)b.BasamakUstu(-f.x, f.z, u); if (q != u) { u = q; n = Vector3.up; } } /* çarpışma düz rampadır, ayak görünen basamağa basar */ h = Mathf.Clamp(u - y, -.4f, .4f); }
            float k = 1f - Mathf.Exp(-dt * 18f); _ay[i] += (h - _ay[i]) * k; _nr[i] = Vector3.Slerp(_nr[i], n, k); return Mathf.Abs(_ay[i]) < .002f ? 0f : _ay[i];
        }
        void Bas(int k, Vector3 f, Quaternion q, float h, Vector3 n, float w)
        {
            // ayak yerdeyken yüzeye oturur; havada (adımın salınımında) yalnız yükseklik farkı eklenir, taban eğimi azalır
            f.y = Mathf.Max(f.y, _govde.position.y + _taban * .9f); float kalkik = Mathf.Clamp01((f.y - _govde.position.y - _taban) / .18f); // duruş değişirken taban yere batmaz
            IkiKemik(k, f + Vector3.up * h, w); var e = _k[k + 2]; e.rotation = Quaternion.Slerp(q, Quaternion.FromToRotation(Vector3.up, n) * q, w * (1f - kalkik));
        }

        /// <summary>Üst kemik, orta kemik, uç: uç hedefe gelir, bükülme düzlemi klibin düzlemidir.</summary>
        void IkiKemik(int i, Vector3 hedef, float w)
        {
            Transform A = _k[i], B = _k[i + 1], C = _k[i + 2]; Vector3 a = A.position, b = B.position, c = C.position; hedef = Vector3.Lerp(c, hedef, w); float ab = Vector3.Distance(a, b), bc = Vector3.Distance(b, c), at = Mathf.Clamp(Vector3.Distance(a, hedef), Mathf.Abs(ab - bc) + .002f, (ab + bc) * .9985f); if (ab < 1e-4f || bc < 1e-4f) return;
            Vector3 e = Vector3.Cross(b - a, c - b); float s = e.magnitude / (ab * bc);
            if (i >= SolBacak) { var z = A.rotation * _diz[i == SolBacak ? 0 : 1]; z -= (b - a) * (Vector3.Dot(z, b - a) / (ab * ab)); z.Normalize(); e = s < 1e-4f ? z : Vector3.Lerp(z, e / (s * ab * bc), Mathf.InverseLerp(.05f, .25f, s)); if (Vector3.Dot(e, z) < 0f) e = z; } // düz bacakta bükülme yönü belirsizdir: diz hep öne kırılır
            else if (s < 1e-4f) e = Vector3.Cross(c - a, Vector3.up);
            e.Normalize(); if (e == Vector3.zero) return;
            float g0 = Acos2(ab, bc, Vector3.Distance(a, c)), g1 = Acos2(ab, bc, at); B.rotation = Quaternion.AngleAxis((g0 - g1) * Mathf.Rad2Deg, e) * B.rotation; // dirsek/diz açılır ya da kapanır
            A.rotation = Quaternion.FromToRotation(C.position - a, hedef - a) * A.rotation;
        }
        // iki kemik arasındaki iç açı
        static float Acos2(float ab, float bc, float ac) => Mathf.Acos(Mathf.Clamp((ab * ab + bc * bc - ac * ac) / (2f * ab * bc), -1f, 1f));
    }
}
