# her karakter × her bıçak için kabza tutuşu (kavra.py çözücüsü) -> sonuc/<kar>_<tur>.json + önizleme
import sys,json,os,time; from kavra import *; from kare import dort
from PIL import Image as PI
Z=np.array([0,0,1.]); Y=np.array([0,1.,0])
K={'komando':((4.4,1.65),(-5.0,1.65)),'karambit':((4.4,2.1),(-4.6,1.95)),'avci':((4.4,1.6),(-5.2,1.55)),'kelebek':((4.2,1.7),(-5.4,1.7)),'pala':((4.0,1.7),(-4.8,1.55))}
IT=int(os.environ.get('IT','60')); ROL=[int(q) for q in os.environ.get('ROL','-30,0,30').split(',')]
def tup(u,b,a,h,m=20,n=14,us=2.4):  # sade kabza: çözüm hedefi
    P=[];F=[]
    for i in range(n+1):
        c=u+(b-u)*i/n
        for j in range(m): t=2*np.pi*j/m; C,S=np.cos(t),np.sin(t); P.append(c+[a*np.sign(C)*abs(C)**(2/us),h*np.sign(S)*abs(S)**(2/us),0])
    for i in range(n):
        for j in range(m): p,q=i*m+j,i*m+(j+1)%m; F+=[[p,p+m,q],[q,p+m,q+m]]
    P+= [u,b]; k=len(P)
    for j in range(m): F+=[[k-2,j,(j+1)%m],[k-1,n*m+(j+1)%m,n*m+j]]
    return np.array(P),np.array(F)
OLC={'komando':(.0128,.0150),'karambit':(.0108,.0155),'avci':(.0112,.0150),'kelebek':(.0072,.0128),'pala':(.0112,.0140)}
LIM={'komando':.044,'karambit':.050,'avci':.0565,'kelebek':.057,'pala':.0485}
SON={}
def coz2(el,al,Ro,to,x0L,lim,hb):
    ix=el.ad.index(el.yan+'_IndexProximal'); px=el.ad.index(el.yan+'_PinkyProximal')
    B0=np.stack([el.f,el.i,el.p],1); el.R0=np.stack(Ro,1)@B0.T; k=el.ad.index(el.yan+'_MiddleProximal'); el.t0=to-el.R0@(el.J[k]-el.H)
    nat=np.array([0]*6+[.45,0,.35,.45,.4]+[0,1.0,1.15,.55]*4,float)
    seg=[]  # her boğumun bütün köşeleri: içe girme cezası + yastık teması
    def E(x):
        v=el.poz(x); f=al(v); e=2.2e4*np.sum(np.minimum(f+.0006,0)**2)+6e4*np.sum(np.minimum(f+.003,0)**2)+2.2e4*np.sum(np.maximum(v[:,2]-lim,0)**2)
        for vx,q,g in el.ped: m=max(smin(f[vx]),0); w=(70,170,170)[g] if q else (12,90,260)[g]; e+=w*(m*m if m<.02 else .0004+(m-.02)*.05)
        for vx in el.avuc: m=max(smin(f[vx]),0); e+=230*(m*m if m<.02 else .0004+(m-.02)*.04)
        e+=.10*np.sum(x[3:6]**2)+.004*np.sum(x[:3]**2)+.002*np.sum((x-nat)[11:]**2)+.004*np.sum((x-nat)[6:11]**2)
        e+=150*(el.nokta(ix,el.J[ix])[2]-lim+.017)**2; u=el.nokta(3,(el.J[3]+el.uc['Thumb'])/2)-hb; e+=110*np.sum(u*u)  # işaret parmağı balçağın dibinde, başparmak kabzanın öbür yanında
        y=x[11:].reshape(4,4); d=np.diff(y,axis=0); e+=.004*np.sum(d[:,1:]**2)+.02*np.sum(np.maximum(y[:,3]-y[:,2]*.75-.1,0)**2)+.02*np.sum(np.diff(y[:,0])**2); return e
    SON['E']=E
    if x0L is None: return
    en=None
    for b in x0L:
        x0=nat.copy(); x0[:3]=np.array(b)/.05; x0=yanas(el,al,x0,None); r=minimize(E,x0,method='L-BFGS-B',bounds=[(max(l,c-w),min(h,c+w)) for (l,h),c,w in zip(sinir(),x0,[.6]*3+[.55]*3+[2]*21)],options=dict(maxiter=IT,maxfun=IT*40,eps=2e-4))
        if en is None or r.fun<en.fun: en=r
    def bas(x):  # başparmak ayrı aranır: kabzanın üstünden dolanıp parmakları kapatır
        bs=sinir()[6:11]; eb=E(x); xb=x
        for s in ((.45,0,.35,.45,.4),(.9,-.3,.2,.4,.5),(.8,.3,.6,.5,.6),(.2,-.4,.0,.6,.6),(.6,-.5,.7,.3,.3),(.9,.2,-.2,.7,.7)):
            q=x.copy()
            def Eb(y): q[6:11]=y; return E(q)
            r=minimize(Eb,s,method='L-BFGS-B',bounds=bs,options=dict(maxiter=25,maxfun=400,eps=2e-4))
            if r.fun<eb: eb=r.fun; xb=x.copy(); xb[6:11]=r.x
        return xb
    r=minimize(E,bas(en.x),method='L-BFGS-B',bounds=sinir(),options=dict(maxiter=IT,maxfun=IT*40,eps=5e-5)); return r.x,r.fun
