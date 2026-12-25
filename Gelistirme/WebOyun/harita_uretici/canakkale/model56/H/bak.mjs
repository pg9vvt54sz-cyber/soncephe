import {araziAc} from '/home/user/SonCephe_VPS/sunucu/buyuk/arazi.mjs'; import fs from 'fs'; const Y='/home/user/SonCephe_VPS/sunucu/buyuk/';
const J=JSON.parse(fs.readFileSync(Y+'canakkale.json')),A=araziAc(J,fs.readFileSync(Y+'canakkale.bin'));
for(let z=-140;z<=140;z+=20)console.log(String(z).padStart(5),Array.from({length:19},(_,i)=>A.al(-180+i*24,z).toFixed(0).padStart(4)).join(''));
for(const y of J.YOL){const p=y.L.filter(p=>Math.hypot(p[0],p[1])<220).map(p=>p.slice(0,3).map(v=>Math.round(v)).join(','));if(p.length)console.log(p.join(' '))}
console.log(Object.keys(J).join(' '));console.log(J.TEPEL,J.YER);
for(const x of [300,500,700,850])console.log(x,[-900,-700,-500,-300,-100].map(z=>A.al(x,z).toFixed(0)));
