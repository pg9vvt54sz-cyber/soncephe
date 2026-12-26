import json,base64,struct,io,numpy as np,cv2
S='/tmp/claude-0/s/063057783081/scratchpad/v65/'; AD=['Can','Elif','Ali','Askim','Ahu','Aysun','Kumru']; RENK={'Can':1,'Elif':1,'Ali':1,'Askim':1,'Ahu':0,'Aysun':0,'Kumru':0}
def oku(n,yol=None):
    b=base64.b64decode(json.load(open((yol or S+'yedek/mj/')+n+'.json'))['glb']); l=struct.unpack('<I',b[12:16])[0]; return json.loads(b[20:20+l]),b[28+l:]
def acc(j,B,i):
    a=j['accessors'][i]; v=j['bufferViews'][a['bufferView']]; t={5120:'i1',5121:'u1',5122:'<i2',5123:'<u2',5125:'<u4',5126:'<f4'}[a['componentType']]; c={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4}[a['type']]
    o=v.get('byteOffset',0)+a.get('byteOffset',0); s=v.get('byteStride') or np.dtype(t).itemsize*c; n=a['count']
    r=np.lib.stride_tricks.as_strided(np.frombuffer(B,t,offset=o,count=(s*(n-1))//np.dtype(t).itemsize+c),(n,c),(s,np.dtype(t).itemsize)).copy()
    if a.get('normalized'): r=r/np.iinfo(t).max
    return r
def resim(j,B,i):
    v=j['bufferViews'][j['images'][i]['bufferView']]; return cv2.imdecode(np.frombuffer(B,'u1',v['byteLength'],v.get('byteOffset',0)),1)
def ag(j,B):
    P,U,I,K,N=[],[],[],[],[]; o=0
    kem=[j['nodes'][k].get('name','') for k in j['skins'][0]['joints']]
    for m in j['meshes']:
        for p in m['primitives']:
            if m['name']=='Etek_Mesh': continue
            a=p['attributes']; x=acc(j,B,a['POSITION']); ki=acc(j,B,a['JOINTS_0']).astype(int); w=acc(j,B,a['WEIGHTS_0']).astype(float); w/=np.maximum(w.sum(1,keepdims=True),1e-6)
            P.append(x); U.append(acc(j,B,a['TEXCOORD_0'])); N.append(acc(j,B,a['NORMAL'])); I.append(acc(j,B,p['indices']).reshape(-1,3).astype(int)+o); o+=len(x)
            W=np.zeros((len(x),len(kem))); [np.add.at(W,(np.arange(len(x)),ki[:,q]),w[:,q]) for q in range(4)]; K.append(W)
    return np.vstack(P),np.vstack(U),np.vstack(N),np.vstack(I),np.vstack(K),kem
def ciz(P,U,I,T,yon=0,boy=700,kes=None,N=None):
    e1=P[I[:,1]]-P[I[:,0]]; nn=np.cross(e1,P[I[:,2]]-P[I[:,0]]); nn/=np.linalg.norm(nn,axis=1,keepdims=True)+1e-12; _a=[0,np.pi,np.pi/2][yon]; isk=.62+.42*np.clip(nn@np.array([np.sin(_a)*.8+.35*np.cos(_a),.45,np.cos(_a)*.8-.35*np.sin(_a)]),0,1)
    """basit yazılım çizimi: yon 0 ön, 1 arka, 2 yan"""
    a=[0,np.pi,np.pi/2][yon]; X=P[:,0]*np.cos(a)-P[:,2]*np.sin(a); Z=P[:,0]*np.sin(a)+P[:,2]*np.cos(a); Y=P[:,1]
    y0,y1=(Y.min(),Y.max()) if kes is None else kes; s=boy/(y1-y0)*.97; en=int(boy*(.62 if kes is None else 1)); cx=0
    if kes is not None: m=(Y>y0); cx=np.median(X[m])
    sx=(X-cx)*s+en/2; sy=boy-(Y-y0)*s-boy*.015; im=np.full((boy,en,3),90,np.uint8); zb=np.full((boy,en),-1e9); H,Wd=T.shape[:2]
    for ti,t in enumerate(I):
        x=sx[t]; y=sy[t]; d=(x[1]-x[0])*(y[2]-y[0])-(x[2]-x[0])*(y[1]-y[0])
        if abs(d)<1e-9: continue
        xa,xb,ya,yb=max(int(x.min()),0),min(int(x.max())+1,en-1),max(int(y.min()),0),min(int(y.max())+1,boy-1)
        if xa>xb or ya>yb: continue
        gx,gy=np.meshgrid(np.arange(xa,xb+1),np.arange(ya,yb+1)); b=((gx-x[0])*(y[2]-y[0])-(x[2]-x[0])*(gy-y[0]))/d; c=((x[1]-x[0])*(gy-y[0])-(gx-x[0])*(y[1]-y[0]))/d; q=1-b-c
        m=(b>=-.001)&(c>=-.001)&(q>=-.001)
        if not m.any(): continue
        z=q*Z[t[0]]+b*Z[t[1]]+c*Z[t[2]]; m&=z>zb[ya:yb+1,xa:xb+1]
        if not m.any(): continue
        u=q*U[t[0],0]+b*U[t[1],0]+c*U[t[2],0]; v=q*U[t[0],1]+b*U[t[1],1]+c*U[t[2],1]
        col=T[np.clip((v*H).astype(int),0,H-1),np.clip((u*Wd).astype(int),0,Wd-1)]
        zb[ya:yb+1,xa:xb+1][m]=z[m]; im[ya:yb+1,xa:xb+1][m]=np.clip(col[m]*isk[ti]*1.15,0,255)
    return im
