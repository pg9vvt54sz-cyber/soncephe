# Yürüyüş kliplerinin gerçek gidiş yönü: yere basan ayağın hızının tersi. kullanım: python3 yon.py <Kutuphane klasörü>
import sys, os; sys.dont_write_bytecode=True; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from evre import *
kl=sys.argv[1]+'/'
for f in ('SC_AnimKutuphanesi.fbx','SC_AnimAli.fbx','SC_Ali69.fbx'):
  for ad,mod,ust,egri,a,b in klipler(kl+f):
    if not any(s in ad for s in ('Walk_','Run_','Sprint_F','Jog','Crawl')): continue
    k={n:i for i,(n,_) in mod.items()}; N=60
    P=np.array([[dunya(k[x],mod,ust,egri,a+(b-a)*j/N)[:3,3] for x in ('Left_Toes','Right_Toes','Hips')] for j in range(N+1)])
    v=np.zeros(3); n=0
    for i in range(2):
      y=P[:,i,1]; d=np.diff(P[:,i],axis=0)*N/(b-a)
      m=(y[:-1]<y.min()+.18*np.ptp(y)); v+=d[m].sum(0); n+=m.sum()
    v=-v/n/100   # gövdenin gittiği yön = basan ayağın tersi (cm→m)
    print(f'{ad:20s} yere göre gidiş: sağa {-v[0]:6.2f} ileri {v[2]:6.2f} m/sn')
