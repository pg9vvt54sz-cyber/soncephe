using System;
using System.Collections.Generic;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Merminin, bıçağın ve nişan yardımının gördüğü kişi (web/isabet.js, game.js allUnits). Kemik noktaları görünen iskeletten ve yalnız ışın yakınından geçtiğinde okunur; aynı karede ikinci kez hesaplanmaz.
    /// </summary>
    public sealed class SavasHedefi
    {
        /// <summary>Sahadaki herkes (yerel oyuncu ve kuklalar dahil).</summary>
        public static readonly List<SavasHedefi> Hepsi = new List<SavasHedefi>(64);
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() => Hepsi.Clear();
        public static SavasHedefi Bul(int no) { for (int i = 0; i < Hepsi.Count; i++) if (Hepsi[i].no == no) return Hepsi[i]; return null; }

        public int no = -1, arac = -1, durus; public string ad = "";
        public bool yasiyor = true, yarali, dusman = true, bot, kukla, ben;
        /// <summary>Kapalı taramalı araçtaki kişi vurulmaz: mermi araca değer (tarama83.js).</summary>
        public bool zirhta;
        /// <summary>Gövde sahnede çiziliyor: kemikler geçerli.</summary>
        public bool gorunur;
        /// <summary>Ayağın yeri; yon: Unity y açısı (derece); olcek: karakterin boy ölçeği.</summary>
        public Vector3 konum; public float yon, olcek = 1f;
        Transform[] _a = Array.Empty<Transform>(), _b = Array.Empty<Transform>(); Transform _kalca, _boyun; readonly GovdeOlcu _o = new GovdeOlcu(); int _kare = -1; bool _var;

        /// <summary>İskeleti bağlar: web kemik adları hiyerarşide yoksa insansı Animator'daki karşılığı alınır. null verilirse iskelet bırakılır.</summary>
        public void Kur(Transform kok, Animator an)
        {
            var P = SilahVeri.Isabet; _var = false; _kare = -1; if (kok == null || P.Length == 0) { _a = _b = Array.Empty<Transform>(); return; } var s = new Dictionary<string, Transform>(80); Topla(kok, s);
            Transform K(string ad) { if (s.TryGetValue(ad, out var t)) return t; return an != null && an.isHuman && Enum.TryParse(ad.Replace("_", ""), out HumanBodyBones h) && h < HumanBodyBones.LastBone ? an.GetBoneTransform(h) : null; }
            _a = new Transform[P.Length]; _b = new Transform[P.Length]; for (int i = 0; i < P.Length; i++) { _a[i] = K(P[i].kemik); _b[i] = K(P[i].uc); } _kalca = K("Hips"); _boyun = K("Neck"); _var = _kalca != null; _o.Hazirla(P.Length);
        }
        static void Topla(Transform t, Dictionary<string, Transform> s) { if (!s.ContainsKey(t.name)) s[t.name] = t; for (int i = 0; i < t.childCount; i++) Topla(t.GetChild(i), s); }

        /// <summary>Bu karedeki ölçü.</summary>
        public GovdeOlcu Olcu()
        {
            if (_kare == Time.frameCount) return _o; _kare = Time.frameCount; _o.konum = konum; _o.durus = durus; _o.yon = yon; _o.olcek = olcek; _o.kemikVar = _var && gorunur && _kalca != null; if (!_o.kemikVar) return _o;
            _o.kalca = _kalca.position; _o.boyunVar = _boyun != null; if (_o.boyunVar) _o.boyun = _boyun.position;
            for (int i = 0; i < _a.Length; i++) { bool v = _a[i] != null && _b[i] != null; _o.var_[i] = v; if (v) { _o.a[i] = _a[i].position; _o.b[i] = _b[i].position; } } return _o;
        }
        /// <summary>Yer aynı karede değiştiyse (ışınlanma) yeniden ölçülsün.</summary>
        public void Tazele() => _kare = -1;

        /// <summary>Işın bu kişiye değiyor mu; best: en yakın engel.</summary>
        public bool Isin(Vector3 o, Vector3 d, double best, out double t, out bool kafa)
        {
            t = -1; kafa = false; if (zirhta) return false; double x = konum.x - o.x, y = konum.y + .85 - o.y, z = konum.z - o.z, q = x * d.x + y * d.y + z * d.z;
            if (q < -1.6 || q > best + 1.6 || x * x + y * y + z * z - q * q > 2.6) return false; return ben || !dusman ? IsabetHesabi.Silindir(konum, durus, o, d, best, out t, out kafa) : IsabetHesabi.Govde(Olcu(), o, d, best, out t, out kafa);
        }
        /// <summary>Gövdenin görünürlük noktası (web: 1,2 m; yerdeyken ,35).</summary>
        public Vector3 Gogus => konum + Vector3.up * (durus == 2 || yarali ? .35f : 1.2f);
    }
}
