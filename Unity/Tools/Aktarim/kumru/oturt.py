# oturt.py <yeni.npz> <sac.npy> <eski_web.glb> <renk.jpg> <normal.jpg> <çıktı.glb> <üçgen>
import numpy as np,sys,json,struct,subprocess,os,io
from PIL import Image,ImageFilter
from scipy.sparse import coo_matrix,diags; from scipy.sparse.csgraph import dijkstra
fn,fs,fe,fr,fk,cik,HED=sys.argv[1:8]; HED=int(HED)
D=np.load(fn); P,U,LV,LN,T,W,ad=[D[k] for k in('P','U','LV','LN','T','W','ad')]; ad=list(ad); sac=np.load(fs)
Y={a:np.array([k[0][3],k[2][3],-k[1][3]]) for a,k in zip(D['kad'],D['K'])}
b=open(fe,'rb').read(); n=struct.unpack('<I',b[12:16])[0]; J=json.loads(b[20:20+n]); B=b[28+n:]; EK=[J['nodes'][j]['name'] for j in J['skins'][0]['joints']]
v=J['bufferViews'][J['accessors'][J['skins'][0]['inverseBindMatrices']]['bufferView']]; IB=np.frombuffer(B,'<f4',16*len(EK),v['byteOffset']); E={a:np.linalg.inv(m.T)[:3,3] for a,m in zip(EK,IB.reshape(-1,4,4).astype(float))}
# ---- 1) köşe: (nokta, uv) çiftleri
uv=np.c_[U[:,0],1-U[:,1]]; anah=np.c_[LV,np.round(uv*16384).astype(int)]; _,ilk,ters=np.unique(anah,axis=0,return_index=True,return_inverse=True); ters=ters.ravel(); kv=LV[ilk]; kuv=uv[ilk]; N=np.zeros((len(ilk),3)); np.add.at(N,ters,LN); N/=np.linalg.norm(N,axis=1,keepdims=True); t=ters[T]; p=P[kv]; w=W[kv]; s=sac[kv]; print('köşe',len(p),'üçgen',len(t))
# ---- 2) saç ağırlığı: kola ve omza değil, yüksekliğe göre baş → boyun → göğüs. Gövdeyle birleştiği çizgide eski ağırlığa yumuşakça döner
_,ix=np.unique(P.round(5),axis=0,return_inverse=True); ix=ix.ravel(); m=ix.max()+1; Q=np.zeros((m,3)); Q[ix]=P; S=np.zeros(m,bool); S[ix]=sac; q=ix[LV[T]]; e=np.r_[q[:,:2],q[:,1:],q[:,[2,0]]]; ic=S[e].all(1); eh=e[ic]; G=coo_matrix((np.linalg.norm(Q[eh[:,0]]-Q[eh[:,1]],axis=1)+1e-9,(eh[:,0],eh[:,1])),(m,m)).tocsr()
sin=np.unique(e[S[e[:,0]]&~S[e[:,1]]][:,0]); sin=np.r_[sin,np.unique(e[S[e[:,1]]&~S[e[:,0]]][:,1])]; uz=dijkstra(G,False,np.unique(sin),min_only=True); uz=np.where(np.isfinite(uz),uz,1)[ix][kv]
ss=lambda a,b_,x:(lambda u:u*u*(3-2*u))(np.clip((x-a)/(b_-a),0,1)); y=p[:,1]; hb=ss(.825,.915,y); ng=ss(.765,.845,y); gs=ss(.60,.715,y); i=ad.index; h=np.zeros_like(w); h[:,i('Head')]=hb; h[:,i('Neck')]=(1-hb)*ng; h[:,i('UpperChest')]=(1-hb)*(1-ng)*gs; h[:,i('Chest')]=(1-hb)*(1-ng)*(1-gs)
kar=(ss(.004,.040,uz)*s)[:,None]; w=w*(1-kar)+h*kar
# ---- 3) iskelet eşleme: her kemik yeni duruşundan oyundaki Kumru iskeletinin duruşuna taşınır
SON={'Hips':'Spine','Spine':'Chest','Chest':'UpperChest','UpperChest':'Neck','Neck':'Head','Neck_Twist_A':'Head'}
for L in('Left_','Right_'):
    SON.update({L+'Shoulder':L+'UpperArm',L+'UpperArm':L+'LowerArm',L+'LowerArm':L+'Hand',L+'Hand':L+'MiddleProximal',L+'UpperLeg':L+'LowerLeg',L+'LowerLeg':L+'Foot'})
    for f in('Thumb','Index','Middle','Ring','Pinky'): SON.update({L+f+'Proximal':L+f+'Intermediate',L+f+'Intermediate':L+f+'Distal',L+f+'Distal':L+f+'DistalEnd'})
