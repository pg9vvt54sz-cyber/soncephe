// İçerik paketlerini doğrular ve VPS/CDN'e konmaya hazır klasörü üretir. YÜKLEME YAPMAZ, hiçbir sunucuya bağlanmaz.
//   node icerik_paketle.mjs <kaynak> <çıkış> [--adres https://…]     kaynak: Derleme/Icerik/Android klasörü ya da .apk / .aab / .ipa (bütün içerik içindeyse)
//   node icerik_paketle.mjs --denetle <çıkış/Android>                 hazır klasörü baştan doğrular
// Kurallar telefondaki PaketListesi.cs ile aynıdır.
import fs from 'node:fs'; import path from 'node:path'; import zlib from 'node:zlib'; import { createHash } from 'node:crypto'; import { fileURLToPath } from 'node:url';

const LISTE = 'paket_listesi.json', ozet = b => createHash('sha256').update(b).digest('hex'), uz = a => { const i = a.lastIndexOf('.'); return i > 0 ? a.slice(i) : ''; };
const dur = m => { throw Error(m); }, sirala = (a, b) => (a < b ? -1 : a > b ? 1 : 0);

export function kimlik(L) { return ozet(Buffer.from([...L.dosyalar].sort((a, b) => sirala(a.dosya, b.dosya)).map(d => `${d.dosya} ${d.boyut} ${d.sha256}\n`).join('') + L.katalog + '\n')).slice(0, 16); }
export function listeDenetle(L) {
  if (L?.bicim !== 1 || !Array.isArray(L.dosyalar) || !L.dosyalar.length) dur('liste biçimi geçersiz');
  const g = new Set(); for (const d of L.dosyalar) { if (!/^[A-Za-z0-9_+@-][A-Za-z0-9_.+@-]*\.(bundle|bin|json)$/.test(d.dosya) || d.dosya.includes('..') || g.has(d.dosya)) dur('dosya adı: ' + d.dosya); g.add(d.dosya); if (!/^[0-9a-f]{64}$/.test(d.sha256) || !Number.isSafeInteger(d.boyut) || d.boyut < 0) dur('dosya bilgisi: ' + d.dosya); }
  if (!/^[A-Za-z0-9]+$/.test(L.platform || '')) dur('platform: ' + L.platform); if (!g.has(L.katalog)) dur('katalog listede yok'); if (kimlik(L) !== L.surum) dur('sürüm kimliği tutmuyor'); return L;
}

/** Zip'ten (apk, aab, ipa) okuyucu: ad → bayt. Zip64 gerekmez (mağaza sınırları altında). */
export function zipAc(yol) {
  const fd = fs.openSync(yol, 'r'), boy = fs.fstatSync(fd).size, oku = (p, n) => { const b = Buffer.alloc(n); fs.readSync(fd, b, 0, n, p); return b; }, son = oku(Math.max(0, boy - 65557), Math.min(boy, 65557));
  let e = son.length - 22; while (e >= 0 && son.readUInt32LE(e) !== 0x06054b50) e--; if (e < 0) dur('zip değil: ' + yol);
  const n = son.readUInt16LE(e + 10), mb = son.readUInt32LE(e + 12), mp = son.readUInt32LE(e + 16); if (mp === 0xffffffff || n === 0xffff) dur('zip64 desteklenmiyor'); const m = oku(mp, mb), D = new Map();
  for (let p = 0, i = 0; i < n; i++) { const a = m.readUInt16LE(p + 28), x = m.readUInt16LE(p + 30), c = m.readUInt16LE(p + 32); D.set(m.toString('utf8', p + 46, p + 46 + a), { y: m.readUInt16LE(p + 10), s: m.readUInt32LE(p + 20), yer: m.readUInt32LE(p + 42) }); p += 46 + a + x + c; }
  return { adlar: [...D.keys()], al(ad) { const d = D.get(ad); if (!d) return null; const h = oku(d.yer, 30), v = oku(d.yer + 30 + h.readUInt16LE(26) + h.readUInt16LE(28), d.s); return d.y === 0 ? v : d.y === 8 ? zlib.inflateRawSync(v) : dur('sıkıştırma ' + d.y); }, kapat: () => fs.closeSync(fd) };
}

function kaynakAc(k) {
  if (fs.statSync(k).isDirectory()) return { L: JSON.parse(fs.readFileSync(path.join(k, LISTE), 'utf8')), al: d => { for (const f of [path.join(k, 'dosya', d.sha256 + uz(d.dosya)), path.join(k, d.yol || d.dosya)]) if (fs.existsSync(f)) return fs.readFileSync(f); return null; }, kapat() {} };
  const z = zipAc(k), l = z.adlar.find(a => a.endsWith('/aa/' + LISTE)); if (!l) dur('uygulama paketinde içerik listesi yok: ' + k); const on = l.slice(0, -LISTE.length);
  return { L: JSON.parse(z.al(l).toString('utf8')), al: d => (d.yol ? z.al(on + d.yol) : null), kapat: z.kapat };
}

