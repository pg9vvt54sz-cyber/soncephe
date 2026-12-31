import sys; sys.path.insert(0,__import__('os').environ.get('REHINE_IS','/tmp/rehine-is')); from ortak import *
bpy.ops.wm.open_mainfile(filepath=W+'har.blend'); C=bpy.context
def tri(m): m.calc_loop_triangles(); return len(m.loop_triangles)
def seyrelt(o,ad,hedef):
    n=o.copy(); n.data=o.data.copy(); n.name=ad; n.data.name=ad; C.collection.objects.link(n)
    for m in list(n.modifiers): n.modifiers.remove(m)
    d=n.modifiers.new('d','DECIMATE'); d.ratio=min(1,hedef/tri(n.data)); d.use_collapse_triangulate=True; C.view_layer.objects.active=n; bpy.ops.object.select_all(action='DESELECT'); n.select_set(True); bpy.ops.object.modifier_apply(modifier='d')
    for p in n.data.polygons: p.use_smooth=True
    print(ad,tri(n.data),len(n.data.vertices)); return n
def malz(ad,renk,nor,rough=.8,metal=0,rt=None,mt=None):
    m=bpy.data.materials.new(ad); m.use_nodes=True; t=m.node_tree; b=[n for n in t.nodes if n.type=='BSDF_PRINCIPLED'][0]
    def tx(p,cs='sRGB'): n=t.nodes.new('ShaderNodeTexImage'); n.image=bpy.data.images.load(p); n.image.colorspace_settings.name=cs; return n
    t.links.new(tx(renk).outputs[0],b.inputs['Base Color'])
    if nor: nm=t.nodes.new('ShaderNodeNormalMap'); t.links.new(tx(nor,'Non-Color').outputs[0],nm.inputs['Color']); t.links.new(nm.outputs[0],b.inputs['Normal'])
    b.inputs['Roughness'].default_value=rough; b.inputs['Metallic'].default_value=metal
    if rt: t.links.new(tx(rt,'Non-Color').outputs[0],b.inputs['Roughness'])
    if mt: t.links.new(tx(mt,'Non-Color').outputs[0],b.inputs['Metallic'])
    return m
from PIL import Image
import numpy as np, io
def cikar(im,yol,boy,kalite=92): # gomulu goruntuyu yaz
    w,h=im.size; a=np.empty(w*h*4,np.float32); im.pixels.foreach_get(a); a=(a.reshape(h,w,4)[::-1,:,:3]*255+.5).clip(0,255).astype(np.uint8); Image.fromarray(a).resize((boy,boy),Image.LANCZOS).save(yol,quality=kalite)
def dokular(o,on,boy):
    r={}
    for n in o.active_material.node_tree.nodes:
        if n.type=='TEX_IMAGE' and n.image:
            hed=set(); st=[l.to_node for l in n.outputs[0].links]+[l.to_node for l in n.outputs[1].links]; 
            ls=[l for u in n.outputs for l in u.links]; k=None
            while ls:
                l=ls.pop(); 
                if l.to_node.type=='BSDF_PRINCIPLED': k=l.to_socket.name
                else: ls+= [q for u in l.to_node.outputs for q in u.links]
            r[k]=n.image
    print(on,{k:(v.name,v.size[:]) for k,v in r.items()}); out={}
    for k,ad in(('Base Color','Renk'),('Normal','Normal'),('Roughness','Puruz'),('Metallic','Metal')):
        if k in r: cikar(r[k],W+f'doku/{on}_{ad}.jpg',boy); out[ad]=W+f'doku/{on}_{ad}.jpg'
    return out
ali=bpy.data.objects['Ali']
import bmesh
b=bmesh.new(); b.from_mesh(ali.data); print('kaynak',len(b.verts)); bmesh.ops.remove_doubles(b,verts=b.verts,dist=1e-5); print('->',len(b.verts)); b.to_mesh(ali.data); b.free()
gur=bpy.data.objects['Gurbet']; bpy.data.objects['Gurbet_I'].location=(0,0,0)
da=dokular(ali,'Ali',2048); dg=dokular(gur,'Gurbet',2048)
import subprocess
# varyant dokulari varyant.py'de; Ali_Renk/Gurbet_Renk onlarla ayni
def bagla(o,i): o.parent=i; m=o.modifiers.new('A','ARMATURE'); m.object=i
I=bpy.data.objects['Ali_I']; J=bpy.data.objects['Gurbet_I']
# maske govdesi: sac elipsoide basilir
ter=ali.copy(); ter.data=ali.data.copy(); ter.name='TerG'; C.collection.objects.link(ter)
mk=Vector((.004,.012,1.628)); R=Vector((.083,.104,.122))
for v in ter.data.vertices:
    if v.co.z>1.60:
        d=v.co-mk; q=math.sqrt((d.x/R.x)**2+(d.y/R.y)**2+(d.z/R.z)**2)
        if q>1 and not(v.co.y<-.06 and v.co.z<1.665): v.co=mk+d*(1/q+.03*(1-1/q))
for s,ad,i,dk in((ali,'Ali',I,da),(gur,'Gurbet',J,dg),(ter,'Terorist',I,da)):
    m=malz('M_'+ad,W+f"doku/{'Terorist1' if ad=='Terorist' else ad}.jpg",dk['Normal'])
    for l,h in((0,24000 if ad!='Terorist' else 16000),(1,7000),(2,1800)):
        n=seyrelt(s,f'{ad}_LOD{l}',h); n.data.materials.clear(); n.data.materials.append(m); bagla(n,i); n.hide_render=l>0
for o in(ali,gur,ter): bpy.data.objects.remove(o)
# silahlar: namlu -Y, ust +Z, kabza orijinde
for f,ad,boy,kab,h0,h1 in(('silah','Tufek',.86,(0,.125,-.055),12000,3000),('tabanca','Tabanca',.235,(0,.295,-.03),9000,1500),('bicak','Bicak',.30,(0,.25,0),5000,1000)):
    o=[x for x in fbx(M+f+'.fbx') if x.type=='MESH'][0]; dk=dokular(o,ad,2048 if ad=='Tufek' else 1024); o.data.transform(Matrix.Scale(boy/.98,4)@Matrix.Translation(-Vector(kab))@o.matrix_world); o.matrix_world=Matrix(); o.parent=None
    m=malz('M_'+ad,dk['Renk'],dk.get('Normal'),rt=dk.get('Puruz'),mt=dk.get('Metal'))
    for l,h in((0,h0),(1,h1)): n=seyrelt(o,f'{ad}_LOD{l}',h); n.data.materials.clear(); n.data.materials.append(m); n.hide_render=l>0
    bpy.data.objects.remove(o)
# zirhli
ns=fbx(M+'tank.fbx'); o=[x for x in ns if x.type=='MESH'][0]; dk=dokular(o,'Zirhli',2048); mw=o.matrix_world.copy(); o.parent=None; o.modifiers.clear(); o.vertex_groups.clear(); o.data.transform(Matrix.Scale(5.6/.974,4)@mw); o.matrix_world=Matrix()
m=malz('M_Zirhli',dk['Renk'],dk.get('Normal'),rt=dk.get('Puruz'),mt=dk.get('Metal'))
for l,h in((0,38000),(1,9000)): n=seyrelt(o,f'Zirhli_LOD{l}',h); n.data.materials.clear(); n.data.materials.append(m); n.hide_render=l>0
for x in ns: bpy.data.objects.remove(x)
bpy.ops.wm.save_as_mainfile(filepath=W+'son.blend')
