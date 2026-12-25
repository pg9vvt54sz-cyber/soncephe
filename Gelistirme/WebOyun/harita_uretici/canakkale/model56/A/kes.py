import bpy,sys,json,base64,os,bmesh
S='/tmp/claude-0/s/063057783081/scratchpad/'; K=S+'v32/yedek/site/mj/AskeriKamyon.json'
g=base64.b64decode(json.load(open(K))['glb']); open('/tmp/claude-0/s/063057783081/scratchpad/v56/A/k0.glb','wb').write(g)
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=S+'v56/A/k0.glb')
o=[q for q in bpy.context.scene.objects if q.type=='MESH'][0]; bpy.context.view_layer.objects.active=o; o.select_set(True)
bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM'); bpy.ops.object.transform_apply(location=True,rotation=True,scale=True)
import mathutils
v=[x.co for x in o.data.vertices]; mn=[min(q[i] for q in v) for i in range(3)]; mx=[max(q[i] for q in v) for i in range(3)]; print('sinir',mn,mx)
k=7/max(mx[i]-mn[i] for i in range(3)); cx=(mn[0]+mx[0])/2; cy=(mn[1]+mx[1])/2
for x in o.data.vertices: x.co=((x.co[0]-cx)*k,(x.co[1]-cy)*k,(x.co[2]-mn[2])*k)
# blender: x=x, y=-z(three), z=y
YK=float(sys.argv[-2]); ZK=float(sys.argv[-1]); bm=bmesh.new(); bm.from_mesh(o.data)
# yatay kesit: kasanın duvarı YK yüksekliğinde düz kesilir
sec=[f for f in bm.faces if -f.calc_center_median().y<ZK]
geo=list({v for f in sec for v in f.verts})+list({e for f in sec for e in f.edges})+sec
bmesh.ops.bisect_plane(bm,geom=geo,plane_co=(0,0,YK),plane_no=(0,0,1),clear_outer=False)
sil=[f for f in bm.faces if -f.calc_center_median().y<ZK and f.calc_center_median().z>YK]; bmesh.ops.delete(bm,geom=sil,context='FACES')
# yerde kalan tekerlek halkaları (kendi tekerlerimiz takılır)
sil=[f for f in bm.faces if f.calc_center_median().z<.62 and abs(f.calc_center_median().x)>.75 and not(-f.calc_center_median().y<-2.75) and not (-f.calc_center_median().y>2.9)]; print('teker artığı',len(sil)); bmesh.ops.delete(bm,geom=sil,context='FACES')
bm.to_mesh(o.data); bm.free()
import collections
h=collections.Counter()
for f in o.data.polygons:
    c=f.center
    if -c.y<ZK: h[round(c.z*5)/5]+=1
print('yükseklik dağılımı',sorted(h.items()))
xs=[abs(v.co.x) for v in o.data.vertices if -v.co.y<0 and v.co.z>1.2]; zs=[-v.co.y for v in o.data.vertices if v.co.z>1.2 and -v.co.y<ZK]; print('kasa x',max(xs),'z',min(zs),max(zs),'üçgen',len(o.data.polygons))
for im in bpy.data.images:
    if im.size[0]>1024: im.scale(1024,1024)
    print(im.name,im.size[:])
o.name='AskeriKamyon'; bpy.ops.export_scene.gltf(filepath=S+'v56/A/k1.glb',export_format='GLB',export_image_format='JPEG',export_jpeg_quality=82,export_yup=True)
g=open(S+'v56/A/k1.glb','rb').read(); json.dump({'glb':base64.b64encode(g).decode()},open(S+'web/site/mj/AskeriKamyon.json','w')); print('glb',len(g))
