# 23 hareketin kaynakları ve ayarları
C=json.load(open('klip62.json')) if os.path.exists('klip62.json') else {}; TEK=set(); Pn={}; HAM={}
def kolsal(r,k): # kol sallanışı ortalama poza doğru k oranında kısılır
    AK=[i for i,b in enumerate(KEMIK_AD) if re.match(r'(Left|Right)_(UpperArm|LowerArm)$',b)]; q=r['q']
    for i in AK:
        a=q[i]*np.sign((q[i]*q[i][:1]).sum(-1,keepdims=True)); m=a.mean(0); m/=np.linalg.norm(m); a=a*np.sign(a@m)[:,None]; b=m*(1-k)+a*k; q[i]=b/np.linalg.norm(b,axis=-1,keepdims=True)
import re; KEMIK_AD=re.search(r"KEMIK = \[(.*?)\]",open('../../web/site/kosuklip.js').read()).group(1).replace("'","").replace(" ","").split(',')
def I(ad,**o): # ileri yürüyüş/koşu
    if AD and ad not in AD: return
    o['ad']=ad
    if 'kes' in o: o['src']=kaynak2(o['src'],o['kes'])
    r,P=isle(o)
    if 'sal' in o: kolsal(r,o['sal'])
    C[ad]=dict(s=round(r['sure'],5),v=round(r['hiz'],5),k=r['K'],q=base64.b64encode(np.round(r['q']*32767).astype('<i2').tobytes()).decode(),p=base64.b64encode(np.round(r['p']*30000).astype('<i2').tobytes()).decode()); Pn[ad]=P
def Yn(ad,**o):
    if AD and ad not in AD: return
    o['ad']=ad; C[ad],Pn[ad]=yurut(o)
# --- silahlı
I('S_Yuru',src='35_01',hiz=1.75,kad=2.25,zip=.8,bas=-2,esik=.012,kalca=.945,gec=.12,basz=.36,omuz=.5)
I('S_Kos',src='09_06',hiz=4.9,kad=3.35,zip=.7,bas=-3,esik=.010,kalca=.91,gec=.12,basz=.42,omuz=.45,egim=.06)
I('S_Depar',src='143_01',hiz=6.8,kad=4.2,zip=.7,bas=-2,boy=1.0,esik=.008,kalca=.90,gec=.10,basz=.42,egim=.16,omuz=.5)
Yn('S_Geri',src='132_13',kes=[1.0,6.6],L=[1.0,1.7],boy=1.2,tempo=1.5,kalca=.93,bas=0,yon=[0,0,-1],K=32,esik=.012)
Yn('S_Sol',src='141_33',kes=[0.5,8.3],L=[.7,1.6],esik=.022,yon=[1,0,0],boy=1.0,tempo=1.3,kalca=.935,bas=0,K=32)
Yn('S_Sag',src='141_33',kes=[0.5,8.3],L=[.7,1.6],esik=.022,yon=[-1,0,0],boy=1.0,tempo=1.3,kalca=.935,bas=0,K=32,ayna=1)
# --- silahsız
I('B_Yuru',sal=.62,src='08_01',hiz=1.75,kad=2.1,zip=.9,bas=0,esik=.035,kalca=.955,gec=.12,basz=.36)
I('B_Kos',src='16_46',hiz=5.7,kad=3.5,zip=.85,bas=-1,esik=.012,kalca=.905,gec=.12,basz=.44)
I('B_Depar',src='143_01',hiz=7.8,kad=4.5,zip=.7,bas=-2,boy=1.0,esik=.008,kalca=.90,gec=.10,basz=.42,egim=.12)
def Tk(ad,**o):
    TEK.add(ad)
    if AD and ad not in AD: return
    o['ad']=ad; q,h,S=tekil(o); HAM[ad]=(q,h); C[ad]=dict(paket(q,h,S,0,len(h)),t=1); Pn[ad]=fk_h(q,h)
