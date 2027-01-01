using UnityEngine;

namespace SonCephe.Web.Hareket
{
    public enum ElIs { Yok, Sargi, Icecek, Kask, Kaldir }

    /// <summary>
    /// İki elin elle yaptığı işler (HareketIK çağırır): sargı sarma, içecek içme, kask takma ve çıkarma. Klip kolu havada sallıyordu; burada eller gövdenin ölçüsüne göre birbirine, ağza ve başa gider, hangi karakter olursa olsun değer. Yatarken aynı iş başın önünde, dirsekler yerde yapılır.
    /// </summary>
    public sealed class ElIsleri
    {
        readonly Transform[] _f = new Transform[6]; // sol, sağ: orta, işaret, serçe parmağın kökü
        public void Kur(System.Func<string, Transform> kemik) { string[] y = { "Left_", "Right_" }, p = { "MiddleProximal", "IndexProximal", "PinkyProximal" }; for (int i = 0; i < 6; i++) _f[i] = kemik(y[i / 3] + p[i % 3]); }

        static float Yum(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3f - 2f * x); }
        static void Cevir(Transform t, float rad, Vector3 e) { if (t != null) t.rotation = Quaternion.AngleAxis(rad * Mathf.Rad2Deg, e) * t.rotation; }

        /// <summary>Elde tutulan eşya: sağ avucun içinde, elin kendi eksenlerinde. r: eşyanın yarıçapı; boyuna: ekseni parmaklar boyunca (rulo), değilse avuca enine (kutu, üstü başparmak yanında).</summary>
        public static bool Avuc(Transform el, Transform orta, Transform isaret, Transform serce, float r, bool boyuna, out Vector3 yer, out Quaternion donus)
        {
            yer = default; donus = Quaternion.identity; if (el == null || orta == null || isaret == null || serce == null) return false; var q = Quaternion.Inverse(el.rotation); Vector3 f = q * (orta.position - el.position), e = q * (isaret.position - serce.position), n = Vector3.Cross(f, e); if (n.sqrMagnitude < 1e-10f) return false;
            f = f.normalized; n = n.normalized; e = Vector3.Cross(n, f); yer = f * TutF + n * (TutN + r); donus = Quaternion.LookRotation(n, boyuna ? f : e); return true;
        }
        const float TutF = .078f, TutN = .012f; public const float KutuR = .028f, RuloR = .030f;
        static Vector3 Bilek(Vector3 esya, Vector3 parmak, Vector3 avuc, float r) { parmak = parmak.normalized; avuc = (avuc - parmak * Vector3.Dot(avuc, parmak)).normalized; return esya - parmak * TutF - avuc * (TutN + r); }

