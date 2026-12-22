globalThis.window={};globalThis.navigator??={};const {kodla,coz}=await import('./sesm.mjs');
const d={p:0,i:0};let ep=0,sp=0,n=0;for(let k=0;k<50;k++){const f=new Float32Array(640).map((_,i)=>{const t=(k*640+i)/16000;return .3*Math.sin(2*Math.PI*220*t)+.12*Math.sin(2*Math.PI*900*t)});const u=kodla(f,d),g=coz(u);if(k>2)for(let i=0;i<640;i++){ep+=(f[i]-g[i])**2;sp+=f[i]**2}n+=u.length}
const snr=10*Math.log10(sp/ep);console.log(snr>20?'TAMAM':'HATA','ses kodlama SNR',snr.toFixed(1),'dB,',(n/2).toFixed(0),'bayt/sn');