def Bk(ad,**o):
    if AD and ad not in AD: return
    o['ad']=ad; q,h,S=bekle(o); HAM[ad]=(q,h); C[ad]=paket(q,h,S,0,len(h)); Pn[ad]=fk_h(q,h)
def Sb(ad,**o):
    if AD and ad not in AD: return
    o['ad']=ad; r,P=serbest(o); C[ad]=r; Pn[ad]=P
Yn('B_Sag',src='143_40',kes=[0,99],L=[.8,1.9],esik=.022,yon=[-1,0,0],boy=1.0,tempo=1.2,kalca=.94,bas=0,K=32)
Yn('B_Sol',src='143_40',kes=[0,99],L=[.8,1.9],esik=.022,yon=[1,0,0],boy=1.0,tempo=1.2,kalca=.94,bas=0,K=32,ayna=1)
DUR_=dict(tur='bekle',src='140_06',kes=[14,29],L=[2.6,5],K=48,ayak=20,yum=4,son=.6,acik=.8)
if AD: AD+=['S_Bekle','E_Bekle','Y_Bekle']
Sb('S_Bekle',**DUR_,kalca=.93,egim=-.22)
Sb('S_Siper',**DUR_,kalca=.80,egim=-.12)
Sb('E_Bekle',**DUR_,kalca=.66,egim=-.10)
Yn('E_Yuru',src='136_10',kes=[2.0,9.6],L=[1.0,2.2],boy=1.15,tempo=1.35,kalca=.70,bas=0,yon=[0,0,1],K=32,esik=.014)
Bk('Y_Bekle',src='77_17',kes=[0,1.2],L=[.5,1.0],K=20,son=.3,hizla=.25,yat=1,dirsek=.36)
def Gc(ad,**o):
    TEK.add(ad)
    if AD and ad not in AD: return
    o['ad']=ad; q,h,S=gec(o); C[ad]=dict(paket(q,h,S,0,len(h)),t=1); Pn[ad]=fk_h(q,h)
Gc('Egil_Gecis',src='139_09',kes=[1.75,2.4],bas='S_Bekle',bit='E_Bekle',K=14,sure=.34)
Gc('Kalk_Gecis',src='139_09',kes=[2.9,4.3],bas='E_Bekle',bit='S_Bekle',K=16,sure=.38)
Tk('Yat_Gecis',src='77_17',kes=[1.5,4.1],ters=1,K=30,sure=.75,yat=1,bas='E_Bekle',bit='Y_Bekle')
Tk('Dogrul_Gecis',src='77_17',kes=[1.5,4.3],K=30,sure=.75,yat=1,bas='Y_Bekle',bit='E_Bekle',basP=.2,bitP=.3)
def Sr(ad,**o):
    if AD and ad not in AD: return
    o['ad']=ad; q,h,S,v=surun(o); C[ad]=paket(q,h,S,v,len(h)); Pn[ad]=fk_h(q,h); print('    doğal hız',round(v*OLC,2))
Sr('Surun_Ileri',src='133_02',kes=[4.2,8.0],L=[1.0,2.4],K=32,temel='Y_Bekle',sure=1.25)
Sr('Surun_Geri',src='133_02',kes=[4.2,8.0],ters=1,L=[1.0,2.4],K=32,temel='Y_Bekle',sure=1.35,gen=.7)
Tk('S_Zipla',src='16_01',kes=[.86,1.62],K=20,sure=.5,hava=1,kalcaY=[[0,.93],[.25,.97],[.6,.95],[1,.90]])
Tk('B_Zipla',src='13_39',kes=[1.22,1.95],K=20,sure=.5,hava=1,kalcaY=[[0,.93],[.25,.99],[.6,.97],[1,.90]])
Tk('B_KosZipla',src='127_25',kes=[.40,1.18],K=20,sure=.5,hava=1,kalcaY=[[0,.95],[.3,1.0],[.7,.97],[1,.90]])
if Pn: cek(Pn,'../g/serit62.jpg')
json.dump(C,open('klip62.json','w')); print({k:len(v['q']) for k,v in C.items()})
