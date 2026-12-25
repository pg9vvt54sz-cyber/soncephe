# sürüm 62: listedeki 23 hareket. CMU kayıtları -> Erkek iskeleti. python uret62.py [ad ...]  → klip62.json + g/serit62_*.jpg
import sys; AD=sys.argv[1:]; exec(open('uret55.py').read().split("\nif __name__")[0]); sys.argv=['x']
import os
KOL=[y+u for y in('Left_','Right_') for u in('Shoulder','UpperArm','LowerArm','Hand')]; Y1=[0,1,0]
def yon_kalca(q): # gidiş yönü: ayaktayken kalçanın önü, yatarken baş yönü
    f=qrot(q,np.array([[0,0,1.]]*len(q))); u=qrot(q,np.array([[0,1.,0]]*len(q))); w=ss(np.clip((.75-u[:,1:2])/.6,0,1)); v=f*(1-w)+u*w; return np.arctan2(v[:,0],v[:,2])
def al(o): # kes, kalça yönüne göre çevir, ölçekle, zemini bul → q (dünya farkı), h (kalça), T (kaynak eklem yerleri, hedef ölçeğinde)
    J=kaynak2(o['src'],o['kes']); Q,T,dt,bs=kaynak(f'bvh/{J}.bvh'); k=BACAK/bs; y=np.unwrap(yon_kalca(Q['Hips'])); i=o.get('yonK'); 
    m=np.median(y) if i is None else y[min(len(y)-1,int(i/dt))]; R=q_ax(Y1,-m+o.get('yaw',0)); Q={a:qmul(R,x) for a,x in Q.items()}; T={a:qrot(R,x)*k for a,x in T.items()}
    if o.get('ters'): Q={a:x[::-1].copy() for a,x in Q.items()}; T={a:x[::-1].copy() for a,x in T.items()}
    if o.get('ayna'): 
        Q={n:ayna_q(Q[es(n)]) for n in Q}; T={(a.replace('Left','#').replace('Right','Left').replace('#','Right')):x*np.array([-1,1,1]) for a,x in T.items()}
    return Q,T,dt
def dongu2(Q,T,dt,o):
    n=len(T['Hips']); KK=['Left_UpperLeg','Left_LowerLeg','Right_UpperLeg','Right_LowerLeg','Chest','Hips']; en=None; a0,a1=[int(x/dt) for x in o['L']]
    for a in range(1,n-a0-4):
        for L in range(a0,a1):
            if a+L+4>=n: break
            d=sum(2-abs((Q[x][a]*Q[x][a+L]).sum())-abs((Q[x][a+4]*Q[x][a+L+4]).sum()) for x in KK)*50
            if en is None or d<en[0]: en=(d,a,L)
    d,a,L=en; N=120; ph=np.arange(N)/N*L; ov=min(n-1-(a+L),int(.3*L)); w=ss(ph/ov) if ov>1 else np.ones(N); f=lambda x:(lambda A,B:sl(B,A,w) if x.shape[1]==4 else B+(A-B)*w[:,None])(orn(x,a+ph),orn(x,a+L+ph))
    v=(T['Hips'][a+L]-T['Hips'][a])/L; v[1]=0; hh=T['Hips']-v*np.arange(n)[:,None]; hh=hh-hh[a:a+L].mean(0)*np.array([1,0,1]); print(' ',o['ad'],'döngü',round(d,2),'a',round(a*dt,2),'L sn',round(L*dt,2),'hız',np.round(v/dt*OLC,2)); return {x:f(z) for x,z in Q.items()},f(hh),v/dt,L*dt
