using System;
using System.Collections.Generic;
using UnityEngine;

namespace SonCephe.Web.Ag
{
    public sealed partial class Mac
    {
        // ---------------------------------------------------------------- konum
        readonly byte[] yaz = new byte[MacPaket.Uzun], sonYazi = new byte[MacPaket.Uzun];
        bool sonVar, sonDurumVar;
        double sonMs, aralikMs, aralik = 78;
        WebDurum sonDurum;
        public long GidenKonum { get; private set; }
        /// <summary>Yükleme perdesi açık: uçaksız haritada perde kalkana kadar konum gönderilmez, koruma süresi o an başlar.</summary>
        public bool PerdeAcik;

        /// <summary>
        /// Yerel oyuncunun durumu; her kare çağrılır. Gönderim sıklığına ve değişmeyen paketin atlanmasına burada karar verilir (web/mac.js gonder):
        /// 78 ms, yakında gerçek oyuncu varken ve arenada 32 ms, pilotta en çok 50 ms; değişmeyen paket 330 ms'de bir. Ölüyken ve izlerken çağrılmaz.
        /// </summary>
        /// <returns>Paket gönderildi mi.</returns>
        public bool DurumGonder(in YerelDurum d) => DurumGonder(MacPaket.Cevir(d));

        /// <summary>Web eksenindeki değerlerle (hareket çekirdeği web düzeninde çalışıyorsa).</summary>
        public bool DurumGonder(in WebDurum d)
        {
            sonDurum = d;
            sonDurumVar = true;
            return Yolla(AgSaat.Ms, false);
        }

        /// <summary>En son bildirdiğim yer (Unity ekseni); ses uzaklığı ve benzeri için.</summary>
        public Vector3 SonYerim => sonDurumVar ? WebKoordinat.Nokta((float)sonDurum.X, (float)sonDurum.Y, (float)sonDurum.Z) : Vector3.zero;
        /// <summary>Uçaktan daha atlamadım.</summary>
        public bool Ucaktayim => Acik && sonDurumVar && sonDurum.Ds == (int)MacYeri.Ucak;

        bool Yolla(double simdi, bool hemen)
        {
            if (Durum != MacDurumu.Oyunda || Baslangic.Izlenen != null || PerdeAcik && Baslangic.YerdeDogma) return false;
            ref WebDurum d = ref sonDurum;
            if (!hemen && simdi - sonMs < (d.Pilot ? Math.Min(50, Aralik(simdi, d)) : Aralik(simdi, d))) return false;
            int n = MacPaket.Yaz(yaz, d);
            if (sonVar && simdi - sonMs < 330)
            {
                bool ayni = true;
                for (int i = 0; i < MacPaket.Uzun && ayni; i++) ayni = yaz[i] == sonYazi[i];
                if (ayni) return false;
            }
            if (!ag.GonderIkili(yaz, 0, n, 4000)) return false;
            sonMs = simdi;
            Buffer.BlockCopy(yaz, 0, sonYazi, 0, MacPaket.Uzun);
            sonVar = true;
            GidenKonum++;
            return true;
        }

        double Aralik(double simdi, in WebDurum d)
        {
            if (simdi <= aralikMs) return aralik;
            aralikMs = simdi + 500;
            aralik = 78;
            if (Baslangic.Arena) return aralik = 32;
            if (Baslangic.Faz == "bekle") return aralik;
            var yer = MacCevir.Yer(d.X, 0, d.Z);
            foreach (var k in gorunen)
            {
                if (!k.Sag || simdi - k.SonPaket > 3600) continue;
                var c = Kisi(k.No);
                if (c == null || c.Bot) continue;
                float dx = k.Konum.x - yer.x, dz = k.Konum.z - yer.z;
                if (dx * dx + dz * dz < 130 * 130) return aralik = 32;
            }
            return aralik;
        }

