const {chromium}=require('playwright'),fs=require('fs');(async()=>{const b=await chromium.launch();const p=await b.newPage();p.on('pageerror',e=>console.log('HATA',e.message));p.on('console',m=>m.type()==='error'&&console.log(m.text().slice(0,200)));
await p.goto('http://127.0.0.1:8765/olcum.html');await p.waitForFunction('window.ok');fs.mkdirSync('geo',{recursive:true});
for(const n of ['AKM','M416','M1911','M16','KSR29','R870','M60','VZ61','Bicak','ElBombasi']){const r=await p.evaluate(n=>window.silah(n),n);fs.writeFileSync('geo/'+n+'.json',JSON.stringify(r));console.log(n,r.I.length/3,JSON.stringify(r.G));}
for(const n of ['Erkek','Askim','Tererist']){const r=await p.evaluate(n=>window.kar(n),n);fs.writeFileSync('geo/'+n+'.json',JSON.stringify(r));console.log(n,r.P.length/3,r.I.length/3,r.B.length);}
await b.close();})();
