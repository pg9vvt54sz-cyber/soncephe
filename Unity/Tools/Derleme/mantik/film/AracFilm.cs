// film.py'nin araç filmleri: gerçek AracOturus + KapiBinis, motorsuz. Görünüm yalnız direksiyon ve kapı ölçüsüyle taklit edilir.
using System; using System.Collections.Generic; using UnityEngine; using SonCephe.Map; using SonCephe.Web.Arac; using SonCephe.Web.Hareket;
namespace UnityEngine
{
    public class Mesh : Object { public Bounds bounds; } public class MeshFilter : Component { public Mesh sharedMesh; }
}
namespace SonCephe.Web.Arac
{
    public sealed class AracGorunum
    {
        public struct KapiBoy { public float mx, mz, za, ya, ust; }
        public AracBilgi Bilgi; public Transform Direksiyon, Simit, Gidon, KuleT, NamluMil; public int KapiSayi; public KapiBoy[] kapi = new KapiBoy[4]; public KapiBoy KapiOlcu(int i) => kapi[i];
    }
}
namespace SonCephe.Web.Surus
{
    public sealed class AracNesne { public readonly AracDurum d = new AracDurum(); public AracGorunum gor; public float kapak, cik, kapakT; public readonly float[] aci = new float[4]; internal void KapiAc(int i, float a) { if (i >= 0) aci[i] = a; } }
    /// <summary>Film: [an, 'bin', koltuk] ve [an, 'in'].</summary>
    public sealed class AracFilm
    {
        public readonly AracNesne v = new AracNesne(); public readonly AracOturus o; int _s; public bool Icinde { get; private set; }
        public AracFilm(Dictionary<string, object> b, HareketAnimator a, string veri)
        {
            AracVeri.Kur(System.IO.File.ReadAllText(veri + "/araclar.json")); SurusVeri.Kur(System.IO.File.ReadAllText(veri + "/surus.json")); string id = WebTablo.S(b, "id"); v.d.Kur(id, id); var g = v.gor = new AracGorunum { Bilgi = v.d.bil }; float k = (float)v.d.olcu.olcek;
            var p = WebTablo.Sayilar(b["dy"]); var q = WebTablo.Sayilar(b["dq"]); if (p.Length == 3) g.Direksiyon = new Transform { localPosition = new Vector3(-p[0] * k, p[1] * k, p[2] * k), localRotation = new Quaternion(q[0], -q[1], -q[2], q[3]), olcek = k };
            foreach (var x in SCJson.L(SCJson.Get(b, "kapi"))) { var n = WebTablo.Sayilar(x); g.kapi[g.KapiSayi++] = new AracGorunum.KapiBoy { mx = n[0], mz = n[1], za = n[2], ya = n[3], ust = n[4] }; } o = new AracOturus(a); o.karakter = WebTablo.S(b, "kar");
        }
        public void Bin(int s) { _s = s; Icinde = true; }
        public Vector3 In() { Icinde = false; var K = v.d.bil.koltuk[_s]; float x = -K.yer.x, k = (float)v.d.olcu.olcek; float g = (float)o.InisGeri(v, _s); o.InisBasla(); o.Birak(); return new Vector3((x >= 0 ? 1 : -1) * ((float)v.d.olcu.hx + .65f), 0, K.yer.z * k - g); }
        public void Kok(float dt) { if (Icinde) o.Kok(v, _s, HM.PI, 0, false, true, false, dt); }
        public void Kemik(float dt) { if (Icinde) o.Kemik(true); else o.InisKare(dt); }
        public bool Silah => o.SilahGorunur;
    }
}
