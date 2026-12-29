# RP saçı takılınca karakterin kendi saçından hangi köşelerin çizilmeyeceği (web/img/rp/sackes.json).
# girdi: <köşe klasörü> (karakterlerin bağlama pozundaki ağları: oku.py + renk.txt, oyunun laboratuvarından alınır), <sac_kelebek.bin>, <çıktı.json> [denetim resmi]
# Kural (baş/boyun çevresinde, dokudaki rengi saç rengi olan köşeler):
#   RP saçının örttüğü yerdekiler kabuğun altına çekilir · alındaki perçem durur ama RP saçının rengini alır (ayrı ağ, oyunda başa takılır) · çenenin altındaki uzun saçın yerini boyun alır · ayrı duran saç tutamları hiç çizilmez.
import sys,json,base64,struct,numpy as np,cv2,scipy.sparse as sp; from scipy.sparse.linalg import spsolve; from scipy.sparse.csgraph import connected_components,dijkstra
sys.path.insert(0,sys.argv[1]); from oku import kar
YER={'Elif':(0,0,0,1),'Can':(0,.012,0,1.06),'Ali':(0,.012,.006,1.05),'Askim':(0,0,.004,1),'Ahu':(0,0,0,1.02)} # rpesya.js › BASYER
KAFA=.90
def binoku(y):
    b=open(y,'rb').read(); n=struct.unpack('<I',b[:4])[0]; h=json.loads(b[4:4+n]); T=dict(u1='u1',i1='i1',u2='<u2',u4='<u4'); D={k:np.frombuffer(b,T[t],m,4+n+o) for k,t,o,m in h['d']}; return D['p'].reshape(-1,3)/65535*h['en']+h['lo'],D['i1'].reshape(-1,3).astype(int)
SP,ST=binoku(sys.argv[2]); R=json.loads(open(sys.argv[1]+'/renk.txt').read().strip()[4:]); HAM=json.loads(open(sys.argv[1]+'/ham.txt').read().strip()[4:]); out={}; res=[]
def kabuk(P,T,o,N=(120,80)): # yön başına en iç yarıçap; ince sarkan tutamlar sayılmaz
    q=[P]+[(P[T]*np.array(w)[None,:,None]).sum(1) for w in((.34,.33,.33),(.6,.2,.2),(.2,.6,.2),(.2,.2,.6),(.5,.5,0),(0,.5,.5),(.5,0,.5))]; q=np.concatenate(q)-o; r=np.linalg.norm(q,axis=1); a,b=yon(q,r,N); K=np.full(N,9.); np.minimum.at(K,(a,b),r); K=K.astype(np.float32); d=(K<8).astype(np.uint8); d3=np.vstack([d,d,d]); d3=cv2.morphologyEx(cv2.morphologyEx(d3,cv2.MORPH_CLOSE,np.ones((5,5),np.uint8)),cv2.MORPH_OPEN,np.ones((15,11),np.uint8)); K3=cv2.erode(np.vstack([K,K,K]),np.ones((5,5))); K3[d3==0]=9; return K3[N[0]:2*N[0]]
def yon(q,r,N): return np.clip(((np.arctan2(q[:,0],q[:,2])/np.pi+1)/2*N[0]).astype(int),0,N[0]-1),np.clip((np.arccos(np.clip(q[:,1]/np.maximum(r,1e-6),-1,1))/np.pi*N[1]).astype(int),0,N[1]-1)
def ciz(P,T,C,yaw,W=330,o=(0,.04,0),ol=900):
    c,s=np.cos(yaw),np.sin(yaw); X=(P-o)@np.array([[c,0,s],[0,1,0],[-s,0,c]]); im=np.full((W,W,3),40,np.uint8); z=X[T].mean(1)[:,2]; n=np.cross(X[T[:,1]]-X[T[:,0]],X[T[:,2]]-X[T[:,0]]); n/=np.linalg.norm(n,axis=1)[:,None]+1e-9
    for i in np.argsort(z):
        if n[i,2]>0: cv2.fillConvexPoly(im,np.int32(np.c_[W/2+X[T[i],0]*ol,W/2-X[T[i],1]*ol]),(C[T[i]].mean(0)*(.55+.45*n[i,2]))[::-1].tolist())
    return im
