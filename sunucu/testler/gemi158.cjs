'use strict'; process.env.ATES_SN='1';
const W='../'; const { Maclar, hazir } = require(W+'mac.js'), G15=require(W+'gemi1915.js'); const uyu = ms => new Promise(r => setTimeout(r, ms));
const S = new Maclar({ gunluk() {}, sonucYaz: a => a.prof }); let hata=0; const D=(a,v,e)=>{ if(!v) hata++; console.log(v?'GEÇTİ':'KALDI',a,e===undefined?'':JSON.stringify(e)); };
const baglan = g => { const c={ gid: g, hesap: { gid: g, prof: {} }, L: [], bin: 0, kisi: { n: g, ch: 'x', eq: {}, w: null, ds: '', kd: 0, lv: 1 }, ws: { readyState: 1, bufferedAmount: 0, send(v) { if (typeof v === 'string') c.L.push(((q)=>{ if(q.t!=='m') console.log('BOZUK ZARF',JSON.stringify(q).slice(0,120)); return q; })(JSON.parse(v))); else c.bin++; } } }; return c; };
(async()=>{ await hazir; const a=baglan('a'),b=baglan('b'),c=baglan('c'); S.gir([a,b],'ikili',false,'canakkale'); S.gir([c],'ikili',false,'canakkale'); clearInterval(S.zar); const M=a.mac,u=a.birim,v=b.birim,d=c.birim; D('aynı maç',M===c.mac&&u.tk===v.tk&&d.tk!==u.tk);
 let T=Date.now(); const ilerle=(sn,f)=>{ for(let i=0;i<sn/.08;i++){ T+=80; f?.(); M.adim(T); } }; const gercekNow=Date.now; Date.now=()=>T;
 for(let i=0;i<300&&!M.gemi;i++) ilerle(1); ilerle(2); for(const q of M.birim) if(q.bot) q.al=0; M.bitisBak=()=>{}; M.bolgeAdim=()=>{}; M.takimSon=()=>{}; if (M.siperB) M.siperB.adim=()=>{}; if (M.hucum) M.hucum.adim=()=>{}; for(const q of [u,v,d]) q.kor=0;
 const git=(q,x,y,z)=>{ q.x=x;q.y=y;q.z=z;q.hak=40;q.durum=3;q.hp=100;q.al=1;q.dn=0;q.kor=0; }; const ms=(q,m)=>(T+=400)&&M.mesaj(q,{k:'gm',...m},T);
 const GM=M.gemi; D('6 gemi kuruldu',GM?.L.length===6); D('30 havan',M.havan.L.length===30,M.havan.L.length); D('24 top',M.obus.L.length===24); D('roketatar ve sandık',M.roket.L.length===10&&M.roket.B.length===20);
 for(const g of GM.L) D('yuva '+g.i+' serbest, önü açık',GM.takil(g,g.x,g.z,g.yaw)===0&&GM.onu(g,1)>40,[GM.takil(g,g.x,g.z,g.yaw),GM.onu(g,1),GM.onu(g,-1)]);
 const g=GM.L[0];
 // ---- binme
 git(u,769,1.7,-20); git(v,500,3,0); git(d,769,1.7,-18); ms(v,{is:'bin',i:0}); D('uzaktan binilmez',!v.gm,b.L.filter(m=>m.k==='gmR')); ms(u,{is:'bin',i:0}); D('iskeleden dümene binildi',u.gm?.k===0&&g.kol[0]===u,[u.x,u.y,u.z]); ms(d,{is:'bin',i:0}); D('düşman binemez',!d.gm);
 git(v,773,-1.3,10); ms(v,{is:'bin',i:0,s:1}); D('yüzerek ön kuleye binildi',v.gm?.k===1);
 D('ikisi de koltuk iletisini aldı',b.L.some(m=>m.k==='gmK')&&c.L.some(m=>m.k==='gmK'));
 // konum paketi gemiciyi yerinden oynatmaz
 const pk=(x,y,z)=>{ const p=Buffer.alloc(22); p[0]=1;p[1]=3; const X=Math.round(x*20),Z=Math.round(z*20); p.writeUInt16LE(X&65535,3); p.writeInt16LE(Math.round(y*20),5); p.writeUInt16LE(Z&65535,7); p[20]=X>>16&15|(Z>>16&15)<<4; p[17]=255; return p; }; M.durumAl(u,pk(0,30,0),T); D('sahte konum yok sayılır',Math.hypot(u.x-g.x,u.z-g.z)<35);
 // ---- yürüyüş
 ms(u,{is:'sur',g:1,d:0}); let hz=[]; ilerle(30,()=>hz.push(g.v)); D('atalet: 1 sn sonra yavaş',hz[12]<.8&&hz[12]>.2,hz[12].toFixed(2)); D('30 sn sonra yol aldı',Math.abs(g.z+11)>60,[g.x.toFixed(1),g.z.toFixed(1),g.v.toFixed(2)]); 
 Object.assign(g,{x:1000,z:0,yaw:0}); ms(u,{is:'sur',g:1,d:-1}); { const w0=g.yaw; ilerle(5); const w1=g.yaw; ilerle(5); const r=(g.yaw-w1)/5; D('dönüş sınırı (en çok .11 rad/sn)',Math.abs(r)<.11&&Math.abs(r)>.03,[r.toFixed(3),g.v.toFixed(2)]); }
 // süs gemisine ve kıyıya: uzun süre tam yol, takılma hiç oluşmamalı
 let enT=0; const gz=()=>{ enT=Math.max(enT,GM.takil(g,g.x,g.z,g.yaw)); }; for(const yon of [0,.4,-.6,1,-1,.2]) { ms(u,{is:'sur',g:1,d:yon}); ilerle(40,gz); } D('hiç karaya/süs gemisine girmedi',enT<=0,[enT,g.x.toFixed(0),g.z.toFixed(0),g.v.toFixed(2)]);
 // kıyıya dik: batı kıyısı (x ~ 560, z -600)
 const koy=(x,z,w)=>{ Object.assign(g,{x,z,yaw:w,v:0,w:0}); }; koy(760,-560,-Math.PI/2); D('açık suya kondu',GM.takil(g,g.x,g.z,g.yaw)===0); ms(u,{is:'sur',g:1,d:0}); let env=0,vs=[]; ilerle(70,()=>{ vs.push(g.v); env=Math.max(env,g.v); }); const on=GM.yerel(g,0,33); let kiyi=on[0]; while(GM.H0.yer(kiyi,on[1])<0) kiyi-=1;
 D('kıyıya dayandı ve durdu',Math.abs(g.v)<.2,[g.x.toFixed(1),g.v.toFixed(2),'en çok hız '+env.toFixed(1)]); D('pruva kıyıya yakın (m)',on[0]-kiyi<75&&on[0]-kiyi>8,+(on[0]-kiyi).toFixed(1)); D('su altında karaya girmedi',GM.takil(g,g.x,g.z,g.yaw)===0); D('ani durmadı (en büyük yavaşlama m/sn²)',vs.every((q,i)=>!i||Math.abs(q-vs[i-1])/.08<2.5)); D('kaptana sığ su uyarısı',a.L.some(m=>m.k==='gmS'&&m.s===1));
 ms(u,{is:'sur',g:-1,d:0}); const x0=g.x; ilerle(20); D('geri çekildi',g.x>x0+15,(g.x-x0).toFixed(1));
 // iki istemci aynı konum
 const son=q=>q.L.filter(m=>m.k==='gmS'&&m.i===0).at(-1); D('iki oyuncu aynı konumu aldı',JSON.stringify(son(a).p)===JSON.stringify(son(c)?.p),son(a).p);
 // ---- top: gemi 1000,0; hedef kıyıda
 koy(860,0,-Math.PI/2); ms(u,{is:'sur',g:0,d:0}); ilerle(2); git(d,400,M.H.yer(400,-60),-60); const nis=(a,e)=>{ for(let i=0;i<60;i++){ T+=80; M.adim(T); ms(v,{is:'nis',y:a,u:e}); } };
 const K=g.K[0]; const ac0=K.a; ms(v,{is:'nis',y:1,u:.1}); D('kule bir anda dönmez',Math.abs(K.a-ac0)<.25,K.a); nis(9,.1); D('sınır dışı açı alınmaz',Math.abs(K.a)<=G15.AY.yon);
 const hedef={x:d.x,z:d.z}, [kx,kz]=GM.yerel(g,0,18.5), dx=hedef.x-kx,dz=hedef.z-kz,uz=Math.hypot(dx,dz)-9, w=Math.atan2(Math.sin(Math.atan2(dx,dz)-g.yaw),Math.cos(Math.atan2(dx,dz)-g.yaw)); const dy=d.y-6; let e=.02; for(let q=.0;q<.31;q+=.001){ const t=uz/(150*Math.cos(q)); if(150*Math.sin(q)*t-6*t*t>=dy){ e=q; break; } } nis(w,e); D('kule hedefe döndü',Math.abs(K.a-w)<.01&&Math.abs(K.e-e)<.01,[K.a,w,K.e,e]);
 const n0=K.n; d.hp=100; let vur=0; for(let i=0;i<6&&d.hp>=100&&d.al&&!d.dn;i++){ ms(v,{is:'at',y:w,u:e}); if(!i){ D('ikiz atış: 2 mermi eksildi',K.n===n0-2,K.n); ms(v,{is:'at',y:w,u:e}); D('dolmadan atılmaz',K.n===n0-2); } ilerle(9); vur++; } D('top kişiyi yaraladı ('+vur+'. atış)',d.hp<100||!d.al||d.dn||d.kor>0,[d.hp,d.al,d.dn]); const P=c.L.filter(m=>m.k==='gmP'); D('patlama iletisi',P.length>0,P.at(-1)); { const A=c.L.find(m=>m.k==='gmA'); const ut=P.find(p=>p.id===A?.A[0][0]); D('atış iletisi iki mermi taşır',A?.A.length===2,A); }
 // ateşkeste ve dosta zarar yok
 git(d,hedef.x,d.y,hedef.z); d.kor=M.t+1000; ilerle(8); ms(v,{is:'at',y:w,u:e}); ilerle(8); D('ateşkeste zarar yok',d.hp===100,d.hp); d.kor=0;
 // suya atış
 git(d,400,M.H.yer(400,-60),-60); d.kor=M.t+1000; /* ölüp ikinci canla uzağa doğan izleyici patlamayı duymaz: kıyıya geri konur */ nis(0,-.06); ms(v,{is:'at',y:0,u:-.06}); ilerle(4); d.kor=0; const sp=c.L.filter(m=>m.k==='gmP').at(-1); D('suya düşen mermi su yüzünde patlar',sp&&sp.y<=.3&&M.H.yer(sp.x,sp.z)<-.2,sp);
 // kuledeki korunur, kaptan yaralanır
 v.hp=100; u.hp=100; M.hasar(v,50,d,'mermi'); M.hasar(u,20,d,'mermi'); D('kuledeki zırhlı, kaptan açıkta',v.hp===100&&u.hp<100,[v.hp,u.hp]);
 // gövde mermiyi keser
 { const [ax,az]=GM.yerel(g,30,0),[bx,bz]=GM.yerel(g,-30,0); D('gövdeden mermi geçmez',!M.H.gorur(ax,2,az,bx,2,bz)&&M.H.gorur(ax,20,az,bx,20,bz)); }
 // koltuk değiştirme
 ms(v,{is:'kol',s:3}); T+=400; D('yolcu yerine geçti',v.gm?.k===3); ms(v,{is:'kol',s:0}); D('dolu dümene geçilmez',v.gm?.k===3);
 // yürürken derin suda inme
 koy(1000,0,0); ms(u,{is:'sur',g:1,d:0}); ilerle(10); T+=400; ms(v,{is:'in'}); D('derin suda inen yüzüyor',!v.gm&&M.H.suda(v.x,v.z)&&v.y<0&&GM.uzak(g,v.x,v.z)>.5,[v.x.toFixed(1),v.y,v.z.toFixed(1),GM.uzak(g,v.x,v.z).toFixed(1),b.L.filter(m=>m.k==='gmI').at(-1)]); 
 // bayılan gemide kalır
 T+=400; ms(v,{is:'bin',i:0,s:1}); D('yeniden binildi',v.gm?.k===1); M.bayilt(v,d,'mermi'); D('bayılan güvertede yolcu yerinde',v.gm&&v.gm.k>=3,v.gm?.k); M.kaldir(v,u); v.hp=100;
 // ---- gemi hasarı ve batma
 const c0=g.can; for(const q of [d]) { M.obus.patlat({by:q,x:g.x,y:2,z:g.z,id:99}); } D('obüs gemiye işledi',g.can<c0,[c0,g.can]); M.obus.patlat({by:u,x:g.x,y:2,z:g.z,id:98}); const c1=g.can; M.obus.patlat({by:v,x:g.x,y:2,z:g.z,id:97}); D('kendi adamı gemiye zarar veremez',g.can===c1);
 let n=0; while(!g.hal&&n++<20) M.obus.patlat({by:d,x:g.x,y:2,z:g.z,id:100+n}); D('gemi battı',g.hal===1,n+1+' isabet'); D('mürettebat suya düştü, can gitti',!u.gm&&!v.gm&&(u.hp<100||u.dn),[u.hp,v.hp]); D('batma iletisi',c.L.some(m=>m.k==='gmB')); T+=400; git(u,g.x+9,-1.3,g.z); ms(u,{is:'bin',i:0}); D('batan gemiye binilmez',!u.gm);
 git(u,0,40,0); git(v,10,40,0); git(d,300,20,-800); ilerle(50); D('battıktan sonra yok',g.hal===2); ilerle(200,()=>{}); D('yerine geri geldi',g.hal===0&&g.x===g.x0&&g.can===G15.AY.can&&c.L.some(m=>m.k==='gmG'));
 // sahipsiz gemi yuvasına döner
 koy(1000,0,0); g.bosT=M.t; git(u,0,40,0); ilerle(245); D('sahipsiz gemi yuvasına döndü',g.x===g.x0&&g.z===g.z0);
 // iki gemi çarpışmaz
 { const h=GM.L[1]; koy(1000,0,Math.PI/2); Object.assign(h,{x:1120,z:5,yaw:0,v:0,w:0}); g.can=G15.AY.can; git(u,1000,-1.3,-9); T+=400; ms(u,{is:'bin',i:0}); ms(u,{is:'sur',g:1,d:0}); let q=0; ilerle(40,()=>{ q=Math.max(q,GM.takil(g,g.x,g.z,g.yaw)); }); D('gemi gemiye girmedi',q<=0&&g.x<1120-6,[q,g.x.toFixed(1),g.v.toFixed(2),g.can]); ms(u,{is:'in'}); }
 // ---- roketatar ve bomba sandığı
 { const R=M.roket,m=R.L[0],rs=(q,o)=>M.mesaj(q,{k:'rkt',...o},T); git(u,m.x,m.y,m.z+1.2); git(v,m.x,m.y,m.z+1); git(d,300,40,-800); rs(u,{is:'bin',i:0}); D('roketatar alındı',u.rkt===m); rs(v,{is:'bin',i:0}); D('ikinci kişi alamaz',!v.rkt); for(let i=0;i<30;i++){ T+=80; M.adim(T); rs(u,{is:'nis',y:.3,u:.2}); } ilerle(5); rs(u,{is:'at',y:.3,u:.2}); D('roket atıldı',m.n===29&&m.dol===0,[m.n,m.a,m.e]); rs(u,{is:'at',y:.3,u:.2}); D('doldurmadan atılmaz',m.n===29); rs(u,{is:'dol'}); ilerle(.5); D('dolum sürüyor',m.dol===2); ilerle(6); D('doldu',m.dol===1); ilerle(12); D('roket patladı',a.L.some(q=>q.k==='rktP'),a.L.filter(q=>q.k==='rktP').at(-1)); rs(u,{is:'in'}); D('bırakıldı',!m.b);
  const B=R.B[1]; git(u,B.x,B.y,B.z); u.esya.nade=0; T+=500; rs(u,{is:'bomba',i:1}); D('sandıktan 3 bomba',u.esya.nade===3&&B.n===9); T+=500; rs(u,{is:'bomba',i:1}); D('hemen ikinci kez verilmez',u.esya.nade===3,a.L.filter(q=>q.k==='rktB').at(-1)); ilerle(13); rs(u,{is:'bomba',i:1}); D('en çok 6',u.esya.nade===6); git(v,0,40,0); rs(v,{is:'bomba',i:1}); D('uzaktan alınmaz',!(v.esya.nade>2),v.esya.nade);
  const h0=M.havan.L.map(m=>M.H.isin(m.x,m.y+1.3,m.z,0,1,0,60)>=59); D('havanların üstü açık',h0.every(Boolean),h0.filter(q=>!q).length); }
 console.log(hata?'HATA '+hata:'sorun yok'); process.exit(0);})().catch(e=>{console.log(e);process.exit(1)});
