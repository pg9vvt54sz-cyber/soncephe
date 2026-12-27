# (100) Ali'nin hareketleri baştan: kullanıcının verdiği depolardaki kayıtlardan.
# (kullanıcı bütün depolar için izin alındığını bildirdi)
#  M = AitorSimona/Traverser, MixamoBased (Mixamo; oyun içinde kullanılabilir, ham dosya dağıtılmaz) · Q = Quaternius UAL1 (CC0; schyro/ALS-Unity'nin kullandığı kayıtlar) · Z = ZenXChaos/ThirdPersonShooter-AnimationSets (deponun lisansı: Unlicense)
# 1) python dok.py -- npz <fbx…>   2) python -I uret100.py npz ../Kaynak/Erkek_hedef.glb <WebOyun> <WebOyun>/ali100.js bakis.jpg
import sys,json,re,struct,base64,numpy as np
from scipy.spatial.transform import Rotation as Ro
NPZ,GLB,WEB,CIK,BAK=sys.argv[1:6]
KEMIK=json.loads(re.search(r'KEMIK = (\[.*?\])',open(WEB+'/kosuklip.js').read(),re.S)[1].replace("'",'"'))
b=open(GLB,'rb').read(); J=json.loads(b[20:20+struct.unpack('<I',b[12:16])[0]]); N=J['nodes']; DP={};DQ={};DS={};UST={};LT={}
def gez(i,q,p,s,u):
    d=N[i]; n=d.get('name'); lq=Ro.from_quat(d.get('rotation',[0,0,0,1])); lt=np.array(d.get('translation',[0,0,0.])); ls=d.get('scale',[1,1,1])[0]; DP[n]=p+q.apply(lt*s); DQ[n]=q*lq; DS[n]=s*ls; UST[n]=u; LT[n]=(lq,lt)
    for c in d.get('children',[]): gez(c,DQ[n],DP[n],DS[n],n)
for r in J['scenes'][0]['nodes']: gez(r,Ro.identity(),np.zeros(3),1.,None)
COC={'Shoulder':'UpperArm','UpperArm':'LowerArm','LowerArm':'Hand','Hand':'MiddleProximal','UpperLeg':'LowerLeg','LowerLeg':'Foot','Foot':'Toes'}
MX={'Hips':'Hips','Spine':'Spine','Chest':'Spine1','UpperChest':'Spine2','Neck':'Neck','Head':'Head'}; UA={'Hips':'pelvis','Spine':'spine_01','Chest':'spine_02','UpperChest':'spine_03','Neck':'neck_01','Head':'Head'}
for y,o in(('Left','_l'),('Right','_r')):
    for k,m,u in(('Shoulder','Shoulder','clavicle'),('UpperArm','Arm','upperarm'),('LowerArm','ForeArm','lowerarm'),('Hand','Hand','hand'),('MiddleProximal','HandMiddle1','middle_01'),('UpperLeg','UpLeg','thigh'),('LowerLeg','Leg','calf'),('Foot','Foot','foot'),('Toes','ToeBase','ball')): MX[y+'_'+k]=y+m; UA[y+'_'+k]=u+o
ZX={'Hips':'Pelvis','Spine':'Spine1','Chest':'Spine2','UpperChest':'Spine3','Neck':'Neck_Base','Head':'Head'}
for y,o in(('Left','L_'),('Right','R_')):
    for k,z in(('Shoulder','Clavicle'),('UpperArm','Arm'),('LowerArm','Forearm'),('Hand','Hand'),('MiddleProximal','Middle1'),('UpperLeg','Thigh'),('LowerLeg','Shin'),('Foot','Ankle'),('Toes','Toes')): ZX[y+'_'+k]=o+z
def iki(a,b): a=a/np.linalg.norm(a); b=b/np.linalg.norm(b); x=np.cross(a,b); return Ro.from_rotvec(x/max(1e-9,np.linalg.norm(x))*np.arccos(np.clip(a@b,-1,1)))
def fk(Q,h):
    P={'Hips':h}
    def yer(k):
        if k not in P: u=UST[k]; P[k]=yer(u)+Q[u].apply(LT[k][1]*DS[u])
        return P[k]
    for k in KEMIK+['Left_MiddleProximal','Right_MiddleProximal','Left_ToesEnd','Right_ToesEnd']: yer(k)
    return P
