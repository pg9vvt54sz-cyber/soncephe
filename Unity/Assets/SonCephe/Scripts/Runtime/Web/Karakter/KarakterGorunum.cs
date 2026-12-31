using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Web.Performans;
using UnityEngine;
using UnityEngine.Rendering;

namespace SonCephe.Web.Karakter
{
    public enum KarakterYuva { Kafa, Sirt, Sirt1, Sirt2, Bel, Kilif, SagEl, SolEl }
    public enum KarakterGorus { Ucuncu, Birinci, BirinciUzunKol }
    public enum KumasHal { Normal, Arac, Yuzme }

    /// <summary>
    /// Bir karakterin görünüşü: gövde, kıyafet, takılar, ayrıntı düzeyi, birinci şahıs kolu. Ne çizileceğini GiyimPlani belirler; kare işleri KarakterYonetici'den gelir.
    /// Kıyafet ağları gövdenin kemiklerine adıyla bağlanır; malzeme çoğaltılmaz, renkler MaterialPropertyBlock ile verilir.
    /// Animator denetleyicisini ve klipleri hareket kolu takar (Animator özelliği).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class KarakterGorunum : MonoBehaviour
    {
        sealed class Parca
        {
            public GameObject o; public Renderer r; public SkinnedMeshRenderer deri; public MeshFilter f; public Mesh[] lod; public Mesh kol, kolUzun; public string ad, tur; public float yaricap; public int ek;
            public bool acik = true, golgesiz; public MaterialPropertyBlock b; public int paca = -1, kolBicim = -1;
        }

        static class P
        {
            static int I(string s) => Shader.PropertyToID(s);
            public static readonly int BaseColor = I("_BaseColor"), BaseMap = I("_BaseMap"), Metallic = I("_Metallic"), Smoothness = I("_Smoothness"), KK = I("_KK"), SAc = I("_SAc"), SUz = I("_SUz"), SEl = I("_SEl"), KamAc = I("_KamAc"), Dus = I("_Dus"),
                EldTex = I("_EldTex"), EldM = I("_EldM"), EldD = I("_EldD"), EldA = I("_EldA"), KYer = I("_KYer"), KDon = I("_KDon"), KAsa = I("_KAsa"), KRz = I("_KRz"), KKu = I("_KKu"), Kanat = I("_Kanat"), KIs = I("_KIs");
            public static readonly int[] R1 = { I("_KU1"), I("_KP1"), I("_KB1"), I("_KE1") }, R2 = { I("_KU2"), I("_KP2"), I("_KB2"), I("_KE2") }, SR = { I("_SR0"), I("_SR1"), I("_SR2") }, Kam = { I("_Kam0"), I("_Kam1"), I("_Kam2"), I("_Kam3") }, KBac = { I("_KBac0"), I("_KBac1"), I("_KBac2"), I("_KBac3"), I("_KBac4"), I("_KBac5") };
        }
        static readonly string[] BacakAd = { "Left_UpperLeg", "Left_LowerLeg", "Left_Foot", "Right_UpperLeg", "Right_LowerLeg", "Right_Foot" };

        // ------------------------------------------------------------ durum
        public string Karakter { get; private set; } = "";
        public KarakterEq Eq { get; private set; }
        public GiyimDurum Durum { get; private set; }
        public GiyimPlani Plan { get; private set; }
        /// <summary>Gövde kuruldu ve ilk kıyafet takıldı.</summary>
        public bool Hazir { get; private set; }
        /// <summary>Humanoid avatarlı kökteki Animator (denetleyicisi boş gelir).</summary>
        public Animator Animator { get; private set; }
        /// <summary>Ölçeklenen gövde kökü (ayaklar arası, zemin).</summary>
        public Transform Kok { get; private set; }
        /// <summary>Ekrandaki piksel boyu ve kullanılan ayrıntı düzeyi (0 tam … 3).</summary>
        public float PikselBoy { get; private set; }
        public int Duzey { get; private set; }
        public bool Gorunur { get; private set; }
        /// <summary>Sırttaki çantanın kalınlığı (m): sırt silahı bu kadar geride durur (kavrama.js › sirtEk).</summary>
        public float SirtEk => Plan == null ? 0f : Plan.sirtEk;
        public float Boy => _boy;
        /// <summary>Maçta herkes 2 m çizilir (boy59.js); araçta, havan/obüs başında ve lobide false: kendi ölçüsü.</summary>
        public bool MacBoyu;
        public KumasHal Kumas;
        /// <summary>Kasktaki gece görüş gözlüğü insin mi (0,45 sn'de iner, objektifleri ışır).</summary>
        public bool GeceGozlugu;
        /// <summary>Uzak ve görünmeyen karakterin Animator'ı seyrek güncellenir (AnimatorEleme). Kendi çizelgesini süren sistem Kur'dan önce kapatır.</summary>
        public bool AnimatorSeyrek = true;
        /// <summary>0 ve üstü: ayrıntı düzeyi elle sabitlenir (lobi, profil: 0).</summary>
        public int SabitDuzey = -1;
        public KarakterGorus Gorus { get; private set; }
        /// <summary>Kıyafet takılınca (silah kolu sırt yerini yeniler).</summary>
        public event System.Action Giyildi;

        KarakterKatalog _k; readonly Dictionary<string, Transform> _kemik = new Dictionary<string, Transform>(80); readonly Dictionary<string, Transform> _yuva = new Dictionary<string, Transform>(8);
        readonly List<Parca> _govde = new List<Parca>(3), _giysi = new List<Parca>(16); readonly List<GameObject> _takili = new List<GameObject>(8);
        List<(bool doku, string adres)> _tut = new List<(bool, string)>(); string _aski; Transform _model, _kalca; readonly Transform[] _bacak = new Transform[6];
        Parca _kumas, _kanat, _firavun; readonly KumasYayi _yay = new KumasYayi(); FiravunIsik _isik; Transform _nvgM, _nvgL; Vector3 _nvgYer; Quaternion _nvgDon; float _nvgK; float _boy = 1f, _kanatA; int _surum; string _govdeAdres;

        // ------------------------------------------------------------ kurulum
        /// <summary>Karakteri kurar ve giydirir. Yeniden çağrılabilir; yeni karakter hazır olana kadar eskisi görünür.</summary>
        public async Task<bool> Kur(string karakter, KarakterEq eq, GiyimDurum durum = default)
        {
            int s = ++_surum; var k = await KarakterKatalog.Yukle();
            if (k == null || this == null || s != _surum) return false;
            _k = k; karakter = k.KarTemiz(karakter);
            if (karakter != Karakter || Kok == null)
            {
                string adres = "Karakter/" + karakter; var kalip = await Icerik.Al<GameObject>(adres);
                if (kalip == null) return false;
                if (this == null || s != _surum) { Icerik.Birak<GameObject>(adres); return false; }
                Sok(); GovdeKur(Instantiate(kalip, transform, false), karakter); _govdeAdres = adres;
            }
            return await Giy(eq, durum);
        }

        void GovdeKur(GameObject o, string karakter)
        {
            o.name = karakter; Karakter = karakter; Kok = o.transform; Animator = o.GetComponent<Animator>(); _kemik.Clear(); _yuva.Clear();
            foreach (var r in o.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                foreach (var b in r.bones) if (b != null) _kemik[b.name] = b;
                var p = ParcaKur(r.gameObject); if (p == null) continue;
                if (p.ad == "Govde") _model = r.transform; _govde.Add(p);
            }
            foreach (var t in o.GetComponentsInChildren<Transform>(true)) if (t.name.StartsWith("Yuva_", System.StringComparison.Ordinal)) _yuva[t.name.Substring(5)] = t;
            foreach (var y in new[] { "Sirt1", "Sirt2" }) { var t = new GameObject("Yuva_" + y).transform; t.SetParent(_yuva["Sirt"], false); _yuva[y] = t; }
            _kalca = _kemik["Hips"]; for (int i = 0; i < 6; i++) _bacak[i] = _kemik[BacakAd[i]];
            _boy = 1f; KarakterYonetici.Ekle(this); if (AnimatorSeyrek) AnimatorEleme.Kaydet(Animator);
        }

        static Parca ParcaKur(GameObject o)
        {
            var a = o.GetComponent<KarakterAg>(); var r = o.GetComponent<Renderer>(); if (r == null) return null;
            var p = new Parca { o = o, r = r, ad = o.name, deri = r as SkinnedMeshRenderer, f = o.GetComponent<MeshFilter>() };
            if (a != null) { p.lod = a.lod; p.kol = a.kol; p.kolUzun = a.kolUzun; p.tur = a.tur; p.yaricap = a.yaricap; } else p.tur = "";
            if (p.deri != null) BicimBul(p);
            return p;
        }
        static void BicimBul(Parca p) { var m = p.deri.sharedMesh; if (m != null && m.blendShapeCount > 0) { p.paca = m.GetBlendShapeIndex("Paca"); p.kolBicim = m.GetBlendShapeIndex("Kol"); } }

        /// <summary>Kemik adı web'dekiyle aynıdır (Hips, Left_UpperArm, Right_IndexProximal…).</summary>
        public Transform Kemik(string ad) => _kemik.TryGetValue(ad, out var t) ? t : null;

        /// <summary>
        /// Takma yerleri. Kafa, Sirt (çanta), Bel ve Kilif bağlama duruşunda karakterin kendi eksenlerindedir; el yuvaları kemiğin yerinde, aynı eksenlerdedir.
        /// Sirt1/Sirt2: sırttaki iki silahın çapraz yerleri (çantaya göre güncellenir).
        /// </summary>
        public Transform Yuva(KarakterYuva y) => _yuva.TryGetValue(y.ToString(), out var t) ? t : null;

        // ------------------------------------------------------------ giydirme
        public Task<bool> DurumDegis(GiyimDurum d) => Eq == null ? Task.FromResult(false) : Giy(Eq, d);

        /// <summary>Tek yuvayı değiştirir ("" çıkarır).</summary>
        public Task<bool> Giy(string yuva, string id) { var e = new KarakterEq(Eq ?? _k.eq0); e[yuva] = id; return Giy(e, Durum); }

        public async Task<bool> Giy(KarakterEq eq, GiyimDurum d)
        {
            if (Kok == null) return false;
            if (d.doktor && Karakter != "Elif") d.doktor = false;
            if (Hazir && Eq != null && Eq.Equals(eq) && Durum.Equals(d)) return true;
            int s = ++_surum; var p = GiyimPlani.Kur(_k, Karakter, eq, d); var tut = new List<(bool, string)>(); var M = new Dictionary<string, GameObject>(); var T = new Dictionary<string, Texture2D>();
            var is_ = new List<Task>();
            async Task Model(string ad) { if (M.ContainsKey(ad)) return; M[ad] = null; var g = await Icerik.Al<GameObject>(ad); if (g != null) { tut.Add((false, ad)); M[ad] = g; } }
            async Task Resim(string ad) { if (T.ContainsKey(ad)) return; T[ad] = null; var g = await Icerik.Al<Texture2D>(ad); if (g != null) { tut.Add((true, ad)); T[ad] = g; } }
            if (p.dosya.Length > 0) is_.Add(Model(p.dosya)); if (p.kamo.Length > 0) is_.Add(Model(p.kamo)); if (p.kostumDoku.Length > 0) is_.Add(Resim(p.kostumDoku));
            if (p.kask) is_.Add(Model("Aksesuar/kask")); if (p.maske.Length > 0) is_.Add(Model("Aksesuar/maske_" + p.maske)); if (p.gozluk.Length > 0) is_.Add(Model("Aksesuar/gozluk_siyah"));
            if (p.aksesuar.Length > 0) is_.Add(Model("Aksesuar/aksesuar_" + p.aksesuar)); if (p.tac.Length > 0) is_.Add(Model("Aksesuar/tac_" + p.tac)); if (p.kanat.Length > 0) is_.Add(Model("Aksesuar/kanat_" + p.kanat));
            if (d.bere) is_.Add(Model("Aksesuar/bere")); if (d.doktor) { is_.Add(Model("Kostum/doktor_Elif")); is_.Add(Model("Aksesuar/doktor_kep")); is_.Add(Model("Aksesuar/doktor_band")); }
            string canta = "", cantaRenk = null; bool ayi = _k.ayiOl.ContainsKey(p.canta), turk = p.canta == "turk", fir = p.canta.StartsWith("firavun", System.StringComparison.Ordinal);
            if (p.canta.Length > 0)
            {
                if (ayi) { canta = "Aksesuar/canta_" + p.canta; is_.Add(Model("Aksesuar/canta_aski")); }
                else if (fir) { canta = "Aksesuar/canta_" + p.canta; is_.Add(Model("Aksesuar/aski_" + Karakter)); }
                else if (turk) canta = "Aksesuar/canta_turk_" + _k.askiKume[Karakter];
                else { var b = p.canta.Split('_'); canta = "Aksesuar/canta_" + b[0] + "_" + _k.askiKume[Karakter]; cantaRenk = "KarakterDoku/" + _k.cantaRenk[b[1]]; is_.Add(Resim(cantaRenk)); }
                is_.Add(Model(canta));
            }
            var eld = p.eldiven.Length > 0 ? _k.eldivenler[p.eldiven] : null; if (eld != null) is_.Add(Resim("KarakterDoku/" + eld.doku));
            await Task.WhenAll(is_);
            if (this == null || s != _surum) { Birak(tut); return false; }

            // ---- eskisi çıkar, yenisi aynı karede takılır
            var eski = _tut; GiysiSok(); _tut = tut; Eq = new KarakterEq(eq); Durum = d; Plan = p;
            foreach (var g in _govde) { g.acik = g.ad == "Migfer" ? p.migfer : g.ad == "Etek" ? p.etek : p.govde; GovdeBoya(g, p, eld, T); }
            GameObject Al(string ad) => M.TryGetValue(ad, out var g) ? g : null;
            if (p.dosya.Length > 0 && Al(p.dosya) is GameObject kg && kg != null) DeriTak(kg, p, eld, T); else if (p.dosya.Length > 0) foreach (var g in _govde) if (g.ad == "Govde") g.acik = true;   // dosya gelmediyse kendi giysisiyle görünür
            if (p.kamo.Length > 0 && Al(p.kamo) != null) DeriTak(Al(p.kamo), p, null, T);
            if (d.doktor)
            {
                if (Al("Kostum/doktor_Elif") != null) DeriTak(Al("Kostum/doktor_Elif"), p, null, T);
                var bir = new KarakterKatalog.Yer { don = Quaternion.identity, olcek = 1f }; Tak(Al("Aksesuar/doktor_kep"), _yuva["Kafa"], bir, 0);
                if (_kemik.TryGetValue("Left_UpperArm", out var kol)) { var y = new GameObject("Yuva_Band").transform; y.SetParent(kol, false); y.localRotation = _k.doktorBandDon; _takili.Add(y.gameObject); Tak(Al("Aksesuar/doktor_band"), y, _k.doktorBand, 0); }
            }
            if (p.kask) foreach (var x in Tak(Al("Aksesuar/kask"), "kask")) { x.ek = 1; bool isik = x.ad.StartsWith("nvgL", System.StringComparison.Ordinal); if (isik) { x.r.shadowCastingMode = ShadowCastingMode.Off; x.golgesiz = true; NvgBul(x.o.transform); } else if (Eq[KarakterEq.Kask] != "std" && Eq[KarakterEq.Kask].Length > 0) { x.b = new MaterialPropertyBlock(); x.b.SetVector(P.BaseColor, Renk(p.kaskRenk)); x.r.SetPropertyBlock(x.b); } }
            if (p.maske.Length > 0) Tak(Al("Aksesuar/maske_" + p.maske), "maske_" + p.maske);
            if (p.gozluk.Length > 0) foreach (var x in Tak(Al("Aksesuar/gozluk_siyah"), "gozluk_siyah")) if (p.gozluk == "altin") { x.b = new MaterialPropertyBlock(); x.b.SetVector(P.BaseColor, Renk(_k.altinRenk)); x.b.SetFloat(P.Metallic, _k.altinMetal); x.b.SetFloat(P.Smoothness, 1f - _k.altinPuruz); x.r.SetPropertyBlock(x.b); }
            if (p.aksesuar.Length > 0) Tak(Al("Aksesuar/aksesuar_" + p.aksesuar), "aksesuar_" + p.aksesuar);
            if (p.tac.Length > 0) Tak(Al("Aksesuar/tac_" + p.tac), "tac_" + p.tac);
            if (p.kanat.Length > 0) foreach (var x in Tak(Al("Aksesuar/kanat_" + p.kanat), "kanat_" + p.kanat + "|" + p.kanatHal)) { x.b = new MaterialPropertyBlock(); _kanat = x; _kanatA = d.lobi ? .9f : .82f; }
            if (d.bere) Tak(Al("Aksesuar/bere"), _yuva["Kafa"], _k.bere, 0);
            if (canta.Length > 0) CantaTak(p, Al(canta), ayi, fir, ayi ? Al("Aksesuar/canta_aski") : fir ? Al("Aksesuar/aski_" + Karakter) : null, cantaRenk != null && T.TryGetValue(cantaRenk, out var cr) ? cr : null);
            SirtYerleri(); Birak(eski); _yay.Sifirla(); Duzey = -1; Uygula(SabitDuzey >= 0 ? SabitDuzey : 0); Hazir = true; Giyildi?.Invoke();
            return true;
        }

        static Vector4 Renk(Vector3 v) => new Vector4(v.x, v.y, v.z, 1f);

        static void KamBoya(MaterialPropertyBlock b, GiyimPlani p) { b.SetVector(P.KamAc, p.kamAc); if (p.kamAc != Vector2.zero) for (int i = 0; i < 4; i++) b.SetVector(P.Kam[i], Renk(p.kam[i])); }

        void GovdeBoya(Parca g, GiyimPlani p, KarakterKatalog.EldivenB eld, Dictionary<string, Texture2D> T)
        {
            var b = g.b ??= new MaterialPropertyBlock(); b.Clear(); bool dolu = false;
            if (g.ad == "Etek") { b.SetVector(P.BaseColor, Renk(p.sr[1])); KamBoya(b, p); dolu = true; }
            else if (g.tur == "elif" || g.tur == "sivil")
            {
                for (int i = 0; i < 3; i++) b.SetVector(P.SR[i], Renk(p.sr[i])); b.SetVector(P.SAc, p.sAc); b.SetVector(P.SUz, p.sUz); KamBoya(b, p); if (g.tur == "sivil") b.SetVector(P.SEl, p.sEl); dolu = true;
                if (g.paca >= 0) g.deri.SetBlendShapeWeight(g.paca, p.sUz.x * 100f); if (g.kolBicim >= 0) g.deri.SetBlendShapeWeight(g.kolBicim, p.sUz.y * 100f);
            }
            else if (g.tur == "govde" && p.guc != Vector4.zero) { for (int i = 0; i < 4; i++) { b.SetVector(P.R1[i], Renk(p.r1[i])); b.SetVector(P.R2[i], Renk(p.r2[i])); } b.SetVector(P.KK, p.guc); dolu = true; }
            if (eld != null && g.ad != "Etek" && g.ad != "Migfer" && T.TryGetValue("KarakterDoku/" + eld.doku, out var t) && t != null)
            { b.SetTexture(P.EldTex, t); b.SetVector(P.EldM, new Vector4(eld.metal, eld.puruz, eld.isi, eld.kiz ? 1f : 0f)); b.SetVector(P.EldD, Renk(eld.avuc)); b.SetFloat(P.EldA, MacBoyu ? _k.kisiler[Karakter].boyOran : 1f); dolu = true; }
            g.r.SetPropertyBlock(dolu ? b : null);
        }

        // derili ağı gövdenin kemiklerine adıyla bağlar
        void DeriTak(GameObject kalip, GiyimPlani p, KarakterKatalog.EldivenB eld, Dictionary<string, Texture2D> T)
        {
            foreach (var k in kalip.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                string ad = k.name; if (ad.StartsWith("Uni_", System.StringComparison.Ordinal) && (p.uni & (GiyimPlani.UniParca)System.Enum.Parse(typeof(GiyimPlani.UniParca), ad.Substring(4))) == 0) continue;
                if (ad == "Etek" && !p.etek) continue;
                var o = new GameObject(ad) { layer = _model.gameObject.layer }; o.transform.SetParent(_model.parent, false); o.transform.localPosition = _model.localPosition; o.transform.localRotation = _model.localRotation; o.transform.localScale = _model.localScale;
                var kb = k.bones; var b = new Transform[kb.Length]; for (int i = 0; i < b.Length; i++) if (!_kemik.TryGetValue(kb[i].name, out b[i])) { b[i] = _kalca; Debug.LogError("[SonCephe] " + kalip.name + ": gövdede olmayan kemik: " + kb[i].name); }
                var r = o.AddComponent<SkinnedMeshRenderer>(); r.sharedMesh = k.sharedMesh; r.bones = b; r.rootBone = _kalca; r.localBounds = k.localBounds; r.sharedMaterials = k.sharedMaterials; r.updateWhenOffscreen = false; r.shadowCastingMode = ShadowCastingMode.On;
                var x = ParcaKur(o); var a = k.GetComponent<KarakterAg>(); if (a != null) { x.lod = a.lod; x.kol = a.kol; x.kolUzun = a.kolUzun; x.tur = a.tur; }
                _giysi.Add(x); _takili.Add(o);
                if (x.tur == "uniforma") { x.b = new MaterialPropertyBlock(); x.b.SetVector(P.BaseColor, Renk(p.uniTon)); x.b.SetFloat(P.Dus, Durum.dusman ? 1f : 0f); r.SetPropertyBlock(x.b); }
                else if (x.tur == "kostum" || x.tur == "rp")
                {
                    if (_k.kostumler.TryGetValue(p.kostum, out var ko) && ko.sal) { x.b = new MaterialPropertyBlock(); _kumas = x; }
                    if (p.kostumDoku.Length > 0 && T.TryGetValue(p.kostumDoku, out var kd) && kd != null) { if (x.b == null) x.b = new MaterialPropertyBlock(); x.b.SetTexture(P.BaseMap, kd); r.SetPropertyBlock(x.b); }
                    if (p.kostum == "firavun") _firavun = x;
                }
                else if (x.tur != "kamo" && x.tur != "doktor") GovdeBoya(x, p, eld, T);
            }
        }

        static readonly List<Parca> Bos = new List<Parca>();
        List<Parca> Tak(GameObject kalip, string takma) => kalip != null && _k.takmalar.TryGetValue(takma, out var t) && t.kar.TryGetValue(Karakter, out var y) ? Tak(kalip, _yuva[t.yuva], y, 0) : Bos;
        List<Parca> Tak(GameObject kalip, Transform yuva, KarakterKatalog.Yer y, int ek)
        {
            var L = new List<Parca>(); if (kalip == null) return L;
            var o = Instantiate(kalip, yuva, false); o.name = kalip.name; o.transform.localPosition = y.yer; o.transform.localRotation = y.don; o.transform.localScale = Vector3.one * y.olcek; _takili.Add(o);
            foreach (var r in o.GetComponentsInChildren<Renderer>(true)) { r.gameObject.layer = gameObject.layer; r.shadowCastingMode = ShadowCastingMode.On; var x = ParcaKur(r.gameObject); x.ek = ek; x.yaricap *= y.olcek; _giysi.Add(x); L.Add(x); }
            return L;
        }

        void CantaTak(GiyimPlani p, GameObject kalip, bool ayi, bool fir, GameObject aski, Texture2D renk)
        {
            if (kalip == null) return;
            if (!ayi && !fir) { string t = p.canta.StartsWith("buyuk", System.StringComparison.Ordinal) ? "canta_buyuk" : p.canta == "turk" ? "canta_turk" : "canta_kucuk"; foreach (var x in Tak(kalip, t)) if (renk != null) { x.b = new MaterialPropertyBlock(); x.b.SetTexture(P.BaseMap, renk); x.r.SetPropertyBlock(x.b); } return; }
            // firavuncanta.js, rpesya.js: gövde sırtın eğimine yatırılır, askılar omuz çizgisinden geçer
            string kos = p.kostum; var O = _k.AskiOlcu(Karakter, kos); if (O == null) return;
            Tak(kalip, _yuva["Sirt"], new KarakterKatalog.Yer { yer = new Vector3(0f, 0f, -(O.b + (ayi ? .006f : .008f))), don = Quaternion.AngleAxis(-O.e * Mathf.Rad2Deg, Vector3.right), olcek = 1f }, 0);
            if (aski == null) return;
            if (fir)
            {
                var k = aski.transform.Find("Kok/" + p.canta + "|" + kos); if (k == null) foreach (var t in aski.GetComponentsInChildren<Transform>(true)) if (t.name == p.canta + "|" + kos) k = t;
                if (k == null) { Debug.LogError("[SonCephe] çanta askısı yok: " + Karakter + " " + p.canta + "|" + kos); return; }
                Tak(k.gameObject, _yuva["Sirt"], new KarakterKatalog.Yer { don = Quaternion.identity, olcek = 1f }, 0); return;
            }
            var duz = aski.GetComponentInChildren<KarakterAg>(true); if (duz == null) return;
            _aski = p.canta + "|" + Karakter + "|" + kos; var m = AyiAski.Al(_aski, O, _k.ayiOl[p.canta], kos.Length > 0, duz);
            foreach (var x in Tak(aski, _yuva["Sirt"], new KarakterKatalog.Yer { don = Quaternion.identity, olcek = 1f }, 0)) if (x.f != null) { x.lod = m; x.f.sharedMesh = m[0]; }
        }

        // kavrama.js › sirtPozu'nun silahtan bağımsız kısmı: namlu aşağı, çantanın iki yanında ya da sırtta çapraz (Z: namlu yukarı, X: arkaya)
        void SirtYerleri()
        {
            float ck = SirtEk, z = _k.kisiler[Karakter].sirtZ;
            for (int i = 0; i < 2; i++)
            {
                float yan = i == 0 ? -1f : 1f; var t = _yuva[i == 0 ? "Sirt1" : "Sirt2"];
                var ileri = WebKoordinat.Nokta(new Vector3(yan * (ck > 0f ? .10f : -.42f), -.95f, 0f)).normalized; var saga = new Vector3(0f, 0f, yan);
                t.localRotation = Quaternion.LookRotation(ileri, Vector3.Cross(saga, ileri)); t.localPosition = WebKoordinat.Nokta(new Vector3(ck > 0f ? yan * (ck + .068f) : 0f, -.13f, z - (ck > 0f ? .055f : 0f) - .012f));
            }
        }

        // ------------------------------------------------------------ görüş ve ayrıntı
        /// <summary>Birinci şahıs: baş, gövde ve takılar çizilmez; ön kol ve el (ya da üst kolla birlikte) eksiksiz görünür. Gölge düşmez.</summary>
        public void GorusSec(KarakterGorus g) { if (Gorus == g) return; Gorus = g; int s = Duzey < 0 ? 0 : Duzey; Duzey = -1; Uygula(s); }

        void Uygula(int s)
        {
            if (s == Duzey) return; Duzey = s;
            for (int i = 0; i < _govde.Count; i++) Uygula(_govde[i], s); for (int i = 0; i < _giysi.Count; i++) Uygula(_giysi[i], s);
        }

        void Uygula(Parca p, int s)
        {
            bool bir = Gorus != KarakterGorus.Ucuncu; Mesh m; bool ac;
            if (bir) { m = Gorus == KarakterGorus.BirinciUzunKol && p.kolUzun != null ? p.kolUzun : p.kol; ac = p.acik && m != null; }
            else { m = p.lod == null || p.lod.Length == 0 ? null : p.lod[Mathf.Min(Mathf.Min(3, s + p.ek), p.lod.Length - 1)]; ac = p.acik && (p.deri != null || p.yaricap >= _k.lodKucuk[s]); }
            if (p.r.enabled != ac) p.r.enabled = ac; if (!ac) return;
            if (m != null) { if (p.deri != null) { if (p.deri.sharedMesh != m) { p.deri.sharedMesh = m; if (p.paca >= 0) { p.deri.SetBlendShapeWeight(p.paca, Plan.sUz.x * 100f); p.deri.SetBlendShapeWeight(p.kolBicim, Plan.sUz.y * 100f); } } } else if (p.f != null && p.f.sharedMesh != m) p.f.sharedMesh = m; }
            var g = bir || p.golgesiz ? ShadowCastingMode.Off : ShadowCastingMode.On; if (p.r.shadowCastingMode != g) { p.r.shadowCastingMode = g; p.r.receiveShadows = !bir; }
            if (p.tur == "uniforma" && Plan != null) { p.b.SetVector(P.BaseColor, Renk(bir ? _k.uniformaTon[_k.uniformaTon.Length - 1] : Plan.uniTon)); p.r.SetPropertyBlock(p.b); }
        }

        // ------------------------------------------------------------ kare (yalnız KarakterYonetici çağırır)
        internal void Kare(float dt, Vector3 kamera, float olcek)
        {
            if (!Hazir || Kok == null) return;
            // boy59.js › boySon: araca binince ve inince yumuşak geçiş
            float h = MacBoyu ? _k.kisiler[Karakter].boyOran : 1f;
            if (_boy != h) { _boy += (h - _boy) * (1f - Mathf.Exp(-Mathf.Min(dt, .2f) * 7f)); if (Mathf.Abs(h - _boy) < .002f) _boy = h; Kok.localScale = new Vector3(_boy, _boy, _boy); }
            Gorunur = false;
            for (int i = 0; i < _govde.Count && !Gorunur; i++) Gorunur = _govde[i].r.enabled && _govde[i].r.isVisible; for (int i = 0; i < _giysi.Count && !Gorunur; i++) Gorunur = _giysi[i].r.enabled && _giysi[i].r.isVisible;
            PikselBoy = KarakterLod.PikselBoy(olcek, Vector3.Distance(kamera, Kok.position));
            Uygula(SabitDuzey >= 0 ? SabitDuzey : KarakterLod.Sec(Mathf.Max(0, Duzey), KarakterLod.YukBoy(PikselBoy * (KarakterYonetici.Yuk == 0 ? KarakterLod.Netlik : 1f), KarakterYonetici.Yuk), _k.lodEsik, _k.lodPay));
            NvgKare(dt);
            if (!Gorunur) return;
            if (_kumas != null) KumasKare(dt);
            if (_kanat != null && _kanat.r.enabled) KanatKare(dt);
        }

        // gece.js › gozlukGuncelle: gözlük iner/kalkar; değişmiyorsa hiç hesap yapılmaz
        void NvgBul(Transform isik)
        {
            if (_nvgM != null) return; _nvgL = isik.parent; _nvgM = _nvgL.parent; _nvgYer = _nvgM.localPosition; _nvgDon = _nvgM.localRotation; NvgUygula();
        }
        void NvgKare(float dt)
        {
            float h = GeceGozlugu ? 1f : 0f; if (_nvgM == null) { _nvgK = h; return; } if (_nvgK == h) return;
            _nvgK = Mathf.MoveTowards(_nvgK, h, dt / _k.nvgSure); NvgUygula();
        }
        void NvgUygula()
        {
            float s = _nvgK * _nvgK * (3f - 2f * _nvgK), a = _k.nvgAci * s * .5f, t = Mathf.Max(0f, s * 1.6f - .6f), si = Mathf.Sin(a); var e = _k.nvgEksen;
            _nvgM.localRotation = WebKoordinat.Donus(e.x * si, e.y * si, e.z * si, Mathf.Cos(a)) * _nvgDon; _nvgM.localPosition = _nvgYer + WebKoordinat.Nokta(_k.nvgKay) * t;
            bool ac = _nvgK > .55f; if (_nvgL.gameObject.activeSelf != ac) _nvgL.gameObject.SetActive(ac);
        }

        // rpesya.js › rpGiydir: lobide yavaş açılıp kapanır, maçta toplu durur
        void KanatKare(float dt)
        {
            float t = Time.time, u;
            if (Durum.lobi) { float h = .34f + .30f * Mathf.Sin(t * .9f) - .10f * Mathf.Sin(t * 1.8f); _kanatA += (h - _kanatA) * Mathf.Min(1f, Mathf.Min(.05f, dt) * 2.2f); u = .12f + _kanatA * .35f; } else { _kanatA = .80f + .02f * Mathf.Sin(t * 1.7f); u = .95f; }
            _kanat.b.SetVector(P.Kanat, new Vector4(_kanatA, u, 0f, 0f)); _kanat.r.SetPropertyBlock(_kanat.b);
        }

        // kostum50.js › kumasKur: bacak yerleri, yerçekimi yönü ve rüzgâr kıyafetin kendi uzayında (web ekseni, ölçeksiz) gölgelendiriciye gider
        void KumasKare(float dt)
        {
            var b = _kumas.b;
            if (Gorus != KarakterGorus.Ucuncu) { b.SetVector(P.KKu, Vector4.zero); _kumas.r.SetPropertyBlock(b); return; }
            var ko = _k.kostumler[Plan.kostum]; bool arac = Kumas == KumasHal.Arac, yuz = Kumas == KumasHal.Yuzme; Vector3 yer = _model.position; var don = _model.rotation; var ters = Quaternion.Inverse(don); float c = _model.lossyScale.x * _k.kisiler[Karakter].birim;
            _yay.Adim(_kalca.position, dt, arac, yuz);
            for (int i = 0; i < 6; i++) { var v = WebKoordinat.Nokta(ters * (_bacak[i].position - yer)) / c; b.SetVector(P.KBac[i], new Vector4(v.x, v.y, v.z, ko.bac[i % 3])); }
            Vector3 asa = WebKoordinat.Nokta(ters * Vector3.down), rz = WebKoordinat.Nokta(ters * _yay.Ruzgar); if (yuz) rz -= asa * .7f;   // suda kumaş batmaz
            var kok = WebKoordinat.Nokta(ters * (Kok.position - yer)) / c;
            b.SetVector(P.KYer, new Vector4(yer.x, yer.y, yer.z, c)); b.SetVector(P.KDon, new Vector4(don.x, don.y, don.z, don.w)); b.SetVector(P.KAsa, asa); b.SetVector(P.KRz, rz);
            b.SetVector(P.KKu, new Vector4(arac ? 1f : 0f, arac ? -9f : -Vector3.Dot(kok, asa) + .006f, _yay.Cirpinma, 1f)); _kumas.r.SetPropertyBlock(b);
        }

        /// <summary>
        /// Firavun Selamı gösterisi (kostum50.js › kostumKare): altın çizgiler aşağıdan yukarı parlar, ayak altında güneş halkası döner, kum yükselir.
        /// Klip oynadığı sürece her kare çağrılır; t klibin zamanı, sure uzunluğu. t &gt;= sure ya da eksi değer kapatır.
        /// </summary>
        public void FiravunSelami(float t, float sure)
        {
            if (_firavun == null) return; bool ac = t >= 0f && t < sure - .02f; var b = _firavun.b ??= new MaterialPropertyBlock();
            float g = ac ? Yumusak(.15f, .5f, t) * (1f - Yumusak(sure - .55f, sure - .05f, t)) : 0f;
            b.SetVector(P.KIs, new Vector4(-.08f + 1.35f * Yumusak(.25f, 1.75f, t), g, t, 0f)); _firavun.r.SetPropertyBlock(b);
            if (ac && _isik == null) _isik = FiravunIsik.Kur(Kok); if (_isik != null) { if (ac) _isik.Ayarla(t, g, .35f + .65f * Yumusak(.1f, .7f, t)); else { Destroy(_isik.gameObject); _isik = null; } }
        }
        static float Yumusak(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3f - 2f * x); }

