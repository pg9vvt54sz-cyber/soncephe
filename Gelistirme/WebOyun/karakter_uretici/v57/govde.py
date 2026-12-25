# SON CEPHE sürüm 56 – yeni asker: Microsoft Rocketbox "Military_Male_05" (MIT) gövdesi + yüzü, oyunun iskeletine oturtulur; 1915 haki üniforma, dolak, teçhizat ve çelik miğfer eklenir.
import sys,os,numpy as np
sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v55/K'); sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v51/kostum')
import asker as A
from ortak import *
D='/tmp/claude-0/s/063057783081/scratchpad/v57/kar/'
R_G=.6836; R_B=(0,.6836,.4727,1.0); R_A=(.4740,.6836,.4740+.1520,.6836+.1770)   # gövde karesi, yüz, göz bölgesi
def uvmap(uv,mt):
    u,v=uv[:,0],1-uv[:,1]; o=np.zeros_like(uv); b=mt==0; o[b]=np.c_[u,v][b]*R_G; y=(mt==1)&(uv[:,1]>.335)|(mt==1)&(uv[:,0]>.325); o[y]=np.c_[u*.4727,.6836+v*.4727][y]; e=(mt==1)&~y; o[e]=np.c_[.4740+u*.4727,.6836+(v-.6260)*.4727][e]; return o
class G: pass
def rb():
    d=np.load(D+'rb05.npz'); P,W,T,L,mt,uv=[d[k] for k in('P','W','T','L','mt','uv')]; vg=[str(x) for x in d['vg']]; bn=[str(x) for x in d['bn']]; H=dict(zip(bn,d['bh'])); Tl=dict(zip(bn,d['bt']))
    M={'Pelvis':'Hips','Spine':'Spine','Spine1':'Chest','Spine2':'UpperChest','Neck':'Neck','Head':'Head'}
    for s,S in(('L','Left'),('R','Right')):
        for a,b in(('Clavicle','Shoulder'),('UpperArm','UpperArm'),('Forearm','LowerArm'),('Hand','Hand'),('Thigh','UpperLeg'),('Calf','LowerLeg'),('Foot','Foot'),('Toe0','Toes')): M[f'{s} {a}']=f'{S}_{b}'
        for i,p in enumerate(('Thumb','Index','Middle','Ring','Pinky')):
            for j,q in enumerate(('Proximal','Intermediate','Distal')): M[f'{s} Finger{i}'+(str(j) if j else '')]=f'{S}_{p}{q}'
    ad=list(MAP_AD); X=np.zeros((len(P),len(ad)))
    for i,k in enumerate(vg): X[:,ad.index(M.get(k[6:],'Head'))]+=W[:,i]
    X/=np.maximum(X.sum(1,keepdims=True),1e-9); y0,y1=P[:,1].min(),1.8130
    n=lambda p:(p-np.array([0,y0,0]))/(y1-y0)
    # ada seçimi: şapka, dil, diş çıkar
    from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components as cc
    m=len(uv); vi=np.zeros(m,int); vi[L.ravel()]=T.ravel(); ml=np.zeros(m,int); ml[L.ravel()]=np.repeat(mt,3); key=np.c_[vi,np.round(uv*1e5).astype(int)]; _,ilk,i=np.unique(key,axis=0,return_index=True,return_inverse=True); i=i.ravel(); F=i[L]; k=len(ilk)
    e=np.vstack([F[:,[0,1]],F[:,[1,2]]]); _,lab=cc(coo_matrix((np.ones(len(e)),(e[:,0],e[:,1])),(k,k)),directed=False); fl=lab[F[:,0]]; tut=np.zeros(len(F),bool)
    for a in np.unique(fl):
        s=fl==a; q=P[T[s]].reshape(-1,3); u=uv[L[s]]; 
        if mt[s][0]==0: tut[s]=True
        else: tut[s]=s.sum()>2000 or (s.sum()==126)
    F=F[tut]; q,F2=np.unique(F,return_inverse=True); F2=F2.reshape(-1,3); v=vi[ilk[q]]; g=G(); g.ad=ad; g.v=v; g.P=n(P[v]).astype(float); g.W=X[v]; g.uv0=uv[ilk[q]]; g.mt=ml[ilk[q]]; g.uv=uvmap(g.uv0,g.mt); g.T=F2; g.nb=len(g.P); g.J={M[b[6:]]:n(H[b]) for b in bn if b[6:] in M}; g.K={M[b[6:]]:n(Tl[b]) for b in bn if b[6:] in M}
    return g
from oturt import MAP; MAP_AD=list(MAP.values())
def bicim(g):
    """dolak: şalvar paçası baldıra sarılır; bel kemerle toplanır"""
    P=g.P; ad=g.ad
    for s in('Left','Right'):
        a,b=g.J[s+'_LowerLeg'],g.J[s+'_Foot']; w=g.W[:,[ad.index(s+'_LowerLeg'),ad.index(s+'_Foot'),ad.index(s+'_UpperLeg')]].sum(1); t=(a[1]-P[:,1])/(a[1]-b[1]); c=a+(b-a)*np.clip(t,-.3,1.1)[:,None]; d=P-c; d[:,1]=0; r=np.hypot(d[:,0],d[:,2]); hed=np.interp(t,[-.05,.12,.35,.75,1.0],[.056,.0400,.0400,.0305,.0320]); k=(ys(-.02,.12,t)*(1-ys(1.02,1.10,t))*w*(g.mt==0)*(P[:,1]>.040)); r2=np.minimum(r,hed*(.86+.14*np.clip(r/.055,0,1))); f=np.where(r>1e-6,r2/np.maximum(r,1e-6),1); P+=d*((f-1)*k)[:,None]
    bel=g.J['Spine'][1]+.030; kol=g.W[:,[i for i,a in enumerate(ad) if any(x in a for x in('Arm','Hand','Thumb','Index','Middle','Ring','Pinky'))]].sum(1); c=np.array([0,0,g.J['Spine'][2]]); k=np.exp(-((P[:,1]-bel)/.030)**2)*(kol<.2)*(g.mt==0)*.10; P[:,0]-=P[:,0]*k; P[:,2]-=(P[:,2]-c[2])*k; g.bel=bel; g.P=P
if __name__=='__main__':
    g=rb(); print(len(g.P),len(g.T)); K,_=iskelet('Can'); print({k:(g.J[k].round(3).tolist(),K[k].round(3).tolist()) for k in('Hips','Spine','Chest','UpperChest','Neck','Head','Left_Shoulder','Left_UpperArm','Left_LowerArm','Left_Hand','Left_UpperLeg','Left_LowerLeg','Left_Foot','Left_Toes','Left_MiddleProximal')})