        // ---------------------------------------------------------------- ateş ve vuruş
        static double Y3(double v) => AgArac.Yuvarla(v * 1000) / 1000;
        static Ileti Isin(Ileti i, Vector3 yer, Vector3 yon)
        {
            var o = WebKoordinat.Nokta(yer); var d = WebKoordinat.Nokta(yon);
            return i.Ek("x", Y3(o.x)).Ek("y", Y3(o.y)).Ek("zz", Y3(o.z)).Ek("a", Y3(d.x)).Ek("b", Y3(d.y)).Ek("c", Y3(d.z));
        }
        static Ileti YonEk(Ileti i, Vector3 yon) { var d = WebKoordinat.Nokta(yon); return i.Ek("a", Y3(d.x)).Ek("b", Y3(d.y)).Ek("c", Y3(d.z)); }
        static Ileti YerEk(Ileti i, Vector3 yer) { var o = WebKoordinat.Nokta(yer); return i.Ek("x", Y3(o.x)).Ek("y", Y3(o.y)).Ek("z", Y3(o.z)); }

        /// <summary>
        /// Mermim birine değdi. Hasarı sunucu hesaplar (silahın atış aralığı, menzil, yer ve görüş denetlenir); sonuç <see cref="Isabet"/> ile gelir.
        /// Sunucu silahı son konum paketinden bildiği için silah değiştiyse önce o yollanır.
        /// </summary>
        /// <param name="silah">Elimdeki silahın numarası (<see cref="AgTablo.SilahNo"/>).</param>
        public void MermiVurdu(int kisi, int silah, Vector3 namlu, Vector3 yon, bool kafa)
        {
            SilahiBildir(silah);
            ag.Gonder(Isin(M("vur").Ek("i", kisi), namlu, yon).Ek("kafa", kafa ? 1 : 0).Ek("tur", "mermi"));
        }
        void SilahiBildir(int silah)
        {
            if (!sonDurumVar || sonVar && (sonYazi[2] & 32) == 0 && sonYazi[14] == (silah & 255)) return;
            sonDurum.Silah = silah;
            Yolla(AgSaat.Ms, true);
        }
        /// <param name="lastik">Vurulan lastiğin numarası; gövdeyse -1.</param>
        public void GovdeVurdu(int arac, Vector3 namlu, Vector3 yon, int lastik = -1)
        {
            var i = Isin(M("vur").Ek("tur", "govde").Ek("i", arac), namlu, yon);
            var a = Arac(arac);
            if (lastik >= 0 && (a == null || (a.PatlakLastik >> lastik & 1) == 0)) i.Ek("las", lastik);
            ag.Gonder(i);
        }
        public void BicakVurdu(int kisi, bool agir) { var i = M("vur").Ek("i", kisi).Ek("tur", "bicak"); if (agir) i.Ek("ag", 1); ag.Gonder(i); }
        public void YumrukVurdu(int kisi) => ag.Gonder(M("vur").Ek("i", kisi).Ek("tur", "yumruk"));
        public void AraclaVurdum(int kisi) => ag.Gonder(M("vur").Ek("i", kisi).Ek("tur", "arac"));
        /// <summary>Düşmanı takıma işaretler.</summary>
        public void DusmanIsaretle(int kisi) => ag.Gonder(M("dis").Ek("i", kisi));
        /// <summary>El bombası ya da sis; yon: ilk hızın yönü.</summary>
        public void BombaAt(Vector3 yer, Vector3 yon, bool sis)
        {
            var i = M("nd");
            if (sis) i.Ek("tur", "sis");
            ag.Gonder(YonEk(YerEk(i, yer), yon));
        }
        /// <param name="hiz">Yere çarpma hasarı bilgisi (web/game.js dus: yuvarlanmış değer).</param>
        public void Dustum(double hiz) => ag.Gonder(M("dus").Ek("n", (int)AgArac.Yuvarla(hiz)));

        // ---------------------------------------------------------------- eşya, iyileşme, kaldırma
        /// <param name="elle">Oyuncu düğmeye bastı (kendiliğinden toplama değil) ya da sandıktan alınıyor.</param>
        /// <param name="yuva">Silahın konacağı yuva; yoksa -1.</param>
        public void EsyaAl(string id, bool elle, int yuva = -1)
        {
            var i = M("al").Ek("id", id);
            if (yuva >= 0) i.Ek("yv", yuva);
            if (elle) i.Ek("el", 1);
            ag.Gonder(i);
        }
        public void EsyaBirak(string tur, int adet, Vector3 yer) => ag.Gonder(YerEk(M("at").Ek("e", tur).Ek("n", adet), yer));
        /// <summary>Üstündeki kaskı ya da yeleği yere atar.</summary>
        public void ZirhBirak(string tur, Vector3 yer) => ag.Gonder(YerEk(M("at").Ek("e", tur).Ek("n", 1).Ek("zt", 1), yer));
        /// <summary>İyileşme bitti: med, bandaj ya da enerji. Canı sunucu artırır.</summary>
        public void Iyiles(string esya) => ag.Gonder(M("iyi").Ek("e", esya));
        public void KaldirmayaBasla(int kisi) => ag.Gonder(M("kal").Ek("i", kisi));
        public void KaldirmayiBirak(int kisi) => ag.Gonder(M("kal").Ek("i", kisi).Ek("dur", 1));
        /// <summary>Öldüm: çantam sandığa konur ([tür, adet]).</summary>
        public void SandigaKoy(IReadOnlyList<(string tur, int adet)> icerik)
        {
            var l = new List<object>(icerik.Count);
            foreach (var e in icerik) l.Add(new object[] { e.tur, e.adet });
            ag.Gonder(M("sn").Nesne("L", l));
        }

