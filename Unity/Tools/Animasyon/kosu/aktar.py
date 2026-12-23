# SON CEPHE v27: CMU mocap (BVH) -> Erkek iskeleti: yerinde, kusursuz döngülü, ayağı kilitli koşu klipleri. Blender gerekmez.
# kullanım: python -I aktar.py ayar.json cikti.json
import sys,json; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v27/kosu'); from bvh import *; from iskelet import *
S='/tmp/claude-0/s/063057783081/scratchpad/'; H=Hedef(S+'web/site/mj/Erkek.json'); OLC=1.8387
M={'Hips':'Hips','LowerBack':'Spine','Spine':'Chest','Spine1':'UpperChest','Neck1':'Neck','Head':'Head'}
for a,b in (('Left','Left_'),('Right','Right_')):
    for k,v in (('UpLeg','UpperLeg'),('Leg','LowerLeg'),('Foot','Foot'),('ToeBase','Toes'),('Shoulder','Shoulder'),('Arm','UpperArm'),('ForeArm','LowerArm'),('Hand','Hand')): M[a+k]=b+v
SIRA=['Hips','Spine','Chest','UpperChest','Neck','Head']+[y+u for y in('Left_','Right_') for u in('Shoulder','UpperArm','LowerArm','Hand','UpperLeg','LowerLeg','Foot','Toes')]
COC={'UpperArm':'LowerArm','LowerArm':'Hand','Hand':'MiddleProximal','UpperLeg':'LowerLeg','LowerLeg':'Foot','Foot':'Toes','Toes':'ToesEnd','Shoulder':'UpperArm'}
dp=lambda n:H.dp[H.ad[n]]; dq=lambda n:H.dq[H.ad[n]]; GOV={'Hips','Spine','Chest','UpperChest','Neck','Head'}
UST={n:next(a for a in iter(lambda:0,1)) if 0 else H.N[H.ust[H.ad[n]]]['name'] for n in SIRA}
es=lambda n:'Right_'+n[5:] if n.startswith('Left_') else 'Left_'+n[6:] if n.startswith('Right_') else n
def sl(a,b,k): # slerp (dizi)
    d=(a*b).sum(-1,keepdims=True); b=np.where(d<0,-b,b); d=np.abs(d).clip(0,1); t=np.arccos(d); s=np.sin(t); k=np.asarray(k)[...,None] if np.ndim(k) else k
    with np.errstate(all='ignore'): r=np.where(s<1e-5,a+(b-a)*k,(np.sin((1-k)*t)*a+np.sin(k*t)*b)/s)
    return qnorm(r)
ss=lambda x:(lambda t:t*t*(3-2*t))(np.clip(x,0,1))
def kaynak(dosya):
    J,dt,D=oku(dosya); D=D[1:]; P,R=fk(J,D); J_={j['ad']:j for j in J}; mv=P['Hips'][-1]-P['Hips'][0]; h=np.arctan2(mv[0],mv[2]); Y=q_ax([0,1,0],-h); Q={}; A={}
    ch={}; 
    for j in J: 
        if j['ust']>=0: ch.setdefault(J[j['ust']]['ad'],[]).append(j)
    for j in J: # hizalama: kaynak dinlenme yönü -> hedef dinlenme yönü
        n=j['ad']; a=A.get(J[j['ust']]['ad'],np.array([0,0,0,1.])) if j['ust']>=0 else np.array([0,0,0,1.])
        if n in M:
            t=M[n]
            if t in GOV: a=np.array([0,0,0,1.])
            else:
                y,u=t.split('_'); c=[q for q in ch.get(n,[]) if q['ad'] in M or q['ad'].endswith('_uc')] or ch.get(n,[]); ds=c[0]['off'] if c else None
                if ds is not None and np.linalg.norm(ds)>1e-4: d1=qrot(a,ds); d2=dp(y+'_'+COC[u])-dp(t); a=qmul(q_iki(d1,d2),a)
        A[n]=a
    for n,t in M.items(): Q[t]=qmul(qmul(Y,q_mat(R[n])),qinv(A[n]))
    T={n:qrot(Y,P[n]) for n in P}; bs=(np.linalg.norm(P['LeftUpLeg'][0]-P['LeftLeg'][0])+np.linalg.norm(P['LeftLeg'][0]-P['LeftFoot'][0])); return Q,T,dt,bs
