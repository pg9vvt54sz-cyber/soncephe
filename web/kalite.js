// SON CEPHE – uyarlamalı kalite: kare hızı düşerse önce çözünürlük, sonra gölge yükü kısılır; cihaz rahatlayınca geri açılır.
// Çözünürlüğü kısmak kare hızını artırmıyorsa (işlemci sınırı ya da düşük güç modundaki 30 kare kilidi) tam kaliteye dönülür.
export const BASAMAK = [ // olcek: çözünürlük çarpanı, golge: kaç karede bir gölge çizilir
  { olcek: 1, golge: 1 }, { olcek: 1, golge: 2 }, { olcek: 0.9, golge: 2 }, { olcek: 0.8, golge: 2 }, { olcek: 0.72, golge: 3 }, { olcek: 0.65, golge: 3 },
  { olcek: 0.55, golge: 3, derin: 1 }]; // derin: yalnız hedefin %72'sine bile yetişemeyen telefonda (oranSiniri'nin alt sınırı da iner)
const SON = BASAMAK.length - 1, COK = 0.72, KART = 1.12, BEDAVA = 0.94, UST_N = 4;
const PENCERE = 1.5, DUSUK = 0.82, IYI = 0.95, DENEME = 2, KAZANC = 1.08, YETER = 0.81;
// Harita ve animasyon bütçesi, çözünürlük denemesinden bağımsızdır.
// Kalıcı düşüşte iki ölçümde azalt, toparlanırken sekiz iyi ölçüm bekle.
export const DETAY = [1, .85, .64];
export function mesafeOrani(uzak, hafif, yuk, isi) {
  const taban = hafif ? Math.min(.75, uzak) : uzak;
  return Math.max(.55, taban * Math.min(DETAY[yuk], isi === 2 ? .72 : isi === 1 ? .9 : 1));
}
// yari: kareler yarı hızda çiziliyor (Tempo); ekran kartının vakti bol, görüntü keskin kalır
// (115) Çözünürlüğün ineceği en alt sınır, telefonun türüne göre: [Akıcı, Dengeli, HD ve üstü]. Eskiden inişten sonra 1'e kadar iniyordu, 3 katlı ekranda harita bulanık görünüyordu.
// iPhone'un ekran kartı aynı düzeyde Android'den güçlüdür; Android'de ekran yoğunluğu da daha düşüktür.
const ALT = { ios: { derin: [.9, 1, 1.1], normal: [1.05, 1.25, 1.45] }, android: { derin: [.8, .95, 1.05], normal: [1, 1.2, 1.4] } }; // derin: ısınan ya da yetişemeyen telefon; bundan yukarıda tutmak kareyi yarıya düşürüyordu (121)
export function oranSiniri(lv, mobil, yari = false, derin = false, ios = false) {
  const A = ALT[ios ? 'ios' : 'android'], i = lv < 2 ? 0 : lv === 2 ? 1 : 2;
  if (derin && mobil && !yari) return A.derin[i];
  if (mobil) return yari && lv === 5 ? 1.7 : A.normal[i];
  return lv < 2 ? 1 : lv === 2 ? 1.15 : lv === 5 ? 1.6 : 1.3;
}
export class Kalite {
  constructor(uygula, detay) { this.uygula = uygula; this.detay = detay;
    this.sifirla(false); }
  sifirla(cagir = true) {
    this.inisSn = 0;
    this.koruma = this.zorla = false;
    this.zorSn = this.iyiSn = 0;
    this.yuk = this.dar = this.rahat = 0;
    if (cagir) this.detay?.(0);
    this.i = 0; this.t = 0; this.n = 0; this.isT = 0; this.islemci = false; this.atla = 2; this.iyi = 0; this.kilit = 0; this.kilitSure = 60; this.bekle = this.detay ? 3 : 6; this.bas = -1; this.basFps = 0; this.yeniAcildi = false; this.fps = 0; this.dnm = null; this.kartli = false; this.dnmBek = 0; this.dnmSure = 120; this.ust = null; this.altT = this.altN = 0; this.ustBek = 30; this.ustSure = 60; if (cagir) this.uygula(BASAMAK[0]); }
  // çözünürlükten kazanılacak bir şey kalmadı mı (en alt basamak, işe yaramadığı ölçüldü ya da sınır işlemcide)
  get sonda() { return !this.dnm && (this.i === SON || this.kilit > 0 || this.islemci); }
  // Tempo geçişinde son yük ve çözünürlük korunur. Tam hızda sekiz iyi ölçümden sonra ayrıntı geri açılır.
  yari() { this.zorSn = this.iyiSn = 0; this.ust = null; this.altT = this.altN = 0; this.t = this.n = this.isT = 0; this.atla = 2; this.iyi = 0; this.dar = this.rahat = 0; this.dnm = null; this.bas = -1; this.yeniAcildi = false; }
  gec(i) { if (this.koruma) i = SON; this.i = i; this.atla = 1; this.iyi = 0; this.uygula(BASAMAK[i]); }
  yukOlc(fps, hedef) {
    if (!this.detay) return;
    this.dar = fps < hedef * .88 ? this.dar + 1 : 0;
    this.rahat = fps >= hedef * .96 ? this.rahat + 1 : 0;
    if (this.dar >= 2 && this.yuk < 2) this.yuk++;
    else if (this.rahat >= 8 && this.yuk > 0) this.yuk--;
    else return;
    this.dar = this.rahat = 0;
    this.detay(this.yuk);
  }
  // En alt basamak hızlandırdı ama hedef tam tutmuyor: görüntü belki boşuna bulanık (gerçek ölçüm, iPhone: kartın süresi 0,75'te de 1'de de 17-20 ms).
  // Ara sıra 6 sn bir üst basamak denenir; kare hızı düşmüyorsa net görüntüde kalınır, düşüyorsa dönülür ve sonraki deneme iki kat geç yapılır.
  ustDene(fps, hedef, sure) {
    if (this.ust) { const u = this.ust; u.t += sure; u.n += fps * sure; u.k++;
      if (u.k < UST_N && fps >= hedef * COK) return true;
      this.ust = null; this.altT = this.altN = 0;
      if (u.k === UST_N && u.n / u.t >= u.fps * BEDAVA) return true;
      this.ustBek = this.ustSure; this.ustSure = Math.min(480, this.ustSure * 2); this.gec(SON); return true; }
    if (this.i !== SON || fps < hedef * DUSUK || fps >= hedef * IYI) { this.altT = this.altN = 0; return false; }
    if (this.ustBek > 0) { this.ustBek -= sure; return false; }
    this.altT += sure; this.altN += fps * sure; if (this.altT < PENCERE * UST_N) return false;
    this.ust = { fps: this.altN / this.altT, t: 0, n: 0, k: 0 }; this.gec(SON - 1); return true;
  }
  koru() {
    if (!this.detay || this.koruma) return;
      this.koruma = true;
      this.yari();
      this.kilit = this.dnmBek = 0;
      this.yuk = 2;
      this.detay(2);
      if (this.i !== SON) this.gec(SON);
  }
  // Yere varmadan yükü azalt. İnişin ilk altı saniyesinde ayrıntı geri açılmaz.
  iniseHazir() {
    if (!this.detay) return;
    const zor = this.koruma && this.zorla; this.koru();
    this.zorla = zor; this.inisSn = 6; // önlem amaçlı koruma: telefon rahatsa kısa sürede tam netliğe dönülür
    this.iyiSn = 0;
  }
  // Yarı hızın da bir kare bütçesi var. Ölçümü sürdür, 30/30'u 60 FPS için boş kapasite sayma.
  mobilOlc(fps, hedef, sure, yari, isi) {
    const esik = Math.min(30, hedef);
    this.zorSn = fps < esik * .88 ? this.zorSn + sure : 0;
    if (!this.koruma && (isi >= 2 || this.zorSn >= 3 || fps < esik * .60)) {
      this.koru();
      this.zorla = true;
    }
    if (this.koruma) {
      if (this.inisSn > 0) {
        this.inisSn = Math.max(0, this.inisSn - sure);
        return true;
      }
      // Gölge açılıp kapanmasın. Isı düştükten sonra kesintisiz iyi ölçüm bekle.
      this.iyiSn = !isi && fps >= hedef * .95 ? this.iyiSn + sure : 0;
      if (this.iyiSn >= (this.zorla ? 12 : 3)) {
        const hemen = !this.zorla; this.koruma = this.zorla = false;
        this.yari();
        if (hemen) { this.yuk = 1; this.gec(2); }
        this.detay(this.yuk);
      }
      return true;
    }
    if (!yari) return false;
    if (fps < hedef * .88) {
      this.yukOlc(fps, hedef);
      this.iyi = 0;
      if (this.yeniAcildi) this.bekle = Math.min(160, this.bekle * 2);
      this.yeniAcildi = false;
      if (this.i < SON) this.gec(Math.min(SON, this.i + 2));
    } else {
      this.dar = this.rahat = 0;
      // Yarı hızda bile inişten sonra en düşük çözünürlükte takılı kalma.
      // Isınma veya yoğun işlemci yükü varken yükseltme denemesi yapma.
      if (isi || this.islemci || fps < hedef * .97) this.iyi = 0;
      else if (this.i > 0 && BASAMAK[this.i].olcek < .8 && ++this.iyi >= this.bekle + 1) {
        this.gec(this.i - 1);
        this.yeniAcildi = true;
      }
    }
    return true;
  }
  // dt: iki kare arası gerçek süre (sn), hedef: istenen kare hızı, is: son karenin işlemci süresi (ms).
  // Süreyi işlemci dolduruyorsa çözünürlük kısılmaz (görüntü bozulur, hız artmaz); yalnız gölge seyrekleşir.
  // Ama ekran kartı yetişemeyince tarayıcı bizi komut sırasında bekletir ve o bekleme de 'işlemci süresi' görünür (gerçek ölçüm, PowerVR: kare işi 60 ms, kartın bitirmesi 110 ms, 13 kare, çözünürlük hiç kısılmamış).
  // Bu yüzden çok yavaşsa tahmin edilmez, denenir: çözünürlük 3 sn en alta iner; kare hızı artarsa sınır karttır (kartli) ve orada kalınır, artmazsa eski görüntüye dönülür.
  kare(dt, hedef, is = 0, yari = false, isi = 0) {
    if (!(dt > 0 && dt <= 1 && hedef > 0)) { this.zorSn = this.iyiSn = this.dar = this.rahat = this.t = this.n = this.isT = 0; return; } // sekme arkadaydı
    this.t += dt; this.n++; this.isT += is; if (this.t < PENCERE) return;
    const sure = this.t, fps = this.fps = this.n / this.t, islemci = this.islemci = !this.kartli && this.isT / this.n > 850 / hedef; this.t = this.n = this.isT = 0; if (this.dnmBek > 0) this.dnmBek -= sure;
    if (this.detay && this.mobilOlc(fps, hedef, sure, yari, isi)) return;
    this.yukOlc(fps, hedef);
    if (this.atla > 0) { this.atla--; return; } // geçişin kendi takılması ölçülmesin
    if (this.dnm) { const { fps: f0, i } = this.dnm; this.dnm = null; if (fps > f0 * KART) { this.kartli = true; this.islemci = false; this.bas = -1; this.iyi = 0; return; } this.dnmBek = this.dnmSure; this.dnmSure = Math.min(960, this.dnmSure * 2); this.gec(i); return; }
    if (this.kilit > 0) { this.kilit -= sure; return; }
    if (this.ustDene(fps, hedef, sure)) return;
    if (islemci && fps < hedef * COK && this.dnmBek <= 0 && this.i === 1 && (!this.detay || this.yuk === 2)) { this.dnm = { fps, i: 1 }; this.gec(SON); return; } // önce gölge ve mesafe oturur ki ölçülen kazanç yalnız çözünürlüğün olsun
    if (fps < hedef * DUSUK && islemci) { this.iyi = 0; this.bas = -1; if (this.i !== 1) this.gec(1); return; }
    if (fps < hedef * DUSUK) {
      if (this.yeniAcildi) { this.yeniAcildi = false; this.bekle = Math.min(160, this.bekle * 2); this.iyi = 0; this.gec(this.i + 1); return; } // yükseltme tutmadı: tutan basamağa dön, bir daha daha geç dene
      this.iyi = 0; if (this.bas < 0) { this.bas = this.i; this.basFps = fps; }
      else if (this.i - this.bas >= DENEME && (hedef < 55 && BASAMAK[this.i].olcek <= BASAMAK[this.bas].olcek * YETER || this.i === SON || this.i === SON - 1 && fps >= hedef * COK)) { // 60 karede karar yalnız en altta verilir: 27 ms'lik kare 17 ms'ye inmeden ekranda hiç hızlanmış görünmez
        // 60 Hz ekranda kare süresi iki ekran adımından birine oturana kadar kazanç görünmez: karar yeterince kısıldıktan sonra verilir
        if (fps < this.basFps * KAZANC) { const b = this.bas; this.bas = -1; this.kilit = this.kilitSure; this.kilitSure = Math.min(480, this.kilitSure * 2); this.gec(b); return; } this.bas = this.i; this.basFps = fps; }
      { const cok = fps < hedef * COK, en = cok ? SON : SON - 1; if (this.i < en) this.gec(Math.min(en, this.i + (cok ? 2 : 1))); } // çok yavaşsa iki basamak birden
    } else { this.bas = -1; if (fps >= hedef * IYI && !(this.detay && isi)) { if (++this.iyi >= 2) this.yeniAcildi = false; if (this.i > 0 && this.iyi >= this.bekle) { this.gec(this.i - 1); this.yeniAcildi = true; } } else this.iyi = 0; }
  }
}