def al(ad): # kaynak → hedef iskelette dünya dönüşleri, kalça yolu (yerinde olmayan)
    z=np.load(f'{NPZ}/{ad}.npz'); B=[str(x).split(':')[-1] for x in z['b']]; I={n:i for i,n in enumerate(B)}; u='pelvis' in I; M=UA if u else ZX if 'Pelvis' in I else MX; C=Ro.from_euler('y',180 if u else 0,degrees=True)
    rp={k:C.apply(z['rp'][I[M[k]]]) for k in M}; rq={k:C*Ro.from_quat(z['rq'][I[M[k]]]) for k in KEMIK}; q={k:C*Ro.from_quat(z['q'][:,I[M[k]]]) for k in KEMIK}; hp=C.apply(z['p'][:,I[M['Hips']]])
    HZ={}
    for k in KEMIK:
        HZ[k]=Ro.identity()
        if '_' in k:
            c=k.split('_')[0]+'_'+COC.get(k.split('_')[1],'-')
            if c in rp and c in DP: HZ[k]=iki(rp[c]-rp[k],DP[c]-DP[k])
    bac=lambda P:np.linalg.norm(P['Left_UpperLeg']-P['Left_LowerLeg'])+np.linalg.norm(P['Left_LowerLeg']-P['Left_Foot']); o=bac(DP)/bac(rp)
    return {k:q[k]*rq[k].inv()*HZ[k].inv()*DQ[k] for k in KEMIK},hp*o-[0,rp['Hips'][1]*o-DP['Hips'][1],0]
def orn(Q,h,t,dongu): # ara kare
    n=len(h)-(1 if dongu else 0); i=np.floor(t).astype(int); f=(t-i)[:,None]; j=(i+1)%n if dongu else np.minimum(i+1,n-1); i=i%n if dongu else np.minimum(i,n-1); R={}
    for k in Q: a=Q[k].as_quat(); x,y=a[i],a[j]; y=y*np.sign((x*y).sum(1))[:,None]; R[k]=Ro.from_quat(x+(y-x)*f)
    return R,h[i]*(1-f)+h[j]*f
YER=DP['Left_Toes'][1]
def yer_ayar(Q,h): P=fk(Q,h); d=min(np.percentile(P[y+'_Toes'][:,1],8) for y in('Left','Right'))-YER; return h-[0,d,0]
def kaydir(Q,ek): # gövdeye öne eğim ekle (derece, bel–göğüs–sırt; baş karşılar)
    R=dict(Q); x=[1,0,0]
    for k,w in(('Spine',.4),('Chest',.7),('UpperChest',1),('Neck',.6),('Head',.2)): R[k]=Ro.from_rotvec(np.radians(ek)*w*np.array(x))*Q[k]
    for k in KEMIK:
        if re.search('Shoulder|Arm|Hand',k): R[k]=Ro.from_rotvec(np.radians(ek)*np.array(x))*Q[k]
    return R
C={};PN={}
def yaz(ad,Q,h,s,v=0,t=0,**e):
    K=len(h); lq=[]
    for k in KEMIK:
        u=UST[k]; q=((Q[u] if u in Q else DQ[u]).inv()*Q[k]).as_quat()
        for i in range(1,K):
            if q[i]@q[i-1]<0: q[i]=-q[i]
        lq.append(q)
    u=UST['Hips']; hl=DQ[u].inv().apply(h-DP[u])/DS[u]; assert abs(hl).max()<1.09,ad
    C[ad]=dict(s=round(s,5),v=round(float(v),5),k=K,q=base64.b64encode(np.round(np.stack(lq)*32767).astype('<i2').tobytes()).decode(),p=base64.b64encode(np.round(hl*30000).astype('<i2').tobytes()).decode(),**({'t':1} if t else {}),**e); PN[ad]=(fk(Q,h),s,v); print(ad,'süre',round(s,3),'hız',round(float(v),3),'m/s',round(float(v)*2.09,2),'kalça',h[:,1].min().round(3),h[:,1].max().round(3))
