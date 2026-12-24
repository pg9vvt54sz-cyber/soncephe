# silahların sesleri ayırt ediliyor mu: ağırlık merkezi (Hz), bas oranı, çiftler arası tayf uzaklığı
import subprocess,numpy as np
D='/tmp/claude-0/s/063057783081/scratchpad/web/site/s/'; N='m416 m16 aug m249 akm groza kar98 m24 awm uzi ump pompali tabanca'.split(); V={}
for a in N:
    x=np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',D+f'ates_{a}.mp3','-ac','1','-ar','44100','-f','f32le','-'],capture_output=True).stdout,np.float32).astype(float); s=np.abs(np.fft.rfft(x[:22050]*np.hanning(44100)[22050:]))**2; f=np.fft.rfftfreq(22050,1/44100); b=[s[(f>=lo)&(f<hi)].sum() for lo,hi in zip((40,90,180,360,720,1440,2900,5800),(90,180,360,720,1440,2900,5800,12000))]; b=10*np.log10(np.array(b)/sum(b)+1e-6); e=(x[:4410]**2).mean()**.5; k=(x[13230:22050]**2).mean()**.5; V[a]=np.r_[b,20*np.log10(k/e)]; print(f'{a:8s} merkez {(s*f).sum()/s.sum():6.0f} Hz  bas(<180) {10*np.log10(s[f<180].sum()/s.sum()):5.1f} dB  kuyruk {20*np.log10(k/e):5.1f} dB  süre {len(x)/44100:.2f}')
L=sorted((np.sqrt(((V[a]-V[b])**2).mean()),a,b) for i,a in enumerate(N) for b in N[i+1:]); print('en yakın çiftler:',[(round(d,1),a,b) for d,a,b in L[:6]])
