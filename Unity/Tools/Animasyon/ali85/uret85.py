# (85) Kullanıcının Mixamo'dan indirdiği "Swagger Walk" (85 kare, iki tur) → Ali'nin silahlı koşusu: Ali_Swag (koşu), Ali_SwagHiz (hızlı koşu).
# Gövde, kalça ve omuz salınımı kayıttan gelir (iki turun ortalaması, kusursuz döngü). Kayıt yürüyüştür ve basarken dizler 35-40° büküktür; istek üzerine bacaklar düzleştirilir:
# basan bacak düz, ayak yere düz basar, sallanan dizin bükülmesi yalnız ayağın yere sürtmeyeceği kadardır. Adımın süresi koşu hızına göre yeniden kurulur; kalça inip kalkmaz.
# kullanım: python uret85.py Swagger_Walk.fbx Kaynak/Erkek_hedef.glb kosuklip.js swag85.js bakis.jpg
import sys,os; K_=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','ali71'); sys.path.insert(0,K_)
exec(open(K_+'/uret71.py').read().split('# ---- klipler')[0].replace("KL+'/hang.fbx'","KL").replace("f'{KL}/{f}.fbx'","KL"))
from scipy.interpolate import CubicHermiteSpline,PchipInterpolator
SP,SQ,n=coz('x'); N=42; assert n==85; KN=36; OLCEK=1.14
def ort(x): # iki turun ortalaması
    a=x[:N].as_quat(); b=x[N:2*N].as_quat(); b*=np.sign((a*b).sum(1))[:,None]; q=a+b
    for i in range(1,N): q[i]*=np.sign(q[i]@q[i-1])
    return q/np.linalg.norm(q,axis=1)[:,None]
KQ={k:ort(SQ[k]*RQ[k].inv()) for k in KEMIK}
# evre: sol ayağın kalçanın altından geçtiği (basarken) an
z=(SP['Left_Foot']-SP['Hips'])[:,2]; z=(z[:N]+z[N:2*N])/2; y=SP['Left_Toes'][:N,1]; orta=next(i for i in range(N) if z[i]>=0>z[(i+1)%N] and y[i]<.03); print('sol orta basış karesi',orta)
def cevrim(q,u): # döngüsel örnekleme (küre üstünde)
    f=(u*N)%N; i=np.floor(f).astype(int)%N; a=q[i]; b=q[(i+1)%N]; b=b*np.sign((a*b).sum(1))[:,None]; r=a+(b-a)*(f-np.floor(f))[:,None]; return Ro.from_quat(r)
L1=np.linalg.norm(DP['Left_UpperLeg']-DP['Left_LowerLeg']); L2=np.linalg.norm(DP['Left_LowerLeg']-DP['Left_Foot']); LB=L1+L2; print('bacak m',LB*OLC,'bilek y',DP['Left_Foot'][1]*OLC,'ayak boyu',np.linalg.norm(DP['Left_Foot']-DP['Left_Toes'])*OLC)
def per(u,X,Y,D=None): # döngüsel eğri: X artan [0,1)
    X=np.array(X,float); Y=np.array(Y,float); XX=np.r_[X[-2:]-1,X,X[:2]+1]; YY=np.r_[Y[-2:],Y,Y[:2]]; u=np.mod(u-X[0],1)+X[0]
    return PchipInterpolator(XX,YY)(u) if D is None else CubicHermiteSpline(XX,YY,np.r_[D[-2:],D,D[:2]])(u)
