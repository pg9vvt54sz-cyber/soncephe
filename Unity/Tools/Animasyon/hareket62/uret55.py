# sürüm 54 (Çanakkale) savaş klipleri: CMU mocap -> Erkek iskeleti
import sys; sys.argv=['x']; exec(open('aktar.py').read().split("if __name__")[0])
import json,base64
SERB={}
def kaynak2(ad,kes,yonK=None):
    J,dt,D=oku(f'bvh/{ad}.bvh'); D=D[1:]; a,b=int(kes[0]/dt),int(kes[1]/dt); D=D[a:b]; st=max(1,int(round(1/60/dt))); D=D[::st]; open(f'bvh/_{ad}_k.bvh','w').write(open(f'bvh/{ad}.bvh').read().split('MOTION')[0]+f'MOTION\nFrames: {len(D)+1}\nFrame Time: {dt*st}\n'+'\n'.join(' '.join(f'{x:.5f}' for x in r) for r in np.vstack([D[:1],D]))+'\n'); return f'_{ad}_k'
def yon_kalca(q): f=qrot(q,np.array([[0,0,1.]]*len(q))); return np.arctan2(f[:,0],f[:,2])
def paket(q,h,sure,hiz,K,ek={}):
    N=len(h); q=dict(q); W={n:qmul(q[n],np.broadcast_to(dq(n),q[n].shape)) for n in q}; Lq=[]
    for n in SIRA:
        u=W[UST[n]] if UST[n] in W else np.broadcast_to(H.dq[H.ust[H.ad[n]]],(N,4)); x=qnorm(qmul(qinv(u),W[n]))
        for i in range(1,N):
            if (x[i]*x[i-1]).sum()<0: x[i]=-x[i]
        Lq.append(x)
    ui=H.ust[H.ad['Hips']]; hl=qrot(np.broadcast_to(qinv(H.dq[ui]),(N,4)),h-H.dp[ui])/H.ds[ui]
    return dict(s=round(sure,5),v=round(hiz,5),k=K,q=base64.b64encode(np.round(np.stack(Lq)*32767).astype('<i2').tobytes()).decode(),p=base64.b64encode(np.round(hl*30000).astype('<i2').tobytes()).decode(),**ek)
