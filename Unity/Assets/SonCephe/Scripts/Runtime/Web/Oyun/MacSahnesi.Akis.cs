using System;
using System.Collections.Generic;
using SonCephe.Web.Ag;
using SonCephe.Web.Arayuz;
using SonCephe.Web.Hareket;
using SonCephe.Web.Harita;
using SonCephe.Web.Savas;
using SonCephe.Web.Surus;
using UnityEngine;

namespace SonCephe.Web.Oyun
{
    /// <summary>Maçın kare içi akışı: evreler, ölüm ve izleme, yeniden doğuş, sunucuya giden durum.</summary>
    public sealed partial class MacSahnesi
    {
        const float OlumIzleSn = 2.2f, ArenaIzleSn = 1.8f, IzleyiciBekleSn = 10f; readonly IzlemeKamerasi _izKam = new IzlemeKamerasi(); readonly List<string> _deneme = new List<string>(); float _olumT = -1f, _izBos; bool _izGoruldu, _govdeGizli; int _sonIzlenen = -1; Transform _izHedef; double _isikSn;
        /// <summary>Ölünce ya da arkadaşın maçında başkasının gözünden bakılıyor.</summary>
        public bool Izliyor => durum != null && durum.izliyor;

        void AkisSifirla() { _donecek = false; _olumT = -1f; _izBos = 0f; _izGoruldu = _govdeGizli = false; _sonIzlenen = -1; _isikSn = 0; _izKam.Sifirla(); if (_izHedef != null) { Destroy(_izHedef.gameObject); _izHedef = null; } }

        // ------------------------------------------------------------ başlangıç
        void IlkDurum(MacBaslangic b)
        {
            if (b == null) return; if (b.Harita == "ambar") MasaEkle(); if (Seyirci) { savas.oyuncuSavas.sag = false; savas.oyuncuSavas.can = 0f; GovdeGizle(true); return; } if (b.Donus == null) return;
            if (b.Donus.Arac >= 0) arac.KoltugaDon(b.Donus.Arac, b.Donus.Koltuk); if (!b.Donus.Sag) { _donecek = b.Donus.Revirde; GovdeGizle(true); _olumT = Time.time + .2f; }
        }
        void IlkMesaj(MacBaslangic b)
        {
            if (b == null) durum.DuyuruYaz("Eğitim alanı: silah ve malzemeyi masalardan al, araçlar arkada", 4f); else if (Seyirci || b.Donus != null && b.Donus.GeriDonus) return; else if (b.YerdeDogma) durum.DuyuruYaz("Süren maça katıldın · silahını çevrenden topla", 4f); else if (b.Donus != null) return; else if (ucak != null && ucak.Faz == UcusFazi.Bekleme) durum.DuyuruYaz("Bekleme alanı: silahları masalardan al ve dene", 4f); else if (!b.Arena) durum.DuyuruYaz("Maç başladı · silahını çevrenden topla", 3.5f);
        }
        /// <summary>Haritanın ışık saati: bekleme alanında 0, sonra maç saniyesi.</summary>
        double IsikSaati() { if (mac == null) return _isikSn; return mac.Faz == "bekle" ? 0 : Math.Max(0, mac.SavasSn); }

        // giris.js: bekleme alanının masalarındaki silahlar yalnız cihazdadır, uçağa binince kalkar
        void DenemeEkle() { if (_deneme.Count > 0) return; int i = 0; foreach (var (s, yer) in BeklemeAlani.Silahlar()) { string id = "bek" + i++; if (savas.yer.Ekle(id, "w_" + s, 1, yer) != null) _deneme.Add(id); } }
        void FazDegisti(UcusFazi f) { if (f == UcusFazi.Bekleme && savas != null) DenemeEkle(); }
        void UcagaBindi() { for (int i = 0; i < _deneme.Count; i++) savas.yer.Sil(_deneme[i]); _deneme.Clear(); savas.oyuncuSavas.toplama.Sil(); if (mac == null || mac.Faz != "savas") savas.Silahsiz(); }

