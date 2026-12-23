// SON CEPHE – rütbe (rank) puanı ve görünüm kilitleri. Tek doğru kaynak sunucudur; telefondaki kademe.js/desen.js yalnız gösterir. Sezon, sıralama ve modlar rank.js'te.
// Sıra: Bronz, Gümüş, Altın, Platin, Elmas, Taç (her biri I…V) → As, As Ustası (★1…★5) → As Hâkimi (★1…★50) → Fatih. Yeni hesap Bronz I (0 puan) ile başlar.
// Rütbe numarası k: 0-29 alt kademeler, 30-34 As, 35-39 As Ustası, 40-89 As Hâkimi, 100 Fatih. Fatih puanla değil, sezon sıralamasıyla verilir (rank.js).
'use strict';
const GRUP = [['Bronz', 80], ['Gümüş', 100], ['Altın', 120], ['Platin', 150], ['Elmas', 180], ['Taç', 200], ['As', 120], ['As Ustası', 140], ['As Hâkimi', 150], ['Fatih', 0]]; // [ad, bir alt kademenin ya da yıldızın puan genişliği]
const ESIK = []; let HAKIM = 0; for (const [, g] of GRUP.slice(0, 8)) for (let i = 0; i < 5; i++) { ESIK.push(HAKIM); HAKIM += g; } ESIK.push(HAKIM); // 41 eşik; sonuncusu As Hâkimi
const FATIH = 100, kademe = kp => { if (kp >= HAKIM) return 40 + Math.min(49, Math.floor((kp - HAKIM) / 150)); let i = 39; while (i > 0 && !(kp >= ESIK[i])) i--; return i; }, grup = k => k >= FATIH ? 9 : k >= 40 ? 8 : Math.max(0, Math.floor(k / 5) || 0);
const rutbe = p => p ? Number.isInteger(p.kn) ? p.kn : kademe(p.kp || 0) : 0; // oyuncunun gösterilen rütbesi (kn'yi rank.js yazar)

// ---- eski düzen (Gümüş, Altın, Platin, Taç, As I…V, Fatih): aynı ad, aynı alt kademe, alt kademe içinde aynı oran
const ESKI = [[1, 100], [2, 120], [3, 150], [5, 200], [6, 250]], ESKI_FATIH = 4100;
function goc(kp) { kp = Number.isFinite(kp) && kp > 0 ? kp : 0; if (kp >= ESKI_FATIH) return Math.round(HAKIM + kp - ESKI_FATIH); let t = 0; for (const [g, w] of ESKI) { if (kp < t + 5 * w) { const i = Math.floor((kp - t) / w); return ESIK[g * 5 + i] + Math.floor((kp - t - i * w) / w * GRUP[g][1]); } t += 5 * w; } }
// Görünüm kilitlerindeki kd numaraları değişmedi (0 Gümüş, 1 Altın, 2 Platin, 3 Taç, 4 As, 5 Fatih); yeni rütbe grubu → açtığı en yüksek kd
const KILIT = [0, 0, 1, 2, 2, 3, 4, 4, 4, 5], enGrup = p => Math.max(grup(p?.enk | 0), grup(kademe(Math.max(p?.kp || 0, p?.kpEn || 0))));

// Maç başarımı (0-100): takım sırası 46, etkisiz hale getirme 24 (gerçek oyuncu 5, bot 1,6), hasar 10, hayatta kalma 10, kaldırılan takım arkadaşı 4 (kişi başı 2), galibiyet 6.
function basari(s) { const n = Math.max(2, s.takim || 25), p = Math.min(1, Math.max(0, (s.place - 1) / (n - 1))), gk = Math.min(s.kills || 0, s.gk || 0), bk = Math.max(0, (s.kills || 0) - gk);
  return 46 * Math.pow(1 - p, 1.6) + Math.min(24, gk * 5 + bk * 1.6) + Math.min(10, (s.dmg || 0) / 120) + Math.min(1, (s.surv || 0) / (s.hr === 'vadi' ? 840 : 1200)) * 10 + Math.min(4, (s.kal || 0) * 2) + (s.won ? 6 : 0); }
