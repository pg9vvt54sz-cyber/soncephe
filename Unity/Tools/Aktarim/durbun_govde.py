import warnings; warnings.simplefilter('ignore'); import numpy as np, bpy, bmesh, sys, math, os, random
from mathutils import Matrix, Vector
# Dürbün gövdeleri: göz merceğinden bakış. Birim: cam yarıçapı = 1; z: bakış yönü (ileri +). argümanlar: çıktı klasörü, tür…
C=sys.argv[1]; os.makedirs(C,exist_ok=True); TUR=sys.argv[2:] or ['x3','x4','x6','x8']; N=int(os.environ.get('BOY','1408')); ORN=int(os.environ.get('ORN','48')); YARI=1.62
def mal(ad,renk,metal,puruz,tirtik=0,isi=0):
    m=bpy.data.materials.new(ad); m.use_nodes=True; n=m.node_tree; b=n.nodes['Principled BSDF']; b.inputs['Base Color'].default_value=(*renk,1); b.inputs['Metallic'].default_value=metal; b.inputs['Roughness'].default_value=puruz
    if isi: b.inputs['Emission Color'].default_value=(*renk,1); b.inputs['Emission Strength'].default_value=isi
    else:
        t=n.nodes.new('ShaderNodeTexNoise'); t.inputs['Scale'].default_value=38; t.inputs['Detail'].default_value=6; k=n.nodes.new('ShaderNodeBump'); k.inputs['Strength'].default_value=.10+tirtik; k.inputs['Distance'].default_value=.01; n.links.new(t.outputs['Fac'],k.inputs['Height']); n.links.new(k.outputs['Normal'],b.inputs['Normal'])
        t2=n.nodes.new('ShaderNodeTexNoise'); t2.inputs['Scale'].default_value=5; r=n.nodes.new('ShaderNodeMapRange'); r.inputs[3].default_value=puruz-.07; r.inputs[4].default_value=puruz+.10; n.links.new(t2.outputs['Fac'],r.inputs[0]); n.links.new(r.outputs[0],b.inputs['Roughness'])
    return m
def nes(ad,bm,m,duz=True):
    k=bpy.data.meshes.new(ad); bmesh.ops.recalc_face_normals(bm,faces=bm.faces); bm.to_mesh(k); bm.free(); o=bpy.data.objects.new(ad,k); S.collection.objects.link(o); k.materials.append(m)
    if duz:
        k.polygons.foreach_set('use_smooth',[True]*len(k.polygons)); k.update()
        e=o.modifiers.new('e','EDGE_SPLIT'); e.split_angle=math.radians(40)
    return o
# ekseni z olan dönel cisim; P: (yarıçap, z)
def torna(ad,P,m,n=160,kapali=False):
    bm=bmesh.new(); H=[[bm.verts.new((r*math.cos(a*2*math.pi/n),r*math.sin(a*2*math.pi/n),z)) for a in range(n)] for r,z in P]
    for i in range(len(P)-1+(1 if kapali else 0)):
        A,B=H[i],H[(i+1)%len(P)]
        for a in range(n): bm.faces.new((A[a],A[(a+1)%n],B[(a+1)%n],B[a]))
    return nes(ad,bm,m)
# tırtıklı halka: dışı dişli
def tirtil(ad,r0,r1,z0,z1,dis,m,pah=.02,der=.03):
    n=dis*4; bm=bmesh.new(); H=[]
    for (k,z) in ((0,z0),(1,z0+pah),(1,z1-pah),(0,z1)):
        H.append([bm.verts.new(((r1-(pah if k==0 else 0)-(der if (a%4) in (0,3) else 0))*math.cos(a*2*math.pi/n),(r1-(pah if k==0 else 0)-(der if (a%4) in (0,3) else 0))*math.sin(a*2*math.pi/n),z)) for a in range(n)])
    I=[[bm.verts.new((r0*math.cos(a*2*math.pi/n),r0*math.sin(a*2*math.pi/n),z)) for a in range(n)] for z in (z1,z0)]; H+=I
    for i in range(len(H)):
        A,B=H[i],H[(i+1)%len(H)]
        for a in range(n): bm.faces.new((A[a],A[(a+1)%n],B[(a+1)%n],B[a]))
    return nes(ad,bm,m,True)
def kutu(ad,x,y,z,w,h,d,m,pah=.05,don=0):
    bm=bmesh.new(); bmesh.ops.create_cube(bm,size=1); bmesh.ops.scale(bm,vec=(w,h,d),verts=bm.verts); bmesh.ops.bevel(bm,geom=bm.edges[:],offset=pah,segments=3,profile=.5,affect='EDGES'); o=nes(ad,bm,m); o.matrix_world=Matrix.Translation((x,y,z))@Matrix.Rotation(don,4,'Z'); return o
