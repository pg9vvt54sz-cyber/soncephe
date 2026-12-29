# Buz Perisi kıyafeti (RP seviye 51), kumaş boyası: bütün desenler burada çizilir (buz eğreltisi, kar taneleri, gümüş sırma); hazır resim kullanılmaz.
import numpy as np, cv2
from numpy import sin,cos,pi
EN,BOY=4096,2816
# bölge: x, y, en, boy (piksel). u soldan sağa, v yukarıdan aşağı
B=dict(T=(0,0,1600,1200),K=(1620,0,760,1000),L=(2400,0,820,940),BT=(3240,0,850,1000),E2=(640,1220,1700,800),ET=(0,2036,2340,780),UK=(2360,1680,1730,330),YK=(2900,1020,1180,240),KM=(2900,1280,1180,150))
ETB=.66 # etek dokusunun boyu (metre)
def etekBoy(u): """u: 0 sırt ortası, .5 ön → eteğin o yandaki boyu (m): kısa, sol yanı uzun"""; a=(np.asarray(u,float)-.5)*2*pi; return .255+.375*((1+cos(a-pi*.56))/2)**2.6
hx=lambda s:np.array([int(s[i:i+2],16) for i in(0,2,4)],float)
BEYAZ,BUZ,ACIK,MAVI,SAFIR,GECE=[hx(q) for q in('f4faff','d3ebfb','a4d5f6','5ba6e2','2b69b8','173f82')]
ss=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((np.asarray(x,float)-a)/(b-a),0,1))
def uv(ad,u,v): x,y,w,h=B[ad]; return np.stack([(x+3+np.clip(u,0,1)*(w-6))/EN,(y+3+np.clip(v,0,1)*(h-6))/BOY],-1)
class Nakis:
    """iplik işi: çizgiler tek maskede toplanır, sonra kabartma gibi aydınlatılır"""
    def __init__(s,w,h): s.m=np.zeros((h*2,w*2),np.uint8); s.w,s.h=w,h
    def cizgi(s,P,k=2.,d=255): cv2.polylines(s.m,[np.round(np.asarray(P,float)*2*16).astype(np.int32)],False,int(d),max(1,int(round(k*2))),cv2.LINE_AA,4)
    def dolu(s,P,d=255): cv2.fillPoly(s.m,[np.round(np.asarray(P,float)*2*16).astype(np.int32)],int(d),cv2.LINE_AA,4)
    def nokta(s,x,y,r,d=255): cv2.circle(s.m,(int(x*32),int(y*32)),int(r*32),int(d),-1,cv2.LINE_AA,4)
    def kar(s,x,y,R,tip=0,k=None,don=0.):
        """altı kollu kar tanesi; tip dalların dizilişini değiştirir"""
        k=k or max(1.2,R*.045); D=[((.38,.26),(.62,.34),(.82,.17)),((.30,.16),(.50,.40),(.72,.24)),((.45,.36),(.70,.20)),((.25,.20),(.42,.20),(.60,.32),(.80,.16))][tip%4]
        for i in range(6):
            a=don+i*pi/3+pi/6; e=np.array([cos(a),sin(a)]); o=np.array([x,y]); s.cizgi([o+e*R*.10,o+e*R*.95],k)
            for t,L in D:
                for sg in(1,-1): b=a+sg*pi/3; f=np.array([cos(b),sin(b)]); s.cizgi([o+e*R*t,o+e*R*t+f*R*L],k*.8)
            n=np.array([-e[1],e[0]]); q=o+e*R; s.dolu([q-e*R*.12,q+n*R*.055,q+e*R*.10,q-n*R*.055])
            if tip%2==0: h=[o+R*.20*np.array([cos(a+j*pi/3-pi/6),sin(a+j*pi/3-pi/6)]) for j in range(2)]; s.cizgi(h,k)
            else: q=o+e*R*.16; s.dolu([q-e*R*.10,q+n*R*.05,q+e*R*.10,q-n*R*.05])
    def egrelti(s,x,y,a,L,eg=.6,k=3.,dal=9,kat=2,ac=.95,gen=1e9):
        """cam üstünde büyüyen buz: kıvrılan sap, iki yana incelen dallar"""
        t=np.linspace(0,1,24); f=a+eg*t**1.4; P=np.stack([x+np.cumsum(cos(f))*L/24,y+np.cumsum(sin(f))*L/24],1); P=np.concatenate([[[x,y]],P])
        for i in range(0,24,3): s.cizgi(P[i:i+4],max(.7,k*(1-i/27)))
        if kat<=0: return
        for i in range(dal):
            u=(i+.8)/(dal+.6); j=int(u*24); l=min(L*.44,gen)*(1-u)**.75*(1 if u>.18 else u/.18*.7+.3)
            for sg in(1,-1): s.egrelti(*P[j],f[min(j,23)]+sg*ac,l,-sg*.55,k*.62,max(3,dal-3),kat-1,ac)
    def bitir(s):
        a=cv2.resize(s.m,(s.w,s.h),interpolation=cv2.INTER_AREA).astype(np.float32)/255; return a