        // ------------------------------------------------------------ bırakma
        static void Birak(List<(bool doku, string adres)> l) { foreach (var x in l) if (x.doku) Icerik.Birak<Texture2D>(x.adres); else Icerik.Birak<GameObject>(x.adres); l.Clear(); }

        void GiysiSok()
        {
            foreach (var o in _takili) if (o != null) { o.SetActive(false); Destroy(o); }
            _takili.Clear(); _giysi.Clear(); _kumas = _kanat = _firavun = null; _nvgM = _nvgL = null; AyiAski.Birak(_aski); _aski = null; if (_isik != null) { Destroy(_isik.gameObject); _isik = null; }
        }

        /// <summary>Karakteri kaldırır, belleği bırakır.</summary>
        public void Sok()
        {
            KarakterYonetici.Cikar(this); if (Animator != null) AnimatorEleme.Birak(Animator); GiysiSok(); Birak(_tut); _govde.Clear(); Hazir = false; Karakter = ""; Eq = null; Plan = null; Duzey = 0;
            if (Kok != null) { Kok.gameObject.SetActive(false); Destroy(Kok.gameObject); Kok = null; Animator = null; }
            if (_govdeAdres != null) { Icerik.Birak<GameObject>(_govdeAdres); _govdeAdres = null; }
        }
        void OnEnable() { if (Kok != null) KarakterYonetici.Ekle(this); }
        void OnDisable() => KarakterYonetici.Cikar(this);
        void OnDestroy() { _surum++; Sok(); }
    }
}
