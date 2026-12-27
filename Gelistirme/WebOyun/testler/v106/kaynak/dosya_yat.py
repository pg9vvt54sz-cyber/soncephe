"""yat2.pkl + yat3.pkl → aliYatKlip.js (109)"""
import pickle,sys,base64,json; from yatham import *
B=pickle.load(open('yat2.pkl','rb')); G=pickle.load(open('yat3.pkl','rb')); T=[]; D=[]; o=0
def koy(ad,b,Tt,yol,aci,c):
    global o
    r=b['Rl'].copy(); r[:,0]=A.parG['Hips'].as_matrix().T@r[:,0]; q=R.from_matrix(r.reshape(-1,3,3)).as_quat().reshape(len(r),NB,4)
    for i in range(1,len(q)): s=np.sign((q[i]*q[i-1]).sum(-1,keepdims=True)); s[s==0]=1; q[i]*=s
    D.append(np.concatenate([q.reshape(len(q),-1)*32767,b['h']*16384,c[:,None]*16384],1)); T.append([ad,o,len(q),round(Tt,4),round(float(yol),5),aci]); o+=len(q)
# ortak evre: aynı uzuvlar aynı anda basar; klipler karışırken kol ve bacak birbirini götürmez
T0=B['Sur_I']['tem'][:,[0,2,4,6]]
for n,b in B.items():
    t=b['tem'][:,[0,2,4,6]]; k=int(np.argmax([(np.roll(t,j,0)*T0).sum() for j in range(32)])); print(n,k,end=' '); b['Rl']=np.roll(b['Rl'],k,0); b['h']=np.roll(b['h'],k,0)
for n,b in B.items(): koy(n,b,b['T'],b['D'],b['aci'],np.zeros(32))
for n,g in G.items():
    if 'Kalk' in n: g['c']=np.maximum.accumulate(g['c'])
    elif n in('YatCom','YatDik'): g['c']=np.minimum.accumulate(g['c'])
    koy(n,g,g['T'],0,0,g['c'])
X=np.round(np.concatenate(D)); assert np.abs(X).max()<32768; print(len(X),'örnek'); 
open(sys.argv[1],'w').write('''// SON CEPHE – (109) Ali'nin yatma ve sürünme klipleri. Üretici: Gelistirme/WebOyun/testler/v106/kaynak/yat*.py (elle değiştirilmez).
// Kaynak: ACCAD Open Motion Project, The Ohio State University (CC BY 3.0). Yan, çapraz ve dönüş kliplerinin (Sur_S/L/IS/IL/GS/GL, Hiz_S/L/IS/IL/GS/GL, YatDon*) kaydı yoktur: aynı kayıtların zamanlaması ve gövdesiyle, dirsek ve diz basışları yeniden çözülerek üretildi.
// örnek: 22 kemik × dönüş(4) · kalça(3) · yükselme 0-1. satır: ad, ilk örnek, örnek sayısı, süre (sn), çevrimde yol (iskelet birimi; dönüşte rad), yön (derece, sağ +)
export const YKLIP = '''+json.dumps(T)+''';
export const YKANAL = 92, YVERI = "'''+base64.b64encode(X.astype('<i2').tobytes()).decode()+'";\n')
