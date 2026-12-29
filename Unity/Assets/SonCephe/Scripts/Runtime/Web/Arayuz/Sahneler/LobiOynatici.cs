using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>
    /// Lobideki karakterin klip oynatıcısı: Animator denetleyicisi istemez, klipleri adıyla içerikten alır (yalnız kullanılan klip belleğe girer) ve aralarında yumuşak geçer. Maçtaki HareketAnimator'dan ayrıdır; karma ağaçlarına lobide gerek yoktur.
    /// </summary>
    public sealed class LobiOynatici
    {
        sealed class Yer { public string ad; public AnimationClip c; public AnimationClipPlayable p; public float w; }
        const int N = 4; readonly Yer[] _y = new Yer[N]; PlayableGraph _g; AnimationMixerPlayable _m; bool _var; int _simdi = -1; float _gec = .2f; readonly HashSet<string> _alinan = new HashSet<string>(); readonly Dictionary<string, AnimationClip> _k = new Dictionary<string, AnimationClip>(); bool _bitti;
        public string Simdi => _simdi < 0 ? "" : _y[_simdi].ad;
        /// <summary>Oynayan klibin zamanı (sn).</summary>
        public float Zaman => _simdi < 0 ? 0f : (float)_y[_simdi].p.GetTime();

        static string Adres(string ad) { foreach (var d in LobiKlipleri.Durumlar) if (d[0] == ad) return "Klip/" + d[1] + "[" + d[2] + "]"; return null; }
        /// <summary>Klibi içerikten alır; yoksa false.</summary>
        public async Task<bool> Yukle(string ad)
        {
            if (_k.ContainsKey(ad)) return true; string a = Adres(ad); if (a == null) return false; var c = await Icerik.Al<AnimationClip>(a); if (c == null) return false; if (_bitti || !_alinan.Add(a)) { Icerik.Birak<AnimationClip>(a); return !_bitti; } _k[ad] = c; return true;
        }
        public float Sure(string ad) => _k.TryGetValue(ad, out var c) ? c.length : 0f;

        /// <summary>Yeni iskelete bağlanır; oynayan klip baştan başlar.</summary>
        public void Bagla(Animator an)
        {
            Coz(); if (an == null) return; an.runtimeAnimatorController = null; an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate; _g = PlayableGraph.Create("Lobi"); _m = AnimationMixerPlayable.Create(_g, N); AnimationPlayableOutput.Create(_g, "Lobi", an).SetSourcePlayable(_m); _g.SetTimeUpdateMode(DirectorUpdateMode.GameTime); _g.Play(); _var = true;
        }
        void Coz() { if (_var && _g.IsValid()) _g.Destroy(); _var = false; _simdi = -1; for (int i = 0; i < N; i++) _y[i] = null; }

        /// <summary>Klibe geçer; aynı klip de baştan oynar. gecis 0: anında. Klip yüklenmemişse false.</summary>
        public bool Oyna(string ad, float gecis = .2f, float bas = 0f)
        {
            if (!_var || !_k.TryGetValue(ad, out var c)) return false; int i = 0; float en = 2f; for (int j = 0; j < N; j++) { if (j == _simdi) continue; if (_y[j] == null) { i = j; break; } if (_y[j].w < en) { en = _y[j].w; i = j; } }
            if (_y[i] != null) { _g.Disconnect(_m, i); _y[i].p.Destroy(); } var p = AnimationClipPlayable.Create(_g, c); p.SetApplyFootIK(false); p.SetTime(bas); _g.Connect(p, 0, _m, i); _y[i] = new Yer { ad = ad, c = c, p = p }; if (_simdi < 0) gecis = 0f; _simdi = i; _gec = gecis; if (gecis <= 0f) for (int j = 0; j < N; j++) if (_y[j] != null) { _y[j].w = j == i ? 1f : 0f; _m.SetInputWeight(j, _y[j].w); } else _m.SetInputWeight(j, 0f); return true;
        }
        public void Kare(float dt)
        {
            if (!_var || _simdi < 0 || _y[_simdi].w >= 1f) return; float a = _y[_simdi].w, y = Mathf.Min(1f, a + dt / Mathf.Max(.01f, _gec)), k = (1f - y) / (1f - a); for (int i = 0; i < N; i++) if (_y[i] != null) { _y[i].w = i == _simdi ? y : _y[i].w * k; _m.SetInputWeight(i, _y[i].w); }
        }
        public void Kapat() { _bitti = true; Coz(); foreach (var a in _alinan) Icerik.Birak<AnimationClip>(a); _alinan.Clear(); _k.Clear(); }
    }
}