def cerceve(d,h): h=h-(h*d).sum(-1,keepdims=True)*d; h/=np.linalg.norm(h,axis=-1,keepdims=True); return np.stack([d,h,np.cross(d,h)],-1)
s_=1
def klip(hiz,sure,on,arka,diz,ucon,ucarka):
    u=np.arange(KN)/KN; V=hiz/OLCEK/OLC*sure; # iskelet birimi / tur
    Q={k:cevrim(KQ[k],u+orta/N)*HZ[k].inv()*DQ[k] for k in KEMIK}; h=np.tile(DP['Hips']*[0,1,1],(KN,1)); UL={}
    diz0=np.radians(5); boy=lambda f:np.sqrt(L1*L1+L2*L2+2*L1*L2*np.cos(f)); 
    for s,(Y,f0,sg) in enumerate((('Left',0,1),('Right',.5,-1))):
        v=np.mod(u-f0+.5,1)-.5 # 0: orta basış
        z1,z2=LB*np.sin(np.radians(on)),-LB*np.sin(np.radians(arka)); a,b_=-z1/V,-z2/V # basış evresi [a,b_]
        zf=LB*np.sin(np.radians(ucon)); zb=-LB*np.sin(np.radians(ucarka)); tb=b_+1.6*(z2-zb)/V; tf=a-1.6*(zf-z1)/V+1; ob=(tb+tf)/2; hv=1.25*(zf-zb)/(tf-tb)
        zz=per(v,[a,b_,tb,ob,tf],[z1,z2,zb,(zf+zb)/2,zf],np.array([-V,-V,0,hv,0]))
        fi=np.radians(per(v,[a,0,b_,tb+.02,ob+.02,tf-.02],[6,5,5,diz*.62,diz,10]))
        UL[Y]=(zz,fi,v,a,b_,tb,ob,tf)
    P=fk(Q,h,KN); 
    kal=DP['Left_Foot'][1]+boy(diz0)-(P['Left_UpperLeg'][:,1]+P['Right_UpperLeg'][:,1]).mean()/2+h[0,1]; h[:,1]=kal; P=fk(Q,h,KN); en=[]
    for Y,sg in(('Left',1),('Right',-1)):
        zz,fi,v,a,b_,tb,ob,tf=UL[Y]; U=P[Y+'_UpperLeg']; d=boy(fi); xx=np.full(KN,sg*.085/OLC); hz=zz+h[:,2]; 
        bk=DP[Y+'_Foot'][1]; tk=DP[Y+'_Toes'][1]; ab=np.linalg.norm(DP[Y+'_Foot'][1:]-DP[Y+'_Toes'][1:]); e0=np.arcsin((bk-tk)/ab); bas=(v>=a-.02)&(v<=b_+.02); eg=np.zeros(KN)
        for tur in range(8): # basarken sabit kalan yer parmak ucudur: topuk kalkınca bilek öne gelir (oyundaki ayak kilidi dizi bükmek zorunda kalmaz)
            az=hz+ab*(np.cos(e0)-np.cos(e0+np.radians(eg))); dy=np.sqrt(np.maximum(1e-6,d*d-(xx-U[:,0])**2-(az-U[:,2])**2)); A=np.stack([xx,np.maximum(U[:,1]-dy,bk),az],1) # bilek yerin altına inmez
            uc=np.degrees(np.arcsin(np.clip((A[:,1]-tk)/ab,-1,.98))-e0) # parmak ucu yerde kalacak eğim
            son=np.interp(b_,np.sort(v),uc[np.argsort(v)]); hed=per(v,[a,0,b_,tb+.03,ob+.02,tf],[0,0,son,min(55,son+8),-10,-12]); e2=np.where((v>=a)&(v<=b_),uc,hed); e2=np.where(v>b_,np.minimum(e2,np.maximum(uc,-20)),e2); eg=(eg+e2)/2 # ayak ucu yere girmez
        if s_: eg=np.array([sum(eg[(i+j)%KN]*w for j,w in((-1,.15),(0,.7),(1,.15))) for i in range(KN)])
        dv=A-U; dl=np.linalg.norm(dv,axis=1); dl=np.minimum(dl,(L1+L2)*.9995); D=dv/np.linalg.norm(dv,axis=1)[:,None]; ca=np.arccos(np.clip((L1*L1+dl*dl-L2*L2)/(2*L1*dl),-1,1)); X=np.tile([1.,0,0],(KN,1)); H_=X-(X*D).sum(1,keepdims=True)*D; H_/=np.linalg.norm(H_,axis=1)[:,None]
        ud=Ro.from_rotvec(-H_*ca[:,None]).apply(D); kn=U+ud*L1; ld=(U+D*dl[:,None]-kn); ld/=np.linalg.norm(ld,axis=1)[:,None]
        for k,dd in((Y+'_UpperLeg',ud),(Y+'_LowerLeg',ld)):
            c=Y+'_'+COC[k.split('_')[1]]; r0=DP[c]-DP[k]; r0=r0/np.linalg.norm(r0); F0=cerceve(r0[None],np.array([[1.,0,0]]))[0]; F1=cerceve(dd,H_); Q[k]=Ro.from_matrix(F1@F0.T)*DQ[k]
        disa=Ro.from_euler('y',sg*4,degrees=True); Q[Y+'_Foot']=disa*Ro.from_euler('x',eg[:,None],degrees=True)*DQ[Y+'_Foot']; Q[Y+'_Toes']=disa*Ro.from_euler('x',np.where(bas,0,eg*.45)[:,None],degrees=True)*DQ[Y+'_Toes']
        en.append((Y,'diz° basarken en çok',round(float(np.degrees(np.pi-np.arccos(np.clip((ud*-ld).sum(1),-1,1))) [bas].max()),1),'sallanırken',round(float(np.degrees(np.arccos(np.clip((ud*ld).sum(1),-1,1))).max()),1),'basış payı',round(b_-a,2)))
    P=fk(Q,h,KN); T=P['Left_Toes']*OLC*OLCEK*100; du=sure/KN; print('  sol parmak yükseklik cm',T[:,1].round(1)); print('  yere göre hız m/s',((np.roll(T[:,2],-1)-T[:,2])/100/du+hiz).round(1)); print('hiz',hiz,'süre',sure,en,'kalça m',round(kal*OLC,3)); print('  parmak alt cm',[(P[y+'_Toes'][:,1].min()*OLC*100).round(1) for y in('Left','Right')],'bilek alt',[(P[y+'_Foot'][:,1].min()*OLC*100).round(1) for y in('Left','Right')])
    lq=[]
    for k in KEMIK:
        w=UST[k]; q=((Q[w].inv() if w in Q else DQ[w].inv())*Q[k]).as_quat()
        for i in range(1,KN):
            if q[i]@q[i-1]<0: q[i]=-q[i]
        lq.append(q)
    w=UST['Hips']; hl=DQ[w].inv().apply(h-DP[w])/DS[w]; assert abs(hl).max()<1.09
    return dict(s=sure,v=round(hiz/OLC/OLCEK,5),k=KN,q=base64.b64encode(np.round(np.stack(lq)*32767).astype('<i2').tobytes()).decode(),p=base64.b64encode(np.round(hl*30000).astype('<i2').tobytes()).decode()),P
