import sys,glob,os,numpy as np; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); from bvh import *
for q in sys.argv[2:]:
    J,dt,D=oku(f'{sys.argv[1]}/{q}.bvh'); D=D[1:]; P,R=fk(J,D); h=P['Hips']; mv=h[-1]-h[0]; mv[1]=0; yon=mv/np.linalg.norm(mv); dz=((P['LeftFoot']-P['RightFoot'])*yon).sum(1); z=np.where(np.sign(dz[:-1])!=np.sign(dz[1:]))[0]
    print(q,len(D),'gecis',z,'adim sn',np.round(np.diff(z)*dt,3),'adim/sn',np.round(1/(np.diff(z)*dt),2), 'dz tepe',round(dz.max(),2),round(dz.min(),2))
