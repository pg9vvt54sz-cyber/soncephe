using System;
using System.Collections.Generic;

namespace Rehine
{
    /// <summary>Teröristlerin ve rehinelerin davranışı.</summary>
    public sealed partial class Mac
    {
        static readonly float[] TEPKI = { 1.05f, .7f, .45f }, SAPMA = { 3.4f, 2.3f, 1.5f }, KURSUN = { 9f, 12f, 15f };

        bool SisArada(V3 a, V3 b)
        {
            foreach (var s in alan) { if (s.tur != BombaTur.Sis) continue; V3 c = s.p + new V3(0, 1.3f, 0), d = b - a; float l = d.Kare, t = l < 1e-4f ? 0 : Mat.Kis(V3.Nokta(c - a, d) / l, 0, 1); if ((a + d * t - c).Boy < Kural.SIS_YARI) return true; }
            return false;
        }
        bool Goruyor(Kisi k, Kisi o, out float guc)
        {
            guc = 0; V3 a = Hareket.Goz(k.h), b = o.hal == Hal.Aracta ? arac.p + new V3(0, 1.6f, 0) : Hareket.Goz(o.h) + new V3(0, -.12f, 0); float d = V3.Uzaklik(a, b), gun = Kural.Gunduz(sure);
            // gece uzağı seçemezler; ateş eden, koşan, araçla gelen daha uzaktan görülür
            float men = 26 + 44 * gun; if (o.atisIzi > 0) men = Math.Max(men, 70); if (o.h.kosuyor) men *= 1.25f; if (o.h.durus == Durus.Egik) men *= .75f; if (o.h.durus == Durus.Yatik) men *= .5f; if (o.hal == Hal.Aracta) men = 60; if (k.farkinda >= 1) men *= 1.4f; if (d > men) return false;
            float aci = Math.Abs(Mat.AciFark(k.h.yaw, Mat.YawBul(b - a))); if (aci > (k.farkinda >= 1 ? 100 : 62) && d > 2.2f) return false; if (o.hal == Hal.Aracta ? h.Isin(a, (b - a).Birim, d - 3).var : !h.Gorur(a, b)) return false; if (SisArada(a, b)) return false;
            guc = (1.3f - d / men) * (aci < 25 ? 1.3f : 1); return true;
        }

        /// <summary>Duyulan ses: yakındakiler döner bakar, bazıları aramaya çıkar.</summary>
        void Ses(V3 p, float yari, int kim)
        {
            if (!Dost(kim)) return;
            foreach (var k in terorist)
            {
                if (k.hal == Hal.Olu || (k.farkinda >= 1 && sure - k.gorduAn < 3)) continue; float d = V3.Uzaklik(k.h.p, p); if (d > yari) continue; if (sure - k.gorduAn < 1.5f && k.suphe) continue;
                k.gorduAn = Math.Max(k.gorduAn, sure - 2f); k.sonYer = p + new V3((float)R(-3, 3), 0, (float)R(-3, 3)); k.suphe = true; k.farkinda = Math.Max(k.farkinda, .45f); k.karar = Math.Min(k.karar, (float)R(.5, 2.5));
            }
        }

