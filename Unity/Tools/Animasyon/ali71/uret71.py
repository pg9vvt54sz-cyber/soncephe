# (71) Kullanıcının Mixamo'dan indirdiği üç tırmanma kaydı → Ali: Vault Over Box = Ali_Atla, Braced Hang To Crouch = Ali_Cik, Climbing = Ali_Tirman.
# Kayıtlar Ali'nin kendi iskeletinde. Kemik dönüşü bağlanma duruşu farkıyla aktarılır; kökün (oyuncunun yeri) yolu gövdeden ayrılır ve oyuna tablo olarak verilir.
# Climbing ve Vault dosyaları sondan kesik geldi: bütün hareket eğrileri dosyada, eksik olan yalnız eğri–kemik tablosu (ve kemiğe bağlı olmayan 20 eğri).
# Aynı iskelet ve aynı sıra olduğu için tablo sağlam dosyadan (Braced Hang) alınır; sağlam dosyada sonuç Blender'ınkiyle 0,001 mm içinde aynıdır.
# kullanım: python uret71.py <fbx klasörü: hang.fbx climb.fbx vault.fbx> Kaynak/Erkek_hedef.glb kosuklip.js cikti/aliTirman_veri.js bakis.jpg
import sys,json,re,struct,base64,os; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import numpy as np
from scipy.spatial.transform import Rotation as Ro
from scipy.ndimage import gaussian_filter1d
from fbxoku import oku
KL,GLB,KEM,CIK,BAK=sys.argv[1:6]; OLC=1.8387
KEMIK=json.loads(re.search(r'KEMIK = (\[.*?\])',open(KEM).read(),re.S)[1].replace("'",'"'))
# ---- kaynak
def al(f):
    R,_=oku(f); return [x for x in R if x[0]=='Objects'][0][2],([x for x in R if x[0]=='Connections'] or [(0,0,None)])[0][2]
OH,CH=al(KL+'/hang.fbx'); ust={}
for c in CH: ust.setdefault(c[1][1],[]).append((c[1][2],c[1][3] if len(c[1])>3 else b''))
AD={c[1][0]:c[1][1].split(b'\0')[0].decode() for c in OH if c[0]=='Model'}; PAR={AD[i]:next((AD[u] for u,_ in ust.get(i,[]) if u in AD),None) for i in AD}
P70=lambda c:{p[1][0].decode():[float(v) for v in p[1][4:] if not isinstance(v,bytes)] for p in [q for q in c[2] if q[0]=='Properties70'][0][2]}
BAG=[next(((AD[m],p.decode(),'XYZ'.index(e.decode()[-1])) for n,e in ust.get(c[1][0],[]) for m,p in ust.get(n,[]) if m in AD),None) for c in OH if c[0]=='AnimationCurve']
def coz(f,dur=False):
    O,_=al(f'{KL}/{f}.fbx'); PR={c[1][1].split(b'\0')[0].decode():P70(c) for c in O if c[0]=='Model'}; E=[c for c in O if c[0]=='AnimationCurve']; g=lambda c,k:next(x[1][0] for x in c[2] if x[0]==k)
    t0=np.zeros(1) if dur else g(E[0],'KeyTime').astype(float); n=len(t0); T={}
    if not dur:
        for i,m in enumerate(BAG):
            if m: T.setdefault(m[:2],np.zeros((n,3)))[:,m[2]]=np.interp(t0,g(E[i],'KeyTime').astype(float),g(E[i],'KeyValueFloat'))
    P={};Q={}
    def yap(b):
        if b in P: return
        p=PR[b]; al_=lambda k:T.get((b,k),np.tile(p.get(k,[0,0,0]),(n,1))); L=Ro.from_euler('xyz',p.get('PreRotation',[0,0,0]),degrees=True)*Ro.from_euler('xyz',al_('Lcl Rotation'),degrees=True); t=al_('Lcl Translation')/100
        if PAR[b]: yap(PAR[b]); Q[b]=Q[PAR[b]]*L; P[b]=P[PAR[b]]+Q[PAR[b]].apply(t)
        else: Q[b]=L; P[b]=t
    for b in PR: yap(b)
    return P,Q,n
