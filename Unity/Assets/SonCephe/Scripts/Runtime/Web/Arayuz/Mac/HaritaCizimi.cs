using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using SonCephe.Web.Oyun;
using UnityEngine;

namespace SonCephe.Web.Arayuz
{
    /// <summary>Haritanın kuşbakışı görüntüsü ve yer adları. x, z web eksenindedir (x = −Unity x). Harita kolu MacArayuzu.HaritaKoy ile verir.</summary>
    public sealed class HaritaBilgisi
    {
        public struct Ad { public string ad; public float x, z; /// <summary>Büyük haritada yalnız yakınlaşınca yazılır.</summary>
            public bool uzak; }
        /// <summary>Görüntünün adresi, doğu-batı genişliği ve kuzey-güney yarı boyu (m).</summary>
        public string resim; public float dunya = 100, yariZ = 50; public Ad[] adlar = Array.Empty<Ad>(); /// <summary>Evler: tür (0 ev, 1 büyük yapı), x, z, en, boy (m, web). Yakınlaşınca şekil olarak çizilir, bulanmaz.</summary>
        public float[] evler = Array.Empty<float>(); public Renk zemin = "#20241f"; /// <summary>Çanakkale 1915 yapıları (büyük haritada üstte yeniden çizilir).</summary>
        public HaritaYapilari.Yapi[] yapilar = Array.Empty<HaritaYapilari.Yapi>();
        public float YariX => dunya / 2;
        /// <summary>Haritanın dışındaki renk (web/game.js drawMap, haritalar.js zemin).</summary>
        public static Renk Zemin(string harita) { switch (harita) { case "ambar": return "#23282b"; case "egitim": return "#5f7446"; case "canakkale": return "#705f4a"; case "arena": return "rgb(52,118,150)"; default: return "#20241f"; } }
    }

    /// <summary>Haritada ve pusulada görünen, kısa ömürlü bilgiler: ses yönleri, "Düşman" işaretleri, yardım sandıkları, takım işaretleri.</summary>
    public sealed class MacHaritaDurumu
    {
        public enum IzTuru : byte { Mermi, Adim, Arac }
        /// <summary>aci: web'deki atan2(z, x) · x, z: yaklaşık yer (web).</summary>
        public sealed class Iz { public IzTuru tur; public float t = -99, aci, d, x, z, kx, kz; }
        public sealed class Dusman { public int no, goren; public Vector3 yer; public float t; }
        /// <summary>Haritada görünen rakip: ateş eden (atis) ya da oyuncunun gözüyle gördüğü kişi. gor: son görüldüğü an.</summary>
        public sealed class Adam { public int no; public Vector3 yer; public float gor = -99, atis = -99, sira; }
        public const float AtisSure = 4.5f, GorSure = 1.2f, AdamSonuk = .8f; public readonly List<Adam> adamlar = new List<Adam>();
        /// <summary>atis: ateş etti (4,5 sn görünür), değilse şu anda görülüyor. Yer her çağrıda yenilenir.</summary>
        public void AdamEkle(int no, Vector3 yer, float zaman, bool atis) { Adam a = null; for (int i = 0; i < adamlar.Count; i++) if (adamlar[i].no == no) a = adamlar[i]; if (a == null) adamlar.Add(a = new Adam { no = no }); a.yer = yer; if (atis) { if (zaman - a.sira > .45f) a.sira = zaman; a.atis = zaman; } else a.gor = zaman; }
        public static float AdamSolma(Adam a, float zaman) => Mathf.Clamp01(Mathf.Max(AtisSure - (zaman - a.atis), GorSure - (zaman - a.gor)) / AdamSonuk);
        public sealed class Sandik { public string id; public Vector3 yer; public float t; public bool yerde, bos; }
        public static readonly float[] Omur = { 1.6f, .9f, 1.1f }, Menzil = { 210, 25, 120 }; // gosterge.js OMUR, MES; adım PUBG Mobile'daki gibi 25 m (web 10)
        /// <summary>Nişangâhın çevresindeki ayak izleri ve büyük haritadaki ayak yalnız bu kadar yakında.</summary>
        public const float AdimYakin = 10;
        public const float DusmanSure = 8, DusmanSonuk = 1.4f; const int EnCok = 3; // dusman.js

        public readonly Iz[] izler = new Iz[24]; public readonly List<Dusman> dusmanlar = new List<Dusman>(); public readonly List<Sandik> sandiklar = new List<Sandik>();
        public HaritaBilgisi harita; readonly System.Random r = new System.Random(150);
        public MacHaritaDurumu() { for (int i = 0; i < izler.Length; i++) izler[i] = new Iz(); }
        public void Temizle() { foreach (var q in izler) q.t = -99; dusmanlar.Clear(); adamlar.Clear(); sandiklar.Clear(); }

        /// <summary>Duyulan ses: tam yeri değil, yaklaşık yönü kısa süre görünür.</summary>
        public void SesEkle(in SesIzi s, Vector3 ben, float zaman)
        {
            IzTuru tur = s.tur == "adim" ? IzTuru.Adim : s.tur == "arac" ? IzTuru.Arac : s.tur == "mermi" || s.tur == "silah" || s.tur == "atis" || s.tur == "patlama" ? IzTuru.Mermi : (IzTuru)255; if ((byte)tur == 255) return;
            float x = -s.konum.x, z = s.konum.z, dx = x + ben.x, dz = z - ben.z, d = Mathf.Sqrt(dx * dx + dz * dz); if (d > Menzil[(int)tur] || d < (tur == IzTuru.Adim ? .4f : 1.5f) || tur == IzTuru.Adim && Mathf.Abs(s.konum.y - ben.y) > 6) return;
            Iz bos = null, eski = izler[0]; float yak = tur == IzTuru.Arac ? 24 : 8; foreach (var q in izler) { if (q.t < eski.t) eski = q; if (zaman - q.t < Omur[(int)q.tur] && q.tur == tur && Mathf.Abs(q.kx - x) < yak && Mathf.Abs(q.kz - z) < yak) { if (zaman - q.t < .35f) return; bos = q; } }
            if (bos == null) bos = eski; float R(float b) => ((float)r.NextDouble() - .5f) * b; bos.tur = tur; bos.t = zaman; bos.aci = Mathf.Atan2(dz, dx) + R(.2f); bos.d = d; bos.x = x + R(26); bos.z = z + R(26); bos.kx = x; bos.kz = z;
        }
        /// <summary>Düşman o andaki yerine bir kez işaretlenir; gören başına en çok 3.</summary>
        public void DusmanEkle(int no, int goren, Vector3 yer, float zaman)
        {
            for (int i = dusmanlar.Count - 1; i >= 0; i--) if (dusmanlar[i].no == no) dusmanlar.RemoveAt(i); int n = 0, ilk = -1; for (int i = 0; i < dusmanlar.Count; i++) if (dusmanlar[i].goren == goren) { if (ilk < 0) ilk = i; n++; } if (n >= EnCok) dusmanlar.RemoveAt(ilk); dusmanlar.Add(new Dusman { no = no, goren = goren, yer = yer, t = zaman });
        }
        public void DusmanSil(int no) { for (int i = adamlar.Count - 1; i >= 0; i--) if (adamlar[i].no == no) adamlar.RemoveAt(i); for (int i = dusmanlar.Count - 1; i >= 0; i--) if (dusmanlar[i].no == no) dusmanlar.RemoveAt(i); }
        public void Eskit(float zaman) { for (int i = adamlar.Count - 1; i >= 0; i--) if (AdamSolma(adamlar[i], zaman) <= 0) adamlar.RemoveAt(i); for (int i = dusmanlar.Count - 1; i >= 0; i--) if (zaman - dusmanlar[i].t >= DusmanSure) dusmanlar.RemoveAt(i); }
        public static float Solma(float yas) => yas > DusmanSure - DusmanSonuk ? (DusmanSure - yas) / DusmanSonuk : 1;
    }

