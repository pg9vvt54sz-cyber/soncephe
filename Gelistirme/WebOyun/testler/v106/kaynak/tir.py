"""(111) Engel aşma ve tırmanma klipleri → aliTirKlip.js. Yalnız kemik dönüşleri; kalça yolu, el ve ayak temasları oyunda engelin ölçüsünden çözülür."""
import sys,re,json,base64; from paket import *; from scipy.spatial.transform import Slerp; from scipy.ndimage import gaussian_filter1d
WO=sys.argv[1]; C={}
def orn(q,n):
    t=np.linspace(0,len(q)-1,n); x=np.arange(len(q)); return np.stack([Slerp(x,R.from_quat(q[:,j]))(t).as_quat() for j in range(q.shape[1])],1)
def al(ad,f,a,b,n):
    k=yukle(f); k=kes(k,np.arange(int(a*60),int(b*60)+1)); g=yum(np.unwrap(govde(k)),4); donusle(k,Yd(-g)); q,_=yerel(k); C[ad]=orn(np.asarray(q),n)
al('Kos','emm/jumps.bvh',77.45,78.45,31)   # koşarak yüksek engel: tek ayakla kalkış, bacaklar toplanır, açılır
al('Dur','emm/jumps.bvh',13.35,14.25,28)   # dururken: kollar yukarı uzanır, bacaklar toplanır
V=json.loads(re.search(r'const V = (\{.*?\});?\n',open(WO+'/anim51klip.js').read()).group(1))['Kenar_Cik']; K=re.search(r"KEMIK = \[(.*?)\]",open(WO+'/kosuklip.js').read()).group(1).replace("'",'').split(',')
q=np.frombuffer(base64.b64decode(V['q']),'<i2').reshape(len(K),V['n'],4).transpose(1,0,2)/32767; C['Kenar']=np.stack([q[:,K.index(b)] for b in BONES],1)   # CMU: kenara el basıp diz üstünden çıkma (oyunda zaten vardı)
o=0; L=[]; D=[]
for ad,q in C.items():
    q=q/np.linalg.norm(q,axis=-1,keepdims=True); L.append([ad,o,len(q)]); o+=len(q); D.append(q)
v=np.clip(np.round(np.concatenate(D)*32767),-32767,32767).astype('<i2')
open(sys.argv[2],'w').write("""// SON CEPHE – (111) Ali'nin engel aşma ve tırmanma kayıtları (kemik dönüşleri). Üretim: testler/v106/kaynak/tir.py; elle düzenlenmez.
// Kos, Dur: “Environment-aware Motion Matching” veri kümesi, Ponton, Andrews, Andújar ve Pelechano (zenodo.org/records/17220516), CC-BY 4.0. Kenar: CMU Graphics Lab Motion Capture Database (ticari kullanım serbest).
export const TKLIP = %s;
export const TVERI = "%s";
"""%(json.dumps(L),base64.b64encode(v.tobytes()).decode())); print(L,v.nbytes)
