# kaynak GLB → uret100.py'nin npz biçimi (Mixamo adlarıyla). Kod çalıştırmaz, yalnız sayı okur.
import sys,os,numpy as np; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from glb_oku import oku,glb
UD={'DEF-hips':'Hips','DEF-spine.001':'Spine','DEF-spine.002':'Spine1','DEF-spine.003':'Spine2','DEF-neck':'Neck','DEF-head':'Head'}
for y,s in(('.L','Left'),('.R','Right')):
    for a,b in(('shoulder','Shoulder'),('upper_arm','Arm'),('forearm','ForeArm'),('hand','Hand'),('f_middle.01','HandMiddle1'),('thigh','UpLeg'),('shin','Leg'),('foot','Foot'),('toe','ToeBase')): UD['DEF-'+a+y]=s+b
def yaz(p,ad,cik):
    K=oku(p,ad); B=[b for b in K['q'] if b]; A=[UD.get(b,b) for b in B]
    np.savez(cik,b=A,rq=np.stack([K['rq'][b].as_quat() for b in B]),rp=np.stack([K['rp'][b] for b in B]),q=np.stack([K['q'][b].as_quat() for b in B],1),p=np.stack([K['p'][b] for b in B],1)); return A
O=sys.argv[1]; R=sys.argv[2].rstrip('/')+'/' # R: referans paketlerin klasörü
import glob
for f in glob.glob(R+'fpp-tpp-shooter-starter/public/assets/character/animations/*.glb'): A=yaz(f,None,O+'/m_'+os.path.basename(f)[:-4]+'.npz')
u=R+'ecctrl/public/AnimationLibrary.glb'
for a in glb(u)[0]['animations']: A=yaz(u,a['name'],O+'/q_'+a['name']+'.npz')
print([a for a in A if 'iddle' in a or 'Hips'==a or 'Toe' in a])
