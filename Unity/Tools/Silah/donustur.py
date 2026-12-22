# Ücretsiz silah modellerini oyun standardına çevirir: namlu -Y (glTF +Z), yukarı +Z, gerçek boy (m), PBR, köşe AO, ayrı şarjör
# kullanım: python donustur.py -- <kaynak kökü> <çıktı> <ad>
import bpy,sys,os,math,mathutils,bmesh
K,OUT,AD=sys.argv[-3:]; V=mathutils.Vector; R=mathutils.Matrix.Rotation; HERE=os.path.dirname(os.path.abspath(__file__))
bpy.ops.wm.read_factory_settings(use_empty=True)
def tex(p,nc=False):
    i=bpy.data.images.load(p); 
    if nc: i.colorspace_settings.name='Non-Color'
    return i
def mat(ad,c=None,orm=None,nor=None,rough=.5,metal=0):
    m=bpy.data.materials.new(ad); m.use_nodes=True; nt=m.node_tree; b=nt.nodes['Principled BSDF']; b.inputs['Roughness'].default_value=rough; b.inputs['Metallic'].default_value=metal
    if c: t=nt.nodes.new('ShaderNodeTexImage'); t.image=c; nt.links.new(t.outputs[0],b.inputs['Base Color'])
    if orm: t=nt.nodes.new('ShaderNodeTexImage'); t.image=orm; s=nt.nodes.new('ShaderNodeSeparateColor'); nt.links.new(t.outputs[0],s.inputs[0]); nt.links.new(s.outputs[1],b.inputs['Roughness']); nt.links.new(s.outputs[2],b.inputs['Metallic'])
    if nor: t=nt.nodes.new('ShaderNodeTexImage'); t.image=nor; n=nt.nodes.new('ShaderNodeNormalMap'); nt.links.new(t.outputs[0],n.inputs['Color']); nt.links.new(n.outputs[0],b.inputs['Normal'])
    return m
def hazir(ad): return mat(ad,tex(f'{HERE}/dok/{ad}_c.png'),tex(f'{HERE}/dok/{ad}_orm.png',True))
def tek(obs):
    dg=bpy.context.evaluated_depsgraph_get(); bm=bmesh.new(); 
    for o in obs:
        me=bpy.data.meshes.new_from_object(o.evaluated_get(dg)); me.transform(o.matrix_world)
        if o.matrix_world.determinant()<0: me.flip_normals()
        bm.from_mesh(me)
    me=bpy.data.meshes.new(AD); bm.to_mesh(me); bm.free(); return me
def kutu_uv(me,s):
    uv=(me.uv_layers.active or me.uv_layers.new(name='UVMap')).data
    for p in me.polygons:
        n=p.normal; a=max(range(3),key=lambda i:abs(n[i]))
        for li in p.loop_indices:
            c=me.vertices[me.loops[li].vertex_index].co; uv[li].uv=((c.y*s,c.z*s) if a==0 else (c.y*s,c.x*s) if a==2 else (c.x*s,c.z*s))
def yumusat(me,ac=35):
    for p in me.polygons: p.use_smooth=True
    bm=bmesh.new(); bm.from_mesh(me)
    for e in bm.edges: e.smooth=len(e.link_faces)==2 and e.calc_face_angle(0)<math.radians(ac)
    bm.to_mesh(me); bm.free()
def ada(me,sec):  # bağlı parçalardan koşula uyanların köşe kümesi
    bm=bmesh.new(); bm.from_mesh(me); bm.verts.ensure_lookup_table(); g=set(); out=set()
    for v in bm.verts:
        if v.index in g: continue
        st=[v]; c=[]; g.add(v.index)
        while st:
            x=st.pop(); c.append(x)
            for e in x.link_edges:
                y=e.other_vert(x)
                if y.index not in g: g.add(y.index); st.append(y)
        lo=V([min(x.co[i] for x in c) for i in range(3)]); hi=V([max(x.co[i] for x in c) for i in range(3)])
        if sec(lo,hi,len(c)): out|={x.index for x in c}
    bm.free(); return out
def ayir(me,sec):  # koşula uyan bağlı parçaları ayrı ağa taşır
    g=ada(me,sec); y=me.copy(); bm=bmesh.new(); bm.from_mesh(y); bmesh.ops.delete(bm,geom=[v for v in bm.verts if v.index not in g],context='VERTS'); bm.to_mesh(y); bm.free()
    bm=bmesh.new(); bm.from_mesh(me); bmesh.ops.delete(bm,geom=[v for v in bm.verts if v.index in g],context='VERTS'); bm.to_mesh(me); bm.free(); print('AYRILDI',len(y.polygons)); return y
