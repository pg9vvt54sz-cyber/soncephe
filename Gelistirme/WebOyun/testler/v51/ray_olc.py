# yeni silahların üst yüzey profili: z dilimlerinde en üst y ve o yükseklikteki yarı en (cm). Kullanım: ray_olc.py <ad...>
import sys,json,base64,struct,numpy as np
W='/tmp/claude-0/s/063057783081/scratchpad/web/site/mj/'
def yukle(ad):
    b=base64.b64decode(json.load(open(W+ad+'.json'))['glb']); n=struct.unpack('<I',b[12:16])[0]; j=json.loads(b[20:20+n]); B=b[20+n+8:]
    def acc(i):
        a=j['accessors'][i]; v=j['bufferViews'][a['bufferView']]; o=v.get('byteOffset',0)+a.get('byteOffset',0); t={5126:np.float32,5123:np.uint16,5125:np.uint32,5122:np.int16,5121:np.uint8,5120:np.int8}[a['componentType']]; c={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4}[a['type']]; st=v.get('byteStride',0) or c*np.dtype(t).itemsize; r=np.frombuffer(B,np.uint8,a['count']*st if st*a['count']+o<=len(B) else len(B)-o,o); k=c*np.dtype(t).itemsize; r=np.lib.stride_tricks.as_strided(r,(a['count'],k),(st,1)).copy().view(t).reshape(-1,c).astype(float)
        if a.get('normalized'): r/=np.iinfo(t).max
        return r
    P=[];T=[];no=0;A=[]
    def gez(i,M):
        nonlocal no
        d=j['nodes'][i]; L=np.eye(4)
        if 'matrix' in d: L=np.array(d['matrix']).reshape(4,4).T
        else:
            x,y,z,w=d.get('rotation',[0,0,0,1]); R=np.array([[1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)],[2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],[2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]]); L[:3,:3]=R*np.array(d.get('scale',[1,1,1])); L[:3,3]=d.get('translation',[0,0,0])
        M=M@L
        if 'mesh' in d:
            for p in j['meshes'][d['mesh']]['primitives']:
                v=acc(p['attributes']['POSITION']); v=(np.c_[v,np.ones(len(v))]@M.T)[:,:3]; f=acc(p['indices']).astype(int).reshape(-1,3) if 'indices' in p else np.arange(len(v)).reshape(-1,3); P.append(v);T.append(f+no);no+=len(v);A.append((d.get('name'),v.min(0).round(4).tolist(),v.max(0).round(4).tolist(),len(f)))
        for c in d.get('children',[]): gez(c,M)
    for r in j['scenes'][j.get('scene',0)]['nodes']: gez(r,np.eye(4))
    return np.vstack(P),np.vstack(T),A
def ornek(P,T,n=400000):
    a,b,c=P[T[:,0]],P[T[:,1]],P[T[:,2]]; s=np.linalg.norm(np.cross(b-a,c-a),axis=1); R=np.random.default_rng(1); i=R.choice(len(T),n,p=s/s.sum()); u=R.random((n,2)); k=u.sum(1)>1; u[k]=1-u[k]; return a[i]+(b-a)[i]*u[:,:1]+(c-a)[i]*u[:,1:]
if __name__=='__main__':
    for ad in sys.argv[1:]:
        P,T,A=yukle(ad); print('==',ad); [print('  ',*q) for q in A]; Q=ornek(P,T)*100; z=Q[:,2]
        for k in np.arange(np.floor(z.min()),np.ceil(z.max()),2.):
            m=Q[(z>=k)&(z<k+2)&(np.abs(Q[:,0])<.35)]
            if len(m)==0: continue
            t=np.percentile(m[:,1],99.7); u=Q[(z>=k)&(z<k+2)&(Q[:,1]>t-.35)]; print(f'{k:6.0f} y{t:6.2f} en{np.abs(u[:,0]).max():5.2f}',end=' |' if (k-np.floor(z.min()))%8!=6 else '\n')
        print()