def bacak(Q,P,y,hedef,kutup): # iki kemikli çözüm; diz kutup yönüne bakar, ayağın dünya dönüşü korunur
    U,L,F=[y+'_'+k for k in('UpperLeg','LowerLeg','Foot')]; A,B_,C_=P[U],P[L],P[F]; qu=Q[U].as_quat(); ql=Q[L].as_quat()
    for i in range(len(hedef)):
        a,b,c,t=A[i],B_[i],C_[i],hedef[i]; ab=np.linalg.norm(a-b); bc=np.linalg.norm(b-c); d=t-a; m=np.clip(np.linalg.norm(d),abs(ab-bc)+1e-4,(ab+bc)*.998); d=d/np.linalg.norm(d); k=kutup[i]-d*(kutup[i]@d); k/=np.linalg.norm(k)
        x=(ab*ab+m*m-bc*bc)/(2*m); diz=a+d*x+k*np.sqrt(max(0,ab*ab-x*x)); r1=iki(b-a,diz-a); 
        # uyluğun kendi ekseni etrafındaki dönüşü de dizin yönüne uyar
        qu[i]=(r1*Q[U][i]).as_quat(); c1=diz+r1.apply(c-b); r2=iki(c1-diz,a+d*m-diz); ql[i]=(r2*r1*Q[L][i]).as_quat()
    Q[U]=Ro.from_quat(qu); Q[L]=Ro.from_quat(ql)
YON=dict(F=0,FL=45,L=90,BL=135,B=180,BR=-135,R=-90,FR=-45) # derece, + sol
ry=lambda a:Ro.from_euler('y',a,degrees=True)
def taban(kay,K,ters=False,eg=0): # kayıttan yerinde, dikişsiz, evresi hizalı bir döngü
    Q,h=al(kay); n=len(h)-1; T=n/30; yol=(h[-1]-h[0])[2]
    h=h-np.outer(np.arange(n+1)/n,(h[-1]-h[0])*[1,0,1]); h=h-np.array([h[:-1,0].mean(),0,h[:-1,2].mean()]); h[-1]=h[0]
    if eg: Q=kaydir(Q,eg)
    Q,h=orn(Q,h,np.arange(K)/K*n,True); h=yer_ayar(Q,h); P=fk(Q,h); z=(P['Left_Foot']-P['Hips'])[:,2]; y=P['Left_Toes'][:,1]
    if yol<.3:
        hz=[]
        for s in('Left','Right'): p=P[s+'_Toes']; a=p[:,1]<np.percentile(p[:,1],25); hz+=list(-np.gradient(np.r_[p[-1:,2],p[:,2],p[:1,2]])[1:-1][a]*K/T)
        yol=np.median(hz)*T
    if ters: o=np.arange(K)[::-1]; Q={k:Q[k][o] for k in Q}; h=h[o]; z=z[o]; y=y[o]
    a=max((i for i in range(K) if z[i]*z[(i+1)%K]<=0),key=lambda i:y[i]); r=(np.arange(K)+a)%K; return {k:Q[k][r] for k in Q},h[r],T,yol
def ustal(Q,U): # üst gövdeyi (omurga, baş, kollar) sabit silahlı duruştan al; adımın omuz salınımının üçte biri kalır
    R=dict(Q); n=len(Q['Hips'])
    for k in KEMIK:
        if re.search('Leg|Foot|Toes|Hips',k): continue
        R[k]=Ro.from_quat(np.tile(U[k].as_quat()[0],(n,1)))
    return R