def yurut(o): # yana ve geriye yürüyüş: her yönde ayak kilidi. boy: adım büyütme, tempo: hızlandırma
    Q,T,dt=al(o); q,h,v,S=dongu2(Q,T,dt,o); N=len(h); s=o.get('yum',1.)*N/(S/dt); q={n:yumusat(x,s*(1.5 if n in GOV else 1)) for n,x in q.items()}; h=yumusat(h,s*1.5); g=o.get('boy',1.); X=[1,0,0]
    for n in GOV: q[n]=sl(np.repeat(q_ax(Y1,yon_kalca(q[n]).mean()*0)[None],N,0),q[n],1.) if n not in o.get('dik',{}) else sl(np.broadcast_to(np.array([0,0,0,1.]),q[n].shape),q[n],o['dik'][n])
    if 'bas' in o: 
        for n,w in(('Neck',.4),('Head',.85)): f=qrot(q[n],np.array([[0,0,1.]]*N)); p=np.arcsin(np.clip(f[:,1],-1,1)); q[n]=qmul(q_ax(X,(p-np.radians(o['bas']))*w),q[n])
    d=v/np.linalg.norm(v); yn=v if not o.get('yon') else np.array(o['yon'],float); u=np.array(o['yon'],float) if o.get('yon') else d # istenen yön
    a=np.arctan2(u[0],u[2])-np.arctan2(d[0],d[2]); a=np.arctan2(np.sin(a),np.cos(a)); print('   yön farkı°',np.degrees(a).round(1)); sp=np.linalg.norm(v)*g # iskelet birimi/sn (tempo öncesi)
    h=(h-h.mean(0))*np.array([o.get('salX',.7),o.get('zip',1),o.get('salX',.7)])+np.array([dp('Hips')[0],0,dp('Hips')[2]]); P=fk_h(q,h); YER=dp('Left_Toes')[1]; hed={}
    zem=min(P[y+'Toes'][:,1].min() for y in('Left_','Right_')); h=h+np.array([0,YER-zem,0]); P=fk_h(q,h); Rd=q_ax(Y1,a)
    for y in('Left_','Right_'):
        t=P[y+'Toes'].copy(); r=t-np.array([dp('Hips')[0],0,dp('Hips')[2]]); r=qrot(np.broadcast_to(Rd,(N,4)),r) if abs(a)>1e-3 else r; al_=(r*u).sum(1); ort=np.array([np.cos(0),0,0]); r=r+u*(al_*(g-1))[:,None]; t=r+np.array([dp('Hips')[0],0,dp('Hips')[2]]); t[:,0]+=(1 if y=='Left_' else -1)*o.get('ac',0)
        yk=t[:,1]-YER; es_=o.get('esik',.014); yk=yk-yk.min(); i0=int(np.argmin(yk)); A=[i0]
        while yk[(A[0]-1)%N]<es_ and len(A)<int(N*.72): A.insert(0,A[0]-1)
        while yk[(A[-1]+1)%N]<es_ and len(A)<int(N*.72): A.append(A[-1]+1)
        A=np.array(A); im=A%N; mid=t[im].mean(0); F=np.zeros((N,3)); wT=np.zeros(N); wT[im]=1
        hd=mid[None]-u*(sp*S*(A-A.mean())/N)[:,None]; hd[:,1]=YER; dF=hd-t[im]; F[im]=dF; bos=N-len(A)
        for k in range(1,bos+1): x=k/(bos+1); F[(A[-1]+k)%N]=dF[-1]*(1-ss(x*1.6))+dF[0]*ss(max(0,x*1.6-.6)) # havada düzeltme yumuşakça öteki basışa geçer
        for k in range(1,9): w=1-ss(k/8); wT[(A[0]-k)%N]=max(wT[(A[0]-k)%N],w); wT[(A[-1]+k)%N]=max(wT[(A[-1]+k)%N],w)
        print('   ',y,'temas',round(len(A)/N,2),'düzeltme cm',np.round(np.abs(dF).max(0)*OLC*100,1)); t=t+F; t[:,1]=np.maximum(t[:,1],YER); hed[y]=[t,wT]
    for y,(t,wT) in hed.items():
        f=qrot(q[y+'Toes'],np.array([[0,0,1.]]*N)); yw=q_ax(Y1,np.arctan2(f[:,0],f[:,2])); q[y+'Toes']=sl(q[y+'Toes'],yw,wT*.9); r=dp(y+'Toes')-dp(y+'Foot')
        for _ in range(3): bil=t-qrot(q[y+'Foot'],np.broadcast_to(r,t.shape)); e=np.clip(dp(y+'Foot')[1]*.98-bil[:,1],0,None)/np.linalg.norm(r); q[y+'Foot']=qmul(q_ax(X,e*1.05),q[y+'Foot'])
        hed[y].append(t-qrot(q[y+'Foot'],np.broadcast_to(r,t.shape)))
    h[:,1]+=dp('Hips')[1]*o['kalca']-h[:,1].mean(); P=fk_h(q,h); uz=[np.linalg.norm(hed[y][2]-P[y+'UpperLeg'],axis=1).max()/BACAK for y in hed]; print('    uzanım',np.round(uz,3))
    for y in hed: ik(q,P,y,hed[y][2],1)
    P=fk_h(q,h); K=o.get('K',32); dz=P['Left_Foot'][:,2]-P['Right_Foot'][:,2]; i=np.arange(K)*N/K; i0=np.floor(i).astype(int); kes_=lambda x:(sl(x[i0%N],x[(i0+1)%N],i-i0) if x.shape[1]==4 else x[i0%N]+(x[(i0+1)%N]-x[i0%N])*(i-i0)[:,None]); q={n:kes_(x) for n,x in q.items()}; h=kes_(h); te=o.get('tempo',1.)
    print('    doğal hız m/s',round(sp*te*OLC,2),'adım/sn',round(2*te/S*o.get('adim',1),2)); return paket(q,h,S/te,sp*te,K),fk_h(q,h)
