# yüz teninin doğrusal ortancası / sivil gövdenin ten ortancası → sivil61.js SKAR.ten
from oku import *
def ten(a,yuz):
    j,D=glb(a); pr=j['meshes'][0]['primitives'][0]; A={k:ac(j,D,v) for k,v in pr['attributes'].items()}; K,L=isk(j,D); P=A['POSITION']; uv=A['TEXCOORD_0']
    im=np.array(resim(j,D,j['materials'][0]['pbrMetallicRoughness']['baseColorTexture']['index']).convert('RGB').resize((1024,1024))).astype(float)/255
    if yuz: y=K['Head'][1]; s=(P[:,2]>K['Head'][2]+.035)&(np.abs(P[:,0])<.03)&(P[:,1]>y+.0)&(P[:,1]<y+.075)
    else: s=(np.abs(P[:,0])>.24)&(np.abs(P[:,0])<.36)&(P[:,1]>.6)
    c=im[(uv[s,1]%1*1023).astype(int),(uv[s,0]%1*1023).astype(int)]; c=c[(c[:,0]>.4)&(c[:,0]>c[:,2]*1.15)]**2.2; return np.median(c,0),len(c)
B={k:ten(a,False) for k,a in (('k','Elif'),('e','EskiCan'))}; print(B)
for a,t in dict(Can='e',Ali='e',Askim='k',Ahu='k',Aysun='k',Kumru='k').items(): f,n=ten(a,True); print(a,n,f.round(3),'ten',(f/B[t][0]).round(2).tolist())
