using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Web'den gelen her sistemin Editor kurulumu (prefab, Animator, sahne, veri varlığı). static void X(StringBuilder gunluk) biçimindeki işlevi işaretler;
    /// SCSetup.RunAll hepsini sırayla çağırır. Yeni sistem eklerken SCSetup'a dokunmak gerekmez.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class WebKurulumAttribute : Attribute
    {
        public readonly int Sira; public readonly string Ad;
        public WebKurulumAttribute(int sira, string ad) { Sira = sira; Ad = ad; }
    }

    /// <summary>Paket öncesi denetim: static void X(List&lt;string&gt; sorunlar). "dosya → nesne: neden" biçiminde yazılan her sorun derlemeyi durdurur (SCDenetim).</summary>
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class WebDenetimAttribute : Attribute { }

    public static class SCWebKurulum
    {
        public static void Hepsi(StringBuilder gunluk)
        {
            var L = TypeCache.GetMethodsWithAttribute<WebKurulumAttribute>().Select(m => (m, a: m.GetCustomAttribute<WebKurulumAttribute>())).OrderBy(x => x.a.Sira).ThenBy(x => x.a.Ad, StringComparer.Ordinal);
            foreach (var (m, a) in L)
            {
                var t = System.Diagnostics.Stopwatch.StartNew();
                try { m.Invoke(null, new object[] { gunluk }); }
                catch (TargetInvocationException e) { throw new Exception("Web kurulumu durdu: " + a.Ad + " (" + m.DeclaringType?.Name + "." + m.Name + "): " + e.InnerException?.Message, e.InnerException); }
                gunluk.AppendLine($"Web kurulumu: {a.Ad}, {t.Elapsed.TotalSeconds:0.0} sn");
            }
            AssetDatabase.SaveAssets();
        }

        public static void Denetle(List<string> sorunlar)
        {
            foreach (var m in TypeCache.GetMethodsWithAttribute<WebDenetimAttribute>().OrderBy(x => x.DeclaringType?.FullName + x.Name, StringComparer.Ordinal))
                try { m.Invoke(null, new object[] { sorunlar }); }
                catch (TargetInvocationException e) { sorunlar.Add(m.DeclaringType?.Name + "." + m.Name + ": denetim çalışmadı: " + e.InnerException); }
                finally { UnityEditor.EditorUtility.UnloadUnusedAssetsImmediate(); }   // denetimler bütün modelleri açar: bellek birikmesin
        }
    }
}
