import fs from 'fs'; import { arazi, yollar, yolOturt, N } from './arazi52.mjs';
const t0 = Date.now(), A = arazi(); console.log('arazi', Date.now() - t0); let k = 0, en = 0; for (const h of A.H) { if (h > 0) k++; if (h > en) en = h; } console.log('kara', (k / A.H.length * 100).toFixed(1), 'en', en.toFixed(1));
fs.writeFileSync(process.argv[2], Buffer.from(A.H.buffer)); 
