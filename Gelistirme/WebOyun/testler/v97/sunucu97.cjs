// (97) sunucunun dikey denetimi dalış konumlarını kabul ediyor mu? node sunucu97.cjs
const path=require('path'),K=path.resolve(__dirname,'../../../../sunucu'),DN=require(K+'/denetim.js'),B=require(K+'/harita.js');
(async()=>{await B.araziHazir;const H=B.haritaAl('ada');let red=0,n=0,kot=0;
for(const [x,z] of [[1500,60],[1700,60],[-1850,0],[0,1900],[60,-1900]]){const u={durum:3,x,y:-.34,z,durus:0};let t=0,y=-.34;const git=(h,ad)=>{const y2=ad;while(h<0?y>y2:y<y2){y+=h*.1;t+=.1;n++;const yy=Math.round(y*20)/20;if(DN.dikey(H,u,x,yy,z,yy-u.y,.1,false))red++;else u.y=yy;}};for(let i=0;i<6;i++){git(-1.35,-5.62);git(1.7,-.34);git(-2.5,-4.64);git(2.5,-.34);}if(!DN.dikey(H,{durum:3,y:-5,x,z},x,-9,z,-4,.1,false))kot++;}
console.log(red||kot?'KALDI':'GEÇTİ','sunucu dalış konumları',n,'konum, ret',red,'| -9 m hâlâ reddediliyor',kot===0);process.exit(red||kot?1:0);})();
