# siper kayaları: her hücrede bir çalı ya da küçük kaya, 2,3-3,2 m boyunda büyük kayaya (tür 5) çevrilir; ev, yol, çit, enkaz, araç ve ganimetten uzakta
import json,math,sys,numpy as np
S='/tmp/claude-0/s/063057783081/scratchpad/'; YD=S+'v50/yedek/'; HE=S+'web/site/harita/'
def imul(a,b): return ((a&0xffffffff)*(b&0xffffffff))&0xffffffff
def kar(x,z,s):
    h=imul(int(x),374761393)^imul(int(z),668265263)^imul(s,1274126177); h=imul(h^(h>>13),1103515245); h^=h>>16; h=imul(h,2246822519); return ((h^(h>>15))&0xffffffff)/4294967296
G=json.load(open(S+'v50/kaya.json'))
SEC=[('PH_Kaya_Dev_1',1.35,1.75),('PH_Kaya_Blok_1',2.05,2.5),('PH_Kaya_Yosunlu_1',2.5,2.9),('PH_Kaya_Dev_1',1.3,1.6),('PH_Kaya_Yosunlu_3',3.3,3.7)]
KB=[{'n':n,'x':G[n]['x'],'z':G[n]['z'],'h':G[n]['h'],'g':G[n]['g']} for n,_,_ in SEC]
for ad,HC in (('vadi',72),('sehir',118)):
    J=json.load(open(YD+ad+'.json')); u=np.fromfile(YD+ad+'.bin',np.uint8); N,MN,W=J['N'],J['MN'],J['W']; Y=W/2; NN=N*N
    H=np.cumsum((u[:NN].astype(np.uint16)|(u[NN:2*NN].astype(np.uint16)<<8)).reshape(N,N).astype(np.int64),axis=1).astype(np.uint16).astype(np.int16).astype(float)/64
    B=W/(N-1)
    def al(x,z):
        a=min(max((x+Y)/B,0),N-1.001); b=min(max((z+Y)/B,0),N-1.001); i,j=int(a),int(b); a-=i; b-=j; return (H[j,i]*(1-a)+H[j,i+1]*a)*(1-b)+(H[j+1,i]*(1-a)+H[j+1,i+1]*a)*b
    o=NN*2+4*MN*MN; DN=math.ceil(W/64); n=u[o:o+DN*DN].astype(int); o+=DN*DN; AG=int(n.sum()); T=u[o:o+4*AG].reshape(4,AG)
    q=np.repeat(np.arange(DN*DN),n); X=(q%DN)*64-Y+T[0]/4; Z=(q//DN)*64-Y+T[1]/4; t=T[2]&7; R=np.random.default_rng(49)
    # engeller: (x0,x1,z0,z1) kutuları ızgarada
    IZ={}; HB=32
    def ek(x0,x1,z0,z1,p):
        x0-=p;x1+=p;z0-=p;z1+=p
        for i in range(int((x0+Y)//HB),int((x1+Y)//HB)+1):
            for j in range(int((z0+Y)//HB),int((z1+Y)//HB)+1): IZ.setdefault((i,j),[]).append((x0,x1,z0,z1))
    for e in J['EV']:
        w,d=(e[3],e[4]) if e[6]%2==0 else (e[4],e[3]); ek(e[0]-w/2,e[0]+w/2,e[2]-d/2,e[2]+d/2,2.6)
    for e in J['OZEL']: m=max(e['w'],e['d'])/2; ek(e['x']-m,e['x']+m,e['z']-m,e['z']+m,5)
    for e in J['ENKAZ']: s=J['MODEL'].get(e['m'],{}).get('s',[6,3,6]); m=max(s[0],s[2])/2; ek(e['x']-m,e['x']+m,e['z']-m,e['z']+m,1.5)
    for a,b,c,d in J['CIT']: ek(min(a,b),max(a,b),min(c,d),max(c,d),.8)
    for a in J['ARAC']: ek(a[1],a[1],a[2],a[2],6)
    for g in J['GAN']: ek(g[0],g[0],g[2],g[2],2)
    for y in J['YOL']:
        L=y['L']
        for i in range(len(L)): ek(L[i][0],L[i][0],L[i][1],L[i][1],y['g']/2+2.4)
    for a in J['SOKAK']:
        k,c,p0,p1,g=a[:5]; p0,p1=min(p0,p1),max(p0,p1)
        ek(*((c,c,p0,p1) if k=='z' else (p0,p1,c,c)),g/2+1.6)
    for a in J['KOPRU']: ek(min(a[0],a[3]),max(a[0],a[3]),min(a[2],a[5]),max(a[2],a[5]),9)
    if J.get('CEK'): ek(-424,424,-912,912,6)
    def dolu(x,z,r):
        for x0,x1,z0,z1 in IZ.get((int((x+Y)//HB),int((z+Y)//HB)),()):
            if x0-r<x<x1+r and z0-r<z<z1+r: return True
        for di in (-1,0,1):
            for dj in (-1,0,1):
                if di or dj:
                    for x0,x1,z0,z1 in IZ.get((int((x+Y)//HB)+di,int((z+Y)//HB)+dj),()):
                        if x0-r<x<x1+r and z0-r<z<z1+r: return True
        return False
    HU={}; ag={}
    for i in range(AG):
        if t[i] in (3,4): HU.setdefault((int((X[i]+Y)//HC),int((Z[i]+Y)//HC)),[]).append(i)
        elif t[i]<3: ag.setdefault((int((X[i]+Y)//8),int((Z[i]+Y)//8)),[]).append(i)
    say=0; ned=[0]*5; bt=np.zeros(len(SEC),int); yer=[]
    for h,L in sorted(HU.items()):
        R.shuffle(L); L.sort(key=lambda i:0 if t[i]==4 else 1) if R.random()<.5 else None
        for i in L[:26]:
            x,z=float(X[i]),float(Z[i]); no=int(kar(x*4,z*4,9)*len(SEC)); nm,s0,s1=SEC[no]; s=s0+(s1-s0)*R.random(); r=max(KB[no]['x'],KB[no]['z'])*s*.5; h0=al(x,z)
            if h0<1: ned[0]+=1; continue
            if math.hypot(al(x+4,z)-al(x-4,z),al(x,z+4)-al(x,z-4))/8>.24: ned[1]+=1; continue
            if dolu(x,z,r): ned[2]+=1; continue
            c=(int((x+Y)//8),int((z+Y)//8)); y=False
            for di in (-1,0,1):
                for dj in (-1,0,1):
                    for k in ag.get((c[0]+di,c[1]+dj),()):
                        if math.hypot(X[k]-x,Z[k]-z)<r*.8+.9: y=True
            if y: ned[3]+=1; continue
            T[2][i]=(T[2][i]&0xf8)|5; T[3][i]=min(255,round(s*64)); say+=1; bt[no]+=1; yer.append((round(x,1),round(z,1))); break
        else: ned[4]+=1
    u.tofile(HE+ad+'.bin'); J['KAYAB']=KB; json.dump(J,open(HE+ad+'.json','w'),ensure_ascii=False,separators=(',',':'))
    print(ad,'büyük kaya',say,'hücre',len(HU),'elenen',ned,bt.tolist(),yer[:4]); json.dump(yer,open(S+f'v50/kaya_{ad}.json','w'))
