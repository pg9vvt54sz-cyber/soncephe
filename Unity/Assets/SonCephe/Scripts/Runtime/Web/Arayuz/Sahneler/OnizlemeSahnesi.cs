using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>
    /// Sayfalardaki 3B önizlemeler: RP karşılama sahnesi ("rp", "rpset"), ödüller ("odul:hak1,hak2"), mağaza eşyası (kelebeksiz, doğal ışıkta: "sade:hak"), rütbe rozeti ("rutbe:0-9", girişli: "rutbe:9:giris").
    /// Her önizlemenin kendi köşesi, kamerası ve ışığı vardır; görüntü saydam zeminle dokuya çizilir. Sayfadan kalkınca model ve doku bırakılır.
    /// </summary>
    [DefaultExecutionOrder(910)]
    public sealed class OnizlemeSahnesi : MonoBehaviour, IOnizleme, ISahneSaglayici
    {
        static readonly Dictionary<string, Texture> s_Sabit = new Dictionary<string, Texture>(); static readonly Dictionary<string, Action> s_Iste = new Dictionary<string, Action>();
        readonly Dictionary<string, OnizlemeKosesi> _l = new Dictionary<string, OnizlemeKosesi>(); readonly HashSet<string> _yok = new HashSet<string>(); readonly List<string> _sil = new List<string>(); ArayuzCizici _c; int _no;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Sabit.Clear(); s_Iste.Clear(); }
        /// <summary>Hazır bir dokuyu (garaj fotoğrafı) önizleme kimliğiyle gösterir; null: kaldırır.</summary>
        public static void Sabit(string kimlik, Texture t) { if (t == null) { s_Sabit.Remove(kimlik); s_Iste.Remove(kimlik); return; } s_Sabit[kimlik] = t; if (s_Iste.TryGetValue(kimlik, out var a)) a(); }

        void OnEnable() { _c = ArayuzCizici.Al(); _c.Sahne = this; SahneBaglari.Onizleme = this; }
        void OnDisable() { if (_c != null && ReferenceEquals(_c.Sahne, this)) _c.Sahne = null; if (ReferenceEquals(SahneBaglari.Onizleme, this)) SahneBaglari.Onizleme = null; foreach (var k in _l.Values) { k.Kapat(); SahneBaglari.BaskaSayisi--; } _l.Clear(); }

        // ---- IOnizleme
        public bool Var(string kimlik) => !string.IsNullOrEmpty(kimlik) && !_yok.Contains(kimlik) && (kimlik == "rp" || kimlik == "rpset" || kimlik.StartsWith("odul:", StringComparison.Ordinal) || kimlik.StartsWith("sade:", StringComparison.Ordinal) || kimlik.StartsWith("rutbe:", StringComparison.Ordinal) || s_Sabit.ContainsKey(kimlik));
        public void Dondur(string kimlik, float dx, float dy) { if (_l.TryGetValue(kimlik, out var k)) k.Cevir(dx, dy); }
        public void Yakin(string kimlik, float kat) { if (_l.TryGetValue(kimlik, out var k)) k.Yakin(kat); }

        // ---- ISahneSaglayici
        public Texture Ac(string kimlik, int en, int boy, Action yenidenIste)
        {
            if (s_Sabit.TryGetValue(kimlik, out var sb)) { s_Iste[kimlik] = yenidenIste; return sb; } if (!Var(kimlik)) return null;
            if (!_l.TryGetValue(kimlik, out var k)) { k = new OnizlemeKosesi(transform, kimlik, new Vector3(1000f + 100f * (_no++ % 8), 0f, 0f), () => { _yok.Add(kimlik); foreach (var e in _c.Yonetici.Yigin) e.Yenile(); }, _c.Yonetici.Baglam as Oturum); _l.Add(kimlik, k); SahneBaglari.BaskaSayisi++; }
            k.KapanmaKare = -1; return k.Boyut(en, boy);
        }
        /// <summary>Sayfa yeniden çizilirken aynı önizleme hemen geri istenebilir: iki kare beklenir.</summary>
        public void Kapat(string kimlik) { s_Iste.Remove(kimlik); if (_l.TryGetValue(kimlik, out var k)) k.KapanmaKare = Time.frameCount + 2; }

        void Update()
        {
            if (_l.Count == 0) return; float dt = Mathf.Min(Time.deltaTime, .1f); foreach (var p in _l) { if (p.Value.KapanmaKare >= 0 && Time.frameCount >= p.Value.KapanmaKare) _sil.Add(p.Key); else p.Value.Kare(dt); }
            foreach (var a in _sil) { _l[a].Kapat(); _l.Remove(a); SahneBaglari.BaskaSayisi--; } _sil.Clear();
        }
        void LateUpdate() { float dt = Mathf.Min(Time.deltaTime, .1f); foreach (var k in _l.Values) k.SonKare(dt); }
    }
}
