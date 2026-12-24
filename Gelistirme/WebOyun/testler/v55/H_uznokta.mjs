import fs from 'fs'; const S='/tmp/claude-0/s/063057783081/scratchpad/', J=JSON.parse(fs.readFileSync(S+'web/site/harita/canakkale.json')); const L=[]; const T=J.ESYA.filter(e=>/^TunelTorba/.test(J.ESAD[e[0]]));
// torba duvarı: çevresinde en çok torba olan yer (siperden uzak olması gerekmez)
let en=null,ek=0; for (const e of T){ const k=T.filter(q=>Math.hypot(q[1]-e[1],q[2]-e[2])<9).length; if(k>ek&&Math.abs(e[1])<700&&Math.abs(e[2])<700){ek=k;en=e;} }
let h=null; ek=0; for (const e of J.HALKA){ const k=J.HALKA.filter(q=>Math.hypot(q[0]-e[0],q[1]-e[1])<14).length+J.DEMIR.filter(q=>Math.hypot(q[0]-e[0],q[1]-e[1])<14).length; if(k>ek){ek=k;h=e;} }
fs.writeFileSync(process.argv[2], JSON.stringify([['torba',en[1],en[2]],['halka',h[0],h[1]]])); console.log(en,h,ek);