// Isınma: telefon ısınınca işlemcisini yavaşlatır; hep aynı küçük hesabın süresi (olcum.js) uzar. Tarayıcıda sıcaklık okunamadığı için ölçüt budur.
// iPhone'da saat 1 ms adımlıdır: 0,7 ms'lik hesap tek tek 0 ya da 1 görünür, gerçek süre ancak ORTALAMADA çıkar. (Eskiden 0 gelen örnekler atılıyordu; geriye hep 1 kalıyor, koruma gerçek telefonda hiç açılmıyordu.)
// Serin değer telefonda saklanır: maça zaten sıcak giren telefon da tanınır. İşlemci boşta kalınca saat hızı düşebilir; bu yüzden kare hızı da hedefin altındaysa ısınma sayılır. Kayıtlı ayara dokunmaz.
export class Isi {
  constructor(uygula, bellek) { this.uygula = uygula; this.B = bellek; this.kayit = +bellek?.al() || 0; this.t = this.n = 0; this.taban = 0; this.ort = 0; this.k = 0; this.sicak = this.serin = 0; }
  // ms: hesabın süresi (0 olabilir), dt: son örnekten beri geçen sn, fps/hedef: son ölçülen kare hızı
  ornek(ms, dt, fps, hedef) { if (!(ms >= 0) || ms > 50 || dt > 5) return this.k;
    if (!this.taban) { this.t += ms; if (++this.n < 32) return this.k; this.ort = Math.max(.05, this.t / this.n); this.taban = this.kayit > .05 ? Math.min(this.ort, this.kayit) : this.ort; const y = this.kayit > .05 ? this.ort < this.kayit ? this.ort : Math.min(this.ort, this.kayit * 1.03) : this.ort; this.kayit = y; this.B?.koy(+y.toFixed(3)); /* kayıt her maç en çok %3 yükselir: bir kez yanlış düşük ölçülen değer zamanla düzelir */ }
    this.ort += (ms - this.ort) * Math.min(1, dt / 26); if (this.ort < this.taban) this.taban += (this.ort - this.taban) * .01;
    const o = this.ort / this.taban, ist = fps && fps < hedef * .9 ? o > 1.8 ? 2 : o > 1.4 ? 1 : 0 : 0;
    if (ist > this.k) { this.serin = 0; if ((this.sicak += dt) > 15) { this.sicak = 0; this.uygula(++this.k); } } else { this.sicak = 0; if (this.k && o < (this.k === 2 ? 1.55 : 1.22)) { if ((this.serin += dt) > 30) { this.serin = 0; this.uygula(--this.k); } } else this.serin = 0; } return this.k; }
}

