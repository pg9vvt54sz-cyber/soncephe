// Node 22+. Kaynak dosyaların yolu ve lisansları README.md'de.
import fs from 'node:fs';
import * as T from '../../web/lib/three.module.js';
import {KEMIK} from '../../web/kosuklip.js';
const V=T.Vector3, Q=T.Quaternion;
const [ual1,ual2]=process.argv.slice(2);
const adlar=[
 ['hips','spine.001','spine.002','spine.003','neck','head',...['L','R'].flatMap(s=>['shoulder','upper_arm','forearm','hand','thigh','shin','foot','toe'].map(n=>n+'.'+s))].map(n=>'DEF-'+n),
 ['pelvis','spine_01','spine_02','spine_03','neck_01','Head',...['l','r'].flatMap(s=>['clavicle','upperarm','lowerarm','hand','thigh','calf','foot','ball'].map(n=>n+'_'+s))],
 KEMIK
];
function oku(path,tip){
 const raw=fs.readFileSync(path),len=raw.readUInt32LE(12),j=JSON.parse(raw.subarray(20,20+len));
 const nodes=j.nodes.map(n=>{
  const b=new T.Object3D();
  if(n.matrix)b.applyMatrix4(new T.Matrix4().fromArray(n.matrix));
  if(n.rotation)b.quaternion.fromArray(n.rotation);
  if(n.translation)b.position.fromArray(n.translation);
  if(n.scale)b.scale.fromArray(n.scale);
  return b;
 });
 j.nodes.forEach((n,i)=>n.children?.forEach(k=>nodes[i].add(nodes[k])));
 const B=Object.fromEntries(KEMIK.map((n,i)=>[n,nodes[j.nodes.findIndex(k=>k.name===adlar[tip][i])]]));
 const veri=i=>{
  const a=j.accessors[i],b=j.bufferViews[a.bufferView];
  if(a.componentType!==5126||b.byteStride)throw Error('Biçim: '+i);
  return new Float32Array(raw.buffer,raw.byteOffset+28+len+(a.byteOffset||0)+(b.byteOffset||0),a.count*({SCALAR:1,VEC3:3,VEC4:4}[a.type]));
 };
 const clips={};
 for(const a of j.animations||[]){
  let s=0;
  const tracks=a.channels.map(({target,sampler})=>{
   const {input,output}=a.samplers[sampler],times=veri(input),q=target.path==='rotation';
   s=Math.max(s,times.at(-1));
   const track=new (q?T.QuaternionLinearInterpolant:T.LinearInterpolant)(times,veri(output),q?4:3);
   const prop=nodes[target.node][q?'quaternion':target.path==='translation'?'position':'scale'];
   return t=>prop.fromArray(track.evaluate(t));
  });
  clips[tip===1?path.split('/').at(-1).split('.')[0]:a.name]={s,at:t=>tracks.forEach(f=>f(t))};
 }
 return {B,clips};
}
const poz=b=>b.getWorldPosition(new V()), rot=b=>b.getWorldQuaternion(new Q());
const {B}=oku('web/mj/Ali.glb',2),ilk=oku(ual1,0);
import {kolIK} from '../../web/kavrama.js';
const oku2=ad=>JSON.parse(fs.readFileSync(ual2+'/'+ad+'.json'));
const X=new V(1,0,0),Y=new V(0,1,0),Z=new V(0,0,1),don=(axis,a)=>new Q().setFromAxisAngle(axis,a);
const ters=don(Y,Math.PI), tpoz=oku2('A_TPose').frames[0], q2=(f,i)=>ters.clone().multiply(new Q().fromArray(f[adlar[1][i]][1]));
ilk.clips.A_TPose.at(0);
const H=B.Hips,p0=H.position.clone(),rest=KEMIK.map(k=>rot(B[k]));
const fark=[KEMIK.map((k,i)=>rot(ilk.B[k]).invert().multiply(rest[i])),KEMIK.map((k,i)=>q2(tpoz,i).invert().multiply(rest[i]))];
const dunya=(b,q)=>b.quaternion.copy(rot(b.parent).invert().multiply(q));
const cevir=(b,q)=>dunya(b,q.multiply(rot(b)));
const hedef=(b,c,v)=>cevir(b,new Q().setFromUnitVectors(poz(c).sub(poz(b)).normalize(),v.normalize()));
const el=['Left_','Right_'];
function adim(a,cok){
 const ayak=el.map(y=>poz(B[y+'Foot']));
 if(cok)H.position.y-=.155;
 for(const [i,y] of el.entries()){
  const f=B[y+'Foot'],t=ayak[i],q=rot(f);
  const boy=t.z+.03,yan=Math.sin(a),oran=1-.42*Math.abs(yan);
  t.x+=boy*yan*oran;t.z=boy*Math.cos(a)*oran-.03;
  t.y=Math.max(.052,t.y);
  kolIK(B[y+'UpperLeg'],B[y+'LowerLeg'],f,t);
  dunya(f,don(Y,yan*.2).multiply(q));
 }
}
function surun(u,hareket){
 const a=u*Math.PI*2,m=hareket?1:0;
 H.position.set(0,.104+.005*Math.cos(2*a),0);
 KEMIK.forEach((k,i)=>dunya(B[k],don(X,Math.PI/2).multiply(rest[i])));
 cevir(B.Spine,don(X,-.20));cevir(B.Neck,don(X,-.60));
 for(const [i,y] of el.entries()){
  const s=i?-1:1,h=m*s*Math.sin(a),knee=Math.max(0,-h);
  const [U,L,F,A,E,W]=['UpperLeg','LowerLeg','Foot','UpperArm','LowerArm','Hand'].map(k=>B[y+k]);
  hedef(U,L,new V(s*(.17+.86*knee),-.25,-1));
  hedef(L,F,new V(-s*.22,.13+knee*.45,-1));
  hedef(A,E,new V(s*.39,-.67,.33+h*.56));
  hedef(E,W,new V(-s*.26,.05,.95));
  dunya(F,don(X,-.11).multiply(rest[i?20:12]));
 }
}
const b64=x=>Buffer.from(new Int16Array(x.map(v=>{
 if(!Number.isFinite(v)||Math.abs(v)>1.09)throw Error('Geçersiz koordinat '+v);
 return Math.round(v*30000);
})).buffer).toString('base64');
const veri={};
function aktar(ad,kayit,{s,v=0,d,tek=false,cok=false,surunme=false,kes=1,yara=false}={}){
 const c=ilk.clips[kayit],b=c?null:oku2(kayit),tip=b?1:0;
 s??=c?.s??(b.frames.length-1)/b.fps;
 const k=Math.max(10,Math.ceil(s*18)),q=KEMIK.map(()=>[]),p=[];
 for(let i=0;i<k;i++){
  const u=i/(k-(tek?1:0)),t=u*kes;
  const frame=b?.frames[Math.round(t*(b.frames.length-1))];
  if(c)c.at(t*c.s);
  KEMIK.forEach((n,j)=>dunya(B[n],(b?q2(frame,j):rot(ilk.B[n])).multiply(fark[tip][j])));
  H.position.copy(p0);H.position.y+=(b?frame.pelvis[0][1]:poz(ilk.B.Hips).y)-.9167;
  H.position.y=p0.y+(H.position.y-p0.y)*.56;
  if(surunme)surun(u,v>0);
  if(d!=null||cok)adim((d||0)*Math.PI/180,cok);
  if(yara)cevir(B.Spine,don(Z,.22+.06*Math.sin(u*2*Math.PI)));
  if(!surunme&&!/Jump|Climb|Swim|Roll/.test(kayit)){
   const alt=Math.min(...el.flatMap(y=>[poz(B[y+'Toes']).y-.019,poz(B[y+'Foot']).y-.047]));
   H.position.y-=Math.min(alt,/Sprint|Jog/.test(kayit)?0:.08);
  }
  if(/Death|Knockback/.test(kayit)){
   // Yerdeki son pozda pelvis ve baş yarıçapını da hesaba kat.
   const temas=[['Hips',.073],['Head',.064],['Chest',.067],...el.flatMap(y=>[['Hand',.016],['LowerLeg',.035]].map(([n,h])=>[y+n,h]))];
   H.position.y+=Math.max(0,...temas.map(([n,h])=>h-poz(B[n]).y));
  }
  KEMIK.forEach((n,j)=>q[j].push(...B[n].quaternion.normalize().toArray()));
  p.push(...H.position.toArray());
 }
 veri['Ali_'+ad]={k,s:+s.toFixed(5),v:v/1.95,d,t:+tek,q:b64(q.flat()),p:b64(p)};
}
for(const [i,yon] of ['F','FL','L','BL','B','BR','R','FR'].entries()){
 const d=i*45;
 for(const [ad,kayit,v,s] of [['Yuru','Walk_Loop',1.62,.94],['Kos','Jog_Fwd_Loop',3.3,.72],['Depar','Sprint_Loop',5.7,.64],['Crouch_Walk','Walk_Formal_Loop',1.52,.92]]){
  aktar(ad+'_'+yon,kayit,{v:v*(1-.42*Math.abs(Math.sin(d*Math.PI/180))),d,s,cok:ad==='Crouch_Walk'});
 }
}
aktar('Bekle','Idle_Loop');aktar('SBekle','Pistol_Idle_Loop');
aktar('Crouch_Idle','Idle_Loop',{cok:true});
aktar('Prone_Idle','Idle_Loop',{surunme:true,s:2.4});
aktar('Prone_Crawl_F','Walk_Loop',{surunme:true,s:1.1,v:.92});
aktar('Yara','Walk_Loop',{yara:true,v:1.3,s:1.1});
aktar('Dus','Jump_Loop');aktar('Yuz','Swim_Fwd_Loop',{v:1.7});aktar('Su','Swim_Idle_Loop');
for(const [ad,m,s,kes] of [
 ['Zipla','Jump_Start',.72,.63],['Inis','Jump_Land',.4,.7],['Yuvarlan','Roll',.98],
 ['Tirman','ClimbUp_1m',1.55],['Atla','ClimbUp_1m',.85],['Cik','ClimbUp_1m',1.06],
 ['Olum','Death01'],['Vurul','Hit_Chest'],['Bas','Hit_Head'],['Darbe','Hit_Knockback'],
 ['Ic','Consume'],['Tedavi','Fixing_Kneeling'],['At','OverhandThrow'],['Al','PickUp_Table'],
 ['Ates','Pistol_Shoot'],['Sarjor','Pistol_Reload'],['Yumruk','Punch_Jab']
]) aktar(ad,m,{s,tek:true,kes});
fs.writeFileSync('web/aliKayit.js','// Quaternius UAL 1 + 2 (CC0), Ali iskeleti. Üretim: araclar/ali/uret.mjs\nexport const KAYIT='+JSON.stringify(veri)+';\n');
