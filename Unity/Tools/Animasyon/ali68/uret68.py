# (129) Kullanıcının Mixamo'dan kendi hesabıyla indirdiği iki "Strafe" (sol ve sağ, 29 kare, kusursuz döngü) → Ali'nin sola/sağa hareketi.
# Gövde, gidiş yönü +z olacak şekilde döndürülür, aktar.py'nin ayak kilidi uygulanır, sonuç geri döndürülür. Sol/Sag: kaydın kendi adımı. SolO/SagO: orta tempo. SolK/SagK: aynı hareketin geniş adımlı koşu temposu.
# kullanım: python -I uret68.py ham_sol.json ham_sag.json cikti.json bakis.jpg
import sys,base64; KOK='/tmp/claude-0/s/063057783081/scratchpad/v62/A/'; a_=sys.argv[1:]
exec(open(KOK+'aktar.py').read().split("\nif __name__")[0].replace('X=[1,0,0]','X=EKSEN').replace("(o['basz']/OLC","(o['basz'][y]/OLC")); from scipy.interpolate import CubicSpline
C_=np.array([[1,0,0],[0,0,1],[0,-1,0.]]); r3=lambda M:(lambda U:U/np.linalg.norm(U,axis=0))((C_@np.array(M)[:3,:3])); yer=lambda M:C_@np.array(M)[:3,3]; NK=29; GV=['Hips','Spine','Chest','UpperChest','Neck','Head']; C={}; Pn={}
def hazirla(dosya,yon): # yon +1: karakterin soluna (+x), -1: sağına
    D_=json.load(open(dosya)); RP={n:yer(m) for n,m in D_['rest'].items()}; RQ={n:r3(m) for n,m in D_['rest'].items()}; KR=D_['k'][:NK]; Y=q_ax([0,1,0],-yon*np.pi/2)
    hiza=lambda n:np.array([0,0,0,1.]) if n in GOV else (lambda y,u:q_iki(RP[y+'_'+COC[u]]-RP[n],dp(y+'_'+COC[u])-dp(n)))(*n.split('_'))
    Q={n:qmul(Y,qmul(q_mat(np.stack([r3(k[n])@RQ[n].T for k in KR])),qinv(hiza(n)))) for n in SIRA}
    T={k:qrot(Y,np.stack([yer(m[v]) for m in KR])) for k,v in {'LeftFoot':'Left_Foot','RightFoot':'Right_Foot','LeftToeBase':'Left_Toes','RightToeBase':'Right_Toes','Hips':'Hips'}.items()}
    l=lambda a,b:np.linalg.norm(RP[a]-RP[b]); return Q,T,1/30,l('Left_UpperLeg','Left_LowerLeg')+l('Left_LowerLeg','Left_Foot'),Y,KR
def dongu(Q,T,o,N):
    t=np.arange(N)*NK/N
    def f(x):
        x=x.copy()
        if x.shape[1]==4:
            for i in range(1,NK): x[i]*=np.sign((x[i]*x[i-1]).sum()) or 1
            if (x[0]*x[-1]).sum()<0: raise SystemExit('döngü işareti')
        r=CubicSpline(np.arange(NK+1),np.concatenate([x,x[:1]]),bc_type='periodic')(t); return qnorm(r) if x.shape[1]==4 else r
    T={k:f(x) for k,x in T.items()}; return {n:f(x) for n,x in Q.items()},T['Hips'],NK,min(T['LeftToeBase'][:,1].min(),T['RightToeBase'][:,1].min()),HV