// Tempo: telefon seçilen hıza uzun süre yetişemiyorsa kareler eşit aralıkla yarı hızda çizilir (60 → 30, 120 → 60). 20–45 arasında zıplayan kare hızı hem kasar hem işlemciyi hiç dinlendirmez;
// eşit tempo telefonu soğutur. Rahatlayınca seçilen hız yeniden denenir; tutmazsa bir sonraki deneme iki kat geç yapılır. Kayıtlı ayar değişmez.
export class Tempo {
  constructor() { this.sifirla(); }
  sifirla() { this.b = 1; this.t = this.n = this.isT = 0; this.kotu = this.rahat = 0; this.yas = 0; this.bekle = 18; this.denendi = false; this.sonFps = 0; this.keskin = true; this.zor = 0; }
  // (142) son maç yarı hızda bittiyse yeni maç öyle başlar: her maçın ilk yarım dakikası 20-45 arasında zıplayarak geçmez. Telefon rahatsa kare() 18 sn sonra tam hıza çıkar
  hazirla(yari) { this.sifirla(); if (yari) this.b = 2; }
  // 1 tam hız · 2 yarı hız, keskin görüntü · 3 yarı hıza da yetişemiyor: çözünürlük aşağıda kalır
  get hal() { return this.b === 1 ? 1 : this.keskin ? 2 : 3; }
  // dt: iki kare arası (sn), hedef: seçilen kare hızı, is: karenin işlemci süresi (ms), isi: ısınma kademesi, sonda: çözünürlük daha fazla inemiyor (Kalite.sonda) → bölen (1 ya da 2)
  kare(dt, hedef, is, isi = 0, sonda = true) { if (!(dt > 0) || dt > 1) { this.t = this.n = this.isT = 0; return this.b; } if (hedef < 55) { if (this.b !== 1) this.sifirla(); return 1; }
    this.t += dt; this.n++; this.isT += is; if (this.t < 2) return this.b; const sn = this.t, fps = this.n / sn, ort = this.isT / this.n; this.t = this.n = this.isT = 0; this.yas += sn; this.sonFps = fps;
    if (this.b === 1) { if (fps < hedef * (isi ? .85 : .7)) { if (sonda || isi) this.kotu += sn; } else this.kotu = Math.max(0, this.kotu - sn); if (this.denendi && this.yas > 60) { this.denendi = false; this.bekle = 18; } if (this.kotu >= (this.denendi ? 5 : 10)) { this.b = 2; this.keskin = !isi && fps >= hedef * .6; if (this.denendi) this.bekle = Math.min(320, this.bekle * 2); this.kotu = this.rahat = this.yas = 0; this.denendi = false; } }
    else { const y = hedef / 2; if (this.keskin) { this.zor = fps < y * .88 ? this.zor + 1 : 0; if (isi || this.zor > 2) this.keskin = false; } if (!isi && fps > y * .93 && ort < 740 / hedef) this.rahat += sn; else this.rahat = Math.max(0, this.rahat - sn); if (this.rahat >= this.bekle) { this.b = 1; this.keskin = true; this.zor = 0; this.denendi = true; this.kotu = this.rahat = this.yas = 0; } } return this.b; }
}