        // ambar.js MASA: sıra, sunucudaki "t<sıra>" kimliğidir; eşya masada kalır, isteyene sunucu verir
        void MasaEkle() { if (harita == null || savas.yer.Bul("t0") != null) return; for (int i = 0; i < harita.Masalar.Length; i++) { var m = harita.Masalar[i]; savas.yer.Ekle("t" + i, m.Silah, m.Silah.StartsWith("m_", StringComparison.Ordinal) ? 130 : 1, m.Nokta, "", true, m.Yon); } }

        // ------------------------------------------------------------ ağ olayları (savaş kolundan sonra çalışır)
        void MacOlaylari(bool bagla)
        {
            if (bagla) { mac.ArenadaDogdum += ArenadaDogdum; mac.YenidenDogdu += Dogdu; mac.RevirdenKalktim += Kalktim; mac.KisiselUcagaBindim += Kisisel; mac.GeriDonuldu += GeriDonuldu; mac.ArenaDegisti += ArenaDegisti; mac.Kapandi += MacKapandi; mac.Oldu += BirOldu; mac.SavasBasladi += SavasBasladi; mac.KisilerDegisti += Kisiler; arac.YayaDuzeltildi += Duzeltildi; }
            else { mac.ArenadaDogdum -= ArenadaDogdum; mac.YenidenDogdu -= Dogdu; mac.RevirdenKalktim -= Kalktim; mac.KisiselUcagaBindim -= Kisisel; mac.GeriDonuldu -= GeriDonuldu; mac.ArenaDegisti -= ArenaDegisti; mac.Kapandi -= MacKapandi; mac.Oldu -= BirOldu; mac.SavasBasladi -= SavasBasladi; mac.KisilerDegisti -= Kisiler; if (arac != null) arac.YayaDuzeltildi -= Duzeltildi; }
        }
        void Kisiler(IReadOnlyList<MacKisi> l) => GiyimTazele(); void SavasBasladi(SavasBilgisi b) => GiyimTazele();
        // Çanakkale'de taraf ve rol savaş başlarken belli olur
        void GiyimTazele() { if (oyuncu == null || mac.Baslangic == null || mac.Baslangic.Harita != "canakkale") return; oyuncu.GiyimYaz(MacGiyimi.Ben(mac, istemci.Lobi.Secim, Karakter.KarakterKatalog.Hazir, MacAyarlari.Acik("hideHelmet"))); }
        void ArenadaDogdum(ArenaDogusu o) { if (mac.Baslangic.Harita == "ambar") MasaEkle(); if (!o.Sag) { GovdeGizle(true); if (_olumT < 0f && !durum.izliyor) _olumT = Time.time + .2f; return; } YereKoy(o.Konum, o.Yon); Canlandi(); }
        void ArenaDegisti(ArenaFazi f) { if (f.Faz == "don" && mac.Baslangic.Harita == "ambar") MasaEkle(); }
        void Kalktim(RevirdenCikis o) { YereKoy(o.Konum, o.Yon); Canlandi(); } void Dogdu(DogmaOlayi o) { if (o.Kisi != mac.Ben) return; if (!savas.oyuncuSavas.sag) savas.oyuncuSavas.Dirilt(); Canlandi(); } void Kisisel(int kalan, KisiselUcak u) { if (!savas.oyuncuSavas.sag) { savas.oyuncuSavas.Dirilt(); savas.Silahsiz(); } Canlandi(); }
        /// <summary>Aynı maça yeniden bağlanıldı: yer sunucunun bildirdiğidir; araç ve çanta kendi kollarında yerleşir.</summary>
        void GeriDonuldu(MacBaslangic b) { var d = b.Donus; if (d == null || Seyirci) return; if (d.Sag && d.Yer == MacYeri.Yer && d.Arac < 0 && Vector3.Distance(oyuncu.Yer, d.Konum) > 12f) YereKoy(d.Konum, d.Yon); if (d.Sag && durum.izliyor) Canlandi(); else if (!d.Sag && _olumT < 0f) { _donecek = d.Revirde; _olumT = Time.time + .2f; } }
        void MacKapandi(MacKapanisi n) { if (n == MacKapanisi.IzlemeKoptu && durum != null) durum.DuyuruYaz("Bağlantı koptu, izleme kapandı", 2f); }

