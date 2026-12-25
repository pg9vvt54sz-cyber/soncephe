from oku import *
for a in ('Elif','EskiCan'):
    j,D=glb(a); pr=j['meshes'][0]['primitives'][0]; A={k:ac(j,D,v) for k,v in pr['attributes'].items()}; T=ac(j,D,pr['indices']).reshape(-1,3); K,L=isk(j,D); P=A['POSITION']; uv=A['TEXCOORD_0']%1; m=j['materials'][0]
    im=np.array(resim(j,D,m['pbrMetallicRoughness']['baseColorTexture']['index']).convert('RGB').resize((1024,1024)))/255.; mk=np.array(resim(j,D,m['emissiveTexture']['index']).convert('RGB').resize((1024,1024)))/255.
    c=im[(uv[:,1]*1023).astype(int),(uv[:,0]*1023).astype(int)]; k=mk[(uv[:,1]*1023).astype(int),(uv[:,0]*1023).astype(int)]
    print(a,'Neck',K['Neck'],'Head',K['Head'])
    s=(np.abs(P[:,0])<.07)&(P[:,1]>.7); r=s&(k[:,0]>.5); print(' üst maskesi y',np.percentile(P[r,1],[50,90,98,99.5,100]).round(3))
    lum=c.mean(1); h=s&(lum<.25)&(k[:,0]<.5); print(' koyu (saç) y',np.percentile(P[h,1],[0,2,10,50]).round(3),'z',np.percentile(P[h,2],[0,10,50,90,100]).round(3),h.sum())
    for y in np.arange(.76,.92,.02):
        q=s&(np.abs(P[:,1]-y)<.01); print('  y%.2f'%y,'n',q.sum(),'z',P[q,2].min().round(3),P[q,2].max().round(3),'koyu',(q&h).sum(),'koyu z',(P[q&h,2].min().round(3),P[q&h,2].max().round(3)) if (q&h).any() else '','açık z',P[q&~h,2].min().round(3) if (q&~h).any() else '','x',np.abs(P[q&h,0]).max().round(3) if (q&h).any() else '')
for a in ('Can','Ali','Askim','Ahu','Aysun','Kumru'):
    j,D=glb(a); pr=j['meshes'][0]['primitives'][0]; print(a,list(pr['attributes']),j['accessors'][pr['attributes']['TEXCOORD_0']].get('min'),j['accessors'][pr['attributes']['TEXCOORD_0']].get('max'),len(j['meshes']),len(j['materials']),[m.get('name') for m in j['meshes']])
