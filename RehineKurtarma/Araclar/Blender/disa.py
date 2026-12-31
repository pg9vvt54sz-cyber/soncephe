import sys; sys.path.insert(0,__import__('os').environ.get('REHINE_IS','/tmp/rehine-is')); from ortak import *
import struct, numpy as np
bpy.ops.wm.open_mainfile(filepath=W+'son.blend'); K=__import__('os').environ.get('REHINE_DEPO','.')+'/RehineKurtarma/Assets/Rehine/Resources/Model/'; os.makedirs(K,exist_ok=True)
MR=Matrix(((-1,0,0,0),(0,0,1,0),(0,-1,0,0),(0,0,0,1))); MI=MR.inverted()
def yz(s): b=s.encode(); return struct.pack('<B',len(b))+b
def ag(o,bones=None):
    me=o.data; me.calc_loop_triangles(); L=len(me.loops); co=np.empty(len(me.vertices)*3,np.float32); me.vertices.foreach_get('co',co); co=co.reshape(-1,3); mw=o.matrix_world if bones is None else Matrix(); vi=np.empty(L,np.int32); me.loops.foreach_get('vertex_index',vi)
    nr=np.array([c.vector[:] for c in me.corner_normals],np.float32); uv=np.empty(L*2,np.float32); me.uv_layers.active.data.foreach_get('uv',uv); uv=uv.reshape(-1,2)
    A=np.array(mw.to_3x3()); co=co@A.T+np.array(mw.to_translation()); nr=nr@A.T
    key=np.c_[vi,np.round(uv*4096).astype(np.int64),np.round(nr*24).astype(np.int64)]; u,ix,inv=np.unique(key,axis=0,return_index=True,return_inverse=True); inv=inv.ravel()
    tri=np.empty(len(me.loop_triangles)*3,np.int32); me.loop_triangles.foreach_get('loops',tri); tri=inv[tri].reshape(-1,3)[:,::-1]
    R=np.array(MR.to_3x3()); p=(co[vi[ix]]@R.T).astype('<f4'); n=(nr[ix]@R.T).astype('<f4'); t=uv[ix].astype('<f4')
    b=struct.pack('<2i',len(ix),len(tri)*3)+p.tobytes()+n.tobytes()+t.tobytes()
    if bones is not None:
        gn=[g.name for g in o.vertex_groups]; bi=np.zeros((len(me.vertices),4),np.uint8); bw=np.zeros((len(me.vertices),4),np.float32)
        for v in me.vertices:
            g=sorted(((x.weight,bones[gn[x.group]]) for x in v.groups if x.weight>.001 and gn[x.group] in bones),reverse=True)[:4]
            for j,(w,k) in enumerate(g): bi[v.index,j]=k; bw[v.index,j]=w
        s=bw.sum(1,keepdims=True); assert (s>0).all(),o.name; bw/=s; q=np.round(bw*255).astype(int); q[:,0]+=255-q.sum(1); b+=bi[vi[ix]].tobytes()+q[vi[ix]].astype(np.uint8).tobytes()
    b+=tri.astype('<i4').tobytes(); return b,len(ix),len(tri)
arm=bpy.data.objects['Ali_I']; ad=[b.name for b in arm.data.bones]; no={n:i for i,n in enumerate(ad)}
def qv(m): t,q,_=m.decompose(); return struct.pack('<7f',*t,q.x,q.y,q.z,q.w)
for k,ii in(('Ali','Ali_I'),('Gurbet','Gurbet_I'),('Terorist','Ali_I')):
    b=struct.pack('<2i',0x314D4B52,3); 
    for l in range(3): x,nv,nt=ag(bpy.data.objects[f'{k}_LOD{l}'],no); b+=x; print(k,l,nv,nt)
    open(K+k+'.bytes','wb').write(b)
for k in('Tufek','Tabanca','Bicak','Zirhli'):
    b=struct.pack('<2i',0x314D4B52,2)
    for l in range(2): x,nv,nt=ag(bpy.data.objects[f'{k}_LOD{l}']); b+=x; print(k,l,nv,nt)
    open(K+k+'.bytes','wb').write(b)
# iskelet: ad, ata, dinlenme (dunya) — iki govde
b=struct.pack('<2i',0x31534B52,len(ad))
for n in ad: b+=yz(n)+struct.pack('<h',no[arm.data.bones[n].parent.name] if arm.data.bones[n].parent else -1)
fark=0
for ii in('Ali_I','Gurbet_I'):
    a=bpy.data.objects[ii]
    for n in ad: b+=qv(MR@a.data.bones[n].matrix_local@MI); fark=max(fark,(a.data.bones[n].matrix_local.to_quaternion().rotation_difference(arm.data.bones[n].matrix_local.to_quaternion())).angle)
print('iki iskelet aci farki',fark)
# hareketler
import json; J=json.load(open(W+'hareket.json')); sc=bpy.context.scene; K2=sorted(J); b2=struct.pack('<2i',0x31484B52,len(K2)); top=0
for h in K2:
    a=bpy.data.actions[h]; arm.animation_data_create() if not arm.animation_data else 0; arm.animation_data.action=a; arm.animation_data.action_slot=a.slots[0]; f0,f1=int(a.frame_range[0]),int(a.frame_range[1]); kk=[]
    for f in range(f0,f1+1):
        sc.frame_set(f); P=arm.pose.bones; w={n:P[n].matrix.copy() for n in ad}; hp=MR@w['Hips'].to_translation(); q=[]
        for n in ad:
            pr=arm.data.bones[n].parent; m=(w[pr.name].inverted()@w[n]) if pr else w[n]; x=(MR@m@MI).to_quaternion(); q+=[x.x,x.y,x.z,x.w]
        kk.append((hp,q))
    b2+=yz(h)+struct.pack('<Bif',1 if J[h]['dongu'] else 0,len(kk),J[h]['sure'])
    for hp,q in kk: b2+=struct.pack('<3f',*hp)+np.round(np.array(q)*32767).astype('<i2').tobytes()
    top+=len(kk)
open(K+'Iskelet.bytes','wb').write(b); open(K+'Hareket.bytes','wb').write(b2); print('kare',top,len(b2))
# siper noktalari: silah namlu ucu
for k in('Tufek','Tabanca'):
    o=bpy.data.objects[k+'_LOD0']; v=min(o.data.vertices,key=lambda v:v.co.y); print(k,'namlu',v.co[:])