        void Yapay(Kisi k, float dt)
        {
            int z = zorluk; k.bekle -= dt; k.atisIzi -= dt; k.karar -= dt; k.pus -= dt; k.iyiles -= dt;
            if (k.dolum > 0 && (k.dolum -= dt) <= 0) k.mermi[0] = 30;
            if ((k.algi -= dt) <= 0)
            {
                k.algi = .2f; Kisi en = null; float eg = 0; foreach (var o in asker) if ((o.hal == Hal.Saglam || o.hal == Hal.Aracta || (o.hal == Hal.Iniste && o.h.p.y < 12)) && Goruyor(k, o, out float gu) && gu > eg) { eg = gu; en = o; }
                if (en != null) { bool ilk = k.farkinda < 1; k.farkinda = Math.Min(1.2f, k.farkinda + .2f * (.6f + eg * 1.8f)); k.hedef = en.no; k.sonYer = en.h.p; k.gorduAn = sure; k.suphe = true; if (ilk && k.farkinda >= 1) { k.nisanla = TEPKI[z] * (float)R(.7, 1.3); k.sapma = 1.8f; Uyar(k); } }
                else { k.hedef = -1; if (sure - k.gorduAn > 12) { k.farkinda = Math.Max(0, k.farkinda - .06f); if (k.farkinda <= .1f && k.suphe) { k.suphe = false; k.yol.Clear(); if (k.gorev != Gorev.Devriye && V3.Uzaklik(k.h.p, k.yuva) > 1.2f) k.karar = (float)R(1, 4); } } }
            }
            bool gorur = k.hedef >= 0 && k.farkinda >= 1, sabit = k.gorev == Gorev.Pencere || k.gorev == Gorev.Cati; var gi = new Girdi { yaw = k.h.yaw, pitch = k.h.pitch }; float donus = 240;

            if (gorur)
            {
                var o = hepsi[k.hedef]; V3 a = Hareket.Goz(k.h), b = o.hal == Hal.Aracta ? arac.p + new V3(0, 1.4f, 0) : o.h.p + new V3(0, Kural.Boy(o.h.durus) * (o.h.durus == Durus.Yatik ? .45f : .66f), 0); V3 d = b - a; k.hedefYaw = Mat.YawBul(d); k.hedefPitch = Mat.PitchBul(d); k.sapma = Math.Max(.45f, k.sapma - dt * .55f); k.nisanla -= dt;
                float uz = d.Boy, fark = Math.Abs(Mat.AciFark(k.h.yaw, k.hedefYaw)); if (k.nisanla <= 0 && fark < 5 && k.dolum <= 0 && k.pus < .5f) Atesle(k, a, uz, z);
                if (k.karar <= 0)
                {
                    k.karar = (float)R(1.2, 3); int ne = r.Next(100);
                    if (!sabit && ne < 45 && g.Rastgele(r, k.h.p, 4.5f, out V3 p) && Math.Abs(p.y - k.h.p.y) < 1) Git(k, p, .8f); else if (!sabit && ne < 60 && uz > 14) Git(k, o.h.p, .9f); else if (sabit && ne < 25) k.pus = (float)R(.7, 1.6);
                    if (uz > 8 && uz < 30 && ne > 84) TeroristBomba(k, o.h.p, a);
                }
            }
            else if (k.suphe)
            {
                k.hedefPitch = 0; float gec = sure - k.gorduAn; if (k.yol.Count == 0) k.hedefYaw = Mat.YawBul(k.sonYer - k.h.p) + (gec > 5 ? Mat.Sin(sure * .8f + k.no) * 40 : 0);
                if (k.karar <= 0) { k.karar = (float)R(3, 7); V3 a = Hareket.Goz(k.h); float uz = V3.Uzaklik(a, k.sonYer); if (k.farkinda >= 1 && gec > 1.5f && gec < 8 && uz > 7 && uz < 26 && r.Next(100) < 35) TeroristBomba(k, k.sonYer, a); else if (!sabit && r.Next(100) < (k.gorev == Gorev.Muhafiz ? 12 : k.farkinda >= 1 ? 60 : 28)) Git(k, k.sonYer, .85f); }
            }
            else if (k.gorev == Gorev.Devriye) { if (k.yol.Count == 0 && k.karar <= 0) { k.karar = (float)R(2, 6); if (g.Rastgele(r, new V3(0, 0, 0), 95, out V3 p) && p.y < .4f) Git(k, p, .42f); } if (k.yol.Count == 0) k.hedefYaw = k.yuvaYaw + Mat.Sin(sure * .5f + k.no) * 60; donus = 120; k.hedefPitch = 0; }
            else
            {
                donus = 90; k.hedefPitch = k.gorev == Gorev.Cati ? -14 : k.gorev == Gorev.Pencere ? -6 : 0; if (V3.YatayUzaklik(k.h.p, k.yuva) > .8f) { if (k.yol.Count == 0 && k.karar <= 0) { k.karar = 5; Git(k, k.yuva, .5f); } }
                else if (k.gorev == Gorev.Nobet && k.karar <= 0 && k.yol.Count == 0) { k.karar = (float)R(6, 16); if (r.Next(2) == 0 && g.Rastgele(r, k.yuva, 3.5f, out V3 p) && Math.Abs(p.y - k.yuva.y) < .5f) { k.yuva = p; Git(k, p, .35f); } else k.yuvaYaw += r.Next(-90, 90); }
                if (k.yol.Count == 0) k.hedefYaw = k.yuvaYaw + Mat.Sin(sure * .45f + k.no * 1.7f) * 38;
            }
            // siper: eğilince pencere altına, korkuluk arkasına girer
            if (k.pus > 0 && (gorur || k.suphe)) gi.tus |= Tus.Egil; if (k.dolum > 0 && sabit) gi.tus |= Tus.Egil;
            float yy = k.hedefYaw;
            if (k.yol.Count > 0)
            {
                V3 d = k.yol[0] - k.h.p; if (d.YatayBoy < .35f) { k.yol.RemoveAt(0); k.takildi = 0; }
                else
                {
                    float yon = Mat.YawBul(d); if (!gorur) yy = yon; float f = Mat.AciFark(k.h.yaw, yon) * Mat.DER, hz = k.hizi; if (!gorur && Math.Abs(f) > 1.2f) hz *= .25f; gi.ix = (sbyte)(Mat.Sin(f) * 127 * hz); gi.iz = (sbyte)(Mat.Cos(f) * 127 * hz); if (hz > .84f && !gorur && Math.Abs(f) < .5f && k.gorev != Gorev.Muhafiz) gi.tus |= Tus.Kos;
                    if (k.h.v.YatayBoy < .4f) { k.takildi += dt; if (k.takildi > .8f && k.takildi < .8f + dt * 1.5f) gi.tus |= Tus.Zipla; if (k.takildi > 2) { k.yol.Clear(); k.takildi = 0; k.karar = 1; } } else k.takildi = Math.Max(0, k.takildi - dt);
                }
            }
            gi.yaw = Mat.AciYaklas(k.h.yaw, yy, donus * dt); gi.pitch = Mat.Yaklas(k.h.pitch, k.hedefPitch, 120 * dt); k.son = gi;
            if (gi.ix != 0 || gi.iz != 0 || gi.tus != 0 || k.h.v.Kare > .001f || !k.h.yerde || k.h.durus != Durus.Ayakta || k.h.kosuyor) Hareket.Adim(ref k.h, gi, h, dt); else { k.h.yaw = gi.yaw; k.h.pitch = gi.pitch; }
        }
        void Uyar(Kisi k) { foreach (var o in terorist) if (o != k && o.hal != Hal.Olu && !o.suphe && V3.Uzaklik(o.h.p, k.h.p) < 14) { o.suphe = true; o.sonYer = k.sonYer; o.gorduAn = Math.Max(o.gorduAn, sure - 2); o.farkinda = Math.Max(o.farkinda, .5f); o.karar = (float)R(.4, 2); } }
        void Git(Kisi k, V3 p, float hiz) { if (yolHakki <= 0) { k.karar = .15f; return; } yolHakki--; k.hizi = hiz; k.takildi = 0; if (!g.Yol(k.h.p, p, k.yol, 25000)) k.yol.Clear(); }

