namespace SonCephe.Web.Arayuz
{
    /// <summary>Sayfaların tek açılış yeri: lobi düğmeleri, bildirimler ve sayfalar arası geçişler buradan geçer.</summary>
    public sealed partial class Oturum
    {
        /// <summary>Oyuncu numarası (sunucudaki gid).</summary>
        public string Ben => Istemci.Hesap.Bilgi.Gid;

        /// <summary>Adıyla sayfa açar. Açıksa öne getirir.</summary>
        public void Sayfa(string ad)
        {
            switch (ad)
            {
                case "harita": Tek(new HaritaEkrani()); break;
                case "oda": OdaAc(); break;
                case "uc": Tek(new UcEkrani()); break;
                case "envanter": Tek(new EnvanterEkrani()); break;
                case "karakter": Tek(new KarakterEkrani()); break;
                case "rutbe": Tek(new RutbeEkrani()); break;
                case "siralama": { var e = Tek(new RutbeEkrani()); e.Sekme("sira"); break; }
                case "rp": Tek(new RpEkrani()); break;
                case "arkadas": ArkadasAc("ark"); break;
                case "istekler": ArkadasAc("ist"); break;
                case "klan": Tek(new KlanEkrani()); break;
                case "indir": Tek(new IndirmelerEkrani()); break;
            }
        }
        /// <summary>Aynı türden sayfa zaten açıksa yenisi açılmaz.</summary>
        T Tek<T>(T e) where T : Ekran { var v = Y.Bul<T>(); if (v != null) return v; return Y.Ac(e); }

        /// <summary>Envanteri bu eşya seçili açar ("o.M416.6", "y.ust.x"); boşsa son bölüm.</summary>
        public void EnvanterAc(string hak) { var e = Y.Bul<EnvanterEkrani>(); if (e != null) Y.Kapat(e); e = new EnvanterEkrani(); e.Sec(hak); Y.Ac(e); }
        /// <summary>RP sayfasını bu ödülün önizlemesiyle açar.</summary>
        public void RpAc(string hak) { var e = Y.Bul<RpEkrani>(); if (e != null) Y.Kapat(e); Y.Ac(new RpEkrani { hedef = hak }); }
        /// <summary>Şans sandığı, verilen eşya seçili. Web'de olduğu gibi şimdilik kapalıdır (SANS_ACIK): lobide düğmesi yoktur.</summary>
        public void SansAc(string hak) { var e = Y.Bul<SansEkrani>(); if (e != null) Y.Kapat(e); Y.Ac(new SansEkrani { sec = hak ?? "" }); }
        /// <summary>Oyuncunun profil sayfası; kendi numaram kendi profilimi açar.</summary>
        public void ProfilAc(string gid) { }
        /// <summary>Oyuncu kartı: sıralamadan, arkadaş ve takım listesinden.</summary>
        public void KartAc(string gid) { var e = Y.Bul<OyuncuKartEkrani>(); if (e != null) Y.Kapat(e); Y.Ac(new OyuncuKartEkrani { gid = gid }); }
        /// <summary>Yazışma: "global" ya da arkadaş numarası.</summary>
        public void SohbetAc(string kanal) { var e = Y.Bul<SosyalEkrani>() ?? Y.Ac(new SosyalEkrani()); e.KanalAc(kanal); }
    }
}
