using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace SonCephe.Web.Karakter
{
    /// <summary>
    /// Savaş köpeğinin görünüşü ve klipleri (Dog_Idle, Dog_Walk, Dog_Run, Dog_Sit, Dog_Bark). Takip ve davranış başka kolun işidir; o yalnız Oyna çağırır ve yerini verir.
    /// Klipler Playables ile karıştırılır: denetleyici dosyası gerekmez.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class KopekGorunum : MonoBehaviour
    {
        const string Adres = "Karakter/Kopek";
        static readonly string[] Ad = { "Dog_Idle", "Dog_Walk", "Dog_Run", "Dog_Sit", "Dog_Bark" };
        PlayableGraph _g; AnimationMixerPlayable _m; readonly List<string> _klipler = new List<string>(5); readonly float[] _agirlik = new float[5]; int _simdi = -1; float _gecis = .2f; KarakterKatalog _k; KarakterAg[] _ag; SkinnedMeshRenderer[] _r; int _duzey; bool _alindi, _kuruluyor;
        public bool Hazir { get; private set; }
        public string Klip => _simdi < 0 ? "" : _klipler[_simdi];
        /// <summary>Lobide ve profilde tam ayrıntı.</summary>
        public bool Yakin;

        public async Task<bool> Kur()
        {
            if (Hazir || _kuruluyor) return Hazir; _kuruluyor = true; _k = await KarakterKatalog.Yukle(); var kalip = _k == null ? null : await Icerik.Al<GameObject>(Adres); _kuruluyor = false;
            if (kalip == null) return false; if (this == null) { Icerik.Birak<GameObject>(Adres); return false; }
            _alindi = true; var o = Instantiate(kalip, transform, false); var an = o.GetComponent<Animator>(); if (an == null) an = o.AddComponent<Animator>(); an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            _g = PlayableGraph.Create("Kopek"); _m = AnimationMixerPlayable.Create(_g, Ad.Length); AnimationPlayableOutput.Create(_g, "Kopek", an).SetSourcePlayable(_m);
            foreach (var a in Ad)
            {
                var c = await Icerik.Al<AnimationClip>(Adres + "[" + a + "]"); if (this == null) { if (c != null) Icerik.Birak<AnimationClip>(Adres + "[" + a + "]"); return false; }
                if (c == null) { _klipler.Add(""); continue; }
                _g.Connect(AnimationClipPlayable.Create(_g, c), 0, _m, _klipler.Count); _klipler.Add(a);
            }
            _ag = o.GetComponentsInChildren<KarakterAg>(true); _r = new SkinnedMeshRenderer[_ag.Length]; for (int i = 0; i < _r.Length; i++) _r[i] = _ag[i].GetComponent<SkinnedMeshRenderer>();
            _g.SetTimeUpdateMode(DirectorUpdateMode.GameTime); _g.Play(); Hazir = true; if (isActiveAndEnabled) KarakterYonetici.Ekle(this); if (_simdi < 0) Oyna("Dog_Idle", 0f); return true;
        }

        /// <summary>Klibe yumuşak geçer. hiz: adımın yere uyması için (yürüme/koşma hızı ÷ klibin hızı).</summary>
        public void Oyna(string klip, float gecis = .2f, float hiz = 1f)
        {
            int i = _klipler.IndexOf(klip); if (!Hazir || i < 0) return; var p = _m.GetInput(i); p.SetSpeed(hiz);
            if (i == _simdi) return; if (_agirlik[i] < .02f) p.SetTime(0); _simdi = i; _gecis = gecis; if (gecis <= 0f) for (int j = 0; j < _agirlik.Length; j++) Agirlik(j, j == i ? 1f : 0f);
        }
        void Agirlik(int i, float w) { if (_agirlik[i] == w) return; _agirlik[i] = w; if (_klipler[i].Length > 0) _m.SetInputWeight(i, w); }

        internal void Kare(Vector3 kamera, float olcek)
        {
            if (!Hazir) return;
            if (_simdi >= 0 && _agirlik[_simdi] < 1f)
            {
                float a = _agirlik[_simdi], y = Mathf.Min(1f, a + Time.deltaTime / Mathf.Max(.01f, _gecis)), k = a >= 1f ? 0f : (1f - y) / (1f - a);
                for (int i = 0; i < _agirlik.Length; i++) Agirlik(i, i == _simdi ? y : _agirlik[i] * k);
            }
            int s = Yakin ? 1 : KarakterLod.KopekSec(Mathf.Max(1, _duzey), KarakterLod.PikselBoy(olcek, Vector3.Distance(kamera, transform.position), .85f), _k.kopekLod); if (s == _duzey) return; _duzey = s;
            for (int i = 0; i < _r.Length; i++) _r[i].sharedMesh = _ag[i].Duzey(s - 1);
        }

        void OnEnable() { if (Hazir) { KarakterYonetici.Ekle(this); _g.Play(); } }
        void OnDisable() { KarakterYonetici.Cikar(this); if (_g.IsValid()) _g.Stop(); }
        void OnDestroy() { if (_g.IsValid()) _g.Destroy(); foreach (var a in _klipler) if (a.Length > 0) Icerik.Birak<AnimationClip>(Adres + "[" + a + "]"); if (_alindi) Icerik.Birak<GameObject>(Adres); }
    }
}
