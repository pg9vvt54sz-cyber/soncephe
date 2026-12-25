import fs from 'fs'; import { createRequire } from 'module'; const r = createRequire(import.meta.url), V='/home/user/SonCephe_VPS/sunucu/';
const { haritaAl, hazirla } = r(V + 'harita.js'); if (hazirla) await hazirla(); await new Promise(r => setTimeout(r, 1500)); const H = haritaAl('canakkale'); console.log(H.X, H.Z, Object.keys(H).join());
let o=''; for (let z=-1300; z<=1300; z+=50) { let s=''; for (let x=-1300;x<=1300;x+=25) { const h=H.yer(x,z), su=H.suda(x,z); s += su? '~' : h<3?'.': h<15?'-': h<40?'o':'#'; } o+=String(z).padStart(6)+' '+s+'\n'; } console.log(o); process.exit(0);
