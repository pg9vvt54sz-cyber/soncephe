using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SonCephe.Map;

namespace SonCephe.Web.Ag
{
    /// <summary>Lobideki ya da son kaydı bilinen başka bir oyuncu (web/game.js cleanPub). Veri başkasından gelir: sınırlanır ve denetlenir.</summary>
    public sealed class LobiKisi
    {
        public string Gid = "", Ad = "", Takim, Cerceve = "", Ulke = "";
        public int Seviye = 1, Kademe, TakimBoyu;
        public bool Macta, Bilgisayar, Cevrimici, Eslesiyor, Izliyor;
        /// <summary>Oynadığı maç: kip ve harita; maçta değilse null.</summary>
        public string MacMod, MacHarita;
        public double MacBaslangic;
        internal readonly HashSet<string> Fr = new HashSet<string>(), Rd = new HashSet<string>(), Sl = new HashSet<string>(), Is = new HashSet<string>(), Inv = new HashSet<string>();

        internal static bool GidMi(string g)
        {
            if (g == null || g.Length != 9) return false;
            foreach (char c in g) if (c < '0' || c > '9') return false;
            return true;
        }
        internal static bool TakimMi(string s)
        {
            if (s == null || s.Length != 8) return false;
            foreach (char c in s) if (!(c >= 'a' && c <= 'z' || c >= '0' && c <= '9')) return false;
            return true;
        }
        internal static string UlkeDuz(string s) => s != null && s.Length == 2 && char.IsLetter(s[0]) && char.IsLetter(s[1]) ? s : "";

        static void Kume(HashSet<string> h, JsonDeger d, int en)
        {
            foreach (var x in d) { if (h.Count >= en) return; var g = x.Metin(); if (GidMi(g)) h.Add(g); }
        }

        internal static LobiKisi Coz(JsonDeger o, string uid)
        {
            string gid = o["gid"].Metin();
            if (!GidMi(gid) || uid != null && AgArac.GidOf(uid) != gid) return null; // numara kimliğe bağlı: taklit edilemez
            var k = new LobiKisi
            {
                Gid = gid, Ad = Profil.AdTemiz(o["n"].Metin()), Seviye = Math.Max(1, Math.Min(999, o["lv"].Tam(1))), Macta = o["st"].Esit("mac"),
                Kademe = SonCephe.Web.Ag.Kademe.Duz(o["kd"].Sayi()), Bilgisayar = o["pc"].Evet, TakimBoyu = Math.Max(0, Math.Min(4, o["od"].Tam())),
                Eslesiyor = o["es"].Evet, Izliyor = o["iz"].Evet, Ulke = UlkeDuz(o["ul"].Metin())
            };
            var cr = o["cr"].Metin();
            if (SonCephe.Web.Ag.Kademe.CerceveCoz(cr, out _, out _, out _)) k.Cerceve = cr;
            var sq = o["sq"].Metin(null);
            if (TakimMi(sq)) k.Takim = sq;
            var mc = o["mc"];
            if (mc.Adet >= 2 && Lobi.HaritaMi(mc[1].Metin())) { k.MacMod = mc[0].Metin(); k.MacHarita = mc[1].Metin(); k.MacBaslangic = mc[2].Sayi(); }
            Kume(k.Fr, o["fr"], 60); Kume(k.Rd, o["rd"], 60); Kume(k.Sl, o["sl"], 40); Kume(k.Is, o["is"], 40); Kume(k.Inv, o["inv"], 8);
            return k;
        }
    }

    /// <summary>Arama sonucu ve sıralamalarda kullanılan kısa oyuncu bilgisi.</summary>
    public sealed class OyuncuOzet
    {
        public string Gid, HesapAdi, Ad, Cerceve, Ulke;
        public int Seviye, Kademe;
        /// <summary>0 çevrimdışı, 1 lobide, 2 maçta (arama yanıtında 0/1).</summary>
        public int Cevrimici;
        /// <summary>Takımındaki kişi sayısı.</summary>
        public int TakimBoyu;
        internal static OyuncuOzet Coz(JsonDeger o) => new OyuncuOzet
        {
            Gid = o["gid"].Var ? o["gid"].Metin() : o["g"].Metin(), HesapAdi = o["ad"].Metin(), Ad = Profil.AdTemiz(o["n"].Metin()), Cerceve = o["cr"].Metin(),
            Ulke = LobiKisi.UlkeDuz(o["ul"].Metin()), Seviye = o["lv"].Tam(1), Kademe = SonCephe.Web.Ag.Kademe.Duz(o["kd"].Sayi()), Cevrimici = o["on"].Tam(), TakimBoyu = o["od"].Tam()
        };
    }

