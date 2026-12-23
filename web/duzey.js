// SON CEPHE – grafik düzeyleri: Otomatik, Ultra Akıcı, Akıcı, Dengeli, HD, HDR, Ultra HD (Ayarlar > Grafik).
// Elle seçilen düzey hiçbir zaman kendiliğinden değişmez; Ultra HD'de çözünürlük de hiç kısılmaz. Yalnız "Otomatik" cihaza göre başlar ve uzun süren yavaşlamada (ısınma) bir kademe iner.
export const OTO = -1;
// pr: piksel oranı sınırı · golge: gölge haritası · uzak: ayrıntı ve ev içi mesafesi çarpanı · doku: 1 tam boy, 2 bellek tasarrufu (en üst doku boyu yüklenmez) · kis: dinamik çözünürlük · hdr: zengin ışık (parlak alanlarda ayrıntı, derin gölge, canlı renk; ton eşlemede, ek çizim yok)
export const DUZEY = [
  { ad: 'Ultra Akıcı', pr: 0.8, golge: 0, uzak: 0.75, doku: 2, kis: 1 }, { ad: 'Akıcı', pr: 1, golge: 512, uzak: 0.88, doku: 2, kis: 1 }, { ad: 'Dengeli', pr: 1.3, golge: 1024, uzak: 1, doku: 1, kis: 1 },
  { ad: 'HD', pr: 1.6, golge: 2048, uzak: 1, doku: 1, kis: 1 }, { ad: 'HDR', pr: 2, golge: 2048, uzak: 1, doku: 1, kis: 1, hdr: 1 }, { ad: 'Ultra HD', pr: 3, golge: 2048, uzak: 1, doku: 1, kis: 0, hdr: 1 }];
export const ULTRA = 5, FPS = [30, 45, 60, 90, 120];
// eski kayıtlar (28: beş düzey, sonuncusu Ultra) ve eski kare hızları -> yeni karşılıkları
export const eskiDuzey = v => v === OTO ? OTO : [0, 1, 2, 3, 5][v] ?? OTO, yakinFps = v => FPS.reduce((a, b) => Math.abs(b - v) < Math.abs(a - v) ? b : a);
export const duzeyTemiz = v => Number.isInteger(v) && v >= OTO && v <= ULTRA ? v : OTO;

