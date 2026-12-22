// eşya kartı görselleri: oyunun kendi modelleri ve gölgelendiricileriyle çekilir. node esya.cjs [süzgeç] [parça/toplam]
const {chromium}=require('playwright'),fs=require('fs');const [,,suz='',par='0/1']=process.argv,[pi,pn]=par.split('/').map(Number);
(async()=>{const b=await chromium.launch({args:['--use-gl=swiftshader','--enable-webgl','--ignore-gpu-blocklist']});const p=await b.newPage({viewport:{width:320,height:200}});p.on('pageerror',e=>console.log('HATA',e.message));p.on('console',m=>m.type()==='error'&&!/UNSAFE|404/.test(m.text())&&console.log('E',m.text().slice(0,300)));
await p.goto('http://localhost:8765/test.html#test');await p.waitForFunction(()=>window.__scL?.lobby?.rig,{timeout:90000});
const ids=await p.evaluate(async()=>{const L=__scL,{THREE,ASSETS}=L;await L.loadSet(['AKM','M1911','M16','VZ61','R870','M60','KSR29','Bicak','ElBombasi','M416'],'s',()=>{});L.settings.fpsL=20;
  const K=await import('./kiyafet.js');const R=new THREE.WebGLRenderer({antialias:true,alpha:true,preserveDrawingBuffer:true});R.outputColorSpace=THREE.SRGBColorSpace;R.toneMapping=THREE.ACESFilmicToneMapping;R.toneMappingExposure=1.25;
  const sc=new THREE.Scene();sc.environment=L.scene.environment;const h=new THREE.HemisphereLight(0xffffff,0x6a6258,1.5),k=new THREE.DirectionalLight(0xfff1dc,3),f=new THREE.DirectionalLight(0xbfd4ff,1.6);k.position.set(-2,3,4);f.position.set(3,1,-3);sc.add(h,k,f);
  const cam=new THREE.PerspectiveCamera(20,1,.02,60);
  const cek=(o,yon,w=256,hh=256,box=null,pay=1.08)=>{R.setSize(w,hh);cam.aspect=w/hh;cam.updateProjectionMatrix();sc.add(o);o.updateMatrixWorld(true);const B=box||new THREE.Box3().setFromObject(o),c=B.getCenter(new THREE.Vector3());const d=new THREE.Vector3(...yon).normalize();
    cam.position.copy(c).addScaledVector(d,5);cam.lookAt(c);cam.updateMatrixWorld();const iv=cam.matrixWorldInverse;let mx=0,my=0;for(let i=0;i<8;i++){const v=new THREE.Vector3(i&1?B.max.x:B.min.x,i&2?B.max.y:B.min.y,i&4?B.max.z:B.min.z).applyMatrix4(iv);mx=Math.max(mx,Math.abs(v.x));my=Math.max(my,Math.abs(v.y))}
    const t=Math.tan(Math.PI/18),D=Math.max(my/t,mx/t/cam.aspect)*pay+B.getSize(new THREE.Vector3()).length()*.25;cam.position.copy(c).addScaledVector(d,D);cam.updateMatrixWorld();R.render(sc,cam);const u=R.domElement.toDataURL('image/webp',.86);sc.remove(o);return u};
  const kit=ASSETS.Techizat;const node=n=>{const g=new THREE.Group();g.add(kit.scene.getObjectByName(n).clone());return g};
  const adam=(kar,eq,poz='Idle',silah=null)=>{const r=new L.Rig(kar,L.clipsFrom('Erkek'));r.play(poz);r.mixer.update(.4);if(silah){r.attachWeapon(silah);r.carry='lobi'}r.attachHelmet();r.giy({...K.EQ0,canta:'',aksesuar:'',...eq});if(silah){for(let i=0;i<12;i++)L.holdWeapon(r,0,.05)}r.root.updateMatrixWorld(true);return r};
  const sadece=(r,i)=>{r.model.traverse(o=>{if(!o.isSkinnedMesh)return;const m=o.material,e=m.onBeforeCompile;m.onBeforeCompile=(s,x)=>{e.call(m,s,x);s.fragmentShader=s.fragmentShader.replace('#include <map_fragment>','if (vBolge['+i+'] < 0.5) discard;\n#include <map_fragment>')};m.side=THREE.DoubleSide;m.customProgramCacheKey=()=>'kart'+i})};
  const kutu=(r,i)=>{const B=new THREE.Box3(),v=new THREE.Vector3();r.model.traverse(o=>{if(!o.isSkinnedMesh)return;const a=o.geometry.attributes.bolge;for(let j=0;j<a.count;j+=3)if(a.getComponent(j,i)>.6){o.getVertexPosition(j,v);v.applyMatrix4(o.matrixWorld);if(i<3||v.x>0)B.expandByPoint(v)}});return B};
  const G={};const yan=L.KV.SILAH;
  for(const e of K.KATALOG){const id=e.kat+'_'+e.id;G[id]=()=>{const bi=K.BOLGE.indexOf(e.kat);
    if(e.kat==='set'){const eq={};for(const b of K.BOLGE)eq[b]=e.id;return cek(adam('Erkek',eq).root,[.35,.06,1])}
    if(bi>=0){const r=adam('Erkek',{[e.kat]:e.id,kask:''});sadece(r,bi);return cek(r.root,bi===2?[1,.35,.75]:[.35,.08,1],256,256,kutu(r,bi),bi===2?.66:bi===3?.8:1.08)}
    if(e.kat==='kask'){const r=adam('Erkek',{kask:e.id});const g=new THREE.Group();const h2=r.helmetMesh.children[0].clone();g.add(h2);h2.position.set(0,0,0);return cek(g,[.7,.25,1])}
    if(e.kat==='maske')return cek(node('Gaz_Maskesi'),[.45,.12,1]);
    if(e.kat==='gozluk'){const g=node('Gozluk');if(e.id==='altin')g.traverse(o=>{if(o.isMesh){o.material=o.material.clone();o.material.color.set(0xd9a53a);o.material.metalness=.85;o.material.roughness=.3}});return cek(g,[.5,.3,1])}
    if(e.kat==='canta')return cek(node({kucuk_col:'Canta_Kucuk_Col',kucuk_siyah:'Canta_Kucuk_Siyah',buyuk_col:'Canta_Buyuk_Col',buyuk_siyah:'Canta_Buyuk_Siyah'}[e.id]),[-.6,.18,-1]);
    if(e.kat==='parasut'){const P=new L.Parasut(e.id);P.acil();for(let i=0;i<40;i++)P.guncelle(.05);const B=new THREE.Box3(new THREE.Vector3(-5.6,2.2,-2.2),new THREE.Vector3(5.6,8.2,2));return cek(P.kok,[.25,-.18,1],256,256,B,1)}
    if(e.id==='ilkyardim')return cek(node('Ilkyardim_Kucuk'),[.5,.35,1]);if(e.id==='mermi')return cek(node('Mermi_Kutusu'),[.6,.4,1]);
    if(e.id==='kopek'){const r=new L.Rig('Kopek',L.clipsFrom('Kopek'));r.play('Dog_Sit');r.mixer.update(.5);return cek(r.root,[-.6,.08,1])}
    if(e.silah){const m=L.normalized(e.silah);return cek(m,e.kat==='bomba'?[.5,.2,1]:[-1,.12,.08],e.kat==='bomba'?256:384,e.kat==='bomba'?256:192,null,1.02)}}}
  for(const [d,n] of [['Bandaj','Bandaj'],['Enerji_Icecegi','Enerji_Icecegi'],['Ilkyardim_Kutu','Ilkyardim_Kutu'],['Mermi_Kutusu','Mermi_Kutusu']])G['diger_'+d]=()=>cek(node(n),[.55,.4,1]);
  for(const i of ['susturucu','telafi','alev','dikey','acili','genis','hizli','dipcik','kirmizi','x2','x3','x4','x6','x8'])G['ek_'+i]=()=>cek(L.ekModel(i),[-1,.35,.55],256,192,null,1);
  G.ek_yelek=()=>cek(L.yelekModel(),[.3,.08,1],256,256,null,1);
  for(const [k,n] of [['erkek','Erkek'],['askim','Askim']]){G['kar_'+n.toLowerCase()]=()=>{const r=adam(n,{canta:'kucuk_col'},'Idle','M416');r.root.rotation.y=.25;const B=new THREE.Box3(new THREE.Vector3(-.5,0,-.4),new THREE.Vector3(.5,1.86,.4));return cek(r.root,[0,.03,1],360,480,B,1)};
    G['foto_'+n.toLowerCase()]=()=>{const r=adam(n,{kask:''});r.root.rotation.y=.3;r.root.updateMatrixWorld(true);const c=r.bones.Head.getWorldPosition(new THREE.Vector3());return cek(r.root,[0,.02,1],256,256,new THREE.Box3(c.clone().add(new THREE.Vector3(-.17,-.12,-.1)),c.clone().add(new THREE.Vector3(.17,.24,.1))),1)}}
  window.__G=G;return Object.keys(G)});
const sec=ids.filter(i=>i.startsWith(suz)).filter((_,i)=>i%pn===pi);for(const id of sec){try{const u=await p.evaluate(i=>__G[i](),id);fs.writeFileSync(__dirname+'/../web/site/img/esya/'+id+'.webp',Buffer.from(u.split(',')[1],'base64'))}catch(e){console.log(id,e.message.slice(0,200))}}
console.log(sec.length);await b.close()})()