RP,RQ,_=coz('hang',True); RP={k:v[0] for k,v in RP.items()}; RQ={k:v[0] for k,v in RQ.items()}
# ---- hedef iskelet (oyundaki Ali/Erkek)
b=open(GLB,'rb').read(); J=json.loads(b[20:20+struct.unpack('<I',b[12:16])[0]]); N=J['nodes']; DP={};DQ={};DS={};UST={};LT={}
def gez(i,q,p,s,u):
    d=N[i]; n=d.get('name'); lq=Ro.from_quat(d.get('rotation',[0,0,0,1])); lt=np.array(d.get('translation',[0,0,0.])); ls=d.get('scale',[1,1,1])[0]; DP[n]=p+q.apply(lt*s); DQ[n]=q*lq; DS[n]=s*ls; UST[n]=u; LT[n]=(lq,lt)
    for c in d.get('children',[]): gez(c,DQ[n],DP[n],DS[n],n)
for r in J['scenes'][0]['nodes']: gez(r,Ro.identity(),np.zeros(3),1.,None)
COC={'Shoulder':'UpperArm','UpperArm':'LowerArm','LowerArm':'Hand','Hand':'MiddleProximal','UpperLeg':'LowerLeg','LowerLeg':'Foot','Foot':'Toes','Toes':'ToesEnd'}
def iki(a,b): a=a/np.linalg.norm(a); b=b/np.linalg.norm(b); return Ro.from_rotvec(np.cross(a,b)/max(1e-9,np.linalg.norm(np.cross(a,b)))*np.arccos(np.clip(a@b,-1,1)))
def hiza(n):
    if '_' not in n: return Ro.identity()
    y,u=n.split('_'); c=y+'_'+COC[u]; return iki(RP[c]-RP[n],DP[c]-DP[n]) if c in RP and c in DP else Ro.identity()
HZ={n:hiza(n) for n in KEMIK}; bac=lambda P:np.linalg.norm(P['Left_UpperLeg']-P['Left_LowerLeg'])+np.linalg.norm(P['Left_LowerLeg']-P['Left_Foot']); ORAN=bac(DP)/bac(RP); print('bacak oranı',round(ORAN,3))
ss=lambda a,b,x:(lambda u:u*u*(3-2*u))(np.clip((np.asarray(x,float)-a)/(b-a),0,1))
def fk(Q,h,n):
    P={'Hips':h}
    def yer(b):
        if b in P: return P[b]
        u=UST[b]; P[b]=yer(u)+(Q[u] if u in Q else None).apply(LT[b][1]*DS[u]); return P[b]
    for b in KEMIK+['Left_ToesEnd','Right_ToesEnd','Left_MiddleProximal','Right_MiddleProximal']: yer(b)
    return P
def bacak(Q,P,y,hedef,w): # iki kemikli çözüm, ayağın dünya dönüşü korunur
    U,L,F=[y+'_'+k for k in('UpperLeg','LowerLeg','Foot')]
    for i in range(len(hedef)):
        if w[i]<=1e-4: continue
        a,b_,c=P[U][i],P[L][i],P[F][i]; t=c+(hedef[i]-c)*w[i]; ab=np.linalg.norm(a-b_); bc=np.linalg.norm(b_-c); m=np.clip(np.linalg.norm(t-a),abs(ab-bc)+1e-4,(ab+bc)*.999)
        d=(a-b_)/ab; e=(c-b_)/bc; ek=np.cross(d,e); ek/=np.linalg.norm(ek); c0=np.arccos(np.clip(d@e,-1,1)); c1=np.arccos(np.clip((ab*ab+bc*bc-m*m)/(2*ab*bc),-1,1)); r1=Ro.from_rotvec(ek*(c1-c0)); c2=b_+r1.apply(c-b_); r2=iki(c2-a,t-a)
        for n_,r in((U,r2),(L,r2*r1)): x=Q[n_].as_quat(); x[i]=(r*Q[n_][i]).as_quat(); Q[n_]=Ro.from_quat(x)
