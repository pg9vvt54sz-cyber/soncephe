# (87) Kullanıcının verdiği mumya hareketi (Mumy1.fbx, 7,47 sn) → Mumya_Selami. Dosya sondan kesik geldi: eğri–kemik tablosu ve 9 kemiğin eğrisi yok.
# Eğriler kemiğe, kemiğin kendi yerinden (her kemiğin ana kemiğe uzaklığı ayrıdır) bağlanır; eksik bel, köprücük ve baş, dosyadaki sabit duruşundan ve komşu kemikten tamamlanır.
# kullanım: python uret87.py Mumy1.fbx Kaynak/Erkek_hedef.glb kosuklip.js mumya87.js bakis.jpg
import sys,os; sys.dont_write_bytecode=True; K_=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','ali71'); sys.path.insert(0,K_); FBX=sys.argv[1]
s=open(K_+'/uret71.py').read().split('# ---- klipler')[0]; a,b=s.split('# ---- kaynak'); b1,b2=b.split('# ---- hedef iskelet'); exec(a); O=[r for r in oku(FBX)[0] if r[0]=='Objects'][0][2]
P70=lambda o:{q[1][0].decode():[float(v) for v in q[1][4:] if not isinstance(v,bytes)] for c in o[2] if c[0]=='Properties70' for q in c[2]}
M={o[1][1].split(b'\0')[0].decode():P70(o) for o in O if o[0]=='Model'}; ad=[n for n in M if not n.endswith('_end') and n not in('Mesh_0030_rip','PharaohBlurs.ao')]; G=[]
for o in O:
    if o[0]=='AnimationCurveNode': G.append([])
    elif o[0]=='AnimationCurve': d={x[0]:x[1][0] for x in o[2] if x[1]}; G[-1].append((np.array(d['KeyTime'],float)/46186158000,np.array(d['KeyValueFloat'],float)))
SURE=max(c[0][-1] for g in G for c in g)-min(c[0][0] for g in G for c in g); t0=min(c[0][0] for g in G for c in g); FPS=20; n=int(round(SURE*FPS))+1; T=t0+np.linspace(0,SURE,n); TA={};KA=set()
for i in range(0,len(G)-1,3):
    if len(G[i])<3 or len(G[i+1])<3: continue
    e=np.stack([np.interp(T,*c) for c in G[i]],1); k=min(ad,key=lambda x:np.linalg.norm(np.array(M[x].get('Lcl Translation',[0,0,0]))-e.mean(0)) if x!='pelvis' else (0 if e.mean(0)[2]>.6 else 9)); r=np.stack([np.interp(T,*c) for c in G[i+1]],1)
    if k in TA: continue
    TA[k]=e; KA.add(k); M[k]['egri']=np.unwrap(r,period=360,axis=0)
print('eğrili',len(KA),'eksik',[k for k in ad if k not in KA],'süre',SURE,n)
UE={'spine_01':'pelvis','spine_02':'spine_01','spine_03':'spine_02','neck_01':'spine_03','head':'neck_01'}
for y in'lr': UE.update({'clavicle_'+y:'spine_03','upperarm_'+y:'clavicle_'+y,'lowerarm_'+y:'upperarm_'+y,'hand_'+y:'lowerarm_'+y,'middle_01_'+y:'hand_'+y,'thigh_'+y:'pelvis','calf_'+y:'thigh_'+y,'foot_'+y:'calf_'+y,'ball_'+y:'foot_'+y})
EU={'Hips':'pelvis','Spine':'spine_01','Chest':'spine_02','UpperChest':'spine_03','Neck':'neck_01','Head':'head'}
for y,u in(('Left_','_l'),('Right_','_r')): EU.update({y+a:b+u for a,b in(('Shoulder','clavicle'),('UpperArm','upperarm'),('LowerArm','lowerarm'),('Hand','hand'),('UpperLeg','thigh'),('LowerLeg','calf'),('Foot','foot'),('Toes','ball'),('MiddleProximal','middle_01'))})
# bağlanma duruşu: kümelerin TransformLink matrisi (dünya); küme sırası kemik adından
BM={}
for o in O:
    if o[0]=='Deformer' and o[1][2]==b'Cluster': BM[o[1][1].split(b'\0')[0].decode()]=np.array(next(c[1][0] for c in o[2] if c[0]=='TransformLink')).reshape(4,4).T
