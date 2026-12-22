# el + silah önizleme (yumuşak ışıklı z-tampon)
import numpy as np
from PIL import Image
def raster(ms,bak,yuk,c,k,w,h):
    d=np.asarray(bak,float); d/=np.linalg.norm(d); sg=np.cross(d,yuk); sg/=np.linalg.norm(sg); u=np.cross(sg,d); Z=np.full((h,w),1e9); C=np.zeros((h,w,3))+[26,30,38]; L=np.array(-d*.6+u*.7-sg*.35); L/=np.linalg.norm(L)
    for V,F,col in ms:
        q=V-c; X=q@sg*k+w/2; Y=h/2-q@u*k; D=q@d; T=V[F]; n=np.cross(T[:,1]-T[:,0],T[:,2]-T[:,0]); n/=np.linalg.norm(n,axis=1,keepdims=True)+1e-15; s=.32+.68*np.abs(n@L)
        for t,(a,b,e) in enumerate(F):
            x=X[[a,b,e]]; y=Y[[a,b,e]]; x0,x1=int(max(x.min(),0)),int(min(x.max()+1,w-1)); y0,y1=int(max(y.min(),0)),int(min(y.max()+1,h-1))
            if x1<x0 or y1<y0: continue
            A=(x[1]-x[0])*(y[2]-y[0])-(x[2]-x[0])*(y[1]-y[0])
            if abs(A)<1e-9: continue
            gx,gy=np.meshgrid(np.arange(x0,x1+1),np.arange(y0,y1+1)); l1=((gx-x[0])*(y[2]-y[0])-(x[2]-x[0])*(gy-y[0]))/A; l2=((x[1]-x[0])*(gy-y[0])-(gx-x[0])*(y[1]-y[0]))/A
            m=(l1>=-1e-6)&(l2>=-1e-6)&(l1+l2<=1+1e-6); z=D[a]+l1*(D[b]-D[a])+l2*(D[e]-D[a]); S=Z[y0:y1+1,x0:x1+1]; m&=z<S; S[m]=z[m]; C[y0:y1+1,x0:x1+1][m]=np.array(col)*s[t]
    return Image.fromarray(C.clip(0,255).astype('uint8'))
def dort(ms,c,k=1500,w=420,h=400):
    W=Image.new('RGB',(w*4,h)); 
    for i,(b,u) in enumerate([((1,0,.0),(0,1,0)),((-1,0,0),(0,1,0)),((0.0,-.25,-1),(0,1,0)),((-.3,1,.2),(0,0,1))]): W.paste(raster(ms,b,u,c,k,w,h),(i*w,0))
    return W