S=bpy.context.scene; pom=None
if AD=='KSR29':
    bpy.ops.wm.open_mainfile(filepath=K+'/ksr/ksr-29.blend',load_ui=False,use_scripts=False); S=bpy.context.scene
    ob={n:bpy.data.objects[n] for n in('Cube','Cube.001','Cube.003','Cube.004')}
    T=R(-math.pi/2,4,'Z')@mathutils.Matrix.Scale(1.15/9.793,4)
    parts={k:tek([o]) for k,o in ob.items()}; bm=bmesh.new(); mats=[hazir('celik'),hazir('haki'),hazir('polimer')]
    # sehpa: ayak bağlantısından öne katlanır
    b=parts['Cube.001']; top=max(v.co.z for v in b.vertices); px=sum(v.co.x for v in b.vertices if v.co.z>top-.25)/max(1,sum(1 for v in b.vertices if v.co.z>top-.25))
    piv=V((px,0,top-.12)); M=mathutils.Matrix.Translation(piv)@R(math.radians(-86),4,'Y')@mathutils.Matrix.Translation(-piv)
    for v in b.vertices: v.co=M@(V((v.co.x,v.co.y*(.42 if v.co.z<top-.3 else .8),v.co.z)))
    def boya(me,f):
        me.materials.clear(); [me.materials.append(m) for m in mats]
        for p in me.polygons: p.material_index=f(p.center)
    boya(parts['Cube'],lambda c:0 if c.x>1.9 else (1 if (c.x<-2.55 or (c.z<-.05 and c.x<-1.5) ) else 0)); boya(parts['Cube.001'],lambda c:0); boya(parts['Cube.003'],lambda c:2); boya(parts['Cube.004'],lambda c:2)
    sar=parts['Cube.004']; g=[parts['Cube'],parts['Cube.001'],parts['Cube.003']]
    for m in g: bm.from_mesh(m)
    me=bpy.data.meshes.new(AD); bm.to_mesh(me); bm.free(); [me.materials.append(m) for m in mats]
    for m in (me,sar): m.transform(T); kutu_uv(m,3.2); yumusat(m)
elif AD=='R870':
    bpy.ops.wm.open_mainfile(filepath=K+'/r870/x/Shotgun.blend',load_ui=False,use_scripts=False); S=bpy.context.scene
    me=tek([bpy.data.objects['Cube']]); sar=None; ns=[m.name for m in bpy.data.objects['Cube'].data.materials]
    ix=[p.material_index for p in me.polygons]; me.materials.clear(); [me.materials.append(hazir('ahsap' if n=='Wood' else 'celik')) for n in ns]
    for p,i in zip(me.polygons,ix): p.material_index=i
    me.transform(R(math.pi,4,'Z')@mathutils.Matrix.Scale(.93,4)); kutu_uv(me,2.6); yumusat(me); pom=ayir(me,lambda lo,hi,n:abs(lo.y+.221)<.003 and hi.x>.018)
elif AD=='M60':
    bpy.ops.import_scene.fbx(filepath=K+'/m60/x/m60.fbx'); o=[o for o in S.objects if o.type=='MESH'][0]; me=tek([o]); me.transform(mathutils.Matrix.Scale(1.105/1.501,4))
    c=tex(K+'/m60/x/M60TEXT.png'); r=tex(K+'/m60/x/m60ROU.png',True); mt=tex(K+'/m60/x/m60_metal.png',True)
    import numpy as np
    for i in(c,r,mt): i.scale(1024,1024)
    a=np.empty(1024*1024*4,'f4'); b=a.copy(); r.pixels.foreach_get(a); mt.pixels.foreach_get(b); e=np.ones_like(a); e[1::4]=np.clip(a[0::4]*.9+.12,0,1); e[2::4]=b[0::4]*.75
    orm=bpy.data.images.new('m60_orm',1024,1024,is_data=True); orm.pixels.foreach_set(e); orm.pack()
    me.materials.clear(); me.materials.append(mat('M60',c,orm)); me.transform(mathutils.Matrix.Translation((-.012,0,0)))
    g=ada(me,lambda lo,hi,n:hi.y<-.43 and lo.z<.225 and hi.z<.224); P=V((0,-.478,.224))  # sehpa ayakları namlu boyunca geriye katlanır
    for i in g: v=me.vertices[i]; q=v.co-P; v.co=P+V((math.copysign(.026,v.co.x)+q.x*.12,-q.z,q.y-.004))
    sar=ayir(me,lambda lo,hi,n:lo.x>.03 and lo.z<.29 and lo.y>.1 and hi.z<.302); yumusat(sar,40); yumusat(me,40)
