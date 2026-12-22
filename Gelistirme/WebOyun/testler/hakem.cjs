// sunucu hakemi: hileli kaldırma denemeleri
const WS=require('/home/user/SonCephe_VPS/sunucu/node_modules/ws');const cr=require('crypto');const ok=(a,n)=>console.log(a?'TAMAM':'HATA ',n),w=t=>new Promise(r=>setTimeout(r,t));
const mk=(gid)=>new Promise(r=>{const s=new WS('ws://localhost:8101/ws'),o={s,hk:null,peers:[]};s.on('open',()=>s.send(JSON.stringify({t:'hello',tok:cr.randomBytes(24).toString('hex')})));s.on('message',(m,b)=>{if(b)return;m=JSON.parse(m);if(m.t==='welcome'){s.send(JSON.stringify({t:'join',room:'takim-abc'}));r(o)}if(m.t==='peers'&&m.room==='takim-abc'){o.hk=m.hk;o.peers=m.peers}});o.p=g=>s.send(JSON.stringify({t:'pres',room:'takim-abc',data:{u:{gid},mi:5,g:{y:0,al:1,...g}}}))});
(async()=>{const A=await mk('111111111'),B=await mk('222222222');const dur=async(ms,a,b)=>{for(let t=0;t<ms;t+=200){A.p(a);B.p(b);await w(200)}};
await dur(4400,{x:0,z:0,dn:1},{x:50,z:0,rv:'111111111'});ok(!A.hk?.kal?.['111111111'],'50 m uzaktan kaldırma reddedildi');
await dur(2000,{x:0,z:0,dn:1},{x:1,z:0,rv:'111111111'});await dur(400,{x:0,z:0,dn:1},{x:1,z:0});await dur(2000,{x:0,z:0,dn:1},{x:1,z:0,rv:'111111111'});ok(!A.hk?.kal?.['111111111'],'kesintili 2+2 sn sayılmadı');
await dur(400,{x:0,z:0,dn:1},{x:1,z:0});await dur(4000,{x:0,z:0,dn:1},{x:1,z:0,rv:'111111111'});ok(A.hk?.kal?.['111111111']?.k==='222222222','kurallı kaldırma onaylandı');
await dur(4600,{x:0,z:0,dn:0},{x:1,z:0});await dur(600,{x:0,z:0,dn:1},{x:1,z:0});const q=B.peers.find(p=>p.presence.u?.gid==='111111111').presence.g;ok(q.al===0&&q.dn===0,'ikinci yaralanma ölüm sayıldı');process.exit()})();
