using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Rehine
{
    /// <summary>Maçın telefondaki görünümü: kendi hareketini önceden hesaplar, ötekileri yumuşatır, kamera, helikopter, araç ve olaylar.</summary>
    public sealed class Sahne : MonoBehaviour
    {
        public sealed class K
        {
            public byte no, gorunus; public Tur tur; public string ad; public int id; public KisiGorsel g; public readonly Gorunum[] o = new Gorunum[4]; public readonly uint[] an = new uint[4]; public int say; public Gorunum s; public V3 p; public bool var;
            public Ust ust; public float ustSure, tepme, ifadeBit; public int olumYon, ifade = -1; public Vector3 adimP; public float adimY, kurtulma, goster, yazildi;
            public void Ekle(in Gorunum y, uint a) { if (say > 0 && a <= an[0]) return; for (int i = 3; i > 0; i--) { o[i] = o[i - 1]; an[i] = an[i - 1]; } o[0] = y; an[0] = a; say = Mathf.Min(4, say + 1); }
        }
        struct Tahmin { public HareketDurum h; public AracDurum arac; public float bekle, tetik, dolum; public int m0, m1, y0, y1; public bool atesBasili, bombaBasili; public SilahNo silah; }

        public static Sahne b; public static Camera kam; public bool acik, bitti; public IKanal kanal; public readonly List<K> kisi = new List<K>(); public K ben; public readonly AnlikDurum d = new AnlikDurum(); public int zorluk; public bool durumVar;
        Tahmin t; HareketDurum onceki; readonly List<Girdi> bekleyen = new List<Girdi>(); Girdi sonGirdi; uint girdiNo; float birikme, zaman; Vector3 kayma; readonly List<Olay> olay = new List<Olay>(); readonly Yazici yz = new Yazici(); AracDurum aracOnce, aracYeni; float aracZaman;
        public bool birinci, durbun; bool gozlukKapali, gozlukElle; static float sars; float nisanK, uzaklik = 2.6f, egik, tekme; public float Zum = 1; public Vector3 NisanNoktasi; public float HasarYon, HasarAn = -9, VurusAn = -9; public bool VurusOldu; public int etkiTuru; public bool aracYakin; Vector3 kamP; Quaternion kamQ = Quaternion.identity; float serbestYaw, serbestPitch;
        Transform arac; sealed class Heli { public Transform t, p, k; public LineRenderer[] ip = new LineRenderer[2]; } readonly List<Heli> heli = new List<Heli>(); LineRenderer yay; Transform halka; Transform menuKok; readonly List<KisiGorsel> menuKisi = new List<KisiGorsel>(); float menuZaman;
        public float Sure => d.Sure; public float KalanSure => Mathf.Max(0, Kural.MAC_SURESI - d.Sure); public HareketDurum Durum => t.h; public int Mermi(int s) => s == 0 ? t.m0 : s == 1 ? t.m1 : 0; public float Dolum => t.dolum; public bool Goz => Isik.b.Gorus; public bool Suruyor => d.hal == Hal.Aracta && d.surucu == (ben == null ? -9 : ben.no); public AracDurum AracYeri => aracYeni;
        public static void Sars(float v) { sars = Mathf.Max(sars, v); }

        void Awake()
        {
            b = this; var g = new GameObject("Kamera") { tag = "MainCamera" }; g.transform.SetParent(transform, false); kam = g.AddComponent<Camera>(); g.AddComponent<AudioListener>(); kam.nearClipPlane = .06f; kam.farClipPlane = 420; kam.clearFlags = CameraClearFlags.Skybox; kam.allowHDR = true; var u = kam.GetUniversalAdditionalCameraData(); u.renderPostProcessing = true; u.antialiasing = AntialiasingMode.None; u.renderShadows = true; u.requiresDepthTexture = false; u.requiresColorTexture = false;
            var ip = Varlik.ParcaM("", false, true); yay = Cizgi("yay", Varlik.ParcaM("", false, false), .035f, new Color(1, .82f, .35f, .85f)); yay.positionCount = 0; arac = new GameObject("Zirhli").transform; arac.SetParent(transform, false); arac.gameObject.AddComponent<MeshFilter>().sharedMesh = Varlik.Kati("Zirhli")[0]; arac.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Varlik.KarakterM("Zirhli", "Zirhli", true); arac.gameObject.SetActive(false);
            var h = Cizgi("kurtarma", Varlik.ParcaM("", true, false), .22f, new Color(.25f, 1, .45f, .55f)); h.loop = true; h.useWorldSpace = false; h.positionCount = 48; for (int i = 0; i < 48; i++) { float a = i / 48f * Mathf.PI * 2; h.SetPosition(i, new Vector3(Mathf.Sin(a) * Kural.KURTARMA_YARI, .08f, Mathf.Cos(a) * Kural.KURTARMA_YARI)); } halka = h.transform; halka.gameObject.SetActive(false);
            for (int i = 0; i < 2; i++) { var e = new Heli(); e.t = Parca("Govde", transform); e.p = Parca("Pervane", e.t); e.k = Parca("KuyrukP", e.t); e.p.localPosition = new Vector3(0, 2.6f, .05f); e.k.localPosition = new Vector3(.16f, 2.75f, -9.35f); for (int j = 0; j < 2; j++) e.ip[j] = Cizgi("halat", ip, .045f, new Color(.08f, .075f, .06f, 1)); e.t.gameObject.SetActive(false); heli.Add(e); }
        }
        LineRenderer Cizgi(string ad, Material m, float en, Color c) { var g = new GameObject(ad); g.transform.SetParent(transform, false); var l = g.AddComponent<LineRenderer>(); l.sharedMaterial = m; l.startWidth = l.endWidth = en; l.startColor = l.endColor = c; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; l.positionCount = 2; return l; }
        Transform Parca(string ad, Transform ata) { var g = new GameObject(ad); g.transform.SetParent(ata, false); g.AddComponent<MeshFilter>().sharedMesh = Varlik.Esya(ad); var r = g.AddComponent<MeshRenderer>(); r.sharedMaterials = Varlik.EsyaMalz(ad); return g.transform; }

        // ------------------------------------------------------------ menü arka planı
        public void MenuKur()
        {
            if (menuKok != null) return; menuKok = new GameObject("MenuSahne").transform; menuKok.SetParent(transform, false); menuZaman = 0; for (int i = 0; i < 2; i++) { var g = new KisiGorsel(Tur.Asker, (byte)i, menuKok); menuKisi.Add(g); }
            Isik.b.Yanginlar(); Isik.b.Gorus = false;
        }
        void MenuKare(float dt)
        {
            menuZaman += dt; var y = Kural.BASLANGIC; float zy = Varlik.harita.ZeminY(y.x, y.z, 1.2f); for (int i = 0; i < 2; i++) { var g = menuKisi[i]; g.istek = new DurusIstek { yerde = true, silah = SilahNo.Tufek, durus = i == 0 ? Durus.Ayakta : Durus.Egik, pitch = Mathf.Sin(menuZaman * .5f + i) * 4, nisan = i == 1, hal = Hal.Saglam }; float x = y.x + (i == 0 ? .75f : -.55f), z = y.z + (i == 0 ? 0 : -.35f); g.Guncelle(new Vector3(x, Varlik.harita.ZeminY(x, z, zy + 1), z), 180 + (i == 0 ? 18 : -22) + Mathf.Sin(menuZaman * .3f) * 5, dt, 3); }
            float s = Mathf.Sin(menuZaman * .12f); kam.transform.position = new Vector3(y.x + 1.7f + s * .5f, zy + 1.35f, y.z - 3.9f); kam.transform.rotation = Quaternion.Euler(1, -14 - s * 6, 0); kam.fieldOfView = 42; Isik.b.Guncelle(kam, .30f, dt); SesCal.Sur("ruzgar", "Ruzgar", Vector3.zero, .35f, 10, 1, false);
        }

        // ------------------------------------------------------------ maç
        public void Basla(IKanal k, Okuyucu o)
        {
            Bitir(); if (menuKok != null) { foreach (var x in menuKisi) x.Yok(); menuKisi.Clear(); Destroy(menuKok.gameObject); menuKok = null; }
            kanal = k; int benNo = o.B(); zorluk = o.B(); int n = o.B(); for (int i = 0; i < n; i++) { var x = new K { no = (byte)o.B(), tur = (Tur)o.B(), gorunus = (byte)o.B(), ad = o.Y(), id = o.I() }; x.g = new KisiGorsel(x.tur, x.gorunus, transform); x.g.Gorunur = false; kisi.Add(x); if (x.no == benNo) ben = x; }
            girdiNo = 0; bekleyen.Clear(); durumVar = false; bitti = false; acik = true; birinci = Ayar.Birinci; durbun = false; gozlukKapali = gozlukElle = false; Zum = 1; zaman = 0; kayma = Vector3.zero; sonGirdi = default; HasarAn = VurusAn = -9; Isik.b.Yanginlar(); Isik.b.Gorus = false; Kontrol.b.Sifirla(); birikme = 0;
        }
        /// <summary>Maç sürerken bağlantı kopup geri gelince: kendi numarası aynı kalır, sahne yeniden kurulur.</summary>
        public void Bitir()
        {
            foreach (var x in kisi) x.g.Yok(); kisi.Clear(); ben = null; acik = false; if (Efekt.b != null) Efekt.b.Temizle(); SesCal.Sus(); arac.gameObject.SetActive(false); halka.gameObject.SetActive(false); foreach (var e in heli) { e.t.gameObject.SetActive(false); foreach (var l in e.ip) l.enabled = false; } yay.positionCount = 0; durumVar = false; d.ucus.Clear();
        }
        public K Bul(int no) { for (int i = 0; i < kisi.Count; i++) if (kisi[i].no == no) return kisi[i]; return null; }
        public K Kimlik(int id) { for (int i = 0; i < kisi.Count; i++) if (kisi[i].id == id && id != 0) return kisi[i]; return null; }

        public void Anlik(Okuyucu o)
        {
            var eskiHal = d.hal; bool ilk = !durumVar; d.Oku(o); durumVar = true; if (ilk) { girdiNo = System.Math.Max(girdiNo, d.sonGirdi); zaman = d.an - 3; Kontrol.b.yaw = d.ucus.Count > 0 ? d.ucus[0].yaw : 0; aracOnce = aracYeni = d.arac; }
            foreach (var g in d.kisi) { var x = Bul(g.no); if (x == null) continue; if (x.say > 0 && x.o[0].hal != Hal.Olu && g.hal == Hal.Olu) x.olumYon = Random.value < .5f ? 1 : 0; x.Ekle(g, d.an); x.var = true; }
            aracOnce = aracYeni; aracYeni = d.arac; aracZaman = 0;
            // sunucunun gördüğü yerden, henüz işlenmemiş girdiler yeniden atılır
            while (bekleyen.Count > 0 && bekleyen[0].no <= d.sonGirdi) { sonGirdi = bekleyen[0]; bekleyen.RemoveAt(0); }
            var es = t.h.p; t.h.p = d.h.p; t.h.v = d.h.v; t.h.yana = d.h.yana; t.h.ziplamaSoguma = d.h.ziplamaSoguma; t.h.durus = d.h.durus; t.h.yerde = d.h.yerde; t.h.boy = d.h.boy; t.arac = d.arac; t.bekle = d.bekle; t.tetik = d.tetik; t.dolum = d.dolum; t.m0 = d.mermi[0]; t.m1 = d.mermi[1]; t.y0 = d.yedek[0]; t.y1 = d.yedek[1]; t.silah = d.silah; t.atesBasili = (sonGirdi.tus & Tus.Ates) != 0; t.bombaBasili = (sonGirdi.tus & Tus.Bomba) != 0;
            var on = t.h; foreach (var g in bekleyen) { on = t.h; Adim1(ref t, g, false); } onceki = on;
            if (d.hal == Hal.Saglam && eskiHal == Hal.Saglam && !ilk) { var f = Varlik.V(es - t.h.p); if (f.sqrMagnitude < 4) kayma += f; else kayma = Vector3.zero; } else { kayma = Vector3.zero; onceki = t.h; }
            if (eskiHal == Hal.Iniste && d.hal == Hal.Saglam) { SesCal.Duz("Adim2", .8f); if (Ayar.Titresim) Handheld.Vibrate(); }
            if (eskiHal != d.hal && d.hal == Hal.Iniste) Kontrol.b.Sifirla();
        }

        void Adim1(ref Tahmin t, in Girdi g, bool goster)
        {
            const float dt = Kural.DT; if (d.hal == Hal.Aracta) { if (Suruyor) Arac.Adim(ref t.arac, g.ix, g.iz, Varlik.harita, dt); return; } if (d.hal != Hal.Saglam) return;
            Hareket.Adim(ref t.h, g, Varlik.harita, dt); t.bekle -= dt; if (g.silah != t.silah) { t.silah = g.silah; t.dolum = 0; t.bekle = .45f; if (goster) SesCal.Duz("Al", .35f, 1.2f); }
            int s = (int)t.silah; var w = Silah.Liste[s]; int m = s == 0 ? t.m0 : t.m1, y = s == 0 ? t.y0 : t.y1; bool ates = (g.tus & Tus.Ates) != 0;
            if (t.dolum > 0) { t.dolum -= dt; if (t.dolum <= 0) { int al = Mathf.Min(w.sarjor - m, y); m += al; y -= al; } }
            else if (w.sarjor > 0 && y > 0 && m < w.sarjor && ((g.tus & Tus.Sarjor) != 0 || (m == 0 && t.bekle <= 0))) { t.dolum = w.dolum; if (goster) { SesCal.Duz("Sarjor", .7f, 2.1f / w.dolum); Oynat(ben, Ust.Sarjor); } }
            bool bb = (g.tus & Tus.Bomba) != 0; if (bb && !t.bombaBasili && t.bekle <= .1f && d.bomba[(int)g.bomba] > 0) { t.bekle = .7f; if (goster) { Oynat(ben, Ust.Bomba); SesCal.Duz("BombaAt", .7f); } } t.bombaBasili = bb;
            if (ates && t.dolum <= 0 && t.bekle <= 0 && !t.h.kosuyor && ((w.oto && (g.tus & Tus.TekAtis) == 0) || !t.atesBasili))
            {
                if (s == 2) { t.bekle = w.aralik; if (goster) { Oynat(ben, Ust.Bicak); SesCal.Duz("Bicak", .8f); } }
                else if (m > 0) { m--; t.bekle = Mathf.Max(-dt, t.bekle) + w.aralik; t.tetik = Mathf.Min(1, t.tetik + .13f); if (goster) KendiAtis(g, w, t); }
                else if (goster && !t.atesBasili) SesCal.Duz("Bos", .6f);
            }
            t.tetik = Mathf.Max(0, t.tetik - dt * 1.4f); t.atesBasili = ates; if (s == 0) { t.m0 = m; t.y0 = y; } else if (s == 1) { t.m1 = m; t.y1 = y; }
        }
        void KendiAtis(in Girdi g, Silah w, in Tahmin t)
        {
            V3 a = Hareket.Goz(t.h), y = Mac.AtisYonu(g, ben.no, w, t.h, t.tetik); var i = Varlik.harita.Isin(a, y, w.menzil); float u = i.var ? i.t : w.menzil; bool kisiVar = false; foreach (var x in kisi) { if (x == ben || !x.var || x.tur == Tur.Asker || x.s.hal == Hal.Olu || x.s.hal == Hal.Kurtuldu || x.s.hal == Hal.Aracta) continue; if (Hareket.Vurus(a, y, x.p, x.s.yaw, x.s.durus, x.s.yana, u, out float u2) > 0) { u = u2; kisiVar = true; } }
            var son = Varlik.V(a + y * u); var nm = ben.g.Namlu; Efekt.b.Ates(nm, (son - nm).normalized, son, true); if (kisiVar) Efekt.b.Carpma(son, -Varlik.V(y), true); else if (i.var) Efekt.b.Carpma(son, Varlik.V(i.n), false); SesCal.Duz(t.silah == SilahNo.Tufek ? "Tufek" + Random.Range(1, 4) : "Tabanca", .55f, Random.Range(.97f, 1.03f)); ben.tepme = 1; tekme += w.tepme * (t.h.durus == Durus.Ayakta ? 1 : .6f); Kontrol.b.yaw += Random.Range(-.32f, .32f) * w.tepme; Sars(.05f);
        }
        void Oynat(K x, Ust u) { if (x == null) return; x.ust = u; x.ustSure = 0; }

        public void Olaylar(Okuyucu o)
        {
            olay.Clear(); AnlikDurum.OlayOku(o, olay); if (ben == null) return; foreach (var e in olay)
            {
                var x = Bul(e.kim); var h = Bul(e.hedef); var p = Varlik.V(e.p); switch (e.tur)
                {
                    case OlayTur.Ates:
                        if (x == ben || x == null) break; { var q = Varlik.V(e.q); var nm = x.g.g.activeInHierarchy ? x.g.Namlu : p; var y = (q - nm).normalized; Efekt.b.Ates(nm, y, q, false); var i = Varlik.harita.Isin(e.p, (e.q - e.p).Birim, V3.Uzaklik(e.p, e.q) + .3f); if (i.var) Efekt.b.Carpma(Varlik.V(i.p), Varlik.V(i.n), false); x.tepme = 1; var kp = kam.transform.position; float uz = (nm - kp).magnitude; if (e.a == 1) SesCal.Cal("Tabanca", nm, .8f, 90); else SesCal.Cal(uz < 42 ? "Tufek" + Random.Range(1, 4) : "TufekUzak", nm, 1, 210); if (x.tur == Tur.Terorist) { var f = kp - nm; float l = Vector3.Dot(f, y); if (l > 4 && l < 250 && (f - y * l).magnitude < 1.6f) SesCal.Cal("Vizilti", kp + Vector3.Cross(y, Vector3.up) * .8f, .7f, 12); } } break;
                    case OlayTur.Vurdun: VurusAn = Time.time; VurusOldu = (e.a & 16) != 0; SesCal.Duz(VurusOldu ? "Oldurdun" : "Vurdun", VurusOldu ? .6f : .4f, (e.a & 15) == 2 ? 1.25f : 1); break;
                    case OlayTur.Hasar: HasarAn = Time.time; { var f = p - Yer; HasarYon = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg; } SesCal.Duz("Isabet", .7f); Sars(.22f); if (Ayar.Titresim && e.a > 6) Handheld.Vibrate(); break;
                    case OlayTur.Patlama: Efekt.b.Patla(p, (BombaTur)e.a); break;
                    case OlayTur.BombaAtildi: { var bd = new BombaDurum { p = e.p, v = e.q, tur = (BombaTur)e.a, sure = e.a == 0 ? 3f : e.a == 1 ? 1.6f : 6f, atan = e.kim }; Efekt.b.Bomba(bd); if (x != ben) { Oynat(x, Ust.Bomba); if (x != null && x.tur == Tur.Terorist && (p - Yer).magnitude < 26) Arayuz.b.Uyari(e.a == 0 ? "EL BOMBASI!" : e.a == 2 ? "MOLOTOF!" : "SİS BOMBASI", e.a != 1); } } break;
                    case OlayTur.Dolum: if (x != ben) { Oynat(x, Ust.Sarjor); SesCal.Cal("Sarjor", p, .5f, 22); } break;
                    case OlayTur.Bicak: if (x != ben) { Oynat(x, Ust.Bicak); SesCal.Cal("Bicak", p, .6f, 18); } break;
                    case OlayTur.Olum: Arayuz.b.Akis(x, h); break;
                    case OlayTur.RehineOldu: Arayuz.b.Bildir("REHİNE ÖLDÜ: " + (h == null ? "" : h.ad), true); SesCal.Duz("Kotu", .7f); break;
                    case OlayTur.Yaralandi: Arayuz.b.Bildir(h == ben ? "YARALANDIN. ARKADAŞIN KALDIRABİLİR" : (h == null ? "" : h.ad) + " YARALANDI", true); if (h == ben) SesCal.Duz("Kotu", .5f); break;
                    case OlayTur.Kaldirildi: Arayuz.b.Bildir(h == ben ? "AYAĞA KALDIRILDIN" : (h == null ? "" : h.ad) + " AYAĞA KALKTI", false); break;
                    case OlayTur.RehineCozuldu: Arayuz.b.Bildir("REHİNE ÇÖZÜLDÜ. YEŞİL ALANA GÖTÜR", false); SesCal.Duz("Cozuldu", .8f); break;
                    case OlayTur.RehineKurtuldu: Arayuz.b.Bildir("REHİNE KURTARILDI: " + (h == null ? "" : h.ad), false); SesCal.Duz("Kurtuldu", .8f); break;
                    case OlayTur.Iyilesti: if (x == ben) SesCal.Duz("Al", .6f); break;
                    case OlayTur.Toplandi: if (x == ben) { SesCal.Duz("Al", .5f); string s = "+30 mermi"; int bm = (e.a & 7) - 1; if (bm >= 0) s += bm == 0 ? ", +1 el bombası" : bm == 1 ? ", +1 sis bombası" : ", +1 molotof"; if ((e.a & 8) != 0) s += ", +1 ilk yardım"; Arayuz.b.Kucuk(s); } break;
                    case OlayTur.Bindi: case OlayTur.Indi: if (x == ben) SesCal.Duz("Dugme", .5f); break;
                    case OlayTur.AracPatladi: Efekt.b.Patla(p + Vector3.up, BombaTur.El); break;
                }
            }
        }
        public void Ifade(int no, int ne) { var x = Bul(no); if (x == null) return; x.ifade = ne; x.ifadeBit = Time.time + 3.5f; if (ne < 4) Oynat(x, new[] { Ust.Salla, Ust.Evet, Ust.Zafer, Ust.Dans }[ne]); }
        public Vector3 Yer => d.hal == Hal.Aracta ? arac.position : Varlik.V(t.h.p);

        // ------------------------------------------------------------ her kare
        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, .1f); if (!acik) { if (menuKok != null) MenuKare(dt); return; } if (!durumVar || ben == null) { Isik.b.Guncelle(kam, 0, dt); return; }
            var ko = Kontrol.b; if (tekme > 0) { float a = Mathf.Min(tekme, dt * 14); ko.pitch = Mathf.Min(80, ko.pitch + a); tekme -= a; }
            // girdi adımları
            birikme += dt; int en = 0; while (birikme >= Kural.DT && en++ < 4)
            {
                birikme -= Kural.DT; if (bitti) break; if (d.hal == Hal.Olu) { ko.anlik = 0; continue; } var g = ko.Al(); g.no = ++girdiNo; g.gorulenAn = (uint)Mathf.Max(0, zaman); NisanBul(ref g); g = Paket.Yuvarla(g); onceki = t.h; Adim1(ref t, g, true); bekleyen.Add(g); if (bekleyen.Count > 60) bekleyen.RemoveAt(0); Paket.Yaz(yz.Yeni(Kod.Girdi), g); kanal.Yolla(yz);
            }
            if (birikme > .2f) birikme = 0;
            // başkalarının zamanı: son gelenin 3 adım gerisi, yumuşak
            float hed = d.an - 3.2f; zaman += dt * 30; float fz = hed - zaman; if (Mathf.Abs(fz) > 20) zaman = hed; else zaman += fz * Mathf.Min(1, dt * 1.6f); float sure = zaman * Kural.DT; kayma = Vector3.Lerp(kayma, Vector3.zero, 1 - Mathf.Exp(-dt * 11));
            Helikopter(sure); AracGoster(dt); Kendim(dt, sure); foreach (var x in kisi) if (x != ben) Baskasi(x, dt); Kamera(dt); Etki(); Gozluk(); Isik.b.Guncelle(kam, Kural.Gunduz(d.Sure), dt); YayCiz();
            SesCal.Sur("ruzgar", "Ruzgar", Vector3.zero, .22f, 10, 1, false); SesCal.Sur("kalp", "Kalp", Vector3.zero, d.hal == Hal.Yarali ? .8f : d.hal == Hal.Saglam && d.can < 30 ? .5f : 0, 10, 1, false); halka.gameObject.SetActive(true); halka.position = Varlik.V(d.kurtarma); 
        }

        /// <summary>Üçüncü şahısta kamera omuzdadır; mermi gözden çıkar. Kameranın gösterdiği yer bulunup atış oraya çevrilir.</summary>
        void NisanBul(ref Girdi g)
        {
            g.yaw = Kontrol.b.yaw; g.pitch = Kontrol.b.pitch; if (birinci || d.hal != Hal.Saglam || Kontrol.b.serbest) { NisanNoktasi = kam.transform.position + kam.transform.forward * 60; return; }
            V3 y = Mat.Yon(g.yaw, g.pitch), goz = Hareket.Goz(t.h), a = Varlik.V(kamP); float bas = Mathf.Max(.2f, V3.Nokta(goz - a, y) + .5f); a = a + y * bas; float u = 150; var i = Varlik.harita.Isin(a, y, u); if (i.var) u = i.t;
            foreach (var x in kisi) { if (x == ben || !x.var || x.tur != Tur.Terorist || x.s.hal == Hal.Olu) continue; if (Hareket.Vurus(a, y, x.p, x.s.yaw, x.s.durus, x.s.yana, u, out float u2) > 0) u = u2; } V3 h = a + y * u, f = h - goz; NisanNoktasi = Varlik.V(h); if (u + bas < 2.2f) return; if (Mathf.Abs(Mat.AciFark(g.yaw, Mat.YawBul(f))) < 25) { g.yaw = Mat.YawBul(f); g.pitch = Mat.PitchBul(f); }
        }

        void Kendim(float dt, float sure)
        {
            var x = ben; var ko = Kontrol.b; Vector3 p; float a = Mathf.Clamp01(birikme / Kural.DT); ref var r = ref x.g.istek; r = default; r.hal = d.hal; r.silah = t.silah; r.pitch = ko.pitch; r.durus = t.h.durus; r.yerde = t.h.yerde; r.kosuyor = t.h.kosuyor; r.yana = t.h.yana; r.nisan = (ko.nisan || ko.ates || t.tetik > .05f) && !durbun; Vector3? hz = Varlik.V(t.h.v);
            if (d.hal == Hal.Iniste && d.ucusNo >= 0 && d.ucusNo < d.ucus.Count) { var u = d.ucus[d.ucusNo]; float zy = Varlik.harita.ZeminY(u.nokta.x, u.nokta.z, 1.2f); u.Yolcu(d.ucusSira, sure, zy, out V3 q, out bool hal); p = Varlik.V(q); r.halat = true; r.yerde = false; hz = Vector3.zero; if (!hal) r.halat = true; }
            else { p = Vector3.Lerp(Varlik.V(onceki.p), Varlik.V(t.h.p), a) + kayma; }
            x.p = t.h.p; x.s.hal = d.hal; Ustu(x, ref r, dt, d.etkilesim > 0 ? (d.etkiHedef >= 0 && Bul(d.etkiHedef) != null && Bul(d.etkiHedef).tur == Tur.Asker ? Ust.Kaldir : Ust.Etkiles) : d.iyiles > 0 ? Ust.Iyiles : Ust.Yok); if (d.hal == Hal.Olu) r.olumYon = x.olumYon; bool gor = d.hal != Hal.Aracta; x.g.Gorunur = gor; if (gor) { x.g.Guncelle(p, d.hal == Hal.Yarali || d.hal == Hal.Olu ? Mathf.LerpAngle(x.g.g.transform.eulerAngles.y, ko.yaw, 0) : ko.yaw, dt, 0, hz); AdimSesi(x, p, t.h.v.YatayBoy, t.h.yerde && d.hal == Hal.Saglam, t.h.durus, .5f); }
        }
        void Ustu(K x, ref DurusIstek r, float dt, Ust surekli)
        {
            if (surekli != Ust.Yok) { if (x.ust != surekli) { x.ust = surekli; x.ustSure = 0; } } else if (x.ust == Ust.Etkiles || x.ust == Ust.Kaldir || x.ust == Ust.Iyiles) x.ust = Ust.Yok;
            x.ustSure += dt; float en = x.ust == Ust.Sarjor ? Silah.Liste[(int)r.silah].dolum : x.ust == Ust.Bomba ? .8f : x.ust == Ust.Bicak ? .55f : x.ust == Ust.Dans ? 6 : x.ust == Ust.Etkiles || x.ust == Ust.Kaldir || x.ust == Ust.Iyiles ? 99 : 2.4f; if (x.ustSure > en) x.ust = Ust.Yok; r.ust = x.ust; r.ustSure = x.ustSure; x.tepme = Mathf.Max(0, x.tepme - dt * 11); r.tepme = x.tepme;
        }
        void AdimSesi(K x, Vector3 p, float hiz, bool yerde, Durus du, float v)
        {
            var f = p - x.adimP; f.y = 0; x.adimP = p; if (!yerde || hiz < .4f) return; x.adimY += Mathf.Min(1, f.magnitude); float ara = hiz > 5.5f ? 1.75f : hiz > 3 ? 1.45f : .95f; if (x.adimY < ara) return; x.adimY = 0; float s = (du == Durus.Ayakta ? hiz > 5.5f ? 1 : hiz > 3 ? .7f : .35f : .14f) * v; if (x == ben) SesCal.Duz("Adim" + Random.Range(1, 5), s * .6f, Random.Range(.94f, 1.06f)); else SesCal.Cal("Adim" + Random.Range(1, 5), p, s, hiz > 5.5f ? 34 : 22);
        }

        void Baskasi(K x, float dt)
        {
            if (!x.var) { x.g.Gorunur = false; return; } int i = 0; while (i < x.say - 1 && x.an[i] > zaman) i++; var s = x.o[i]; if (i > 0) { var n = x.o[i - 1]; float k = Mathf.Clamp01((zaman - x.an[i]) / Mathf.Max(1, x.an[i - 1] - x.an[i])); float uz = V3.Uzaklik(s.p, n.p); if (uz < 6) { s.p = V3.Ara(s.p, n.p, k); s.yaw = s.yaw + Mat.AciFark(s.yaw, n.yaw) * k; s.pitch = Mathf.Lerp(s.pitch, n.pitch, k); s.yana = Mathf.Lerp(s.yana, n.yana, k); } else if (k > .5f) s = n; }
            var c = kam.transform.position; var hed = Varlik.V(s.p); float d2 = (hed - c).magnitude; if (d2 > 45 && x.g.g.activeSelf && (Varlik.V(x.p) - hed).sqrMagnitude < 9) s.p = V3.Ara(x.p, s.p, 1 - Mathf.Exp(-dt * 9)); x.p = s.p; x.s = s; var p = Varlik.V(s.p);
            bool gor = s.hal != Hal.Aracta && d2 < 170 && (d2 < 12 || Vector3.Dot(p - c, kam.transform.forward) > -4) && !(s.hal == Hal.Kurtuldu && Time.time - x.kurtulma > 6); if (s.hal == Hal.Kurtuldu) { if (x.kurtulma <= 0) x.kurtulma = Time.time; } x.g.Gorunur = gor; if (!gor) return;
            ref var r = ref x.g.istek; r = default; r.hal = s.hal; r.durus = s.durus; r.pitch = s.pitch; r.yana = s.yana; r.kosuyor = s.kosuyor; r.yerde = s.yerde; r.nisan = s.nisan; r.silah = s.silah; r.sivil = x.tur == Tur.Rehine; r.olumYon = x.olumYon; if (s.hal == Hal.Iniste) { r.halat = true; r.yerde = false; } if (s.dolum && x.ust != Ust.Sarjor) Oynat(x, Ust.Sarjor);
            Ustu(x, ref r, dt, s.etki == 1 ? Ust.Etkiles : s.etki == 2 ? Ust.Iyiles : Ust.Yok); x.g.Guncelle(p, s.yaw, dt, d2, s.hal == Hal.Iniste ? Vector3.zero : (Vector3?)null); if (d2 < 40) AdimSesi(x, p, x.g.Hiz, s.yerde && s.hal == Hal.Saglam, s.durus, .9f);
        }

        void Helikopter(float sure)
        {
            for (int i = 0; i < heli.Count; i++)
            {
                var e = heli[i]; bool v = i < d.ucus.Count; string no = "heli" + i; if (!v) { if (e.t.gameObject.activeSelf) { e.t.gameObject.SetActive(false); foreach (var l in e.ip) l.enabled = false; SesCal.Sur(no, "Helikopter", Vector3.zero, 0, 190); } continue; }
                var u = d.ucus[i]; var p = Varlik.V(u.Yer(sure, out float eg)); e.t.gameObject.SetActive(true); e.t.SetPositionAndRotation(p, Quaternion.Euler(eg, u.yaw, Mathf.Sin(sure * 1.1f) * 1.5f)); e.p.localRotation = Quaternion.Euler(0, Time.time * 1700 % 360, 0); e.k.localRotation = Quaternion.Euler(Time.time * 2300 % 360, 0, 0); SesCal.Sur(no, "Helikopter", p, 1, 190); float g = sure - u.bas; bool ip = g > Ucus.VARIS - .8f && sure < u.Bitis + .5f; float ac = Mathf.Clamp01((g - Ucus.VARIS + .8f) / .7f) * Mathf.Clamp01((u.Bitis + .5f - sure) / .5f);
                for (int j = 0; j < 2; j++) { var l = e.ip[j]; l.enabled = ip; if (!ip) continue; var s = Quaternion.Euler(0, u.yaw, 0) * new Vector3(j == 0 ? 1.25f : -1.25f, 0, 0); var alt = Varlik.V(u.nokta) + s; alt.y = Varlik.harita.ZeminY(alt.x, alt.z, 1.2f); var ust = new Vector3(alt.x, p.y + 1.1f, alt.z); l.SetPosition(0, ust); l.SetPosition(1, Vector3.Lerp(ust, alt, ac)); }
                if (g > 2 && Vector3.Distance(Varlik.V(u.nokta), kam.transform.position) < 45 && sure < u.Bitis + 2) Sars(.035f);
            }
        }
        void AracGoster(float dt)
        {
            aracZaman += dt; AracDurum s; if (Suruyor) s = t.arac; else { float k = Mathf.Clamp01(aracZaman / (Kural.DT * 2)); s = aracYeni; s.p = V3.Ara(aracOnce.p, aracYeni.p, k); s.yaw = aracOnce.yaw + Mat.AciFark(aracOnce.yaw, aracYeni.yaw) * k; }
            arac.gameObject.SetActive(true); var p = Varlik.V(s.p); if ((arac.position - p).sqrMagnitude > 16) arac.position = p; arac.position = Vector3.Lerp(arac.position, p, 1 - Mathf.Exp(-dt * 18)); arac.rotation = Quaternion.Slerp(arac.rotation, Quaternion.Euler(0, s.yaw, 0), 1 - Mathf.Exp(-dt * 16)); bool can = d.aracCan > 0; SesCal.Sur("motor", "Motor", arac.position, can && d.surucu >= 0 ? .75f : 0, 70, .75f + Mathf.Abs(s.hiz) * .055f); aracYakin = can && d.hal == Hal.Saglam && (Yer - arac.position).magnitude < 4.1f; if (!can && Random.value < .25f) Isik.b.Ekle(arac.position + Vector3.up * 1.6f, 8, new Color(1.4f, .6f, .2f));
        }

        // ------------------------------------------------------------ kamera
        void Kamera(float dt)
        {
            var ko = Kontrol.b; bool nis = ko.nisan && d.hal == Hal.Saglam && !t.h.kosuyor && t.silah != SilahNo.Bicak; nisanK = Mathf.MoveTowards(nisanK, nis ? 1 : 0, dt * 6.5f); float n = Mathf.SmoothStep(0, 1, nisanK); if (ko.serbest) { serbestYaw = ko.serbestYaw; serbestPitch = ko.serbestPitch; } else { serbestYaw = Mathf.LerpAngle(serbestYaw, 0, dt * 10); serbestPitch = Mathf.Lerp(serbestPitch, 0, dt * 10); }
            float yaw = ko.yaw + serbestYaw, pit = Mathf.Clamp(ko.pitch + serbestPitch, -80, 80); var q = Quaternion.Euler(-pit, yaw, 0); sars = Mathf.MoveTowards(sars, 0, dt * 1.8f); float zs = Time.time * 22; var sq = Quaternion.Euler((Mathf.PerlinNoise(zs, 0) - .5f) * sars * 9, (Mathf.PerlinNoise(0, zs) - .5f) * sars * 9, (Mathf.PerlinNoise(zs, zs) - .5f) * sars * 5);
            float zum = durbun ? Mathf.Lerp(3, 10, (Zum - 1) / 3) : Mathf.Lerp(1, Mathf.Max(1.2f, Zum), n), fov = 2 * Mathf.Atan(Mathf.Tan(29 * Mathf.Deg2Rad) / zum) * Mathf.Rad2Deg; if (t.h.kosuyor && !durbun) fov += 3; kam.fieldOfView = durbun ? fov : Mathf.Lerp(kam.fieldOfView, fov, 1 - Mathf.Exp(-dt * 14)); Vector3 p; bool bir = false; egik = Mathf.Lerp(egik, t.h.yana, dt * 9); ko.bakmaCarpan = 1 / Mathf.Pow(zum, .9f);
            if (d.hal == Hal.Aracta) { var piv = arac.position + Vector3.up * 2.9f; p = Cek(piv, q, 0, 7.2f, dt); }
            else if (d.hal == Hal.Iniste) { var piv = ben.g.g.transform.position + Vector3.up * 1.2f; float g = d.ucusNo >= 0 && d.ucusNo < d.ucus.Count ? zaman * Kural.DT - d.ucus[d.ucusNo].bas : 9; if (g < Ucus.VARIS - 1.5f && d.ucus.Count > 0) { var ht = heli[Mathf.Clamp(d.ucusNo, 0, 1)].t; piv = ht.position + Vector3.up * 1.5f; p = Cek(piv, q, 0, 15, dt); } else p = Cek(piv, q, .7f, 5.2f, dt); }
            else if (d.hal == Hal.Olu || d.hal == Hal.Yarali) p = Cek(ben.g.g.transform.position + Vector3.up * .7f, q, 0, 3.4f, dt);
            else if (birinci || durbun) { bir = true; var bas = ben.g.Bas; var goz = bas + q * new Vector3(0, .075f, .115f); if (nis && !durbun) { var s = ben.g.Silah + q * new Vector3(0, .158f, -.03f); goz = Vector3.Lerp(goz, s, n); } p = goz; q = q * Quaternion.Euler(0, 0, -egik * 7); }
            else { float boy = t.h.durus == Durus.Ayakta ? 1.72f : t.h.durus == Durus.Egik ? 1.18f : .62f; gozY = Mathf.Lerp(gozY <= 0 ? boy : gozY, boy, dt * 9); var piv = ben.g.g.transform.position + Vector3.up * gozY; float yn = Mathf.Lerp(.52f, .46f, n) * (egik < -.3f && nis ? -1 : 1) + egik * .35f; yanS = Mathf.Lerp(yanS, yn, dt * 10); p = Cek(piv, q, yanS, t.h.kosuyor ? 3.0f : Mathf.Lerp(2.6f, 1.25f, n), dt); }
            kamP = p; kamQ = q; kam.transform.SetPositionAndRotation(p, q * sq); kam.nearClipPlane = bir ? .035f : .08f; ben.g.GovdeGizle(durbun && bir);
        }
        float gozY, yanS = .5f;
        Vector3 Cek(Vector3 piv, Quaternion q, float yan, float geri, float dt)
        {
            uzaklik = Mathf.Lerp(uzaklik, geri, 1 - Mathf.Exp(-dt * 9)); var h = Varlik.harita; if (Mathf.Abs(yan) > .02f) { var y = q * Vector3.right * Mathf.Sign(yan); var i = h.Isin(Varlik.V(piv), Varlik.V(y), Mathf.Abs(yan) + .22f); piv += y * (i.var ? Mathf.Max(0, i.t - .22f) : Mathf.Abs(yan)); }
            var a = q * Vector3.back; float u = uzaklik; foreach (var k in new[] { Vector3.zero, Vector3.right * .14f, Vector3.left * .14f, Vector3.up * .12f }) { var i = h.Isin(Varlik.V(piv + q * k * .5f), Varlik.V((a * uzaklik + q * k * .5f).normalized), uzaklik + .2f); if (i.var) u = Mathf.Min(u, Mathf.Max(.15f, i.t - .2f)); } return piv + a * u;
        }

        void Gozluk()
        {
            float g = Kural.Gunduz(d.Sure); bool oto = g < .4f; if (!oto && !gozlukKapali) { gozlukKapali = true; gozlukElle = false; if (Isik.b.Gorus) { Isik.b.Gorus = false; SesCal.Duz("GeceGozlugu", .6f); Arayuz.b.Bildir("GÜN AĞARDI. GECE GÖRÜŞÜ KAPANDI", false); } }
            // helikopterden halata geçerken kendiliğinden açılır
            if (oto && !gozlukElle && !Isik.b.Gorus && (d.hal != Hal.Iniste || (d.ucusNo >= 0 && d.ucusNo < d.ucus.Count && d.Sure > d.ucus[d.ucusNo].bas + 2.5f))) { Isik.b.Gorus = true; SesCal.Duz("GeceGozlugu", .7f); }
        }
        public void GozlukDegis() { gozlukElle = true; Isik.b.Gorus = !Isik.b.Gorus; SesCal.Duz("GeceGozlugu", .7f); }

        void Etki()
        {
            etkiTuru = 0; if (d.hal != Hal.Saglam) return; float en = 2.05f; foreach (var x in kisi) { if (x == ben || !x.var) continue; bool y = x.tur == Tur.Asker && x.s.hal == Hal.Yarali, r = x.tur == Tur.Rehine && x.s.hal == Hal.Bagli; if (!y && !r) continue; float u = V3.Uzaklik(x.p, t.h.p); if (y) u *= .5f; if (u < en) { en = u; etkiTuru = y ? 2 : 1; } }
        }
        void YayCiz()
        {
            var ko = Kontrol.b; if (ko.bombaTut < 0 || d.hal != Hal.Saglam || d.bomba[ko.bombaTut] <= 0) { if (yay.positionCount > 0) yay.positionCount = 0; return; }
            var bd = Bomba.At(Hareket.Goz(t.h), ko.yaw, ko.pitch, (BombaTur)ko.bombaTut, 0); int n = 0; yay.positionCount = 40; for (int i = 0; i < 40; i++) { yay.SetPosition(i, i == 0 ? Varlik.V(bd.p) + kam.transform.right * .15f : Varlik.V(bd.p)); n = i + 1; bool bit = false; for (int k = 0; k < 2 && !bit; k++) bit = Bomba.Adim(ref bd, Varlik.harita, Kural.DT); if (bit || bd.durdu) break; } yay.positionCount = n;
        }
    }
}