        /// <summary>Yayayken sunucu yerimi kabul etmedi (web/mac.js duz): kabul ettiği son yere konurum. Yapılmazsa sunucu beni orada sanmayı sürdürür: mermim, topladığım eşya ve ötekilerin gördüğü yer ona göredir. Bakış ve kamera değişmez.</summary>
        void Duzeltildi(Vector3 p) { if (!Hazir || Seyirci || mac == null || mac.Faz == "bekle" || !savas.oyuncuSavas.sag || ucak != null && ucak.Faz == UcusFazi.Ucak) return; oyuncu.hareket.YerDuzelt(p); }

        void YereKoy(Vector3 p, float yon) { var y = Yerde(p); if ((y - p).sqrMagnitude > 1e-4f || (oyuncu.Yer - y).sqrMagnitude > .25f) oyuncu.hareket.Isinlan(y, yon); }
        // can55.js oldum: doğma hakkı olan ölünce izleme açılmaz, 6 sn sonra rastgele bir yerde doğar
        bool _donecek; void BirOldu(OlumOlayi o) { if (o.Kisi == mac.Ben) _donecek = o.Donecek; }
        void Canlandi() { _donecek = false; _olumT = -1f; if (durum.izliyor) IzlemeBitir(); GovdeGizle(false); oyuncu.hareket.kilitli = ucak != null && ucak.Faz == UcusFazi.Ucak; if (oyuncu.hareket.animator != null) oyuncu.hareket.animator.Sifirla(); savas.ceset.Sil(oyuncu.hareket.animator != null ? oyuncu.hareket.animator.transform : null); if (oyuncu.kamera != null) oyuncu.kamera.Sifirla(); }

        // ------------------------------------------------------------ ölüm ve izleme
        void Oldum() { if (mac == null) return; if (arac.surucu.Aracta) arac.surucu.Birak(); _olumT = Time.time + (mac.Baslangic != null && mac.Baslangic.Arena ? ArenaIzleSn : OlumIzleSn); if (_asker != null) _asker.Sus(); }
        void GovdeGizle(bool g) { if (_govdeGizli == g || oyuncu == null) return; _govdeGizli = g; oyuncu.TumuGizle(g); if (savas != null) savas.oyuncuSavas.govdeYok = g; }

        void IzlemeKare(float dt)
        {
            if (mac == null) return; if (_olumT >= 0f && !_donecek && Time.time >= _olumT) { _olumT = -1f; IzlemeAc(); } if (!durum.izliyor) return; var iz = istemci.Izleme; int no = iz.Kisi; if (no < 0) { iz.Sonraki(); no = iz.Kisi; } if (uzak != null) uzak.Izlenen = no;
            if (no != _sonIzlenen) { _sonIzlenen = no; _izKam.Sifirla(); }
            Vector3 yer = default; var k = no >= 0 ? mac.AnlikKisi(no) : null; bool var = k != null && uzak != null && uzak.Yer(no, out yer, out _); if (Seyirci && !_izGoruldu) { if (var) _izGoruldu = true; else if ((_izBos += dt) > IzleyiciBekleSn) { _izGoruldu = true; Bit("Maçın görüntüsü alınamadı"); return; } }
            if (!var) return; if (_izHedef == null) { _izHedef = new GameObject("IzlemeHedefi").transform; _izHedef.SetParent(transform, false); harita.Hedef = _izHedef; } _izHedef.position = yer; if (oyuncu.kamera == null) return;
            if (k.Yer == MacYeri.Ucak && _izUcak != null && _izUcak.Kamera(mac.SavasSn, k, out var kp, out var kq)) { oyuncu.kamera.Fov = 62f; oyuncu.kamera.DisaridanYaz(kp, kq, kp, kq * Vector3.forward, false, dt); return; }
            _izKam.Kare(oyuncu.kamera, k, yer, (float)Gorus.TabanFov(false, KontrolAyari.FovT, KontrolAyari.FovF), dt);
        }
        void IzlemeAc() { if (durum.izliyor || savas.oyuncuSavas.sag) return; if (istemci.Izleme.Kisi < 0 && !istemci.Izleme.Sonraki() && istemci.Izleme.Adaylar().Count == 0) { _olumT = Time.time + .5f; return; } durum.izliyor = true; GovdeGizle(true); if (oyuncu.kamera != null) oyuncu.kamera.disKamera = true; _izKam.Sifirla(); }
        void IzlemeBitir() { durum.izliyor = false; _sonIzlenen = -1; if (uzak != null) uzak.Izlenen = -1; if (istemci != null) istemci.Izleme.Birak(); if (oyuncu.kamera != null) { oyuncu.kamera.disKamera = false; oyuncu.kamera.Sifirla(); } if (harita != null) harita.Hedef = oyuncu.kok.transform; if (_izHedef != null) { Destroy(_izHedef.gameObject); _izHedef = null; } }