def serbest(o): # merdiven, bekleme: en benzer iki poz arası döngü
    J=kaynak2(o['src'],o['kes']); Q,T,dt,bs=kaynak(f'bvh/{J}.bvh'); k=BACAK/bs; n=len(T['Hips']); y=yon_kalca(Q['Hips']); 
    y=np.unwrap(y); m=np.median(y); Y=q_ax([0,1,0],-m)
    Q={a:qmul(Y,x) for a,x in Q.items()}; T={a:qrot(Y,x) for a,x in T.items()}
    KK=['Left_UpperLeg','Left_LowerLeg','Right_UpperLeg','Right_LowerLeg','Left_UpperArm','Right_UpperArm','Chest','Left_LowerArm','Right_LowerArm','Hips']; en=None
    for a in range(1,n-int(o['L'][0]/dt),2):
        for L in range(int(o['L'][0]/dt),int(o['L'][1]/dt),2):
            if a+L+3>=n: break
            d=sum(1-abs((Q[x][a]*Q[x][a+L]).sum())+1-abs((Q[x][a+3]*Q[x][a+L+3]).sum()) for x in KK)*50
            if o.get('ayak'): 
                sab=sum(np.ptp(T[f][a:a+L,i]) for f in('LeftFoot','RightFoot') for i in(0,2)); d+=sab*o['ayak']
            if en is None or d<en[0]: en=(d,a,L)
    d,a,L=en; N=o['K']; ph=np.arange(N)/N*L; ov=min(n-1-(a+L),int(.25*L)); w=ss(ph/ov) if ov>1 else np.ones(N); f=lambda x:(lambda A,B:sl(B,A,w) if x.shape[1]==4 else B+(A-B)*w[:,None])(orn(x,a+ph),orn(x,a+L+ph)); 
    v=(T['Hips'][a+L]-T['Hips'][a])/L; hh=T['Hips']-v*np.arange(n)[:,None]*np.array([1,1,1]); q={x:f(z) for x,z in Q.items()}; h=f(hh); s=o.get('yum',1.)*N/L; q={x:yumusat(z,s) for x,z in q.items()}; h=yumusat(h,s)
    h=(h-h.mean(0))*k; print(o['ad'],'d',round(d,2),'a sn',round(a*dt,2),'L sn',round(L*dt,2),'yüksel m/s',round(v[1]/dt*k*OLC,3),'ov',ov,'yön',np.degrees(np.ptp(y[a:a+L])).round())
    if o['tur']=='merdiven':
        h=h*np.array([.6,1,.6])+np.array([0,dp('Hips')[1]*o.get('kalca',1.),dp('Hips')[2]]); 
        for n_,w_ in(('Hips',.35),('Spine',.6),('Chest',.85),('UpperChest',1),('Neck',.6),('Head',.3)): q[n_]=qmul(q_ax([1,0,0],o.get('egim',0)*w_),q[n_])
        P=fk_h(q,h); print('  el z',[(round(P[a+'Hand'][:,2].max()*OLC,2),round(np.median(P[a+'Hand'][:,2])*OLC,2)) for a in('Left_','Right_')],'parmak ucu z',[(round(P[a+'ToesEnd'][:,2].max()*OLC,2)) for a in('Left_','Right_')],'el y',[(round(P[a+'Hand'][:,1].min()*OLC,2),round(P[a+'Hand'][:,1].max()*OLC,2)) for a in('Left_','Right_')],'ayak y',[(round(P[a+'Toes'][:,1].min()*OLC,2),round(P[a+'Toes'][:,1].max()*OLC,2)) for a in('Left_','Right_')]); return paket(q,h,L*dt/o.get('hizla',1),0,N,{'y':round(v[1]/dt*k*o.get('hizla',1),5)}),P
    # bekleme: ayaklar yere kilitli, kalça serbest nefes alır
    if o.get('son'):
        for n_ in q: q[n_]=sl(np.repeat(qnorm(np.where((q[n_]*q[n_][:1]).sum(1,keepdims=True)<0,-q[n_],q[n_]).mean(0,keepdims=True)),N,0),q[n_],o['son'])
        h=h*o['son']
    if o.get('egim'):
        for n_,w_ in[('Hips',.25),('Spine',.6),('Chest',.85),('UpperChest',1),('Neck',.6),('Head',.2)]+[(y_+u_,1) for y_ in('Left_','Right_') for u_ in('Shoulder','UpperArm','LowerArm','Hand')]: q[n_]=qmul(q_ax([1,0,0],o['egim']*w_),q[n_])
    h=h*np.array([.8,1,.8])+np.array([0,dp('Hips')[1]*o['kalca'],dp('Hips')[2]]); P=fk_h(q,h)
    if o.get('ayna'): pass
    hed={}
    for y_ in('Left_','Right_'):
        fq=q[y_+'Foot']; r=dp(y_+'Toes')-dp(y_+'Foot'); m=qnorm(fq.mean(0,keepdims=True)); ff=qrot(q[y_+'Toes'],np.array([[0,0,1.]]*N)); yw=np.arctan2(ff[:,0].mean(),ff[:,2].mean()); q[y_+'Toes']=np.repeat(q_ax([0,1,0],yw)[None],N,0); q[y_+'Foot']=np.repeat(q_ax([0,1,0],yw)[None],N,0)
        t=P[y_+'Foot'].mean(0); t[1]=dp(y_+'Foot')[1]; t[0]*=o.get('acik',1); hed[y_]=np.repeat(t[None],N,0); print('   ayak',y_,np.round(t*OLC,2),'yön',np.degrees(yw).round())
    P=fk_h(q,h); uz=[np.linalg.norm(hed[y_]-P[y_+'UpperLeg'],axis=1)/BACAK for y_ in hed]; print('   uzanım',[round(u.max(),3) for u in uz])
    for y_ in hed: ik(q,P,y_,hed[y_],1)
    P=fk_h(q,h); SERB[o['ad']]=(q,h); return paket(q,h,L*dt/o.get('hizla',1),0,N),P
if __name__=='__main__':
    A=json.load(open('ayar55.json')); C={}; Pn={}
    for o in A:
        if o.get('tur'): r,P=serbest(o); C[o['ad']]=r
        else:
            if 'kes' in o: o['src']=kaynak2(o['src'],o['kes'])
            r,P=isle(o); C[o['ad']]=dict(s=round(r['sure'],5),v=round(r['hiz'],5),k=r['K'],q=base64.b64encode(np.round(r['q']*32767).astype('<i2').tobytes()).decode(),p=base64.b64encode(np.round(r['p']*30000).astype('<i2').tobytes()).decode())
        Pn[o['ad']]=P
    json.dump(C,open('klip55.json','w')); print('bayt',len(json.dumps(C)))
    from PIL import Image,ImageDraw; n=10; w,h=150,230; im=Image.new('RGB',(w*n,h*2*len(Pn)),'white'); g=ImageDraw.Draw(im); y_=lambda a:(a+'UpperLeg',a+'LowerLeg',a+'Foot',a+'Toes',a+'ToesEnd')
    LL=[(('Hips',)+y_('Left_'),(20,90,220)),(('Hips',)+y_('Right_'),(210,60,30)),(('Hips','Spine','Chest','UpperChest','Neck','Head'),(40,40,40))]+[(('UpperChest',a+'Shoulder',a+'UpperArm',a+'LowerArm',a+'Hand'),c) for a,c in(('Left_',(60,150,240)),('Right_',(240,120,60)))]
    for s,(ad,P) in enumerate(Pn.items()):
        for gor in(0,1):
            for k in range(n):
                i=int(k*len(P['Hips'])/n); ex=2 if gor==0 else 0
                for l,c in LL: g.line([(k*w+w*.5+P[b][i][ex]*180,(s*2+gor+1)*h-14-P[b][i][1]*180) for b in l],fill=c,width=3)
            g.text((4,(s*2+gor)*h+2),ad,fill=(0,0,0)); g.line([(0,(s*2+gor+1)*h-14),(w*n,(s*2+gor+1)*h-14)],fill=(150,150,150))
    im.save('serit55.png')
