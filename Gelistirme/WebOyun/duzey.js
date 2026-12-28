// SON CEPHE – grafik düzeyleri: Akıcı, Dengeli, HD, HDR, Ultra HD (Ayarlar > Grafik ve FPS). İlk satır, zayıf telefonlardaki Akıcı'dır.
// Düzey hiçbir zaman kendiliğinden değişmez. Oyuncu seçmediyse cihaza uygun düzey kullanılır (OTO). Kare hızı düşerse yalnız çözünürlük geçici kısılır (kalite.js); Ultra HD'de en çok 1,6 piksel oranına kadar.
export const OTO = -1;
// pr: piksel oranı sınırı · golge: gölge haritası · uzak: ayrıntı ve ev içi mesafesi çarpanı · doku: 1 tam boy, 2 bellek tasarrufu (en üst doku boyu yüklenmez) · kis: dinamik çözünürlük · hdr: zengin ışık (parlak alanlarda ayrıntı, derin gölge, canlı renk; ton eşlemede, ek çizim yok)
export const DUZEY = [
  { ad: 'Akıcı', pr: 1.1, golge: 512, uzak: 0.75, doku: 2, kis: 1 }, { ad: 'Akıcı', pr: 1.3, golge: 512, uzak: 0.88, doku: 2, kis: 1 }, { ad: 'Dengeli', pr: 1.6, golge: 1024, uzak: 1, doku: 1, kis: 1 },
  { ad: 'HD', pr: 1.9, golge: 2048, uzak: 1, doku: 1, kis: 1 }, { ad: 'HDR', pr: 2, golge: 2048, uzak: 1, doku: 1, kis: 1, hdr: 1 }, { ad: 'Ultra HD', pr: 3, golge: 2048, uzak: 1, doku: 1, kis: 1, hdr: 1 }];
export const ULTRA = 5, FPS = [30, 45, 60, 90, 120];
export function enYuksekFps(hz) {
  for (let i = FPS.length - 1; i >= 0; i--) if (FPS[i] <= hz + 5) return Math.max(60, FPS[i]);
  return 60;
}
export const duzeySinir = f => f >= 120 ? 2 : f >= 90 ? 3 : ULTRA; // ekranın desteklediği en yüksek FPS; o FPS'te gösterilen en yüksek grafik düzeyi
// eski kayıtlar (28: beş düzey, sonuncusu Ultra) ve eski kare hızları -> yeni karşılıkları
export const eskiDuzey = v => v === OTO ? OTO : [0, 1, 2, 3, 5][v] ?? OTO, yakinFps = v => FPS.reduce((a, b) => Math.abs(b - v) < Math.abs(a - v) ? b : a);
export const duzeyTemiz = v => Number.isInteger(v) && v >= OTO && v <= ULTRA ? v : OTO;

