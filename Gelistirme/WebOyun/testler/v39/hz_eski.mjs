    if (this.once && this.n === 20) { const y = this.once; this.once = 0; if (this.ilk / 20 < y * 1.08) { this.indi = 9; this.kotu = 0; this.yaz(this.d + 1); return true; } } // inmek işe yaramadı (düşük güç modundaki 30 kare kilidi, işlemci sınırı): görüntü geri açılır, bu maçta bir daha denenmez
    const isindi = this.n >= 20 && o < this.ilk / this.n * 0.8; // maçın başına göre belirgin yavaşladı
    if (o < 0.8 && (dayandi || isindi)) this.kotu += sure; else if (o >= 0.92) { this.kotu = Math.max(0, this.kotu - 2 * sure); this.iyi += sure; } if (this.iyi > 180 && !this.indi) this.rahat = true;
    if (this.kotu < 12 || this.d <= 0 || this.indi >= 2 || this.once) return false; this.kotu = 0; this.indi++; this.once = o; this.rahat = false; this.bekle = 60; this.n = 0; this.ilk = 0; this.yaz(this.d - 1); return true;
  }
}
// kare hızı sınırı: ekran 60 Hz iken 45 seçilince ortalama gerçekten 45 olsun (tam bölünmeyen değerlerde kayma birikir)
export class KareSinir { constructor() { this.s = 0; } gec(now, cap, hz) { if (cap >= hz - 5) { this.s = now; return true; } const a = 1000 / cap; if (now < this.s - 2) return false; this.s = Math.max(this.s + a, now - a * .5); return true; } }
// Ekranın yenileme hızı, oyun sürerken sürekli ölçülür (yüklenirken bir kez ölçmek 90/120 Hz ekranı 60 sanıyordu). Kare isteği ekran adımlarına oturur; yavaş karelerde aralık iki, üç adım olur,
// bu yüzden pencerenin en kısa çeyreğine bakılır. Yükselme hemen, düşme ancak uzun süre (≈12 pencere) hep düşükse kabul edilir. En az 60 sayılır.
const HZLER = [60, 72, 75, 90, 100, 120, 144, 165, 180, 240, 360];
export class HzOlcer { constructor() { this.hz = 60; this.o = 0; this.d = []; this.son = []; }
  kare(now) { const f = now - this.o; this.o = now; if (!(f > .5 && f < 200)) return false; this.d.push(f); if (this.d.length < 60) return false; const L = this.d.sort((a, b) => a - b).slice(3, 18), ort = L.reduce((a, b) => a + b, 0) / L.length; this.d = [];
    const ham = 1000 / ort, yak = HZLER.reduce((a, b) => Math.abs(b - ham) < Math.abs(a - ham) ? b : a), h = ham < 66 ? 60 : Math.abs(yak - ham) < ham * .06 ? yak : Math.round(ham); this.son.push(h); if (this.son.length > 12) this.son.shift();
    const y = h > this.hz ? (this.son.length > 1 && this.son[this.son.length - 2] >= h * .94 ? h : this.hz) : this.son.length === 12 ? Math.max(...this.son) : this.hz; if (y === this.hz) return false; this.hz = y; return true; } }