        void Atesle(Kisi k, V3 a, float uz, int z)
        {
            if (k.bekle > 0) return; if (k.mermi[0] <= 0) { k.dolum = 2.6f; Yay(OlayTur.Dolum, k.no, k.no, k.h.p); return; }
            if (k.seri <= 0) k.seri = r.Next(2, uz < 12 ? 8 : 5); k.mermi[0]--; k.seri--; k.bekle = k.seri > 0 ? .11f : (float)R(.45, 1.15) + uz * .008f; k.atisIzi = .12f;
            float hrk = hepsi[k.hedef].h.v.YatayBoy, gece = 1 + .35f * (1 - Kural.Gunduz(sure)), y = SAPMA[z] * k.sapma * gece * (1 + hrk * .09f + k.h.v.YatayBoy * .1f); double ac = R(0, 6.283), u = Math.Sqrt(r.NextDouble()) * y;
            V3 d = Mat.Yon(k.h.yaw + (float)(Math.Cos(ac) * u), k.h.pitch + (float)(Math.Sin(ac) * u) * .7f); V3 son = MermiIz(k, a, d, TSILAH, 0, KURSUN[z]); Yay(OlayTur.Ates, k.no, 255, a, son, 0);
        }
        static readonly Silah TSILAH = new Silah { hasar = 1, menzil = 160 };
        void TeroristBomba(Kisi k, V3 p, V3 a)
        {
            BombaTur t; if (k.bomba[2] > 0) t = BombaTur.Molotof; else if (k.bomba[0] > 0) t = BombaTur.El; else if (k.bomba[1] > 0) t = BombaTur.Sis; else return; if (Math.Abs(Mat.AciFark(k.h.yaw, Mat.YawBul(p - a))) > 25) return;
            float uz = V3.YatayUzaklik(a, p), hiz = Mat.Kis((float)Math.Sqrt(uz * 11f) * 1.12f, 8, 19), eg = Bomba.Egim(a, p, hiz); if (h.Isin(a, Mat.Yon(k.h.yaw, eg), 3.5f).var) return; foreach (var o in rehine) if (V3.Uzaklik(o.h.p, p) < 7 && t != BombaTur.Sis) return;
            k.bomba[(int)t]--; k.bekle = 1.1f; BombaAt(k, Mat.YawBul(p - a) + (float)R(-4, 4), eg - 9 + (float)R(-2, 2), t, hiz);
        }

