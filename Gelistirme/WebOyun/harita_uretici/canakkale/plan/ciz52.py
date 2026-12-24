# üstten görünüm: python3 ciz52.py cikti.jpg [x z yarıçap boy]
import json, sys, numpy as np
from PIL import Image, ImageDraw, ImageFont
P=json.load(open('tmp/p.json')); H=np.fromfile('tmp/h.f32',dtype=np.float32).reshape(1001,1001); W=2000
cx,cz,R,boy=(0,0,1000,2000) if len(sys.argv)<5 else tuple(float(v) for v in sys.argv[2:6]); boy=int(boy); K=boy/(2*R); yakin=K>2
F=ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf',22)
# yükseklik örnekle
# yumuşak (kübik spline) örnekleme: 8 m ızgaranın kare izleri gölgede görünmesin
def _w(f): return [(1-f)**3/6,(3*f**3-6*f**2+4)/6,(-3*f**3+3*f**2+3*f+1)/6,f**3/6]
def ornek(A,v,u):  # ayrık kübik B-spline: A[v,u] (v satır, u sütun ekseni)
    def ek(M,e): i=np.floor(e).astype(int); f=e-i; w=_w(f); return sum(M[np.clip(i+k-1,0,M.shape[0]-1)]*w[k][:,None] for k in range(4))
    return ek(ek(A,v).T,u).T
def dogrusal(A,v,u): i=np.clip(np.floor(v).astype(int),0,A.shape[0]-2); j=np.clip(np.floor(u).astype(int),0,A.shape[1]-2); a=np.clip(v-i,0,1)[:,None]; b=np.clip(u-j,0,1)[None,:]; return (A[np.ix_(i,j)]*(1-b)+A[np.ix_(i,j+1)]*b)*(1-a)+(A[np.ix_(i+1,j)]*(1-b)+A[np.ix_(i+1,j+1)]*b)*a
u=(np.arange(boy)/K+cx-R+1000)/2; v=(np.arange(boy)/K+cz-R+1000)/2; HD=H.astype(np.float64); h=ornek(HD,v,u); hs=dogrusal(HD,v,u); h=np.where((hs<0)!=(h<0),hs,h)
gz,gx=np.gradient(h,1/K); n=1/np.sqrt(1+gx*gx+gz*gz); s=np.clip((gx*.62+gz*.45+.64)*n,0,1.3); sl=np.hypot(gx,gz)
t=np.clip(h/66,0,1)[...,None]; rs=np.random.RandomState(5)
def gur(m): q=max(1.0,m*K/2); n=int(boy/q)+6; e=np.arange(boy)/q+rs.rand()+1; a=ornek(rs.randn(n,n),e,e); return a/a.std()  # m metre dalga boylu sürekli gürültü: karo izi yok
g=(gur(260)*.10+gur(70)*.09+gur(18)*.07+(gur(5)*.05 if yakin else 0)+(gur(1.6)*.05 if yakin else 0))[...,None]; g2=rs.rand(boy,boy)[...,None]-.5
ok=np.clip((g*3.2+.45+.25*t),0,1); ok=ok*ok*(3-2*ok); c=np.array([150,120,84])*(1-ok)+np.array([176,142,98])*ok; c=c+(gur(33)*4+gur(9)*3)[...,None]*np.array([1,.86,.66])+g2*(12 if yakin else 6)
k=np.clip((sl-.5)/.4,0,1)[...,None]; c=c*(1-k)+np.array([214,200,176])*k; k=np.clip(1-h/3.2,0,1)[...,None]; c=c*(1-k*.7)+np.array([206,188,150])*k*.7
c=c*(.44+.84*s[...,None]); w=h<0; d=np.clip(-h/9,0,1)[...,None]; c=np.where(w[...,None],np.array([74,128,134])*(1-d)+np.array([38,84,112])*d,c)
SS=2 if boy<=2200 else 1
im=Image.fromarray(np.clip(c,0,255).astype(np.uint8)).resize((boy*SS,boy*SS)); D=ImageDraw.Draw(im); K*=SS
q=lambda x,z:((x-cx+R)*K,(z-cz+R)*K)
def cz_(L,renk,en): D.line([q(*p[:2]) for p in L],fill=renk,width=max(1,int(round(en))),joint='curve')
for L in P['YOL']: cz_(L,(120,86,54),9*K if yakin else 4.4*SS)
for L in P['YOL']: cz_(L,(214,184,138),7*K if yakin else 3*SS)
for x,z,r,_ in P['KRATER']:
    X,Z=q(x,z); r=max(r*K,1*SS); D.ellipse((X-r,Z-r,X+r,Z+r),fill=(112,80,52),outline=(188,150,108) if yakin else None)
if yakin:
    for h0 in P['SIP']:
        w0=[1.15,.75,.75,1.15][h0['t']]; cz_(h0['P'],(206,184,140),(w0+.5)*2*K if h0['t']<2 else w0*2*K)
