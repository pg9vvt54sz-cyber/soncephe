from ortak import *
def U(x,y,z): return Vector((-x,-z,y))
def hava(sis=True,gun=3.2):
    sc=bpy.context.scene; w=bpy.data.worlds.new('gok'); sc.world=w; w.use_nodes=True; t=w.node_tree; [t.nodes.remove(n) for n in list(t.nodes)]
    o=t.nodes.new('ShaderNodeOutputWorld'); b=t.nodes.new('ShaderNodeBackground'); e=t.nodes.new('ShaderNodeTexEnvironment'); e.image=bpy.data.images.load(W+'ph/gok.hdr'); h=t.nodes.new('ShaderNodeHueSaturation'); h.inputs['Saturation'].default_value=.45; mx=t.nodes.new('ShaderNodeMix'); mx.data_type='RGBA'; mx.inputs[0].default_value=.35; mx.inputs[7].default_value=(.75,.66,.54,1)
    t.links.new(e.outputs[0],h.inputs['Color']); t.links.new(h.outputs[0],mx.inputs[6]); t.links.new(mx.outputs[2],b.inputs[0]); b.inputs[1].default_value=.75; t.links.new(b.outputs[0],o.inputs[0])
    l=bpy.data.lights.new('g','SUN'); l.energy=gun; l.angle=.012; l.color=(1,.90,.76); s=bpy.data.objects.new('g',l); s.rotation_euler=Vector((.55,-.45,.62)).to_track_quat('Z','Y').to_euler(); bpy.context.collection.objects.link(s)
def cizsis(yol,w,h,s,yog=150,renk=(196,182,160)):
    # derinlik gecisiyle toz sisi
    from PIL import Image; import numpy as np
    sc=bpy.context.scene; vl=sc.view_layers[0]; vl.use_pass_z=True; ciz(yol,w,h,s)
def oyunisigi(ORT=(.52,.53,.56),ZEM=(.42,.38,.33)):
    """Harita malzemelerini oyunun golgelendiricisine esitler: gunes+golge Diffuse'tan, ortam isigi kose AO'sundan"""
    for m in bpy.data.materials:
        if not m.name.startswith('H_') or m.get('oy'): continue
        m['oy']=1; t=m.node_tree; p=[n for n in t.nodes if n.type=='BSDF_PRINCIPLED'][0]; al=p.inputs['Base Color'].links[0].from_socket; no=p.inputs['Normal'].links[0].from_socket; out=[n for n in t.nodes if n.type=='OUTPUT_MATERIAL'][0]
        d=t.nodes.new('ShaderNodeBsdfDiffuse'); t.links.new(al,d.inputs[0]); t.links.new(no,d.inputs['Normal']); v=[n for n in t.nodes if n.type=='VERTEX_COLOR'][0]
        g=t.nodes.new('ShaderNodeNewGeometry'); sx=t.nodes.new('ShaderNodeSeparateXYZ'); t.links.new(g.outputs['Normal'],sx.inputs[0]); mr=t.nodes.new('ShaderNodeMapRange'); mr.inputs[1].default_value=-1; t.links.new(sx.outputs[2],mr.inputs[0]); mx=t.nodes.new('ShaderNodeMix'); mx.data_type='RGBA'; mx.inputs[6].default_value=(*ZEM,1); mx.inputs[7].default_value=(*ORT,1); t.links.new(mr.outputs[0],mx.inputs[0])
        a=t.nodes.new('ShaderNodeMapRange'); a.inputs[3].default_value=.52; t.links.new(v.outputs['Alpha'],a.inputs[0])
        c=t.nodes.new('ShaderNodeMix'); c.data_type='RGBA'; c.blend_type='MULTIPLY'; c.inputs[0].default_value=1; t.links.new(al,c.inputs[6]); t.links.new(mx.outputs[2],c.inputs[7]); e=t.nodes.new('ShaderNodeEmission'); t.links.new(c.outputs[2],e.inputs[0]); t.links.new(a.outputs[0],e.inputs[1]); ad=t.nodes.new('ShaderNodeAddShader'); t.links.new(d.outputs[0],ad.inputs[0]); t.links.new(e.outputs[0],ad.inputs[1]); t.links.new(ad.outputs[0],out.inputs[0])
        m.cycles.emission_sampling='NONE'
def oyunciz(yol,w=1280,h=720,s=10,poz=0.35,sis=True):
    sc=bpy.context.scene; ham=W+'ham_'+os.path.basename(yol)[:-4]; sc.view_layers[0].use_pass_mist=True; sc.world.mist_settings.start=8; sc.world.mist_settings.depth=230; sc.world.mist_settings.falloff='LINEAR'
    r=sc.render; r.engine='CYCLES'; sc.cycles.samples=s; sc.cycles.use_denoising=True; sc.cycles.max_bounces=0 if False else 1; sc.cycles.diffuse_bounces=0; r.resolution_x=w; r.resolution_y=h; r.resolution_percentage=100; sc.view_settings.view_transform='AgX'; sc.view_settings.look='AgX - Medium High Contrast'; sc.view_settings.exposure=poz
    r.film_transparent=False; ng=None
    r.filepath=yol; bpy.ops.render.render(write_still=True)
