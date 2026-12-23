# gövde (gerçek modelden sadeleştirilmiş) + gerçek yaprak kümelerinin kartları -> tek malzemeli hafif ağaç
import bpy,sys,numpy as np,math,json
from mathutils import Vector
from scipy.cluster.vq import kmeans2
K='/tmp/claude-0/s/063057783081/scratchpad/v42/'; n,obn,ad,gm,olcek,NK0,NK1,ku=sys.argv[1:9]; olcek=float(olcek); NK=[int(NK0),int(NK1)]; ku=float(ku); satir={'mese':0,'cinar':1,'koknar':2}[ad]
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=K+'model/'+n+'/'+n+'.gltf'); o=bpy.data.objects[obn]
for q in list(bpy.data.objects):
    if q!=o: bpy.data.objects.remove(q)
o.location=(0,0,0); bpy.context.view_layer.objects.active=o; o.select_set(True)
k=[i for i,s in enumerate(o.data.materials) if s.name==gm][0]
import bmesh
bm=bmesh.new(); bm.from_mesh(o.data); bmesh.ops.delete(bm,geom=[f for f in bm.faces if f.material_index!=k],context='FACES'); bmesh.ops.remove_doubles(bm,verts=bm.verts,dist=1e-4); me=bpy.data.meshes.new('g'); bm.to_mesh(me); bm.free(); g=bpy.data.objects.new('g',me); bpy.context.scene.collection.objects.link(g); R=np.array(o.matrix_world.to_3x3())
def govde(hedef):
    q=g.copy(); q.data=g.data.copy(); bpy.context.scene.collection.objects.link(q); d=q.modifiers.new('d','DECIMATE'); d.ratio=min(1,hedef/len(me.polygons)); d.use_collapse_triangulate=True; e=q.evaluated_get(bpy.context.evaluated_depsgraph_get()).to_mesh(); e.calc_loop_triangles(); uvl=e.uv_layers[0].data
    V=[];N=[];U=[]
    for t in e.loop_triangles:
        for l in t.loops: v=e.vertices[e.loops[l].vertex_index]; V.append(v.co[:]); N.append(v.normal[:]); U.append(uvl[l].uv[:])
    V=np.array(V)@R.T; N=np.array(N)@R.T; U=np.array(U); U=U-np.floor(U.reshape(-1,3,2).mean(1)).repeat(3,0); U=np.clip(U,.004,.996); bpy.data.objects.remove(q); return V,N,np.stack([(satir+U[:,0])/4,(U[:,1])/4],1) # alt satır: kabuk
Z=np.load(K+'agac/'+ad+'_nokta.npz'); P=Z['p']; rnd=np.random.default_rng(7); mk=P.mean(0); lo=P.min(0); hi=P.max(0)
def kart(c,x,y,nrm,yu,kv): # c merkez, x/y yarım eksenler
    V=[c-x-y,c+x-y,c+x+y,c-x-y,c+x+y,c-x+y]; u0=yu/4+.002; u1=(yu+1)/4-.002; v0=1-(satir+1)/4+.002; v1=1-satir/4-.002
    U=[(u0,v0),(u1,v0),(u1,v1),(u0,v0),(u1,v1),(u0,v1)]; return V,[nrm]*6 if kv is None else [kv(p) for p in V],U
def birim(v): return v/max(1e-6,np.linalg.norm(v))
out={}
for L in (0,1):
    if ad=='koknar':
        s6=6 if L==0 else 4; V=[];N=[];U=[]
        for i in range(s6):
            a,b=i*2*math.pi/s6,(i+1)*2*math.pi/s6; f=lambda t,r,z:np.array([math.cos(t)*r,math.sin(t)*r,z]); A,B,T_=f(a,.13,-.05),f(b,.13,-.05),f((a+b)/2,.01,hi[2]*.97)
            for p,uu in ((A,(satir+.1+i/8)/4),(B,(satir+.1+(i+1)/8)/4),(T_,(satir+.15+i/8)/4)): V.append(p);N.append(birim(np.array([p[0],p[1],0])));U.append((uu,.005 if p is not T_ else .245))
        V,N,U=np.array(V),np.array(N),np.array(U)
    else: V,N,U=govde([520,140][L])
    V=[V];N=[N];U=[U]
    if ad!='koknar':
        s=P[rnd.choice(len(P),min(len(P),9000),False)]; C,lb=kmeans2(s,NK[L],seed=3,minit='++'); C=[(C[i],np.sqrt(((s[lb==i]-C[i])**2).sum(1).mean())) for i in range(NK[L]) if (lb==i).sum()>6]
        kv=lambda p:birim((p-mk)/((hi-lo)/2)+np.array([0,0,.75]))
        for c,r in C:
            d=birim(birim((c-mk)/((hi-lo)/2))+rnd.normal(0,.45,3)); yk=np.array([0,0,1.]) if abs(d[2])<.9 else np.array([0,1.,0]); x=birim(np.cross(yk,d)); y=np.cross(d,x); a=rnd.uniform(-.6,.6); x,y=x*math.cos(a)+y*math.sin(a),y*math.cos(a)-x*math.sin(a); s_=max(r*ku,.3 if L==0 else .5)*rnd.uniform(.9,1.15); v,nn,u=kart(c,x*s_,y*s_,None,int(rnd.integers(4)),kv); V.append(np.array(v));N.append(np.array(nn));U.append(np.array(u))
    else:
        H=hi[2]; rr=np.hypot(P[:,0],P[:,1]); kat=NK[L]; z=.07*H; i=0
        while z<H*.985:
            R0=np.percentile(rr[np.abs(P[:,2]-z)<H*.04],97); say=[7,5][L] if z<H*.75 else [5,4][L]; fa=rnd.uniform(0,6.28); yu=[0,1,2,3][min(3,int(z/H*4.2))]
            for q in range(say):
                an=fa+q*2*math.pi/say+rnd.uniform(-.2,.2); yy=np.array([math.cos(an),math.sin(an),-.16+.75*(z/H)**3]); yy=birim(yy)*R0*rnd.uniform(.88,1.12)/2; xx=birim(np.cross(yy,[0,0,1]))*np.linalg.norm(yy)*[1.0,1.35][L]; eg=rnd.uniform(-.35,.35); xx=xx*math.cos(eg)+np.array([0,0,1])*np.linalg.norm(xx)*math.sin(eg); c=np.array([0,0,z])+yy; kv=lambda p:birim(np.array([p[0],p[1],.0])/max(.3,R0)+np.array([0,0,.75])); v,nn,u=kart(c,xx,yy,None,int(rnd.integers(4)) if L==0 else yu,kv); V.append(np.array(v));N.append(np.array(nn));U.append(np.array(u))
            z+=H/kat*(1.15-.5*z/H)
    V=np.concatenate(V)*olcek;N=np.concatenate(N);U=np.concatenate(U); V=V[:,[0,2,1]]*[1,1,-1];N=N[:,[0,2,1]]*[1,1,-1]; U[:,1]=1-U[:,1]
    out[L]={'p':V,'n':N,'u':U}; print(ad,L,'üçgen',len(V)//3,'boy',V.min(0).round(1),V.max(0).round(1))
np.savez(K+f'agac/{ad}_ag.npz',**{f'{a}{L}':out[L][a].astype('f4') for L in out for a in 'pnu'})
