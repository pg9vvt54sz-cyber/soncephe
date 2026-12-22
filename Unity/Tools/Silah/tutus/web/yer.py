import json,sys,numpy as np,igl
o=json.load(open(sys.argv[1]))
for k in sys.argv[2:]:
    v=o[k]; F=np.array(v['l'][0]['I']).reshape(-1,3)
    for g in v['l']:
        P=np.array(g['P']).reshape(-1,3); S=np.array(g['S']).reshape(-1,3); K=g['K']; el=np.array([K[x] for x in('Right_Hand','Left_Hand','Right_MiddleProximal','Left_MiddleProximal')]); S=S[np.linalg.norm(S[:,None]-el[None],axis=2).min(1)>.115]
        w=igl.fast_winding_number(P,F,S); ic=S[w>.5]; M=np.linalg.inv(np.array(g['m']).reshape(4,4).T); L=(np.c_[ic,np.ones(len(ic))]@M.T)[:,:3]
        if len(ic): d2,_,_=igl.point_mesh_squared_distance(ic,P,F); d=np.sqrt(d2)*1e3; i=np.argsort(-d)[:4]; print(k,len(ic),'silah uzayı min',L.min(0).round(3),'max',L.max(0).round(3),'| en derin',[(L[j].round(2).tolist(),ic[j].round(2).tolist(),int(d[j])) for j in i])
