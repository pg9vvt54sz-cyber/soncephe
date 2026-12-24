# yanan FATİH yazısı: yazının kendisinden yükselen alev (ısı alanı: yukarı taşınma + türbülans + soğuma), kusursuz döngü, tek şerit görsel
import numpy as np; from PIL import Image, ImageFilter; from scipy.ndimage import map_coordinates, gaussian_filter
S='/tmp/claude-0/s/063057783081/scratchpad/'; rng=np.random.default_rng(7)
m0=np.array(Image.open(S+'v50/ref/fatih_yazi.png').convert('L')).astype(np.float32)/255; H,W=m0.shape
K=28; G=8; TOP=K+G   # K kare döngü, G kare geçiş
ys,xs=np.mgrid[0:H,0:W].astype(np.float32)
def gur(sx,sy,n):  # zamanda ve yukarı doğru kayan yumuşak gürültü
    a=rng.standard_normal((H*3,W)).astype(np.float32); a=gaussian_filter(a,(sy,sx),mode='wrap'); return a/a.std()
N1,N2,N3=gur(11,15,0),gur(5,8,0),gur(26,34,0)
def ornek(N,t,v): o=int(t*v)%(H*3); return np.roll(N,-o,0)[:H]
isi=np.zeros((H,W),np.float32); kareler=[]; ust=np.clip(m0,0,1)
for t in range(110+TOP):
    a,b,c=ornek(N1,t,7.),ornek(N2,t,9.),ornek(N3,t,4.)
    dx=a*1.5+b*1.0+c*.9; dy=4.8+1.6*b+1.0*a
    isi=map_coordinates(isi,[ys+dy,xs+dx],order=1,mode='constant')
    isi=gaussian_filter(isi,(.9,.75)); yuk=np.clip((114-ys)/58,0,1); isi=np.clip(isi*(.950-.08*yuk)-(.018+.045*yuk)-.055*np.clip(-b-.1,0,2)*(.5+yuk),0,1.3)
    kay=ust*np.clip(.50+.46*a+.34*b,0,1.05); isi=np.maximum(isi,kay)
    if t>=110: kareler.append(isi.copy())
F=[kareler[i] if i>=G else kareler[i]*(i/G)+kareler[i+K]*(1-i/G) for i in range(K)]
R=np.array([[0,0,0,0],[.12,90,8,0],[.3,205,42,4],[.5,255,112,10],[.72,255,190,48],[.9,255,240,150],[1.1,255,255,235]],np.float32)
def renk(h): return np.stack([np.interp(h,R[:,0],R[:,k]) for k in (1,2,3)],-1)
kesk=np.clip((m0-.35)/.4,0,1); kon=np.clip(gaussian_filter(m0,2.2)*2.2,0,1)
cik=[]
for i,h in enumerate(F):
    alev=renk(h*.80); aa=np.clip((h-.07)/.30,0,1)**.85
    # yazı: altta koyu kor, üstte beyaza yakın sarı; kenarında koyu kontur (açık zeminde de okunur)
    g=np.clip((ys-116)/60,0,1)[...,None]; yz=(1-g)*np.array([255,252,214])+g*np.array([255,190,52]); yz=yz*(.94+.06*np.clip(h,0,1)[...,None])
    kn=kon[...,None]; c=alev*(1-kn*.80)+np.array([70,14,0])*kn*.80; A=np.maximum(aa,kon*.92); k=kesk[...,None]; c=c*(1-k)+yz*k; A=np.maximum(A,kesk)
    cik.append(np.dstack([c,A*255]).clip(0,255).astype(np.uint8))
x0,x1,y0,y1=108,312,52,184; w,h=(x1-x0),(y1-y0); O=(170,110); st=Image.new('RGBA',(O[0],O[1]*K))
for i,c in enumerate(cik):
    im=Image.fromarray(c,'RGBA').crop((x0,y0,x1,y1)); p=np.array(im).astype(np.float32); al=p[...,3:]/255; pm=np.dstack([p[...,:3]*al,p[...,3]]).clip(0,255).astype(np.uint8); q=np.array(Image.fromarray(pm,'RGBA').resize(O,Image.LANCZOS)).astype(np.float32); al=np.maximum(q[...,3:]/255,1e-3); st.paste(Image.fromarray(np.dstack([q[...,:3]/al,q[...,3]]).clip(0,255).astype(np.uint8),'RGBA'),(0,O[1]*i))
st.save(S+'web/site/img/rutbe/fatih_alev.webp',quality=72,method=6)
import os; print(st.size,os.path.getsize(S+'web/site/img/rutbe/fatih_alev.webp')//1024,'KB')
Z=Image.new('RGB',(O[0]*4,O[1]*4),(52,48,46))
for i in range(16):
    q=st.crop((0,O[1]*(i*28//16),O[0],O[1]*(i*28//16+1))); Z.paste(q,(i%4*O[0],i//4*O[1]),q)
if 1: d=Image.new('RGB',(O[0],O[1]),(214,196,170))
Z.save(S+'v50/g/alev.png')