    /// <summary>Haritadaki yazılar için sabit sayıda yazı kutusu; her kare baştan dağıtılır, değişmeyen kutu iş yapmaz.</summary>
    public sealed class YaziHavuzu
    {
        readonly Dugum[] L; int n; const float En = 150, Boy = 30;
        public YaziHavuzu(int adet) { L = new Dugum[adet]; }
        /// <summary>Kutuları üst düğüme ekler (ekran kurulurken).</summary>
        public void Kur(Dugum ust, string golge = "0 0 2.5px rgba(0,0,0,.9),0 0 1.5px rgba(0,0,0,.9)") { for (int i = 0; i < L.Length; i++) { L[i] = Dugum.Yaz("", 12, Tip.B7, "#fff").Tek().YOrta().Lh(1).Mutlak(0, float.NaN, float.NaN, 0).En(En).Boy(Boy); if (golge != null) L[i].YGolge(golge); L[i].sonuk = true; ust.Ekle(L[i]); } }
        public void Bas() => n = 0;
        /// <summary>x, y: yazının ortası (üst düğümün pikseli).</summary>
        public void Koy(string s, float x, float y, float boy, Renk c)
        {
            if (n >= L.Length || L[0] == null) return; var d = L[n++]; d.Gorun(true); if (d.yaziBoy != boy) { d.yaziBoy = boy; d.renk = c; d.yazi[0].yazi = s; d.Tazele(); } else { d.YaziKoy(s); d.RenkKoy(c); } d.YerKoy(x - En / 2, y - Boy / 2);
        }
        public void Bit() { for (int i = n; i < L.Length; i++) if (L[i] != null) L[i].Gorun(false); }
    }

    /// <summary>
    /// İki haritanın ortak çizimi (web/game.js haritaIc, gosterge.js, bolgeciz.js, rota.js, dusman.js, drop.js, havan56.js, obus56.js, kale56ui.js). Harita görüntüsü ayrı düğümde kaydırılır, burası üstündeki şekilleri çizer.
    /// Birimler: mini haritada web tuvalinin 300 birimi, büyük haritada düğüm pikseli.
    /// </summary>
    public sealed class HaritaCizimi
    {
        /// <summary>px, pz: ortadaki yer (web) · sx, sz: birim/m · aci: haritanın dönüşü (radyan) · hw, hh: yarı en, boy (birim).</summary>
        public float px, pz, sx, sz, aci, hw, hh, yazi; public bool mm, simgeler = true; float s, c, k; Kalem K; YaziHavuzu Y; float olcek, ox, oy;
        public static readonly Renk[] Takim = { "#ffffff", "#1fe0c8", "#ff4d9d", "#4a8cff", "#b4f03c", "#c58bff", "#ff9a3c", "#ffd93b", "#d8dde3" };
        public static Renk TakimRengi(int no) => no >= 0 && no < Takim.Length ? Takim[no] : Takim[1];
        static readonly Renk Koyu = "rgba(8,12,16,.8)", Beyaz = Renk.Beyaz, Siyah = "#0b0d10", Yer = "#fff6d8";

        void P(float x, float z, out float X, out float Y_) { float a = (x - px) * sx, b = (z - pz) * sz; X = a * c - b * s; Y_ = a * s + b * c; }
        void Kenar(ref float X, ref float Z) { if (!mm) return; float L = Mathf.Sqrt(X * X + Z * Z), M = hw * 2 * .42f; if (L > M) { X *= M / L; Z *= M / L; } }
        void Yaz(string t, float X, float Z, float boy, Renk r) => Y.Koy(t, ox + X * olcek, oy + Z * olcek, boy * olcek, r);

        /// <summary>Şekilleri ağa, yazıları havuza yazar. merkez: düğümdeki orta nokta (px); birim: birim → px.</summary>
        public void Ciz(MacHud H, Kalem kalem, YaziHavuzu havuz, float merkezX, float merkezY, float birim)
        {
            K = kalem; Y = havuz; ox = merkezX; oy = merkezY; olcek = birim; s = Mathf.Sin(aci); c = Mathf.Cos(aci); k = mm ? 1 : .8f; Y.Bas(); K.KirpDaire(mm ? hw : Mathf.Sqrt(hw * hw + hh * hh) + 2); var D = H.D; var hd = H.HD; float zaman = H.Zaman; var ben = H.GorusYeri; float bx = -ben.x, bz = ben.z;
            if (!mm && hd.harita != null) { Evler(hd.harita.evler); Yapilar(hd.harita.yapilar); }
            if (hd.harita != null && (mm || simgeler)) { konan.Clear(); var A = hd.harita.adlar; for (int i = 0; i < A.Length; i++) { if (A[i].uzak && !mm && sx * 200 < yazi * 5) continue; if (mm && (13 * sx < 9 || (A[i].x - bx) * (A[i].x - bx) + (A[i].z - bz) * (A[i].z - bz) > 22500)) continue; P(A[i].x, A[i].z, out float X, out float Z); if (Mathf.Abs(X) < hw && Mathf.Abs(Z) < hh) { if (!mm) Ayir(A[i].ad, ref X, ref Z); Yaz(A[i].ad, X, Z, yazi, Yer); } } }
            Bolge(D, bx, bz); Kirmizi(H, D, zaman); Noktalar(D, false); Rota(D); Sandiklar(hd, zaman); Takimlar(H, D, hd, zaman, bx, bz); Noktalar(D, true); Adamlar(H, hd, zaman);
            if (mm || H.Haritada(ben)) { P(bx, bz, out float X, out float Z); Numara(X, Z, H.GorulenNo, D.yarali && !D.izliyor, mm ? 27 : 12, H.GorusYonu); } Dusmanlar(hd, zaman, bx, bz); K.Yer(0, 0); Y.Bit();
        }

