using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Arac;
using UnityEngine;

namespace SonCephe.Web.Surus
{
    /// <summary>Maç başındaki bekleme alanı (giris.js kur): beton pist, duvarlar, poligon, silah masaları ve duran araçlar. Haritadan 6 km uzaktadır; maç başlayınca bellekten çıkar.</summary>
    public sealed class BeklemeAlani
    {
        const string Sahne = "Ucus/Bekleme"; public readonly GameObject kok; readonly List<Component> _ek = new List<Component>(); bool _bitti, _var;
        /// <summary>Masadaki denenecek silah: (silah, dünya konumu). Eşya kolu koyar ve alandan çıkınca kaldırır.</summary>
        public static IEnumerable<(string silah, Vector3 yer)> Silahlar() { foreach (var m in BeklemeVeri.Masalar) yield return (m.silah, new Vector3(-(float)(BeklemeVeri.X + m.x), (float)BeklemeVeri.MasaY, (float)(BeklemeVeri.Z + m.z))); }
        public static bool Icinde(Vector3 p) => p.z > BeklemeVeri.SinirZ;

        /// <param name="carpistirici">Mermi ve kamera ışını Unity fiziğiyle aranıyorsa kutular çarpıştırıcı olur.</param>
        public BeklemeAlani(Transform ust, bool carpistirici = true)
        {
            kok = new GameObject("BeklemeAlani"); kok.transform.SetParent(ust, false); kok.transform.position = new Vector3(-(float)BeklemeVeri.X, 0f, (float)BeklemeVeri.Z);
            if (carpistirici)
            {
                Kutu(new Vector3(0f, -.5f, 0f), new Vector3(560f, 1f, 560f), "toprak"); foreach (var b in BeklemeVeri.Kutular) Kutu(new Vector3(-(float)(b.x0 + b.x1) * .5f, (float)(b.y0 + b.h) * .5f, (float)(b.z0 + b.z1) * .5f), new Vector3((float)(b.x1 - b.x0), (float)(b.h - b.y0), (float)(b.z1 - b.z0)), b.malzeme);
            }
            _ = Yukle();
        }
        // çarpıştırıcının adı yüzey türüdür (mermi izi ve ayak sesi buradan okuyabilir)
        void Kutu(Vector3 m, Vector3 b, string mal) { var g = new GameObject(mal); g.transform.SetParent(kok.transform, false); g.transform.localPosition = m; g.AddComponent<BoxCollider>().size = b; g.isStatic = false; }
        async Task Yukle()
        {
            try
            {
                var p = await Icerik.Al<GameObject>(Sahne); if (p != null) { if (_bitti) { Icerik.Birak<GameObject>(Sahne); return; } _var = true; UnityEngine.Object.Instantiate(p, kok.transform, false); }
                foreach (var m in BeklemeVeri.Modeller.ToArray())
                {
                    if (_bitti) return; Component c; if (m.ad == "NakliyeUcagi") c = await NakliyeUcagi.Olustur(kok.transform); else c = await AracGorunum.Olustur(m.ad, kok.transform); if (c == null) continue; if (_bitti) { UnityEngine.Object.Destroy(c.gameObject); return; }
                    c.transform.localPosition = new Vector3(-(float)m.x, 0f, (float)m.z); c.transform.localRotation = Quaternion.Euler(0f, WebKoordinat.Yon((float)m.yon), 0f); _ek.Add(c);
                }
            }
            catch (Exception e) { Debug.LogException(e); }
        }
        public void Sil() { if (_bitti) return; _bitti = true; foreach (var c in _ek) if (c != null) UnityEngine.Object.Destroy(c.gameObject); _ek.Clear(); if (kok != null) UnityEngine.Object.Destroy(kok); if (_var) Icerik.Birak<GameObject>(Sahne); }
    }
}
