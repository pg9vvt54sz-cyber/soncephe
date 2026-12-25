import sys; from PIL import Image,ImageFilter; import numpy as np
b=sys.argv[1]; A,K,M=[np.asarray(Image.open(b+e+'.png').convert('RGB'),np.float32) for e in ('','_k','_m')]; n=int(A.shape[0]*(200+150)/1190); m=(M[...,:1]/255).clip(0,1); m[n:]=0; m[n-6:n]*=np.linspace(1,0,6)[:,None,None]
o=A*(1-m)+K*m; Image.fromarray(o.clip(0,255).astype('uint8')).save(b+'_son.png')