        // büyük haritada üst üste binen adlar bir satır aşağı ya da yukarı kayar, kenardaki ad içeride kalır
        readonly List<Vector3> konan = new List<Vector3>(); static readonly float[] Kay = { 0, 1, -1, 2, -2 };
        void Ayir(string ad, ref float X, ref float Z)
        {
            float e = YaziOlcu.En(ad, Tip.B7, yazi) / 2 + 2, b = yazi * 1.08f, z0 = Z; X = Mathf.Clamp(X, -hw + e, hw - e); for (int d = 0; d < Kay.Length; d++) { Z = z0 + Kay[d] * b; bool bos = true; for (int i = 0; i < konan.Count && bos; i++) { var q = konan[i]; if (Mathf.Abs(q.x - X) < q.z + e && Mathf.Abs(q.y - Z) < b * .92f) bos = false; } if (bos) break; if (d == Kay.Length - 1) Z = z0; } konan.Add(new Vector3(X, Z, e));
        }

        /// <summary>Görüntünün pikseli ekranınkinden büyüdüğünde evler keskin kutular olarak görüntünün üstüne çizilir.</summary>
        void Evler(float[] E)
        {
            if (E.Length == 0 || sx < .3f) return; float f = Mathf.Clamp01((sx - .3f) / .15f), kn = Mathf.Clamp(.45f * sx, .6f, 1.6f); Renk ev = ((Renk)"#e06a4c").Alfa(f), cati = ((Renk)"#f08a68").Alfa(f), yapi = ((Renk)"#b9c1c8").Alfa(f), koyu = ((Renk)"#2a1c16").Alfa(.85f * f);
            for (int i = 0; i + 4 < E.Length; i += 5) { P(E[i + 1], E[i + 2], out float X, out float Z); float w = E[i + 3] * sx, h = E[i + 4] * sz; if (X + w < -hw || X > hw || Z + h < -hh || Z > hh) continue; float x0 = Mathf.Max(X, -hw), z0 = Mathf.Max(Z, -hh), x1 = Mathf.Min(X + w, hw), z1 = Mathf.Min(Z + h, hh); K.Dik(x0, z0, x1 - x0, z1 - z0, koyu); x0 = Mathf.Max(X + kn, -hw); z0 = Mathf.Max(Z + kn, -hh); x1 = Mathf.Min(X + w - kn, hw); z1 = Mathf.Min(Z + h - kn, hh); if (x1 <= x0 || z1 <= z0) continue; K.Dik(x0, z0, x1 - x0, z1 - z0, E[i] > .5f ? yapi : ev); if (E[i] > .5f) continue; float o = Mathf.Min(z1, Z + h * .5f); if (o > z0) K.Dik(x0, z0, x1 - x0, o - z0, cati); }
        }

        // web tuvali düğümün iki katı pikseldir: en küçük boy oradaki gibi kalır. Görüntü yeterince keskinken ve büyütme gerekmezken hiçbir şey çizilmez
        void Yapilar(HaritaYapilari.Yapi[] L)
        {
            if (L.Length == 0) return; float kw = sx * 2; bool keskin = sx > .9f; Renk cizgi = "rgba(38,28,20,.7)"; for (int i = 0; i < L.Length; i++)
            {
                ref var y = ref L[i]; float kat = HaritaYapilari.Kat(y.tur, kw); if (kat <= 1 && !keskin || kw < y.tur.enK) continue; P(y.x, y.z, out float X, out float Z); float w = y.tur.en * sx * kat, h = y.tur.boy * sz * kat, e = (h > 0 ? (w + h) * .5f : w) + .5f; if (Mathf.Abs(X) + e > hw || Mathf.Abs(Z) + e > hh) continue;
                if (h <= 0) { K.Daire(X, Z, w, y.tur.renk); continue; } K.Yer(X, Z, aci - y.yon); if (kat > 1) K.Dik(-w / 2 - .35f, -h / 2 - .35f, w + .7f, h + .7f, cizgi); K.Dik(-w / 2, -h / 2, w, h, y.tur.renk);
            }
            K.Yer(0, 0);
        }

        /// <summary>Rakipler: ateş edenin yeri kırmızı kişi simgesi ve genişleyen halkayla, görülen rakip yalnız simgeyle. Mini haritada çerçevenin dışında kalan ateş kenarda durur (yönü belli olur).</summary>
        void Adamlar(MacHud H, MacHaritaDurumu hd, float zaman)
        {
            var L = hd.adamlar; for (int i = 0; i < L.Count; i++)
            {
                var a = L[i]; float f = MacHaritaDurumu.AdamSolma(a, zaman); if (f <= 0) continue; bool ates = zaman - a.atis < MacHaritaDurumu.AtisSure; P(-a.yer.x, a.yer.z, out float X, out float Z); if (Disari(X, Z)) { if (!mm || !ates) continue; Kenar(ref X, ref Z); } float r = mm ? 13 : 6.5f; Renk kir = ((Renk)"#ff2a1c").Alfa(f), koyu = ((Renk)"rgba(20,6,4,.9)").Alfa(f), beyaz = Beyaz.Alfa(f);
                if (ates) { float t = zaman - a.sira; if (t < .9f) { float u = t / .9f; K.Cember(X, Z, r * (1.2f + 2.6f * u), r * .34f * (1 - .6f * u), ((Renk)"#ff5a2a").Alfa(f * (1 - u))); } }
                K.Daire(X, Z, r * 1.24f, koyu); K.Daire(X, Z, r * 1.08f, beyaz); K.Daire(X, Z, r * .92f, kir); K.Daire(X, Z - r * .3f, r * .28f, beyaz); K.Yer(X, Z, 0, r); K.Cokgen(Govde, beyaz); K.Yer(0, 0);
            }
        }
        static readonly float[] Govde = { -.44f, .56f, -.4f, .22f, -.22f, .06f, .22f, .06f, .4f, .22f, .44f, .56f };

