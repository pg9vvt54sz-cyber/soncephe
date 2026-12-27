import sys,json; from aktar import *
def ver(ad,f,t0,t1):
    k=ik(aktar(f)); i=np.arange(int(t0*60),min(k.n,int(t1*60)))
    q,h=yerel(k); y=govde(k)[i]; Rr=R.from_euler('y',-np.median(y)); h=Rr.apply(h[i]-[k.h[i][:,0].mean()*1,0,k.h[i][:,2].mean()]); h[:,0]*=0; h[:,2]*=0; q=q[i]
    hq=Rr*k.q['Hips'][i]; q[:,0]=(A.parG['Hips'].inv()*hq).as_quat(); return dict(ad=ad,q=np.round(q,4).tolist(),h=np.round(h,4).tolist(),kemik=BONES)
if __name__=='__main__':
    L=json.loads(sys.argv[1]); json.dump([ver(*l) for l in L],open(sys.argv[2],'w'))
