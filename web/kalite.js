// SON CEPHE – uyarlamalı kalite: kare hızı düşerse önce çözünürlük, sonra gölge yükü kısılır; cihaz rahatlayınca geri açılır.
// Çözünürlüğü kısmak kare hızını artırmıyorsa (işlemci sınırı ya da düşük güç modundaki 30 kare kilidi) tam kaliteye dönülür.
export const BASAMAK = [ // olcek: çözünürlük çarpanı, golge: kaç karede bir gölge çizilir
  { olcek: 1, golge: 1 }, { olcek: 1, golge: 2 }, { olcek: 0.9, golge: 2 }, { olcek: 0.8, golge: 2 }, { olcek: 0.72, golge: 3 }, { olcek: 0.65, golge: 3 }];
const PENCERE = 1.5, DUSUK = 0.82, IYI = 0.95, DENEME = 2, KAZANC = 1.08, YETER = 0.81;
export class Kalite {
  constructor(uygula) { this.uygula = uygula;
    this.sifirla(false); }
  sifirla(cagir = true) { this.i = 0; this.t = 0; this.n = 0; this.atla = 2; this.iyi = 0; this.kilit = 0; this.kilitSure = 60; this.bekle = 6; this.bas = -1; this.basFps = 0; this.yeniAcildi = false; this.fps = 0; if (cagir) this.uygula(BASAMAK[0]); }
  gec(i) { this.i = i; this.atla = 1; this.iyi = 0; this.uygula(BASAMAK[i]); }
  // dt: iki kare arası gerçek süre (sn), hedef: istenen kare hızı
  kare(dt, hedef) {
    if (dt <= 0 || dt > 1) { this.t = this.n = 0; return; } // sekme arkadaydı
    this.t += dt; this.n++; if (this.t < PENCERE) return;
    const sure = this.t, fps = this.fps = this.n / this.t; this.t = this.n = 0;
    if (this.atla > 0) { this.atla--; return; } // geçişin kendi takılması ölçülmesin
    if (this.kilit > 0) { this.kilit -= sure; return; }
    if (fps < hedef * DUSUK) {
      if (this.yeniAcildi) { this.yeniAcildi = false; this.bekle = Math.min(160, this.bekle * 2); } // yükseltme tutmadı: bir daha daha geç dene
      this.iyi = 0; if (this.bas < 0) { this.bas = this.i; this.basFps = fps; }
      else if (this.i - this.bas >= DENEME && (BASAMAK[this.i].olcek <= BASAMAK[this.bas].olcek * YETER || this.i === BASAMAK.length - 1)) { // 60 Hz ekranda kare süresi iki ekran adımından birine oturana kadar kazanç görünmez: karar yeterince kısıldıktan sonra verilir
        if (fps < this.basFps * KAZANC) { const b = this.bas; this.bas = -1; this.kilit = this.kilitSure; this.kilitSure = Math.min(480, this.kilitSure * 2); this.gec(b); return; } this.bas = this.i; this.basFps = fps; }
      if (this.i < BASAMAK.length - 1) this.gec(Math.min(BASAMAK.length - 1, this.i + (fps < hedef * .72 ? 2 : 1))); // çok yavaşsa iki basamak birden
    } else { this.bas = -1; if (fps >= hedef * IYI) { if (++this.iyi >= 2) this.yeniAcildi = false; if (this.i > 0 && this.iyi >= this.bekle) { this.gec(this.i - 1); this.yeniAcildi = true; } } else this.iyi = 0; }
  }
}
