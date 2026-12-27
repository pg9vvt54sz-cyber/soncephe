from yatham import *
def J(Rl,h,ad): return dict(ad=ad,kemik=BONES,q=[[((A.parG['Hips'].inv()*R.from_matrix(Rl[t,0])) if i==0 else R.from_matrix(Rl[t,i])).as_quat().round(5).tolist() for i in range(NB)] for t in range(len(Rl))],h=[x.round(5).tolist() for x in h])
