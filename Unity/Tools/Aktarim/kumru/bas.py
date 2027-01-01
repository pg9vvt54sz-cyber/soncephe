# bas.py <ek.npz> <renk.jpg> <eski sivil_Kumru.bin> <eski lod.bin> <web klasörü> : sivil giysinin üstüne gelen baş ve saç; ayrıntı düzeyleri (lod.bin)
import numpy as np,sys,json,struct,subprocess,os
from PIL import Image
from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components as cc
fe,fr,fb,fl,WEB=sys.argv[1:6]; D=np.load(fe); p,N,uv,w,t,s,ad=[D[k] for k in('p','N','uv','w','t','sac','ad')]; ad=list(ad); LD=[D['l1'],D['l2'],D['l3']]; NP=len(p)
im=np.asarray(Image.open(fr).convert('RGB').resize((1024,1024),Image.LANCZOS)).astype(float)/255; col=lambda u:im[np.minimum((u[:,1]*1024).astype(int),1023),np.minimum((u[:,0]*1024).astype(int),1023)]
u=uv[t]; c=sum(col((u*np.array(b)[None,:,None]).sum(1)) for b in((.34,.33,.33),(.6,.2,.2),(.2,.6,.2),(.2,.2,.6)))/4; O=p[t].mean(1); st=s[t].sum(1)>=2
ten=(c[:,0]>c[:,2]*1.38)&(c[:,0]>c[:,1]*1.2)&(c[:,0]>.22); st&=~(ten&(np.abs(O[:,0]-.002)<.056)&(O[:,1]<.872)&(O[:,1]>.79)&(O[:,2]>-.045)); ic=(np.abs(O[:,0]-.002)<.085)&(O[:,1]>.825)&(O[:,2]>-.06)
al=st|(O[:,1]>.872)&(np.abs(O[:,0]-.002)<.1)|ic&ten

# boyun düz bir çizgiyle kesilir (üniformanın yakası kalmaz), ucu sivil gövdenin kendi boynuna (halka, .031 × .0305) doğru daralır; saç bütünüyle kalır
def kirp(V,T,d):
    ek={}; n=len(d); Y=[]; o=[]
    def ara(a,b):
        k=(min(a,b),max(a,b))
        if k not in ek: ek[k]=n+len(Y); Y.append((k[0],k[1],d[k[0]]/(d[k[0]]-d[k[1]])))
        return ek[k]
    for q in T:
        v=[]
        for i in range(3):
            a,b=int(q[i]),int(q[(i+1)%3])
            if d[a]>0: v.append(a)
            if (d[a]>0)!=(d[b]>0): v.append(ara(a,b))
        for i in range(1,len(v)-1): o.append((v[0],v[i],v[i+1]))
    if Y: a,b,q=(np.array(x) for x in zip(*Y)); q=q[:,None]; V=[np.concatenate([x,x[a]*(1-q)+x[b]*q]) for x in V]
    return V,np.array(o,int).reshape(-1,3)
Ts=t[st]; Tb=t[al&~st]; s0=s.astype(float)[:,None]; (p,N,uv,w,s0),Tb=kirp([p,N,uv,w,s0],Tb,p[:,1]-(.8405-.10*(p[:,2]-.01))); T=np.concatenate([Ts,Tb]); s=s0[:,0]>.99
bx,bz=.002,-.013; da=np.zeros(len(p),bool); da[np.unique(Tb)]=True; da[np.unique(Ts)]=False; r=np.hypot((p[:,0]-bx)/.0315,(p[:,2]-bz)/.031); u=np.clip((.858-p[:,1])/.018,0,1)*da*(r<1.9); u=u*u*(3-2*u); kk=1+u*(np.minimum(1,1.03/np.maximum(r,.01))-1); print('boyun halkası ölçüsü',np.percentile(r[da&(p[:,1]<.845)],[5,50,95]).round(2)); p=p.copy(); p[:,0]=bx+(p[:,0]-bx)*kk; p[:,2]=bz+(p[:,2]-bz)*kk
_,ix=np.unique(p.round(5),axis=0,return_inverse=True); ix=ix.ravel(); q=ix[T]; n=ix.max()+1; _,g=cc(coo_matrix((np.ones(2*len(q)),(np.r_[q[:,0],q[:,1]],np.r_[q[:,1],q[:,2]])),(n,n)),False); z=np.bincount(g[q[:,0]]); T=T[z[g[q[:,0]]]>120]
k,i=np.unique(T,return_inverse=True); T=i.reshape(-1,3); p1,N1,u1,w1=p[k],N[k],uv[k],w[k]; print('baş köşe',len(k),'üçgen',len(T),p1.min(0).round(3),p1.max(0).round(3)); bo=(O[:,1]>.83)&(O[:,1]<.865)&(O[:,2]>.0)&ten&ic&~st; print('boyun teni sRGB',np.median(c[bo],0).round(3)); yz=(O[:,1]>.88)&(O[:,1]<.92)&(O[:,2]>.03)&ten&~st; print('yüz teni sRGB',np.median(c[yz],0).round(3))
def sade(h):
    f=os.path.join(os.path.dirname(fe),'_b'); np.r_[len(p1),len(T),len(h)].astype('<u4').tofile(f+'.h'); np.array(h,'<f4').tofile(f+'.k'); p1.astype('<f4').tofile(f+'.p'); np.c_[N1,u1].astype('<f4').tofile(f+'.a'); T.astype('<u4').tofile(f+'.t'); print(subprocess.run(['node',os.path.join(os.path.dirname(os.path.abspath(__file__)),'sade.mjs'),f],check=True,capture_output=True,text=True).stdout.strip()); return [np.fromfile(f'{f}.o{j}','<u4').reshape(-1,3) for j in range(len(h))]
