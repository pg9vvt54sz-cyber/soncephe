# çıktı: mj/Can.json (gövde + Migfer ağı, eski iskelet aynen) · lod.bin · img/kostum/asker56.bin (Çanakkale parçaları; dokusu gövdeninkiyle ortak)
import sys,base64; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v57/kar')
from asker56 import *
W_='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
g,s,ad=pickle.load(open(D+'kur.pkl','rb')); P,uv,W,T,TP,Nn=[s[k] for k in('P','uv','W','T','TP','N')]
raw=open('/tmp/claude-0/s/063057783081/scratchpad/v51/kostum/ham/Can.glb','rb').read(); n=struct.unpack('<I',raw[12:16])[0]; j0=json.loads(raw[20:20+n]); BIN=raw[28+n:]
jn=[j0['nodes'][q]['name'] for q in j0['skins'][0]['joints']]; YR=np.array([jn.index(a) for a in ad])
def agirlik(W):
    i=np.argsort(-W,1)[:,:4]; w=np.take_along_axis(W,i,1); w[w<.02]=0; w/=np.maximum(w.sum(1,keepdims=True),1e-9); q=np.floor(w*255+.5).astype(int); q[:,0]+=255-q.sum(1); return i,q
buf=bytearray(); bv=[]; acs=[]
def ekle_b(b,hedef=None):
    while len(buf)%4: buf.append(0)
    bv.append({'buffer':0,'byteOffset':len(buf),'byteLength':len(b),**({'target':hedef} if hedef else {})}); buf.extend(b); return len(bv)-1
def ac(a,ct,tip,hedef=34962,**k): acs.append({'bufferView':ekle_b(np.ascontiguousarray(a).tobytes(),hedef),'componentType':ct,'count':len(a) if tip!='SCALAR' else a.size,'type':tip,**k}); return len(acs)-1
ibm=j0['accessors'][j0['skins'][0]['inverseBindMatrices']]; v=j0['bufferViews'][ibm['bufferView']]; o=v.get('byteOffset',0)+ibm.get('byteOffset',0); IBM=np.frombuffer(BIN,'<f4',ibm['count']*16,o).reshape(-1,16)
say=[]
def prim(par,uvk=None):
    t=T[np.isin(TP,par)]; k,t2=np.unique(t,return_inverse=True); t2=t2.reshape(-1,3); i,q=agirlik(W[k].copy()); p=P[k].astype('<f4'); say.append((p,uv[k],t2))
    return {'attributes':{'POSITION':ac(p,5126,'VEC3',min=p.min(0).tolist(),max=p.max(0).tolist()),'NORMAL':ac(Nn[k].astype('<f4'),5126,'VEC3'),'TEXCOORD_0':ac(uv[k].astype('<f4'),5126,'VEC2'),'JOINTS_0':ac(YR[i].astype('u1'),5121,'VEC4'),'WEIGHTS_0':ac((q/255).astype('<f4'),5126,'VEC4')},'indices':ac(t2.astype('<u2').ravel(),5123,'SCALAR',34963),'material':0}