for t0 in P['TUN']: cz_(t0['P'],(214,60,36),2.3*K if yakin else 2*SS); 
for t0 in P['TUN']:
    for x,z,_,ux,uz in t0['O']: D.polygon([q(x+ux*a-uz*b,z+uz*a+ux*b) for a,b in ((4,2.5),(4,-2.5),(-4,-2.5),(-4,2.5))],fill=(236,120,60))
for h0 in P['SIP']:
    if h0['t']>1 and not yakin: continue
    w0=[1.15,.75,.75,1.15][h0['t']]; cz_(h0['P'],[(66,38,20),(92,56,32),(140,98,60),(48,28,16)][h0['t']],w0*2*K if yakin else (1.5 if h0['t']==0 else 1)*SS)
for x,z,ux,uz in P['SKOP'] if yakin else []: D.line([q(x-ux*1.6,z-uz*1.6),q(x+ux*1.6,z+uz*1.6)],fill=(230,200,140),width=int(1.6*K))
for t0 in P['TEL']: cz_([t0[i:i+2] for i in range(0,len(t0),2)],(50,46,44),.5*K if yakin else 1)
for x,z,_ in P['DEMIR']:
    X,Z=q(x,z); r=max(1.1*K,.8*SS) if yakin else .8*SS; D.line((X-r,Z-r,X+r,Z+r),fill=(80,30,16),width=max(1,int(.3*K))); D.line((X-r,Z+r,X+r,Z-r),fill=(80,30,16),width=max(1,int(.3*K)))
for x,z,yw,_ in P['TELRULO'] if yakin else []:
    c_,s_=np.cos(yw),np.sin(yw); D.line([q(x-c_*2,z+s_*2),q(x+c_*2,z-s_*2)],fill=(38,36,36),width=max(1,int(.8*K)))
for x,z,_,_t in P['HALKA'] if yakin else []:
    X,Z=q(x,z); r=.65*K; D.ellipse((X-r,Z-r,X+r,Z+r),outline=(70,34,20),width=max(1,int(.25*K)))
RN={'Cadir':(232,222,196),'TopTabya':(120,112,96),'KomutaSiginak':(90,66,44),'Iskele':(120,84,50),'Tekne':(120,84,50),'KuruAgac_A':(70,52,38),'TankEnkaz':(74,58,44),'KiyiKaya_A':(196,178,146),'KiyiKaya_B':(188,168,134)}
import math
def kut(x,z,yaw,w,d,renk):
    c_,s_=math.cos(yaw),math.sin(yaw); D.polygon([q(x+a*c_+b*s_,z-a*s_+b*c_) for a,b in ((w,d),(-w,d),(-w,-d),(w,-d))],fill=renk)
for e in P['ESYA']:
    if e[0]=='TelgrafDirek' and not yakin: continue
    w0,d0={'Cadir':(2.1,2.6),'TopTabya':(4.6,3),'KomutaSiginak':(3,2.4),'Iskele':(1.4,8),'Tekne':(.9,2.6),'TelgrafDirek':(.3,.3),'KiyiKaya_A':(2,2),'KiyiKaya_B':(2,2),'TankEnkaz':(1.25,2.6)}.get(e[0],(.8,.7)); m=1 if yakin else 1.2 if e[0].startswith('KiyiKaya') else 2.0; kut(e[1],e[2],e[3],w0*m,d0*m,RN.get(e[0],(150,110,64)))
for u0 in P['UCURUM'] if yakin else []: kut(u0[1],u0[2],u0[3],8,1.5,(240,232,212))
for a in P['ARAC']: kut(a[1],a[2],a[3],1.25*(1 if yakin else 5),2.6*(1 if yakin else 5),(58,52,44) if a[0]=='SiperTanki' else (92,84,70))
for _,x,z,yw,_y in P['ENKAZT']: kut(x,z,yw,1.25*(1 if yakin else 5),2.6*(1 if yakin else 5),(150,46,24))
for x,z,qy,_ in P['KULE']:
    X,Z=q(x,z); r=1.7*K if yakin else 4*SS; D.rectangle((X-r,Z-r,X+r,Z+r),fill=(250,236,200),outline=(60,30,10),width=SS)
    if yakin: a=[(0,1),(1,0),(0,-1),(-1,0)][qy]; D.line([q(x+a[0]*1.7,z+a[1]*1.7),q(x+a[0]*5.2,z+a[1]*5.2)],fill=(120,84,50),width=int(1*K))
im=im.resize((boy,boy),Image.LANCZOS); D=ImageDraw.Draw(im); K/=SS
if not yakin:
    for y in P['YER']: D.text(q(y[1],y[2]-30),y[0],fill=(255,250,236),font=F,anchor='mm',stroke_width=3,stroke_fill=(52,28,12))
    D.rectangle((40,1940,40+1000*K,1950),fill=(255,250,236)); D.text((40,1905),'1 km',fill=(255,250,236),font=F,stroke_width=3,stroke_fill=(52,28,12))
im.save(sys.argv[1],quality=90)
