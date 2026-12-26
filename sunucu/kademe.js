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
// v37 ve öncesinde desenler rütbeyle açılıyordu; KILIT (rütbe grubu → açtığı en yüksek kd: 0 Gümüş … 5 Fatih) yalnız eski hakların bir kez hesaba yazılması içindir (sans.js › eskiHak)
const KILIT = [0, 0, 1, 2, 2, 3, 4, 4, 4, 5], enGrup = p => Math.max(grup(p?.enk | 0), grup(kademe(Math.max(p?.kp || 0, p?.kpEn || 0))));

// Maç başarımı (0-100): takım sırası 46, etkisiz hale getirme 24 (gerçek oyuncu 5, bot 1,6), hasar 10, hayatta kalma 10, kaldırılan takım arkadaşı 4 (kişi başı 2), galibiyet 6.
function basari(s) { const n = Math.max(2, s.takim || 25), p = Math.min(1, Math.max(0, (s.place - 1) / (n - 1))), gk = Math.min(s.kills || 0, s.gk || 0), bk = Math.max(0, (s.kills || 0) - gk);
  return 46 * Math.pow(1 - p, 1.6) + Math.min(24, gk * 5 + bk * 1.6) + Math.min(10, (s.dmg || 0) / 120) + Math.min(1, (s.surv || 0) / (s.hr === 'vadi' ? 840 : 1680)) * 10 + Math.min(4, (s.kal || 0) * 2) + (s.won ? 6 : 0); }
// Her rütbenin beklediği başarım, kazanç/kayıp çarpanı ve bir maçtaki en çok kazanç/kayıp: yukarı çıktıkça beklenti ve kayıp büyür, kazanç küçülür.
const AYAR = [[10, .60, .20, 30, 4], [16, .56, .30, 28, 6], [30, .50, .50, 24, 14], [42, .45, .68, 21, 20], [48, .42, .77, 20, 24], [54, .40, .85, 18, 27], [63, .35, 1, 15, 33], [67, .32, 1.08, 13, 37], [70, .30, 1.15, 12, 40]];
// Kum Kale (8v8 arena) rütbe puanı vermez: ne artar ne azalır (rank.js › mac).
function puan(s, kp) { if (s.arena) return 0; const k = kademe(kp), g = grup(k), A = AYAR[Math.min(8, g)], B = AYAR[Math.min(8, g + 1)], u = g < 8 ? (k % 5) / 5 : 0, a = i => A[i] + (B[i] - A[i]) * u, f = basari(s) - a(0);
  const d = f >= 0 ? Math.min(a(3), f * a(1)) : -Math.min(a(4), -f * a(2)); return Math.max(-Math.round(kp), Math.round(d)); }

// ---------------------------------------------------------------- görünüm kilitleri
// Kural: {} = herkese açık; sn = yalnız şans sandığından çıkar (sans.js), nadirliği: 1 Sıradan, 2 Nadir, 3 Destansı, 4 Efsane. Seviye ya da rütbe şartı yoktur. Özel hesapta hepsi açıktır.
const GUN = ['M416', 'AKM', 'M1911', 'M16', 'KSR29', 'R870', 'M60', 'VZ61', 'AUG', 'Groza', 'AWM', 'M249', 'Uzi', 'UMP', 'Kar98', 'M24'], dsYer = ad => { const i = GUN.indexOf(ad); return i < 0 ? -1 : i < 8 ? i : i + 5; }; // koddaki yer: ilk 8 silah 0-7, sonradan gelenler 13 ve sonrası
const DESEN = { karbon: ['k', { sn: 1 }], orman: ['o', { sn: 1 }], bayrak: ['r', { sn: 1 }], col: ['c', { sn: 1 }], gece: ['g', { sn: 2 }], neon: ['n', { sn: 3 }], yildirim: ['m', { sn: 3 }], fatih: ['f', { sn: 4 }], buz: ['z', { sn: 4 }], alev: ['a', { sn: 4 }], ejder: ['e', { sn: 4 }],
  damask: ['d', { sn: 2 }], pembe: ['p', { sn: 2 }], safak: ['s', { sn: 1 }], kaplan: ['t', { sn: 1 }], gumus: ['u', { sn: 2 }], zumrut: ['v', { sn: 2 }], okyanus: ['w', { sn: 2 }], zehir: ['x', { sn: 2 }], cini: ['i', { sn: 2 }], kiraz: ['h', { sn: 2 }], yakut: ['y', { sn: 3 }], kuzey: ['b', { sn: 3 }], mermer: ['q', { sn: 3 }], galaksi: ['j', { sn: 4 }], lav: ['V', { sn: 4 }], anka: ['A', { sn: 4 }] };
