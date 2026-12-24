import json,numpy as np,sys
from PIL import Image,ImageDraw
R='/tmp/claude-0/s/063057783081/scratchpad/web/site/harita/'
def oku(a):
    J=json.load(open(R+a+'.json')); N=J['N']; b=np.fromfile(R+a+'.bin',np.uint8); NN=N*N
    d=(b[:NN].astype(np.int32)|(b[NN:2*NN].astype(np.int32)<<8)).reshape(N,N); H=np.cumsum(d,1)&65535; H=np.where(H>32767,H-65536,H)/64.0
    return J,H
def kare(J,H,cx,cz,r,px=440):
    W=J['W'];N=J['N'];B=W/(N-1);Y=W/2; i0=int((cx-r+Y)/B);j0=int((cz-r+Y)/B);n=int(2*r/B); P=H[j0:j0+n,i0:i0+n]; gy,gx=np.gradient(P,B); s=np.clip(.55-(gx+gy)*.9,0,1); t=(P-P.min())/(P.max()-P.min()+.01)
    im=np.stack([s*(90+t*160),s*(150+t*80),s*(80+t*120)],-1).clip(0,255).astype(np.uint8); im=Image.fromarray(im).resize((px,px),Image.BICUBIC); d=ImageDraw.Draw(im); k=px/(2*r); X=lambda x:(x-cx+r)*k; Z=lambda z:(z-cz+r)*k
    for y in J['YOL']:
        L=[(X(p[0]),Z(p[1])) for p in y['L']]; d.line(L,fill=(30,30,30),width=max(2,int(9*k)))
    for e in J['EV']: d.rectangle([X(e[0]-5),Z(e[2]-5),X(e[0]+5),Z(e[2]+5)],fill=(200,60,40))
    for e in J['ENKAZ']: d.ellipse([X(e['x'])-3,Z(e['z'])-3,X(e['x'])+3,Z(e['z'])+3],fill=(255,0,255))
    for e in J['OZEL']: d.rectangle([X(e['x']-e['w']/2),Z(e['z']-e['d']/2),X(e['x']+e['w']/2),Z(e['z']+e['d']/2)],fill=(60,60,220))
    for c in J['CIT']: d.line([X(c[0]),Z(c[2]),X(c[1]),Z(c[3])],fill=(240,240,0))
    for a in J['ARAC']: d.rectangle([X(a[1])-3,Z(a[2])-3,X(a[1])+3,Z(a[2])+3],fill=(0,255,255))
    for t in J.get('TUN',[]):
        q=(t['a'],t['c']-t['g'],t['b'],t['c']+t['g']) if t['e']=='x' else (t['c']-t['g'],t['a'],t['c']+t['g'],t['b']); d.rectangle([X(q[0]),Z(q[1]),X(q[2]),Z(q[3])],outline=(255,255,255))
    d.text((4,4),f"{cx},{cz} {P.min():.0f}-{P.max():.0f} m",fill=(255,255,255)); return im
if __name__=='__main__':
    L={'sehir':[(50,-1193),(-700,-2),(2847,-19),(1471,-287),(1452,148),(-356,2639)],'vadi':[(-235,57),(-645,499),(-263,-562),(491,55)]}
    out=Image.new('RGB',(440*5+20,440*2))
    k=0
    for a in L:
        J,H=oku(a)
        for (x,z) in L[a]: out.paste(kare(J,H,x,z,220 if a=='sehir' else 150),((k%5)*444,(k//5)*444)); k+=1
    out.save('/tmp/claude-0/s/063057783081/scratchpad/v52/g/L_yer.png')