# ---- klipler. Kare numaraları kaydın kendi kareleri. yuz: engelin yüzü (z), ust: engelin üstü (y), iskelet birimi
TAN=dict(
 Ali_Atla=dict(src='vault',a=0,b=50,yuz=.82,ust=.50,parmak=14),
 Ali_Cik=dict(src='hang',a=0,b=34,yuz=.245,ust=.854,parmak=8),
 Ali_Tirman=dict(src='climb',a=10,b=100,yuz=1.885,ust=1.078,parmak=44))
EL=dict(Ali_Atla=[(1,11,34),(-1,11,15),(-1,34,44)],Ali_Cik=[(1,0,19),(-1,0,19)],Ali_Tirman=[(-1,31,66),(1,51,68)])
C={};TB={};PN={}
for ad,o in TAN.items():
    SP,SQ,n=coz(o['src']); a,b_=o['a'],o['b']; F=np.arange(a,b_+1); K=len(F)
    Q={k:SQ[k][a:b_+1]*RQ[k].inv()*HZ[k].inv()*DQ[k] for k in KEMIK}
    h=SP['Hips'][a:b_+1]*ORAN+(DP['Hips']-RP['Hips']*ORAN)*[1,0,1]; P=fk(Q,h,K); taban=DP['Left_Toes'][1]
    # yana kayma: yalnız ayaklar ve eller serbestken silinir
    x=h[:,0]; kay={'Ali_Atla':(28,42),'Ali_Cik':(14,27),'Ali_Tirman':(58,90)}[ad]; son=x[-3:].mean(); h=h-np.outer(son*ss(*kay,F),[1,0,0])
    P=fk(Q,h,K)
    # ayak kilidi (Braced Hang'in sonunda ayaklar kenarda kayıyor)
    if ad=='Ali_Cik':
        for y,f0 in(('Left',28),('Right',27)): hd=np.tile(P[y+'_Foot'][-1],(K,1)); bacak(Q,P,y,hd,ss(f0-6,f0,F))
        P=fk(Q,h,K)
    # kökün yolu. y: kalça − doğal ayakta kalça yüksekliği; başta zemin, sonda üst yüz
    g=lambda v,s:gaussian_filter1d(v,s,mode='nearest'); D0=.53
    if ad=='Ali_Atla': ky=np.clip(g(h[:,1],1.2)-D0,0,None)*ss(13,19,F)*(1-ss(37,43,F))
    elif ad=='Ali_Cik': u=ss(14,29,F); ky=(g(h[:,1],1.2)-D0)*(1-u)+o['ust']*u
    else: u=ss(60,84,F); ky=np.maximum.accumulate((np.clip(g(h[:,1],1.5)-D0,0,None)*ss(26,31,F))*(1-u)+o['ust']*u)
    kz=g(h[:,2],2.); 
    if ad=='Ali_Atla': kz=np.maximum.accumulate(kz)
    yer=h-np.stack([0*ky,ky,kz],1); goz=g(P['Head'][:,1]-ky,2)*OLC+.10
    lq=[]; 
    for k in KEMIK:
        u=UST[k]; q=((Q[u].inv() if u in Q else DQ[u].inv())*Q[k]).as_quat()
        for i in range(1,K):
            if q[i]@q[i-1]<0: q[i]=-q[i]
        lq.append(q)
    u=UST['Hips']; hl=DQ[u].inv().apply(yer-DP[u])/DS[u]
    pf={}
    for k in SP:
        if re.search('Thumb|Index|Middle|Ring|Pinky',k) and not k.endswith('End') and k in DP:
            i=o['parmak']; par=PAR[k]; W=lambda b:SQ[b][i]*RQ[b].inv(); c=[z for z in PAR if PAR[z]==k]; 
            loc=lambda b:(HZ[b] if b in HZ else iki(RP[[z for z in PAR if PAR[z]==b][0]]-RP[b],DP[[z for z in PAR if PAR[z]==b][0]]-DP[b])); pf[k]=[round(float(v),4) for v in ((W(par)*loc(par).inv()*DQ[par]).inv()*(W(k)*loc(k).inv()*DQ[k])).as_quat()]
    C[ad]=dict(s=round((K-1)/30,5),v=0,t=1,k=K,q=base64.b64encode(np.round(np.stack(lq)*32767).astype('<i2').tobytes()).decode(),p=base64.b64encode(np.round(hl*30000).astype('<i2').tobytes()).decode(),f=pf); assert abs(hl).max()<1.09
    r=lambda v,s=1:[round(float(q),3) for q in v*s]; P=fk(Q,h,K); TB[ad]=dict(a=a,ust=round(o['ust']*OLC,3),z=r(kz-o['yuz'],OLC),y=r(ky,OLC),g=r(goz)); PN[ad]=(P,o,F)
    # el temasları: [yan (1 sol, -1 sağ), ilk kare, son kare, yana, üst yüzden yukarı, engelin yüzünden ileri] (m)
    TB[ad]['el']=[[yn,f0,f1]+[round(float(v)*OLC,3) for v in (np.median(P[('Left' if yn>0 else 'Right')+'_Hand'][f0-a:f1-a+1],0)-[0,o['ust'],o['yuz']])] for yn,f0,f1 in EL[ad]]; print('  el',TB[ad]['el'])
    print(ad,'kare',a,b_,'bitiş kök z',TB[ad]['z'][-1],'y',TB[ad]['y'][-1])
    for f in range(a,b_+1,3):
        i=f-a; q=lambda n:'%6.2f %6.2f %6.2f'%tuple((P[n][i]-[0,o['ust'],o['yuz']])*OLC); print(f,'kök %.2f %.2f göz %.2f'%(TB[ad]['z'][i],TB[ad]['y'][i],goz[i]),*[q(m) for m in('Hips','Left_Hand','Right_Hand','Left_Toes','Right_Toes')],sep=' | ')