BACAK=np.linalg.norm(dp('Left_UpperLeg')-dp('Left_LowerLeg'))+np.linalg.norm(dp('Left_LowerLeg')-dp('Left_Foot'))
def ayna_q(q): return q*np.array([1,-1,-1,1.])
def orn(x,t): i=np.floor(t).astype(int); i=np.clip(i,0,len(x)-1); j=np.minimum(i+1,len(x)-1); f=t-np.floor(t); return sl(x[i],x[j],f) if x.shape[1]==4 else x[i]+(x[j]-x[i])*f[:,None]
def dongu(Q,T,o,N):
    P=T; dz=P['LeftFoot'][:,2]-P['RightFoot'][:,2]; z=np.where((dz[:-1]<=0)&(dz[1:]>0))[0]; zz=np.where(np.sign(dz[:-1])!=np.sign(dz[1:]))[0]; n=len(dz)
    yar=np.median(np.diff(zz)); K=['Left_UpperLeg','Left_LowerLeg','Right_UpperLeg','Right_LowerLeg','Left_UpperArm','Right_UpperArm','Chest','Left_LowerArm','Right_LowerArm']; en=None
    for a in range(o.get('a0',2),n-int(1.8*yar)):
        for L in range(int(1.85*yar),int(2.15*yar)+1):
            if a+L+o.get('ort',4)>=n: break
            d=sum(1-abs((Q[k][a]*Q[k][a+L]).sum()) for k in K)*50+sum(1-abs((Q[k][a+3]*Q[k][a+L+3]).sum()) for k in K)*50
            if en is None or d<en[0]: en=(d,a,L)
    d,a,L=en; ov=min(n-1-(a+L),int(.3*L)); ph=np.arange(N)/N*L; w=ss(ph/ov) if ov>1 else np.ones(N)
    f=lambda x:(lambda A,B:sl(B,A,w) if x.shape[1]==4 else B+(A-B)*w[:,None])(orn(x,a+ph),orn(x,a+L+ph)); q={k:f(v) for k,v in Q.items()}
    hiz=(P['Hips'][a+L]-P['Hips'][a])/L; hh=P['Hips']-hiz*np.arange(n)[:,None]; hh=hh-hh[a:a+L].mean(0)*np.array([1,0,1]); h=f(hh); zem=min(P['LeftToeBase'][a:a+L,1].min(),P['RightToeBase'][a:a+L,1].min()); h[:,1]-=0
    # evre 0: sol ayak sağın önüne geçerken
    print('  döngü',round(d,3),'a',a,'L',L,'örtüşme',ov); return q,h,L,zem,np.linalg.norm(hiz[[0,2]])
def kaydir(x,k): # döngüsel kaydırma (örnek, kesirli)
    N=len(x); t=(np.arange(N)+k)%N; i=np.floor(t).astype(int); return (sl(x[i],x[(i+1)%N],t-i) if x.shape[1]==4 else x[i]+(x[(i+1)%N]-x[i])*(t-i)[:,None])
def simetri(q,h,k):
    N=len(h); y={n:ayna_q(kaydir(q[es(n)],N/2)) for n in q}; hy=kaydir(h,N/2)*np.array([-1,1,1]); return {n:sl(q[n],y[n],k) for n in q},h+(hy-h)*k
def yumusat(x,s):
    if s<=0: return x
    N=len(x); r=np.arange(-int(3*s)-1,int(3*s)+2); g=np.exp(-r*r/2/s/s); g/=g.sum(); y=x.copy()
    if x.shape[1]==4:
        for i in range(1,N): 
            if (y[i]*y[i-1]).sum()<0: y[i]=-y[i]
        o=np.zeros_like(y)
        for i in range(N): b=y[(i+r)%N]; b=np.where((b*y[i]).sum(1,keepdims=True)<0,-b,b); o[i]=(b*g[:,None]).sum(0)
        return qnorm(o)
    return sum(g[i]*np.roll(y,-r[i],0) for i in range(len(r)))
