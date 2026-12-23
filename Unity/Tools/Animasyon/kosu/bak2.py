import sys; sys.argv=['x']; exec(open('/tmp/claude-0/s/063057783081/scratchpad/v27/kosu/aktar.py').read().split("if __name__")[0])
for src in ['102_10','104_48','09_03','16_45','127_08']:
    N=60; Q,T,dt,bs=kaynak(f"{S}v27/kosu/cmu/{src}.bvh"); q,h,L,zem,v=dongu(Q,T,{'a0':2},N); k=BACAK/bs; h[:,1]-=zem; h*=k; q,h=simetri(q,h,.5); P=fk_h(q,h); y='Left_'
    print(src,'hip y',(h[:,1]*OLC).mean().round(3),'min',(h[:,1]*OLC).min().round(3),'ayakta',(dp('Hips')[1]*OLC).round(3))
    r=np.linalg.norm(P[y+'Foot']-P[y+'UpperLeg'],axis=1)/BACAK
    f=qrot(q[y+'Foot'],np.array([[0,0,1.]]*N)); 
    for i in range(0,N,3): print(i, 'toe z %.2f y %.3f | ank z %.2f y %.3f | uzan %.3f | hip %.3f ayak egim %.0f'%((P[y+'Toes'][i,2]-h[i,2])*OLC,P[y+'Toes'][i,1]*OLC,(P[y+'Foot'][i,2]-h[i,2])*OLC,P[y+'Foot'][i,1]*OLC,r[i],h[i,1]*OLC,np.degrees(np.arcsin(f[i,1]))))
