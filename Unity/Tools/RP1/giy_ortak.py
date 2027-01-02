# RP kıyafetlerinin ortak bağlama hesabı: kaynak duruşun eklemleri, köşe başına kemik ağırlığı ve .bin yazıcı (kiyafet_giy.py ve kis_giy.py kullanır)
import os,json,struct,numpy as np, uret86 as U; from uret86 import ss,KEMIK,NO
K=1/914.; M=lambda x,y,z:np.array([(x-510)*K,(1465-y)*K,z*K])
def eklem(SAG,SOL):
    """SAG/SOL: kemik adı → kaynak duruştaki yeri (metre)"""
    for k,y,z in(('Hips',500,-8),('Spine',440,-8),('Chest',340,-10),('UpperChest',230,-12),('Neck',95,-12),('Head',45,-4)): U.KS[k]=U.ORTA[k]=M(510,y,z)
    eski={y+k:U.KS[y+k].copy() for y in('Left_','Right_') for k in('Hand',)}
    for y,L in(('Left_',SOL),('Right_',SAG)):
        for k,v in L.items(): U.KS[y+k]=np.array(v,float)
        for a in U.PAR:
            for b in U.BOG: U.KS[y+a+b]=U.KS[y+a+b]-eski[y+'Hand']+U.KS[y+'Hand']
def agirlik(p,tur):
    """p: metre; tur: 0 gövde, 1 kol, 2 bacak, 3 bot, 210 kapüşon"""
    W=np.zeros((len(p),len(KEMIK))); x,y,z=p.T; X=np.abs(x); sol=x>0; tur=np.broadcast_to(tur,len(p))
    O=np.zeros((len(p),6)); O[:,0]=1
    for i,(e,w) in enumerate(((1.10,.06),(1.19,.05),(1.30,.06),(1.485,.035),(1.565,.02))): t=ss(e-w,e+w,y); O[:,i+1]=O[:,i]*t; O[:,i]*=1-t
    h=tur==210; O[h]=0; t=ss(1.42,1.52,y)*ss(.20,.03,X); O[h,3]=(1-.45*t)[h]; O[h,4]=(.45*t)[h]
    govde=(tur==0)|h; kol=tur==1
    omz=np.where(govde,.75*ss(.05,.14,X)*ss(1.33,1.43,y),0); ust=np.where(tur==0,.50*ss(.115,.17,X)*ss(1.30,1.40,y),np.where(h,.12*ss(.12,.17,X),0))
    B={}
    for yn,sec in(('Left_',sol),('Right_',~sol)):
        T=lambda k:U.KS[yn+k]; du=lambda a,b:(T(b)-T(a))/np.linalg.norm(T(b)-T(a)); d1=du('UpperArm','LowerArm'); d2=du('LowerArm','Hand'); m=sec&govde; W[m,NO[yn+'Shoulder']]=(omz*(1-ust))[m]; W[m,NO[yn+'UpperArm']]=ust[m]; W[m,:6]=O[m]*((1-omz)*(1-ust))[m,None]
        m=sec&kol; q=p[m]; s=(q-T('UpperArm'))@d1; a=.42+.58*ss(-.035,.075,s); dr=(d1+d2)/np.linalg.norm(d1+d2); di=ss(-.05,.05,(q-T('LowerArm'))@dr); bl=.35*ss(-.02,.03,(q-T('Hand'))@d2); W[m,NO[yn+'UpperArm']]=a*(1-di); W[m,NO[yn+'LowerArm']]=a*di*(1-bl); W[m,NO[yn+'Hand']]=a*di*bl; W[m,NO[yn+'Shoulder']]=(1-a)*.7; W[m,NO['UpperChest']]=(1-a)*.3
    # bacaklar: kalça gövdesinin altı ve paçalar
    by=.985+.22*np.abs(X-.1); bac=np.where((tur==2)|(tur==3),1,1.)*(1-ss(by-.09,by+.055,y)); bac=np.where((tur==0)|(tur==2),bac,np.where(tur==3,1,0)); pay=ss(-.03,.03,x); pay=np.where(tur==2,np.where(p[:,1]<.86,np.where(sol,1,0),pay),np.where(tur==3,np.where(sol,1,0),pay))
    diz=1-ss(.555,.672,y); ayk=np.where(tur==3,1-ss(.115,.185,y+.10*np.clip(z,0,.2)*0),0); ucu=ss(.035,.085,z)*ayk; m=(tur==2)|(tur==3); W[m]=0; W[m,:6]=O[m]; W[m,2:6]=0; W[m,0]+=1-O[m,:2].sum(1); W*=(1-bac)[:,None]
    for yn,py in(('Left_',pay),('Right_',1-pay)): W[:,NO[yn+'UpperLeg']]+=bac*py*(1-diz); W[:,NO[yn+'LowerLeg']]+=bac*py*diz*(1-ayk); W[:,NO[yn+'Foot']]+=bac*py*diz*ayk*(1-ucu); W[:,NO[yn+'Toes']]+=bac*py*diz*ucu
    return W/W.sum(1,keepdims=True)
def yazd(yol,h,n,D):
    b=b''; h=dict(h,n=n,d=[])
    for ad,t,q in D: b+=b'\0'*(-len(b)%4); q=np.asarray(q); h['d'].append([ad,t,len(b),q.size]); b+=q.astype({'u2':'<u2','u1':'u1','i1':'i1'}[t]).tobytes()
    j=json.dumps(h,separators=(',',':')).encode(); j+=b' '*(-len(j)%4); open(yol,'wb').write(struct.pack('<I',len(j))+j+b); return os.path.getsize(yol)//1024