BM={k.split('.')[-1] if k not in ad else k:v for k,v in BM.items()}
Z=Ro.from_euler('x',-90,degrees=True) # z yukarı → y yukarı
def dunya(k,ham):
    p=M[k]; r=Ro.from_euler('xyz',ham[k] if k in ham else np.tile(p.get('Lcl Rotation',[0,0,0]),(n,1)),degrees=True); t=TA.get(k,np.tile(p.get('Lcl Translation',[0,0,0]),(n,1))); return r,t
HAM={k:M[k]['egri'] for k in KA}; SP={};SQ={}
def yap(k):
    if k in SQ: return
    r,t=dunya(k,HAM)
    if k=='pelvis': SQ[k]=Z*r; SP[k]=Z.apply(t)
    else: u=UE[k]; yap(u); SQ[k]=SQ[u]*r; SP[k]=SP[u]+SQ[u].apply(t)
for k in list(UE)+['pelvis']: yap(k)
olc=np.linalg.norm(BM['calf_l'][:3,0]); RB={k:Ro.from_matrix(BM[k][:3,:3]/np.linalg.norm(BM[k][:3,0])) for k in BM}; PB={k:BM[k][:3,3] for k in BM}; print('bağ duruşu: leğen',PB['pelvis'].round(3),'sol el',PB['hand_l'].round(3),'baş',PB['head'].round(3),'sol ayak',PB['foot_l'].round(3),'parmak',PB['ball_l'].round(3))
# bağ duruşunu y yukarı, +z ön çerçevesine getir
yk=PB['head']-PB['pelvis']; yk/=np.linalg.norm(yk); sl=PB['thigh_l']-PB['thigh_r']; sl-=yk*(sl@yk); sl/=np.linalg.norm(sl); F=Ro.from_matrix(np.stack([sl,yk,np.cross(sl,yk)])); RB={k:F*v for k,v in RB.items()}; PB={k:F.apply(v) for k,v in PB.items()}
RP={h:PB[u] for h,u in EU.items() if u in PB}; RQ={h:RB[u] for h,u in EU.items() if u in RB}; exec('# ---- hedef iskelet'+b2); HZ['Left_Foot']=HZ['Right_Foot']=HZ['Left_Toes']=HZ['Right_Toes']=Ro.identity()
for k in('Left_Foot','Right_Foot'): a=(DP[k[:-4]+'Toes']-DP[k])*[1,0,1]; b_=(RP[k[:-4]+'Toes']-RP[k])*[1,0,1]; HZ[k]=HZ[k[:-4]+'Toes']=iki(b_,a)
# kaydın baktığı yön: ilk ve son duruşta leğenin sol ekseni +x'e çevrilir
KQ={h:SQ[u]*RQ[h].inv() for h,u in EU.items() if h in KEMIK}; l=KQ['Hips'].apply([1,0,0]); yw=np.unwrap(np.arctan2(-l[:,2],l[:,0])); print('kalça yönü°',np.degrees(yw[::15]).round()); dy=Ro.from_euler('y',-yw[0]); KQ={k:dy*v for k,v in KQ.items()}
# baş: eğrisi yok; boynun üstünde öne bakar (boyun dönüşünün yarısı + gövde yönü)
gy=Ro.from_euler('y',(yw-yw[0])[:,None]); KQ['Head']=Ro.from_quat([(Ro.from_rotvec((KQ['Neck'][i]*gy[i].inv()).as_rotvec()*.6)*gy[i]).as_quat() for i in range(n)])
for y in('Left_','Right_'): # parmak ucu: eksikse ayakla aynı
    if EU[y+'Toes'] not in KA: KQ[y+'Toes']=KQ[y+'Foot']
