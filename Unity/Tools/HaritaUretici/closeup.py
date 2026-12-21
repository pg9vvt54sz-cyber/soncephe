import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import bgen_run as R
import bgen_variants as V
args = sys.argv[sys.argv.index('--') + 1:]
name = args[0]; cam = tuple(map(float, args[1].split(','))); tgt = tuple(map(float, args[2].split(','))); lens = float(args[3]) if len(args) > 3 else 35
for n, fn, a, kw in V.VARIANTS:
    if n == name:
        R.build_one(fn, ((n,) + tuple(a), kw), verify=False, preview=False, export=False)
        R.setup_render()
        for ob in bpy.context.scene.objects:
            if ob.name.endswith(('_COL', '_LOD1', '_LOD2')):
                ob.hide_render = True
        R.render(f'{R.PREV}/{name}_close.png', cam, tgt, lens)
