import bpy,json,math
from mathutils import Vector
bpy.ops.wm.read_factory_settings(use_empty=True); D=json.load(open('/tmp/claude-0/s/063057783081/scratchpad/v56/M/g2.json'))
for k,o in enumerate(D):
    p=o['p'];n=len(p)//3;V=[(-p[i*3],p[i*3+2],p[i*3+1]) for i in range(n)]  # x ayna: sol el
    V=[(v[0]+k*9,v[1],v[2]) for v in V];F=[(i+2,i+1,i) for i in range(0,n,3)];me=bpy.data.meshes.new('m');me.from_pydata(V,[],F);a=me.color_attributes.new('C','FLOAT_COLOR','POINT')
    for i in range(n): a.data[i].color=(*o['c'][i*3:i*3+3],1)
    ob=bpy.data.objects.new('o',me);bpy.context.collection.objects.link(ob);mt=bpy.data.materials.new('x');mt.use_nodes=True;nt=mt.node_tree;at=nt.nodes.new('ShaderNodeVertexColor');at.layer_name='C';nt.links.new(at.outputs[0],nt.nodes['Principled BSDF'].inputs['Base Color']);nt.nodes['Principled BSDF'].inputs['Roughness'].default_value=.6;me.materials.append(mt)
bpy.ops.mesh.primitive_plane_add(size=20);w=bpy.data.worlds.new('w');bpy.context.scene.world=w;w.use_nodes=True;w.node_tree.nodes['Background'].inputs[0].default_value=(.55,.6,.7,1)
l=bpy.data.lights.new('s','SUN');l.energy=3;lo=bpy.data.objects.new('s',l);lo.rotation_euler=(.8,.3,.6);bpy.context.collection.objects.link(lo)
sc=bpy.context.scene;sc.render.engine='CYCLES';sc.cycles.samples=12;sc.render.resolution_x=640;sc.render.resolution_y=480
c=bpy.data.cameras.new('c');co=bpy.data.objects.new('c',c);bpy.context.collection.objects.link(co);sc.camera=co;c.lens=40
for i,(e,t) in enumerate([((-4.6,-5.2,2.6),(.3,-.2,1)),((5.0,4.2,2.1),(0,.6,1)),((9+1.6,-3.6,2.1),(9,-.6,1.2)),((9-2.4,-2.3,1.9),(9,-.3,1.2)),((18-5,-5,2.5),(18,0,1))]):
    co.location=e;co.rotation_euler=(Vector(t)-Vector(e)).to_track_quat('-Z','Y').to_euler();sc.render.filepath=f'/tmp/claude-0/s/063057783081/scratchpad/v56/g/M_obus{i}.png';bpy.ops.render.render(write_still=True)
