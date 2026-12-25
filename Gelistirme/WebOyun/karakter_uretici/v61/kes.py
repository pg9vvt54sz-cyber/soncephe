# kafa sınırı: her karakterde Head/Neck ağırlığının dağılımı
from oku import *
for a in ['Can','Ali','Askim','Ahu','Aysun','Kumru','Elif','EskiCan']:
    j,D=glb(a); p=j['meshes'][0]['primitives'][0]; A={k:ac(j,D,v) for k,v in p['attributes'].items()}; K,L=isk(j,D); P=A['POSITION']; W=np.zeros(len(P)); 
    h=[L.index('Head'),L.index('Neck')]
    for c in range(4): W+=np.isin(A['JOINTS_0'][:,c],h)*A['WEIGHTS_0'][:,c]
    m=W>.5; print(a,'bas',m.sum(),'y',np.percentile(P[m,1],[0,2,10,50,100]).round(3),'boyun',K['Neck'].round(3),'kafa',K['Head'].round(3),'x',np.abs(P[m,0]).max().round(3))
