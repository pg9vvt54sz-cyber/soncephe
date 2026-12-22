// SON CEPHE – kalıcı klasör bağdaştırıcısı (Windows uygulaması ve denemeler): gerçek dosya sistemi, tarayıcı önbelleği değil.
import fs from 'node:fs/promises'; import { createReadStream } from 'node:fs'; import path from 'node:path'; import crypto from 'node:crypto';
export const ozetle = async u8 => crypto.createHash('sha256').update(u8).digest('hex');
export const dosyaOzet = f => new Promise((r, j) => { const h = crypto.createHash('sha256'); createReadStream(f).on('error', j).on('data', d => h.update(d)).on('end', () => r(h.digest('hex'))); });
// kok: yazılabilir kalıcı klasör; paket: uygulamanın içindeki oyun dosyaları
export function nodeDepo(kok, paket) {
  const y = ad => path.join(kok, ...ad.split('/')), boy = async f => { try { const s = await fs.stat(f); return s.isFile() ? s.size : -1; } catch { return -1; } }, klasor = f => fs.mkdir(path.dirname(f), { recursive: true });
  const D = { kok, paket, yol: y,
    oku: ad => fs.readFile(y(ad), 'utf8'), boy: ad => boy(y(ad)), ozet: ad => dosyaOzet(y(ad)), sil: ad => fs.rm(y(ad), { force: true }),
    // önce geçici dosyaya yazılır ve diske işlenir, sonra tek adımda yerine konur: elektrik kesilse de eski ya da yeni, ikisinden biri tamdır
    async yaz(ad, metin) { const f = y(ad), g = f + '.yeni'; await klasor(f); const h = await fs.open(g, 'w'); try { await h.writeFile(metin); await h.sync(); } finally { await h.close(); } await tasi(g, f); },
    async ekle(ad, u8, bastan) { const f = y(ad); await klasor(f); const h = await fs.open(f, bastan ? 'w' : 'a'); try { await h.writeFile(u8); await h.sync(); } finally { await h.close(); } },
    async tasi(a, b) { await klasor(y(b)); await tasi(y(a), y(b)); },
    async liste(k) { try { return await fs.readdir(y(k)); } catch { return []; } },
    paketOku: async () => JSON.parse(await fs.readFile(path.join(paket, 'paket.json'), 'utf8')),
    async paketVar(yol, b, sha) { const f = path.join(paket, ...yol.split('/')); return await boy(f) === b && (!sha || await dosyaOzet(f) === sha); } };
  return D;
}
// Windows'ta virüs tarayıcı dosyayı bir an tutabilir: kısa aralıklarla yeniden denenir
async function tasi(a, b) { for (let i = 0; ; i++) try { return await fs.rename(a, b); } catch (e) { if (i > 7 || !['EPERM', 'EACCES', 'EBUSY'].includes(e.code)) throw e; await new Promise(r => setTimeout(r, 40 * 2 ** i)); } }