m0,m1=prim([BAZ,TEC]),prim([KBL])
jib=ac(IBM.astype('<f4'),5126,'MAT4',None)
def jpg(yol,b,q): i=Image.open(yol).convert('RGB'); i=i if i.size[0]==b else i.resize((b,b),Image.LANCZOS); f=io.BytesIO(); i.save(f,'JPEG',quality=q,subsampling=0 if q>88 else 2,optimize=True); return f.getvalue()
im=[ekle_b(jpg(D+'nor.png',1024,88)),ekle_b(jpg(D+'renk.png',2048,90))]
nd=[dict(x) for x in j0['nodes']]; ix=[i for i,x in enumerate(nd) if 'mesh' in x][0]; nd[ix]={'name':'Asker','mesh':0,'skin':0}; nd.append({'name':'Migfer','mesh':1,'skin':0}); kok=[x for x in nd if x.get('name')=='Armature'][0]; kok['children']=kok['children']+[len(nd)-1]
J={'asset':{'version':'2.0','generator':'SON CEPHE yaz56.py','copyright':'Gövde ve yüz: Microsoft Rocketbox (MIT)'},'scene':0,'scenes':j0['scenes'],'nodes':nd,'meshes':[{'name':'Asker','primitives':[m0]},{'name':'Migfer','primitives':[m1]}],'skins':[{**j0['skins'][0],'inverseBindMatrices':jib}],'materials':[{'name':'Asker56','doubleSided':True,'normalTexture':{'index':0},'pbrMetallicRoughness':{'baseColorTexture':{'index':1},'metallicFactor':0,'roughnessFactor':.84}}],'textures':[{'source':0,'sampler':0},{'source':1,'sampler':0}],'samplers':[{'magFilter':9729,'minFilter':9987}],'images':[{'bufferView':im[0],'mimeType':'image/jpeg'},{'bufferView':im[1],'mimeType':'image/jpeg'}],'accessors':acs,'bufferViews':bv,'buffers':[{'byteLength':len(buf)}]}
while len(buf)%4: buf.append(0)
J['buffers'][0]['byteLength']=len(buf); h=json.dumps(J,separators=(',',':'),ensure_ascii=False).encode(); h+=b' '*(-len(h)%4); G=struct.pack('<4sII',b'glTF',2,28+len(h)+len(buf))+struct.pack('<I4s',len(h),b'JSON')+h+struct.pack('<I4s',len(buf),b'BIN\0')+bytes(buf)
open(D+'Asker.glb','wb').write(G); json.dump({'glb':base64.b64encode(G).decode()},open(W_+'mj/Can.json','w')); print('GLB',len(G),[(len(a),len(c)) for a,b,c in say])
# ---- lod.bin
b=open(D+'../yedek/kar/lod.bin','rb').read(); n=struct.unpack('<I',b[:4])[0]; L=json.loads(b[4:4+n]); veri=bytearray(b[4+n:]); L=[q for q in L if (q['k'],q['u']) not in((12814,59997),(13186,60000))]
for (p,u,t),H in zip(say,((4300,1700,600),(420,170,70))):
    E=[]
    for l,hd in enumerate(H):
        x=sade(p,u*(.35 if l else 1),t,hd,(.05,.16,.40)[l]).astype('<u2').ravel()
        while len(veri)%4: veri.append(0)
        E.append([len(x),len(veri)]); veri+=x.tobytes()
    L.append({'k':len(p),'u':t.size,'L':E}); print('lod',len(p),[e[0]//3 for e in E])
h=json.dumps(L,separators=(',',':')).encode(); h+=b' '*(-(len(h)+4)%4); open(W_+'lod.bin','wb').write(struct.pack('<I',len(h))+h+bytes(veri))
# ---- Çanakkale parçalı ağ
i,q=agirlik(W.copy()); HED=[{BAZ:3700,KBL:420,TEC:420,CAN:150,CVS:36,KMT:70},{BAZ:1500,KBL:170,TEC:130,CAN:60,CVS:12,KMT:20},{BAZ:520,KBL:70,TEC:40,CAN:30,CVS:0,KMT:0}]; par=[]; sy=[]; N=len(P)
for l in range(4):
    for p_ in range(6):
        t=T[TP==p_]
        if l and len(t): hd=HED[l-1][p_]; t=sade(P,uv*(.35 if l>1 else 1),t,hd,(.05,.16,.40)[l-1]) if hd and len(t)>hd else (t if hd else t[:0])
        par.append((f'i{l}_{p_}',t.astype('<u2').ravel())); sy.append(len(t))
lo,hi=P.min(0),P.max(0); N4=np.zeros((N,4),'i1'); N4[:,:3]=np.round(Nn*127)
bb=bin_yaz(W_+'img/kostum/asker56.bin',{'n':N,'lo':lo.round(6).tolist(),'en':(hi-lo).round(6).tolist(),'k':ad},[('p',np.round((P-lo)/(hi-lo)*65535).astype('<u2')),('n',N4),('uv',np.round(uv.clip(0,1)*65535).astype('<u2')),('ki',i.astype('u1')),('ka',q.astype('u1'))]+par); print('bin',bb,np.array(sy).reshape(4,6).tolist())
