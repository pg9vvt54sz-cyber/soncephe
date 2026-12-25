# kamyonun üst yüzeylerindeki açık gri/beyaz dokuyu zeytin yeşiline çeker (yalnız AskeriKamyon.json)
import json,base64,struct,io,sys,shutil
import numpy as np
from PIL import Image
S='/tmp/claude-0/s/063057783081/scratchpad/'; F=S+'web/site/mj/AskeriKamyon.json'; Y=S+'v56/A/AskeriKamyon_once.json'
import os
if not os.path.exists(Y): shutil.copy(F,Y)
J=json.load(open(Y)); b=base64.b64decode(J['glb']); n=struct.unpack('<I',b[12:16])[0]; j=json.loads(b[20:20+n]); B=b[28+n:]
base={j['textures'][m['pbrMetallicRoughness']['baseColorTexture']['index']]['source'] for m in j['materials'] if 'baseColorTexture' in m.get('pbrMetallicRoughness',{})}
V=[bytearray(B[v.get('byteOffset',0):v.get('byteOffset',0)+v['byteLength']]) for v in j['bufferViews']]
for i in base:
    im=j['images'][i]; a=np.asarray(Image.open(io.BytesIO(bytes(V[im['bufferView']]))).convert('RGB')).astype(float)/255
    L=a@[.3,.55,.15]; sat=(a.max(2)-a.min(2))/np.maximum(a.max(2),.01); w=np.clip((L-.30)/.18,0,1)*np.clip((.42-sat)/.14,0,1)
    hed=np.stack([.32+0*L,.345+0*L,.235+0*L],2)*(.72+.42*L)[...,None]; o=a*(1-w[...,None])+hed*w[...,None]
    print(i,a.shape,'değişen',round(float((w>.5).mean()),3)); q=io.BytesIO(); Image.fromarray((o*255).clip(0,255).astype('uint8')).save(q,'JPEG',quality=86); V[im['bufferView']]=bytearray(q.getvalue()); Image.fromarray((np.concatenate([a,o],1)*255).astype('uint8')).resize((1200,600)).save(S+'v56/A/boya.jpg')
o=0; out=b''
for v,d in zip(j['bufferViews'],V):
    v['byteOffset']=o; v['byteLength']=len(d); d=bytes(d)+b'\0'*(-len(d)%4); out+=d; o+=len(d)
j['buffers'][0]['byteLength']=o; h=json.dumps(j,separators=(',',':')).encode(); h+=b' '*(-len(h)%4)
g=struct.pack('<4sII',b'glTF',2,28+len(h)+len(out))+struct.pack('<I4s',len(h),b'JSON')+h+struct.pack('<I4s',len(out),b'BIN\0')+out
J['glb']=base64.b64encode(g).decode(); json.dump(J,open(F+'.y','w')); os.replace(F+'.y',F); print(len(g))
