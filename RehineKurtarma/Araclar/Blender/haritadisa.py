import sys; sys.path.insert(0,__import__('os').environ.get('REHINE_IS','/tmp/rehine-is')); from ortak import *
import struct, numpy as np, time
bpy.ops.wm.open_mainfile(filepath=W+'sehir.blend'); K=__import__('os').environ.get('REHINE_DEPO','.')+'/RehineKurtarma/Assets/Rehine/Resources/Model/'; t0=time.time()
UB=np.array(((-1,0,0),(0,0,1),(0,-1,0)),float); mats=[]; obs=[o for o in bpy.data.objects if o.type=='MESH']; b=b''; NV=NT=0; parca=[]
for o in obs:
    me=o.data; me.calc_loop_triangles(); L=len(me.loops); co=np.empty(len(me.vertices)*3,np.float32); me.vertices.foreach_get('co',co); co=co.reshape(-1,3); vi=np.empty(L,np.int32); me.loops.foreach_get('vertex_index',vi)
    uv=np.empty(L*2,np.float32); me.uv_layers[0].data.foreach_get('uv',uv); uv=uv.reshape(-1,2); cl=np.empty(len(me.vertices)*4,np.float32); me.color_attributes['Renk'].data.foreach_get('color',cl); cl=np.clip(cl.reshape(-1,4)*.5*np.array((1,1,1,2)),0,1)
    pn=np.empty(len(me.polygons)*3,np.float32); me.polygons.foreach_get('normal',pn); pn=pn.reshape(-1,3); lt=np.empty(len(me.polygons),np.int32); me.polygons.foreach_get('loop_total',lt); ln=np.repeat(pn,lt,0); ln=np.round(ln*127).astype(np.int8)
    key=np.c_[vi,ln.astype(np.int32)]; u,ix,inv=np.unique(key,axis=0,return_index=True,return_inverse=True); inv=inv.ravel(); T=len(me.loop_triangles); tri=np.empty(T*3,np.int32); me.loop_triangles.foreach_get('loops',tri); tri=inv[tri].reshape(-1,3)[:,::-1]; tm=np.empty(T,np.int32); me.loop_triangles.foreach_get('material_index',tm)
    p=(co[vi[ix]]@UB.T).astype('<f4'); n=np.c_[ln[ix].astype(float)@UB.T,np.zeros(len(ix))].round().astype(np.int8); c=(cl[vi[ix]]*255).round().astype(np.uint8); t=uv[ix].astype('<f4')
    # yakin UV kaydirma: buyuk degerler duyarlilik yemesin
    nm=o.name.encode(); sub=[]
    for m in sorted(set(tm)):
        ad=me.materials[m].name[2:]; 
        if ad not in mats: mats.append(ad)
        sub.append((mats.index(ad),tri[tm==m]))
    b+=struct.pack('<B',len(nm))+nm+struct.pack('<2i',len(ix),len(sub))+np.rec.fromarrays([p[:,0],p[:,1],p[:,2],n[:,0],n[:,1],n[:,2],n[:,3],c[:,0],c[:,1],c[:,2],c[:,3],t[:,0],t[:,1]],dtype=[('a','<f4'),('b','<f4'),('c','<f4'),('d','i1'),('e','i1'),('f','i1'),('g','i1'),('h','u1'),('i','u1'),('j','u1'),('k','u1'),('l','<f4'),('m','<f4')]).tobytes()
    for m,f in sub: b+=struct.pack('<2i',m,f.size)+f.astype('<u2' if len(ix)<65536 else '<i4').tobytes()
    NV+=len(ix); NT+=T; parca.append((o.name,len(ix),len(sub)))
h=struct.pack('<2i',0x31484152,len(mats))
for m in mats: h+=struct.pack('<B',len(m))+m.encode()
open(K+'Sehir.bytes','wb').write(h+struct.pack('<i',len(obs))+b); print(len(obs),NV,NT,round(len(b)/1e6,1),'MB',sum(x[2] for x in parca),'cizim',mats,sorted(parca,key=lambda x:-x[1])[:5],round(time.time()-t0,1))
