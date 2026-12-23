// SON CEPHE – rütbe (rank) görünümü: adlar, puan eşikleri, rozet/çerçeve katmanları ve maç sonu puan kartı. Sayfalar ve kutlama rutbe.js'te, 3B rozet rozet3b.js'te.
// Puanı, rütbeyi ve açık çerçeveleri yalnız sunucu belirler (sunucu/rank.js, sunucu/kademe.js); buradaki tablolar gösterim içindir ve orayla aynıdır (deneme: v29/t/rank_birim.cjs).
// Rütbe numarası k: 0-29 Bronz…Taç (I…V), 30-34 As, 35-39 As Ustası, 40-89 As Hâkimi (yıldız), 100 Fatih. Resimler img/rutbe/ içinde 5 dosyadır: rozet.webp ve rozetb.webp (küçük/büyük rozetler, 5x2), cerk.webp (küçük durağan çerçeveler, 5x2), cer.webp (çerçeve + son sırada sol kanatlar, 5x3), rozet3b.bin (3B modeller).
export const GRUP = [['Bronz', 80], ['Gümüş', 100], ['Altın', 120], ['Platin', 150], ['Elmas', 180], ['Taç', 200], ['As', 120], ['As Ustası', 140], ['As Hâkimi', 150], ['Fatih', 0]], ROMA = ['I', 'II', 'III', 'IV', 'V'];
export const ESIK = []; let t0 = 0; for (const [, g] of GRUP.slice(0, 8)) for (let i = 0; i < 5; i++) { ESIK.push(t0); t0 += g; } ESIK.push(t0); export const HAKIM = t0, FATIH = 100;
export const AD = ['bronz', 'gumus', 'altin', 'platin', 'elmas', 'tac', 'as', 'asusta', 'ashakim', 'fatih'], RENK = ['#d08a55', '#d3dbe6', '#ffc84a', '#5fa8ff', '#58d6ff', '#ffb53a', '#ff7a3d', '#b46bff', '#ff4050', '#ffd76a'];
export const kademeNo = kp => { if (kp >= HAKIM) return 40 + Math.min(49, Math.floor((kp - HAKIM) / 150)); let i = 39; while (i > 0 && !(kp >= ESIK[i])) i--; return i; }, grupNo = k => k >= FATIH ? 9 : k >= 40 ? 8 : Math.max(0, Math.floor(k / 5) || 0);
export const altNo = k => k >= FATIH ? '' : k >= 40 ? '★' + (k - 39) : k >= 30 ? '★' + (k % 5 + 1) : ROMA[k % 5], kademeAd = k => (k >= FATIH ? 'Fatih' : `${GRUP[grupNo(k)][0]} ${altNo(k)}`);
export const kno = p => Number.isInteger(p?.kn) ? p.kn : kademeNo(p?.kp || 0), knDuz = v => Number.isInteger(v) && (v >= 0 && v < 90 || v === FATIH) ? v : 0;
export const taban = k => k >= FATIH ? HAKIM : k >= 40 ? HAKIM + (k - 40) * 150 : ESIK[k]; // rütbenin başladığı puan
// kademe içindeki ilerleme: [oran 0-1, sonrakine kalan puan]; Fatih'te ve son yıldızda ilerleme yok
export const ilerleme = (kp, k = kademeNo(kp)) => { if (k >= 89) return [1, 0]; const a = taban(k), b = taban(k + 1); return [Math.min(1, Math.max(0, (kp - a) / (b - a))), Math.max(0, b - kp)]; };
// Silah deseni, sandık, bıçak ve eldiven kilitleri eski kd numaralarını kullanır (0 Gümüş, 1 Altın, 2 Platin, 3 Taç, 4 As, 5 Fatih); KILIT: rütbe grubu → açtığı en yüksek kd
export const GRAD = ['Gümüş', 'Altın', 'Platin', 'Taç', 'As', 'Fatih'], KILIT = [0, 0, 1, 2, 2, 3, 4, 4, 4, 5];
export const enGrup = p => Math.max(grupNo(p?.enk | 0), grupNo(kademeNo(Math.max(p?.kp || 0, p?.kpEn || 0)))), kilitAcik = (kd, p) => KILIT[enGrup(p)] >= kd;

// ---------------------------------------------------------------- rozet
// büyük resimlerden bir hücre. <cer-p>: sayfaların <i>/<b>/<img> kuralları etkilemesin diye ayrı ad
const hucre = (cls, i, sira = 2) => `<cer-p class="${cls}" style="--x:${i % 5 * 25}%;--y:${Math.floor(i / 5) * 100 / (sira - 1)}%"></cer-p>`;
export const rozetI = (g, b) => hucre(b ? 'rI rB' : 'rI', g);
export function rozet(k, boy = 48, cls = '') { k = knDuz(k); const g = grupNo(k), n = altNo(k); return `<span class="kdR g${g} ${cls}" style="--b:${boy}px" role="img" aria-label="${kademeAd(k)}">${rozetI(g, boy > 44)}${boy >= 34 && n ? `<b>${n}</b>` : ''}</span>`; }

