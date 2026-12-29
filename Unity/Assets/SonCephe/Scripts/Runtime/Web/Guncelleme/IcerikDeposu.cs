using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using SonCephe.Map;

namespace SonCephe.Web.Guncelleme
{
    /// <summary>
    /// İnmiş içeriğin telefondaki yeri ve hangi sürümün etkin olduğu.
    ///   durum.json            etkin ve önceki sürüm, yeni sürüm deneniyor mu, açılamayan sürümler, inmiş isteğe bağlı paketler
    ///   surum/&lt;kimlik&gt;.json   inmiş sürümün listesi
    ///   depo/&lt;sha256&gt;.uzantı  özeti doğrulanmış dosyalar (adı içeriğinin özetidir: aynı dosya iki kez durmaz)
    ///   inen/&lt;sha256&gt;        yarım kalan indirmeler
    /// Uygulamanın içindeki dosyalar kopyalanmaz.
    /// </summary>
    public sealed class IcerikDeposu
    {
        public sealed class Durum
        {
            /// <summary>Uygulamayla gelen listenin kimliği: değişirse uygulama yenilenmiştir, içindeki sürüm esas alınır.</summary>
            public string uygulama = "";
            /// <summary>"" = uygulamanın içindeki sürüm.</summary>
            public string etkin = "", onceki = "";
            /// <summary>-1: sürüm sağlam. 0 ve üstü: yeni sürüm bu kadar kez açıldı ama henüz "hazır" demedi.</summary>
            public int deneme = -1;
            /// <summary>İnmiş dosyaların özeti en son ne zaman baştan denetlendi (Unix sn).</summary>
            public long tam;
            public List<string> kotu = new List<string>();
            public HashSet<string> paket = new HashSet<string>(StringComparer.Ordinal);
        }

        public readonly string Kok;
        public Durum D = new Durum();

        public IcerikDeposu(string kok)
        {
            Kok = kok;
            foreach (var k in new[] { "depo", "inen", "surum" }) Directory.CreateDirectory(Path.Combine(Kok, k));
        }

        public string DepoYolu(PaketListesi.Dosya d) => Path.Combine(Kok, "depo", d.DepoAdi);
        public string InenYolu(PaketListesi.Dosya d) => Path.Combine(Kok, "inen", d.sha);
        string DurumYolu => Path.Combine(Kok, "durum.json");
        string SurumYolu(string id) => Path.Combine(Kok, "surum", id + ".json");

        public static long Boy(string yol) { var f = new FileInfo(yol); return f.Exists ? f.Length : -1; }
        /// <summary>Boyutu tutan dosya depoda mı (özet bakılmaz).</summary>
        public bool Var(PaketListesi.Dosya d) => Boy(DepoYolu(d)) == d.boyut;
        public static void Sil(string yol) { try { if (File.Exists(yol)) File.Delete(yol); } catch (IOException) { } catch (UnauthorizedAccessException) { } }

        /// <summary>Yarım yazılmış dosya kalmasın: önce yanına yazılır, sonra tek adımda yerine geçer.</summary>
        static void Yaz(string yol, string metin)
        {
            string g = yol + ".yeni";
            try
            {
                using (var f = new FileStream(g, FileMode.Create, FileAccess.Write)) { var b = Encoding.UTF8.GetBytes(metin); f.Write(b, 0, b.Length); f.Flush(true); }
                if (File.Exists(yol)) File.Replace(g, yol, null); else File.Move(g, yol);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { throw new GuncellemeHatasi(HataTuru.Disk, "Dosya yazılamadı: " + e.Message, e); }
        }

        public void DurumOku()
        {
            D = new Durum();
            try
            {
                if (!File.Exists(DurumYolu)) return;
                var o = SCJson.O(SCJson.Parse(File.ReadAllText(DurumYolu)));
                var y = new Durum
                {
                    uygulama = SCJson.S(SCJson.Get(o, "uygulama")), etkin = SCJson.S(SCJson.Get(o, "etkin")), onceki = SCJson.S(SCJson.Get(o, "onceki")),
                    deneme = SCJson.I(SCJson.Get(o, "deneme"), -1), tam = SCJson.Get(o, "tam") is double t ? (long)t : 0,
                };
                foreach (var x in SCJson.L(SCJson.Get(o, "kotu"))) y.kotu.Add(SCJson.S(x));
                foreach (var x in SCJson.L(SCJson.Get(o, "paket"))) y.paket.Add(SCJson.S(x));
                D = y;
            }
            catch (Exception) { D = new Durum(); }   // okunamayan durum: uygulamanın içindeki içerikle açılır, depodaki dosyalar yine kullanılır
        }

        public void DurumYaz()
        {
            var b = new StringBuilder("{\"uygulama\":\"").Append(D.uygulama).Append("\",\"etkin\":\"").Append(D.etkin).Append("\",\"onceki\":\"").Append(D.onceki)
                .Append("\",\"deneme\":").Append(D.deneme.ToString(CultureInfo.InvariantCulture)).Append(",\"tam\":").Append(D.tam.ToString(CultureInfo.InvariantCulture));
            void Dizi(string ad, IEnumerable<string> l) { b.Append(",\"").Append(ad).Append("\":["); bool ilk = true; foreach (var x in l) { if (!ilk) b.Append(','); ilk = false; b.Append('"').Append(x).Append('"'); } b.Append(']'); }
            Dizi("kotu", D.kotu); Dizi("paket", D.paket);
            Yaz(DurumYolu, b.Append('}').ToString());
        }

        public PaketListesi SurumOku(string id)
        {
            try { var l = PaketListesi.Oku(File.ReadAllText(SurumYolu(id))); return l.surum == id ? l : null; }
            catch (Exception) { return null; }
        }

        public void SurumYaz(PaketListesi l) => Yaz(SurumYolu(l.surum), l.Yaz());

        /// <summary>Etkin ve önceki sürümün kullanmadığı dosyaları siler. Yarım inenlerden yalnız "tut" listesindekiler kalır.</summary>
        public void Temizle(IEnumerable<PaketListesi> kalan, PaketListesi inmekte)
        {
            var dosya = new HashSet<string>(StringComparer.Ordinal); var surum = new HashSet<string>(StringComparer.Ordinal); var yarim = new HashSet<string>(StringComparer.Ordinal);
            foreach (var l in kalan) if (l != null) { surum.Add(l.surum + ".json"); foreach (var d in l.dosyalar.Values) { dosya.Add(d.DepoAdi); yarim.Add(d.sha); } }
            if (inmekte != null) foreach (var d in inmekte.dosyalar.Values) { dosya.Add(d.DepoAdi); yarim.Add(d.sha); }
            void Tara(string k, HashSet<string> tut) { foreach (var f in Directory.GetFiles(Path.Combine(Kok, k))) if (!tut.Contains(Path.GetFileName(f))) Sil(f); }
            Tara("depo", dosya); Tara("inen", yarim); Tara("surum", surum);
        }
    }
}