// Her eşyanın yalnız kendine ait desenleri (telefondaki desen50.js): kimlik '<eşya>.<sıra>', kısa kodda o eşyanın yerinde 1-9 rakamı; hepsi herkese açıktır
const OZEL = { M416: 5, AKM: 5, M16: 3, Groza: 3, AUG: 3, M249: 3, Kar98: 3, M24: 3, AWM: 4, Uzi: 3, UMP: 3, R870: 3, M1911: 3, Bicak: 6, Bomba: 5, Sis: 5 }, DS_BOY = 25, BOMBA_YER = 21, SIS_YER = 22;
const YER = Array(DS_BOY).fill(''); GUN.forEach(g => { YER[dsYer(g)] = g; }); YER[11] = 'Bicak'; YER[BOMBA_YER] = 'Bomba'; YER[SIS_YER] = 'Sis';
const ozelNo = (g, id) => { if (typeof id !== 'string' || !Object.hasOwn(OZEL, g) || !id.startsWith(g + '.')) return 0; const n = id.slice(g.length + 1); return /^[1-9]$/.test(n) && +n <= OZEL[g] ? +n : 0; };
// oyundan kalkan silahın deseni yerine gelen silaha geçer; yeni silahta seçim varsa o kalır
const KALKAN = [['KSR29', 'M24'], ['M60', 'M249'], ['VZ61', 'Uzi']];
const KASA = { karbon: ['k', {}], gece: ['g', { sn: 1 }], altin: ['l', { sn: 3 }], neon: ['n', { sn: 3 }], fatih: ['f', { sn: 4 }], buz: ['z', { sn: 4 }], alev: ['a', { sn: 4 }], ejder: ['e', { sn: 4 }] };
// v50: bu dört desen her silahta aynı durduğu için artık herkese verilmez; seçili olan oyuncu o eşyanın kendi ilk desenine geçer (sahip olanın seçimi kalır). Sandık desenleri ve eldivenler değişmedi
const ORTAK = new Set(['karbon', 'orman', 'damask', 'pembe']), ortakYeni = g => OZEL[g] ? g + '.1' : ''; for (const d of ORTAK) KASA[d] ||= [DESEN[d][0], {}];
for (const d in DESEN) KASA[d] ||= DESEN[d]; // her desenin sandığı vardır; adı geçmeyenlerde kural desenle aynıdır
const BICAK = { komando: ['k', {}], karambit: ['r', {}], avci: ['a', { sn: 1 }], kelebek: ['b', { sn: 2 }], pala: ['p', { sn: 3 }] };
const ELDIVEN = Object.fromEntries(Object.entries({ karbon: {}, pembe: {}, bayrak: { sn: 1 }, kaplan: { sn: 1 }, safak: { sn: 1 }, okyanus: { sn: 2 }, cini: { sn: 2 }, gece: { sn: 2 }, neon: { sn: 3 }, yakut: { sn: 3 }, kuzey: { sn: 3 }, fatih: { sn: 4 }, buz: { sn: 4 }, ejder: { sn: 4 }, anka: { sn: 4 } }).map(([d, s]) => [d, [DESEN[d][0], s]]));
// Araçlar ve giysiler (telefondaki garaj.js ve kiyafet.js): yalnız sandıktan çıkanlar yazılır, adı geçmeyen herkese açıktır
const ARAC = { Hatchback: { sn: 3 }, SporAraba: { sn: 4 } }, PARCA = ['ust', 'pantolon', 'ayakkabi', 'eldiven'];
const GIYSI = { ...Object.fromEntries(Object.entries({ gece: 1, sehir: 1, kar: 2, deniz: 2, bordo: 2 }).flatMap(([r, sn]) => [['set.' + r, { sn: 3 }], ...PARCA.map(k => [k + '.' + r, { sn }])])), 'kask.gece': { sn: 1 }, 'kask.kar': { sn: 2 }, 'maske.gaz': { sn: 1 }, 'gozluk.altin': { sn: 2 }, 'canta.kucuk_siyah': { sn: 1 }, 'canta.buyuk_col': { sn: 1 }, 'canta.buyuk_siyah': { sn: 2 }, 'parasut.kum': { sn: 1 }, 'parasut.lacivert': { sn: 1 }, 'parasut.bayrak': { sn: 2 }, 'parasut.turuncu': { sn: 2 }, 'aksesuar.mermi': { sn: 1 } };
// Çerçeve Elmas'tan başlar (v51): Bronz, Gümüş, Altın ve Platin çerçevesizdir, As ve As Ustası'nda Taç çerçevesi görünür; eskiden kazanılmış sezon damgalarının kaydı silinmez, yalnız kalkanlar gösterilmez
const CER_AD = ['', '', '', '', 'elmas', 'tac', 'tac', 'tac', 'ashakim', 'fatih'], CERCEVE = { elmas: ['e', { g: 4 }], tac: ['t', { g: 5 }], ashakim: ['h', { g: 8 }], fatih: ['f', { g: 9 }] }, cerEski = c => c.replace(/^as(usta)?(?=\.|$)/, 'tac'), cvGor = L => [...new Set((Array.isArray(L) ? L : []).map(c => cerEski(String(c))))].filter(c => Object.hasOwn(CERCEVE, c.split('.')[0])); // profil çerçevesi: g = gereken rütbe grubu; 'tac.3' = 3. sezonun damgalı çerçevesi (yalnız p.cv listesindekiler)
// Seçim: '' = otomatik (güncel rütbenin çerçevesi), 'yok' = çerçevesiz
// Hesabın sahip olduğu sandık eşyaları (sans.js'te çıkan, yonet.js'te yöneticinin gönderdiği): p.hk yalnız sunucuda yazılır, telefondan gelen değer yok sayılır (hesap.js › profBirlestir)
const hak = (p, h, ad) => Array.isArray(p?.hk) && p.hk.includes(h + '.' + ad), HARFI = new Map([[DESEN, 'd'], [KASA, 'k'], [BICAK, 'b'], [ELDIVEN, 'e']]);
const cerGecer = (c, p) => { if (typeof c !== 'string') return false; if (c === '' || c === 'yok') return true; const [ad, s, x] = c.split('.'); return Object.hasOwn(CERCEVE, ad) && x === undefined && (s === undefined ? enGrup(p) >= CERCEVE[ad][1].g || hak(p, 'c', ad) : Array.isArray(p?.cv) && p.cv.includes(c)); };
const cerGor = p => p ? p.cr === 'yok' ? '' : p.cr && cerGecer(p.cr, p) ? p.cr : CER_AD[grup(rutbe(p))] : ''; // başkalarının gördüğü çerçeve
const kodAd = T => Object.fromEntries(Object.entries(T).map(([a, [k]]) => [k, a])), DK = kodAd(DESEN), KK = kodAd(KASA), BK = kodAd(BICAK), EK = kodAd(ELDIVEN);
const acik = (kural, oz) => !kural.sn || !!oz;
const gecer = (T, ad, p, oz) => typeof ad === 'string' && Object.hasOwn(T, ad) && (acik(T[ad][1], oz) || hak(p, HARFI.get(T), ad));
// giysi: takımı olan parçalarına da sahiptir. eqTemiz: maçta ve takımda dolaşan "üst,pantolon,…" metni (sıra kiyafet.js'teki gibi); sahip olunmayan parça standarda döner
const KOSTUM = new Set(['firavun', 'kuzgun', 'mumya_mavi', 'mumya_sari', 'mumya_beyaz', 'kopekbaligi']); // destansı kıyafetler (telefondaki kostum50.js ile aynı liste): herkese açık, listede olmayan ad geçmez
const CANTA = new Set(['', 'kucuk_col', 'kucuk_siyah', 'buyuk_col', 'buyuk_siyah', 'firavun1', 'firavun2', 'firavun3']); // çantalar (telefondaki kiyafet.js ile aynı liste): Firavun çantaları herkese açık, listede olmayan ad standart çantaya döner
const giysiGecer = (kat, id, p, oz) => { if (kat === 'kostum') return id === '' || KOSTUM.has(id); if (kat === 'canta' && !CANTA.has(id)) return false; const k = kat + '.' + id; return !Object.hasOwn(GIYSI, k) || !!oz || hak(p, 'y', k) || (PARCA.includes(kat) && hak(p, 'y', 'set.' + id)); };
const EQ = [['ust', 'std'], ['pantolon', 'std'], ['ayakkabi', 'std'], ['eldiven', 'std'], ['kask', 'std'], ['maske', ''], ['gozluk', ''], ['canta', 'kucuk_col'], ['parasut', 'haki'], ['aksesuar', 'ilkyardim'], ['kostum', '']];
const eqTemiz = (s, p, oz) => typeof s !== 'string' ? '' : s.split(',').slice(0, EQ.length).map((v, i) => EQ[i] && !giysiGecer(EQ[i][0], v, p, oz) ? EQ[i][1] : v).join(',');
// hesaba eşya yazar: takım çıkınca parçaları da açılır, dört parçası tamamlanan takım da sahip sayılır. Yeni yazılan anahtarları döndürür.
function hakEkle(p, L) { const hk = p.hk = Array.isArray(p.hk) ? p.hk : [], var_ = new Set(hk), yeni = [], ek = k => { if (!var_.has(k)) { var_.add(k); hk.push(k); yeni.push(k); } }; for (const k of L) { ek(k); if (k.startsWith('y.set.')) for (const b of PARCA) ek(`y.${b}.${k.slice(6)}`); }
  for (const k of [...yeni]) { const [h, b, r] = k.split('.'); if (h === 'y' && PARCA.includes(b) && PARCA.every(x => var_.has(`y.${x}.${r}`))) ek('y.set.' + r); } return yeni; }
