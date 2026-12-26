from ortak import *
import os
W='/tmp/claude-0/s/063057783081/scratchpad/web/site/'
for n in AD:
    j,B=oku(n); O=cv2.imread(f'{n}_yeni.png'); ok,e=cv2.imencode('.jpg',O,[1,95,cv2.IMWRITE_JPEG_SAMPLING_FACTOR,cv2.IMWRITE_JPEG_SAMPLING_FACTOR_444]); vi=j['images'][RENK[n]]['bufferView']; out=b''; nv=-1
    if n in('Can','Ali','Askim'): # kabartmadaki aşırı eğik noktalar düz renkte leke yapıyor: kıyafette eğim sınırlanır
        N=resim(j,B,0).astype('f4'); k=cv2.resize(np.load(f'{n}_ky.npy').astype(np.uint8),N.shape[1::-1],interpolation=cv2.INTER_NEAREST)>0; D=cv2.GaussianBlur(cv2.medianBlur(N.astype(np.uint8),5),(0,0),1.2).astype('f4')-128; t=np.hypot(D[...,1],D[...,2]); f=np.minimum(1,38/np.maximum(t,1)); x=D[...,2]*f; yy=D[...,1]*f; z=np.sqrt(np.maximum(127**2-x*x-yy*yy,0)); N[k]=np.stack([z,yy,x],-1)[k]+128; en=cv2.imencode('.jpg',N.clip(0,255).astype(np.uint8),[1,92])[1]; nv=j['images'][0]['bufferView']
    for i,v in enumerate(j['bufferViews']):
        d=e.tobytes() if i==vi else en.tobytes() if i==nv else B[v.get('byteOffset',0):][:v['byteLength']]
        out+=b'\0'*(-len(out)%4); v['byteOffset']=len(out); v['byteLength']=len(d); out+=d
    out+=b'\0'*(-len(out)%4); j['buffers'][0]['byteLength']=len(out); J=json.dumps(j,separators=(',',':'),ensure_ascii=False).encode(); J+=b' '*(-len(J)%4)
    g=struct.pack('<III',0x46546C67,2,28+len(J)+len(out))+struct.pack('<II',len(J),0x4E4F534A)+J+struct.pack('<II',len(out),0x004E4942)+out
    r=json.load(open(S+'yedek/mj/'+n+'.json')); es=len(r['glb']); r['glb']=base64.b64encode(g).decode(); json.dump(r,open(W+'mj/'+n+'.json','w'),separators=(',',':')); print(n,es,len(r['glb']))
# Çanakkale üniforması
T=cv2.imread(S+'yedek/asker59.webp'); h,w=T.shape[:2]; L=cv2.cvtColor((T/255).astype('f4'),cv2.COLOR_BGR2LAB); y,x=np.mgrid[0:h,0:w]/h
kal=(x>.662)&(y>.21)&(y<.845); ten=(L[...,1]>4.5)&(L[...,0]>38)&(y>.7)&(x>.3)&(x<.76); ten=cv2.morphologyEx(cv2.medianBlur(ten.astype(np.uint8),15),cv2.MORPH_CLOSE,np.ones((25,25)))>0; ten&=(x>.3)&(x<.76)&~((x<.36)&(y>.845))
kal&=~((y>.337)&(y<.386)&((x<.684)|(x>.955)))
O=T.copy(); O[~(kal|ten)]=np.median(T[(x<.6)&(y<.7)],0); cv2.imwrite(W+'img/kostum/asker59.webp',O,[cv2.IMWRITE_WEBP_QUALITY,92]); cv2.imwrite(S+'g/asker59.jpg',np.hstack([cv2.resize(T,(700,700)),cv2.resize(O,(700,700))]))
# Unity: aynı yerleşimse aynı maske
U='/home/user/SonCephe/Assets/SonCephe/Art/Textures/'
for n,u in(('Ali','Erkek'),('Askim','Askim')):
    p=f'{U}{u}/{u}_BaseColor.jpg'; T=cv2.imread(S+f'yedek/{u}/{u}_BaseColor.jpg'); j,B=oku(n); t=resim(j,B,1); f=np.abs(cv2.resize(T,t.shape[1::-1],interpolation=cv2.INTER_AREA).astype(int)-t).mean(); ky=np.load(f'{n}_ky.npy'); k=cv2.resize(ky.astype(np.uint8),T.shape[1::-1],interpolation=cv2.INTER_NEAREST)>0; print(u,T.shape,'yerleşim farkı',round(f,2))
    if f<8: T[k]=cv2.imread(f'{n}_yeni.png')[ky][0]; cv2.imwrite(p,T,[1,95])
