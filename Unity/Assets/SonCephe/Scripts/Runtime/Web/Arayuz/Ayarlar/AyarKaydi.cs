using System;
using System.Collections.Generic;
using SonCephe.Map;
using SonCephe.Web.Ag;

namespace SonCephe.Web.Arayuz
{
    /// <summary>
    /// Oyuncunun ayarları (web/game.js settings): web ile aynı ad ve biçim. Cihazda saklanır, hesapla birlikte sunucuda da durur; yeni olan geçerlidir.
    /// Bilinmeyen alanlar korunur: web istemcisinde yapılan bir ayar burada kaybolmaz.
    /// </summary>
    public sealed class AyarKaydi
    {
        const string Anahtar = "ayarlar"; readonly IArayuzCihaz cihaz; Profil profil;
        public Dictionary<string, object> Ham { get; private set; } = new Dictionary<string, object>();
        /// <summary>Bir ayar değişti ya da hesaptan yenisi geldi.</summary>
        public event Action Degisti;

        public AyarKaydi(IArayuzCihaz c) { cihaz = c; string s = c.Oku(Anahtar, ""); if (s.Length > 0) { try { Ham = SCJson.Parse(s) as Dictionary<string, object> ?? Ham; } catch (Exception) { } } }

        /// <summary>Hesap açıldı: hesaptaki ayar daha yeniyse alınır, cihazdaki yeniyse hesaba yazılır.</summary>
        public void Hesap(Profil p)
        {
            profil = p; if (p == null) return;
            if (p.Ayarlar != null && p.AyarZamani > Zaman) { Ham = new Dictionary<string, object>(p.Ayarlar); Ham["ts"] = p.AyarZamani; cihaz.Yaz(Anahtar, JsonYaz.Yaz(Ham)); Degisti?.Invoke(); }
            else if (Zaman > p.AyarZamani) p.AyarYaz(new Dictionary<string, object>(Ham));
        }
        public double Zaman => Sayi("ts");

        public object Al(string k) => Ham.TryGetValue(k, out var v) ? v : null;
        public bool Var(string k) => Ham.ContainsKey(k);
        public double Sayi(string k, double d = 0) { var v = Al(k); return v is double x ? x : v is int i ? i : v is long l ? l : d; }
        public bool Acik(string k, bool d = false) { var v = Al(k); return v is bool b ? b : v is double x ? x != 0 : d; }
        public string Metin(string k, string d = "") => Al(k) as string ?? d;
        public Dictionary<string, object> Nesne(string k) => Al(k) as Dictionary<string, object>;
        public List<string> Liste(string k) { var r = new List<string>(); if (Al(k) is List<object> l) foreach (var x in l) if (x is string s) r.Add(s); return r; }

        /// <summary>Sürgü çekilirken: hemen geçerli olur, bırakılınca <see cref="Kaydet"/> ile saklanır.</summary>
        public void Gecici(string k, object v) { Ham[k] = v; Degisti?.Invoke(); }
        /// <summary>Tek ayarı yazar ve kaydeder.</summary>
        public void Yaz(string k, object v) { Ham[k] = v; Kaydet(); }
        public void Yaz(string k, List<string> l) { var o = new List<object>(); foreach (var s in l) o.Add(s); Yaz(k, (object)o); }
        public void Kaydet() { Ham["ts"] = Math.Floor(AgSaat.Simdi); cihaz.Yaz(Anahtar, JsonYaz.Yaz(Ham)); if (profil != null) profil.AyarYaz(new Dictionary<string, object>(Ham)); Degisti?.Invoke(); }
    }

    public sealed partial class Oturum
    {
        AyarKaydi ayar;
        public AyarKaydi Ayar => ayar ??= new AyarKaydi(Y.Cihaz);
        void BaglanAyar(AgIstemci a) { a.Hesap.Degisti += () => { if (a == Istemci && a.Hesap.Bilgi != null) Ayar.Hesap(a.Profil); }; if (a.Hesap.Bilgi != null) Ayar.Hesap(a.Profil); }
    }
}
