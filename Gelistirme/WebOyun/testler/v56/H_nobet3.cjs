// karargâhı tutan 4 kişilik bot takımı, düşman uzakta: kulelere çıkıp nöbet tutuyorlar mı
process.env.HARITA_ISIT='1';process.env.MAC_ICERIDE='1';let s=require('fs').readFileSync(__dirname+'/K_tam.cjs','utf8');
s=s.replace("for (; n < 40000 && !M.bitti; n++) {",`{ for(;M.t<330;){T+=80;for(let j=bek.length-1;j>=0;j--)if(bek[j][0]<=T)bek.splice(j,1)[0][1]();u.durum=3;u.x=u.z=-900;M.adim(T);u.hp=100}
 M.hasar=()=>0; const k=M.kale, tk=M.takim.find(q=>q.id&&q.uye.length>=4&&q.uye.every(b=>b.bot&&b.al)).id; for(const b of M.birim)if(b.bot&&b.tk!==tk){b.x=-880;b.z=880+Math.random()*30;b.y=M.H.yer(b.x,b.z);b.silah=null} M.botG=1;
 k.d=2;k.sh=tk;k.taraf=new Set([tk]);const D=M.takim[tk].uye;D.forEach((b,i)=>Object.assign(b,{x:14+i*2,z:0,y:M.H.zemin(16,0,41),durum:3,hal:'devriye',git:null,yol:null,hedef:null}));
 const ku=M.H.SY.KULE.slice(0,12),KS=new Set();let kt=0,n=0;const mv=k.mevki.bind(k);k.mevki=b=>{const p=mv(b);b._p=p;return p};
 for(const [ad,h] of [['mac',M.H],['ham',M.H.SP?M.kale.duz:M.H],['harita',require('/home/user/SonCephe_VPS/sunucu/harita.js').haritaAl('canakkale')]]){let y=40.61,o='';for(let z=26.5;z<34;z+=.22){y=h.zemin(9.5,z,y);o+=y.toFixed(1)+' '}console.log('ZE',ad,o)} console.log('ZK',JSON.stringify(ku[6])); for(let i=0;i<3750;i++){T+=80;for(let j=bek.length-1;j>=0;j--)if(bek[j][0]<=T)bek.splice(j,1)[0][1]();k.d=2;k.sh=tk;k.taraf=new Set([tk]);for(const b of M.birim)if(b.bot&&b.tk!==tk){b.x=-880;b.z=880;b.hedef=null;b.git=null}M.adim(T);n++;for(const b of D)ku.forEach((q,j)=>{if(Math.hypot(b.x-q.ort[0],b.z-q.ort[1])<2.2&&Math.abs(b.y-q.y)<.6){kt++;KS.add(j)}});
 if(i%190===0)console.log((M.t|0),D.map(b=>[b.no,b.al?'':'ölü',b.hal,b.x.toFixed(0),b.y.toFixed(1),b.z.toFixed(0),b.git?b.git.tur+(b.git.kale?'K':'')+'>'+[b.git.x,b.git.y,b.git.z].map(v=>v?.toFixed(0)):'-',b.bekT?.toFixed(0),b.hedef?'H':''].join(' ')).join(' | '))}
 console.log('kulede ortalama',(kt/n).toFixed(2),'ayrı kule',KS.size);process.exit()}
 for (; n < 40000 && !M.bitti; n++) {`);
const M=new module.constructor(__dirname+'/K_tam.cjs',module);M.filename=__dirname+'/K_tam.cjs';M.paths=module.paths;M._compile(s,M.filename);