bas='// Ali tırmanma ve engel aşma: kullanıcının Mixamo\'dan indirdiği Vault Over Box (Ali_Atla), Braced Hang To Crouch (Ali_Cik), Climbing (Ali_Tirman). 30 kare/sn.\n// Üretim: Unity/Tools/Animasyon/ali71/uret71.py. Elle düzenlenmez. TABLO: kökün kayıttaki yolu (z: engelin yüzüne göre m, y: m), g: göz yüksekliği, a: ilk karenin kayıttaki numarası, ust: kayıttaki engelin yüksekliği.\n'
open(CIK,'w').write(bas+'export const TIRKLIP = '+json.dumps(C,separators=(',',':'))+';\nexport const TABLO = '+json.dumps(TB,separators=(',',':'))+';\n'); print('boyut',os.path.getsize(CIK))
from PIL import Image,ImageDraw; w,hh,m=150,230,12; im=Image.new('RGB',(w*m,hh*3),'white'); G=ImageDraw.Draw(im)
for s,(ad,(P,o,F)) in enumerate(PN.items()):
    for k in range(m):
        i=round(k*(len(F)-1)/(m-1)); cz=P['Hips'][i][2]; X=lambda z:k*w+w/2+(z-cz)*140; Y=lambda y:(s+1)*hh-8-y*140*(.72 if s==2 else 1)
        G.line([(X(o['yuz']),Y(0)),(X(o['yuz']),Y(o['ust'])),(X(o['yuz'])+40,Y(o['ust']))],fill=(150,150,150),width=2)
        for y,c in(('Left_',(20,90,220)),('Right_',(210,60,30))):
            for z in(['Hips']+[y+n for n in('UpperLeg','LowerLeg','Foot','Toes','ToesEnd')],['UpperChest']+[y+n for n in('Shoulder','UpperArm','LowerArm','Hand','MiddleProximal')]): G.line([(X(P[n][i][2]),Y(P[n][i][1])) for n in z],fill=c,width=3)
        G.line([(X(P[n][i][2]),Y(P[n][i][1])) for n in('Hips','Spine','Chest','UpperChest','Neck','Head')],fill=(40,40,40),width=4); G.text((k*w+3,s*hh+3),f'{ad} {F[i]}',fill=(0,0,0))
im.save(BAK,quality=90)
