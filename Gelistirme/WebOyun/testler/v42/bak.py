import bpy,sys,numpy as np
K='/tmp/claude-0/s/063057783081/scratchpad/v42/model/'
for n in sys.argv[1:]:
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=K+n+'/'+n+'.gltf')
    print('##',n)
    for o in [o for o in bpy.data.objects if o.type=='MESH']:
        m=o.data; mi=np.empty(len(m.polygons),int); m.polygons.foreach_get('material_index',mi); lt=np.empty(len(m.polygons),int); m.polygons.foreach_get('loop_total',lt)
        print(' ',o.name,[round(v,2) for v in o.dimensions],[round(v,1) for v in o.location],[(s.material.name if s.material else None,int(lt[mi==i].sum()-2*(mi==i).sum())) for i,s in enumerate(o.material_slots)],[a.name for a in m.uv_layers])
    print('  img',[(i.name,tuple(i.size)) for i in bpy.data.images][:10])
