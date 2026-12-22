// Sunucu bozuk çerçeve ve beklenmeyen verilerle ayakta kalıyor mu?
const {spawn}=require('child_process'),net=require('net'),crypto=require('crypto'),fs=require('fs'),V=process.env.V||'/home/user/SonCephe_VPS/sunucu';
(async()=>{const d=fs.mkdtempSync('/tmp/claude-0/s/063057783081/scratchpad/v25/veri-');const s=spawn('node',['server.js'],{cwd:V,env:{...process.env,PORT:8461,HOST:'127.0.0.1',VERI:d,DATA_DIR:d}});let out='',cik=null;s.stdout.on('data',x=>out+=x);s.stderr.on('data',x=>out+=x);s.on('exit',c=>cik=c);await new Promise(r=>setTimeout(r,2500));
const ham=(cerceve)=>new Promise(r=>{const k=net.connect(8461,'127.0.0.1',()=>k.write('GET /ws HTTP/1.1\r\nHost: x\r\nUpgrade: websocket\r\nConnection: Upgrade\r\nSec-WebSocket-Key: '+crypto.randomBytes(16).toString('base64')+'\r\nSec-WebSocket-Version: 13\r\n\r\n'));k.once('data',()=>{k.write(cerceve);setTimeout(()=>{k.destroy();r()},400)});k.on('error',()=>{})});
await ham(Buffer.from([0xf1,0x80,0,0,0,0]));console.log('bozuk cerceve sonrasi cikis:',cik,out.split('\n').filter(l=>/Error|hata/i.test(l)).slice(0,2).join(' | ').slice(0,200));
if(cik===null){const h=Buffer.alloc(14);h[0]=0x82;h[1]=0xff;h.writeUInt32BE(0,2);h.writeUInt32BE(50e6,6);await ham(h);console.log('dev paket sonrasi cikis:',cik)}
s.kill();process.exit()})();
