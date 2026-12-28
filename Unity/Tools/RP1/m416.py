# RP50 M416 Kelebek Kraliçesi: siluet ve bütün parçalar referans görselden; silah uzayı oyundaki M416 ile aynı (z namlu, y yukarı): namlu, şarjör, tetik, kabza ve dipçik yerleri değişmez.
# m416_kelebek.bin gövde + kanatlar, m416_sarjor.bin şarjör (ayrı parça: şarjör değiştirme hareketi).
import sys; from rpm import *; from scipy import ndimage as nd; from PIL import Image
KUTU=(15,30,1660,780); OL=.00058
XK=[0,25,735,852,935,1060,1570,1672]; ZK=[.4635,.449,.0285,-.040,-.0835,-.158,-.447,-.505]
def yer(P): return np.c_[-P[:,2]*OL,.066-(P[:,1]-403)*OL,np.interp(P[:,0],XK,ZK)]     # görselin izlediği yan silahın sağıdır (−X)
def hazir(ref):
    a=np.asarray(Image.open(ref+'/m416.png').convert('RGB')).astype(float); r,g,b=a[...,0],a[...,1],a[...,2]; mx=a.max(2); m=((g>95)&(mx>150))|(r>205)|((r-b>25)&(r>120)); m=nd.binary_closing(m,iterations=2); l,n=nd.label(m); m=l==1+np.argmax(nd.sum(m,l,range(1,n+1)))
    dl,n=nd.label(~m); s=nd.sum(~m,dl,range(1,n+1)); m|=np.r_[False,s<260][dl]; return a,m
def ic(L,sh): from PIL import ImageDraw; i=Image.new('L',(sh[1],sh[0])); ImageDraw.Draw(i).polygon([tuple(p) for p in L],fill=1); return np.asarray(i)>0
def kur(ref):
    a,m=hazir(ref); sh=m.shape; Y,X=np.mgrid[:sh[0],:sh[1]].astype(float); r,g,b=a[...,0],a[...,1],a[...,2]; bl=lambda q,s=1.6:nd.gaussian_filter(q.astype(float),s)
    altin=bl(((r-b)>38)&(r>110)&m); pembe=bl(((r-g)>62)&((b-g)>25)&m); inci=np.clip(1-altin-pembe,0,1); lw,d=yerelyari(m)
    SAR=ic([(727,521),(868,539),(845,600),(840,680),(790,776),(655,725)],sh)&m; UST=ic([(1112,372),(1140,340),(1140,250),(1270,20),(1672,20),(1672,378),(1505,378),(1440,382),(1300,366),(1210,368),(1150,400)],sh)&m; ALT=ic([(1245,372),(1330,372),(1440,384),(1505,470),(1530,560),(1530,700),(1400,772),(1340,600),(1250,480)],sh)&m
    # yarı kalınlık (piksel): bölgeye göre; ince kıvrımlarda parçanın kendi yarı genişliği
    H=np.full(sh,36.); H=np.where(X<330,60.,H); H=np.where((X>330)&(X<720)&(Y>345),38.,H); H=np.where((X>395)&(X<1110)&(Y<352),17.,H); H=np.where((Y>480)&(X>855)&(X<985),9.,H); H=np.where((Y>505)&(X>960)&(X<1160),27.,H); H=np.where((X>1105)&(X<1580),25.,H); H=np.where(SAR,20.,H); H=np.where(UST,8.,H); H=np.where(ALT,17.,H); H=np.where((X>1300)&(Y>520),11.,H); H=np.where((Y>445)&(X<575),6.,H); H=np.where((X>255)&(X<350)&((Y<368)|(Y>428)),7.,H); H=np.where((Y>480)&(X>1230)&(X<1395),6.5,H)
    H=nd.gaussian_filter(H,5); r0=np.clip(lw,1,None); dolgu=np.where(X<330,lw,np.minimum(H,lw*1.15)); kn=np.minimum(np.where(X<330,lw,np.minimum(lw,np.where(UST,7,15))),r0); u=np.clip(d/np.maximum(kn,1.),0,1); prof=np.sqrt(np.clip(1-(1-u)**2,0,1)); T=dolgu*prof
    # kabartma: altın kıvrımlar öne çıkar, taş yuvaları içeri girer; taşların kırık yüzeyleri görseldeki ışıktan
    isik=bl(a.mean(2),1.2); fas=np.clip((isik-bl(a.mean(2),14))/60,-1,1); T=T+u*np.clip(r0/10,.2,1)*(altin*4.2-pembe*np.where(UST|ALT,1.,3.4)+pembe*fas*2.6+inci*fas*.8)
    T=np.maximum(T,.6)*m; merkez=np.where(UST,np.maximum(0,372-Y)*.46+3,0.); merkez=nd.gaussian_filter(merkez,6)
    return dict(a=a,m=m,SAR=SAR,UST=UST,T=T,merkez=merkez,altin=altin,pembe=pembe,inci=inci,sh=sh)
def yap(k,sar,adim):
    m=(k['SAR'] if sar else k['m']&~k['SAR']).copy()
    if sar: m|=ic([(735,470),(850,490),(866,538),(727,520)],k['sh'])   # yuvanın içinde kalan üst ucu
    Tm=k['T'] if not sar else np.where(k['SAR'],k['T'],np.where(m,15,0)); P,T,yz=kabart(m,Tm if not sar else np.minimum(nd.gaussian_filter(Tm,1.)*1.0,24)*m,adim,k['merkez']); al=lambda q:nd.map_coordinates(q,[P[:,1],P[:,0]],order=1,mode='nearest'); A,E,I=al(k['altin']),al(k['pembe']),al(k['inci']); t=np.maximum(A+E+I,1e-6); A,E,I=A/t,E/t,I/t
    M=np.outer(A,(1,.24,0,0))+np.outer(E,(0,.09,.10,.9))+np.outer(I,(.10,.20,.04,0)); C=np.outer(A,GUL['c'])+np.outer(E,P_AC)+np.outer(I,INCI['c']); ust=al(k['UST'].astype(float)); w=np.c_[ust,np.zeros((len(P),3))]
    r=Res('m416',KUTU); r.ekle(P,T,C,M,aci=62,sal=w); return r
if __name__=='__main__':
    k=kur(sys.argv[2]); mm=k['m']; doku(sys.argv[2]+'/m416.png',KUTU,1024,sys.argv[1]+'/m416_kelebek.webp',fon=lambda a:nd.binary_dilation(mm[KUTU[1]:KUTU[3],KUTU[0]:KUTU[2]]),kalite=90)
    for ad,s,L in(('m416_kelebek',False,((.075,.0012),(.032,.006),(.012,.03),(.004,.08))),('m416_sarjor',True,((.12,.0015),(.05,.008),(.02,.04),(.008,.1)))):
        r=yap(k,s,2.6); Q=r.bitir(yer); yaz(Q,sys.argv[1]+f'/{ad}.bin',L=L,uv=True,bilgi=dict(doku='m416_kelebek'),ilk=False)