def yatir(o,x,y,z,ek): # ekseni z olan parçayı 'ek' yönüne çevirip taşır
    o.matrix_world=Matrix.Translation((x,y,z))@Vector((0,0,1)).rotation_difference(Vector(ek)).to_matrix().to_4x4(); return o
def vida(x,y,z,r,ek,m,m2):
    yatir(torna('v',[(0.0001,.05),(r*.8,.05),(r,.03),(r,0)],m,40),x,y,z,ek); bm=bmesh.new(); bmesh.ops.create_cone(bm,cap_ends=True,segments=6,radius1=r*.48,radius2=r*.48,depth=.03); o=nes('a',bm,m2,False); yatir(o,x+ek[0]*.045,y+ek[1]*.045,z+ek[2]*.045,ek)
def kule(x,y,z,ek,r,b,govde,tir,dis=46): # ayar topuzu: taban, tırtıklı kapak, üst yüz
    yatir(torna('kt',[(r*.78,0),(r*.78,b*.34),(r*.86,b*.36),(r*.86,b*.44)],govde,96),x,y,z,ek); yatir(tirtil('kk',.01,r,b*.44,b,dis,tir,.025,.022),x,y,z,ek); yatir(torna('ku',[(.0001,b+.004),(r*.70,b+.004),(r*.74,b-.004)],govde,96),x,y,z,ek)
