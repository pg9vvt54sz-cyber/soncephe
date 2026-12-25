import numpy as np, re
OL=1/0.45*2.54/100 # CMU birimi -> metre
def oku(p):
    T=open(p).read().split('MOTION'); tok=T[0].split(); J=[]; st=[]; i=0; ch=0
    while i<len(tok):
        t=tok[i]
        if t in('ROOT','JOINT'): J.append(dict(ad=tok[i+1],ust=st[-1] if st else -1,off=None,ch=[],c0=ch)); cur=len(J)-1; i+=2
        elif t=='End': J.append(dict(ad=J[cur]['ad']+'_uc',ust=st[-1],off=None,ch=[],c0=ch)); cur=len(J)-1; i+=2
        elif t=='{': st.append(cur); i+=1
        elif t=='}': st.pop(); i+=1
        elif t=='OFFSET': J[cur]['off']=np.array([float(x) for x in tok[i+1:i+4]]); i+=4
        elif t=='CHANNELS': n=int(tok[i+1]); J[cur]['ch']=tok[i+2:i+2+n]; J[cur]['c0']=ch; ch+=n; i+=2+n
        else: i+=1
    L=T[1].strip().split('\n'); dt=float(L[1].split(':')[1]); D=np.array([[float(x) for x in l.split()] for l in L[2:] if l.strip()]); return J,dt,D
def Rm(ax,a):
    c,s=np.cos(a),np.sin(a); o=np.zeros(a.shape); e=np.ones(a.shape)
    M={'X':[[e,o,o],[o,c,-s],[o,s,c]],'Y':[[c,o,s],[o,e,o],[-s,o,c]],'Z':[[c,-s,o],[s,c,o],[o,o,e]]}[ax]; return np.moveaxis(np.array(M),-1,0)
def fk(J,D):
    P={};R={};n=len(D)
    for k,j in enumerate(J):
        off=np.tile(j['off'],(n,1)); r=np.tile(np.eye(3),(n,1,1))
        for i,c in enumerate(j['ch']):
            v=D[:,j['c0']+i]
            if c.endswith('position'): off[:,'XYZ'.index(c[0])]= (off[:,'XYZ'.index(c[0])]*0)+v
            else: r=r@Rm(c[0],np.radians(v))
        if j['ust']<0: P[k]=off;R[k]=r
        else: u=j['ust']; P[k]=P[u]+np.einsum('nij,nj->ni',R[u],off); R[k]=R[u]@r
    ad={j['ad']:k for k,j in enumerate(J)}; return {a:P[k]*OL for a,k in ad.items()},{a:R[k] for a,k in ad.items()}