ALT=[y+u for y in('Left_','Right_') for u in('Foot','Toes','ToesEnd','LowerLeg')]
def zemine(q,h,o): # hiçbir diz/ayak/el yerin altına girmez; en alçak nokta yere değer
    P=fk_h(q,h); pay={'Foot':dp('Left_Foot')[1]*.55,'Toes':dp('Left_Toes')[1],'ToesEnd':dp('Left_ToesEnd')[1],'LowerLeg':.030,'Hand':.018,'Hips':.066}; e=np.stack([pay[n.split('_')[-1]]-P[n][:,1] for n in ALT+['Left_Hand','Right_Hand','Hips'] if n!='Hips' or o.get('yat')],1).max(1)
    r=np.arange(-6,7); g=np.exp(-r*r/18.); g/=g.sum(); N=len(e); e=np.array([sum(g[j]*e[min(N-1,max(0,i+r[j]))] for j in range(13)) for i in range(N)]); h=h.copy(); h[:,1]+=e if not o.get('hava') else 0; return h
def duz(x,s): # döngüsüz yumuşatma
    r=np.arange(-int(3*s)-1,int(3*s)+2); g=np.exp(-r*r/2/s/s); g/=g.sum(); N=len(x); o=np.zeros_like(x)
    for i in range(N): b=x[np.clip(i+r,0,N-1)]; b=np.where((b*x[i]).sum(1,keepdims=True)<0,-b,b) if x.shape[1]==4 else b; o[i]=(b*g[:,None]).sum(0)
    return qnorm(o) if x.shape[1]==4 else o
