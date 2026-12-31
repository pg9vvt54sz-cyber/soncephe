import sys; sys.path.insert(0,__import__('os').environ.get('REHINE_IS','/tmp/rehine-is')); from ortak import *
import pickle, numpy as np, time
bos(); D=pickle.load(open(W+'sehir.pkl','rb')); C=bpy.context
def malz(ad):
    m=bpy.data.materials.new('H_'+ad); m.use_nodes=True; t=m.node_tree; b=[n for n in t.nodes if n.type=='BSDF_PRINCIPLED'][0]
    def tx(p,cs): n=t.nodes.new('ShaderNodeTexImage'); n.image=bpy.data.images.load(W+f'ph/{ad}_{p}.jpg'); n.image.colorspace_settings.name=cs; return n
    r=tx('Renk','sRGB'); v=t.nodes.new('ShaderNodeVertexColor'); v.layer_name='Renk'; x=t.nodes.new('ShaderNodeMix'); x.data_type='RGBA'; x.blend_type='MULTIPLY'; x.inputs[0].default_value=1; t.links.new(r.outputs[0],x.inputs[6]); t.links.new(v.outputs[0],x.inputs[7]); t.links.new(x.outputs[2],b.inputs['Base Color'])
    nm=t.nodes.new('ShaderNodeNormalMap'); nm.inputs[0].default_value=.8; t.links.new(tx('Normal','Non-Color').outputs[0],nm.inputs['Color']); t.links.new(nm.outputs[0],b.inputs['Normal']); b.inputs['Roughness'].default_value=.88; return m
MM=[malz(a) for a in D['mat']]
def lin(c): return np.where(c<=.04045,c/12.92,((c+.055)/1.055)**2.4)
ob=[]
for ad,(v,uv,c,f,mi) in D['ag'].items():
    v=np.array(v,np.float32); me=bpy.data.meshes.new(ad); me.from_pydata(np.stack([-v[:,0],-v[:,2],v[:,1]],1).tolist(),[],[x[::-1] for x in f]); kul=sorted(set(mi)); 
    for k in kul: me.materials.append(MM[k])
    es={k:i for i,k in enumerate(kul)}; me.polygons.foreach_set('material_index',np.array([es[k] for k in mi],np.int32))
    lv=np.empty(len(me.loops),np.int32); me.loops.foreach_get('vertex_index',lv); u=me.uv_layers.new(name='UV'); u.data.foreach_set('uv',np.array(uv,np.float32)[lv].ravel())
    a=me.color_attributes.new('Renk','FLOAT_COLOR','POINT'); cc=np.c_[np.array(c,np.float32),np.ones(len(c),np.float32)]; a.data.foreach_set('color',cc.ravel())
    if ad.startswith('uzak') or 1: me.shade_flat()
    o=bpy.data.objects.new(ad,me); C.collection.objects.link(o); ob.append(o)
print('kuruldu',len(ob),sum(len(o.data.vertices) for o in ob))
# golge (AO) koseye pisirilir
sc=C.scene; sc.render.engine='CYCLES'; sc.cycles.samples=int(os.environ.get("AO","10")); w=bpy.data.worlds.new('w'); sc.world=w; w.light_settings.distance=7
t=time.time(); bpy.ops.object.select_all(action='DESELECT')
for o in ob: o.data.color_attributes.new('AO','FLOAT_COLOR','POINT'); o.data.color_attributes.active_color=o.data.color_attributes['AO']; o.select_set(True)
C.view_layer.objects.active=ob[0]; bpy.ops.object.bake(type='AO',target='VERTEX_COLORS'); print('AO',round(time.time()-t))
h=[]
for o in ob:
    n=len(o.data.vertices); a=np.empty(n*4,np.float32); o.data.color_attributes['AO'].data.foreach_get('color',a); a=a.reshape(n,4)[:,0]; r=np.empty(n*4,np.float32); o.data.color_attributes['Renk'].data.foreach_get('color',r); r=r.reshape(n,4); r[:,3]=np.clip(a,.04,1); o.data.color_attributes['Renk'].data.foreach_set('color',r.ravel()); h.append(a.mean()); o.data.color_attributes.remove(o.data.color_attributes['AO']); o.data.color_attributes.active_color=o.data.color_attributes['Renk']
print('AO ort',np.mean(h)); bpy.ops.wm.save_as_mainfile(filepath=W+'sehir.blend')