O=np.array([0,.06,-.01])
for k,(ox,oy,oz,ol) in YER.items():
    r=kar(k); m=next(v for a,v in r['mesh'].items() if not a.startswith(('Etek','Migfer'))); H=r['kbag']['bas']; P=m['P']-H; T=m['T']; C=np.frombuffer(base64.b64decode(R[k]['C']),'u1').reshape(-1,3).astype(float); assert len(C)==len(P); n=len(P); UV=m['UV']; UV=UV if not m['flipY'] else UV; kisa=k in('Can','Ali')
    adlar=m['kemik']; w=sum(m['SW'][:,j]*np.isin(m['SI'][:,j],[i for i,a in enumerate(adlar) if a in('Head','Neck')]) for j in range(4))
    ust=np.argsort(-P[:,1]*(w>.5))[:40]; arka=np.where((w>.5)&(P[:,2]<P[w>.5][:,2].min()+.03)&(P[:,1]>.03))[0]; SR=np.median(C[np.r_[ust,arka]],0); yuz=np.where((w>.5)&(P[:,2]>.05)&(abs(P[:,0])<.05)&(P[:,1]>-.03)&(P[:,1]<.09))[0]; TR=np.median(C[yuz][C[yuz].sum(1)>np.median(C[yuz].sum(1))],0)
    kr=lambda c:c/np.maximum(c.sum(-1,keepdims=True),30); ds=np.linalg.norm(C-SR,axis=1)/140+np.linalg.norm(kr(C)-kr(SR),axis=1)*3; dt=np.linalg.norm(C-TR,axis=1)/140+np.linalg.norm(kr(C)-kr(TR),axis=1)*3
    yakin=(P[:,1]>-.42)&(np.hypot(P[:,0],P[:,2])<.26); yb=(abs(P[:,0])<.062)&(P[:,2]>.045)&(P[:,1]<.085); yb|=kisa&(P[:,2]>.055)&(abs(P[:,0])<.06)&(P[:,1]<.105); yb|=(P[:,2]>.0)&(abs(P[:,0])<.05)&(P[:,1]<.0); yb|=((P[:,2]>-.01)&(P[:,1]<.075) if kisa else (P[:,1]<-.02)&(np.hypot(P[:,0],P[:,2]+.03)<.058)&(P[:,2]>-.06)); sac=(ds<dt)&yakin&(w>(.5 if kisa else .2))&~yb
    if kisa: sac&=P[:,1]>(-.03 if k=='Can' else .0)
    if k=='Ahu': # saçı ten rengine çok yakın: yeri ve kumaş olmaması yeter
        GR=np.median(C[(P[:,1]<-.2)&(P[:,1]>-.45)],0); dg=np.linalg.norm(C-GR,axis=1)/140+np.linalg.norm(kr(C)-kr(GR),axis=1)*3; yz=(P[:,2]>.035)&(P[:,0]>-.058)&(P[:,0]<.046-.3*np.clip(P[:,1]-.05,0,1))&(P[:,1]<.088); sac|=yakin&(w>.2)&~yb&~yz&(np.minimum(ds,dt)<dg)&(P[:,1]>-.2)
    if not kisa: r_=np.hypot(P[:,0],P[:,2]+.035); sac|=(r_>.066)&(r_<.2)&(P[:,1]>(-.055 if k!='Elif' else -.03))&(P[:,1]<.035)&(P[:,2]<.035)&~yb&(w>.05)&~((k=='Elif')&(dt<ds))
    # aynı yerdeki köşeler tek nokta
    _,g=np.unique(np.round(P/2e-4).astype(int),axis=0,return_inverse=True); g=g.ravel(); G=g.max()+1; X=np.zeros((G,3)); np.add.at(X,g,P); ad=np.bincount(g,minlength=G); X/=ad[:,None]; hs=np.bincount(g,sac,G)/ad>.5
    t=g[T]; t=t[(t[:,0]!=t[:,1])&(t[:,1]!=t[:,2])&(t[:,0]!=t[:,2])]; E=np.concatenate([t[:,[0,1]],t[:,[1,2]],t[:,[2,0]]]); A=sp.coo_matrix((np.ones(len(E)),(E[:,0],E[:,1])),(G,G)).tocsr(); A=((A+A.T)>0).astype(float)
    # tek kalan lekeler çevresine uyar
    for _i in range(3): o_=A@hs.astype(float)/np.maximum(np.asarray(A.sum(1)).ravel(),1); hs=np.where(o_>.72,True,np.where(o_<.28,False,hs))&(np.hypot(X[:,0],X[:,2])<.27)&(X[:,1]>-.45)
    nb,et=connected_components(A,False); hb=np.bincount(et,hs,nb)/np.bincount(et,minlength=nb); tutam=hs&(hb[et]>.93)
    q=(X-np.array([ox,oy,oz]))/ol-O; rr=np.linalg.norm(q,axis=1); K=kabuk(SP,ST,O); a,b=yon(q,rr,K.shape); Kr=K[a,b]; ic=hs&~tutam&(Kr<8)&(kisa|(X[:,1]>.02)); hedef=np.minimum(rr,Kr*.965); Y=X.copy(); Y[ic]=(O+q[ic]*(hedef[ic]/rr[ic])[:,None])*ol+np.array([ox,oy,oz])
    B=np.where(hs&~tutam&~ic)[0]
    on=np.zeros(G,bool)
    if len(B):
        d=np.asarray(A.sum(1)).ravel(); Lp=sp.diags(np.ones(G))-sp.diags(1/np.maximum(d,1))@A; M=((Lp.T@Lp)*.25+(sp.diags(d)-A)).tocsr(); u=np.zeros(G,bool); u[B]=True; F=np.where(~u)[0]
        for c in range(3): Y[B,c]=spsolve(M[B][:,B].tocsc()+sp.eye(len(B))*1e-7,-M[B][:,F]@Y[F,c])
        # çene altından aşağısı: saçın yerini boyun sütunu alır
        N0=m['J']['Neck']-H; b_=X[B]; f=np.clip((b_[:,1]-N0[1])/(-N0[1]),0,1); mz=N0[2]*(1-f)+(N0[2]*.45)*f+.004; yay=np.clip((N0[1]-.02-b_[:,1])/.06,0,1); rx=.0485+.012*yay; rz=.053-.004*yay; aci=np.arctan2(b_[:,0],b_[:,2]-mz); bo=np.c_[np.sin(aci)*rx,np.maximum(b_[:,1],-.145),mz+np.cos(aci)*rz]; g_=np.clip((.012-b_[:,1])/.03,0,1)[:,None]; Y[B]=Y[B]*(1-g_)+bo*g_; pr=(b_[:,2]>-.03)&(b_[:,1]>-.03)|(b_[:,1]>.05); Y[B[pr]]=np.where((b_[pr,1]>.0)[:,None],b_[pr],b_[pr]*(1-g_[pr])+bo[pr]*g_[pr]); on=np.zeros(G,bool); on[B[pr]]=True; sn=.080+.012*np.clip((Y[B,1]-.03)/.05,0,1); Y[B,0]=np.clip(Y[B,0],-sn,sn)
    # ten rengi: bu köşelere değen her üçgen tek bir ten noktasından boyanır (yüz ve boyun için ayrı); köşeler oyunda çoğaltılır
    ten=(dt<ds)&(w>.5)&~sac&(np.linalg.norm(C-TR,axis=1)<60); nok=[]
    for mask in(ten&(P[:,1]>.02)&(P[:,2]>.03),ten&(P[:,1]>-.03)&(P[:,2]>.03)): 
        a_=np.where(mask)[0]; a_=a_ if len(a_)>8 else np.where(ten)[0]; cs=C[a_]; h_=np.median(cs,0)*(1. if len(nok)==0 else .88); nok.append(int(a_[np.argmin(np.linalg.norm(cs-h_,axis=1))]))
    bol=np.zeros(G,bool); bol[B]=True; on|=ic&(X[:,2]>.045)&(abs(X[:,0])<.075); bol&=~on; fb=bol[g]; kes=tutam[g]
    if not kisa: kes|=(w<=.2)&(C.sum(1)<(105 if k=='Askim' else 0))&(P[:,1]<-.05)&(P[:,1]>-.42)&(abs(P[:,0])<.26)
    if k=='Askim':
        kg=np.bincount(g,kes,G)/ad>.5
        for _i in range(6): kg|=(np.asarray(A@kg.astype(float))>=2)&(np.bincount(g,w,G)/ad<=.3)&(np.bincount(g,C.sum(1),G)/ad<175)&(X[:,1]<-.05)&(X[:,1]>-.45)&(abs(X[:,0])<.27)
        kes=kg[g]
    # saçla giysi arasında gerilip kalan üçgenler çizilmez
    e0=X[t]; e1=Y[t]; L0=np.stack([np.linalg.norm(e0[:,i]-e0[:,(i+1)%3],axis=1) for i in range(3)],1); L1=np.stack([np.linalg.norm(e1[:,i]-e1[:,(i+1)%3],axis=1) for i in range(3)],1); ger=(L1.max(1)>.03)&((L1/np.maximum(L0,1e-4)).max(1)>1.7)&(X[t][:,:,1].min(1)<-.06)&~hs[t].all(1)
    tg=g[T]; anah=lambda a:np.sort(a,1)@np.array([G*G,G,1]); atl=np.where(np.isin(anah(tg),anah(t[ger])))[0]
    # perçem: RP saç renginde ayrı ağ (baş uzayında); gövdeden çıkarılır
    pt=np.where(on[g][T].sum(1)>=2)[0]; pt=np.setdiff1d(pt,atl)
    # değişen köşelerin yeni normali
    Yv=Y[g]; f=np.cross(Y[t[:,1]]-Y[t[:,0]],Y[t[:,2]]-Y[t[:,0]]); Ng=np.zeros((G,3)); [np.add.at(Ng,t[:,j],f) for j in range(3)]; Ng/=np.linalg.norm(Ng,axis=1)[:,None]+1e-12
    pv,pi=np.unique(T[pt],return_inverse=True); pq=(Yv[pv]-np.array([ox,oy,oz]))/ol; pn=np.zeros((G,3)); [np.add.at(pn,t[:,j],f) for j in range(3)]; pn=(pn/(np.linalg.norm(pn,axis=1)[:,None]+1e-12))[g[pv]]; lum=C[pv].sum(1)/max(1,np.median(C[pv].sum(1))) if len(pv) else np.zeros(0); pc=np.clip(np.array([196,180,200.])*np.clip(lum,.55,1.35)[:,None]**.6,0,255); atl=np.union1d(atl,pt)
    deg=np.where((np.linalg.norm(Yv-X[g],axis=1)>3e-4))[0]; ham=np.frombuffer(base64.b64decode(HAM[k]['P']),'<f4').reshape(-1,3).astype(float); D1=np.c_[P,np.ones(n)]; aff,*_=np.linalg.lstsq(D1,ham,rcond=None); print(k,'dönüşüm hatası',np.abs(D1@aff-ham).max().round(5),'saç',hs.sum(),'tutam',tutam.sum(),'çekilen',ic.sum(),'ten olan',len(B),'değişen köşe',len(deg),'kesilen',kes.sum(),'perçem',len(pt),'gerilen',len(atl),'ten',TR.round())
    yp=np.c_[P[deg]+(Yv-X[g])[deg],np.ones(len(deg))]@aff; R3=aff[:3]; R3=R3/np.linalg.norm(R3,axis=1)[:,None]; yn=Ng[g][deg]@R3; bb=lambda a:base64.b64encode(a.tobytes()).decode()
    lo=yp.min(0); en=np.ptp(yp,0)+1e-6; yy=lambda v:round(float((np.r_[v,1.]@np.vstack([aff[:3],aff[3]]))[1]),5); out[k]=dict(n=n,ny=yy(m['J']['Neck']-H),by=round(float((np.array([0,.0,0,1.])@np.vstack([aff[:3],aff[3]]))[1]),5),b=bb(np.packbits(kes,bitorder='little')),t=bb(np.sort(T[atl].astype('<u2'),axis=1)),i=bb(deg.astype('<u2')),lo=lo.round(6).tolist(),en=en.round(6).tolist(),p=bb(np.round((yp-lo)/en*65535).astype('<u2')),m=bb(np.round(yn*127).astype('i1')),f=bb(np.packbits(fb,bitorder='little')),u=nok,s=dict(p=bb(np.round(pq*20000).astype('<i2')),n=bb(np.round(pn*127).astype('i1')),c=bb(np.round(pc).astype('u1')),i=bb(pi.astype('<u2'))))
    D=C.copy(); D[ic[g]]=(80,140,255); D[fb]=(90,220,120); D[kes]=(255,60,60); T2=np.delete(T,np.union1d(atl,np.where(kes[T].sum(1)>1)[0]),0); C2=C.copy(); C2[fb]=C[nok[0]]; res.append(np.hstack([ciz(P,T,D,y) for y in(0,1.57,3.14)]+[ciz(Yv,T2,C2,y) for y in(0,1.57,3.14)]))
json.dump(out,open(sys.argv[3],'w'),separators=(',',':'))
if len(sys.argv)>4: cv2.imwrite(sys.argv[4],np.vstack(res))
