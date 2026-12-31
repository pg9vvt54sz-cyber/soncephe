using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Rehine
{
    /// <summary>Ana menü, lobi, oda, ayarlar, duraklatma ve sonuç ekranları.</summary>
    public sealed class Menu : MonoBehaviour
    {
        public static Menu b; Canvas tuval; RectTransform kok; string sayfa = ""; Text sohbetY, sesY; static readonly string[] ZOR = { "Kolay", "Normal", "Zor" }; float yenile; readonly List<KeyValuePair<int, Image>> konusma = new List<KeyValuePair<int, Image>>();
        public bool LobiAcik => sayfa == "lobi" || sayfa == "baglan"; public bool SonucAcik => sayfa == "sonuc";
        void Awake() { b = this; tuval = Ui.Tuval("Menu", 20, transform); kok = Ui.Yay(Ui.Kutu("kok", tuval.transform)); Arayuz.Guvenli(kok); }
        void Sayfa(string s, bool karart) { sayfa = s; Ui.Temizle(kok); konusma.Clear(); sohbetY = sesY = null; tuval.gameObject.SetActive(true); if (karart) { var z = Ui.Resim(kok, "", new Color(0, 0, 0, .62f), false, true); Ui.Yay(z.rectTransform, -300); } }
        public void Kapat() { Ui.Temizle(kok); sayfa = ""; tuval.gameObject.SetActive(false); }
        static RectTransform R(Component c) => (RectTransform)c.transform;
        Text Baslik(Transform p, string s, float x, float y, int boy = 34) { var t = Ui.Golge(Ui.Yazi(p, s, boy, Ui.ACIK, TextAnchor.MiddleLeft, true)); Ui.Sol(t.rectTransform, x, y, 900, boy + 14); return t; }
        RectTransform SolAna(RectTransform r, float x, float y, float w, float h) { r.anchorMin = r.anchorMax = new Vector2(0, .5f); r.pivot = new Vector2(0, .5f); r.sizeDelta = new Vector2(w, h); r.anchoredPosition = new Vector2(x, y); return r; }

        public void Ana()
        {
            Sayfa("ana", false); var ad = Ui.Golge(Ui.Yazi(kok, "REHİNE\nKURTARMA", 92, Ui.ACIK, TextAnchor.MiddleLeft, true)); ad.lineSpacing = .82f; SolAna(ad.rectTransform, 90, 235, 700, 190); var alt = Ui.Golge(Ui.Yazi(kok, "60 terörist. 3 rehine. Yıkılmış bir şehir.", 25, Ui.SARI, TextAnchor.MiddleLeft)); SolAna(alt.rectTransform, 92, 112, 700, 34);
            var g = Ui.Giris(kok, "Takma adın", 27, 16); SolAna(R(g), 90, 52, 400, 62); g.text = Ayar.Ad; g.onEndEdit.AddListener(s => { Ayar.Ad = s.Trim(); Ayar.Kaydet(); });
            SolAna(R(Ui.Tus(kok, "ÇEVRİM İÇİ OYNA", 32, 1, () => { if (!AdVar(g)) return; Baglaniyor(); Oyun.b.Baglan(() => Lobi()); })), 90, -34, 400, 84); SolAna(R(Ui.Tus(kok, "TEK BAŞINA OYNA", 28, 0, () => { AdVar(g); TekSec(); })), 90, -130, 400, 76); SolAna(R(Ui.Tus(kok, "AYARLAR", 28, 0, () => Ayarlar(Ana))), 90, -218, 400, 76);
        }
        bool AdVar(InputField g) { string s = g.text.Trim(); if (s.Length < 2) { if (Ayar.Ad.Length < 2) { Ayar.Ad = "Asker" + UnityEngine.Random.Range(100, 999); g.text = Ayar.Ad; } return true; } Ayar.Ad = s; Ayar.Kaydet(); return true; }
        void TekSec()
        {
            Sayfa("tek", true); var p = Ui.Orta(Ui.Panel(kok), 0, 0, 760, 360); Baslik(p, "TEK BAŞINA", 34, 22); var a = Ui.Yazi(p, "İnternet gerekmez. Zorluk teröristlerin nişanını, tepkisini ve canını değiştirir.", 21, Ui.SOLUK, TextAnchor.UpperLeft); a.horizontalOverflow = HorizontalWrapMode.Wrap; Ui.Sol(a.rectTransform, 34, 78, 690, 60); for (int i = 0; i < 3; i++) { int k = i; Ui.Sol(R(Ui.Tus(p, ZOR[i].ToUpperInvariant(), 28, k == 1 ? 1 : 0, () => { Ayar.Zorluk = k; Oyun.b.TekBasina(k); })), 34 + i * 234, 152, 222, 86); } Ui.Sol(R(Ui.Tus(p, "GERİ", 24, 0, Ana)), 34, 266, 180, 62);
        }
        void Baglaniyor() { Sayfa("baglan", true); var p = Ui.Orta(Ui.Panel(kok), 0, 0, 640, 240); var t = Ui.Yazi(p, "Sunucuya bağlanılıyor…", 30, Ui.ACIK, TextAnchor.MiddleCenter, true); Ui.Orta(t.rectTransform, 0, 40, 600, 50); Ui.Orta(R(Ui.Tus(p, "VAZGEÇ", 25, 0, () => { Oyun.b.BaglantiKes(); Ana(); })), 0, -52, 220, 66); }
        public void BaglantiOlmadi() { Sayfa("yok", true); var p = Ui.Orta(Ui.Panel(kok), 0, 0, 760, 300); var t = Ui.Yazi(p, "Sunucuya ulaşılamadı", 34, Ui.KIRMIZI, TextAnchor.MiddleCenter, true); Ui.Orta(t.rectTransform, 0, 84, 700, 50); var a = Ui.Yazi(p, "Sunucu: " + Ayar.Sunucu + ":" + Kural.KAPI + "\nİnternetini ve sunucunun açık olduğunu denetle.", 22, Ui.SOLUK); Ui.Orta(a.rectTransform, 0, 16, 700, 70); Ui.Orta(R(Ui.Tus(p, "TEKRAR DENE", 25, 1, () => { Baglaniyor(); Oyun.b.Baglan(() => Lobi()); })), -130, -80, 240, 68); Ui.Orta(R(Ui.Tus(p, "GERİ", 25, 0, Ana)), 130, -80, 240, 68); }

        // ------------------------------------------------------------ lobi
        public void Lobi()
        {
            var o = Oyun.b; Sayfa("lobi", true); Baslik(kok, "LOBİ", 60, 26, 40); var on = Ui.Yazi(kok, o.cevrimici + " oyuncu çevrim içi", 22, Ui.SOLUK, TextAnchor.MiddleLeft); Ui.Sol(on.rectTransform, 180, 36, 400, 40); SesDugmeleri(kok); 
            var sol = Ui.Panel(kok); Ui.Sol(sol, 60, 96, 420, 660); float y = 20; void T(string s, int tur, Action f, float h = 72) { Ui.Sol(R(Ui.Tus(sol, s, 27, tur, f)), 20, y, 380, h); y += h + 12; }
            T("HIZLI OYNA", 1, () => o.Yolla(new Yazici().Yeni(Kod.HizliOyna)), 86); T("ODA KUR", 0, OdaKur); var kg = Ui.Giris(sol, "Oda kodu", 27, 4); kg.contentType = InputField.ContentType.IntegerNumber; Ui.Sol(R(kg), 20, y, 230, 64); Ui.Sol(R(Ui.Tus(sol, "GİR", 26, 0, () => { if (int.TryParse(kg.text, out int k)) o.Yolla(new Yazici().Yeni(Kod.OdaGir).I(k)); })), 262, y, 138, 64); y += 84; T("LİSTEYİ YENİLE", 0, () => o.Yolla(new Yazici().Yeni(Kod.OdaListe)), 60); T("ANA MENÜ", 0, () => { o.BaglantiKes(); Ana(); }, 60);
            var sg = Ui.Panel(kok); Ui.Sol(sg, 500, 96, 640, 660); Baslik(sg, "AÇIK ODALAR", 24, 12, 26); if (o.odalar.Count == 0) { var t = Ui.Yazi(sg, "Şu an açık oda yok.\nHIZLI OYNA senin için bir oda kurar.", 24, Ui.SOLUK); Ui.Orta(t.rectTransform, 0, 0, 600, 90); }
            for (int i = 0; i < o.odalar.Count && i < 8; i++) { var r = o.odalar[i]; var k = Ui.Resim(sg, "kutu", new Color(1, 1, 1, .06f), true); Ui.Sol(k.rectTransform, 20, 62 + i * 73, 600, 66); var a = Ui.Yazi(k.transform, r.kod + "   " + r.kurucu, 25, Ui.ACIK, TextAnchor.MiddleLeft, true); Ui.Yay(a.rectTransform, 16); var s = Ui.Yazi(k.transform, ZOR[Mathf.Clamp(r.zorluk, 0, 2)] + "   " + r.kisi + "/" + Kural.ENCOK_OYUNCU, 22, Ui.SOLUK, TextAnchor.MiddleRight); Ui.Yay(s.rectTransform, 16); s.rectTransform.offsetMax = new Vector2(-140, -4); if (r.macta) { var m = Ui.Yazi(k.transform, "Maçta", 22, Ui.KIRMIZI, TextAnchor.MiddleRight); Ui.Yay(m.rectTransform, 16); m.rectTransform.offsetMax = new Vector2(-26, -4); } else { var b1 = R(Ui.Tus(k.transform, "KATIL", 22, 1, () => o.Yolla(new Yazici().Yeni(Kod.OdaGir).I(r.kod)))); b1.anchorMin = b1.anchorMax = b1.pivot = new Vector2(1, .5f); b1.sizeDelta = new Vector2(112, 52); b1.anchoredPosition = new Vector2(-8, 0); } }
            SohbetPanel(1160, 96, 560, 660, "LOBİ SOHBETİ");
        }
        void OdaKur()
        {
            Sayfa("odakur", true); var p = Ui.Orta(Ui.Panel(kok), 0, 0, 760, 380); Baslik(p, "ODA KUR", 34, 22); int z = Ayar.Zorluk; bool gz = false; var tz = new Button[3]; void C() { for (int i = 0; i < 3; i++) { tz[i].GetComponent<Image>().color = i == z ? Ui.SARI : new Color(.13f, .15f, .165f); Ui.TusYazi(tz[i]).color = i == z ? new Color(.09f, .08f, .05f) : Ui.ACIK; } } for (int i = 0; i < 3; i++) { int k = i; tz[i] = Ui.Tus(p, ZOR[i], 26, 0, () => { z = k; C(); }); Ui.Sol(R(tz[i]), 34 + i * 234, 88, 222, 72); } C();
            Button g = null; g = Ui.Tus(p, "Herkese açık", 25, 0, () => { gz = !gz; Ui.TusYazi(g).text = gz ? "Gizli (yalnız kodla girilir)" : "Herkese açık"; }); Ui.Sol(R(g), 34, 178, 690, 66); Ui.Sol(R(Ui.Tus(p, "GERİ", 25, 0, Lobi)), 34, 278, 200, 70); Ui.Sol(R(Ui.Tus(p, "KUR", 28, 1, () => { Ayar.Zorluk = z; Oyun.b.Yolla(new Yazici().Yeni(Kod.OdaKur).B(z).B(gz ? 1 : 0)); })), 502, 278, 222, 70);
        }

        // ------------------------------------------------------------ oda
        public void Oda()
        {
            var o = Oyun.b; string yazilan = sayfa == "oda" && giris != null ? giris.text : ""; Sayfa("oda", true); Baslik(kok, "ODA  " + o.odaKod, 60, 26, 40); var a = Ui.Yazi(kok, ZOR[Mathf.Clamp(o.odaZorluk, 0, 2)] + (o.odaGizli ? ", gizli" : ""), 24, Ui.SARI, TextAnchor.MiddleLeft); Ui.Sol(a.rectTransform, 300, 36, 400, 40); SesDugmeleri(kok);
            var p = Ui.Panel(kok); Ui.Sol(p, 60, 96, 1080, 660); bool kurucu = false, hazir = false, hepsi = true; for (int i = 0; i < o.odaKisi.Count; i++) { var k = o.odaKisi[i]; bool ben = k.id == o.kimlik; if (ben) { kurucu = k.kurucu; hazir = k.hazir; } else if (!k.hazir && k.bagli) hepsi = false; Satir(p, k, 20 + i * 100, ben); }
            for (int i = o.odaKisi.Count; i < Kural.ENCOK_OYUNCU; i++) { var k = Ui.Resim(p, "kutu_cizgi", new Color(1, 1, 1, .12f), true); Ui.Sol(k.rectTransform, 20, 20 + i * 100, 1040, 90); var t = Ui.Yazi(k.transform, "Boş yer. Arkadaşına oda kodunu söyle: " + o.odaKod, 21, new Color(1, 1, 1, .3f)); Ui.Yay(t.rectTransform); }
            Ui.Sol(R(Ui.Tus(p, "ODADAN ÇIK", 25, 0, () => { o.odaKod = 0; o.Yolla(new Yazici().Yeni(Kod.OdaCik)); })), 20, 552, 240, 84); if (o.odaMacta) { var t = Ui.Yazi(p, "Maç bitiyor…", 25, Ui.SOLUK); Ui.Sol(t.rectTransform, 660, 552, 400, 84); }
            else if (kurucu) { var bb = Ui.Tus(p, hepsi ? "MAÇI BAŞLAT" : "HAZIR BEKLENİYOR", hepsi ? 32 : 25, 1, () => o.Yolla(new Yazici().Yeni(Kod.Basla))); bb.interactable = hepsi; Ui.Sol(R(bb), 660, 552, 400, 84); } else Ui.Sol(R(Ui.Tus(p, hazir ? "HAZIR DEĞİLİM" : "HAZIRIM", 32, hazir ? 0 : 1, () => o.Yolla(new Yazici().Yeni(Kod.Hazir).B(hazir ? 0 : 1)))), 660, 552, 400, 84);
            SohbetPanel(1160, 96, 560, 660, "TAKIM SOHBETİ"); if (giris != null) giris.text = yazilan;
        }
        /// <summary>Oyuncu satırı: konuşma simgesi, kişiyi susturma ve ses düzeyi.</summary>
        void Satir(RectTransform p, OdaKisi k, float y, bool ben)
        {
            var z = Ui.Resim(p, "kutu", new Color(1, 1, 1, ben ? .11f : .06f), true); Ui.Sol(z.rectTransform, 20, y, 1040, 90); var i = Ui.Resim(z.transform, "kisi", k.bagli ? Ui.ACIK : new Color(1, 1, 1, .3f)); Ui.Sol(i.rectTransform, 16, 20, 50, 50); var t = Ui.Yazi(z.transform, k.ad, 28, Ui.ACIK, TextAnchor.MiddleLeft, true); Ui.Sol(t.rectTransform, 82, 10, 300, 40); var h = Ui.Yazi(z.transform, !k.bagli ? "Bağlantısı koptu" : k.kurucu ? "Oda kurucusu" : k.hazir ? "Hazır" : "Hazır değil", 20, !k.bagli ? Ui.KIRMIZI : k.kurucu ? Ui.SARI : k.hazir ? Ui.YESIL : Ui.SOLUK, TextAnchor.MiddleLeft); Ui.Sol(h.rectTransform, 82, 50, 300, 28); var s = Ui.Resim(z.transform, "hoparlor", Ui.YESIL); Ui.Sol(s.rectTransform, 420, 24, 42, 42); s.enabled = false; konusma.Add(new KeyValuePair<int, Image>(k.id, s));
            if (ben) return; Button m = null; void C() { Ui.TusYazi(m).text = Ayar.KisiSus(k.ad) ? "SUSTURULDU" : "SUSTUR"; Ui.TusYazi(m).color = Ayar.KisiSus(k.ad) ? Ui.KIRMIZI : Ui.ACIK; } m = Ui.Tus(z.transform, "SUSTUR", 21, 0, () => { Ayar.KisiSus(k.ad, !Ayar.KisiSus(k.ad)); C(); SesliSohbet.b.Duzeyler(); }); C(); Ui.Sol(R(m), 852, 15, 172, 60); var g = Ui.Yazi(z.transform, "Ses", 20, Ui.SOLUK, TextAnchor.MiddleRight); Ui.Sol(g.rectTransform, 480, 28, 50, 34); var kd = Ui.Kaydirac(z.transform, 0, 1, Ayar.KisiSes(k.ad), v => { Ayar.KisiSes(k.ad, v); SesliSohbet.b.Duzeyler(); }); Ui.Sol(R(kd), 550, 27, 280, 36);
        }
        void SesDugmeleri(RectTransform p)
        {
            var s = SesliSohbet.b; var r = Ui.Kutu("ses", p); r.anchorMin = r.anchorMax = r.pivot = new Vector2(1, 1); r.sizeDelta = new Vector2(600, 60); r.anchoredPosition = new Vector2(-72, -22); sesY = Ui.Yazi(r, "", 20, Ui.SOLUK, TextAnchor.MiddleRight); Ui.Sol(sesY.rectTransform, 0, 0, 440, 60); Image I(string ad, float x, Action f) { var bt = Ui.Tus(r, "", 10, 0, f); Ui.Sol(R(bt), x, 0, 68, 60); var i = Ui.Resim(bt.transform, ad, Color.white); Ui.Orta(i.rectTransform, 0, 0, 38, 38); return i; } hopI = I("hoparlor", 456, () => s.HoparlorDegis()); mikI = I("mikrofon0", 530, () => s.MikrofonDegis());
        }
        Image hopI, mikI; InputField giris;
        void SohbetPanel(float x, float y, float w, float h, string ad)
        {
            var p = Ui.Panel(kok); Ui.Sol(p, x, y, w, h); Baslik(p, ad, 22, 12, 26); var ma = Ui.Kutu("m", p); Ui.Sol(ma, 20, 60, w - 40, h - 150); ma.gameObject.AddComponent<RectMask2D>(); sohbetY = Ui.Yazi(ma, "", 21, Ui.ACIK, TextAnchor.LowerLeft); sohbetY.horizontalOverflow = HorizontalWrapMode.Wrap; Ui.Yay(sohbetY.rectTransform); giris = Ui.Giris(p, "Mesaj yaz", 23, 120); Ui.Sol(R(giris), 20, h - 78, w - 170, 58); var g = giris; Action f = () => { if (g.text.Trim() != "") Oyun.b.Yolla(new Yazici().Yeni(Kod.Sohbet).Y(g.text.Trim())); g.text = ""; }; Ui.Sol(R(Ui.Tus(p, "YOLLA", 22, 1, f)), w - 140, h - 78, 120, 58); SohbetYenile();
        }
        public void SohbetYenile() { if (sohbetY != null) sohbetY.text = string.Join("\n", Oyun.b.sohbet); }
        void Update()
        {
            foreach (var k in konusma) k.Value.enabled = SesliSohbet.b.Konusuyor(k.Key); if (Time.unscaledTime < yenile) return; yenile = Time.unscaledTime + .25f; if (sesY != null) { var s = SesliSohbet.b; sesY.text = s.SunucudaVar ? "Ses: " + s.Durum : "Sesli sohbet sunucuda kurulu değil"; hopI.sprite = Varlik.Ikon(s.HoparlorAcik ? "hoparlor" : "hoparlor0"); mikI.sprite = Varlik.Ikon(s.MikrofonAcik ? "mikrofon" : "mikrofon0"); mikI.color = s.MikrofonAcik ? Ui.YESIL : Color.white; }
        }

        // ------------------------------------------------------------ ayarlar
        void Ayarlar(Action geriye)
        {
            Sayfa("ayar", true); var p = Ui.Orta(Ui.Panel(kok), 0, 0, 1240, 730); Baslik(p, "AYARLAR", 34, 20); float[] y = { 90, 90 }; void K(int s, string ad, float en, float cok, float v, Action<float> f) { float x = 34 + s * 600; var t = Ui.Yazi(p, ad, 22, Ui.SOLUK, TextAnchor.MiddleLeft); Ui.Sol(t.rectTransform, x, y[s], 250, 44); var k = Ui.Kaydirac(p, en, cok, v, f); Ui.Sol(R(k), x + 258, y[s] + 6, 300, 34); y[s] += 60; } void A(int s, string ad, Func<bool> al, Action<bool> ver) { float x = 34 + s * 600; var t = Ui.Yazi(p, ad, 22, Ui.SOLUK, TextAnchor.MiddleLeft); Ui.Sol(t.rectTransform, x, y[s], 330, 52); Button bt = null; void C() { var g = al(); Ui.TusYazi(bt).text = g ? "AÇIK" : "KAPALI"; Ui.TusYazi(bt).color = g ? Ui.YESIL : Ui.SOLUK; } bt = Ui.Tus(p, "", 22, 0, () => { ver(!al()); C(); }); C(); Ui.Sol(R(bt), x + 418, y[s], 140, 52); y[s] += 62; }
            K(0, "Bakış hassasiyeti", .3f, 2.5f, Ayar.Hassas, v => Ayar.Hassas = v); K(0, "Nişan hassasiyeti", .3f, 2.5f, Ayar.NisanHassas, v => Ayar.NisanHassas = v); K(0, "Oyun sesi", 0, 1, Ayar.Ses, v => Ayar.Ses = v); K(0, "Sesli sohbet", 0, 1, Ayar.SohbetSes, v => { Ayar.SohbetSes = v; SesliSohbet.b.Duzeyler(); }); A(1, "Soldaki ateş düğmesi", () => Ayar.SolAtes, v => Ayar.SolAtes = v); A(1, "Nişan basılı tutunca", () => Ayar.BasNisan, v => Ayar.BasNisan = v); A(1, "Titreşim", () => Ayar.Titresim, v => Ayar.Titresim = v); A(1, "1. şahısla başla", () => Ayar.Birinci, v => Ayar.Birinci = v);
            var gt = Ui.Yazi(p, "Grafik", 22, Ui.SOLUK, TextAnchor.MiddleLeft); Ui.Sol(gt.rectTransform, 34, 352, 200, 56); string[] ga = { "Akıcı", "Dengeli", "Yüksek" }; var gb = new Button[3]; void GC() { for (int i = 0; i < 3; i++) { bool s = Ayar.Grafik == i; gb[i].GetComponent<Image>().color = s ? Ui.SARI : new Color(.13f, .15f, .165f); Ui.TusYazi(gb[i]).color = s ? new Color(.09f, .08f, .05f) : Ui.ACIK; } } for (int i = 0; i < 3; i++) { int k = i; gb[i] = Ui.Tus(p, ga[i], 22, 0, () => { Ayar.Grafik = k; GC(); }); Ui.Sol(R(gb[i]), 172 + i * 142, 352, 134, 56); } GC();
            var st = Ui.Yazi(p, "Sunucu", 22, Ui.SOLUK, TextAnchor.MiddleLeft); Ui.Sol(st.rectTransform, 34, 434, 200, 58); var sg = Ui.Giris(p, Ayar.SUNUCU, 24, 80); Ui.Sol(R(sg), 172, 434, 420, 58); sg.text = Ayar.Sunucu; sg.onEndEdit.AddListener(v => { Ayar.Sunucu = v; }); var sn = Ui.Yazi(p, "Oyun kendi sunucuna doğrudan bağlanır (kapı " + Kural.KAPI + ").", 19, Ui.SOLUK, TextAnchor.MiddleLeft); Ui.Sol(sn.rectTransform, 634, 434, 560, 58);
            var kr = Ui.Yazi(p, "Ortam dokuları: Poly Haven (CC0). Yazı tipi: Barlow (SIL OFL 1.1). Ses altyapısı: LiveKit (Apache 2.0).", 18, new Color(1, 1, 1, .4f), TextAnchor.MiddleLeft); Ui.Sol(kr.rectTransform, 34, 530, 1160, 40); Ui.Sol(R(Ui.Tus(p, "TAMAM", 28, 1, () => { Ayar.Kaydet(); geriye(); })), 966, 624, 240, 76);
        }
        public void Durakla()
        {
            Sayfa("dur", true); bool y = Oyun.b.yerel; var p = Ui.Orta(Ui.Panel(kok), 0, 0, 560, 500); Baslik(p, y ? "DURAKLATILDI" : "MENÜ", 34, 20); void T(string s, int tur, float t, Action f) => Ui.Sol(R(Ui.Tus(p, s, 27, tur, f)), 34, t, 492, 80); T("DEVAM ET", 1, 90, () => Oyun.b.Duraklat(false)); T("DÜĞMELERİ DÜZENLE", 0, 184, () => { Oyun.b.Duraklat(false); Arayuz.b.Panel(5); }); T("AYARLAR", 0, 278, () => Ayarlar(Durakla)); T("MAÇTAN ÇIK", 2, 384, () => Oyun.b.MactanCik());
        }
        public void Sonuc(bool k, string s, float su, int ku, List<string[]> l)
        {
            Sayfa("sonuc", true); var p = Ui.Orta(Ui.Panel(kok), 0, 0, 900, 600); var t = Ui.Yazi(p, k ? "GÖREV TAMAM" : "GÖREV BAŞARISIZ", 54, k ? Ui.YESIL : Ui.KIRMIZI, TextAnchor.MiddleCenter, true); Ui.Orta(t.rectTransform, 0, 238, 860, 70); var a = Ui.Yazi(p, s + "   •   " + ku + "/" + Kural.REHINE + " rehine   •   " + Ui.Sure(su), 24, Ui.SOLUK); Ui.Orta(a.rectTransform, 0, 184, 860, 40); var h = Ui.Yazi(p, "Asker", 21, Ui.SARI, TextAnchor.MiddleLeft); Ui.Sol(h.rectTransform, 40, 140, 820, 34); var h1 = Ui.Yazi(p, "Öldürme", 21, Ui.SARI); Ui.Sol(h1.rectTransform, 520, 140, 140, 34); var h2 = Ui.Yazi(p, "Çözdüğü rehine", 21, Ui.SARI); Ui.Sol(h2.rectTransform, 680, 140, 180, 34);
            for (int i = 0; i < l.Count && i < 5; i++) { float y = 180 + i * 58; var z = Ui.Resim(p, "kutu", new Color(1, 1, 1, .07f), true); Ui.Sol(z.rectTransform, 30, y, 840, 52); var n = Ui.Yazi(p, l[i][0], 25, Ui.ACIK, TextAnchor.MiddleLeft, true); Ui.Sol(n.rectTransform, 48, y, 400, 52); var o1 = Ui.Yazi(p, l[i][1], 25, Ui.ACIK); Ui.Sol(o1.rectTransform, 520, y, 140, 52); var o2 = Ui.Yazi(p, l[i][2], 25, Ui.ACIK); Ui.Sol(o2.rectTransform, 680, y, 180, 52); } Ui.Orta(R(Ui.Tus(p, "DEVAM", 30, 1, () => Oyun.b.SonucKapat())), 0, -248, 300, 76);
        }
    }
}
