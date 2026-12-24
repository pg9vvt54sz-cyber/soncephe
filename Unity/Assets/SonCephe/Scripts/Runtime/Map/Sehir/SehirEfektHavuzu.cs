using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Map
{
    /// <summary>
    /// Şehirdeki ateş ve duman noktaları (sehir_duzeni.json: ates, duman). Nokta başına parçacık sistemi tutulmaz:
    /// küçük bir havuz kodla kurulur ve izleyiciye en yakın noktalara taşınır (mobil: aynı anda birkaç sistem).
    /// Malzemeleri SCSehirKurucu atar (URP Particles/Unlit; ateş toplamalı, duman alfa karışımlı).
    /// Ateş yuvalarında titreyen ışık vardır (MapLight "ates": gündüz de yanar, MapLightManager en yakınları açar).
    /// </summary>
    public class SehirEfektHavuzu : MonoBehaviour
    {
        [Serializable]
        public struct Nokta
        {
            public Vector3 konum;
            [Tooltip("Ateşte alev boyu ölçeği, dumanda bulut ölçeği (m)")] public float boy;
            [Tooltip("Duman sütununun yüksekliği (m); ateşte kullanılmaz")] public float yukseklik;
        }

        public Nokta[] atesler = new Nokta[0];
        public Nokta[] dumanlar = new Nokta[0];
        public Material atesMalzemesi, dumanMalzemesi;
        public int atesHavuzu = 8, dumanHavuzu = 6;
        public float atesMesafesi = 170f, dumanMesafesi = 320f;
        public float denetimAraligi = 0.5f;
        public bool atesIsigi = true;
        [Tooltip("Takip edilen nokta; boşsa ana kamera")] public Transform hedef;

        class Yuva { public GameObject go; public ParticleSystem ps; public MapLight isik; public int nokta = -1; }

        readonly List<Yuva> m_Ates = new List<Yuva>(), m_Duman = new List<Yuva>();
        readonly List<int> m_Aday = new List<int>(64);
        float[] m_Uzaklik = new float[0];
        float m_Sonraki;

        public int EtkinAtes { get { int n = 0; foreach (var y in m_Ates) if (y.nokta >= 0) n++; return n; } }
        public int EtkinDuman { get { int n = 0; foreach (var y in m_Duman) if (y.nokta >= 0) n++; return n; } }

        void Start()
        {
            for (int i = 0; i < Mathf.Min(atesHavuzu, atesler.Length); i++) m_Ates.Add(YuvaKur("Ates_" + i, true));
            for (int i = 0; i < Mathf.Min(dumanHavuzu, dumanlar.Length); i++) m_Duman.Add(YuvaKur("Duman_" + i, false));
        }

        void Update()
        {
            if (Time.unscaledTime < m_Sonraki) return;
            m_Sonraki = Time.unscaledTime + denetimAraligi;
            Vector3 p = hedef != null ? hedef.position : Camera.main != null ? Camera.main.transform.position : transform.position;
            Dagit(m_Ates, atesler, p, atesMesafesi, true);
            Dagit(m_Duman, dumanlar, p, dumanMesafesi, false);
        }

        /// <summary>
        /// En yakın noktaların indislerini (en çok <paramref name="adet"/>, uzaklığa göre sıralı) verir. Havuz dağıtımının saf kısmı.
        /// </summary>
        public static void EnYakinlar(Nokta[] noktalar, Vector3 p, float mesafe, int adet, List<int> sonuc, ref float[] uzaklik)
        {
            sonuc.Clear();
            if (noktalar == null || adet <= 0) return;
            if (uzaklik == null || uzaklik.Length < noktalar.Length) uzaklik = new float[noktalar.Length];
            float m2 = mesafe * mesafe;
            // en yakın "adet" nokta sıralı tutulur (araya ekleme): her denetimde lambda ve tam sıralama yok
            for (int i = 0; i < noktalar.Length; i++)
            {
                float dx = noktalar[i].konum.x - p.x, dy = noktalar[i].konum.y - p.y, dz = noktalar[i].konum.z - p.z;
                float d = dx * dx + dy * dy + dz * dz;
                uzaklik[i] = d;
                if (d > m2 || (sonuc.Count >= adet && d >= uzaklik[sonuc[sonuc.Count - 1]])) continue;
                int j = sonuc.Count;
                while (j > 0 && uzaklik[sonuc[j - 1]] > d) j--;
                sonuc.Insert(j, i);
                if (sonuc.Count > adet) sonuc.RemoveAt(sonuc.Count - 1);
            }
        }

        void Dagit(List<Yuva> havuz, Nokta[] noktalar, Vector3 p, float mesafe, bool ates)
        {
            if (havuz.Count == 0) return;
            EnYakinlar(noktalar, p, mesafe, havuz.Count, m_Aday, ref m_Uzaklik);
            // istenmeyen yuvaları boşalt; zaten atanmış noktaları aday listesinden düş
            foreach (var y in havuz)
            {
                if (y.nokta < 0) continue;
                int k = m_Aday.IndexOf(y.nokta);
                if (k >= 0) m_Aday.RemoveAt(k);
                else Birak(y);
            }
            foreach (int idx in m_Aday)
            {
                Yuva bos = null;
                foreach (var y in havuz) if (y.nokta < 0) { bos = y; break; }
                if (bos == null) break;
                Ata(bos, idx, noktalar[idx], ates);
            }
        }

        void Birak(Yuva y)
        {
            y.nokta = -1;
            y.ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            y.go.SetActive(false);
        }

        void Ata(Yuva y, int idx, Nokta n, bool ates)
        {
            y.nokta = idx;
            y.go.transform.position = n.konum;
            y.go.SetActive(true);
            float boy = Mathf.Max(0.3f, n.boy);
            var main = y.ps.main;
            var em = y.ps.emission;
            var sh = y.ps.shape;
            if (ates)
            {
                main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.85f);
                main.startSize = new ParticleSystem.MinMaxCurve(boy * 0.55f, boy * 1.05f);
                main.startSpeed = new ParticleSystem.MinMaxCurve(boy * 1.1f, boy * 2.1f);
                main.maxParticles = 40;
                em.rateOverTime = 24f;
                sh.radius = boy * 0.28f;
                if (y.isik != null)
                {
                    y.isik.transform.localPosition = new Vector3(0f, 0f, boy * 0.8f);   // yuva -90° X dönük: yerel +Z = dünya yukarı
                    y.isik.baseIntensity = 1.6f + boy * 0.6f;
                    var l = y.isik.GetComponent<Light>();
                    if (l != null) l.range = 7f + boy * 4f;
                }
            }
            else
            {
                float hiz = 2.2f, omur = Mathf.Clamp(Mathf.Max(8f, n.yukseklik) / hiz, 5f, 18f);
                main.startLifetime = new ParticleSystem.MinMaxCurve(omur * 0.8f, omur);
                main.startSize = new ParticleSystem.MinMaxCurve(boy * 2.6f, boy * 3.6f);   // ömür boyunca 0,25 → 1 katına büyür
                main.startSpeed = new ParticleSystem.MinMaxCurve(hiz * 0.8f, hiz * 1.1f);
                main.maxParticles = 28;
                em.rateOverTime = 1.1f;
                sh.radius = boy * 0.3f;
            }
            y.ps.Clear(true);
            y.ps.Play(true);
        }

        Yuva YuvaKur(string ad, bool ates)
        {
            var go = new GameObject(ad);
            go.transform.SetParent(transform, false);
            go.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);   // koni yukarı
            go.SetActive(false);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = ates ? -0.05f : -0.01f;
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.283f);
            var em = ps.emission; em.enabled = true;
            var sh = ps.shape; sh.enabled = true; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = ates ? 9f : 6f;
            var col = ps.colorOverLifetime; col.enabled = true;
            var g = new Gradient();
            if (ates)
                g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.82f, 0.34f), 0f), new GradientColorKey(new Color(1f, 0.42f, 0.08f), 0.45f), new GradientColorKey(new Color(0.7f, 0.1f, 0.02f), 1f) },
                    new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.95f, 0.12f), new GradientAlphaKey(0.6f, 0.6f), new GradientAlphaKey(0f, 1f) });
            else
                g.SetKeys(new[] { new GradientColorKey(new Color(0.06f, 0.055f, 0.05f), 0f), new GradientColorKey(new Color(0.34f, 0.33f, 0.32f), 1f) },
                    new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.6f, 0.1f), new GradientAlphaKey(0.45f, 0.5f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var sz = ps.sizeOverLifetime; sz.enabled = true;
            sz.size = new ParticleSystem.MinMaxCurve(1f, ates ? AnimationCurve.Linear(0f, 0.7f, 1f, 0.25f) : AnimationCurve.Linear(0f, 0.25f, 1f, 1f));
            if (!ates)
            {
                var vel = ps.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World;
                vel.x = new ParticleSystem.MinMaxCurve(0.3f, 0.9f); vel.y = new ParticleSystem.MinMaxCurve(0f, 0f); vel.z = new ParticleSystem.MinMaxCurve(-0.2f, 0.3f);
            }
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = ates ? atesMalzemesi : dumanMalzemesi;
            r.renderMode = ParticleSystemRenderMode.Billboard;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            var y = new Yuva { go = go, ps = ps };
            if (ates && atesIsigi)
            {
                var lg = new GameObject("Isik");
                lg.transform.SetParent(go.transform, false);
                var lt = lg.AddComponent<Light>();
                lt.type = LightType.Point; lt.color = new Color(1f, 0.55f, 0.2f); lt.shadows = LightShadows.None; lt.range = 12f; lt.enabled = false;
                var ml = lg.AddComponent<MapLight>();
                ml.kind = "ates"; ml.flicker = true; ml.alwaysOn = true; ml.baseIntensity = 2.2f;
                y.isik = ml;
            }
            return y;
        }
    }
}
