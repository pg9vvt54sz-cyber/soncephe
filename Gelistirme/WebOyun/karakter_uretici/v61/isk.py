import json,struct,numpy as np
G='/tmp/claude-0/s/063057783081/scratchpad/v61/G/'
for a in ['Can','EskiCan','Elif','Ali','Askim','Ahu','Aysun','Kumru']:
    b=open(G+a+'.glb','rb').read(); n=struct.unpack('<I',b[12:16])[0]; j=json.loads(b[20:20+n]); D=b[20+n+8:]
    print('==',a,len(b)//1024,'KB',j.get('extensionsUsed'),[ (x.get('name'),[ (sorted(p['attributes']),j['accessors'][p['indices']]['count']//3,j['accessors'][p['attributes']['POSITION']]['count'],p.get('material')) for p in x['primitives']]) for x in j['meshes']],[m.get('name') for m in j['materials']])
    s=j['skins'][0]; A=j['accessors'][s['inverseBindMatrices']]; v=j['bufferViews'][A['bufferView']]
    I=np.frombuffer(D,'<f4',A['count']*16,v.get('byteOffset',0)+A.get('byteOffset',0)).reshape(-1,4,4).transpose(0,2,1); K={j['nodes'][q]['name']:np.linalg.inv(I[k])[:3,3].round(3).tolist() for k,q in enumerate(s['joints'])}
    print(len(K),{k:K.get(k) for k in ['Hips','UpperChest','Left_UpperArm','Left_LowerArm','Left_Hand','Left_MiddleProximal','Neck','Head','Left_UpperLeg','Left_LowerLeg','Left_Foot','Left_Toes']})