def tekil(o): # tek seferlik geçiş (eğilme, yatma, kalkma, zıplama): kare aralığı olduğu gibi, istenen sürede
    Q,T,dt=al(o); n=len(T['Hips']); K=o['K']; s=o.get('yum',2.); u=np.linspace(0,1,K+1); u=np.interp(u,*zip(*o['zaman'])) if o.get('zaman') else u; ix=u*(n-1)
    q={a:orn(duz(x,s),ix) for a,x in Q.items()}; hh=duz(T['Hips'],s); 
    if o.get('zemin','kaynak')=='kaynak': hh=hh-np.array([0,min(T[a][:,1].min() for a in('LeftToeBase','RightToeBase'))-dp('Left_Toes')[1],0])
    h=orn(hh,ix); c=orn((T['LeftFoot']+T['RightFoot'])/2,ix); H0=dp('Hips'); 
    if o.get('hava'): h=h.copy(); h[:,1]=h[:,1].mean()*0+dp('Hips')[1]*np.interp(np.linspace(0,1,K+1),*zip(*o['kalcaY'])); h[:,0]=H0[0]; h[:,2]=H0[2]
    else: # kalça bitişte ve başta köke göre istenen yerde: aradaki kayma ayaklara değil gövdeye yayılır
        for e in(0,2): a,b=h[0,e],h[-1,e]; w=ss(np.linspace(0,1,K+1)); h[:,e]=h[:,e]-(a+(b-a)*w)+H0[e]+(o.get('z0',0)*(1-w)+o.get('z1',0)*w if e==2 else 0)
    y=yon_kalca(q['Hips']); y=np.unwrap(y); 
    if o.get('duzYon',1): w=q_ax(Y1,-(y[0]+(y[-1]-y[0])*ss(np.linspace(0,1,K+1)))); q={a:qmul(w,x) for a,x in q.items()}
    q,h=uclar(q,h,o)
    if not o.get('hava'): h=zemine(q,h,o)
    return q,h,o['sure']
def bekle(o): # yerinde duran döngü (diz çökük, yatık): poz kaydı, ayak ve dizler sabit
    Q,T,dt=al(o); q,h,v,S=dongu2(Q,T,dt,o); N=len(h); so=o.get('son',.5); q={n:yumusat(x,o.get('yum',4)) for n,x in q.items()}; h=yumusat(h,o.get('yum',4)); zem=min(T[a][:,1].min() for a in('LeftToeBase','RightToeBase')); h=h-np.array([0,zem-dp('Left_Toes')[1],0])
    for n in q: m=qnorm(np.where((q[n]*q[n][:1]).sum(1,keepdims=True)<0,-q[n],q[n]).mean(0,keepdims=True)); q[n]=sl(np.repeat(m,N,0),q[n],so)
    m=h.mean(0); h=(h-m)*so+np.array([dp('Hips')[0],m[1],dp('Hips')[2]+o.get('z',0)]); y=yon_kalca(q['Hips']).mean(); R=q_ax(Y1,-y); q={a:qmul(R,x) for a,x in q.items()}
    if o.get('dirsek'): q,h=dirsek(q,h,o)
    P=fk_h(q,h); hed={}
    e=zemine(q,h,o)[:,1].mean()-h[:,1].mean(); h[:,1]+=e; P=fk_h(q,h)
    for y_ in('Left_','Right_'):
        for u in('Foot','Toes'): q[y_+u]=np.repeat(qnorm(np.where((q[y_+u]*q[y_+u][:1]).sum(1,keepdims=True)<0,-q[y_+u],q[y_+u]).mean(0,keepdims=True)),N,0)
        hed[y_]=np.repeat(P[y_+'Foot'].mean(0)[None],N,0); ik(q,P,y_,hed[y_])
    SERB[o['ad']]=(q,h); K=o.get('K',40); i=(np.arange(K)*N/K).astype(int); return {n:x[i] for n,x in q.items()},h[i],S/o.get('hizla',1)
def cevir(q,P,n,c,yon): # kemiği, ucu verilen dünya yönüne bakacak biçimde çevirir
    a=P[c]-P[n]; a=a/np.linalg.norm(a,axis=1,keepdims=True); b=np.array(yon,float); b=np.repeat((b/np.linalg.norm(b))[None],len(a),0); w=1+(a*b).sum(1,keepdims=True); d=np.concatenate([np.cross(a,b),w],1); d/=np.linalg.norm(d,axis=1,keepdims=True); return d
