using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>Şarjör değiştirmenin evreleri (web/kavrama.js sarjorEgri, cekme, surgu, kurmaKolu). Birinci ve üçüncü şahıs aynı eğriyi kullanır. Konumlar Unity silah uzayındadır.</summary>
    public struct DolumEgrisi
    {
        /// <summary>a: sol el kundaktan şarjöre · d: şarjörün çıkma payı · k: elin kemere gitme payı.</summary>
        public float a, d, k; /// <summary>Şarjör görünür · silahta takılı · fişek elde.</summary>
        public bool gor, tak, fisek;
        public static float Yum(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3f - 2f * x); }

        /// <summary>Tek tek dolan silahta girecek fişeğin tam dolum süresindeki payı.</summary>
        public static float Pay(int fisek, int sarjor) => .35f + .65f * Mathf.Min(1f, fisek / (float)Mathf.Max(1, sarjor));
        /// <summary>t: 0–1 · fisek: tek tek dolan silahta girecek fişek (0: dolu takım).</summary>
        public static DolumEgrisi Al(SilahBilgi g, float t, int fisek = 0)
        {
            var o = new DolumEgrisi { gor = true, tak = true }; string tip = g.ustenDolum ? "mermi" : Tip(g.tur);
            if (tip == "fisek" || tip == "mermi")
            {   // her fişek: kemer → yükleme ağzı → içeri
                int N = tip == "mermi" ? 5 : 4; float h = fisek > 0 ? 1f / Pay(fisek, g.sarjor) : 1f, b = .06f * h, e = .08f * h; if (fisek > 0 && fisek < N) N = fisek; // kısa dolumda el kundaktan aynı hızda gider gelir
                float u = Mathf.Clamp((t - b) / (1f - b - e), 0f, .9999f) * N, s = u % 1f; int i = (int)u; o.a = Yum(0f, .12f * h, t) * (1f - Yum(1f - e, 1f, t));
                o.k = (i == 0 ? Yum(0f, .34f, s) : 1f) * (1f - Yum(.42f, .74f, s)); if (i > 0 && s < .3f) o.k = Yum(0f, .28f, s); o.d = 1f - Yum(.72f, .92f, s); o.fisek = s > .36f && s < .93f && t > b && t < 1f - e; o.tak = false; return o;
            }
            o.a = Yum(.02f, .15f, t) * (1f - Yum(.8f, .93f, t)); o.d = Yum(.18f, .3f, t) * (1f - Yum(.64f, .75f, t)); o.k = Yum(.26f, .42f, t) * (1f - Yum(.5f, .66f, t)); o.tak = t < .18f || t > .75f; o.gor = !(t > .39f && t < .53f); return o;
        }
        static string Tip(string tur) { var p = TutusVeri.Profil(tur); return p != null && !string.IsNullOrEmpty(p.sarjor) ? p.sarjor : "kutu"; }

        /// <summary>Şarjörün çıkma yönü.</summary>
        public static Vector3 Cekme(SilahBilgi g, float d) =>
            g.Tabanca ? new Vector3(0f, -.115f * d, -.041f * d) : g.ustenDolum ? new Vector3(-.012f * d, .055f * d, -.01f * d) : g.tur == "pompali" ? new Vector3(0f, -.05f * d, 0f) : g.tur == "agir" ? new Vector3(-.05f * d, -.12f * d, 0f) : new Vector3(0f, -.15f * d, 0f);

        /// <summary>Sürgülü tüfek: atıştan t sn sonra sağ el kabzadan sürgü topuzuna gider, geri çeker, iter ve döner. false: el kabzada.</summary>
        /// <summary>Sürgü hareketi ve sesi sonraki atıştan önce biter: atış arası kısaysa o kadar hızlanır.</summary>
        public static float SurguHizi(SilahBilgi g) => g.atis == "tek" && g.aralik > 0f ? Mathf.Max(1f, 1.05f / g.aralik) : 1f;
        public static bool Surgu(SilahBilgi g, float t, out Vector3 v)
        {
            t *= SurguHizi(g); v = Vector3.zero; if (!g.surguVar || !(t < .98f)) return false; float a = Yum(.1f, .3f, t) * (1f - Yum(.74f, .96f, t)), k = Yum(.3f, .37f, t) * (1f - Yum(.66f, .73f, t)), c = Yum(.37f, .5f, t) * (1f - Yum(.52f, .65f, t)); if (a < .002f) return false;
            v = new Vector3((g.surgu.x + .028f - g.kabza.x) * a, (g.surgu.y - .012f - g.kabza.y) * a + .028f * k, (g.surgu.z - .012f - g.kabza.z) * a - .075f * c); return true;
        }

        /// <summary>Boş şarjör yenilenince kurma kolunu (tabancada sürgüyü) sol el çeker. pay 0: el işinde değil.</summary>
        public static float Kurma(SilahBilgi g, bool bostu, float t, out Vector3 yer)
        {
            yer = default; if (!bostu || t < .74f || g.kovanVar && (g.ustenDolum || g.parca > 1) || Tip(g.tur) == "fisek") return 0f; float w = Yum(.76f, .84f, t) * (1f - Yum(.93f, .995f, t)), c = Yum(.84f, .885f, t) * (1f - Yum(.895f, .925f, t));
            yer = g.Tabanca ? new Vector3(-.095f, g.kabza.y + .095f, g.kabza.z + .015f - c * .05f) : new Vector3(-.105f, g.kabza.y + .085f, g.kabza.z + .075f - c * .07f); return w;
        }
        /// <summary>Kurma kolunu tutan elin silah uzayındaki parmak yönü (web x'i ters).</summary>
        public static Vector3 KurmaParmak(bool tabanca) => tabanca ? new Vector3(.93f, -.32f, .18f).normalized : new Vector3(.93f, -.12f, .3f).normalized;
    }
}