// profildeki seçimler: kilitli ya da bilinmeyen değer silinir
function temizle(p, oz) { const s = {}; if (p.sd && typeof p.sd === 'object') { for (const g of [...GUN, 'Bicak', 'Bomba', 'Sis']) if (ozelNo(g, p.sd[g]) || (g !== 'Bomba' && g !== 'Sis' && (ORTAK.has(p.sd[g]) || gecer(DESEN, p.sd[g], p, oz)))) s[g] = p.sd[g]; for (const [e, y] of KALKAN) { if (s[e] && !s[y]) s[y] = s[e]; delete s[e]; } for (const g in s) if (ORTAK.has(s[g]) && !gecer(DESEN, s[g], p, oz)) { const y = ortakYeni(g); if (y) s[g] = y; else delete s[g]; } } p.sd = s; if (typeof p.cr === 'string') p.cr = cerEski(p.cr); if (!cerGecer(p.cr, p)) p.cr = ''; if (!gecer(KASA, p.sk, p, oz)) p.sk = ''; if (!gecer(BICAK, p.bm, p, oz)) p.bm = ''; if (!gecer(ELDIVEN, p.ed, p, oz)) p.ed = ''; if (p.eq && typeof p.eq === 'object') for (const [k, std] of EQ) if (typeof p.eq[k] === 'string' && !giysiGecer(k, p.eq[k], p, oz)) p.eq[k] = std; return p; }
// maçta ve takımda dolaşan kısa kod: 8 silah + sandık + çerçeve + bıçak modeli + bıçak deseni + eldiven + sonradan gelen 8 silah + el bombası + sis bombası + 2 boş ('-' = standart). Eski sürümler 13 ya da 16 harf yollar
function kodTemiz(ds, p, oz) { ds = typeof ds === 'string' ? ds : ''; let o = ''; const n = ds.length > 16 ? DS_BOY : ds.length > 13 ? 16 : 13; for (let i = 0; i < n; i++) { if (i === 9) { o += CERCEVE[cerGor(p).split('.')[0]]?.[0] || '-'; continue; } /* çerçeveyi istemci söylemez */ const c = ds[i] || '-'; if (c >= '1' && c <= '9') { o += YER[i] && +c <= (OZEL[YER[i]] || 0) ? c : '-'; continue; } if (i > 20) { o += '-'; continue; } const [T, K] = i < 8 || i === 11 || i > 12 ? [DESEN, DK] : i === 8 ? [KASA, KK] : i === 10 ? [BICAK, BK] : [ELDIVEN, EK]; o += !Object.hasOwn(K, c) ? '-' : gecer(T, K[c], p, oz) ? c : T === DESEN && ORTAK.has(K[c]) && ortakYeni(YER[i]) ? '1' : '-'; } return o; }
// giriş anında: hesapta seçili kalmış ortak desenleri çevirir; değişen olduysa true
function ortakGoc(p, oz) { let n = 0; if (p?.sd && typeof p.sd === 'object') for (const g of Object.keys(p.sd)) if (ORTAK.has(p.sd[g]) && !gecer(DESEN, p.sd[g], p, oz)) { const h = KALKAN.find(k => k[0] === g)?.[1] || g, y = ortakYeni(h); if (h !== g || !y) delete p.sd[g]; if (y && (h === g || !p.sd[h])) p.sd[h] = y; n++; } return n > 0; }
// kısa koddaki bir yerin deseni: '' ya da efekt kimliği (telefondaki efekt50veri.js ile aynı adlar)
const kodId = (ds, i) => { const c = ds?.[i]; if (!c || c === '-') return ''; if (c >= '1' && c <= '9') return YER[i] && +c <= (OZEL[YER[i]] || 0) ? YER[i] + '.' + c : ''; return i === 8 ? KK[c] || '' : i === 12 ? EK[c] || '' : DK[c] || ''; };
// bir öldürmenin efekti: hangi aletle öldürüldüyse onunki. arac: ezen aracın görünümü. Alan, düşme ve kırmızı bölgenin efekti yoktur
const efektKimlik = (ds, silah, tur, arac) => tur === 'arac' ? (arac ? 'a.' + arac : '') : tur === 'mermi' ? kodId(ds, dsYer(silah)) : tur === 'bicak' ? kodId(ds, 11) : tur === 'yumruk' ? kodId(ds, 12) : tur === 'patlama' || tur === 'bomba' ? kodId(ds, BOMBA_YER) : '';
// ölüm kutusunun tasarımı: öldüren aletin kutusu; yoksa ölenin elindeki silahın deseni, ölenin ve öldürenin sandık deseni; '' = desensiz sandık
const kutuKimlik = (ef, ds, silah, kimDs) => ef || kodId(ds, dsYer(silah)) || kodId(ds, 8) || kodId(kimDs, 8);
module.exports = { dsYer, efektKimlik, kutuKimlik, kodId, OZEL, YER, GRUP, ESIK, HAKIM, FATIH, ESKI_FATIH, KILIT, CER_AD, kademe, grup, rutbe, enGrup, goc, cerGecer, cerGor, cvGor, basari, puan, DESEN, KASA, CERCEVE, BICAK, ELDIVEN, ARAC, GIYSI, GUN, hak, hakEkle, temizle, kodTemiz, eqTemiz, ORTAK, ortakYeni, ortakGoc };
