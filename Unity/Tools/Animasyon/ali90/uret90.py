# (90) Ali'nin eski koşusu (klip66.js: Ali_Kos, Ali_Depar) ve silahlı yürüyüşü (klip62.js: S_Yuru) dik bacakla yeniden kurulur.
# Gövde, omuz, kol ve baş eski kayıttan aynen gelir; yalnız bacaklar ../ali85/uret85.py'nin çözümüyle kurulur: basan diz düz, sallanan diz ölçülü bükülür.
# (91) Ali_SIKos, Ali_SIDepar: elde silahla koşu, dizler insan gibi hafif bükülür (basarken ~26°, itişte ~14°); silahsız koşu ve yürüyüş dik bacaklı kalır.
# kullanım: python uret90.py Kaynak/Erkek_hedef.glb <WebOyun klasörü> dik90.js bakis.jpg
import sys,os,re,json,base64; A_=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..'); GLB,WEB,CIK,BAK=sys.argv[1:5]
import struct, numpy as np
from scipy.spatial.transform import Rotation as Ro
OLC=1.8387; KEMIK=json.loads(re.search(r'KEMIK = (\[.*?\])',open(WEB+'/kosuklip.js').read(),re.S)[1].replace("'",'"'))
m_=open(A_+'/ali71/uret71.py').read().split('# ---- klipler')[0]; m_=m_[m_.index('# ---- hedef iskelet'):]; m_='\n'.join(l for l in m_.split('\n') if not l.startswith('HZ=')); exec(m_)
u_=open(A_+'/ali85/uret85.py').read(); exec(u_[u_.index('from scipy.interpolate'):u_.index('SP,SQ,n=')]); KN=36; OLCEK=1.14
exec(u_[u_.index('def cevrim('):u_.index('L1=np.')].replace('(u*N)%N','(u*KN)%KN').replace('%N;','%KN;').replace('(i+1)%N]','(i+1)%KN]'))
g_=u_[u_.index('L1=np.'):u_.index("R={'Ali_Swag'")].replace('def klip(hiz,','def klip(KW,hiz,').replace('Q={k:cevrim(KQ[k],u+orta/N)*HZ[k].inv()*DQ[k] for k in KEMIK}','Q={k:cevrim(KW[0][k].as_quat(),u+KW[1]) for k in KEMIK}').replace('diz0=np.radians(5)','diz0=np.radians(DIZ0)').replace('[6,5,5,diz*.62,diz,10]','[DB,DIZ0,DI,diz*.72,diz,DB+4]')
DIZ0,DB,DI=6,8,6; exec(g_) # diz: orta basış, ilk basış, itiş (derece)
def eski(dos,ad): # kayıt → dünya dönüşleri + sol ayağın orta basış anı (0..1)
    t=open(WEB+'/'+dos).read(); c=json.JSONDecoder().raw_decode(t,re.search(r'"?\b%s"?:\s*(?=\{)'%ad,t).end())[0]; K=c['k']; q=np.frombuffer(base64.b64decode(c['q']),'<i2').reshape(len(KEMIK),K,4)/32767.; Q={}
    for i,k in enumerate(KEMIK):
        w=UST[k]; y=Ro.from_quat(q[i]); Q[k]=(Q[w] if w in Q else DQ[w])*y
    p=np.frombuffer(base64.b64decode(c['p']),'<i2').reshape(K,3)/30000.; w=UST['Hips']; P=fk(Q,DQ[w].apply(p*DS[w])+DP[w],K); z=(P['Left_Foot']-P['Hips'])[:,2]; y=P['Left_Toes'][:,1]
    if K!=KN:
        r=np.arange(KN)/KN*K; i=np.floor(r).astype(int); f=(r-i)[:,None]
        for k in Q: a=Q[k].as_quat(); b=a[(i+1)%K]; a=a[i]; b=b*np.sign((a*b).sum(1))[:,None]; Q[k]=Ro.from_quat(a+(b-a)*f)
    o=min((i for i in range(K) if z[i]>=0>z[(i+1)%K]),key=lambda i:y[i]); print(ad,'süre',c['s'],'hız',c['v'],round(c['v']*OLC*OLCEK,2),'m/s kare',K,'orta basış',o,'diz°',[round(float(np.degrees(np.arccos(np.clip(np.sum((P['Left_LowerLeg']-P['Left_UpperLeg'])*(P['Left_Foot']-P['Left_LowerLeg']),1)/L1/L2,-1,1)))[o]))]); return (Q,o/K),c
R={}
for ad,dos,kay,yeni,(DIZ0,DB,DI) in(('Ali_Kos','klip66.js',(21,29,50,33,35),'Ali_SKos',(6,8,6)),('Ali_Depar','klip66.js',(23,31,54,36,37),'Ali_SDepar',(6,8,6)),('S_Yuru','klip62.js',(17,24,38,24,30),'Ali_SYuru',(6,8,6)),
  ('Ali_Kos','klip66.js',(21,29,66,33,35),'Ali_SIKos',(26,15,14)),('Ali_Depar','klip66.js',(23,31,78,36,37),'Ali_SIDepar',(28,16,14))):
    W,c=eski(dos,ad); on,ar,dz,uo,ua=kay; r,P=klip(W,c['v']*OLC*OLCEK if ad!='S_Yuru' else 2.84,c['s'] if ad!='S_Yuru' else .66,on,ar,dz,uo,ua); 
    if ad!='S_Yuru': r['v']=c['v']
    for e in('f','y'):
        if e in c: r[e]=c[e]
    R[yeni or ad]=(r,P)
open(CIK,'w').write("// SON CEPHE – Ali'nin eski koşusu ve silahlı yürüyüşü, dik bacaklı (istek 90). Üretim: Unity/Tools/Animasyon/ali90/uret90.py. Elle düzenlenmez. Biçim klip62.js ile aynı.\nexport const DIK90 = "+json.dumps({k:v[0] for k,v in R.items()},separators=(',',':'))+';\n')
exec(u_[u_.index('from PIL import Image'):])
