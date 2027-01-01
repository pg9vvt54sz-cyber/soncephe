using System;
using SonCephe.Web.Hareket;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SonCephe.Web.Surus
{
    /// <summary>
    /// Araçların bıraktığı duman ve izler (tank52.js tozlar, izBirak, hasarli; tarama83.js hasarli; arac.js dumanla). El freniyle kayan lastiğin izi, tozu ve soğuk egzoz web'de yoktur, Unity ekidir.
    /// </summary>
    internal static class AracEfekti
    {
        static readonly Color[] TOZ = { new Color(.62f, .47f, .32f), new Color(.70f, .55f, .39f), new Color(.55f, .42f, .29f) }, DUM = { new Color(.11f, .10f, .10f), new Color(.17f, .16f, .15f) }; static readonly Color CEgzoz = new Color(.42f, .42f, .44f), CLastik = new Color(.66f, .65f, .63f), CSurat = new Color(.64f, .58f, .49f);
        static float R(float a, float b) => Random.Range(a, b);
        // aracın kendi eksenindeki nokta (web x sol, z ileri) → Unity
        static Vector3 W(AracDurum d, float s, float c, float x, float y, float z) => new Vector3(-(float)(d.pos.x + x * c + z * s), (float)d.pos.y + y, (float)(d.pos.z - x * s + z * c));

        internal static void Kare(AracNesne v, ISurusDunyasi D, float dt, float u, bool surucu, bool ben, double simdi)
        {
            var E = SurusEfekt.Al(); if (E == null) return; var d = v.d; float s = (float)Math.Sin(d.yaw), c = (float)Math.Cos(d.yaw); Hasar(v, E, dt, u, s, c); if (d.bozuk || d.Hava) return;
            if (d.Siper) { if (u < 150f) Palet(v, D, E, dt, u, s, c, surucu); if (u < 110f && Math.Abs(d.paletV[0]) + Math.Abs(d.paletV[1]) > .05) { Iz(E, v.solUc, D, d, s, c, (float)TankSurus.IzX, -.3f, .2f, 1f); Iz(E, v.sagUc, D, d, s, c, -(float)TankSurus.IzX, -.3f, .2f, 1f); } return; }
            Surat(v, E, dt, u, s, c); if (d.Motor || u > 70f) { v.solUc.var_ = v.sagUc.var_ = false; return; } double kay = Math.Abs(d.vx * c - d.vz * s); bool ize = ben && !d.havada && Math.Abs(d.speed) > 4 && kay > 2.4;
            if (ize && d.olcu.tek.Length >= 4)
            {
                var a = d.olcu.tek[2]; float k = (float)d.olcu.olcek, x = Mathf.Abs((float)a[0]) * k, z = (float)a[2] * k, g = Mathf.Clamp01((float)(kay - 2.4) / 4f); Iz(E, v.solUc, D, d, s, c, x, z, .10f, .35f + g * .4f); Iz(E, v.sagUc, D, d, s, c, -x, z, .10f, .35f + g * .4f);
                if ((v.tozT -= dt) <= 0f) { v.tozT = .07f; E.Toz(W(d, s, c, R(-x, x), .12f, z), new Vector3(R(-.4f, .4f), R(.3f, .8f), R(-.4f, .4f)), .25f, .9f + g, R(.7f, 1.3f), .10f + g * .14f, CLastik); }
            }
            else v.solUc.var_ = v.sagUc.var_ = false;
            if (surucu && u < 40f && Math.Abs(d.speed) < 9 && (v.egzozT -= dt) <= 0f) { v.egzozT = .28f; E.Toz(W(d, s, c, (float)d.olcu.hx * .45f, (float)d.olcu.hgt * .17f, -(float)d.olcu.hz - .05f), new Vector3(s * .5f, .25f, -c * .5f), .05f, .32f, .7f, .07f, CEgzoz); }
        }
        // hızlı giden aracın arka tekerlerinden kalkan hafif toz
        static void Surat(AracNesne v, SurusEfekt E, float dt, float u, float s, float c)
        {
            var d = v.d; float h = Mathf.Abs((float)d.speed); if (h < 9f || d.havada || d.havaT > .1 || d.pos.y < -.1 || u > 90f || (v.surTozT -= dt) > 0f) return; v.surTozT = SurusEfekt.Az ? .16f : .09f; float g = Mathf.Clamp01((h - 9f) / 22f), x = d.Motor ? 0f : (float)d.olcu.hx * .72f, z = -(float)d.olcu.hz * .8f, ar = (v.surTozSag = !v.surTozSag) ? 1f : -1f;
            float q = Mathf.Sign((float)d.speed) * h * .16f; E.Toz(W(d, s, c, ar * x + R(-.12f, .12f), .12f, z), new Vector3(-s * q + R(-.5f, .5f), R(.35f, .9f), c * q + R(-.5f, .5f)), .22f + g * .16f, 1.1f + g * 1.2f, R(.7f, 1.25f), .05f + g * .09f, CSurat);
        }
        static void Iz(SurusEfekt E, YerIzleri.Uc uc, ISurusDunyasi D, AracDurum d, float s, float c, float x, float z, float yari, float koyu) => E.izler.Uzat(uc, D, d.pos.x + x * c + z * s, d.pos.y, d.pos.z - x * s + z * c, c, -s, yari, koyu);

        static void Palet(AracNesne v, ISurusDunyasi D, SurusEfekt E, float dt, float u, float s, float c, bool surucu)
        {
            var d = v.d; float yk = Mathf.Min(1f, 60f / Mathf.Max(20f, u)), eg = (float)Math.Sin(d.zx);
            for (int i = 0; i < 2; i++)
            {
                float h = (float)d.paletV[i], m = Mathf.Abs(h), ar = i == 0 ? 1f : -1f; if (m < .5f) continue; ref float t = ref i == 0 ? ref v.tozT : ref v.izT; if ((t -= dt * (.4f + m * .5f) * (.35f + .65f * yk)) > 0f) continue; t = .16f;
                float ger = h > 0f ? -1f : 1f, z = ger * R(1.7f, 2.3f), g = Mathf.Min(1f, m / 8f), q = ger * h * .10f; E.Toz(W(d, s, c, ar * R(.8f, 1.25f), R(.08f, .3f) - eg * z, z), new Vector3(-(s * q + R(-.4f, .4f)), R(.25f, .75f) + g * .4f, c * q + R(-.4f, .4f)), R(.28f, .5f) + g * .25f, R(.9f, 1.5f) + g * .7f, R(1.3f, 2.4f), .16f + g * .26f, TOZ[Random.Range(0, 3)]);
            }
            if (surucu && d.can > 0 && (v.egzozT -= dt) <= 0f)
            {
                float g = Mathf.Max(Mathf.Abs((float)d.guc), Mathf.Min(1f, Mathf.Abs((float)d.speed) / 9f)) + (d.tur || d.turU ? .6f : 0f), q = -R(.3f, .9f); v.egzozT = g > .3f ? .11f : .34f; var p = d.bil.makineli ? W(d, s, c, 1.04f + R(-.05f, .05f), .95f + eg * 3.2f, -3.2f) : W(d, s, c, R(-.08f, .08f), 1.5f + eg * 2.1f, -2.1f);
                E.Toz(p, new Vector3(-(s * q + R(-.15f, .15f)), R(.6f, 1.1f), c * q + R(-.15f, .15f)), .10f, .55f + g * .5f, R(.7f, 1.4f), .12f + g * .22f, DUM[Random.Range(0, 2)]);
            }
            // top ateşi: namlunun altından halka halinde toz kalkar
            if (d.geri > .9 && !d.bil.makineli && !v.topToz) { v.topToz = true; float a = (float)(d.yaw + d.ky); for (int i = 0; i < 16; i++) { float b = i / 16f * Mathf.PI * 2f, r = R(1.2f, 2f), sb = Mathf.Sin(b), cb = Mathf.Cos(b), x = (float)d.pos.x + Mathf.Sin(a) * 3.2f + sb * r, z = (float)d.pos.z + Mathf.Cos(a) * 3.2f + cb * r; E.Toz(new Vector3(-x, (float)D.Zemin(x, z, d.pos.y + 1) + .2f, z), new Vector3(-sb * R(1.5f, 3f), R(.2f, .7f), cb * R(1.5f, 3f)), .4f, R(1.2f, 2f), R(.9f, 1.7f), .3f, TOZ[i % 3]); } } else if (d.geri < .5) v.topToz = false;
        }

        static void Hasar(AracNesne v, SurusEfekt E, float dt, float u, float s, float c)
        {
            var d = v.d; if (d.bozuk && v.enkazSn < 0f) return; float o = d.canM > 0 ? (float)(d.can / d.canM) : 0f;
            if (d.Siper && !d.bozuk)
            {
                if (o > .62f) return; bool mg = d.bil.makineli; if (u > (mg ? 320f : 260f) || (v.dumanT -= dt) > 0f) return; v.dumanT = mg ? .16f + o * .22f : .2f + o * .25f; float r = mg ? .35f : .3f; E.KaraDuman(W(d, s, c, 0f, mg ? 2.25f : 1.9f, mg ? -.7f : -1.5f) + new Vector3(R(-r, r), 0f, R(-r, r))); return;
            }
            if (!d.bozuk || (v.enkazSn += dt) > 70f || (v.dumanT -= dt) > 0f) return; v.dumanT = .16f;
            if (d.Hava) { if (u < 160f) E.KaraDuman(W(d, s, c, 0f, (float)d.olcu.hgt * .7f, (float)d.olcu.len * .3f) + new Vector3(R(-.2f, .2f), 0f, R(-.2f, .2f))); }
            else if (u < 260f) { float k = Mathf.Clamp01((70f - v.enkazSn) / 10f), y = d.Siper ? 1.5f : (float)d.olcu.hgt * .55f; var p = W(d, s, c, R(-.4f, .4f), y, d.Siper ? -.5f : (float)d.olcu.hz * .45f); E.Duman(SurusGoz.Alev, p, R(.9f, 1.5f) * (.5f + k * .5f), .34f, new Color(1f, .62f, .28f), .4f, 1.6f, .85f * k, true); if (Random.value < .55f) E.KaraDuman(p + Vector3.up * .5f); }
        }
    }
}