        bool Disari(float X, float Z) => mm ? X * X + Z * Z > hw * hw * .94f : Mathf.Abs(X) > hw || Mathf.Abs(Z) > hh;

        // dışarısı mavi gölgeli, sıradaki daire beyaz, içeri girene kadar oyuncudan daireye kalın beyaz çizgi (bolgeciz.js harita)
        void Bolge(OyunDurumu D, float bx, float bz)
        {
            var b = D.bolge; if (!b.var) return; float q = mm ? 1 : .7f; P(-b.merkez.x, b.merkez.y, out float X, out float Z); float r = b.yaricap * sx, rz = b.yaricap * sz; Renk dis = "rgba(30,96,220,.26)"; if (mm) K.AlanDaire(X, Z, r, rz, false, dis); else K.KutuDisi(hw, hh, X, Z, r, rz, dis);
            Halka(X, Z, r, rz, "#2f8dff", 5 * q, q); if (b.sonrakiYaricap <= 0 && b.sonrakiMerkez == b.merkez) return;
            P(-b.sonrakiMerkez.x, b.sonrakiMerkez.y, out float hx, out float hz); float hr = Math.Max(1.5f, b.sonrakiYaricap * sx), hrz = Math.Max(1.5f, b.sonrakiYaricap * sz); Halka(hx, hz, hr, hrz, Beyaz, (mm ? 6.5f : 4.5f) * q, q); float dx = -b.sonrakiMerkez.x - bx, dz = b.sonrakiMerkez.y - bz, L = Mathf.Sqrt(dx * dx + dz * dz);
            if (L > b.sonrakiYaricap && bz < 5000) { P(bx, bz, out float x0, out float z0); float t = 1 - b.sonrakiYaricap / L, x1 = x0 + (hx - x0) * t, z1 = z0 + (hz - z0) * t; K.Cizgi(x0, z0, x1, z1, mm ? 10 : 6.4f * q, Koyu, true); K.Cizgi(x0, z0, x1, z1, mm ? 5.5f : 3.4f * q, Beyaz, true); }
        }
        void Halka(float X, float Z, float rx, float rz, Renk r, float w, float q) { K.Elips(X, Z, rx, rz, w + 3.4f * q, "rgba(6,10,18,.75)"); K.Elips(X, Z, rx, rz, w, r); }
        // kirmizi.js harita: yanıp sönen kırmızı alan
        void Kirmizi(MacHud H, OyunDurumu D, float zaman)
        {
            var v = D.kirmiziBolge; if (v.z > 0) { float n = .5f + .5f * Mathf.Sin(zaman * 5), q = mm ? 1 : .8f; P(-v.x, v.y, out float X, out float Z); float rx = Math.Max(3, v.z * sx), rz = Math.Max(3, v.z * sz); var c1 = new Renk(255, 24, 16, (int)(255 * (.34f + .16f * n))); K.AlanDaire(X, Z, rx, rz, true, c1); K.Elips(X, Z, rx, rz, 4 * q, "#ff2416"); K.Elips(X, Z, rx, rz, 1.4f * q, "rgba(255,225,215,.9)"); }
            if (H.HucumVar(out var h, out float gecen) && gecen < h.HedefSn + 2.5f) { float n = .5f + .5f * Mathf.Sin(gecen * 9), q = mm ? 1 : .8f; P(-h.Hedef.x, h.Hedef.z, out float X, out float Z); float r = Math.Max(6 * q, 78 * sx), w = WebKoordinat.WebYon(h.Yon); P(-h.Hedef.x + Mathf.Sin(w), h.Hedef.z + Mathf.Cos(w), out float ux, out float uz); ux -= X; uz -= Z; float L = Mathf.Sqrt(ux * ux + uz * uz) + 1e-5f; ux /= L; uz /= L; K.AlanDaire(X, Z, r, r, true, new Renk(255, 96, 16, (int)(255 * (.18f + .22f * n)))); K.Cember(X, Z, r, 2.2f * q, "#ff6a1a"); K.KesikCizgi(X - ux * (r + 34 * q), Z - uz * (r + 34 * q), X - ux * r, Z - uz * r, 2.2f * q, 7 * q, 5 * q, "#ff6a1a"); }
        }

        // ---------------------------------------------------------------- uçağın yolu (rota.js)
        static readonly float[] OkS = { 1, 0, -.8f, -.9f, -.35f, 0, -.8f, .9f }, Ucak = UcakKur();
        static float[] UcakKur() { return new[] { 0, -13, 1.8f, -10.1f, 2.4f, -4, 14, 3, 14, 6, 2.4f, 3, 1.8f, 9, 6, 12, 6, 14, 0, 12.6f, -6, 14, -6, 12, -1.8f, 9, -2.4f, 3, -14, 6, -14, 3, -2.4f, -4, -1.8f, -10.1f }; }
        void Rota(OyunDurumu D)
        {
            var a = D.atlayis; if (!a.rotaVar) return; float q = mm ? 1 : .7f; P(-a.rotaBas.x, a.rotaBas.y, out float x0, out float z0); P(-a.rotaSon.x, a.rotaSon.y, out float x1, out float z1); float U = Mathf.Sqrt((x1 - x0) * (x1 - x0) + (z1 - z0) * (z1 - z0)), ac = Mathf.Atan2(z1 - z0, x1 - x0); if (U < 1) return;
            K.Cizgi(x0, z0, x1, z1, 9 * q, Koyu, true); K.Cizgi(x0, z0, x1, z1, 5 * q, Beyaz, true); int n = Mathf.Clamp(Mathf.RoundToInt(U / (90 * q)), 2, 9);
            for (int i = 1; i <= n; i++) { float t = i / (n + .35f), X = x0 + (x1 - x0) * t, Z = z0 + (z1 - z0) * t; if (Disari(X, Z)) continue; K.Yer(X, Z, ac, 10 * q); K.Yol(OkS, .3f, "rgba(8,12,16,.85)"); K.Cokgen(OkS, Beyaz, -.2f); } K.Yer(0, 0);
            if (!Disari(x0, z0)) { K.Daire(x0, z0, 8 * q, "#10151a"); K.Daire(x0, z0, 6 * q, Beyaz); } if (!a.ucakta && !a.ucakVar) return; P(-a.ucak.x, a.ucak.y, out float X1, out float Z1); if (Disari(X1, Z1)) return; K.Yer(X1, Z1, ac + Mathf.PI / 2, 1.5f * q); K.Yol(Ucak, 3, "#10151a"); K.Cokgen(Ucak, "#ffd36b"); K.Yer(0, 0);
        }

