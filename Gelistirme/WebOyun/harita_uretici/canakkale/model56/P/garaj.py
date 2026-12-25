# Profil sayfası arka planı: bütünüyle burada modellenen sahne (Cycles). Doku/ağaç/kaya: Poly Haven CC0.
import bpy,sys,math,numpy as np,random
from mathutils import Vector,Matrix
OUT,EN,SPP=sys.argv[1],int(sys.argv[2]),int(sys.argv[3])
import os; AZ=float(os.environ.get('AZ','95'))
K='/tmp/claude-0/s/063057783081/scratchpad/v42/model/'
F,H0,CX,CY=1510.,1.36,907.5,258.   # tasarım pikseli: odak, göz yüksekliği, ufuk noktası
X0,X1,Y0,Y1=-75.,1890.,-150.,1040. # resmin tasarım dikdörtgeni
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene; col=sc.collection
def G(X,Y,h=0.):  # ekrandaki (X,Y) noktasının h yüksekliğindeki yeri
    D=F*(H0-h)/(Y-CY); return Vector(((X-CX)/F*D,D,h))
def P(X,Y,D): return Vector(((X-CX)/F*D,D,H0-(Y-CY)/F*D))
rnd=random.Random(5)
# ---------- malzeme
def mat(ad,renk=(.5,.5,.5),rough=.6,**k):
    m=bpy.data.materials.new(ad); m.use_nodes=True; b=m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=(*renk,1); b.inputs['Roughness'].default_value=rough; b.inputs['Metallic'].default_value=k.get('metal',0)
    if 'emi' in k: b.inputs['Emission Color'].default_value=(*k['emi'],1); b.inputs['Emission Strength'].default_value=k.get('guc',1)
    return m
def nd(m,t,**k):
    n=m.node_tree.nodes.new(t)
    for a,v in k.items():
        if a.startswith('_'): n.inputs[a[1:].replace('_',' ')].default_value=v
        else: setattr(n,a,v)
    return n
def bag(m,a,b): m.node_tree.links.new(a,b)
def img(m,ad,olc,renkli=True,nesne=False,blend=.25):
    n=nd(m,'ShaderNodeTexImage',projection='BOX',projection_blend=blend); n.image=bpy.data.images.load(K+'doku/'+ad,check_existing=True)
    if not renkli: n.image.colorspace_settings.name='Non-Color'
    g=nd(m,'ShaderNodeNewGeometry'); mp=nd(m,'ShaderNodeMapping'); mp.inputs['Scale'].default_value=(olc,)*3; bag(m,g.outputs['Position'],mp.inputs['Vector']); bag(m,mp.outputs['Vector'],n.inputs['Vector']); return n
def beton(ad,parlak=1.,ton=(1,1,1),olc=.9,rough=.55,kontrast=.5,leke=.5):
    m=mat(ad); b=m.node_tree.nodes['Principled BSDF']; t=img(m,'plastered_wall_04_d.jpg',olc); bw=nd(m,'ShaderNodeRGBToBW'); bag(m,t.outputs['Color'],bw.inputs['Color'])
    r=nd(m,'ShaderNodeMapRange'); r.inputs['From Min'].default_value=.2; r.inputs['From Max'].default_value=.75; r.inputs['To Min'].default_value=1-kontrast; r.inputs['To Max'].default_value=1+kontrast*.4; bag(m,bw.outputs['Val'],r.inputs['Value'])
    no=nd(m,'ShaderNodeTexNoise',_Scale=2.2,_Detail=8.,_Roughness=.65); g=nd(m,'ShaderNodeNewGeometry'); bag(m,g.outputs['Position'],no.inputs['Vector']); r2=nd(m,'ShaderNodeMapRange'); r2.inputs['From Min'].default_value=.3; r2.inputs['From Max'].default_value=.7; r2.inputs['To Min'].default_value=1-leke; r2.inputs['To Max'].default_value=1.15; bag(m,no.outputs['Fac'],r2.inputs['Value'])
    mu=nd(m,'ShaderNodeMath',operation='MULTIPLY'); bag(m,r.outputs['Result'],mu.inputs[0]); bag(m,r2.outputs['Result'],mu.inputs[1]); mx=nd(m,'ShaderNodeVectorMath',operation='SCALE'); mx.inputs[0].default_value=tuple(c*parlak for c in ton); bag(m,mu.outputs[0],mx.inputs['Scale']); bag(m,mx.outputs[0],b.inputs['Base Color']); b.inputs['Roughness'].default_value=rough
    bp=nd(m,'ShaderNodeBump',_Strength=.25,_Distance=.01); bag(m,bw.outputs['Val'],bp.inputs['Height']); bag(m,bp.outputs['Normal'],b.inputs['Normal']); return m
KIR,BEY=(.52,.028,.022),(.60,.59,.56)
def boyali(ad,renk): # beton üstüne aşınmış boya
    m=beton(ad,1.,renk,.9,.5,.28,.30); return m
mB=beton('beton',.235,(1,.985,.96)); mBk=beton('betonkoyu',.085,(.95,.97,1.),1.2,.6); mBa=beton('betonacik',.34,(1,.985,.955)); mK=boyali('kirmizi',KIR); mW=boyali('beyaz',BEY); mC=beton('celik',.055,(.92,.95,1.),1.4,.5); mR=mat('ray',(.035,.037,.042),.42,metal=.6); mL=mat('isik',(1,1,1),.5,emi=(1,.90,.74),guc=9.)
# ---------- ağ yardımcıları
def ag(ad,V,FF,m,duz=False,ms=None):
    me=bpy.data.meshes.new(ad); me.from_pydata([tuple(v) for v in V],[],FF); o=bpy.data.objects.new(ad,me); col.objects.link(o)
    for x in (m if isinstance(m,list) else [m]): me.materials.append(x)
    if ms: me.polygons.foreach_set('material_index',ms)
    if duz: me.polygons.foreach_set('use_smooth',[True]*len(me.polygons))
    me.validate(); me.update(); return o
