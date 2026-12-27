# sabit yönlü bölümler: gövde yönüne göre açı, hız
import sys,os; from bvh import *; import warnings; warnings.filterwarnings('ignore')
esik=float(sys.argv[1])
for f in sys.argv[2:]:
    b=Bvh(f); br=100 if abs(b.of).max()>5 else 1; r=b.p[:,b.i('RightShoulder')]-b.p[:,b.i('LeftShoulder')]+b.p[:,b.i('RightHip')]-b.p[:,b.i('LeftHip')]; r=yum(r[:,[0,2]],.15/b.dt); r/=np.linalg.norm(r,axis=1)[:,None]; f2=np.stack([r[:,1],-r[:,0]],1)
    k=yum(b.p[:,0][:,[0,2]],.18/b.dt)/br; v=np.gradient(k,b.dt,axis=0); vi=(v*f2).sum(1); vs=(v*r).sum(1); h=np.hypot(vi,vs); a=np.unwrap(np.arctan2(vs,vi)); w=abs(np.gradient(yum(a,.15/b.dt),b.dt)); m=(h>esik)&(w<1.3); i=0; print('#',os.path.basename(f),f'{b.n*b.dt:.0f}sn en hızlı {np.percentile(h,99.5):.2f}')
    while i<b.n:
        if m[i]:
            j=i
            while j<b.n and m[j]: j+=1
            if (j-i)*b.dt>.75: print(os.path.basename(f)[:-4],f'{i*b.dt:.2f}-{j*b.dt:.2f} açı {(np.degrees(np.median(a[i:j]))+180)%360-180:.0f}±{np.degrees(np.std(a[i:j])):.0f} hız {h[i:j].mean():.2f}')
            i=j
        i+=1
