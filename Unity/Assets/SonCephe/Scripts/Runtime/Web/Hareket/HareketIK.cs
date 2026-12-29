using SonCephe.Core;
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
        public bool yerel; HareketAnimator _a; Transform _govde;
        /// <summary>Namlu ucu (ileri: atış yönü) ve sol bileğin silahtaki yeri. Silah değişince SilahKoy.</summary>
        public Transform namlu, solEl;
        const int Hips = 0, Spine = 1, Chest = 2, Upper = 3, Neck = 4, Head = 5, SolKol = 6, SagKol = 9, SolBacak = 12, SagBacak = 15, N = 18;
        static readonly HumanBodyBones[] Kemikler = { HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.UpperChest, HumanBodyBones.Neck, HumanBodyBones.Head, HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot };
        readonly Transform[] _k = new Transform[N]; readonly Quaternion[] _ham = new Quaternion[N], _yaz = new Quaternion[N]; Vector3 _hamP, _yazP; bool _var, _hazir; int _omurga; float _taban;
        readonly float[] _ay = new float[2]; readonly Vector3[] _nr = { Vector3.up, Vector3.up }; float _pel, _cek, _solPay; static readonly RaycastHit[] s_H = new RaycastHit[4];

        internal void Kur(HareketAnimator a)
        {
            _a = a; _govde = a.transform; _hazir = false; var A = a.Anim; if (A == null || !A.isHuman) return; for (int i = 0; i < N; i++) _k[i] = A.GetBoneTransform(Kemikler[i]);
            for (int i = 0; i < N; i++) if (_k[i] == null && i != Chest && i != Upper && i != Neck) return; _omurga = 1 + (_k[Chest] != null ? 1 : 0) + (_k[Upper] != null ? 1 : 0); _hazir = true; _var = false; _taban = A.leftFeetBottomHeight;
        }
        public void SilahKoy(Transform namluUcu, Transform solElYeri) { namlu = namluUcu; solEl = solElYeri; _cek = 0f; }
        public void Sifirla() { _var = false; _pel = _cek = _solPay = 0f; _ay[0] = _ay[1] = 0f; _nr[0] = _nr[1] = Vector3.up; }
        void OnEnable() { _var = false; HareketYonetici.Ekle(this); } void OnDisable() => HareketYonetici.Cikar(this);

        // Animator bu karede yazmadıysa (seyrek güncelleme) düzeltme üst üste binmesin: kemik hâlâ bizim yazdığımız yerdeyse önce ham poz geri konur
        void HamAl()
        {
            for (int i = 0; i < N; i++) { var k = _k[i]; if (k == null) continue; var q = k.localRotation; if (_var && Ayni(q, _yaz[i])) k.localRotation = _ham[i]; else _ham[i] = q; }
            var p = _k[Hips].localPosition; if (_var && (p - _yazP).sqrMagnitude < 1e-14f) _k[Hips].localPosition = _hamP; else _hamP = p;
        }
        void YazAl() { for (int i = 0; i < N; i++) if (_k[i] != null) _yaz[i] = _k[i].localRotation; _yazP = _k[Hips].localPosition; _var = true; }
        static bool Ayni(Quaternion a, Quaternion b) => a.x == b.x && a.y == b.y && a.z == b.z && a.w == b.w;
        static Quaternion Aci(double rad, Vector3 e) => Quaternion.AngleAxis((float)(rad * 57.29577951308232), e);
        void Dondur(int i, Quaternion q) { var k = _k[i]; if (k != null) k.rotation = q * k.rotation; }

        /// <summary>detay: 0 yalnız gövdenin eğimi, 1 + eller, 2 + ayaklar ve duvar.</summary>
        internal void Kare(float dt, int detay)
        {
            if (!_hazir || _a == null || _a.Anim == null) return; HamAl(); var d = _a.Son; var u = _a.ust; Vector3 yuk = Vector3.up, ile = _govde.forward, sag = _govde.right; bool yer = d.hal == GovdeHali.Yer || d.hal == GovdeHali.Yat;
            if (d.hal == GovdeHali.Olu) { YazAl(); return; }
            var kal = _k[Hips]; float bas = yer ? (float)d.basamak : 0f; if (bas != 0f) kal.position += yuk * bas;
            if (d.hal == GovdeHali.Yuzme && d.yuzRo != 0) Dondur(Hips, Aci(-d.yuzRo, ile));

            // bacaklar yerinde kalırken gövde döner (aliAnim.js bir)
            double b = d.hal == GovdeHali.Yer ? _a.donus.Bacak : 0; if (System.Math.Abs(b) > .002) { var q = Aci(-b, yuk); Dondur(Hips, q); Dondur(Spine, Quaternion.Inverse(q)); }
            bool ayak = detay >= 2 && _a.AyakPay > 0f && Time.timeScale > 0f; Vector3 f0 = default, f1 = default; Quaternion q0 = default, q1 = default; bool egri = System.Math.Abs(u.kalca) > .003;
            if (ayak || egri) { f0 = _k[SolBacak + 2].position; f1 = _k[SagBacak + 2].position; q0 = _k[SolBacak + 2].rotation; q1 = _k[SagBacak + 2].rotation; }
            if (egri) { kal.position += sag * (float)(.075 * u.kalca) - yuk * (float)(.018 * System.Math.Abs(u.kalca)); Dondur(Hips, Aci(-.10 * u.kalca, ile)); }

            Omurga(u, yuk, ile, sag); if (detay >= 1 && yer) Eller(dt, detay, d, u); else _solPay = 0f;
            if (ayak) Ayaklar(dt, f0, f1, q0, q1); else { _pel = Mathf.MoveTowards(_pel, 0f, dt); if (egri) { IkiKemik(SolBacak, f0, 1f); _k[SolBacak + 2].rotation = q0; IkiKemik(SagBacak, f1, 1f); _k[SagBacak + 2].rotation = q1; } }
            YazAl();
        }

        // aliSilah.js ustEk: eğim omurgaya eşit bölünür, kalanını boyun ve baş alır
        void Omurga(UstGovde u, Vector3 yuk, Vector3 ile, Vector3 sag)
        {
            float n = 1f / _omurga; var q = Quaternion.Slerp(Quaternion.identity, Aci(-u.yan, ile) * Aci(-u.donus, yuk) * Aci(-u.gov + u.oneri, sag), n); Dondur(Spine, q); Dondur(Chest, q); Dondur(Upper, q);
            double x = -(u.bas - u.gov) - u.oneri * .5 + .10 * u.Ads, y = -u.donus * .7, z = -u.yan * .45 + .13 * u.Ads; float m = _k[Neck] != null ? .5f : 1f; q = Quaternion.Slerp(Quaternion.identity, Aci(-z, ile) * Aci(-y, yuk) * Aci(x, sag), m); Dondur(Neck, q); Dondur(Head, q);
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
                float boy = Vector3.Dot(namlu.position - el, namlu.forward), uz = Mathf.Max(.3f, boy + Vector3.Dot(p - om, bak) + .06f), h = 0f; if (Physics.Raycast(om, bak, out var v, uz, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore)) h = Mathf.Min(uz - v.distance, .42f); _cek += (h - _cek) * (1f - Mathf.Exp(-dt * (h > _cek ? 26f : 9f))); if (_cek < .001f) _cek = 0f;
            }
            if (_cek > 0f) { float a = Mathf.Min(_cek, .22f); p -= bak * a; float k = Mathf.Clamp01((_cek - .22f) / .2f) * 38f; if (k > 0f) { var q = Quaternion.AngleAxis(k, _govde.right); p = om + q * (p - om); r = q * r; } }
            IkiKemik(SagKol, p, 1f); _k[SagKol + 2].rotation = r;
            // sol el kundakta
            float w = solEl != null ? _a.ElPay * pay : 0f; _solPay = w; if (w > 0f) { Vector3 h = solEl.position; var hr = solEl.rotation; IkiKemik(SolKol, h, w); var e = _k[SolKol + 2]; e.rotation = Quaternion.Slerp(e.rotation, hr, w); }
        }
        // yerde namlu yere ve göğe sınırlı döner (aliUst.js NISAN)
        static double _solEg(in HareketDurumu d) => d.yerdelik <= 0 ? 1 : d.pitch == 0 ? 1 : 1 + (HM.Kis(d.pitch, UstGovde.YatAsagi, UstGovde.YatYukari) / d.pitch - 1) * d.yerdelik;

        void Ayaklar(float dt, Vector3 f0, Vector3 f1, Quaternion q0, Quaternion q1)
        {
            float w = _a.AyakPay, y = _govde.position.y, a = Zemin(0, f0, y, dt), b = Zemin(1, f1, y, dt), al = Mathf.Min(0f, Mathf.Min(a, b)); _pel += (Mathf.Max(al, -.38f) - _pel) * (1f - Mathf.Exp(-dt * 14f)); _k[Hips].position += Vector3.up * (_pel * w);
            Bas(SolBacak, f0, q0, a, _nr[0], w); Bas(SagBacak, f1, q1, b, _nr[1], w);
        }
        float Zemin(int i, Vector3 f, float y, float dt)
        {
            float h = 0f; Vector3 n = Vector3.up; if (Physics.Raycast(new Vector3(f.x, y + .5f, f.z), Vector3.down, out var v, 1f, SCLayers.EnvironmentMask, QueryTriggerInteraction.Ignore) && v.normal.y > .7f) { h = Mathf.Clamp(v.point.y - y, -.4f, .4f); n = v.normal; }
            float k = 1f - Mathf.Exp(-dt * 18f); _ay[i] += (h - _ay[i]) * k; _nr[i] = Vector3.Slerp(_nr[i], n, k); return Mathf.Abs(_ay[i]) < .002f ? 0f : _ay[i];
        }
        void Bas(int k, Vector3 f, Quaternion q, float h, Vector3 n, float w)
        {
            // ayak yerdeyken yüzeye oturur; havada (adımın salınımında) yalnız yükseklik farkı eklenir, taban eğimi azalır
            float kalkik = Mathf.Clamp01((f.y - _govde.position.y - _taban) / .18f); IkiKemik(k, f + Vector3.up * h, w); var e = _k[k + 2]; e.rotation = Quaternion.Slerp(q, Quaternion.FromToRotation(Vector3.up, n) * q, w * (1f - kalkik));
        }

        /// <summary>Üst kemik, orta kemik, uç: uç hedefe gelir, bükülme düzlemi klibin düzlemidir.</summary>
        void IkiKemik(int i, Vector3 hedef, float w)
        {
            Transform A = _k[i], B = _k[i + 1], C = _k[i + 2]; Vector3 a = A.position, b = B.position, c = C.position; hedef = Vector3.Lerp(c, hedef, w); float ab = Vector3.Distance(a, b), bc = Vector3.Distance(b, c), at = Mathf.Clamp(Vector3.Distance(a, hedef), Mathf.Abs(ab - bc) + .002f, (ab + bc) * .9985f); if (ab < 1e-4f || bc < 1e-4f) return;
            Vector3 e = Vector3.Cross(b - a, c - b); if (e.sqrMagnitude < 1e-9f) e = i >= SolBacak ? -_govde.right : Vector3.Cross(c - a, Vector3.up); e.Normalize(); if (e == Vector3.zero) return;
            float g0 = Acos2(ab, bc, Vector3.Distance(a, c)), g1 = Acos2(ab, bc, at); B.rotation = Quaternion.AngleAxis((g0 - g1) * Mathf.Rad2Deg, e) * B.rotation; // dirsek/diz açılır ya da kapanır
            A.rotation = Quaternion.FromToRotation(C.position - a, hedef - a) * A.rotation;
        }
        // iki kemik arasındaki iç açı
        static float Acos2(float ab, float bc, float ac) => Mathf.Acos(Mathf.Clamp((ab * ab + bc * bc - ac * ac) / (2f * ab * bc), -1f, 1f));
    }
}
