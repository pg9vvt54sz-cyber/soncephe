using System;
using System.Collections.Generic;
using System.IO;
using SonCephe.Map;
using SonCephe.Web;
using SonCephe.Web.Arac;
using SonCephe.Web.Esya;
using SonCephe.Web.Ses;
using SonCephe.Web.Silah;

namespace SonCephe.EditorTools
{
    /// <summary>
    /// Silah, araç, eşya, desen ve ses tablolarının tutarlılığı: her kaydın dosyası var mı, modellerde görünüm bileşenlerinin aradığı düğümler var mı.
    /// Unity Editor açmadan da çalışır (Tools/Derleme/mantik/SilahKatalogTesti.cs).
    /// </summary>
    public static class WebKatalogKontrol
    {
        /// <summary>kok: Assets/SonCephe/Art/Web. Dönüş: denetlenen dosya sayısı.</summary>
        public static int Hepsi(string kok, List<string> sorun)
        {
            int say = 0; string V(string ad) => File.ReadAllText(Path.Combine(kok, "Veri", ad + ".json"));
            foreach (var t in new[] { "silahlar", "tutus", "desenler", "desen_sinir", "kutular", "araclar", "esyalar", "esya_yer", "sesler", "optik", "efekt_atlas" })
                if (!File.Exists(Path.Combine(kok, "Veri", t + ".json"))) { sorun.Add("Veri/" + t + ".json yok"); return 0; }
            SilahVeri.Kur(V("silahlar")); TutusVeri.Kur(V("tutus")); DesenVeri.Kur(V("desenler"), V("desen_sinir")); KutuVeri.Kur(V("kutular")); AracVeri.Kur(V("araclar")); EsyaVeri.Kur(V("esyalar"), V("esya_yer")); SesVeri.Kur(V("sesler"));

            HashSet<string> Model(string adres, string neden)
            {
                string f = Path.Combine(kok, adres + ".glb"); say++;
                if (!File.Exists(f)) { sorun.Add(adres + ".glb → " + neden + ": dosya yok"); return new HashSet<string>(); }
                var h = new HashSet<string>(); foreach (var n in new GlbBelge(File.ReadAllBytes(f)).Liste("nodes")) h.Add(SCJson.S(SCJson.Get(SCJson.O(n), "name"))); return h;
            }
            void Dugum(HashSet<string> h, string adres, params string[] adlar) { if (h.Count > 0) foreach (var a in adlar) if (!h.Contains(a)) sorun.Add(adres + " → " + a + ": düğüm yok"); }
            void Doku(string adres, string neden) { say++; if (!File.Exists(Path.Combine(kok, adres + ".png")) && !File.Exists(Path.Combine(kok, adres + ".jpg"))) sorun.Add(adres + " → " + neden + ": doku yok"); }

            if (SilahVeri.Hepsi.Count != 14) sorun.Add("silahlar.json: 14 silah beklenir, " + SilahVeri.Hepsi.Count + " var");
            foreach (var s in SilahVeri.Hepsi)
            {
                var h = Model(s.Model, "silah modeli"); Dugum(h, s.Model, "Govde");
                if (!s.fuze && !s.ustenDolum && s.parca == 1) Dugum(h, s.Model, "Sarjor");
                if (s.ustenDolum || s.parca > 1) Dugum(h, s.Model, "Fisek");
                if (!s.fuze && !DesenVeri.Sinir(s.id, out _)) sorun.Add("desen_sinir.json → " + s.id + ": sınır yok");
                foreach (var k in new[] { "Erkek", "Askim", "Can", "Elif", "Ahu", "Aysun", "Kumru" }) { var t = TutusVeri.Bul(k, s.id); if (t == null || t.sag == null || t.sag.parmak == null || t.sag.parmak.Length != 15) sorun.Add("tutus.json → " + k + "|" + s.id + ": sağ el eksik"); }
                if (TutusVeri.Profil(s.tur) == null) sorun.Add("tutus.json → " + s.tur + ": profil yok");
                foreach (var a in new[] { s.ses, s.sesUzak }) if (!string.IsNullOrEmpty(a) && SesVeri.Sec(a, 0f) == null) sorun.Add("sesler.json → " + a + ": " + s.id + " sesi yok");
            }
            foreach (var d in SilahVeri.Durbunler) Dugum(Model(d.Model, "dürbün"), d.Model, "Yakin", "Uzak");
            foreach (var e in SilahVeri.Eklentiler) Model(e.Model, "eklenti");
            foreach (var b in SilahVeri.Bicaklar) { Model("Silah/Bicak_" + b, "bıçak"); if (!DesenVeri.Sinir("Bicak_" + b, out _)) sorun.Add("desen_sinir.json → Bicak_" + b + ": sınır yok"); }
            foreach (var b in new[] { "Silah/ElBombasi", "Silah/SisBombasi", "Silah/Fuze", "Silah/Fuze_Ucan", "Desen/Silah_M416_6", "Desen/Kutu_kelebek", "Esya/Heykel", "Arac/NakliyeUcagi", "Esya/Ganimet_Sandigi", "Esya/Yardim_Sandigi" }) Model(b, "model");

            foreach (var d in DesenVeri.Desenler.Values) if (d.id != "M416.6" && d.esya != "eldiven" || d.id == "kiz") Doku(d.Doku, d.ad);
            foreach (var s in DesenVeri.Sandiklar.Values) if (KutuVeri.Bul(s.desen) == null) sorun.Add("kutular.json → " + s.id + ": sandığın gövdesi yok (" + s.desen + ")");
            foreach (var e in DesenVeri.Eldivenler.Values) if (DesenVeri.Bul(e.desen) == null) sorun.Add("desenler.json → " + e.id + ": eldivenin deseni yok (" + e.desen + ")");
            foreach (var k in KutuVeri.Hepsi.Values) { Dugum(Model(k.model, "sandık"), k.model, "Govde", "Amblem"); if (DesenVeri.Bul(k.id) == null) sorun.Add("desenler.json → " + k.id + ": sandık deseni yok"); }
            foreach (var e in DesenVeri.Efektler.Values) if (e.kutu.Length > 0 && KutuVeri.Bul(e.id) == null) sorun.Add("kutular.json → " + e.id + ": efektin sandığı yok");
            foreach (var v in SilahGorunum.Vitrin)
            {
                string a = v.Replace('.', '_'); Model("Desen/Ek_" + a, "vitrin parçası"); var h = Model("Desen/Vitrin_" + a, "öldürme sahnesi"); string f = Path.Combine(kok, "Desen/Vitrin_" + a + "_Oynatim.bytes"); say++;
                if (!File.Exists(f)) { sorun.Add("Desen/Vitrin_" + a + "_Oynatim.bytes yok"); continue; }
                var b = File.ReadAllBytes(f); int K = (int)BitConverter.ToSingle(b, 0), n = (int)BitConverter.ToSingle(b, 4);
                if (b.Length != 4 * (3 + (K + 1) * n * 11)) sorun.Add("Desen/Vitrin_" + a + "_Oynatim.bytes: boyu tutmuyor");
                for (int i = 0; i < n; i++) Dugum(h, "Desen/Vitrin_" + a, "P" + i);
            }

            foreach (var a in AracVeri.Hepsi)
            {
                if (!a.Modeli) continue;   // web'de modeli bulunmayan araç (KucukUcak)
                var h = Model(a.model, a.ad); if (a.boya.Length > 0) Doku(a.boya, a.ad);
                Dugum(h, a.model, "Yatma", "Kasa"); for (int i = 0; i < a.teker.Length; i++) Dugum(h, a.model, "Teker_" + i);
                if (a.direksiyonVar) Dugum(h, a.model, "Direksiyon", "Simit"); if (a.gidonVar) Dugum(h, a.model, "Gidon");
                if (a.siper || a.sinif == "zirh" && a.kuleNamluUcu.Length > 0) Dugum(h, a.model, "Kule", "Namlu_Mil"); if (a.siper && a.makineli) Dugum(h, a.model, "Kapak", "Namlu");
                if (a.jet) Dugum(h, a.model, "Kokpit_Hava", "Inis_Sol", "Inis_Sag"); if (a.hava == 1) Dugum(h, a.model, "Rotor", "Kuyruk_Rotor", "Rotor_Disk");
                if (a.koltuk.Length == 0 || a.can <= 0f || a.max <= 0f) sorun.Add("araclar.json → " + a.id + ": koltuk, can ya da hız eksik");
                if (a.motorAile.Length > 0) { var m = AracVeri.Motor(a.motorAile); if (m == null) sorun.Add("araclar.json → " + a.id + ": motor ailesi yok"); else for (int i = 0; i < m.frekans.Length; i++) if (SesVeri.Bul("motor_" + m.id + i) == null) sorun.Add("sesler.json → motor_" + m.id + i + " yok"); }
                if (a.ses.Length > 0 && SesVeri.Bul(a.ses) == null) sorun.Add("sesler.json → " + a.ses + ": " + a.id + " sesi yok");
            }
            foreach (var u in AracVeri.UcakBoyalari) Doku(u.Value, u.Key);

            foreach (var y in EsyaVeri.Yerler) { Model(y.Value.model, y.Key); if (y.Value.kutu.Length > 0) Model(y.Value.kutu, y.Key); if (y.Value.kovan.Length > 0) Model(y.Value.kovan, y.Key); }
            foreach (var s in SilahVeri.Hepsi) if (EsyaVeri.Yer("mermi:" + s.kalibre) == null) sorun.Add("esya_yer.json → mermi:" + s.kalibre + ": " + s.id + " mermisinin modeli yok");

            foreach (var s in SesVeri.Sesler.Values) { say++; if (!File.Exists(Path.Combine(kok, s.Adres + ".mp3")) && !File.Exists(Path.Combine(kok, s.Adres + ".wav"))) sorun.Add(s.Adres + ": ses dosyası yok"); }
            foreach (var f in Directory.GetFiles(Path.Combine(kok, "Ses"))) { string u = Path.GetExtension(f); if ((u == ".mp3" || u == ".wav") && SesVeri.Bul(Path.GetFileNameWithoutExtension(f)) == null) sorun.Add("Ses/" + Path.GetFileName(f) + ": tabloda yok"); }
            foreach (var T in new[] { SesVeri.Telsiz, SesVeri.Haykiris }) { if (T.Count == 0) sorun.Add("sesler.json: telsiz ya da haykırış tablosu boş"); foreach (var d in T.Values) foreach (var a in d.sesler) if (SesVeri.Bul(a) == null) sorun.Add("sesler.json → " + d.id + ": " + a + " yok"); }
            foreach (var c in SesVeri.Calmalar) if (SesVeri.Sec(c.ses, 0f) == null && !c.ses.StartsWith("ates_vz61") && !c.ses.StartsWith("zombi")) sorun.Add("sesler.json → " + c.kaynak + ": " + c.ses + " yok");
            return say;
        }
    }
}
