import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v27/kosu'); from bvh import *
for q in sys.argv[1:]:
    J,dt,D=oku(f'cmu/{q}.bvh'); D=D[1:]; P,R=fk(J,D); h=P['Hips']; f=R['Hips'][:,:,2]; w=12
    v=(h[2*w:]-h[:-2*w])/(2*w*dt); f=f[w:-w]; f=f/np.linalg.norm(f[:,[0,2]],axis=1)[:,None]; ile=v[:,0]*f[:,0]+v[:,2]*f[:,2]; yan=v[:,0]*f[:,2]-v[:,2]*f[:,0]
    b=np.linalg.norm(P['LeftUpLeg'][0]-P['LeftLeg'][0])+np.linalg.norm(P['LeftLeg'][0]-P['LeftFoot'][0])
    print(q,len(D),'bacak',round(b,2),'ileri min/max %.1f %.1f yan %.1f %.1f'%(ile.min(),ile.max(),yan.min(),yan.max()),'| her 1/4 sn ileri',np.round(ile[::30],1))