def pah(o,g=.012): b=o.modifiers.new('p','BEVEL'); b.width=g; b.segments=2; b.limit_method='ANGLE'; return o
def kutu(ad,x0,x1,y0,y1,z0,z1,m,p=.012):
    V=[(x,y,z) for z in (z0,z1) for y in (y0,y1) for x in (x0,x1)]; o=ag(ad,V,[(0,2,3,1),(4,5,7,6),(0,1,5,4),(2,6,7,3),(0,4,6,2),(1,3,7,5)],m); return pah(o,p) if p else o
def prizma(ad,L,yon,m,p=.012): # L: köşeler (düzlemsel), yon: kalınlık vektörü
    n=len(L); y=Vector(yon); V=[Vector(v) for v in L]+[Vector(v)+y for v in L]; FF=[tuple(range(n)),tuple(range(2*n-1,n-1,-1))]+[(i,i+n,(i+1)%n+n,(i+1)%n) for i in range(n)]; o=ag(ad,V,FF,m)
    import bmesh; bm=bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(o.data); bm.free(); return pah(o,p) if p else o
def kiris(ad,a,b,en,boy,m,yuk=(0,0,1),p=.01): # a→b doğrultusunda dikdörtgen kesit
    a,b=Vector(a),Vector(b); d=(b-a).normalized(); y=Vector(yuk); s=d.cross(y).normalized()*en/2; u=s.cross(d).normalized()*boy/2
    return prizma(ad,[a-s-u,a+s-u,a+s+u,a-s+u],b-a,m,p)
def cubuk(ad,a,b,r,m):
    a,b=Vector(a),Vector(b); d=b-a; bpy.ops.mesh.primitive_cylinder_add(vertices=10,radius=r,depth=d.length,location=(a+b)/2); o=bpy.context.object; o.rotation_mode='QUATERNION'; o.rotation_quaternion=d.to_track_quat('Z','Y'); o.data.materials.append(m); o.data.polygons.foreach_set('use_smooth',[len(q.vertices)==4 for q in o.data.polygons]); return o
# ---------- zemin
YE=9.83; mZ=mat('zemin'); b=mZ.node_tree.nodes['Principled BSDF']
if 1:
    t=img(mZ,'concrete_floor_damaged_01_d.jpg',.42); bw=nd(mZ,'ShaderNodeRGBToBW'); bag(mZ,t.outputs['Color'],bw.inputs['Color']); g=nd(mZ,'ShaderNodeNewGeometry')
    no=nd(mZ,'ShaderNodeTexNoise',_Scale=.9,_Detail=9.,_Roughness=.62); mp=nd(mZ,'ShaderNodeMapping'); mp.inputs['Scale'].default_value=(.55,1.6,1); bag(mZ,g.outputs['Position'],mp.inputs['Vector']); bag(mZ,mp.outputs['Vector'],no.inputs['Vector'])
    def aralik(n,a,b_,c,d): r=nd(mZ,'ShaderNodeMapRange'); r.inputs['From Min'].default_value=a; r.inputs['From Max'].default_value=b_; r.inputs['To Min'].default_value=c; r.inputs['To Max'].default_value=d; bag(mZ,n,r.inputs['Value']); return r.outputs['Result']
    k1=aralik(bw.outputs['Val'],.15,.6,.6,1.35); k2=aralik(no.outputs['Fac'],.3,.7,.62,1.3); mu=nd(mZ,'ShaderNodeMath',operation='MULTIPLY'); bag(mZ,k1,mu.inputs[0]); bag(mZ,k2,mu.inputs[1]); mx=nd(mZ,'ShaderNodeVectorMath',operation='SCALE'); mx.inputs[0].default_value=(.205,.198,.194); bag(mZ,mu.outputs[0],mx.inputs['Scale']); bag(mZ,mx.outputs[0],b.inputs['Base Color'])
    no2=nd(mZ,'ShaderNodeTexNoise',_Scale=1.7,_Detail=10.,_Roughness=.68); mp2=nd(mZ,'ShaderNodeMapping'); mp2.inputs['Scale'].default_value=(.7,1.9,1); mp2.inputs['Location'].default_value=(3,7,0); bag(mZ,g.outputs['Position'],mp2.inputs['Vector']); bag(mZ,mp2.outputs['Vector'],no2.inputs['Vector'])
    ro=nd(mZ,'ShaderNodeMath',operation='ADD'); bag(mZ,aralik(no2.outputs['Fac'],.32,.68,.13,.40),ro.inputs[0]); bag(mZ,aralik(bw.outputs['Val'],.15,.6,-.05,.07),ro.inputs[1]); bag(mZ,ro.outputs[0],b.inputs['Roughness']); b.inputs['Specular IOR Level'].default_value=.85
    bp=nd(mZ,'ShaderNodeBump',_Strength=.10,_Distance=.004); bag(mZ,bw.outputs['Val'],bp.inputs['Height']); bag(mZ,bp.outputs['Normal'],b.inputs['Normal'])
