import assert from 'node:assert/strict';
import fs from 'node:fs';
const path=process.cwd()+'/web/';
const THREE=await import(path+'lib/three.module.js');
const V3=THREE.Vector3;
const {a62Kur,sec62,aliYukle,aliKlipler}=await import(path+'anim62.js');
await aliYukle();
const {KEMIK}=await import(path+'kosuklip.js');
const code=fs.readFileSync(path+'game.js','utf8');
const Rig=eval('(class Rig{'+code.slice(code.indexOf('  natSpeed(n) {'),code.indexOf('  // anim: eski'))+'})');
const adimli=a=>!!a.getClip().userData?.adim;
const {GLTFLoader}=await import(path+'lib/x/loaders/GLTFLoader.js');
const KV=await import(path+'kavrama.js');
const {boyu}=await import(path+'boy59.js');
async function glb(name){
 const raw=fs.readFileSync(path+'mj/'+name+'.glb'), n=raw.readUInt32LE(12),j=JSON.parse(raw.subarray(20,20+n));
 j.materials=j.materials.map(()=>({}));j.images=[];j.textures=[];
 raw.fill(32,20,20+n);raw.write(JSON.stringify(j),20,n);
 return (await new GLTFLoader().setMeshoptDecoder((await import(path+'lib/x/libs/meshopt_decoder.module.js')).MeshoptDecoder).parseAsync(raw.buffer.slice(raw.byteOffset,raw.byteOffset+raw.length),'')).scene;
}
const taban=a62Kur({Idle:new THREE.AnimationClip('Idle',1,[])});
const clips=aliKlipler(taban);
assert.equal(taban.Ali_Bekle,undefined);
assert.equal(aliKlipler(taban),clips);
assert(Object.getOwnPropertyDescriptor(clips,'Ali_Atla').get);
for(const armed of [true,false]){
 const model=await glb('Ali'),gun=await glb('M416'),root=new THREE.Group(),bones={};
 root.add(model);model.traverse(o=>{if(o.isBone)bones[o.name]=o});
 root.updateMatrixWorld(true);const box=new THREE.Box3().setFromObject(model);model.scale.setScalar(1.8/(box.max.y-box.min.y));root.updateMatrixWorld(true);
 const r=Object.assign(new Rig(),{kar:'Ali',model,bones,root,clips,actions:{},mixer:new THREE.AnimationMixer(model),curName:'Idle',holstered:!armed,legYaw:0,carry:'nisan'});
 KV.kur(r,'Ali');
 r.weapon=KV.silahTak(r,'M416',()=>new THREE.Group().add(gun),false).w;
 const {aliMotoru}=await import(path+'aliMotor.js');
 const {KAYIT}=await import(path+'aliKayit.js');
 const {aliTirKur,aliTirYer,aliTirOyna}=await import(path+'aliTirman.js');
 const m=aliMotoru(),p={};
 assert.equal(m.oku(.03,.03).L,0);
 for(let i=0;i<360;i++){
  const a=i*Math.PI/180,j=m.oku(2*Math.sin(a),2*Math.cos(a));
  assert(Math.abs(1-Math.hypot(j.x,j.y))<1e-5);
  m.yuru(p,j.x,j.y,5,1/60);
 }
 assert(Math.abs(p.hiz-5)<.001);
 m.yuru(p,-p.yon.x,-p.yon.y,5,.016);
 const kare=(n,x=0,z=0)=>{
  root.position.x+=x/60;root.position.z+=z/60;
  r.aliHiz=Math.hypot(x,z);
  r.play(n,.13,1);
  r.mixer.update(1/60);
  KV.tutus(r,0,1/60,0);root.updateMatrixWorld(true);
  for(const b of KEMIK)assert(bones[b].matrixWorld.elements.every(Number.isFinite),n+' '+b);
  assert(KAYIT[r.cur.getClip().name],n);
 };
 let worst=0;
 for(const [ad,v,prefix] of [['Walk_F',1,'Yuru'],['Run_F',3.4,'Kos'],['Rifle_Sprint',6,'Depar'],['Crouch_Walk_F',2,'Crouch_Walk']]){
  for(const [i,y] of ['F','FL','L','BL','B','BR','R','FR'].entries()){
   const a=i*Math.PI/4;
   for(let j=0;j<42;j++){
    kare(ad,Math.sin(a)*v,Math.cos(a)*v);
    if(armed&&j>=34){
     const g=KV.olc(r);
     assert(g.wR>.99&&g.wL>.99,ad);
     worst=Math.max(worst,g.R[0],g.L[0]);
    }
   }
   assert.equal(r.cur.getClip().name,'Ali_'+prefix+'_'+y);
  }
 }
 console.log('32 yön ve tempo',armed?'M416':'boş el', 'tutuş sapması',worst);
 assert(worst<5); // KV.olc milimetre döndürür, iki elde en fazla 5 mm.
 for(const n of ['Crouch_Idle','Prone_Idle','Prone_Crawl_F','Downed_Crawl','Idle','Jump_Air','Jump_Land','Run_F','Rifle_Hold','Reload_Rifle','Fire_Rifle','Grenade_Throw','Icecek','Heal_Use','Revive_Kneel','Yarali_Yuru','Hit_Chest','Hit_Head','Hit_Knockback','Death_Forward','Death_Back','Swim_Idle','Swim_F','Merdiven_Tirman']){
  for(let i=0;i<65;i++)kare(n,0,n.includes('Crawl')?2:0);
  if(n==='Jump_Air')assert.equal(r.cur.getClip().name,'Ali_Dus');
  if(n==='Jump_Land')assert(r.cur.time>=.36);
  if(n.startsWith('Prone'))for(const side of ['Left','Right'])assert(bones[side+'_Toes'].matrixWorld.elements[13]>=0);
  if(n.startsWith('Death'))assert(bones.Hips.matrixWorld.elements[13]>.08);
 }
 r.aliUcus=.74;r.hv={bit:true};
 r.play('Jump_Air');assert.equal(r.cur.getClip().name,'Ali_Zipla');
 r.hv=null;r.aliUcus=0;r.aliSerbestDus=true;
 r.play('Jump_Air');assert.equal(r.cur.getClip().name,'Ali_Dus');
 r.aliSerbestDus=false;
 const bomba=await import(path+'bombaat.js');
 bomba.al(r,'nade');bomba.ger(r);
 for(let i=0;i<30;i++)kare('Run_F',0,4.94);
 assert.equal(r.cur.getClip().name,'Ali_Kos_F');
 bomba.at(r,'nade');
 for(let i=0;i<85;i++)kare('Crouch_Idle');
 assert.equal(r.bmb,null);
 if(armed){
  const ak=await glb('AKM');
  r.weapon=KV.silahTak(r,'AKM',()=>new THREE.Group().add(ak),true).w;
  for(let i=0;i<100;i++){r.egil=i<50?-1:1;r.nisanda=i>40;kare('Rifle_Hold')}
  assert.equal(r.T.ad,'AKM');
  assert(KV.olc(r).wR>.99);
  for(let i=0;i<120;i++){r.T.rl=i/120;kare('Reload_Rifle')}
  r.T.rl=-1;r.nisanda=false;r.egil=0;
 }
 for(const [h,vault] of [[.8,true],[1.4,false],[2.1,false],[1.8,true]]){
  const P=(z,y)=>new V3(0,y,z),c={s:h,yaw:Math.PI,uc:vault ? .8 : undefined,d:[.2,.65,1.4],P:[P(0,0),P(.2,0),P(.65,h),P(1.1,vault?0:h)]};
  const o=r.aliT=aliTirKur(c,{},4);
  let last;
  for(let i=0;i<=90;i++){
   const q=aliTirYer(o,i/90);
   if(last)assert(q.yer.distanceTo(last)<.16);
   root.position.copy(q.yer);last=q.yer.clone();
   aliTirOyna(r,c.klip);kare(c.klip);
   assert.equal(r.cur.getClip().name,o.ad);
  }
  assert(Math.abs(last.z-1.1)<.001);
  if(!vault)assert(Math.abs(last.y-h)<.001);
  else assert(c.dus&&c.vy<0);
  o.on=false;
 }
 // Uzak oyuncuda yerel joystick verisi yok. Yön konum farkından çıkarılır.
 delete r.aliHiz;
 for(const [i,y] of ['F','FL','L','BL','B','BR','R','FR'].entries()){
  const a=i*Math.PI/4;
  root.position.x+=.07*Math.sin(a);root.position.z+=.07*Math.cos(a);
  r.play('Run_F',.1,3.5/r.natSpeed('Run_F'));
  assert.equal(r.cur.getClip().name,'Ali_Kos_'+y);
 }
 console.log('Eylemler ve engel geçişleri tamamlandı',armed);
}