// ---------------------------------------------------------------- profil çerçeveleri
// Seçim (prof.cr): '' = otomatik (güncel rütbe), 'yok' = çerçevesiz, 'altin' = o rütbenin çerçevesi, 'altin.2' = 2. sezonun damgalı çerçevesi
export const CERCEVE = Object.fromEntries(AD.map((a, g) => [a, { ad: GRUP[g][0] + ' çerçevesi', g }]));
export const cerCoz = c => { if (typeof c !== 'string' || !/^[a-z]{2,8}(\.\d{1,4})?$/.test(c)) return null; const [a, s] = c.split('.'); return Object.hasOwn(CERCEVE, a) ? { a, g: CERCEVE[a].g, s: s ? +s : 0 } : null; };
export const cerAcik = (c, p) => { if (!c || c === 'yok') return true; const z = cerCoz(c); return !!z && (z.s ? !!p?.cv?.includes(c) : enGrup(p) >= z.g || !!p?.hk?.includes('c.' + c)); };
export const cerGor = p => !p || p.cr === 'yok' ? '' : p.cr && cerAcik(p.cr, p) ? p.cr : AD[grupNo(kno(p))];
export const cerAdi = c => { const z = cerCoz(c); return z ? GRUP[z.g][0] + (z.s ? ` · ${z.s}. Sezon` : '') : c === 'yok' ? 'Çerçevesiz' : 'Otomatik'; };
// tam: katmanlı ve hareketli (kanat, taş parıltısı, dolaşan ışık, yıldız); değilse tek küçük durağan resim
const KANAT = ['elmas', 'as', 'asusta', 'ashakim', 'fatih'];
export function cerceve(c, tam) { const z = cerCoz(c); if (!z) return ''; const { a, g } = z, s = z.s ? `<em class="cerS">S${z.s}</em>` : ''; if (!tam) return `<span class="cerK g${g}" aria-hidden="true">${hucre('cS', g)}${s}</span>`;
  const kn = KANAT.indexOf(a), K = kn < 0 ? '' : hucre('cKs', 10 + kn, 3); return `<span class="cerK tam g${g}" aria-hidden="true">${g > 6 ? '<cer-p class="cIs"></cer-p>' : ''}${K && K + `<span class="cKg">${K}</span>`}${hucre('cAn', g, 3)}${g > 1 ? '<cer-p class="cDo"></cer-p>' : ''}${g > 2 ? '<cer-p class="cTa"></cer-p>' : ''}${g > 5 ? '<cer-p class="cY1"></cer-p><cer-p class="cY2"></cer-p><cer-p class="cY3"></cer-p>' : ''}${s}</span>`; }
// çerçeveli yuvarlak avatar: kap .avK
export const avatar = (src, c, ek = '', tam = false) => `<span class="avK ${cerCoz(c) ? 'avC' : 'avB'}"><img class="avF" src="${src}" alt="">${cerceve(c, tam)}${ek}</span>`;

// fotoğrafı bilinmeyen oyuncu: baş harfli yuvarlak. harf: kaçışlı (esc) metin
const HRENK = ['#3f6f9e', '#8a5a2c', '#4d7a48', '#8b3f3a', '#5b5394', '#2f7f7a', '#96702a', '#6a6f78'];
export const harfAvatar = (gid, harf, c, tam = false) => `<span class="avK ${cerCoz(c) ? 'avC' : 'avB'}"><cer-p class="avF avH" style="--h:${HRENK[[...String(gid)].reduce((t, x) => t * 31 + x.charCodeAt(0) >>> 0, 7) % 8]}">${harf}</cer-p>${cerceve(c, tam)}</span>`;

// ---------------------------------------------------------------- maç sonu puan kartı
export const MODN = { tekli: 'Tekli', ikili: 'İkili', manga: 'Manga' }, KIS = { tekrar: 'aynı oyuncuya tekrarlı eleme sayılmadı', az: 'az oyunculu maç', bot: 'gerçek rakip azdı', kisa: 'çok kısa maç', seri: 'arka arkaya kısa maç', gunluk: 'günlük kazanç sınırı', terk: 'maçtan erken ayrıldın' };
export function sonKart(S, foto, cer) { if (!Number.isFinite(S.kpd)) return ''; const k0 = S.kn0 ?? kademeNo(S.kp0), k = S.kn1 ?? kademeNo(S.kp1), [o, kalan] = ilerleme(S.kp1, k), [o0] = ilerleme(S.kp0, k0), art = S.kpd >= 0, kis = (S.kis || []).map(x => KIS[x]).filter(Boolean);
  return `<div class="skK g${grupNo(k)}" data-art="${k > k0 ? 1 : k < k0 ? -1 : 0}">${avatar(foto, cer)}<div class="skR">${rozet(k, 64)}</div><div class="skY"><p><b class="${art ? 'arti' : 'eksi'}">${art ? '+' : '−'}${Math.abs(S.kpd)}</b> ${MODN[S.rm] ? MODN[S.rm].toLocaleLowerCase('tr') + ' puanı' : 'puan'} <span>${kademeAd(k)}</span></p><div class="skC"><i style="--b:${(k === k0 ? o0 : art ? 0 : 1) * 100}%;--s:${o * 100}%"></i></div><small>${S.kp1.toLocaleString('tr')} puan${kalan ? ` · ${kademeAd(k + 1)} için ${kalan} puan` : ''}${k < k0 ? ' · rütbe düştü' : ''}${kis.length ? ` · ${kis.join(', ')}` : ''}</small></div></div>`; }
