// SON CEPHE – rütbe (rank) görünümü: adlar, puan eşikleri, rozet/çerçeve katmanları ve maç sonu puan kartı. Sayfalar ve kutlama rutbe.js'te, 3B rozet rozet3b.js'te.
// Puanı, rütbeyi ve açık çerçeveleri yalnız sunucu belirler (sunucu/rank.js, sunucu/kademe.js); buradaki tablolar gösterim içindir ve orayla aynıdır (deneme: v29/t/rank_birim.cjs).
// Rütbe numarası k: 0-29 Tunç Çapa…Gece Avcısı (I…V), 30-34 Kızıl Anka, 35-39 Fırtına Tacı, 40-89 Boğazın Hâkimi (yıldız), 100 Geçilmez. Kodlar ve puanlar eskisiyle aynıdır, yalnız görünen adlar yenidir (152). Resimler img/y/ içindedir: rozet, rozetb, rozet4 (küçük/orta/büyük rozetler, 5x2), cer4 ve cer4k (on kare çerçeve, 5x2; büyük/küçük boy), sezon (çerçeve plakasındaki rakamlar), unvan_* (başın üstündeki ünvan kartları).
export const GRUP = [['Tunç Çapa', 80], ['Gümüş Pençe', 100], ['Altın Kanat', 120], ['Kutup Yıldızı', 150], ['Zümrüt Hisar', 180], ['Gece Avcısı', 200], ['Kızıl Anka', 120], ['Fırtına Tacı', 140], ['Boğazın Hâkimi', 150], ['Geçilmez', 0]], ROMA = ['I', 'II', 'III', 'IV', 'V'];
export const ESIK = []; let t0 = 0; for (const [, g] of GRUP.slice(0, 8)) for (let i = 0; i < 5; i++) { ESIK.push(t0); t0 += g; } ESIK.push(t0); export const HAKIM = t0, FATIH = 100;
export const AD = ['bronz', 'gumus', 'altin', 'platin', 'elmas', 'tac', 'as', 'asusta', 'ashakim', 'fatih'], RENK = ['#d98a4e', '#d3dbe6', '#ffc84a', '#6fd8ff', '#3fd878', '#b877ff', '#ff5a3c', '#4f9dff', '#ffb02e', '#ff4a4a'];
export const kademeNo = kp => { if (kp >= HAKIM) return 40 + Math.min(49, Math.floor((kp - HAKIM) / 150)); let i = 39; while (i > 0 && !(kp >= ESIK[i])) i--; return i; }, grupNo = k => k >= FATIH ? 9 : k >= 40 ? 8 : Math.max(0, Math.floor(k / 5) || 0);
export const altNo = k => k >= FATIH ? '' : k >= 40 ? '★' + (k - 39) : k >= 30 ? '★' + (k % 5 + 1) : ROMA[k % 5], kademeAd = k => (k >= FATIH ? GRUP[9][0] : `${GRUP[grupNo(k)][0]} ${altNo(k)}`);
export const kno = p => Number.isInteger(p?.kn) ? p.kn : kademeNo(p?.kp || 0), knDuz = v => Number.isInteger(v) && (v >= 0 && v < 90 || v === FATIH) ? v : 0;
export const taban = k => k >= FATIH ? HAKIM : k >= 40 ? HAKIM + (k - 40) * 150 : ESIK[k]; // rütbenin başladığı puan
// kademe içindeki ilerleme: [oran 0-1, sonrakine kalan puan]; Fatih'te ve son yıldızda ilerleme yok
export const ilerleme = (kp, k = kademeNo(kp)) => { if (k >= 89) return [1, 0]; const a = taban(k), b = taban(k + 1); return [Math.min(1, Math.max(0, (kp - a) / (b - a))), Math.max(0, b - kp)]; };
export const enGrup = p => Math.max(grupNo(p?.enk | 0), grupNo(kademeNo(Math.max(p?.kp || 0, p?.kpEn || 0))));

// ---------------------------------------------------------------- rozet
// büyük resimlerden bir hücre. <cer-p>: sayfaların <i>/<b>/<img> kuralları etkilemesin diye ayrı ad
const hucre = (cls, i) => `<cer-p class="${cls}" style="--x:${i % 5 * 25}%;--y:${Math.floor(i / 5) * 100}%"></cer-p>`;
export const KURDELE = ['#7c4a26', '#59636f', '#8a6410', '#17748f', '#157040', '#6a35a3', '#9d2f1b', '#285a9e', '#94600c', '#8d1a24'];
export const rozetI = (g, b) => hucre(b > 1 ? 'rI rD' : b ? 'rI rB' : 'rI', g);
export function rozet(k, boy = 48, cls = '') { k = knDuz(k); const g = grupNo(k), n = altNo(k); return `<span class="kdR g${g} ${cls}" style="--b:${boy}px" role="img" aria-label="${kademeAd(k)}">${rozetI(g, boy > 110 ? 2 : boy > 44)}${boy >= 34 && n ? `<b>${n}</b>` : ''}</span>`; }

