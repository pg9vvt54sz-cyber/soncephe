// SON CEPHE - Agac kiti yakın/uzak/çatı görünümü (oyunun three.js sürümüyle; kit_gor.cjs'nin perspektif kameralı türevi).
// kullanım: node Agac_gor.cjs <three lib> <kit.glb> <çıktı.png> <genişlik> <yükseklik> <kx> <ky> <kz> <hx> <hy> <hz> [fov=55] [aralık=16] [yalnız=ad,ad]
// ortam değişkeni AGAC_CIFT=1 -> malzeme zorla çift yüzlü (oyun öyle yaparsa ne olur denemesi); AGAC_L=1 -> yalnız <ad>_L uzak ağları; AGAC_GOLGE_AL=0 -> ağaçlar gölge ALMAZ (yalnız atar)
// Ağaçlar x ekseninde "aralık" metre arayla dizilir (ilk ağaç x=0); her ağacın yanında 1.8 m boyunda insan ölçüsü kutu durur.
const http = require('http'), fs = require('fs'), path = require('path');
const { chromium } = require('playwright');
const [lib, glb, out, W, H, kx, ky, kz, hx, hy, hz, fov = '55', aralik = '16', yalniz = ''] = process.argv.slice(2);
const page_html = `<!doctype html><html><body style="margin:0"><canvas id=c></canvas>
<script type="importmap">{"imports":{"three":"/lib/three.module.js","three/addons/":"/lib/x/"}}</script>
<script type="module">
import * as THREE from 'three';
import { GLTFLoader } from '/lib/GLTFLoader.js';
const W=${+W},H=${+H};
const r=new THREE.WebGLRenderer({canvas:document.getElementById('c'),antialias:true,preserveDrawingBuffer:true});r.setSize(W,H);
r.outputColorSpace=THREE.SRGBColorSpace;r.toneMapping=THREE.ACESFilmicToneMapping;r.shadowMap.enabled=true;r.shadowMap.type=THREE.PCFSoftShadowMap;
const sc=new THREE.Scene();sc.background=new THREE.Color(0x9db4c8);
sc.add(new THREE.HemisphereLight(0xdfeaff,0x6a6455,1.6));
const sun=new THREE.DirectionalLight(0xfff0d8,2.6);sun.castShadow=true;sun.shadow.mapSize.set(4096,4096);sc.add(sun);
const g=await new Promise((a,b)=>new GLTFLoader().load('/kit.glb',a,undefined,b));
const sec='${yalniz}'.split(',').filter(s=>s);
const meshes=[];g.scene.updateMatrixWorld(true);const uzak=${process.env.AGAC_L==='1'};g.scene.traverse(o=>{if(o.isMesh&&(sec.length?sec.includes(o.name):(o.name.endsWith('_L')===uzak)))meshes.push(o)});
let x=0;const D=${+aralik};
for(const m of meshes){if(${process.env.AGAC_CIFT==='1'})m.material.side=THREE.DoubleSide;const o=new THREE.Mesh(m.geometry,m.material);o.position.set(x,0,0);o.castShadow=true;o.receiveShadow=${process.env.AGAC_GOLGE_AL==='0'?'false':'true'};sc.add(o);
 const p=new THREE.Mesh(new THREE.BoxGeometry(0.5,1.8,0.3),new THREE.MeshStandardMaterial({color:0xb04030,roughness:1}));p.position.set(x+1.6,0.9,1.2);p.castShadow=true;sc.add(p);x+=D}
const gnd=new THREE.Mesh(new THREE.PlaneGeometry(x+300,300),new THREE.MeshStandardMaterial({color:0x7d7a72,roughness:1}));gnd.rotation.x=-Math.PI/2;gnd.receiveShadow=true;gnd.position.x=x/2;sc.add(gnd);
const bina=new THREE.Mesh(new THREE.BoxGeometry(x+40,14,10),new THREE.MeshStandardMaterial({color:0xa59c8c,roughness:1}));bina.position.set(x/2-D/2,7,-22);bina.receiveShadow=true;sc.add(bina);
const cam=new THREE.PerspectiveCamera(${+fov},W/H,0.1,800);cam.position.set(${+kx},${+ky},${+kz});cam.lookAt(${+hx},${+hy},${+hz});
const mx=(x-D)/2,hw=Math.max(30,x/2+20);sun.position.set(mx-40,70,55);sun.target.position.set(mx,0,0);sc.add(sun.target);
Object.assign(sun.shadow.camera,{left:-hw,right:hw,top:hw,bottom:-hw,far:400});sun.shadow.bias=-0.0006;sun.shadow.normalBias=0.03;
r.render(sc,cam);
window.__sonuc={n:meshes.length,cizim:r.info.render.calls,ucgen:r.info.render.triangles};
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
    console.log(JSON.stringify({ ...r, hata: errs }));
  } catch (e) { console.log('HATA', String(e)); code = 1; }
  await b.close(); srv.close(); process.exit(code);
});
