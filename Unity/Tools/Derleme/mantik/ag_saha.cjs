// Node 22+, sunucu/npm ci. Yalnız yerel iki WebSocket, gerçek Mac.mesaj, hesapsız.
'use strict';
const assert = require('node:assert/strict');
const {once} = require('node:events');
const {createRequire} = require('node:module');
const sun = createRequire(require.resolve('../../../../sunucu/mac.js'));
const {WebSocketServer} = sun('ws');
const {Mac,hazir} = sun('./mac');
const {HARITA} = sun('./harita');
const S = {yeniId:()=>1, gunluk(){}, C:{}};
function bomba(){
  const m = new Mac(S,'ikili','canakkale');
  m.faz='savas'; m.t=180; m.ates=60;
  // Hasarın tamamını ölçmek için ölüm eşiğinin üzerinde can.
  const u=m.yeni({durum:3,tk:0});
  const olay=[];
  m.yayin3=o=>olay.push(o);
  const fizik=sun("./harita").haritaAl("ambar");
  m.H=Object.create(fizik);
  // Yatay düz deney zemini. Görüş hattı gerçek Ambar geometrisinden.
  m.H.isin=()=>Infinity;
  m.H.tabanY=()=>0;
  m.H.bombaSiper=null;
  let say=0;
  for(const siper of [false,true]) for(let i=0;i<=32;i++) for(const dt of [.04,.05,.08,.1]){
    const d=i/4;
    Object.assign(u,{hp:200,x:d,y:0,z:0,kor:0});
    const x=siper?-19:-27,z=siper?-15.5:-16; u.x=x+d; u.z=z;
    const engel = !fizik.gorur(x,.65,z,x+d,1,z);
    if(d>=.5)assert.equal(engel,siper);
    olay.length=0;
    m.bomba.push({x,y:1.4,z,vx:0,vy:-12,vz:0,t:3.2,by:u});
    for(let n=0;n<100&&m.bomba.length;n++)m.bombalar(dt);
    assert.deepEqual(olay.map(o=>o.k),['pat']);
    const beklenen=engel?0:120*Math.max(0,1-Math.hypot(d,.35)/8)**1.2;
    assert.ok(Math.abs(200-u.hp-beklenen)<1e-6,JSON.stringify({d,siper,dt,hp:u.hp,beklenen}));
    say++;
  }
  console.log('Kontrollü patlama',say);
}
async function saha(hr,ws,iste){
  let Tip=Mac;
  if(hr==='arena'||hr==='ambar'){
    Tip=sun('./arena')({Mac});
    if(hr==='ambar')Tip=sun('./ambarmac')(Tip);
  }
  const bina = hr==='ada' && process.argv.includes('--ada-bina');
  const m=new Tip(S,Tip===Mac?'ikili':hr,bina?'ambar':hr);
  if(bina){
    // Yalnız bina iletileri. Yükseklik verisi olmayan ortamda tam harita sayılmaz.
    const {evTarif}=await import('../../../../sunucu/buyuk/arazi.mjs');
    m.hr='ada';
    m.H={...m.H,ad:'ada',evTarif:()=>sun('./buyuk/ada.json').EV.map(evTarif)};
    m.cam=sun('./cam89').camKur(m);m.kapi=sun('./kapi50').kapiKur(m);
    m.faz='savas';
  }
  if(hr==='ada')assert(m.cam&&m.kapi);
  if(hr==='arena')assert(m.kapi);
  if(!bina && Tip===Mac){m.ozel={botsuz:true};m.savas()}else m.afaz='oyna';
  m.t=180;
  const [u,v]=ws.map((w,i)=>m.yeni({durum:3,tk:0,no:i,conn:{ws:w}}));
  m.takim=[{uye:[u,v]}];m.gercek=[u,v];
  const gonder=o=>iste(m,u,o);
  function konum({x,y,z}){for(const q of [u,v])Object.assign(q,{x,y,z})}
  if(!bina){
    konum({x:0,y:0,z:0});
    await gonder({k:'nd',x:0,y:1.4,z:0,a:0,b:-1,c:0});
    assert.equal(m.bomba.length,1);
  }
  if(m.kapi){
    const p=m.kapi.s.K.find(k=>k.ilk<=2);
    konum({...p,y:p.yb});
    const d=m.kapi.d[p.i]?0:1;
    v.x+=10;
    await gonder({k:'kapi',i:p.i,d});
    assert.equal(m.kapi.d[p.i],d);
  }
  if(m.cam){
    const p=m.cam.s.C[0];konum({...p,y:p.y0});
    await gonder({k:'cam',L:[p.i]});
    assert(m.cam.kirik.has(p.i));
  }
  if(hr==='canakkale'){
    for(const [k,a] of [['hvn',m.havan],['obs',m.obus]]){
      konum(a.L[0]);await gonder({k,is:'bin',i:0});assert(u[k]===a.L[0]);
      const top=a.L[0], n=top.n;
      top.bt=0; // bekleme süresi dolmuş
      if(k==='obs')top.dol=1;
      await gonder({k,is:'at',y:0,u:k==='obs'?top.e:110});
      assert.equal(top.n,n-1);
      await gonder({k,is:'in'});assert(!u[k]);
    }
    konum(m.arac[0]);await gonder({k:'bin',i:0});assert.equal(u.vh,0);
    await gonder({k:'bin',i:-1});assert.equal(u.vh,-1);
    u.silah='Fuzeatar';u.esya.fuze=1;
    await gonder({k:'fz',a:0,b:1,c:0});assert.equal(m.fuzeler.length,1);
  }
  console.log(hr,bina?'YALNIZ BİNA':'OK');
}
// DOGUS
function dogusDeneyi(){
  const m=new Mac(S,'ikili','canakkale');
  m.faz='savas';m.t=180;m.ates=60;
  const {acikYer}=sun('./yerde145');
  const u=m.yeni({durum:3,tk:0});
  let seed=145, count=0, failed=0, pat=0;
  const pos=()=>((seed=Math.imul(seed,1664525)+1013904223>>>0)/4294967296-.5)*m.H.X*1.9;
  m.yayin3=o=>{if(o.k==='pat')pat++};
  for(let j=0;j<12000&&count<256;j++){
    const p=acikYer(m,pos(),pos(),8);
    if(!p)continue;
    Object.assign(u,p,{hp:200,kor:0});
    u.esya.nade=1;
    const at=()=> {
      m.mesaj(u,{k:'nd',...p,y:p.y+1.4,a:0,b:-1,c:0},100000+count*2000+(u.kor?1000:0));
      assert.equal(m.bomba.length,1);
      for(let i=0;i<50&&m.bomba.length;i++)m.bombalar(.08);
      assert.equal(m.bomba.length,0);
    };
    at();
    if(u.hp===200){
      failed++;
      if(failed<4)console.error('Hasarsız doğuş',p);
    }
    u.kor=200;u.esya.nade=1;u.hp=200;
    at();assert.equal(u.hp,200);
    count++;
  }
  console.log({count,failed,pat});
  assert.equal(count,256);assert.equal(pat,count*2);assert.equal(failed,0);
}
async function main(){
  await hazir;bomba();dogusDeneyi();
  const server=new WebSocketServer({host:'127.0.0.1',port:0});
  await once(server,'listening');
  const ws=[],clients=[],received=[];
  try{
    for(let i=0;i<2;i++){
      const ready=once(server,'connection');
      const client=new WebSocket('ws://127.0.0.1:'+server.address().port);
      clients.push(client);client.onmessage=e=>{if(i)received.push(JSON.parse(e.data))};
      const [, [socket]]=await Promise.all([once(client,'open'),ready]);ws.push(socket);
    }
    async function iste(m,u,o){
      const incoming=once(ws[0],'message',{signal:AbortSignal.timeout(3000)});
      clients[0].send(JSON.stringify({t:'m',...o}));
      const [data]=await incoming;
      m.mesaj(u,JSON.parse(data.toString()),Date.now());
      m.kapi?.bosalt();m.cam?.bosalt();
      const ack=once(clients[1],'message',{signal:AbortSignal.timeout(3000)});
      ws[1].send('{"done":true}');
      await ack;
      for(let i=0;i<100&&!received.at(-1)?.done;i++)await new Promise(r=>setTimeout(r,10));
      assert(received.at(-1)?.done);
      const expected=o.is==='at'?o.k+'A':{nd:'nd',cam:'cm',kapi:'kp',fz:'fzA'}[o.k];
      if(expected)assert(received.some(x=>x.k===expected),expected);
      received.length=0;
    }
    for(const hr of HARITA)try{await saha(hr,ws,iste)}catch(e){console.error(hr,e.stack.slice(0,260));process.exitCode=1;received.length=0}
  }finally{for(const w of ws)w.terminate();server.close()}
}
main().catch(e=>{console.error(e);process.exitCode=1});
