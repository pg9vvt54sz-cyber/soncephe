"""cev.pkl + gec.pkl → web/aliKlip.js"""
import pickle,sys,base64; from aktar import *; import json as J
C=pickle.load(open('cev.pkl','rb')); G=pickle.load(open('gec.pkl','rb'))
_c,_g=pickle.load(open('com.pkl','rb'))
KA=102; OL=8192  # örnek başına: 22×4 dönüş, kalça 3, bilek 6, temas 2, kanal 1, evre 1, boş 1
def paket(q,h,a,c,x,e):
    n=len(q); q=q.copy()
    for i in range(1,n): s=np.sign((q[i]*q[i-1]).sum(-1,keepdims=True)); s[s==0]=1; q[i]*=s
    return np.concatenate([q.reshape(n,-1)*32767,h*OL*2,a*OL*2,c*OL,(x/2)[:,None]*OL if False else x[:,None]*OL/2,(e+2)[:,None]*OL/2,np.zeros((n,1))],1)
B=[]; T=[]; ofs=0
for n,(q,h,o) in C.items():
    d=paket(q,h,np.concatenate([o.a['Left_'],o.a['Right_']],1),np.stack([o.c['Left_'],o.c['Right_']],1).astype(float),np.zeros(len(q)),np.zeros(len(q))); D=np.linalg.norm(o.Dv)
    T.append([n,ofs,len(q),round(o.T,4),round(float(D),5),o.aci]); B.append(d); ofs+=len(q)
for n,g in G.items():
    d=paket(g['q'],g['h'],g['a'],g['c'],g['x'],g['e']); T.append([n,ofs,len(d),round(g.get('T',(len(d)-1)/30),4),round(float(np.ptp(g['x'])),5),0]); B.append(d); ofs+=len(d)
# (108) çömelme klipleri sona eklenir: ayaktaki kliplerin verisi yerinde kalır
for n,(q,h,o) in _c.items():
    d=paket(q,h,np.concatenate([o.a['Left_'],o.a['Right_']],1),np.stack([o.c['Left_'],o.c['Right_']],1).astype(float),np.zeros(len(q)),np.zeros(len(q))); T.append([n,ofs,len(q),round(o.T,4),round(float(np.linalg.norm(o.Dv)),5),o.aci]); B.append(d); ofs+=len(q)
for n,g in _g.items():
    d=paket(g['q'],g['h'],g['a'],g['c'],g['x'],g['e']); T.append([n,ofs,len(d),round(g.get('T',1),4),round(float(np.ptp(g['x'])),5),0]); B.append(d); ofs+=len(d)
D=np.round(np.concatenate(B)); print('en büyük',np.abs(D).max(),'örnek',len(D)); assert np.abs(D).max()<32768; b=D.astype('<i2').tobytes()
# parmaklar: T duruşundan doğal kıvrım (sol: aşağı = -z çevresinde)
d=open(GLB,'rb').read(); n=struct.unpack('<I',d[12:16])[0]; nd=J.loads(d[20:20+n])['nodes']; ad={x.get('name'):i for i,x in enumerate(nd)}; ust={c:i for i,x in enumerate(nd) for c in x.get('children',[])}
def g(i): q=R.from_quat(nd[i].get('rotation',[0,0,0,1])); return g(ust[i])*q if i in ust else q
P={}
for a,s in(('Left_',-1),('Right_',1)):
    for f,k0,k1 in(('Index',(14,22,14),(38,62,40)),('Middle',(18,26,16),(48,66,44)),('Ring',(22,28,18),(52,68,46)),('Pinky',(26,30,18),(54,68,46)),('Thumb',(6,10,10),(14,24,24))):
        for j,sg in enumerate(('Proximal','Intermediate','Distal')):
            i=ad[a+f+sg]; pg=g(ust[i]); q=R.from_quat(nd[i]['rotation']); r=[]
            for k in(k0,k1): ek=np.array([0,0,s])*(1 if f!='Thumb' else .5)+(np.array([0,-s,0])*.5 if f=='Thumb' else 0); r+=np.round(((pg.inv()*R.from_rotvec(ek*np.radians(k[j]))*pg)*q).as_quat(),4).tolist()
            P[a+f+sg]=r
par=np.round(A.parG['Hips'].as_quat(),5).tolist(); of=lambda b:np.round(A.of[b],5).tolist()
SAB=dict(par=par,ofs={b:of(b) for b in BONES[1:]}, diz={b:np.round(A.T[b].inv().apply(Z),5).tolist() for b in BONES if 'Leg' in b}, ust={b:A.ust[b] for b in BONES})
from paket import SOL
SAB['taban']={a:np.round((A.T[a+'Foot'].inv().apply(SOL[a])),5).tolist() for a in SOL}
SAB['burun']={a:np.round(A.T[a+'Toes'].inv().apply(SOL[a][2]-SOL[a][1]),5).tolist() for a in SOL}
open(sys.argv[1],'w').write('''// SON CEPHE – (106) Ali'nin hareket klipleri. Üretici: Gelistirme/WebOyun/testler/v106/kaynak (elle değiştirilmez).
// Kaynaklar: ACCAD Open Motion Project, The Ohio State University (CC BY 3.0) · The 100STYLE Dataset, Ian Mason ve ark. (CC BY 4.0) · Environment-aware Motion Matching veri kümesi, Ponton, Andrews, Andújar ve Pelechano, zenodo.org/records/17220516 (CC BY 4.0) · Combining Motion Matching and Orientation Prediction veri kümesi, Ponton, Yun, Andújar ve Pelechano, zenodo.org/records/7048601 (CC BY 4.0). Ali'nin iskeletine aktarıldı, döngüye alındı, ayak kayması giderildi.
// örnek: 22 kemik × dönüş(4) · kalça(3) · bilekler(6) · temas(2) · yol ya da dönüş(1) · evre(1) · boş(1)
export const KEMIK = '''+J.dumps(BONES)+''';
// ad, ilk örnek, örnek sayısı, süre (sn), bir çevrimde alınan yol (iskelet birimi), yön (derece, sağ +)
export const KLIP = '''+J.dumps(T,ensure_ascii=False)+''';
export const SABIT = '''+J.dumps(SAB)+''';
export const PARMAK = '''+J.dumps(P)+''';
export const KANAL = '''+str(KA)+''', OLCEK = '''+str(OL)+''';
export const VERI = "'''+base64.b64encode(b).decode()+'''";
'''); print('KB',os.path.getsize(sys.argv[1])//1024,T)