        // drop.js harita: yardım sandığı
        static readonly float[] Parasut = { -7, -4, -5.2f, -6.6f, -2.8f, -8.3f, 0, -9, 2.8f, -8.3f, 5.2f, -6.6f, 7, -4 };
        void Sandiklar(MacHaritaDurumu hd, float zaman)
        {
            var L = hd.sandiklar; float q = mm ? 1.7f : 1; for (int i = 0; i < L.Count; i++) { var d = L[i]; float f = (d.bos ? .4f : 1) * (d.yerde ? 1 : .55f + .45f * Mathf.Sin((zaman - d.t) * 6)); P(-d.yer.x, d.yer.z, out float X, out float Z); if (Disari(X, Z)) continue; K.Yer(X, Z, 0, q); Renk w = Beyaz.Alfa(f), r = ((Renk)"#e0281e").Alfa(f); K.Yol(Parasut, 1.4f, w); K.Cokgen(Parasut, r, 0, -5); K.Cizgi(-6.5f, -4, -3, 1, 1.4f, w); K.Cizgi(6.5f, -4, 3, 1, 1.4f, w); K.Dik(-5.2f, .3f, 10.4f, 9.4f, w); K.Dik(-3.8f, 1.7f, 7.6f, 6.6f, ((Renk)"#2d6fb0").Alfa(f)); K.Dik(-3.8f, 1.7f, 7.6f, 1.9f, r); } K.Yer(0, 0);
        }