DUZ=('Hips','Spine','Chest','UpperChest'); np.set_printoptions(precision=3,suppress=True)
def don(a,c): # a yönünü c yönüne getiren en küçük dönme
    a=a/np.linalg.norm(a); c=c/np.linalg.norm(c); k=np.cross(a,c); d=a@c; K=np.array([[0,-k[2],k[1]],[k[2],0,-k[0]],[-k[1],k[0],0]]); return np.eye(3)+K+K@K/(1+d)
M={}
for a in ad:
    y0,e0=Y[a],E[a]; A=np.eye(3); c=SON.get(a)
    if c:
        dy,de=Y[c]-y0,E[c]-e0; r=np.linalg.norm(de)/np.linalg.norm(dy); u=dy/np.linalg.norm(dy); R=np.eye(3) if a in DUZ or a.startswith('Neck') else don(dy,de); A=R@(np.eye(3)+(r-1)*np.outer(u,u))
        if a in('Left_Hand','Right_Hand'): A=R
    ot=e0-A@y0
    if 'Foot' in a or 'Toes' in a: ot=np.array([e0[0]-y0[0],0,(E[a[:a.index('_')+1]+'Foot']-Y[a[:a.index('_')+1]+'Foot'])[2]]); A=np.eye(3)
    if a.startswith('Neck'): ot[1]=.004
    if a=='Head': A=np.eye(3)*.966; ot=e0-A@y0; ot[1]=.002+y0[1]-.966*y0[1]
    M[a]=(A,ot)
for a in('Left_Eye','Right_Eye'): M[a]=M['Head']
A=np.array([M[a][0] for a in ad]); O=np.array([M[a][1] for a in ad]); mA=np.einsum('vb,bij->vij',w,A); p2=np.einsum('vij,vj->vi',mA,p)+w@O; N2=np.einsum('vij,vj->vi',np.linalg.inv(mA).transpose(0,2,1),N); N2/=np.linalg.norm(N2,axis=1,keepdims=True)
p2[:,1]-=p2[:,1].min(); BOY=J['accessors'][J['meshes'][0]['primitives'][0]['attributes']['POSITION']]['max'][1]; print('boy',p2[:,1].max(),'→',BOY); p2[:,1]*=BOY/p2[:,1].max(); k=np.linalg.norm(p2-p,axis=1); print('kayma ort',k.mean().round(4),'en çok',k.max().round(4),'kutu',p2.min(0),p2.max(0))
# ---- 4) sadeleştirme (köşeler aynı kalır, yalnız üçgen dizini değişir): oyun ağı ve üç uzak düzey
yuz=(p[:,1]>.84)&(p[:,2]>.0)&(np.abs(p[:,0])<.07)
def sade(t,hedefler):
    g=os.path.join(os.path.dirname(cik),'_s'); np.r_[len(p2),len(t),len(hedefler)].astype('<u4').tofile(g+'.h'); np.array(hedefler,'<f4').tofile(g+'.k'); p2.astype('<f4').tofile(g+'.p'); np.c_[N2,kuv].astype('<f4').tofile(g+'.a'); t.astype('<u4').tofile(g+'.t'); print(subprocess.run(['node',os.path.join(os.path.dirname(os.path.abspath(__file__)),'sade.mjs'),g],check=True,capture_output=True,text=True).stdout.strip()); return [np.fromfile(f'{g}.o{i}','<u4').reshape(-1,3) for i in range(len(hedefler))]
