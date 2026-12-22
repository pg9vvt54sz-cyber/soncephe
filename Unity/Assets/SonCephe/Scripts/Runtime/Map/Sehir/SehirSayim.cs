using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

namespace SonCephe.Map
{
    /// <summary>
    /// Şehir v2 tekrar kullanım sayımı (Belgeler/Sehir_v2_Tekrar_Kullanim.json): hangi model kaç kez kondu, kaç sektör dolu,
    /// evler hangi girilebilir binaya eşlendi, kaçı uymadı. Yalnızca veriden hesaplanır (motor çağrısı yok);
    /// SCSehirKurucu kurulum sonunda sahneye özgü sayıları "kurulum" başlığıyla ekler.
    /// </summary>
    public static class SehirSayim
    {
        public class EvOzeti
        {
            public readonly SortedDictionary<string, int> esleme = new SortedDictionary<string, int>(StringComparer.Ordinal);
            public int toplam, sigmayan, turUymayan, katUymayan, olcekSinirda;
            public float enBuyukTasma;
        }

        public static EvOzeti Evler(SehirVerisi v, SehirEvSecimi[] secim)
        {
            var o = new EvOzeti { toplam = v.evler.Count, enBuyukTasma = float.MinValue };
            for (int i = 0; i < secim.Length; i++)
            {
                var e = v.evler[i]; var s = secim[i];
                string k = e.style + "/" + e.floors + " kat -> " + s.bina;
                o.esleme[k] = o.esleme.TryGetValue(k, out int n) ? n + 1 : 1;
                if (!s.sigdi) o.sigmayan++;
                if (!s.turUydu) o.turUymayan++;
                if (!s.katUydu) o.katUymayan++;
                if (s.olcekSinirda) o.olcekSinirda++;
                o.enBuyukTasma = Mathf.Max(o.enBuyukTasma, s.tasma);
            }
            if (secim.Length == 0) o.enBuyukTasma = 0f;
            return o;
        }

        /// <summary>Sektör başına örnek sayısı (anahtar: "i_j").</summary>
        public static SortedDictionary<string, int> SektorDagilimi(SehirVerisi v)
        {
            var d = new SortedDictionary<string, int>(StringComparer.Ordinal);
            foreach (var kv in v.ornek)
                foreach (var o in kv.Value)
                {
                    var s = SehirDonusum.Sektor(o.x, o.z, v.dunya);
                    string k = s.x + "_" + s.y;
                    d[k] = d.TryGetValue(k, out int n) ? n + 1 : 1;
                }
            return d;
        }

        static string Q(string s) => "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
        static string N(float f) => f.ToString("0.###", CultureInfo.InvariantCulture);

