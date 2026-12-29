using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Hareket;
using SonCephe.Web.Karakter;
using SonCephe.Web.Performans;
using SonCephe.Web.Ses;
using SonCephe.Web.Surus;
using UnityEngine;

namespace SonCephe.Web.Oyun
{
    /// <summary>
    /// Zafer töreni (web/zafer55.js): kazanan takım Türk bayrağını diker, selam durur, kamera çevrelerinde döner, Çanakkale türküsü çalar. Tören LOBİYE DÖN'e basılana kadar sürer; yazılar HUD'dadır (ZaferEkrani).
    /// Kişiler tören için ayrıca kurulur, oyundaki gövdeler gizlenir. Güncelleme canlandırmadan sonra (LateUpdate) <see cref="Kare"/> ile gelir.
    /// </summary>
    public sealed class ZaferToreni
    {
        const float Vur = 1.55f, Selam = 2.75f, Bit = 12.6f, EnCokBekle = 2.5f; const string Model = "Aksesuar/zafer_bayragi", Kumas = "Malzeme/Zafer_Bayrak"; static readonly int BaseMap = Shader.PropertyToID("_BaseMap"), Com = Animator.StringToHash(HareketAdlari.Com), YerD = Animator.StringToHash(HareketAdlari.Yer), SelamD = Animator.StringToHash("Asker_Selami");
        sealed class Kisi { public KarakterGorunum g; public Animator a; public Transform kok; public int sel; public float com; }
        readonly MacSahnesi S; readonly TorenYeri _ara; readonly List<KisiGiyimi> _giy = new List<KisiGiyimi>(); readonly List<Kisi> K = new List<Kisi>(); readonly double _yon; readonly bool _kapali; readonly Transform _ust; readonly Quaternion[] _q0 = new Quaternion[6]; readonly Transform[] _b0 = new Transform[6];
        TorenYeri.Yer O; Vector3 _o; double _yaw, _boy, _orta, _gen; bool _tam, _bitti, _hazir, _vurdu, _sustu, _denetim; float t, _bek; Transform _direk, _alp, _ruz; Material _m; SesDongu _ses; IEnumerator<bool> _it; GameObject _model; bool _kumas;
        /// <summary>Kamera törende.</summary>
        public bool Kamerada => O != null;

        public ZaferToreni(MacSahnesi s, Vector3 yer, float unityYon, List<KisiGiyimi> takim, bool kapali)
        {
            S = s; _kapali = kapali; _yon = -unityYon * Mathf.Deg2Rad; for (int i = 0; i < takim.Count && i < 4; i++) _giy.Add(takim[i]); _ust = new GameObject("ZaferToreni").transform; _ust.SetParent(s.transform, false); _ara = new TorenYeri(s.harita.Carpisma, (x, z, y) => s.Kopru.Zemin(x, z, y), -yer.x, yer.y, yer.z, kapali); _it = _ara.Ara().GetEnumerator(); _ = Kur();
        }

        async Task Kur()
        {
            try
            {
                var m = await Icerik.Al<GameObject>(Model); if (m != null) { if (_bitti) Icerik.Birak<GameObject>(Model); else _model = m; } if (_bitti) return; var km = await Icerik.Al<Material>(Kumas); if (_bitti) { if (km != null) Icerik.Birak<Material>(Kumas); return; } if (km != null) { _kumas = true; _m = new Material(km) { hideFlags = HideFlags.DontSave }; }
                var c = await Icerik.Al<RuntimeAnimatorController>(HareketAdlari.Adres); if (c != null) { if (_bitti) { Icerik.Birak<RuntimeAnimatorController>(HareketAdlari.Adres); return; } _denetim = true; }
                for (int i = 0; i < _giy.Count && !_bitti; i++)
                {
                    var o = new GameObject("Toren_" + i); o.transform.SetParent(_ust, false); var g = o.AddComponent<KarakterGorunum>(); g.AnimatorSeyrek = false; g.SabitDuzey = 0; g.MacBoyu = true; var e = _giy[i]; bool ol = await g.Kur(e.karakter, e.eq, e.durum); if (_bitti) return; if (!ol || g.Animator == null || c == null) { UnityEngine.Object.Destroy(o); continue; }
                    var a = g.Animator; a.runtimeAnimatorController = c; a.applyRootMotion = false; a.cullingMode = AnimatorCullingMode.AlwaysAnimate; for (int j = 1; j < a.layerCount; j++) a.SetLayerWeight(j, 0f); a.Play(YerD, 0, 0f); o.SetActive(_hazir); K.Add(new Kisi { g = g, a = a, kok = o.transform }); if (_hazir) KisiKoy(K.Count - 1);
                }
            }
            catch (Exception e) { Debug.LogException(e); }
            finally { _yuklendi = true; }
        }
        bool _yuklendi;