for ad,d,yon in(('Ali_Sol',a_[0],1),('Ali_Sag',a_[1],-1)):
    Q,T,dt,bs,Y,KR=hazirla(d,yon); kaynak=lambda _:(Q,T,dt,bs); EKSEN=list(qrot(Y,np.array([1.,0,0])))
    AY='LeftToeBase' if yon>0 else 'RightToeBase'; HV=-np.diff(T[AY][10:19,2]).mean(); v=HV*30*BACAK/bs*OLC; KH=(T['Hips'][:,1].mean()-min(T['LeftToeBase'][:,1].min(),T['RightToeBase'][:,1].min())+dp('Left_Toes')[1]/(BACAK/bs))*(BACAK/bs)/dp('Hips')[1]
    print(ad,'doğal hız m/sn',round(v,3),'kalça',round(KH,3))
    for n in('Hips','Chest','UpperChest','Head'): f=qrot(qmul(qinv(Y),Q[n]),np.array([[0,0,1.]]*NK)); print('   ',n,'bakış yönü° ort',np.degrees(np.arctan2(f[:,0],f[:,2])).mean().round(1),'eğim',np.degrees(np.arcsin(f[:,1])).mean().round(1))
    # yüz ve göğüs ileri baksın: kaydın ortalama dönüklüğü bu hedeflere çekilir (− sağa dönük; tüfek sağ elde), salınım aynen kalır. Bacakların yönü değişmez, ayak yeri iki kemikli çözümle korunur
    HED=dict(zip(GV,(-28,-25,-23,-21,-10,0) if yon>0 else (26,14,2,-8,-4,0))); DON={}
    for n in GV: f=qrot(qmul(qinv(Y),Q[n]),np.array([[0,0,1.]]*NK)); DON[n]=q_ax([0,1,0],np.radians(HED[n])-np.arctan2(f[:,0].mean(),f[:,2].mean()))
    Q={n:qmul(DON[n if n in DON else 'UpperChest'],x) if not any(k in n for k in('Leg','Foot','Toes')) else x for n,x in Q.items()}
    ORT=dict(bas=-3,src='strafe',sim=0,yum=0,ileriS=1,K=36,N=144,esik=.013,gec=.12,topuk=.30)
    # koşu temposu: temas %31, adım 1.45 kat; 0.60 sn'lik tur
    for o in(dict(ORT,ad=ad,hiz=v,kad=2/(NK/30),kalca=KH),dict(ORT,ad=ad+'O',hiz=2.5,kad=2/.74,kalca=KH*.985,boy=1.2,temas=.42,basz={'Left_':.33+.05*yon,'Right_':.33-.05*yon}),dict(ORT,ad=ad+'K',hiz=float(a_[4]) if len(a_)>4 else 4.0,kad=2/.60,kalca=KH*.96,boy=1.45,temas=.31,topuk=.45,basz={'Left_':.36+.07*yon,'Right_':.36-.07*yon})):
        r,P=isle(o); Yi=qinv(Y); ui=H.ust[H.ad['Hips']]; u=H.dq[ui]; W=qmul(np.broadcast_to(u,(36,4)),r['q'][0]); q0=qnorm(qmul(qinv(u),qmul(Yi,W)))
        for i in range(1,36): q0[i]*=np.sign((q0[i]*q0[i-1]).sum())
        r['q'][0]=q0; w=qrot(np.broadcast_to(u,(36,4)),r['p']*H.ds[ui])+H.dp[ui]; w=qrot(Yi,w); r['p']=qrot(np.broadcast_to(qinv(u),(36,4)),w-H.dp[ui])/H.ds[ui]
        C[o['ad']]=dict(s=round(r['sure'],5),v=round(r['hiz'],5),k=36,q=base64.b64encode(np.round(r['q']*32767).astype('<i2').tobytes()).decode(),p=base64.b64encode(np.round(r['p']*30000).astype('<i2').tobytes()).decode()); Pn[o['ad']]={n:qrot(Yi,x) for n,x in P.items()}
json.dump(C,open(a_[2],'w')); print({k:(c['s'],c['v']) for k,c in C.items()})
from PIL import Image,ImageDraw; n=11; w,h=170,200; y_=lambda a:(a+'UpperLeg',a+'LowerLeg',a+'Foot',a+'Toes',a+'ToesEnd')
LL=[(('Hips',)+y_('Left_'),(20,90,220)),(('Hips',)+y_('Right_'),(210,60,30)),(('Hips','Spine','Chest','UpperChest','Neck','Head'),(40,40,40))]+[(('UpperChest',a+'Shoulder',a+'UpperArm',a+'LowerArm',a+'Hand'),c) for a,c in(('Left_',(60,150,240)),('Right_',(240,130,90)))]
im=Image.new('RGB',(w*n,h*6),'white'); g=ImageDraw.Draw(im)
for s,(ad,P) in enumerate(Pn.items()):
    for k in range(n):
        i=int(k*len(P['Hips'])/n)
        for l,c in LL: g.line([(k*w+w*.5+P[b][i][0]*180,(s+1)*h-10-P[b][i][1]*180) for b in l if b in P],fill=c,width=3)
    g.text((4,s*h+2),ad+' (onden)',fill=(0,0,0)); g.line([(0,(s+1)*h-10),(w*n,(s+1)*h-10)],fill=(150,150,150))
im.save(a_[3],quality=88)