        // ---------------------------------------------------------------- havan, obüs, karargâh, araç (D.haritaNoktalari)
        static readonly float[] Kale = { -1, .95f, -1, -.45f, -.55f, -.45f, -.55f, -.95f, -.18f, -.95f, -.18f, -.45f, .18f, -.45f, .18f, -.95f, .55f, -.95f, .55f, -.45f, 1, -.45f, 1, .95f }, KaleKapi = { -.26f, .95f, -.26f, .35f, -.18f, .16f, 0, .09f, .18f, .16f, .26f, .35f, .26f, .95f };
        void Noktalar(OyunDurumu D, bool ust)
        {
            var L = D.haritaNoktalari; float q = mm ? .9f : 1; for (int i = 0; i < L.Count; i++)
            {
                var n = L[i]; bool u = n.tur == "kale"; if (u != ust) continue; P(-n.konum.x, n.konum.z, out float X, out float Z); float f = n.sonuk ? .45f : 1; Renk koyu = ((Renk)"rgba(14,16,12,.9)").Alfa(f);
                switch (n.tur)
                {
                    case "tasit": break; // araçların mavi kutuları kullanıcının isteğiyle kaldırıldı (31.12.2026)
                    case "sandik": break;
                    case "kalkan": { float r = n.yon * sx, rz = n.yon * sz, q2 = mm ? 1 : .7f; K.AlanDaire(X, Z, r, rz, true, "rgba(80,170,255,.22)"); K.Elips(X, Z, r, rz, (mm ? 4 : 3) * q2, "#8fd0ff"); break; } // kale56ui.js harita
                    case "ortak": if (Disari(X, Z)) break; K.Daire(X, Z, mm ? 10 : 6, "#0c1a10"); K.Daire(X, Z, mm ? 9 : 5, "#62e57a"); break;
                    case "havan": { if (Disari(X, Z)) break; float r = 4.6f * q; Renk a = ((Renk)(n.benim ? "#ffd45e" : "#f3ead0")).Alfa(f); K.Yer(X, Z); for (int j = 0; j < 2; j++) { float w = (j == 0 ? 3.4f : 1.7f) * q; var cc = j == 0 ? koyu : a; K.Cizgi(-r, r * .8f, r, r * .8f, w, cc, true); K.Cizgi(-r * .55f, r * .6f, r * .6f, -r, w, cc, true); K.Cizgi(r * .15f, -r * .2f, r * .75f, r * .7f, w, cc, true); } K.Yer(0, 0); break; }
                    case "obus": { if (Disari(X, Z)) break; float r = 6.5f * q, w0 = WebKoordinat.WebYon(n.yon), dx = Mathf.Sin(w0) * sx, dz = Mathf.Cos(w0) * sz, bx = dx * c - dz * s, by = dx * s + dz * c, bl = Mathf.Sqrt(bx * bx + by * by) + 1e-5f, x = bx / bl * r, y = by / bl * r; Renk a = ((Renk)(n.benim ? "#ffd45e" : "#ffe9b0")).Alfa(f); K.Yer(X, Z - (!mm && sx < 1.5f ? 11 * q : 0)); for (int j = 0; j < 2; j++) { float w = (j == 0 ? 4.2f : 2.1f) * q; var cc = j == 0 ? koyu : a; K.Cizgi(-x * .5f, -y * .5f, x * 1.25f, y * 1.25f, w, cc, true); K.Cizgi(-y * .6f, x * .6f, y * .6f, -x * .6f, w, cc, true); K.Cizgi(-x * .3f, -y * .3f, -x * .9f - y * .5f, -y * .9f + x * .5f, w, cc, true); K.Cizgi(-x * .3f, -y * .3f, -x * .9f + y * .5f, -y * .9f - x * .5f, w, cc, true); } K.Yer(0, 0); break; }
                    case "gemi":
                        {   // gambotun kuşbakışı biçimi: yakınlaştırınca gerçek boyunda (gemi1915.js harita)
                            if (mm && n.kenarda) GemiKenarda(X, Z, n.dusman); if (Disari(X, Z)) break; float w0 = WebKoordinat.WebYon(n.yon), dx = Mathf.Sin(w0) * sx, dz = Mathf.Cos(w0) * sz, bx = dx * c - dz * s, by = dx * s + dz * c, bl = Mathf.Sqrt(bx * bx + by * by) + 1e-5f, r = Math.Max(10 * q, 33 * sx), w = Math.Max(3.3f * q, 6.2f * sx), ux = bx / bl, uy = by / bl; float[] e = { 1, 0, .55f, 1, -.75f, 1, -1, .55f, -1, -.55f, -.75f, -1, .55f, -1 }; var g = new float[e.Length]; for (int j = 0; j < e.Length; j += 2) { float a = e[j] * r, b = e[j + 1] * w; g[j] = ux * a - uy * b; g[j + 1] = uy * a + ux * b; }
                            K.Yer(X, Z); K.Yol(g, 3 * q, "rgba(14,16,12,.95)"); K.Cokgen(g, n.sonuk ? "#7a2c20" : n.benim ? "#ffd45e" : n.dost ? "#8fd6a0" : n.dusman ? "#ff4a3a" : "#e9eef0"); K.Yer(0, 0);
                            if (!mm) Yaz(n.sonuk ? "BATIYOR" : n.benim ? "GEMİN" : n.dusman ? "DÜŞMAN GEMİSİ" : n.dost ? "DOST GEMİ" : "GEMİ", X, Z - Math.Max(w, Math.Abs(ux * w) + Math.Abs(uy * r)) - 10 * q, 11 * q, n.dusman ? "#ff6a58" : n.benim ? "#ffe08a" : n.dost ? "#a5f0b4" : "#cfeaff"); else if (n.dusman && X * X + Z * Z < hw * hw * .7056f) Yaz("DÜŞMAN GEMİSİ", X, Z - 31, 22, "#ff6a58"); break;
                        }
                    case "gemimenzil": if (!mm) GemiMenzili(X, Z, n); break;
                    case "gemihedef":
                        {
                            if (Disari(X, Z)) break; float r = Math.Max(9 * q, 21 * Math.Min(sx, sz)); Renk a = n.dusman ? "#ff4a34" : "#ffd45e"; K.Cember(X, Z, r, 4.4f * q, "rgba(14,16,12,.85)"); K.Yay(X, Z, r, -Mathf.PI / 2, -Mathf.PI / 2 + 2 * Mathf.PI * Mathf.Clamp(1 - n.kalan / Math.Max(.01f, n.sure), .02f, 1), 2.4f * q, a); for (int j = 0; j < 4; j++) { float ex = j == 0 ? 1 : j == 1 ? -1 : 0, ey = j == 2 ? 1 : j == 3 ? -1 : 0; K.Cizgi(X + ex * r * .45f, Z + ey * r * .45f, X + ex * r * 1.35f, Z + ey * r * 1.35f, 2.4f * q, a); }
                            if (!mm && n.benim) { string t = Mathf.CeilToInt(n.kalan) + " sn"; Yaz(t, X + r * 1.35f + 8 + YaziOlcu.En(t, Tip.B7, 13) / 2, Z, 13, n.dusman ? "#ff8a74" : "#ffe08a"); } break; // altında işaretin uzaklığı yazar
                        }
                    case "roket":
                        {
                            if (Disari(X, Z) || !mm && sx < .8f) break; float w0 = WebKoordinat.WebYon(n.yon), dx = Mathf.Sin(w0) * sx, dz = Mathf.Cos(w0) * sz, bx = dx * c - dz * s, by = dx * s + dz * c, bl = Mathf.Sqrt(bx * bx + by * by) + 1e-5f, x = bx / bl * 5.5f * q, y = by / bl * 5.5f * q; K.Yer(X, Z); for (int j = 0; j < 2; j++) { float w = (j == 0 ? 3.8f : 1.8f) * q; var cc = j == 0 ? koyu : (Renk)(n.benim ? "#ffd45e" : "#ffb27a"); K.Cizgi(-x, -y, x * 1.2f, y * 1.2f, w, cc, true); K.Cizgi(x * .5f - y * .5f, y * .5f + x * .5f, x * 1.2f, y * 1.2f, w, cc, true); K.Cizgi(x * .5f + y * .5f, y * .5f - x * .5f, x * 1.2f, y * 1.2f, w, cc, true); } K.Yer(0, 0); break;
                        }
                    case "nisan": { var kn = n.kaynakVar ? n.kaynak : D.konum; P(-kn.x, kn.z, out float x0, out float z0); float r = Math.Max(3.6f * q, n.yon * sx); K.KesikCizgi(x0, z0, X, Z, 1.4f * q, 4 * q, 3 * q, "#ff4a34"); K.AlanDaire(X, Z, r, r, true, "rgba(255,50,30,.55)"); K.Cember(X, Z, r, 1.4f * q, Beyaz); break; }
                    case "dost": if (Disari(X, Z)) break; K.Daire(X, Z, mm ? 10 : 6, "#0c1a10"); K.Daire(X, Z, mm ? 8 : 4, "#7fe08a"); break;
                    case "kale": { float X0 = X, Z0 = Z; if (mm) { float M = hw * 2 * .40f, u0 = Mathf.Sqrt(X * X + Z * Z); if (u0 > M) { X *= M / u0; Z *= M / u0; } } float r = mm ? 15 : 9; if (X == X0 && Z == Z0) Z -= r * (mm ? 2.7f : 1.9f); Renk a = n.yon > 0 ? "#7cc8ff" : n.benim ? "#62e57a" : n.sonuk ? "#ffd24a" : "#ff6a55"; K.Yer(X, Z, 0, r); K.Yol(Kale, .42f, "rgba(8,11,14,.9)"); KaleDoldur(a); K.Cokgen(KaleKapi, "rgba(8,11,14,.9)", 0, .6f); K.Yer(0, 0); if (!mm && !string.IsNullOrEmpty(n.yazi)) Yaz(n.yazi, X, Z + r * 2.75f + 6, 11.5f, a); break; }
                }
            }
        }
        // mini haritanın dışındaki geminin yönü: tekne, köprü ve baca simgesi (gemi1915.js kenar)
        static readonly float[] GemiSimge = { -9, 1, -4, 1, -4, -3, -1, -3, -1, -7, 2, -7, 2, -3, 5, -3, 5, 1, 9, 1, 6, 6, -7, 6 };
        void GemiKenarda(float X, float Z, bool dusman)
        {
            float M = hw * .8f, u = Mathf.Sqrt(X * X + Z * Z); if (u <= M) return; X *= M / u; Z *= M / u; Renk a = dusman ? "#ff4a3a" : "#cfeaff"; K.Yer(X, Z, 0, 2.1f); K.Yol(GemiSimge, 3.4f, "rgba(14,16,12,.95)"); K.Dik(-4, -3, 9, 4, a); K.Dik(-1, -7, 3, 4, a); K.Cokgen(Tekne, a, 0, 3); K.Yer(0, 0);
        }
        static readonly float[] Tekne = { -9, 1, 9, 1, 6, 6, -7, 6 };
        /// <summary>Gemi toplarının menzili (gemi1915.js menzil): en uzak ve en yakın halka, tek kulenin dönemediği dilim.</summary>
        void GemiMenzili(float X, float Z, in HaritaNoktasi n)
        {
            const float En = (float)Surus.GemiHesap.HedefEn, Az = (float)Surus.GemiHesap.HedefAz; float rx = En * sx, rz = En * sz; K.AlanDaire(X, Z, rx, rz, true, "rgba(255,196,90,.07)"); KesikHalka(X, Z, rx, rz, "rgba(255,206,110,.9)"); KesikHalka(X, Z, Az * sx, Az * sz, "rgba(255,90,60,.8)");
            if (n.benim) { float w = WebKoordinat.WebYon(n.yon); for (int i = 0; i < 12; i++) { float a = w - Mathf.PI / 4 + i / 12f * Mathf.PI / 2, b = a + Mathf.PI / 24; K.Ucgen(X, Z, X + Mathf.Sin(a) * rx, Z + Mathf.Cos(a) * rz, X + Mathf.Sin(b) * rx, Z + Mathf.Cos(b) * rz, "rgba(200,40,20,.20)"); } }
            float y = Math.Min(Z + rz, hh - 12); if (y > Z) Yaz("MENZİL", X, y, 10.5f, "#ffd98a");
        }
        void KesikHalka(float X, float Z, float rx, float rz, Renk r)
        {
            float cev = Mathf.PI * (rx + rz); int n = Mathf.Clamp(Mathf.RoundToInt(cev / 12), 8, 240); float ad = 2 * Mathf.PI / n, p0 = ad * 7 / 12; for (int i = 0; i < n; i++) { float a = i * ad, x0 = X + Mathf.Cos(a) * rx, y0 = Z + Mathf.Sin(a) * rz, x1 = X + Mathf.Cos(a + p0) * rx, y1 = Z + Mathf.Sin(a + p0) * rz; if (Math.Max(x0, x1) < -hw || Math.Min(x0, x1) > hw || Math.Max(y0, y1) < -hh || Math.Min(y0, y1) > hh) continue; K.Cizgi(x0, y0, x1, y1, 1.6f, r); }
        }
        void KaleDoldur(Renk a) { K.Dik(-1, -.45f, 2, 1.4f, a); K.Dik(-1, -.95f, .45f, .5f, a); K.Dik(-.18f, -.95f, .36f, .5f, a); K.Dik(.55f, -.95f, .45f, .5f, a); }

