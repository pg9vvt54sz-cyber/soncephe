#!/usr/bin/env python3
"""tutus_sim.py'nin kare.npz dosyasından resim çizer (bpy, Cycles CPU). python tutus_ciz.py <klasör> [ad ön eki…]"""
import sys, bpy, math, numpy as np
from mathutils import Vector
D = sys.argv[1]; z = np.load(D + '/kare.npz'); on = tuple(sys.argv[2:]); AD = [k[2:] for k in z.files if k.startswith('g_') and (not on or k[2:].startswith(on))]
bpy.ops.wm.read_factory_settings(use_empty=True); S = bpy.context.scene; S.render.engine = 'CYCLES'; S.cycles.samples = 6; S.cycles.use_denoising = False; S.render.resolution_x = 220 * len(AD); S.render.resolution_y = 640; S.render.film_transparent = False
W = bpy.data.worlds.new('w'); S.world = W; W.use_nodes = True; W.node_tree.nodes['Background'].inputs[0].default_value = (.75, .8, .9, 1); W.node_tree.nodes['Background'].inputs[1].default_value = .7
def mal(ad, c): m = bpy.data.materials.new(ad); m.use_nodes = True; m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value = (*c, 1); m.node_tree.nodes['Principled BSDF'].inputs['Roughness'].default_value = .7; return m
MG, MS = mal('g', (.55, .5, .42)), mal('s', (.6, .07, .05))
def ag(ad, v, f, m, kay, don): # web (x, y, z) → blender (x, -z, y)
    c, s = math.cos(don), math.sin(don); x, y, q = v[:, 0] * c + v[:, 2] * s, v[:, 1], -v[:, 0] * s + v[:, 2] * c; k = bpy.data.meshes.new(ad); k.from_pydata(np.c_[x + kay[0], -q, y + kay[1]].tolist(), [], f.tolist()); k.polygons.foreach_set('use_smooth', [True] * len(k.polygons)); k.materials.append(m); o = bpy.data.objects.new(ad, k); S.collection.objects.link(o)
for i, a in enumerate(AD):
    for sat, don in enumerate((math.radians(-35), math.radians(-90))): # üstte önden çapraz (sağ yanı), altta yandan
        ag(a, z['g_' + a], z['yuz'], MG, (i * .75, -2.05 * sat), don); ag(a + 's', z['s_' + a], z['syuz'], MS, (i * .75, -2.05 * sat), don)
c = bpy.data.cameras.new('c'); c.type = 'ORTHO'; c.ortho_scale = max(.75 * len(AD), 640 / 220 * .75 * 1.0 if len(AD) < 3 else 0); o = bpy.data.objects.new('c', c); S.collection.objects.link(o); o.location = ((len(AD) - 1) * .375, -20, -.08); o.rotation_euler = (math.pi / 2, 0, 0); S.camera = o
L = bpy.data.lights.new('l', 'SUN'); L.energy = 3; lo = bpy.data.objects.new('l', L); lo.rotation_euler = (math.radians(50), math.radians(-25), 0); S.collection.objects.link(lo); S.view_settings.view_transform = 'Standard'
S.render.resolution_y = int(S.render.resolution_x * 4.2 / c.ortho_scale); S.render.filepath = D + '/' + (on[0] if on else 'hepsi') + '.png'; bpy.ops.render.render(write_still=True)