def renk(R):
    d=R.w.argmax(1)[R.F]; g=np.median(d,1).astype(int); C=[(226,170,130),(230,90,80),(90,200,110),(90,140,230),(230,200,80),(190,100,210)]; g=np.where(g==0,0,1+(g-1)//3); return [(g==i,C[i]) for i in range(6)]
def ince(el,al,x,lim=9):  # her parmağı ayrı ayrı temas edene kadar kapat, sonra hafifçe birlikte düzelt
    E=SON['E']; e=E(x)
    for tur in range(2):
        for q in (1,2,3,0):
            j=11+q*4; vx=np.where(el.w[:,4+q*3:7+q*3].sum(1)>.5)[0]; pd=[v for v,p,g in el.ped if p==q+1]
            def T(z,top): 
                v_=el.poz(z); f=al(v_); return 2e4*np.sum(np.maximum(v_[vx][:,2]-lim,0)**2)+9e3*np.sum(np.minimum(f[vx]+.0008,0)**2)+3e4*np.sum(np.minimum(f[vx]+.003,0)**2)+sum(k*(max(smin(f[v]),0)*100)**2*.012 for v,k in zip(pd,top))
            top=(.4,1,1.2)[-len(pd):]; bz=T(x,top)+.004*np.sum((x[j+1:j+4]-[1.,1.15,.55])**2)*0; xb=x.copy()
            for st in ((x[j],.5,.9,.5),(x[j],.9,.9,.5),(x[j],1.2,.7,.4),(x[j],.7,1.4,.8),tuple(x[j:j+4])):
                z=x.copy()
                def G(y): z[j:j+4]=y; return T(z,top)+.01*max(0,y[3]-y[2]*.8-.1)**2+.004*(y[0]-x[j])**2
                r=minimize(G,st,method='L-BFGS-B',bounds=[(-.16,.16),(-.12,1.55),(0,1.75),(0,1.15)],options=dict(maxiter=30,eps=3e-4))
                if r.fun<bz-1e-5: bz=r.fun; xb=x.copy(); xb[j:j+4]=r.x
            x=xb
    return x
if __name__=='__main__' and os.environ.get('INCE'):
    kar=sys.argv[1]; R=El(kar,'Right')
    for n in sys.argv[2].split(','):
        s=json.load(open(f'sonuc/{kar}_{n}.json')); x=np.array(s['xr']); r=json.load(open(f'geo/{n}.json')); V,F=temiz(np.array(r['P']).reshape(-1,3),np.array(r['I']).reshape(-1,3))
        (z1,y1),(z2,y2)=K[n]; u=np.array([0,y1/100,z1/100]); b=np.array([0,y2/100,z2/100]); a=nrm(u-b); c=u*.5+b*.5
        lo,hi=np.minimum(u,b)-.13,np.maximum(u,b)+[.13,.13,.17]; tV,tF=tup(u,b-a*.02,*OLC[n]); al=Alan(tV,tF,lo,hi,.0025)
        g=V[F].mean(1); on=(g[:,2]>u[2]+.004)|(n=='karambit')&(g[:,2]<-.056); al2=Alan(V,F[on],lo,hi,.0025); al2.G=np.abs(al2.G); # balçak/namlu/halka: kabuk uzaklığı
        al.G=np.minimum(al.G,al2.G-.0012); rol=s['rol']; q=np.array([np.sin(np.radians(rol)),-np.cos(np.radians(rol)),0]); f=nrm(q-q@a*a); P=np.cross(a,f); to=c-P*.03+f*.012
        coz2(R,al,(f,a,P),to,None,LIM[n],np.array([OLC[n][0]+.009,c[1]+.006,LIM[n]-.012])); t0=time.time(); o0=olc(R,al,x); x=ince(R,al,x,LIM[n]+.001); o=olc(R,al,x); v=R.poz(x)
        uc=lambda o:' '.join(f'{k[:2]}{k[-1]}:{v}' for k,v in o['temas'].items() if k[-1] in '23'); print(kar,n,'ic',o0['ic_mm'],'->',o['ic_mm'],o['ic3'],'|',uc(o0),'->',uc(o),round(time.time()-t0),'sn',flush=True)
        dort([(V,F,(120,130,145))]+[(v,R.F[m],k) for m,k in renk(R)],c,2300).save(f'onizle/i_{kar}_{n}.png'); ci=cikti(R,x); s.update(xr=x.tolist(),olc=o,R={k:np.asarray(q).round(5).tolist() for k,q in ci.items()}); json.dump(s,open(f'sonuc/i_{kar}_{n}.json','w'))
    sys.exit()
if __name__=='__main__':
    kar=sys.argv[1]; R=El(kar,'Right')
    for n in sys.argv[2].split(','):
        t0=time.time(); r=json.load(open(f'geo/{n}.json')); V,F=temiz(np.array(r['P']).reshape(-1,3),np.array(r['I']).reshape(-1,3))
        (z1,y1),(z2,y2)=K[n]; u=np.array([0,y1/100,z1/100]); b=np.array([0,y2/100,z2/100]); a=nrm(u-b); c=u*.5+b*.5
        lo,hi=np.minimum(u,b)-.13,np.maximum(u,b)+[.13,.13,.17]; tV,tF=tup(u,b-a*.02,*OLC[n]); al=Alan(tV,tF,lo,hi,.0025)
        g=V[F].mean(1); on=(g[:,2]>u[2]+.004)|(n=='karambit')&(g[:,2]<-.056); al2=Alan(V,F[on],lo,hi,.0025); al2.G=np.abs(al2.G); # balçak/namlu/halka: kabuk uzaklığı
        al.G=np.minimum(al.G,al2.G-.0012); en=None
        for rol in ROL:
            q=np.array([np.sin(np.radians(rol)),-np.cos(np.radians(rol)),0]); f=nrm(q-q@a*a); P=np.cross(a,f)
            for kay in (0,):
                to=c-P*.03+f*.012+a*kay; x,e=coz2(R,al,(f,a,P),to,((0,0,0),(0,.012,0)),LIM[n],np.array([OLC[n][0]+.009,c[1]+.006,LIM[n]-.012])); o=olc(R,al,x)
                if en is None or e<en[1]: en=(x,e,o,rol,cikti(R,x),R.poz(x))
        x,e,o,rol,ci,v=en; dort([(V,F,(120,130,145))]+[(v,R.F[m],k) for m,k in renk(R)],c,2300).save(f'onizle/{kar}_{n}.png'); print(kar,n,rol,round(float(e),3),'ic',o['ic_mm'],o['ic3'],'avuc',o['avuc'],' '.join(f'{k[:2]}{k[-1]}:{v}' for k,v in o['temas'].items() if k[-1] in '23'),round(time.time()-t0),'sn',flush=True)
        json.dump({'k':kar,'n':n,'xr':x.tolist(),'e':float(e),'olc':o,'rol':rol,'R':{k:np.asarray(q).round(5).tolist() for k,q in ci.items()}},open(f'sonuc/{kar}_{n}.json','w'))
