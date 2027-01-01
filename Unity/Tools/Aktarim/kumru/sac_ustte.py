# sac_ustte.py <Kostum glb> <Kumru_web_ek.npz> : uzun saç, kıyafetin sırtındaki kapüşonun ve yakanın içine gömülmez, üstünden iner
import json,struct,sys,numpy as np
from scipy.ndimage import gaussian_filter,maximum_filter
from scipy.spatial import cKDTree
f=sys.argv[1]; b=bytearray(open(f,'rb').read()); n=struct.unpack('<I',b[12:16])[0]; d=json.loads(b[20:20+n]); o0=28+n; E=np.load(sys.argv[2])
def ac(i,t,w): a=d['accessors'][i]; v=d['bufferViews'][a['bufferView']]; return np.frombuffer(b,t,a['count']*w,o0+v.get('byteOffset',0)+a.get('byteOffset',0)).reshape(-1,w)
M={m['name']:m['primitives'][0] for m in d['meshes']}; K,S=M['Kostum'],M['BasEl']; P=ac(K['attributes']['POSITION'],'<f4',3).astype(float); T=ac(K['indices'],'<u2' if d['accessors'][K['indices']]['componentType']==5123 else '<u4',1).reshape(-1,3); H=ac(S['attributes']['POSITION'],'<f4',3); h=H.astype(float); bir=S['extras']['sc']['birim']
_,j=cKDTree(E['p']*bir).query(h); sac=E['sac'][j]; adim=.006; x0,x1,y0,y1=-.27,.27,.95,1.66; nx,ny=int((x1-x0)/adim),int((y1-y0)/adim); Z=np.full((ny,nx),9.)
B=np.array([[a,c,1-a-c] for a in np.linspace(0,1,9) for c in np.linspace(0,1-a,max(1,int(round((1-a)*8))+1))]); Q=np.einsum('bk,tkc->btc',B,P[T]).reshape(-1,3); i=((Q[:,0]-x0)/adim).astype(int); k=((Q[:,1]-y0)/adim).astype(int); m=(i>=0)&(k>=0)&(i<nx)&(k<ny)&(Q[:,2]<-.02); np.minimum.at(Z,(k[m],i[m]),Q[m,2])
# saçın bulunduğu hücrede kıyafet ne kadar geride? saçın iç yüzü değil dış yüzü kıyafetin dışına çıksın
hi=np.clip(((h[:,0]-x0)/adim).astype(int),0,nx-1); hk=np.clip(((h[:,1]-y0)/adim).astype(int),0,ny-1); ar=sac&(h[:,2]<-.03); SZ=np.full((ny,nx),9.); np.minimum.at(SZ,(hk[ar],hi[ar]),h[ar,2]); SZ=-maximum_filter(-SZ,5)
D=np.where((Z<5)&(SZ<5),np.clip(SZ-Z+.024,0,.06),0); D=gaussian_filter(maximum_filter(D,9),4.0); yk=h[:,1]; it=D[hk,hi]*np.clip((-.03-h[:,2])/.05,0,1)*np.clip((1.60-yk)/.08,0,1)*sac; Y=h.copy(); Y[:,2]-=it
H2=Y.astype('<f4'); a=d['accessors'][S['attributes']['POSITION']]; v=d['bufferViews'][a['bufferView']]; s=o0+v.get('byteOffset',0)+a.get('byteOffset',0); b[s:s+H2.nbytes]=H2.tobytes(); a['min'],a['max']=H2.min(0).tolist(),H2.max(0).tolist()
js=json.dumps(d,separators=(',',':'),ensure_ascii=False).encode(); js+=b' '*(-len(js)%4); g=bytes(b[o0:]); open(f,'wb').write(struct.pack('<4sII',b'glTF',2,28+len(js)+len(g))+struct.pack('<I4s',len(js),b'JSON')+js+struct.pack('<I4s',len(g),b'BIN\0')+g); print(f.split('/')[-1],'saç',sac.sum(),'en çok itilen',it.max().round(3),'m, ortalama',it[sac].mean().round(3))