        // ---------------------------------------------------------------- takım
        const float Kon = .58f; static readonly float[] Uc = { 0, -1.7f, .66f, -.86f, -.66f, -.86f }, Igne = IgneKur();
        static float[] IgneKur() { var p = new List<float> { 0, 0, -9, -15 }; for (int i = 0; i <= 10; i++) { double a = Math.PI * (.85 + 1.3 * i / 10); p.Add((float)(Math.Cos(a) * 9.5)); p.Add((float)(-17 + Math.Sin(a) * 9.5)); } p.Add(9); p.Add(-15); return p.ToArray(); }
        /// <summary>Takım numarası: renkli daire, içinde rakam; baktığı yöne açılan ışık konisi ve ok ucu.</summary>
        void Numara(float X, float Z, int no, bool yarali, float b, float unityYon)
        {
            var r = TakimRengi(no); float don = (unityYon - 180) * Mathf.Deg2Rad + aci, U = b * 3.7f; K.Yer(X, Z, don); K.Koni(0, 0, U, -Mathf.PI / 2 - Kon, -Mathf.PI / 2 + Kon, "rgba(255,255,255,.95)", "rgba(255,255,255,.62)", "rgba(255,255,255,.12)", .6f);
            float w = b * .09f; Renk kn = "rgba(8,12,18,.45)"; for (int i = -1; i <= 1; i += 2) { float a = -Mathf.PI / 2 + i * Kon; K.Cizgi(0, 0, Mathf.Cos(a) * U, Mathf.Sin(a) * U, w, kn); } K.Yay(0, 0, U, -Mathf.PI / 2 - Kon, -Mathf.PI / 2 + Kon, w, kn);
            K.Yer(X, Z, don, b); K.Yol(Uc, .16f, Siyah); K.Cokgen(Uc, r, 0, -1.1f); K.Yer(X, Z); K.Cember(0, 0, b, b * .34f, Siyah); K.Cember(0, 0, b, b * .16f, Beyaz); K.Daire(0, 0, b, yarali ? "#ff4b3a" : r); K.Yer(0, 0); Yaz(yarali ? "+" : Sayilar.Al(no), X, Z + b * .02f, b * 1.75f, Siyah);
        }
        void Takimlar(MacHud H, OyunDurumu D, MacHaritaDurumu hd, float zaman, float bx, float bz)
        {
            if (!mm) foreach (var q in hd.izler) { float y = zaman - q.t; if (q.tur == MacHaritaDurumu.IzTuru.Adim && y < .9f && q.d <= MacHaritaDurumu.AdimYakin) { P(bx + Mathf.Cos(q.aci) * q.d, bz + Mathf.Sin(q.aci) * q.d, out float X, out float Z); K.Yer(X, Z); AyakIzi(K, "#ffb43a"); K.Yer(0, 0); } }
            var is_ = H.Isaretim; int bn = H.GorulenNo; float bB = mm ? 25 : 11; bool kendi = is_.HasValue && D.sag && Mathf.Abs(bz) < 1000; float mX = 0, mZ = 0, X0 = 0, Z0 = 0;
            if (kendi) { P(bx, bz, out X0, out Z0); IsaretYeri(is_.Value, out mX, out mZ); K.Cizgi(X0, Z0, mX, mZ, mm ? 11 : 5.4f, "rgba(8,11,14,.8)", true); K.Cizgi(X0, Z0, mX, mZ, mm ? 5.5f : 2.6f, TakimRengi(bn), true); }
            var U = H.M != null ? H.M.Uyeler : null; if (U != null) for (int i = 0; i < U.Count; i++) { var u = U[i]; if (u.No == H.GorulenKisi || !u.Sag || !H.KisiYeri(u.No, out var yer, out float yon)) continue; if (yer.z > 5000 != bz > 5000) continue; P(-yer.x, yer.z, out float X, out float Z); Kenar(ref X, ref Z); Numara(X, Z, u.TakimNo, u.Yarali, bB, yon); }
            if (is_.HasValue) Igneyle(is_.Value, H.BenimNo); if (U != null) for (int i = 0; i < U.Count; i++) { var u = U[i]; if (u.Isaret.HasValue && (H.M == null || u.No != H.M.Ben)) Igneyle(u.Isaret.Value, u.TakimNo); }
            if (!kendi) return; float dx = -is_.Value.x - bx, dz = is_.Value.z - bz; string t = Sayilar.Metre((int)(Mathf.Sqrt(dx * dx + dz * dz) + .5f)); float B = mm ? 26 : 13, igne = (mm ? 1.5f : 1.15f) * 27; bool ustS = mZ - igne - B * 1.4f > -hh, altS = mZ + B * 1.6f < hh, ust = !altS || ustS && mZ < Z0; float y0 = ust ? -igne - B * .65f : B * .85f, w = YaziOlcu.En(t, Tip.B7, B) + B * .7f; K.Yer(mX, mZ); K.Dik(-w / 2, y0 - B * .62f, w, B * 1.24f, "rgba(8,11,14,.78)"); K.Yer(0, 0); Yaz(t, mX, mZ + y0, B, TakimRengi(bn));
        }
        void IsaretYeri(Vector3 v, out float X, out float Z) { P(-v.x, v.z, out X, out Z); Kenar(ref X, ref Z); float q = -hw + 46 - Z; if (mm && q > 0) Z += q; }
        void Igneyle(Vector3 v, int no) { IsaretYeri(v, out float X, out float Z); if (!mm && (Mathf.Abs(X) > hw + 9 || Mathf.Abs(Z) > hh + 30)) return; float o = mm ? 1.5f : 1.15f; K.Yer(X, Z, 0, o); K.Yol(Igne, 2, "#111"); K.Cokgen(Igne, TakimRengi(no), 0, -14); K.Yer(0, 0); Yaz(Sayilar.Al(no), X, Z - 16.5f * o, 14 * o, "#111"); }
        public static void AyakIzi(Kalem K, Renk r) { Elma(K, -3, -3, 2.6f, 4.4f, r); Elma(K, -3, 4, 2, 2.2f, r); Elma(K, 4, 1, 2.6f, 4.4f, r); Elma(K, 4, 8, 2, 2.2f, r); }
        static void Elma(Kalem K, float x, float y, float rx, float ry, Renk r) => K.Cizgi(x, y - (ry - rx), x, y + (ry - rx), rx * 2, r, true);

