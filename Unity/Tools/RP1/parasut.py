# RP30 Kristal Kelebek Paraşütü: referans görseldeki kubbenin üst yüzü dikiş dikiş açılıp (açıklık × kiriş) düz desene çevrilir; oyundaki hücreli kanada serilir (parasut.js).
import sys; from rpm import *; from scipy import ndimage as nd; from PIL import Image
# dikişler: (arka kenar, ön kenar, yana kabarma) — ortadan sola
D=[((634,168),(775,598),-9),((530,190),(695,606),-6),((450,206),(608,627),-5),((367,228),(520,650),-4),((285,251),(425,668),-3),((205,286),(332,695),-3),((112,343),(248,722),-4),((52,392),(178,757),-9),((20,462),(136,798),-26)]
W,H=1536,512
a=np.asarray(Image.open(sys.argv[2]+'/parasut.png').convert('RGB')).astype(float); m=nd.binary_erosion(nd.binary_fill_holes(nd.binary_closing((a.max(2)>112)&~((a[...,2]>a[...,0]*1.10)&(a[...,1]<70)),iterations=2)),iterations=2); ix=nd.distance_transform_edt(~m,return_distances=False,return_indices=True); a=a[ix[0],ix[1]]
u=np.abs(np.linspace(-1,1,W))*8; v=(np.arange(H)+.5)/H; U,VV=np.meshgrid(u,v); i=np.minimum(U.astype(int),7); f=U-i; A=np.array([[*p,*q,b] for p,q,b in D],float); t=.012+.972*VV**.92      # v: 0 arka kenar, 1 ön kenar
def nok(k): e=A[k]; return e[...,0]+(e[...,2]-e[...,0])*t+e[...,4]*4*t*(1-t),e[...,1]+(e[...,3]-e[...,1])*t
x0,y0=nok(i); x1,y1=nok(i+1); yay=-7*4*f*(1-f)*(1-t)**2          # arka kenarda hücre kabarıklığı
X,Y=x0+(x1-x0)*f,y0+(y1-y0)*f+yay; O=np.stack([nd.map_coordinates(a[...,c],[Y,X],order=1) for c in range(3)],2)
g=nd.gaussian_filter(O.mean(2),60); O=np.clip(O*(np.median(g)/np.maximum(g,40))[...,None]**.35,0,255)      # görseldeki yana kararma dengelenir
O=Image.fromarray(O.astype(np.uint8)); O.save(sys.argv[1]+'/parasut_kelebek.webp',quality=88,method=6); print(O.size,os.path.getsize(sys.argv[1]+'/parasut_kelebek.webp')//1024,'KB'); O.save('/tmp/claude-0/s/063057783081/scratchpad/rp/g/paradoku.jpg') if len(sys.argv)>3 else 0