        void RehineAdim(Kisi k, float dt)
        {
            if (k.hal != Hal.Saglam) return; k.karar -= dt; var gi = new Girdi { yaw = k.h.yaw };
            if (V3.YatayUzaklik(k.h.p, kurtarma) < Kural.KURTARMA_YARI) { Kurtar(k); return; }
            Kisi o = k.hedef >= 0 ? hepsi[k.hedef] : null; if (o == null || !(o.hal == Hal.Saglam || o.hal == Hal.Aracta)) { float en = 40; k.hedef = -1; foreach (var a in asker) if (a.hal == Hal.Saglam && V3.Uzaklik(a.h.p, k.h.p) < en) { en = V3.Uzaklik(a.h.p, k.h.p); k.hedef = a.no; } gi.tus |= Tus.Egil; }
            else
            {
                float uz = V3.Uzaklik(o.h.p, k.h.p);
                if (o.hal == Hal.Aracta && uz < 4.6f && 1 + yolcu.Count < Arac.KOLTUK) { yolcu.Add(k.no); k.hal = Hal.Aracta; k.yol.Clear(); Yay(OlayTur.Bindi, k.no, 255, arac.p); return; }
                if (k.karar <= 0 && uz > (o.hal == Hal.Aracta ? 2 : 2.8f) && yolHakki > 0) { yolHakki--; k.karar = uz > 15 ? 1.2f : .6f; g.Yol(k.h.p, o.h.p, k.yol, 60000); } if (uz < 2.2f && o.hal != Hal.Aracta) k.yol.Clear();
                if (o.h.durus != Durus.Ayakta && uz < 6) gi.tus |= Tus.Egil; if (uz > 6) gi.tus |= Tus.Kos;
            }
            if (k.yol.Count > 0)
            {
                V3 d = k.yol[0] - k.h.p; if (d.YatayBoy < .35f) k.yol.RemoveAt(0);
                else { float yon = Mat.YawBul(d); gi.yaw = Mat.AciYaklas(k.h.yaw, yon, 400 * dt); gi.iz = (sbyte)(Math.Abs(Mat.AciFark(gi.yaw, yon)) < 60 ? 110 : 30); if (k.h.v.YatayBoy < .4f) { if ((k.takildi += dt) > .7f) { gi.tus = Tus.Zipla; k.takildi = 0; } } else k.takildi = 0; }
            }
            Hareket.Adim(ref k.h, gi, h, dt);
        }
    }
}