// Lobi: sahne dururken boşuna 60 kare çizilmez. Dokunurken, karakter dönerken ve sayfa geçişinde seçilen hız; duran sahnede 30; sahneyi bütünüyle örten sayfada saniyede 4. duran: profil garajı; yalnız silahlar hafifçe salınır, 15 kare yeter.
export const lobiHizi = (cap, bosSn, ortulu, duran = false) => duran && bosSn > 2.5 ? Math.min(cap, 15) : ortulu ? (bosSn > .6 ? 4 : Math.min(cap, 30)) : bosSn > 2.5 ? Math.min(cap, 30) : cap;

// Maç başından beri en uzun kare aralığı (ms). Donma bittikten sonraki karede
// de ölçülür. Arka planda geçirilen süreyi donma olarak raporlama.
export class InisOlcum {
  constructor() { this.sifirla(); }
  sifirla() { this.once = ''; this.son = 0; this.yerde = 0; this.ms = {}; }
  ara() { this.once = ''; this.son = 0; }
  kare(t, durum, parasut) {
    const hava = durum === 'air';
    const indi = durum === 'ground' && (this.once === 'atMs' || this.once === 'parMs');
    if (indi) this.yerde = t + 15000;
    const faz = hava ? (parasut ? 'parMs' : 'atMs') : durum === 'ucak' ? 'ucMs' : t < this.yerde ? 'inMs' : '';
    if (this.once && t > this.son) {
      const k = indi ? 'inMs' : this.once;
      this.ms[k] = Math.max(this.ms[k] || 0, Math.min(600000, Math.round(t - this.son)));
    }
    this.son = t;
    this.once = faz;
  }
}
