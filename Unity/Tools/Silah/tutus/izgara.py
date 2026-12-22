import json,numpy as np,sys
from PIL import Image,ImageDraw
def ciz(n,W,ox,oy,w,h,k):
    r=json.load(open(f'geo/{n}.json')); P=np.array(r['P']).reshape(-1,3); I=np.array(r['I']).reshape(-1,3); lo,hi=P.min(0),P.max(0); D=ImageDraw.Draw(W)
    A=P[I]; nn=np.cross(A[:,1]-A[:,0],A[:,2]-A[:,0]); nn/=np.linalg.norm(nn,axis=1,keepdims=True)+1e-12
    X=lambda z:ox+30+(z-lo[2])*k; Y=lambda y:oy+h-22-(y-lo[1])*k
    par=np.zeros(len(I),int)
    for gi,(a,b,c) in enumerate(r['G']): par[b:c]=1 if 'Sarjor' in a or 'Magaz' in a else 2 if 'Pompa' in a else 0
    for t in np.argsort(-A[:,:,0].mean(1)):   # -X (sağ yan) bakışı
        g=int(60+170*abs(nn[t]@np.array([-.75,.6,.25]))); c=[(g,g,g),(g,g//2,g//3),(g//3,g,g//2)][par[t]]; D.polygon([(X(v[2]),Y(v[1])) for v in A[t]],fill=c)
    for z in np.arange(np.ceil(lo[2]*50)/50,hi[2]+.001,.02):
        D.line([X(z),oy+4,X(z),oy+h-20],fill=(70,110,160) if round(z*100)%10 else (230,200,60)); 
        if round(z*100)%10==0 or k>1500: D.text((X(z)-8,oy+h-18),f'{z*100:.0f}',fill='white')
    for y in np.arange(np.ceil(lo[1]*50)/50,hi[1]+.001,.02):
        D.line([ox+26,Y(y),X(hi[2]),Y(y)],fill=(70,110,160) if round(y*100)%10 else (230,200,60)); D.text((ox+4,Y(y)-6),f'{y*100:.0f}',fill='white')
    D.text((ox+40,oy+4),f'{n}  x {lo[0]*100:.1f}..{hi[0]*100:.1f}',fill='yellow')
if __name__=='__main__':
    W=Image.new('RGB',(1900,1560),(24,28,34))
    for i,n in enumerate(['AKM','M416','M16','KSR29','R870','M60']): ciz(n,W,(i%2)*950,(i//2)*(520),950,510,[1000,960,900,780,780,800][i])
    W.save('iz1.png'); W=Image.new('RGB',(1500,900),(24,28,34))
    for i,(n,k) in enumerate([('M1911',2700),('VZ61',2150),('Bicak',2200),('ElBombasi',3200)]): ciz(n,W,(i%2)*750,(i//2)*450,750,440,k)
    W.save('iz2.png')
