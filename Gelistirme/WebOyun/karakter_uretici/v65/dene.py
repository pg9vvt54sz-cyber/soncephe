# yüz/saç/ten dokuları aslıyla aynı mı, kıyafet tek renk mi; geometri değişmedi mi
from ortak import *
W='/tmp/claude-0/s/063057783081/scratchpad/web/site/mj/'
for n in AD:
    j,B=oku(n); T=resim(j,B,RENK[n]).astype(int); d=base64.b64decode(json.load(open(W+n+'.json'))['glb']); L=struct.unpack('<I',d[12:16])[0]; j2=json.loads(d[20:20+L]); B2=d[28+L:]; O=resim(j2,B2,RENK[n]).astype(int); ky=np.load(n+'_ky.npy'); ic=cv2.erode((~ky).astype(np.uint8),np.ones((9,9)))>0; ki=cv2.erode(ky.astype(np.uint8),np.ones((17,17)))>0
    im={i['bufferView'] for i in j['images']}; ay=all(B[v.get('byteOffset',0):][:v['byteLength']]==B2[w['byteOffset']:][:w['byteLength']] for i,(v,w) in enumerate(zip(j['bufferViews'],j2['bufferViews'])) if i not in im)
    f=np.abs(O-T)[ic].mean(); s=np.median(O[ki].std(0)) if n!='Elif' else -1; print('TAMAM' if f<2.5 and s<3 and ay else 'KALDI',n,'yüz farkı',round(f,2),'kıyafet sapması',round(float(s),2),'geometri aynı',ay)
