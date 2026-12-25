// 1. şahıs modları: puan, sıra, Fatih ayrı; eski kayıt korunur
const V='/home/user/SonCephe_VPS/sunucu/',fs=require('fs'),D='/tmp/claude-0/s/063057783081/scratchpad/v56/veri_rank86';fs.rmSync(D,{recursive:true,force:true});fs.mkdirSync(D+'/hesap',{recursive:true});
const {Rank,modKn}=require(V+'rank.js'),{Hesaplar}=require(V+'hesap.js');let n=0,h=0;const T=(a,v,e='')=>{n++;if(!v)h++;console.log(v?'GEÇTİ':'**KALDI',a,v?'':JSON.stringify(e)?.slice(0,300));};
const mac=o=>({place:1,won:true,takim:13,boy:4,kills:6,gk:4,gd:500,dmg:900,surv:1200,kal:0,g:30,b:22,dusman:28,xp:100,z:0,ol:[],...o});
process.env.FATIH_SAY='2';let H=new Hesaplar(D),R=H.rk=new Rank(D,{H,bildir(){}});
const kur=(i,m)=>{const a={ad:'O'+i,uid:'u'+i,gid:String(300000000+i),hash:'g',prof:{name:'O'+i,kp:0},t:Date.now()};if(m){R.al(a);for(const k in m)a.rank.m[k]={...a.rank.m[k],kp:m[k],mac:5};}H.gid.set(a.gid,a);H.ad?.set?.(a.ad.toLowerCase(),a);return a;};
// eski kayıt: yalnız üç mod
const e=kur(1,{tekli:900,ikili:6000,manga:2000});for(const k of['tekli1','ikili1','manga1'])delete e.rank.m[k];const once=JSON.stringify(e.rank.m);R.al(e);T('eski puanlar aynen durur',['tekli','ikili','manga'].every(k=>JSON.stringify(e.rank.m[k])===JSON.stringify(JSON.parse(once)[k])));T('1. şahıs 0 puandan başlar',['tekli1','ikili1','manga1'].every(k=>e.rank.m[k].kp===0));
const s3=mac({boy:2}),m0=e.rank.m.ikili.kp;R.mac(e,s3);T('3. şahıs maçı yalnız 3. şahsa yazar',e.rank.m.ikili.kp!==m0&&e.rank.m.ikili1.mac===0&&s3.rm==='ikili',s3);
const s1=mac({boy:2,fp:1}),x=e.rank.m.ikili.kp;R.mac(e,s1);T('1. şahıs maçı yalnız 1. şahsa yazar',e.rank.m.ikili1.kp>0&&e.rank.m.ikili.kp===x&&s1.rm==='ikili1',s1);
const b=kur(2,{ikili1:7000}),c=kur(3,{ikili1:6500}),d=kur(4,{ikili1:6400,ikili:6900});for(const a of[e,b,c,d])R.aday(a);R.kirli=true;R.tara();
T('Fatih 1. şahısta ayrı',modKn(b.rank.m.ikili1)===100&&modKn(c.rank.m.ikili1)===100&&modKn(d.rank.m.ikili1)!==100,[b,c,d].map(a=>modKn(a.rank.m.ikili1)));T('Fatih 3. şahısta ayrı',modKn(d.rank.m.ikili)===100&&modKn(e.rank.m.ikili)===100&&modKn(b.rank.m.ikili)!==100);
const sor=(a,m)=>{let r;const c={gid:a.gid,hs:a,hesap:a,son:{}};const ack=(ok,k,y,v)=>r=v;R.mesaj.length;try{r=R.genel&&m.mod.startsWith('genel')?R.genel(a,m.mod==='genel1'):null;}catch(x){r={hata:x.message};}return r;};
const g=sor(e,{mod:'genel'}),g1=sor(e,{mod:'genel1'});T('genel sıralama ayrı',g.L.every(o=>!/1$/.test(o.md))&&g1.L.every(o=>/1$/.test(o.md))&&g.L[0].g===d.gid&&g1.L[0].g===b.gid,[g.L,g1.L]);
T('özet altı mod verir',Object.keys(R.ozet(e).m).length===6,Object.keys(R.ozet(e).m));
H.yaz(true);R.kapat();clearInterval(H.zar);H=new Hesaplar(D);R=H.rk=new Rank(D,{H,bildir(){}});const q=H.gid.get(b.gid);T('yeniden açılınca kalır',q?.rank?.m.ikili1.kp===7000||!q,q?.rank);
console.log(`${n-h}/${n}`);process.exit(h?1:0);
