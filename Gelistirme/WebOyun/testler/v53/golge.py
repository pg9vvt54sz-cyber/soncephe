import sys, numpy as np
from PIL import Image
H=np.fromfile(sys.argv[1],dtype=np.float32).reshape(1001,1001); gz,gx=np.gradient(H,8); n=1/np.sqrt(1+gx*gx*4+gz*gz*4); s=np.clip((gx*1.24+gz*.9+.64)*n,0,1.3)[...,None]; t=np.clip(H/120,0,1)[...,None]; c=(np.array([170,126,84])*(1-t)+np.array([236,214,170])*t)*(.4+.85*s); w=(H<0)[...,None]; c=np.where(w,[60,110,130],c); Image.fromarray(np.clip(c,0,255).astype(np.uint8)).save(sys.argv[2],quality=88)
