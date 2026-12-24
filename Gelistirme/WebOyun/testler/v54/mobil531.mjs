// Node 22.7+   node --test Gelistirme/WebOyun/testler/v54/mobil531.mjs
import test from 'node:test';
import assert from 'node:assert/strict';
import {readFileSync} from 'node:fs';
import {Kalite, Isi, mesafeOrani, oranSiniri} from '../../../../web/kalite.js';
import {cihazDuzey, savasFps, DUZEY, enYuksekFps, KareSinir} from '../../../../web/duzey.js';
import * as T from '../../../../web/lib/three.module.js';
import {animAra, boyMesafe, ekranda, gorunmezAl, gorunmezVer, kareBasi, lodBoy, lodSec, lodYukle, pikselBoy} from '../../../../web/karlod.js';
const ios={ios:true, dokunma:true, gpu:'Apple GPU', kisa:414, uzun:896, dpr:2};
const oto={fpsSO:true, gfxS:-1, fpsS:60};
const oku=p=>readFileSync(new URL('../../../../web/'+p,import.meta.url));
test('XR / 11 ve aynı ölçüdeki 3x ekranlar',()=>{
  const d=cihazDuzey(ios).bas;
  assert.equal(d,1);
  assert.deepEqual([DUZEY[d].pr,DUZEY[d].golge,DUZEY[d].doku],[1,512,2]);
  assert.equal(cihazDuzey({...ios,dpr:3}).bas,2);
  assert.equal(cihazDuzey({...ios,kisa:393,uzun:852,dpr:3}).bas,4);
});
test('Android ve yazılım çizimi geçerli düzeyle başlar',()=>{
  assert.equal(cihazDuzey({gpu:'Adreno 740',dokunma:true,mem:3}).bas,1);
  assert.equal(cihazDuzey({gpu:'SwiftShader'}).bas,0);
  assert.equal(cihazDuzey({gpu:'Adreno 740',dokunma:true,mem:8}).bas,5);
});
test('otomatik maç hedefi ve elle seçilmiş FPS',()=>{
  assert.equal(savasFps(oto,60,true,1),30);
  assert.equal(savasFps({...oto,fpsElle:true},60,true,1),60);
  assert.equal(savasFps({...oto,fpsSO:false,fpsS:45},60,true,1),45);
  assert.equal(savasFps(oto,120,false,1),120);
  assert.equal(savasFps(oto,90,true,3),90);
  assert.equal(savasFps({...oto,gfxS:3},60,true,1),60);
  for (const n of [30,60,72,90,120,144]) assert.equal(enYuksekFps(n),n>=120?120:n>=90?90:60);
});
test('60 Hz akışında 30 FPS için her ikinci kare',()=>{
  const limit=new KareSinir();
  assert.equal(Array.from({length:600},(_,i)=>limit.gec(i*1000/60,30,60)).filter(Boolean).length,300);
});
const akit=(k,fps,hedef,ms,s)=>{for(let i=0;i<fps*s;i++) k.kare(1/fps,hedef,ms)};
test('işlemci yükü ve iyileşme, çözünürlük sabit',()=>{
  const iz=[], k=new Kalite(()=>{},v=>iz.push(v));
  akit(k,35,60,24,2);assert.deepEqual(iz,[]);
  akit(k,35,60,24,7);assert.deepEqual(iz,[1,2]);assert.equal(k.i,1);
  akit(k,60,60,7,6);assert.equal(k.yuk,2);
  akit(k,60,60,7,22);assert.deepEqual(iz,[1,2,1,0]);
});
test('ekran kartı yükü, ara verme ve yeni maç',()=>{
  let en=1;const k=new Kalite(b=>en=Math.min(en,b.olcek),()=>{});
  akit(k,20,30,7,2);k.kare(2,30,1);akit(k,20,30,7,2);assert.equal(k.yuk,0);
  akit(k,20,30,7,11);assert.ok(en<1);assert.equal(k.yuk,2);
  k.sifirla();assert.deepEqual([k.yuk,k.i,k.fps,k.kilit],[0,0,0,0]);
});
test('sabit yük, kısa sıçrama ve ısınma',()=>{
  const iz=[],isi=new Isi(v=>iz.push(v));
  for(let t=0;t<900;t+=.75)isi.ornek(t>=200&&t<400?1.6:.7,.75,t>=200&&t<400?40:60,60);
  assert.deepEqual(iz,[1,2,1,0]);
});
test('ayrıntı ve piksel sınırları',()=>{
  assert.equal(mesafeOrani(.88,true,0,0),.75);
  assert.equal(mesafeOrani(.88,true,2,2),.55);
  assert.equal(mesafeOrani(1,false,0,0),1);
  assert.deepEqual([0,1,2,3,4,5].map(v=>oranSiniri(v,true)),[.75,.75,.85,1.3,1.3,1.6]);
});
test('yakın hedef ve dürbün akıcılığı, uzakta seyrek animasyon',()=>{
  assert.equal(animAra(52,true,60,2),0);
  assert.equal(lodBoy(200,2),200);
  assert.ok(animAra(16,true,60,2)>animAra(16,true,60,0));
  assert.equal(animAra(20,true,15,2),animAra(20,true,15,0));
});
test('kamera uzaklığı, ekran dışı gizleme ve geri alma',()=>{
  const cam=new T.PerspectiveCamera(70,2,.1,700), pos=new T.Vector3(0,0,-45);
  kareBasi(cam,414); assert.equal(pikselBoy(pos),boyMesafe(45)); assert.ok(ekranda(pos));
  const root=new T.Group();root.position.z=40;gorunmezAl([{alive:true,rig:{root}}],cam,null);
  assert.equal(root.visible,false);gorunmezVer();assert.equal(root.visible,true);
});
test('Erkek.glb ve lod.bin ile gerçek üçgen dizinleri',async()=>{
  const buf=oku('mj/Erkek.glb'), meta=JSON.parse(buf.subarray(20,20+buf.readUInt32LE(12)));
  const p=meta.meshes[0].primitives[0], v=meta.accessors[p.attributes.POSITION].count, n=meta.accessors[p.indices].count;
  const g=new T.BufferGeometry();g.setAttribute('position',new T.BufferAttribute(new Float32Array(3*v),3));
  g.setIndex(new T.BufferAttribute(new Uint16Array(n),1));const root=new T.Mesh(g), rig={root};
  assert.ok(await lodYukle('data:application/octet-stream;base64,'+oku('lod.bin').toString('base64')));
  const say=(boy,yuk)=>{lodSec(rig,lodBoy(boy,yuk),10);return root.geometry.index.count/3;};
  assert.deepEqual([say(999,0),say(190,1),say(92,2),say(32,2),say(999,0)],[17488,6500,2184,694,17488]);
});