def fk_h(q,h): # hedefin dünya yerleri; q: dünya farkı D, h: kalça yeri
    P={'Hips':h}; W={n:qmul(q[n],np.broadcast_to(dq(n),q[n].shape)) for n in q}
    for n in SIRA[1:]: u=UST[n]; P[n]=P[u]+qrot(q[u],np.broadcast_to(dp(n)-dp(u),h.shape))
    for y in('Left_','Right_'): P[y+'ToesEnd']=P[y+'Toes']+qrot(q[y+'Toes'],np.broadcast_to(dp(y+'ToesEnd')-dp(y+'Toes'),h.shape))
    return P
def ik(q,P,y,hedef,yum=0): # iki kemikli çözüm, diz düzlemi korunur
    U,L,F=y+'UpperLeg',y+'LowerLeg',y+'Foot'; a=P[U]; b0=P[L]-a; c0=P[F]-P[L]; l1=np.linalg.norm(b0,axis=1); l2=np.linalg.norm(c0,axis=1); t=hedef-a; m=np.linalg.norm(t,axis=1); u=m/(l1+l2); u=np.where(u>.96,.96+.036*np.tanh((u-.96)/.036),u) if yum else u; mm=np.clip(u,.15,.9985)*(l1+l2); t=t/m[:,None]
    # diz yönü: hedef çizgisine dik bileşen
    k=b0-t*(b0*t).sum(1,keepdims=True); k=k/np.linalg.norm(k,axis=1,keepdims=True); ca=np.clip((l1**2+mm**2-l2**2)/(2*l1*mm),-1,1); b1=t*(l1*ca)[:,None]+k*(l1*np.sqrt(1-ca**2))[:,None]; c1=t*mm[:,None]-b1
    q[U]=qmul(q_iki(b0,b1),q[U]); q[L]=qmul(q_iki(c0,c1),q[L]); return m/(l1+l2)
def ayak_kilit(q,h,o,N):
    per=2/o['kad']; adimB=o['hiz']*per/OLC; YER=dp('Left_Toes')[1]+o.get('pay',0); rap={}
    P=fk_h(q,h); c={}
    for y in('Left_','Right_'):
        t=P[y+'Toes']; r=t-h*np.array([0,0,1]); mn=r[:,1].min(); c[y]=(t.copy(),mn)
    taban=min(c['Left_'][1],c['Right_'][1]); h=h+np.array([0,YER-taban,0]); P=fk_h(q,h); hed={}
    for y in('Left_','Right_'):
        t=P[y+'Toes'].copy(); yk=t[:,1]-YER; i0=int(np.argmin(yk)); esik=o.get('esik',.012); A=[i0]
        while yk[(A[0]-1)%N]<esik and len(A)<N//2: A.insert(0,A[0]-1)
        while yk[(A[-1]+1)%N]<esik and len(A)<N//2: A.append(A[-1]+1)
        A=np.array(A); v0=-(t[A[-1]%N,2]-t[A[0]%N,2])/(len(A)-1)*N # kaynakta adım başına ayak yolu
        g=o.get('boy') or adimB/v0; rap['oran']=round(g,2); t[:,2]*=g if o.get('boy') is None else o['boy']; t[:,2]+=o.get('one',0)
        t[:,1]=YER+(t[:,1]-YER)*(1+(o.get('salk',1)-1)*ss((t[:,1]-YER)/.04))
        # temas penceresi (evre oranı) istenirse kısaltılır
        w=len(A); tw=o.get('temas'); 
        if tw and tw*N<w: kes=w-int(tw*N); A=A[int(kes*o.get('kesOn',.3)):len(A)-(kes-int(kes*o.get('kesOn',.3)))]
        m=A.mean(); im=A%N; dog=t[im,2].mean()+adimB*(m-A[0])/N; bz=(o['basz']/OLC+dp('Hips')[2]) if 'basz' in o else dog; print('    basış z m',np.round((t[im[0],2]-h[im[0],2])*OLC,2),'ayrılış',np.round((t[im[-1],2]-h[im[-1],2])*OLC,2),'yeni',np.round(bz*OLC,2),np.round((bz-adimB*(len(A)-1)/N)*OLC,2),'süre ms',round(len(A)/N*per*1000)); dz_=(bz-adimB*(A-A[0])/N)-t[im,2]; dx=np.average(t[im,0])-t[im,0]; dy=YER-t[im,1]; F=np.zeros((N,3)); F[im]=np.stack([dx,dy,dz_],1); gec=o.get('gec',.14)*N
        for s,uc,d in ((-1,A[0],F[im[0]]),(1,A[-1],F[im[-1]])):
            for k in range(1,int(gec)+1):
                i=(uc+s*k)%N; F[i]+=d*(1-ss(k/gec))
        t=t+F; t[:,1]=np.maximum(t[:,1],YER); wT=np.zeros(N); wT[im]=1; g5=int(.07*N)
        for s,uc in((-1,A[0]),(1,A[-1])):
            for k in range(1,g5+1): wT[(uc+s*k)%N]=max(wT[(uc+s*k)%N],1-ss(k/g5))
        hed[y]=(t,wT,len(A)/N,A)
    return h,hed,rap
