using System;
using System.Collections.Generic;

namespace SonCephe.Web.Ag
{
    /// <summary>Odadaki başka bir bağlantı ve yayımladığı durum.</summary>
    sealed class OdaEsi
    {
        public string Es, Uid;
        public Dictionary<string, object> Veri = new Dictionary<string, object>();
    }

    /// <summary>
    /// Sunucudaki durum odası: '' lobi, 'takim-xxxxxxxx' takım. Kendi durumumuz bütün olarak gönderilir, ötekilerin durumu ya bütün ('peers')
    /// ya da yalnız değişen alanlarla ('pd') gelir (web/net-vps.js roomApi, sunucu/server.js).
    /// </summary>
    sealed class Oda
    {
        const int DoluHat = 6000;
        readonly AgBaglanti ag;
        public readonly string Ad;
        public readonly Dictionary<string, OdaEsi> Esler = new Dictionary<string, OdaEsi>();
        readonly Dictionary<string, object> durum = new Dictionary<string, object>();
        bool bekliyor;
        double beklemeMs;
        public bool Acik;
        public event Action Degisti;

        public Oda(AgBaglanti ag, string ad) { this.ag = ag; Ad = ad; }

        public void Katil()
        {
            Acik = true;
            durum.Clear();
            Esler.Clear();
            ag.Gonder(Ileti.Yeni("join").Ek("room", Ad));
        }

        public void Ayril()
        {
            if (!Acik) return;
            Acik = false;
            durum.Clear();
            Esler.Clear();
            ag.Gonder(Ileti.Yeni("leave").Ek("room", Ad));
        }

        /// <summary>null değer alanı kaldırır. Hat doluysa yalnız en son durum, hat boşalınca gider.</summary>
        public void Yaz(string k, object v) { if (v == null) durum.Remove(k); else durum[k] = v; }

        public void Yayinla()
        {
            if (!Acik || !ag.Bagli) return;
            if (ag.BekleyenBayt > DoluHat) { bekliyor = true; beklemeMs = AgSaat.Ms + 60; return; }
            bekliyor = false;
            ag.Gonder(Ileti.Yeni("pres").Ek("room", Ad).Nesne("data", durum));
        }

        public void Guncelle() { if (bekliyor && AgSaat.Ms >= beklemeMs) Yayinla(); }

        public void Baglandi()
        {
            if (!Acik) return;
            if (Ad.Length > 0) ag.Gonder(Ileti.Yeni("join").Ek("room", Ad));
            if (durum.Count > 0) Yayinla();
        }

        public void Hepsi(JsonDeger m, string benim)
        {
            if (!Acik) return;
            Esler.Clear();
            foreach (var p in m["peers"])
            {
                var e = new OdaEsi { Es = p["peer"].Metin(), Uid = p["by"].Metin(null) };
                if (e.Uid == benim) continue;
                if (p["presence"].Tur == JsonTur.Nesne) e.Veri = (Dictionary<string, object>)p["presence"].Kopya();
                Esler[e.Es] = e;
            }
            Degisti?.Invoke();
        }

        public void Fark(JsonDeger m, string benim)
        {
            if (!Acik) return;
            foreach (var g in m["git"]) Esler.Remove(g.Metin());
            foreach (var q in m["d"])
            {
                string es = q["p"].Metin();
                if (!Esler.TryGetValue(es, out var e))
                {
                    e = new OdaEsi { Es = es, Uid = q["by"].Metin(null) };
                    if (e.Uid == benim) continue;
                    Esler[es] = e;
                }
                foreach (var x in q["x"]) Sil(e.Veri, x.Metin());
                foreach (var x in q["d"]) Koy(e.Veri, x.Ad, x.Kopya());
            }
            Degisti?.Invoke();
        }

        // Anahtardaki tek nokta bir alt nesneyi gösterir: "g.x" → g içindeki x
        static void Sil(Dictionary<string, object> v, string k)
        {
            int i = k.IndexOf('.');
            if (i < 0) v.Remove(k);
            else if (v.TryGetValue(k.Substring(0, i), out var a) && a is Dictionary<string, object> d) d.Remove(k.Substring(i + 1));
        }

        static void Koy(Dictionary<string, object> v, string k, object d)
        {
            int i = k.IndexOf('.');
            if (i < 0) { v[k] = d; return; }
            string a = k.Substring(0, i);
            if (!(v.TryGetValue(a, out var o) && o is Dictionary<string, object> alt)) v[a] = alt = new Dictionary<string, object>();
            alt[k.Substring(i + 1)] = d;
        }
    }
}