Q={k:KQ[k]*HZ[k].inv()*DQ[k] for k in KEMIK}; pel=dy.apply(SP['pelvis']); ORAN=bac(DP)/.8878 ; h=pel*ORAN; h=h-h[0]*[1,0,1]+DP['Hips']*[1,0,1]; P=fk(Q,h,n)
alt=np.minimum(P['Left_Toes'][:,1]-DP['Left_Toes'][1],P['Right_Toes'][:,1]-DP['Right_Toes'][1]); alt=np.minimum(alt,np.minimum(P['Left_Foot'][:,1]-DP['Left_Foot'][1],P['Right_Foot'][:,1]-DP['Right_Foot'][1])); print('en alçak ayak cm',(alt[::10]*OLC*100).round(1)); h[:,1]-=gaussian_filter1d(np.minimum(alt,.03),1.5); P=fk(Q,h,n)
lq=[]
for k in KEMIK:
    w=UST[k]; q=((Q[w].inv() if w in Q else DQ[w].inv())*Q[k]).as_quat()
    for i in range(1,n):
        if q[i]@q[i-1]<0: q[i]=-q[i]
    q=gaussian_filter1d(q,.6,axis=0,mode='nearest'); lq.append(q/np.linalg.norm(q,axis=1)[:,None])
w=UST['Hips']; hl=DQ[w].inv().apply(h-DP[w])/DS[w]; m=float(abs(hl).max())
open(CIK,'w').write("// SON CEPHE – mumya hareketi (mumya kıyafetlerine özel). Kaynak: kullanıcının verdiği kayıt; ham dosya dağıtılmaz.\n// Üretim: Unity/Tools/Animasyon/ali87/uret87.py. Elle düzenlenmez. Biçim sosyalklip.js ile aynı.\nexport const MUMYA87 = "+json.dumps({'Mumya_Selami':dict(s=round(float(SURE),4),n=n,m=round(m,5),q=base64.b64encode(np.round(np.concatenate(lq)*32767).astype('<i2').tobytes()).decode(),p=base64.b64encode(np.round(hl/m*32767).astype('<i2').tobytes()).decode())},separators=(',',':'))+';\n'); print('kalça gezisi m',(np.ptp(h,axis=0)*OLC).round(2),'dosya',os.path.getsize(CIK))
from PIL import Image,ImageDraw; mm=13; w_,hh=140,220; im=Image.new('RGB',(w_*mm,hh*4),'white'); D=ImageDraw.Draw(im)
for g in range(2):
    for j in range(2*mm):
        i=j*(n-1)//(2*mm-1); s_=j//mm; k=j%mm; ex=2 if g else 0; X=lambda q:k*w_+w_/2+(P[q][i][ex]-P['Hips'][i][ex])*(1 if g else 1)*170; Y=lambda q:(s_*2+g+1)*hh-12-P[q][i][1]*170; D.line([(k*w_,(s_*2+g+1)*hh-10),(k*w_+w_,(s_*2+g+1)*hh-10)],fill=(180,180,180))
        for y,c in(('Left_',(20,90,220)),('Right_',(210,60,30))):
            for z in(['Hips']+[y+q for q in('UpperLeg','LowerLeg','Foot','Toes','ToesEnd')],['UpperChest']+[y+q for q in('Shoulder','UpperArm','LowerArm','Hand','MiddleProximal')]): D.line([(X(q),Y(q)) for q in z],fill=c,width=3)
        D.line([(X(q),Y(q)) for q in('Hips','Spine','Chest','UpperChest','Neck','Head')],fill=(40,40,40),width=4); D.text((k*w_+3,(s_*2+g)*hh+3),f'{i/FPS:.1f}',fill=(0,0,0))
im.save(BAK,quality=90)
