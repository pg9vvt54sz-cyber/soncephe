using System.Collections.Generic;
using UnityEngine;

namespace Rehine
{
    /// <summary>Namlu alevi, mermi izi, patlama, sis, alev, kan ve mermi delikleri. Hepsi havuzdandır.</summary>
    public sealed class Efekt : MonoBehaviour
    {
        public static Efekt b; ParticleSystem duman, sis, alev, kivil, toz, kan, parla; struct Iz { public LineRenderer l; public Vector3 a, c; public float t, sure; } readonly Iz[] iz = new Iz[28]; int izNo; readonly Transform[] delik = new Transform[48]; int delikNo; struct Kaynak { public Vector3 p; public int tur; public float bitis, sonra; } readonly List<Kaynak> kaynak = new List<Kaynak>(); struct Atilan { public BombaDurum d; public Transform t; } readonly List<Atilan> atilan = new List<Atilan>(); float yanSonra; static Mesh kare;

        ParticleSystem Kur(string ad, Material m, int en, float yercek, bool buyur, Gradient g, ParticleSystemRenderMode mod = ParticleSystemRenderMode.Billboard)
        {
            var o = new GameObject(ad); o.transform.SetParent(transform, false); var p = o.AddComponent<ParticleSystem>(); p.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); var a = p.main; a.playOnAwake = false; a.loop = false; a.simulationSpace = ParticleSystemSimulationSpace.World; a.maxParticles = en; a.gravityModifier = yercek; a.startSpeed = 0; var em = p.emission; em.enabled = false; var sh = p.shape; sh.enabled = false;
            var c = p.colorOverLifetime; c.enabled = true; c.color = g; if (buyur) { var s = p.sizeOverLifetime; s.enabled = true; s.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, .45f), new Keyframe(.25f, .8f), new Keyframe(1, 1.35f))); var r = p.rotationOverLifetime; r.enabled = true; r.z = new ParticleSystem.MinMaxCurve(-.35f, .35f); var y = p.limitVelocityOverLifetime; y.enabled = true; y.dampen = .12f; y.limit = .6f; }
            var re = o.GetComponent<ParticleSystemRenderer>(); re.sharedMaterial = m; re.renderMode = mod; if (mod == ParticleSystemRenderMode.Stretch) { re.lengthScale = 2; re.velocityScale = .05f; } re.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; re.maxParticleSize = 3; p.Play(); return p;
        }
        static Gradient Gr(float bas, float orta, float o1 = .15f) { var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(bas, 0), new GradientAlphaKey(orta, o1), new GradientAlphaKey(0, 1) }); return g; }
        void Awake()
        {
            b = this; var d = Varlik.ParcaM("duman", false, true); duman = Kur("Duman", d, 260, -.03f, true, Gr(0, .55f)); sis = Kur("Sis", d, 420, -.005f, true, Gr(0, .92f, .12f)); alev = Kur("Alev", Varlik.ParcaM("alev", true, false), 420, -.12f, false, Gr(0, .8f)); kivil = Kur("Kivilcim", Varlik.ParcaM("yumusak", true, false), 260, .9f, false, Gr(1, 1, .5f), ParticleSystemRenderMode.Stretch); toz = Kur("Toz", d, 200, .02f, true, Gr(.6f, .5f)); kan = Kur("Kan", Varlik.ParcaM("kan", false, true), 80, .6f, true, Gr(.9f, .8f)); parla = Kur("Parla", Varlik.ParcaM("namlu", true, false), 60, 0, false, Gr(1, 1, .3f));
            var im = Varlik.ParcaM("", true, false); for (int i = 0; i < iz.Length; i++) { var o = new GameObject("iz"); o.transform.SetParent(transform, false); var l = o.AddComponent<LineRenderer>(); l.sharedMaterial = im; l.positionCount = 2; l.startWidth = .012f; l.endWidth = .028f; l.useWorldSpace = true; l.enabled = false; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; iz[i].l = l; }
            var dm = Varlik.ParcaM("delik", false, true); for (int i = 0; i < delik.Length; i++) { var o = new GameObject("delik"); o.transform.SetParent(transform, false); o.AddComponent<MeshFilter>().sharedMesh = Kare(new Color(.03f, .03f, .03f, .9f)); var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = dm; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; o.transform.localScale = Vector3.one * .11f; o.SetActive(false); delik[i] = o.transform; }
        }
        public static Mesh Kare(Color c) { if (kare != null) return kare; kare = new Mesh { name = "kare" }; kare.vertices = new[] { new Vector3(-.5f, -.5f), new Vector3(.5f, -.5f), new Vector3(.5f, .5f), new Vector3(-.5f, .5f) }; kare.uv = new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up }; kare.colors = new[] { c, c, c, c }; kare.triangles = new[] { 0, 2, 1, 0, 3, 2 }; return kare; }
        static void At(ParticleSystem s, Vector3 p, Vector3 v, float boy, float omur, Color c) { var e = new ParticleSystem.EmitParams { position = p, velocity = v, startSize = boy, startLifetime = omur, startColor = c, rotation = Random.Range(0, 360f) }; s.Emit(e, 1); }

        public void Ates(Vector3 namlu, Vector3 yon, Vector3 son, bool benim)
        {
            At(parla, namlu + yon * .06f, Vector3.zero, benim ? Random.Range(.09f, .14f) : Random.Range(.22f, .36f), .045f, new Color(1, .82f, .45f)); Isik.b.Parla(namlu + yon * .2f, 7, new Color(2.4f, 1.6f, .8f), .06f); if (Random.value < .5f) At(duman, namlu + yon * .1f, yon * .8f + Vector3.up * .3f, .16f, .7f, new Color(.6f, .6f, .6f, .28f));
            float l = (son - namlu).magnitude; if (l < 3) return; ref var i = ref iz[izNo = (izNo + 1) % iz.Length]; i.a = namlu; i.c = son; i.t = 0; i.sure = l / 320f; i.l.startColor = new Color(1, .7f, .3f, 0); i.l.endColor = new Color(1, .85f, .5f, benim ? .55f : .9f); i.l.enabled = true;
        }
        public void Carpma(Vector3 p, Vector3 n, bool kanli)
        {
            if (kanli) { for (int i = 0; i < 4; i++) At(kan, p, n * Random.Range(.3f, 1.2f) + Random.insideUnitSphere * .6f, Random.Range(.12f, .26f), .4f, new Color(.32f, .015f, .01f, .95f)); return; }
            for (int i = 0; i < 3; i++) At(toz, p + n * .03f, n * Random.Range(.5f, 1.6f) + Random.insideUnitSphere * .4f, Random.Range(.16f, .4f), Random.Range(.35f, .8f), new Color(.62f, .56f, .48f, .75f)); for (int i = 0; i < 2; i++) At(kivil, p + n * .02f, (n + Random.insideUnitSphere * .8f) * Random.Range(2, 6f), .025f, .22f, new Color(1, .75f, .35f));
            var d = delik[delikNo = (delikNo + 1) % delik.Length]; d.gameObject.SetActive(true); d.SetPositionAndRotation(p + n * .012f, Quaternion.LookRotation(-n) * Quaternion.Euler(0, 0, Random.Range(0, 360))); 
        }
        public void Bomba(BombaDurum d)
        {
            var g = new GameObject("bomba"); g.transform.SetParent(transform, false); string ad = d.tur == BombaTur.El ? "ElBomba" : d.tur == BombaTur.Sis ? "SisBomba" : "Molotof"; g.AddComponent<MeshFilter>().sharedMesh = Varlik.Esya(ad); g.AddComponent<MeshRenderer>().sharedMaterials = Varlik.EsyaMalz(ad); g.transform.position = Varlik.V(d.p); atilan.Add(new Atilan { d = d, t = g.transform });
        }
        public void Patla(Vector3 p, BombaTur tur)
        {
            // yere düşen bombanın gövdesi kalkar
            int en = -1; float ed = 9; for (int i = 0; i < atilan.Count; i++) if (atilan[i].d.tur == tur) { float d = (atilan[i].t.position - p).sqrMagnitude; if (d < ed) { ed = d; en = i; } } if (en >= 0) { if (tur == BombaTur.Sis) Destroy(atilan[en].t.gameObject, Kural.SIS_SURE); else Destroy(atilan[en].t.gameObject); atilan.RemoveAt(en); }
            if (tur == BombaTur.Sis) { kaynak.Add(new Kaynak { p = p, tur = 1, bitis = Time.time + Kural.SIS_SURE - 3 }); SesCal.Cal("SisCik", p, .8f, 40); return; }
            if (tur == BombaTur.Molotof) { kaynak.Add(new Kaynak { p = p, tur = 2, bitis = Time.time + Kural.ALEV_SURE }); SesCal.Cal("CamKir", p, 1, 55); Isik.b.Parla(p + Vector3.up, 14, new Color(3, 1.4f, .5f), .5f); for (int i = 0; i < 22; i++) { var y = Random.insideUnitSphere; y.y = Mathf.Abs(y.y) * .7f; At(alev, p + y * .5f, y * 4.5f, Random.Range(.5f, 1.2f), Random.Range(.4f, .9f), new Color(1, .6f, .22f)); } return; }
            Isik.b.Parla(p + Vector3.up * .8f, 24, new Color(7, 4.2f, 2), .35f); At(parla, p + Vector3.up * .5f, Vector3.zero, 5, .09f, new Color(1, .85f, .6f)); for (int i = 0; i < 16; i++) At(alev, p + Random.insideUnitSphere * .5f, Random.onUnitSphere * Random.Range(2, 7f), Random.Range(1, 2.2f), Random.Range(.15f, .4f), new Color(1, .65f, .3f)); for (int i = 0; i < 26; i++) { var y = Random.onUnitSphere; y.y = Mathf.Abs(y.y); At(kivil, p + Vector3.up * .2f, y * Random.Range(6, 18f), .05f, Random.Range(.4f, 1.1f), new Color(1, .7f, .3f)); } for (int i = 0; i < 18; i++) { var y = Random.onUnitSphere; y.y = Mathf.Abs(y.y) * .8f; At(duman, p + y * .5f, y * Random.Range(1.5f, 5f), Random.Range(1.6f, 3.4f), Random.Range(1.4f, 3.4f), new Color(.24f, .22f, .20f, .85f)); }
            float uz = (Camera.main.transform.position - p).magnitude; SesCal.Cal(uz < 45 ? "Patlama" : "PatlamaUzak", p, 1, 220); Sahne.Sars(Mathf.Clamp01(1 - uz / 30) * 1.1f);
        }
        void Update()
        {
            float dt = Time.deltaTime, z = Time.time; for (int i = 0; i < iz.Length; i++) if (iz[i].l.enabled) { iz[i].t += dt / Mathf.Max(.015f, iz[i].sure); float t = iz[i].t; if (t > 1.25f) { iz[i].l.enabled = false; continue; } float l = (iz[i].c - iz[i].a).magnitude, u = Mathf.Min(1, 7 / Mathf.Max(1, l)); iz[i].l.SetPosition(0, Vector3.Lerp(iz[i].a, iz[i].c, Mathf.Clamp01(t - u))); iz[i].l.SetPosition(1, Vector3.Lerp(iz[i].a, iz[i].c, Mathf.Clamp01(t))); }
            for (int i = atilan.Count - 1; i >= 0; i--) { var a = atilan[i]; bool bit = false; for (float k = dt; k > 0 && !bit; k -= Kural.DT) bit = Rehine.Bomba.Adim(ref a.d, Varlik.harita, Mathf.Min(k, Kural.DT)); a.t.position = Varlik.V(a.d.p); if (!a.d.durdu) a.t.Rotate(420 * dt, 160 * dt, 0); if (a.d.tur == BombaTur.Molotof && !bit) At(alev, a.t.position + a.t.up * .14f, Vector3.up * .3f, .16f, .18f, new Color(1, .6f, .2f)); atilan[i] = a; if (a.d.sure < -1.5f) { Destroy(a.t.gameObject); atilan.RemoveAt(i); } }
            for (int i = kaynak.Count - 1; i >= 0; i--)
            {
                var k = kaynak[i]; if (z > k.bitis) { kaynak.RemoveAt(i); continue; } if (k.tur == 2) { Isik.b.Ekle(k.p + Vector3.up * .6f, 11, new Color(2, .85f, .28f) * (.7f + .3f * Mathf.PerlinNoise(z * 9, i))); SesCal.Sur("molotof", "Ates", k.p, .8f, 28); } if (z < k.sonra) { kaynak[i] = k; continue; }
                if (k.tur == 1) { k.sonra = z + .11f; for (int j = 0; j < 2; j++) { var y = Random.insideUnitSphere; y.y = Mathf.Abs(y.y); At(sis, k.p + Vector3.up * .3f + y * 1.1f, y * Random.Range(1.2f, 3.2f), Random.Range(2.6f, 4.2f), Random.Range(4.5f, 7f), new Color(.80f, .81f, .82f, .9f)); } } else { k.sonra = z + .045f; for (int j = 0; j < 2; j++) { var y = Random.insideUnitCircle * Kural.ALEV_YARI * .9f; At(alev, k.p + new Vector3(y.x, .15f, y.y), Vector3.up * Random.Range(.8f, 1.8f), Random.Range(.5f, 1.15f), Random.Range(.35f, .7f), new Color(1, .58f, .20f, .9f)); } if (Random.value < .25f) At(duman, k.p + Vector3.up * 1.3f, Vector3.up * 1.4f, 1.6f, 2.2f, new Color(.10f, .09f, .08f, .5f)); } kaynak[i] = k;
            }
            if (kaynak.FindIndex(x => x.tur == 2) < 0) SesCal.Sur("molotof", "Ates", Vector3.zero, 0, 28);
            // haritanın süren yangınları
            if (z > yanSonra && Camera.main != null) { yanSonra = z + .07f; var c = Camera.main.transform.position; Vector3 en = Vector3.zero; float ed = 1e9f; var l = Isik.b.YanginYerleri; for (int i = 0; i < l.Count; i++) { float d = (l[i] - c).sqrMagnitude; if (d < ed) { ed = d; en = l[i]; } if (d > 3600) continue; if (Random.value < .75f) At(alev, l[i] + new Vector3(Random.Range(-.5f, .5f), 0, Random.Range(-.5f, .5f)), Vector3.up * Random.Range(.7f, 1.5f), Random.Range(.5f, 1.05f), Random.Range(.4f, .8f), new Color(1, .56f, .2f, .85f)); if (Random.value < .10f) At(duman, l[i] + Vector3.up * 1.1f, new Vector3(.4f, 1.3f, .1f), Random.Range(1.2f, 2.2f), 3.4f, new Color(.08f, .075f, .07f, .5f)); } SesCal.Sur("yangin", "Ates", en, ed < 900 ? .6f : 0, 26); }
        }
        public void Temizle() { foreach (var a in atilan) Destroy(a.t.gameObject); atilan.Clear(); kaynak.Clear(); foreach (var d in delik) d.gameObject.SetActive(false); foreach (var s in new[] { duman, sis, alev, kivil, toz, kan, parla }) s.Clear(); }
    }
}
