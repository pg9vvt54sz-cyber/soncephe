using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SonCephe.Web.Oyun
{
    /// <summary>
    /// Telefonda olan biteni anlatan küçük kayıt: atılan adımlar ve hatalar. Unity'den bağımsızdır, her iş parçacığından yazılabilir; bellekte sınırlı yer tutar. Yinelenen hata bir kez yazılır, sayısı artar.
    /// </summary>
    public sealed class HataKaydi
    {
        /// <summary>İlk hatalar asıl nedeni gösterir: onlar hiç silinmez, ortadakiler düşer.</summary>
        public const int EnCok = 60, IlkKalan = 20, AdimEnCok = 40, YiginSatiri = 14, YaziEnCok = 1200;
        sealed class Girdi { public double sn; public string tur, yazi, yigin; public int adet = 1; }
        readonly object _kilit = new object(); readonly List<Girdi> _l = new List<Girdi>(); readonly List<string> _adim = new List<string>(); int _atilan, _sayi, _surum; string _son = "";

        /// <summary>Yinelenenler dahil hata sayısı.</summary>
        public int Sayi { get { lock (_kilit) return _sayi; } }
        /// <summary>Yeni hata ya da adımda artar, yinelenende artmaz: dosya boş yere yazılmaz.</summary>
        public int Surum { get { lock (_kilit) return _surum; } }
        public string SonAdim { get { lock (_kilit) return _son; } }

        /// <summary>Hata ekler; aynı yazı ve yığın varsa yalnız sayısını artırır (false).</summary>
        public bool Ekle(double sn, string tur, string yazi, string yigin)
        {
            yazi = Kis(yazi ?? "", YaziEnCok); yigin = Yigin(yigin); lock (_kilit)
            {
                _sayi++; for (int i = _l.Count - 1; i >= 0; i--) { var g = _l[i]; if (g.yazi == yazi && g.yigin == yigin && g.tur == tur) { g.adet++; return false; } }
                if (_l.Count >= EnCok) { _l.RemoveAt(IlkKalan); _atilan++; } _surum++; _l.Add(new Girdi { sn = sn, tur = tur, yazi = yazi, yigin = yigin }); return true;
            }
        }
        /// <summary>Atılan adım (yükleniyor, lobi, oyun …); art arda aynısı bir kez yazılır.</summary>
        public bool Adim(double sn, string yazi)
        {
            if (string.IsNullOrEmpty(yazi)) return false; lock (_kilit) { if (_son == yazi) return false; _son = yazi; _surum++; if (_adim.Count >= AdimEnCok) _adim.RemoveAt(0); _adim.Add(Sn(sn) + " " + yazi); return true; }
        }

        /// <summary>Paylaşılacak yazı. bas: cihaz bilgisi; onceki: önceki oturumdan kalan kayıt (boş olabilir).</summary>
        public string Metin(string bas, string onceki)
        {
            var s = new StringBuilder(4096); s.Append("SON CEPHE hata kaydı\n").Append(bas).Append('\n'); lock (_kilit)
            {
                s.Append("\n— Adımlar\n"); foreach (var a in _adim) s.Append(a).Append('\n'); s.Append("\n— Hatalar: ").Append(_sayi).Append('\n');
                for (int i = 0; i < _l.Count; i++) { var g = _l[i]; if (i == IlkKalan && _atilan > 0) s.Append("… ").Append(_atilan).Append(" ayrı hata atlandı …\n"); s.Append(Sn(g.sn)).Append(" [").Append(g.tur).Append(']'); if (g.adet > 1) s.Append(" ×").Append(g.adet); s.Append(' ').Append(g.yazi).Append('\n'); if (g.yigin.Length > 0) s.Append(g.yigin).Append('\n'); }
            }
            if (!string.IsNullOrEmpty(onceki)) s.Append("\n===== Önceki açılış =====\n").Append(onceki); return s.ToString();
        }
        /// <summary>Ekranda gösterilecek kısa hâli: son hata.</summary>
        public string SonHata { get { lock (_kilit) return _l.Count == 0 ? "" : _l[_l.Count - 1].yazi; } }

        // ---- oturum dosyası: uygulama açıkken "on", arka plandayken "arka", kapanınca "kapandi"; ikinci satır son adım
        public static string OturumYaz(string hal, string adim) => hal + "\n" + adim;
        /// <summary>Önceki açılış ön plandayken mi bitti (çökme ya da sistemin belleği yetmediği için kapatması)?</summary>
        public static bool Yarida(string oturum, out string adim) { adim = ""; if (string.IsNullOrEmpty(oturum)) return false; int i = oturum.IndexOf('\n'); string h = i < 0 ? oturum : oturum.Substring(0, i); if (i >= 0) adim = oturum.Substring(i + 1).Trim(); return h.Trim() == "on"; }

        static string Sn(double s) => s.ToString("0.0", CultureInfo.InvariantCulture); static string Kis(string s, int n) => s.Length > n ? s.Substring(0, n) + "…" : s;
        static string Yigin(string s)
        {
            if (string.IsNullOrEmpty(s)) return ""; int n = 0, i = 0; while (i < s.Length && n < YiginSatiri) { int j = s.IndexOf('\n', i); if (j < 0) { i = s.Length; break; } i = j + 1; n++; } return Kis(s.Substring(0, i).TrimEnd(), 3000);
        }
    }
}
