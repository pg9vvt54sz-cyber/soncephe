using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SonCephe.Web.Ag
{
    /// <summary>Bir kipteki rütbe ve sayılar. Kipler: tekli, ikili, manga ve birinci şahıs için sonuna 1.</summary>
    public sealed class ModRutbesi
    {
        public int Puan, Kademe, EnIyi, Mac, Galibiyet, Oldurme, Olum, Sira;
        public double Hasar;
        internal static ModRutbesi Coz(JsonDeger m) => new ModRutbesi
        {
            Puan = m["kp"].Tam(), Kademe = m["kn"].Tam(), EnIyi = m["en"].Tam(), Mac = m["mac"].Tam(), Galibiyet = m["win"].Tam(), Oldurme = m["kill"].Tam(), Olum = m["olum"].Tam(), Hasar = m["dmg"].Sayi(), Sira = m["sira"].Tam()
        };
        internal static Dictionary<string, ModRutbesi> Hepsi(JsonDeger d)
        {
            var o = new Dictionary<string, ModRutbesi>();
            foreach (var m in d) o[m.Ad] = Coz(m);
            return o;
        }
    }

    public sealed class SiralamaSatiri
    {
        /// <summary>Mac, Galibiyet ve Kd yalnız Gizli değilse gelir.</summary>
        public int Sira, Puan, Kademe, Mac, Galibiyet;
        public double Kd;
        /// <summary>Oyuncu istatistiğini gizledi: sunucu maç, galibiyet ve K/D göndermez.</summary>
        public bool Gizli;
        public string Mod;
        public OyuncuOzet Kisi;
        internal static SiralamaSatiri Coz(JsonDeger o) => o.Tur != JsonTur.Nesne ? null : new SiralamaSatiri
        {
            Sira = o["s"].Tam(), Puan = o["kp"].Tam(), Kademe = o["kn"].Tam(), Mac = o["mac"].Tam(), Kd = o["kd"].Sayi(), Galibiyet = o["win"].Tam(), Gizli = !o["kd"].Var, Mod = o["md"].Metin(), Kisi = OyuncuOzet.Coz(o)
        };
    }

    public sealed class Siralama { public string Mod; public int Sezon, Toplam; public SiralamaSatiri[] Satirlar; public SiralamaSatiri Ben; }

    /// <summary>Rütbe bildirimi: Fatih'e çıkış, düşüş ya da yeni sezon.</summary>
    public sealed class RutbeOlayi { public bool YeniSezon; public int Sezon, EskiKademe, YeniKademe, Puan; public string Mod, AcilanCerceve; }

    /// <summary>Rütbe, sezon, sıralama ve çerçeve seçimi (web/rutbe.js, sunucu/rank.js). Ad ve eşikler <see cref="SonCephe.Web.Ag.Kademe"/> içindedir.</summary>
    public sealed class Rutbe
    {
        readonly AgBaglanti ag;
        readonly Hesap hesap;
        public int SezonNo { get; private set; }
        public double SezonBaslangic { get; private set; }
        public double SezonBitis { get; private set; }
        /// <summary>Fatih olmak için sıralamada gereken yer.</summary>
        public int FatihSayisi { get; private set; }
        public int EnIyiKademe { get; private set; }
        public int EnYuksek { get; private set; }
        public int SezonEnYuksek { get; private set; }
        public string AnaMod { get; private set; } = "";
        public Dictionary<string, ModRutbesi> Modlar { get; private set; } = new Dictionary<string, ModRutbesi>();
        /// <summary>Geçmiş sezonlar (sunucunun kaydı).</summary>
        public List<object> GecmisSezonlar { get; private set; } = new List<object>();
        public event Action Degisti;
        public event Action<RutbeOlayi> Olay;

        internal Rutbe(AgBaglanti ag, Hesap h)
        {
            this.ag = ag; hesap = h;
            ag.Dinle("rk", m =>
            {
                bool sezon = m["k"].Esit("sezon");
                Olay?.Invoke(new RutbeOlayi { YeniSezon = sezon, Sezon = m["no"].Tam(), EskiKademe = m["kn0"].Tam(), YeniKademe = m["kn1"].Tam(), Puan = m["kp"].Tam(), Mod = m["rm"].Metin(), AcilanCerceve = m["cy"].Metin(null) });
                Yenile().Unut(ag.Gunluk);
            });
        }

        public async Task Yenile()
        {
            var d = await ag.Istek(Ileti.Yeni("rk").Ek("is", "al"));
            var s = d["sezon"];
            SezonNo = s["no"].Tam(); SezonBaslangic = s["bas"].Sayi(); SezonBitis = s["bit"].Sayi(); FatihSayisi = s["fatih"].Tam();
            EnIyiKademe = d["kn"].Tam(); EnYuksek = d["en"].Tam(); SezonEnYuksek = d["sen"].Tam(); AnaMod = d["ana"].Metin();
            Modlar = ModRutbesi.Hepsi(d["m"]);
            GecmisSezonlar = d["gs"].Kopya() as List<object> ?? new List<object>();
            var p = hesap.Profil;
            if (d["cv"].Var) p.SezonCercevesiYaz(d["cv"]);
            p.CerceveYaz(d["cr"].Metin());
            if (d["kn"].Var) p.Ham["kn"] = (double)EnIyiKademe;   // sıralamayla gelen Geçilmez hemen görünür
            Degisti?.Invoke();
        }

        /// <param name="mod">Kip, "genel" ya da "genel1" (birinci şahıs).</param>
        /// <param name="sezon">0: güncel sezon.</param>
        public async Task<Siralama> SiralamaAl(string mod, int sezon = 0)
        {
            var i = Ileti.Yeni("rk").Ek("is", "sira").Ek("mod", mod);
            if (sezon > 0) i.Ek("sz", sezon);
            var d = await ag.Istek(i);
            return new Siralama { Mod = d["mod"].Metin(), Sezon = d["sz"].Tam(), Toplam = d["top"].Tam(), Satirlar = d["L"].Liste(SiralamaSatiri.Coz), Ben = SiralamaSatiri.Coz(d["ben"]) };
        }

        /// <param name="c">"" otomatik, "yok" çerçevesiz ya da açılmış çerçevenin kodu.</param>
        public async Task CerceveSec(string c)
        {
            var d = await ag.Istek(Ileti.Yeni("rk").Ek("is", "cer").Ek("c", c));
            hesap.Profil.CerceveYaz(d["cr"].Metin());
            Degisti?.Invoke();
        }
    }
}
