// Lobi, harita sayfası, indirmeler ve özel oda ekranlarının sınaması (gerçek geliştirme sunucusu, iki-üç oyuncu).
using System; using System.Linq; using System.Threading.Tasks; using SonCephe.Web.Ag; using SonCephe.Web.Arayuz;

static partial class ArayuzTesti
{
    /// <summary>İki oyuncuyu arkadaş yapar.</summary>
    static async Task Arkadas(SinamaUygulamasi a, SinamaUygulamasi b) { a.Istemci.Arkadaslar.IstekYolla(b.O.Ben, b.Istemci.Profil.Ad); var l = new System.Collections.Generic.List<LobiKisi>(); await Bekle(() => { l.Clear(); b.Istemci.Arkadaslar.GelenIstekler(l); return l.Count > 0; }); b.Istemci.Arkadaslar.Kabul(a.O.Ben); await Bekle(() => a.Istemci.Arkadaslar.Arkadas(b.O.Ben) && b.Istemci.Arkadaslar.Arkadas(a.O.Ben)); }

    static async Task Bolum_lobi()
    {
        var a = await Oyuncu("lba"); D("lobi açık", a.Y.Bul<LobiEkrani>() != null); await Cek(a, "lobi1", 600); D("UC ve ad görünür", Metin(a).Contains(Kit.Sayi(a.Istemci.Cuzdan.Uc)) && Metin(a).Contains("BAŞLAT"));
        await Bas(a, "harita"); D("harita sayfası", Metin(a).Contains("Klasik Mod")); await Cek(a, "harita1", 300); await Bas(a, "hr_ada"); D("harita seçildi", a.Istemci.Lobi.GecerliHarita == "ada"); await Bas(a, "tur"); await Cek(a, "harita2"); await Bas(a, "İkili"); D("tür ikili", a.O.Tur == 1); await Bas(a, "1. Şahıs"); D("birinci şahıs", a.Istemci.Lobi.GecerliMod == "ikili1");
        await Bas(a, "tur"); await Bas(a, "oto"); D("otomatik takım kapandı", !a.O.OtoTakim); await Bas(a, "oto"); await Bas(a, "Ambar"); await Cek(a, "harita3"); await Bas(a, "Eğitim"); await Bas(a, "hr_egitim"); await Bas(a, "TAMAM"); D("eğitim seçili", Metin(a).Contains("Eğitim Alanı") && Metin(a).Contains("Tek Kişilik"));
        await Bas(a, "basla"); D("eğitim yerelde açılır", a.egitim == 1); a.O.HaritaSec("canakkale");
        a.Paket.eksik["Harita_Canakkale"] = 83L << 20; a.Paket.eksik["Arac"] = 41L << 20; await Bas(a, "basla"); D("harita paketi sorulur", Metin(a).Contains("bu cihazda yok")); await Cek(a, "indir0"); await Bas(a, "İndir ve gir"); await Cek(a, "indir1"); D("indirme penceresi", Metin(a).Contains("DURDUR")); a.Paket.Dur(); await Uyu(60); D("durduruldu", a.Istemci.Eslesme.Durum == EslesmeDurumu.Yok); a.Y.HepsiniKapat(e => e is IndirmelerEkrani); a.Paket.eksik.Clear();
        var b = await Oyuncu("lbb"); await Arkadas(a, b); await a.Istemci.Lobi.DavetEt(b.O.Ben); D("davet kutusu", await Bekle(() => b.Y.Bul<DavetKutusu>() != null)); await Cek(b, "davet"); await Bas(b, "KATIL"); D("takım kuruldu", await Bekle(() => a.Istemci.Lobi.KisiSayisi == 2 && b.Istemci.Lobi.KisiSayisi == 2)); D("davet kutusu kapandı", b.Y.Bul<DavetKutusu>() == null);
        await Uyu(300); await Cek(a, "lobi2"); D("üyede HAZIR OL", Metin(b).Contains("HAZIR OL")); D("üye harita seçemez", !b.O.Lider); b.O.HaritaSec("ada"); D("üyenin kartında liderin haritası", b.O.HaritaAdi == "canakkale" || b.O.HaritaAdi == a.O.HaritaAdi, b.O.HaritaAdi);
        await Bas(a, "basla"); D("hazır olmayan uyarısı", Metin(a).Contains("hazır değil")); await Uyu(5200); await Bas(b, "basla"); D("üye hazır", await Bekle(() => a.Istemci.Lobi.Uyeler.Count == 1 && a.Istemci.Lobi.Uyeler[0].Hazir)); await Bas(a, "kisi_" + b.O.Ben); await Cek(a, "lobi3"); D("lider menüsü", Metin(a).Contains("Lobiyi devret") && Metin(a).Contains("Odadan at"));
        await Bas(a, "Lobiyi devret"); D("lider değişti", await Bekle(() => b.O.Lider && !a.O.Lider)); await Bas(b, "kisi_" + a.O.Ben); await Bas(b, "Odadan at"); D("atıldı", await Bekle(() => a.O.Takimda == false)); await Uyu(200); a.O.TurSec(0); a.O.HaritaSec("ambar"); a.Mac = null;
        await Bas(a, "basla"); D("maç bulundu", await Bekle(() => a.Mac != null, 15000)); await Cek(a, "lobi4"); b.Istemci.Lobi.TakimdanAyril();
    }
    /// <summary>Dolu takım: kendi bayrağı, mikrofon ve hoparlör düğmeleri isim kutularına ve yazışma satırına değmez.</summary>
    static async Task Bolum_lobitakim()
    {
        var L = new[] { await Oyuncu("lta"), await Oyuncu("ltb"), await Oyuncu("ltc"), await Oyuncu("ltd") }; var a = L[0]; var tur = typeof(SesKonusma).GetProperty("Tur"); await Bas(a, "harita"); await Bas(a, "tur"); await Bas(a, "Manga"); await Bas(a, "TAMAM");
        await a.Istemci.Istatistik.BayrakSec("tr"); await L[1].Istemci.Istatistik.BayrakSec("de"); foreach (var x in L) tur.SetValue(x.Istemci.Ses, SesTuru.Aktarma);
        for (int i = 1; i < 4; i++) { await Arkadas(a, L[i]); await a.Istemci.Lobi.DavetEt(L[i].O.Ben); int n = i; await Bekle(() => L[n].Y.Bul<DavetKutusu>() != null); await Bas(L[i], "KATIL"); await Bekle(() => a.Istemci.Lobi.KisiSayisi == n + 1); if (i == 1) { await Uyu(300); await Cek(a, "takim2"); } }
        await Uyu(5200); D("dört kişi", a.Istemci.Lobi.KisiSayisi == 4, a.Istemci.Lobi.KisiSayisi); D("kendi bayrağı", a.Istemci.Hesap.Bilgi.Ulke == "tr", a.Istemci.Hesap.Bilgi.Ulke); await Cek(a, "takim4"); a.Y.Bul<LobiEkrani>().HareketAc(); await Cek(a, "takim4j");
    }
    static async Task Bolum_oda()
    {
        var a = await Oyuncu("oda"); await Bas(a, "oda"); await Uyu(300); await Cek(a, "oda1"); await Bas(a, "oh_arena"); D("arena yazısı", Metin(a).Contains("Sekize sekiz")); await Bas(a, "oh_canakkale"); await Yaz(a, "sifre", "gizli"); await Bas(a, "kur"); D("oda kuruldu", await Bekle(() => a.Istemci.OzelOda.Oda != null)); await Uyu(100); await Cek(a, "oda2"); string no = a.Istemci.OzelOda.Oda.No;
        var b = await Oyuncu("odb"); await Bas(b, "oda"); D("listede", await Bekle(() => Metin(b).Contains("şifreli"))); await Cek(b, "oda3"); await Yaz(b, "no", no); await Bas(b, "gir"); D("şifre gerekir", await Bekle(() => b.Y.Yigin.Any(e => e.Kat == 300)) && b.Istemci.OzelOda.Oda == null, Metin(b)); await Yaz(b, "gsif", "gizli"); await Bas(b, "gir"); D("odaya girildi", await Bekle(() => b.Istemci.OzelOda.Oda != null));
        await Bas(b, "yer_1_2"); D("yer değişti", await Bekle(() => a.Istemci.OzelOda.Oda.Oyuncular.Any(u => u.Takim == 1 && u.Yer == 2))); await Bas(a, "ou_" + b.O.Ben); await Cek(a, "oda4"); await Bas(a, "Ayarlar"); await Cek(a, "oda5"); await Bas(a, "oh_ambar"); D("harita değişti", await Bekle(() => a.Istemci.OzelOda.Oda.Harita == "ambar")); await Uyu(100); await Cek(a, "oda6"); await Bas(a, "Odadan at"); D("atıldı", await Bekle(() => b.Istemci.OzelOda.Oda == null));
        await Bas(a, "obasla"); D("oda maçı", await Bekle(() => a.Mac != null, 15000)); 
    }
}
