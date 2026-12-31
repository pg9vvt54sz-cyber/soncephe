from yukle import *
bos(); J=json.load(open(__import__('os').environ.get('REHINE_IS','/tmp/rehine-is')+'/dn/poz.json')); [kisi(k) for k in J['kisi']]; m=bpy.data.materials.new('z'); bpy.ops.mesh.primitive_plane_add(size=60); isik(); c=UB@np.array((4.3,4.6,-13.5)); h=UB@np.array((4.3,.35,-2.6)); kamera(tuple(c),tuple(h),36); ciz(W+'poz_cs.png',1600,1000,12)
