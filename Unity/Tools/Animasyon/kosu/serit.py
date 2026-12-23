import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v27/kosu'); from bvh import *; from PIL import Image,ImageDraw
B=[('Hips','LeftUpLeg','LeftLeg','LeftFoot','LeftToeBase','LeftToeBase_uc'),('Hips','RightUpLeg','RightLeg','RightFoot','RightToeBase','RightToeBase_uc'),('Hips','LowerBack','Spine','Spine1','Neck1','Head','Head_uc'),('Spine1','LeftArm','LeftForeArm','LeftHand'),('Spine1','RightArm','RightForeArm','RightHand')]; C=[(20,90,220),(210,60,30),(40,40,40),(60,150,240),(240,130,90)]
L=sys.argv[3:]; N=12; w,h=125,200; im=Image.new('RGB',(w*N,h*len(L)*1),'white'); g=ImageDraw.Draw(im)
for s,q in enumerate(L):
    J,dt,D=oku(f'{sys.argv[1]}/{q}.bvh'); D=D[1:]; P,R=fk(J,D); H=P['Hips']; mv=H[-1]-H[0]; mv[1]=0; yon=mv/np.linalg.norm(mv); dz=((P['LeftFoot']-P['RightFoot'])*yon).sum(1); z=np.where(np.sign(dz[:-1])!=np.sign(dz[1:]))[0]; a=z[0] if len(z)>2 else z[0]; b=z[2] if len(z)>2 else min(len(D)-1,a+2*(z[1]-z[0])) if len(z)>1 else len(D)-1
    yer=min(P['LeftToeBase'][:,1].min(),P['RightToeBase'][:,1].min())
    for k in range(N):
        i=int(a+(b-a)*k/N); c=P['Hips'][i]
        for l,col in zip(B,C): g.line([(k*w+w*.5+((P[n][i]-c)*yon).sum()*95,(s+1)*h-8-(P[n][i][1]-yer)*95) for n in l],fill=col,width=3)
    g.text((4,s*h+2),q,fill=(0,0,0)); g.line([(0,(s+1)*h-8),(w*N,(s+1)*h-8)],fill=(150,150,150))
im.save(sys.argv[2])