// Her rütbenin beklediği başarım, kazanç/kayıp çarpanı ve bir maçtaki en çok kazanç/kayıp: yukarı çıktıkça beklenti ve kayıp büyür, kazanç küçülür.
const AYAR = [[10, .60, .20, 30, 4], [16, .56, .30, 28, 6], [30, .50, .50, 24, 14], [42, .45, .68, 21, 20], [48, .42, .77, 20, 24], [54, .40, .85, 18, 27], [63, .35, 1, 15, 33], [67, .32, 1.08, 13, 37], [70, .30, 1.15, 12, 40]];
// Arena (8v8, kısa tur): kademe kazancı bilerek küçüktür (en çok +8, botlara karşı en çok +3, Taç ve üstünde yarısı), kayıp kademeyle büyür. Asıl yükselme Battle Royale maçlarındadır.
function arenaPuan(s, kp) { const g = [0, 0, 1, 2, 2.5, 3, 4, 4.5, 5, 5][grup(kademe(kp))], gk = Math.min(s.kills || 0, s.gk || 0); let d; if (s.won) { d = 2 + Math.min(1, (s.kills || 0) / 12) + (s.dusman > 0 ? Math.min(3, gk * .4) + Math.min(2, s.dusman * .4) : 0); if (g >= 3) d /= 2; } else if (s.ber) d = Math.min(1, (s.kills || 0) / 12) + Math.min(1, gk * .2); /* berabere: kayıp yok, küçük kazanç */ else d = -(1 + g * 1.6 + (s.terk ? 4 : 0)) + Math.min(1.5, gk * .2); return Math.max(-Math.round(kp), Math.round(d)); }
function puan(s, kp) { if (s.arena) return arenaPuan(s, kp); const k = kademe(kp), g = grup(k), A = AYAR[Math.min(8, g)], B = AYAR[Math.min(8, g + 1)], u = g < 8 ? (k % 5) / 5 : 0, a = i => A[i] + (B[i] - A[i]) * u, f = basari(s) - a(0);
  const d = f >= 0 ? Math.min(a(3), f * a(1)) : -Math.min(a(4), -f * a(2)); return Math.max(-Math.round(kp), Math.round(d)); }

// ---------------------------------------------------------------- görünüm kilitleri
// Kural: sv = gereken seviye, kd = gereken rütbe (0 Gümüş, 1 Altın, 2 Platin, 3 Taç, 4 As, 5 Fatih; bir kez ulaşmak yeter), oz = yalnız özel hesaplar. Özel hesapta silah ve sandık desenlerinin hepsi açıktır.
const GUN = ['M416', 'AKM', 'M1911', 'M16', 'KSR29', 'R870', 'M60', 'VZ61'];
const DESEN = { karbon: ['k', {}], orman: ['o', {}], bayrak: ['r', { sv: 3 }], col: ['c', { sv: 6 }], gece: ['g', { kd: 1 }], neon: ['n', { kd: 2 }], yildirim: ['m', { kd: 3 }], fatih: ['f', { kd: 5 }], buz: ['z', { oz: 1 }], alev: ['a', { oz: 1 }], ejder: ['e', { oz: 1 }],
  damask: ['d', {}], pembe: ['p', {}], safak: ['s', { sv: 5 }], kaplan: ['t', { sv: 8 }], gumus: ['u', { sv: 9 }], zumrut: ['v', { sv: 10 }], okyanus: ['w', { sv: 12 }], zehir: ['x', { sv: 15 }], cini: ['i', { kd: 1 }], kiraz: ['h', { kd: 1 }], yakut: ['y', { kd: 2 }], kuzey: ['b', { kd: 3 }], mermer: ['q', { kd: 3 }], galaksi: ['j', { kd: 4 }], lav: ['V', { kd: 4 }], anka: ['A', { oz: 1 }] };
