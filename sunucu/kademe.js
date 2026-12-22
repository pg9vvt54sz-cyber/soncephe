// SON CEPHE – kademe (rank) puanı ve görünüm kilitleri. Tek doğru kaynak sunucudur; telefondaki kademe.js/desen.js yalnız gösterir.
// Sıra: Gümüş I…V → Altın I…V → Platin I…V → Taç I…V → As I…V → Fatih. Herkes Gümüş I (0 puan) ile başlar.
'use strict';
const GRUP = [['Gümüş', 100], ['Altın', 120], ['Platin', 150], ['Taç', 200], ['As', 250]]; // [ad, bir alt kademenin puan genişliği]
const ESIK = []; { let t = 0; for (const [, g] of GRUP) for (let i = 0; i < 5; i++) { ESIK.push(t); t += g; } ESIK.push(t); } // 26 eşik; sonuncusu Fatih
const kademe = kp => { let i = ESIK.length - 1; while (i > 0 && !(kp >= ESIK[i])) i--; return i; }, grup = k => Math.min(5, Math.floor(k / 5));

// Maç başarımı (0-100): takım sırası 50, öldürme 24 (gerçek oyuncu 5, bot 1,6), hasar 10, hayatta kalma 10, galibiyet 6.
function basari(s) { const n = Math.max(2, s.takim || 25), p = Math.min(1, Math.max(0, (s.place - 1) / (n - 1))), gk = Math.min(s.kills || 0, s.gk || 0), bk = Math.max(0, (s.kills || 0) - gk);
  return 50 * Math.pow(1 - p, 1.6) + Math.min(24, gk * 5 + bk * 1.6) + Math.min(10, (s.dmg || 0) / 120) + Math.min(1, (s.surv || 0) / (s.hr === 'vadi' ? 840 : 1200)) * 10 + (s.won ? 6 : 0); }
// Her kademenin beklediği başarım, kazanç/kayıp çarpanı ve bir maçtaki en çok kazanç/kayıp: yukarı çıktıkça beklenti ve kayıp büyür, kazanç küçülür.
const AYAR = [[16, .56, .30, 28, 6], [30, .50, .50, 24, 14], [42, .45, .68, 21, 20], [54, .40, .85, 18, 27], [63, .35, 1, 15, 33], [70, .30, 1.15, 12, 40]];
function puan(s, kp) { const k = kademe(kp), g = grup(k), A = AYAR[g], B = AYAR[Math.min(5, g + 1)], u = g < 5 ? (k % 5) / 5 : 0, a = i => A[i] + (B[i] - A[i]) * u, f = basari(s) - a(0);
  const d = f >= 0 ? Math.min(a(3), f * a(1)) : -Math.min(a(4), -f * a(2)); return Math.max(-Math.round(kp), Math.round(d)); }

// ---------------------------------------------------------------- görünüm kilitleri
// Kural: sv = gereken seviye, kd = gereken kademe grubu (0 Gümüş … 5 Fatih; bir kez ulaşmak yeter), oz = yalnız özel hesaplar. Özel hesapta silah ve sandık desenlerinin hepsi açıktır.
const GUN = ['M416', 'AKM', 'M1911', 'M16', 'KSR29', 'R870', 'M60', 'VZ61'];
const DESEN = { karbon: ['k', {}], orman: ['o', {}], bayrak: ['r', { sv: 3 }], col: ['c', { sv: 6 }], gece: ['g', { kd: 1 }], neon: ['n', { kd: 2 }], yildirim: ['m', { kd: 3 }], fatih: ['f', { kd: 5 }], buz: ['z', { oz: 1 }], alev: ['a', { oz: 1 }], ejder: ['e', { oz: 1 }] };
const KASA = { karbon: ['k', {}], gece: ['g', { sv: 4 }], altin: ['l', { kd: 2 }], neon: ['n', { kd: 3 }], fatih: ['f', { kd: 5 }], buz: ['z', { oz: 1 }], alev: ['a', { oz: 1 }], ejder: ['e', { oz: 1 }] };
const CERCEVE = { tac: ['t', { kd: 3 }], as: ['s', { kd: 4 }], fatih: ['f', { kd: 5 }] };
const kodAd = T => Object.fromEntries(Object.entries(T).map(([a, [k]]) => [k, a])), DK = kodAd(DESEN), KK = kodAd(KASA), CK = kodAd(CERCEVE);
const acik = (kural, p, oz) => kural.oz ? !!oz : !!oz || ((kural.sv || 0) <= (p?.level || 1) && (kural.kd || 0) <= grup(kademe(Math.max(p?.kp || 0, p?.kpEn || 0))));
const gecer = (T, ad, p, oz) => typeof ad === 'string' && Object.hasOwn(T, ad) && acik(T[ad][1], p, oz);
// profildeki seçimler: kilitli ya da bilinmeyen değer silinir
function temizle(p, oz) { const s = {}; if (p.sd && typeof p.sd === 'object') for (const g of GUN) if (gecer(DESEN, p.sd[g], p, oz)) s[g] = p.sd[g]; p.sd = s; if (!gecer(KASA, p.sk, p, oz)) p.sk = ''; if (!gecer(CERCEVE, p.cr, p, false)) p.cr = ''; return p; }
// maçta ve takımda dolaşan kısa kod: 8 silah + sandık + çerçeve ('-' = standart)
function kodTemiz(ds, p, oz) { ds = typeof ds === 'string' ? ds : ''; let o = ''; for (let i = 0; i < 10; i++) { const c = ds[i] || '-', [T, K] = i < 8 ? [DESEN, DK] : i === 8 ? [KASA, KK] : [CERCEVE, CK]; o += Object.hasOwn(K, c) && gecer(T, K[c], p, i < 9 && oz) ? c : '-'; } return o; }
module.exports = { GRUP, ESIK, kademe, grup, basari, puan, DESEN, KASA, CERCEVE, GUN, acik, temizle, kodTemiz };
