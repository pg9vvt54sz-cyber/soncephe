// Eşya simgeleri ve portreler: oyun sayfası içinde (window.__scL = L, THREE = T) çalıştırılır; dönen {ad: dataURL} dosyaya yazılır.
// Çıktı: web/img/esya/<ad>.webp (eşyalar) ve gorsel.mjs için kralice / set / kalp portreleri.
// ortak: saydam zeminli resim çekimi (iki zeminden alfa), kırpılıp kareye oturtulur
const R=L.renderer,sahne=()=>{const sc=new T.Scene();sc.environment=L.scene.environment||L.lobby?.scene?.environment;const k=new T.DirectionalLight(0xfff4e6,3);k.position.set(3.2,5,5);sc.add(k);const r=new T.DirectionalLight(0xffc6ea,1.6);r.position.set(-5,3,-3);sc.add(r);const f=new T.DirectionalLight(0xdfe4ff,.8);f.position.set(-4,1,5);sc.add(f);sc.add(new T.HemisphereLight(0xffffff,0x9a8aa0,.9));return sc;};
const foto=(sc,o,{yw=0,p=0,b=1,m=[0,0,0],w=256,h=256,pay=.05,N=1024,poz=1.1,kirp=true,q=.92}={})=>{const pr=R.getPixelRatio(),es=new T.Vector2();R.getSize(es);const pz=R.toneMappingExposure;L.dur(1);R.setPixelRatio(1);R.setSize(N,N,false);R.toneMappingExposure=poz;R.setRenderTarget(null);R.setViewport(0,0,N,N);R.setScissorTest(false);
const c=new T.OrthographicCamera(-b,b,b,-b,.01,60),M=new T.Vector3(...m);c.position.set(M.x+Math.sin(yw)*Math.cos(p)*20,M.y+Math.sin(p)*20,M.z+Math.cos(yw)*Math.cos(p)*20);c.lookAt(M);sc.add(o);o.updateMatrixWorld(true);
const al=col=>{R.setClearColor(col,1);R.clear();L.rr0(sc,c);const k=document.createElement('canvas');k.width=k.height=N;const x=k.getContext('2d',{willReadFrequently:true});x.drawImage(R.domElement,0,0);return x.getImageData(0,0,N,N);};const A=al(0x000000),B=al(0xffffff),bg=B.data[0]-A.data[0]||255,out=new ImageData(N,N);let x0=N,x1=0,y0=N,y1=0;
for(let i=0;i<N*N;i++){const j=i*4,a=1-Math.max(0,Math.min(1,((B.data[j]-A.data[j])+(B.data[j+1]-A.data[j+1])+(B.data[j+2]-A.data[j+2]))/3/bg));out.data[j+3]=a*255;for(let z=0;z<3;z++)out.data[j+z]=a>.02?Math.min(255,A.data[j+z]/a):0;if(a>.04){const x=i%N,y=i/N|0;x0=Math.min(x0,x);x1=Math.max(x1,x);y0=Math.min(y0,y);y1=Math.max(y1,y);}}
sc.remove(o);R.setPixelRatio(pr);R.setSize(es.x,es.y,false);R.toneMappingExposure=pz;L.dur(0);const k=document.createElement('canvas');k.width=k.height=N;k.getContext('2d').putImageData(out,0,0);const d=document.createElement('canvas');d.width=w;d.height=h;const y=d.getContext('2d');y.imageSmoothingQuality='high';if(!kirp){y.drawImage(k,0,0,w,h);return d;}const cw=x1-x0+1,ch=y1-y0+1,s=Math.min(w*(1-2*pay)/cw,h*(1-2*pay)/ch);
// aşamalı küçültme: keskin ve pürüzsüz
let src=k,sx=x0,sy=y0,sw=cw,sh=ch;while(sw*s<sw/2){const t=document.createElement('canvas');t.width=Math.ceil(sw/2);t.height=Math.ceil(sh/2);const g=t.getContext('2d');g.imageSmoothingQuality='high';g.drawImage(src,sx,sy,sw,sh,0,0,t.width,t.height);src=t;sx=sy=0;const o=sw;sw=t.width;sh=t.height;if(sw<=cw*s*2||sw>=o)break;}
const dw=cw*s,dh=ch*s;y.drawImage(src,sx,sy,sw,sh,(w-dw)/2,(h-dh)/2,dw,dh);return d;},url=d=>d.toDataURL('image/webp',.93);
// ---- eşyalar
const CL=L.clipsFrom('Erkek'),{sadePoz:SP}=await import(location.origin+'/aliSade.js'),{kostumKare:KK}=await import(location.origin+'/kostum50.js'),{Parasut}=await import(location.origin+'/parasut.js');const out={};
const kur=async eq=>{const r=new L.Rig('Elif',CL);r.giy({...L.prof.eq,kask:'',gozluk:'',maske:'',canta:'',aksesuar:'',...eq},true);for(let i=0;i<150&&!r.kosM&&r.eq.kostum;i++)await new Promise(q=>setTimeout(q,100));await new Promise(q=>setTimeout(q,1500));r.holstered=true;r.silahGizli=true;for(let q=0;q<90;q++)SP(r,{dt:1/60,g:{ben:true,pitch:0,ads:false,kapali:false,rl:-1,egil:0},yerde:true,zemin:()=>0,ince:true,det:2});if(r.kosM)KK(r);r.root.updateMatrixWorld(true);return r;};
const bul=(r,re)=>{const L_=[];r.root.traverse(m=>{if(m.isMesh&&re.test(m.name))L_.push(m);});return L_;};
const al=(r,re)=>{const g=new T.Group();for(const m of bul(r,re)){const c=m.clone(false);c.matrix.copy(m.matrixWorld);c.matrix.decompose(c.position,c.quaternion,c.scale);c.matrixAutoUpdate=true;c.visible=true;g.add(c);}const b=new T.Box3().setFromObject(g),o=b.getCenter(new T.Vector3());g.position.sub(o);const w=new T.Group();w.add(g);w.boy=b.getSize(new T.Vector3()).length()/2;return w;};
const r=await kur({kostum:'kralice',tac:'kelebek',kanat:'melek'});const adlar=[];r.root.traverse(m=>{if(m.isMesh)adlar.push(m.name);});
for(const [ad,re,o] of [['tac_kelebek',/RP_tac/,{p:.22}],['kanat_melek',/RP_kanat/,{yw:Math.PI,p:.05}]]){const g=al(r,re);if(!g.children.length){out[ad]='yok '+adlar.join();continue;}out[ad]=url(foto(sahne(),g,{b:g.boy*1.05,...o}));}
const s=sahne();r.root.position.set(0,0,0);out.kostum_kralice=url(foto(s,r.root,{m:[0,.9,0],b:1.15,yw:.18,p:.04,pay:.02}));
{const b=await kur({kostum:'buzperisi'});out.kostum_buzperisi=url(foto(sahne(),b.root,{m:[0,.9,0],b:1.15,yw:.35,p:.04,pay:.02}));}
for(const n of [1,2,3]){const q=await kur({canta:'ayi'+n});const ad=[];q.root.traverse(m=>{if(m.isMesh)ad.push(m.name);});const g=al(q,/ayi|canta|RP_/i);out['canta_ayi'+n]=g.children.length?url(foto(sahne(),g,{b:g.boy*1.05,yw:Math.PI-.35,p:.1})):'yok '+ad.join();}
const P=new Parasut('kelebek');const pk=P.kok;P.acil?.();for(let i=0;i<120;i++)P.guncelle(1/30);await new Promise(q=>setTimeout(q,2500));for(let i=0;i<30;i++)P.guncelle(1/30);{const b=new T.Box3().setFromObject(pk),c=b.getCenter(new T.Vector3());out.parasut_kelebek=url(foto(sahne(),pk,{m:c.toArray(),b:b.getSize(new T.Vector3()).length()/2,yw:.25,p:-.12}));}
return JSON.stringify(out);
// ---- portreler (ayrı çalıştırılır)
const CL=L.clipsFrom('Erkek'),{sadePoz:SP}=await import(location.origin+'/aliSade.js'),{kostumKare:KK}=await import(location.origin+'/kostum50.js');const out={};
const g={ben:true,pitch:0,ads:false,kapali:false,rl:-1,egil:0},r=new L.Rig('Elif',CL);r.giy({...L.prof.eq,kask:'',gozluk:'',maske:'',canta:'',aksesuar:'',kostum:'kralice',tac:'kelebek',kanat:'melek'},true);for(let i=0;i<150&&!r.kosM;i++)await new Promise(q=>setTimeout(q,100));await new Promise(q=>setTimeout(q,1800));
const adim=(n,ek={})=>{for(let q=0;q<n;q++)SP(r,{dt:1/60,g,yerde:true,comel:false,yatik:false,zemin:()=>0,ince:true,det:2,...ek});if(r.kosM)KK(r);r.root.updateMatrixWorld(true);};
r.attachWeapon('M416',false);r.holstered=true;r.silahGizli=true;r.curName='Idle';adim(90);if(r.weaponModel)r.weaponModel.visible=false;
const hb=r.anim?.kemik?.Head||r.model.getObjectByName('Head'),h=new T.Vector3();hb.getWorldPosition(h);
out.kralice=url(foto(sahne(),r.root,{m:[h.x,h.y+.02,h.z],b:.34,yw:-.42,p:.02,kirp:false,w:512,h:512}));
out.set=url(foto(sahne(),r.root,{m:[0,.95,0],b:1.1,yw:.3,p:.03,w:512,h:512,pay:.01}));
r.giy({...r.eq,kanat:''},true);await new Promise(q=>setTimeout(q,900));r.holstered=false;r.curName='Rifle_Hold';adim(60);r.curName='Dans_Kelebek';adim(Math.round(7.2*60));
out.kalp=url(foto(sahne(),r.root,{m:[0,.95,0],b:1.1,yw:.2,p:.03,w:512,h:512,pay:.02}));
return JSON.stringify(out);
