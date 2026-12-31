using System;
using SonCephe.Web.Hareket;
using SonCephe.Web.Oyun;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Lobide düğme düzeni açıkken lobi ekranlarının yerine geçen koyu zemin.</summary>
    public sealed class DuzenZemini : Ekran
    {
        public override int Kat => -20; public override Canli Giris => Canli.Yok;
        public override Dugum Ciz() => new Dugum().Dolu().Zemin("linear-gradient(#3b4650,#20262c)");
    }

    /// <summary>
    /// Ayarlar › Kontroller'in lobideki hâli (web/game.js openEditor lobide de açılır): maç düğmelerini örnek bir oyuncuyla çizer, düzenleyiciyi üstüne açar, kapanınca lobi ekranları olduğu gibi geri gelir.
    /// Maç yoktur: istek gidecek yer (Islem) boştur, düğmeler yalnız taşınır.
    /// </summary>
    [DefaultExecutionOrder(1100), DisallowMultipleComponent]
    public sealed class LobiDuzeni : MonoBehaviour
    {
        static LobiDuzeni s_Ben; MacHud _h; DokunmatikGiris _g; DuzenZemini _z; bool _kaydet;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Sifirla() { s_Ben = null; }

        public static void Ac()
        {
            if (s_Ben != null) return; var g = new GameObject("LobiDuzeni"); DontDestroyOnLoad(g); s_Ben = g.AddComponent<LobiDuzeni>(); s_Ben.Kur();
        }
        void Kur()
        {
            var a = KontrolAyarlari.Ayar; var y = ArayuzCizici.Al().Yonetici; _g = new DokunmatikGiris(new DokunmaMotoru(), a); MacArayuzu.AyarlariBagla();
            _h = Hud(y, a, out _z); _h.AyarKaydet = KontrolAyarlari.Kaydet; _h.DuzenBasla = _g.DuzenlemeAc; _h.DuzenArac = v => _g.AracDuzenleme = v; _h.DuzenBitti = k => { _kaydet = k; _g.DuzenlemeKapat(k); }; _h.DuzenAc();
        }
        /// <summary>Örnek oyuncunun göstergeleri: her düğme dolu görünsün diye üç silahı, sargısı ve bombası vardır.</summary>
        public static MacHud Hud(ArayuzYonetici y, KontrolAyari a, out DuzenZemini z)
        {
            y.Perdele(e => e.Kat >= 0 && e.Kat < 100 && !(e is HudEkrani)); z = y.Ac(new DuzenZemini());
            var d = new OyunDurumu { harita = "egitim", mod = "egitim", hazir = true, can = 100, enerji = 60, kaskSeviye = 3, kaskDayanim = 100, yelekSeviye = 3, yelekDayanim = 100, bomba = 3, sis = 1 }; d.buyutme = new BuyutmeAyari { var = true, az = 1, cok = 6, simdi = 1 };
            void S(int i, string id, int mermi, int yedek, bool tek) { var q = d.yuvalar[i]; q.id = id; q.mermi = q.sarjor = mermi; q.yedek = yedek; q.tek = tek; } S(0, "M416", 40, 180, false); S(1, "Kar98", 5, 35, true); S(2, "M1911", 7, 35, true);
            d.canta.Add(new CantaSatiri { id = "med", ad = "İlk Yardım", adet = 2, agirlik = 20 }); d.esyaSurumu++;
            var h = new MacHud(y, a.duzen) { Ayar = a }; h.Basla(d, null, null); return h;
        }
        /// <summary>Göstergeleri kapatır, lobi ekranlarını geri getirir.</summary>
        public static void Kaldir(MacHud h, DuzenZemini z) { var y = h.Y; h.Bitir(); if (z.Acik) z.Kapat(); y.Perdele(null); }

        void LateUpdate()
        {
            if (_h == null) return; if (_h.Duzenleniyor) { _g.Kare(); _h.Guncelle(Time.unscaledDeltaTime); return; }
            var h = _h; _h = null; var y = h.Y; bool bos = h.Duzen.kullanilan == null || h.Duzen.kullanilan.Count == 0; Kaldir(h, _z);
            if (_kaydet) y.Uyari(bos ? "Butonlar sıfırlandı. Eski düzenin yedekte" : "Buton düzeni kaydedildi ve yedeklendi"); Destroy(gameObject);
        }
        void OnDestroy() { if (_h != null) { var h = _h; _h = null; if (_g.Duzenleme) _g.DuzenlemeKapat(false); Kaldir(h, _z); } if (s_Ben == this) s_Ben = null; }
    }
}
