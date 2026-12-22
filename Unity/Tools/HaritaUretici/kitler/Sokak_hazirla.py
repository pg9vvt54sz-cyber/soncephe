# SON CEPHE - "Sokak" kiti icin Poly Haven kaynaklarinin on hazirligi (ph_kit.py'den ONCE calisir).
#   kullanim: python -I Sokak_hazirla.py -- <Sokak_hazirla.json> <kaynak_klasor (ph/src)> <hedef_klasor (ph/src_Sokak)>
#   Her "is" icin: kaynak gltf acilir, yalniz istenen nesneler tutulur, istenirse nesne basina ucgen azaltilir,
#   ayna kopya / dondurme uygulanir, tek nesnede birlestirilir ve <hedef>/<ad>/<ad>.gltf olarak yazilir
#   (dokular kopyalanmaz; gltf ozgun doku dosyalarina goreli yol ile baglanir, dosya adlari korunur).
#   Hazirlik gerektirmeyen modeller icin hedef klasore kaynak klasorun simgesel baglantisi konur ("bagla").
# is alanlari:
#   ad      : hedef klasor adi (kit json'unda "slug" olarak kullanilir)
#   slug    : Poly Haven kaynagi
#   nesne   : tutulacak nesne adlari (yoksa hepsi)
#   at      : adi bunu iceren malzemelerin yuzleri silinir
#   tri     : {nesne adi: hedef ucgen}  (birlestirmeden once nesne basina azaltma; "*" = digerleri icin oran 0..1)
#   ayna    : [{"nesne": [...], "x": eksen konumu}]  -> nesnelerin x=konum duzlemine gore ayna kopyasi eklenir
#   dondur  : [rx, ry, rz] derece (dunya ekseni, birlestirmeden sonra)
#   tasi    : {nesne adi: [dx, dy, dz]}
import sys, os, json, glob, math
import bpy, bmesh
import numpy as np
from mathutils import Matrix, Vector


def tri_count(ob):
    return sum(len(p.vertices) - 2 for p in ob.data.polygons)


def only(obs):
    bpy.context.view_layer.update()
    for o in bpy.context.view_layer.objects:
        if o is not None:
            o.select_set(o in obs)
    bpy.context.view_layer.objects.active = obs[0]


def main():
    a = sys.argv[sys.argv.index('--') + 1:]
    cfg = json.load(open(a[0], encoding='utf-8')); src, dst = a[1], a[2]
    os.makedirs(dst, exist_ok=True)
    for s in cfg.get('bagla', []):
        p = os.path.join(dst, s)
        if not os.path.lexists(p):
            os.symlink(os.path.abspath(os.path.join(src, s)), p)
    for job in cfg['isler']:
        ad = job['ad']
        bpy.ops.wm.read_factory_settings(use_empty=True)
        g = glob.glob(os.path.join(src, job['slug'], '*.gltf'))
        bpy.ops.import_scene.gltf(filepath=g[0])
        allo = list(bpy.data.objects)
        meshes = [o for o in allo if o.type == 'MESH']
        if job.get('nesne'):
            missing = [n for n in job['nesne'] if n not in bpy.data.objects]
            if missing:
                print('UYARI', ad, 'nesne yok:', missing)
            meshes = [o for o in meshes if o.name in job['nesne']]
        for o in meshes:          # sekil anahtarlari (varsa) atilir: donusum ve azaltma bunlarla calismaz
            if o.data.shape_keys:
                o.shape_key_clear()
        only(meshes)
        bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM')
        bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
        for o in allo:
            if o not in meshes:
                bpy.data.objects.remove(o)
        # malzeme yuzlerini at
        for o in meshes:
            drop = [i for i, m in enumerate(o.data.materials) if m and any(t.lower() in m.name.lower() for t in job.get('at', []))]
            if drop:
                bm = bmesh.new(); bm.from_mesh(o.data)
                bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index in drop], context='FACES')
                bm.to_mesh(o.data); bm.free()
        for n, d in job.get('tasi', {}).items():
            o = bpy.data.objects[n]; o.data.transform(Matrix.Translation(Vector(d)))
        # nesne basina azaltma
        tri = job.get('tri', {})
        for o in meshes:
            n = tri_count(o); t = tri.get(o.name)
            if t is None and '*' in tri:
                t = n * tri['*']
            if t is not None and n > t:
                only([o])
                m = o.modifiers.new('dec', 'DECIMATE'); m.ratio = max(0.002, t / n); m.use_collapse_triangulate = True
                bpy.ops.object.modifier_apply(modifier='dec')
        # ayna kopyalar
        for ay in job.get('ayna', []):
            for n in ay['nesne']:
                o = bpy.data.objects[n]
                c = o.copy(); c.data = o.data.copy(); bpy.context.scene.collection.objects.link(c)
                x0 = ay['x']
                c.data.transform(Matrix.Translation((x0, 0, 0)) @ Matrix.Scale(-1, 4, (1, 0, 0)) @ Matrix.Translation((-x0, 0, 0)))
                c.data.flip_normals()
                meshes.append(c)
        only(meshes)
        if len(meshes) > 1:
            bpy.ops.object.join()
        ob = bpy.context.view_layer.objects.active
        if 'dondur' in job:
            rx, ry, rz = [math.radians(v) for v in job['dondur']]
            ob.data.transform(Matrix.Rotation(rz, 4, 'Z') @ Matrix.Rotation(ry, 4, 'Y') @ Matrix.Rotation(rx, 4, 'X'))
        ob.name = ad; ob.data.name = ad
        V = np.array([v.co[:] for v in ob.data.vertices])
        d = os.path.join(dst, ad); os.makedirs(d, exist_ok=True)
        only([ob])
        bpy.ops.export_scene.gltf(filepath=os.path.join(d, ad + '.gltf'), export_format='GLTF_SEPARATE', use_selection=True,
                                  export_keep_originals=True, export_yup=True, export_animations=False, export_apply=True)
        print('HAZIR', ad, tri_count(ob), 'ucgen', 'min', V.min(0).round(3).tolist(), 'max', V.max(0).round(3).tolist(), flush=True)


main()
