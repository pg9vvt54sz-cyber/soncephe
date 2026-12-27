# (110) Ali'nin yeni hareketleri: referans paketlerdeki lisansı uygun kayıtlardan aday üretir.
#  m_* = fpp-tpp-shooter-starter (Mixamo/Adobe; oyun içinde kullanılabilir, ham dosya dağıtılmaz) · q_* = ecctrl (Quaternius UAL, CC0)
# kullanım: python -I uret110.py <npz klasörü> <Erkek_hedef.glb> <WebOyun> <çıktı.json> <uret100.py>
import sys,json,re,numpy as np
from scipy.spatial.transform import Rotation as Ro
exec(compile(open(sys.argv[5]).read().split("if __name__=='__main__':")[0],'uret100','exec'))
K=24
def tab(kay,eg=0,bas=0,son=None): # yol (x,z) tam vektör: yana giden kayıtlar için
    Q,h=al(kay)
    if son: Q={k:Q[k][bas:son+1] for k in Q}; h=h[bas:son+1]
    n=len(h)-1; T=n/30; yol=(h[-1]-h[0])*[1,0,1]; x=np.arange(n+1)/n; h=h-np.outer(x,yol); h=h-np.array([h[:-1,0].mean(),0,h[:-1,2].mean()]); h[-1]=h[0]
    for k in Q: # döngü dikişi: son kare ile ilk kare arasındaki fark bütün döngüye yayılır
        d=(Q[k][-1].inv()*Q[k][0]).as_rotvec(); Q[k]=Q[k]*Ro.from_rotvec(np.outer(x,d))
    if eg: Q=kaydir(Q,eg)
    Q,h=orn(Q,h,np.arange(K)/K*n,True); h=yer_ayar(Q,h); return Q,h,T,yol
def yaw(Q): v=(Q['Hips']*DQ['Hips'].inv()).apply([0,0,1]); return np.degrees(np.arctan2(v[:,0].mean(),v[:,2].mean()))
def evre(Q,h,git): # sol ayak öne geçerken 0: gidiş yönündeki evre
    P=fk(Q,h); g=np.array([np.sin(np.radians(git)),0,np.cos(np.radians(git))]); z=(P['Left_Foot']-P['Right_Foot'])@g; y=P['Left_Toes'][:,1]
    a=max((i for i in range(K) if z[i]*z[(i+1)%K]<=0),key=lambda i:y[i],default=0); r=(np.arange(K)+a)%K; return {k:Q[k][r] for k in Q},h[r]
def dondur_(Q,h,kal,git0,git,kis=1.): # gövdeyi kal derece çevir, adımın yolunu git0'dan git'e döndür; ayakları ters kinematikle yerine koy
    P=fk(Q,h); Q=dict(Q); r=git-git0; R0=ry(kal)
    for k in KEMIK: Q[k]=R0*Q[k]
    P2=fk(Q,h); al_=[]
    for y in('Left','Right'):
        f=P[y+'_Foot']; o=np.array([f[:,0].mean(),0,f[:,2].mean()]); d=(f-o)*[1,0,1]; al_.append((y,R0.apply(o)+ry(r).apply(d)*kis+[0,1,0]*f))
    BOY=np.linalg.norm(LT['Left_LowerLeg'][1]*DS['Left_UpperLeg'])+np.linalg.norm(LT['Left_Foot'][1]*DS['Left_LowerLeg']); e=max(0,max(np.max(np.linalg.norm(t-P2[y+'_UpperLeg'],axis=1)) for y,t in al_)-BOY*.997); h=h-[0,min(e*1.1,.05),0]; P2=fk(Q,h)
    for y,t in al_: kp=Q[y+'_Foot'].apply(DQ[y+'_Foot'].inv().apply([0,0,1]))*[1,0,1]; kp/=np.linalg.norm(kp,axis=1)[:,None]; bacak(Q,P2,y,t,kp+[0,0,.8])
    return Q,h
