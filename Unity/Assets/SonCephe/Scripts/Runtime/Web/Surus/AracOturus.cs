using System;
using System.Collections.Generic;
using SonCephe.Web.Arac;
using SonCephe.Web.Hareket;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Surus
{
    /// <summary>
    /// Araçta oturan bir gövde (arac.js poz, bacakOtur, eller, elKoy, kavraPoz; tarama83.js poz, eller). Kok: kökü koltuğa koyar (Animator'dan sonra, IK'dan önce). Kemik: kalçayı, bacakları ve elleri yazar (IK'dan sonra).
    /// Kemikler her karede Animator'ın pozundan yeniden hesaplanır.
    /// </summary>
    public sealed class AracOturus
    {
        /// <summary>El kemikleri: üst kol, ön kol, el, 15 parmak (baş, işaret, orta, yüzük, serçe × 3).</summary>
        internal sealed class Kol { public Transform U, F, H; public readonly Transform[] g = new Transform[15]; public Quaternion[] kavra; public int y; public Vector3 dirsek; }
        public readonly HareketAnimator animator; readonly Transform _kok, _kalca, _bas; readonly Transform[] _omurga = new Transform[5]; readonly Kol _sol, _sag; readonly Transform _uL, _lL, _fL, _uR, _lR, _fR, _pL, _pR; readonly bool _hazir;
        public string karakter = "Erkek"; public float binT, sark, cik; /// <summary>Binme süresi (sn): kapıya dönük durur, kolu tutar, sonra içeri oturur.</summary>
        public const float BinSn = .85f; float _binSn = BinSn; /// <summary>1: araç dışında ayakta, 0: oturdu.</summary>
        public float Binme => Mathf.Clamp01(binT / _binSn);
        public AracNesne arac; bool _ilk = true, _basGizli; Vector3 _basBoy;
        float _bw, _sk; Vector3 _hedef; Quaternion _kokDon; bool _mg;
        /// <summary>Silah elde görünür mü (sarkan yolcu); oturanda gizlenir.</summary>
        public bool SilahGorunur { get; private set; } = true;
        /// <summary>Namlunun gövdeye göre yükseltisi ve bacakların bakışa göre dönüşü (radyan).</summary>
        public float NisanYuksek { get; private set; } public float BacakYonu { get; private set; } /// <summary>Gövde kökünün yönü (web radyanı).</summary>
        public double KokYaw { get; private set; }

        public AracOturus(HareketAnimator a)
        {
            animator = a; _kok = a.transform; var A = a.Anim; if (A == null || !A.isHuman) return; _kalca = A.GetBoneTransform(HumanBodyBones.Hips); _bas = A.GetBoneTransform(HumanBodyBones.Head); if (_kalca == null) return;
            _omurga[0] = A.GetBoneTransform(HumanBodyBones.Spine); _omurga[1] = A.GetBoneTransform(HumanBodyBones.Chest); _omurga[2] = A.GetBoneTransform(HumanBodyBones.UpperChest); _omurga[3] = A.GetBoneTransform(HumanBodyBones.Neck); _omurga[4] = _bas;
            _uL = A.GetBoneTransform(HumanBodyBones.LeftUpperLeg); _lL = A.GetBoneTransform(HumanBodyBones.LeftLowerLeg); _fL = A.GetBoneTransform(HumanBodyBones.LeftFoot); _uR = A.GetBoneTransform(HumanBodyBones.RightUpperLeg); _lR = A.GetBoneTransform(HumanBodyBones.RightLowerLeg); _fR = A.GetBoneTransform(HumanBodyBones.RightFoot); _pL = A.GetBoneTransform(HumanBodyBones.LeftToes); _pR = A.GetBoneTransform(HumanBodyBones.RightToes);
            _sol = KolBul(A, true); _sag = KolBul(A, false); _hazir = _uL != null && _lL != null && _fL != null && _uR != null && _lR != null && _fR != null;
        }
        internal static Kol KolBul(Animator A, bool sol)
        {
            var k = new Kol { y = sol ? 1 : -1, U = A.GetBoneTransform(sol ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm), F = A.GetBoneTransform(sol ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm), H = A.GetBoneTransform(sol ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand) };
            int b = (int)(sol ? HumanBodyBones.LeftThumbProximal : HumanBodyBones.RightThumbProximal); for (int i = 0; i < 15; i++) k.g[i] = A.GetBoneTransform((HumanBodyBones)(b + i)); if (k.U == null || k.F == null || k.H == null) return null; try { Kavra(A, k); } catch (Exception e) { Debug.LogException(e); } return k;
        }

        // arac.js kavraPoz: direksiyonu kavrayan parmaklar, bağlama duruşundan (avatarın T duruşu) boğum boğum bükülür
        static readonly float[] Bukum = { 58f, 74f, 46f }; static readonly Vector3[] Bas = { new Vector3(.45f, .62f, .62f), new Vector3(.30f, .92f, .25f), new Vector3(.16f, .98f, .02f) };
        static void Kavra(Animator A, Kol k)
        {
            for (int i = 0; i < 15; i++) if (k.g[i] == null) return; if (A.avatar == null) return; var S = A.avatar.humanDescription.skeleton; if (S == null || S.Length == 0) return; var d = new Dictionary<string, SkeletonBone>(S.Length); foreach (var s in S) d[s.name] = s;
            var yer = new Vector3[15]; var don = new Quaternion[15]; var ustDon = new Quaternion[15];
            for (int i = 0; i < 15; i++)
            {
                var p = Vector3.zero; var q = Quaternion.identity; var pu = Quaternion.identity; bool ilk = true; for (var t = k.g[i]; t != null && t != k.H; t = t.parent) { if (!d.TryGetValue(t.name, out var b)) return; if (ilk) ilk = false; else pu = b.rotation * pu; p = b.position + b.rotation * Vector3.Scale(b.scale, p); q = b.rotation * q; } yer[i] = p; don[i] = q; ustDon[i] = pu;
            }
            Vector3 a = yer[6].normalized, bb = yer[3] - yer[12]; bb = (bb - a * Vector3.Dot(bb, a)).normalized; Vector3 c = Vector3.Cross(a, bb) * -k.y, eks = Vector3.Cross(a, c).normalized; if (bb == Vector3.zero) return; var f = new Quaternion[15]; // aynalanmış uzayda çapraz çarpım ters çıkar
            for (int p = 0; p < 5; p++)
            {
                Quaternion ust = Quaternion.identity; float t = 0f; for (int n = 0; n < 3; n++)
                {
                    int i = p * 3 + n; Quaternion q; if (p > 0) { t += Bukum[n] * (1f + (p - 2) * .05f); q = Quaternion.AngleAxis(t, eks); } else { var u = (n < 2 ? yer[i + 1] - yer[i] : yer[i] - yer[i - 1]).normalized; q = Quaternion.FromToRotation(u, (a * Bas[n].x + bb * Bas[n].y + c * Bas[n].z).normalized); }
                    var qd = q * don[i]; var pr = n > 0 && k.g[i].parent == k.g[i - 1] ? ust : ustDon[i]; f[i] = Quaternion.Inverse(pr) * qd; ust = qd;
                }
            }
            k.kavra = f;
        }

        // ---- kök
        static readonly Nokta _n = new Nokta();
        static Vector3 V(double x, double y, double z) => new Vector3(-(float)x, (float)y, (float)z);
        static float Yum(float t) => t * t * (3f - 2f * t);
        /// <summary>
        /// yaw, pitch: bakış (web). dis: dışarı sarkıyor. yerel/fpp: kendi gövdem ve 1. şahıs. Kasa pozu yazılmış olmalıdır.
        /// </summary>
        public void Kok(AracNesne v, int koltuk, double yaw, double pitch, bool dis, bool yerel, bool fpp, float dt)
        {
            if (!_hazir) return; var d = v.d; var K = d.bil.koltuk; if (K.Length == 0) return; int s = Mathf.Clamp(koltuk, 0, K.Length - 1); int m = K[s].sark; bool sof = s == 0, yeni = arac != v; float boy = Mathf.Max(.01f, _kok.localScale.y), pay = .95f * boy; _mg = d.bil.makineli && s == 1 && !d.bozuk && v.gor != null && v.gor.KuleT != null;
            if (yeni) { KapiBirak(); _kapiNo = KapiBul(v, s); _binSn = _kapiNo >= 0 ? KapiBinis.BinSn : BinSn; binT = _ilk && !yerel ? 0f : _binSn; _basla = _kok.position + Vector3.up * pay; inT = 0f; arac = v; sark = 0f; cik = _ilk && !yerel ? 1f : 0f; } _ilk = false;
            if (_mg)
            {
                v.kapakT = .7f; binT = 0f; sark = 0f; cik = Mathf.Min(1f, cik + dt / .55f); v.cik = cik; var G = v.gor.KuleT; _kok.SetPositionAndRotation(G.TransformPoint(new Vector3(-.19f, -.72f - (1f - Yum(cik)), -.10f)), G.rotation); NisanYuksek = (float)d.kp * .5f; BacakYonu = 0f; KokYaw = HM.Sar(d.yaw + d.ky); SilahGorunur = false; return;
            }
            float h = sof ? 0f : dis ? 1f : 0f; sark += (h - sark) * Mathf.Min(1f, dt * 9f); if (Mathf.Abs(h - sark) < .01f) sark = h; float sk = sark;
            AracUzay.KoltukYeri(d, s, sk, out double kx, out double ky, out double kz); if (d.olcu.tavan && !(yerel && fpp)) ky -= .10 * (1 - sk); var M = AracUzay.Kasa(d); M.Nokta(kx, ky, kz, _n); Vector3 yer = V(_n.x, _n.y, _n.z); _bw = 0f;
            float don = 0f; if (binT > 0f && _kapiNo >= 0) binT = Mathf.Max(0f, binT - dt); else if (binT > 0f)
            {
                binT = Mathf.Max(0f, binT - dt); _bw = 1f - Yum(Mathf.Clamp01((1f - binT / BinSn - .28f) / .72f)); double tr = -K[s].yer.x >= 0f ? 1 : -1, yan = tr * (d.olcu.hx + .42), c = Math.Cos(d.yaw), si = Math.Sin(d.yaw), z = K[s].yer.z * d.olcu.olcek; var bas = V(d.pos.x + yan * c + z * si, d.pos.y + pay, d.pos.z - yan * si + z * c);
                yer = Vector3.Lerp(yer, bas, _bw); yer.y += Mathf.Sin(_bw * Mathf.PI) * (d.Motor || d.bil.acik ? .14f : .05f); don = d.Motor ? 0f : (float)-tr * 1.35f * _bw; _kapi = V(tr * (SurusVeri.Tam(d.bil.icYariEn) + .20), d.olcu.yb - .06, K[s].yer.z - .22); // aracın yanında yüzü kapıya dönük başlar
            }
            M.Yon(0, 1, 0, _n); var yuk = V(_n.x, _n.y, _n.z); M.Yon(0, 0, 1, _n); var ile = V(_n.x, _n.y, _n.z); var kasa = Quaternion.LookRotation(ile, yuk);
            double kon = m == 3 ? s < d.olcu.yon.Length ? d.olcu.yon[s] == 0 ? HM.PI : d.olcu.yon[s] : HM.PI : 0, fk = HM.Sar(yaw + HM.PI - d.yaw - kon); float ly = sk > .02f ? Mathf.Clamp((float)fk, -1.5f, 1.5f) * sk : 0f, kd = sk > .02f ? (float)fk * sk - ly : 0f; bool camda = m == 1 || m == -1;
            if (camda && sk > .02f)
            {   // kapının üstünde oturur: kalçası ve bacakları içeriye dönüktür, belden nişan aldığı yöne döner; öbür yana (tavanın üstünden) nişan alırken yükselir
                float u = (float)fk * -m; if (u < -2f) u += 2f * Mathf.PI; float r = Mathf.Clamp(1.05f, u - 1.6f, u + 1.6f); _ic = _icVar ? _ic + (r - _ic) * Mathf.Min(1f, dt * 10f) : r; _icVar = true; kd = _ic * -m * sk; float ks = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.35f, 1.1f, u)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(2.35f, 2.9f, u))); _kal += (ks - _kal) * Mathf.Min(1f, dt * 8f);
                kx -= m * .05 * sk; ky += (.06 + _kal * HM.Kis(d.olcu.hgt + .06 - (d.olcu.yb + .53), 0, .34)) * sk; M.Nokta(kx, ky, kz, _n); yer = V(_n.x, _n.y, _n.z);
            }
            else { _icVar = false; _kal = 0f; }
            float yana = m == 1 || m == -1 ? -m * .20f * sk : 0f, one = d.Motor ? sof ? yerel && fpp ? double.IsNaN(d.olcu.onF) ? -.12f : (float)d.olcu.onF : d.olcu.one != 0 ? (float)d.olcu.one : .34f : .16f * (1f - sk) : sof && d.olcu.kok ? d.olcu.yat != 0 ? -.06f : .03f : d.olcu.yat != 0 || d.gor == "SporAraba" ? -.30f * (1f - sk) : m == 3 ? 0f : -.16f * (1f - sk);
            var eg = Quaternion.AngleAxis(one * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-yana * Mathf.Rad2Deg, Vector3.forward); _kokDon = kasa * Quaternion.Euler(0f, -(float)(kon + kd + don) * Mathf.Rad2Deg, 0f) * eg; if (camda) _kokDon = kasa * Quaternion.AngleAxis(-yana * Mathf.Rad2Deg, Vector3.forward) * Quaternion.Euler(0f, -(float)(kon + kd + don) * Mathf.Rad2Deg, 0f) * Quaternion.AngleAxis(one * Mathf.Rad2Deg, Vector3.right); /* yana yatış arabaya göredir */ _eg = eg; _koltuk = s; _kasa = kasa; _hedef = yer; _sk = sk; KokYaw = HM.Sar(d.yaw + kon + kd); _m = m; _sof = sof; _kx = -K[s].yer.x; _kp = _kapiNo >= 0 && binT > 0f;
            if (_kp) { _o = OlcuAl(v, _kapiNo, kx, ky, kz); KapiBinis.Ornek(_anahtar ??= KapiBinis.Bin(_o), 1f - binT / _binSn, _c); KapiYer(eg); float b = Yum(Mathf.Clamp01((_binSn - binT) / .16f)); if (b < 1f && (_basla - _hedef).sqrMagnitude < 12f) _hedef = Vector3.Lerp(_basla, _hedef, b); yer = _hedef; if (binT <= 0f) KapiBirak(); } else KapiBirak();
            _rP = yer - Vector3.up * pay; _rQ = _kokDon; animator.sirtta = _kp && binT > _binSn * .35f;
            _kok.SetPositionAndRotation(yer - Vector3.up * pay, _kokDon); BacakYonu = 0f; NisanYuksek = (float)pitch;
            if (sk > .02f) { var y = Quaternion.Inverse(_kokDon) * OyuncuHareket.Yon(yaw, pitch); BacakYonu = Mathf.Clamp(Mathf.Atan2(-y.x, y.z), -1.6f, 1.6f) * sk; NisanYuksek = Mathf.Asin(Mathf.Clamp(y.y, -1f, 1f)) * sk; } SilahGorunur = !sof && sk > .35f || animator.sirtta;
        }
        Quaternion _kasa, _eg = Quaternion.identity; int _m, _koltuk; bool _sof, _icVar; float _kx, _ic, _kal; Vector3 _kapi;

        // ---- kemikler
        static void Yonelt(Transform b, Transform c, Vector3 yon) { Vector3 a = c.position - b.position; if (a.sqrMagnitude < 1e-8f || yon.sqrMagnitude < 1e-8f) return; b.rotation = Quaternion.FromToRotation(a, yon) * b.rotation; }
        static void Dondur(Transform b, Vector3 eks, float rad) { if (b != null) b.rotation = Quaternion.AngleAxis(rad * Mathf.Rad2Deg, eks) * b.rotation; }
        public void Kemik(bool eller)
        {
            if (!_hazir || arac == null) return; if (_mg) { Taramaci(eller); return; }
            _kalca.position = _hedef; Bacak(1, _uL, _lL, _fL); Bacak(-1, _uR, _lR, _fR); if (_sk < .1f && _bw < .1f) { AyakTaban(_uL, _lL, _fL); AyakTaban(_uR, _lR, _fR); } if (_kp) { KapiPoz(eller); return; } if (SilahGorunur || !eller) return; if (_bw > .02f && !arac.d.Motor) { KapiTut(); return; } El(_sol); El(_sag);
        }
        // oturanın ayağı döşemenin altına inmez: bilek eşikten 5 cm yukarıda kalır (alçak arabalarda topuk aracın altından görünüyordu)
        void AyakTaban(Transform U, Transform L, Transform F)
        {
            var d = arac.d; if (d.Motor || d.bil.kapali || arac.gor == null || arac.gor.KapiSayi == 0) return; double y0 = arac.gor.KapiOlcu(0).ya + .05; var M = AracUzay.Kasa(d); var p = F.position; M.TersNokta(-p.x, p.y, p.z, d.olcu.olcek, _n); if (_n.y >= y0 - .002) return; var q = F.rotation; M.Nokta(_n.x, y0, _n.z, _n); IkiKemik(U, L, F, V(_n.x, _n.y, _n.z), _kokDon * new Vector3(0f, 1f, .3f)); F.rotation = q;
        }
        // binerken kapıya yakın el kolu tutar; oturdukça iki el de yerine gider
        void KapiTut()
        {
            AracUzay.Kasa(arac.d).Nokta(-_kapi.x, _kapi.y, _kapi.z, _n); var h = V(_n.x, _n.y, _n.z); float w = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.15f, .7f, _bw)); var k = _kx >= 0f ? _sag : _sol; var o = _kx >= 0f ? _sol : _sag; if (o != null && w < .5f) El(o); if (k == null) return; if (w < .02f) { El(k); return; }
            KolIK(k, Vector3.Lerp(k.H.position, h, w * Mathf.Clamp01((BinSn - binT) / .16f)), _kok.rotation * V(k.y * .6f, -1, -.2f)); if (k.kavra != null) Parmaklar(k, k.kavra);
        }

        // ---- inme: gövde koltuktan kalkıp aracın yanındaki yerine geçer. Oyuncunun kendisi zaten yerdedir; yalnız kemikler kaydırılır.
        const float InSn = .6f; float inT; Vector3 _inYer; Quaternion _inDon, _inKok; bool _inMotor;
        /// <summary>İnince (Birak'tan önce) çağrılır: o andaki oturuş saklanır.</summary>
        public void InisBasla() { inT = 0f; _inA = null; if (!_hazir || arac == null || _mg || arac.d.bozuk || binT > 0f) return; inT = InSn; if (_kapiNo >= 0 && arac.gor != null && Math.Abs(arac.d.speed) < 4 && sark < .3f) { _inA = arac; _inKapi = _kapiNo; _inKoltuk = _koltuk; _inEg = _eg; inT = KapiBinis.InSn; _anahtar = null; _inHiz = 1f; _inIlk = true; animator.sirtta = true; } _inYer = _kalca.position; _inDon = _kalca.rotation; _inKok = _kok.rotation; _inMotor = arac.d.Motor; }
        public bool Iniyor => inT > 0f;
        /// <summary>LateUpdate'te, araçta değilken.</summary>
        public void InisKare(float dt)
        {
            if (inT <= 0f || arac != null) return; if (_inA != null) { KapidanIn(dt); return; } inT -= dt; var son = _kalca.position; if (inT <= 0f || (son - _inYer).sqrMagnitude > 16f) { inT = 0f; return; } float w = 1f - Yum(1f - inT / InSn), ad = Mathf.Sin(w * Mathf.PI);
            Vector3 lu = _lL.position - _uL.position, ll = _fL.position - _lL.position, ru = _lR.position - _uR.position, rl = _fR.position - _lR.position; _kalca.rotation = Quaternion.Slerp(_kalca.rotation, _inDon, w); _kalca.position = Vector3.Lerp(son, _inYer, w) + Vector3.up * (ad * (_inMotor ? .14f : .04f));
            Vector3 one = _inKok * Vector3.forward, asa = Vector3.down; Yonelt(_uL, _lL, Vector3.Slerp(lu.normalized, (one * .95f + asa * .2f).normalized, w)); Yonelt(_lL, _fL, Vector3.Slerp(ll.normalized, (one * .35f + asa * .9f).normalized, w)); Yonelt(_uR, _lR, Vector3.Slerp(ru.normalized, (one * .95f + asa * .2f).normalized, w)); Yonelt(_lR, _fR, Vector3.Slerp(rl.normalized, (one * .35f + asa * .9f).normalized, w));
        }
        void Bacak(int y, Transform U, Transform L, Transform F)
        {
            var d = arac.d; bool mo = d.Motor, kap = d.bil.kapali; int m = _m; float sk = _sk, bw = _bw, ux = y * (mo ? .42f : .16f), uy = mo ? -.52f : m == 3 ? -.05f : kap ? -.08f : .16f, uz = mo ? .74f : .97f, lx = mo ? y * -.05f : y * .04f, ly = mo ? -.93f : m == 3 ? -.98f : kap ? -.85f : -.60f, lz = mo ? -.36f : m == 3 ? .12f : kap ? .5f : .80f;
            if (_sof && !mo && y < 0) { uz += .02f; ly += .06f; } if (m == 2 && sk > .1f) { uy = -.95f; uz = .25f; ly = -1f; lz = -.1f; }
            float cam = m == 1 || m == -1 ? sk : 0f; if (cam > 0f) { ux = Mathf.Lerp(ux, -m * .95f, cam); uy = Mathf.Lerp(uy, -.22f - 1.1f * _kal, cam); uz = Mathf.Lerp(uz, y == m ? -.10f : .10f, cam); lx = Mathf.Lerp(lx, -m * .12f, cam); ly = Mathf.Lerp(ly, -.98f, cam); lz = Mathf.Lerp(lz, 0f, cam); } var q = cam > 0f ? Quaternion.Slerp(_kokDon, _kasa, cam) : _kokDon;
            if (bw > 0f) { float ad = Mathf.Sin(bw * Mathf.PI) * (y > 0 == _kx >= 0f ? .15f : .65f); ux *= 1f - bw; uy += (-1f - uy) * bw; uz = uz * (1f - bw) + ad * bw; lx *= 1f - bw; ly += (-1f - ly) * bw; lz = lz * (1f - bw) - ad * .6f * bw; }
            Yonelt(U, L, q * new Vector3(-ux, uy, uz)); Yonelt(L, F, q * new Vector3(-lx, ly, lz));
        }

        void El(Kol e)
        {
            if (e == null) return; var d = arac.d; var g = arac.gor; int y = e.y; Vector3 ot, ileri, ust; Quaternion[] poz = Parmak(e); bool mo = d.Motor;
            if (_sof && mo && g != null && g.Gidon != null)
            {
                var G = d.olcu.el.Length > 1 ? d.olcu.el[y > 0 ? 0 : 1] : null; ot = g.Gidon.TransformPoint(G != null ? V(G[0], G[1], G[2]) : V(y * .350, .036, .040)); ileri = _kasa * V(y * .40, -.32, .86); ust = _kasa * V(-y * .82, .05, .50);
            }
            else if (_sof && g != null && g.Direksiyon != null && !d.Hava && !d.Siper)
            {
                var D = g.Direksiyon; bool kv = e.kavra != null && d.olcu.kok; double R = d.olcu.simitR > 0 ? d.olcu.simitR : SimitR(g) > 0 ? SimitR(g) : d.Agir ? .225 : .182, a = kv ? .40 : .16, b = (y > 0 ? a : HM.PI - a) + HM.Kis(d.simit, -1, 1), cb = Math.Cos(b), sb = Math.Sin(b); var q = D.rotation;
                if (kv || e.kavra != null && d.olcu.simitR > 0)
                {
                    double n = HM.Boy(1, .22); ileri = q * V(-cb * .22 / n, -sb * .22 / n, 1 / n); ust = q * V(-sb * y, cb * y, 0); ot = D.TransformPoint(V(cb * R, sb * R, 0)) + ileri * .004f; ot += Vector3.Cross(ileri, ust) * (y * .031f); poz = e.kavra; // web'de −uz; aynalanmış uzayda çarpım ters işaretlidir
                }
                else { ot = D.TransformPoint(V(cb * R, sb * R, -.022)); ileri = q * V(-cb * .35, -sb * .35 + .12, .92); ust = q * V(-sb * y, cb * y, 0); }
            }
            else if (mo) { AracUzay.Kasa(d).Nokta(y * .19, .98, -.30, _n); ot = V(_n.x, _n.y, _n.z); ileri = _kasa * V(-y * .3, -.3, .9); ust = _kasa * V(-y * .5, .8, 0); }
            else { ot = _rP + _rQ * (V(y * .15, 1.10, .36) * _kok.localScale.y); ileri = _rQ * V(-y * .15, -.35, .9); ust = _rQ * V(-y, .15, 0); }
            ElKoy(e, ot, ileri.normalized, ust, poz);
        }
        // simidin yarıçapı ağın kendi ölçüsünden (kokpit.js K.R)
        AracNesne _rA; string _rG; double _r; double SimitR(AracGorunum g) { if (_rA == arac && _rG == g.Bilgi.id) return _r; _rA = arac; _rG = g.Bilgi.id; _r = 0; if (g.Simit == null) return 0; var f = g.Simit.GetComponentsInChildren<MeshFilter>(true); foreach (var m in f) if (m.sharedMesh != null) { var b = m.sharedMesh.bounds; var e = b.extents; for (var t = m.transform; t != null && t != g.Simit; t = t.parent) e = Vector3.Scale(e, t.localScale); /* ortadaki amblem 1 m'lik ağdır, küçültmesi üst düğümdedir */ _r = Math.Max(_r, Math.Max(Mathf.Abs(e.x), Mathf.Abs(e.y))); } if (_r > 0) _r -= .014; return _r; }
        Quaternion[] Parmak(Kol e) { if (!TutusVeri.Hazir) return null; var t = TutusVeri.Bul(karakter, "M416"); if (t == null) return e.kavra; var k = e.y > 0 ? t.sol : t.sag; return k != null ? k.parmak : e.kavra; }

        void ElKoy(Kol e, Vector3 hedef, Vector3 ileri, Vector3 ust, Quaternion[] poz)
        {
            if (e.g[6] == null || e.g[3] == null || e.g[12] == null) return; float boy = Vector3.Distance(e.H.position, e.g[6].position); var bil = hedef - ileri * (boy * .92f); OmuzUzat(e, bil); KolIK(e, bil, _rQ * V(e.y * .55, -1, -.25));
            Vector3 a = (e.g[6].position - e.H.position).normalized, b = e.g[3].position - e.g[12].position; if (Vector3.Cross(a, b).sqrMagnitude < 1e-10f || Vector3.Cross(ileri, ust).sqrMagnitude < 1e-8f) return; e.H.rotation = Quaternion.LookRotation(ileri, ust) * Quaternion.Inverse(Quaternion.LookRotation(a, b)) * e.H.rotation; Parmaklar(e, poz);
        }
        // kol yetişmezse (Lüks Taksi'nin direksiyonu uzaktır) omuz öne uzanır; yetişiyorsa dokunmaz
        static void OmuzUzat(Kol e, Vector3 p)
        {
            var o = e.U.parent; if (o == null) return; float boy = (Vector3.Distance(e.U.position, e.F.position) + Vector3.Distance(e.F.position, e.H.position)) * .985f; var y = p - e.U.position; float ek = y.magnitude - boy; if (ek <= 0f || ek > .25f) return;
            var k = e.U.position - o.position; float r = k.magnitude; if (r < .03f || r > .35f) return; var h = k + y.normalized * (ek * 1.25f); Yonelt(o, e.U, Vector3.RotateTowards(k, h, .6f, 0f));
        }
        static void Parmaklar(Kol e, Quaternion[] poz) { if (poz == null || poz.Length < 15) return; for (int i = 0; i < 15; i++) if (e.g[i] != null) e.g[i].localRotation = poz[i]; }
        // iki kemikli kol; dirsek kutup yönüne bakar
        internal static void KolIK(Kol e, Vector3 p, Vector3 kutup)
        {
            Vector3 a = e.U.position; float ab = Vector3.Distance(a, e.F.position), bc = Vector3.Distance(e.F.position, e.H.position); var y = p - a; float l = Mathf.Clamp(y.magnitude, Mathf.Abs(ab - bc) + .002f, (ab + bc) * .998f); if (y.sqrMagnitude < 1e-8f || ab < 1e-4f || bc < 1e-4f) return; y.Normalize();
            var k = Vector3.ProjectOnPlane(kutup, y); if (k.sqrMagnitude < 1e-6f) k = Vector3.ProjectOnPlane(Vector3.down, y); k.Normalize(); float c = Mathf.Clamp((ab * ab + l * l - bc * bc) / (2f * ab * l), -1f, 1f), s = Mathf.Sqrt(1f - c * c); var dir = a + (y * c + k * s) * ab; Yonelt(e.U, e.F, dir - a); Yonelt(e.F, e.H, a + y * l - e.F.position);
        }

        // ---- taramacı: belden yukarısı dışarıda, iki eli silahta, başı nişangâhta
        void Taramaci(bool eller)
        {
            var v = arac; var d = v.d; float k = Yum(Mathf.Clamp01(cik * 1.6f - .6f)), kp = (float)d.kp, eg = (.20f - kp * .45f - (float)d.geri * .018f) * k; Vector3 sg = _kok.right, us = _kok.up; Bel(0, .34f); Bel(1, .36f); Bel(2, .30f); void Bel(int i, float o) { Dondur(_omurga[i], sg, eg * o); Dondur(_omurga[i], us, .30f * o * k); }
            Dondur(_omurga[3], us, -.16f * k); Dondur(_omurga[3], sg, -eg * .45f - kp * .2f); Dondur(_omurga[4], us, -.14f * k); Dondur(_omurga[4], sg, -eg * .45f - kp * .3f); if (!eller || k < .02f || v.gor == null || v.gor.NamluMil == null) return;
            var t = TutusVeri.Hazir ? TutusVeri.Bul(karakter, "M249") ?? TutusVeri.Bul("Erkek", "M249") : null; if (t == null) return; var N = v.gor.NamluMil.Find("Namlu"); if (N == null) N = v.gor.NamluMil; Tut(_sol, t.sol, new Vector3(0f, .012f, .03f)); Tut(_sag, t.sag, new Vector3(0f, -.007f, -.021f));
            void Tut(Kol e, ElTutus q, Vector3 p) { if (e == null || q == null) return; KolIK(e, N.TransformPoint(q.yer + p), _kok.rotation * V(e.y * .75, -1, -.15)); e.H.rotation = N.rotation * q.donus; Parmaklar(e, q.parmak); }
        }

        // ---- kapılı araç: görsel 16 ve 17 (KapiBinis)
        int _kapiNo = -1, _inKapi; bool _kp; KapiBinis.Olcu _o; float[][] _anahtar; readonly float[] _c = new float[KapiBinis.Kanal]; Vector3 _rP, _basla; Quaternion _rQ; AracNesne _inA; float _inHiz = 1f;
        Transform[] _saklanan; Quaternion[] _sakla;
        void KapiBirak() { _anahtar = null; animator.sirtta = false; }
        /// <summary>Koltuğun kapısı: yanındaki ön ya da arka kapı; kasada oturanın (kamyon) ve kapısız aracın yoktur.</summary>
        static int KapiBul(AracNesne v, int s)
        {
            if (v.gor == null || v.d.Motor || v.d.bozuk) return -1; var K = v.d.bil.koltuk[s]; if (K.sark == 3 || K.sark == 4) return -1; int n = v.gor.KapiSayi; if (n == 0) return -1; int yan = -K.yer.x >= 0f ? 0 : 1; return n > 2 && s > 1 ? 2 + yan : yan;
        }
        /// <summary>İnince durulan yer ne kadar geride: kapanan kapı insanın içinden geçmesin diye kapının arka kenarının gerisi.</summary>
        public double InisGeri(AracNesne v, int s)
        {
            int i = v == null || _kapiNo < 0 ? -1 : KapiBul(v, s); if (i < 0) return 0; double k = v.d.olcu.olcek; return Math.Max(0, Math.Min(.9, v.d.bil.koltuk[s].yer.z * k - v.gor.KapiOlcu(i).za * k + KapiBinis.Geri));
        }
        KapiBinis.Olcu OlcuAl(AracNesne v, int kapi, double kx, double ky, double kz)
        {
            var d = v.d; float k = (float)d.olcu.olcek; var q = v.gor.KapiOlcu(kapi); var o = new KapiBinis.Olcu { hx = Mathf.Max((float)d.olcu.hx, q.mx * k + .03f), mx = q.mx * k, mz = q.mz * k, za = q.za * k, ya = q.ya * k, bel = (float)d.olcu.yb * (d.olcu.yb < q.ust ? k : 1f), kx = Mathf.Abs((float)kx) * k, ky = (float)ky * k, kz = (float)kz * k, boy = _kok.localScale.y > 1.02f ? 1.11f : 1f }; o.hx = Mathf.Min(o.hx, o.mx + .16f); return o;
        }
        Vector3 Dunya(float x, float y, float z) { float k = (float)_kd.olcu.olcek; AracUzay.Kasa(_kd).Nokta(x * _tr / k, y / k, z / k, _n); return V(_n.x, _n.y, _n.z); }
        AracDurum _kd; int _tr = 1;
        // örneklenen pozdan kalçanın yeri ve gövdenin yönü
        void KapiYer(Quaternion eg) { var v = arac; _kd = v.d; _tr = (_kapiNo & 1) == 0 ? 1 : -1; _hedef = Dunya(_c[0], _c[1], _c[2]); _kokDon = _kasa * Quaternion.Euler(0f, _c[KapiBinis.Yon] * _tr * Mathf.Rad2Deg, 0f) * Quaternion.Slerp(Quaternion.identity, eg, _c[KapiBinis.Otur]); v.KapiAc(_kapiNo, _c[KapiBinis.Kapi]); }
        // kemikler: önce oturuş yazılmıştır; ayaklar, bel, baş ve eller örneklenen poza götürülür. Sol kapıda A sağ taraftır
        void KapiPoz(bool eller)
        {
            Vector3 sg = _rQ * Vector3.right; float e = _c[KapiBinis.Egim]; Dondur(_omurga[0], sg, e * .40f); Dondur(_omurga[1], sg, e * .34f); Dondur(_omurga[2], sg, e * .20f); float by = _c[KapiBinis.Bas] * _tr; Dondur(_omurga[3], sg, -e * .28f); Dondur(_omurga[3], _rQ * Vector3.up, by * .4f); Dondur(_omurga[4], sg, -e * .30f); Dondur(_omurga[4], _rQ * Vector3.up, by * .6f);
            bool sol = _tr > 0; Ayak(sol ? -1 : 1, KapiBinis.AyakA); Ayak(sol ? 1 : -1, KapiBinis.AyakB); if (!eller) return; El(_sol); El(_sag); KapiEl(sol ? _sag : _sol, KapiBinis.ElA, true); KapiEl(sol ? _sol : _sag, KapiBinis.ElB, false);
        }
        void Ayak(int y, int k)
        {
            float w = Mathf.Clamp01(_c[k + 3]); if (w < .01f) return; Transform U = y > 0 ? _uL : _uR, L = y > 0 ? _lL : _lR, F = y > 0 ? _fL : _fR, P = y > 0 ? _pL : _pR; Quaternion u = U.rotation, l = L.rotation, f = F.rotation; var h = Dunya(_c[k], _c[k + 1], _c[k + 2]); var ile = _rQ * Vector3.forward;
            IkiKemik(U, L, F, h, ile + _rQ * V(y * (k == KapiBinis.AyakB ? .6f * Mathf.Clamp(_c[KapiBinis.Kapi] / .9f, .1f, 1f) : .22f), .55, 0)); ile.y = 0f; Quaternion u2 = U.rotation, l2 = L.rotation; if (P != null) Yonelt(F, P, ile.normalized * .86f + Vector3.down * .50f); var f2 = F.rotation; U.rotation = Quaternion.Slerp(u, u2, w); L.rotation = Quaternion.Slerp(l, l2, w); F.rotation = Quaternion.Slerp(f, f2, w);
        }
        void KapiEl(Kol e, int k, bool a)
        {
            if (e == null || e.g[6] == null) return; float kp = Mathf.Clamp01(_c[k]), dz = Mathf.Clamp01(_c[k + 1]), ask = Mathf.Clamp01(_c[k + 2]), w = kp + dz + ask; if (w < .01f) return; Vector3 p = e.H.position * Mathf.Max(0f, 1f - w); Quaternion q0 = e.H.rotation, q = q0; var R = _rQ; int y = e.y; float al = 0f; bool binis = arac != null && binT > 0f;
            if (kp > 0f) { var o = e.U.position; AracUzay.Kasa(_kd).TersNokta(-o.x, o.y, o.z, _kd.olcu.olcek, _n); float ks = (float)_kd.olcu.olcek, ac = _c[KapiBinis.Kapi], r = a && binis ? _o.mz - _o.za - KapiBinis.KolUzak : KapiBinis.KapiR(_o, ac, (float)_n.x * _tr * ks, (float)_n.z * ks); var t = KapiBinis.KapiNokta(_o, r, ac, a && binis ? -.045f : .05f, _o.bel - (a && binis ? .09f : a ? .02f : .12f)); var d = Dunya(t.x, t.y, t.z); p += d * kp; Yon((d - o).normalized + Vector3.down * .15f, a ? R * V(-y * .2f, 1, 0) : Vector3.up, kp); }
            if (dz > 0f) { Transform U = y > 0 ? _uL : _uR, L = y > 0 ? _lL : _lR; var uy = (L.position - U.position).normalized; p += (L.position - uy * .07f + Vector3.up * .10f) * dz; Yon(uy + Vector3.down * .35f, R * V(-y, .1f, 0), dz); }
            if (ask > 0f) { var us = R * Vector3.forward; p += (_kalca.position + R * V(y * .27f, -.13f, .07f)) * ask; Yon(Vector3.down + us * .25f, us, ask); }
            if (w > 1f) p /= w; KolIK(e, p, R * V(y * .5f, -.6f, -.8f)); e.H.rotation = Quaternion.Slerp(q0, q, Mathf.Clamp01(w)); if (kp + ask * .0f > .5f && e.kavra != null) Parmaklar(e, e.kavra);
            void Yon(Vector3 ileri, Vector3 ust, float g) { Vector3 b = (e.g[6].position - e.H.position).normalized, c = e.g[3].position - e.g[12].position; if (Vector3.Cross(b, c).sqrMagnitude < 1e-10f || Vector3.Cross(ileri, ust).sqrMagnitude < 1e-8f) return; var h = Quaternion.LookRotation(ileri, ust) * Quaternion.Inverse(Quaternion.LookRotation(b, c)) * q0; al += g; q = Quaternion.Slerp(q, h, g / al); }
        }
        static void IkiKemik(Transform U, Transform L, Transform F, Vector3 p, Vector3 kutup)
        {
            Vector3 a = U.position; float ab = Vector3.Distance(a, L.position), bc = Vector3.Distance(L.position, F.position); var y = p - a; if (y.sqrMagnitude < 1e-8f || ab < 1e-4f || bc < 1e-4f) return; float l = Mathf.Clamp(y.magnitude, Mathf.Abs(ab - bc) + .01f, (ab + bc) * .997f); y.Normalize(); var k = Vector3.ProjectOnPlane(kutup, y); if (k.sqrMagnitude < 1e-6f) return; k.Normalize();
            float c = Mathf.Clamp((ab * ab + l * l - bc * bc) / (2f * ab * l), -1f, 1f), s = Mathf.Sqrt(1f - c * c); Yonelt(U, L, (y * c + k * s) * ab); Yonelt(L, F, a + y * l - L.position);
        }
        void KapidanIn(float dt)
        {
            var v = _inA; if (v.gor == null || v.d.bozuk) { InisBitti(); return; } float T = KapiBinis.InSn, u = 1f - inT / T; var son = _kalca.position; if (_inIlk) { _inIlk = false; _inSon = son; } var fark = son - _inSon; fark.y = 0f; if (fark.sqrMagnitude > .12f) _inHiz = Mathf.Min(2.6f, _inHiz + dt * 14f); inT -= dt * _inHiz; if (inT <= 0f || fark.sqrMagnitude > 9f) { InisBitti(); return; } u = 1f - inT / T; // yürüyüp uzaklaşanda hızla çözülür
            if (_saklanan == null) { var L = new System.Collections.Generic.List<Transform> { _kalca, _uL, _lL, _fL, _uR, _lR, _fR }; foreach (var b in _omurga) if (b != null) L.Add(b); foreach (var k in new[] { _sol, _sag }) if (k != null) { if (k.U.parent != null) L.Add(k.U.parent); L.Add(k.U); L.Add(k.F); L.Add(k.H); foreach (var g in k.g) if (g != null) L.Add(g); } _saklanan = L.ToArray(); _sakla = new Quaternion[L.Count]; }
            for (int i = 0; i < _saklanan.Length; i++) _sakla[i] = _saklanan[i].localRotation; arac = v; _kapiNo = _inKapi; int s = _inKoltuk; var d = v.d; AracUzay.KoltukYeri(d, s, 0, out double kx, out double ky, out double kz); if (d.olcu.tavan) ky -= .10; var M = AracUzay.Kasa(d); M.Yon(0, 1, 0, _n); var yuk = V(_n.x, _n.y, _n.z); M.Yon(0, 0, 1, _n); _kasa = Quaternion.LookRotation(V(_n.x, _n.y, _n.z), yuk);
            _o = OlcuAl(v, _inKapi, kx, ky, kz); KapiBinis.Ornek(_anahtar ??= KapiBinis.In(_o), u, _c); _bw = 0f; _sk = 0f; KapiYer(_inEg); _rQ = _kokDon; _rP = _hedef - Vector3.up * (.95f * Mathf.Max(.01f, _kok.localScale.y)); _kalca.rotation = _rQ * Quaternion.Inverse(_kok.rotation) * _kalca.rotation; _kalca.position = _hedef; Bacak(1, _uL, _lL, _fL); Bacak(-1, _uR, _lR, _fR); KapiPoz(true);
            float w = Yum(Mathf.InverseLerp(.70f, 1f, u)); if (_inHiz > 1.01f) w = Mathf.Max(w, Yum(Mathf.InverseLerp(.35f, .9f, u))); if (w > 0f) { var h = _kalca.position; for (int i = 0; i < _saklanan.Length; i++) _saklanan[i].localRotation = Quaternion.Slerp(_saklanan[i].localRotation, _sakla[i], w); _kalca.position = Vector3.Lerp(h, son, w); } animator.sirtta = u < .8f; arac = null; _kapiNo = -1;
        }
        int _inKoltuk; bool _inIlk; Vector3 _inSon; Quaternion _inEg = Quaternion.identity;
        void InisBitti() { inT = 0f; _inA = null; KapiBirak(); }

        /// <summary>1. şahısta baş çizilmez (arac.js basGizle).</summary>
        public void BasGizle(bool gizle) { if (_bas == null || gizle == _basGizli) return; _basGizli = gizle; if (gizle) { _basBoy = _bas.localScale; _bas.localScale = Vector3.one * .0001f; } else _bas.localScale = _basBoy; }
        /// <summary>Araçtan inince.</summary>
        public void Birak() { if (_inA == null) KapiBirak(); _kp = false; arac = null; sark = binT = cik = 0f; SilahGorunur = true; BasGizle(false); KokSifirla(); }
        /// <summary>Koltukta kök dünyada yazılır (Kok); inince oyuncunun ayağının altına, modelin kendi yerine döner. Dönmezse gövde araçtaki yerinde asılı kalır, oyuncu görünmez.</summary>
        void KokSifirla() { if (_kok != null && _kok.parent != null) { _kok.localPosition = Vector3.zero; _kok.localRotation = Quaternion.identity; } }
    }
}
