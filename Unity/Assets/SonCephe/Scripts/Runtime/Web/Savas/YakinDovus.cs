using System;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    public enum Vurus { Yok, Sag, Sol, Agir, Cek, Bak, YumrukSag, YumrukSol }

    /// <summary>Bıçak (iki hafif, bir ağır, çekme, inceleme) ve yumruk sırası (web/game.js knife, bicakAdim, yumruk, yumrukAdim).</summary>
    public sealed class YakinDovus
    {
        // yumruk.js YUM
        public const double YumrukSagSn = .56, YumrukSagAn = .26, YumrukSolSn = .52, YumrukSolAn = .25; public const float YumrukErim = 1.75f;
        public Vurus Su { get; private set; } public double T { get; private set; } public double Sure { get; private set; }
        public Vurus Yumruk { get; private set; } public double YumrukT { get; private set; } public double YumrukSn { get; private set; }
        /// <summary>Önceki yumruk bitmeden yenisi başladıysa: oradan yumuşak geçilir.</summary>
        public Vurus OncekiYumruk { get; private set; } public double OncekiT { get; private set; }
        public double Bekleme { get; private set; } public double YumrukBekleme { get; private set; } /// <summary>Yumruktan sonra eller bir süre gardda kalır.</summary>
        public double Gard { get; private set; }
        /// <summary>İsabetin kameraya verdiği tepme (0–1, sn'de 3,2 söner).</summary>
        public double Isabet;
        bool _vurdu, _yVurdu, _sag, _ySag;
        /// <summary>agirCarpan: elde tutulan bıçağın sapla süresi çarpanı (tabloda agir). Dönüş: hangi vuruş başladı.</summary>
        public Vurus Vur(bool agir, float agirCarpan = 1f)
        {
            if (Bekleme > 0) return Vurus.Yok; var k = agir ? Vurus.Agir : (_sag = !_sag) ? Vurus.Sag : Vurus.Sol; double sn = SilahDegeri.Tam(Bilgi(k).sure) * (agir ? SilahDegeri.Tam(agirCarpan) : 1); Basla(k, sn); Bekleme = sn; return k;
        }
        public void Cek() { if (!(Bekleme > 0)) Basla(Vurus.Cek, Bilgi(Vurus.Cek).sure); }
        public bool Bak() { if (Bekleme > 0 || Su == Vurus.Bak) return false; Basla(Vurus.Bak, Bilgi(Vurus.Bak).sure); return true; }
        void Basla(Vurus k, double sn) { Su = k; T = 0; Sure = sn; _vurdu = false; }
        public Vurus YumrukAt()
        {
            if (YumrukBekleme > 0 || Bekleme > 0) return Vurus.Yok; _ySag = !_ySag; bool eski = Yumruk != Vurus.Yok && YumrukT > .2; OncekiYumruk = eski ? Yumruk : Vurus.Yok; OncekiT = YumrukT;
            Yumruk = _ySag ? Vurus.YumrukSag : Vurus.YumrukSol; YumrukT = 0; YumrukSn = _ySag ? YumrukSagSn : YumrukSolSn; YumrukBekleme = YumrukSn * .86; Gard = 1.5; _yVurdu = false; return Yumruk;
        }
        /// <summary>Son yumruk sağ eldendi; ağda her vuruşta değişen bit (yuB).</summary>
        public bool SonYumrukSag => _ySag;
        public void Birak() { Su = Yumruk = Vurus.Yok; Gard = 0; }
        /// <summary>Her karede. Dönüş: bu karede isabet anına gelen vuruş.</summary>
        public Vurus Kare(double dt)
        {
            var s = Vurus.Yok; Bekleme = Math.Max(0, Bekleme - dt); Isabet = Math.Max(0, Isabet - dt * 3.2); YumrukBekleme = Math.Max(0, YumrukBekleme - dt); Gard = Math.Max(0, Gard - dt);
            if (Su != Vurus.Yok) { T += dt / Sure; double an = Bilgi(Su).an; if (an > 0 && !_vurdu && T >= SilahDegeri.Tam((float)an)) { _vurdu = true; s = Su; } if (T >= 1) Su = Vurus.Yok; }
            if (Yumruk != Vurus.Yok) { YumrukT += dt / YumrukSn; if (!_yVurdu && YumrukT >= (Yumruk == Vurus.YumrukSag ? YumrukSagAn : YumrukSolAn)) { _yVurdu = true; s = Yumruk; } if (YumrukT >= 1) Yumruk = Vurus.Yok; }
            return s;
        }
        public static BicakVurus Bilgi(Vurus v) => SilahVeri.Bicak(v == Vurus.Sag ? "sag" : v == Vurus.Sol ? "sol" : v == Vurus.Agir ? "agir" : v == Vurus.Cek ? "cek" : "bak");
        /// <summary>Vuruş bu kişiye erer mi; uzaklik: yatay uzaklık (en yakını seçilir). yon: bakışın yatay birim yönü.</summary>
        public static bool Erer(Vurus v, Vector3 ben, Vector3 yon, Vector3 o, float enYakin, out float uzaklik)
        {
            bool y = v == Vurus.YumrukSag || v == Vurus.YumrukSol; double x = (double)o.x - ben.x, z = (double)o.z - ben.z, L = Math.Sqrt(x * x + z * z); uzaklik = (float)L;
            if (Math.Abs(o.y - ben.y) > (y ? 1.6f : 1.9f) || L >= enYakin) return false; if (L < (y ? .45 : .5)) return true;
            return (x * yon.x + z * yon.z) / L > (y ? .55 : v == Vurus.Agir ? .7 : .45);
        }
        /// <summary>Saplamanın süresi bıçağa göre uzar ya da kısalır (web/bicak.js BICAK.agir).</summary>
        public static float AgirCarpan(string tur) => tur == "karambit" ? .92f : tur == "kelebek" ? .95f : tur == "pala" ? 1.12f : 1f;
        public static float Erim(Vurus v) => v == Vurus.YumrukSag || v == Vurus.YumrukSol ? YumrukErim : Bilgi(v).erim;
        /// <summary>Çevrim dışı hasar; çevrim içinde sunucu kendi sayısını uygular.</summary>
        public static float Hasar(Vurus v) => v == Vurus.Agir ? 105f : v == Vurus.Sag || v == Vurus.Sol ? 60f : SilahVeri.Kural.yumrukHasar;
    }
}