export function gpuAdi(gl) { try { const e = gl.getExtension('WEBGL_debug_renderer_info'); return String((e && gl.getParameter(e.UNMASKED_RENDERER_WEBGL)) || gl.getParameter(gl.RENDERER) || ''); } catch { return ''; } }
const n1 = (s, re) => { const m = re.exec(s); return m ? +m[1] : 0; };
// B: { gpu, mem (GB, yoksa 0), cekirdek, dokunma, ios, kisa, uzun (CSS piksel), dpr } -> { d: 0..5, neden }
export function cihazDuzey(B) {
  const g = B.gpu || ''; let d, neden;
  if (/swiftshader|llvmpipe|softpipe|basic render|software/i.test(g)) return { d: 0, bas: 0, neden: 'ekran kartı hızlandırması yok' };
  if (B.ios) { // Safari ekran kartını "Apple GPU" diye gizler: ekran ölçüsünden ayrılır. iPhone 11 = 414×896
    d = B.kisa >= 700 ? 3 : B.uzun >= 852 && B.uzun !== 896 && B.uzun !== 926 ? 4 : B.uzun >= 780 ? 3 : 2; neden = B.kisa >= 700 ? 'iPad' : d === 4 ? 'yeni iPhone' : B.uzun >= 780 ? 'iPhone X ve sonrası' : 'küçük ekranlı iPhone'; }
  else if (B.dokunma) { const ad = n1(g, /Adreno[^0-9]*(\d{3})/i), mg = n1(g, /Mali-G(\d{2,3})/i);
    if (ad) d = ad >= 740 ? 5 : ad >= 650 && ad < 700 || ad >= 725 ? 3 : ad >= 700 || ad >= 618 && ad < 650 || ad === 530 || ad === 540 ? 2 : ad >= 506 ? 1 : 0;
    else if (mg) d = mg >= 100 ? (mg >= 710 && mg < 900 ? (mg >= 715 ? 5 : 3) : mg >= 600 ? 2 : 1) : [78, 77].includes(mg) ? 3 : [76, 72, 71, 68].includes(mg) ? 2 : mg === 57 || mg === 52 ? 1 : 0;
    else if (/Mali-T|Mali-4|PowerVR.*(GE8|G6)|Vivante/i.test(g)) d = 0; else if (/Xclipse|Immortalis/i.test(g)) d = 4; else d = 2; neden = g.slice(0, 40) || 'tanınmayan ekran kartı'; }
  else { d = /NVIDIA|GeForce|Quadro|Radeon (RX|Pro)|Apple M\d/i.test(g) ? 5 : /Iris|Arc|Radeon|AMD/i.test(g) ? 3 : /Intel|UHD|HD Graphics/i.test(g) ? 2 : 3; if (/GT [67]\d\d|GeForce (MX1|[2-8]\d\dM? )/i.test(g)) d = 2; neden = g.replace(/^ANGLE \(([^,]*, )?/, '').slice(0, 44) || 'bilgisayar'; }
  const sinir = (s, n) => { if (d > s) { d = s; neden += ' · ' + n; } };
  if (B.mem) sinir(B.mem <= 2 ? 0 : B.mem <= 3 ? 1 : B.mem <= 4 && B.dokunma ? 2 : B.mem <= 4 ? 3 : 5, `${B.mem} GB bellek`); if (B.cekirdek && B.cekirdek <= 4 && !B.ios) sinir(B.dokunma ? 1 : 3, B.cekirdek + ' çekirdek');
  // 414×896 @2x iPhone XR / 11 ekran sınıfıdır. Aynı boyuttaki @3x modelleri ayır.
  const xr = B.ios && B.kisa === 414 && B.uzun === 896 && B.dpr === 2;
  const bas = xr ? Math.min(1, d) : B.ios && d === 3 && B.kisa < 700 ? 2 : d;
  return { d, neden, bas };
}
// Açık FPS tercihini ve masaüstünde ekran hızını koru.
export function savasFps(ayar, en, mobil, bas) {
  const f = ayar.fpsSO ? en : Math.min(ayar.fpsS, en);
  return mobil && bas <= 1 && !ayar.fpsElle && (ayar.fpsSO || ayar.fpsS === 60) && ayar.gfxS === OTO ? Math.min(30, f) : f; // 60'tan başka değer elle seçilmiştir, korunur
}
export const cihazBilgi = (gl, dokunma) => ({ gpu: gpuAdi(gl), mem: +navigator.deviceMemory || 0, cekirdek: navigator.hardwareConcurrency || 0, dokunma, ios: /iPhone|iPad|iPod/.test(navigator.userAgent) || (/Mac/.test(navigator.platform || '') && navigator.maxTouchPoints > 1), kisa: Math.min(screen.width, screen.height), uzun: Math.max(screen.width, screen.height), dpr: devicePixelRatio });

// kare hızı sınırı: ekran 60 Hz iken 45 seçilince ortalama gerçekten 45 olsun (tam bölünmeyen değerlerde kayma birikir)
export class KareSinir {
  constructor() { this.s = 0; this.cap = 0; this.hz = 0; }
  gec(now, cap, hz) {
    const adim = 1000 / cap;
    // Hedef değişimi veya uzun duraklamadan sonra eski kareleri telafi etmeye çalışma.
    if (cap !== this.cap || hz !== this.hz || now >= this.s + adim || cap >= hz) {
      this.cap = cap; this.hz = hz; this.s = now + adim;
      return true;
    }
    // Kesirli hızlarda en yakın ekran yenilemesini seç. Hedef zaman kaymasın.
    if (now + 500 / hz < this.s - .001) return false;
    this.s += adim;
    return true;
  }
}
// Ekranın yenileme hızı, oyun sürerken sürekli ölçülür (yüklenirken bir kez ölçmek 90/120 Hz ekranı 60 sanıyordu). Kare isteği ekran adımlarına oturur; yavaş karelerde aralık iki, üç adım olur,
// (60 Hz iPhone'da kare zamanları sarsıntılı gelir ve kısa olanlar 67-90 Hz sanılıyordu: yüksek hız ancak karelerin çoğu o ekranın adımlarına oturuyorsa kabul edilir)
// bu yüzden pencerenin en kısa çeyreğine bakılır. Yükselme hemen, düşme ancak uzun süre (≈12 pencere) hep düşükse kabul edilir. En az 60 sayılır.
const HZLER = [60, 72, 75, 90, 100, 120, 144, 165, 180, 240, 360];
export class HzOlcer { constructor() { this.hz = 60; this.o = 0; this.d = []; this.son = []; this.g = 0; this.kesin = 60; } // kesin: art arda altı pencere aynı ölçülen hız; ayarlardaki seçenekler buna göre açılır
  kare(now) { const f = now - this.o; this.o = now; if (!(f > .5 && f < 200)) return false; this.d.push(f); if (this.d.length < 60) return false; const T = this.d.slice(), L = this.d.sort((a, b) => a - b).slice(3, 18), ort = L.reduce((a, b) => a + b, 0) / L.length; this.d = [];
    const ham = 1000 / ort, yak = HZLER.reduce((a, b) => Math.abs(b - ham) < Math.abs(a - ham) ? b : a), uyan = T.filter(f => { const k = f / ort, y = Math.max(1, Math.round(k)); return Math.abs(k - y) < .16; }).length / T.length, h = ham < 66 || uyan < .6 || ham < 84 && (uyan < .85 || Math.min(Math.abs(ham - 72), Math.abs(ham - 75)) > 2) ? 60 : Math.abs(yak - ham) < ham * .06 ? yak : Math.round(ham); this.son.push(h); if (this.son.length > 12) this.son.shift(); this.g = h > 60 && Math.abs(h - this.hz) < this.hz * .06 ? this.g + 1 : 0; if (this.g >= 6) this.kesin = Math.max(this.kesin, this.hz);
    const y = h > this.hz ? (this.son.length > 1 && this.son[this.son.length - 2] >= h * .94 ? h : this.hz) : this.son.length === 12 ? Math.max(...this.son) : this.hz; if (y === this.hz) return false; this.hz = y; return true; } }