        // ---- arkadaşın maçını izleme: bekleme alanı ve uçak yalnız görüntüdür
        void IzleyiciKur(MacBaslangic b) { if (oyuncu.kamera != null) oyuncu.kamera.disKamera = true; if (b.Arena || b.YerdeDogma) return; if (b.Faz == "bekle") _izAlan = new BeklemeAlani(transform); if (b.Giris.Yol.Length >= 4) _izUcak = new IzleyiciUcagi(transform, b); }
        void IzleyiciBirak() { if (_izAlan != null) { _izAlan.Sil(); _izAlan = null; } if (_izUcak != null) { _izUcak.Sil(); _izUcak = null; } }

        // ------------------------------------------------------------ kare
        void Update()
        {
            if (savas == null || oyuncu == null || oyuncu.kok == null || durum == null || arac == null || baglar == null) return; float dt = Mathf.Min(Time.deltaTime, .05f); if (dt <= 0f) return; if (_sonuc != null) _sonuc.Kare(dt); if (_durdu) return; _isikSn += dt;
            var o = savas.oyuncuSavas; var su = arac.surucu; var h = oyuncu.hareket; o.arac = su.Aracta ? su.arac.No : -1; o.surucu = su.Sofor; o.sarkma = (float)su.sarkma.sark; o.aracSilah = su.Silahli; o.aracKilitli = su.Kilitli;
            h.baglam.oyunda = Hazir && !durum.izliyor && _toren == null && !PencereAcik; if (mac != null && mac.Baslangic != null && mac.Baslangic.Fpp && o.sag && !su.Aracta) h.baglam.fpp = true; if (_izAlan != null && mac.Faz != "bekle") { _izAlan.Sil(); _izAlan = null; } if (_izUcak != null) _izUcak.Kare(mac.SavasSn);
            var at = durum.atlayis; if (ucak != null) { at.ucakVar = ucak.Faz == UcusFazi.Ucak; durum.atlayis = at; } if (uzak != null) uzak.Kare(dt); baglar.Kare(dt); if (egitim != null) egitim.Kare(dt); if (_asker != null) _asker.Kare(dt);
            if (Hazir && mac != null && mac.Acik && !Seyirci && mac.Baslangic != null) { var q = oyuncu.DurumOku(arac, ucak); mac.DurumGonder(in q); }
        }
        void LateUpdate()
        {
            if (savas == null || oyuncu == null || oyuncu.kok == null || durum == null) return; float dt = Mathf.Min(Time.deltaTime, .05f); if (dt <= 0f) return; if (_sonuc != null) _sonuc.SonKare(dt); if (_durdu) return; if (_toren != null) _toren.Kare(dt); else IzlemeKare(dt); if (_kalkan != null) _kalkan.Kare(dt);
        }
    }
}