kutu('zemin',-30,30,-6,YE,-.4,0,mZ,0)
def serit(a,b_,en,m,h=.0015): a,b_=Vector(a),Vector(b_); s=(b_-a).cross(Vector((0,0,1))).normalized()*en/2; z=Vector((0,0,h)); return ag('serit',[a-s+z,a+s+z,b_+s+z,b_-s+z],[(0,1,2,3)],m)
def parlat(m,r=.22): m=m.copy(); bb=m.node_tree.nodes['Principled BSDF']; bb.inputs['Roughness'].default_value=r; return m
zK,zW,zG=parlat(boyali('zk',(.36,.030,.022))),parlat(boyali('zw',(.30,.295,.28))),parlat(boyali('zg',(.036,.035,.034)))
A,B=G(413,480),G(975,690); d=(B-A).normalized(); C=B+d*9; n=d.cross(Vector((0,0,1))).normalized()
serit(A,C,.085,zK); serit(A-n*.09,C-n*.09,.075,zW)
for q in ((G(-75,560),G(1890,548)),(G(-75,492),G(830,492))): serit(*q,.012,zG)
for x in (-3.3,): serit((x,-2,0),(x-1.1,YE,0),.008,zG)
kutu('kenar',-30,30,YE-.05,YE+.12,-.4,.035,mB)
# ---------- korkuluk
def ray(L,yuk,ara,r=.010,orta=2):
    for a,b_ in zip(L,L[1:]):
        a,b_=Vector(a),Vector(b_); n_=max(1,round((b_-a).length/ara))
        for j in range(orta+1): z=Vector((0,0,yuk*(1-j*.36))); cubuk('ray',a+z,b_+z,r*(1 if j==0 else .55),mR)
        for i in range(n_+1): p=a.lerp(b_,i/n_); kiris('dik',p,p+Vector((0,0,yuk+r)),r*2.2,r*2.2,mR,(0,1,0),0)
ray([(-9,YE-.02,.035),(-.36,YE-.02,.035)],.155,.50)
# ---------- sağdaki iki katlı rampa
D1,D2,Z2,Z1=8.85,7.84,.81,.451; xa=(1005-CX)/F*D1; xb=(850-CX)/F*D1; xc=(828-CX)/F*D1; xs=3.32; zb=.262; DA=11.4
prizma('ust',[(xc,D1,0),(xs,D1,0),(xs,D1,Z2),(xa,D1,Z2),(xb,D1,zb),(xc,D1,zb)],(0,DA-D1,0),mB)
x4=(1372-CX)/F*D2; kutu('alt',x4,9,D2,DA,0,Z1,mB)
def yuzserit(X0_,X1_,Y0_,Y1_,D,m,e=.004): # cephedeki eğik şerit: üst [X0..X1]@Y0 → alt
    (a,b_),(c,d_)=X0_,X1_; return ag('ys',[P(a,Y0_,D-e),P(b_,Y0_,D-e),P(d_,Y1_,D-e),P(c,Y1_,D-e)],[(0,3,2,1)],m)
yu,ya=258+(H0-Z2)*F/D1,488; yuzserit((1118,1146),(1052,1080),yu+2,ya,D1,mK); yuzserit((1150,1178),(1084,1112),yu+2,ya,D1,mW)
yu,ya=258+(H0-Z1)*F/D2,518; yuzserit((1696,1722),(1645,1671),yu+2,ya,D2,mK); yuzserit((1726,1760),(1675,1709),yu+2,ya,D2,mW); yuzserit((1660,1692),(1609,1641),yu+2,ya,D2,mW)
def ust(L,m,e=.003): return ag('us',[Vector(v)+Vector((0,0,e)) for v in L],[(0,1,2,3)],m)
def egim(a,b_,m): # rampa yüzünde boyuna şerit, ön cephede de devam
    f=lambda t,y:(xa+(xb-xa)*t,y,Z2+(zb-Z2)*t); ust([f(0,a),f(1,a),f(1,b_),f(0,b_)],m)
egim(D1+.02,D1+.18,mW); egim(D1+.20,D1+.42,mK); egim(D1+.44,D1+.56,mW)
yz=lambda t:(Vector((xa,D1-.004,Z2)).lerp(Vector((xb,D1-.004,zb)),t)); s=Vector((0,0,-.035)); s2=Vector((0,0,-.12)); s3=Vector((0,0,-.19))
ag('rk',[yz(0)+s,yz(1)+s,yz(1)+s2,yz(0)+s2],[(0,1,2,3)],mK); ag('rw',[yz(0)+s2,yz(1)+s2,yz(1)+s3,yz(0)+s3],[(0,1,2,3)],mW)
for q in ((D2+.10,D2+.20,mK),(D2+.23,D2+.30,mW)): ust([(xs+.15,q[0],Z1),(9,q[0],Z1),(9,q[1],Z1),(xs+.15,q[1],Z1)],q[2])
yr=D1+.72; f=lambda t:(xa+(xb-xa)*t,yr,Z2+(zb-Z2)*t); ray([f(1),f(0)],.17,.34,.010,1); ray([f(0),(xa+.02,yr,Z2)],.17,.3,.010,1); ray([(xa,yr,Z2),(xa,DA-.1,Z2)],.17,.6,.010,1); ray([(xa,DA-.1,Z2),(xs,DA-.1,Z2)],.17,.6,.010,1); ray([(xs+.3,DA-.1,Z1),(9,DA-.1,Z1)],.24,.6,.011,1)
# ---------- çatı: üç noktadan geçen eğik düzlem
p1,p2,p3=P(0,132,5.9),P(500,183,9.8),P(1405,62,11.); nr=(p2-p1).cross(p3-p1).normalized(); cz=lambda x,y:p1.z-(nr.x*(x-p1.x)+nr.y*(y-p1.y))/nr.z
def cn(x,y,dz=0): return Vector((x,y,cz(x,y)+dz))
def kolu(q,t): return q
e0=p1+(p1-p2)*2.; roof=[]
KATKI=[]
def cat(o): o.visible_shadow=False; KATKI.append(o); return o
R0=[(e0.x,e0.y),(p2.x,p2.y),(p3.x,p3.y),(9,11.4),(9,-9),(e0.x,-9)]; cat(prizma('cati',[cn(x,y,.34) for x,y in R0],(0,0,.1),mC,0))
def ck(a,b_,en,boy,m=mC,dz=0,p=.01): return cat(kiris('ck',cn(*a,dz+boy/2),cn(*b_,dz+boy/2),en,boy,m,(0,0,1),p))
ck((e0.x,e0.y),(p2.x,p2.y),.26,.30,mBk); ck((p2.x-.1,p2.y),(p3.x+.1,p3.y),.30,.30,mBk) # kenar kirişleri
ck((e0.x+.24,e0.y),(p2.x+.24,p2.y-.2),.05,.10,mC,-.02); ck((p2.x,p2.y-.28),(p3.x,p3.y-.28),.05,.10,mC,-.02)
u1=Vector((p3.x-p2.x,p3.y-p2.y)).normalized(); u2=Vector((p1.x-p2.x,p1.y-p2.y)).normalized()
for i in range(1,6): a=Vector((p2.x,p2.y))+u2*(i*1.55); ck(tuple(a),tuple(a+u1*13),.14,.24,mC,.06)
for i in range(1,7): a=Vector((p2.x,p2.y))+u1*(i*1.02+.1); ck(tuple(a),tuple(a+u2*13),.085,.15,mC,.16)
for i in range(8): a=Vector((p2.x,p2.y))+u1*(i*1.02+.6)+u2*.5; b_=a+u2*3.4+u1*(1.7 if i%2 else -1.7); ck(tuple(a),tuple(b_),.03,.03,mC,.12,0)
def lamba(X,Y,D,b,dz=0): # tavandaki uzun ışık
    p=P(X,Y,D); a=Vector((p.x,p.y)); q=a+u2*b; z=cz(*a)-.03; kiris('lk',(a.x,a.y,z+.028),(q.x,q.y,cz(*q)-.002),.17,.045,mR,(0,0,1),0); kiris('li',(a.x,a.y,z),(q.x,q.y,cz(*q)-.03),.11,.02,mL,(0,0,1),0)
