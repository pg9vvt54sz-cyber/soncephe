"""klip kalitesi: gerçek hız, adım/dk, adım boyu, zıplama, gövde/kalça salınımı, kol, diz"""
from sec import *
import pickle
GO=float(os.environ.get('GO','.38'))
def olcum(o,v=None):
    q,h=o['q'],o['h']; n=len(q); Q={}
    for i,b in enumerate(BONES): u=A.ust[b]; Q[b]=(Q[u] if u else A.parG['Hips'])*R.from_quat(q[:,i])
    D={b:Q[b]*A.T[b].inv() for b in BONES}; p=A.fk(Q,h); cm=100/.473; e=lambda b:np.ptp(D[b].as_euler('yxz',degrees=True),axis=0)
    u=e('UpperChest'); hp=e('Hips'); lean=D['UpperChest'].as_euler('yxz',degrees=True)[:,1].mean()
    kol=[]; dir_=[]; diz=[]; el=[]
    for a in('Left_','Right_'):
        g=D['UpperChest'].inv(); d=g.apply(nrm(p[a+'LowerArm']-p[a+'UpperArm'])); kol.append(np.ptp(np.degrees(np.arctan2(d[:,2],-d[:,1])))); y=nrm(p[a+'LowerArm']-p[a+'UpperArm']); z=nrm(p[a+'Hand']-p[a+'LowerArm']); dir_.append(np.degrees(np.arccos((y*z).sum(1))).mean())
        y=nrm(p[a+'LowerLeg']-p[a+'UpperLeg']); z=nrm(p[a+'Foot']-p[a+'LowerLeg']); k=np.degrees(np.arccos(np.clip((y*z).sum(1),-1,1))); diz.append((k.max(),k.min())); m=(p[a+'Hand']-p['UpperChest'])*[1,1,1]; el.append(np.ptp(m[:,1])*cm)
    return dict(zip=np.ptp(h[:,1])*cm,yanK=np.ptp(h[:,0])*cm,egim=lean,gYon=u[0],gYan=u[2],kYon=hp[0],kYan=hp[2],kol=np.mean(kol),dir=np.mean(dir_),el=np.mean(el),diz=max(d[0] for d in diz),dizmin=min(d[1] for d in diz))
def yaz(n,q,h,T,v,hed=None):
    m=olcum(dict(q=q,h=h)); print(f"{n:22s} hız {v:.2f} adım/dk {120/T:4.0f} adım boyu {v*T/2:.2f}m | "+' '.join(f'{k} {x:.0f}' if k not in('zip','yanK') else f'{k} {x:.1f}' for k,x in m.items()),flush=True)
if __name__=='__main__':
    if len(sys.argv)<2:
        for n,(q,h,o) in pickle.load(open('cev.pkl','rb')).items(): yaz(n,q,h,o.T,o.v)
    else:
        for s in sys.argv[1:]:
            f,t0,t1,ac,*e=s.split(','); ad=os.path.basename(f)[:-4]
            try: o=cevrim(ad,[(f,float(t0),float(t1),e[0:1]==['a'])],aci=float(ac),gorev=GO)
            except SystemExit as x: print(str(x)[:150]); continue
            except Exception as x: print(ad,'HATA',repr(x)[:100]); continue
            q,h=son(o); yaz(f'{ad[:19]}/{o.say} {o.yon:.0f}°',q,h,o.T,o.v)