def islet(I,m,renk=(236,244,252),yuk=1.,golge=.42,koyu=(96,128,176),parla=1.):
    """maskeyi sırma gibi işler: altına gölge, üstüne ışık alan iplik"""
    m=np.clip(m,0,1); g=cv2.GaussianBlur(m,(0,0),3.2); g=np.roll(g,(3,2),(0,1)); I=I*(1-golge*np.clip(g*1.3,0,1)*(1-m))[...,None]
    h=cv2.GaussianBlur(m,(0,0),1.3); gx,gy=cv2.Sobel(h,cv2.CV_32F,1,0),cv2.Sobel(h,cv2.CV_32F,0,1); l=np.clip(.62-(gx*.45+gy*.85)*yuk,0,1.25); r=np.random.default_rng(3).normal(0,.05,m.shape); l=np.clip(l+r,0,1.2)[...,None]
    c=np.asarray(koyu,float)*(1-np.clip(l,0,1))+np.asarray(renk,float)*np.clip(l,0,1)+np.clip(l-.85,0,1)*60*parla; return I*(1-m[...,None])+np.clip(c,0,255)*m[...,None]
def zemin(w,h,D): # dikey renk geçişi: [(yer, renk)]
    y=np.linspace(0,1,h); return np.repeat(np.stack([np.interp(y,[a for a,_ in D],[c[k] for _,c in D]) for k in range(3)],-1)[:,None],w,1)
def dokuma(w,h,k=1.,tohum=1): y,x=np.mgrid[:h,:w]; r=np.random.default_rng(tohum); n=cv2.GaussianBlur(r.normal(0,1,(h,w)).astype(np.float32),(0,0),1.1); return (k*(2.2*sin((x*.9+y*1.7)*1.05)*sin((x*.9-y*1.7)*1.05)+6*n))[...,None]
def saten(w,h,guc=.10,kat=7,tohum=1): # kumaşın üstünde boydan boya yumuşak ışık yolları
    r=np.random.default_rng(tohum); x=np.linspace(0,1,w); y=np.linspace(0,1,h)[:,None]; f=0
    for i in range(kat): f=f+sin(2*pi*(x[None]*r.uniform(1.5,7)+y*r.uniform(-.9,.9)+r.uniform()))/kat**.5
    return (1+guc*f)[...,None]
def pul(I,n,r,tohum=1,alan=None): # serpme kristal tozu
    g=np.random.default_rng(tohum); h,w=I.shape[:2]; m=np.zeros((h,w),np.uint8)
    for _ in range(n):
        x,y=g.uniform(0,w),g.uniform(0,h)
        if alan is not None and g.uniform()>alan(x/w,y/h): continue
        cv2.circle(m,(int(x*16),int(y*16)),int(g.uniform(.6,1.)*r*16),int(g.uniform(120,255)),-1,cv2.LINE_AA,4)
    m=m.astype(float)/255; hal=cv2.GaussianBlur(m,(0,0),r*2.2); return np.clip(I+hal[...,None]*np.array([60,75,80.])*1.3,0,255)*(1-m[...,None])+255*m[...,None]