def kur(t):
    global S
    bpy.ops.wm.read_factory_settings(use_empty=True); S=bpy.context.scene; random.seed(4)
    siyah=mal('siyah',(.040,.042,.047),.60,.40); kaucuk=mal('kaucuk',(.020,.020,.022),0,.62,.18); tir=mal('tir',(.055,.057,.063),.65,.36); ic=mal('ic',(.004,.004,.005),0,.9); gri=mal('gri',(.075,.078,.085),.9,.30); yazi=mal('yazi',(.62,.62,.60),0,.6); kizil=mal('kizil',(.9,.05,.02),0,.4,0,1.6)
    # göz merceği halkası: kauçuk lastik, parlak ince bilezik, iç boru
    g=dict(x3=.20,x4=.21,x6=.165,x8=.15)[t]; d=1+g
    torna('lastik',[(1.0,.06),(1.004,.0),(1.02,-.035),(1+g*.45,-.06),(d-.03,-.045),(d,-.005),(d+.004,.10),(d-.012,.13),(d-.012,.17),(d+.004,.20),(d+.002,.42)],kaucuk,200)
    torna('bilezik',[(1.0,.055),(.992,.065),(.985,.11),(.985,.16)],gri,200); torna('boru',[(.985,.16),(.975,.5),(.97,1.4),(.98,2.2)],ic,120)
    if t in('x6','x8'):
        torna('g1',[(d+.002,.42),(d+.02,.45),(d+.02,.60),(d-.02,.64),(d-.02,.78)],siyah,200); tirtil('buyutme',.99,d+.085,.78,1.16,84 if t=='x8' else 72,tir,.02,.024)
        # büyütme halkasının kolu ve çizgileri
        a=math.radians(62 if t=='x8' else 118); kutu('kol',math.cos(a)*(d+.12),math.sin(a)*(d+.12),.97,.30,.11,.20,siyah,.03,a)
        for i in range(9): q=math.radians(200+i*13); kutu('c',math.cos(q)*(d+.021),math.sin(q)*(d+.021),.53,.006,.016,.10 if i%2==0 else .06,yazi,.002,q)
        torna('g2',[(d+.0,1.16),(d-.05,1.30),(.99,1.55),(.80,1.75),(.80,3.2)],siyah,160)
        r=.40 if t=='x8' else .36; z=3.0; h=.80
        for ek,x,y in (((0,1,0),0,h),((1,0,0),h,0),((-1,0,0),-h,0)):
            if t=='x6' and ek[0]<0: continue
            kule(x*1.0,y*1.0,z,ek,r*(1.12 if ek[1] else 1),(1.62 if ek[1] else 1.34)*(1.02 if t=='x8' else .94),siyah,tir,52)
        kutu('kulegovde',0,0,z,1.72,1.72,.95,siyah,.10)
        # objektif tarafı ve kundak bağlantısı
        torna('obj',[(.80,3.6),(.85,4.2),(1.35,5.2),(1.62,5.4),(1.62,7.2),(1.5,7.25)],siyah,160)
        for z in (2.05,4.3):
            kutu('ay',0,-1.35,z,1.25,1.5,.42,siyah,.06); tirtil('hlk',.80,1.10,z-.21,z+.21,24,siyah,.03,.0)
            for x in (-.98,.98): vida(x,-.02,z-.0,.13,(0,0,-1),gri,ic)
        kutu('ray',0,-2.15,3.2,1.5,.5,5.5,siyah,.07)
        for x in (-.74,.74): vida(x*.72,-1.55,1.83,.11,(0,0,-1),gri,ic)
    else:
        # kompakt dürbün: köşeli gövde, üstte fiber çubuk (4x) ya da kapak (3x), altta kıskaç
        torna('g1',[(d+.002,.42),(d-.03,.46),(d-.03,.58),(d+.03,.62),(d+.03,.86)],siyah,200); w=2.62 if t=='x4' else 2.50
        kutu('govde',0,.02,2.0,w,w*.98,2.3,siyah,.30); kutu('ust',0,w*.49,2.1,1.15 if t=='x4' else 1.35,.46,2.0,siyah,.10)
        if t=='x4':
            o=torna('fiber',[(.0001,0),(.085,0),(.10,.02),(.10,1.7)],kizil,40); o.location=(0,w*.49+.27,1.05); kutu('yuva1',0,w*.49+.24,1.28,.46,.24,.14,siyah,.05); kutu('yuva2',0,w*.49+.24,2.6,.46,.24,.14,siyah,.05)
            kule(w*.49,.10,1.9,(1,0,0),.30,.42,siyah,tir,34)
        else:
            kule(0,w*.49+.15,1.9,(0,1,0),.34,.46,siyah,tir,36); kule(w*.49,.0,1.9,(1,0,0),.33,.40,siyah,tir,36); kutu('pil',-w*.49-.10,.0,2.0,.34,.95,1.25,siyah,.09)
        for x in (-1,1):
            for y in (-1,1): vida(x*w*.40,y*w*.385,.86,.10,(0,0,-1),gri,ic)
        kutu('ayak',0,-w*.60,2.0,1.35,.80,1.9,siyah,.08); kutu('kiskac',0,-w*.60-.55,2.0,2.15,.46,1.7,siyah,.08); vida(-.72,-w*.60-.55,1.15,.15,(0,0,-1),gri,ic); vida(.72,-w*.60-.55,1.15,.15,(0,0,-1),gri,ic)
    W=bpy.data.worlds.new('w'); S.world=W; W.use_nodes=True; W.node_tree.nodes['Background'].inputs[0].default_value=(.55,.68,.85,1); W.node_tree.nodes['Background'].inputs[1].default_value=.26
    def alan(yer,bak,boy,g,re):
        l=bpy.data.lights.new('l','AREA'); l.energy=g; l.size=boy[0]; l.shape='RECTANGLE'; l.size_y=boy[1]; l.color=re; o=bpy.data.objects.new('l',l); o.location=yer; o.rotation_mode='QUATERNION'; o.rotation_quaternion=(Vector(bak)-Vector(yer)).to_track_quat('-Z','Y'); S.collection.objects.link(o)
    alan((-2.4,5.2,-2.6),(0,.3,.8),(5,1.6),620,(.80,.90,1)); alan((4.6,1.8,-2.2),(0,0,.8),(1.2,4),210,(1,.90,.78)); alan((-5,-1.6,-1.5),(0,0,1),(1,3),110,(.75,.85,1))
    cam=bpy.data.cameras.new('c'); c=bpy.data.objects.new('c',cam); S.collection.objects.link(c); S.camera=c; U=7.0; c.location=(0,0,-U); c.rotation_euler=(math.pi,0,0); cam.sensor_width=36; cam.lens=36*U/(2*YARI); cam.dof.use_dof=True; cam.dof.focus_distance=U+.05; cam.dof.aperture_fstop=.9
    S.render.engine='CYCLES'; S.cycles.samples=ORN; S.cycles.use_denoising=True; S.cycles.denoiser='OPENIMAGEDENOISE'; S.render.film_transparent=True; S.view_settings.view_transform='Standard'; S.render.resolution_x=S.render.resolution_y=N; S.render.image_settings.file_format='PNG'; S.render.image_settings.color_mode='RGBA'; S.render.filepath=f'{C}/{t}.png'; bpy.ops.render.render(write_still=True); son(S.render.filepath)
def son(y): # dikey çevir (kamera baş aşağı), camın içini boşalt
    im=bpy.data.images.load(y); W,H=im.size; a=np.array(im.pixels[:],dtype='f').reshape(H,W,4)[::-1].copy(); g=(np.arange(W)+.5)/W*2-1; X,Y=np.meshgrid(g,g); R=np.hypot(X,Y)*YARI; k=np.clip((R-.985)*W/(2*YARI)+.5,0,1); a[:,:,3]*=k
    o=bpy.data.images.new('s',W,H,alpha=True); o.alpha_mode='STRAIGHT'; o.pixels=a.ravel(); o.filepath_raw=y; o.file_format='PNG'; o.save()
for t in TUR: kur(t)