R={'Ali_Swag':klip(4.94,.62,12,19,34,27,28),'Ali_SwagHiz':klip(6.76,.54,15,22,38,31,32)}
open(CIK,'w').write("// SON CEPHE – Ali'nin silahlı koşusu (istek: Swagger Walk, bacaklar düz). Kaynak: kullanıcının Mixamo'dan indirdiği kayıt; ham dosya dağıtılmaz.\n// Üretim: Unity/Tools/Animasyon/ali85/uret85.py. Elle düzenlenmez. Biçim klip62.js ile aynı.\nexport const SWAG85 = "+json.dumps({k:v[0] for k,v in R.items()},separators=(',',':'))+';\n')
from PIL import Image,ImageDraw; m=12; w,hh=155,230; im=Image.new('RGB',(w*m,hh*4),'white'); G=ImageDraw.Draw(im)
for s,(ad,(_,P)) in enumerate(R.items()):
    for g in(0,1):
        for k in range(m):
            i=k*KN//m; ex=2 if g==0 else 0; X=lambda q:k*w+w/2+(P[q][i][ex]-P['Hips'][i][ex])*190; Yy=lambda q:(s*2+g+1)*hh-12-P[q][i][1]*190; G.line([(k*w,(s*2+g+1)*hh-12+2),(k*w+w,(s*2+g+1)*hh-12+2)],fill=(170,170,170))
            for y,c in(('Left_',(20,90,220)),('Right_',(210,60,30))):
                for zc in(['Hips']+[y+q for q in('UpperLeg','LowerLeg','Foot','Toes','ToesEnd')],['UpperChest']+[y+q for q in('Shoulder','UpperArm','LowerArm','Hand')]): G.line([(X(q),Yy(q)) for q in zc],fill=c,width=3)
            G.line([(X(q),Yy(q)) for q in('Hips','Spine','Chest','UpperChest','Neck','Head')],fill=(40,40,40),width=4); G.text((k*w+3,(s*2+g)*hh+3),ad+' '+str(i),fill=(0,0,0))
im.save(BAK,quality=90)
