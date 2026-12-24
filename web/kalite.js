// SON CEPHE – uyarlamalı kalite: kare hızı düşerse önce çözünürlük, sonra gölge yükü kısılır; cihaz rahatlayınca geri açılır.
// Çözünürlüğü kısmak kare hızını artırmıyorsa (işlemci sınırı ya da düşük güç modundaki 30 kare kilidi) tam kaliteye dönülür.
export const BASAMAK = [ // olcek: çözünürlük çarpanı, golge: kaç karede bir gölge çizilir
  { olcek: 1, golge: 1 }, { olcek: 1, golge: 2 }, { olcek: 0.9, golge: 2 }, { olcek: 0.8, golge: 2 }, { olcek: 0.72, golge: 3 }, { olcek: 0.65, golge: 3 }];
const PENCERE = 1.5, DUSUK = 0.82, IYI = 0.95, DENEME = 2, KAZANC = 1.08, YETER = 0.81;
// Harita ve animasyon bütçesi, çözünürlük denemesinden bağımsızdır.
// Kalıcı düşüşte iki ölçümde azalt, toparlanırken sekiz iyi ölçüm bekle.
export const DETAY = [1, .85, .72];
export function mesafeOrani(uzak, hafif, yuk, isi) {
  const taban = hafif ? Math.min(.75, uzak) : uzak;
  return Math.max(.55, taban * Math.min(DETAY[yuk], isi === 2 ? .85 : 1));
}
export function oranSiniri(lv, mobil) {
  if (lv < 2) return mobil ? .75 : 1;
  if (lv === 2) return mobil ? .85 : 1;
  return lv === 5 ? 1.6 : 1.3;
}
export class Kalite {
  constructor(uygula, detay) { this.uygula = uygula; this.detay = detay;
    this.sifirla(false); }
  sifirla(cagir = true) {
    this.yuk = this.dar = this.rahat = 0;
    if (cagir) this.detay?.(0);
    this.i = 0; this.t = 0; this.n = 0; this.isT = 0; this.islemci = false; this.atla = 2; this.iyi = 0; this.kilit = 0; this.kilitSure = 60; this.bekle = 6; this.bas = -1; this.basFps = 0; this.yeniAcildi = false; this.fps = 0; if (cagir) this.uygula(BASAMAK[0]); }
  gec(i) { this.i = i; this.atla = 1; this.iyi = 0; this.uygula(BASAMAK[i]); }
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
  // dt: iki kare arası gerçek süre (sn), hedef: istenen kare hızı, is: son karenin işlemci süresi (ms).
  // Süreyi işlemci dolduruyorsa çözünürlük kısılmaz (görüntü bozulur, hız artmaz); yalnız gölge seyrekleşir.
  kare(dt, hedef, is = 0) {
    if (!(dt > 0 && dt <= 1 && hedef > 0)) { this.dar = this.rahat = this.t = this.n = this.isT = 0; return; } // sekme arkadaydı
    this.t += dt; this.n++; this.isT += is; if (this.t < PENCERE) return;
    const sure = this.t, fps = this.fps = this.n / this.t, islemci = this.islemci = this.isT / this.n > 850 / hedef; this.t = this.n = this.isT = 0;
    this.yukOlc(fps, hedef);
    if (this.atla > 0) { this.atla--; return; } // geçişin kendi takılması ölçülmesin
    if (this.kilit > 0) { this.kilit -= sure; return; }
    if (fps < hedef * DUSUK && islemci) { this.iyi = 0; this.bas = -1; if (this.i !== 1) this.gec(1); return; }
    if (fps < hedef * DUSUK) {
      if (this.yeniAcildi) { this.yeniAcildi = false; this.bekle = Math.min(160, this.bekle * 2); } // yükseltme tutmadı: bir daha daha geç dene
      this.iyi = 0; if (this.bas < 0) { this.bas = this.i; this.basFps = fps; }
      else if (this.i - this.bas >= DENEME && (BASAMAK[this.i].olcek <= BASAMAK[this.bas].olcek * YETER || this.i === BASAMAK.length - 1)) { // 60 Hz ekranda kare süresi iki ekran adımından birine oturana kadar kazanç görünmez: karar yeterince kısıldıktan sonra verilir
        if (fps < this.basFps * KAZANC) { const b = this.bas; this.bas = -1; this.kilit = this.kilitSure; this.kilitSure = Math.min(480, this.kilitSure * 2); this.gec(b); return; } this.bas = this.i; this.basFps = fps; }
      if (this.i < BASAMAK.length - 1) this.gec(Math.min(BASAMAK.length - 1, this.i + (fps < hedef * .72 ? 2 : 1))); // çok yavaşsa iki basamak birden
    } else { this.bas = -1; if (fps >= hedef * IYI) { if (++this.iyi >= 2) this.yeniAcildi = false; if (this.i > 0 && this.iyi >= this.bekle) { this.gec(this.i - 1); this.yeniAcildi = true; } } else this.iyi = 0; }
  }
}

// Isınma: telefon ısınınca işlemcisini yavaşlatır; hep aynı küçük hesabın süresi (olcum.js) uzar. Tarayıcıda sıcaklık okunamadığı için ölçüt budur.
// İşlemci boşta kalınca da saat hızı düşebilir; bu yüzden yalnız kare hızı da hedefin altındaysa ısınma sayılır. Kademe 1–2 arka plan işlerini seyrekleştirir, soğuyunca geri alınır. Kayıtlı ayara dokunmaz.
export class Isi {
  constructor(uygula) { this.uygula = uygula; this.L = []; this.taban = 0; this.ort = 0; this.k = 0; this.sicak = this.serin = 0; }
  // ms: hesabın süresi, dt: son örnekten beri geçen sn, fps/hedef: son ölçülen kare hızı
  ornek(ms, dt, fps, hedef) { if (!(ms > 0) || dt > 5) return this.k; if (this.L.length < 24) { this.L.push(ms); if (this.L.length === 24) this.taban = this.ort = [...this.L].sort((a, b) => a - b)[12]; return 0; }
    this.ort += (ms - this.ort) * Math.min(1, dt / 8); if (this.ort < this.taban) this.taban += (this.ort - this.taban) * .02;
    const o = this.ort / this.taban, ist = fps && fps < hedef * .9 ? o > 2 ? 2 : o > 1.5 ? 1 : 0 : 0;
    if (ist > this.k) { this.serin = 0; if ((this.sicak += dt) > 20) { this.sicak = 0; this.uygula(++this.k); } } else { this.sicak = 0; if (this.k && o < (this.k === 2 ? 1.65 : 1.25)) { if ((this.serin += dt) > 30) { this.serin = 0; this.uygula(--this.k); } } else this.serin = 0; } return this.k; }
}
