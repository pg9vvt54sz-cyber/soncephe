using System;
using System.Collections.Generic;
using SonCephe.Web.Hareket;
using SonCephe.Web.Ses;
using SonCephe.Web.Silah;
using UnityEngine;

namespace SonCephe.Web.Savas
{
    /// <summary>
    /// Ağdaki bir oyuncu ya da botun savaş görünümü (web/mac.js kisi, atis; game.js arkadaş güncellemesi): yeri, elindeki silah, dürbünü, atışları, şarjörü, bıçağı, bombası, yumruğu, adım sesi, vurulması ve ölümü.
    /// Gövde kurulmamış kişi de vurulabilir (yaklaşık silindir); gövdeyi maç akışı <see cref="GovdeBagla"/> ile verir.
    /// </summary>
    public sealed class UzakSavas
    {
        readonly SavasYonetici S; public readonly int No; internal readonly string Gid = ""; public readonly SavasHedefi hedef; public readonly SilahTasiyici tasiyici = new SilahTasiyici(); public UzakGovde Govde { get; private set; }
        string _desen = "", _kar = "", _silah, _klip = ""; int _sayac = -1, _kalan, _yumruk = -1, _kod = -1; float _atT, _adT, _atisGecen = 9f, _dol = -1f, _dolSure = 2.2f, _leg, _egim, _bombaCik; bool _bot, _bomTut, _bomNis, _goruldu; double _efekt = -9e9; Vector3 _once; float _ibre;
        /// <summary>Ekranda gösterilen yer, bakış (Unity y açısı) ve hız (m/sn).</summary>
        public Vector3 Yer { get; private set; } public float Yon { get; private set; } public float Hiz { get; private set; } public bool Olu { get; private set; } /// <summary>Öldüğünden bu yana (sn); web gövdeyi 7 sn sonra kaldırır.</summary>
        public float OluSn { get; private set; } public string Silah => _silah; public string DesenKodu => _desen;

        internal UzakSavas(SavasYonetici s, int no) { S = s; No = no; hedef = new SavasHedefi { no = no }; var k = s.mac.Kisi(no); if (k != null) { hedef.ad = s.mac.Ad(no); _bot = hedef.bot = k.Bot; _desen = k.Desen; _kar = k.Karakter; Gid = k.Gid; } SavasHedefi.Hepsi.Add(hedef); }

        /// <summary>Çizilen gövde: kok iskeletin kökü, kemik web kemik adından dönüşüm (KarakterGorunum.Kemik). null: gövde bırakılır.</summary>
        public void GovdeBagla(UzakGovde g, Transform kok, Func<string, Transform> kemik, string karakter, Func<float> sirtEk = null)
        {
            GovdeBirak(); if (g == null) return; Govde = g; _kar = karakter ?? _kar; tasiyici.SirtEk = sirtEk; tasiyici.Kur(_kar, kemik, g.animator != null ? g.animator.ik : null); hedef.Kur(kok, g.animator != null ? g.animator.Anim : null); hedef.gorunur = true; hedef.olcek = kok != null ? kok.lossyScale.y : 1f; _kod = -1; g.yasiyor = !Olu; if (Olu && g.animator != null) S.ceset.Ekle(kok, g.animator.Anim, hedef.durus == 2, true);
        }
        public void GovdeBirak() { if (Govde == null && !hedef.gorunur) return; if (Govde != null) S.ceset.Sil(Govde.animator != null ? Govde.animator.transform : Govde.transform); tasiyici.Ayir(); hedef.Kur(null, null); hedef.gorunur = false; Govde = null; }
        /// <summary>Silah deseni kodu (kişi listesi yenilenince).</summary>
        public void DesenYaz(string kod) { if (_desen == kod) return; _desen = kod ?? ""; _kod = -1; }
        internal void Kapat() { GovdeBirak(); tasiyici.Kapat(); SavasHedefi.Hepsi.Remove(hedef); }

