import sys; sys.argv=['x']; exec(open('aktar.py').read().split("if __name__")[0])
import glob,os
for f in sorted(glob.glob('bvh/*.bvh')):
    J,dt,D=oku(f); D=D[1:]; st=max(1,int(round(1/30/dt))); D=D[::st]; dt*=st; P,R=fk(J,D); bs=(np.linalg.norm(P['LeftUpLeg'][0]-P['LeftLeg'][0])+np.linalg.norm(P['LeftLeg'][0]-P['LeftFoot'][0])); h=P['Hips']; n=len(h); o=[]
    zem=min(P['LeftToeBase'][:,1].min(),P['RightToeBase'][:,1].min())
    w=int(1.0/dt)
    for a in range(0,n-w,w):
        v=(h[a+w]-h[a])/w/dt; g=P['Neck1'][a:a+w]-h[a:a+w]; o.append(f"{np.hypot(v[0],v[2]):.1f}/{(h[a:a+w,1].mean()-zem)/bs:.2f}/{np.degrees(np.arctan2(np.hypot(g[:,0],g[:,2]),g[:,1])).mean():.0f}@{np.degrees(np.arctan2(v[0],v[2])):.0f}")
    print(os.path.basename(f),'n',n,'dt',round(dt,4),'sn',round(n*dt,1),' '.join(o[:22]))