    /// <summary>
    /// Arkadaşlık. Listeler oyuncunun kendisindedir ve lobiye yayımlanır; iki taraf birbirinin listesinde olunca sunucu da onları arkadaş sayar.
    /// Kurallar web/game.js netChanged, sendReq, acceptReq, rejectReq ve removeFr ile aynıdır.
    /// </summary>
    public sealed class Arkadaslar
    {
        readonly AgBaglanti ag;
        readonly Hesap hesap;
        readonly IDepo yerel;
        readonly Dictionary<string, string> list = new Dictionary<string, string>(), giden = new Dictionary<string, string>(), red = new Dictionary<string, string>(), sil = new Dictionary<string, string>();
        readonly Dictionary<string, LobiKisi> pres = new Dictionary<string, LobiKisi>(), docs = new Dictionary<string, LobiKisi>();
        readonly List<string> gecici = new List<string>();
        string ben;

        /// <summary>Numara → ad.</summary>
        public IReadOnlyDictionary<string, string> Liste => list;
        public IReadOnlyDictionary<string, string> GidenIstekler => giden;
        /// <summary>Lobiye bağlı oyuncular (numara → bilgi).</summary>
        public IReadOnlyDictionary<string, LobiKisi> Cevrimici => pres;
        public int CevrimiciSayisi { get; private set; }
        public event Action Degisti;
        /// <summary>Oyuncuya gösterilecek kısa bildirim.</summary>
        public event Action<string> Bildirim;
        internal Action YayinGerek;
        internal Action<string> DavetSil;

        internal Arkadaslar(AgBaglanti ag, Hesap hesap, IDepo yerel) { this.ag = ag; this.hesap = hesap; this.yerel = yerel; }

        public LobiKisi Kisi(string gid) => pres.TryGetValue(gid, out var p) ? p : docs.TryGetValue(gid, out p) ? p : null;
        public bool Arkadas(string gid) => list.ContainsKey(gid);
        public bool IstekGitti(string gid) => giden.ContainsKey(gid);

        /// <summary>Bana gelen, yanıtlanmamış istekler.</summary>
        public void GelenIstekler(List<LobiKisi> l)
        {
            l.Clear();
            foreach (var v in docs.Values) if (!pres.ContainsKey(v.Gid) && Gelen(v)) l.Add(v);
            foreach (var v in pres.Values) if (Gelen(v)) l.Add(v);
        }
        bool Gelen(LobiKisi v) => v.Fr.Contains(ben) && !list.ContainsKey(v.Gid) && !red.ContainsKey(v.Gid) && !giden.ContainsKey(v.Gid) && !sil.ContainsKey(v.Gid);

        /// <returns>false: oyuncu bilinmiyor ya da kendimiz.</returns>
        public bool IstekYolla(string gid, string ad = null)
        {
            if (gid == ben || !LobiKisi.GidMi(gid)) return false;
            var v = Kisi(gid);
            if (v == null && ad == null) return false;
            ad = v != null ? v.Ad : Profil.AdTemiz(ad);
            if (v != null && v.Fr.Contains(ben)) { list[gid] = ad; giden.Remove(gid); Bildirim?.Invoke(ad + " artık arkadaşın"); }
            else { giden[gid] = ad; Bildirim?.Invoke("İstek gönderildi: " + ad); }
            red.Remove(gid);
            sil.Remove(gid);
            Kaydet();
            return true;
        }

        public void Kabul(string gid)
        {
            var v = Kisi(gid);
            list[gid] = v != null ? v.Ad : "Oyuncu";
            red.Remove(gid);
            sil.Remove(gid);
            Bildirim?.Invoke(list[gid] + " arkadaş listene eklendi");
            Kaydet();
        }

        public void Reddet(string gid) { var v = Kisi(gid); red.Remove(gid); red[gid] = v != null ? v.Ad : ""; Kaydet(); }

        public void Cikar(string gid)
        {
            if (list.TryGetValue(gid, out var ad)) { sil.Remove(gid); sil[gid] = ad; }
            list.Remove(gid);
            giden.Remove(gid);
            DavetSil?.Invoke(gid);
            Kaydet();
        }

        /// <summary>Kullanıcı adı ya da numarayla oyuncu arar.</summary>
        public async Task<OyuncuOzet> Bul(string q)
        {
            var d = await ag.Istek(Ileti.Yeni("ara").Ek("q", q));
            return d.Tur == JsonTur.Nesne ? OyuncuOzet.Coz(d) : null;
        }

        // ---------------------------------------------------------------- ağdan
        internal void Lobi(JsonDeger m, string uid)
        {
            pres.Clear();
            int n = 0;
            foreach (var p in m["peers"])
            {
                n++;
                string by = p["by"].Metin(null);
                if (by == uid) continue;
                var v = LobiKisi.Coz(p["presence"]["sc"], by);
                if (v != null && v.Gid != ben) { v.Cevrimici = true; pres[v.Gid] = v; }
            }
            CevrimiciSayisi = m["say"].Var ? m["say"].Tam() : n;
            Uzlas();
        }