def tavanda(X,Y): # ekran noktasının tavandaki yeri
    v=Vector(((X-CX)/F,1,-(Y-CY)/F)); o=Vector((0,0,H0)); t=(p1-o).dot(nr)/v.dot(nr); return o+v*t
def isik(Xa,Ya,Xb,Yb,en=.10):
    a,b_=tavanda(Xa,Ya),tavanda(Xb,Yb); z=Vector((0,0,-.03)); cat(kiris('lk',a,b_,en*1.6,.05,mR,(0,0,1),0)); cat(kiris('li',a+z,b_+z,en,.02,mL,(0,0,1),0))
isik(590,37,678,8,.075); isik(788,106,834,96,.11); isik(1170,44,1244,26,.10); isik(300,-60,470,-120,.06); isik(1480,-40,1600,-90,.08)
# ---------- kolonlar
kx=(500-CX)/F*9.6; ko=kutu('kolon',kx-.155,kx+.155,9.45,9.76,0,cz(kx,9.6)+.05,mB)
def payanda(a,b_,en=.12,boy=.13,m=mB): return kiris('payanda',a,b_,en,boy,m,(0,0,1))
payanda(P(520,262,9.6),P(628,158,9.75)); payanda(P(480,225,9.6),P(425,160,9.0),.08,.08)
# sağ kolon + kemer köşesi + saçak
kr=kutu('kolonS',(1408-CX)/F*11,(1446-CX)/F*11,10.9,11.25,Z1,4,mB); prizma('kemer',[P(1300,78,11),P(1420,58,11),P(1420,205,11),P(1396,150,11),P(1356,104,11)],(0,.28,0),mB); payanda(P(1430,345,11.05),P(1575,150,11.05),.2,.24,mB)
q0=11.; kutu('sacak',(1440-CX)/F*q0,12,10.76,11.3,P(0,196,q0).z,5,mBk); 
for X in (1500,): prizma('es',[P(X,yy,10.93) for yy in ()] or [P(1462,338,10.93),P(1488,338,10.93),P(1588,196,10.93),P(1562,196,10.93)],(0,.02,0),mK,0); prizma('es',[P(1494,338,10.93),P(1516,338,10.93),P(1616,196,10.93),P(1594,196,10.93)],(0,.02,0),mW,0)
# öndeki eğik, şeritli dev kolon
def egik(Xt,Yt,Xb,Yb,D,W,m,e=0.,kal=.5):
    a0,a1=W; return prizma('egik',[P(Xb+a0,Yb,D-e),P(Xb+a1,Yb,D-e),P(Xt+a1*1.12,Yt,D-e),P(Xt+a0*1.12,Yt,D-e)],(-.10*kal,kal,0),m,.012 if kal>.1 else 0)
