using System;
using SonCephe.Web.Performans;
using SonCephe.Web.Ses;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>Merminin durduğu yer. kisi, arac, hedef: en çok biri doludur; dunya: yüzeye değdi.</summary>
    public struct MermiSonucu
    {
        public float t; public Vector3 uc; public SavasHedefi kisi; public bool kafa; public int arac, lastik; public bool hedefVar, dunya; public Poligon.Vurus hedef; public SavasVurus vurus;
        public bool Bos => kisi == null && arac < 0 && !hedefVar && !dunya;
    }

    /// <summary>
    /// Mermi (web/game.js shoot, crossPoint): ışın sırayla dünyaya, kişilere, araçlara ve poligon hedeflerine sorulur, en yakını kazanır; mermi izi, çarpma ve vızıltı buradan çıkar.
    /// Hasarı uygulamaz: sonucu çağıran (OyuncuSavas) sunucuya bildirir ya da Eğitim'de yerelde hesaplar.
    /// </summary>
    public sealed class MermiYonetici
    {
        public Poligon poligon;
        /// <summary>Merminin geçtiği yol (a, b, ben attım): cam kırma bunu dinler.</summary>
        public event Action<Vector3, Vector3, bool> Gecti;
        /// <summary>Mermi yüzeyde durdu (vuruş, çıkış, yön): kapı hasarı bunu dinler. Yalnız kendi atışım.</summary>
        public event Action<SavasVurus, Vector3, Vector3> DunyaVuruldu;

        /// <summary>atan null: takım ayrımı yapılmaz. haricArac: atanın içinde olduğu araç.</summary>
        public MermiSonucu Coz(Vector3 o, Vector3 d, float menzil, SavasHedefi atan, int haricArac = -1)
        {
            var s = new MermiSonucu { arac = -1, lastik = -1, t = menzil }; if (SavasDunyasi.Aktif.Isin(o, d, menzil, out var v)) { s.t = v.t; s.vurus = v; s.dunya = true; }
            var L = SavasHedefi.Hepsi; bool dost = atan == null || !atan.dusman;   // takım içi hasar yok
            for (int i = 0; i < L.Count; i++) { var u = L[i]; if (u == atan || !u.yasiyor || atan != null && !u.dusman == dost) continue; if (u.Isin(o, d, s.t, out double t, out bool k)) { s.t = (float)t; s.kisi = u; s.kafa = k; s.dunya = false; } }
            if (SavasAraclari.Isin(o, d, s.t, haricArac, out float ta, out int no, out int las)) { s.t = ta; s.kisi = null; s.kafa = s.dunya = false; s.arac = no; s.lastik = las; }
            if (poligon != null && poligon.Isin(o, d, s.t, out var h)) { s.t = h.t; s.kisi = null; s.kafa = s.dunya = false; s.arac = s.lastik = -1; s.hedefVar = true; s.hedef = h; }
            s.uc = o + d * s.t; return s;
        }

        /// <summary>Bir mermi: yolu, izi ve çarpması. d saçılmış birim yön; iz: izin başladığı yer (namlu); izli: uçan iz çizilsin.</summary>
        public MermiSonucu At(Vector3 o, Vector3 d, float menzil, string silah, Vector3 iz, SavasHedefi atan, int haricArac = -1, bool izli = true)
        {
            var s = Coz(o, d, menzil, atan, haricArac); bool ben = atan != null && atan.ben; if (ben && s.dunya && s.t < menzil - .001f && DunyaVuruldu != null) DunyaVuruldu(s.vurus, o, d);
            var k = KareYonetici.Kamera; if (izli && (ben || k != null && (o - k.transform.position).sqrMagnitude < 28900f)) EfektYonetici.MermiIzi(iz, s.uc, silah); if (Gecti != null) Gecti(o, s.uc, ben);
            if (s.kisi != null) EfektYonetici.Carpma(s.uc, "et"); else if (s.hedefVar) EfektYonetici.Carpma(s.uc, s.hedef.h.tur == "daire" ? "beton" : "metal"); else if (s.arac >= 0) EfektYonetici.Carpma(s.uc, "metal"); else if (s.dunya && s.t < menzil - .5f) EfektYonetici.Carpma(s.uc, string.IsNullOrEmpty(s.vurus.malzeme) ? "beton" : s.vurus.malzeme);
            return s;
        }

        /// <summary>Nişangâhın altındaki nokta: üçüncü şahısta mermi namludan buraya gider. enAz: kamera ile oyuncu arasındakiler sayılmaz.</summary>
        public static Vector3 NisanNoktasi(Vector3 goz, Vector3 yon, float menzil, Vector3 oyuncu, SavasHedefi ben, int haricArac = -1)
        {
            float enAz = Vector3.Distance(goz, oyuncu) * .9f; double best = SavasDunyasi.Isin(goz, yon, menzil); var L = SavasHedefi.Hepsi;
            for (int i = 0; i < L.Count; i++) { var u = L[i]; if (u == ben || !u.yasiyor) continue; if (u.Isin(goz, yon, best, out double t, out _) && t > enAz) best = t; }
            if (SavasAraclari.Isin(goz, yon, (float)best, haricArac, out float ta, out _, out _) && ta > enAz) best = ta; return goz + yon * (float)Math.Min(best, menzil);
        }

        /// <summary>Başkasının mermisi oyuncunun yakınından geçti (2,5 m).</summary>
        public static bool Vizilti(Vector3 o, Vector3 d, float boy, Vector3 oyuncu)
        {
            var g = oyuncu + Vector3.up * 1.5f; float t = Mathf.Clamp(Vector3.Dot(g - o, d), 0f, boy); var p = o + d * t; if ((p - g).sqrMagnitude >= 6.25f) return false; SesCalar.Cal("mermi_vizilti", p, .6f); return true;
        }
    }
}
