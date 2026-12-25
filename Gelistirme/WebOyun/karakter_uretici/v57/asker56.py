# yeni asker: parçalar + boya + çıktı (GLB gövde, Çanakkale .bin, doku)
import sys,os,json,struct,io,pickle,time
sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v57/kar')
from govde import *; from asker import Par,kutu,tup,don,hal,ser,bin_yaz,TP_v; from mumya import dik; from scipy.spatial import cKDTree
SX='/tmp/claude-0/s/063057783081/scratchpad/'
BAZ,KBL,TEC,CAN,CVS,KMT=range(6)
KAS=(.692,.006,.994,.210); PAK=(.692,.222,.994,.352); DER=(.692,.362,.834,.530); MAT=(.846,.362,.994,.530); YAK=(.692,.542,.994,.672); KAY=(.640,.700,.985,.725)
import asker
for k in('DER','MAT','PAK','YAK'): setattr(asker,k,globals()[k])
def tech(g,ag):
    """kemer, fişeklik, kayış, torba, matara, sırt çantası, kol işaretleri: v55/K/asker.py ile aynı kural, yeni gövdeye ışınla oturur"""
    src=open(SX+'v55/K/asker.py').read(); a=src.index('        # kemer\n'); b=src.index('        out[c]=(g,ag,G)'); s=src[a:b]
    s=s.replace('H2=np.vstack([G,etP.reshape(-1,3)]); W2=np.vstack([g.W,np.zeros((etP.size//3,len(ad)))]); W2[len(G):,ad.index(\'Hips\')]=1; TE=np.vstack([Tg,izgara(6,25)+len(G)]);','H2=G; W2=g.W; TE=Tg;')
    G=g.P; J=g.J; ad=g.ad; gv=g.W[:,[ad.index(x) for x in EKSEN+['Left_Shoulder','Right_Shoulder'] if x!='Head']].sum(1); Bz=(g.mt==0)
    Tg=g.T[(gv[g.T]>.35).all(1)&Bz[g.T].all(1)]; bas_w=g.W[:,ad.index('Head')]; bel=g.bel; zc=J['Spine'][2]-.002; wv=lambda **q:ag.w(**q)
    Tx=g.T[(np.abs(G[g.T][:,:,0]).max(1)<.125)&(G[g.T][:,:,1].min(1)>.40)&Bz[g.T].all(1)&(G[g.T][:,:,1].max(1)<J['Neck'][1]+.030)]; Ty0=Tx
    import re; s='\n'.join(l[8:] for l in s.split('\n')); exec(s,{**asker.__dict__,**globals(),**locals(),'DER':DER,'MAT':MAT,'PAK':PAK,'YAK':YAK})
def migfer(g,ag):
    ad=g.ad; hw=np.zeros(len(ad)); hw[ad.index('Head')]=1; A=30; th=np.linspace(0,2*np.pi,A+1); on=np.clip(np.cos(th),0,1); ar=np.clip(-np.cos(th),0,1)
    ax,az,cz=.0615,.0745,.001; tepe=1.0165; rim=.9560-.022*ar**1.3+.0015*on
    sat=[(.985,.010,1),(1.0,.001,1),(1.145,-.0055,1),(1.150,-.0030,1),(1.055,.0060,1),(1.02,.0130,0)]
    R=[];Y=[]
    for f,y,_ in sat: R.append(np.full(A+1,f)+(.04*on+.02*ar)*(f>1.1)); Y.append(rim+y)
    y0=rim+.0130
    for t in np.linspace(0,1,9)[1:]: a=t*np.pi/2; R.append(np.full(A+1,1.02*np.cos(a)**.82 if t<1 else 0.)); Y.append(y0+(tepe-y0)*np.sin(a)**1.02)
    R,Y=np.array(R),np.array(Y); Q=np.stack([R*ax*np.sin(th),Y,cz+R*az*np.cos(th)],2); m=len(R); v=np.concatenate([[0,.03,.08,.11,.15,.19],np.linspace(.19,1,9)[1:]]); W=np.tile(hw,(m,A+1,1))
    P=Q.reshape(-1,3); uu,vv=np.meshgrid(np.linspace(0,1,A+1),1-v); T=izgara(m,A+1); T=don(P[:],T,np.array([0,.97,cz])); T=T[np.linalg.norm(np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]),axis=1)>1e-10]; ag.kat(P,dik(uu,vv,KAS),W.reshape(-1,len(ad)),T,KBL)
    # çene kayışı: iki yandan çene altına
    c=np.array([0,.930,.012]); al=np.linspace(-2.02,2.02,23); Tb=g.T[(g.mt[g.T]==1).all(1)&(np.abs(g.P[g.T][:,:,1]-.93).max(1)<.075)]; Qs=[]
    for e in(-.0042,.0042): O=np.repeat((c+[0,0,e])[None],len(al),0); Dn=np.stack([np.sin(al),-np.cos(al)*1.0,np.zeros(len(al))+.10*np.cos(al)],1); Dn/=np.linalg.norm(Dn,axis=1,keepdims=True); r=isin(O,Dn,g.P,Tb)[:,0]; r=np.interp(np.arange(len(al)),np.flatnonzero(~np.isnan(r)),r[~np.isnan(r)]); r=np.maximum(r,gaussian_filter(r,1.2)); Qs.append(O+Dn*(r+.0022)[:,None])
    ser(ag,np.array(Qs),np.tile(hw,(2,len(al),1)),KAY,KBL,ic=c)
def kur():
    g=rb(); bicim(g); ag=Par(g.ad); ag.kat(g.P,g.uv,g.W,g.T,BAZ); ag.G[0][:]=0; tech(g,ag); migfer(g,ag); K,_=iskelet('Can'); Tf=donusum(g,K); P,uv,W,T=ag.son(); O=uygula(Tf,g.ad,P,W)
    # baş: yüz oranı bozulmasın diye tek ölçekle, kafa kemiğine göre taşınır
    hi=g.ad.index('Head'); ni=g.ad.index('Neck'); bw=W[:,hi]; k=.97; Hb=K['Head']+(P-g.J['Head'])*k; O2=O+(Hb-O)*bw[:,None]; O=O2
    TP=np.array(ag.TP); N=normaller(O,T,np.concatenate(ag.G)); print('köşe',len(P),'üçgen',len(T),[(i,int((TP==i).sum())) for i in range(6)],'boy',O[:,1].min().round(3),O[:,1].max().round(3)); return g,ag,dict(P=O,P0=P,uv=uv,W=W,T=T,TP=TP,N=N)
if __name__=='__main__':
    g,ag,s=kur(); pickle.dump((g,s,g.ad),open(D+'kur.pkl','wb'))
