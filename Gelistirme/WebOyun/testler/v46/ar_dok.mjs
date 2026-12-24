// arena planını sunucu çarpışma dosyasına döker: node ar_dok.mjs <site klasörü> <plan.js> <çıktı.json.gz>
import { writeFileSync, copyFileSync, mkdtempSync } from 'fs'; import { gzipSync } from 'zlib'; import { tmpdir } from 'os'; import { join } from 'path';
const d = mkdtempSync(join(tmpdir(), 'ar')); copyFileSync(join(process.argv[2], process.argv[3]), join(d, 'p.mjs')); const P = await import(join(d, 'p.mjs'));
const M = [], mi = m => { let i = M.indexOf(m); if (i < 0) i = M.push(m) - 1; return i; }, y = v => Math.round(v * 1000) / 1000, W = P.WORLD, HZ = P.HALFZ, HX = P.HALF;
const sinir = [[0, -HZ - 2, W + 8, 4], [0, HZ + 2, W + 8, 4], [-HX - 2, 0, 4, HZ * 2], [HX + 2, 0, 4, HZ * 2]].map(([x, z, w, e]) => [x - w / 2, x + w / 2, z - e / 2, z + e / 2, null, 30, 'beton']);
const kutu = [...sinir, ...P.kutular()].map(k => [y(k[0]), y(k[1]), y(k[2]), y(k[3]), k[4] == null ? null : y(k[4]), y(k[5]), mi(k[6]), 0]);
const o = { X: HX, Z: HZ, kutu, kat: P.KAT.map(k => k.map(v => typeof v === 'number' ? y(v) : v)), mat: M, ganimet: P.NOKTA.map(([x, z]) => [x, 0, z]), yolX: [], yolZ: [], arac: [], inis: [[P.DOGUS[0][0][0], 0, -1.57]], dis: 0, gunduz: 1, bolge: 0, dogus: P.DOGUS, ince: 1, masa: P.MASA?.map(m => m.map(v => typeof v === 'number' ? y(v) : v)), awm: P.AWM };
const b = gzipSync(JSON.stringify(o), { level: 9 }); writeFileSync(process.argv[4], b); console.log('kutu', kutu.length, 'kat', o.kat.length, 'nokta', o.ganimet.length, b.length, 'bayt');