        /// <summary>
        /// Çantanın kaydı: kopup dönünce geri verilir (<see cref="DonusBilgisi.Canta"/>). Oyun buraya sözlük döndüren işlevi koyar;
        /// 3 saniyede bir sorulur, değişmişse yollanır. Hayatta değilken ya da sahada değilken null dönmelidir. Sınır 2600 karakterdir.
        /// </summary>
        public Func<object> CantaKaynagi;
        void CantaYolla()
        {
            var v = CantaKaynagi != null ? CantaKaynagi() : null;
            if (v == null) return;
            string t = JsonYaz.Yaz(v);
            if (t == sonCanta) return;
            if (t.Length >= 2600) { ag.Gunluk?.Invoke("çanta kaydı çok uzun: " + t.Length); return; }
            if (ag.Gonder(M("cnt").Nesne("v", v))) sonCanta = t;
        }

        // ---------------------------------------------------------------- araçlar
        /// <param name="koltuk">-1 ilk boş koltuk, -2 sıradaki koltuk.</param>
        /// <param name="gorunum">Seçili araç görünümü; yoksa null.</param>
        public void Bin(int arac, int koltuk = -1, string gorunum = null)
        {
            var i = M("bin").Ek("i", arac).Ek("s", koltuk);
            if (!string.IsNullOrEmpty(gorunum)) i.Ek("g", gorunum);
            ag.Gonder(i);
        }
        /// <summary>Aracın son yeri önce bildirilir: sunucuda ve ötekilerde bıraktığım yerde durur.</summary>
        public void AractanIn() { if (sonDurumVar && sonDurum.Arac >= 0) Yolla(AgSaat.Ms, true); ag.Gonder(M("bin").Ek("i", -1)); }
        public void TopAt(Vector3 yon) => ag.Gonder(YonEk(M("top"), yon));
        /// <param name="kisi">Vurulan kişi; yoksa -1.</param>
        /// <param name="arac">Vurulan araç; yoksa -1.</param>
        public void MakineliAt(Vector3 namlu, Vector3 yon, int kisi = -1, int arac = -1)
        {
            var i = Isin(M("mg"), namlu, yon);
            if (kisi >= 0) i.Ek("i", kisi); else if (arac >= 0) i.Ek("g", arac);
            ag.Gonder(i);
        }
        public void HavadanBombaBirak() => ag.Gonder(M("hb"));
        /// <param name="hedefArac">Kilitlenen hava aracı; yoksa -1.</param>
        public void FuzeAt(Vector3 yon, int hedefArac) { var i = M("fz"); if (hedefArac >= 0) i.Ek("h", hedefArac); else i.BosDeger("h"); ag.Gonder(YonEk(i, yon)); }
        public void FuzeKilitle(int hedefArac) { var i = M("fzK"); if (hedefArac >= 0) i.Ek("h", hedefArac); else i.BosDeger("h"); ag.Gonder(i); }
        public void TurboYaz(bool acik) => ag.Gonder(M("tur").Ek("a", acik ? 1 : 0));
        public void AracGorunumuYaz(string gorunum) => ag.Gonder(M("agor").Ek("g", gorunum));
        public void KornaCal() => ag.Gonder(M("kor"));
        /// <summary>Araca çarpınca gelen hasar (en çok 300; web/arac.js).</summary>
        public void AracCarpti(int hasar) => ag.Gonder(M("ac").Ek("n", Math.Min(300, hasar)));
        public void YardimIste() => ag.Gonder(M("yrd"));

