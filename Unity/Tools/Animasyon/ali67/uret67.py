# (128) Kullanıcının Mixamo'dan kendi hesabıyla indirdiği "Running" (FBX, 18 kare, 30 kare/sn, kusursuz döngü) → Ali'nin varsayılan koşusu, silahlı ve silahsız.
# Kemik dönüşleri bağlanma duruşu farkıyla aktarılır, ayaklar yere kilitlenir, ara kareler döngüsel eğriyle bulunur (titremez). Ali_Kos aynı hareketin adımı %14 kısaltılmış hâli.
# kullanım: python -I uret67.py ham.json klip66.json bakis.jpg
import sys,os; KOK='/tmp/claude-0/s/063057783081/scratchpad/v62/A/'; a_=sys.argv[1:]
exec(open(KOK+'aktar.py').read().split("\nif __name__")[0]); import base64
D_=json.load(open(a_[0])); C_=np.array([[1,0,0],[0,0,1],[0,-1,0.]]); r3=lambda M:(lambda U:U/np.linalg.norm(U,axis=0))((C_@np.array(M)[:3,:3])); yer=lambda M:C_@np.array(M)[:3,3]
RP={n:yer(m) for n,m in D_['rest'].items()}; RQ={n:r3(m) for n,m in D_['rest'].items()}; NK=18; KR=D_['k'][:NK]; from scipy.interpolate import CubicSpline
def hiza(n): # kaynak dinlenme yönü -> hedef dinlenme yönü
    if n in GOV: return np.array([0,0,0,1.])
    y,u=n.split('_'); a=q_iki(RP[y+'_'+COC[u]]-RP[n],dp(y+'_'+COC[u])-dp(n)); return a
def kaynak(_):
    Q={n:qmul(q_mat(np.stack([r3(k[n])@RQ[n].T for k in KR])),qinv(hiza(n))) for n in SIRA}; ad={'LeftFoot':'Left_Foot','RightFoot':'Right_Foot','LeftToeBase':'Left_Toes','RightToeBase':'Right_Toes','Hips':'Hips'}
    T={k:np.stack([yer(m[v]) for m in KR]) for k,v in ad.items()}; l=lambda a,b:np.linalg.norm(RP[a]-RP[b]); return Q,T,1/30,l('Left_UpperLeg','Left_LowerLeg')+l('Left_LowerLeg','Left_Foot')
def dongu(Q,T,o,N): # kayıt zaten kusursuz döngü: yalnız sık örneklenir (döngüsel)
    t=np.arange(N)*NK/N
    def f(x):
        x=x.copy()
        if x.shape[1]==4:
            for i in range(1,NK): x[i]*=np.sign((x[i]*x[i-1]).sum()) or 1
            if (x[0]*x[-1]).sum()<0: raise SystemExit('döngü işareti')
        r=CubicSpline(np.arange(NK+1),np.concatenate([x,x[:1]]),bc_type='periodic')(t); return qnorm(r) if x.shape[1]==4 else r
    z=T['LeftToeBase'][6:10,2]; v=-np.diff(z).mean(); T={k:f(x) for k,x in T.items()}; zem=min(T['LeftToeBase'][:,1].min(),T['RightToeBase'][:,1].min()); return {n:f(x) for n,x in Q.items()},T['Hips'],NK,zem,v
Q,T,dt,bs=kaynak(0); v=-np.diff(T['LeftToeBase'][6:10,2]).mean()*30*BACAK/bs*OLC; KH=(T['Hips'][:,1].mean()-T['LeftToeBase'][:,1].min()+dp('Left_Toes')[1]/(BACAK/bs))*(BACAK/bs)/dp('Hips')[1]; print('doğal hız m/sn',round(v,2),'kalça',round(KH,3),'bacak oranı',round(BACAK/bs,3))
K_=2/(NK/30); ORT=dict(sim=0,yum=0,ileriS=1,kalca=KH,K=36,N=144,esik=.006,gec=.12,topuk=.30); C={}; Pn={}
BOG=[y+'_'+f+b for y in('Left','Right') for f in('Thumb','Index','Middle','Ring','Little','Pinky') for b in('Proximal','Intermediate','Distal','1','2','3')]; PR=[n for n in D_['rest'] if n in H.ad and n not in SIRA and n.startswith(('Left_','Right_')) and any(p in n for p in('Thumb','Index','Middle','Ring','Pinky','Little')) and not n.endswith('End')]; print('parmak',len(PR),PR[:4])
def yon(n): c=[k for k,v in D_['par'].items() if v==n and k in H.ad and not k.endswith('End')]; return q_iki(RP[c[0]]-RP[n],dp(c[0])-dp(n)) if c else yon(D_['par'][n])
PQ={}; WQ=lambda n:qmul(Q[n] if n in Q else qmul(q_mat(np.stack([r3(k[n])@RQ[n].T for k in KR])),qinv(yon(n))),np.broadcast_to(dq(n),(NK,4)))
for n in PR:
    l=qnorm(qmul(qinv(WQ(D_['par'][n])),WQ(n))); l*=np.sign((l*l[:1]).sum(1,keepdims=True)); m=l.mean(0); PQ[n]=[round(float(v),4) for v in m/np.linalg.norm(m)]; sp=np.degrees(2*np.arccos(np.clip((l@(m/np.linalg.norm(m))),-1,1))).max()
    if sp>4: print('  parmak oynuyor',n,round(sp,1))
for o in (dict(ORT,ad='Ali_Kos',src='Running',hiz=v*.86,kad=K_,boy=.86),dict(ORT,ad='Ali_Depar',src='Running',hiz=v,kad=K_)):
    r,P=isle(o); C[o['ad']]=dict(s=round(r['sure'],5),v=round(r['hiz'],5),k=r['K'],q=base64.b64encode(np.round(r['q']*32767).astype('<i2').tobytes()).decode(),p=base64.b64encode(np.round(r['p']*30000).astype('<i2').tobytes()).decode()); C[o['ad']]['f']=PQ; Pn[o['ad']]=P
json.dump(C,open(a_[1],'w'))
# bakış: üstte kaynak, altta sonuçlar
from PIL import Image,ImageDraw; n=11; w,h=130,200; y_=lambda a:(a+'UpperLeg',a+'LowerLeg',a+'Foot',a+'Toes',a+'ToesEnd'); Pn={'kaynak':{b:np.stack([yer(m[b]) for m in KR]) for b in KR[0]},**Pn}
LL=[(('Hips',)+y_('Left_'),(20,90,220)),(('Hips',)+y_('Right_'),(210,60,30)),(('Hips','Spine','Chest','UpperChest','Neck','Head'),(40,40,40))]+[(('UpperChest',a+'Shoulder',a+'UpperArm',a+'LowerArm',a+'Hand'),c) for a,c in(('Left_',(60,150,240)),('Right_',(240,130,90)))]
im=Image.new('RGB',(w*n,h*6),'white'); g=ImageDraw.Draw(im)
for s,(ad,P) in enumerate(Pn.items()):
    for gor in(0,1):
        for k in range(n):
            i=int(k*len(P['Hips'])/n); ex=2 if gor==0 else 0
            for l,c in LL: g.line([(k*w+w*.5+P[b][i][ex]*180,(s*2+gor+1)*h-10-P[b][i][1]*180) for b in l if b in P],fill=c,width=3)
        g.text((4,(s*2+gor)*h+2),ad,fill=(0,0,0)); g.line([(0,(s*2+gor+1)*h-10),(w*n,(s*2+gor+1)*h-10)],fill=(150,150,150))
im.save(a_[2],quality=88)
