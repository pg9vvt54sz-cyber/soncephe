import json,sys,numpy as np,igl
from concurrent.futures import ProcessPoolExecutor as E
def bir(a):
    k,v,I,B=a; kolf=B[I].sum(1)>=2; gf=I[~kolf]
    if 'yok' in v: return k,None
    son=[]
    for g in v['l']:
        P=np.array(g['P'],float).reshape(-1,3); S=np.array(g['S'],float).reshape(-1,3); K=g['K']; F=I
        el=np.array([K[x] for x in('Right_Hand','Left_Hand','Right_MiddleProximal','Left_MiddleProximal')]); d=np.linalg.norm(S[:,None]-el[None],axis=2).min(1); T=S[d>.115]
        # kilit: gövde ağı; içeride mi, ne kadar derinde
        w=igl.fast_winding_number(P,F,T) if len(T) else np.zeros(0); ic=T[w>.5]
        kk=0
        if len(ic): # kola mı gövdeye mi giriyor: en yakın yüzeye göre
            _,fi,_=igl.point_mesh_squared_distance(ic,P,F); kk=int(kolf[fi].sum()); ic=ic[~kolf[fi]]
        if len(ic): d2,_,C=igl.point_mesh_squared_distance(ic,P,F); j=int(np.argmax(d2)); q=ic[j]; b=min(K,key=lambda x:np.linalg.norm(np.array(K[x])-q)); son.append((round(1e3*float(np.sqrt(d2[j]))),len(ic),b,np.round(q,2).tolist()))
        else: son.append((0,0,'',[]))
        son[-1]+= (round(float(S[:,1].min()),3),kk)
    return k,(v['m'],max(son,key=lambda t:t[0]),min(s[4] for s in son))
if __name__=='__main__':
    D={}; I={}
    for f in sys.argv[1:]: 
        o=json.load(open(f)); kar=f.split('/')[-1].split('_')[0]
        for k,v in o.items(): D[kar+'|'+k]=v
    J=[(k,v,np.array(v['l'][0]['I']).reshape(-1,3) if 'l' in v else None,np.array([int(c) for c in v['l'][0]['BN']]) if 'l' in v else None) for k,v in D.items()]
    with E(4) as ex: R=dict(ex.map(bir,J,chunksize=4))
    print(f"{'kar|silah|hareket':28s} {'sağ mm':>6} {'sol mm':>6} {'açıR':>5} {'açıL':>5} {'sıçr mm':>7} {'sıçr°':>6} | gövdeye girme mm, nokta, yer | silah en alt y")
    for k,v in R.items():
        if v is None: print(k,'klip yok'); continue
        m,i,y=v; u=('!' if m['R']>3 or m['L']>3 or i[0]>25 or m['sic']>60 or y<-.01 else ' '); print(f"{u}{k:28s} {m['R']:6} {m['L']:6} {m['Ra']:5} {m['La']:5} {m['sic']:6}/{m['iki']}/{m['med']} {m['sicA']:6} | {i[0]:3} {i[1]:4} {i[2]} {i[3]} | {y} | kola değen {i[5]}")