def duzUst(U): # üst gövde duruşu: omuzlar tam karşıya bakar, gövde yana yatmaz
    U=dict(U); h0=np.tile([0,.5,0.],(len(U['Hips']),1)); ust=[k for k in KEMIK if not re.search('Leg|Foot|Toes|Hips',k)]
    for _ in range(3):
        P=fk(U,h0); o=(P['Left_UpperArm']-P['Right_UpperArm'])[0]; R=ry(-np.degrees(np.arctan2(-o[2],o[0])))
        for k in ust: U[k]=R*U[k]
        P=fk(U,h0); v=(P['Neck']-P['Spine'])[0]; R=Ro.from_euler('z',np.arctan2(v[0],v[1]))
        for k in ust: U[k]=R*U[k]
    return U
def yon(ad,kay,git,bak=0,ust=None,**e): # kay: tab() sonucu; bak: kalçanın son yönü
    Q,h,T,yol=kay; g0=np.degrees(np.arctan2(yol[0],yol[2])); v=np.linalg.norm(yol)/T; kal=bak-yaw(Q); r=(git-g0+180)%360-180; Q,h=dondur_(Q,h,kal,0,r); Q,h=evre(Q,h,git); Q=ustal(Q,ust) if ust is not None else Q; yaz(ad,Q,h,T,v,d=git)
if __name__=='__main__':
    M={k:tab('m_'+n) for k,n in dict(yF='walk_forward',yB='walk_backward',kF='run_forward',sA='strafe_left',sB='strafe_right',cF='crouch_walk_forward',cL='crouch_strafe_left',cR='crouch_strafe_right',pB='pistol_run_backward').items()}
    for k,(Q,h,T,y) in M.items(): print('   kaynak',k,'yol',y.round(2),'kalça',round(yaw(Q)),'hız',round(np.linalg.norm(y)/T,2))
    # strafe_left dosyası karakterin sağına, strafe_right soluna gider (ölçüldü): ad değil ölçü esas
    L,Rr=M['sB'],M['sA']; acL={'FL':45,'L':90,'BL':135,'FR':-45,'R':-90,'BR':-135}
    for p,F,B in(('M_Yuru','yF','yB'),('M_Kos','kF','pB'),('M_Cok','cF',None)):
        yon(p+'_F',M[F],0); yon(p+'_FL',M[F],45,8); yon(p+'_FR',M[F],-45,-8)
        b=M[B] if B else None
        if b: yon(p+'_B',b,180); yon(p+'_BL',b,135,-8); yon(p+'_BR',b,-135,8)
        l,r=(M['cL'],M['cR']) if p=='M_Cok' else (L,Rr)
        yon(p+'_L',l,90,-20); yon(p+'_R',r,-90,-20)
        if not b: yon(p+'_BL',l,135,-14); yon(p+'_BR',r,-135,-14); yon(p+'_B',r,180,0)
    # Quaternius
    U={k:tab('q_'+n) for k,n in dict(y='Walk_Loop',k='Jog_Fwd_Loop',d='Sprint_Loop',c='Crouch_Fwd_Loop').items()}
    for p,k in(('Q_Yuru','y'),('Q_Kos','k'),('Q_Depar','d'),('Q_Cok','c')):
        Q,h,T,yol=U[k]; P=fk(Q,h)
        if np.linalg.norm(yol)<.3: # yerinde kayıt: hız basan ayaktan ölçülür
            hz=[]
            for s in('Left','Right'): q=P[s+'_Toes']; a=q[:,1]<np.percentile(q[:,1],25); hz+=list(-np.gradient(np.r_[q[-1:,2],q[:,2],q[:1,2]])[1:-1][a]*K/T)
            yol=np.array([0,0,np.median(hz)*T])
        print('   kaynak',p,'hız',round(yol[2]/T,2),'süre',round(T,2)); kay=(Q,h,T,yol)
        for n,a in YON.items():
            if abs(a)<=90: yon(p+'_'+n,kay,a,a*.35)
    json.dump(C,open(sys.argv[4],'w'))