XT,YT,XB,YB=535,-190,118,472; DK_=8.9
egik(XT,YT,XB,YB,DK_,(0,140),mBa); ek=egik(XT-32,YT,XB-32,YB,DK_+.12,(0,40),mBk,0,.6)
for (a,b_),m in (((12,50),mK),((50,72),mW),((72,92),mK)): egik(XT,YT,XB,YB,DK_,(a,b_),m,.004,.002)
kutu('taban',(150-CX)/F*DK_,(345-CX)/F*DK_,DK_-.10,DK_+.62,0,.05,mB)
# ---------- deniz
SZ=-6.; mD=bpy.data.materials.new('deniz'); mD.use_nodes=True; T=mD.node_tree; T.nodes.clear(); o=nd(mD,'ShaderNodeOutputMaterial'); g=nd(mD,'ShaderNodeNewGeometry'); sx=nd(mD,'ShaderNodeSeparateXYZ'); bag(mD,g.outputs['Position'],sx.inputs[0]); lg=nd(mD,'ShaderNodeMath',operation='LOGARITHM'); lg.inputs[1].default_value=10; bag(mD,sx.outputs['Y'],lg.inputs[0])
nz=nd(mD,'ShaderNodeTexNoise',_Scale=.02,_Detail=6.); bag(mD,g.outputs['Position'],nz.inputs['Vector']); ad=nd(mD,'ShaderNodeMath',operation='MULTIPLY_ADD'); ad.inputs[1].default_value=.55; ad.inputs[2].default_value=-.27; bag(mD,nz.outputs['Fac'],ad.inputs[0]); s_=nd(mD,'ShaderNodeMath',operation='ADD'); bag(mD,lg.outputs[0],s_.inputs[0]); bag(mD,ad.outputs[0],s_.inputs[1])
mr=nd(mD,'ShaderNodeMapRange'); mr.inputs['From Min'].default_value=1.55; mr.inputs['From Max'].default_value=3.4; bag(mD,s_.outputs[0],mr.inputs['Value']); cr=nd(mD,'ShaderNodeValToRGB'); e=cr.color_ramp.elements; e[0].color=(.010,.235,.330,1); e[1].color=(.030,.170,.400,1); q=e.new(.35); q.color=(.004,.120,.270,1); q=e.new(.7); q.color=(.006,.095,.275,1); bag(mD,mr.outputs[0],cr.inputs['Fac'])
df=nd(mD,'ShaderNodeBsdfDiffuse'); bag(mD,cr.outputs['Color'],df.inputs['Color']); gl=nd(mD,'ShaderNodeBsdfGlossy',_Roughness=.18); gl.inputs['Color'].default_value=(.55,.75,1,1); w=nd(mD,'ShaderNodeTexNoise',_Scale=1.1,_Detail=6.,_Roughness=.6); mp=nd(mD,'ShaderNodeMapping'); mp.inputs['Scale'].default_value=(.45,1.3,1); bag(mD,g.outputs['Position'],mp.inputs['Vector']); bag(mD,mp.outputs['Vector'],w.inputs['Vector']); bp=nd(mD,'ShaderNodeBump',_Strength=.9,_Distance=.35); bag(mD,w.outputs['Fac'],bp.inputs['Height']); bag(mD,bp.outputs['Normal'],gl.inputs['Normal']); bag(mD,bp.outputs['Normal'],df.inputs['Normal']); mi=nd(mD,'ShaderNodeMixShader'); mi.inputs[0].default_value=.24; bag(mD,df.outputs[0],mi.inputs[1]); bag(mD,gl.outputs[0],mi.inputs[2]); bag(mD,mi.outputs[0],o.inputs['Surface'])
ag('deniz',[(-9000,9,SZ),(9000,9,SZ),(9000,14000,SZ),(-9000,14000,SZ)],[(0,1,2,3)],mD)
# ---------- kara: gürültülü yükselti ağı + kaya/yeşil karışımı + ağaç serpme
def gur(x,y,s,seed):
    r=np.random.default_rng(seed); t=np.zeros_like(x); a=1.; tot=0
    for i in range(7):
        n=r.random((64,64)); u,v=x*s+r.random()*64,y*s+r.random()*64; iu,iv=np.floor(u).astype(int),np.floor(v).astype(int); fu,fv=u-iu,v-iv; fu=fu*fu*(3-2*fu); fv=fv*fv*(3-2*fv); k=lambda a_,b_:n[a_%64,b_%64]
        t+=a*((k(iu,iv)*(1-fu)+k(iu+1,iv)*fu)*(1-fv)+(k(iu,iv+1)*(1-fu)+k(iu+1,iv+1)*fu)*fv); tot+=a; a*=.52; s*=2.03
    return t/tot
def karaM(ad,olc,sis,yesil=.5,parlak=1.):
    m=mat(ad,rough=.95); b=m.node_tree.nodes['Principled BSDF']; b.inputs['Specular IOR Level'].default_value=.1; t=img(m,'rock_face_03_d.jpg',olc); t2=img(m,'aerial_grass_rock_d.jpg',olc*.8); g=nd(m,'ShaderNodeNewGeometry'); sp=nd(m,'ShaderNodeSeparateXYZ'); bag(m,g.outputs['Normal'],sp.inputs[0]); n=nd(m,'ShaderNodeTexNoise',_Scale=olc*1.3,_Detail=6.); bag(m,g.outputs['Position'],n.inputs['Vector']); a=nd(m,'ShaderNodeMath',operation='ADD'); bag(m,sp.outputs['Z'],a.inputs[0]); bag(m,n.outputs['Fac'],a.inputs[1]); r=nd(m,'ShaderNodeMapRange'); r.inputs['From Min'].default_value=1.42-yesil*.5; r.inputs['From Max'].default_value=1.56-yesil*.5; bag(m,a.outputs[0],r.inputs['Value'])
    k=nd(m,'ShaderNodeMix',data_type='RGBA',blend_type='MULTIPLY'); k.inputs['Factor'].default_value=1; bag(m,t.outputs['Color'],k.inputs['A']); k.inputs['B'].default_value=(1.75*parlak,1.66*parlak,1.50*parlak,1); y=nd(m,'ShaderNodeMix',data_type='RGBA',blend_type='MULTIPLY'); y.inputs['Factor'].default_value=1; bag(m,t2.outputs['Color'],y.inputs['A']); y.inputs['B'].default_value=(.85*parlak,1.25*parlak,.42*parlak,1)
    x=nd(m,'ShaderNodeMix',data_type='RGBA'); bag(m,r.outputs[0],x.inputs['Factor']); bag(m,k.outputs['Result'],x.inputs['A']); bag(m,y.outputs['Result'],x.inputs['B']); h=nd(m,'ShaderNodeMix',data_type='RGBA'); h.inputs['Factor'].default_value=sis; bag(m,x.outputs['Result'],h.inputs['A']); h.inputs['B'].default_value=(.035,.085,.13,1); bag(m,h.outputs['Result'],b.inputs['Base Color']); bp=nd(m,'ShaderNodeBump',_Strength=.6,_Distance=.3/olc*.12); bw=nd(m,'ShaderNodeRGBToBW'); bag(m,t.outputs['Color'],bw.inputs['Color']); bag(m,bw.outputs['Val'],bp.inputs['Height']); bag(m,bp.outputs['Normal'],b.inputs['Normal']); return m