        // yerel (x, z): z diken tarafı → dünya
        Vector3 Yerel(double x, double z) { double s = Math.Sin(_yaw), c = Math.Cos(_yaw); return new Vector3(-(float)(O.x + x * c + z * s), 0f, (float)(O.z - x * s + z * c)); }
        void KisiKoy(int i)
        {
            var k = K[i]; double x = i == 0 || i == 3 ? 0 : i == 1 ? -1.75 : 1.75, z = i == 0 ? .52 : i == 3 ? 2.75 : 1.75; var p = Yerel(x, z); p.y = (float)S.Kopru.Zemin(-p.x, p.z, O.y + .8); var y = _o - p; y.y = 0f; k.kok.SetPositionAndRotation(p, Quaternion.LookRotation(y)); k.kok.gameObject.SetActive(true);
        }
        void Yerles()
        {
            O = _ara.Sonuc; _it = null; TorenYeri.Yerlesim(O, _yon, _kapali, out _yaw, out _boy, out _tam, out _orta, out _gen); _o = new Vector3(-(float)O.x, (float)O.y, (float)O.z); S.TorendeGizle(true);
        }
        void DirekKur()
        {
            _direk = new GameObject("Bayrak").transform; _direk.SetParent(_ust, false); _direk.SetPositionAndRotation(_o, Quaternion.Euler(0f, (float)(-_yaw * Mathf.Rad2Deg), 0f)); _alp = new GameObject("Alp").transform; _alp.SetParent(_direk, false); if (_model == null) return;
            var m = UnityEngine.Object.Instantiate(_model, _alp, false).transform; float ust = (float)_boy - .4f; _ruz = new GameObject("Ruzgar").transform; _ruz.SetParent(_alp, false); _ruz.localPosition = new Vector3(0f, ust, 0f); foreach (var r in m.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (r.name != "Bayrak") { r.transform.localPosition += Vector3.down * (7.1f - (float)_boy); continue; } if (_m != null) { if (r.sharedMaterial != null) _m.SetTexture(BaseMap, r.sharedMaterial.GetTexture(BaseMap)); r.sharedMaterial = _m; } r.localBounds = new Bounds(new Vector3(-.95f, -.7f, 0f), new Vector3(2.4f, 2.2f, 1.2f)); r.transform.SetParent(_ruz, false); r.transform.localPosition = new Vector3(-.045f, 0f, 0f);
            }
        }

        static float Yum(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3f - 2f * x); }
        public void Kare(float dt)
        {
            if (_bitti) return; if (O == null) { float son = Time.realtimeSinceStartup + .006f; while (Time.realtimeSinceStartup < son) if (!_it.MoveNext()) { Yerles(); break; } if (O == null) return; }
            if (!_hazir) { if (_yuklendi || (_bek += dt) > EnCokBekle) { _hazir = true; DirekKur(); for (int i = 0; i < K.Count; i++) KisiKoy(i); } else { Kamera(dt); return; } }
            t += dt; Poz(dt); Kamera(dt); if (S.PencereAcikMi) Sus();
        }

