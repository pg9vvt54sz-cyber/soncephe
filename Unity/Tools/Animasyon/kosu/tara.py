import sys,glob,os,numpy as np; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); from bvh import *
def aci(a,b): return np.degrees(np.arccos(np.clip((a*b).sum(-1)/np.linalg.norm(a,axis=-1)/np.linalg.norm(b,axis=-1),-1,1)))
for f in sorted(glob.glob(sys.argv[1]+'/*.bvh')):
    J,dt,D=oku(f); D=D[1:]; P,R=fk(J,D); hz=round(1/dt); n=len(D); h=P['Hips']; w=int(hz*.1)
    v=np.linalg.norm((h[2*w:]-h[:-2*w])[:,[0,2]],axis=1)/(2*w*dt)
    if len(v)<10: continue
    bacak=np.linalg.norm(P['LeftUpLeg']-P['LeftLeg'],axis=1).mean()+np.linalg.norm(P['LeftLeg']-P['LeftFoot'],axis=1).mean()
    mv=h[-1]-h[0]; mv[1]=0; yon=mv/np.linalg.norm(mv)
    # ayak: basış = en alçak yerel
    dz=((P['LeftFoot']-P['RightFoot'])*yon).sum(1); z=np.where((dz[:-1]<=0)&(dz[1:]>0))[0]; z=z[(z>w)&(z<n-w)]
    per=np.diff(z)*dt
    g=P['Neck1']-P['Hips']; lean=np.degrees(np.arctan2((g*yon).sum(1),g[:,1]))
    diz=np.maximum(aci(P['LeftUpLeg']-P['LeftLeg'],P['LeftFoot']-P['LeftLeg']).min(),0); 
    kalca=np.degrees(np.arctan2(((P['LeftLeg']-P['LeftUpLeg'])*yon).sum(1),-(P['LeftLeg']-P['LeftUpLeg'])[:,1]))
    dirs=aci(P['LeftArm']-P['LeftForeArm'],P['LeftHand']-P['LeftForeArm']); kol=((P['LeftHand']-P['Hips'])*yon).sum(1)
    print(os.path.basename(f)[:-4],f'{n*dt:.2f}s hz{hz} bacak {bacak:.2f} v ort {v.mean():.1f} max {v.max():.1f} | tur',np.round(per,3),f'adim/sn {2/per.mean() if len(per) else 0:.2f} | egim {np.median(lean):.0f} diz min {diz:.0f} kalca {kalca.min():.0f}..{kalca.max():.0f} dirsek {np.median(dirs):.0f} kolsal {np.ptp(kol):.2f}')
