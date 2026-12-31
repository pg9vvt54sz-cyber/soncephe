using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Rehine
{
    public struct OdaKisi { public int id; public string ad; public bool hazir, kurucu, bagli; } public struct ArkadasSatir { public int no, durum; public string ad; } public struct OdaSatir { public int kod, kisi, zorluk; public string kurucu; public bool macta; }

    /// <summary>Oyunun başlangıcı ve durumu: yükleme, menü, sunucu bağlantısı, oda, maç.</summary>
    public sealed class Oyun : MonoBehaviour
    {
        public static Oyun b; public IKanal kanal; public int kimlik, cevrimici; public bool girildi, yerel; bool istenen; float tekrar; int denemeSay; Action girince; public int odaKod, odaZorluk; public bool odaMacta, odaGizli; public readonly List<OdaKisi> odaKisi = new List<OdaKisi>(); public readonly List<OdaSatir> odalar = new List<OdaSatir>(); public readonly List<string> sohbet = new List<string>(); public int arkadasKodu; public readonly List<ArkadasSatir> arkadas = new List<ArkadasSatir>(), istek = new List<ArkadasSatir>(); GameObject yukleme; Image yukCubuk; Text not; float notBit; bool hazir;

        void Awake() { b = this; DontDestroyOnLoad(gameObject); Screen.sleepTimeout = SleepTimeout.NeverSleep; Screen.orientation = ScreenOrientation.AutoRotation; Screen.autorotateToPortrait = Screen.autorotateToPortraitUpsideDown = false; Screen.autorotateToLandscapeLeft = Screen.autorotateToLandscapeRight = true; Application.runInBackground = false; }
        IEnumerator Start()
        {
            var es = new GameObject("Olaylar"); es.transform.SetParent(transform, false); es.AddComponent<EventSystem>(); es.AddComponent<StandaloneInputModule>(); var kg = new GameObject("YuklemeKamera"); var k = kg.AddComponent<Camera>(); k.clearFlags = CameraClearFlags.SolidColor; k.backgroundColor = new Color(.04f, .045f, .05f); k.cullingMask = 0; Varlik.yazi = Varlik.Al<Font>("Yazi/Barlow");
            var c = Ui.Tuval("Yukleme", 50, transform); yukleme = c.gameObject; var z = Ui.Resim(c.transform, "", new Color(.04f, .045f, .05f)); Ui.Yay(z.rectTransform); var t = Ui.Yazi(c.transform, "REHİNE KURTARMA", 74, Ui.ACIK, TextAnchor.MiddleCenter, true); Ui.Orta(t.rectTransform, 0, 40, 1200, 100); var cb = Ui.Resim(c.transform, "", new Color(1, 1, 1, .14f)); Ui.Orta(cb.rectTransform, 0, -60, 560, 8); yukCubuk = Ui.Resim(cb.transform, "", Ui.SARI); Ui.Yay(yukCubuk.rectTransform); yukCubuk.rectTransform.pivot = new Vector2(0, .5f); yukCubuk.rectTransform.localScale = new Vector3(0, 1, 1); yield return null; yield return null;
            var y = Varlik.Yukle(); while (true) { bool v; try { v = y.MoveNext(); } catch (Exception e) { Debug.LogException(e); t.text = "Dosyalar yüklenemedi"; t.fontSize = 44; yield break; } if (!v) break; yukCubuk.rectTransform.localScale = new Vector3(Varlik.ilerleme, 1, 1); yield return y.Current; }
            Yeni<SesCal>("Sesler"); Yeni<Isik>("Isik"); Yeni<Kontrol>("Kontrol"); Yeni<SesliSohbet>("SesliSohbet"); Yeni<Sahne>("Sahne"); Yeni<Efekt>("Efekt"); Yeni<Arayuz>("Arayuz"); Yeni<Menu>("Menu"); Ayar.Uygula(); Destroy(kg);
            var nc = Ui.Tuval("Not", 40, transform); Destroy(nc.GetComponent<GraphicRaycaster>()); not = Ui.Golge(Ui.Yazi(nc.transform, "", 28, Ui.SARI, TextAnchor.MiddleCenter, true)); not.rectTransform.anchorMin = not.rectTransform.anchorMax = new Vector2(.5f, 0); not.rectTransform.anchoredPosition = new Vector2(0, 130); Sahne.b.MenuKur(); Menu.b.Ana(); hazir = true; yield return null; Destroy(yukleme);
        }
        T Yeni<T>(string ad) where T : MonoBehaviour { var g = new GameObject(ad); g.transform.SetParent(transform, false); return g.AddComponent<T>(); }
        public void Not(string s) { not.text = s; notBit = Time.unscaledTime + 3.2f; }

        // ------------------------------------------------------------ bağlantı
        public void Baglan(Action sonra) { girince = sonra; if (girildi && kanal != null && kanal.Acik) { var g = girince; girince = null; g?.Invoke(); return; } istenen = true; denemeSay = 0; Ac(); }
        void Ac() { if (kanal != null) kanal.Kapat(); girildi = false; yerel = false; tekrar = 0; kanal = new TcpKanal(Ayar.Sunucu, Kural.KAPI); if (Sahne.b.acik) Sahne.b.kanal = kanal; selam = false; } bool selam;
        public void Yolla(Yazici y) { if (kanal != null && kanal.Acik) kanal.Yolla(y); }
        public void BaglantiKes() { istenen = false; girince = null; if (kanal != null) kanal.Kapat(); kanal = null; girildi = false; odaKod = 0; odaKisi.Clear(); SesliSohbet.b.Kanal(""); }
        public void TekBasina(int zorluk) { BaglantiKes(); yerel = true; kanal = new YerelKanal(Ayar.Ad == "" ? "Asker" : Ayar.Ad, zorluk); }

        void Update()
        {
            if (!hazir) return; not.enabled = Time.unscaledTime < notBit; if (kanal == null) return; kanal.Guncelle(Time.deltaTime); if (!selam && !yerel && kanal.Acik) { selam = true; kanal.Yolla(new Yazici().Yeni(Kod.Merhaba).S(Kural.SURUM).Y(Ayar.Ad).Y(Ayar.Anahtar)); }
            int n = 0; while (n++ < 200 && kanal != null && kanal.Al(out var v)) { try { Dagit((Kod)v[0], new Okuyucu(v, 1, v.Length)); } catch (Exception e) when (e is FormatException || e is IndexOutOfRangeException || e is ArgumentException) { Debug.LogWarning("Bozuk ileti: " + e.Message); } }
            if (kanal is TcpKanal t && t.Bitti && istenen)
            {
                if (girildi || Sahne.b.acik) { if (tekrar == 0) { tekrar = Time.unscaledTime + 1.5f; girildi = false; SesliSohbet.b.Kanal(""); } } else if (tekrar == 0) { denemeSay++; if (denemeSay >= 2 && !Sahne.b.acik && odaKod == 0) { istenen = false; Not(t.Hata); kanal = null; Menu.b.BaglantiOlmadi(); return; } tekrar = Time.unscaledTime + 2; } if (Time.unscaledTime > tekrar) { denemeSay++; if (denemeSay > 25) { Not("Sunucuya ulaşılamıyor"); MactanCik(); return; } Ac(); }
            }
        }
        void Dagit(Kod k, Okuyucu o)
        {
            switch (k)
            {
                case Kod.Hosgeldin: kimlik = o.I(); Ayar.Anahtar = o.Y(); SesliSohbet.b.SunucudaVar = o.B() != 0; cevrimici = o.S(); Ayar.Kaydet(); girildi = true; denemeSay = 0; tekrar = 0; { var g = girince; girince = null; g?.Invoke(); } break;
                case Kod.Oda: { int eski = odaKod; bool em = odaMacta; odaKod = o.I(); odaZorluk = o.B(); odaMacta = o.B() != 0; odaGizli = o.B() != 0; int n = o.B(); odaKisi.Clear(); for (int i = 0; i < n; i++) { var x = new OdaKisi { id = o.I(), ad = o.Y(), hazir = o.B() != 0, kurucu = o.B() != 0, bagli = o.B() != 0 }; odaKisi.Add(x); SesliSohbet.b.adlar[x.id] = x.ad; } SesliSohbet.b.Kanal(odaKod.ToString()); SesliSohbet.b.Duzeyler(); if (eski != odaKod) sohbet.Clear(); if (!Sahne.b.acik && !Menu.b.SonucAcik && !(Menu.b.ArkadasAcik && eski == odaKod)) Menu.b.Oda(); break; }
                case Kod.Odalar: { cevrimici = o.S(); int n = o.B(); odalar.Clear(); for (int i = 0; i < n; i++) odalar.Add(new OdaSatir { kod = o.I(), kurucu = o.Y(), kisi = o.B(), zorluk = o.B(), macta = o.B() != 0 }); bool odaydi = odaKod != 0; odaKod = 0; odaKisi.Clear(); SesliSohbet.b.Kanal("lobi"); if (Sahne.b.acik && !yerel) { Sahne.b.Bitir(); Arayuz.b.Goster(false); Sahne.b.MenuKur(); Menu.b.Lobi(); Not("Maç bitmiş"); } else if (Menu.b.LobiAcik || odaydi) Menu.b.Lobi(); break; }
                case Kod.MacBasla: Menu.b.Kapat(); Sahne.b.Basla(kanal, o); Arayuz.b.Goster(true); Arayuz.b.Bildir("HELİKOPTER BÖLGEYE GİRİYOR", false); SesCal.Duz("Telsiz", .6f); break;
                case Kod.Anlik: if (Sahne.b.acik) Sahne.b.Anlik(o); break;
                case Kod.Olaylar: if (Sahne.b.acik && Sahne.b.durumVar) Sahne.b.Olaylar(o); break;
                case Kod.SohbetGeldi: { int id = o.I(); string ad = o.Y(), m = o.Y(); if (Sahne.b.acik) { Arayuz.b.Sohbet(ad, m); SesCal.Duz("Telsiz", .25f); } sohbet.Add(ad + ": " + m); if (sohbet.Count > 30) sohbet.RemoveAt(0); Menu.b.SohbetYenile(); break; }
                case Kod.IfadeGeldi: { o.I(); int no = o.B(), f = o.B(); if (Sahne.b.acik) Sahne.b.Ifade(no, f); break; }
                case Kod.SesJeton: { int t = o.B(); string u = o.Y(), j = o.Y(); SesliSohbet.b.Jeton(t, u, j); break; }
                case Kod.MacBitti: { bool kaz = o.B() != 0; string s = o.Y(); float su = o.F(); int ku = o.B(), n = o.B(); var l = new List<string[]>(); for (int i = 0; i < n; i++) { int no = o.B(), ol = o.S(), kr = o.B(); var x = Sahne.b.Bul(no); l.Add(new[] { x == null ? "Asker" : x.ad, ol.ToString(), kr.ToString() }); } Sahne.b.bitti = true; SesCal.Duz(kaz ? "Kurtuldu" : "Kotu", .8f); StartCoroutine(Sonuc(kaz, s, su, ku, l)); break; }
                case Kod.Hata: Not(o.Y()); break;
                case Kod.Bilgi: Not(o.Y()); break;
                case Kod.Arkadaslar: { arkadasKodu = o.I(); int n = o.B(); arkadas.Clear(); istek.Clear(); for (int i = 0; i < n; i++) arkadas.Add(new ArkadasSatir { no = o.I(), ad = o.Y(), durum = o.B() }); n = o.B(); for (int i = 0; i < n; i++) istek.Add(new ArkadasSatir { no = o.I(), ad = o.Y() }); arkadas.Sort((x, y) => (x.durum == 0) != (y.durum == 0) ? (x.durum == 0 ? 1 : -1) : string.Compare(x.ad, y.ad, StringComparison.CurrentCultureIgnoreCase)); Menu.b.ArkadasDegisti(); break; }
                case Kod.DavetGeldi: { o.I(); string ad = o.Y(); int kod = o.I(); if (Sahne.b.acik) Not(ad + " seni odasına çağırıyor"); else Menu.b.Davet(ad, kod); SesCal.Duz("Telsiz", .6f); break; }
            }
        }
        IEnumerator Sonuc(bool k, string s, float su, int ku, List<string[]> l) { yield return new WaitForSeconds(2.2f); if (!Sahne.b.acik) yield break; Sahne.b.Bitir(); Arayuz.b.Goster(false); Sahne.b.MenuKur(); Menu.b.Sonuc(k, s, su, ku, l); }
        public void MactanCik()
        {
            Time.timeScale = 1; bool y = yerel; Sahne.b.Bitir(); Arayuz.b.Goster(false); Sahne.b.MenuKur(); if (y || kanal == null || !kanal.Acik) { BaglantiKes(); Menu.b.Ana(); } else { Yolla(new Yazici().Yeni(Kod.OdaCik)); odaKod = 0; Menu.b.Lobi(); }
        }
        public void SonucKapat() { if (yerel || !girildi) { BaglantiKes(); Menu.b.Ana(); } else if (odaKod != 0) Menu.b.Oda(); else Menu.b.Lobi(); }
        public void Duraklat(bool v) { if (kanal is YerelKanal y) y.durdur = v; Kontrol.b.kapali = v; if (v) Menu.b.Durakla(); else Menu.b.Kapat(); }
        void OnApplicationPause(bool dur) { if (!hazir) return; if (dur) { Ayar.Kaydet(); return; } if (kanal is TcpKanal && !kanal.Acik) tekrar = Time.unscaledTime + .3f; }
    }
}