def yonlu(ad,ileri,geri,a,adim=1.,ust=None): # a: gidiş yönü. İleri yarıda ileri, geri yarıda geri kayıt; adımın yolu çevrilir, kalça yarım döner, göğüs karşıya bakar
    Q,h,T,yol=ileri if abs(a)<=90 else geri; r=a if abs(a)<=90 else a-180*np.sign(a); g=-1 if abs(a)>90 else 1; K=len(h); Q=dict(Q); kal=r*.5; kis=adim*(1-.24*abs(np.sin(np.radians(r))))
    P=fk(Q,h); hx=h*[1,0,1]
    if ust is not None: Q=ustal(Q,ust)
    if r:
        Q['Hips']=ry(kal)*Q['Hips']; Q['Spine']=ry(kal*.6)*Q['Spine']; Q['Chest']=ry(kal*.25)*Q['Chest']
        for k in KEMIK:
            if re.search('Leg|Foot|Toes',k): Q[k]=ry(r*.62 if re.search('Foot|Toes',k) else kal)*Q[k]
    if r or adim!=1:
        P2=fk(Q,h); al_=[]
        for y in('Left','Right'):
            f=P[y+'_Foot']; o=np.array([f[:,0].mean(),0,f[:,2].mean()]); d=(f-o)*[1,0,1]; o2=ry(r*.72).apply(o); t=o2+ry(r).apply(d*[1,1,kis])+[0,1,0]*f
            al_.append((y,t))
        # dizin yetişmediği karede kalça iner
        L=np.linalg.norm(LT['Left_LowerLeg'][1]*DS['Left_UpperLeg'])+np.linalg.norm(LT['Left_Foot'][1]*DS['Left_LowerLeg']); inis_=max(0,max(np.max(np.linalg.norm(t-P2[y+'_UpperLeg'],axis=1)) for y,t in al_)-L*.997); h=h-[0,min(inis_*1.1,.05),0]; P2=fk(Q,h)
        for y,t in al_: kp=Q[y+'_Foot'].apply(DQ[y+'_Foot'].inv().apply([0,0,1])); kp=kp*[1,0,1]; kp/=np.linalg.norm(kp,axis=1)[:,None]; kp=kp+ry(kal).apply([0,0,1])*1.5; bacak(Q,P2,y,t,kp)
        P3=fk(Q,h); e=max(np.abs(P3[y+'_Foot']-t).max() for y,t in al_); 
        if e>.02: print('   ayak hatası',ad,round(float(e),3))
    yaz(ad,Q,h,T,yol*kis/T,d=a)
def bekle(ad,kay,K):
    Q,h=al(kay); n=len(h)-1; h=h-np.array([h[:,0].mean(),0,h[:,2].mean()]); Q,h=orn(Q,h,np.arange(K)/K*n,True); yaz(ad,Q,yer_ayar(Q,h),n/30)
# ---- zıplama: yolu fizik verir. Uçuşta kalçanın yolu iki temas arasında düz çizgiye indirilir, dizler kayıttaki gibi toplanır
def ucus(ad,par,K): # par: [(kayıt, ilk, son)] arka arkaya
    Qs=[];hs=[]
    for k,a,b_ in par: Q,h=al(k); Qs.append({m:Q[m][a:b_+1] for m in Q}); hs.append(h[a:b_+1]-[h[a,0],0,h[a,2]])
    Q={m:Ro.concatenate([q[m] for q in Qs]) for m in KEMIK}; h=np.concatenate(hs); n=len(h); h=np.c_[h[:,0]*0,h[:,1],h[:,2]*0]; y0,y1=h[0,1],h[-1,1]; h[:,1]=np.linspace(y0,y1,n); Q,h=orn(Q,h,np.linspace(0,n-1,K),False); yaz(ad,Q,h,(n-1)/30,t=1)
def inis(ad,k,a,b_,K,kos=False):
    Q,h=al(k); Q={m:Q[m][a:b_+1] for m in Q}; h=h[a:b_+1]; n=len(h); x=np.linspace(0,1,n); h=h-np.outer(x,(h[-1]-h[0])*[1,0,1])-[h[0,0],0,h[0,2]]; h=h*[0,1,1 if not kos else .5]; Q,h=orn(Q,h,np.linspace(0,n-1,K),False)
    yaz(ad,Q,h,(n-1)/30,t=1)
def bak(k):
    Q,h=al(k); P=fk(Q,h); print(k,'alt',[round(float(min(P[y+'_Toes'][i,1] for y in('Left','Right')))-YER,2) for i in range(len(h))])
