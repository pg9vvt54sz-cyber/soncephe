// SON CEPHE – (110) Ali'nin merkezi hareket ve animasyon sistemi: bütün hız, geçiş, gövde, silah, kamera ve joystick değerleri tek yerden (A) okunur.
// yayin: sunucunun gönderdiği onaylı kurallar, herkeste aynıdır. taslak: yalnız yetkili hesapta, yalnız eğitim alanında ve çevrimdışıyken geçerlidir; maçta hiçbir zaman kullanılmaz.
import { FABRIKA, AYAR, SURUM, tasi, gecer } from './sema110.js';
export const A = { ...FABRIKA }; // oyun kodu her karede buradan okur
export const M = { yayin: {}, rev: 0, taslak: null, taslakta: false, no: 1, dinle: new Set() }; // no: değer her değiştiğinde artar (saklanan pozlar yenilenir)
const ANAHTAR = 'sc_mek110'; let YUK = null, JOY = null;
export function bagla(y, j) { YUK = y; JOY = j; yaz(); }
function yaz() { Object.assign(A, FABRIKA, M.yayin, M.taslakta && M.taslak ? M.taslak : null); if (YUK) { YUK.az = A.tirAz; YUK.cok = A.tirCok; YUK.mes = A.tirMes; YUK.pay = A.tirPay; } if (JOY) Object.assign(JOY, { yuru: A.joyYuru, kos: Math.max(A.joyKos, A.joyYuru + .05), don: A.don, enDon: A.enDon, hizlan: A.hizlan, dur: A.dur }); M.no++; for (const f of M.dinle) f(); }
// sunucudan gelen onaylı ayarlar. Bozuk değer atlanır, fabrika değeri kalır
export function yayinla(o) { if (!o || typeof o !== 'object') return; M.rev = o.rev | 0; M.yayin = tasi(o.d, o.v || SURUM).d; try { localStorage.setItem(ANAHTAR, JSON.stringify({ rev: M.rev, v: SURUM, d: M.yayin })); } catch { /* depolama kapalı */ } yaz(); }
export function taslakYaz(d) { M.taslak = d ? tasi(d).d : null; yaz(); }
export function taslakBir(k, v) { const x = gecer(k, v); if (x === undefined) return; (M.taslak ||= { ...M.yayin })[k] = x; yaz(); }
// her karede: test ortamı açıldı ya da kapandıysa değerler değişir
export function ortam(test) { test = !!test; if (test === M.taslakta) return; M.taslakta = test; yaz(); }
try { const o = JSON.parse(localStorage.getItem(ANAHTAR)); if (o) { M.rev = o.rev | 0; M.yayin = tasi(o.d, o.v).d; yaz(); } } catch { /* ilk açılış */ }
if (typeof window !== 'undefined') { window.SC_MEK = m => yayinla(m); if (window.SC_MEK0) yayinla(window.SC_MEK0); }
// ---- hesaplar
const acik = (a, b, k) => a + (b - a) * k;
// yönün hız çarpanı: sekiz yönün arası yumuşak. x sağ, y ileri
export function yonK(x, y) { const a = Math.atan2(x, y), m = Math.abs(a) / (Math.PI / 4), yan = a > 0 ? A.ySag : A.ySol, L = [A.yIleri, A.yCapIleri, yan, A.yCapGeri, A.yGeri], i = Math.min(3, Math.floor(m)); return acik(L[i], L[i + 1], Math.min(1, m - i)); }
export const ziplaV = () => Math.sqrt(2 * A.yercek * A.ziplaY);
// kayıt seçimi: n = 'Ali_Kos_F' gibi. Seçilen sette o yön yoksa önceki kayıt oynar
const EK = { yeni: '2', q: '3' }, GR = { Yuru: 'sYuru', Kos: 'sKos', Depar: 'sDepar', Crouch_Walk: 'sComel' };
export function kayit(clips, grup, y, sil) { const s = A[GR[grup] + (sil ? 'S' : 'B')], n = `Ali_${grup}_${y}`, e = s === 'yeni' && grup === 'Crouch_Walk' && !sil ? '4' : EK[s]; return e && clips[n + e] ? n + e : n; }
export const ziplaKayit = (clips, n, sil) => A['sZipla' + (sil ? 'S' : 'B')] === 'yeni' && clips[n + '2'] ? n + '2' : n;
export const klipHiz = n => A['h.' + n] ?? 1;
export { AYAR, FABRIKA };