        /// <summary>k: HareketIK'nin kemikleri (3 üst göğüs, 4 boyun, 5 baş, 6 sol kol, 9 sağ kol); t: geçen süre (sn), e: evre 0–1, w: pay, yat: yatma payı.</summary>
        public void Kare(ElIs is_, Transform[] k, Transform govde, float t, float e, float w, float yat)
        {
            if (is_ == ElIs.Yok || w <= 0f) return; Vector3 sag = govde.right, yuk = Vector3.up, ile = govde.forward; float kol = Vector3.Distance(k[6].position, k[7].position) + Vector3.Distance(k[7].position, k[8].position), o = kol / .54f; Transform bas = k[5], boyun = k[4] != null ? k[4] : k[5];
            _ile = ile; for (int i = 0; i < 6; i++) _q[i] = k[6 + i].localRotation;
            var om = (k[6].position + k[9].position) * .5f; float ayakta = 1f - yat; om += (ile * .10f + yuk * .17f) * (yat * o); // yatarken eller başın önünde, yere yakın
            if (is_ == ElIs.Sargi)
            {   // sol ön kol göğsün önünde yatay durur, sağ el ruloyu çevresinde döndürür; baş kola bakar
                Cevir(boyun, .16f * w * ayakta, sag); Cevir(bas, .20f * w * ayakta, sag); Cevir(bas, -.10f * w, yuk); float a = t * 7.6f, c = Mathf.Cos(a), s = Mathf.Sin(a);
                Kol(k, 6, om + (ile * .27f - yuk * (.235f + .008f * c) + sag * .035f) * o, -yuk - sag * .9f); El(k[8], 0, sag * .8f + ile * .5f, yuk * .8f - ile * .4f);
                Vector3 b = k[8].position, x = (b - k[7].position).normalized, m = Vector3.Lerp(b, k[7].position, .30f + .16f * Mathf.PingPong(t * .22f, 1f)), v = Vector3.Cross(x, yuk).normalized; if (Vector3.Dot(v, ile) < 0f) v = -v; var d = yuk * c + v * s;
                Vector3 p = -sag * .85f - ile * .25f - yuk * .15f * c, av = -d * .8f - sag * .3f; Kol(k, 9, Bilek(m + d * (.045f * o + RuloR), p, av, RuloR), -yuk * .8f + sag); El(k[11], 3, p, av);
            }
            else if (is_ == ElIs.Icecek)
            {   // kutu göğsün önünde açılır, ağza kalkar, üstü ağza eğilir, baş arkaya yatar, iner
                float a = Yum(.14f, .30f, e) * (1f - Yum(.86f, .98f, e)), yudum = a * .03f * Mathf.Sin(t * 5.2f); Cevir(boyun, (.12f - .24f * a - yudum) * w * ayakta, sag); Cevir(bas, (.14f - .28f * a - yudum) * w * ayakta, sag);
                var br = bas.position + (ile * .118f + yuk * .012f) * o; float eg = 1.0f + yudum * 3f, eg1 = eg * a; Vector3 ust = yuk * Mathf.Cos(eg1) - ile * Mathf.Sin(eg1), av = (-sag * .80f - (ile * Mathf.Cos(eg1) + yuk * Mathf.Sin(eg1)) * .60f).normalized, p = Vector3.Cross(ust, av);   // ust: kutunun ağzının yönü; el sağdan kavrar
                Vector3 on = om + (ile * .29f - yuk * .20f + sag * .01f) * o, agiz = br + (ile * Mathf.Sin(eg) - yuk * Mathf.Cos(eg)) * .055f;
                Kol(k, 9, Bilek(Vector3.Lerp(on, agiz, a), p, av, KutuR), -yuk + sag * (.55f + .3f * a)); El(k[11], 3, p, av);
                float s = Yum(.13f, .26f, e); Vector3 ac = on + (-sag * .13f + yuk * (.045f + .03f * Yum(.05f, .1f, e))) * o, bel = om + (-sag * .215f + ile * (.13f + .2f * yat) - yuk * (.40f - .2f * yat)) * o; Kol(k, 6, Vector3.Lerp(ac, bel, s), -yuk - sag * .7f - ile * (.5f * s));
                El(k[8], 0, Vector3.Slerp((sag * .8f + ile * .3f).normalized, (sag * .35f + ile * .6f - yuk * .7f).normalized, s), Vector3.Slerp((-ile * .5f - yuk * .7f).normalized, (sag * .8f - ile * .3f).normalized, s)); // açan el sonra kemerin önüne iner
            }
            else if (is_ == ElIs.Kaldir)
            {   // yaralının üstüne eğilir: sol el göğsünü tutar, sağ el ritimle bastırır
                Cevir(boyun, .10f * w, sag); float b = .5f - .5f * Mathf.Cos(t * 6.4f); var m = om + (ile * .40f - yuk * .40f) * o;
                Kol(k, 6, m + (-sag * .07f + yuk * (.02f - .035f * b)) * o, -sag - yuk * .2f); El(k[8], 0, ile * .75f - yuk * .45f + sag * .45f, -yuk - ile * .3f); Kol(k, 9, m + (sag * .06f + yuk * (.075f - .045f * b) + ile * .02f) * o, sag - yuk * .2f); El(k[11], 3, ile * .75f - yuk * .45f - sag * .45f, -yuk - ile * .3f);
            }
            else
            {   // kollar yandan kalkar, iki el kaskı yanlardan tutar: öne alır, başın üstüne kaldırır, oturtur, kollar yana iner
                float in_ = Yum(.3f, .52f, e), on = 1f - Yum(.14f, .36f, e), son = Mathf.Max(1f - Yum(0f, .24f, e), Yum(.70f, .97f, e)); var m = bas.position + (yuk * Mathf.Lerp(.27f, .115f, in_) + ile * (.035f + .2f * on) - yuk * .22f * on) * o; Cevir(bas, .10f * Mathf.Sin(Mathf.PI * in_) * w, sag);
                for (int i = 0; i < 2; i++)
                {
                    float y = i == 0 ? -1f : 1f; Vector3 ust = m + sag * (y * .125f * o) - yuk * (.05f * o), ara = om + (sag * (y * .30f) + ile * .22f - yuk * .18f) * o, alt = om + (sag * (y * .26f) + ile * .05f - yuk * .50f) * o, h = Vector3.Lerp(Vector3.Lerp(ust, ara, son), Vector3.Lerp(ara, alt, son), son);
                    Kol(k, i == 0 ? 6 : 9, h, sag * y + ile * (.35f * (1f - son)) - ile * (.6f * son) - yuk * .35f); El(k[i == 0 ? 8 : 11], i * 3, Vector3.Slerp((yuk * .9f + ile * .3f - sag * (y * .2f)).normalized, (-yuk + ile * .25f).normalized, son), -sag * y);
                }
            }
            // klipten buraya açı açı geçilir: düz koldan bükülürken dirsek fırlamaz
            if (w < .999f) for (int i = 0; i < 6; i++) k[6 + i].localRotation = Quaternion.Slerp(_q[i], k[6 + i].localRotation, w);
        }
        readonly Quaternion[] _q = new Quaternion[6];