if __name__=='__main__':
    bekle('Ali_Bekle','Idle',30); bekle('Ali_SBekle','ShotgunAimIdle',30); bekle('Ali_Crouch_Idle','Crouch_Idle_Loop',30); bekle('Ali_Crouch_IdleS','RevolverCrouchAimIdle',30)
    U,_=al('ShotgunAimIdle'); UB,_=al('Crouch_Idle_Loop'); K=24
    YU,YG=taban('Walk',K),taban('Walk',K,True); SY,SG=taban('ShotgunAimWalk',K),taban('ShotgunAimWalk',K,True); KO,KG=taban('Jog',K),taban('Jog',K,True,-12); DE=taban('Run',K); CO,CG=taban('RevolverCrouchAimWalk',K),taban('RevolverCrouchAimWalk',K,True)
    for y,a in YON.items():
        yonlu('Ali_Yuru_'+y,YU,YG,a); yonlu('Ali_SYuru_'+y,SY,SG,a); yonlu('Ali_Kos_'+y,KO,KG,a); yonlu('Ali_SKos_'+y,KO,KG,a,1.,U); yonlu('Ali_SCrouch_Walk_'+y,CO,CG,a); yonlu('Ali_Crouch_Walk_'+y,CO,CG,a,1.,UB)
        if abs(a)<=90: yonlu('Ali_Depar_'+y,DE,None,a,1.05); yonlu('Ali_SDepar_'+y,DE,None,a,1.05,U)
    ucus('Ali_Zipla',[('Jump',12,25),('FallToLand',1,7)],20); inis('Ali_Inis','FallToLand',7,26,20)
    ucus('Ali_KosZipla',[('RunJump',2,17)],16); inis('Ali_KosInis','RunJump',17,28,12,True)
    Q,h=al('Falling'); yaz('Ali_Dus',*(lambda a:(a[0],a[1]))(orn(Q,h*[0,1,0],np.arange(24)/24*(len(h)-1),True)),(len(h)-1)/30)
    inis('Ali_Yuvarlan','FallToRoll',21,55,34)
    inis('Ali_Sarjor','Pistol_Reload',0,50,51); inis('Ali_Bomba','OverhandThrow',0,40,41) # oyunda ortak kayıttan ve tutuş katmanından oynar
    import pickle; pickle.dump(C,open(NPZ+'/hepsi.pkl','wb')); C={k:v for k,v in C.items() if not re.match('Ali_S(Yuru|Kos|Depar|Crouch_Walk)_|Ali_Sarjor|Ali_Bomba',k)} # silahlı gidişte gövde ve kollar oyunda tutuş katmanından gelir; ayrı kayıtları Blender dosyasındadır
    open(CIK,'w').write("// SON CEPHE – (100) Ali'nin hareketleri: Traverser deposundaki Mixamo kayıtları (bekleme, yürüyüş, tempo, koşu, zıplama, düşüş, iniş, yuvarlanma) ve Quaternius UAL1 (CC0: silahsız çömelme), ZenXChaos (silahlı duruş, çömelerek yürüyüş). _F _FL _L _BL _B _BR _R _FR: gidiş yönü (d: derece, + sol). Üretim: Unity/Tools/Animasyon/ali100/uret100.py. Elle düzenlenmez. Biçim klip62.js ile aynı.\nexport const ALI100 = "+json.dumps(C,separators=(',',':'))+';\n')
    from PIL import Image,ImageDraw; w,hh,m=125,170,12; im=Image.new('RGB',(w*m,hh*len(PN)),'white'); G=ImageDraw.Draw(im)
    for s,(ad,(P,sr,v)) in enumerate(PN.items()):
        n=len(P['Hips']); G.line([(0,(s+1)*hh-14),(w*m,(s+1)*hh-14)],fill=(200,200,200))
        for k in range(m):
            i=round(k*(n-1)/(m-1)); f=lambda p:(k*w+w/2+p[i][2]*140-p[i][0]*30,(s+1)*hh-14-(p[i][1]-YER+.02)*140)
            for y,c in(('Right_',(210,60,30)),('Left_',(20,90,220))):
                for z in(['Hips']+[y+q for q in('UpperLeg','LowerLeg','Foot','Toes','ToesEnd')],['UpperChest']+[y+q for q in('Shoulder','UpperArm','LowerArm','Hand','MiddleProximal')]): G.line([f(P[q]) for q in z],fill=c,width=3)
            G.line([f(P[q]) for q in('Hips','Spine','Chest','UpperChest','Neck','Head')],fill=(40,40,40),width=4)
        G.text((3,s*hh+2),f'{ad} {sr:.2f}s {v*2.09:.2f} m/s',fill=(0,0,0))
    im.save(BAK,quality=88)