        internal void Kare(float dt, double ms)
        {
            var d = S.mac.AnlikKisi(No); if (Olu) { OluSn += dt; tasiyici.Kare(dt, -1f, 9f); if (d != null && d.Sag && OluSn > 1f) Dirildi(); else { hedef.yasiyor = false; return; } } if (d == null) { hedef.yasiyor = false; return; }
            bool ok = d.Oku(ms, dt, out var yer, out float yon); if (!ok && !_goruldu) { yer = d.Konum; yon = d.Yon; } if (!_goruldu) { _goruldu = true; _once = yer; } bool arac = d.Arac >= 0; if (arac && S.Koltuk != null && S.Koltuk(d.Arac, d.Koltuk, out var ky, out float kyon)) { yer = ky; yon = kyon; }
            float v = Mathf.Min(12f, new Vector2(yer.x - _once.x, yer.z - _once.z).magnitude / Mathf.Max(dt, .001f)); _once = yer; Hiz += (v - Hiz) * Mathf.Min(1f, dt * 7f); Yer = yer; Yon = yon;
            var h = hedef; h.konum = yer; h.yon = yon; h.durus = d.Durus; h.yasiyor = d.Sag; h.yarali = d.Yarali; h.arac = d.Arac; h.dusman = S.mac.Dusman(No); h.zirhta = arac && S.Zirhta != null && S.Zirhta(d.Arac, d.Koltuk); string kl = d.Klip >= 0 ? Ag.AgTablo.KlipAdi(d.Klip) : "Idle";
            string g = Ag.AgTablo.SilahAdi(d.Silah); if (g != null && SilahVeri.Bul(g) == null) g = null; bool mac = S.mac.Baslangic != null && S.mac.Baslangic.Faz == "bekle" || d.Yer == Ag.MacYeri.Yer; SilahYaz(d, g, arac); Isler(d, g, kl, yer, dt);
            if (Govde != null)
            {
                bool yat = kl.StartsWith("Prone", StringComparison.Ordinal); float hd = _bot && !yat ? 0f : Mathf.Clamp(d.BacakYonu, -97f, 97f); _leg += (hd - _leg) * Mathf.Min(1f, dt * 9f); var u = Govde; bool eli = !d.SilahSirtta && g != null; u.el = d.BombaElde ? ElHali.Bomba : d.BicakElde ? ElHali.Bicak : eli ? ElHali.Silah : ElHali.Bos; if (g != null) u.sinif = OyuncuSavas.Sinif(SilahVeri.Bul(g));
                if (kl == "Loot_Open") S.sandik.UzakAcik(yer); if (u.animator != null) u.animator.kaldiriliyor = d.Yarali && S.KaldiranVar(this);
                u.nisan = d.Nisan && !d.BombaElde; u.ads = d.Nisan && !d.BombaElde; u.yarali = d.Yarali; u.yasiyor = d.Sag; u.aracta = arac; u.egil = d.Egilme; _egim += (d.Egim - _egim) * (1f - Mathf.Exp(-dt * 16f)); u.Yaz(yer, yon - _leg, yon, _egim, kl); /* yukarı/aşağı bakış paket paket sıçramaz */
            }
            if (d.AtisSayaci != _sayac) { if (_sayac >= 0) _kalan = Mathf.Min(6, _kalan + ((d.AtisSayaci - _sayac) & 255)); _sayac = d.AtisSayaci; }
            _atT -= dt; _atisGecen += dt; if (_kalan > 0 && _atT <= 0f) { _kalan--; var b = g != null ? SilahVeri.Bul(g) : null; _atT = Mathf.Min(.12f, (b != null ? b.aralik : .1f) * .9f); if (mac && b != null) Atis(b, d); }
            if ((_adT -= dt) <= 0f && Hiz > 1.8f && d.Yer == Ag.MacYeri.Yer && !arac) { _adT = Hiz > 5f ? .3f : Hiz > 3f ? .38f : .52f; int at = d.Durus > 0 ? 0 : Hiz > 6f ? 3 : Hiz > 4f ? 2 : 1; SesCalar.Adim(yer, S.ZeminTuru(yer), at, false); AdimIzi(yer, at); }
            tasiyici.Kare(dt, _dol, _atisGecen);
        }
        /// <summary>Duyulan düşman adımı haritada ve nişangâhın çevresinde görünür (web game.js 325, gosterge.js iz): çömelen ses çıkarmaz, sesin yetmediği yerden iz gelmez.</summary>
        void AdimIzi(Vector3 yer, int tur)
        {
            if (tur <= 0 || S.durum == null || S.oyuncu == null || !S.mac.Dusman(No)) return; SesKurallari.Adim(tur, false, 0f, out _, out _, out float uzak); if ((yer - S.oyuncu.transform.position).sqrMagnitude < uzak * uzak) S.durum.SesYaz(new Oyun.SesIzi { tur = "adim", konum = yer, siddet = 1f }); // kisi yazılmaz: yazılırsa ateş etmiş gibi haritada yeri görünür
        }
        /// <summary>Şu anda birini kaldırıyor.</summary>
        internal bool Kaldiriyor => !Olu && _klip == "Revive_Kneel";
        void SilahYaz(Ag.AgKisi d, string g, bool arac)
        {
            if (g == null && _silah != null) { tasiyici.Yaz(0, null); _silah = null; _kod = -1; } if (g == null) { tasiyici.Ele(-1); } else
            {
                int kod = _bot ? 1000 : d.Durbun & 15; if (g != _silah || kod != _kod) { bool degisti = _silah != null && g != _silah; _silah = g; _kod = kod; string du = _bot ? Ganimet.BotDurbun(No, g, S.cnk) ?? "kirmizi" : SavasCantasi.KodAna(kod, g); tasiyici.Yaz(0, g, DesenVeri.Silah(_desen, g), du, !_bot && (kod & 8) != 0, d.Susturucu ? "susturucu" : ""); if (degisti && Govde != null && Govde.animator != null && !d.SilahSirtta) Govde.animator.SilahIsi("Cek", .34f); }
                tasiyici.Ele(d.SilahSirtta || d.BicakElde || d.BombaElde || Govde != null && Govde.animator != null && Govde.animator.IkiEl ? -1 : 0);
            }
            tasiyici.Bicak(d.BicakElde && !d.BombaElde, DesenVeri.BicakTuru(_desen), DesenVeri.BicakDeseni(_desen)); if (_bombaCik > 0f) _bombaCik -= Time.deltaTime; tasiyici.Bomba(d.BombaElde && !(_bombaCik > 0f), S.Atilan(No), DesenVeri.Bomba(_desen, S.Atilan(No)));
        }
        void Isler(Ag.AgKisi d, string g, string kl, Vector3 yer, float dt)
        {
            var an = Govde != null ? Govde.animator : null; var b = g != null ? SilahVeri.Bul(g) : null; float r = d.Sarjor > 0f ? d.Sarjor : -1f;
            if (r > 0f && !(_dol > 0f) && b != null) { _dolSure = Mathf.Max(.3f, b.dolum); SavasSesi.Dolum(b, _dolSure, yer); if (an != null) an.SilahIsi("Doldur", _dolSure); if (EfektYonetici.KelebekMi(_desen, g)) EfektYonetici.KelebekSilah(NamluFn, _dolSure); }
            if (r <= 0f) { if (_dol > 0f && an != null) an.DolumEvresi(-1f); _dol = -1f; } else { float s = dt / _dolSure; _dol = _dol < 0f || Mathf.Abs(_dol - r) > .25f ? r : Mathf.Clamp(_dol + s + (r - _dol) * Mathf.Min(1f, dt * 5f), _dol, 1f); if (an != null) an.DolumEvresi(_dol); } // süre eksik fişeğe ve şarjöre göre değişir: ağdan gelen evreye yumuşak yetişir
            if (kl != _klip)
            {
                if (an != null && (_klip == "Heal_Use" || _klip == "Icecek" || _klip == "Revive_Kneel")) an.EylemBirak(); if (an != null && (kl == "Loot_Open" || _klip == "Loot_Open")) an.Sandik(kl == "Loot_Open"); bool agir = kl == "Knife_Stab"; if (agir || kl == "Knife_Attack" || kl == "Knife_Slash_L") { SesCalar.Cal("bicak", yer, agir ? .75f : .6f, agir ? .78f : 1.06f); if (an != null) an.Eylem(kl, (float)YakinDovus.Bilgi(agir ? Vurus.Agir : kl == "Knife_Attack" ? Vurus.Sag : Vurus.Sol).sure * (agir ? YakinDovus.AgirCarpan(DesenVeri.BicakTuru(_desen)) : 1f)); }
                else if (kl == "Silah_Incele") { if (an != null) an.SilahIsi("Incele", GozVeri.InceSure); if (EfektYonetici.KelebekMi(_desen, g)) EfektYonetici.KelebekSilah(NamluFn, 1.9f); } else if (an != null) { if (kl == "Heal_Use" || kl == "Icecek" || kl == "Revive_Kneel") { bool ic = kl == "Icecek"; float sn = ic ? 3f : 4f; an.icecek = ic; if (kl == "Revive_Kneel") an.Eylem("Kaldir", sn, true); else an.Eylem("Heal_Use", sn, true); } else if (kl == "Kask_Tak" || kl == "Kask_Cikar") an.Eylem(kl, 1.15f); else if (kl == "Pickup") an.Eylem("Al", .9f); else if (HareketAdlari.Sosyal(kl)) an.Jest(kl); else if (HareketAdlari.Sosyal(_klip)) an.JestBirak(); }
                _klip = kl;
            }
            // yumruk biti her vuruşta değişir, 1: sağ (yumruk.js uzak)
            int y = d.YumrukModu ? 1 : 0; if (y != _yumruk) { bool ilk = _yumruk < 0; _yumruk = y; if (!ilk && d.SilahSirtta) { var v = y == 1 ? Vurus.YumrukSag : Vurus.YumrukSol; SesCalar.Cal("yumruk_savur", yer, .6f, UnityEngine.Random.Range(.94f, 1.08f)); if (an != null) an.Eylem(y == 1 ? "Punch_Cross" : "Punch_Jab", (float)YakinDovus.Bilgi(v).sure); } }
            if (d.BombaElde != _bomTut || d.Nisan != _bomNis) { bool t = _bomTut; _bomTut = d.BombaElde; _bomNis = d.Nisan; if (an != null && !(_bombaCik > 0f)) { if (d.BombaElde) an.Eylem(d.Nisan ? "Bomba_Ger" : "Bomba_Tut", d.Nisan ? .23f : .3f, true); else if (t) an.EylemBirak(); } }
        }
        (Vector3, Vector3, bool) NamluFn() => tasiyici.Namlu(out var n) ? (n, Bak(0f), !Olu) : (Yer + Vector3.up * 1.4f, Bak(0f), false);
        Vector3 Bak(float ek) => Quaternion.Euler(-_ibre + ek * Mathf.Rad2Deg, Yon, 0f) * Vector3.forward;
        void Atis(SilahBilgi b, Ag.AgKisi d)
        {
            _ibre = d.Egim; _atisGecen = 0f; if (Govde != null) Govde.atisOldu = true; if (!tasiyici.Namlu(out var n)) n = Yer + Vector3.up * (d.Durus == 2 ? .35f : d.Durus == 1 ? 1f : 1.4f) + Quaternion.Euler(0f, Yon, 0f) * new Vector3(.12f, 0f, .6f); var k = S.KameraYeri; if ((k - n).sqrMagnitude < 640f * 640f) EfektYonetici.UzakAtis(n, Bak(UnityEngine.Random.Range(-.014f, .014f)), b.id, _desen, d.Susturucu);
            S.oyuncuSavas.ses.Uzak(b, n, d.Susturucu); if (!d.Susturucu) S.durum.SesYaz(new Oyun.SesIzi { tur = "mermi", konum = Yer, siddet = 1f, kisi = No + 1 });
        }
        /// <summary>Bombayı attı (BombaAtildi).</summary>
        internal void BombaAtti() { _bombaCik = .9f; if (Govde != null && Govde.animator != null) Govde.animator.Eylem("Bomba_At", .74f); }
        internal void Vuruldu(int yon, float hasar) { if (Govde != null && Govde.animator != null && !Olu) Govde.animator.Vurul((VurusYonu)Mathf.Clamp(yon, 0, 3), hasar); }
        /// <summary>İsabet efekti: aynı kişide 190 ms'de bir (vurEfekt).</summary>
        internal void Isabet(string id, double ms) { if (ms - _efekt < 190) return; _efekt = ms; EfektYonetici.Isabet(No, Yer + Vector3.up * (hedef.durus == 2 || hedef.yarali ? .35f : 1.2f), hedef.durus == 2 || hedef.yarali, id); }
        internal void Oldu(Vector3? vuran, string tur)
        {
            if (Olu) return; Olu = true; OluSn = 0f; hedef.yasiyor = false; hedef.yarali = false; _dol = -1f; _kalan = 0; if (Govde == null) return; var a = Govde.animator; Govde.yasiyor = false; Govde.yarali = false; bool yat = hedef.durus == 2;
            if (a != null) { float aci = vuran.HasValue ? Mathf.DeltaAngle(Yon, Mathf.Atan2(vuran.Value.x - Yer.x, vuran.Value.z - Yer.z) * Mathf.Rad2Deg) : 180f; a.OlumSec(OyuncuSavas.Yan(aci), tur == "patlama" || tur == "bomba"); S.ceset.Ekle(a.transform, a.Anim, yat); }
            if (tasiyici.Eldeki >= 0) { S.dusen.Ekle(tasiyici.Kopar(tasiyici.Eldeki)); _silah = null; } tasiyici.Bicak(false); tasiyici.Bomba(false);
        }
        internal void Dirildi() { Olu = false; OluSn = 0f; hedef.yasiyor = true; _kod = -1; _silah = null; _goruldu = false; _sayac = -1; if (Govde != null) { if (Govde.animator != null) S.ceset.Sil(Govde.animator.transform); Govde.yasiyor = true; Govde.Sifirla(); } }
    }
}
