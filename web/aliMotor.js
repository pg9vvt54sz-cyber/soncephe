// Giriş geometrisi: hh-hang/three-player-controller, MobileControls.ts (MIT).
// Copyright (c) 2026 屈航 — lisans metni dosya sonunda.
const ayar=Object.freeze({olu:.08,egri:1.08,don:29,ivme:19,fren:26});
export function aliMotoru() {
 const j={x:0,y:0,L:0};
 return {
  sifirla(){j.x=j.y=j.L=0},
  oku(x,y){
   const d=Math.hypot(x,y);
   if(d<=ayar.olu){this.sifirla();return j}
   const r=ayar.olu+(1-ayar.olu)*Math.pow((Math.min(1,d)-ayar.olu)/(1-ayar.olu),ayar.egri);
   j.x=x*r/d;j.y=y*r/d;j.L=r;return j;
  },
  tempo(l,olu){return Math.max(0,Math.min(1,(l-olu)/(.8-olu)))},
  yuru(p,x,y,v,dt){
   const a=p.yon||={x:0,y:1}, d=Math.hypot(x,y), h=p.hiz||0;
   if(d && v>0){
    x/=d;y/=d;
    // Ters girişte keyfi bir yarım daire çizme.
    const q=a.x*x+a.y*y;
    const k=h<.25||q<-.94?1:1-Math.exp(-dt*ayar.don);
    a.x+=(x-a.x)*k;a.y+=(y-a.y)*k;
    const m=Math.hypot(a.x,a.y)||1;a.x/=m;a.y/=m;
   }
   p.hiz=h+(v-h)*(1-Math.exp(-dt*(v>h?ayar.ivme:ayar.fren)));
   return p;
  }
 };
}
const yonler=['F','FL','L','BL','B','BR','R','FR'];
export function yonSec(r,x,z){
 if(Math.hypot(x,z)<1e-5)return yonler[r.sonYon||0];
 const a=Math.atan2(x,z)-r.root.rotation.y;
 const b=r.sonYon, delta=a-(b||0)*Math.PI/4;
 if(b==null || Math.abs(Math.atan2(Math.sin(delta),Math.cos(delta)))>Math.PI/8+.06)
  r.sonYon=(Math.round(a*4/Math.PI)+16)%8;
 return yonler[r.sonYon];
}
export function hareketSec(r,n,v,yon){
 const e=r.a62;
 if(n.startsWith('Crouch_Walk'))return 'Ali_Crouch_Walk_'+yon;
 e.kos=v>(e.kos ? 1.85 : 2.15);
 const hizli=n==='Rifle_Sprint'||n==='Sprint_F';
 const ad='Ali_'+(hizli?'Depar':e.kos?'Kos':'Yuru')+'_'+yon;
 return ad;
}
/*
MIT License

Copyright (c) 2026 屈航

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in
all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
THE SOFTWARE.
*/
