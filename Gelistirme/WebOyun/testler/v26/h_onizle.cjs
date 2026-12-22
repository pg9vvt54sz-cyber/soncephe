(async()=>{const o=await require('./h_ortak.cjs')('vadi');const {p}=o;await p.setViewportSize({width:1280,height:720});await p.waitForTimeout(500);
await p.evaluate(()=>{const L=__scL,g=L.SEHIR.guncelle;const f=L.scene.fog;const r=L.renderer.render;L.renderer.render=function(){f.near=300;f.far=2200;L.camera.far=2300;L.camera.updateProjectionMatrix();return r.apply(this,arguments)}});
const Y={on2b:[300,80,455,-30,0,60],on1:[-150,95,520,-60,0,120],on2:[330,110,470,0,0,60],on3:[0,55,40,0,8,-150],on4:[-230,60,150,40,0,130],on5:[200,60,430,20,0,150],on6:[0,300,650,0,-20,0]};
for(const k in Y)await o.kam(k,...Y[k],58);console.log('hata',o.hata().length);await o.b.close()})().catch(e=>{console.log('SON',e.message.slice(0,600));process.exit(1)});
