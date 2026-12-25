import numpy as np, subprocess, wave
sr=16000; r=np.random.default_rng(71)
def bp(x,a,b):
    X=np.fft.rfft(x); q=np.fft.rfftfreq(len(x),1/sr); X=X/(1+(a/np.maximum(q,1))**4)/(1+(q/b)**4); y=np.fft.irfft(X,len(x)); return y/abs(y).max()
def yaz(ad,s):
    t=np.arange(len(s))/sr; s=s*np.minimum(1,t/.0008)*np.minimum(1,(t[-1]-t)/.15); s=s/abs(s).max()*.93; f=f'/tmp/claude-0/s/063057783081/scratchpad/v56/M/{ad}.wav'
    w=wave.open(f,'wb'); w.setnchannels(1); w.setsampwidth(2); w.setframerate(sr); w.writeframes((s*32767).astype('<i2').tobytes()); w.close()
    subprocess.run(['ffmpeg','-y','-loglevel','error','-i',f,'-b:a','48k',f'/tmp/claude-0/s/063057783081/scratchpad/web/site/s/{ad}.mp3'],check=True)
n=int(sr*2.6); t=np.arange(n)/sr; N=lambda:r.standard_normal(n)
f=34+88*np.exp(-t*13); bom=np.sin(2*np.pi*np.cumsum(f)/sr)*np.exp(-t*3.6)
cat=bp(N(),700,6000)*np.exp(-t*42); gov=bp(N(),60,700)*np.exp(-t*7.5); yanki=bp(N(),50,420)*np.exp(-t*1.7)*(1-np.exp(-t*9))
s=bom*1.1+cat*.85+gov*.9+yanki*.42
for d,g in [(.31,.20),(.58,.12)]:
    k=int(d*sr); e=np.zeros(n); e[k:]=(gov+bom*.5)[:-k]; s+=bp(e,50,500)*g
yaz('obus_at',np.tanh(s*1.5))
n=int(sr*.75); t=np.arange(n)/sr
def vur(t0,F,d,g):
    u=np.maximum(t-t0,0); a=(t>=t0)*g; return a*(sum(k*np.sin(2*np.pi*w*u+i)*np.exp(-u*d*(1+i*.35)) for i,(w,k) in enumerate(F))+.6*bp(r.standard_normal(n),900,5000)*np.exp(-u*85))
s=vur(.01,[(410,.5),(905,.35),(1530,.22),(2380,.12)],24,.6)+vur(.30,[(262,.7),(612,.5),(1180,.3),(1990,.16)],15,1)
su=(t>.04)*(t<.29); s+=su*bp(r.standard_normal(n),500,2600)*.16*np.sin(np.clip((t-.04)/.25,0,1)*np.pi)
yaz('obus_kama',np.tanh(s*1.2))
