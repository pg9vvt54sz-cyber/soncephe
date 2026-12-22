# Oyun standardındaki silah GLB'lerini Unity için FBX + doku klasörüne çevirir.
# kullanım: python fbx_yap.py -- <Unity Assets/SonCephe/Art> <ad>=<glb> ...
# Çıktı: Models/<ad>.fbx (gövde LOD0-2, hareketli parçalar ayrı nesne),
#        Textures/<ad>/<ad>_BaseColor.jpg, _MetallicSmoothness.png, _Normal.jpg (çok malzemeli silahta Textures/<ad>_<malzeme>/...),
#        <Art>/../Data/Tutus/silah_modelleri.json (her nesnenin malzeme yuvaları: Unity malzemeleri içe aktarmadığı için sıra buradan okunur)
import bpy, sys, os, json, numpy as np
from PIL import Image
a = sys.argv[sys.argv.index('--') + 1:]; ART = a[0]; rapor = {}
def kaydet(img, yol, mod):
    w, h = img.size; p = np.array(img.pixels[:], np.float32).reshape(h, w, 4)[::-1]
    if mod == 'ms':  # ORM (G pürüz, B metal) -> RGB metal, A düzgünlük
        o = np.zeros((h, w, 4), np.uint8); m = (np.clip(p[..., 2], 0, 1) * 255).astype(np.uint8); o[..., 0] = o[..., 1] = o[..., 2] = m; o[..., 3] = ((1 - np.clip(p[..., 1], 0, 1)) * 255).astype(np.uint8)
        Image.fromarray(o, 'RGBA').save(yol, optimize=True)
    else:
        c = np.clip(p[..., :3], 0, 1)
        # bpy 8 bit görsellerde pikselleri dosyadaki (sRGB) değerle verir: dönüştürme gerekmez
        Image.fromarray((c * 255 + .5).astype(np.uint8), 'RGB').save(yol, quality=92)
for es in a[1:]:
    ad, glb = es.split('='); bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=glb)
    bilgi = {'ad': ad, 'parcalar': []}; cok = len(bpy.data.materials) > 1; klasor = {}
    AD = {'Pistol_Frame': 'M1911_Govde', 'Pistol_Barrel': 'M1911_Namlu', 'Pistol_Hammer': 'M1911_Horoz', 'Pistol_Magazine.001': 'M1911_Sarjor', 'Pistol_Slide': 'M1911_Surgu', 'Pistol_Slide4': 'M1911_SurguArka', 'Pistol_Trigger': 'M1911_Tetik'}
    for o in bpy.data.objects:
        if o.name in AD: o.name = AD[o.name]
    for m in bpy.data.materials:
        b = m.node_tree.nodes.get('Principled BSDF'); on = f'{ad}_{m.name}' if cok else ad; klasor[m.name] = on; os.makedirs(f'{ART}/Textures/{on}', exist_ok=True)
        def kaynak(giris):
            l = b.inputs[giris].links
            if not l: return None
            n = l[0].from_node
            while n and n.type != 'TEX_IMAGE':
                gl = [x for i in n.inputs for x in i.links]; n = gl[0].from_node if gl else None
            return n.image if n else None
        for giris, son, mod in (('Base Color', 'BaseColor.jpg', 'renk'), ('Roughness', 'MetallicSmoothness.png', 'ms'), ('Normal', 'Normal.jpg', 'ham')):
            im = kaynak(giris)
            if im: kaydet(im, f'{ART}/Textures/{on}/{on}_{son}', mod)
    govde = max((o for o in bpy.data.objects if o.type == 'MESH'), key=lambda o: len(o.data.polygons))
    for o in list(bpy.data.objects):
        if o.type != 'MESH': continue
        ucgen = sum(len(p.vertices) - 2 for p in o.data.polygons); kul = sorted({p.material_index for p in o.data.polygons})
        bilgi['parcalar'].append({'nesne': o.name, 'ucgen': ucgen, 'malzemeler': [klasor[o.material_slots[i].material.name] for i in kul]})
        if o is govde and ucgen > 3000:
            taban = o.name; o.name = taban + '_LOD0'
            for i, r in ((1, .42), (2, .16)):
                c = o.copy(); c.data = o.data.copy(); c.name = f'{taban}_LOD{i}'; bpy.context.scene.collection.objects.link(c)
                d = c.modifiers.new('dec', 'DECIMATE'); d.ratio = r; d.use_collapse_triangulate = True
                bpy.context.view_layer.objects.active = c; bpy.ops.object.select_all(action='DESELECT'); c.select_set(True); bpy.ops.object.modifier_apply(modifier='dec')
                kul = sorted({p.material_index for p in c.data.polygons}); bilgi['parcalar'].append({'nesne': c.name, 'ucgen': sum(len(p.vertices) - 2 for p in c.data.polygons), 'malzemeler': [klasor[c.material_slots[i].material.name] for i in kul]})
    bpy.ops.export_scene.fbx(filepath=f'{ART}/Models/{ad}.fbx', use_selection=False, object_types={'MESH', 'EMPTY'}, apply_unit_scale=True, apply_scale_options='FBX_SCALE_NONE',
        axis_forward='-Z', axis_up='Y', add_leaf_bones=False, path_mode='STRIP', mesh_smooth_type='FACE', use_mesh_modifiers=False, bake_anim=False, bake_space_transform=True)
    for p in bilgi['parcalar']:
        if p['nesne'] == govde.name.replace('_LOD0', ''): p['nesne'] = govde.name
    rapor[ad] = bilgi; print('TAMAM', ad, bilgi)
os.makedirs(f'{ART}/../Data/Tutus', exist_ok=True)
json.dump({'modeller': list(rapor.values())}, open(f'{ART}/../Data/Tutus/silah_modelleri.json', 'w'), indent=1, ensure_ascii=False)
