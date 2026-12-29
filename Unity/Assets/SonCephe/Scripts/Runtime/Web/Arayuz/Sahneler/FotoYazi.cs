using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Arayuz.Sahneler
{
    /// <summary>Garaj fotoğrafının altındaki yazı: solda ad ve rütbe, sağda oyunun adı. Arayüz fotoğrafa girmediği için dokuya ayrıca çizilir.</summary>
    static class FotoYazi
    {
        public static void Ciz(RenderTexture rt, string ad, string alt)
        {
            float w = rt.width, h = rt.height, k = h / 415f; var c = new CommandBuffer { name = "FotoYazi" }; var sil = new List<Object>(8); c.SetRenderTarget(rt); c.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.Ortho(0f, w, 0f, h, -1f, 1f));
            var z = new Mesh { hideFlags = HideFlags.DontSave, vertices = new[] { Vector3.zero, new Vector3(0f, 62f * k), new Vector3(w, 62f * k), new Vector3(w, 0f) }, uv = new Vector2[4], triangles = new[] { 0, 1, 2, 0, 2, 3 } }; Color d = new Color(.031f, .039f, .063f, .85f), u = new Color(.031f, .039f, .063f, 0f); z.colors = new[] { d, u, u, d }; sil.Add(z); c.DrawMesh(z, Matrix4x4.identity, Canvas.GetDefaultCanvasMaterial(), 0, 0);
            Satir(c, sil, ad ?? "", Tip.C7, 20f * k, 18f * k, 26f * k, Color.white, false); Satir(c, sil, alt ?? "", Tip.C6, 12f * k, 18f * k, 11f * k, new Color(1f, .851f, .541f), false); Satir(c, sil, "SON CEPHE", Tip.C7, 16f * k, w - 18f * k, 14f * k, new Color(1f, 1f, 1f, .9f), true);
            Graphics.ExecuteCommandBuffer(c); c.Release(); foreach (var o in sil) Object.Destroy(o);
        }
        static void Satir(CommandBuffer c, List<Object> sil, string s, Tip tip, float boy, float x, float y, Color renk, bool sagda)
        {
            var f = YaziGrafik.Yazi(tip); int n = Mathf.Clamp(Mathf.RoundToInt(boy), 8, 160); f.RequestCharactersInTexture(s, n, FontStyle.Normal); if (sagda) x -= YaziOlcu.En(s, tip, boy); var V = new List<Vector3>(); var U = new List<Vector2>(); var R = new List<Color>(); var I = new List<int>(); float o = boy / n;
            for (int g = 0; g < 2; g++)
            {
                float k = g == 0 ? boy * .05f : 0f, a = x + k; var r = g == 0 ? new Color(0f, 0f, 0f, .75f) : renk; foreach (char h in s) { if (f.GetCharacterInfo(h, out var q, n, FontStyle.Normal) && q.maxX > q.minX) { int j = V.Count; V.Add(new Vector3(a + q.minX * o, y - k + q.minY * o)); V.Add(new Vector3(a + q.minX * o, y - k + q.maxY * o)); V.Add(new Vector3(a + q.maxX * o, y - k + q.maxY * o)); V.Add(new Vector3(a + q.maxX * o, y - k + q.minY * o)); U.Add(q.uvBottomLeft); U.Add(q.uvTopLeft); U.Add(q.uvTopRight); U.Add(q.uvBottomRight); for (int t = 0; t < 4; t++) R.Add(r); I.Add(j); I.Add(j + 1); I.Add(j + 2); I.Add(j); I.Add(j + 2); I.Add(j + 3); } a += YaziOlcu.Harf(h, tip) * boy; }
            }
            if (V.Count == 0) return; var M = new Mesh { hideFlags = HideFlags.DontSave }; M.SetVertices(V); M.SetUVs(0, U); M.SetColors(R); M.SetTriangles(I, 0); sil.Add(M); c.DrawMesh(M, Matrix4x4.identity, f.material, 0, 0);
        }
    }
}