def yukle(ad):
    e=set(bpy.data.objects); bpy.ops.import_scene.gltf(filepath=K+ad+'/'+ad+'.gltf'); L=[o for o in set(bpy.data.objects)-e]; r=[]
    for o in L:
        if o.type=='MESH':
            me=o.data; me.transform(o.matrix_world.to_3x3().to_4x4()); r.append(me)
    for o in L: bpy.data.objects.remove(o)
    return sorted(r,key=lambda m:m.name)
AG=yukle('island_tree_02'); CL=yukle('shrub_02'); KY=yukle('namaqualand_boulder_02')+yukle('namaqualand_boulder_04')+yukle('rock_moss_set_01')
for me in KY:
    z=min(v.co.z for v in me.vertices)
for m in bpy.data.materials: # yapraklar güneşte daha canlı yeşil
    if 'leaves' in m.name or 'shrub' in m.name:
        b=m.node_tree.nodes.get('Principled BSDF'); L=b.inputs['Base Color'].links
        if L: k=nd(m,'ShaderNodeMix',data_type='RGBA',blend_type='MULTIPLY'); k.inputs['Factor'].default_value=1; s=L[0].from_socket; bag(m,s,k.inputs['A']); k.inputs['B'].default_value=(1.95,2.6,.75,1); bag(m,k.outputs['Result'],b.inputs['Base Color'])
    if 'boulder' in m.name or 'rock_moss' in m.name:
        b=m.node_tree.nodes.get('Principled BSDF'); L=b.inputs['Base Color'].links
        if L: k=nd(m,'ShaderNodeMix',data_type='RGBA',blend_type='MULTIPLY'); k.inputs['Factor'].default_value=1; s=L[0].from_socket; bag(m,s,k.inputs['A']); k.inputs['B'].default_value=(1.75,1.68,1.5,1); bag(m,k.outputs['Result'],b.inputs['Base Color'])
def koy(me,p,s,don=None,dz=0):
    o=bpy.data.objects.new('i',me); o.location=(p[0],p[1],p[2]+dz); o.scale=(s*rnd.uniform(.85,1.15),s*rnd.uniform(.85,1.15),s*rnd.uniform(.85,1.15)); o.rotation_euler=(rnd.uniform(-.12,.12),rnd.uniform(-.12,.12),rnd.uniform(0,6.28) if don is None else don); col.objects.link(o); return o
def kara(ad,cx,cy,rx,ry,h,m,seed,N=220,gs=None,agac=0,agb=1.,cali=0,kaya=0,sert=.8,ucg=1.,kos=None):
    xs=np.linspace(-1.25,1.25,N); X,Y=np.meshgrid(xs,xs,indexing='ij'); gx,gy=cx+X*rx,cy+Y*ry; gs=gs or 3./max(rx,ry); n=gur(gx,gy,gs,seed); n2=1-np.abs(2*gur(gx,gy,gs*2.6,seed+1)-1); r=np.sqrt(X*X+Y*Y)*(1+.55*(n-.5)*2); f=np.clip(1-r,-.4,1); e=np.sign(f)*np.abs(f)**sert; z=SZ+h*(e*(.55+.9*n)*ucg+.16*(n2-.6)*np.clip(f*6,0,1))
    V=np.stack([gx,gy,z],-1).reshape(-1,3); I=np.arange(N*N).reshape(N,N); FF=np.stack([I[:-1,:-1],I[1:,:-1],I[1:,1:],I[:-1,1:]],-1).reshape(-1,4); o=ag(ad,V.tolist(),FF.tolist(),m,True); r_=np.random.default_rng(seed+9)
    def yerler(k,mn,mx,egm):
        L=[]; d=0; dzx=np.gradient(z,axis=0)/(2.5*rx/N); dzy=np.gradient(z,axis=1)/(2.5*ry/N); eg=np.hypot(dzx,dzy)
        while len(L)<k and d<k*40:
            d+=1; i,j=r_.integers(2,N-2,2)
            if mn*h<z[i,j]-SZ<mx*h*2 and eg[i,j]<egm and (kos is None or kos(gx[i,j],gy[i,j])): L.append((gx[i,j],gy[i,j],z[i,j]))
        return L
    for p in yerler(agac,.16,1,1.5): koy(rnd.choice(AG),p,agb*rnd.uniform(.7,1.35),dz=-.1*agb)
    for p in yerler(cali,.10,1,2.2): koy(rnd.choice(CL),p,agb*rnd.uniform(.9,1.9),dz=-.1*agb)
    for p in yerler(kaya,-.03,.35,9): koy(rnd.choice(KY),p,agb*rnd.uniform(.5,1.7),dz=-.25*agb)
    return o