        void Poz(float dt)
        {
            // direk: omuz hizasında kaldırılır, hızla yere saplanır, titreyerek durur
            float kal = .34f + .42f * Yum(.25f, 1.05f, t), ic = Mathf.Clamp01((t - 1.22f) / (Vur - 1.22f)), y = t < Vur ? Mathf.Lerp(kal, 0f, ic * ic) : 0f, eg = t < Vur ? .20f * (1f - ic * .9f) * (1f - .3f * Yum(.2f, 1f, t)) : 0f, tit = t > Vur ? Mathf.Exp(-(t - Vur) * 5f) * Mathf.Sin((t - Vur) * 38f) * .022f : 0f;
            _alp.localPosition = new Vector3(0f, y, 0f); _alp.localRotation = Quaternion.Euler((eg + tit) * Mathf.Rad2Deg, 0f, -tit * .6f * Mathf.Rad2Deg); if (_ruz != null) _ruz.localRotation = Quaternion.Euler(0f, (.55f - Mathf.Sin(t * .55f) * .16f) * Mathf.Rad2Deg, 0f);
            if (!_vurdu && t >= Vur)
            {
                _vurdu = true; SesCalar.Cal("inis_sert", .9f, .8f); SesCalar.Cal("carpma_toprak", .8f, .8f); var E = SurusEfekt.Al(); if (E != null) for (int i = 0; i < 7; i++) E.Duman(SurusGoz.Duman, _o + new Vector3(UnityEngine.Random.Range(-.35f, .35f), .12f + UnityEngine.Random.Range(-.05f, .15f), UnityEngine.Random.Range(-.35f, .35f)), .5f * UnityEngine.Random.Range(.6f, 1.3f), UnityEngine.Random.Range(.7f, 1.5f), SurusEfekt.Hex(0x9a8263));
            }
            if (_vurdu && !_sustu && _ses == null) _ses = SesCalar.Dongu("canakkale_turku", 1f, false, 8f, SesGrubu.Muzik);
            for (int i = 0; i < K.Count; i++) KisiPozu(K[i], i, dt, y, ic);
        }

        void KisiPozu(Kisi k, int i, float dt, float y, float ic)
        {
            var a = k.a; if (a == null || k.g == null) return; bool dik = i == 0; if (dik) { bool cok = t > 1.12f && t < 1.95f; k.com = Mathf.MoveTowards(k.com, cok ? 1f : 0f, dt / (cok ? .42f : .55f)); a.SetFloat(Com, Mathf.SmoothStep(0f, 1f, k.com)); }
            if (k.sel == 0 && t > Selam + i * .10f + (dik ? .35f : 0f) && t < Bit) { k.sel = 1; a.CrossFadeInFixedTime(SelamD, .25f, 0); }
            if (k.sel > 0 && k.sel < 4)
            {
                if (k.sel == 1) { var s = a.GetCurrentAnimatorStateInfo(0); if (s.shortNameHash == SelamD && s.normalizedTime * s.length > 1f) { a.speed = 0f; k.sel = 2; } } if (k.sel <= 2 && t >= Bit - 1.05f) { a.speed = 1f; k.sel = 3; } if (k.sel == 3 && t > Bit + .4f) { k.sel = 4; a.CrossFadeInFixedTime(YerD, .5f, 0); }
            }
            Transform B(HumanBodyBones b) => a.GetBoneTransform(b); var sag = k.kok.right; void Egil(Transform b, float rad) { if (b != null) b.rotation = Quaternion.AngleAxis(rad * Mathf.Rad2Deg, sag) * b.rotation; }
            float n = Mathf.Sin(t * 1.75f + i * 1.3f); Egil(B(HumanBodyBones.Chest), .012f * n); Egil(B(HumanBodyBones.Head), -(.10f * Yum(Selam - .6f, Selam + .4f, t)) - .008f * n); // soluk ve bayrağa kalkan baş
            if (!dik) return; float e = Yum(0f, .2f, t) * (1f - Yum(2.25f, 2.85f, t)); if (e <= .001f) return; Egil(B(HumanBodyBones.Spine), .20f * Yum(1.15f, Vur, t) * (1f - Yum(1.8f, 2.3f, t)));
            _b0[0] = B(HumanBodyBones.RightUpperArm); _b0[1] = B(HumanBodyBones.RightLowerArm); _b0[2] = B(HumanBodyBones.RightHand); _b0[3] = B(HumanBodyBones.LeftUpperArm); _b0[4] = B(HumanBodyBones.LeftLowerArm); _b0[5] = B(HumanBodyBones.LeftHand); for (int j = 0; j < 6; j++) { if (_b0[j] == null) return; _q0[j] = _b0[j].localRotation; }
            float yk = _b0[0].position.y - _o.y, s1 = Yum(.3f, 1f, t) * (1f - ic); var h1 = _alp.TransformPoint(new Vector3(0f, Mathf.Max(.4f, yk - y - .02f + .16f * s1), .045f)); var h2 = _alp.TransformPoint(new Vector3(0f, Mathf.Max(.3f, yk - y - .40f + .10f * s1), .045f));
            Kol(_b0[0], _b0[1], _b0[2], h1, sag * .8f + Vector3.down * .7f); Kol(_b0[3], _b0[4], _b0[5], h2, sag * -.8f + Vector3.down * .7f); El(a, true, k.kok.forward, sag); El(a, false, k.kok.forward, sag); if (e < .999f) for (int j = 0; j < 6; j++) _b0[j].localRotation = Quaternion.Slerp(_q0[j], _b0[j].localRotation, e);
        }
        // iki kemikli kol: bileği noktaya götürür, dirsek 'dis' yönüne açılır
        static void Kol(Transform u, Transform f, Transform h, Vector3 hedef, Vector3 dis)
        {
            Vector3 s = u.position, e = hedef - s; float l1 = Vector3.Distance(s, f.position), l2 = Vector3.Distance(f.position, h.position), d = Mathf.Min(e.magnitude, (l1 + l2) * .995f); if (d < 1e-3f) return; e.Normalize(); float c = Mathf.Acos(Mathf.Clamp((l1 * l1 + d * d - l2 * l2) / (2f * l1 * d), -1f, 1f)); var k = (dis - e * Vector3.Dot(dis, e)).normalized;
            u.rotation = Quaternion.FromToRotation(f.position - s, e * Mathf.Cos(c) + k * Mathf.Sin(c)) * u.rotation; f.rotation = Quaternion.FromToRotation(h.position - f.position, hedef - f.position) * f.rotation;
        }
        // el direğe dik durur: parmaklar öne ve içe, boğum sırası yukarı bakar
        static void El(Animator a, bool sagEl, Vector3 ileri, Vector3 sag)
        {
            var H = a.GetBoneTransform(sagEl ? HumanBodyBones.RightHand : HumanBodyBones.LeftHand); var o = a.GetBoneTransform(sagEl ? HumanBodyBones.RightMiddleProximal : HumanBodyBones.LeftMiddleProximal); var i = a.GetBoneTransform(sagEl ? HumanBodyBones.RightIndexProximal : HumanBodyBones.LeftIndexProximal); var p = a.GetBoneTransform(sagEl ? HumanBodyBones.RightLittleProximal : HumanBodyBones.LeftLittleProximal); if (H == null || o == null || i == null || p == null) return;
            H.rotation = Quaternion.LookRotation(ileri + sag * (sagEl ? -.55f : .55f), Vector3.up) * Quaternion.Inverse(Quaternion.LookRotation(o.position - H.position, i.position - p.position)) * H.rotation;
        }

