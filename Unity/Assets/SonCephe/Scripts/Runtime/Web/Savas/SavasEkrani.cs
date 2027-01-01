using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Performance;
using SonCephe.Web.Performans;
using SonCephe.Web.Silah;
using UnityEngine;
using UnityEngine.UI;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Oyun resmiyle düğmeler arasındaki katmanlar: dürbün görüntüsü (optik.js, keskin81.js), refleks ve yan nişangâh noktası, el dürbünü (eldurbun.js), füze göstergesi ve uyarısı (fuzeatar52.js), düşman işaretleri (dusman.js), duvar engeli, sis ve bulanıklık perdesi.
    /// Tuvalin sırası arayüzün altındadır; hiçbir öğesi dokunuş almaz. Değerleri OyuncuSavas yazar, çizimi Kare yapar.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SavasEkrani : MonoBehaviour
    {
        public const int Sira = -20; const float R = .515f, EN = 2f * 1.62f * R; static readonly string[] BUYUTEN = { "x3", "x4", "x6", "x8" };
        public OptikMotoru optik; public ElDurbunu elDurbunu; public BulaniklikMotoru bulanik; public FuzeKilidi kilit; public FuzeYonetici fuze; public DusmanIsaretleri isaret;
        /// <summary>fuzeGoster: füzeatar elde ve arıyor ya da dürbünde; fuzeSayi: bütün füzeler; duvar: namlunun önü kapalı.</summary>
        public bool fpp, fuzeGoster, fuzeDurbun, fuzeDoluyor, duvar, gizli; public int fuzeSayi; public double an; public Vector3 oyuncu;

        Canvas _tuval; RectTransform _k; CanvasGroup _boruG, _cizgiG; RectTransform _boru, _boruC, _cizgi, _nokta, _yan, _el, _duvar, _fz, _fzD, _fzK, _fzU; RawImage _cam, _catlak; HalkaGrafik _golge, _kara, _perde, _sis; Text _elYazi, _elKat, _fzYazi, _fzUyari; Image _uyariZemin; Graphic[] _kose, _noktaG, _yanG; Image[] _elYan; RawImage _govde, _cz; readonly Texture2D[] _govdeD = new Texture2D[4], _czD = new Texture2D[4]; int _tur = -1, _isaretNo; Texture2D[] _isaretD; RawImage _noktaR;
        readonly List<Isaret> _is = new List<Isaret>(); sealed class Isaret { public GameObject g; public RectTransform t; public Text m; public int metre = -1; public CanvasGroup a; }
        readonly List<string> _adres = new List<string>(); Font _yazi; float _h = -1f, _w, _olcek = 1f, _yan1; int _elM = -9, _elZ = -9, _uy = -1; string _fy; bool _bitti;

        public static async Task<SavasEkrani> Olustur()
        {
            var g = new GameObject("SavasEkrani"); DontDestroyOnLoad(g); var e = g.AddComponent<SavasEkrani>(); var a = new[] { "keskin_cam", "keskin_catlak", "nisan_kirmizi", "nisan_yan", "el_durbunu", "govde_x3", "govde_x4", "govde_x6", "govde_x8", "cizgi_x3", "cizgi_x4", "cizgi_x6", "cizgi_x8", "nisan_ucgen", "nisan_beyaz", "nisan_siyah" }; var d = new Texture2D[a.Length];
            for (int i = 0; i < a.Length; i++) { string y = "Silah/Optik/" + a[i]; d[i] = await Icerik.Al<Texture2D>(y); if (e == null) { if (d[i] != null) Icerik.Birak<Texture2D>(y); return null; } if (d[i] != null) e._adres.Add(y); else Debug.LogError("Dürbün katmanı yok: " + y); }
            e.Kur(d); return e;
        }
        void OnDestroy() { _bitti = true; BulaniklikGecisi.Durbun = Vector4.zero; foreach (var y in _adres) Icerik.Birak<Texture2D>(y); _adres.Clear(); }

        // ------------------------------------------------------------------ kurulum
        static RectTransform Kutu(string ad, Transform e) { var t = new GameObject(ad, typeof(RectTransform)).GetComponent<RectTransform>(); t.SetParent(e, false); t.anchorMin = t.anchorMax = t.pivot = new Vector2(.5f, .5f); return t; }
        static void Boy(RectTransform t, float w, float h) { t.sizeDelta = new Vector2(w, h); }
        static RawImage Resim(string ad, Transform e, Texture2D d) { var t = Kutu(ad, e); var r = t.gameObject.AddComponent<RawImage>(); r.texture = d; r.raycastTarget = false; if (d == null) r.enabled = false; return r; }
        static HalkaGrafik Halka(string ad, Transform e, float[] r, params Color[] c) { var h = Kutu(ad, e).gameObject.AddComponent<HalkaGrafik>(); h.raycastTarget = false; h.Kur(r, c); return h; }
        static Image Dolgu(string ad, Transform e, Color c) { var i = Kutu(ad, e).gameObject.AddComponent<Image>(); i.color = c; i.raycastTarget = false; return i; }
        Text Yazi(string ad, Transform e, Color c) { var t = Kutu(ad, e).gameObject.AddComponent<Text>(); t.font = _yazi; t.color = c; t.alignment = TextAnchor.MiddleCenter; t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.raycastTarget = false; var s = t.gameObject.AddComponent<Outline>(); s.effectColor = new Color(0f, 0f, 0f, .7f); s.effectDistance = new Vector2(1f, -1f); return t; }
        static void Tam(RectTransform t) { t.anchorMin = Vector2.zero; t.anchorMax = Vector2.one; t.offsetMin = t.offsetMax = Vector2.zero; }
        static Color C(int r, int g, int b, float a) => new Color(r / 255f, g / 255f, b / 255f, a);

        void Kur(Texture2D[] d)
        {
            _yazi = Resources.Load<Font>("Arayuz/Yazi/BarlowCondensed-700"); if (_yazi == null) _yazi = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _tuval = gameObject.AddComponent<Canvas>(); _tuval.renderMode = RenderMode.ScreenSpaceOverlay; _tuval.sortingOrder = Sira; _k = (RectTransform)transform;
            _sis = Halka("Sis", _k, new[] { 0f, 1f }, C(0xb9, 0xbf, 0xc3, 1f), C(0x8f, 0x97, 0x9c, 1f)); _perde = Halka("Bulanik", _k, new[] { 0f, .25f, 1f }, C(20, 8, 4, .18f), C(20, 8, 4, .18f), C(18, 4, 2, .92f));
            // dürbün borusu: karartılmış çevre, gövde, cam, çatlak, gölge, siyahlık; çizgi ayrı durur
            _boru = Kutu("Boru", _k); _boruG = _boru.gameObject.AddComponent<CanvasGroup>(); Halka("Cevre", _boru, new[] { R * 1.02f, R * 1.45f, 1.6f, 8f }, C(4, 5, 7, .72f), C(4, 5, 7, .50f), C(4, 5, 7, .62f), C(4, 5, 7, .62f)); _boruC = Kutu("Cam", _boru); _cam = Resim("Kaplama", _boruC, d[0]); _catlak = Resim("Catlak", _boruC, d[1]); for (int i = 0; i < 4; i++) { _govdeD[i] = d[5 + i]; _czD[i] = d[9 + i]; } _isaretD = new[] { d[2], d[13], d[14], d[15] };
            // gözün kaymasıyla camın kenarına giren gölge: dönerken ve atışta bir yana kayar, dışını gövde örter
            _golge = Halka("Golge", _boruC, new[] { .90f, 1.0f, 1.05f, 1.10f }, C(3, 4, 5, 0f), C(3, 4, 5, .55f), C(3, 4, 5, .97f), C(3, 4, 5, .97f));
            _kara = Halka("Kara", _boruC, new[] { 0f, 1f }, C(5, 6, 7, 1f), C(5, 6, 7, 1f)); _govde = Resim("Govde", _boru, d[5]); Boy(_govde.rectTransform, EN, EN); Boy(_cam.rectTransform, 2f, 2f); Boy(_catlak.rectTransform, 2f, 2f); _boruC.localScale = Vector3.one * R;
            _cz = Resim("Cizgi", _k, d[9]); _cizgi = _cz.rectTransform; Boy(_cizgi, 2f * R, 2f * R); _cizgiG = _cizgi.gameObject.AddComponent<CanvasGroup>();
            var n = Resim("Nokta", _k, d[2]); _nokta = n.rectTransform; _noktaG = new Graphic[] { n }; _noktaR = n; var y = Resim("Yan", _k, d[3]); _yan = y.rectTransform; _yanG = new Graphic[] { y };
            _el = Kutu("ElDurbunu", _k); _elYan = new Image[4]; for (int i = 0; i < 4; i++) _elYan[i] = Dolgu("Dis" + i, _el, C(5, 6, 7, 1f)); var el = Resim("Cam", _el, d[4]); Boy(el.rectTransform, 1520f / 920f, 1f); _elYazi = Yazi("Metre", _k, Color.white); _elKat = Yazi("Kat", _k, C(0xff, 0xe9, 0xae, 1f));
            // füze: dürbün, köşeli çerçeve, yazı, uyarı
            _fz = Kutu("Fuze", _k); _fzD = Kutu("Durbun", _fz); Halka("Zemin", _fzD, new[] { 0f, .39f, .454f, .464f, 4f }, C(20, 60, 20, .10f), C(10, 30, 10, .16f), C(4, 10, 4, .6f), C(3, 5, 3, 1f), C(3, 5, 3, 1f)); Halka("Cember", _fzD, new[] { .457f, .460f, .4601f, .465f }, C(110, 130, 90, .35f), C(110, 130, 90, .35f), C(0x10, 0x14, 0x0e, 1f), C(0x10, 0x14, 0x0e, 1f));
            const float s = .62f / 200f; Color z = C(0xd8, 0xf3, 0xc8, .8f); Halka("Halka62", _fzD, new[] { 61.4f * s, 62.6f * s }, new Color(z.r, z.g, z.b, .44f), new Color(z.r, z.g, z.b, .44f));
            foreach (var q in new[] { new Vector4(-61, 0, 62, 1.1f), new Vector4(61, 0, 62, 1.1f), new Vector4(0, -61, 1.1f, 62), new Vector4(0, 77, 1.1f, 30), new Vector4(-62, 0, 1.1f, 8), new Vector4(62, 0, 1.1f, 8), new Vector4(-46, 0, 1.1f, 6), new Vector4(46, 0, 1.1f, 6), new Vector4(0, -46, 8, 1.1f), new Vector4(0, -62, 6, 1.1f) }) { var c = Dolgu("Cizgi", _fzD, z); c.rectTransform.anchoredPosition = new Vector2(q.x, q.y) * s; Boy(c.rectTransform, q.z * s, q.w * s); }
            _fzK = Kutu("Cerceve", _fz); _kose = new Graphic[8]; for (int i = 0; i < 8; i++) _kose[i] = Dolgu("Kose", _fzK, Color.white); _fzYazi = Yazi("Durum", _fz, Color.white); _uyariZemin = Dolgu("Uyari", _k, C(176, 26, 14, .82f)); _fzU = _uyariZemin.rectTransform; _fzUyari = Yazi("Yazi", _fzU, Color.white);
            _duvar = Kutu("Duvar", _k); for (int i = -1; i < 2; i += 2) { var c = Dolgu("X", _duvar, C(0xff, 0x3b, 0x30, 1f)); Boy(c.rectTransform, 2.5f, 18f); c.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f * i); }
            foreach (var t in new Component[] { _boru, _cizgi, _nokta, _yan, _el, _elYazi, _elKat, _fz, _fzU, _duvar, _sis, _perde }) t.gameObject.SetActive(false);
        }
        void Olcule()
        {
            float h = Screen.height, w = Screen.width; if (h == _h && w == _w) return; _h = h; _w = w; _olcek = PerfState.Mobile && Screen.dpi > 0f ? Mathf.Max(1f, Screen.dpi / 160f) : Mathf.Max(1f, h / 1080f);
            _nokta.sizeDelta = _yan.sizeDelta = Vector2.one * (.22f * h); float el = Mathf.Min(h, w * 920f / 1520f); _el.localScale = Vector3.one * el; float ex = 1520f / 920f * .5f, dx = w / el, dy = h / el; Kenar(0, -ex - dx, 0f, dx * 2f, dy * 2f + 2f); Kenar(1, ex + dx, 0f, dx * 2f, dy * 2f + 2f); Kenar(2, 0f, .5f + dy, ex * 2f + .02f, dy * 2f); Kenar(3, 0f, -.5f - dy, ex * 2f + .02f, dy * 2f);
            Yaz(_elYazi, Mathf.Max(13f * _olcek, .036f * h), -.12f * h); Yaz(_elKat, 17f * _olcek, -.18f * h - 15f * _olcek); Yaz(_fzYazi, 15f * _olcek, -.23f * h); _fzUyari.fontSize = Mathf.RoundToInt(19f * _olcek); _fzU.anchoredPosition = new Vector2(0f, .29f * h); Boy(_fzU, 170f * _olcek, 32f * _olcek); _fzD.localScale = Vector3.one * h; _duvar.localScale = Vector3.one * _olcek;
            _perde.rectTransform.localScale = new Vector3(w * .7072f, h * .7072f, 1f); _sis.rectTransform.localScale = Vector3.one * (Mathf.Sqrt(w * w + h * h) * .55f); _yan1 = 0f;
        }
        void Kenar(int i, float x, float y, float w, float h) { var t = _elYan[i].rectTransform; t.anchoredPosition = new Vector2(x, y); t.sizeDelta = new Vector2(w, h); }
        static void Yaz(Text t, float boy, float y) { t.fontSize = Mathf.RoundToInt(boy); t.rectTransform.anchoredPosition = new Vector2(0f, y); }
        static void Ac(Component c, bool a) { if (c.gameObject.activeSelf != a) c.gameObject.SetActive(a); }
        static void Tak(RawImage r, Texture2D d) { r.texture = d; r.enabled = d != null; }
        static void Saydam(Graphic g, float a) { bool v = a > .004f; Ac(g, v); if (v) g.canvasRenderer.SetAlpha(a); }

        // ------------------------------------------------------------------ kare
        /// <summary>Kameradan sonra, karede bir kez.</summary>
        public void Kare(float dt)
        {
            if (_bitti || _k == null) return; var kam = KareYonetici.Kamera != null ? KareYonetici.Kamera : Camera.main; if (_tuval.enabled == (gizli || kam == null)) _tuval.enabled = !(gizli || kam == null); if (!_tuval.enabled) { BulaniklikGecisi.Durbun = Vector4.zero; return; } Olcule(); float H = _h; bool el = elDurbunu != null && elDurbunu.Acik;
            Saydam(_sis, SisYonetici.Perde); Saydam(_perde, bulanik != null ? (float)bulanik.Perde : 0f);
            float a = optik != null && !el ? (float)optik.Gorunur(fpp) : 0f; bool boru = a > 0f && OptikMotoru.Buyuten(optik.Tur), nok = a > 0f && optik.Tur == "kirmizi", yan = a > 0f && optik.Tur == "yan"; Ac(_boru, boru); Ac(_cizgi, boru); Ac(_nokta, nok); Ac(_yan, yan);
            if (nok && _isaretNo != SavasAyari.NisanIsareti) { _isaretNo = SavasAyari.NisanIsareti; Tak(_noktaR, _isaretD[_isaretNo]); } if (nok) _noktaG[0].canvasRenderer.SetAlpha(a); if (yan) _yanG[0].canvasRenderer.SetAlpha(a);
            Vector4 cevre = Vector4.zero; if (boru)
            {
                int tr = System.Array.IndexOf(BUYUTEN, optik.Tur); if (tr != _tur && tr >= 0) { _tur = tr; Tak(_govde, _govdeD[tr]); Tak(_cz, _czD[tr]); }
                optik.Boru(out double x, out double y, out double don, out double ol, out double kr); float kb = (float)OptikMotoru.Boyu(optik.Tur); var p = new Vector2((float)x, -(float)y) * H; var q = Quaternion.Euler(0f, 0f, -(float)don); var s = Vector3.one * ((float)ol * H * kb);
                _boru.anchoredPosition = p; _boru.localRotation = q; _boru.localScale = _cizgi.localScale = s;
                // çizginin ortası merminin gittiği yerdir: göze gelince ekranın ortasında durur, dönerken ve atışta yalnız gövde oynar
                _cizgi.anchoredPosition = p - new Vector2((float)(optik.Tx * .6 + optik.Ox * .5), -(float)(optik.Ty * .6 + optik.Oy * .5)) * H; _cizgi.localRotation = Quaternion.identity; _golge.rectTransform.anchoredPosition = Vector2.ClampMagnitude(new Vector2((float)(-optik.Ox * 1.2 - optik.Tx * 2), (float)(optik.Oy * 1.2 + optik.Ty * 2)), .05f);
                cevre = new Vector4(p.x / H, p.y / H, R * (float)ol * kb * 1.02f, a * (1f - (float)kr)); _boruG.alpha = a; _cizgiG.alpha = a * (1f - (float)kr); Saydam(_kara, (float)kr); Saydam(_catlak, (float)optik.Catlak);
            }
            // en düşük düzeyde bulanıklık yoktur, çevre yalnız kararır
            var mp = PerfState.Mobile ? MobilePerformanceManager.Instance : null; BulaniklikGecisi.Durbun = mp != null && mp.Quality.Level <= 0 ? Vector4.zero : cevre;
            Ac(_el, el); Ac(_elYazi, el); Ac(_elKat, el); if (el) { if (elDurbunu.Metre != _elM) { _elM = elDurbunu.Metre; _elYazi.text = _elM > 0 ? _elM + " m" : ElDurbunu.EnUzak + "+ m"; } if (elDurbunu.Sira != _elZ) { _elZ = elDurbunu.Sira; _elKat.text = ElDurbunu.Kademe[_elZ] + "x"; } }
            Ac(_duvar, duvar && !el); FuzeCiz(kam, dt); IsaretCiz(kam);
        }

        void FuzeCiz(Camera kam, float dt)
        {
            _yan1 += dt; int u = fuze != null ? fuze.Uyari : 0; if (u != _uy) { _uy = u; Ac(_fzU, u > 0); if (u > 0) { _fzUyari.text = u == 2 ? "FÜZE GELİYOR" : "FÜZE KİLİTLENDİ"; _uyariZemin.color = u == 2 ? C(214, 30, 14, .95f) : C(176, 26, 14, .82f); } } if (u > 0) { float T = u == 2 ? .16f : .4f; float s = Mathf.Repeat(_yan1, T) < T * .5f ? 1f : .45f; _uyariZemin.canvasRenderer.SetAlpha(s); _fzUyari.canvasRenderer.SetAlpha(s); }
            bool g = fuzeGoster && kilit != null; Ac(_fz, g); if (!g) return; Ac(_fzD, fuzeDurbun); float yf = Mathf.Tan(kam.fieldOfView * .5f * Mathf.Deg2Rad), boy = Mathf.Tan(fuzeDurbun ? SilahVeri.Fuze.koniDurbun : SilahVeri.Fuze.koni) / yf * _h * .5f * 2f; Vector2 p = Vector2.zero; int m = 0;
            if (kilit.Hedef >= 0 && SavasAraclari.Orta(kilit.Hedef, out var h)) { float d = Vector3.Distance(h, kam.transform.position), px = 3.4f / Mathf.Max(1f, d) / yf * _h * .5f; m = Mathf.RoundToInt(d); var e = kam.WorldToScreenPoint(h); float k = Mathf.Min(1f, (float)kilit.Sure / SilahVeri.Fuze.kilit * 1.6f), q = k * k * (3f - 2f * k); p = new Vector2((e.x - _w * .5f) * q, (e.y - _h * .5f) * q); boy += (Mathf.Max(34f * _olcek, px * 2f) - boy) * q; }
            _fzK.anchoredPosition = p; float ince = 2.5f * _olcek, uz = boy * .24f; for (int i = 0; i < 4; i++) { float sx = (i & 1) == 0 ? -1f : 1f, sy = i < 2 ? 1f : -1f; var A = _kose[i * 2].rectTransform; A.sizeDelta = new Vector2(uz, ince); A.anchoredPosition = new Vector2(sx * (boy - uz) * .5f, sy * (boy - ince) * .5f); var B = _kose[i * 2 + 1].rectTransform; B.sizeDelta = new Vector2(ince, uz); B.anchoredPosition = new Vector2(sx * (boy - ince) * .5f, sy * (boy - uz) * .5f); }
            Color c = kilit.Kilitli ? C(0xff, 0x3b, 0x2a, 1f) : kilit.Hedef >= 0 ? C(0xff, 0xd2, 0x3c, 1f) : C(0x7d, 0xff, 0x6a, 1f); if (_kose[0].color != c) { foreach (var r in _kose) r.color = c; _fzYazi.color = c; } float so = kilit.Kilitli && Mathf.Repeat(_yan1, .22f) > .11f ? .45f : 1f; foreach (var r in _kose) r.canvasRenderer.SetAlpha(so);
            int kod = fuzeSayi <= 0 ? -1 : fuzeDoluyor ? -2 : kilit.Kilitli ? 100000 + m : kilit.Hedef >= 0 ? m : -3; if (_fy != null && kod == _fyKod) return; _fyKod = kod; _fzYazi.text = _fy = kod == -1 ? "FÜZE YOK" : kod == -2 ? "DOLDURULUYOR" : kod == -3 ? "HEDEF ARANIYOR" : kod >= 100000 ? "KİLİTLENDİ · " + m + " m" : "KİLİTLENİYOR · " + m + " m";
        }
        int _fyKod;

        // dusman.js: işaret görüldüğü yere konur, kişiyi izlemez
        void IsaretCiz(Camera kam)
        {
            int n = 0; if (isaret != null) for (int i = 0; i < isaret.L.Count; i++)
                {
                    var q = isaret.L[i]; float a = q.Gorunur(an); if (a <= 0f) continue; var e = kam.WorldToScreenPoint(q.yer + Vector3.up * 2.15f); if (e.z < .1f) continue; if (n >= _is.Count) _is.Add(IsaretKur()); var s = _is[n++]; if (!s.g.activeSelf) s.g.SetActive(true);
                    s.t.anchoredPosition = new Vector2(e.x - _w * .5f, e.y - _h * .5f + 12f * _olcek); s.t.localScale = Vector3.one * _olcek; s.a.alpha = a; int m = Mathf.RoundToInt(Vector3.Distance(q.yer, oyuncu)); if (m != s.metre) { s.metre = m; s.m.text = m + " m"; }
                }
            for (int i = n; i < _is.Count; i++) if (_is[i].g.activeSelf) _is[i].g.SetActive(false);
        }
        Isaret IsaretKur()
        {
            var t = Kutu("Dusman", _k); var s = new Isaret { g = t.gameObject, t = t, a = t.gameObject.AddComponent<CanvasGroup>() }; for (int i = 0; i < 2; i++) { var b = Dolgu("Baklava", t, i == 0 ? Color.white : C(0xe5, 0x23, 0x1b, 1f)); Boy(b.rectTransform, i == 0 ? 13.6f : 11.2f, i == 0 ? 13.6f : 11.2f); b.rectTransform.anchoredPosition = new Vector2(0f, 34f); b.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f); }
            var u = Dolgu("Unlem", t, Color.white); Boy(u.rectTransform, 2f, 5.8f); u.rectTransform.anchoredPosition = new Vector2(0f, 35.8f); u = Dolgu("Nokta", t, Color.white); Boy(u.rectTransform, 2f, 2f); u.rectTransform.anchoredPosition = new Vector2(0f, 30.2f);
            var y = Yazi("Ad", t, Color.white); y.fontSize = 12; y.text = "Düşman"; y.rectTransform.anchoredPosition = new Vector2(0f, 17f); s.m = Yazi("Metre", t, Color.white); s.m.fontSize = 11; s.m.rectTransform.anchoredPosition = new Vector2(0f, 4f); return s;
        }
    }
}