def isle(o):
    N=o.get('N',120); Q,T,dt,bs=kaynak(f"{S}v27/kosu/cmu/{o['src']}.bvh"); q,h,L,zem,v=dongu(Q,T,o,N); k=BACAK/bs; print(' ',o['ad'],o['src'],'kaynak hız',round(v/dt,2),'kad',round(2/(L*dt),2),'ölçek',round(k,3)); h=h.copy(); h[:,1]-=zem; h*=k
    if o.get('ters'): q={n:x[::-1].copy() for n,x in q.items()}; h=h[::-1].copy() # geri koşu: adım evreleri ters akar
    q,h=simetri(q,h,o.get('sim',.5)); s=o.get('yum',.8)*N/ L; q={n:yumusat(x,s*(1.5 if n in GOV else 1)) for n,x in q.items()}; h=yumusat(h,s*1.5)
    h0=dp('Hips'); h[:,0]=(h[:,0]-h[:,0].mean())*o.get('yanS',1)+h0[0]; h[:,2]=(h[:,2]-h[:,2].mean())*o.get('ileriS',.6)+h0[2]; y=h[:,1].mean(); h[:,1]=y+(h[:,1]-y)*o.get('zip',1)
    # gövde ayarı: ek eğim, omuz dönüşü, baş dikliği, kollar
    X=[1,0,0]
    if o.get('egim'): 
        for n,w in(('Hips',.25),('Spine',.6),('Chest',.85),('UpperChest',1),('Neck',.55),('Head',.15)): q[n]=qmul(q_ax(X,o['egim']*w),q[n])
        for y_ in('Left_','Right_'):
            for u in('Shoulder','UpperArm','LowerArm','Hand'): q[y_+u]=qmul(q_ax(X,o['egim']),q[y_+u])
    if 'bas' in o: # baş ufka bakar
        for n,w in(('Neck',.4),('Head',.85)): f=qrot(q[n],np.array([[0,0,1.]]*N)); p=np.arcsin(np.clip(f[:,1],-1,1)); print('   ',n,'bakış°',np.degrees(p).mean().round(1)); q[n]=qmul(q_ax(X,(p-np.radians(o['bas']))*w),q[n])
    if 'omuz' in o: # omuz savrulması çarpanı (tüfekte kollar bağlı)
        for n in ['UpperChest','Chest','Spine']+[y_+u for y_ in('Left_','Right_') for u in('Shoulder','UpperArm','LowerArm','Hand')]:
            f=qrot(q['UpperChest' if '_' in n else n],np.array([[1,0,0.]]*N)); a=np.arctan2(-f[:,2],f[:,0]); 
            o.setdefault('_y',{})[n]=(o['omuz']-1)*(a-a.mean())
        for n,a in o['_y'].items(): q[n]=qmul(q_ax([0,1,0],a),q[n])
        o.pop('_y')
    h,hed,rap=ayak_kilit(q,h,o,N); BY=dp('Left_Toes')[1]
    for y_,(t,wT,tt,A) in hed.items(): # temas sırasında parmaklar yere paralel
        f=qrot(q[y_+'Toes'],np.array([[0,0,1.]]*N)); yaw=q_ax([0,1,0],np.arctan2(f[:,0],f[:,2])); q[y_+'Toes']=sl(q[y_+'Toes'],yaw,wT*.9)
        r=dp(y_+'Toes')-dp(y_+'Foot'); 
        # topuk yere girmesin: ayak bileği dinlenme yüksekliğinin altına inmez
        for _ in range(3):
            bil=t-qrot(q[y_+'Foot'],np.broadcast_to(r,t.shape)); alt=dp(y_+'Foot')[1]*.98-bil[:,1]; d=np.clip(alt,0,None)/np.linalg.norm(r); q[y_+'Foot']=qmul(q_ax(X,d*1.05),q[y_+'Foot'])
        hed[y_]=(t,wT,tt,A,t-qrot(q[y_+'Foot'],np.broadcast_to(r,t.shape)))
    # kalça yüksekliği istenen değerde; itişte topuk, bacak yetecek kadar yükselir (parmak ucundan itiş)
    h[:,1]+=dp('Hips')[1]*o.get('kalca',.93)-h[:,1].mean(); P=fk_h(q,h); lim=o.get('gergi',.985)
    for y_ in hed:
        t,wT,tt,A,_=hed[y_]; r=dp(y_+'Toes')-dp(y_+'Foot'); U_=P[y_+'UpperLeg']; bl=lambda th:t-qrot(qmul(q_ax(X,th),q[y_+'Foot']),np.broadcast_to(r,t.shape)); th=np.zeros(N); uz=lambda th:np.linalg.norm(bl(th)-U_,axis=1)/BACAK
        for s_ in np.arange(0,o.get('topuk',.45),.02): th=np.where((uz(th)>lim)&(th<s_+.02),th+.02,th)
        son=A[-1]; ger=th.copy(); G=int(.10*N)
        if o.get('ters'): dis=1
        for i in range(N): ger[i]=max(th[(i+k)%N]*(1-ss(abs(k)/G)) for k in range(-G,G+1))
        r_=np.arange(-9,10); g_=np.exp(-r_**2/18.); g_/=g_.sum(); ger=sum(g_[k]*np.roll(ger,-r_[k]) for k in range(19)); q[y_+'Foot']=qmul(q_ax(X,ger),q[y_+'Foot']); hed[y_]=(t,wT,tt,A,bl(0)); print('    topuk kalkışı°',np.degrees(ger.max()).round(),'evre',round(ger.argmax()/N,2),'uzanım',(np.linalg.norm(hed[y_][4]-U_,axis=1)/BACAK).max().round(3))
    P=fk_h(q,h); UZ=[np.linalg.norm(hed[y_][4]-P[y_+'UpperLeg'],axis=1)/BACAK for y_ in hed]; print('    uzanım tepe evre',[round(int(u.argmax())/N,2) for u in UZ],'temas evre',[(round(hed[y_][3][0]/N,2),round(hed[y_][3][-1]/N,2)) for y_ in hed])
    if o.get('dok'):
        y_='Left_'; A=hed[y_][3]; u=UZ[0]
        for i in A[::max(1,len(A)//8)]: print('     evre %.2f uzan %.3f bilek z %.2f y %.2f kalçaEkl y %.2f z %.2f'%((i%N)/N,u[i%N],hed[y_][4][i%N,2]*OLC,hed[y_][4][i%N,1]*OLC,P[y_+'UpperLeg'][i%N,1]*OLC,P[y_+'UpperLeg'][i%N,2]*OLC))
    for y_ in hed: ik(q,P,y_,hed[y_][4],1)
    P=fk_h(q,h); per=2/o['kad']; kay=[]
    for y_ in hed: A=hed[y_][3]; t=P[y_+'Toes']; z=t[A%N]; i=np.arange(len(A)-1); vx=np.diff(z[:,0])*N/per*OLC; vz=np.diff(z[:,2])*N/per*OLC+o['hiz']; kay.append(np.hypot(vx,vz).mean()*len(A)/N*per*100)
    diz=[np.degrees(np.arccos(np.clip(((P[a+'UpperLeg']-P[a+'LowerLeg'])*(P[a+'Foot']-P[a+'LowerLeg'])).sum(1)/np.linalg.norm(P[a+'UpperLeg']-P[a+'LowerLeg'],axis=1)/np.linalg.norm(P[a+'Foot']-P[a+'LowerLeg'],axis=1),-1,1))) for a in('Left_','Right_')]
    g=P['Neck']-P['Hips']; print('   ',rap,'temas',[round(hed[a][2],2) for a in hed],'kayma cm/adım',np.round(kay,1),'diz',[f'{d.min():.0f}..{d.max():.0f}' for d in diz],'eğim',np.degrees(np.arctan2(g[:,2],g[:,1])).mean().round(1),'kalça y',(h[:,1].mean()/dp('Hips')[1]).round(3),'zıplama cm',(np.ptp(h[:,1])*OLC*100).round(1))
    # evre hizası: 0 = sol ayak öne geçerken
    dz=P['Left_Foot'][:,2]-P['Right_Foot'][:,2]; z=np.where((dz<=0)&(np.roll(dz,-1)>0))[0][0]; z=z+(-dz[z])/(dz[(z+1)%N]-dz[z]); K=o.get('K',30); idx=(z+np.arange(K)*N/K)
    kay_=lambda x:(lambda t,i:sl(x[i%N],x[(i+1)%N],t-i) if x.shape[1]==4 else x[i%N]+(x[(i+1)%N]-x[i%N])*(t-i)[:,None])(idx,np.floor(idx).astype(int)); q={n:kay_(x) for n,x in q.items()}; h=kay_(h)
    W={n:qmul(q[n],np.broadcast_to(dq(n),q[n].shape)) for n in SIRA}; Lq={}
    for n in SIRA:
        u=W[UST[n]] if UST[n] in W else np.broadcast_to(H.dq[H.ust[H.ad[n]]],(K,4)); x=qnorm(qmul(qinv(u),W[n]))
        for i in range(1,K):
            if (x[i]*x[i-1]).sum()<0: x[i]=-x[i]
        Lq[n]=x
    ui=H.ust[H.ad['Hips']]; hl=qrot(np.broadcast_to(qinv(H.dq[ui]),(K,4)),h-H.dp[ui])/H.ds[ui]
    return dict(sure=per,hiz=o['hiz']/OLC,K=K,q=np.stack([Lq[n] for n in SIRA]),p=hl),P
if __name__=='__main__':
    import base64; A=json.load(open(sys.argv[1])); C={'kemik':SIRA,'klip':{}}; Pn={}
    for o in A: r,P=isle(o); Pn[o['ad']]=P; C['klip'][o['ad']]=dict(s=round(r['sure'],5),v=round(r['hiz'],5),k=r['K'],q=base64.b64encode(np.round(r['q']*32767).astype('<i2').tobytes()).decode(),p=base64.b64encode(np.round(r['p']*30000).astype('<i2').tobytes()).decode())
    json.dump(C,open(sys.argv[2],'w')); print('bayt',len(json.dumps(C)))
    if len(sys.argv)>3:
        from PIL import Image,ImageDraw; n=12; w,h=125,215; im=Image.new('RGB',(w*n,h*2*len(Pn)),'white'); g=ImageDraw.Draw(im); y_=lambda a:(a+'UpperLeg',a+'LowerLeg',a+'Foot',a+'Toes',a+'ToesEnd')
        LL=[(('Hips',)+y_('Left_'),(20,90,220)),(('Hips',)+y_('Right_'),(210,60,30)),(('Hips','Spine','Chest','UpperChest','Neck','Head'),(40,40,40))]+[(('UpperChest',a+'Shoulder',a+'UpperArm',a+'LowerArm',a+'Hand'),c) for a,c in(('Left_',(60,150,240)),('Right_',(240,130,90)))]
        for s,(ad,P) in enumerate(Pn.items()):
            for gor in(0,1):
                for k in range(n):
                    i=int(k*len(P['Hips'])/n); ex=2 if gor==0 else 0
                    for l,c in LL: g.line([(k*w+w*.5+(P[b][i][ex]-(0 if ex else .002))*190*(1 if ex else 1),(s*2+gor+1)*h-10-P[b][i][1]*190) for b in l],fill=c,width=3)
                g.text((4,(s*2+gor)*h+2),ad,fill=(0,0,0)); g.line([(0,(s*2+gor+1)*h-10),(w*n,(s*2+gor+1)*h-10)],fill=(150,150,150))
        im.save(sys.argv[3])
