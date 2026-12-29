// kaynak dosyadan, dışa açılmamış sabitleri okur: sabit('sunucu/mac.js', 'SIL'). Değer elle yazılmaz; ad bulunamazsa iş durur.
import fs from 'node:fs';
import path from 'node:path';
import { WEB } from './tarayici.mjs';
export const KOK = path.resolve(WEB, '..');
const oku = f => fs.readFileSync(path.join(KOK, f), 'utf8');
// i'den başlayan ifadenin sonu (dizgi, düzenli ifade, açıklama ve ayraç eşleşmesi)
function son(s, i) { let d = 0; for (; i < s.length; i++) { const c = s[i]; if (c === "'" || c === '"' || c === '`') { for (i++; s[i] !== c; i++) if (s[i] === '\\') i++; continue; } if (c === '/' && s[i + 1] === '/') { i = s.indexOf('\n', i); continue; } if (c === '/' && s[i + 1] === '*') { i = s.indexOf('*/', i) + 1; continue; } if ('([{'.includes(c)) d++; else if (')]}'.includes(c)) { if (!d) return i; d--; } else if (!d && (c === ',' || c === ';' || c === '\n')) return i; } return i; }
export function ifade(dosya, ad) { const s = oku(dosya), m = new RegExp(`(?:const|let|var|,)\\s*(?:/\\*[^*]*\\*/\\s*)?${ad}\\s*=\\s*(?:/\\*[^*]*\\*/\\s*)?`).exec(s); if (!m) throw new Error(`${dosya}: ${ad} bulunamadı`); const a = m.index + m[0].length; return s.slice(a, son(s, a)); }
export const sabit = (dosya, ad, baglam = {}) => new Function(...Object.keys(baglam), 'return (' + ifade(dosya, ad) + ')')(...Object.values(baglam));
// düzenli ifadeyle tek sayı(lar): kalıp değişmişse iş durur
export function sayi(dosya, re) { const m = re.exec(oku(dosya)); if (!m) throw new Error(`${dosya}: ${re} eşleşmedi`); return m.length === 2 ? +m[1] : m.slice(1).map(Number); }
// JSON'a yazılabilir sade kopya: işlev atılır, düzenli ifade kaynağıyla yazılır
export const sade = x => JSON.parse(JSON.stringify(x, (k, v) => typeof v === 'function' ? undefined : v instanceof RegExp ? v.source : v instanceof Set ? [...v] : v));
export const yuvarla = (x, n = 5) => JSON.parse(JSON.stringify(x), (k, v) => typeof v === 'number' ? +v.toFixed(n) : v);