        // omuz–dirsek–bilek: bilek hedefe gelir, dirsek istenen yana bakar
        Vector3 _ile; void Kol(Transform[] k, int i, Vector3 h, Vector3 dirsek)
        {
            Transform A = k[i], B = k[i + 1], C = k[i + 2]; Vector3 a = A.position, b = B.position, c = C.position; float ab = Vector3.Distance(a, b), bc = Vector3.Distance(b, c), at = Mathf.Clamp(Vector3.Distance(a, h), Mathf.Abs(ab - bc) + .01f, (ab + bc) * .998f); if (ab < 1e-4f || bc < 1e-4f) return;
            var e = Vector3.Cross(b - a, c - b); if (e.sqrMagnitude < 1e-9f) e = Vector3.Cross(c - a, Vector3.up); e.Normalize(); float g0 = Ic(ab, bc, Vector3.Distance(a, c)), g1 = Ic(ab, bc, at); B.rotation = Quaternion.AngleAxis((g0 - g1) * Mathf.Rad2Deg, e) * B.rotation; var on = (_ile + Vector3.up * -.2f).normalized; A.rotation = Quaternion.FromToRotation(on, h - a) * Quaternion.FromToRotation(C.position - a, on) * A.rotation; // kol hep önden kalkar: aşağıdan yukarıya dönüşün yönü belirsiz kalmaz
            var d = (C.position - a).normalized; var p = B.position - a; p -= d * Vector3.Dot(p, d); var f = dirsek - d * Vector3.Dot(dirsek, d); if (p.sqrMagnitude > 1e-7f && f.sqrMagnitude > 1e-7f) A.rotation = Quaternion.AngleAxis(Vector3.SignedAngle(p, f, d), d) * A.rotation;
        }
        static float Ic(float ab, float bc, float ac) => Mathf.Acos(Mathf.Clamp((ab * ab + bc * bc - ac * ac) / (2f * ab * bc), -1f, 1f));
        // elin parmakları ve avucu istenen yöne döner (kemik eksenlerinden bağımsız)
        void El(Transform h, int i, Vector3 parmak, Vector3 avuc)
        {
            if (_f[i] == null || _f[i + 1] == null || _f[i + 2] == null) return; var f = _f[i].position - h.position; var n = Vector3.Cross(f, _f[i + 1].position - _f[i + 2].position) * (i == 0 ? -1f : 1f); if (f.sqrMagnitude < 1e-8f || n.sqrMagnitude < 1e-10f) return;
            h.rotation = Quaternion.LookRotation(parmak, avuc) * Quaternion.Inverse(Quaternion.LookRotation(f, n)) * h.rotation;
        }
    }
}
