# nişangâh camının yeri: pencere boyunca z ışınları
import bpy,sys; from mathutils import Vector
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath='/tmp/claude-0/s/063057783081/scratchpad/v29/tripo/durbun_refleks.glb'); o=[o for o in bpy.context.scene.objects if o.type=='MESH'][0]; o.data.transform(o.matrix_world); o.matrix_world.identity() if 0 else None
from mathutils.bvhtree import BVHTree; b=BVHTree.FromPolygons([v.co for v in o.data.vertices],[p.vertices for p in o.data.polygons])
def isin(x,y):
    L=[]; p=Vector((x,-1,y)); 
    for _ in range(12):
        h=b.ray_cast(p,Vector((0,1,0)))
        if h[0] is None: break
        L.append(round(-h[0].y,3)); p=h[0]+Vector((0,1e-4,0))
    return L
for y in (.03,.06,.08,.34,.36,.38,.42,.46,.5,.54,.58,.62,.64,.655): print(y,[isin(x,y) for x in (0,.1,-.1,.15,-.15,.17,-.17,.19,-.19)][:9])
