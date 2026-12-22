# lobi arka planı: silinen arayüzün bulanık izlerini resmin temiz yerlerinden doldurur (aynalama + yumuşak geçiş)
from PIL import Image
import numpy as np
from scipy.ndimage import gaussian_filter
im=np.asarray(Image.open('lobi_arka_once.jpg').convert('RGB')).astype(np.float64); H,W,_=im.shape; Y,X=np.mgrid[0:H,0:W]
def al(kay): sx,sy=kay(X,Y); return im[np.clip(sy,0,H-1).astype(int),np.clip(sx,0,W-1).astype(int)]
def rampa(v,a,b): t=np.clip((v-a)/(b-a),0,1); return t*t*(3-2*t)
def koy(x0,x1,y0,y1,kay,sol=0,sag=0,ust=0,alt=0,ton=False):
    """dikdörtgeni kaynakla doldur; sol/sag/ust/alt: o kenarda içe doğru geçiş genişliği (px)"""
    global im
    m=((X>=x0)&(X<x1)&(Y>=y0)&(Y<y1)).astype(float)
    if sol: m*=rampa(X,x0,x0+sol)
    if sag: m*=1-rampa(X,x1-sag,x1)
    if ust: m*=rampa(Y,y0,y0+ust)
    if alt: m*=1-rampa(Y,y1-alt,y1)
    im=im*(1-m[...,None])+al(kay)*m[...,None]
# 1) orta: iki yandaki temiz sokağın aynası, ortada geçiş
sagA=al(lambda x,y:(2*1030-x,y)); solA=al(lambda x,y:(2*745-x,y))
ik=(X>=745)&(X<1030); g=rampa(X,868,912)[...,None]; im=np.where(ik[...,None],solA*(1-g)+sagA*g,im)
koy(745,945,4,190,lambda x,y:(x+190,y),sol=16,sag=30,ust=24,alt=26)      # ikinci sokak lambasının başı -> gökyüzü
koy(812,940,452,560,lambda x,y:(x+118,y),sol=16,sag=16,ust=14,alt=14)  # yarım araba -> sokak
# 2) sağ üst profil -> gökyüzü
koy(1335,W,0,140,lambda x,y:(2*1335-x,y),alt=12)
koy(1345,1535,40,192,lambda x,y:(2*1335-x,y),sol=20,sag=40,ust=30,alt=62)
# 3) sol bina: üst katlar, aynası, en solda uzaktaki bina
koy(325,548,0,135,lambda x,y:(x,y+130),sag=16,alt=8)
koy(0,345,0,366,lambda x,y:(2*345-x,y))
koy(60,338,352,446,lambda x,y:(x,y-92),ust=10,alt=12,sag=4)
koy(0,96,0,452,lambda x,y:(1845-x,np.where(y>400,y-60,y)),sag=14,alt=16)
# 4) zemin: sol alt ve sağ alt
koy(0,512,545,828,lambda x,y:(2*512-x,y),ust=10,alt=10)
koy(1272,W,486,834,lambda x,y:(2*1272-x,y),ust=12,alt=10)
Image.fromarray(im.clip(0,255).astype(np.uint8)).save('arka_yeni.png')