        void Kamera(float dt)
        {
            var kam = S.oyuncu.kamera; if (kam == null) return; double yd = O.yay != null ? O.yay.d : 10.2, a = _tam ? _yaw + 1.85 + t * .11 + Yum(0f, 12f, t) * .55 : _orta - _gen * Math.Cos(t * Math.Min(.5, .12 / _gen)); float u = Yum(1.9f, 5.2f, t), d = Mathf.Lerp((float)Math.Min(4.6, yd * .8), (float)yd, u), by = ((float)_boy + 1f) / 2f, f = Mathf.Min(1.29f, 2f * Mathf.Atan(by / (.82f * (float)yd)));
            double x = O.x + Math.Sin(a) * d, z = O.z + Math.Cos(a) * d; var p = new Vector3(-(float)x, Mathf.Max((float)O.y + Mathf.Lerp(1.55f, 1.75f, u), (float)S.Kopru.Zemin(x, z, O.y + (_kapali ? 2 : 6)) + .55f), (float)z); var q = Quaternion.LookRotation(_o + Vector3.up * Mathf.Lerp(1.45f, by - .7f, u) - p); kam.Fov = Mathf.Lerp(48f, f * Mathf.Rad2Deg, u); kam.DisaridanYaz(p, q, p, q * Vector3.forward, true, dt);
        }
        /// <summary>Türkü yavaşça susar (sonuç sayfası açılınca).</summary>
        public void Sus() { if (_sustu) return; _sustu = true; if (_ses != null) { _ses.Dur(); _ses = null; } }
        public void Kapat()
        {
            if (_bitti) return; _bitti = true; Sus(); if (_ust != null) UnityEngine.Object.Destroy(_ust.gameObject); if (_m != null) UnityEngine.Object.Destroy(_m); if (_kumas) Icerik.Birak<Material>(Kumas); if (_model != null) Icerik.Birak<GameObject>(Model); if (_denetim) Icerik.Birak<RuntimeAnimatorController>(HareketAdlari.Adres); K.Clear();
        }
    }
}
