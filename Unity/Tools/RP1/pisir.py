# Kaplama pişirme (Blender/Cycles): düz renkli parçalardan tek doku. Renk referanstan ölçülür; burada köşe gölgesi (AO), kenar parlaması (bevel normali),
# yumuşak stüdyo ışığı, sedef taneciği ve saten parlaması dokuya işlenir. Oyunda ışık yalnız koyuluğu değiştirir (rpmodel.js).
import bpy, numpy as np, os
from rpm import *
def _dug(nt,t,**k):
    n=nt.nodes.new(t)
    for a,b in k.items(): setattr(n,a,b)
    return n
def pisir(s,yol,hedef=.4,hata=.002,en=1024,ornek=10,ao=.10,kenar=.006,resim=None,kalite=88,isik=(-.38,.80,.46),tane=700.,aci=66,yogun=1.,buyut=2.2,isikli=0.):
    """s: Mod. resim: (dosya) → doku ağırlığı 1 olan köşeler bu görseli kendi uv'siyle taşır. Döner: yeni diziler (P,N,C,M,S,U,T)"""
    P,N,C,M,S_,U,T=s.normal(); O=np.c_[N*.25,C*.5,M*.3,U*S_[:,4:5]*.5]; T=sade(P,O,T,[[hedef,hata]])[0] if hedef<1 else T
    k=np.unique(T); y=np.full(len(P),-1); y[k]=np.arange(len(k)); P,N,C,M,S_,U=[a[k] for a in(P,N,C,M,S_,U)]; T=y[T]; T=T[(T[:,0]!=T[:,1])&(T[:,1]!=T[:,2])&(T[:,0]!=T[:,2])]
    bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene; me=bpy.data.meshes.new('m'); me.from_pydata(P.tolist(),[],T.tolist()); ob=bpy.data.objects.new('m',me); sc.collection.objects.link(ob); bpy.context.view_layer.objects.active=ob; ob.select_set(True)
    nT=len(me.polygons); assert nT==len(T); me.shade_smooth(); me.normals_split_custom_set(N[T.reshape(-1)].tolist())
    lin=lambda c:np.where(c<=.04045,c/12.92,((c+.055)/1.055)**2.4)
    def oz(ad,A,tur='FLOAT_COLOR'): a=me.attributes.new(ad,tur,'POINT'); a.data.foreach_set('color',np.c_[A,np.ones((len(A),4-A.shape[1]))].astype('f4').ravel()) 
    oz('renk',lin(C)); oz('mal',M[:,:3]); oz('ek',np.c_[S_[:,4],S_[:,3]/10,M[:,3]])
    u0=me.uv_layers.new(name='ref'); u0.data.foreach_set('uv',(np.c_[U[:,0],1-U[:,1]][T.reshape(-1)]).astype('f4').ravel())
    u1=me.uv_layers.new(name='atlas'); me.uv_layers.active=u1; bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.smart_project(angle_limit=np.radians(aci),island_margin=2.2/en,area_weight=.0,correct_aspect=False); bpy.ops.object.mode_set(mode='OBJECT'); w=(S_[:,4][T].mean(1)>.5)|(M[:,3][T].mean(1)>.3) # görselden gelen ve taş yüzeyler dokuda daha çok yer alır
    uv=np.empty(nT*6,'f4'); me.uv_layers['atlas'].data.foreach_get('uv',uv); uv=uv.reshape(-1,3,2); uv[w]*=buyut; me.uv_layers['atlas'].data.foreach_set('uv',uv.ravel()); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.uv.select_all(action='SELECT'); bpy.ops.uv.pack_islands(margin=2.2/en,rotate=True); bpy.ops.object.mode_set(mode='OBJECT')
    m=bpy.data.materials.new('p'); m.use_nodes=True; nt=m.node_tree; nt.nodes.clear(); L=nt.links.new; D=lambda t,**k:_dug(nt,t,**k); me.materials.append(m)
    def mat(op,a,b=None,c=None,kis=False):
        n=D('ShaderNodeMath',operation=op,use_clamp=kis)
        for i,x in enumerate((a,b,c)):
            if x is None: continue
            if hasattr(x,'links') or hasattr(x,'is_linked'): L(x,n.inputs[i])
            else: n.inputs[i].default_value=x
        return n.outputs[0]
    def vec(op,a,b): n=D('ShaderNodeVectorMath',operation=op); [L(x,n.inputs[i]) if hasattr(x,'is_linked') else setattr(n.inputs[i],'default_value',x) for i,x in enumerate((a,b))]; return n.outputs['Value' if op=='DOT_PRODUCT' else 'Vector']
    def kars(t,a,b): # a→b renk karışımı
        n=D('ShaderNodeMix',data_type='RGBA',clamp_factor=True); [L(x,n.inputs[i]) if hasattr(x,'is_linked') else setattr(n.inputs[i],'default_value',x) for i,x in((0,t),(6,a),(7,b))]; return n.outputs[2]
    def carp(a,f): n=D('ShaderNodeVectorMath',operation='SCALE'); L(a,n.inputs[0]); L(f,n.inputs['Scale']); return n.outputs[0]
    at=lambda ad:D('ShaderNodeVertexColor',layer_name=ad).outputs[0]; ayir=lambda c:(lambda n:(L(c,n.inputs[0]),n.outputs)[1])(D('ShaderNodeSeparateColor'))
    renk=at('renk'); ml=ayir(at('mal')); ek=ayir(at('ek')); met,pur=ml[0],ml[1]; ekr=ek[0]; ek=[mat('MULTIPLY',ek[0],1.-isikli) if isikli else ek[0],ek[1],ek[2]]; geo=D('ShaderNodeNewGeometry'); bv=D('ShaderNodeBevel',samples=4); bv.inputs[0].default_value=kenar; nb=bv.outputs[0]; nd_=geo.outputs['Normal']
    if resim: im=D('ShaderNodeTexImage',image=bpy.data.images.load(resim)); uvn=D('ShaderNodeUVMap',uv_map='ref'); L(uvn.outputs[0],im.inputs[0]); renk=kars(ekr,renk,im.outputs[0])
    A=D('ShaderNodeAmbientOcclusion',samples=6); A.inputs['Distance'].default_value=ao; g=mat('POWER',A.outputs['AO'],1.25*yogun); g2=D('ShaderNodeAmbientOcclusion',samples=4); g2.inputs['Distance'].default_value=ao*.18; gi=g2.outputs['AO']
    I=np.array(isik,float); I/=np.linalg.norm(I); H=I+V(0,.15,1.); H/=np.linalg.norm(H); d=vec('DOT_PRODUCT',nb,tuple(I)); wr=mat('MULTIPLY_ADD',d,.5,.5); nx=D('ShaderNodeSeparateXYZ'); L(nb,nx.inputs[0]); on=mat('ADD',mat('MULTIPLY',mat('MAXIMUM',nx.outputs[2],0.),.62),mat('MULTIPLY',mat('MAXIMUM',mat('MULTIPLY',nx.outputs[2],-1.),0.),.40)); isk=mat('MINIMUM',mat('ADD',mat('ADD',.38,on),mat('MULTIPLY',mat('MAXIMUM',nx.outputs[1],-.25),.88)),1.30) # görseldeki ışık: üst açık, ön orta, yanlar koyu
    # kenar parlaması: bevel normali ışığa yüz normalinden daha çok dönüyorsa açık, az dönüyorsa koyu
    ke=mat('SUBTRACT',d,vec('DOT_PRODUCT',nd_,tuple(I))); ay=mat('SUBTRACT',1.,vec('DOT_PRODUCT',nb,nd_)); ken=mat('MULTIPLY_ADD',mat('MINIMUM',mat('MULTIPLY',ay,6.),1.),.30,mat('MULTIPLY',ke,.35))
    tc=D('ShaderNodeTexCoord').outputs['Object']; no=D('ShaderNodeTexNoise'); no.inputs['Scale'].default_value=tane; no.inputs['Detail'].default_value=3.; L(tc,no.inputs['Vector']); nf=no.outputs[0]; n3=D('ShaderNodeTexNoise'); n3.inputs['Scale'].default_value=5.; L(tc,n3.inputs['Vector'])
    de=mat('MULTIPLY',ek[1],10.); boya=mat('COMPARE',de,6.,.3); cila=mat('COMPARE',de,8.,.3); kum=mat('COMPARE',de,3.,.3); tn=mat('MULTIPLY',mat('SUBTRACT',nf,.5),mat('ADD',mat('MULTIPLY',boya,.62),mat('MULTIPLY',kum,.35)))
    par=mat('MULTIPLY',mat('POWER',mat('MAXIMUM',vec('DOT_PRODUCT',nb,tuple(H)),0.),26.),mat('SUBTRACT',1.,pur)); gen=mat('MULTIPLY',mat('SUBTRACT',n3.outputs[0],.5),mat('MULTIPLY',boya,.30))
    # metal: gökyüzü/ufuk bantlı yansıma
    ny=D('ShaderNodeSeparateXYZ'); L(nb,ny.inputs[0]); rp=D('ShaderNodeValToRGB'); cr=rp.color_ramp; cr.elements[0].position=0; cr.elements[0].color=(.42,)*3+(1,); cr.elements[1].position=1; cr.elements[1].color=(1.35,)*3+(1,)
    for p_,v_ in((.28,.46),(.42,.62),(.50,1.30),(.64,.92),(.82,1.75)): e=cr.elements.new(p_); e.color=(v_,)*3+(1,)
    po=D('ShaderNodeSeparateXYZ'); L(tc,po.inputs[0]); dl=mat('SINE',mat('ADD',mat('MULTIPLY',po.outputs[1],62.),mat('MULTIPLY',mat('ADD',po.outputs[0],po.outputs[2]),21.))); L(mat('ADD',mat('MULTIPLY_ADD',mat('ADD',ny.outputs[1],mat('MULTIPLY',ny.outputs[0],-.25)),.42,.5),mat('MULTIPLY',dl,.17)),rp.inputs[0]); mr=mat('MULTIPLY',rp.outputs[0],1.)
    f=mat('ADD',mat('ADD',mat('MULTIPLY_ADD',met,mat('SUBTRACT',mr,isk),isk),mat('MULTIPLY',ken,mat('MULTIPLY_ADD',met,2.2,1.))),mat('ADD',tn,gen)); f=mat('MULTIPLY_ADD',ek[0],mat('SUBTRACT',1.,f),f) # görselden gelen dokunun ışığı zaten boyalı
    f=mat('MULTIPLY_ADD',cila,mat('SUBTRACT',1.,f),f) # cilalı boya: ışığı ve yansıması oyunda hesaplanır, dokuda yalnız köşe gölgesi
    go=mat('MULTIPLY',mat('MULTIPLY_ADD',g,.72,.28),mat('MULTIPLY_ADD',gi,.45,.55)); f=mat('MULTIPLY',f,mat('MULTIPLY_ADD',ek[0],mat('SUBTRACT',1.,go),go)); sat=mat('MULTIPLY',mat('MULTIPLY',kum,mat('LESS_THAN',pur,.4)),mat('POWER',mat('MAXIMUM',mat('SINE',mat('MULTIPLY',wr,9.)),0.),3.)); f=mat('ADD',f,mat('MULTIPLY',sat,.20)) # saten kurdelede ışık bantları
    kv=carp(renk,mat('MAXIMUM',f,.05)); dog=D('ShaderNodeHueSaturation'); L(kv,dog.inputs['Color']); L(mat('MULTIPLY_ADD',mat('MULTIPLY',mat('SUBTRACT',1.,g),mat('SUBTRACT',1.,ek[0])),.28,1.),dog.inputs['Saturation']); son=kars(mat('MULTIPLY',mat('MULTIPLY',par,mat('MULTIPLY',mat('SUBTRACT',1.,cila),mat('SUBTRACT',1.,ek[0]))),mat('MULTIPLY_ADD',met,.35,.62)),dog.outputs[0],(1.,.93,.95,1.))
    em=D('ShaderNodeEmission'); L(son,em.inputs[0]); ou=D('ShaderNodeOutputMaterial'); L(em.outputs[0],ou.inputs[0]); b=bpy.data.images.new('b',en,en,float_buffer=True); b.colorspace_settings.name='Linear Rec.709'; it=D('ShaderNodeTexImage',image=b); nt.nodes.active=it
    sc.render.engine='CYCLES'; sc.cycles.device='CPU'; sc.cycles.samples=ornek; sc.cycles.use_denoising=False; sc.render.bake.margin=6; bpy.ops.object.bake(type='EMIT',margin=6)
    a=np.array(b.pixels[:],'f4').reshape(en,en,4)[::-1,:,:3]; a=np.clip(a,0,1); a=np.where(a<=.0031308,a*12.92,1.055*a**(1/2.4)-.055)
    from PIL import Image; Image.fromarray((a*255+.5).astype(np.uint8)).save(yol,quality=kalite,method=6); print(os.path.basename(yol),en,os.path.getsize(yol)//1024,'KB')
    uv=np.empty(len(T)*6,'f4'); me.uv_layers['atlas'].data.foreach_get('uv',uv); uv=uv.reshape(-1,2); uv[:,1]=1-uv[:,1]; t=T.reshape(-1); Z=np.c_[t,np.round(uv*16384)].astype(np.int64); _,ilk,ti=np.unique(Z,axis=0,return_index=True,return_inverse=True); ti=ti.reshape(-1,3); t=t[ilk]
    Y=S_[t].copy(); Y[:,3]=np.where(Y[:,4]>.5,0,np.where(Y[:,3]==8,8,7)); Y[:,4]=1; return P[t],N[t],C[t],M[t],Y,uv[ilk],ti