        // ---- havan ve obüs. Açılar Unity derecesi, uzaklık metre
        static double Y1(double v) => AgArac.Yuvarla(v * 10) / 10;
        static double Y4(double v) => AgArac.Yuvarla(v * 10000) / 10000;
        public void HavanaGec(int no) => ag.Gonder(M("hvn").Ek("is", "bin").Ek("i", no));
        public void HavandanCik() => ag.Gonder(M("hvn").Ek("is", "in"));
        public void HavanNisanla(float yon, float uzaklik) => ag.Gonder(M("hvn").Ek("is", "nis").Ek("y", Y4(WebKoordinat.WebYon(yon))).Ek("u", Y1(uzaklik)));
        /// <summary>Sandıktan yeni mermi ister; süreyi sunucu tutar.</summary>
        public void HavanDoldur() => ag.Gonder(M("hvn").Ek("is", "dol"));
        public void HavanAt(float yon, float uzaklik) => ag.Gonder(M("hvn").Ek("is", "at").Ek("y", Y4(WebKoordinat.WebYon(yon))).Ek("u", Y1(uzaklik)));
        public void ObuseGec(int no) => ag.Gonder(M("obs").Ek("is", "bin").Ek("i", no));
        public void ObustenCik() => ag.Gonder(M("obs").Ek("is", "in"));
        public void ObusDoldur() => ag.Gonder(M("obs").Ek("is", "dol"));
        public void ObusNisanla(float yon, float egim) => ag.Gonder(M("obs").Ek("is", "nis").Ek("y", Y4(WebKoordinat.WebYon(yon))).Ek("u", Y4(egim * Mathf.Deg2Rad)));
        public void ObusAt(float yon, float egim) => ag.Gonder(M("obs").Ek("is", "at").Ek("y", Y4(WebKoordinat.WebYon(yon))).Ek("u", Y4(egim * Mathf.Deg2Rad)));

        // ---- savaş gemisi ve roketatar (web/gemi1915.js, roket1915.js). Açılar web radyanı: kule ve kızağın kendi yönüne göredir
        static double Y2(double v) => AgArac.Yuvarla(v * 100) / 100;
        public void GemiyeBin(int no) => ag.Gonder(M("gm").Ek("is", "bin").Ek("i", no));
        public void GemidenIn() => ag.Gonder(M("gm").Ek("is", "in"));
        /// <summary>koltuk: 0 dümen, 1 baş topu, 2 kıç topu, -1 sıradaki boş güverte yeri.</summary>
        public void GemiKoltugu(int koltuk) => ag.Gonder(M("gm").Ek("is", "kol").Ek("s", koltuk));
        public void GemiSur(double gaz, double dumen) => ag.Gonder(M("gm").Ek("is", "sur").Ek("g", Y2(gaz)).Ek("d", Y2(dumen)));
        public void GemiNisanla(double yon, double egim) => ag.Gonder(M("gm").Ek("is", "nis").Ek("y", Y4(yon)).Ek("u", Y4(egim)));
        public void GemiAt(double yon, double egim) => ag.Gonder(M("gm").Ek("is", "at").Ek("y", Y4(yon)).Ek("u", Y4(egim)));
        /// <summary>Haritadan hedef (web ekseni, m): boştaki ya da benim kulem oraya döner ve atar. En az 400 ms arayla.</summary>
        public void GemiHedef(double x, double z) => ag.Gonder(M("gmH").Ek("x", Math.Round(x * 10) / 10).Ek("z", Math.Round(z * 10) / 10));
        public void GemiHedefBirak() => ag.Gonder(M("gmH"));
        public void RoketeGec(int no) => ag.Gonder(M("rkt").Ek("is", "bin").Ek("i", no));
        public void RokettenCik() => ag.Gonder(M("rkt").Ek("is", "in"));
        public void RoketDoldur() => ag.Gonder(M("rkt").Ek("is", "dol"));
        public void RoketNisanla(double yon, double egim) => ag.Gonder(M("rkt").Ek("is", "nis").Ek("y", Y4(yon)).Ek("u", Y4(egim)));
        public void RoketAt(double yon, double egim) => ag.Gonder(M("rkt").Ek("is", "at").Ek("y", Y4(yon)).Ek("u", Y4(egim)));
        /// <summary>Siper bombası sandığından bomba ister.</summary>
        public void BombaAl(int sandik) => ag.Gonder(M("rkt").Ek("is", "bomba").Ek("i", sandik));