def dirsek(q,h,o): # yatarken göğüs dirseklerin üstünde kalkar, baş karşıya bakar
    a=o['dirsek']; X_=[1,0,0]
    for n,w in[('Spine',.45),('Chest',.8),('UpperChest',1),('Neck',1.25),('Head',1.7)]+[(y+u,1) for y in('Left_','Right_') for u in('Shoulder','UpperArm','LowerArm','Hand')]: q[n]=qmul(q_ax(X_,-a*w),q[n])
    for y,g in(('Left_',1),('Right_',-1)):
        for n,c,v in(('UpperArm','LowerArm',[.34*g,-.82,.46]),('LowerArm','Hand',[-.32*g,-.10,.94])):
            P=fk_h(q,h); d=cevir(q,P,y+n,y+c,v)
            for m in(['UpperArm','LowerArm','Hand'] if n=='UpperArm' else ['LowerArm','Hand']): q[y+m]=qmul(d,q[y+m])
    return q,h
def gec(o): # duruştan duruşa, ayaklar yere basılı: alçalma eğrisi ve gövde eğimi kayıttan
    Q,T,dt=al(o); K=o['K']; ix=np.linspace(0,len(T['Hips'])-1,K+1); y=duz(T['Hips'],3)[:,1]; w=orn(((y-y[0])/(y[-1]-y[0]))[:,None],ix)[:,0]; w=np.clip(w,-.05,1.08); u=ss(np.linspace(0,1,K+1)); w=w*(1-u**8)+u**8; w[0]=0
    a=qrot(Q['UpperChest'],np.array([[0,1.,0]]*len(y))); p=duz(np.arctan2(a[:,2],a[:,1])[:,None],3); p=orn(p,ix)[:,0]; p=p-(p[0]+(p[-1]-p[0])*w); p=np.clip(p,-.35,.35)*o.get('govde',.8)*np.sin(np.pi*np.linspace(0,1,K+1))
    (qa,ha),(qb,hb)=SERB[o['bas']],SERB[o['bit']]; q={n:sl(np.repeat(qa[n][:1],K+1,0),np.repeat(qb[n][:1],K+1,0),w) for n in qa}; h=ha[:1]+(hb[:1]-ha[:1])*w[:,None]
    for n,k in[('Hips',.2),('Spine',.6),('Chest',.85),('UpperChest',1),('Neck',.5),('Head',.1)]+[(n,1) for n in KOL]: q[n]=qmul(q_ax([1,0,0],p*k),q[n])
    Pa,Pb=fk_h(qa,ha),fk_h(qb,hb); P=fk_h(q,h)
    for y_ in('Left_','Right_'): ik(q,P,y_,Pa[y_+'Foot'][:1]+(Pb[y_+'Foot'][:1]-Pa[y_+'Foot'][:1])*w[:,None],1)
    return q,h,o['sure']
def uclar(q,h,o): # kaydın başı ve sonu oyundaki duruşla aynı pozdan geçer
    K=len(h)-1; u=np.linspace(0,1,K+1)
    for ad,w in((o.get('bas'),1-ss(u/o.get('basP',.3))),(o.get('bit'),ss((u-1+o.get('bitP',.25))/o.get('bitP',.25)))):
        if ad: qa,ha=SERB[ad]; q={n:sl(q[n],np.repeat(qa[n][:1],K+1,0),w) for n in q}; h=h+(ha[:1]-h)*w[:,None]
    return q,h