def cizgiler(w,h,L,k): N=Nakis(w,h); [N.cizgi(P,k) for P in L]; return N.bitir()
def dikis(I,P,kenar=2.2): # iki parçanın birleştiği dikiş: koyu oluk ve yanında ışık
    h,w=I.shape[:2]; m=cizgiler(w,h,[P],kenar); a=cv2.GaussianBlur(m,(0,0),2.5); I=I*(1-.45*np.clip(a*1.6,0,1))[...,None]; p=np.asarray(P,float); q=cizgiler(w,h,[p+[5,0]],1.); return I+q[...,None]*26
def T():
    x0,y0,w,h=B['T']; y,x=np.mgrid[:h,:w]; u=(x/w-.5)*2; v=y/h; U=np.abs(u) # u=0 ön orta, ±1 sırt orta; v: 1.505 → 0.985 m
    taban=zemin(w,h,[(0,BEYAZ),(.18,BUZ),(.55,ACIK),(1,MAVI*.9+ACIK*.1)])
    on=.085+.135*np.clip(1-v/.62,0,1)**.9*ss(.12,.2,v)+.035*ss(.72,1,v); saf=zemin(w,h,[(0,MAVI),(.35,SAFIR),(.75,GECE*.5+SAFIR*.5),(1,GECE)]); oa=(U<on)&(v>.235+.35*np.clip(.16-U,0,1)*0); g=cv2.GaussianBlur(oa.astype(np.float32),(0,0),1.)[...,None]; I=taban*(1-g)+saf*g
    ar=.80-.05*sin(np.clip((v-.2)/.8,0,1)*pi); sa=(U>ar)&(v>.22); g=cv2.GaussianBlur(sa.astype(np.float32),(0,0),1.)[...,None]; I=I*(1-g)+saf*g
    yan=(~oa)&(~sa)&(v>.23) # yan kupta ince kar deseni
    N=Nakis(w,h)
    for j,yy in enumerate(np.arange(290,h,74)):
        for i,xx in enumerate(np.arange(20+(j%2)*42,w,84)):
            if yan[int(min(yy,h-1)),int(min(xx,w-1))]: N.kar(xx,yy,15,(i+j)%4,1.2,.2*i)
    I=islet(I,N.bitir()*yan*.75,(255,255,255),.8,.26,(110,160,215)); N=Nakis(w,h)
    for sg in(1,-1): N.egrelti(w/2+sg*w*.158,h*.99,-pi/2,h*.66,sg*.05,3.4,13,2,.72,w*.085); N.egrelti(w/2+sg*w*.315,h*.99,-pi/2,h*.58,sg*.05,3.,12,2,.72,w*.075)
    I=islet(I,N.bitir()*yan,(252,254,255),1.,.34,(104,150,210))
    # roba: beyaz üstünde dantel gibi büyük kar taneleri
    N=Nakis(w,h)
    for i in range(16): N.kar(50+i*100,120+(i%2)*62,50 if i%2 else 40,i%4,2.2,.3)
    ro=v<.225; I=islet(I,N.bitir()*ro*.85,(214,234,252),.7,.22,(120,160,210))
    I=I*saten(w,h,.05)+dokuma(w,h,.8)
    yy=np.arange(0,h,6); f=lambda a:np.interp(yy/h,np.linspace(0,1,h),a)
    onk=on[:,0] if np.ndim(on)==2 else on; ark=ar[:,0]
    for sg in(1,-1): I=dikis(I,np.stack([(.5+sg*.44/2+0*yy-.0*sg)*w+sg*24*sin((yy/h)*pi),yy],1)[int(h*.23/6):]) # yan kup dikişi
    # ön göğüslük işlemesi: aşağıdan yukarı büyüyen buz, ortada kar taneleri
    N=Nakis(w,h); c=w/2
    for yb,R in((330,46),(470,38),(600,31),(722,27),(840,25),(955,27),(1080,30)): N.kar(c,yb,R,(yb//7)%4)
    for sg in(1,-1):
        N.egrelti(c+sg*16,420,-pi/2+sg*.62,150,-sg*.5,2.6,8,2); N.egrelti(c+sg*18,560,-pi/2+sg*.52,120,-sg*.5,2.2,7,2)
        for k_ in range(5): N.egrelti(c+sg*14,690+k_*112,-pi/2+sg*.60,84,-sg*.7,2.,6,1)
    I=islet(I,N.bitir()*oa)
    N=Nakis(w,h)
    for sg in(1,-1):
        P=np.stack([c+sg*(onk[yy]*w/2),yy],1)[int(h*.235/6):]; N.cizgi(P,5.); N.cizgi(P+[sg*9,0],1.3)
        P=np.stack([c+sg*(ark[yy]*w/2),yy],1)[int(h*.225/6):]; N.cizgi(P,4.)
    N.cizgi([(0,h*.228),(w,h*.228)],5.); N.cizgi([(0,h*.228-10),(w,h*.228-10)],1.3); 
    # sırtta bağcık
    for i in range(12):
        a,b=300+i*70,370+i*70
        for sx in(0,w):
            sg=1 if sx==0 else -1; N.cizgi([(sx,(a+b)/2-35),(sx+sg*70,b-35)],5.); N.cizgi([(sx,(a+b)/2+35),(sx+sg*70,a+35)],5.); N.nokta(sx+sg*74,a+35,8)
    I=islet(I,N.bitir(),(240,247,255),1.1,.5); return pul(I,520,1.7,5,lambda a,b:.25+.75*(b<.3))
def K():
    x0,y0,w,h=B['K']; I=zemin(w,h,[(0,SAFIR),(.10,MAVI),(.30,ACIK),(.58,BUZ),(1,BEYAZ)]); N=Nakis(w,h) # v: omuz → bilek; u .5 dış yüz
    c=w/2; N.egrelti(c,h*.985,-pi/2,h*.60,.0,4.,15,2,.85)
    for sg in(1,-1): N.egrelti(c+sg*w*.27,h*.985,-pi/2,h*.40,sg*.18,2.6,11,1,.8)
    for i in range(5): N.kar(c+((i%2)*2-1)*w*.20*(i>0),h*(.10+.075*i),[44,26,26,20,18][i],i)
    I=islet(I,N.bitir()*.95,(250,253,255),1.,.30,(92,140,200)); I=dikis(I,[(6,0),(6,h)])
    for sg in(1,-1): I=dikis(I,[(c+sg*w*.40,0),(c+sg*w*.36,h)],1.4)
    return pul(I*saten(w,h,.07,7,4)+dokuma(w,h,.8,2),380,1.6,6)
CT,SRT=.652,.872 # çorap bandının üstü ve eteğin içinde kalan düz mavi parçanın kenarı (metre); eteğin en kısa yeri .81'de
def L(): # y 1.0 → 0.32 m; u .5 dış yan. Üstte eteğin içinde kalan düz mavi kapalı parça, altında ince çorap
    x0,y0,w,h=B['L']; y,x=np.mgrid[:h,:w]; yer=lambda m:int((.02+(1.0-m)/.68*.98)*h); a,b=yer(SRT),yer(CT); c=w/2
    I=zemin(w,h,[(0,MAVI),(a/h,MAVI)])*saten(w,h,.05,6,7)+dokuma(w,h,1.1,3) # düz mavi, desensiz
    # çorap: tülden ince; altından ten görünür, kumaş yalnız bacağın yanlarında ve dizde biraz yoğunlaşır
    ten=zemin(w,h,[(a/h,np.array([236,196,172.])),(.62,np.array([231,186,162.])),(1,np.array([226,180,158.]))]); u=x/w; yog=.30+.13*(.5-.5*cos(u*4*pi))+.10*np.exp(-((y-yer(.60))/60.)**2); yog=yog+.035*sin(x*2*pi/5.)+.020*sin(y*2*pi/5.)
    C=ten*(1-yog)[...,None]+np.array([236,243,250.])*yog[...,None]; N=Nakis(w,h); N.egrelti(c,h*.99,-pi/2,(h-b)*.74,0,2.2,12,2,.72,w*.09)
    for j in range(8):
        for q in(.12,.88) if j%2 else(.0,.24,.76,1.): N.kar(q*w,b+66+j*52,9,j,1.)
    C=islet(C,N.bitir()*.60,(255,255,255),.6,.10,(214,196,196)); bant=((y>b)&(y<b+48)).astype(np.float32); bant=cv2.GaussianBlur(bant,(0,0),1.)[...,None]*.78; C=C*(1-bant)+np.array([246,250,254.])*bant; N=Nakis(w,h) # dantel bant
    for i in range(18): xx=(i+.5)*w/18; N.kar(xx,b+17,11,1,1.3); N.cizgi([(xx+np.cos(q)*w/36,b+33+np.sin(q)*13) for q in np.linspace(0,pi,9)],2.)
    N.cizgi([(0,b+3),(w,b+3)],3.); N.cizgi([(0,b+31),(w,b+31)],2.4); C=islet(C,N.bitir(),(252,254,255),1.,.30,(110,156,212))
    m=(y>a).astype(np.float32)[...,None]; return I*(1-m)+C*m
def BT():
    x0,y0,w,h=B['BT']; y,x=np.mgrid[:h,:w]; v=y/h; u=np.abs(x/w-.5)*2 # u 0 ön, 1 arka; v: 0.51 m → taban
    I=zemin(w,h,[(0,BEYAZ),(.45,BUZ),(.75,ACIK),(1,MAVI)]); a=u<.30-.16*np.clip(v/.7,0,1)+.55*ss(.74,.80,v)*(1-ss(.80,1,v))*0; g=cv2.GaussianBlur(a.astype(np.float32),(0,0),1.)[...,None]*(v<.74)[...,None]; I=I*(1-g)+zemin(w,h,[(0,MAVI),(.4,SAFIR),(1,GECE)])*g
    ay=cv2.GaussianBlur((v>.755).astype(np.float32),(0,0),1.)[...,None]; I=I*(1-ay)+zemin(w,h,[(0,SAFIR),(.76,SAFIR),(1,MAVI)])*ay
    N=Nakis(w,h); c=w/2; yy=np.arange(0,h*.74,6); on=(.30-.16*np.clip(yy/h/.7,0,1))*w/2
    for sg in(1,-1): N.cizgi(np.stack([c+sg*on,yy],1),5.); N.cizgi(np.stack([c+sg*(on+10),yy],1),1.4); N.egrelti(c+sg*w*.30,h*.70,-pi/2,h*.55,sg*.12,3.,12,2,.85)
    N.cizgi([(0,h*.745),(w,h*.745)],5.); N.cizgi([(0,h*.765),(w,h*.765)],1.6)
    for i in range(6): N.kar(c,h*(.24+.085*i),[24,20,17,15,14,13][i],i)
    for i in range(12):
        if i%2: N.kar((i+.5)*w/12,h*.85,18,i,1.6)
        N.egrelti((i+.5)*w/12,h*.995,-pi/2,h*(.10 if i%2 else .20),0,2.4,8,1)
    I=islet(I,N.bitir(),(244,250,255),1.,.38); I=dikis(I,[(8,0),(8,h)]); return pul(I*saten(w,h,.05,6,9)+dokuma(w,h,.7,4),260,1.6,8)
def ET(): # dış etek: kemerden (v 0) eteğin ucuna buzlanan safir saten
    x0,y0,w,h=B['ET']; y,x=np.mgrid[:h,:w]; u=(x+.5)/w; q=np.clip((y/h*ETB)/etekBoy(u),0,1.05); K=[(0,GECE),(.20,SAFIR),(.52,MAVI),(.80,ACIK),(1.05,BEYAZ)]; I=np.stack([np.interp(q,[k[0] for k in K],[np.asarray(k[1],float)[c] for k in K]) for c in range(3)],-1); N=Nakis(w,h); P=h/ETB; g=np.random.default_rng(12)
    n=30 # eteğin ucundan yukarı büyüyen buz dalları: bir uzun bir kısa
    for i in range(n):
        uu=(i+.5)/n; b=float(etekBoy(uu)); L=b*(.60 if i%2 else .34)*g.uniform(.92,1.06); N.egrelti(uu*w,(b-.016)*P,-pi/2+g.uniform(-.05,.05),L*P,g.uniform(-.12,.12),4. if i%2 else 3.,13 if i%2 else 9,2,.72,w/n*(.80 if i%2 else .62))
    I=islet(I,N.bitir()*.95,(250,253,255),1.,.34,(116,162,214)); N=Nakis(w,h)
    for i in range(46): uu=(i*.61803)%1; b=float(etekBoy(uu)); N.kar(uu*w,(.07+(b*.50-.07)*((i*.7549)%1))*P,[26,17,13][i%3],i,None,i*.3)
    I=islet(I,N.bitir(),(255,255,255),1.1,.5,(120,160,215)); N=Nakis(w,h); t=np.linspace(0,1,240)
    for d,k in((.011,5.),(.020,2.)): N.cizgi(np.stack([t*w,(etekBoy(t)-d)*P],1),k)
    I=islet(I,N.bitir(),(240,247,255),1.,.45); return pul(I*saten(w,h,.10,16,11)+dokuma(w,h,.7,11),int(w*h/2600),1.8,31,lambda a,b:.25+.75*b)
def UK(): # kemerin altındaki kısa üst kat: beyaz dantel
    x0,y0,w,h=B['UK']; I=zemin(w,h,[(0,BUZ),(.5,BEYAZ),(1,BUZ)]); N=Nakis(w,h); n=28
    for i in range(n): xx=(i+.5)*w/n; N.kar(xx,h*.60,30 if i%2 else 21,i,1.8); N.egrelti(xx,h*.42,-pi/2,h*.30,0,2.2,6,1)
    for d,k in((.10,4.),(.17,1.8)): N.cizgi([((i/200)*w,h*(1-d)-abs(sin(i/200*pi*n))*0) for i in range(201)],k)
    I=islet(I,N.bitir(),(255,255,255),.9,.40,(116,162,216)); return pul(I*saten(w,h,.05,14,5)+dokuma(w,h,.7,5),260,1.7,41)
def E2():
    x0,y0,w,h=B['E2']; I=zemin(w,h,[(0,ACIK),(.35,BUZ),(1,BEYAZ)]); y,x=np.mgrid[:h,:w]; N=Nakis(w,h)
    for i in range(26): xx=(i+.5)*w/26; N.kar(xx,h*.80+(i%2)*34,34 if i%2==0 else 24,i); N.egrelti(xx,h*.99,-pi/2,h*(.44 if i%2 else .30),0,2.4,9,1)
    I=islet(I,N.bitir()*.8,(178,214,244),.8,.18,(128,172,222)); N=Nakis(w,h); N.cizgi([(0,h-14),(w,h-14)],6.); N.cizgi([(0,h-28),(w,h-28)],1.6)
    I=islet(I,N.bitir(),(226,238,252),1.,.4); return pul(I+dokuma(w,h,.7,6),500,1.7,31,lambda a,b:b)
def YK():
    x0,y0,w,h=B['YK']; I=zemin(w,h,[(0,BEYAZ),(1,BUZ)]); N=Nakis(w,h)
    for i in range(14): N.kar((i+.5)*w/14,h*.5,36 if i%2 else 28,i)
    for yy in(14,h-14): N.cizgi([(0,yy),(w,yy)],5.)
    return islet(I,N.bitir(),(196,222,246),1.,.3,(120,160,212))+dokuma(w,h,.8,8)
def KM():
    x0,y0,w,h=B['KM']; I=zemin(w,h,[(0,SAFIR),(.5,GECE),(1,SAFIR)]); N=Nakis(w,h)
    for i in range(24): N.kar((i+.5)*w/24,h*.5,20,i,1.7)
    for yy in(12,h-12): N.cizgi([(0,yy),(w,yy)],6.)
    for i in range(24): N.nokta(i*w/24,h*.5,5)
    return islet(I,N.bitir(),(238,246,255),1.1,.5)
def ciz(yol):
    from PIL import Image; H=np.full((BOY,EN,3),220,np.uint8)
    for ad,f in dict(T=T,K=K,L=L,BT=BT,E2=E2,ET=ET,UK=UK,YK=YK,KM=KM).items(): x,y,w,h=B[ad]; I=np.clip(f(),0,255); assert I.shape==(h,w,3),(ad,I.shape); H[y:y+h,x:x+w]=I.astype(np.uint8)
    Image.fromarray(H).save(yol); return H
if __name__=='__main__':
    import sys; from PIL import Image; H=ciz(sys.argv[1]); Image.fromarray(H).resize((EN//2,BOY//2),Image.LANCZOS).save(sys.argv[2],quality=90)
