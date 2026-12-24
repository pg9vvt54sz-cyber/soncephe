import numpy as np, sys
from PIL import Image
S='/tmp/claude-0/s/063057783081/scratchpad/v53/'
h=np.fromfile(S+'P/tmp/h.f32',np.float32).reshape(1001,1001); gx=np.gradient(h,2.0,axis=1); gz=np.gradient(h,2.0,axis=0)
n=1/np.sqrt(gx*gx+gz*gz+1); L=np.clip((-gx*-.55-gz*-.55+.63)*n,0,1); t=np.clip(h/65,0,1)[...,None]
c=(1-t)*np.array([150,122,86])+t*np.array([205,180,140]); eg=np.hypot(gx,gz); c=np.where((eg>.75)[...,None],np.array([214,200,176]),c)*(.35+.8*L[...,None]); d=np.clip(-h/16,0,1)[...,None]
c=np.where((h<=0)[...,None],(1-d)*np.array([74,128,134])+d*np.array([38,84,112]),c)
for y in (15,30,45,60): 
    m=(h>=y); k=m^np.roll(m,1,0)|m^np.roll(m,1,1); c[k]*=.72
Image.fromarray(np.clip(c,0,255).astype(np.uint8)).save(S+'g/P_kiyi2.jpg',quality=90)
