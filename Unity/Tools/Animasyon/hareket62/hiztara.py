import sys; from bvh import *
for a in sys.argv[1:]:
    try: J,dt,D=oku(f'bvh/{a}.bvh')
    except Exception as e: print(a,'yok'); continue
    D=D[1:]; P,R=fk(J,D[::4]); dt*=4; bs=np.linalg.norm(P['LeftUpLeg'][0]-P['LeftLeg'][0])+np.linalg.norm(P['LeftLeg'][0]-P['LeftFoot'][0]); h=P['Hips']; v=np.hypot(*np.gradient(h[:,[0,2]],axis=0).T)/dt; dz=np.linalg.norm(P['LeftFoot']-P['RightFoot'],axis=1); m=v>v.max()*.85; print(a,'sn',round(len(h)*dt,1),'hız med',round(np.median(v)*.96/bs,2),'maks',round(np.percentile(v,95)*.96/bs,2),'maks süresi',round(m.sum()*dt,2),'adım boyu',round(dz[m].max()/bs,2))
