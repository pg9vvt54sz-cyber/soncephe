# gor.py <çıktı.png> <durum.json> : aktarılan dosyalardan Blender'la görüntü; her durum bir sütun, açılar satır
import bpy,sys,json,math,mathutils,os
R=os.environ.get('KOK') or os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../../Assets/SonCephe/Art/Web/'); out,S_=sys.argv[1],json.load(open(sys.argv[2])); TK=json.load(open(R+'Veri/kiyafet.json')); M4=mathutils.Matrix; Q=mathutils.Quaternion; V=mathutils.Vector
def al(f):
    a=set(bpy.data.objects); bpy.ops.import_scene.gltf(filepath=R+f+'.glb'); return [o for o in bpy.data.objects if o not in a]
def kur(d):
    bpy.ops.wm.read_factory_settings(use_empty=True); S=bpy.context.scene; k=d.get('kar','Kumru'); g=al('Karakter/'+k); arm=[o for o in g if o.type=='ARMATURE'][0]; IS=[arm]
    for o in g:
        if o.type=='MESH' and d.get('kos') and not d.get('acik'): o.hide_render=True
    for f in d.get('kos',[]):
        y=al('Kostum/'+f+'_'+k); a=[o for o in y if o.type=='ARMATURE'][0]; IS.append(a)
        for o in y:
            if o.type=='MESH' and o.name.split('.')[0] in d.get('gizle',[]): o.hide_render=True
    kol=d.get('kol',62)
    for a in IS:
        for s,i in(('Left',1),('Right',-1)):
            for ad,r in((s+'_UpperArm',kol),(s+'_Shoulder',0)):
                b=a.pose.bones.get(ad)
                if b and r: m=b.matrix.copy(); h=b.matrix.translation.copy(); b.matrix=M4.Translation(h)@M4.Rotation(math.radians(r*i),4,'Y')@M4.Translation(-h)@m; bpy.context.view_layer.update()
        for ad,e in d.get('poz',{}).items():
            b=a.pose.bones[ad]; m=b.matrix.copy(); h=m.translation.copy(); b.matrix=M4.Translation(h)@mathutils.Euler([math.radians(x) for x in e]).to_matrix().to_4x4()@M4.Translation(-h)@m; bpy.context.view_layer.update()
    for f,t in d.get('tak',[]):
        y=al('Aksesuar/'+f); T=TK['takma'][t]; w=T['kar'][k]; yv=[o for o in g if o.name.split('.')[0]=='Yuva_'+T['yuva']]; C=M4.Rotation(math.radians(90),4,'X')
        # yuva: glTF ekseninde; Blender'a çevrilen düğümün dünyası
        if yv: W=yv[0].matrix_world
        else: b=arm.pose.bones['Yuva_'+T['yuva']]; W=arm.matrix_world@b.matrix
        p=w['yer']; q=w['don']; L=M4.Translation(V((p[0],-p[2],p[1])))@Q((q[3],q[0],-q[2],q[1])).to_matrix().to_4x4()@M4.Scale(w['olcek'],4); e=bpy.data.objects.new('T',None); S.collection.objects.link(e); e.matrix_world=W@L
        for o in y:
            if o.parent is None: o.parent=e
    for o in bpy.data.objects:
        if o.name.startswith('Icosphere') or o.name.startswith('nvgL'): o.hide_render=True
    S.render.engine='CYCLES'; S.cycles.samples=int(d.get('ornek',10)); S.cycles.use_denoising=True; S.view_settings.view_transform='Standard'
    w=bpy.data.worlds.new('w'); S.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.50,.56,.62,1); w.node_tree.nodes['Background'].inputs[1].default_value=.9
    for r,gz in(((.9,0,.5),2.4),((-.9,0,.3),1.4)): l=bpy.data.lights.new('l','SUN'); l.energy=gz; o=bpy.data.objects.new('l',l); o.rotation_euler=r; S.collection.objects.link(o)
    c=bpy.data.cameras.new('c'); co=bpy.data.objects.new('c',c); S.collection.objects.link(co); S.camera=co; c.type='ORTHO'; n=0
    for a in d.get('aci',[20,160]):
        a=math.radians(a); bak=V((0,0,d.get('bak',.9))); kn=bak+V((math.sin(a)*4,-math.cos(a)*4,d.get('yuk',.35))); co.location=kn; co.rotation_euler=(bak-kn).to_track_quat('-Z','Y').to_euler(); c.ortho_scale=d.get('boy',1.95); S.render.resolution_x=int(d.get('en',340)); S.render.resolution_y=int(d.get('by',620)); S.render.filepath=f"{out[:-4]}_{d['ad']}_{n}.png"; bpy.ops.render.render(write_still=True); n+=1
for d in S_: kur(d)
