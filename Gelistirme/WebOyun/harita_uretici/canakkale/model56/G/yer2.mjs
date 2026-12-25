import { createRequire } from 'module'; const r = createRequire(import.meta.url), V='/home/user/SonCephe_VPS/sunucu/';
const { haritaAl, hazirla } = r(V + 'harita.js'); if (hazirla) await hazirla(); await new Promise(r => setTimeout(r, 1500)); const H = haritaAl('canakkale');
const A=10, N=261, X0=-1300, h=new Float32Array(N*N); for (let j=0;j<N;j++) for(let i=0;i<N;i++) h[j*N+i]=H.yer(X0+i*A,X0+j*A); const al=(x,z)=>{const i=Math.round((x-X0)/A),j=Math.round((z-X0)/A);return h[j*N+i]??0}, su=(x,z)=>H.suda(x,z);
const kara=[]; for(let x=-1000;x<=1000;x+=25)for(let z=-1000;z<=1000;z+=25) if(!su(x,z)) kara.push([x,al(x,z),z]);
const kiyi=kara.filter(([x,y,z])=>[[25,0],[-25,0],[0,25],[0,-25]].some(([a,b])=>su(x+a,z+b)));
const cand=[]; for(let x=-1120;x<=1120;x+=45)for(let z=-1120;z<=1120;z+=45){ if(!su(x,z))continue; const d=Math.min(...kiyi.map(k=>Math.hypot(k[0]-x,k[2]-z))); if(d<340||d>400)continue; const g=new Set(); kara.forEach((k,i)=>{const u=Math.hypot(k[0]-x,k[2]-z); if(u>950)return; const y0=k[1]+1.7; for(let t=30;t<u-60;t+=20){const q=t/u; if(al(k[0]+(x-k[0])*q,k[2]+(z-k[2])*q)>y0+(14-y0)*q)return;} g.add(i);}); cand.push({x,z,d,g}); }
console.log(cand.length,kara.length); let top=new Set(), S=[]; for(let q=0;q<4;q++){ let en=null; for(const c of cand){ if(S.some(s=>Math.hypot(s.x-c.x,s.z-c.z)<850))continue; let n=0; for(const i of c.g) if(!top.has(i))n++; if(!en||n>en[0])en=[n,c]; } if(!en)break; S.push(en[1]); en[1].g.forEach(i=>top.add(i)); console.log(q,en[1].x,en[1].z,'kıyı',en[1].d|0,'gören',en[1].g.size,'yeni',en[0],'toplam',top.size); }
for(const [x,z] of [[-950,-200],[960,180],[30,-960],[-640,900],[-960,190]]){const c=cand.reduce((a,b)=>Math.hypot(b.x-x,b.z-z)<Math.hypot(a.x-x,a.z-z)?b:a);console.log('aday',c.x,c.z,c.d|0,c.g.size)}
process.exit(0)
