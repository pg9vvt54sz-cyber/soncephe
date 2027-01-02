using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Bir düğümün Unity'deki karşılığı. İmza hangi bileşenlerin takılı olduğunu söyler; aynı imzalı görsel başka düğüme verilebilir.</summary>
    sealed class Gorunum : IGorsel
    {
        const int KUTU = 1, YAZI = 2, RESIM = 4, SIMGE = 8, KAYDIR = 16, KIRP = 32, GIRIS = 64, SAHNE = 128, CANVAS = 256, DOKUN = 512, CEK = 1024, GRUP = 2048, YAZI2 = 4096, YATAY = 8192, CIZIM = 16384;
        public readonly int imza; public readonly RectTransform rt; public readonly List<Gorunum> cocuk = new List<Gorunum>(); public Dugum d;
        readonly ArayuzCizici ciz; readonly KutuGrafik kutu; readonly YaziGrafik yazi, yazi2; readonly ResimGrafik resim, simge, sahne; readonly CizimGrafik cizim; readonly DokunusAlani dokun; readonly CekmeAlani cek; readonly ScrollRect kaydir; readonly RectTransform icerik; readonly InputField giris; readonly CanvasGroup grup;
        readonly int yuva; Ekran ekran; float taban, saydam, baslama, sonSayac; int kutuOz, yaziOz, resimOz, simgeOz; string sahneAdi; bool kaymaYaz, girisYaz; static readonly List<Gorunum> s_Eski = new List<Gorunum>();
        static Material s_Gri, s_Parlak;

        public static int Imza(Dugum d)
        {
            int m = 0; bool dok = d.Dokunulur;
            if (dok || d.kaydir != 0 || d.zemin != null || d.golge != null || d.kU > 0 || d.kR > 0 || d.kA > 0 || d.kS > 0) m |= KUTU;
            if (d.yazi != null) { m |= YAZI; if (d.satirlar != null) for (int i = 1; i < d.satirlar.Count; i++) if (d.satirlar[i].tip != d.satirlar[0].tip) { m |= YAZI2; break; } }
            if (d.cizim != null) m |= CIZIM; if (d.resim != null) m |= RESIM; if (d.simge != null) m |= SIMGE; if (d.kaydir != 0) m |= KAYDIR | (d.kaydir == 2 ? YATAY : 0); else if (d.kirp) m |= KIRP;
            if (d.giris != null) m |= GIRIS | KUTU; if (d.sahne != null) m |= SAHNE; if (d.ayriCanvas) m |= CANVAS; if (d.tikla != null || d.basili != null || d.birakildi != null || d.uzunBas != null) m |= DOKUN; if (d.cek != null) m |= CEK;
            if (d.canli != Canli.Yok && d.canli != Canli.Don || !float.IsNaN(d.solma)) m |= GRUP; return m;
        }

        public Gorunum(ArayuzCizici c, int m)
        {
            ciz = c; imza = m; var g = new GameObject("d", typeof(RectTransform)); rt = (RectTransform)g.transform; rt.anchorMin = rt.anchorMax = new Vector2(0, 1);
            if ((m & CANVAS) != 0) { var cv = g.AddComponent<Canvas>(); cv.vertexColorAlwaysGammaSpace = true; if ((m & (DOKUN | CEK | GIRIS | KAYDIR)) != 0) g.AddComponent<GraphicRaycaster>(); }
            if ((m & GRUP) != 0) grup = g.AddComponent<CanvasGroup>();
            if ((m & KUTU) != 0) { kutu = g.AddComponent<KutuGrafik>(); kutu.raycastTarget = (m & (DOKUN | CEK | KAYDIR | GIRIS)) != 0; }
            if ((m & RESIM) != 0) resim = Ek<ResimGrafik>("resim"); if ((m & SAHNE) != 0) sahne = Ek<ResimGrafik>("sahne"); if ((m & SIMGE) != 0) simge = Ek<ResimGrafik>("simge");
            if ((m & CIZIM) != 0) cizim = Ek<CizimGrafik>("cizim");
            if ((m & YAZI) != 0) yazi = Ek<YaziGrafik>("yazi"); if ((m & YAZI2) != 0) yazi2 = Ek<YaziGrafik>("yazi2");
            if ((m & DOKUN) != 0) { dokun = g.AddComponent<DokunusAlani>(); dokun.ciz = c; } if ((m & CEK) != 0) cek = g.AddComponent<CekmeAlani>();
            if ((m & GIRIS) != 0) giris = GirisKur(g);
            icerik = rt;
            if ((m & (KAYDIR | KIRP)) != 0)
            {
                g.AddComponent<RectMask2D>();
                if ((m & KAYDIR) != 0)
                {
                    var i = new GameObject("icerik", typeof(RectTransform)); icerik = (RectTransform)i.transform; icerik.SetParent(rt, false); icerik.anchorMin = icerik.anchorMax = icerik.pivot = new Vector2(0, 1);
                    kaydir = g.AddComponent<ScrollRect>(); kaydir.content = icerik; kaydir.viewport = rt; kaydir.horizontal = (m & YATAY) != 0; kaydir.vertical = !kaydir.horizontal; kaydir.movementType = ScrollRect.MovementType.Elastic; kaydir.elasticity = .08f; kaydir.decelerationRate = .12f; kaydir.scrollSensitivity = 30; kaydir.onValueChanged.AddListener(Kaydi);
                }
            }
            yuva = icerik == rt ? rt.childCount : 0;
        }
        T Ek<T>(string ad) where T : Graphic
        {
            GameObject g; if (kutu == null && rt.GetComponent<Graphic>() == null) g = rt.gameObject; // düğümde tek görsel varsa ek nesne açılmaz
            else { g = new GameObject(ad, typeof(RectTransform)); var r = (RectTransform)g.transform; r.SetParent(rt, false); r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; }
            var t = g.AddComponent<T>(); t.raycastTarget = false; return t;
        }

        InputField GirisKur(GameObject g)
        {
            var f = g.AddComponent<InputField>(); f.transition = Selectable.Transition.None; f.navigation = new Navigation { mode = Navigation.Mode.None }; f.targetGraphic = kutu;
            Text T(string ad) { var o = new GameObject(ad, typeof(RectTransform)); var r = (RectTransform)o.transform; r.SetParent(rt, false); r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; var t = o.AddComponent<Text>(); t.raycastTarget = false; t.supportRichText = false; t.horizontalOverflow = HorizontalWrapMode.Overflow; return t; }
            var y = T("yer"); var m = T("metin"); f.placeholder = y; f.textComponent = m; f.shouldHideMobileInput = Application.platform == RuntimePlatform.IPhonePlayer; f.caretWidth = 2; f.selectionColor = new Color(.91f, .7f, .23f, .4f);
            f.onValueChanged.AddListener(s => { if (!girisYaz && d != null && d.giris != null) { d.giris.deger = s; if (d.giris.degisti != null) d.giris.degisti(s); } });
            int gonderildi = -9; // klavyenin 'gönder'i InputField'da onSubmit'i, hemen ardından onEndEdit'i çağırır: yazı bir kez yollanır
            f.onSubmit.AddListener(s => { gonderildi = Time.frameCount; if (d != null && d.giris != null && d.giris.gonder != null) d.giris.gonder(s); });
            f.onEndEdit.AddListener(s =>
            {
                if (d == null || d.giris == null) return; if (d.giris.odak != null) d.giris.odak(false);
#if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
                if (Time.frameCount - gonderildi > 2 && d.giris.gonder != null && f.touchScreenKeyboard != null && f.touchScreenKeyboard.status == TouchScreenKeyboard.Status.Done) d.giris.gonder(s);
#endif
            });
            return f;
        }
        void GirisYaz()
        {
            var a = d.giris; girisYaz = true; giris.interactable = d.etkin; giris.characterLimit = a.enCok; giris.lineType = a.tur == GirisTuru.CokSatir ? InputField.LineType.MultiLineNewline : InputField.LineType.SingleLine;
            giris.contentType = a.tur == GirisTuru.Sifre ? InputField.ContentType.Password : a.tur == GirisTuru.Sayi ? InputField.ContentType.IntegerNumber : InputField.ContentType.Standard; if (a.tur == GirisTuru.CokSatir) giris.lineType = InputField.LineType.MultiLineNewline;
            var m = giris.textComponent; var y = (Text)giris.placeholder; m.font = y.font = YaziGrafik.Yazi(a.tip); m.fontSize = y.fontSize = Mathf.RoundToInt(a.boy); Color32 c = RenkUyum.Cevir(a.renk), yc = RenkUyum.Cevir(a.yerRenk); m.color = c; y.color = yc; giris.customCaretColor = true; giris.caretColor = c;
            m.alignment = y.alignment = a.tur == GirisTuru.CokSatir ? TextAnchor.UpperLeft : a.hiza == 1 ? TextAnchor.MiddleCenter : TextAnchor.MiddleLeft; m.horizontalOverflow = y.horizontalOverflow = a.tur == GirisTuru.CokSatir ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
            foreach (var t in new[] { m, y }) { t.rectTransform.offsetMin = new Vector2(d.icS + d.kS, d.icA + d.kA); t.rectTransform.offsetMax = new Vector2(-d.icR - d.kR, -d.icU - d.kU); }
            if (y.text != (a.yer ?? "")) y.text = a.yer ?? ""; if (giris.text != a.deger) giris.text = a.deger; girisYaz = false;
        }

        // Havuzdaki parça bir ekranda kök, ötekinde çocuk olabilir; ayrı Canvas taşıyan parçanın yerini de Unity değiştirebilir. Bu yüzden dayanak her yerleşimde denetlenir.
        static readonly Vector2 s_Sol = new Vector2(0, 1), s_Orta = new Vector2(.5f, .5f);
        /// <summary>Ekranın kökü: ortaya dayanır, yeri düğümden değil klavye kaymasından gelir.</summary>
        internal bool kok; float kay; internal float Kay => kay;
        internal void KayKoy(float k) { kay = k; if (d != null) Yer(); }

        public void Uygula(ArayuzCizici c, Ekran e, Dugum n, float sd)
        {
            bool yeni = d == null; var eski = d; if (eski != null && eski != n && eski.gor == this) eski.gor = null; d = n; n.gor = this; taban = sd; ekran = e; sd *= n.saydam; bool sdDegisti = sd != saydam; saydam = sd; Yer();
            Gorsel(c, n, sd, yeni, eski);
            if (dokun != null) dokun.d = n; if (cek != null) cek.d = n; if (giris != null) GirisYaz();
            if (n.canliYazi != null) { sonSayac = Time.unscaledTime; c.SayacEkle(this); }
            if (yeni && n.canli != Canli.Yok) { baslama = Time.unscaledTime + n.canliGecik; if (Canlandir(Time.unscaledTime)) c.CanliEkle(this); }
            if (kaydir != null) { icerik.sizeDelta = new Vector2(Mathf.Max(n.w, n.icerikEn), Mathf.Max(n.h, n.icerikBoy)); var p = n.kaydir == 2 ? new Vector2(-n.kayma, 0) : new Vector2(0, n.kayma); if ((icerik.anchoredPosition - p).sqrMagnitude > .25f) { kaymaYaz = true; icerik.anchoredPosition = p; kaymaYaz = false; } }
            Cocuklar(sd);
        }
        void Gorsel(ArayuzCizici c, Dugum n, float sd, bool yeni, Dugum eski)
        {
            if (kutu != null) { int o = KutuOz(n, sd); if (yeni || o != kutuOz || n.cokgen != null) { kutuOz = o; kutu.Yaz(n, sd); } else kutu.Degis(n); }
            if (yazi != null) { int o = YaziOz(n, sd); if (yeni || o != yaziOz) { yaziOz = o; var L = n.satirlar; var t = L != null && L.Count > 0 ? L[0].tip : n.tip; yazi.Yaz(n, sd, t); if (yazi2 != null) foreach (var s in L) if (s.tip != t) { yazi2.Yaz(n, sd, s.tip); break; } } else { yazi.Degis(n); if (yazi2 != null) yazi2.Degis(n); } }
            if (resim != null) { int o = ResimOz(n, sd); if (yeni || o != resimOz) { resimOz = o; resim.Yaz(n, sd, n.kesit, n.sigdir); resim.material = n.gri ? Gri() : n.parlak ? Parlak() : null; } else resim.Degis(n); if (resim.adres != n.resim) c.Dokular.Iste(resim, n.resim); }
            if (simge != null) { int o = ResimOz(n, sd) * 31 + n.simge.GetHashCode(); if (yeni || o != simgeOz) { simgeOz = o; if (Simgeler.Al(n.simge, out var q)) { simge.Yaz(n, sd, new[] { (float)q.x / Simgeler.En(q.atlas), (float)q.y / Simgeler.Boy(q.atlas), (float)q.w / Simgeler.En(q.atlas), (float)q.h / Simgeler.Boy(q.atlas) }, Sigdir.Icer); simge.Doku(c.Dokular.Atlas(q.atlas), Simgeler.En(q.atlas), Simgeler.Boy(q.atlas)); } else Debug.LogError("[SonCephe] simge yok: " + n.simge); } else simge.Degis(n); }
            if (sahne != null) { sahne.Yaz(n, sd, null, Sigdir.Kapla); if (sahneAdi != n.sahne || sahne.mainTexture == null || eski == null || eski.w != n.w || eski.h != n.h) SahneIste(); }
            if (cizim != null) { if (cizim.adres != n.cizimResim) c.Dokular.Iste(cizim, n.cizimResim); if (yeni || eski != n || cizimOz != n.cizimSurumu || cizimSd != sd) { cizimOz = n.cizimSurumu; cizimSd = sd; cizim.Yaz(n, sd); } }
        }
        int cizimOz; float cizimSd;
        // ---- yerinde güncelleme (Dugum.Tazele / Tasi)
        public void Tazele() { if (d == null) return; float sd = taban * d.saydam; saydam = sd; Yer(); Gorsel(ciz, d, sd, false, d); }
        public void Tasi() { if (d != null) Yer(); }

        static Material Parlak() { if (s_Parlak == null) { var g = Resources.Load<Shader>("Arayuz/Parlak"); if (g != null) s_Parlak = new Material(g) { name = "SC_Parlak" }; } return s_Parlak; }
        static Material Gri() { if (s_Gri == null) { var g = Resources.Load<Shader>("Arayuz/Gri"); if (g != null) s_Gri = new Material(g) { name = "SC_Gri" }; } return s_Gri; }
        void SahneIste()
        {
            if (sahneAdi != null && sahneAdi != d.sahne && ciz.Sahne != null) ciz.Sahne.Kapat(sahneAdi); sahneAdi = d.sahne; if (ciz.Sahne == null) return; float k = 1 / KutuGrafik.Piksel(sahne);
            int w = Mathf.Max(8, Mathf.RoundToInt(d.w * k)), h = Mathf.Max(8, Mathf.RoundToInt(d.h * k)); string ad = sahneAdi; sahne.Doku(ciz.Sahne.Ac(ad, w, h, () => { if (d != null && sahneAdi == ad) SahneIste(); }), w, h);
        }

        void Yer()
        {
            if (rt.gameObject.activeSelf == d.sonuk) rt.gameObject.SetActive(!d.sonuk);
            if (grup != null && d.canli == Canli.Yok) { float a = float.IsNaN(d.solma) ? 1 : d.solma; if (grup.alpha != a) grup.alpha = a; }
            var a0 = kok ? s_Orta : s_Sol; if (rt.anchorMin != a0) rt.anchorMin = a0; if (rt.anchorMax != a0) rt.anchorMax = a0; if (rt.pivot != s_Orta) rt.pivot = s_Orta; if (rt.localPosition.z != 0) { var q = rt.localPosition; q.z = 0; rt.localPosition = q; }
            var b = new Vector2(d.w, d.h); if (rt.sizeDelta != b) rt.sizeDelta = b; var p = Konum(); if (rt.anchoredPosition != p) rt.anchoredPosition = p;
            var r = Quaternion.Euler(0, 0, -d.donme); if (d.canli != Canli.Don && rt.localRotation != r) rt.localRotation = r; var s = new Vector3(d.olcek, d.olcek, 1); if (rt.localScale != s) rt.localScale = s;
        }
        Vector2 Konum() => kok ? new Vector2(0, kay) : new Vector2(d.x + d.oteX * .01f * d.w + d.otePx + d.w / 2, -(d.y + d.oteY * .01f * d.h + d.otePy + d.h / 2));

        void Cocuklar(float sd)
        {
            var N = d.cocuk; int n = N.Count; if (n == 0 && cocuk.Count == 0) return;
            int bas = s_Eski.Count; s_Eski.AddRange(cocuk); int bit = s_Eski.Count; cocuk.Clear(); // özyineleme aynı listenin sonunu kullanır
            int sira = yuva, ara = bas;
            for (int i = 0; i < n; i++)
            {
                var k = N[i]; if (k.gizli) continue; int im = Imza(k); Gorunum g = null; bool ayni = true;
                for (int t = 0, j = ara; t < bit - bas; t++, j++) { if (j >= bit) j = bas; var o = s_Eski[j]; if (o == null || o.imza != im || o.d.anahtar != k.anahtar) continue; g = o; s_Eski[j] = null; ara = j + 1; break; }
                if (g == null) { g = ciz.Al(im); g.rt.SetParent(icerik, false); ayni = false; }
                if (!ayni || g.rt.GetSiblingIndex() != sira) g.rt.SetSiblingIndex(sira); sira++;
                cocuk.Add(g); g.Uygula(ciz, ekran, k, sd);
            }
            for (int j = bas; j < bit; j++) if (s_Eski[j] != null) ciz.Geri(s_Eski[j]);
            s_Eski.RemoveRange(bas, s_Eski.Count - bas);
        }

        void Kaydi(Vector2 _)
        {
            if (kaymaYaz || d == null) return; float k = Mathf.Max(0, d.kaydir == 2 ? -icerik.anchoredPosition.x : icerik.anchoredPosition.y); if (k == d.kayma) return;
            d.kayma = k; if (d.ad != null) ekran.kayma[d.ad] = k;
            if (d.dizim == Dizim.Liste && Yerlesim.ListeDoldur(d, false)) Cocuklar(saydam);
            if (d.kaydirildi != null) d.kaydirildi(k);
        }

        /// <summary>Canlandırmayı bir kare ilerletir; false: bitti.</summary>
        public bool Canlandir(float t)
        {
            if (d == null || d.canli == Canli.Yok) return false; float s = d.canliSure > 0 ? d.canliSure : .3f, o = (t - baslama) / s;
            switch (d.canli)
            {
                case Canli.Don: rt.localRotation = Quaternion.Euler(0, 0, -360f * (o - Mathf.Floor(o))); return true;
                case Canli.Nabiz: grup.alpha = .72f + .28f * Mathf.Cos(o * 6.2832f); return true;
                case Canli.Parla: grup.alpha = .5f - .5f * Mathf.Cos(o * 6.2832f); return true;
                case Canli.Yanson: grup.alpha = o - Mathf.Floor(o) < .5f ? 1 : 0; return true;
            }
            o = Mathf.Clamp01(o); float y = 1 - (1 - o) * (1 - o) * (1 - o), u = 1 - y; grup.alpha = Mathf.Clamp01(o * 1.6f); var p = Konum();
            switch (d.canli) { case Canli.AsagidanGel: p.y -= 24 * u; break; case Canli.YukaridanGel: p.y += 14 * u; break; case Canli.SagdanGel: p.x += 40 * u; break; case Canli.SoldanGel: p.x -= 40 * u; break; case Canli.Buyu: float k = d.olcek * (.86f + .14f * y); rt.localScale = new Vector3(k, k, 1); break; }
            rt.anchoredPosition = p; return o < 1;
        }
        public void Say(float t)
        {
            if (d == null || d.canliYazi == null || t - sonSayac < d.canliAralik) return; sonSayac = t; var s = d.canliYazi(); if (s == d.yazi[0].yazi) return;
            d.yazi[0].yazi = s; Yerlesim.YaziYenile(d); yaziOz = YaziOz(d, saydam); if (d.satirlar.Count > 0) yazi.Yaz(d, saydam, d.satirlar[0].tip);
        }

        public void Bosalt()
        {
            ciz.Cikar(this); if (sahneAdi != null && ciz.Sahne != null) ciz.Sahne.Kapat(sahneAdi); sahneAdi = null; if (sahne != null) sahne.Doku(null, 0, 0); if (resim != null) ciz.Dokular.Birak(resim); if (cizim != null) ciz.Dokular.Birak(cizim); if (d != null && d.gor == this) d.gor = null; if (!rt.gameObject.activeSelf) rt.gameObject.SetActive(true);
            if (giris != null && giris.isFocused) giris.DeactivateInputField(); d = null; ekran = null; if (dokun != null) dokun.d = null; if (cek != null) cek.d = null; if (grup != null) grup.alpha = 1; if (kaydir != null) kaydir.velocity = Vector2.zero;
            kok = false; kay = 0; rt.anchorMin = rt.anchorMax = s_Sol; rt.localRotation = Quaternion.identity; rt.localScale = Vector3.one;
        }

        // ---- görünüş özetleri: aynıysa ağ yeniden kurulmaz
        static int R(Renk c) => c.r | c.g << 8 | c.b << 16 | c.a << 24;
        static int K(int h, int v) => unchecked(h * 16777619 ^ v);
        static int K(int h, float v) => K(h, v.GetHashCode());
        static int KutuOz(Dugum d, float s)
        {
            int h = K(K(K(17, d.w), d.h), s); h = K(h, d.zeminYazi != null ? d.zeminYazi.GetHashCode() : 0); h = K(h, d.golgeYazi != null ? d.golgeYazi.GetHashCode() : 0); h = K(K(K(K(h, d.k1), d.k2), d.k3), d.k4); h = K(K(K(K(K(h, d.kU), d.kR), d.kA), d.kS), d.egik); return K(K(K(K(h, R(d.kenarRenkU)), R(d.kenarRenkR)), R(d.kenarRenkA)), R(d.kenarRenkS));
        }
        static int YaziOz(Dugum d, float s)
        {
            int h = K(K(K(K(19, d.w), d.h), s), R(d.renk)); h = K(h, d.italik ? 1 : 0); h = K(h, d.yaziGecis ? R(d.renkAlt) : 0); h = K(h, d.harfAra); if (d.yaziGolge != null) h = K(h, System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(d.yaziGolge));
            var L = d.satirlar; if (L != null) for (int i = 0; i < L.Count; i++) { var p = L[i]; h = K(K(K(K(K(h, p.yazi.GetHashCode()), p.x), p.taban), p.boy), (int)p.tip); if (p.renkli) h = K(h, R(p.renk)); }
            return h;
        }
        static int ResimOz(Dugum d, float s)
        {
            int h = K(K(K(K(23, d.w), d.h), s), R(d.boya)); h = K(K(K(h, d.resimX), d.resimY), (int)d.sigdir); h = K(K(K(K(K(h, d.k1), d.k2), d.k3), d.k4), d.egik); h = K(h, (d.ayna ? 1 : 0) + (d.gri ? 2 : 0) + (d.parlak ? 4 : 0)); if (d.kesit != null) foreach (var v in d.kesit) h = K(h, v); return K(K(K(K(h, d.icU), d.icR), d.icA), d.icS);
        }
    }
}
