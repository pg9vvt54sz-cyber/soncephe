// SON CEPHE – v64 web modellerinin (git: b0030666^:web/mj/<Ad>.glb) KTX2 dokularını PNG yapar. Klasörde <Ad>.glb ve node_modules/three dursun: node ktx_coz.mjs Ahu Ali …
import http from 'node:http';import fs from 'node:fs';import {createRequire} from 'node:module';
const rq=createRequire('/usr/lib/node_modules/x.js');let pw;try{pw=rq('playwright')}catch{pw=createRequire('/opt/node22/lib/node_modules/x.js')('playwright')}
const D=process.cwd();const s=http.createServer((q,r)=>{const f=D+decodeURI(q.url.split('?')[0]);if(q.url=='/'){r.setHeader('content-type','text/html');r.end('<script type=importmap>{"imports":{"three":"/node_modules/three/build/three.module.js"}}</script>');return}try{const b=fs.readFileSync(f);r.setHeader('content-type',f.endsWith('js')?'text/javascript':f.endsWith('wasm')?'application/wasm':'application/octet-stream');r.end(b)}catch{r.statusCode=404;r.end()}}).listen(18555);
const b=await pw.chromium.launch({args:['--use-gl=swiftshader','--enable-unsafe-swiftshader']});const p=await b.newPage();p.on('console',m=>console.log(m.text()));p.on('pageerror',e=>console.log(e.message));await p.goto('http://localhost:18555/');
for(const k of process.argv.slice(2)){const L=await p.evaluate(async k=>{
 const T=await import('three');const {KTX2Loader}=await import('/node_modules/three/examples/jsm/loaders/KTX2Loader.js');
 const u=new Uint8Array(await(await fetch('/'+k+'.glb')).arrayBuffer()),dv=new DataView(u.buffer),n=dv.getUint32(12,true),J=JSON.parse(new TextDecoder().decode(u.slice(20,20+n)));
 const R=new T.WebGLRenderer({preserveDrawingBuffer:true});const l=new KTX2Loader().setTranscoderPath('/node_modules/three/examples/jsm/libs/basis/').detectSupport(R);l.workerConfig={...l.workerConfig,astcSupported:false,etc1Supported:false,etc2Supported:false,dxtSupported:false,bptcSupported:false,pvrtcSupported:false};
 const out=[];for(const i of J.images){const v=J.bufferViews[i.bufferView],o=28+n+(v.byteOffset||0),bl=u.slice(o,o+v.byteLength);const t=await new Promise((a,b)=>l.load(URL.createObjectURL(new Blob([bl])),a,null,b));const m=t.mipmaps[0];
  const c=document.createElement('canvas');c.width=m.width;c.height=m.height;const x=c.getContext('2d');x.putImageData(new ImageData(new Uint8ClampedArray(m.data.buffer,m.data.byteOffset,m.width*m.height*4),m.width,m.height),0,0);out.push([i.name||'',c.toDataURL('image/png').slice(22)]);}
 return {o:out,m:J.materials.map(m=>[m.name,m.pbrMetallicRoughness?.baseColorTexture?.index,m.normalTexture?.index]),t:J.textures.map(t=>t.extensions.KHR_texture_basisu.source)}},k);
 console.log(k,JSON.stringify(L.m),JSON.stringify(L.t));L.o.forEach((o,i)=>{fs.writeFileSync(`${k}_${i}.png`,Buffer.from(o[1],'base64'));console.log(' ',i,o[0])})}
await b.close();s.close();