        /// <param name="ek">Kurulumun eklediği hazır JSON değerleri (anahtar → ham JSON); boş olabilir.</param>
        public static string Json(SehirVerisi v, SehirKitKayitlari kayit, SehirEvSecimi[] secim, string tarih, IDictionary<string, string> ek = null)
        {
            var sb = new StringBuilder(16384);
            int toplam = v.OrnekSayisi, renkli = 0, lodlu = 0;
            var adlar = new List<string>(v.ornek.Keys);
            adlar.Sort((a, b) => { int c = v.ornek[b].Count.CompareTo(v.ornek[a].Count); return c != 0 ? c : string.CompareOrdinal(a, b); });
            var malzemeler = new SortedDictionary<string, int>(StringComparer.Ordinal);
            var kitSay = new SortedDictionary<string, int>(StringComparer.Ordinal);
            var eksik = new List<string>();
            var satirlar = new List<string>();
            foreach (var ad in adlar)
            {
                var list = v.ornek[ad]; int rk = 0;
                foreach (var o in list) if (o.Renkli) rk++;
                renkli += rk;
                if (!kayit.modeller.TryGetValue(ad, out var m)) { eksik.Add(ad); continue; }
                string mat = m.mat ?? (m.tur == "zip" ? ad + " (prop prefabının kendi malzemeleri)" : "?");
                malzemeler[mat] = malzemeler.TryGetValue(mat, out int mn) ? mn + list.Count : list.Count;
                kitSay[m.kit] = kitSay.TryGetValue(m.kit, out int kn) ? kn + list.Count : list.Count;
                if (m.lod.Length > 1 || m.tur == "zip") lodlu += list.Count;
                satirlar.Add("  {\"ad\": " + Q(ad) + ", \"kit\": " + Q(m.kit) + ", \"tur\": " + Q(m.tur) + ", \"adet\": " + list.Count + ", \"renkli\": " + rk
                             + ", \"malzeme\": " + Q(mat) + ", \"lod\": " + (m.tur == "zip" ? 3 : Mathf.Max(1, m.lod.Length)) + ", \"carpisma\": " + Q(m.col)
                             + ", \"web_olcek\": " + N(m.webOlcek) + "}");
            }
            var sek = SektorDagilimi(v);
            int ns = SehirDonusum.SektorSayisi(v.dunya), enCok = 0;
            foreach (var kv in sek) enCok = Mathf.Max(enCok, kv.Value);
            var ev = Evler(v, secim);
            int bozuk = 0; foreach (var l in v.lamba) if (l.bozuk) bozuk++;

            sb.Append("{\n");
            sb.Append(" \"aciklama\": \"SON CEPHE şehir v2: model tekrar kullanım sayımı (SCSehirKurucu / SehirSayim üretir)\",\n");
            sb.Append(" \"tarih\": ").Append(Q(tarih)).Append(",\n");
            sb.Append(" \"tohum\": ").Append(v.tohum).Append(",\n \"dunya_m\": ").Append(N(v.dunya)).Append(",\n");
            sb.Append(" \"sektor\": {\"boy_m\": ").Append(N(SehirDonusum.SektorBoyu)).Append(", \"izgara\": \"").Append(ns).Append("x").Append(ns)
              .Append("\", \"ornek_olan\": ").Append(sek.Count).Append(", \"en_dolu_sektor_ornek\": ").Append(enCok).Append("},\n");
            sb.Append(" \"ornek_toplam\": ").Append(toplam).Append(",\n");
            sb.Append(" \"tekil_model\": ").Append(adlar.Count).Append(",\n");
            sb.Append(" \"tekil_malzeme\": ").Append(malzemeler.Count).Append(",\n");
            sb.Append(" \"model_basina_ortalama_kullanim\": ").Append(N(adlar.Count > 0 ? (float)toplam / adlar.Count : 0f)).Append(",\n");
            sb.Append(" \"renkli_ornek\": ").Append(renkli).Append(",\n \"lodlu_ornek\": ").Append(lodlu).Append(",\n");
            sb.Append(" \"kit_basina\": {"); bool ilk = true;
            foreach (var kv in kitSay) { sb.Append(ilk ? "" : ", ").Append(Q(kv.Key)).Append(": ").Append(kv.Value); ilk = false; }
            sb.Append("},\n \"malzeme_basina\": {"); ilk = true;
            foreach (var kv in malzemeler) { sb.Append(ilk ? "" : ", ").Append(Q(kv.Key)).Append(": ").Append(kv.Value); ilk = false; }
            sb.Append("},\n \"kayitta_olmayan\": ["); ilk = true;
            foreach (var e in eksik) { sb.Append(ilk ? "" : ", ").Append(Q(e)); ilk = false; }
            sb.Append("],\n \"evler\": {\"toplam\": ").Append(ev.toplam).Append(", \"sigmayan\": ").Append(ev.sigmayan).Append(", \"tur_uymayan\": ").Append(ev.turUymayan)
              .Append(", \"kat_uymayan\": ").Append(ev.katUymayan).Append(", \"olcek_sinirda\": ").Append(ev.olcekSinirda)
              .Append(", \"en_buyuk_tasma_m\": ").Append(N(ev.enBuyukTasma)).Append(", \"esleme\": {"); ilk = true;
            foreach (var kv in ev.esleme) { sb.Append(ilk ? "" : ", ").Append(Q(kv.Key)).Append(": ").Append(kv.Value); ilk = false; }
            sb.Append("}},\n \"altyapi\": {\"yol\": ").Append(v.yollar.Count).Append(", \"yol_cizgisi\": ").Append(v.cizgiler.Count).Append(", \"kaldirim\": ").Append(v.kaldirimlar.Count)
              .Append(", \"duvar\": ").Append(v.duvarlar.Count).Append(", \"ozel_yapi\": ").Append(v.ozel.Count).Append(", \"lamba\": ").Append(v.lamba.Count)
              .Append(", \"bozuk_lamba\": ").Append(bozuk).Append(", \"ates\": ").Append(v.ates.Count).Append(", \"duman\": ").Append(v.duman.Count)
              .Append(", \"yanik_izi\": ").Append(v.yanik.Count).Append(", \"zemin_boyasi\": ").Append(v.boya.Count).Append(", \"arac_noktasi\": ").Append(v.arac.Count).Append("},\n");
            if (ek != null)
                foreach (var kv in ek) sb.Append(" ").Append(Q(kv.Key)).Append(": ").Append(kv.Value).Append(",\n");
            sb.Append(" \"modeller\": [\n").Append(string.Join(",\n", satirlar)).Append("\n ]\n}\n");
            return sb.ToString();
        }
    }
}
