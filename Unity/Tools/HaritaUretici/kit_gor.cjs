// SON CEPHE - kit GLB'sini oyunun kullandığı three.js sürümüyle (tarayıcıda) çizip PNG kaydeder.
// kullanım: node kit_gor.cjs <three lib klasörü> <kit.glb> <çıktı.png> [genişlik=2200] [yukseklik=900]
// Her mesh yan yana dizilir; çıktıda mesh adı, üçgen sayısı ve boyutları da yazdırılır.
const http = require('http'), fs = require('fs'), path = require('path');
const { chromium } = require('playwright');
const [lib, glb, out, W = '2200', H = '900'] = process.argv.slice(2);
const page_html = `<!doctype html><html><body style="margin:0;background:#8fa3b5"><canvas id=c></canvas>
<script type="importmap">{"imports":{"three":"/lib/three.module.js","three/addons/":"/lib/x/"}}</script>
<script type="module">
import * as THREE from 'three';
import { GLTFLoader } from '/lib/GLTFLoader.js';
const W=${+W},H=${+H};
const r=new THREE.WebGLRenderer({canvas:document.getElementById('c'),antialias:true,preserveDrawingBuffer:true});r.setSize(W,H);
r.outputColorSpace=THREE.SRGBColorSpace;r.toneMapping=THREE.ACESFilmicToneMapping;r.shadowMap.enabled=true;
const sc=new THREE.Scene();sc.background=new THREE.Color(0x9db4c8);
sc.add(new THREE.HemisphereLight(0xdfeaff,0x6a6455,1.6));
const sun=new THREE.DirectionalLight(0xfff0d8,2.6);sun.position.set(-30,50,40);sun.castShadow=true;sun.shadow.mapSize.set(2048,2048);sc.add(sun);
const g=await new Promise((a,b)=>new GLTFLoader().load('/kit.glb',a,undefined,b));
const meshes=[];g.scene.updateMatrixWorld(true);g.scene.traverse(o=>{if(o.isMesh)meshes.push(o)});
let x=0,maxH=0;const info=[];const mats=new Set();
for(const m of meshes){const geo=m.geometry.clone();geo.applyMatrix4(m.matrixWorld);geo.computeBoundingBox();const b=geo.boundingBox,sz=b.getSize(new THREE.Vector3());
 const mat=m.material;mats.add(mat.uuid);if(mat.map&&mat.alphaTest===0&&mat.transparent){mat.transparent=false;mat.alphaTest=0.5}
 const o=new THREE.Mesh(geo,mat);o.position.set(x-b.min.x,0,0);o.castShadow=true;o.receiveShadow=true;sc.add(o);
 info.push({ad:m.name,ucgen:(geo.index?geo.index.count:geo.attributes.position.count)/3,boyut:[sz.x,sz.y,sz.z].map(v=>+v.toFixed(2)),altY:+b.min.y.toFixed(3),alfa:mat.alphaTest||0,cift:mat.side===THREE.DoubleSide,doku:mat.map?mat.map.image.width:0,normal:!!mat.normalMap});
 x+=sz.x+Math.max(0.35,sz.x*0.18);maxH=Math.max(maxH,sz.y)}
const gnd=new THREE.Mesh(new THREE.PlaneGeometry(x+40,60),new THREE.MeshStandardMaterial({color:0x7d7a72,roughness:1}));gnd.rotation.x=-Math.PI/2;gnd.receiveShadow=true;gnd.position.x=x/2;sc.add(gnd);
const asp=W/H,hw=Math.max(x*0.52,(maxH*0.62+0.4)*asp),hh=hw/asp;
const cam=new THREE.OrthographicCamera(-hw,hw,hh,-hh,0.1,500);cam.position.set(x/2-0.2,maxH*0.45+26,90);cam.lookAt(x/2-0.2,maxH*0.42,0);
sun.shadow.camera.left=-hw-5;sun.shadow.camera.right=hw+5;sun.shadow.camera.top=hw;sun.shadow.camera.bottom=-hw;sun.shadow.camera.far=300;sun.target.position.set(x/2,0,0);sc.add(sun.target);sun.position.set(x/2-30,50,40);
r.render(sc,cam);
window.__sonuc={info,malzeme:mats.size,cizim:r.info.render.calls,ucgen:r.info.render.triangles,doku:r.info.memory.textures};
</script></body></html>`;
const srv = http.createServer((q, s) => {
  const u = decodeURIComponent(q.url.split('?')[0]);
  let f = null;
  if (u === '/') { s.writeHead(200, { 'content-type': 'text/html' }); return s.end(page_html); }
  if (u === '/kit.glb') f = glb;
  else if (u.startsWith('/lib/')) f = path.join(lib, path.normalize(u.slice(5)).replace(/^(\.\.[\/\\])+/, ''));
  if (!f || !fs.existsSync(f)) { s.writeHead(404); return s.end(); }
  s.writeHead(200, { 'content-type': f.endsWith('.js') ? 'text/javascript' : 'application/octet-stream' }); fs.createReadStream(f).pipe(s);
});
srv.listen(0, async () => {
  const port = srv.address().port; let code = 0;
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  try {
    const p = await b.newPage({ viewport: { width: +W, height: +H }, deviceScaleFactor: 1 });
    const errs = []; p.on('pageerror', e => errs.push(String(e))); p.on('console', m => { if (m.type() === 'error') errs.push(m.text()); });
    await p.goto(`http://localhost:${port}/`);
    await p.waitForFunction('window.__sonuc', null, { timeout: 120000 });
    const r = await p.evaluate('window.__sonuc');
    await p.locator('#c').screenshot({ path: out });
    console.log(JSON.stringify({ malzeme: r.malzeme, cizim: r.cizim, ucgen: r.ucgen, doku: r.doku, hata: errs }));
    for (const i of r.info) console.log(JSON.stringify(i));
  } catch (e) { console.log('HATA', String(e)); code = 1; }
  await b.close(); srv.close(); process.exit(code);
});
