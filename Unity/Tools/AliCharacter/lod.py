# Ali'nin uzak ağları (LOD1 ~%45, LOD2 ~%16): aynı iskelet, aynı UV. Geri okunup Ali.fbx ile karşılaştırılır.
# kullanım: python -B lod.py web/mj/Ali.glb Unity/Assets/AliCharacter
import bpy, sys, os, numpy as np
GLB, CIK = sys.argv[1:3]; M = os.path.join(CIK, 'Models'); ORAN = [('Ali_LOD1', .45), ('Ali_LOD2', .16)]
AYAR = dict(object_types={'ARMATURE', 'MESH'}, use_selection=True, apply_unit_scale=True, apply_scale_options='FBX_SCALE_NONE', axis_forward='-Z', axis_up='Y', add_leaf_bones=False, primary_bone_axis='Y', secondary_bone_axis='X', armature_nodetype='NULL', bake_space_transform=False)
def ac(g): bpy.ops.wm.read_factory_settings(use_empty=True); (bpy.ops.import_scene.gltf if g.endswith('glb') else bpy.ops.import_scene.fbx)(filepath=g); return next(o for o in bpy.data.objects if o.type == 'ARMATURE')
def aglar(): return [o for o in bpy.data.objects if o.type == 'MESH' and any(m.type == 'ARMATURE' for m in o.modifiers)]
T = ac(GLB); T.data.pose_position = 'REST'; T.animation_data_clear(); ag = aglar(); assert len(ag) == 1, [o.name for o in ag]; A = ag[0]; L = []
for ad, k in ORAN:
    o = A.copy(); o.data = A.data.copy(); bpy.context.collection.objects.link(o); o.name = o.data.name = ad; m = o.modifiers.new('az', 'DECIMATE'); m.ratio = k; m.use_collapse_triangulate = True
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o; bpy.ops.object.modifier_move_to_index(modifier='az', index=0); bpy.ops.object.modifier_apply(modifier='az')
    bpy.ops.object.mode_set(mode='WEIGHT_PAINT'); bpy.ops.object.vertex_group_limit_total(group_select_mode='ALL', limit=4 if ad.endswith('1') else 2); bpy.ops.object.vertex_group_normalize_all(group_select_mode='ALL', lock_active=False); bpy.ops.object.mode_set(mode='OBJECT'); L.append(o)
bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in [T] + L]; bpy.context.view_layer.objects.active = T; F = os.path.join(M, 'Ali_LOD.fbx'); bpy.ops.export_scene.fbx(filepath=F, bake_anim=False, mesh_smooth_type='FACE', path_mode='STRIP', **AYAR)
def oku(f):
    T = ac(f); T.data.pose_position = 'REST'; bpy.context.view_layer.update(); return {b.name: np.array(T.matrix_world @ b.matrix_local) for b in T.data.bones}, {o.name: (len(o.data.vertices), sum(len(p.vertices) - 2 for p in o.data.polygons), np.array([o.matrix_world @ v.co for v in o.data.vertices]), len(o.data.uv_layers), min((sum(g.weight for g in v.groups) for v in o.data.vertices))) for o in aglar()}
b0, m0 = oku(os.path.join(M, 'Ali.fbx')); b1, m1 = oku(F); assert set(b0) == set(b1), set(b0) ^ set(b1); en = max(abs(b0[n] - b1[n]).max() for n in b0); print('kemik', len(b0), 'en büyük fark', round(float(en), 6)); assert en < 1e-3
from mathutils.kdtree import KDTree
ana = next(iter(m0.values())); kd = KDTree(len(ana[2])); [kd.insert(v, i) for i, v in enumerate(ana[2])]; kd.balance(); print('LOD0', ana[0], 'nokta', ana[1], 'üçgen')
for n, (v, u, P, uv, w) in sorted(m1.items()): d = [kd.find(p)[2] for p in P]; print(n, v, 'nokta', u, 'üçgen', f'%{100 * u / ana[1]:.0f}', 'yüzeyden en çok', round(max(d) * 100, 2), 'cm (ölçeksiz)', 'uv', uv, 'en az ağırlık', round(w, 3)); assert uv == ana[3] and w > .99
