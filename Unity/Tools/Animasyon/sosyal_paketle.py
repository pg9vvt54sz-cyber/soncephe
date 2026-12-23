# yeni.glb -> web/site/sosyalklip.js  (20 fps, int16 dönüş + kalça yeri; parmaklar yalnız gereken kliplerde tek poz)
import json,struct,base64,re,numpy as np
S='/tmp/claude-0/s/063057783081/scratchpad/'
def yukle(f):
    global J,B
    b=open(S+f,'rb').read(); n=struct.unpack('<I',b[12:16])[0]; J=json.loads(b[20:20+n]); B=b[28+n:]
    return J['animations']
def acc(i):
    a=J['accessors'][i]; v=J['bufferViews'][a['bufferView']]; o=v.get('byteOffset',0)+a.get('byteOffset',0); c={'SCALAR':1,'VEC3':3,'VEC4':4}[a['type']]; return np.frombuffer(B,'<f4',a['count']*c,o).reshape(-1,c)
K=re.search(r"KEMIK = (\[.*?\]);",open(S+'web/site/kosuklip.js').read()); 
KEM=json.loads(K.group(1).replace("'",'"')) if K else None
print(KEM)
NOD={}
def DUNYA(ad,KEM,q): # Hips uzayında kemik yönü -> kök uzayı
    n=next(i for i,x in enumerate(J['nodes']) if x.get('name')==ad); t=np.array(J['nodes'][n]['translation']); r=q[0]; v=np.tile(np.r_[t,0],(len(r),1)); c=r*[-1,-1,-1,1]; return ANA(qm(qm(r,v),c)[:,:3])
def ANA(v): return v
def ust(dq,r): return qm(dq,r)
ist=['Seat_Enter','Seat_Exit','Swim_F','Swim_Idle','Loot_Open','Interact','El_Salla','Zafer','Dans_Tavuk','Dans_Salsa','Icecek','Perende','Get_Up_Prone']
FPS=20; out={}
def qm(a,b): x,y,z,w=a.T; X,Y,Z,W=b.T; return np.stack([w*X+x*W+y*Z-z*Y,w*Y-x*Z+y*W+z*X,w*Z+x*Y-y*X+z*W,w*W-x*X-y*Y-z*Z],1)
ON={'El_Salla','Zafer','Dans_Salsa','Dans_Tavuk'}  # gövde yönü öne çevrilir (kayıttaki kişi yana dönük)
YOL={'El_Salla':[(0,.35),(.55,.8),(1.05,1.4),(1.55,.8),(2.05,1.4),(2.55,.8),(3.1,.35)]}  # el sallama iki kez ileri geri
def don(L):
    for f in L:
        for a in yukle(f):
            if a['name'] in ist and not (f.endswith('yeni.glb') and a['name']=='Dans_Salsa'): yield a
for a in don(['v35/yeni.glb','v35/salsa.glb']):
    T={}
    for c in a['channels']:
        s=a['samplers'][c['sampler']]; T[(J['nodes'][c['target']['node']]['name'],c['target']['path'])]=(acc(s['input'])[:,0],acc(s['output']))
    d=max(t[-1] for t,_ in T.values()); Y=YOL.get(a['name']); d=Y[-1][0] if Y else d; N=int(round(d*FPS))+1; tt=np.linspace(0,d,N); td=tt
    if Y: k=np.array(Y); tt=np.interp(tt,k[:,0],k[:,1]); tt=np.convolve(np.pad(tt,2,'edge'),np.ones(5)/5,'valid')
    q=[]
    for k in KEM:
        t,v=T.get((k,'rotation'),(np.array([0.]),np.array([next(n.get('rotation',[0,0,0,1]) for n in J['nodes'] if n.get('name')==k)])))
        v=v.copy()
        for i in range(1,len(v)):
            if v[i]@v[i-1]<0: v[i]*=-1
        w=np.stack([np.interp(tt,t,v[:,i]) for i in range(4)],1); w/=np.linalg.norm(w,axis=1,keepdims=True); q.append(w)
    t,v=T[('Hips','translation')]; h=np.stack([np.interp(tt,t,v[:,i]) for i in range(3)],1)
    if a['name']=='Perende': u=np.linspace(0,1,N)[:,None]; h=h-(h[-1]-h[0])*[1,0,1]*u*u*(3-2*u) # yerinde: yana kayma çıkarılır
    if a['name'] in ON:
        g=lambda ad: DUNYA(ad,KEM,q)
        yan=g('Left_UpperLeg')-g('Right_UpperLeg'); yw=np.unwrap(np.arctan2(yan[:,2],yan[:,0])); kk=11 if a['name']!='Dans_Salsa' else 1
        yw=np.convolve(np.pad(yw,kk//2,'edge'),np.ones(kk)/kk,'valid') if a['name']!='Dans_Salsa' else np.full(N,yw.mean()); print('  yön',np.degrees(yw[[0,N//2,-1]]).round())
        if 'EKSEN' not in globals(): pass
        dq=np.stack([0*yw,np.sin(yw/2),0*yw,np.cos(yw/2)],1); q[0]=ust(dq,q[0]); h0=h[0]*[1,0,1]; h=(h-h0); c,s_=np.cos(yw),np.sin(yw); hx=h[:,0]*c+h[:,2]*s_; hz=-h[:,0]*s_+h[:,2]*c; h=np.stack([hx,h[:,1],hz],1)+h0
    m=np.abs(h).max(); 
    out[a['name']]=dict(s=round(float(d),4),n=N,m=round(float(m),5),q=base64.b64encode((np.concatenate(q)*32767).round().astype('<i2').tobytes()).decode(),p=base64.b64encode((h/m*32767).round().astype('<i2').tobytes()).decode()); print(a['name'],N,round(m,3),h[0].round(3))
js='''// SON CEPHE – sosyal ve etkileşim klipleri. Kaynak: Universal Animation Library 1-2 (Quaternius, CC0) ve CMU Motion Capture Database (ücretsiz, ticari kullanım serbest).
// Tools/Animasyon ile Erkek iskeletine aktarıldı; elle düzenlenmez (üretici: Tools/Animasyon/sosyal_paketle.py). q dönüş int16/32767, p kalça yeri int16*m/32767
import * as THREE from 'three';
import { KEMIK } from './kosuklip.js';
const V = '''+json.dumps(out,separators=(',',':'))+''';
const coz = s => { const b = atob(s), u = new Uint8Array(b.length); for (let i = 0; i < b.length; i++) u[i] = b.charCodeAt(i); return new Int16Array(u.buffer); };
export const SOSYAL = Object.keys(V);
export function sosyalKur(o) { for (const ad in V) { if (o[ad]) continue; const c = V[ad], Q = coz(c.q), P = coz(c.p), T = new Float32Array(c.n); for (let i = 0; i < c.n; i++) T[i] = c.s * i / (c.n - 1); const tr = KEMIK.map((k, b) => { const v = new Float32Array(c.n * 4), g = b * c.n * 4; for (let i = 0; i < v.length; i++) v[i] = Q[g + i] / 32767; return new THREE.QuaternionKeyframeTrack(k + '.quaternion', T, v); }); const h = new Float32Array(c.n * 3); for (let i = 0; i < h.length; i++) h[i] = P[i] * c.m / 32767; tr.push(new THREE.VectorKeyframeTrack('Hips.position', T, h)); const y = new THREE.AnimationClip(ad, c.s, tr); y.userData = { lib: 1, natZ: ad === 'Swim_F' ? 1.05 : 0 }; o[ad] = y; } return o; }
'''
open(S+'web/site/sosyalklip.js','w').write(js); print(len(js))
