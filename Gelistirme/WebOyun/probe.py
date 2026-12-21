import bpy,sys
M='/home/user/SonCephe/Assets/SonCephe/Art/Models/'
for n in ['Erkek','Askim','Tererist','Zombi','Kopek']:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=M+n+'.fbx')
    arms=[o for o in bpy.data.objects if o.type=='ARMATURE']
    a=arms[0] if arms else None
    print('##',n,'arm',a.name if a else None,'bones',len(a.data.bones) if a else 0, [b.name for b in a.data.bones][:8] if a else '', 'meshes',[ (o.name,len(o.data.polygons)) for o in bpy.data.objects if o.type=='MESH'], 'acts',len(bpy.data.actions), 'imgs',[(i.name,i.size[:]) for i in bpy.data.images][:4], 'dims', a.dimensions[:] if a else None)
