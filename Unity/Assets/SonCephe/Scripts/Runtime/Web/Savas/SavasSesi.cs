using System.Collections.Generic;
using SonCephe.Web.Performans;
using SonCephe.Web.Ses;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>Silah sesleri (web/game.js atisKayit, atisSes, surguSes, reloadGun): kendi atışım, başkasının yakın ve uzak atışı, gecikmeli pompa ve sürgü. Kayıt adları bir kez kurulur; atışta bellek ayrılmaz.</summary>
    public sealed class SavasSesi
    {
        struct Bekleyen { public string silah; public Vector3 yer; public bool ben; public float t; }
        readonly List<Bekleyen> _b = new List<Bekleyen>(16); static readonly Dictionary<string, string[]> s_K = new Dictionary<string, string[]>();
        /// <summary>Elimdeki silah ve şarjörü: sürgü sesi çalacağı anda silah değiştiyse ses çıkmaz.</summary>
        public System.Func<string> Eldeki;

        // kendi kaydı olan silahlar: hız oynatması dar tutulur, uzaktan da aynı kayıt duyulur
        static bool OzSes(string id) => id != "R870" && id != "M1911" && id != "Fuzeatar";
        static float R(float a, float b) => Random.Range(a, b);
        static string Kayit(SilahBilgi g)
        {
            if (!s_K.TryGetValue(g.id, out var l)) { int n = Mathf.Max(1, g.cesit); l = new string[n]; for (int i = 0; i < n; i++) l[i] = i == 0 ? g.ses : g.ses + "_" + (i + 1); s_K[g.id] = l; } return l[l.Length == 1 ? 0 : Random.Range(0, l.Length)];
        }
        /// <summary>Kendi atışım. kalan: şarjörde kalan; büyük şarjörün son mermilerinde mekanik tık duyulur.</summary>
        public void Ben(SilahBilgi g, bool susturucu, int kalan, int sarjor)
        {
            SesCalar.Cal(Kayit(g), susturucu ? .2f : .75f, R(.95f, 1.05f) * (susturucu ? 1.35f : 1f)); if (kalan > 0) Surgu(g, default, true);
            if (sarjor > 9 && kalan < 6 && !susturucu) SesCalar.Cal("bos_tetik", .22f + (5 - kalan) * .04f, 1.15f);
        }
        /// <summary>Başkasının atışı.</summary>
        public void Uzak(SilahBilgi g, Vector3 namlu, bool susturucu)
        {
            var k = KareYonetici.Kamera; float d = k != null ? Vector3.Distance(namlu, k.transform.position) : 0f; bool oz = OzSes(g.id);
            if (d > 125f && !susturucu) { SesCalar.Cal(oz ? Kayit(g) : string.IsNullOrEmpty(g.sesUzak) ? "uzak_ates" : g.sesUzak, namlu, 1.1f, R(.92f, 1.08f), 460f, 26f); return; }
            SesCalar.Cal(Kayit(g), namlu, susturucu ? .25f : .9f, (oz ? R(.975f, 1.025f) : R(.93f, 1.05f)) * (susturucu ? 1.35f : 1f), susturucu ? 45f : 260f, 6f); if (d < 24f) Surgu(g, namlu, false);
        }
        void Surgu(SilahBilgi g, Vector3 yer, bool ben) { if (g.atis != "tek") return; _b.Add(new Bekleyen { silah = g.id, yer = yer, ben = ben, t = (g.parca > 1 ? .26f : .38f) / DolumEgrisi.SurguHizi(g) }); }
        /// <summary>Şarjör değiştirme sesi, klip süresine göre hızlanır.</summary>
        public static void Dolum(SilahBilgi g, float sure, Vector3? yer = null)
        {
            string ad = DolumAdi(g); var k = SesVeri.Bul(ad); float hiz = k != null && k.sn > 0f ? Mathf.Clamp(k.sn / Mathf.Max(.1f, sure), .75f, 1.5f) : 1f; if (yer.HasValue) SesCalar.Cal(ad, yer.Value, .7f, hiz, 26f, 3f); else SesCalar.Cal(ad, .75f, hiz);
        }
        static readonly Dictionary<string, string> s_D = new Dictionary<string, string>();
        static string DolumAdi(SilahBilgi g) { if (!s_D.TryGetValue(g.id, out var a)) s_D[g.id] = a = "sarjor_" + g.dolumSesi; return a; }

        public void Kare(float dt)
        {
            for (int i = _b.Count - 1; i >= 0; i--)
            {
                var b = _b[i]; b.t -= dt; if (b.t > 0f) { _b[i] = b; continue; } _b.RemoveAt(i); var g = SilahVeri.Bul(b.silah); if (g == null || b.ben && Eldeki != null && Eldeki() != b.silah) continue; string ad = g.parca > 1 ? "pompa" : "surgu";
                if (b.ben) SesCalar.Cal(ad, .42f, R(.97f, 1.03f)); else SesCalar.Cal(ad, b.yer, .5f, R(.97f, 1.03f), 26f, 2.5f);
            }
        }
        public void Temizle() => _b.Clear();
    }
}