BL=[T]+sade([int(len(T)*.5),int(len(T)*.18),int(len(T)*.06)])
b=open(fb,'rb').read(); n=struct.unpack('<I',b[:4])[0]; h=json.loads(b[4:4+n]); X=[(a,np.frombuffer(b,'<'+d,m*g_,4+n+o).reshape(-1,g_)) for a,d,g_,o,m in h['p'] if not a.startswith('b')]; P1=p1.copy()
o=np.argsort(-w1,1)[:,:4]; ww=np.take_along_axis(w1,o,1); ww/=ww.sum(1,keepdims=True); qq=np.floor(ww*255+.5).astype(int); qq[:,0]+=255-qq.sum(1); ki=np.array([h['bk'].index(a) for a in ad])[o]; lo,hi=P1.min(0),P1.max(0); n4=np.zeros((len(P1),4),'i1'); n4[:,:3]=np.round(N1*127)
h.update(blo=lo.round(6).tolist(),ben=(hi-lo).round(6).tolist()); X+=[('bp',np.round((P1-lo)/(hi-lo)*65535).astype('<u2')),('bn',n4),('buv',np.round(np.clip(u1,0,1)*65535).astype('<u2')),('bki',ki.astype('u1')),('bka',qq.astype('u1'))]+[(f'b{j}',x.astype('<u2').reshape(-1,1)) for j,x in enumerate(BL)]
of=0; L=[]
for a,x in X: of=(of+3)//4*4; L.append([a,x.dtype.str[1:],x.shape[1],of,len(x)]); of+=x.nbytes
del h['p']; j=json.dumps({**h,'p':L},separators=(',',':')).encode(); j+=b' '*(-(len(j)+4)%4); y=bytearray(struct.pack('<I',len(j))+j); t0=len(y)
for (a,x),l in zip(X,L): y+=b'\0'*(t0+l[3]-len(y)); y+=np.ascontiguousarray(x).tobytes()
open(WEB+'/img/kostum/sivil_Kumru.bin','wb').write(y)
# lod.bin: Kumru satırı yenisiyle değişir, ötekiler aynen kalır
b=open(fl,'rb').read(); n=struct.unpack('<I',b[:4])[0]; L=json.loads(b[4:4+n]); ham=b[4+n:]; Y=[]; of=0; par=[]
def ek(a): global of; par.append(a); r=[a.size,of]; of+=a.nbytes; par.append(b'\0'*(-a.nbytes%4)); of+=-a.nbytes%4; return r
for e in L:
    if e['m']=='Kumru': continue
    d='<u2' if e['k']<65536 else '<u4'; Y.append({**e,'L':[ek(np.frombuffer(ham,d,m,o)) for m,o in e['L']]})
assert not any(e['k']==NP and e['u']==t.size for e in Y); Y.append({'m':'Kumru','k':NP,'u':int(t.size),'L':[ek(x.astype('<u2').ravel()) for x in LD]}); j=json.dumps(Y,separators=(',',':')).encode(); j+=b' '*(-(len(j)+4)%4); open(WEB+'/lod.bin','wb').write(struct.pack('<I',len(j))+j+b''.join(x if isinstance(x,bytes) else x.tobytes() for x in par)); print('tamam',len(y),len(Y))