def surun(o): # karın üstü sürünme: gövde yatış kaydı, bacakların çekilme sırası ve kalça salınımı emekleme kaydından
    qa,ha=SERB[o['temel']]; Q,T,dt=al(o); q0,h0,v,S=dongu2(Q,T,dt,o); N=o['K']; i=(np.arange(N)*len(h0)/N).astype(int); A={}
    for y in('Left_','Right_'): d=qrot(q0[y+'UpperLeg'],np.array([[0,-1.,0]]*len(h0))); f=yumusat(np.arctan2(d[:,2],-d[:,1])[:,None],5)[i,0]; A[y]=(f-f.min())/np.ptp(f)
    f=lambda n,e:(lambda z:z-z.mean())(yumusat(np.unwrap(np.arctan2(*[(lambda r:(r[:,0],r[:,2]) if e=='y' else (r[:,1],r[:,0]))(qrot(q0[n],np.array([[0,0,1.] if e=='y' else [1.,0,0]]*len(h0))))][0]))[:,None],5)[i,0])
    hy=np.clip(f('Hips','y'),-.25,.25); q={n:np.repeat(x[:1],N,0) for n,x in qa.items()}; h=np.repeat(ha[:1],N,0); print('  ',o['ad'],'kalça salınımı°',np.degrees(np.ptp(hy)).round(1),'sol-sağ ilişki',np.corrcoef(A['Left_'],A['Right_'])[0,1].round(2))
    Z=[0,0,1]; g=o.get('gen',1.); hy=hy*o.get('kalcaS',.9)+ (A['Left_']-A['Right_'])*-.07
    for n,k in[('Hips',1),('Spine',.45),('Chest',-.2),('UpperChest',-.6),('Neck',-.3),('Head',0)]+[(n,-.6) for n in KOL]: q[n]=qmul(q_ax(Y1,hy*k),qmul(q_ax(Z,(A['Left_']-A['Right_'])*.10*k),q[n]))
    for y,i_ in(('Left_',-1),('Right_',1)):
        a=A[y]*g; q[y+'UpperLeg']=qmul(q_ax(Y1,i_*(.10+a*.95)),qmul(q_ax(Z,i_*a*.75),q[y+'UpperLeg'])); q[y+'LowerLeg']=qmul(q_ax(Y1,i_*(.05-a*.40)),qmul(q_ax(Z,i_*a*.9),q[y+'LowerLeg']))
        for u in('Foot','Toes'): q[y+u]=qmul(q_ax(Y1,i_*(.05-a*.35)),qmul(q_ax(Z,i_*(.35+a*.7)),q[y+u]))
        k=A['Right_' if y=='Left_' else 'Left_']-.5
        for u in('UpperArm','LowerArm','Hand'): q[y+u]=qmul(q_ax([1,0,0],-k*.85 if u=='UpperArm' else k*.12),q[y+u])
    h=h+np.stack([(A['Left_']-A['Right_'])*.012,np.abs(A['Left_']-A['Right_'])*.010,0*hy],1); h=zemine(q,h,dict(yat=1)); P=fk_h(q,h); yol=np.mean([np.ptp(P[y+'Foot'][:,2]) for y in('Left_','Right_')]); te=o['sure']; return q,h,te,2*yol/te*.9
def cek(Pn,dos,n=12):
    from PIL import Image,ImageDraw; w,h=140,190; im=Image.new('RGB',(w*n,h*2*len(Pn)),'white'); g=ImageDraw.Draw(im); y_=lambda a:(a+'UpperLeg',a+'LowerLeg',a+'Foot',a+'Toes',a+'ToesEnd')
    LL=[(('Hips',)+y_('Left_'),(20,90,220)),(('Hips',)+y_('Right_'),(210,60,30)),(('Hips','Spine','Chest','UpperChest','Neck','Head'),(40,40,40))]+[(('UpperChest',a+'Shoulder',a+'UpperArm',a+'LowerArm',a+'Hand'),c) for a,c in(('Left_',(60,150,240)),('Right_',(240,140,60)))]
    for s,(ad,P) in enumerate(Pn.items()):
        for gor in(0,1):
            for k in range(n):
                N=len(P['Hips']); i=int(k*N/n) if ad not in TEK else int(round(k*(N-1)/(n-1))); ex=2 if gor==0 else 0
                for l,c in LL: g.line([(k*w+w*.5+P[b][i][ex]*150,(s*2+gor+1)*h-12-P[b][i][1]*150) for b in l],fill=c,width=3)
            g.text((4,(s*2+gor)*h+2),ad,fill=(0,0,0)); g.line([(0,(s*2+gor+1)*h-12),(w*n,(s*2+gor+1)*h-12)],fill=(150,150,150))
    im.save(dos,quality=88)
exec(open('ayar62.py').read())
