# Helikopter ve bombalar: sifirdan Blender'da kurulur
import sys; sys.path.insert(0,__import__('os').environ.get('REHINE_IS','/tmp/rehine-is')); from ortak import *
import struct, numpy as np, bmesh
from PIL import Image, ImageDraw, ImageFilter
bos(); C=bpy.context; UB=np.array(((-1,0,0),(0,0,1),(0,-1,0)),float)
# boya dokusu: panel cizgisi, percin, leke
rng=np.random.default_rng(5); g=rng.normal(0,1,(512,512)); 
def yum(a,s): return np.asarray(Image.fromarray(((a-a.min())/(a.max()-a.min())*255).astype('uint8')).resize((512//s,512//s),3).resize((512,512),3)).astype(float)/255
t=.86+.16*(yum(g,24)-.5)+.10*(yum(rng.normal(0,1,(512,512)),64)-.5); im=Image.fromarray((np.clip(t,0,1)*200).astype('uint8')); d=ImageDraw.Draw(im)
for k in(0,256): d.line((k,0,k,512),fill=112,width=2); d.line((0,k,512,k),fill=112,width=2)
for k in(0,256):
    for j in range(8,512,16): d.ellipse((k+5,j,k+8,j+3),fill=120); d.ellipse((j,k+5,j+3,k+8),fill=120)
im=im.filter(ImageFilter.GaussianBlur(.6)); im.convert('RGB').save('ph/Boya_Renk.jpg',quality=92); a=np.asarray(im).astype(float)/255; gx=(np.roll(a,1,1)-np.roll(a,-1,1))*2; gy=(np.roll(a,1,0)-np.roll(a,-1,0))*2; n=np.dstack((gx,-gy,np.ones_like(a))); n/=np.linalg.norm(n,axis=2,keepdims=True); Image.fromarray(((n*.5+.5)*255).astype('uint8')).save('ph/Boya_Normal.jpg',quality=92)
HAKI=(.105,.118,.085); KOYU=(.05,.055,.045); CAM=(.012,.018,.022); LASTIK=(.02,.02,.02); METAL=(.14,.14,.14)
NES={}
def ekle(ad,P,F,renk,duz=False):
    """P unity uzayinda (x sag,y yukari,z ileri); F disa dogru saat yonu onemli degil, normal disariya cevrilir"""
    NES.setdefault(ad,[]).append((np.array(P,float),F,renk if isinstance(renk,list) else [renk]*len(F),duz))
def loft(ad,kes,renk,n=20,us=2.6,kap=True,boya=None):
    P=[];F=[];R=[]
    for (z,cx,cy,rx,ry) in kes:
        for i in range(n): a=2*math.pi*i/n; c,s=math.cos(a),math.sin(a); P.append((cx+rx*abs(c)**(2/us)*np.sign(c),cy+ry*abs(s)**(2/us)*np.sign(s),z))
    for j in range(len(kes)-1):
        for i in range(n): F.append((j*n+i,j*n+(i+1)%n,(j+1)*n+(i+1)%n,(j+1)*n+i)); q=np.mean([P[k] for k in F[-1]],0); R.append(boya(q) if boya else renk)
    if kap: F.append(tuple(range(n))[::-1]); F.append(tuple((len(kes)-1)*n+i for i in range(n))); R+=[renk,renk]
    ekle(ad,P,F,R)
def kutu(ad,c,h,renk,ey=0,ex=0,ez=0,uc=1):
    P=[]; M=np.array(Euler((math.radians(ex),math.radians(ey),math.radians(ez))).to_matrix())
    for z in(-1,1):
        for y in(-1,1):
            for x in(-1,1): P.append(M@np.array((x*h[0]*(uc if z>0 else 1),y*h[1],z*h[2]))+np.array(c))
    ekle(ad,P,[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)],renk,True)
def boru(ad,a,b,r,renk,n=8,r2=None):
    a,b=np.array(a,float),np.array(b,float); u=(b-a)/np.linalg.norm(b-a); k=np.cross(u,(0,1,0) if abs(u[1])<.9 else (1,0,0)); k/=np.linalg.norm(k); m=np.cross(u,k); P=[p+rr*(math.cos(t)*k+math.sin(t)*m) for p,rr in((a,r),(b,r if r2 is None else r2)) for t in [2*math.pi*i/n for i in range(n)]]
    ekle(ad,P,[(i,(i+1)%n,n+(i+1)%n,n+i) for i in range(n)]+[tuple(range(n)),tuple(range(n,2*n))],renk)
# govde (merkez: kabin ortasi, y=0 zemin seviyesi degil; tekerlek alti -1.75)
def gb(q):
    x,y,z=q
    if 2.35<z<4.35 and y>.12+ (z-2.35)*-.10 and y<1.0: return CAM
    if abs(z-1.72)<.42 and .1<y<.75 and abs(x)>.9: return CAM
    if -1.75<z<1.05 and -.62<y<.72 and abs(x)>.9: return (.016,.017,.016)      # acik yan kapi (karanlik ic)
    return HAKI if y>-.55 else KOYU
Zs=[(5.0,0,-.42,.10,.10),(4.85,0,-.40,.38,.28),(4.5,0,-.33,.66,.46),(4.0,0,-.15,.86,.70),(3.4,0,.02,.98,.90),(2.8,0,.13,1.05,1.02),(2.3,0,.17,1.10,1.07),(1.9,0,.17,1.12,1.07),(1.45,0,.17,1.12,1.07),(1.05,0,.17,1.12,1.07),(.3,0,.17,1.12,1.07),(-.5,0,.17,1.12,1.07),(-1.2,0,.17,1.12,1.07),(-1.75,0,.18,1.11,1.05),(-2.4,0,.27,1.0,.93),(-3.2,0,.44,.74,.70),(-4.2,0,.60,.48,.47),(-6.0,0,.74,.33,.33),(-8.2,0,.90,.22,.24),(-8.9,0,.95,.16,.20)]
loft('Govde',Zs,HAKI,28,3.0,boya=gb)
loft('Govde',[(2.0,0,1.28,.25,.10),(1.6,0,1.42,.62,.30),(.9,0,1.50,.86,.42),(-.6,0,1.50,.90,.44),(-1.6,0,1.42,.80,.38),(-2.7,0,1.18,.42,.22)],HAKI,20,2.6)      # motor kaportasi
for s in(-1,1): boru('Govde',(s*.62,1.52,1.55),(s*.62,1.52,1.95),.27,KOYU,14); boru('Govde',(s*.72,1.45,-1.3),(s*1.12,1.52,-2.1),.24,(.03,.028,.026),12)
kutu('Govde',(0,1.95,-8.95),(.07,1.05,.42),HAKI,ex=24); kutu('Govde',(0,.95,-8.4),(1.75,.045,.38),HAKI)       # kuyruk dikmesi, yatay
boru('Govde',(0,1.9,.05),(0,2.55,.05),.16,METAL,12); kutu('Govde',(0,1.98,.05),(.42,.12,.5),KOYU)
for s in(-1,1):
    boru('Govde',(s*.95,-.75,1.75),(s*1.35,-1.42,1.75),.07,METAL); boru('Govde',(s*1.22,-1.42,1.75),(s*1.48,-1.42,1.75),.33,LASTIK,16); boru('Govde',(s*1.12,.95,1.0),(s*1.12,.95,-1.9),.03,METAL)
    boru('Govde',(s*1.0,1.02,.1),(s*1.75,1.02,.1),.05,METAL)     # halat kolu
boru('Govde',(0,.45,-7.2),(0,-.35,-7.5),.05,METAL); boru('Govde',(-.09,-.4,-7.5),(.09,-.4,-7.5),.2,LASTIK,14)
# pervaneler
boru('Pervane',(0,-.10,0),(0,.14,0),.26,METAL,14)
for k in range(4):
    a=math.radians(90*k+20); u=np.array((math.sin(a),0,math.cos(a))); v=np.array((math.cos(a),0,-math.sin(a))); P=[]
    for r,w,dy in((.2,.10,.02),(1.0,.13,.03),(1.2,.27,.03),(4.2,.27,-.02),(7.7,.27,-.16),(8.1,.16,-.18)):
        for sx,sy in((-1,0),(1,.035),(1,.0),(-1,-.035)): P.append(u*r+v*w*sx+np.array((0,dy+sy,0)))
    F=[(j*4+i,j*4+(i+1)%4,j*4+4+(i+1)%4,j*4+4+i) for j in range(5) for i in range(4)]+[(0,1,2,3),(20,21,22,23)]; ekle('Pervane',P,F,(.035,.035,.035),True)
boru('KuyrukP',(-.1,0,0),(.1,0,0),.12,METAL,10)
for k in range(4): a=math.radians(90*k); kutu('KuyrukP',(.03,.85*math.cos(a),.85*math.sin(a)),(.02,.80,.13),(.04,.04,.04),ex=math.degrees(a)*1)
# bombalar
def torna(ad,pr,renk,n=14):
    P=[(r*math.cos(2*math.pi*i/n),y,r*math.sin(2*math.pi*i/n)) for (y,r,_) in pr for i in range(n)]; F=[];R=[]
    for j in range(len(pr)-1):
        for i in range(n): F.append((j*n+i,j*n+(i+1)%n,(j+1)*n+(i+1)%n,(j+1)*n+i)); R.append(pr[j][2] or renk)
    F+= [tuple(range(n)),tuple((len(pr)-1)*n+i for i in range(n))]; R+=[renk,pr[-1][2] or renk]; ekle(ad,P,F,R)
ZY=(.10,.12,.06); torna('ElBomba',[(-.045,.012,None),(-.038,.026,None),(-.018,.033,None),(.008,.033,None),(.028,.024,None),(.034,.012,METAL),(.055,.012,METAL)],ZY); kutu('ElBomba',(.018,.03,0),(.005,.035,.007),METAL,ez=12)
torna('SisBomba',[(-.065,.029,None),(-.02,.029,(.55,.55,.5)),(.0,.029,None),(.055,.029,None),(.06,.012,METAL),(.08,.012,METAL)],(.13,.14,.13)); kutu('SisBomba',(.022,.05,0),(.005,.04,.007),METAL,ez=10)
torna('Molotof',[(-.11,.034,None),(-.105,.038,None),(.02,.038,None),(.055,.018,None),(.10,.014,None),(.105,.017,(.5,.45,.36)),(.135,.012,(.5,.45,.36)),(.155,.004,(.5,.45,.36))],(.10,.055,.012))
b=b''; ad=list(NES); yz=[]
for k in ad:
    me=bpy.data.meshes.new(k); V=[];F=[];R=[];D=[]
    for P,f,r,duz in NES[k]: o=len(V); V+=[tuple(p) for p in P@UB]; F+=[tuple(i+o for i in x) for x in f]; R+=r; D+=[duz]*len(f)
    me.from_pydata(V,[],F); bm=bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(me); bm.free(); me.polygons.foreach_set('use_smooth',[not d for d in D]); me.set_sharp_from_angle(angle=math.radians(38)); m=bpy.data.materials.new('M_'+k); 
    ca=me.color_attributes.new('Renk','FLOAT_COLOR','CORNER'); uv=me.uv_layers.new(name='UV')
    for p in me.polygons:
        for li in p.loop_indices: ca.data[li].color=(*R[p.index],1); co=me.vertices[me.loops[li].vertex_index].co; q=[co.y,co.z] if abs(p.normal.x)>.5 else [co.x,co.y] if abs(p.normal.z)>.5 else [co.x,co.z]; uv.data[li].uv=(q[0]*.8,q[1]*.8)
    ob=bpy.data.objects.new(k,me); C.collection.objects.link(ob); m.use_nodes=True; t=m.node_tree; bs=[n for n in t.nodes if n.type=='BSDF_PRINCIPLED'][0]; vc=t.nodes.new('ShaderNodeVertexColor'); vc.layer_name='Renk'; t.links.new(vc.outputs[0],bs.inputs[0]); bs.inputs['Roughness'].default_value=.6; me.materials.append(m)
    me.calc_loop_triangles(); L=len(me.loops); vi=np.array([l.vertex_index for l in me.loops]); co=np.array([v.co[:] for v in me.vertices]); nr=np.array([c.vector[:] for c in me.corner_normals]); cl=np.array([c.color[:] for c in ca.data]); uu=np.array([x.uv[:] for x in uv.data]); key=np.c_[vi,(nr*60).round(),(cl*500).round(),(uu*2000).round()].astype(np.int64); _,ix,inv=np.unique(key,axis=0,return_index=True,return_inverse=True); inv=inv.ravel(); tri=inv[np.array([t.loops[:] for t in me.loop_triangles])][:,::-1]
    N=len(ix); p=(co[vi[ix]]@UB.T).astype('<f4'); n=np.c_[(nr[ix]@UB.T)*127,np.zeros(N)].round().astype(np.int8); c=(np.clip(cl[ix]*np.array((.5,.5,.5,1)),0,1)*255).round().astype(np.uint8); t=uu[ix].astype('<f4')
    nm=k.encode(); b+=struct.pack('<B',len(nm))+nm+struct.pack('<2i',N,1)+np.rec.fromarrays([p[:,0],p[:,1],p[:,2],*[n[:,i] for i in range(4)],*[c[:,i] for i in range(4)],t[:,0],t[:,1]],dtype=[(str(i),x) for i,x in enumerate(['<f4']*3+['i1']*4+['u1']*4+['<f4']*2)]).tobytes()+struct.pack('<2i',0,tri.size)+tri.astype('<u2').tobytes(); yz.append((k,N,len(tri)))
open(__import__('os').environ.get('REHINE_DEPO','.')+'/RehineKurtarma/Assets/Rehine/Resources/Model/Esya.bytes','wb').write(struct.pack('<2i',0x31484152,1)+b'\x04Boya'+struct.pack('<i',len(ad))+b); print(yz)
bpy.data.objects['Pervane'].location=tuple(UB.T@np.array((0,2.6,.05))); bpy.data.objects['KuyrukP'].location=tuple(UB.T@np.array((.16,2.75,-9.35)))
bpy.ops.wm.save_as_mainfile(filepath=W+'esya.blend')
for i,k in enumerate(('ElBomba','SisBomba','Molotof')): o=bpy.data.objects[k]; o.location=tuple(UB.T@np.array((1.4+i*1.3,-2.2,6.2))); o.scale=(7,7,7)
isik(); kamera(tuple(UB.T@np.array((9,1.5,11))),tuple(UB.T@np.array((0,-.1,-1.2))),40); ciz(W+'heli.png',1100,620,12)
