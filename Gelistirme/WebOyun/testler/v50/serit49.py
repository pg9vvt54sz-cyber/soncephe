# ismin arkasında yanan ateş şeridi (yazısız): fatih_alev ile aynı benzetim, kaynak alt kenardaki yumuşak kor
import numpy as np, os; from PIL import Image; from scipy.ndimage import map_coordinates, gaussian_filter
S='/tmp/claude-0/s/063057783081/scratchpad/'; rng=np.random.default_rng(23); H,W=120,420; K,G=28,8; ys,xs=np.mgrid[0:H,0:W].astype(np.float32)
def gur(sx,sy):
    a=gaussian_filter(rng.standard_normal((H*3,W)).astype(np.float32),(sy,sx),mode='wrap'); return a/a.std()
N1,N2,N3=gur(12,13),gur(5,7),gur(30,30); O_=lambda N,t,v:np.roll(N,-(int(t*v)%(H*3)),0)[:H]
u=(xs-W/2)/(W/2); kenar=np.clip((1-np.abs(u)**2.6)*1.15-.1,0,1); src=np.clip(1-np.abs(ys-88)/26,0,1)*kenar; isi=np.zeros((H,W),np.float32); L=[]
for t in range(110+K+G):
    a,b,c=O_(N1,t,7.),O_(N2,t,9.),O_(N3,t,4.); yuk=np.clip((84-ys)/62,0,1)
    isi=map_coordinates(isi,[ys+4.6+1.5*b+a,xs+a*1.5+b+c*.9],order=1,mode='constant'); isi=gaussian_filter(isi,(.9,.75))
    isi=np.clip(isi*(.968-.055*yuk)-(.012+.030*yuk)-.050*np.clip(-b-.1,0,2)*(.5+yuk),0,1.2); isi=np.maximum(isi,src*np.clip(.62+.42*a+.30*b,0,1.05))
    if t>=110: L.append(isi.copy())
F=[L[i] if i>=G else L[i]*(i/G)+L[i+K]*(1-i/G) for i in range(K)]
R=np.array([[0,0,0,0],[.12,80,6,0],[.32,190,34,4],[.55,248,96,8],[.8,255,165,34],[1.1,255,214,96]],np.float32); w,h=210,60; st=Image.new('RGBA',(w,h*K))
for i,q in enumerate(F):
    c=np.stack([np.interp(q*.92,R[:,0],R[:,k]) for k in (1,2,3)],-1); A=np.clip((q-.06)/.28,0,1)**.8*np.clip((H-ys)/14,0,1); pm=np.dstack([c*A[...,None],A*255]).clip(0,255).astype(np.uint8); z=np.array(Image.fromarray(pm,'RGBA').resize((w,h),Image.LANCZOS)).astype(np.float32); al=np.maximum(z[...,3:]/255,1e-3); st.paste(Image.fromarray(np.dstack([z[...,:3]/al,z[...,3]]).clip(0,255).astype(np.uint8),'RGBA'),(0,h*i))
p=S+'web/site/img/rutbe/alev_serit.webp'; st.save(p,quality=66,method=6); print(st.size,os.path.getsize(p)//1024,'KB')