// ---------------------------------------------------------------- profil çerçeveleri
// Seçim (prof.cr): '' = otomatik (güncel rütbe; eski 'yok' da otomatik sayılır), 'tac' = o rütbenin çerçevesi, 'tac.2' = 2. sezonun damgalı çerçevesi
// (152) Her rütbenin kendi çerçevesi vardır. CERAD: rütbe grubu → çerçeve adı
export const CERAD = [...AD], CERCEVE = Object.fromEntries(AD.map((a, g) => [a, { ad: GRUP[g][0] + ' çerçevesi', g }]));
// RP sezon çerçeveleri: rütbeyle değil yalnız RP ödülüyle açılır (hak c.<ad>). kr: img/rp/cer.webp'deki yeri (2x2)
for (const [a, ad, kr] of [['kelebek', 'Kristal Kelebek', 0], ['ractac', 'Rose Gold Taç', 1], ['sezon1', 'RP 1. Sezon', 2]]) CERCEVE[a] = { ad, g: 99, rp: 1, kr };
export const KARE = Object.fromEntries(AD.map((a, i) => [a, i])); // kare çerçeveler: y/cer4.webp'deki yeri (5x2)
let SEZON = 0; try { SEZON = +localStorage.getItem('sc_sezon') || 0; } catch { /* */ } // Fatih çerçevesinin plakasında yazan güncel sezon (sunucu bildirir)
export const sezonKur = n => { if (!Number.isInteger(n) || n < 1 || n > 9999 || n === SEZON) return false; SEZON = n; try { localStorage.setItem('sc_sezon', n); } catch { /* */ } return true; }, sezonNo = () => SEZON;
export const cerCoz = c => { if (typeof c === 'string') { const o = /^oto(\d)$/.exec(c); if (o) return { a: AD[+o[1]], g: +o[1], s: 0 }; if (c === 'tac.0') return { a: 'as', g: 6, s: 0 }; if (c === 'tac.00') return { a: 'asusta', g: 7, s: 0 }; } /* sunucu eski sürüm de tanısın diye bunları böyle yollar (sunucu/kademe.js CER_YOL) */ if (typeof c !== 'string' || !/^[a-z]{2,8}\d?(\.\d{1,4})?$/.test(c)) return null; const [a, s] = c.split('.'); return Object.hasOwn(CERCEVE, a) ? { a, g: CERCEVE[a].g, s: s && !CERCEVE[a].rp ? +s : 0, rp: CERCEVE[a].rp } : null; };
export const cerAcik = (c, p) => { if (!c || c === 'yok') return true; const z = cerCoz(c); return !!z && (z.s ? !!(p?.cv?.includes(c)) : enGrup(p) >= z.g || !!p?.hk?.includes('c.' + c)); };
export const cerGor = p => !p ? '' : p.cr && p.cr !== 'yok' && cerAcik(p.cr, p) ? p.cr : CERAD[grupNo(kno(p))];
export const cerAdi = c => { const z = cerCoz(c); return z?.rp ? CERCEVE[z.a].ad : z ? GRUP[z.g][0] + (z.s ? ` · ${z.s}. Sezon` : '') : 'Otomatik'; };
// tam: katmanlı ve hareketli (kanat, taş parıltısı, dolaşan ışık, yıldız); değilse tek küçük durağan resim
// kare çerçeve: parlaklık şeridi görselin kendi biçimiyle maskelenir; Geçilmez'in alt plakasında sezon yazar (damgalıda o sezon, değilse güncel sezon): S1, S2 … (y/sezon.webp: 0-9 ve S, 11 göz)
const REN = [117, 90, 117, 117, 117, 117, 117, 117, 117, 117, 121], sezonP = n => { const L = [10, ...[...String(n)].map(Number)], top = L.reduce((t, i) => t + REN[i] - 6, 6), h = Math.min(6.73, 13.1 * 128 / top); return `<cer-p class="szN" style="height:${h.toFixed(3)}%;margin-top:${(-h / 2).toFixed(3)}%">${L.map((i, k) => `<cer-p style="width:${(h * REN[i] / 128).toFixed(3)}%;background-size:${(140800 / REN[i]).toFixed(2)}% 100%;background-position:${(i * 128 / (1408 - REN[i]) * 100).toFixed(3)}% 0;margin-left:${k ? (-h * 6 / 128).toFixed(3) : 0}%"></cer-p>`).join('')}</cer-p>`; };
const kareCer = (z, tam) => { const i = z.rp ? CERCEVE[z.a].kr : KARE[z.a], n = z.a === 'fatih' ? z.s || SEZON || 1 : 0, h = c => `<cer-p class="${c}" style="--x:${z.rp ? i % 2 * 100 : i % 5 * 25}%;--y:${(z.rp ? i >> 1 : Math.floor(i / 5)) * 100}%"></cer-p>`, p = n ? sezonP(n) : ''; return `<span class="cerK kr ${tam ? 'tam ' : ''}${z.rp ? 'rp' : 'g' + z.g}" aria-hidden="true">${tam ? `<cer-p class="cHa"></cer-p>${h('kA')}${h('kP')}` : h('kS')}${p}</span>`; };
export const cerceve = (c, tam) => { const z = cerCoz(c); return z ? kareCer(z, tam) : ''; };
// çerçeveli yuvarlak avatar: kap .avK
export const avSinif = c => { const z = cerCoz(c); return z ? z.rp ? 'avC kr rpC' : 'avC kr' : 'avB'; };
export const avatar = (src, c, ek = '', tam = false) => `<span class="avK ${avSinif(c)}"><img class="avF" src="${src}" alt="">${cerceve(c, tam)}${ek}</span>`;