export function gpuAdi(gl) { try { const e = gl.getExtension('WEBGL_debug_renderer_info'); return String((e && gl.getParameter(e.UNMASKED_RENDERER_WEBGL)) || gl.getParameter(gl.RENDERER) || ''); } catch { return ''; } }
const n1 = (s, re) => { const m = re.exec(s); return m ? +m[1] : 0; };
// B: { gpu, mem (GB, yoksa 0), cekirdek, dokunma, ios, kisa, uzun (CSS piksel), dpr } -> { d: 0..5, neden }
export function cihazDuzey(B) {
  const g = B.gpu || ''; let d, neden;
  if (/swiftshader|llvmpipe|softpipe|basic render|software/i.test(g)) return { d: 0, neden: 'ekran kartı hızlandırması yok' };
  if (B.ios) { // Safari ekran kartını "Apple GPU" diye gizler: ekran ölçüsünden ayrılır. iPhone 11 = 414×896
    d = B.kisa >= 700 ? 3 : B.uzun >= 852 && B.uzun !== 896 && B.uzun !== 926 ? 4 : B.uzun >= 780 ? 3 : 2; neden = B.kisa >= 700 ? 'iPad' : d === 4 ? 'yeni iPhone' : B.uzun >= 780 ? 'iPhone X ve sonrası' : 'küçük ekranlı iPhone'; }
  else if (B.dokunma) { const ad = n1(g, /Adreno[^0-9]*(\d{3})/i), mg = n1(g, /Mali-G(\d{2,3})/i);
    if (ad) d = ad >= 740 ? 5 : ad >= 650 && ad < 700 || ad >= 725 ? 3 : ad >= 700 || ad >= 618 && ad < 650 || ad === 530 || ad === 540 ? 2 : ad >= 506 ? 1 : 0;
    else if (mg) d = mg >= 100 ? (mg >= 710 && mg < 900 ? (mg >= 715 ? 5 : 3) : mg >= 600 ? 2 : 1) : [78, 77].includes(mg) ? 3 : [76, 72, 71, 68].includes(mg) ? 2 : mg === 57 || mg === 52 ? 1 : 0;
    else if (/Mali-T|Mali-4|PowerVR.*(GE8|G6)|Vivante/i.test(g)) d = 0; else if (/Xclipse|Immortalis/i.test(g)) d = 4; else d = 2; neden = g.slice(0, 40) || 'tanınmayan ekran kartı'; }
  else { d = /NVIDIA|GeForce|Quadro|Radeon (RX|Pro)|Apple M\d/i.test(g) ? 5 : /Iris|Arc|Radeon|AMD/i.test(g) ? 3 : /Intel|UHD|HD Graphics/i.test(g) ? 2 : 3; if (/GT [67]\d\d|GeForce (MX1|[2-8]\d\dM? )/i.test(g)) d = 2; neden = g.replace(/^ANGLE \(([^,]*, )?/, '').slice(0, 44) || 'bilgisayar'; }
  const sinir = (s, n) => { if (d > s) { d = s; neden += ' · ' + n; } };
  if (B.mem) sinir(B.mem <= 2 ? 0 : B.mem <= 3 ? 1 : B.mem <= 4 && B.dokunma ? 2 : B.mem <= 4 ? 3 : 5, `${B.mem} GB bellek`); if (B.cekirdek && B.cekirdek <= 4 && !B.ios) sinir(B.dokunma ? 1 : 3, B.cekirdek + ' çekirdek');
  return { d, neden, bas: B.ios && d === 3 && B.kisa < 700 ? 2 : d }; // bas: ilk maçın düzeyi. iPhone X–11 sınıfı Dengeli başlar, maç rahat geçerse HD'ye çıkar
}
export const cihazBilgi = (gl, dokunma) => ({ gpu: gpuAdi(gl), mem: +navigator.deviceMemory || 0, cekirdek: navigator.hardwareConcurrency || 0, dokunma, ios: /iPhone|iPad|iPod/.test(navigator.userAgent) || (/Mac/.test(navigator.platform || '') && navigator.maxTouchPoints > 1), kisa: Math.min(screen.width, screen.height), uzun: Math.max(screen.width, screen.height), dpr: devicePixelRatio });

// Otomatik: başlangıç düzeyi + ısınma/uzun yavaşlama takibi. Maç içinde yalnız İNER (en çok bir kez/dk, iki kademe); çıkış ancak yeni maçta ve bir önceki maç rahat geçtiyse denenir: titreşim olmaz.
export class Otomatik {
  constructor(C) { this.C = C; const k = C.store.get('otoDuzey2', null), taze = k && Date.now() - k.t < 864e5 && k.c === C.cihaz.d; this.d = taze ? Math.min(C.cihaz.d, Math.max(0, k.d | 0)) : Math.min(C.cihaz.d, C.cihaz.bas ?? C.cihaz.d); this.macBasi(true); }
  macBasi(ilk) { if (!ilk && this.d < this.C.cihaz.d && this.rahat) this.yaz(this.d + 1); this.rahat = false; this.kotu = 0; this.iyi = 0; this.bekle = 25; this.ilk = 0; this.n = 0; this.indi = 0; this.once = 0; }
  yaz(d) { this.d = d; this.C.store.set('otoDuzey2', { d, t: Date.now(), c: this.C.cihaz.d }); }
  // kalite.js her pencerede (≈1,5 sn) bildirir: fps, hedef, sonuna gelindi mi (çözünürlük artık kısılamıyor ya da kısmak işe yaramıyor)
  olc(sure, fps, hedef, dayandi) {
    if ((this.bekle -= sure) > 0) return false; const o = fps / hedef; if (this.n < 20) { this.ilk += o; this.n++; }
    if (this.once && this.n === 20) { const y = this.once; this.once = 0; if (this.ilk / 20 < y * 1.08) { this.indi = 9; this.kotu = 0; this.yaz(this.d + 1); return true; } } // inmek işe yaramadı (düşük güç modundaki 30 kare kilidi, işlemci sınırı): görüntü geri açılır, bu maçta bir daha denenmez
    const isindi = this.n >= 20 && o < this.ilk / this.n * 0.8; // maçın başına göre belirgin yavaşladı
    if (o < 0.8 && (dayandi || isindi)) this.kotu += sure; else if (o >= 0.92) { this.kotu = Math.max(0, this.kotu - 2 * sure); this.iyi += sure; } if (this.iyi > 180 && !this.indi) this.rahat = true;
    if (this.kotu < 12 || this.d <= 0 || this.indi >= 2 || this.once) return false; this.kotu = 0; this.indi++; this.once = o; this.rahat = false; this.bekle = 60; this.n = 0; this.ilk = 0; this.yaz(this.d - 1); return true;
  }
}
// kare hızı sınırı: ekran 60 Hz iken 45 seçilince ortalama gerçekten 45 olsun (tam bölünmeyen değerlerde kayma birikir)
export class KareSinir { constructor() { this.s = 0; } gec(now, cap, hz) { if (cap >= hz - 5) { this.s = now; return true; } const a = 1000 / cap; if (now < this.s - 2) return false; this.s = Math.max(this.s + a, now - a * .5); return true; } }
// Ekranın yenileme hızı, oyun sürerken sürekli ölçülür (yüklenirken bir kez ölçmek 90/120 Hz ekranı 60 sanıyordu). Kare isteği ekran adımlarına oturur; yavaş karelerde aralık iki, üç adım olur,
// (60 Hz iPhone'da kare zamanları sarsıntılı gelir ve kısa olanlar 67-90 Hz sanılıyordu: yüksek hız ancak karelerin çoğu o ekranın adımlarına oturuyorsa kabul edilir)
// bu yüzden pencerenin en kısa çeyreğine bakılır. Yükselme hemen, düşme ancak uzun süre (≈12 pencere) hep düşükse kabul edilir. En az 60 sayılır.
const HZLER = [60, 72, 75, 90, 100, 120, 144, 165, 180, 240, 360];
export class HzOlcer { constructor() { this.hz = 60; this.o = 0; this.d = []; this.son = []; }
  kare(now) { const f = now - this.o; this.o = now; if (!(f > .5 && f < 200)) return false; this.d.push(f); if (this.d.length < 60) return false; const T = this.d.slice(), L = this.d.sort((a, b) => a - b).slice(3, 18), ort = L.reduce((a, b) => a + b, 0) / L.length; this.d = [];
    const ham = 1000 / ort, yak = HZLER.reduce((a, b) => Math.abs(b - ham) < Math.abs(a - ham) ? b : a), uyan = T.filter(f => { const k = f / ort, y = Math.max(1, Math.round(k)); return Math.abs(k - y) < .16; }).length / T.length, h = ham < 66 || uyan < .6 || ham < 84 && (uyan < .85 || Math.min(Math.abs(ham - 72), Math.abs(ham - 75)) > 2) ? 60 : Math.abs(yak - ham) < ham * .06 ? yak : Math.round(ham); this.son.push(h); if (this.son.length > 12) this.son.shift();
    const y = h > this.hz ? (this.son.length > 1 && this.son[this.son.length - 2] >= h * .94 ? h : this.hz) : this.son.length === 12 ? Math.max(...this.son) : this.hz; if (y === this.hz) return false; this.hz = y; return true; } }