        // ---------------------------------------------------------------- harita
        /// <param name="durum">0 kapat, 1 ya da 2 aç (açılma yönü).</param>
        public void KapiYaz(int kapi, int durum) => ag.Gonder(M("kapi").Ek("i", kapi).Ek("d", durum));
        /// <summary>Kapıya mermi değdi.</summary>
        public void KapiVuruldu(int kapi, Vector3 namlu, Vector3 yon) => ag.Gonder(Isin(M("kapi").Ek("i", kapi).Ek("d", 3), namlu, yon));
        /// <summary>Kırılan camlar; bir iletide en çok 6 (web/cam89.js).</summary>
        public void CamKir(IReadOnlyList<int> camlar)
        {
            for (int b = 0; b < camlar.Count; b += 6)
            {
                var l = new List<object>(6);
                for (int k = b; k < camlar.Count && k < b + 6; k++) l.Add(camlar[k]);
                ag.Gonder(M("cam").Nesne("L", l));
            }
        }

        // ---------------------------------------------------------------- yazı, jest, işaret, izleme
        public const int YaziUzunlugu = 120;
        public void YaziYaz(string metin) { metin = (metin ?? "").Trim(); if (metin.Length > 0) ag.Gonder(M("yaz").Ek("m", metin.Length > YaziUzunlugu ? metin.Substring(0, YaziUzunlugu) : metin)); }
        /// <summary>RP emojisi (web/rpsus.js EMOJI sırası); sahip olduğumu sunucu denetler, 2,5 saniyede birdir.</summary>
        public void Emoji(int no) => ag.Gonder(M("emj").Ek("n", no));
        /// <summary>Haritadaki işaretim; null kaldırır. Değişmediyse gönderilmez.</summary>
        public void IsaretYaz(Vector3? yer)
        {
            object p = null;
            if (yer.HasValue) { var w = WebKoordinat.Nokta(yer.Value); p = new object[] { (int)AgArac.Yuvarla(w.x), (int)AgArac.Yuvarla(w.z) }; }
            string t = p == null ? "null" : JsonYaz.Yaz(p);
            if (t == isaret) return;
            var i = M("isr");
            if (p == null) i.BosDeger("p"); else i.Nesne("p", p);
            if (ag.Gonder(i)) isaret = t;
        }
        string isaret = "null";
        /// <summary>Mikrofonum açık mı: takım listesindeki simge.</summary>
        public void MikrofonYaz(bool acik) { if (acik != mikrofon && ag.Gonder(M("mik").Ek("a", acik ? 1 : 0))) mikrofon = acik; }
        bool mikrofon;
        /// <summary>Ölünce izlediğim kişi: sunucu onun çevresini yollar.</summary>
        public void IzleyiciYaz(int kisi) { if (kisi != izlenenNo && kisi >= 0 && ag.Gonder(M("izle").Ek("i", kisi))) izlenenNo = kisi; }
        int izlenenNo = -1;

        // ---------------------------------------------------------------- Çanakkale ve arena
        public void KaleOrtaklikIste() => ag.Gonder(M("kale").Ek("is", "iste"));
        public void KaleDestekCagir() => ag.Gonder(M("kale").Ek("is", "cagir"));
        public void KaleIstegiYanitla(int takim, bool kabul) => ag.Gonder(M("kale").Ek("is", "cevap").Ek("tk", takim).Ek("ok", kabul ? 1 : 0));
        public void KaleDavetiYanitla(bool kabul) => ag.Gonder(M("kale").Ek("is", "destek").Ek("ok", kabul ? 1 : 0));
        /// <summary>Arena: silah seçer (ücretsiz; yalnız donma süresinde ya da turun başında üsteyken).</summary>
        public void ArenaSilahSec(string silah) => ag.Gonder(M("ara").Ek("e", silah));
        /// <summary>Arena ve Ambar: güncel faz ve tabloyu ister (tablo açılırken).</summary>
        public void ArenaTablosuIste() => ag.Gonder(M("arn"));
        /// <summary>Sahneyi yeniden kurdum: sunucu bütün maç durumunu baştan yollar (2 saniyede bir).</summary>
        public void DurumuYenile() => ag.Gonder(M("don"));
    }
}
