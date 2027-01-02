#!/usr/bin/env python3
"""film.py'nin kare.npz'sinden film şeritleri çizer (bpy, Cycles CPU). python film_ciz.py <klasör> <film adı…>  → <ad>.png. Kutulu filmlerde engelin kesiti de çizilir. AC=-145 (arkadan çapraz, oyuncunun gördüğü) · -90 yandan · -35 önden çapraz"""
import json, math, os, sys
import warnings; warnings.simplefilter('ignore'); import bpy, numpy as np
D = sys.argv[1]; z = np.load(D + '/kare.npz'); B = json.loads(str(z['bilgi'])); AC = [float(x) for x in os.environ.get('AC', '-145,-90').split(',')]; AR = .95; BOY = 2.25
bpy.ops.wm.read_factory_settings(use_empty=True); S = bpy.context.scene; S.render.engine = 'CYCLES'; S.cycles.samples = 6; S.cycles.use_denoising = False; S.render.film_transparent = False; S.view_settings.view_transform = 'Standard'
W = bpy.data.worlds.new('w'); S.world = W; W.use_nodes = True; W.node_tree.nodes['Background'].inputs[0].default_value = (.75, .8, .9, 1); W.node_tree.nodes['Background'].inputs[1].default_value = .7
def mal(ad, c): m = bpy.data.materials.new(ad); m.use_nodes = True; n = m.node_tree.nodes['Principled BSDF']; n.inputs['Base Color'].default_value = (*c, 1); n.inputs['Roughness'].default_value = .7; return m
MG, MS, MY, MK = mal('g', (.55, .5, .42)), mal('s', (.6, .07, .05)), mal('y', (.2, .28, .2)), mal('k', (.30, .22, .20))
def ag(v, f, m, kay, don):
    c, s = math.cos(don), math.sin(don); x, y, q = v[:, 0] * c + v[:, 2] * s, v[:, 1], -v[:, 0] * s + v[:, 2] * c; k = bpy.data.meshes.new('m'); k.vertices.add(len(v)); k.vertices.foreach_set('co', np.c_[x + kay[0], -q, y + kay[1]].ravel()); k.loops.add(f.size); k.loops.foreach_set('vertex_index', f.ravel()); k.polygons.add(len(f)); k.polygons.foreach_set('loop_start', np.arange(0, f.size, 3)); k.polygons.foreach_set('loop_total', np.full(len(f), 3)); k.polygons.foreach_set('use_smooth', np.ones(len(f), bool)); k.update(); k.materials.append(m); o = bpy.data.objects.new('o', k); S.collection.objects.link(o)
L = bpy.data.lights.new('l', 'SUN'); L.energy = 3; lo = bpy.data.objects.new('l', L); lo.rotation_euler = (math.radians(50), math.radians(-25), 0); cam = bpy.data.cameras.new('c'); cam.type = 'ORTHO'; co = bpy.data.objects.new('c', cam)
for ad in sys.argv[2:]:
    [S.collection.objects.unlink(o) for o in list(S.collection.objects)]; [bpy.data.objects.remove(o) for o in list(bpy.data.objects) if o.type == 'MESH']; [bpy.data.meshes.remove(m) for m in list(bpy.data.meshes)]; S.collection.objects.link(lo); S.collection.objects.link(co); S.camera = co
    K = [k for k in B['kare'] if k['a'].split('|')[0] == ad]; sil = B['silah'][ad]; en = len(K); ku = (B.get('kutu') or {}).get(ad); AR, BOY = (1.5, max(b[5] for b in ku if b[0] < 0 < b[1] and b[4] == 0) + (1.45 if ku[0][5] < 1 else 2.15)) if ku and 'kok' in K[0] else (.95, 2.25)
    for sat, d in enumerate(AC):
        for i, k in enumerate(K):
            yer = (i * AR, -BOY * sat)
            if ku and 'kok' in k: # engelin kesiti gövdenin arkasında çizilir
                for b in ku:
                    z0, z1 = max(b[2] - k['kok'][2], -.72), min(b[3] - k['kok'][2], .72)
                    if b[0] < 0 < b[1] and z1 > z0: y0, y1 = b[4] - k['kok'][1] * k['tas'], min(b[5], BOY - .25); xa = .7 * (1 if d > 0 else -1); ag(np.array([[x, y, q] for x in (xa, xa * 1.02) for y in (y0, y1) for q in (z0, z1)], float), np.array([[0, 1, 3], [0, 3, 2], [4, 7, 5], [4, 6, 7], [0, 4, 5], [0, 5, 1], [2, 3, 7], [2, 7, 6], [0, 2, 6], [0, 6, 4], [1, 5, 7], [1, 7, 3]]), MK, yer, math.radians(d))
            ag(z['g|' + k['a']], z['yuz'], MG, yer, math.radians(d))
            if 's|' + k['a'] in z: ag(z['s|' + k['a']], z['yuz_' + sil], MS, yer, math.radians(d))
            if k.get('esya'): ag(z['e|' + k['a']], z['yuz_' + k['esya']], MS, yer, math.radians(d))
        x0, x1 = -AR * .5, (en - .5) * AR; ag(np.array([[x0, 0, .6], [x1, 0, .6], [x1, -.03, .6], [x0, -.03, .6]], float), np.array([[0, 1, 2], [0, 2, 3]]), MY, (0, -BOY * sat), 0)
    gen = en * AR; yuk = BOY * len(AC); cam.ortho_scale = max(gen, yuk); S.render.resolution_x = int(gen * 130); S.render.resolution_y = int(yuk * 130); co.location = ((en - 1) * AR / 2, -20, BOY - .2 - yuk / 2); co.rotation_euler = (math.pi / 2, 0, 0); S.render.filepath = f'{D}/{ad}.png'; bpy.ops.render.render(write_still=True); print('CIZ', ad, ' | '.join(f"{k['t']:.2f} {k['dur'].split(' | ')[0]}" for k in K))
