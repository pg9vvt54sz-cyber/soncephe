# silah sesleri: her silaha 3 ayrı gerçek atış. Katmanlar aynı silah sınıfının kayıtları: yakın atış (patlama) + yakın atışın tiz çıtırtısı + orta/uzak atıştan açık hava kuyruğu.
import subprocess,numpy as np,glob,os,json
from scipy.signal import butter,sosfilt,sosfiltfilt
D='/tmp/claude-0/s/063057783081/scratchpad/'; SR=44100; A=json.load(open(D+'v50/atis.json'))
F={os.path.basename(f)[:-4]:f for d in('sesler_gercek/ham/ffsl/','sesler_gercek/ham/ffsl_prep/','v23/ses/ham/','v23/ses/ham2/') for f in glob.glob(D+d+'*.wav')}; X={}
def oku(k):
    if k not in X: X[k]=np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',F[k],'-ac','1','-ar',str(SR),'-f','f32le','-'],capture_output=True).stdout,np.float32).astype(np.float64)
    return X[k]
def al(k,i,sn,hiz=1.):
    x=oku(k); L=A[k]; t=L[i%len(L)][0]; a=int(t*SR); w=np.abs(x[max(0,a-900):a+2600]); b=max(0,a-900)+int(np.argmax(w>w.max()*.18))-90; b=max(0,b); son=int(L[i%len(L)+1][0]*SR)-2000 if i%len(L)+1<len(L) else len(x); y=x[b:min(son,b+int(sn*SR*hiz)+2)]; t=np.arange(0,len(y)-1,hiz); y=np.interp(t,np.arange(len(y)),y); y[:60]*=np.linspace(0,1,60); return y/np.abs(y).max()
def sz(y,tur,f,n=2): return sosfilt(butter(n,f,tur,fs=SR,output='sos'),y)
def zarf(y,ata,bir): n=len(y); t=np.arange(n)/SR; return y*np.exp(-np.maximum(0,t-ata)/bir)
def kat(L,sn):
    n=int(sn*SR); o=np.zeros(n)
    for y,g,ge in L: d=int(ge*SR); m=min(n-d,len(y)); o[d:d+m]+=y[:m]*g
    return o
def bitir(ad,o,kbps=112):
    n=len(o); o=sz(o,'highpass',38); k=int(n*.5); o[-k:]*=(np.cos(np.linspace(0,np.pi,k))*.5+.5); o/=np.abs(o).max()
    o=np.tanh(o*2.1)/np.tanh(2.1); e=np.sqrt(np.convolve(o*o,np.ones(600)/600,'same')); o=o*np.minimum(1.9,(.16/np.maximum(e,.02))**.28); o/=np.abs(o).max(); o*=.93
    p=D+'web/site/s/'+ad+'.mp3'; subprocess.run(['ffmpeg','-v','error','-y','-f','f32le','-ar',str(SR),'-ac','1','-i','-','-b:a',f'{kbps}k',p],input=o.astype(np.float32).tobytes(),check=True); r=lambda a,b:20*np.log10(np.sqrt((o[int(a*SR):int(b*SR)]**2).mean())+1e-9)
    print(f'{ad:16s} {n/SR:.2f}s {os.path.getsize(p)//1024}KB  ilk80ms {r(0,.08):.1f}  0.3-0.5s {r(.3,.5):.1f}  0.8-1.0s {r(.8,1.0) if n>SR else -99:.1f}')
# açık arazi yankısı: birkaç seyrek yansıma (bina/tepe) + giderek koyulaşan dağınık kuyruk; atışın kendisiyle çarpılır (evrişim)
def yanki(y,sn,tohum):
    R=np.random.default_rng(tohum); n=int(sn*SR); t=np.arange(n)/SR; h=np.zeros(n); g=R.standard_normal(n)
    for f0,f1,tau,sv in ((250,900,.42,1.),(900,2600,.26,.8),(2600,6500,.13,.45)): h+=sosfilt(butter(2,(f0,f1),'bandpass',fs=SR,output='sos'),g)*np.exp(-t/tau)*sv
    h*=np.clip((t-.012)/.05,0,1); h/=np.sqrt((h*h).sum())
    for d,s in zip((.055,.098,.171,.262,.385),(.5,.42,.36,.25,.16)): i=int((d*R.uniform(.9,1.1))*SR); h[i:i+40]+=np.hanning(40)*s/9
    o=np.fft.irfft(np.fft.rfft(y,2*n)*np.fft.rfft(h,2*n))[:n]; return o/np.abs(o).max()