def su(X,Y): D=(H0-SZ)*F/(Y-CY); return (X-CX)/F*D,D  # su çizgisi Y'de olan nokta
m0=karaM('kara0',.16,.03,.55); m1=karaM('kara1',.10,.06,.8); m2=karaM('kara2',.03,.30,.7); m3=karaM('kara3',.0045,.66,1.2,.30)
x,y=su(-40,385); kara('burunA',x-9,y+3,17,17,11,m0,3,300,agac=75,agb=.62,cali=90,kaya=170,sert=.62)          # soldaki yakın burun
x,y=su(20,330); kara('burunB',x-20,y+18,46,30,21,m1,8,300,agac=230,agb=1.15,cali=120,kaya=200,sert=.72)
x,y=su(135,283); kara('burunC',x-60,y+60,130,90,24,m2,12,220,agac=160,agb=2.4,cali=0,kaya=60,sert=.8)
x,y=su(552,320); kara('adacik',x,y+4,9,7,6.5,m1,21,160,agac=6,agb=.8,cali=30,kaya=60,sert=.6)
x,y=su(945,283); kara('ada',x,y+30,40,36,23,m1,33,240,agac=170,agb=2.0,cali=120,kaya=90,sert=.75)               # ortadaki ada
x,y=su(1000,265.6); kara('dagA',x-100,y+500,460,380,62,m3,41,240,sert=.8,agac=0)
kara('dagB',(1290-CX)/F*1700,2050,470,330,105,m3,47,260,sert=.75); kara('dagC',(850-CX)/F*2100,2500,560,300,70,m3,52,200,sert=.8); kara('dagD',(1700-CX)/F*1500,1900,420,300,120,m3,58,200)
x,y=su(1850,420); kara('sagburun',x+18,y+16,27,24,17,m0,61,280,agac=130,agb=.9,cali=110,kaya=200,sert=.6)
for X,Y,D,s,k in ((30,455,12.6,.62,2),(70,462,12.2,.5,1),(-30,430,13.5,.8,0),(520,440,13.2,.46,2),(556,425,13.6,.55,0),(585,455,12.6,.36,1),(1385,345,14,.30,1),(1800,372,14.5,.6,0),(1860,360,15,.7,2),(1755,380,14,.4,1)):
    p=P(X,Y,D); s*=.30; koy(AG[0],p,s,dz=-2.0*s)
    for j in range(2): koy(AG[0],p+Vector((rnd.uniform(-.3,.3),rnd.uniform(0,.5),0)),s*.8,dz=-2.1*s)
# yelkenli ve uzak tekneler
mY=mat('yelken',(.9,.9,.88),.7,emi=(.8,.85,.9),guc=.25); mT=mat('tekne',(.75,.74,.7),.4)
def yelkenli(X,Y,h):
    x,y=su(X,Y); k=h/3.4; p=Vector((x,y,SZ)); g=lambda a,b_,c=0:p+Vector((a*k,c*k,b_*k)); prizma('gov',[g(-1.05,.32),g(-.85,0),g(.8,0),g(1.25,.36)],(0,.7*k,0),mT,0); ag('yl',[g(.10,.45,.3),g(-1.0,.55,.3),g(.06,3.4,.3)],[(0,1,2)],mY); ag('yl',[g(.22,.5,.3),g(1.1,.45,.3),g(.2,2.9,.3)],[(0,1,2)],mY); kiris('dr',g(.15,.3,.33),g(.15,3.5,.33),.05*k,.05*k,mT,(0,1,0),0)
yelkenli(899,333,3.9); yelkenli(350,300,2.4); yelkenli(690,286,3.5)
# ---------- ışık
w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; T=w.node_tree; bgn=T.nodes['Background']; tc=T.nodes.new('ShaderNodeTexCoord'); mp=T.nodes.new('ShaderNodeMapping'); mp.inputs['Rotation'].default_value=(math.radians(2.5),0,math.radians(AZ)); en=T.nodes.new('ShaderNodeTexEnvironment'); en.image=bpy.data.images.load(K+'gok.jpg'); T.links.new(tc.outputs['Generated'],mp.inputs[0]); T.links.new(mp.outputs[0],en.inputs[0])
hs=T.nodes.new('ShaderNodeHueSaturation'); hs.inputs['Saturation'].default_value=1.4; hs.inputs['Hue'].default_value=.470; hs.inputs['Value'].default_value=1.0; T.links.new(en.outputs[0],hs.inputs['Color']); T.links.new(hs.outputs[0],bgn.inputs['Color']); lp=T.nodes.new('ShaderNodeLightPath'); v=T.nodes.new('ShaderNodeMapRange'); v.inputs['To Min'].default_value=1.7; v.inputs['To Max'].default_value=1.15; T.links.new(lp.outputs['Is Camera Ray'],v.inputs['Value']); T.links.new(v.outputs[0],bgn.inputs['Strength'])
# kameranın gördüğü gök: açık mavi geçiş + ufka yakın küme bulutlar
def tn(t,**k):
    n=T.nodes.new(t)
    for a,v_ in k.items():
        if a.startswith('_'): n.inputs[a[1:].replace('_',' ')].default_value=v_
        else: setattr(n,a,v_)
    return n
