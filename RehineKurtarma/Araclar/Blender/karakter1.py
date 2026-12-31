# 1) kanonik iskelet + Ali'ye iskelet; sonuc: kar.blend (Ali, Gurbet ayni yonelimli iskelet, metre, yuz -Y)
import sys; sys.path.insert(0,__import__('os').environ.get('REHINE_IS','/tmp/rehine-is')); from ortak import *
import numpy as np
from mathutils.bvhtree import BVHTree
from mathutils.geometry import barycentric_transform
bos(); H=1.80
def apply(o): o.data.transform(o.matrix_world); o.matrix_world=Matrix()
# gurbet
ns=fbx(M+'gurbet.fbx'); garm=[o for o in ns if o.type=='ARMATURE'][0]; g=[o for o in ns if o.type=='MESH'][0]
RZ=Matrix.Rotation(-math.pi/2,4,'Z')
gw={b.name:(RZ@garm.matrix_world@b.matrix_local) for b in garm.data.bones}; par={b.name:b.parent.name if b.parent else None for b in garm.data.bones}; sira=[b.name for b in garm.data.bones]
mw=RZ@g.matrix_world; g.parent=None; g.modifiers.clear(); g.matrix_world=mw; apply(g)
k=H/max(v.co.z for v in g.data.vertices); g.data.transform(Matrix.Scale(k,4)); gk=k
gj={n:(m.to_translation()*k) for n,m in gw.items()}; ROT={n:m.to_3x3().normalized() for n,m in gw.items()}
# yeni ali
a=[o for o in fbx(M+'ali/tripo_convert_fc853af2-96d0-480f-9ce2-ece078a8e43c.fbx') if o.type=='MESH'][0]; apply(a)
k=H/max(v.co.z for v in a.data.vertices); a.data.transform(Matrix.Scale(k,4))
# iskelet olcusu: ayni govdenin onceki iskelet verisi (yalniz eklem yeri ve agirlik)
v0=set(bpy.data.objects); bpy.ops.import_scene.gltf(filepath=__import__('os').environ.get('REHINE_DEPO','.')+'/Unity/Assets/SonCephe/Art/Web/Karakter/Ali.glb'); ns=[o for o in bpy.data.objects if o not in v0]
oa=[o for o in ns if o.type=='ARMATURE'][0]; om=max([o for o in ns if o.type=='MESH' and 'cosph' not in o.name],key=lambda o:len(o.data.vertices))
aj={b.name:oa.matrix_world@b.head_local for b in oa.data.bones}
omw=[om.matrix_world@v.co for v in om.data.vertices]; tri=[tuple(p.vertices) for p in om.data.polygons]; tree=BVHTree.FromPolygons(omw,tri)
gn=[x.name for x in om.vertex_groups]; ow=[{gn[e.group]:e.weight for e in v.groups if gn[e.group] in ROT} for v in om.data.vertices]
from mathutils.interpolate import poly_3d_calc
topla=[]
for v in a.data.vertices:
    p,n,i,d=tree.find_nearest(v.co); t=tri[i]; bw=poly_3d_calc([omw[q] for q in t],p); w={}
    for q,b in zip(t,bw):
        for nn,x in ow[q].items(): w[nn]=w.get(nn,0)+x*b
    w=dict(sorted(w.items(),key=lambda e:-e[1])[:4]); s=sum(w.values()) or 1; topla.append({n:x/s for n,x in w.items()})
a.vertex_groups.clear(); G={}
for i,w in enumerate(topla):
    for n,x in w.items():
        if n not in G: G[n]=a.vertex_groups.new(name=n)
        G[n].add([i],x,'REPLACE')
for o in ns: bpy.data.objects.remove(o)
bpy.data.objects.remove(garm)
def iskelet(ad,J):
    d=bpy.data.armatures.new(ad); o=bpy.data.objects.new(ad,d); bpy.context.collection.objects.link(o); bpy.context.view_layer.objects.active=o; bpy.ops.object.mode_set(mode='EDIT')
    for n in sira:
        b=d.edit_bones.new(n); b.head=(0,0,0); b.tail=(0,.03 if 'End' in n or 'Distal' in n or 'Eye' in n else .06,0); b.matrix=Matrix.Translation(J[n])@ROT[n].to_4x4()
        if par[n]: b.parent=d.edit_bones[par[n]]
    bpy.ops.object.mode_set(mode='OBJECT'); return o
# kalca yuksekligi esit: hareketler ortak
gol=aj['Hips'].z/gj['Hips'].z; print('gurbet kalca orani',gol,aj['Hips'],gj['Hips']); g.data.transform(Matrix.Scale(gol,4)); gj={n:p*gol for n,p in gj.items()}
for m,ad,J in((a,'Ali',aj),(g,'Gurbet',gj)):
    m.name=ad; m.data.name=ad; i=iskelet(ad+'_I',J); m.parent=i; md=m.modifiers.new('A','ARMATURE'); md.object=i
    if ad=='Gurbet': i.location.x=1.5
for n in ('Left_Hand','Left_Foot','Head','Left_UpperArm','Left_UpperLeg'): print(n,[round(x,3) for x in aj[n]],[round(x,3) for x in gj[n]])
bpy.ops.file.pack_all(); bpy.ops.wm.save_as_mainfile(filepath=W+'kar.blend')