export function denetle(k) {
  const L = listeDenetle(JSON.parse(fs.readFileSync(path.join(k, LISTE), 'utf8'))); let b = 0, kotu = [];
  for (const d of L.dosyalar) { const f = path.join(k, 'dosya', d.sha256 + uz(d.dosya)); if (!fs.existsSync(f)) { kotu.push('yok: ' + d.dosya); continue; } const v = fs.readFileSync(f); if (v.length !== d.boyut || ozet(v) !== d.sha256) kotu.push('bozuk: ' + d.dosya); b += v.length; }
  return { L, bayt: b, kotu };
}

export function paketle(kaynak, cikis, { adres = '' } = {}) {
  const K = kaynakAc(kaynak), L = listeDenetle(K.L); if (adres) { if (!/^https:\/\/[^@?#]+$/.test(adres)) dur('adres yalnız https:// olabilir'); L.adres = adres.replace(/\/*$/, '/'); } if (!L.adres) dur('listede yayım adresi yok: derlemede SC_ICERIK_ADRES verin ya da --adres yazın');
  const h = path.join(cikis, L.platform), dk = path.join(h, 'dosya'); fs.mkdirSync(dk, { recursive: true }); let yeni = 0, yb = 0; const kalan = new Set();
  for (const d of L.dosyalar) {
    const ad = d.sha256 + uz(d.dosya), f = path.join(dk, ad); kalan.add(ad); if (fs.existsSync(f) && fs.statSync(f).size === d.boyut && ozet(fs.readFileSync(f)) === d.sha256) continue;
    const v = K.al(d); if (!v) dur(`${d.dosya} kaynakta yok (sonradan inen birim: ${d.grup}). Bütün içeriği içeren derleme için SC_ICERIK_HEPSI=1 kullanın`); if (v.length !== d.boyut || ozet(v) !== d.sha256) dur('özet tutmuyor: ' + d.dosya);
    fs.writeFileSync(f + '.yeni', v); fs.renameSync(f + '.yeni', f); yeni++; yb += v.length;
  }
  K.kapat();
  // eski sürümün dosyaları silinmez: indirmesi sürmekte olan telefonlar onları ister. Listesi bilinmeyenler yalnız bildirilir.
  const eski = fs.readdirSync(dk).filter(f => !kalan.has(f)); const { dosyalar, ...ust } = L;
  const metin = JSON.stringify({ ...ust, dosyalar: dosyalar.map(({ yerel, yol, ...d }) => d) }); fs.writeFileSync(path.join(h, LISTE + '.yeni'), metin); fs.renameSync(path.join(h, LISTE + '.yeni'), path.join(h, LISTE));
  fs.writeFileSync(path.join(cikis, 'OKU.txt'), `Bu klasörün içeriği ${L.adres} adresine konur. Önce dosya/ klasörleri, EN SON ${LISTE} kopyalanır.
Örnek (elle, sunucuya erişimi olan kişi çalıştırır):
  rsync -a --exclude ${LISTE} ./ SUNUCU:KLASOR/ && rsync -a ./ SUNUCU:KLASOR/
nginx: location bloğunda "gzip off;", dosya/ için "expires 1y;", ${LISTE} için "add_header Cache-Control no-cache;". Aralıklı indirme (Range) nginx'te kendiliğinden açıktır.
`);
  const s = denetle(h); if (s.kotu.length) dur(s.kotu.slice(0, 5).join(', ')); return { klasor: h, L, yeni, yeniBayt: yb, eski: eski.length, bayt: s.bayt };
}

if (process.argv[1] === fileURLToPath(import.meta.url)) try {
  const a = process.argv.slice(2), i = a.indexOf('--adres'), adres = i >= 0 ? a.splice(i, 2)[1] : '';
  if (a[0] === '--denetle') { const s = denetle(a[1]); s.kotu.forEach(x => console.log(x)); console.log(`${s.L.surum}: ${s.L.dosyalar.length} dosya, ${(s.bayt / 1e6).toFixed(1)} MB, ${s.kotu.length} hatalı`); process.exitCode = s.kotu.length ? 1 : 0; }
  else if (a.length === 2) { const s = paketle(a[0], a[1], { adres }); console.log(`${s.klasor}: sürüm ${s.L.surum} (${s.L.ad}), ${s.L.dosyalar.length} dosya, ${(s.bayt / 1e6).toFixed(1)} MB; ${s.yeni} yeni dosya (${(s.yeniBayt / 1e6).toFixed(1)} MB), ${s.eski} eski sürümden. Hiçbir yere yüklenmedi.`); }
  else { console.log('kullanım: node icerik_paketle.mjs <klasör|apk|ipa> <çıkış> [--adres https://…] | --denetle <klasör>'); process.exitCode = 2; }
} catch (e) { console.error('HATA: ' + e.message); process.exitCode = 1; }
