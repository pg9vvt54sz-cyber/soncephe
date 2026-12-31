import json,sys,numpy as np
D=sys.argv[1]; g=json.load(open(D+'/girdi.json')); c=json.load(open(D+'/cikti.json')); K=g['kemik']; ad=[b['ad'] for b in K]
def qm(a,b): x,y,z,w=a;X,Y,Z,W=b; return np.array([w*X+x*W+y*Z-z*Y,w*Y+y*W+z*X-x*Z,w*Z+z*W+x*Y-y*X,w*W-x*X-y*Y-z*Z])
def R(q,v): x,y,z,w=q; u=np.array([x,y,z]); return v+2*np.cross(u,np.cross(u,v)+w*v)
# dinlenme dönüşleri (Unity ekseni: x çevrik → q=(x,-y,-z,w)); web'de yüz -z mi +z mi: dinlenmede ileri ekseni ile ölç
rest=[]
for b in K: q=np.array([b['q'][0],-b['q'][1],-b['q'][2],b['q'][3]]); rest.append(q if b['ust']<0 else qm(rest[b['ust']],q))
def egim(i,q): f=R(np.array(q)*1.0, R(rest[i]*np.array([-1,-1,-1,1]), np.array([0,0,1.]))); return np.degrees(np.arcsin(f[1]/np.linalg.norm(f))), np.degrees(np.arctan2(f[0],f[2]))
son={}
for k,o in zip(g['kare'],c): son[k['ad']]=o['k']
for a,k in son.items():
    r=[f"{n} {egim(ad.index(n),k[ad.index(n)][3:])[0]:6.1f}" for n in ('Hips','UpperChest','Neck','Head')]; print(f"{a:12}",*r, f"baş yön {egim(ad.index('Head'),k[ad.index('Head')][3:])[1]:.0f}")
