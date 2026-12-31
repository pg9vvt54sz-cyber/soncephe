# Oyunun .bytes dosyalarini ve C# durus ciktisini Blender'a kurar (dogrulama + onizleme)
import sys; sys.path.insert(0,__import__('os').environ.get('REHINE_IS','/tmp/rehine-is')); from ortak import *
import struct,json,numpy as np
A=__import__('os').environ.get('REHINE_DEPO','.')+'/RehineKurtarma/Assets/Rehine/'; MR=np.array(((-1,0,0),(0,0,1),(0,-1,0)),float); UB=MR.T # unity->blender
def qm(q): x,y,z,w=q; return np.array(((1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)),(2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)),(2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y))))
_c={}
def oku(ad,lod=0):
    if (ad,lod) in _c: return _c[ad,lod]
    d=open(A+f'Resources/Model/{ad}.bytes','rb').read(); mg,L=struct.unpack_from('<2i',d,0); p=8; sk=ad in('Ali','Gurbet','Terorist')
    for l in range(L):
        n,m=struct.unpack_from('<2i',d,p); p+=8; def_=lambda c,t,k:np.frombuffer(d,t,n*c,p).reshape(n,c)
        P=def_(3,'<f4',0); p+=12*n; N=def_(3,'<f4',0); p+=12*n; T=def_(2,'<f4',0); p+=8*n; bi=bw=None
        if sk: bi=def_(4,'u1',0); p+=4*n; bw=def_(4,'u1',0)/255.; p+=4*n
        F=np.frombuffer(d,'<i4',m,p).reshape(-1,3); p+=4*m
        if l==lod: _c[ad,lod]=(P,N,T,bi,bw,F); return _c[ad,lod]
def iskelet():
    d=open(A+'Resources/Model/Iskelet.bytes','rb').read(); n=struct.unpack_from('<i',d,4)[0]; p=8; ad=[]
    for _ in range(n): k=d[p]; ad.append(d[p+1:p+1+k].decode()); p+=3+k
    R=np.frombuffer(d,'<f4',n*14,p).reshape(2,n,7); return ad,R
ISK=iskelet(); _m={}
def malz(doku):
    if doku in _m: return _m[doku]
    m=bpy.data.materials.new('K_'+doku); m.use_nodes=True; t=m.node_tree; b=[n for n in t.nodes if n.type=='BSDF_PRINCIPLED'][0]; i=t.nodes.new('ShaderNodeTexImage'); y=W+f'doku/{doku}.jpg'; y=y if os.path.exists(y) else W+f'doku/{doku}_Renk.jpg'; i.image=bpy.data.images.load(y); t.links.new(i.outputs[0],b.inputs[0]); b.inputs['Roughness'].default_value=.75; _m[doku]=m; return m
def kur(ad,P,N,T,F,mat):
    me=bpy.data.meshes.new(ad); me.from_pydata((P@UB.T).tolist(),[],F[:,::-1].tolist()); u=me.uv_layers.new(name='UV'); lv=np.empty(len(me.loops),np.int32); me.loops.foreach_get('vertex_index',lv); u.data.foreach_set('uv',T[lv].astype(np.float32).ravel()); me.shade_smooth(); me.normals_split_custom_set_from_vertices((N@UB.T).tolist()); me.materials.append(mat); o=bpy.data.objects.new(ad,me); bpy.context.collection.objects.link(o); return o
def kati(ad,p,q,lod=0,doku=None):
    P,N,T,_,_,F=oku(ad,lod); R=qm(q); return kur(ad,P@R.T+np.array(p),N@R.T,T,F,malz(doku or ad))
def yawq(y): a=math.radians(y)/2; return (0,math.sin(a),0,math.cos(a))
def qx(a,b): ax,ay,az,aw=a; bx,by,bz,bw=b; return (aw*bx+ax*bw+ay*bz-az*by,aw*by-ax*bz+ay*bw+az*bx,aw*bz+ax*by-ay*bx+az*bw,aw*bw-ax*bx-ay*by-az*bz)
def kisi(k,lod=0):
    P,N,T,bi,bw,F=oku(k['model'],lod); R0=ISK[1][k['govde']]; n=len(R0); M=np.zeros((n,3,3)); t=np.zeros((n,3))
    for i in range(n): a=qm(k['kq'][i])@qm(R0[i,3:]).T; M[i]=a; t[i]=np.array(k['kp'][i])-a@R0[i,:3]
    V=np.zeros_like(P,dtype=float); Q=np.zeros_like(V)
    for j in range(4): w=bw[:,j:j+1]; b=bi[:,j]; V+=w*(np.einsum('nij,nj->ni',M[b],P)+t[b]); Q+=w*np.einsum('nij,nj->ni',M[b],N)
    Y=qm(yawq(k['yaw'])); g=np.array(k['p']); o=[kur(k['model'],V@Y.T+g,Q@Y.T,T,F,malz(k['doku']))]
    if k['silah']: o.append(kati(k['silah'],Y@np.array(k['sp'])+g,qx(yawq(k['yaw']),k['sq']))); 
    return o
