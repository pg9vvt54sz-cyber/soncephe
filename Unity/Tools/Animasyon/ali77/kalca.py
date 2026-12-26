# Kalça ve bilek yükseklikleri (çömelerek koşuda kalçanın ne kadar ineceği). kullanım: python3 kalca.py <Kutuphane klasörü>
import sys, os; sys.dont_write_bytecode=True; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from evre import *
kl=sys.argv[1]+'/'
for f in ('SC_AnimKutuphanesi.fbx','SC_AnimAli.fbx','SC_Ali69.fbx'):
  for ad,mod,ust,egri,a,b in klipler(kl+f):
    if ad not in ('Idle','Walk_F','Ali_Run_F','Ali_Run_L','Ali_Run_R','Ali_Walk_B','Ali_Crouch_Idle','Ali_Crouch_Walk_F'): continue
    k={n:i for i,(n,_) in mod.items()}; P=np.array([[dunya(k[x],mod,ust,egri,a+(b-a)*j/24)[1,3] for x in ('Hips','Left_Foot','Right_Foot')] for j in range(24)])
    print(f'{ad:20s} kalça {P[:,0].mean():6.1f} ({P[:,0].min():.1f}-{P[:,0].max():.1f}) cm, en alçak bilek {P[:,1:].min():.1f}, en yüksek {P[:,1:].max():.1f}')
