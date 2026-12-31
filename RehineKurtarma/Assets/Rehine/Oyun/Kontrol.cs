using System.Collections.Generic;
using UnityEngine;

namespace Rehine
{
    /// <summary>Ekrandaki bir düğme. Yeri ekran ölçüsüyle değil, düzen ölçüsüyle (1792x828) tutulur.</summary>
    public sealed class Dugme
    {
        public string ad; public RectTransform rt; public UnityEngine.UI.Image zemin, ikon; public UnityEngine.UI.Text yazi; public bool bakar, tasinir = true; public System.Action bas, birak; public bool basili; public Vector2 ilkYer; public float ilkBoy = 1; public CanvasGroup grup; public bool Acik => rt.gameObject.activeInHierarchy; public float vurgu;
    }

    /// <summary>Çok parmaklı dokunma: sol tarafta yürüme kolu, sağda bakış, üstlerinde düğmeler. Düzenleme sırasında düğmeleri taşır.</summary>
    public sealed class Kontrol : MonoBehaviour
    {
        public static Kontrol b; public readonly List<Dugme> dugme = new List<Dugme>(); struct Parmak { public int no; public Dugme d; public int is_; public Vector2 bas, son; } readonly List<Parmak> parmak = new List<Parmak>();   // is_: 0 düğme, 1 yürüme, 2 bakış, 3 serbest bakış
        public float yaw, pitch, serbestYaw, serbestPitch, bakmaCarpan = 1; public Vector2 kol; public bool ates, nisan, serbest, tekAtis, kosKilit, etkiles; public Durus durus; public int yana; public SilahNo silah; public BombaTur bomba; public Tus anlik; public int bombaTut = -1; public bool kapali, duzenle; public Dugme secili; public RectTransform kolZemin, kolTopuz; Vector2 kolYer; float iki;

        void Awake() { b = this; Input.multiTouchEnabled = true; }
        public void Sifirla() { parmak.Clear(); kol = Vector2.zero; ates = nisan = serbest = kosKilit = etkiles = false; durus = Durus.Ayakta; yana = 0; anlik = 0; bombaTut = -1; pitch = 0; silah = SilahNo.Tufek; foreach (var d in dugme) d.basili = false; KolCiz(); }

        public Girdi Al()
        {
            var g = new Girdi { yaw = yaw, pitch = pitch, silah = silah, bomba = bomba }; if (!kapali) { g.ix = (sbyte)Mathf.RoundToInt(kol.x * 127); g.iz = (sbyte)Mathf.RoundToInt((kosKilit && kol == Vector2.zero ? 1 : kol.y) * 127); Tus t = anlik; if (durus == Durus.Egik) t |= Tus.Egil; else if (durus == Durus.Yatik) t |= Tus.Yat; if (yana < 0) t |= Tus.SolaEgil; if (yana > 0) t |= Tus.SagaEgil; if (ates) t |= Tus.Ates; if (nisan) t |= Tus.Nisan; if (tekAtis) t |= Tus.TekAtis; if (etkiles) t |= Tus.Etkiles; if (kosKilit || kol.y > .92f) t |= Tus.Kos; g.tus = t; } anlik = 0; return g;
        }
        public void DurusDegis(Durus d) { durus = durus == d ? Durus.Ayakta : d; if (durus != Durus.Ayakta) kosKilit = false; }

