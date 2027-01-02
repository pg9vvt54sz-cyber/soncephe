using System;
using System.Collections.Generic;
using SonCephe.Web.Esya;
using SonCephe.Web.Hareket;
using SonCephe.Web.Oyun;
using SonCephe.Web.Ses;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    // Yerden ve sandıktan alma, bırakma, iyileşme, takım arkadaşını kaldırma, hasar ve ölüm (web/game.js pickUp, silahAl, kullan, startAct, updateAct, Player.damage).
    public sealed partial class OyuncuSavas
    {
        readonly List<YerdekiEsya> _yakin = new List<YerdekiEsya>(32); int _yakinImza; float _yakinT;
        /// <summary>2,2 m içindekiler, yakından uzağa.</summary>
        public IReadOnlyList<YerdekiEsya> Yakinda => _yakin;

        void EsyaKur()
        {
            toplama.Var = l => l.sandik != null ? S.sandik.Bul(l.id) == l : S.yer.Bul(l.id) == l && (l.yer - Yer).sqrMagnitude < ToplamaSirasi.Uzak * ToplamaSirasi.Uzak; toplama.Hareket = AlHareketi; toplama.Al = Aldim;
            toplama.Sor = (l, elle) => { l.yuva = canta.ElYuva == 1 ? 1 : 0; if (Net) Mac.EsyaAl(l.id, elle || l.sandik != null, l.yuva); };
        }
        // eşya hemen alınır; uzanma hareketi arka arkaya toplarken her eşyada baştan başlamaz
        double _alHareket = -9e9; void AlHareketi(YerdekiEsya l, double sure)
        {
            bool dur = G.hiz < .3 && G.durus == 0; if (H.animator == null || El == ElIsi.Bomba || H.animator.SandikVar || S.Ms - _alHareket < (dur ? 800 : 380)) return; _alHareket = S.Ms; // dururken çömelip alır, yürürken eğilmeden uzanır
            bool ele = l.Silah && (Sirtta || canta.Elde == null || canta.Yuva[0] != null && canta.Yuva[1] != null); H.animator.Eylem(ele ? "Al_Silah" : "Al", dur ? ele ? 1f : .9f : .5f);
        }

        /// <summary>Eşya çantaya girer: çevrim dışında kendi kuralıyla, çevrim içinde sunucu verince (EsyaKalkti).</summary>
        void Aldim(YerdekiEsya l, bool elle)
        {
            elle |= l.sandik != null; string k = l.tur; int kask = canta.KaskSeviye, kam = canta.Kamuflaj; double kap = canta.Kapasite; if (l.Silah)
            {
                string ad = k.Substring(2); if (Bicakta) BicakAl(false, false); var r = canta.SilahAl(ad, l.yuva, elle, S.cnk && l.id.Length > 0 && l.id[0] == 'h'); l.yuva = -1;
                if (r.eski != null && !S.egitim) YereBirak("w_" + r.eski, 1); if (r.ele) { SilahSecildi(.12); _hizliAl = .4f; if (r.yuva >= 0) tasiyici.Ele(r.yuva, true); } _silahYaz = true;
            }
            else if (!canta.Ekle(k, l.adet, elle, Net)) return;
            if (canta.Kapasite != kap) S.yer.DoluSifirla(); if (canta.KaskSeviye != kask && !H.baglam.fpp && !K.Ates && !K.nisanIstek && El != ElIsi.Bomba && H.animator != null) H.animator.Eylem("Kask_Tak", 1.15f);
            if (canta.Kapasite != kap || canta.Kamuflaj != kam || canta.KaskSeviye != kask) S.GiyimYaz(); S.durum.AlindiYaz(k, l.Silah ? 1 : l.adet); if (l.sandik != null) S.sandik.Cikar(l.id); else if (!l.masa) S.yer.Sil(l.id); S.CantaDegisti();
        }
        /// <summary>Sunucunun yanıtı: eşya bana verildi.</summary>
        internal void Verildi(YerdekiEsya l, int adet, bool elle) => toplama.Onay(l, adet > 0 ? adet : l.adet, elle);

        void ToplaKare(float dt)
        {
            S.yer.Kare(Yer, Havada, _yakin); if (yarali) _yakin.Clear(); bool olur = Yaya && !Suda; toplama.Cevrimici = Net; toplama.Otomatik = SavasAyari.OtoAl; toplama.OtoKask = SavasAyari.OtoKask; toplama.Kare(dt, S.Ms, _yakin, olur, K.Ates || K.nisanIstek || bomba.Hal != BombaHali.Yok || Kaldiriyor);
            if ((_yakinT -= dt) > 0f) return; _yakinT = .06f; YakinYaz();
        }
        void YakinYaz()
        {
            int im = 17; for (int i = 0; i < _yakin.Count && i < 24; i++) im = im * 31 + _yakin[i].id.GetHashCode() + (canta.Onerilen(_yakin[i].tur) ? 7 : 0); if (!Yaya) im = 1; if (im == _yakinImza) return; _yakinImza = im; var L = S.durum.yakinda; L.Clear();
            if (Yaya) for (int g = 0; g < 2 && L.Count < 12; g++) for (int i = 0; i < _yakin.Count && L.Count < 12; i++) { var l = _yakin[i]; bool on = canta.Onerilen(l.tur); if (on == (g == 0)) L.Add(Satir(l, on)); } S.durum.yakinSurumu++;
        }
        YerEsyasi Satir(YerdekiEsya l, bool on) => new YerEsyasi { id = l.tur, ad = SavasCantasi.EsyaAdi(l.tur), anahtar = l.id, adet = l.adet, uzaklik = l.uzak, sandikta = l.sandik != null, onerilen = on };
        internal void SandikYaz()
        {
            var L = S.durum.sandikta; L.Clear(); var a = S.sandik.Acik; if (a != null) { S.durum.sandikAdi = a.ad; S.durum.sandikDeseni = a.desen; foreach (var s in S.sandik.Penceredekiler) foreach (var l in s.esya) L.Add(Satir(l, canta.Onerilen(l.tur))); } else S.durum.sandikAdi = S.durum.sandikDeseni = ""; S.durum.sandikSurumu++;
        }
        /// <summary>Oyuncu listeden seçti: yerdeki ya da açık sandıktaki eşya.</summary>
        public void Al(string anahtar) { var l = S.yer.Bul(anahtar) ?? S.sandik.Bul(anahtar); if (l == null) return; l.dolu = false; toplama.Sirala(l, true, Yaya && !Suda); }
        /// <summary>Açık sandıktan işe yarayanların hepsi.</summary>
        public void HepsiniAl() { if (S.sandik.Acik == null) return; foreach (var s in S.sandik.Penceredekiler) foreach (var l in s.esya) if (canta.Onerilen(l.tur)) toplama.Sirala(l, true, Yaya && !Suda); }

        /// <summary>Eşya .8 m öne düşer; çevrim içinde sunucu yere koyar (EsyaDustu).</summary>
        void YereBirak(string tur, int adet)
        {
            var f = H.Bakis; f.y = 0f; var y = Yer + f.normalized * .8f; if (Net) { Mac.EsyaBirak(SavasCantasi.AgAdi(tur), adet, y); return; } y.y = SavasDunyasi.Aktif.Zemin(y.x, y.z, y.y + .5f); var l = S.yer.Ekle(S.yer.YeniNo(), tur, adet, y); if (l != null) l.gorIlk = S.Ms;
        }
        public void Birak(string id, int adet)
        {
            if (!sag || S.egitim) return; bool gy = SavasCantasi.Giyili(id), kask = gy && id == canta.UstKask, zirh = kask || gy && id == canta.UstYelek;
            if (gy && yarali) return; if (gy && !zirh && id == canta.UstCanta && !canta.CantaCikar) { S.Duyur("Önce çantadaki eşyaları azalt", 1.8f); return; }
            if (zirh && Net && (Mac.Baslangic == null || !Mac.Baslangic.ZirhAtilir)) { S.Duyur("Kask ve yelek atma sunucu güncellenince açılır", 2.2f); return; }
            int n = canta.Birak(id, adet); if (n <= 0) return; if (zirh && Net) { var f = H.Bakis; f.y = 0f; Mac.ZirhBirak(id, Yer + f.normalized * .8f); } else YereBirak(id, n); if (gy) { S.GiyimYaz(); S.yer.DoluSifirla(); } Ses("esya_al", .4f, .8f); S.CantaDegisti();
        }
        public void YuvaBirak(int yuva)
        {
            if (!sag || yarali || yuva < 0 || yuva > 2) return; string ad = canta.YuvaBirak(yuva, out bool elde); if (ad == null) return; if (!S.egitim) YereBirak("w_" + ad, 1); if (elde) { atis.SilahDegisti(0); K.NisanBirak(); if (canta.Elde != null) SilahSecildi(.4); else Sirtta = true; } _silahYaz = true; Ses("silah_cek", .5f, .8f); S.CantaDegisti();
        }

        // ------------------------------------------------------------------ iyileşme
        /// <summary>Çantadaki sargı, ilk yardım ya da enerji içeceği (web kullan); kullanılamıyorsa nedeni yazılır.</summary>
        public void Kullan(string k)
        {
            if (iyi.Esya != null) { IyilesmeDur(); return; } if (!sag || yarali || Havada || Agirda || !Aracta && Tirman) return; if (Suda && !Aracta) { S.Duyur("Suda kullanılamaz", 1.2f); return; } // araçta şoför de yolcu da kullanır (web kullanilir)
            if (!(canta.Esya.Al(k) > 0)) { S.Duyur("İyileştirme malzemen yok", 1.2f); return; }
            if (!IyilesmeMotoru.Yarar(k, can, iyi.Enerji)) { EsyaVeri.Iyilestir(k, out var i); S.Duyur(k == "enerji" ? "Enerjin zaten dolu" : can >= 100 ? "Canın dolu" : SavasCantasi.EsyaAdi(k) + " en çok " + i.tavan.ToString("0") + " cana kadar doldurur", 1.4f); return; }
            if (!iyi.Basla(k)) return; atis.DolumIptal(); _inc = -1; Ses("iyiles", .6f); if (Aracta) K.NisanBirak(); var a = H.animator; if (a != null && !Aracta) { a.icecek = k == "enerji"; a.Eylem("Heal_Use", (float)iyi.Sure, true); } S.CantaDegisti(); // araçta oturuş bozulmaz: yalnız çubuk dolar
        }
        public void IyilesmeDur() { if (iyi.Esya == null) { KaldirmaBirak(); return; } IyilesmeSil(); S.Duyur("İyileşme iptal edildi", 1f); }
        void IyilesmeKes(string neden) { if (iyi.Esya == null) return; IyilesmeSil(); S.Duyur("İyileşme iptal: " + neden, 1f); }
        void IyilesmeSil() { iyi.Iptal(); if (H.animator != null) { H.animator.JestBirak(); H.animator.EylemBirak(); } }
        void IyilesmeKare(float dt)
        {
            if (iyi.Esya == null) { if (!Kaldiriyor) S.durum.islem = default; return; } string ip = yarali || !sag ? "yaralandın" : K.Ates && !Sirtta && (!Aracta || aracSilah) ? "ateş" : bomba.Mesgul > 0 ? "bomba" : yakin.Bekleme > 0 || yakin.YumrukBekleme > 0 ? "vuruş" : G.vy > 2 && !Aracta ? "zıplama" : null; if (ip != null) { IyilesmeKes(ip); return; }
            string e = iyi.Esya; double s = iyi.Sure; string b = iyi.Kare(dt); if (b != null)
            {
                canta.Kullan(b); if (Net && S.Sahada) Mac.Iyiles(b); if (b == "enerji") iyi.Enerji = 100; else if (!Net || !S.Sahada) can = (float)IyilesmeMotoru.Uygula(b, can); if (H.animator != null) { H.animator.JestBirak(); H.animator.EylemBirak(); } S.durum.islem = default; S.CantaDegisti(); return;
            }
            S.durum.islem = new IslemCubugu { yazi = SavasCantasi.EsyaAdi(e), gecen = (float)iyi.Gecen, sure = (float)s };
        }

        // ------------------------------------------------------------------ kaldırma
        int _kal = -1; float _kalT; Vector3 _kalYer; float _yardimT = -99f; bool _kaldirildim; const float KaldirSn = 4f, KaldirUzak = 2.6f;
        public bool Kaldiriyor => _kal >= 0; /// <summary>Kaldırdığım kişi; −1 yok.</summary>
        internal int Kaldirilan => _kal; /// <summary>Beni kaldıran kişi; −1 yok.</summary>
        public int Kaldiran => Net ? Mac.Kaldiran : -1;
        SavasHedefi KaldirAday()
        {
            if (!Net || !Yaya) return null; SavasHedefi b = null; float en = KaldirUzak; var L = SavasHedefi.Hepsi; for (int i = 0; i < L.Count; i++) { var u = L[i]; if (u.ben || u.dusman || !u.yasiyor || !u.yarali) continue; var a = Mac.AnlikKisi(u.no); if (a != null && a.Kaldirildi) continue; float d = Vector3.Distance(u.konum, Yer); if (d < en) { en = d; b = u; } } return b;
        }
        /// <summary>Duruma göre çıkan düğmeler (web findAct).</summary>
        internal void Eylemler(List<EylemDugmesi> L)
        {
            if (!sag || !S.Sahada && !S.egitim) return; if (yarali) { if (Net && !_kaldirildim && Time.time - _yardimT > 6f && AyaktaVar()) L.Add(new EylemDugmesi { id = "yardim", yazi = "YARDIM İSTE", simge = "yardim" }); return; } if (!Yaya || Agirda) return;
            if (Kaldiriyor) { L.Add(new EylemDugmesi { id = "kaldir", yazi = "İLK YARDIM", simge = "kaldir" }); return; } if (KaldirAday() != null) L.Add(new EylemDugmesi { id = "kaldir", yazi = "İLK YARDIM", simge = "kaldir" }); else if (S.sandik.Acik == null && S.sandik.Yakin(Yer) != null) L.Add(new EylemDugmesi { id = "sandik", yazi = "SANDIĞI AÇ", simge = "sandik" });
        }
        bool AyaktaVar() { foreach (var u in Mac.Uyeler) { if (u.No == Mac.Ben) continue; var a = Mac.AnlikKisi(u.No); if (a != null && a.Sag && !a.Yarali) return true; } return false; }
        internal bool Eylem(string id)
        {
            switch (id)
            {
                case "yardim": if (!Net || !yarali || Time.time - _yardimT <= 6f) return true; _yardimT = Time.time; Mac.YardimIste(); S.Duyur("Takımına yardım çağrısı gitti", 1.6f); Ses("ui_onay", .6f); return true;
                case "sandik": S.sandik.Ac(S.sandik.Yakin(Yer)); return true; case "sandik_kapat": S.sandik.PencereKapat(); return true;
                case "kaldir": if (Kaldiriyor) return true; var h = KaldirAday(); if (h == null) return true; _kal = h.no; _kalT = 0f; _kalYer = Yer; Mac.KaldirmayaBasla(_kal); K.NisanBirak(); atis.DolumIptal(); if (G.durus == 2) H.Mantik.DurusYap(1); if (H.animator != null) H.animator.Eylem("Kaldir", KaldirSn, true); return true;
            }
            return false;
        }
        void KaldirmaKare(float dt)
        {
            if (_kal < 0) return; var h = SavasHedefi.Bul(_kal); if (!sag || yarali || h == null || !h.yarali || Vector3.Distance(Yer, _kalYer) > 1.2f || Vector3.Distance(h.konum, Yer) > 3f) { KaldirmaBirak(); return; }
            _kalT += dt; S.durum.islem = new IslemCubugu { yazi = "İlk yardım", gecen = Mathf.Min(_kalT, KaldirSn), sure = KaldirSn }; if (_kalT > KaldirSn + 2f) KaldirmaSil();   // onayı sunucu verir
        }
        void KaldirmaSil() { if (_kal < 0) return; _kal = -1; S.durum.islem = default; if (H != null && H.animator != null) { H.animator.JestBirak(); H.animator.EylemBirak(); } }
        void KaldirmaBirak() { if (_kal < 0) return; if (Net) Mac.KaldirmayiBirak(_kal); KaldirmaSil(); S.Duyur("İptal edildi", 1.2f); }
        internal void KaldirmaBitti(int kisi) { if (_kal == kisi) KaldirmaSil(); }

        // ------------------------------------------------------------------ can
        /// <summary>Sunucunun bildirdiği can (Mac.CanDegisti).</summary>
        internal void CanGeldi(in Ag.CanOlayi o)
        {
            bool yeni = o.Yarali && !yarali, kask = canta.KaskSeviye > 0 && canta.KaskDayanim > 0; can = o.Can; iyi.Enerji = o.Enerji; canta.Yelek = o.Zirh; canta.KaskSeviye = o.KaskSeviyesi; canta.KaskDayanim = o.KaskDayanimi; if (kask && !(canta.KaskSeviye > 0 && canta.KaskDayanim > 0) && o.Hasar > 0 && S.Sahada) { S.Duyur("Kask kırıldı!", 1.5f); S.GiyimYaz(); }
            if (o.Yarali) { kan = o.Kan; if (yeni) Yaralan(); } else if (yarali) Kalktim(); if (o.Hasar > 0) Vuruldum(o.Hasar, o.YerVar ? o.VuranYeri : (Vector3?)null, o.HasarTuru); S.CantaDegisti();
        }
        void Vuruldum(float n, Vector3? yer, string tur)
        {
            float yon = float.NaN; if (yer.HasValue) { var d = yer.Value - Yer; yon = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; if (H.animator != null) H.animator.Vurul(Yan(Mathf.DeltaAngle(H.transform.eulerAngles.y, yon)), n); bulanik.Isabet(n, S.KareHizi); }
            else if (tur == "mermi") bulanik.Isabet(n, S.KareHizi); optik.Vuruldu(); if (n > 8f) Titret(); if (yer.HasValue && H.kamera != null) H.kamera.Vuruldu(n, Mathf.DeltaAngle(YonY, yon)); S.durum.HasarYaz(n, yon);
        }
        /// <summary>Yerel oyuncuya göre açı (derece) → vurulan yan.</summary>
        public static VurusYonu Yan(float aci) => Mathf.Abs(aci) < 45f ? VurusYonu.On : Mathf.Abs(aci) > 135f ? VurusYonu.Arka : aci < 0f ? VurusYonu.Sol : VurusYonu.Sag;
        internal void Bayildim() { if (!yarali && sag) { kan = 60; can = 0; Yaralan(); } }
        internal void Kaldirildim() { if (yarali) { can = Mathf.Max(can, 30f); Kalktim(); } }
        /// <summary>Tırmanma ve zıplama doldurmayı ve iyileşmeyi keser.</summary>
        internal void IsBirak() { atis.DolumIptal(); IyilesmeKes("zıplama"); }
        internal void Kapat() { tasiyici.Kapat(); goz.Kapat(); ses.Temizle(); if (H != null && H.kamera != null) { H.kamera.tepme = H.kamera.tepmeYatis = H.kamera.tepmeSekme = 0; H.kamera.buyutme = 1; } }
        void Yaralan() { yarali = true; kan = kan > 0 ? kan : 60; atis.DolumIptal(); if (iyi.Esya != null) IyilesmeKes("yaralandın"); iyi.Enerji = 0; K.NisanBirak(); KaldirmaBirak(); if (bomba.Hal != BombaHali.Yok) BombaBirak(false); if (Bicakta) { Bicakta = false; yakin.Birak(); } elDurbunu.Ayar(false, false); S.sandik.PencereKapat(); toplama.Sil(); G.durus = 2; _silahYaz = true; }
        void Kalktim() { yarali = false; kan = 0; G.durus = 0; _kaldirildim = true; S.Duyur("Kaldırıldın! Ayağa kalk", 2f); _silahYaz = true; }
        /// <summary>Çevrim dışı hasar (Eğitim'de can düşmez) ve düşme; çevrim içinde sunucuya bildirilir.</summary>
        public void HasarAl(float n, string tur, Vector3? yer = null)
        {
            if (!sag || n <= 0) return; if (Net) { if (tur == "dusme") Mac.Dustum(n); return; } if (S.egitim) { n = Mathf.Min(n, can - 1f); if (n <= 0) return; } var d = new CanDurumu { Can = can, Yelek = canta.Yelek, KaskDayanim = canta.KaskDayanim, Kask = canta.KaskSeviye, Yarali = yarali, Kan = kan }; double g = HasarHesabi.Uygula(ref d, n, tur, false, null); can = (float)d.Can; canta.Yelek = d.Yelek; canta.KaskDayanim = d.KaskDayanim; Vuruldum((float)g, yer, tur); if (can <= 0) Ol(yer, tur); S.CantaDegisti();
        }
        /// <summary>Öldüm: animasyon yönü, sandığa konacaklar. Kim öldürdü bilgisini maç akışı gösterir.</summary>
        public void Ol(Vector3? vuran = null, string tur = null)
        {
            if (!sag) return; float a = 0f; if (vuran.HasValue) { var d = vuran.Value - Yer; a = Mathf.DeltaAngle(H.transform.eulerAngles.y, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); } if (H.animator != null) H.animator.OlumSec(Yan(a), tur == "patlama" || tur == "bomba"); sag = false; can = 0; yarali = false; IyilesmeSil(); KaldirmaSil(); atis.DolumIptal(); K.NisanBirak(); toplama.Sil(); S.sandik.PencereKapat();
            if (Net && S.Sahada) Mac.SandigaKoy(canta.Icerik()); if (bomba.Hal != BombaHali.Yok) BombaBirak(false); Bicakta = false; yakin.Birak(); S.OldumYaz(); S.CantaDegisti();
        }
        /// <summary>Yeniden doğma (arena, revir, bekleme alanı): can dolar; çanta çağıranındır.</summary>
        public void Dirilt(float yeniCan = 100f) { sag = true; yarali = false; can = yeniCan; kan = 0; _kaldirildim = false; bulanik.Sil(); optik.Sifirla(); tepme.Sifirla(); atis.SilahDegisti(0); Sirtta = canta.Elde == null; Bicakta = false; bomba.Birak(); yakin.Birak(); _silahYaz = true; G.yasiyor = true; G.yarali = false; G.durus = 0; if (H.animator != null) H.animator.Sifirla(); S.CantaDegisti(); }

        // ------------------------------------------------------------------ eklenti ve dürbün
        public void DurbunSec(string id) { if (canta.Elde == null || Sirtta) { S.Duyur("Önce bir silah al", 1.2f); return; } if (id == "yan") canta.YanDegis(); else canta.DurbunSec(id); _silahYaz = true; S.CantaDegisti(); }
        public void EkTak(string id, int yuva)
        {
            if (!sag || yuva < 0 || yuva > 2 || canta.Yuva[yuva] == null) return; string q = canta.Isaret(yuva); bool o = SavasCantasi.DurbunMu(id) ? canta.DurbunTak(q, id) : canta.EkTak(q, id); if (o) { _silahYaz = true; S.CantaDegisti(); }
        }
        public void EkSok(string id, int yuva)
        {
            if (!sag || yuva < 0 || yuva > 2 || canta.Yuva[yuva] == null) return; string q = canta.Isaret(yuva); if (SavasCantasi.DurbunMu(id)) canta.DurbunCikar(q, id == "yan"); else canta.EkCikar(q, Ganimet.EkYuva(id) ?? id); _silahYaz = true; S.CantaDegisti();
        }
        public void YuvaDegis(int a, int b) { if (!sag || a == b) return; atis.DolumIptal(); canta.YuvaDegis(a, b); _silahYaz = true; S.CantaDegisti(); }
        /// <summary>6x ve 8x dürbünün büyütmesi (sürgü).</summary>
        public void Buyut(float kat) => optik.Ayarla(Durbun, kat);
        public void ElDurbunuBas() { bool olur = Yaya && !Suda && !Tirman && bomba.Hal == BombaHali.Yok && iyi.Esya == null; elDurbunu.Ayar(!elDurbunu.Acik, olur); }
        /// <summary>El dürbününün yakınlaştırma düğmesi: 4x, 8x, 16x.</summary>
        public void ElDurbunuYakin() { if (elDurbunu.Acik) elDurbunu.Yakin(); }

        /// <summary>Kopup dönünce sunucudan gelen çanta (DonusBilgisi.Canta).</summary>
        public void Yukle(Dictionary<string, object> v, bool yarali_, float can_) { canta.Yukle(v); can = can_; yarali = yarali_; if (yarali) { kan = 60; G.durus = 2; } Sirtta = true; atis.SilahDegisti(0); _silahYaz = true; if (canta.Elde != null && !yarali) Kina(false); S.GiyimYaz(); S.CantaDegisti(); }
    }
}
