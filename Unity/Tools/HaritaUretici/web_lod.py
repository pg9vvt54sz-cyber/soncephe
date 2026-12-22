# SON CEPHE - tarayıcı oyunu için model hazırlama: yüksek ayrıntı (dokulu) + orta/uzak ayrıntı (yalnız geometri).
# Orta/uzak GLB'lerde malzeme ve doku yoktur; oyun, yüksek ayrıntılı modelin malzemesini paylaştırır (ek doku belleği yok).
# kullanım:
#   python -I web_lod.py -- lod  <girdi.glb> <cikti_onek> <orta_ucgen> <uzak_ucgen>
#   python -I web_lod.py -- yeni <girdi.glb> <cikti_onek> <yuksek_ucgen> <orta_ucgen> <uzak_ucgen> [renk_px=2048] [normal_px=1024]
# çıktı: <onek>.glb (yalnız "yeni"), <onek>_M.glb, <onek>_L.glb
import sys, os
import bpy, bmesh

a = sys.argv[sys.argv.index('--') + 1:]
mod, src, onek = a[0], a[1], a[2]
nums = [int(x) for x in a[3:]]


def tri(ob):
    return sum(len(p.vertices) - 2 for p in ob.data.polygons)


def only(ob):
    for o in bpy.context.view_layer.objects:
        o.select_set(False)
    ob.select_set(True)
    bpy.context.view_layer.objects.active = ob


def azalt(srcob, hedef, ad):
    ob = srcob.copy(); ob.data = srcob.data.copy(); ob.name = ad
    bpy.context.collection.objects.link(ob)
    n = tri(ob)
    if n > hedef:
        only(ob)
        m = ob.modifiers.new('d', 'DECIMATE'); m.ratio = max(0.002, hedef / n); m.use_collapse_triangulate = True
        bpy.ops.object.modifier_apply(modifier='d')
    return ob


def yaz(ob, yol, malzeme):
    only(ob)
    if not malzeme:
        ob.data.materials.clear()
    bpy.ops.export_scene.gltf(filepath=yol, export_format='GLB', use_selection=True, export_apply=True,
                              export_image_format='JPEG', export_jpeg_quality=80, export_animations=False,
                              export_materials='EXPORT' if malzeme else 'NONE', export_tangents=False,
                              export_vertex_color='NONE', export_yup=True)
    print('##', os.path.basename(yol), tri(ob), 'ucgen', os.path.getsize(yol) // 1024, 'KB')


bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=src)
meshes = [o for o in bpy.data.objects if o.type == 'MESH']
only(meshes[0])
for o in meshes:
    o.select_set(True)
if len(meshes) > 1:
    bpy.ops.object.join()
ob = bpy.context.view_layer.objects.active
bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
for o in list(bpy.data.objects):
    if o != ob:
        bpy.data.objects.remove(o)
# dikiş yerlerindeki ayrık köşeleri birleştir (azaltma ancak böyle çalışır); UV ve normaller köşe verisinde kalır
bm = bmesh.new(); bm.from_mesh(ob.data)
bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
bm.to_mesh(ob.data); bm.free()
for at in list(ob.data.color_attributes):
    ob.data.color_attributes.remove(at)
print('## kaynak', tri(ob), 'ucgen, boyut', [round(d, 2) for d in ob.dimensions])

if mod == 'yeni':
    hi_t, m_t, l_t = nums[0], nums[1], nums[2]
    cpx = nums[3] if len(nums) > 3 else 2048
    npx = nums[4] if len(nums) > 4 else 1024
    # malzemeyi sadeleştir: renk + normal, sabit pürüzlülük (oyundaki öbür modellerle aynı düzen)
    mat = ob.data.materials[0]
    nt = mat.node_tree
    bsdf = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')

    def kaynak_img(sock):
        if not sock.is_linked:
            return None
        n = sock.links[0].from_node
        seen = 0
        while n and n.type != 'TEX_IMAGE' and seen < 6:
            seen += 1
            nxt = None
            for i in n.inputs:
                if i.is_linked:
                    nxt = i.links[0].from_node
                    if nxt.type in ('TEX_IMAGE', 'NORMAL_MAP', 'SEPARATE_COLOR', 'MIX', 'MIX_RGB'):
                        break
            n = nxt
        return n.image if n and n.type == 'TEX_IMAGE' else None

    ci, ni = kaynak_img(bsdf.inputs['Base Color']), kaynak_img(bsdf.inputs['Normal'])
    m2 = bpy.data.materials.new(os.path.basename(onek) + '_M'); m2.use_nodes = True
    b2 = m2.node_tree.nodes['Principled BSDF']; b2.inputs['Roughness'].default_value = 0.78; b2.inputs['Metallic'].default_value = 0.0
    if ci:
        if max(ci.size) > cpx:
            ci.scale(cpx, cpx)
        t = m2.node_tree.nodes.new('ShaderNodeTexImage'); t.image = ci
        m2.node_tree.links.new(t.outputs[0], b2.inputs['Base Color'])
    if ni and npx > 0:
        if max(ni.size) > npx:
            ni.scale(npx, npx)
        ni.colorspace_settings.name = 'Non-Color'
        t = m2.node_tree.nodes.new('ShaderNodeTexImage'); t.image = ni
        nm = m2.node_tree.nodes.new('ShaderNodeNormalMap')
        m2.node_tree.links.new(t.outputs[0], nm.inputs['Color']); m2.node_tree.links.new(nm.outputs[0], b2.inputs['Normal'])
    ob.data.materials.clear(); ob.data.materials.append(m2)
    hi = azalt(ob, hi_t, 'hi')
    yaz(hi, onek + '.glb', True)
    taban = hi
else:
    m_t, l_t = nums[0], nums[1]
    taban = ob
yaz(azalt(taban, m_t, 'orta'), onek + '_M.glb', False)
yaz(azalt(taban, l_t, 'uzak'), onek + '_L.glb', False)