const KASA = { karbon: ['k', {}], gece: ['g', { sv: 4 }], altin: ['l', { kd: 2 }], neon: ['n', { kd: 3 }], fatih: ['f', { kd: 5 }], buz: ['z', { oz: 1 }], alev: ['a', { oz: 1 }], ejder: ['e', { oz: 1 }] };
for (const d in DESEN) KASA[d] ||= DESEN[d]; // her desenin sandığı vardır; adı geçmeyenlerde kural desenle aynıdır
const BICAK = { komando: ['k', {}], karambit: ['r', {}], avci: ['a', { sv: 4 }], kelebek: ['b', { sv: 8 }], pala: ['p', { kd: 1 }] };
const ELDIVEN = Object.fromEntries(Object.entries({ karbon: {}, pembe: {}, bayrak: { sv: 3 }, kaplan: { sv: 4 }, safak: { sv: 6 }, okyanus: { sv: 9 }, cini: { kd: 1 }, gece: { kd: 1 }, neon: { kd: 2 }, yakut: { kd: 2 }, kuzey: { kd: 3 }, fatih: { kd: 5 }, buz: { oz: 1 }, ejder: { oz: 1 }, anka: { oz: 1 } }).map(([d, s]) => [d, [DESEN[d][0], s]]));
const CER_AD = ['bronz', 'gumus', 'altin', 'platin', 'elmas', 'tac', 'as', 'asusta', 'ashakim', 'fatih'], CERCEVE = Object.fromEntries(['b', 'g', 'a', 'p', 'e', 't', 's', 'u', 'h', 'f'].map((k, g) => [CER_AD[g], [k, { g }]])); // profil çerçevesi: g = gereken rütbe grubu; 'altin.3' = 3. sezonun damgalı çerçevesi (yalnız p.cv listesindekiler)
// Seçim: '' = otomatik (güncel rütbenin çerçevesi), 'yok' = çerçevesiz
// Yöneticinin gönderdiği eşyalar (yonet.js): p.hk yalnız sunucuda yazılır, telefondan gelen değer yok sayılır (hesap.js › profBirlestir)
const hak = (p, h, ad) => Array.isArray(p?.hk) && p.hk.includes(h + '.' + ad), HARFI = new Map([[DESEN, 'd'], [KASA, 'k'], [BICAK, 'b'], [ELDIVEN, 'e']]);
const cerGecer = (c, p) => { if (typeof c !== 'string') return false; if (c === '' || c === 'yok') return true; const [ad, s, x] = c.split('.'); return Object.hasOwn(CERCEVE, ad) && x === undefined && (s === undefined ? enGrup(p) >= CERCEVE[ad][1].g || hak(p, 'c', ad) : Array.isArray(p?.cv) && p.cv.includes(c)); };
const cerGor = p => p ? p.cr === 'yok' ? '' : p.cr && cerGecer(p.cr, p) ? p.cr : CER_AD[grup(rutbe(p))] : ''; // başkalarının gördüğü çerçeve
const kodAd = T => Object.fromEntries(Object.entries(T).map(([a, [k]]) => [k, a])), DK = kodAd(DESEN), KK = kodAd(KASA), BK = kodAd(BICAK), EK = kodAd(ELDIVEN);
const acik = (kural, p, oz) => kural.oz ? !!oz : !!oz || ((kural.sv || 0) <= (p?.level || 1) && (kural.kd || 0) <= KILIT[enGrup(p)] && (kural.g || 0) <= enGrup(p));
const gecer = (T, ad, p, oz) => typeof ad === 'string' && Object.hasOwn(T, ad) && (acik(T[ad][1], p, oz) || hak(p, HARFI.get(T), ad));
// profildeki seçimler: kilitli ya da bilinmeyen değer silinir
function temizle(p, oz) { const s = {}; if (p.sd && typeof p.sd === 'object') for (const g of [...GUN, 'Bicak']) if (gecer(DESEN, p.sd[g], p, oz)) s[g] = p.sd[g]; p.sd = s; if (!cerGecer(p.cr, p)) p.cr = ''; if (!gecer(KASA, p.sk, p, oz)) p.sk = ''; if (!gecer(BICAK, p.bm, p, oz)) p.bm = ''; if (!gecer(ELDIVEN, p.ed, p, oz)) p.ed = ''; return p; }
// maçta ve takımda dolaşan kısa kod: 8 silah + sandık + çerçeve + bıçak modeli + bıçak deseni + eldiven ('-' = standart)
function kodTemiz(ds, p, oz) { ds = typeof ds === 'string' ? ds : ''; let o = ''; for (let i = 0; i < 13; i++) { if (i === 9) { o += CERCEVE[cerGor(p).split('.')[0]]?.[0] || '-'; continue; } /* çerçeveyi istemci söylemez */ const c = ds[i] || '-', [T, K] = i < 8 || i === 11 ? [DESEN, DK] : i === 8 ? [KASA, KK] : i === 10 ? [BICAK, BK] : [ELDIVEN, EK]; o += Object.hasOwn(K, c) && gecer(T, K[c], p, oz) ? c : '-'; } return o; }
// ölüm sandığının deseni: ölenin sandık deseni, yoksa elindeki silahın deseni; ikisi de yoksa (botlar) öldürenin sandık deseni. Harfler silah ve sandıkta ortaktır
const sandikHarf = (ds, silah, kimDs, kimSilah) => { const q = (d, i) => { const h = i >= 0 && d?.[i]; return h && h !== '-' ? h : ''; }; return q(ds, GUN.indexOf(silah)) || q(kimDs, GUN.indexOf(kimSilah)) || q(ds, 8) || q(kimDs, 8) || '-'; };
module.exports = { sandikHarf, GRUP, ESIK, HAKIM, FATIH, ESKI_FATIH, KILIT, CER_AD, kademe, grup, rutbe, enGrup, goc, cerGecer, cerGor, basari, puan, DESEN, KASA, CERCEVE, BICAK, ELDIVEN, GUN, acik, hak, temizle, kodTemiz };
