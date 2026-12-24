import numpy as np, sys
from PIL import Image
H=np.fromfile(sys.argv[1],dtype=np.float32).reshape(1001,1001)
gz,gx=np.gradient(H,8.0); n=1/np.sqrt(1+gx*gx+gz*gz); s=np.clip((gx*.62+gz*.45+.64)*n,0,1.3)
sl=np.hypot(gx,gz)
c=np.zeros(H.shape+(3,)); 
t=np.clip(H/120,0,1)[...,None]
c=np.array([176,140,98])*(1-t)+np.array([196,164,122])*t
k=np.clip((sl-.55)/.4,0,1)[...,None]; c=c*(1-k)+np.array([232,222,198])*k
c=c*(.35+.85*s[...,None]); w=H<0; d=np.clip(-H/14,0,1)[...,None]; c=np.where(w[...,None],np.array([70,140,150])*(1-d)+np.array([28,72,104])*d,c)
# eşyükselti
e=np.floor(H/20); m=(e!=np.roll(e,1,0))|(e!=np.roll(e,1,1)); c=np.where((m&~w)[...,None],c*.82,c)
Image.fromarray(np.clip(c,0,255).astype(np.uint8)).resize((1500,1500),Image.BICUBIC).save(sys.argv[2],quality=88)
