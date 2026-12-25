import numpy as np, subprocess, wave
sr=44100; n=int(sr*.95); t=np.arange(n)/sr; r=np.random.default_rng(56)
f=58+95*np.exp(-t*26); thump=np.sin(2*np.pi*np.cumsum(f)/sr)*np.exp(-t*11)
def bp(x,a,b):
    X=np.fft.rfft(x); q=np.fft.rfftfreq(len(x),1/sr); X*=1/(1+(a/np.maximum(q,1))**4)/(1+(q/b)**4); return np.fft.irfft(X,len(x))
nz=r.standard_normal(n)
body=bp(nz,120,900)*np.exp(-t*17); body/=abs(body).max()
gaz=bp(nz[::-1],500,4200)*np.exp(-t*30)*(1-np.exp(-t*900)); gaz/=abs(gaz).max()
boru=sum(a*np.sin(2*np.pi*w*t+p)*np.exp(-t*d) for w,a,d,p in [(172,.55,13,0),(343,.42,15,.6),(517,.26,19,1.1),(1130,.07,24,.3)])
kuy=bp(r.standard_normal(n),90,520)*np.exp(-t*4.6)*(1-np.exp(-t*22)); kuy/=abs(kuy).max()
s=thump*1.0+body*.75+gaz*.42+boru*.55+kuy*.20
s=np.tanh(s*1.35); s*=np.minimum(1,t/.0008); s*=np.minimum(1,(t[-1]-t)/.12); s=s/abs(s).max()*.92
w=wave.open('/tmp/claude-0/s/063057783081/scratchpad/v56/M/tunk.wav','wb'); w.setnchannels(1); w.setsampwidth(2); w.setframerate(sr); w.writeframes((s*32767).astype('<i2').tobytes()); w.close()