        internal void Kayitlar(JsonDeger m, string uid)
        {
            docs.Clear();
            foreach (var d in m["docs"])
            {
                string id = d["id"].Metin();
                if (id == uid) continue;
                var v = LobiKisi.Coz(d["data"], id);
                if (v != null && v.Gid != ben) docs[v.Gid] = v;
            }
            Uzlas();
        }

        void Uzlas()
        {
            bool degisen = false;
            foreach (var v in docs.Values) if (!pres.ContainsKey(v.Gid)) degisen |= UzlasBir(v);
            foreach (var v in pres.Values) degisen |= UzlasBir(v);
            if (degisen) Kaydet(); else Degisti?.Invoke();
        }

        bool UzlasBir(LobiKisi v)
        {
            string g = v.Gid;
            bool d = false, beniTutuyor = v.Fr.Contains(ben);
            if (giden.ContainsKey(g))
            {
                if (beniTutuyor) { list[g] = v.Ad; giden.Remove(g); d = true; Bildirim?.Invoke(v.Ad + " arkadaşlık isteğini kabul etti"); }
                else if (v.Rd.Contains(ben)) { giden.Remove(g); d = true; Bildirim?.Invoke(v.Ad + " arkadaşlık isteğini reddetti"); }
            }
            // beni silen ya da açıkça reddeden kişi listemden sessizce düşer
            if (list.ContainsKey(g) && !beniTutuyor && (v.Sl.Contains(ben) || v.Rd.Contains(ben))) { list.Remove(g); DavetSil?.Invoke(g); d = true; }
            // sildiğim kişi beni listesinden düşürünce ya da yeni istek gönderince silindi işareti kalkar
            if (sil.ContainsKey(g) && (!beniTutuyor || v.Is.Contains(ben))) { sil.Remove(g); d = true; }
            if (list.TryGetValue(g, out var ad) && ad != v.Ad) { list[g] = v.Ad; d = true; }
            return d;
        }

        // ---------------------------------------------------------------- yayın ve kayıt
        List<object> Son(Dictionary<string, string> d, int en)
        {
            gecici.Clear();
            gecici.AddRange(d.Keys);
            var l = new List<object>();
            for (int i = Math.Max(0, gecici.Count - en); i < gecici.Count; i++) l.Add(gecici[i]);
            return l;
        }

        internal void Yayin(Dictionary<string, object> o)
        {
            var fr = new List<object>();
            foreach (var g in list.Keys) if (fr.Count < 60) fr.Add(g);
            foreach (var g in giden.Keys) if (fr.Count < 60) fr.Add(g);
            o["fr"] = fr;
            o["rd"] = Son(red, 60);
            o["sl"] = Son(sil, 40);
            o["is"] = Son(giden, 40);
        }

        static Dictionary<string, object> Paket(Dictionary<string, string> d)
        {
            var o = new Dictionary<string, object>();
            foreach (var k in d) o[k.Key] = new Dictionary<string, object> { ["n"] = k.Value };
            return o;
        }
        internal Dictionary<string, object> Yedek() => new Dictionary<string, object> { ["list"] = Paket(list), ["out"] = Paket(giden), ["red"] = Paket(red), ["sil"] = Paket(sil) };

        void Kaydet()
        {
            yerel.Yaz("sc_arkadas_" + ben, JsonYaz.Yaz(Yedek()));
            hesap.Profil.Isaretle(); // liste hesapla birlikte sunucuda da durur
            YayinGerek?.Invoke();
            Degisti?.Invoke();
        }

        static void Al(Dictionary<string, string> h, Dictionary<string, object> k, string ad)
        {
            if (!(k.TryGetValue(ad, out var o) && o is Dictionary<string, object> d)) return;
            foreach (var x in d) if (LobiKisi.GidMi(x.Key)) h[x.Key] = Profil.AdTemiz(x.Value is Dictionary<string, object> n && n.TryGetValue("n", out var a) ? a as string : "");
        }

        internal void Hosgeldin(string gid)
        {
            if (ben == gid) return;
            ben = gid;
            Sifirla();
            Dictionary<string, object> k = null;
            var s = yerel.Oku("sc_arkadas_" + gid);
            if (!string.IsNullOrEmpty(s)) { try { k = SCJson.Parse(s) as Dictionary<string, object>; } catch (Exception) { k = null; } }
            if (k != null) Yukle(k);
            if (list.Count == 0 && hesap.Profil.ArkadasYedek != null) Yukle(hesap.Profil.ArkadasYedek);
        }
        void Yukle(Dictionary<string, object> k) { Al(list, k, "list"); Al(giden, k, "out"); Al(red, k, "red"); Al(sil, k, "sil"); }

        void Sifirla() { list.Clear(); giden.Clear(); red.Clear(); sil.Clear(); pres.Clear(); docs.Clear(); }
        internal void Cikis() { ben = null; Sifirla(); Degisti?.Invoke(); }
        internal void Koptu() { pres.Clear(); CevrimiciSayisi = 0; Degisti?.Invoke(); }
    }
}
