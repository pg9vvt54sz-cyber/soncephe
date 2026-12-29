// SON CEPHE – araç motorları (sürüm 145). Her motor ailesinin rölanti, düşük, orta ve yüksek devri ayrı gerçek kayıttır (kaynak ve lisans: s/SES_LISANS_EK.md); devir değişince kayıtlar birbirine karışır, tek kaydın hızı değiştirilmez.
// SURE: döngünün tam süresi (sn). Dosyanın başında ve sonunda .12 sn'lik kendi devamı vardır; mp3 kaydırması dikişte duyulmaz. Rüzgâr ve yol hışırtısı katmanı yoktur.
export const SURE = { sipertankimg: 2.35964, araba0: 2.03805, araba1: 2.12415, araba2: 2.33036, araba3: 2.41293, spor0: 1.43295, spor1: 1.20873, spor2: 1.45429, spor3: 1.53637, moto0: 2.72685, moto1: .56955, moto2: .73243, agir0: 4.01497, agir1: 1.40342, agir2: 1.3054 }, BAS = .06;
// F: kayıtların ateşleme sıklığı (Hz); d: rölantide ve en yüksek devirde istenen sıklık; ses: rölanti ve tam yük; kes: gaz yokken / tam gazda süzgeç (Hz); vites: ileri vites sayısı
export const AILE = {
  araba: { F: [38, 67.25, 80.94, 103.77], d: [29, 150], ses: [.30, .62], kes: [1500, 9000], vites: 5 },
  spor: { F: [31.94, 69.57, 103.66, 132.84], d: [32, 205], ses: [.32, .72], kes: [1900, 12000], vites: 6 },
  moto: { F: [21.2, 47.73, 65.55], d: [21, 112], ses: [.26, .60], kes: [2200, 12000], vites: 5 },
  agir: { F: [39, 70.03, 96.43], d: [36, 112], ses: [.38, .74], kes: [1300, 7000], vites: 5 } };
export const aileAd = (gor, tip) => tip === 'agir' ? 'agir' : tip === 'motor' ? 'moto' : /^(Hiper|Spor|UstuAcikGun|PembeCabrio|TaksiSpor)/.test(gor || '') ? 'spor' : 'araba';
export const motorAd = (gor, tip) => 'motor_' + aileAd(gor, tip);
// aynı ailede her görünüşün perdesi biraz ayrıdır (±%8)
export const perde = gor => { let h = 7; for (const c of gor || '') h = h * 31 + c.charCodeAt(0) >>> 0; return .92 + h % 17 / 100; };
// devir (0 rölanti … 1 en yüksek) → her kaydın payı ve çalma hızı. Komşu iki kayıt eşit güçle karışır
export function karisim(a, devir, pr, K, H) { const F = a.F, n = F.length, f = a.d[0] * Math.pow(a.d[1] / a.d[0], devir) * pr; let i = 0; while (i < n - 2 && f > F[i + 1]) i++; const t = Math.min(1, Math.max(0, Math.log(f / F[i]) / Math.log(F[i + 1] / F[i]))), u = Math.min(1, Math.max(0, (t - .2) / .6)); for (let k = 0; k < n; k++) { K[k] = k === i ? Math.cos(u * Math.PI / 2) : k === i + 1 ? Math.sin(u * Math.PI / 2) : 0; H[k] = Math.min(2.2, Math.max(.45, f / F[k])); } return f; }
// C: { katman, yukle(ad) → döngü bellekte mi (değilse indirmeyi başlatır) }
export function motorSesi(C, v) { const ad = motorAd(v.gor, v.T.tip), a = AILE[ad.slice(6)], L = a.F.map((_, i) => ad + i); let hz = true; for (const d of L) if (!C.yukle(d)) hz = false; if (!hz) return null; const s = C.katman(L, { ref: v.T.tip === 'agir' ? 12 : 8 }); if (!s) return null; const pr = perde(v.gor), K = L.map(() => 0), H = L.map(() => 1);
  return { ad, gor: v.gor, aile: a, K, H, f: 0, set(pos, vol = 0, devir = 0, yuk = 0) { this.f = karisim(a, devir, pr, K, H); s.set(pos, vol * (a.ses[0] + (a.ses[1] - a.ses[0]) * (.35 * devir + .65 * yuk)), K, H, a.kes[0] * Math.pow(a.kes[1] / a.kes[0], Math.min(1, .3 * devir + .7 * yuk))); }, stop() { s.stop(); } }; }
