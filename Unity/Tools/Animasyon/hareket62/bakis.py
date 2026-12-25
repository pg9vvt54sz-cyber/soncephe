# aday kayıtların şeridi: python bakis.py çıktı.jpg ad[:t0-t1] ...   (gövde yönüne göre yandan görünüş, 16 poz; altta ileri/yan hız m/sn ve zaman)
import sys,numpy as np
from concurrent.futures import ProcessPoolExecutor as E
from PIL import Image,ImageDraw
from bvh import *
W,H,n=112,150,16
Z=[(['Hips','LeftUpLeg','LeftLeg','LeftFoot','LeftToeBase'],(20,90,220)),(['Hips','RightUpLeg','RightLeg','RightFoot','RightToeBase'],(210,60,30)),(['Hips','Spine','Spine1','Neck1','Head'],(40,40,40)),(['Spine1','LeftArm','LeftForeArm','LeftHand'],(60,160,240)),(['Spine1','RightArm','RightForeArm','RightHand'],(240,140,60))]
def yap(a):
    ad,_,k=a.partition(':'); J,dt,D=oku(f'bvh/{ad}.bvh'); D=D[1:]; st=max(1,int(round(1/30/dt))); D=D[::st]; dt*=st
    if k: t0,t1=map(float,k.split('-')); D=D[int(t0/dt):int(t1/dt)]
    else: t0=0
    P,R=fk(J,D); N=len(D); bs=np.linalg.norm(P['LeftUpLeg'][0]-P['LeftLeg'][0])+np.linalg.norm(P['LeftLeg'][0]-P['LeftFoot'][0]); yan=P['LeftUpLeg']-P['RightUpLeg']; yaw=np.arctan2(-yan[:,2],yan[:,0]); yaw=np.unwrap(yaw)
    zem=min(P[x][:,1].min() for x in P); im=Image.new('RGB',(W*n,H),'white'); g=ImageDraw.Draw(im); w=max(1,int(.5/dt))
    for q in range(n):
        i=min(N-1,int((q+.5)*N/n)); c,s=np.cos(-yaw[i]),np.sin(-yaw[i]); a_,b_=max(0,i-w//2),min(N-1,i+w//2); v=(P['Hips'][b_]-P['Hips'][a_])/max(1,b_-a_)/dt; f=lambda p:(p[0]*c+p[2]*s,p[1],-p[0]*s+p[2]*c); vv=f(v)
        for B,r in Z: g.line([(q*W+W/2+f(P[b][i]-P['Hips'][i])[2]*55/bs*.9,H-26-(P[b][i][1]-zem)*55/bs*.9) for b in B],fill=r,width=3)
        g.text((q*W+3,H-23),f"{t0+i*dt:.1f}s kal{(P['Hips'][i][1]-zem)/bs:.2f}",fill=(0,0,0)); g.text((q*W+3,H-12),f"i{vv[2]:.1f} y{vv[0]:.1f}",fill=(0,110,0))
    g.text((3,2),f'{ad} {N*dt:.1f}sn',fill=(160,0,160)); return im
if __name__=='__main__':
    with E(4) as e: L=list(e.map(yap,sys.argv[2:]))
    o=Image.new('RGB',(W*n,H*len(L)),'white')
    for i,x in enumerate(L): o.paste(x,(0,i*H))
    o.save(sys.argv[1],quality=85)
