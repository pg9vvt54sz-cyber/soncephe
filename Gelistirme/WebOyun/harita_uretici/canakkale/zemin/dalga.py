# Döşenebilir deniz dalgası (kendi üretimimiz): rüzgâr dalgası tayfı -> yükseklik + eğim. RG = eğim, B = yükseklik
import numpy as np, os
from PIL import Image
n=256; L=1.0; rs=np.random.default_rng(52); k=np.fft.fftfreq(n,1/n); kx,ky=np.meshgrid(k,k); K=np.hypot(kx,ky); K[0,0]=1
w=np.array([.86,.5]); c=(kx*w[0]+ky*w[1])/K; P=np.exp(-(3.2/K)**2)/K**3.3*(np.abs(c)**1.6*.85+.15)*(K<70); P[0,0]=0
f=(rs.normal(size=(n,n))+1j*rs.normal(size=(n,n)))*np.sqrt(P); h=np.fft.ifft2(f).real; h/=h.std()
h=h+.18*(h*h-1) # tepeler sivri
gx=(np.roll(h,-1,1)-np.roll(h,1,1)); gy=(np.roll(h,-1,0)-np.roll(h,1,0)); s=max(np.percentile(abs(gx),99.7),np.percentile(abs(gy),99.7))
I=np.dstack([np.clip(gx/s,-1,1)*.5+.5,np.clip(gy/s,-1,1)*.5+.5,np.clip(h/3.4,-1,1)*.5+.5]); f='/tmp/claude-0/s/063057783081/scratchpad/v53/zemin/cikti/z52_dalga.webp'
Image.fromarray((I*255).round().astype(np.uint8)).save(f,quality=92,method=6); print(os.path.getsize(f))
