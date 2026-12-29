// SON CEPHE – aktarım: üretilen dosyaları yazar. İçeriği değişmeyen dosyaya dokunulmaz (Unity yeniden içe aktarmasın), kullanılmayan eski çıktı raporlanır.
import fs from 'node:fs';
import path from 'node:path';
import zlib from 'node:zlib';
import crypto from 'node:crypto';
import { UNITY, WEB, BU } from './tarayici.mjs';
export const HEDEF = path.resolve(process.env.SC_HEDEF || path.join(UNITY, 'Assets/SonCephe/Art/Web'));
const KAYIT = path.join(BU, 'kayit', path.basename(process.argv[1] || 'is', '.mjs') + '.json'); // her iş kolunun kendi kaydı
export const kayit = fs.existsSync(KAYIT) ? JSON.parse(fs.readFileSync(KAYIT)) : { is: {} };
export const kayitYaz = () => (fs.mkdirSync(path.dirname(KAYIT), { recursive: true }), fs.writeFileSync(KAYIT, JSON.stringify(kayit, null, 1) + '\n'));
export const sha = b => crypto.createHash('sha1').update(b).digest('hex').slice(0, 16);
export const sayac = { yeni: 0, degisen: 0, ayni: 0, liste: [] };
export function yaz(ad, b) { const f = path.join(HEDEF, ad); fs.mkdirSync(path.dirname(f), { recursive: true }); sayac.liste.push(ad); if (fs.existsSync(f)) { if (fs.readFileSync(f).equals(Buffer.from(b))) { sayac.ayni++; return false; } sayac.degisen++; } else sayac.yeni++; fs.writeFileSync(f, b); return true; }
// iş kaydı: kaynak dosyaların ve aktarıcının özeti aynıysa iş yeniden yapılmaz
const ozetler = new Map(), oz = f => { if (!ozetler.has(f)) ozetler.set(f, fs.existsSync(f) ? sha(fs.readFileSync(f)) : 'yok'); return ozetler.get(f); };
export const kaynakOzet = (web, kod = []) => sha([...web.map(f => oz(path.join(WEB, f))), ...['sayfa/dok.js', ...kod].map(f => oz(path.join(BU, f)))].join());
export const guncelMi = (is, o) => { const k = kayit.is[is]; return !!k && k.o === o && k.c.every(f => fs.existsSync(path.join(HEDEF, f))) && !process.argv.includes('--hepsi'); };
export const isBitti = (is, o, c) => { kayit.is[is] = { o, c: [...new Set(c)].sort() }; kayitYaz(); };
// 8 bit RGBA/RGB PNG (alfa çarpılmadan; tarayıcı tuvali alfası düşük pikselin rengini bozar)
const CRC = Uint32Array.from({ length: 256 }, (_, n) => { for (let k = 0; k < 8; k++) n = n & 1 ? 0xEDB88320 ^ n >>> 1 : n >>> 1; return n >>> 0; });
const crc = b => { let c = 0xFFFFFFFF; for (const x of b) c = CRC[(c ^ x) & 255] ^ c >>> 8; return (c ^ 0xFFFFFFFF) >>> 0; };
const par = (t, d) => { const b = Buffer.alloc(12 + d.length); b.writeUInt32BE(d.length, 0); b.write(t, 4, 'latin1'); d.copy(b, 8); b.writeUInt32BE(crc(b.subarray(4, 8 + d.length)), 8 + d.length); return b; };
export function png(w, h, u) { const s = w * 4, H = Buffer.alloc(13); H.writeUInt32BE(w, 0); H.writeUInt32BE(h, 4); H[8] = 8; H[9] = 6; const o = Buffer.alloc((s + 1) * h), t = Buffer.alloc(s); let enk;
  for (let y = 0; y < h; y++) { let iy = 1e18; for (const f of [0, 1, 2, 4]) { let top = 0; for (let x = 0; x < s; x++) { const i = y * s + x, a = x >= 4 ? u[i - 4] : 0, b = y ? u[i - s] : 0, c = x >= 4 && y ? u[i - s - 4] : 0; let p = 0; if (f === 1) p = a; else if (f === 2) p = b; else if (f === 4) { const q = a + b - c, pa = Math.abs(q - a), pb = Math.abs(q - b), pc = Math.abs(q - c); p = pa <= pb && pa <= pc ? a : pb <= pc ? b : c; } const v = u[i] - p & 255; t[x] = v; top += v < 128 ? v : 256 - v; } if (top < iy) { iy = top; o[y * (s + 1)] = f; t.copy(o, y * (s + 1) + 1); } } }
  return Buffer.concat([Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]), par('IHDR', H), par('IDAT', zlib.deflateSync(o, { level: 9 })), par('IEND', Buffer.alloc(0))]); }
// sayfaya yazma uçlarını bağlar. dokuKlasor: Dokular; dönen: { dosyalar } bu çağrıdan sonra yazılanlar
export async function bagla(p, dokuKlasor = 'Dokular') { const P = new Map(), dosyalar = [];
  await p.exposeFunction('scDosya', (ad, d, ilk, son) => { if (ilk) P.set(ad, []); P.get(ad).push(Buffer.from(d, 'base64')); if (son) { yaz(ad, Buffer.concat(P.get(ad))); dosyalar.push(ad); P.delete(ad); } });
  await p.exposeFunction('scDokuYaz', (ad, w, h, tur, alfa, jpg, ham) => { const f = `${dokuKlasor}/${ad}.${jpg ? 'jpg' : 'png'}`; dosyalar.push(f); if (fs.existsSync(path.join(HEDEF, f))) { sayac.ayni++; sayac.liste.push(f); return; } yaz(f, jpg ? Buffer.from(jpg, 'base64') : png(w, h, Buffer.from(ham, 'base64'))); });
  return dosyalar; }