        void Update()
        {
            if (duzenle) { Duzenle(); return; } if (kapali) { if (parmak.Count > 0 || ates) { for (int i = parmak.Count - 1; i >= 0; i--) Birak(parmak[i]); parmak.Clear(); kol = Vector2.zero; ates = false; etkiles = false; bombaTut = -1; KolCiz(); } return; }
            for (int i = 0; i < Input.touchCount; i++)
            {
                var t = Input.GetTouch(i); if (t.phase == TouchPhase.Began) { Basla(t.fingerId, t.position); continue; } int n = parmak.FindIndex(x => x.no == t.fingerId); if (n < 0) continue; var p = parmak[n]; var f = t.position - p.son; p.son = t.position; parmak[n] = p;
                if (p.is_ == 1) Yuru(p); else if (p.is_ == 2 || (p.is_ == 0 && p.d.bakar)) Bak(f, false); else if (p.is_ == 3) Bak(f, true); if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) { Birak(p); parmak.RemoveAt(n); }
            }
            // uygulama değişince kaybolan parmaklar
            for (int i = parmak.Count - 1; i >= 0; i--) { bool v = false; for (int k = 0; k < Input.touchCount; k++) if (Input.GetTouch(k).fingerId == parmak[i].no) v = true; if (!v) { Birak(parmak[i]); parmak.RemoveAt(i); } } if (Input.touchCount == 0 && ates) ates = false;
#if UNITY_EDITOR
            Klavye();
#endif
        }
        Dugme Bul(Vector2 k) { Dugme en = null; float eu = 1e9f; for (int i = 0; i < dugme.Count; i++) { var d = dugme[i]; if (!d.Acik) continue; RectTransformUtility.ScreenPointToLocalPointInRectangle(d.rt, k, null, out var l); var r = d.rt.rect; float pay = duzenle ? 2 : 8; if (l.x < r.xMin - pay || l.x > r.xMax + pay || l.y < r.yMin - pay || l.y > r.yMax + pay) continue; float u = (l - r.center).sqrMagnitude / (r.width * r.height); if (u < eu) { eu = u; en = d; } } return en; }
        void Basla(int no, Vector2 k)
        {
            var d = Bul(k); var p = new Parmak { no = no, d = d, bas = k, son = k }; if (d != null) { d.basili = true; p.is_ = d.ad == "goz" ? 3 : 0; d.bas?.Invoke(); }
            else if (k.x < Screen.width * .42f && k.y < Screen.height * .78f) { p.is_ = 1; foreach (var x in parmak) if (x.is_ == 1) return; kolYer = k; if (Time.unscaledTime - iki < .28f && kol == Vector2.zero) kosKilit = !kosKilit; iki = Time.unscaledTime; } else p.is_ = 2; parmak.Add(p); if (p.is_ == 1) Yuru(p);
        }
        void Yuru(Parmak p)
        {
            float r = Screen.height * .125f; var f = p.son - kolYer; if (f.magnitude > r * 1.5f) kolYer = p.son - f.normalized * r * 1.5f; f = p.son - kolYer; float l = f.magnitude / r; kol = l < .12f ? Vector2.zero : f.normalized * Mathf.Clamp01((l - .08f) / .92f); if (kosKilit && kol.y < .2f && kol.magnitude > .3f) kosKilit = false; KolCiz();
        }
        void Birak(Parmak p) { if (p.is_ == 1) { kol = Vector2.zero; KolCiz(); } if (p.d != null) { p.d.basili = false; p.d.birak?.Invoke(); } }
        void Bak(Vector2 f, bool ser)
        {
            float k = 150f / Screen.height * (nisan ? Ayar.NisanHassas : Ayar.Hassas) * bakmaCarpan; float hiz = f.magnitude / Screen.height / Mathf.Max(.005f, Time.unscaledDeltaTime); k *= Mathf.Lerp(.85f, 1.35f, Mathf.Clamp01(hiz / 3)); if (ser) { serbestYaw = Mathf.Clamp(serbestYaw + f.x * k * 1.3f, -175, 175); serbestPitch = Mathf.Clamp(serbestPitch + f.y * k, -60, 60); } else { yaw = Mathf.Repeat(yaw + f.x * k, 360); pitch = Mathf.Clamp(pitch + f.y * k, -80, 80); }
        }
        void KolCiz() { if (kolZemin == null) return; float r = kolZemin.rect.width * .5f; kolTopuz.anchoredPosition = kol * r * .72f; }

        // ------------------------------------------------------------ düzen
        void Duzenle()
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                var t = Input.GetTouch(i); if (t.phase == TouchPhase.Began && i == 0) { if (UnityEngine.EventSystems.EventSystem.current != null && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(t.fingerId)) continue; secili = Bul(t.position); if (secili != null && !secili.tasinir) secili = null; }
                else if (secili != null && i == 0 && t.phase == TouchPhase.Moved) { float s = 1 / secili.rt.lossyScale.x * secili.rt.localScale.x; secili.rt.anchoredPosition += t.deltaPosition * s; } else if (secili != null && i == 1) { var a = Input.GetTouch(0); var u = t.position - a.position; var v = (t.position - t.deltaPosition) - (a.position - a.deltaPosition); if (v.magnitude > 10) Boy(secili, u.magnitude / v.magnitude); }
            }
        }
        public void Boy(Dugme d, float k) { float s = Mathf.Clamp(d.rt.localScale.x * k, .6f, 1.8f); d.rt.localScale = new Vector3(s, s, 1); }
        public void Yukle() { foreach (var satir in Ayar.Yerlesim.Split(';')) { var p = satir.Split(','); if (p.Length != 4) continue; var d = dugme.Find(x => x.ad == p[0]); var c = System.Globalization.CultureInfo.InvariantCulture; if (d == null || !float.TryParse(p[1], System.Globalization.NumberStyles.Float, c, out float x1) || !float.TryParse(p[2], System.Globalization.NumberStyles.Float, c, out float y1) || !float.TryParse(p[3], System.Globalization.NumberStyles.Float, c, out float s1)) continue; d.rt.anchoredPosition = new Vector2(x1, y1); d.rt.localScale = new Vector3(s1, s1, 1); } }
        public void Kaydet() { var s = new System.Text.StringBuilder(); var c = System.Globalization.CultureInfo.InvariantCulture; foreach (var d in dugme) if (d.tasinir) s.Append(d.ad).Append(',').Append(d.rt.anchoredPosition.x.ToString("0.0", c)).Append(',').Append(d.rt.anchoredPosition.y.ToString("0.0", c)).Append(',').Append(d.rt.localScale.x.ToString("0.00", c)).Append(';'); Ayar.Yerlesim = s.ToString(); Ayar.Kaydet(); }
        public void VarsayilanYer() { foreach (var d in dugme) { d.rt.anchoredPosition = d.ilkYer; d.rt.localScale = Vector3.one; } Ayar.Yerlesim = ""; }

#if UNITY_EDITOR
        void Klavye() { kol = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")); if (Input.GetMouseButton(1)) { yaw += Input.GetAxis("Mouse X") * 3; pitch = Mathf.Clamp(pitch + Input.GetAxis("Mouse Y") * 3, -80, 80); } ates = Input.GetMouseButton(0) && Input.GetMouseButton(1); if (Input.GetKeyDown(KeyCode.Space)) anlik |= Tus.Zipla; if (Input.GetKeyDown(KeyCode.C)) DurusDegis(Durus.Egik); if (Input.GetKeyDown(KeyCode.R)) anlik |= Tus.Sarjor; etkiles = Input.GetKey(KeyCode.F); }
#endif
    }
}
