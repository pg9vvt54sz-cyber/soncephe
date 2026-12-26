# eski (6.0) ikili FBX → dok.py ile aynı npz. kullanım: python -I dok6.py <cikti> <fbx…>
import sys,os,numpy as np; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from fbx6 import oku
from scipy.spatial.transform import Rotation as Ro
SN=46186158000
def main(out,fs):
    os.makedirs(out,exist_ok=True)
    for f in fs:
        R=dict((r[0],r[2]) for r in oku(f)); ad=lambda s:s.split('\0')[0]; md=lambda s:s.endswith('Model')
        O={ad(c[1][0]):{p[1][0]:p[1][3:] for q in c[2] if q[0].startswith('Prop') for p in q[2]} for c in R['Objects'] if c[0]=='Model'}
        par={ad(c[1][1]):ad(c[1][2]) for c in R['Connections'] if c[1][0]=='OO' and md(c[1][1]) and md(c[1][2])}
        T=[t for t in R['Takes'] if t[0]=='Take'][0]; son=[x[1][1] for x in T[2] if x[0]=='LocalTime'][0]/SN; N=int(round(son*30))+1; t=np.arange(N)/30; E={}
        for m in T[2]:
            if m[0]!='Model': continue
            for tr in m[2]:
                if tr[0]!='Channel': continue
                for g in tr[2]:
                    if g[0]=='Channel' and g[1][0] in 'TR':
                        A=np.zeros((N,3))
                        for e in g[2]:
                            if e[0]!='Channel': continue
                            K=[x for x in e[2] if x[0]=='Key']; d=[x for x in e[2] if x[0]=='Default']; j='XYZ'.index(e[1][0]); A[:,j]=d[0][1][0] if d else 0
                            if K:
                                n=[x for x in e[2] if x[0]=='KeyCount'][0][1][0]; V=K[0][1]; tt=[];vv=[];i=0
                                while i<len(V) and len(tt)<n: # zaman, değer, eğri türü (L: doğrusal; U: + teğetler)
                                    tt.append(V[i]/SN); vv.append(V[i+1]); i+=2
                                    while i<len(V) and not(isinstance(V[i],int) and V[i]>tt[-1]*SN and V[i]>1e6): i+=1
                                v=np.array(vv,float); v=np.degrees(np.unwrap(np.radians(v))) if g[1][0]=='R' else v; A[:,j]=np.interp(t,tt,v)
                        E[ad(m[1][0]),g[1][0]]=A
        B=[k for k in O if k not in('Mesh1','Scene') and not k.startswith('Producer') and 'Camera' not in k]; Q={};P={};RQ={};RP={}
        def yap(k,rest):
            q,p=(RQ,RP) if rest else (Q,P)
            if k in p: return
            n=1 if rest else N; L=np.tile(O[k].get('Lcl Translation',[0,0,0]),(n,1)) if rest or (k,'T') not in E else E[k,'T']; r=np.tile(O[k].get('Lcl Rotation',[0,0,0]),(n,1)) if rest or (k,'R') not in E else E[k,'R']; r=Ro.from_euler('xyz',r,degrees=True); u=par.get(k)
            if u in O and u in B: yap(u,rest); q[k]=q[u]*r; p[k]=p[u]+q[u].apply(L)
            else: q[k]=r; p[k]=L
        for k in B: yap(k,True); yap(k,False)
        a=os.path.splitext(os.path.basename(f))[0]; np.savez(f'{out}/{a}.npz',b=B,par=[par.get(k,'') if par.get(k) in B else '' for k in B],rq=[RQ[k].as_quat()[0] for k in B],rp=[RP[k][0]*.0254 for k in B],q=np.stack([Q[k].as_quat() for k in B],1),p=np.stack([P[k]*.0254 for k in B],1)); print(a,N,'bacak' if 'L_Thigh' in B else 'BACAK YOK')
if __name__=='__main__': main(sys.argv[1],sys.argv[2:])
