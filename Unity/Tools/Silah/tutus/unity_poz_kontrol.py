# FBX'in varsayılan düğüm pozu (Unity'nin prefabda kullandığı) ile iskeletin bağlama (dinlenme) pozu aynı mı?
import bpy, sys, math
for yol in sys.argv[sys.argv.index('--') + 1:]:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=yol, use_anim=False, automatic_bone_orientation=False)
    arm = next(o for o in bpy.data.objects if o.type == 'ARMATURE'); en = 0; enP = 0; ad = ''
    for pb in arm.pose.bones:
        q = pb.matrix_basis.to_quaternion(); a = 2 * math.degrees(math.acos(min(1, abs(q.w)))); p = pb.matrix_basis.to_translation().length
        if a > en: en, ad = a, pb.name
        enP = max(enP, p)
    print(yol.split('/')[-1], 'kemik', len(arm.pose.bones), '| varsayılan poz - bağlama pozu farkı: en çok', round(en, 3), 'derece (' + ad + '), konum', round(enP * 1000, 3), 'mm')