// (152) başın üstündeki ünvan kartı: Fırtına Tacı, Boğazın Hâkimi, Geçilmez; öbür rütbelerde yoktur
export const unvanVar = k => grupNo(knDuz(k)) >= 7, unvanKart = k => unvanVar(k) ? `<cer-p class="unvK" role="img" aria-label="${GRUP[grupNo(k)][0]}" style="background-image:url(img/y/unvan_${['firtina', 'bogaz', 'gecilmez'][grupNo(k) - 7]}.webp)"></cer-p>` : '';

// fotoğrafı bilinmeyen oyuncu: baş harfli yuvarlak. harf: kaçışlı (esc) metin
const HRENK = ['#3f6f9e', '#8a5a2c', '#4d7a48', '#8b3f3a', '#5b5394', '#2f7f7a', '#96702a', '#6a6f78'];
export const harfAvatar = (gid, harf, c, tam = false) => `<span class="avK ${avSinif(c)}"><cer-p class="avF avH" style="--h:${HRENK[[...String(gid)].reduce((t, x) => t * 31 + x.charCodeAt(0) >>> 0, 7) % 8]}">${harf}</cer-p>${cerceve(c, tam)}</span>`;

// ---------------------------------------------------------------- maç sonu puan kartı
export const MODN = { tekli: 'Tekli', ikili: 'İkili', manga: '4’lü' }, BAKN = ['3. Şahıs', '1. Şahıs'], modAd = m => MODN[m] || (MODN[m.slice(0, -1)] || 'Genel') + ' · 1. Şahıs', KIS = { tekrar: 'aynı oyuncuya tekrarlı eleme sayılmadı', az: 'az oyunculu maç', bot: 'gerçek rakip azdı', kisa: 'çok kısa maç', seri: 'arka arkaya kısa maç', gunluk: 'günlük kazanç sınırı', terk: 'maçtan erken ayrıldın' };
export function sonKart(S, foto, cer) { if (!Number.isFinite(S.kpd)) return ''; const k0 = S.kn0 ?? kademeNo(S.kp0), k = S.kn1 ?? kademeNo(S.kp1), [o, kalan] = ilerleme(S.kp1, k), [o0] = ilerleme(S.kp0, k0), art = S.kpd >= 0, kis = (S.kis || []).map(x => KIS[x]).filter(Boolean);
  return `<div class="skK g${grupNo(k)}" data-art="${k > k0 ? 1 : k < k0 ? -1 : 0}">${avatar(foto, cer)}<div class="skR">${rozet(k, 64)}</div><div class="skY"><p><b class="${art ? 'arti' : 'eksi'}">${art ? '+' : '−'}${Math.abs(S.kpd)}</b> ${S.rm ? modAd(S.rm).toLocaleLowerCase('tr') + ' puanı' : 'puan'} <span>${kademeAd(k)}</span></p><div class="skC"><i style="--b:${(k === k0 ? o0 : art ? 0 : 1) * 100}%;--s:${o * 100}%"></i></div><small>${S.kp1.toLocaleString('tr')} puan${kalan ? ` · ${kademeAd(k + 1)} için ${kalan} puan` : ''}${k < k0 ? ' · rütbe düştü' : ''}${kis.length ? ` · ${kis.join(', ')}` : ''}</small></div></div>`; }
