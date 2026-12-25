import json,base64,numpy as np,re,sys
K=re.search(r"KEMIK = \[(.*?)\]",open('../../web/site/kosuklip.js').read()).group(1).replace("'","").replace(" ","").split(',')
C=json.load(open('klip62.json'))
def hiz(ad):
    c=C[ad]; q=np.frombuffer(base64.b64decode(c['q']),'<i2').reshape(-1,c['k'],4)/32767.; q=q/np.linalg.norm(q,axis=2,keepdims=True); a=2*np.degrees(np.arccos(np.clip(abs((q*np.roll(q,-1,1)).sum(2)),0,1)))/(c['s']/c['k'])/60; return {k:round(float(a[K.index(k)].max()),1) for k in('Left_UpperLeg','Left_LowerLeg','Right_LowerLeg','Left_Foot','Left_Toes')}
for ad in sys.argv[1:]:
    c=C[ad]; q=np.frombuffer(base64.b64decode(c['q']),'<i2').reshape(-1,c['k'],4)/32767.; print(ad,hiz(ad)); print('  sol diz',np.round(2*np.degrees(np.arccos(np.clip(abs(q[K.index('Left_LowerLeg'),:,3]),0,1)))).astype(int).tolist())
