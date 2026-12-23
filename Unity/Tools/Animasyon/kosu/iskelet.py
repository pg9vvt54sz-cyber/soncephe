import json,base64,struct,numpy as np
def qmul(a,b): x1,y1,z1,w1=np.moveaxis(a,-1,0); x2,y2,z2,w2=np.moveaxis(b,-1,0); return np.stack([w1*x2+x1*w2+y1*z2-z1*y2,w1*y2-x1*z2+y1*w2+z1*x2,w1*z2+x1*y2-y1*x2+z1*w2,w1*w2-x1*x2-y1*y2-z1*z2],-1)
def qinv(q): return q*np.array([-1,-1,-1,1.])
def qrot(q,v): u=q[...,:3]; w=q[...,3:]; t=2*np.cross(u,v); return v+w*t+np.cross(u,t)
def qnorm(q): return q/np.linalg.norm(q,axis=-1,keepdims=True)
def q_ax(ax,a): ax=np.asarray(ax,float); a=np.asarray(a,float); s=np.sin(a/2)[...,None]; return np.concatenate([ax/np.linalg.norm(ax,axis=-1,keepdims=True)*s,np.cos(a/2)[...,None]],-1)
def q_iki(a,b): # a yönünü b'ye götüren en kısa dönüş
    a=a/np.linalg.norm(a,axis=-1,keepdims=True); b=b/np.linalg.norm(b,axis=-1,keepdims=True); c=np.cross(a,b); w=1+(a*b).sum(-1,keepdims=True); return qnorm(np.concatenate([c,w],-1))
def q_mat(M): # (n,3,3)->(n,4)
    M=np.asarray(M); t=np.trace(M,axis1=-2,axis2=-1); q=np.zeros(M.shape[:-2]+(4,)); w=np.sqrt(np.maximum(0,1+t))/2; x=np.sqrt(np.maximum(0,1+M[...,0,0]-M[...,1,1]-M[...,2,2]))/2; y=np.sqrt(np.maximum(0,1-M[...,0,0]+M[...,1,1]-M[...,2,2]))/2; z=np.sqrt(np.maximum(0,1-M[...,0,0]-M[...,1,1]+M[...,2,2]))/2
    x1=(M[...,2,1]-M[...,1,2]); y1=(M[...,0,2]-M[...,2,0]); z1=(M[...,1,0]-M[...,0,1])
    # en büyük bileşenden kur
    A=np.stack([x,y,z,w],-1); k=A.argmax(-1); out=np.zeros_like(A)
    for n in np.ndindex(k.shape):
        m=M[n]; kk=k[n]; a=A[n][kk]*4
        if kk==3: out[n]=[x1[n]/a,y1[n]/a,z1[n]/a,a/4]
        elif kk==0: out[n]=[a/4,(m[0,1]+m[1,0])/a,(m[0,2]+m[2,0])/a,(m[2,1]-m[1,2])/a]
        elif kk==1: out[n]=[(m[0,1]+m[1,0])/a,a/4,(m[1,2]+m[2,1])/a,(m[0,2]-m[2,0])/a]
        else: out[n]=[(m[0,2]+m[2,0])/a,(m[1,2]+m[2,1])/a,a/4,(m[1,0]-m[0,1])/a]
    return qnorm(out)
class Hedef:
    def __init__(s,yol):
        b=base64.b64decode(json.load(open(yol))['glb']); n=struct.unpack('<I',b[12:16])[0]; j=json.loads(b[20:20+n]); N=j['nodes']; s.N=N; s.ust={c:i for i,x in enumerate(N) for c in x.get('children',[])}; s.ad={x.get('name'):i for i,x in enumerate(N)}; s.j=j
        s.sk=[N[i]['name'] for i in j['skins'][0]['joints']]; s.dq={}; s.dp={}; s.ds={}
        for i in range(len(N)): s.W(i)
        s.sira=sorted(s.sk,key=lambda a:s.der(s.ad[a]))
    def der(s,i): d=0
    def W(s,i):
        if i in s.dq: return
        x=s.N[i]; q=np.array(x.get('rotation',[0,0,0,1.])); t=np.array(x.get('translation',[0,0,0.])); sc=np.array(x.get('scale',[1,1,1.])); assert 'matrix' not in x
        if i in s.ust: u=s.ust[i]; s.W(u); s.dq[i]=qmul(s.dq[u],q); s.ds[i]=s.ds[u]*sc; s.dp[i]=s.dp[u]+qrot(s.dq[u],t*s.ds[u])
        else: s.dq[i]=q; s.ds[i]=sc; s.dp[i]=t
    def der(s,i):
        d=0
        while i in s.ust: i=s.ust[i]; d+=1
        return d
