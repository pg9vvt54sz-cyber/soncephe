using SonCephe.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SonCephe.Web.Guncelleme
{
    /// <summary>
    /// Açılıştaki güncelleme ekranı: indirme yüzdesi, boyut, hız, kalan süre; Duraklat, Sürdür, Sonra. Yazılar yalnız değişince yenilenir (saniyede 4 kez bakılır).
    /// İndirilecek bir şey yoksa hiç görünmez. İş bitince arayüzünü siler; yeni sürümü sağlam sayana kadar durur, sonra kendini de siler.
    /// </summary>
    public sealed class GuncellemePaneli : MonoBehaviour
    {
        const float SaglamSn = 15f;   // bu kadar süre çökmeden çalışan yeni içerik sağlam sayılır (guncelle.js "hazir")
        RectTransform _kok, _cubuk;
        Text _baslik, _bilgi, _yuzde;
        Button _ana, _ikinci;
        Text _anaYazi, _ikinciYazi;
        EventSystem _olay;
        float _sonraki, _saglam;
        string _b, _i, _y, _a, _s;

        void Update()
        {
            float t = Time.unscaledTime;
            if (IcerikGuncelleyici.Durum == IcerikGuncelleyici.Asama.Bitti)
            {
                if (_kok != null) Sil();
                _saglam += Mathf.Min(Time.unscaledDeltaTime, 0.1f);
                if (_saglam >= SaglamSn) { IcerikGuncelleyici.Hazir(); Destroy(gameObject); }
                return;
            }
            if (t < _sonraki) return;
            _sonraki = t + 0.25f;
            IcerikGuncelleyici.HizOrnegi();
            Yenile();
        }

        /// <summary>Oyuncu oyundan çıkıyor: çökme değildir, sürüm kötü sayılmasın.</summary>
        void OnApplicationPause(bool durdu) { if (durdu && _saglam > 2f) IcerikGuncelleyici.Hazir(); }
        void OnApplicationQuit() { if (_saglam > 2f) IcerikGuncelleyici.Hazir(); }

        void Sil()
        {
            Destroy(_kok.parent.gameObject); _kok = null;
            if (_olay != null) Destroy(_olay.gameObject);
        }

        void Kur()
        {
            _kok = UIKit.Canvas("GuncellemeEkrani", 30000, transform);
            var perde = UIKit.Img(_kok.parent, "Perde", new Color(0.04f, 0.05f, 0.06f, 1f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, true);
            perde.transform.SetAsFirstSibling();
            Vector2 o = new Vector2(0.5f, 0.5f);
            _baslik = UIKit.Txt(_kok, "Baslik", "", 46, TextAnchor.MiddleCenter, UIKit.TextCol, o, o, new Vector2(0f, 150f), new Vector2(1300f, 70f), true);
            _bilgi = UIKit.Txt(_kok, "Bilgi", "", 30, TextAnchor.MiddleCenter, UIKit.TextCol, o, o, new Vector2(0f, 70f), new Vector2(1300f, 90f));
            _cubuk = UIKit.Bar(_kok, "Cubuk", UIKit.Gold, o, o, new Vector2(0f, -10f), new Vector2(1100f, 26f));
            _yuzde = UIKit.Txt(_kok, "Yuzde", "", 34, TextAnchor.MiddleCenter, UIKit.Gold, o, o, new Vector2(0f, -60f), new Vector2(400f, 50f), true);
            _ana = UIKit.Btn(_kok, "Ana", "", Ana, o, o, new Vector2(190f, -160f), new Vector2(340f, 90f), true);
            _ikinci = UIKit.Btn(_kok, "Ikinci", "", IcerikGuncelleyici.Sonra, o, o, new Vector2(-190f, -160f), new Vector2(340f, 90f));
            _anaYazi = _ana.GetComponentInChildren<Text>(); _ikinciYazi = _ikinci.GetComponentInChildren<Text>();
        }

        void Ana()
        {
            if (IcerikGuncelleyici.Durum == IcerikGuncelleyici.Asama.Indirme) IcerikGuncelleyici.Duraklat(); else IcerikGuncelleyici.Surdur();
            _sonraki = 0f;
        }

        static void Yaz(Text t, ref string eski, string yeni) { if (eski == yeni) return; eski = yeni; t.text = yeni; }

        void Yenile()
        {
            var d = IcerikGuncelleyici.Durum;
            bool indirme = d == IcerikGuncelleyici.Asama.Indirme || d == IcerikGuncelleyici.Asama.Duraklatildi;
            if (_kok == null) { if (!indirme && d != IcerikGuncelleyici.Asama.Onay && d != IcerikGuncelleyici.Asama.Hata) return; Kur(); }
            // sahnenin kendi olay sistemi varsa o kullanılır; ikisi birden durmaz
            var es = EventSystem.current;
            if (es == null)
            {
                var g = new GameObject("GuncellemeOlay"); g.transform.SetParent(transform, false); _olay = g.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
                g.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                g.AddComponent<StandaloneInputModule>();
#endif
            }
            string boyut = HizOlcer.BoyutYazi(IcerikGuncelleyici.Toplam);
            string baslik = "", bilgi = "", ana = "", ikinci = IcerikGuncelleyici.Zorunlu ? "" : "Sonra";
            switch (d)
            {
                case IcerikGuncelleyici.Asama.Onay: baslik = "Yeni içerik var"; bilgi = boyut + " indirilecek. Wi-Fi önerilir."; ana = "İndir"; break;
                case IcerikGuncelleyici.Asama.Indirme:
                    baslik = "İçerik indiriliyor"; ana = "Duraklat"; ikinci = "";
                    bilgi = HizOlcer.BoyutYazi(IcerikGuncelleyici.Inen) + " / " + boyut + "   •   " + HizOlcer.BoyutYazi(IcerikGuncelleyici.Hiz) + "/sn   •   kalan " + HizOlcer.SureYazi(IcerikGuncelleyici.KalanSure);
                    break;
                case IcerikGuncelleyici.Asama.Duraklatildi: baslik = "Duraklatıldı"; bilgi = HizOlcer.BoyutYazi(IcerikGuncelleyici.Inen) + " / " + boyut; ana = "Sürdür"; break;
                case IcerikGuncelleyici.Asama.Hata: baslik = "İndirme tamamlanamadı"; bilgi = IcerikGuncelleyici.HataYazisi; ana = "Yeniden dene"; break;
                default: baslik = "İçerik hazırlanıyor"; ikinci = ""; break;
            }
            Yaz(_baslik, ref _b, baslik); Yaz(_bilgi, ref _i, bilgi); Yaz(_anaYazi, ref _a, ana); Yaz(_ikinciYazi, ref _s, ikinci);
            Yaz(_yuzde, ref _y, indirme ? "%" + Mathf.FloorToInt(IcerikGuncelleyici.Yuzde * 100f) : "");
            UIKit.SetBar(_cubuk, indirme ? IcerikGuncelleyici.Yuzde : 0f);
            if (_ana.gameObject.activeSelf != ana.Length > 0) _ana.gameObject.SetActive(ana.Length > 0);
            if (_ikinci.gameObject.activeSelf != ikinci.Length > 0) _ikinci.gameObject.SetActive(ikinci.Length > 0);
        }
    }
}
