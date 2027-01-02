using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Yerleşmiş satırları çizer. Harf yerleri YaziOlcu'dan gelir (web ile aynı genişlik, harf aralığı, eğik yazı, çok renkli satır); harf görüntüsü Unity'nin dinamik yazı tipi atlasındandır.
    /// Her yazı tipi ayrı atlastır; düğümde iki yazı tipi varsa ikincisi ek bir YaziGrafik ile çizilir.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class YaziGrafik : MaskableGraphic
    {
        static readonly Font[] s_F = new Font[6]; static readonly List<YaziGrafik> s_Acik = new List<YaziGrafik>(); static bool s_Bagli; static readonly UIVertex[] s_K = new UIVertex[4];
        Dugum d; float saydam = 1; internal Tip tip; Font font; bool istiyor;

        public static Font Yazi(Tip t)
        {
            int i = (int)t; if (s_F[i] != null) return s_F[i];
            s_F[i] = Resources.Load<Font>("Arayuz/Yazi/" + YaziVerisi.Ad[i]);
            if (s_F[i] == null) { Debug.LogError("[SonCephe] yazı tipi yok: " + YaziVerisi.Ad[i]); s_F[i] = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
            return s_F[i];
        }
        public override Texture mainTexture => font != null && font.material != null ? font.material.mainTexture : base.mainTexture;

        internal void Yaz(Dugum dugum, float s, Tip t) { d = dugum; saydam = s; tip = t; var f = Yazi(t); if (f != font) { font = f; SetMaterialDirty(); } SetVerticesDirty(); }
        internal void Degis(Dugum dugum) => d = dugum;

        protected override void OnEnable()
        {
            base.OnEnable(); s_Acik.Add(this); if (!s_Bagli) { s_Bagli = true; Font.textureRebuilt += Yenilendi; }
        }
        protected override void OnDisable() { s_Acik.Remove(this); base.OnDisable(); }
        // atlas yeniden dizildi: o yazı tipini kullanan bütün yazıların harf yerleri değişti
        static void Yenilendi(Font f)
        {
            for (int i = 0; i < s_Acik.Count; i++)
            {
                var y = s_Acik[i]; if (y == null || y.font != f || y.istiyor) continue;
                if (CanvasUpdateRegistry.IsRebuildingGraphics() || CanvasUpdateRegistry.IsRebuildingLayout()) { y.UpdateGeometry(); y.UpdateMaterial(); } else y.SetAllDirty();
            }
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear(); if (d == null || d.satirlar == null || font == null) return;
            float k = 1 / KutuGrafik.Piksel(this); var L = d.satirlar;
            istiyor = true; // istek atlası yenilerse kendimizi yeniden çağırmayalım: harf yerleri aşağıda zaten yeni okunur
            for (int i = 0; i < L.Count; i++) if (L[i].tip == tip) font.RequestCharactersInTexture(L[i].yazi, Boy(L[i].boy * k), FontStyle.Normal);
            istiyor = false; vh.Clear(); // istek atlası yenilediyse öteki yazılar ortak köşe listesini kendi harfleriyle doldurmuştur
            if (d.yaziGolge != null) for (int g = d.yaziGolge.Length - 1; g >= 0; g--)
                {
                    var o = d.yaziGolge[g]; if (o.bulanik < 1.5f) { Dok(vh, k, o.x, o.y, o.renk, 1); continue; }
                    // yumuşak gölge: çevreye dağıtılmış dört soluk kopya
                    float r = o.bulanik * .3f; Dok(vh, k, o.x - r, o.y, o.renk, .34f); Dok(vh, k, o.x + r, o.y, o.renk, .34f); Dok(vh, k, o.x, o.y - r, o.renk, .34f); Dok(vh, k, o.x, o.y + r, o.renk, .34f);
                }
            Dok(vh, k, 0, 0, default, 0);
        }
        static int Boy(float px) => Mathf.Clamp(Mathf.RoundToInt(px), 6, 220);

        void Dok(VertexHelper vh, float k, float ox, float oy, Renk golge, float golgeAlfa)
        {
            var r = rectTransform.rect; var L = d.satirlar; float eg = d.italik ? .25f : 0;
            for (int i = 0; i < L.Count; i++)
            {
                var s = L[i]; if (s.tip != tip) continue; int b = Boy(s.boy * k); float o = s.boy / b; // istenen boy / atlas boyu
                Color32 c = golgeAlfa > 0 ? RenkUyum.Cevir(golge.Alfa(saydam * golgeAlfa)) : RenkUyum.Cevir((s.renkli ? s.renk : d.renk).Alfa(saydam)); if (c.a == 0) continue; bool gecis = golgeAlfa == 0 && d.yaziGecis && !s.renkli; Color32 c2 = gecis ? RenkUyum.Cevir(d.renkAlt.Alfa(saydam)) : c; // büyük harfin boyu, yazı boyunun .7'sidir
                float x = r.xMin + s.x + ox, y = r.yMax - s.taban - oy; if (golgeAlfa == 0) y = Mathf.Round(y * k) / k;
                var t = s.yazi;
                for (int j = 0; j < t.Length; j++)
                {
                    char h = t[j]; float w = YaziOlcu.Harf(h, tip) * s.boy;
                    if (h != ' ' && h != '\u00a0' && font.GetCharacterInfo(h, out var q, b, FontStyle.Normal) && q.maxX > q.minX)
                    {
                        float x0 = x + q.minX * o, x1 = x + q.maxX * o, y0 = y + q.minY * o, y1 = y + q.maxY * o, e0 = q.minY * o * eg, e1 = q.maxY * o * eg;
                        s_K[0].position = new Vector3(x0 + e0, y0); s_K[0].uv0 = q.uvBottomLeft; s_K[1].position = new Vector3(x0 + e1, y1); s_K[1].uv0 = q.uvTopLeft; s_K[2].position = new Vector3(x1 + e1, y1); s_K[2].uv0 = q.uvTopRight; s_K[3].position = new Vector3(x1 + e0, y0); s_K[3].uv0 = q.uvBottomRight;
                        s_K[0].color = s_K[1].color = s_K[2].color = s_K[3].color = c; if (gecis) { s_K[0].color = s_K[3].color = Color32.Lerp(c2, c, (y0 - y) / (s.boy * .7f)); s_K[1].color = s_K[2].color = Color32.Lerp(c2, c, (y1 - y) / (s.boy * .7f)); } if (vh.currentVertCount > 64000) return; vh.AddUIVertexQuad(s_K);
                    }
                    x += w + d.harfAra;
                }
            }
        }
    }
}