def tb(a,b_): T.links.new(a,b_)
sz=tn('ShaderNodeSeparateXYZ'); tb(tc.outputs['Generated'],sz.inputs[0]); gr=tn('ShaderNodeValToRGB'); e=gr.color_ramp.elements; e[0].position=0; e[0].color=(.42,.70,.93,1); e[1].position=.34; e[1].color=(.018,.12,.46,1); q=e.new(.05); q.color=(.27,.58,.90,1); q=e.new(.14); q.color=(.085,.34,.76,1); tb(sz.outputs['Z'],gr.inputs['Fac'])
mm_=tn('ShaderNodeMapping'); mm_.inputs['Scale'].default_value=(5.5,5.5,17); mm_.inputs['Location'].default_value=(float(os.environ.get('BX','3.1')),1.7,.35); tb(tc.outputs['Generated'],mm_.inputs[0]); nb=tn('ShaderNodeTexNoise',_Scale=1.35,_Detail=9.,_Roughness=.60); tb(mm_.outputs[0],nb.inputs['Vector'])
zf=tn('ShaderNodeValToRGB'); e=zf.color_ramp.elements; e[0].position=0; e[0].color=(.02,)*3+(1,); e[1].position=.30; e[1].color=(-.0,)*3+(1,); q=e.new(.045); q.color=(.10,)*3+(1,); q=e.new(.12); q.color=(.05,)*3+(1,); tb(sz.outputs['Z'],zf.inputs['Fac'])
sm=tn('ShaderNodeMath',operation='ADD'); tb(nb.outputs['Fac'],sm.inputs[0]); tb(zf.outputs['Color'],sm.inputs[1]); br=tn('ShaderNodeMapRange'); br.interpolation_type='SMOOTHSTEP'; br.inputs['From Min'].default_value=.60; br.inputs['From Max'].default_value=.735; br.inputs['To Max'].default_value=.93; tb(sm.outputs[0],br.inputs['Value'])
bc=tn('ShaderNodeMix',data_type='RGBA'); bc.inputs['A'].default_value=(.66,.78,.90,1); bc.inputs['B'].default_value=(1.05,1.03,.99,1); tb(br.outputs['Result'],bc.inputs['Factor']); go=tn('ShaderNodeMix',data_type='RGBA'); tb(br.outputs['Result'],go.inputs['Factor']); tb(gr.outputs['Color'],go.inputs['A']); tb(bc.outputs['Result'],go.inputs['B'])
bg2=tn('ShaderNodeBackground'); tb(go.outputs['Result'],bg2.inputs['Color']); bg2.inputs['Strength'].default_value=1.25; mxs=tn('ShaderNodeMixShader'); tb(lp.outputs['Is Camera Ray'],mxs.inputs[0]); tb(bgn.outputs[0],mxs.inputs[1]); tb(bg2.outputs[0],mxs.inputs[2]); tb(mxs.outputs[0],T.nodes['World Output'].inputs['Surface'])
def gunes(yon,guc,renk,ac=.7): l=bpy.data.lights.new('g','SUN'); l.energy=guc; l.color=renk; l.angle=math.radians(ac); o=bpy.data.objects.new('g',l); o.rotation_euler=Vector(yon).to_track_quat('Z','Y').to_euler(); col.objects.link(o); return o
gunes((.80,.34,.50),8.5,(1,.88,.70),1.2)
# manzara için önden ikinci güneş: yalnız dışarıyı aydınlatır (garajın kendisi hariç)
g2=gunes((.55,-.62,.62),4.6,(1,.95,.85)); dis=bpy.data.collections.new('dis'); 
for o in list(col.objects):
    if o.name.split('.')[0] in ('burunA','burunB','burunC','adacik','ada','dagA','dagB','dagC','dagD','sagburun','i','yl','gov','deniz'): dis.objects.link(o)
g2.light_linking.receiver_collection=dis; g2.light_linking.blocker_collection=dis
def alan(p,hedef,en,boy,guc,renk): l=bpy.data.lights.new('a','AREA'); l.shape='RECTANGLE'; l.size=en; l.size_y=boy; l.energy=guc; l.color=renk; o=bpy.data.objects.new('a',l); o.location=p; o.rotation_euler=(Vector(p)-Vector(hedef)).to_track_quat('Z','Y').to_euler(); o.visible_camera=False; o.visible_glossy=False; col.objects.link(o)
alan((-.5,-3.5,3.2),(0.6,9,.9),7,3,230,(1,.95,.88))
# yerdeki uzun gölgeler: görünmeyen dikmeler
def golge(x,y,en,h,tilt=0): o=kiris('gl',(x,y,0),(x+tilt,y,h),en,.3,mB,(0,1,0),0); o.visible_camera=o.visible_diffuse=o.visible_glossy=False
for x,y,en in ((2.2,2.75,.55),(3.6,4.55,.35),(5.2,7.1,.9),(4.6,1.0,.8),(7.4,5.3,1.1)): golge(x,y,en,7,.5)
# ---------- kamera ve çizim
c=bpy.data.cameras.new('k'); c.sensor_width=36; c.lens=F/(X1-X0)*36; c.shift_y=(CY-(Y0+Y1)/2)/(X1-X0); c.shift_x=((X0+X1)/2-CX)/(X1-X0); c.clip_end=20000; c.clip_start=.05; o=bpy.data.objects.new('k',c); o.location=(0,0,H0); o.rotation_euler=(math.pi/2,0,0); col.objects.link(o); sc.camera=o
r=sc.render; r.engine='CYCLES'; r.resolution_x=EN; r.resolution_y=round(EN*(Y1-Y0)/(X1-X0)); r.resolution_percentage=100; y=sc.cycles; y.samples=SPP; y.use_adaptive_sampling=True; y.adaptive_threshold=.02; y.use_denoising=True; y.denoiser='OPENIMAGEDENOISE'; y.max_bounces=6; y.diffuse_bounces=3; y.glossy_bounces=3; y.transparent_max_bounces=12; y.sample_clamp_indirect=6; y.caustics_reflective=False; y.caustics_refractive=False
sc.view_settings.view_transform='AgX'; sc.view_settings.look='AgX - Punchy'; sc.view_settings.exposure=.85
r.image_settings.file_format='PNG'; r.filepath=OUT; r.threads_mode='FIXED'; r.threads=4
if len(sys.argv)>4: bpy.ops.wm.save_as_mainfile(filepath=sys.argv[4])
if os.environ.get('ONIZ')!='yok': bpy.ops.render.render(write_still=True)
# dev kolon tavanın önünde görünür: tavan gizli ikinci çizim + kolon maskesi
for o in KATKI: o.visible_camera=False
r.use_border=True; r.use_crop_to_border=False; r.border_min_x,r.border_max_x,r.border_min_y,r.border_max_y=(60-X0)/(X1-X0),(700-X0)/(X1-X0),1-(200-Y0)/(Y1-Y0),1.
r.filepath=OUT.replace('.png','_k.png'); bpy.ops.render.render(write_still=True)
for o in col.objects:
    if o.type=='MESH' and o.name.split('.')[0]!='egik': o.hide_render=True
    elif o.type=='LIGHT': o.hide_render=True
w.node_tree.nodes.clear(); mm=mat('mask',(0,0,0),1,emi=(1,1,1),guc=1); sc.view_layers[0].material_override=mm; y.samples=24; y.use_denoising=False; sc.view_settings.view_transform='Raw'; sc.view_settings.look='None'; sc.view_settings.exposure=0; r.filepath=OUT.replace('.png','_m.png'); bpy.ops.render.render(write_still=True)