        // dusman.js harita: kırmızı baklava
        void Dusmanlar(MacHaritaDurumu hd, float zaman, float bx, float bz)
        {
            var L = hd.dusmanlar; if (L.Count == 0) return; P(bx, bz, out float x0, out float z0); for (int i = L.Count - 1; i >= 0; i--)
            {
                var q = L[i]; float y = zaman - q.t; if (y >= MacHaritaDurumu.DusmanSure) continue; P(-q.yer.x, q.yer.z, out float X, out float Z); Kenar(ref X, ref Z); float r = mm ? 17 : 8.5f, dx = X - x0, dz = Z - z0, d = Mathf.Sqrt(dx * dx + dz * dz), en = mm ? 47 : 23; bool ust = dz <= 0; if (d < en) { X = x0 + (d > .01f ? dx / d : 0) * en; Z = z0 + (d > .01f ? dz / d : -1) * en; } float f = MacHaritaDurumu.Solma(y);
                K.Yer(X, Z, 0, r); K.Yol(Baklava, .46f, ((Renk)"rgba(8,11,14,.85)").Alfa(f)); K.Yol(Baklava, .2f, Beyaz.Alfa(f)); K.Cokgen(Baklava, ((Renk)"#e5231b").Alfa(f)); K.Dik(-.11f, -.52f, .22f, .62f, Beyaz.Alfa(f)); K.Dik(-.12f, .24f, .24f, .24f, Beyaz.Alfa(f)); K.Yer(0, 0); if (!mm) Yaz("Düşman", X, Z + (ust ? -r * 1.25f - 6 : r * 1.25f + 6), 11.5f, Beyaz.Alfa(f));
            }
        }
        static readonly float[] Baklava = { 0, -1, 1, 0, 0, 1, -1, 0 };

        /// <summary>Mini haritada ses yönü yayları (gosterge.js haritaUst).</summary>
        public void Sesler(MacHud H, Kalem kalem)
        {
            K = kalem; var L = H.HD.izler; float W = hw * 2, R = W * .335f; for (int i = 0; i < L.Length; i++)
            {
                var q = L[i]; float y = (H.Zaman - q.t) / MacHaritaDurumu.Omur[(int)q.tur]; if (y < 0 || y >= 1) continue; float a = q.aci + aci, yakin = 1 - q.d / MacHaritaDurumu.Menzil[(int)q.tur], w = .2f + yakin * .16f, sd = (1 - y * y) * .95f; bool mer = q.tur == MacHaritaDurumu.IzTuru.Mermi;
                K.Yer(0, 0); K.Yay(0, 0, R, a - w, a + w, W * (.075f + yakin * .05f), ((Renk)(mer ? yakin > .6f ? "#ff4a22" : "#ff9420" : "#ffab33")).Alfa(sd)); K.Yer(Mathf.Cos(a) * R, Mathf.Sin(a) * R, 0, W / 300 * 1.15f); var b = Beyaz.Alfa(sd);
                if (mer) K.Cokgen(Fisek, b, 0, 0); else if (q.tur == MacHaritaDurumu.IzTuru.Adim) AyakIzi(K, b); else { K.Dik(-9, -2, 18, 6, b); K.Dik(-5, -6, 10, 5, b); K.Daire(-5, 5, 2.8f, b); K.Daire(5, 5, 2.8f, b); }
            } K.Yer(0, 0);
        }
        static readonly float[] Fisek = { -3, 7, -3, -2, -2.4f, -5.5f, 0, -9, 2.4f, -5.5f, 3, -2, 3, 7 };
    }
}
