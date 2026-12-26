# hepsi.pkl (uret100.py) → Ali_Animasyon.blend: Ali'nin iskeleti ve bütün hareketler ayrı Action olarak. kullanım: python blend100.py -- hepsi.pkl <Ali.glb> <ali69.js> <kosuklip.js> cikti.blend
import sys,bpy,json,re,base64,pickle,numpy as np
from mathutils import Quaternion,Vector,Matrix
PK,GLB,SUR,KEM,CIK=sys.argv[sys.argv.index('--')+1:]
C=pickle.load(open(PK,'rb')); t=open(SUR).read(); D=json.JSONDecoder().raw_decode(t,t.index('{',t.index('const ALI69')))[0]
KEMIK=json.loads(re.search(r'KEMIK = (\[.*?\])',open(KEM).read(),re.S)[1].replace("'",'"'))
for k,c in D.items(): C[k]=c
g=dict(D['Ali_Prone_Crawl_F']); K=g['k']; q=np.frombuffer(base64.b64decode(g['q']),'<i2').reshape(22,K,4)[:,::-1]; p=np.frombuffer(base64.b64decode(g['p']),'<i2').reshape(K,3)[::-1]
g['q']=base64.b64encode(q.tobytes()).decode(); g['p']=base64.b64encode(p.tobytes()).decode(); C['Ali_Prone_Crawl_B']=g
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=GLB); sc=bpy.context.scene; sc.render.fps=30
A=[o for o in bpy.data.objects if o.type=='ARMATURE'][0]
if A.animation_data: A.animation_data_clear()
for a in list(bpy.data.actions): bpy.data.actions.remove(a)
b=open(GLB,'rb').read(); J=json.loads(b[20:20+int.from_bytes(b[12:16],'little')]); N={n.get('name'):n for n in J['nodes']}
A.animation_data_create(); A.rotation_mode='QUATERNION'
G=lambda q:Quaternion((q[3],q[0],q[1],q[2]))
# glTF yerel dönüş → Blender poz: aynı düğümün dinlenme dönüşüne göre fark, kemiğin kendi ekseninde (glTF aktarıcısı kemik eksenini değiştirirse o fark da hesaba katılır)
W={}
def dunya(i,M):
    n=J['nodes'][i]; m=M@Matrix.LocRotScale(Vector(n.get('translation',(0,0,0))),G(n.get('rotation',(0,0,0,1))),Vector(n.get('scale',(1,1,1)))); W[n.get('name')]=m
    for c in n.get('children',[]): dunya(c,m)
for r in J['scenes'][0]['nodes']: dunya(r,Matrix())
Y=Matrix(((1,0,0,0),(0,0,-1,0),(0,1,0,0),(0,0,0,1))) # y yukarı → z yukarı
FARK={k:(Y@W[k]).to_quaternion().inverted()@(A.matrix_world@A.data.bones[k].matrix_local).to_quaternion() for k in KEMIK}
UST={}
for n in J['nodes']:
    for c in n.get('children',[]): UST[J['nodes'][c].get('name')]=n.get('name')
s=0
for ad in sorted(C):
    c=C[ad]; K=c['k']; q=np.frombuffer(base64.b64decode(c['q']),'<i2').reshape(22,K,4)/32767.; p=np.frombuffer(base64.b64decode(c['p']),'<i2').reshape(K,3)/30000.; ac=bpy.data.actions.new(ad); ac.use_fake_user=True; A.animation_data.action=ac; dong=not c.get('t'); T=c['s']*30; n=K if dong else K-1
    for i,k in enumerate(KEMIK):
        pb=A.pose.bones[k]; pb.rotation_mode='QUATERNION'; r0=G(N[k].get('rotation',(0,0,0,1))); F=FARK[k]; on=None
        for j in range(n+1):
            pb.rotation_quaternion=F.inverted()@(r0.inverted()@G(q[i,j%K]))@F
            if on and on.dot(pb.rotation_quaternion)<0: pb.rotation_quaternion.negate()
            on=pb.rotation_quaternion.copy(); pb.keyframe_insert('rotation_quaternion',frame=1+T*j/n)
            if k=='Hips': u=Y@W[UST[k]]; d=u.to_3x3()@(Vector(p[j%K])-Vector(N[k].get('translation',(0,0,0)))); pb.location=(A.matrix_world@A.data.bones[k].matrix_local).to_3x3().inverted()@d; pb.keyframe_insert('location',frame=1+T*j/n)
    ac.use_frame_range=True; ac.frame_start=1; ac.frame_end=1+T; ac.use_cyclic=dong
    if 'd' in c: ac['yon_derece']=c['d']
    ac['dogal_hiz']=c['v']; ac['sure_sn']=c['s']; s+=1
A.name='Ali_Iskelet'; A.animation_data.action=bpy.data.actions['Ali_Kos_F']; sc.frame_start=1; sc.frame_end=22
bpy.ops.wm.save_as_mainfile(filepath=CIK,compress=True); print('hareket',s,[a.name for a in bpy.data.actions][:6],[o.name for o in bpy.data.objects])
