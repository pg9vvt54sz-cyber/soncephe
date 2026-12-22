# sonuc/*.json + karakter ölçüleri -> ../web/site/tutus.js (tarayıcı) ve tutus_unity.json (Unity)
import json,os,numpy as np; from scipy.spatial.transform import Rotation as Ro; from tarif import TARIF,KAR; from kavra import El,nrm
r4=lambda v:[round(float(x),4) for x in v]; r5=lambda v:[round(float(x),5) for x in v]
q=lambda M:Ro.from_matrix(np.asarray(M)).as_quat()   # x,y,z,w
S={}; K={}; E={}; U={'silah':{},'kar':{},'el':{}}
for n,T in TARIF.items():
    d=dict(tur=T['tur'],ad=T['ad'],muz=r4([0,T['muz'][1]/100,T['muz'][0]/100]),gez=round(T['gez']/100,4))
    d['dip']=r4([0,T['dip'][1]/100,T['dip'][0]/100]) if T['dip'] else None
    (z1,y1),(z2,y2)=T['r']; d['kabza']=r4([0,(y1+y2)/200,(z1+z2)/200])
    if T['tetik']: d['tetik']=r4([0,T['tetik'][1]/100,T['tetik'][0]/100])
    if T.get('kovan'): d['kovan']=r4([0,T['kovan'][1]/100-.012,T['kovan'][0]/100])
    s=json.load(open(f'sonuc/Erkek_{n}.json'))
    if 'sar_kutu' in s:
        d['sar']=[r4(s['sar_kutu'][0]),r4(s['sar_kutu'][1])]
        if isinstance(T['sar'],list): d['sarP']=[[round(a/100,4),round(b/100,4)] for a,b in T['sar']]
    G=json.load(open(f'geo/{n}.json')); P=np.array(G['P']).reshape(-1,3); d['kutu']=[r4(P.min(0)),r4(P.max(0))]; S[n]=d
for k in KAR:
    r=json.load(open(f'geo/{k}.json')); nm=[b['n'] for b in r['B']]; W=[np.array(b['w']).reshape(4,4).T for b in r['B']]; P=np.array(r['P']).reshape(-1,3); si=np.array(r['SI']).reshape(-1,4); sw=np.array(r['SW']).reshape(-1,4)
    p=lambda x:W[nm.index(x)][:3,3]; R=lambda x:W[nm.index(x)][:3,:3]/np.linalg.norm(W[nm.index(x)][:3,0]); dom=np.array(nm)[si[np.arange(len(si)),sw.argmax(1)]]
    ua,uc,hd=p('Right_UpperArm'),p('UpperChest'),p('Head'); gov=np.isin(dom,['Chest','UpperChest','Spine','Right_Shoulder','Left_Shoulder','Right_UpperArm','Left_UpperArm','Hips','Neck'])
    x=ua[0]*.70; m=gov&(np.abs(P[:,0]-x)<.03)&(np.abs(P[:,1]-(ua[1]-.02))<.035); on=P[m][:,2].max(); arka=P[gov&(np.abs(P[:,0])<.1)&(P[:,1]>uc[1]-.15)&(P[:,1]<uc[1]+.1)][:,2].min()
    ul=p('Right_UpperLeg'); mm=(np.abs(P[:,1]-(ul[1]-.05))<.04)&(P[:,0]<0)&np.isin(dom,['Hips','Right_UpperLeg']); kal=P[mm][:,0].min(); kaf=P[np.isin(dom,['Head'])]; goz=np.array([0,hd[1]+(kaf[:,1].max()-hd[1])*.42,kaf[:,2].max()*.8])
    K[k]=dict(cep=r4(np.array([x,ua[1]-.02,on])-uc),goz=r4(goz-hd),sirt=r4([0,0,arka-uc[2]]),kalca=r4([kal-ul[0],-.05,0.0]),qC=r5(q(R('UpperChest'))),qH=r5(q(R('Head'))),qB=r5(q(R('Right_UpperLeg'))),kol=r4([np.linalg.norm(p('Right_LowerArm')-ua),np.linalg.norm(p('Right_Hand')-p('Right_LowerArm'))]),omuz=round(float(abs(ua[0])),4))
    # göğsün ön yüzeyi (UpperChest'e göre): dipçik bu yüzeye girmez
    a=.03; x0,y0,n,mm2=-.27,-.45,19,24; Q=P[gov]-uc; Fz=np.full((mm2,n),-9.)
    for j in range(mm2):
        for i in range(n):
            t=(np.abs(Q[:,0]-(x0+i*a))<a*.75)&(np.abs(Q[:,1]-(y0+j*a))<a*.75)
            if t.sum()>1: Fz[j,i]=np.quantile(Q[t][:,2],.97)
    K[k]['yuz']=dict(x0=x0,y0=y0,a=a,n=n,m=mm2,z=[round(float(v),3) for v in Fz.ravel()])
    print(k,K[k]['cep'],'goz',K[k]['goz'],'sirt',K[k]['sirt'],'kalca',K[k]['kalca'],'kol',K[k]['kol'])
    H={y:El(k,y) for y in('Right','Left')}; U['kar'][k]=dict(K[k],kemik={y:{a:dict(p=r5(H[y].J[i]),q=r5(q(H[y].Q[i]))) for i,a in enumerate(H[y].ad)} for y in H})
    for n in TARIF:
        f=f'sonuc/{k}_{n}.json'
        if not os.path.exists(f): print('EKSİK',f); continue
        s=json.load(open(f)); o={}
        for key,y in (('R','Right'),('L','Left'),('M','Left')):
            if key not in s: continue
            h=H[y]; A=np.array(s[key]['R']); X=[np.array(m) for m in s[key]['X']]; o[key]=dict(p=r5(s[key]['p']),q=r5(q(A@h.Q[0])),f=[])
            for b in range(1,16):
                par=0 if (b-1)%3==0 else b-1; o[key]['f'].append(r4(q(h.Q[par].T@X[b-1]@h.Q[b])))
            if key=='R' and 'Xd' in s['R']: X2=s['R']['Xd']; o['R']['d']=[r4(q(h.Q[0 if j==0 else 3+j].T@np.array(X2[j])@h.Q[4+j])) for j in range(3)]
            U['el'].setdefault(f'{k}|{n}',{})[key]=dict(p=r5(s[key]['p']),r=r5(q(A)),x=[r5(q(m)) for m in X],**({'d':[r5(q(np.array(m))) for m in s['R']['Xd']]} if key=='R' and 'Xd' in s['R'] else {}))
        E[f'{k}|{n}']=o
U['silah']=S
js='// ÜRETİLMİŞ DOSYA (Tools/Silah/tutus/paketle.py): silah bağlantı noktaları, karakter ölçüleri ve gerçek yüzeyden hesaplanmış el/parmak pozları.\n// Silah uzayı: +Z namlu, +Y yukarı, +X karakterin solu (metre). q: x,y,z,w. f: 15 parmak kemiği (baş, işaret, orta, yüzük, serçe × 3), d: işaret parmağı tetik dışında.\n'
js+='export const SILAH = '+json.dumps(S,ensure_ascii=False,separators=(',',':'))+';\nexport const KAR = '+json.dumps(K,separators=(',',':'))+';\nexport const EL = '+json.dumps(E,separators=(',',':'))+';\n'
open('../web/site/tutus.js','w').write(js); json.dump(U,open('tutus_unity.json','w'),ensure_ascii=False,separators=(',',':')); print('tutus.js',len(js))
