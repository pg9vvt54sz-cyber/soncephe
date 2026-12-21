import bpy, os, sys, json
A='/home/user/SonCephe/Assets/SonCephe/Art/'
OUT='/tmp/claude-0/s/063057783081/scratchpad/web/out/m/'
info={}
KEEP_ACT={'Idle','Run_F','Walk_F','Fire_Rifle','Death_Forward','Hit_React','Reload_Rifle','Crouch_Idle','Crouch_Walk_F','Rifle_Sprint','Rifle_Hold','Jump_Air','Parachute','Freefall','Grenade_Throw','Knife_Attack','Prone_Idle','Prone_Crawl_F','Vehicle_Driver','Zombie_Walk','Zombie_Death','Dog_Idle','Dog_Run','Dog_Walk','Dog_Sit','Dog_Bark'}
def tex(path, size):
    if not os.path.exists(path): return None
    im=bpy.data.images.load(path)
    if max(im.size)>size: im.scale(size,size)
    im.file_format='JPEG'
    return im
def mat(name, base, nrm, size):
    m=bpy.data.materials.new(name); m.use_nodes=True
    nt=m.node_tree; b=nt.nodes['Principled BSDF']
    b.inputs['Roughness'].default_value=0.75
    i=tex(base,size)
    if i:
        n=nt.nodes.new('ShaderNodeTexImage'); n.image=i; nt.links.new(n.outputs[0], b.inputs['Base Color'])
    j=tex(nrm,size) if nrm else None
    if j:
        j.colorspace_settings.name='Non-Color'
        n2=nt.nodes.new('ShaderNodeTexImage'); n2.image=j; nm=nt.nodes.new('ShaderNodeNormalMap')
        nt.links.new(n2.outputs[0], nm.inputs['Color']); nt.links.new(nm.outputs[0], b.inputs['Normal'])
    return m
def run(name, fbx, texbase, texnrm, size=1024, lod='LOD1', ratio=None, anims=False, keepall=False, actfilter=True):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=fbx)
    meshes=[o for o in bpy.data.objects if o.type=='MESH']
    lods=[o for o in meshes if lod in o.name]
    keep = lods if lods else [o for o in meshes if 'LOD' not in o.name or o.name.endswith('LOD0')]
    if keepall: keep=meshes
    for o in meshes:
        if o not in keep: bpy.data.objects.remove(o)
    m=mat(name+'_M', texbase, texnrm, size)
    tris=0
    for o in keep:
        if ratio:
            bpy.context.view_layer.objects.active=o
            d=o.modifiers.new('d','DECIMATE'); d.ratio=ratio
            bpy.ops.object.select_all(action='DESELECT'); o.select_set(True)
            bpy.ops.object.modifier_apply(modifier='d')
        o.data.materials.clear(); o.data.materials.append(m)
        tris+=sum(len(p.vertices)-2 for p in o.data.polygons)
    acts=[a.name for a in bpy.data.actions]
    if anims and actfilter:
        for a in list(bpy.data.actions):
            if a.name.split('|')[-1] not in KEEP_ACT: bpy.data.actions.remove(a)
            else: a.name=a.name.split('|')[-1]
    arm=[o for o in bpy.data.objects if o.type=='ARMATURE']
    if arm and anims:
        arm=arm[0]; arm.animation_data_create()
        for a in bpy.data.actions:
            t=arm.animation_data.nla_tracks.new(); t.name=a.name; t.strips.new(a.name,int(a.frame_range[0]),a)
        arm.animation_data.action=None
    if not anims:
        for a in list(bpy.data.actions): bpy.data.actions.remove(a)
    bpy.ops.export_scene.gltf(filepath=OUT+name+'.glb', export_format='GLB', export_image_format='JPEG', export_jpeg_quality=80,
        export_animations=anims, export_animation_mode='NLA_TRACKS' if anims else 'ACTIONS', export_apply=False)
    info[name]={'tris':tris,'size':os.path.getsize(OUT+name+'.glb'),'acts':acts}
    print('##',name,info[name]['tris'],info[name]['size']//1024,'KB', [a for a in acts][:40] if anims else '')
M=A+'Models/'; T=A+'Textures/'
jobs=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else ['all']
def want(n): return 'all' in jobs or n in jobs
for n,anim in [('Erkek',True),('Askim',False),('Tererist',False),('Zombi',True),('Kopek',True)]:
    if want(n): run(n, M+n+'.fbx', T+n+'/'+n+'_BaseColor.jpg', T+n+'/'+n+'_Normal.jpg', 1024, 'LOD1', None, anim)
for n in ['M416','AKM','PatlamisAraba','Helikopter','Araba']:
    if want(n): run(n, M+n+'.fbx', T+n+'/'+n+'_BaseColor.jpg', T+n+'/'+n+'_Normal.jpg', 512 if n in('M416','AKM') else 1024, 'LOD1', None)
for n in os.listdir(A+'Map/Tripo'):
    if want(n) or want('tripo'):
        d=A+'Map/Tripo/'+n+'/'; run(n, d+n+'.fbx', d+n+'_BaseColor.png', d+n+'_Normal.png', 1024, 'LOD1', None)
for n in ['ZirhliArac','AskeriKamyon','NakliyeUcagi']:
    if want(n) or want('arac'):
        d=M+'Araclar/'+n+'/'; run(n, d+n+'.fbx', d+n+'_BaseColor.png', d+n+'_Normal.png', 1024, 'LOD1', None, keepall=False)
json.dump(info, open(OUT+'../info_'+'_'.join(jobs)+'.json','w'), indent=1)