# ad: yakın kayıtlar [(dosya, sıra)] , kuyruk kaydı, hız, bas, tiz, süre, kuyruk düzeyi
def silah(ad,Y,K,hiz,bas,tiz,sn,kuy,dip=95):
    for v,(k,i) in enumerate(Y):
        h=hiz*(1+(-.012,.0,.014)[v%3]); y=al(k,i,sn,h); kk,ki=K[v%len(K)]; t=al(kk,ki,sn,h*.96); g=sz(y,'lowpass',dip,3); g/=np.abs(g).max()
        o=kat([(zarf(y,.05,.42),1,0),(sz(zarf(y,.004,.03),'highpass',3200),tiz,0),(zarf(g,.05,.16),bas,.001),(sz(t,'lowpass',5200),kuy,.016),(yanki(sz(y,'lowpass',7000),sn,v*7+len(ad)),kuy*.36,.004)],sn); bitir(ad if v==0 else f'{ad}_{v+1}',o)
silah('ates_m416',[('D_32',0),('D_31',1),('D_32',1)],[('D_24',0),('D_24',1),('D_23',0)],1.0,.55,.5,1.15,.34)
silah('ates_m16',[('D_31',0),('D_31',2),('D_30',0)],[('D_23',0),('D_23',1),('D_24',1)],1.06,.4,.7,1.1,.32)
silah('ates_aug',[('D_31',1),('D_32',0),('D_30',1)],[('D_25',0),('D_24',0),('D_25',1)],.97,.7,.45,1.15,.3)
silah('ates_akm',[('C_28',0),('C_25',1),('C_28',2)],[('C_31P',0),('C_31P',1),('C_31P',0)],1.0,.8,.35,1.25,.4,110)
silah('ates_groza',[('C_25',2),('C_28',3),('C_25',4)],[('C_31P',1),('C_31P',0),('C_31P',1)],.88,1.0,.2,1.2,.34,120)
silah('ates_makineli',[('M_21',0),('M_21',2),('M_19',1)],[('N_28',1),('C_31P',0),('N_28',0)],1.05,.7,.4,1.15,.34,105)
silah('ates_keskin',[('W_27',0),('W_29',0)],[('W_28',0),('W_28',1)],1.0,.75,.45,1.9,.5,90)
silah('ates_awm',[('B_24',0),('W_26',0)],[('W_28',1),('W_28',0)],.82,1.1,.4,2.2,.6,80)
silah('ates_pompali',[('O_21P',0),('O_21P',1)],[('N_28',0),('N_28',1)],.95,1.0,.3,1.4,.42,95)
silah('ates_tabanca',[('X_39P',1),('X_39P',0),('X_39P',2)],[('X_41',0),('X_41',1),('X_41',2)],1.0,.5,.45,.95,.28,130)
# VZ61: ham kaydı elde yok; önceki gerçek kayıt + yankı, üç ayrı hız
v0=np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',D+'v50/yedek/s/ates_vz61.mp3','-ac','1','-ar',str(SR),'-f','f32le','-'],capture_output=True).stdout,np.float32).astype(float); v0=v0[int(np.argmax(np.abs(v0)>.2))-60 if np.argmax(np.abs(v0)>.2)>60 else 0:]
for v,h in enumerate((1.,.965,1.035)):
    y=np.interp(np.arange(0,len(v0)-1,h),np.arange(len(v0)),v0); g=sz(y,'lowpass',140,3); g/=np.abs(g).max(); bitir('ates_vz61'+('' if not v else f'_{v+1}'),kat([(y/np.abs(y).max(),1,0),(zarf(g,.04,.12),.35,.001),(yanki(sz(y,'lowpass',7000),.8,v+90),.1,.004)],.8))
