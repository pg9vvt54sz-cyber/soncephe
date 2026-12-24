// ambar.json.gz içindeki masa listesini ambarplan.js'ten yeniler; harita ve çarpışma aynı kalır. node ambar_masa.mjs <site> <ambar.json.gz>
import { readFileSync, writeFileSync, copyFileSync, mkdtempSync } from 'fs'; import { gzipSync, gunzipSync } from 'zlib'; import { tmpdir } from 'os'; import { join } from 'path';
const d = mkdtempSync(join(tmpdir(), 'am')); copyFileSync(join(process.argv[2], 'ambarplan.js'), join(d, 'p.mjs')); const P = await import(join(d, 'p.mjs'));
const o = JSON.parse(gunzipSync(readFileSync(process.argv[3]))), y = v => Math.round(v * 1000) / 1000, K = o.kutu.length; o.masa = P.MASA.map(m => m.map(v => typeof v === 'number' ? y(v) : v)); console.log('AWM', JSON.stringify(o.awm), JSON.stringify(P.AWM), 'kutu', K, 'plan', P.kutular().length + 4);
writeFileSync(process.argv[3], gzipSync(JSON.stringify(o), { level: 9 })); console.log(o.masa.length, o.masa.map(m => m[0]).slice(0, 26).join(' '));
