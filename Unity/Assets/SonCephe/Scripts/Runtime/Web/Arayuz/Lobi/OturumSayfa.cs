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
                case "indir": Tek(new IndirmelerEkrani()); break;
            }
        }
        /// <summary>Aynı türden sayfa zaten açıksa yenisi açılmaz.</summary>
        T Tek<T>(T e) where T : Ekran { var v = Y.Bul<T>(); if (v != null) return v; return Y.Ac(e); }

        /// <summary>Oyuncunun profil sayfası; kendi numaram kendi profilimi açar.</summary>
        public void ProfilAc(string gid) { }
        /// <summary>Yazışma: "global" ya da arkadaş numarası.</summary>
        public void SohbetAc(string kanal) { }
    }
}