elif AD=='VZ61':
    bpy.ops.wm.obj_import(filepath=K+'/skorpion/x/smg_tris.obj'); o=[o for o in S.objects if o.type=='MESH'][0]; me=tek([o])
    import numpy as np
    im={k:tex(f'{K}/skorpion/x/{k}.tga',k!='D') for k in 'DSGN'}
    for i in im.values(): i.scale(1024,1024)
    n=1024*1024*4; A={k:np.empty(n,'f4') for k in im}; [im[k].pixels.foreach_get(A[k]) for k in im]
    sp=(A['S'][0::4]+A['S'][1::4]+A['S'][2::4])/3; gl=(A['G'][0::4]+A['G'][1::4]+A['G'][2::4])/3; print('SPEC',sp.min(),sp.mean(),sp.max(),'GLOSS',gl.mean())
    e=np.ones(n,'f4'); met=np.clip((sp-.12)/.2,0,1); e[1::4]=np.clip(1-gl*.85,.18,1); e[2::4]=met*.8
    col=A['D'].copy()
    for q in range(3): col[q::4]=np.clip(A['D'][q::4]*(1-met*.35)+A['S'][q::4]*met*.45,0,1)
    im['D'].pixels.foreach_set(col); im['D'].pack(); orm=bpy.data.images.new('orm',1024,1024,is_data=True); orm.pixels.foreach_set(e); orm.pack()
    me.materials.clear(); me.materials.append(mat('VZ61',im['D'],orm,im['N'])); L=max(v.co.y for v in me.vertices)-min(v.co.y for v in me.vertices); me.transform(mathutils.Matrix.Scale(.30/L,4)); sar=ayir(me,lambda lo,hi,n:(n==247) or (n in(49,24) and hi.z<.055 and lo.z>.027 and abs(lo.x)<.01 and lo.y<.021)); yumusat(sar,45); yumusat(me,45)
if AD in('M16','Bicak','ElBombasi'):
    A=K; bpy.ops.import_scene.fbx(filepath=f'{A}/Models/{AD}.fbx'); lod={'M16':'1','Bicak':'2','ElBombasi':'1'}[AD]
    o=next(o for o in S.objects if o.type=='MESH' and o.name.endswith('LOD'+lod)); hed={'M16':13000,'Bicak':3600,'ElBombasi':3000}[AD]; n=sum(len(p.vertices)-2 for p in o.data.polygons)
    if n>hed: d=o.modifiers.new('d','DECIMATE'); d.ratio=hed/n
    me=tek([o]); sar=None; T=f'{A}/Textures/{AD}/{AD}_'; b=512 if AD!='M16' else 1024
    def yk(k,nc): 
        p=next((T+k+e for e in('.png','.jpg') if os.path.exists(T+k+e)),None)
        if not p: return None
        i=tex(p,nc); i.scale(b,b); i.pack(); return i
    c,nr,mr=yk('BaseColor',False),yk('Normal',True),yk('MetallicRoughness',True); print('DOKU',c,nr,mr); me.materials.clear(); me.materials.append(mat(AD,c,mr,nr,.55,.4))
def obje(n,me): o=bpy.data.objects.new(n,me); S.collection.objects.link(o); return o
for o in list(S.objects): bpy.data.objects.remove(o)
obs=[obje(AD+'_Govde',me)]+([obje(AD+'_Sarjor',sar)] if sar else [])+([obje(AD+'_Pompa',pom)] if pom else [])
# köşe başına ortam gölgesi (AO)
S.render.engine='CYCLES'; S.cycles.device='CPU'; S.cycles.samples=24
if S.world is None: S.world=bpy.data.worlds.new('w')
S.world.light_settings.distance=.06
for o in obs:
    a=o.data.color_attributes.new('AO','BYTE_COLOR','CORNER'); o.data.color_attributes.active_color=a
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active=o
    bpy.ops.object.bake(type='AO',target='VERTEX_COLORS')
    for d in a.data: g=.35+.65*d.color[0]; d.color=(g,g,g,1)
pts=[o.matrix_world@v.co for o in obs for v in o.data.vertices]; print('KUTU',AD,[round(min(p[i] for p in pts),3) for i in range(3)],[round(max(p[i] for p in pts),3) for i in range(3)],'ucgen',sum(len(p.vertices)-2 for o in obs for p in o.data.polygons))
for i in list(bpy.data.images):
    if not i.has_data and not i.packed_file and not os.path.exists(bpy.path.abspath(i.filepath)): bpy.data.images.remove(i)
bpy.data.use_autopack=False
bpy.ops.wm.save_as_mainfile(filepath=f'{OUT}/{AD}.blend')
bpy.ops.export_scene.gltf(filepath=f'{OUT}/{AD}.glb',export_format='GLB',export_image_format='JPEG',export_jpeg_quality=84,export_animations=False,export_vertex_color='ACTIVE',export_active_vertex_color_when_no_material=True)
print('BOYUT',AD,os.path.getsize(f'{OUT}/{AD}.glb'))
