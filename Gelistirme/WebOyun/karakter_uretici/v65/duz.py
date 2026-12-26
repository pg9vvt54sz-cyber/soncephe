# (125) kıyafet deseni silinir (düz tek renk), yüz + saç/başörtüsü + ten kalır
from ortak import *
from multiprocessing import Pool
from scipy.spatial import cKDTree
import sys
# çene yüksekliği (boyun oranı), saç/örtü: alt sınır oranı ve renk sınaması (Lab: L 0-100, a, b)
CENE={'Elif':.845,'Ali':.838,'Askim':.838,'Ahu':.85,'Aysun':.862,'Kumru':.862}
SAC={'Elif':(.80,lambda L,a,b:(L<45)&(a>4)),'Askim':(.70,lambda L,a,b:(L<34)&(b-a<3.2)),'Ahu':(.74,lambda L,a,b:(b-a<6.5)&(a>2.2)),'Aysun':(.815,lambda L,a,b:(L<17)&(abs(b)<4)),'Kumru':(.82,lambda L,a,b:(L>62)&(abs(b)<9)&(abs(a)<6))}
def lab(c): return np.moveaxis(cv2.cvtColor((c/255).astype('f4').reshape(1,-1,3),cv2.COLOR_BGR2LAB)[0],-1,0)
def yap(n):
    j,B=oku(n); P,U,N,I,K,kem=ag(j,B); T=resim(j,B,RENK[n]); H,W=T.shape[:2]; y0,y1=P[:,1].min(),P[:,1].max(); F=(P[I].mean(1)[:,1]-y0)/(y1-y0); X=P[I].mean(1)
    # üçgen başına ortalama renk (7 örnek)
    bw=np.array([[1,1,1],[4,1,1],[1,4,1],[1,1,4],[2,2,.5],[.5,2,2],[2,.5,2]],float); bw/=bw.sum(1,keepdims=True); uv=np.einsum('sk,tkc->tsc',bw,U[I]); c=T[np.clip((uv[...,1]*H).astype(int),0,H-1),np.clip((uv[...,0]*W).astype(int),0,W-1)].astype(float); L,a,b=lab(c.mean(1))
    # komşuluk: aynı köşe yeri
    _,kn=np.unique(np.round(P/(y1-y0)*5e3).astype(int),axis=0,return_inverse=True); kn=kn.ravel(); V=kn[I]; nk=kn.max()+1
    def yay(m,it=2,es=.5):
        m=m.astype(float)
        for _ in range(it):
            s=np.zeros(nk); d=np.zeros(nk); np.add.at(s,V,m[:,None]); np.add.at(d,V,1); m=((s/np.maximum(d,1))[V].mean(1)>es).astype(float)
        return m>0
    if n=='Can':
        uc=U[I].mean(1); kal=(uc[:,1]>.684)&(uc[:,0]<.63); ten=(a>9)&(b>9)&(L>48)&(uc[:,1]>.57)&(uc[:,1]<=.684); kal|=ten; i0=7274; kal[i0:]=False
    else:
        cene=CENE[n]; ten=(a>9)&(b>7)&(L>32)&(a<30)&(np.hypot(a,b)<48)
        if n!='Elif': el=K[:,[i for i,k in enumerate(kem) if any(q in k for q in('Hand','Thumb','Index','Middle','Ring','Pinky'))]].sum(1)[I].mean(1)>.5; ten&=((F>cene-.05)&(abs(X[:,0])<.09*(y1-y0)))|el
        if n=='Elif': ten|=(a>3.5)&(b>2.5)
        if n=='Ali': ten|=(a>5)&(b>4)&(L>17)&(a<30)&(F>cene-.035)&(abs(X[:,0])<.045*(y1-y0))
        ten=yay(ten); kal=ten|(F>cene)
        kamu=(a<5)&(b-a>3)&(L>8)&(F<cene+(.075 if n=='Ali' else .045))
        if n=='Elif': kamu&=False
        if n=='Ali': kamu&=(a>-2.5)&((F<cene+.03)|(X[:,2]<np.median(X[F>cene][:,2])+.012*(y1-y0)))
        if n=='Ahu': kamu=(a<5.5)&(b>3)&(F<cene+.035)&(X[:,2]>np.median(X[F>cene][:,2])-.01*(y1-y0))&(abs(X[:,0])<.047*(y1-y0))
        if n=='Askim': kamu&=(b-a>3.4)&(X[:,2]>np.median(X[F>cene][:,2]))&(abs(X[:,0])<.05*(y1-y0))
        kamu=yay(kamu,3,.5)&~ten
        if n in SAC:
            alt,f=SAC[n]; ad=(F>alt)&(F<=cene+.01)&f(L,a,b)&(abs(X[:,0])<.16*(y1-y0)); ad=yay(ad,3)
            # yalnız başa bağlı olan parça
            v=np.zeros(nk,bool); v[V[F>cene].ravel()]=1
            for _ in range(400):
                e=ad&v[V].any(1); s=v.sum(); v[V[e].ravel()]=1
                if v.sum()==s: break
            kal|=ad&v[V].any(1)
            if n=='Ahu': kal|=yay((F>.80)&(F<cene+.01)&(a>5.2)&(a<22)&(b>6)&(L>30)&(abs(X[:,0])>.035*(y1-y0))&(abs(X[:,0])<.1*(y1-y0))&(X[:,2]>np.median(X[F>cene][:,2])-.03*(y1-y0)),3)
        kal=yay(kal,1)|(F>cene)|ten; kal&=~kamu; kal=yay(kal,2)|(F>cene+.08)
    # dokuya bas: 0 boş, 1 kıyafet, 2 kalan
    M=np.zeros((H,W),np.uint8); px=np.round(U[I]*[W,H]*16-8).astype(np.int32)
    for s,v in((~kal,1),(kal,2)):
        for t in px[s]: cv2.fillConvexPoly(M,t,v,cv2.LINE_8,4)
    _,lb=cv2.distanceTransformWithLabels((M==0).astype(np.uint8),cv2.DIST_L2,5,labelType=cv2.DIST_LABEL_PIXEL); q=np.zeros(lb.max()+1,np.uint8); q[lb[M>0]]=M[M>0]; M2=q[lb]
    ky=(M2==1); O=T.copy()
    if n=='Elif':
        lb3=cv2.cvtColor((T/255).astype('f4'),cv2.COLOR_BGR2LAB); koyu=cv2.medianBlur(((lb3[...,2]<-7)&(lb3[...,0]<50)).astype(np.uint8),9)>0
        sort=M*0; ko=(b<-6)&(L<50)&~kal; ko=yay(ko)&~kal
        M3=np.zeros((H,W),np.uint8)
        for s,v in((~kal&~ko,1),(ko,2)):
            for t in px[s]: cv2.fillConvexPoly(M3,t,v,cv2.LINE_8,4)
        q=np.zeros(lb.max()+1,np.uint8); q[lb[M>0]]=M3[M>0]; M4=q[lb]
        for v in(1,2): m=ky&(M4==v); O[m]=np.median(T[m&(M3==v)],0)
        O[ky&(M4==0)]=np.median(T[ky&(M4==1)],0)
    else: O[ky]=np.median(T[(M==1)],0)
    cv2.imwrite(S+f'k/{n}_yeni.png',O); np.save(S+f'k/{n}_ky.npy',ky)
    R=np.hstack([ciz(P,U,I,O,0),ciz(P,U,I,O,1),ciz(P,U,I,T,0,700,(y0+(y1-y0)*.72,y1)),ciz(P,U,I,O,0,700,(y0+(y1-y0)*.72,y1)),ciz(P,U,I,O,1,700,(y0+(y1-y0)*.72,y1))])
    return R,(n,round(kal.mean(),3),O[ky][0].tolist())
if __name__=='__main__':
    R=Pool(4).map(yap,AD); [print(r[1]) for r in R]
    cv2.imwrite(S+'g/yeni1.jpg',np.vstack([r[0] for r in R[:4]])); cv2.imwrite(S+'g/yeni2.jpg',np.vstack([r[0] for r in R[4:]]))
