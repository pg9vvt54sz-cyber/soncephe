// SON CEPHE - "Sokak" kiti yakin plan denetimi: kit GLB'sindeki her mesh, oyunun three.js surumuyle,
// kendi hucresinde perspektif kamerayla (yaklasik 3 m'den bakar gibi, capraz acidan) cizilir.
// kullanim: node Sokak_yakin.cjs <three lib klasoru> <kit.glb> <cikti_on_eki> [sutun=3] [satir=2] [hucre=640] [aci_derece=35] [filtre]
//   -> <cikti_on_eki>_1.png, _2.png ... (sayfa basina sutun*satir model, ada gore sirali)
const http = require('http'), fs = require('fs'), path = require('path');
const { chromium } = require('playwright');
const [lib, glb, out, C = '3', R = '2', S = '640', ACI = '35', FILT = ''] = process.argv.slice(2);
const html = `<!doctype html><html><body style="margin:0"><canvas id=c></canvas>
<script type="importmap">{"imports":{"three":"/lib/three.module.js","three/addons/":"/lib/x/"}}</script>
<script type="module">
import * as THREE from 'three';
import { GLTFLoader } from '/lib/GLTFLoader.js';
const C=${+C},R=${+R},S=${+S},ACI=${+ACI}*Math.PI/180,FILT=${JSON.stringify(FILT)};
const r=new THREE.WebGLRenderer({canvas:document.getElementById('c'),antialias:true,preserveDrawingBuffer:true});r.setSize(C*S,R*S);
r.outputColorSpace=THREE.SRGBColorSpace;r.toneMapping=THREE.ACESFilmicToneMapping;r.shadowMap.enabled=true;r.autoClear=false;r.setScissorTest(true);
const g=await new Promise((a,b)=>new GLTFLoader().load('/kit.glb',a,undefined,b));
let meshes=[];g.scene.updateMatrixWorld(true);g.scene.traverse(o=>{if(o.isMesh)meshes.push(o)});
meshes.sort((a,b)=>a.name<b.name?-1:1);if(FILT)meshes=meshes.filter(m=>m.name.includes(FILT));
window.__n=meshes.length;
window.__sayfa=(pg)=>{
 r.setScissor(0,0,C*S,R*S);r.setViewport(0,0,C*S,R*S);r.setClearColor(0x222222);r.clear();const adlar=[];
 for(let k=0;k<C*R;k++){const m=meshes[pg*C*R+k];if(!m)break;adlar.push(m.name);
  const sc=new THREE.Scene();sc.background=new THREE.Color(0x9db4c8);
  sc.add(new THREE.HemisphereLight(0xdfeaff,0x6a6455,1.6));
  const sun=new THREE.DirectionalLight(0xfff0d8,2.6);sun.castShadow=true;sun.shadow.mapSize.set(1024,1024);sc.add(sun);
  const geo=m.geometry.clone();geo.applyMatrix4(m.matrixWorld);geo.computeBoundingBox();const b=geo.boundingBox,sz=b.getSize(new THREE.Vector3()),ct=b.getCenter(new THREE.Vector3());
  const o=new THREE.Mesh(geo,m.material);o.castShadow=true;o.receiveShadow=true;sc.add(o);
  const rad=sz.length()/2;
  const gnd=new THREE.Mesh(new THREE.PlaneGeometry(60,60),new THREE.MeshStandardMaterial({color:0x7d7a72,roughness:1}));gnd.rotation.x=-Math.PI/2;gnd.receiveShadow=true;sc.add(gnd);
  // insan boyu olcek cubugu (1.8 m) arkada
  const cub=new THREE.Mesh(new THREE.BoxGeometry(0.05,1.8,0.05),new THREE.MeshBasicMaterial({color:0xff3030}));cub.position.set(b.max.x+0.25,0.9,b.min.z);sc.add(cub);
  const cam=new THREE.PerspectiveCamera(32,1,0.05,300);const d=rad/Math.tan(16*Math.PI/180)*1.08;
  cam.position.set(ct.x+Math.sin(ACI)*d*0.9,ct.y+d*0.38,ct.z+Math.cos(ACI)*d*0.9);cam.lookAt(ct);
  sun.position.set(ct.x-rad*2,ct.y+rad*4,ct.z+rad*3);sun.target.position.copy(ct);sc.add(sun.target);
  const sh=sun.shadow.camera;sh.left=-rad*1.6;sh.right=rad*1.6;sh.top=rad*1.6;sh.bottom=-rad*1.6;sh.near=0.01;sh.far=rad*12;sh.updateProjectionMatrix();sun.shadow.bias=-0.0008;
  const cx=(k%C)*S,cy=(R-1-Math.floor(k/C))*S;r.setViewport(cx+2,cy+2,S-4,S-4);r.setScissor(cx+2,cy+2,S-4,S-4);r.render(sc,cam);}
 return adlar;};
window.__hazir=true;
</script></body></html>`;
const srv = http.createServer((q, s) => {
  const u = decodeURIComponent(q.url.split('?')[0]);
  let f = null;
  if (u === '/') { s.writeHead(200, { 'content-type': 'text/html' }); return s.end(html); }
  if (u === '/kit.glb') f = glb;
  else if (u.startsWith('/lib/')) f = path.join(lib, path.normalize(u.slice(5)).replace(/^(\.\.[\/\\])+/, ''));
  if (!f || !fs.existsSync(f)) { s.writeHead(404); return s.end(); }
  s.writeHead(200, { 'content-type': f.endsWith('.js') ? 'text/javascript' : 'application/octet-stream' }); fs.createReadStream(f).pipe(s);
});
srv.listen(0, async () => {
  const port = srv.address().port; let code = 0;
  const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader'] });
  try {
    const p = await b.newPage({ viewport: { width: C * S, height: R * S }, deviceScaleFactor: 1 });
    const errs = []; p.on('pageerror', e => errs.push(String(e))); p.on('console', m => { if (m.type() === 'error') errs.push(m.text()); });
    await p.goto(`http://localhost:${port}/`);
    await p.waitForFunction('window.__hazir', null, { timeout: 120000 });
    const n = await p.evaluate('window.__n');
    for (let pg = 0; pg * C * R < n; pg++) {
      const adlar = await p.evaluate(`window.__sayfa(${pg})`);
      await p.locator('#c').screenshot({ path: `${out}_${pg + 1}.png` });
      console.log(`${out}_${pg + 1}.png`, adlar.join(' | '));
    }
    if (errs.length) console.log('HATA', errs);
  } catch (e) { console.log('HATA', String(e)); code = 1; }
  await b.close(); srv.close(); process.exit(code);
});
