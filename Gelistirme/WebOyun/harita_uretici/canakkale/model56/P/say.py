import bpy,sys
K='/tmp/claude-0/s/063057783081/scratchpad/v42/model/'
for n in ['island_tree_02','tree_small_02','shrub_02','shrub_04','namaqualand_boulder_02','namaqualand_boulder_04','rock_moss_set_01','weed_plant_02']:
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=K+n+'/'+n+'.gltf')
    for o in bpy.data.objects:
        if o.type=='MESH': print(n,o.name,[round(v,2) for v in o.dimensions],len(o.data.polygons),[m.name for m in o.data.materials])
