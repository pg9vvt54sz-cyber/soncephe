using System;
using System.Collections.Generic;
using SonCephe.Map;
using SonCephe.Profile;
using SonCephe.Web.Ag;
using SonCephe.Web.Hareket;
using SonCephe.Web.Performans;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Ayar ekranı (AyarKaydi) ile oyunun ayarlarını eş tutar: kontrol (KontrolAyarlari), oyun ve ses (MacAyarlari), grafik, kare hızı, renk stili, titreşim. Maçta değişen de hesaba yazılır; oyuncunun tek ayar kaydı olur.
    /// Oturum kurulunca kendiliğinden bağlanır.
    /// </summary>
    public sealed class AyarKoprusu : ITik, IGrafikAyari
    {
        static AyarKoprusu s_Ben; readonly Oturum _o; readonly AyarModeli _m; bool _yaziyor; double _ts = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Baslat() { s_Ben = null; Oturum.Kuruldu -= Degisti; Oturum.Kuruldu += Degisti; }
        static void Degisti(Oturum o, bool acik) { if (s_Ben != null) s_Ben.Birak(); s_Ben = null; if (acik) try { s_Ben = new AyarKoprusu(o); } catch (Exception e) { Debug.LogException(e); } }

        AyarKoprusu(Oturum o)
        {
            _o = o; _m = new AyarModeli(o.Ayar, o.Uygulama); MacArayuzu.AyarlariBagla(); MacAyarlari.Grafik = this; o.Ayar.Degisti += Uygula; MacAyarlari.Degisti += MactanGeldi; KontrolAyarlari.Degisti += KontroldenGeldi; Uygula(); KareYonetici.Tikle(this, 2f);
        }
        void Birak() { _o.Ayar.Degisti -= Uygula; MacAyarlari.Degisti -= MactanGeldi; KontrolAyarlari.Degisti -= KontroldenGeldi; if (ReferenceEquals(MacAyarlari.Grafik, this)) MacAyarlari.Grafik = new GrafikAyarBagi(); KareYonetici.TikBirak(this); }

        // ---- kayıttan oyuna
        void Uygula()
        {
            if (_yaziyor) return; _yaziyor = true; try
            {
                var A = _o.Ayar; KurmaliDokun(A); HaritaKuzey(A); foreach (var p in MacAyarlari.Sozluk()) { if (!A.Var(p.Key)) continue; if (p.Value is bool b) MacAyarlari.Yaz(p.Key, A.Acik(p.Key, b)); else if (p.Value is float f) MacAyarlari.Yaz(p.Key, (float)A.Sayi(p.Key, f)); else { string s = A.Metin(p.Key); if (s.Length > 0) MacAyarlari.Yaz(p.Key, s); } }
                // kontrol kaydı yalnız ayar gerçekten yazılınca değişir; sürgü çekilirken her karede kaydedilmez
                if (A.Zaman > 0 && A.Zaman != _ts) { _ts = A.Zaman; KontrolAyarlari.HesaptanAl(Math.Max(A.Zaman, KontrolAyarlari.Ayar.ts + 1), JsonYaz.Yaz(A.Ham)); }
                int st = Array.IndexOf(AyarModeli.Stiller, _m.Secim("stil")); if (st >= 0 && st != RenkYonetici.StilNo) RenkYonetici.StilNo = st; float pr = (float)(_m.ParlakOran() * AyarModeli.ParlakBas); if (Mathf.Abs(pr - RenkYonetici.Parlaklik) > .0005f) RenkYonetici.Parlaklik = pr; Kalite(); ArayuzCizici.TitresimAcik = _m.Acik("vibrate"); GrafikYaz();
            }
            finally { _yaziyor = false; }
        }
        /// <summary>Bir kez: "Kurmalı Tüfek Atış Modu" Bırak'ta kalmış hesapta Dokun yapılır (tüfek parmak kalkana kadar ateş etmiyordu, geç ateş ediyor sanılıyordu). Sonra Bırak'ı seçen oyuncunun seçimi kalır.</summary>
        static void KurmaliDokun(AyarKaydi A)
        {
            const string K = "sc.kurAtes.dokun"; if (PlayerPrefs.GetInt(K, 0) == 1) return; if (A.Zaman > 0) { PlayerPrefs.SetInt(K, 1); PlayerPrefs.Save(); }
            if (A.Metin("kurAtes") == "birak") A.Yaz("kurAtes", "dokun"); if (MacAyarlari.Secim("kurAtes") == "birak") MacAyarlari.Yaz("kurAtes", "dokun");
        }
        /// <summary>Bir kez (158, web rotMap158): mini haritada kuzey hep yukarıda durur, ok oyuncunun baktığı yöne döner. Yalnız bellekte değişir: kayıt zamanı ilerlemez, hesaptaki daha yeni ayarın üstüne yazılmaz. Sonradan açan oyuncunun seçimi işaretle birlikte saklanır.</summary>
        static void HaritaKuzey(AyarKaydi A)
        {
            const string K = "rotMap158"; if (A.Acik(K)) return; A.Ham[K] = 1.0; if (A.Var("rotMap")) A.Ham["rotMap"] = false; MacAyarlari.Yaz("rotMap", false);
        }
        static void Kalite() { string k = MacAyarlari.Secim("sesKal"); SesHavuzu.Kalite = k == "dusuk" ? 0 : k == "asiri" ? 2 : 1; }

        // lobi ve savaşın düzeyi ve kare hızı ayrıdır (web gfxL/gfxS, fpsL/fpsS)
        bool _l; bool Lobi => !KareYonetici.Savas;
        void GrafikYaz() { _l = Lobi; var d = (GraphicsLevel)_m.Duzey(_l); int f = _m.Fps(_l); if (GraphicsManager.Level != d) GraphicsManager.Level = d; if (GraphicsManager.Fps != f) GraphicsManager.Fps = f; }
        public void Tik(float dt) { if (_l != Lobi) GrafikYaz(); }

        // ---- oyundan kayda
        void MactanGeldi(string ad) { if (ad == "sesKal") Kalite(); if (_yaziyor) return; foreach (var p in MacAyarlari.Sozluk()) if (p.Key == ad) { Yaz(() => _o.Ayar.Yaz(ad, p.Value is float f ? Math.Round(f, 3) : p.Value)); return; } }
        void KontroldenGeldi()
        {
            if (_yaziyor || !(SCJson.Parse(KontrolAyarlari.Ayar.Yaz()) is Dictionary<string, object> d)) return; foreach (var p in d) if (p.Key != "ts") _o.Ayar.Ham[p.Key] = p.Value; Yaz(_o.Ayar.Kaydet); ArayuzCizici.TitresimAcik = _m.Acik("vibrate");
        }
        void Yaz(Action f) { _yaziyor = true; try { f(); _ts = _o.Ayar.Zaman; } finally { _yaziyor = false; } }

        // ---- maç menüsünün grafik seçenekleri
        public string[] Duzeyler => GraphicsManager.Secenekler;
        public int Duzey { get => Mathf.Min(Mathf.Max(0, _m.Duzey(Lobi) - 1), DuzeySiniri); set => _m.DuzeySec(Lobi, (int)GraphicsManager.SecenekDuzeyi(value, GraphicsManager.Recommended())); }
        public int DuzeySiniri => Mathf.Clamp(AyarModeli.Sinir(Fps) - 1, 0, Duzeyler.Length - 1);
        public IReadOnlyList<int> FpsSecenekleri => _m.FpsListesi();
        public int Fps { get => _m.Fps(Lobi); set => _m.FpsSec(Lobi, value); }
    }
}