t0=sade(t,[HED])[0]; kul=np.unique(t0); yer=np.full(len(p2),-1); yer[kul]=np.arange(len(kul)); t0=yer[t0]; p2,N2,kuv,w,s=[x[kul] for x in(p2,N2,kuv,w,s)]
LD=sade(t0,[20300,6600,2100])
# hiçbir üçgenin kullanmadığı tek köşe: kutunun ortası eski modeldekiyle aynı kalır, iskelet köke göre kaymaz (aktarıcı onu atar)
mn,mx=[np.array(J['accessors'][J['meshes'][0]['primitives'][0]['attributes']['POSITION']][k_]) for k_ in('min','max')]; oc=(mn+mx)/2; a0,a1=p2.min(0),p2.max(0); ek=np.where(oc*2-a0>a1,oc*2-a0,oc*2-a1); ek[1]=.5; p2=np.r_[p2,[ek]]; N2=np.r_[N2,[[0,1,0]]]; kuv=np.r_[kuv,kuv[:1]]; w=np.r_[w,[np.eye(len(ad))[ad.index('Spine')]]]; s=np.r_[s,False]; print('ek köşe',ek,'orta',(p2.min(0)+p2.max(0))/2,oc)
# ---- 5) dosya: eski dosyanın düğümleri ve iskeleti, yeni ağ ve dokular
o=np.argsort(-w,1)[:,:4]; ww=np.take_along_axis(w,o,1); ww/=ww.sum(1,keepdims=True); ji=np.array([EK.index(a) for a in ad])[o]; ji[ww<=0]=0
ham=[]; BV=[]; AC=[]
def bv(x,h=None):
    x=bytes(x); of=sum(map(len,ham)); BV.append({'buffer':0,'byteOffset':of,'byteLength':len(x),**({'target':h} if h else {})}); ham.append(x+b'\0'*(-len(x)%4)); return len(BV)-1
def ac(a,tip,ct,h=None,mm=False): AC.append({'bufferView':bv(a.tobytes(),h),'componentType':ct,'count':len(a) if tip!='SCALAR' else a.size,'type':tip,**({'min':a.min(0).tolist(),'max':a.max(0).tolist()} if mm else {})}); return len(AC)-1
sc_=np.zeros((len(s),1),'<f4'); sc_[(p2[:,1]>.842+np.clip(.05-p2[:,2],0,.06)*.45)&(p2[:,2]>-.02)]=.3; sc_[s]=1; print('yüz işaretli',(sc_==np.float32(.3)).sum(),'boy',p2[:,1].max().round(3)); at={'_SAC':ac(sc_,'SCALAR',5126,34962),'POSITION':ac(p2.astype('<f4'),'VEC3',5126,34962,True),'NORMAL':ac(N2.astype('<f4'),'VEC3',5126,34962),'TEXCOORD_0':ac(np.clip(kuv,0,1).astype('<f4'),'VEC2',5126,34962),'JOINTS_0':ac(ji.astype('u1'),'VEC4',5121,34962),'WEIGHTS_0':ac(ww.astype('<f4'),'VEC4',5126,34962)}; di=ac(t0.astype('<u2'),'SCALAR',5123,34963); ib=ac(IB.reshape(-1,16),'MAT4',5126)
im=Image.open(fr).convert('RGB'); a=np.asarray(im,float)/255; bl=np.asarray(im.filter(ImageFilter.GaussianBlur(1.1)),float)/255; im=Image.fromarray((np.clip(a+.35*(a-bl),0,1)*255+.5).astype('u1')); f=io.BytesIO(); im.save(f,'JPEG',quality=93,subsampling=0,optimize=True)
i0,i1=bv(f.getvalue()),bv(open(fk,'rb').read()); J.update(bufferViews=BV,accessors=AC,images=[{'bufferView':i0,'mimeType':'image/jpeg','name':'KUMRU_RENK'},{'bufferView':i1,'mimeType':'image/jpeg','name':'KUMRU_NORMAL'}],textures=[{'sampler':0,'source':0},{'sampler':0,'source':1}]); mt=J['materials'][0]; mt['name']='Kumru_M'; mt['normalTexture']={'index':1}
ms=J['meshes'][0]; ms['name']='Kumru_ag'; ms['primitives'][0].update(attributes=at,indices=di)
for nd in J['nodes']:
    if 'mesh' in nd: nd['name']='Kumru_ag'
J['skins'][0]['inverseBindMatrices']=ib; J['buffers']=[{'byteLength':sum(map(len,ham))}]; j=json.dumps(J,separators=(',',':')).encode(); j+=b' '*(-len(j)%4); g=b''.join(ham); open(cik,'wb').write(struct.pack('<4sII',b'glTF',2,28+len(j)+len(g))+struct.pack('<I4s',len(j),b'JSON')+j+struct.pack('<I4s',len(g),b'BIN\0')+g)
np.savez(cik[:-4]+'_ek.npz',p=p2,N=N2,uv=kuv,w=w,t=t0,sac=s,ad=np.array(ad),**{f'l{i+1}':x for i,x in enumerate(LD)}); print('yazıldı',len(p2),len(t0),[len(x) for x in LD],os.path.getsize(cik))
