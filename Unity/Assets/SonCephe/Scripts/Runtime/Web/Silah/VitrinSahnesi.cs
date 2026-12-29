using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace SonCephe.Web.Silah
{
    /// <summary>
    /// Vitrin deseninin 3B öldürme sahnesi (vitrin50.js): buz dikenleri, ejder pençesi, maskara maskesi. Hareket saniyede 60 örnekle dökülmüştür (Desen/Vitrin_&lt;id&gt;_Oynatim);
    /// iki sahne aynı anda oynar, üçüncü en eskiyi kapatır. Kurulan sahne yeniden kullanılır.
    /// </summary>
    [DisallowMultipleComponent]
    public class VitrinSahnesi : MonoBehaviour, IGorunumKare
    {
        const int TANE = 11;
        static readonly List<VitrinSahnesi> s_Hepsi = new List<VitrinSahnesi>();
        static readonly int Alfa = Shader.PropertyToID("_Alfa");
        static int s_Sayac;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { s_Hepsi.Clear(); s_Sayac = 0; }

        public string Id { get; private set; }
        public bool Oynuyor { get; private set; }
        float[] _d; int _kare, _parca; float _sure, _t; Transform[] _p; Renderer[] _r; MaterialPropertyBlock _mpb; int _once = -1;

        /// <summary>Sahneyi önceden kurar (yükleme ekranı). Desenin sahnesi yoksa null.</summary>
        public static async Task<VitrinSahnesi> Hazirla(string desen)
        {
            if (Array.IndexOf(SilahGorunum.Vitrin, desen) < 0) return null;
            foreach (var v in s_Hepsi) if (v != null && v.Id == desen && !v.Oynuyor) return v;
            string ad = "Desen/Vitrin_" + desen.Replace('.', '_');
            var veri = await Icerik.Al<TextAsset>(ad + "_Oynatim"); var model = await Icerik.Al<GameObject>(ad);
            if (veri == null || model == null) return null;
            var g = new GameObject("Vitrin " + desen); DontDestroyOnLoad(g);
            var s = g.AddComponent<VitrinSahnesi>(); s.Id = desen; var b = veri.bytes; Icerik.Birak<TextAsset>(ad + "_Oynatim");
            s._d = new float[b.Length / 4]; Buffer.BlockCopy(b, 0, s._d, 0, b.Length);
            s._kare = (int)s._d[0]; s._parca = (int)s._d[1]; s._sure = s._d[2]; s._mpb = new MaterialPropertyBlock();
            var o = Instantiate(model, g.transform, false); s._p = new Transform[s._parca]; s._r = new Renderer[s._parca];
            for (int i = 0; i < s._parca; i++) { s._p[i] = WebTablo.Bul(o.transform, "P" + i); s._r[i] = s._p[i].GetComponent<Renderer>(); }
            g.SetActive(false); s_Hepsi.Add(s);
            return s;
        }

        /// <summary>Sahneyi yerde oynatır; hazır değilse kurulduğu an başlar. yuz: maske kameraya dönük doğar.</summary>
        public static async void Oynat(string desen, Vector3 yer, Vector3 kamera)
        {
            var s = await Hazirla(desen);
            if (s == null) return;
            int n = 0; VitrinSahnesi eski = null;
            foreach (var v in s_Hepsi) if (v != null && v.Oynuyor) { n++; if (eski == null || v._t > eski._t) eski = v; }
            if (n >= 2 && eski != null) eski.Dur();
            float yon = desen == "M416.5" ? Mathf.Atan2(kamera.x - yer.x, kamera.z - yer.z) * Mathf.Rad2Deg : WebKoordinat.Yon(++s_Sayac * 2.4f % (Mathf.PI * 2f));
            s.transform.SetPositionAndRotation(yer, Quaternion.Euler(0f, yon, 0f)); s._t = 0f; s._once = -1; s.Oynuyor = true; s.gameObject.SetActive(true); s.Yerlestir(0); GorunumKaresi.Ekle(s);
        }

        public void Dur() { Oynuyor = false; if (this != null) gameObject.SetActive(false); }

        bool IGorunumKare.Kare(float dt, Vector3 kamera)
        {
            if (!Oynuyor) return false;
            _t += dt; int k = (int)(_t / _sure * _kare);
            if (k > _kare) { Dur(); return false; }
            if (k != _once) Yerlestir(k);
            return true;
        }

        void Yerlestir(int k)
        {
            _once = k; int o = 3 + k * _parca * TANE;
            for (int i = 0; i < _parca; i++, o += TANE)
            {
                float a = _d[o + 10]; bool gor = a > 0f;
                if (_r[i].enabled != gor) _r[i].enabled = gor;
                if (!gor) continue;
                _p[i].localPosition = WebKoordinat.Nokta(_d[o], _d[o + 1], _d[o + 2]); _p[i].localRotation = WebKoordinat.Donus(_d[o + 3], _d[o + 4], _d[o + 5], _d[o + 6]); _p[i].localScale = new Vector3(_d[o + 7], _d[o + 8], _d[o + 9]);
                _mpb.SetFloat(Alfa, a); _r[i].SetPropertyBlock(_mpb);
            }
        }

        /// <summary>Oynamayan sahneleri bellekten çıkarır (maç sonu).</summary>
        public static void Birak()
        {
            for (int i = s_Hepsi.Count - 1; i >= 0; i--)
            {
                var v = s_Hepsi[i];
                if (v != null && v.Oynuyor) continue;
                s_Hepsi.RemoveAt(i);
                if (v == null) continue;
                Icerik.Birak<GameObject>("Desen/Vitrin_" + v.Id.Replace('.', '_')); Destroy(v.gameObject);
            }
        }
    }
}
