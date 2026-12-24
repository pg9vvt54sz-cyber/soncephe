# jet motoru sesi (kendi üretimimiz): dikişsiz 5 sn döngü
import numpy as np, wave, sys
r=44100; n=r*5; g=np.random.default_rng(7); f=np.fft.rfftfreq(n,1/r)
def gur(s): return np.fft.irfft(np.fft.rfft(g.standard_normal(n))*s,n)
a=gur(np.where(f>40,1,0)/np.maximum(f,60)**1.05*np.exp(-(f/900)**2)); b=gur(np.exp(-((f-1300)/900)**2)); a/=a.std(); b/=b.std()
t=np.arange(n)/r; m=1+.16*np.sin(2*np.pi*7*t)+.1*np.sin(2*np.pi*11*t+1)
x=.62*a*m+.16*b+.05*np.sin(2*np.pi*2650*t+2*np.sin(2*np.pi*t))+.025*np.sin(2*np.pi*3980*t+1.5*np.sin(4*np.pi*t)); x=np.tanh(x*.7)*.8
w=wave.open(sys.argv[1],'wb'); w.setnchannels(1); w.setsampwidth(2); w.setframerate(r); w.writeframes((x*32000).astype('<i2').tobytes())
