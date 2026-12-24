import subprocess,numpy as np,os
from scipy.signal import butter,sosfilt
D='/tmp/claude-0/s/063057783081/scratchpad/'; SR=44100; O=D+'v50/oga/'
def oku(f): return np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',f,'-ac','1','-ar',str(SR),'-f','f32le','-'],capture_output=True).stdout,np.float32).astype(float)
def sz(y,t,f,n=2): return sosfilt(butter(n,f,t,fs=SR,output='sos'),y)
def yaz(ad,o,kb=80): p=D+'web/site/s/'+ad+'.mp3'; subprocess.run(['ffmpeg','-v','error','-y','-f','f32le','-ar',str(SR),'-ac','1','-i','-','-b:a',f'{kb}k',p],input=o.astype(np.float32).tobytes(),check=True); print(ad,round(len(o)/SR,2),os.path.getsize(p)//1024,'KB rms',round(20*np.log10(np.sqrt((o*o).mean())),1),'tepe',round(np.abs(o).max(),2))
def dongu(y,k): w=np.sqrt(np.linspace(0,1,k)); o=y[:-k].copy(); o[:k]=y[:k]*w+y[-k:]*w[::-1]; return o
# gaz: kısa döngü, hafif devir oynamasıyla uzatılır (tekrar duyulmasın), doyurma + egzoz bası
a=oku(O+'loop_0.wav'); n=int(3.4*SR); t=np.arange(n)/SR; f=1+.012*np.sin(2*np.pi*.31*t+.4)+.007*np.sin(2*np.pi*1.7*t); ph=np.cumsum(f)%(len(a)-1500); c=np.arange(len(a)-1500); b=a[:len(a)-1500].copy(); w=np.sqrt(np.linspace(0,1,1500)); b[:1500]=b[:1500]*w+a[len(a)-1500:]*w[::-1]
y=np.interp(ph,np.arange(len(b)+1),np.append(b,b[0])); y/=np.abs(y).max(); y=np.tanh(sz(y,'highpass',45)*2.6); y=y+sz(y,'lowpass',160)*1.1; y=sz(y,'lowpass',5200); y=dongu(y,int(.25*SR)); yaz('araba_gaz',y/np.abs(y).max()*.6)
# marş
m=oku(O+'engine_start_up_01.wav'); m=sz(m,'highpass',50); m[-6000:]*=np.linspace(1,0,6000); yaz('arac_mars',m/np.abs(m).max()*.85)
# yol + rüzgâr döngüsü ve turbo: gürültüden (kendi üretimimiz)
R=np.random.default_rng(5); g=R.standard_normal(int(4.3*SR)); y=sz(g,'bandpass',(70,420))*1.6+sz(g,'bandpass',(900,3200))*.35; y*=1+.12*np.convolve(R.standard_normal(len(y)),np.ones(4000)/63,'same'); y=dongu(y,int(.4*SR)); yaz('yol_ses',y/np.abs(y).max()*.6,64)
n=int(1.5*SR); t=np.arange(n)/SR; fr=900+5200*(1-np.exp(-t/.38)); F=np.cumsum(fr)/SR*2*np.pi; isl=(np.sin(F)+.35*np.sin(F*1.503)+.2*np.sin(F*2.01))*np.clip(t/.25,0,1)*np.exp(-np.maximum(0,t-.75)/.22)*.16; g=R.standard_normal(n); hv=sz(g,'bandpass',(500,5200))*np.clip(t/.35,0,1)*np.exp(-np.maximum(0,t-.6)/.3)*.32; bf=np.where(t>1.0,sz(R.standard_normal(n),'highpass',2200)*np.exp(-np.maximum(0,t-1.0)/.09)*.35,0); y=isl+hv+bf; y[-3000:]*=np.linspace(1,0,3000); yaz('turbo',y/np.abs(y).max()*.7)
