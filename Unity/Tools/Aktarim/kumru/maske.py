import numpy as np,sys
from PIL import Image,ImageFilter
from scipy.sparse import coo_matrix,diags; from scipy.sparse.csgraph import connected_components as cc
D=np.load(sys.argv[1]); P,U,LV,T=[D[k] for k in('P','U','LV','T')]; W=D['W']; ad=list(D['ad'])
im0=Image.open(sys.argv[2]).convert('RGB'); im=np.asarray(im0.filter(ImageFilter.GaussianBlur(3))).astype(float)/255; h=im.shape[0]
_,ix=np.unique(P.round(5),axis=0,return_inverse=True); ix=ix.ravel(); n=ix.max()+1; t=ix[LV[T]]; Q=np.zeros((n,3)); Q[ix]=P
# üçgen rengi: 7 noktadan ortalama
B=np.array([[1/3,1/3,1/3],[.6,.2,.2],[.2,.6,.2],[.2,.2,.6],[.45,.45,.1],[.1,.45,.45],[.45,.1,.45]]); c=np.zeros((len(T),3))
for b in B: u=(U[T]*b[None,:,None]).sum(1)%1; c+=im[np.minimum(((1-u[:,1])*h).astype(int),h-1),np.minimum((u[:,0]*h).astype(int),h-1)]/len(B)
r,g,bl=c.T; A=np.linalg.norm(np.cross(Q[t[:,1]]-Q[t[:,0]],Q[t[:,2]]-Q[t[:,0]]),axis=1); O=Q[t].mean(1)
kah=(r-g)/np.maximum(r,.03); l=c@[.3,.59,.11]; ye=(g-bl)/np.maximum(g,.03)
# puan: kahverengi/siyah saç + , haki - , parlak ten -
s=np.clip((kah-.135)/.05,-1,1); s=np.where(l<.10,np.maximum(s,.15),s); s=np.where((kah>.25)&(l>.42),-1.,s)
x,y,z=np.abs(O[:,0]),O[:,1],O[:,2]
# yalnız saçın bulunabileceği yer
yer=(y>.585)&(x<.17)&((y>.80)|(z<-.02))&~((y<.80)&(z>-.045)&(x<.09)); s=np.where(yer,s,-3)
s=np.where((y>.955),3,s); s=np.where((z>.035)&(x<.055)&(y<.95)&(y>.80),-3,s)   # tepe saç, yüz ten
s=np.where((z<-.085)&(y>.62)&(x<.13),3,s)                                        # sırttan taşan her şey saç
e=coo_matrix((np.ones(6*len(t)),(np.r_[t[:,0],t[:,1],t[:,2],t[:,1],t[:,2],t[:,0]],np.r_[t[:,1],t[:,2],t[:,0],t[:,0],t[:,1],t[:,2]])),(n,n)).tocsr(); e.data[:]=1
v=np.zeros(n); a=np.zeros(n)
for k in range(3): np.add.at(v,t[:,k],s*A); np.add.at(a,t[:,k],A)
v/=np.maximum(a,1e-12); dg=np.asarray(e.sum(1)).ravel(); N=diags(1/dg)@e; v0=v.copy()
for _ in range(14): v=.45*v0+.55*(N@v)
m=v>0
# en büyük parça kalır; içindeki delikler dolar
def enb(m,az=0):
    i=np.where(m)[0]; _,g=cc(e[i][:,i],False); s=np.bincount(g); y=np.zeros(n,bool); y[i[np.isin(g,np.where(s>=(s.max() if not az else az))[0])]]=True; return y
m=enb(m); m=~enb(~m,160); m=enb(m)
print('saç noktası',m.sum(),'üçgen',(m[t].sum(1)>=2).sum(),'kutu',Q[m].min(0).round(3),Q[m].max(0).round(3))
np.save(sys.argv[3],m[ix])
