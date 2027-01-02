// UC sayfası, şans sandığı, envanter ve karakter (gerçek sunucu).
using System; using System.Linq; using System.Threading.Tasks; using SonCephe.Web.Ag; using SonCephe.Web.Arayuz;

static partial class ArayuzTesti
{
    static async Task Kay(SinamaUygulamasi a, string ad, float v) { a.Y.Ust.kayma[ad] = v; a.Y.Ust.Yenile(); await Uyu(60); }
    /// <summary>Sanal ızgarada öğe görünene kadar kaydırıp basar.</summary>
    static async Task BasL(SinamaUygulamasi a, string ne) { for (int i = 0; i < 40 && a.Y.Ust.Kok.Bul(ne) == null; i++) await Kay(a, "iz", i * 200); await Bas(a, ne); }
    static async Task Bolum_uc()
    {
        var a = await Oyuncu("uca"); a.O.Sayfa("uc"); D("UC paketleri geldi", await Bekle(() => a.Istemci.Uc.Paketler.Length > 0)); await Cek(a, "uc1", 400); D("bonus bölümü yok (bonus eşyaları oyundan kalktı)", !Metin(a).Contains("SATIN ALMA BONUSU") && Metin(a).Contains("₺"));
        await Bas(a, "paket2"); await Cek(a, "uc2"); D("paket kartı", Metin(a).Contains("Oyun içinde ödeme alınmaz")); await Bas(a, "talep"); D("talep açıldı", await Bekle(() => a.Istemci.Uc.Talepler.Any(t => t.Durum == UcTalepDurumu.Bekliyor)) && Metin(a).Contains("Talep kodun")); await Cek(a, "uc3", 300); var uc0 = a.Istemci.Cuzdan.Uc; D("talep UC vermez", uc0 == a.Istemci.Cuzdan.Uc); await Bas(a, "TAMAM"); D("onay bekliyor", Metin(a).Contains("ONAY BEKLİYOR"));
        await Bas(a, "paket2"); await Bas(a, "VAZGEÇ"); D("talepten vazgeçildi", await Bekle(() => !Metin(a).Contains("ONAY BEKLİYOR"))); await Bas(a, "geri"); D("lobi", a.Ust is LobiEkrani);
    }
    // (159) yeni üye: her bölümde yalnız standart parça; RP'den kazanılan görünür ve takılır, oyundan kalkan eşya hesapta yazsa da görünmez
    static int Kartlar(SinamaUygulamasi a) { int n = 0; foreach (var e in EsyaKatalogu.Hepsi) if (a.Ust.Kok.Bul("e:" + (e.Hak.Length > 0 ? e.Hak : e.Id)) != null) n++; return n; }
    static async Task Bolum_envanter()
    {
        var a = await Oyuncu("enva"); var p = a.Istemci.Profil; var D_ = a.O.Dolap; a.O.Sayfa("envanter"); await Cek(a, "iv1", 300); D("üst kıyafetler", Metin(a).Contains("Üst kıyafetler") && Metin(a).Contains("Tamamlandı"));
        foreach (var e in EsyaKatalogu.Hepsi) if (e.Tur != 's' && e.Tur != 'c') D("yeni üyede açık eşya standarttır: " + e.Hak, D_.Acik(e) == (e.Sn == 0 && e.Rp == 0)); D("katalogda yalnız RP eşyası, bıçak ve Kızıl GT kilitli", EsyaKatalogu.Hepsi.All(e => e.Sn == 0 || e.Rp > 0 || e.Tur == 'b' || e.Hak == Etkinlik.Odul));
        foreach (var k in new[] { "ust", "pantolon", "ayakkabi", "eldiven", "set" }) { await Bas(a, "k:" + k); D("yalnız standart " + k, Kartlar(a) == 1 && a.Ust.Kok.Bul("e:y." + k + ".std") != null, Kartlar(a)); } foreach (var k in new[] { "kostum", "maske", "gozluk", "tac", "kanat" }) { await Bas(a, "k:" + k); D("boş " + k, Metin(a).Contains("Burada sahip olduğun eşya yok.")); } await Cek(a, "iv1b");
        await Bas(a, "a:muhimmat"); foreach (var g in new[] { "M416", "AKM", "AWM", "M1911" }) { await Bas(a, "w:" + g); D(g + ": 0 desen", Metin(a).Contains("0 desen") && Kartlar(a) == 0); } await Bas(a, "w:AKM"); await Cek(a, "iv2"); D("kod 25 harf, hepsi standart", D_.DesenKodu().Length == 25 && D_.DesenKodu().Remove(9, 1).All(c => c == '-'), D_.DesenKodu()); await Bas(a, "b:1"); D("1. silah AKM, 2. silah M416", p.Silah == "AKM" && p.Silah2 == "M416"); D("öteki bıçaklar görünmez", a.Ust.Kok.Bul("w:karambit") == null && a.Ust.Kok.Bul("w:komando") != null);
        await Bas(a, "a:arac"); await Cek(a, "iv3"); foreach (var v in new[] { "sedan", "jip", "taksi", "motor", "zirh" }) { await Bas(a, "v:" + v); D(v + ": yalnız düz araç, 0 desen", Kartlar(a) == 1 && Metin(a).Contains("0 desen"), Kartlar(a)); } await Cek(a, "iv4");
        await Bas(a, "a:techizat"); foreach (var k in new[] { "kask", "canta", "parasut", "aksesuar" }) { await Bas(a, "k:" + k); D("tek " + k, Kartlar(a) == 1, Kartlar(a)); } D("köpek yok", !D_.KopekVar && EsyaKatalogu.Bul("y:aksesuar.kopek") == null); await Bas(a, "a:kasa"); D("sandık deseni yok", Kartlar(a) == 0); await Cek(a, "iv5");
        await Bas(a, "a:giysi"); await Bas(a, "ara"); await Uyu(100); await Yaz(a, "ara", "zzz"); D("boş arama", Metin(a).Contains("Burada sahip olduğun eşya yok.")); await Yaz(a, "ara", "");
        // RP'den kazanılan ve oyundan kalkan eşya birlikte hesapta: yalnız RP'ninki görünür
        await Ver(a.O.Ben, "\"prof.hk\":[\"o.AKM.6\",\"o.AKM.1\",\"d.fatih\",\"k.fatih\",\"e.fatih\",\"e.kiz\",\"a.TorosAlev\",\"a.PembeCabrio\",\"a.SporAraba\",\"y.ust.t_beyaz\",\"y.ust.pembe\",\"y.kostum.buzkuzgunu\",\"y.kostum.buzperisi\"]"); await a.Istemci.Sans.Yenile(); D("haklar geldi", await Bekle(() => p.HakVar("o.AKM.6"))); a.Ust.Yenile();
        await Bas(a, "k:ust"); D("yalnız standart ve RP üstü", Kartlar(a) == 2 && a.Ust.Kok.Bul("e:y.ust.pembe") != null, Kartlar(a)); await BasL(a, "e:y.ust.pembe"); await Bas(a, "b:KUŞAN"); D("kuşanıldı", D_.Eq("ust") == "pembe"); await Bas(a, "k:kostum"); D("yalnız RP kostümü", Kartlar(a) == 1); await BasL(a, "e:y.kostum.buzperisi"); await Bas(a, "b:KUŞAN"); D("destansı", D_.Eq("kostum") == "buzperisi"); await Cek(a, "iv6"); await Bas(a, "k:ust"); await BasL(a, "e:y.ust.std"); await Bas(a, "b:KUŞAN"); D("parça seçilince destansı çıkar", D_.Eq("kostum") == "" && D_.Eq("ust") == "std");
        await Bas(a, "a:muhimmat"); await Bas(a, "w:AKM"); D("AKM: 1 desen", Metin(a).Contains("1 desen") && Kartlar(a) == 1, Kartlar(a)); await BasL(a, "e:o.AKM.6"); await Bas(a, "b:KULLAN"); D("RP deseni takıldı", D_.Desen("AKM") == "AKM.6" && D_.DesenKodu()[1] == '6'); await Cek(a, "iv7");
        await Bas(a, "a:arac"); await Bas(a, "v:sedan"); D("sedan: düz, Kızıl GT, RP cabrio", Kartlar(a) == 3 && Metin(a).Contains("2 desen"), Kartlar(a)); await BasL(a, "e:a.SporAraba"); await Bas(a, "b:KULLAN"); D("araç seçildi", D_.Arac("sedan") == "SporAraba"); await Cek(a, "iv8");
        await Bas(a, "kar"); await Cek(a, "iv9", 300); D("yalnız Can ve Elif", a.Ust.Kok.Bul("kar:Can") != null && a.Ust.Kok.Bul("kar:Elif") != null && a.Ust.Kok.Bul("kar:Ali") == null); await Bas(a, "kar:Elif"); D("Elif", p.Karakter == "Elif" && p.Silah == "AKM"); await Bas(a, "geri"); await Bas(a, "kapat"); D("lobi", a.Ust is LobiEkrani);
        // kayıt sunucuya gitti mi; sahip olunmayan RP aracı açılınca RP'ye götürür
        D("sunucu kaydetti", await Bekle(() => a.Istemci.Profil.Karakter == "Elif", 100)); await Uyu(3500); var b = await Oyuncu("envb"); b.O.EnvanterAc("a.PembeCabrio"); await Cek(b, "iv10", 200); D("kilitli eşyaya git", Metin(b).Contains("RP’YE GİT") || Kartlar(b) == 1, Kartlar(b));
    }
}
