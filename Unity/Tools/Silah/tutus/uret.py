# python uret.py <Karakter> <silah,...> : bütün tutuşları çözer -> sonuc/<Karakter>_<silah>.json + önizleme
import sys,os,time,json,pickle; from kavra import *; from kare import dort
kar=sys.argv[1]; BOL=os.environ.get('BOL','RLM'); os.makedirs('sonuc',exist_ok=True); os.makedirs('onizle',exist_ok=True); R=El(kar,'Right'); L=El(kar,'Left')
v3=lambda a:np.array([0,a[1]/100,a[0]/100]); X,Y,Z=np.eye(3)
def tohumlar(k):  # başka karakter/silahtan başlangıç
    o=[]
    for d in k:
        p=f'sonuc/{d}.json'
        if os.path.exists(p): o.append(json.load(open(p)))
    return o
for n in sys.argv[2].split(','):
    T=TARIF[n]; V,F,G,ham=silah(n); t0=time.time(); S={'n':n,'k':kar}; ES=(json.load(open(f'sonuc/{kar}_{n}.json')) if os.path.exists(f'sonuc/{kar}_{n}.json') else {}) if BOL!='RLM' else {}
    def sec(b,ad,f):
        SABIT[0]=np.array(ES[ad]) if b not in BOL and ad in ES else None
        return f()
    ust,alt=v3(T['r'][0]),v3(T['r'][1]); a=nrm(ust-alt); on=np.array(T.get('on',(0,0,1)),float); f=nrm(on-on@a*a); P=np.cross(a,f)
    top=T['tur']=='bomba'; tohum=[t['xr'] for t in tohumlar([f'Erkek_{n}','Erkek_AKM']+([os.environ['TOH']+'_'+n] if 'TOH' in os.environ else []))] if not top and T['tur']!='bicak' else [t['xr'] for t in tohumlar([f'Erkek_{n}'])]
    c=ust*.5+alt*.5; al=Alan(V,F,np.minimum(ust,alt)-.13,np.maximum(ust,alt)+[.13,.13,.17]); hd=v3(T['tetik'])+[.004,0,0] if T['tetik'] else None
    to=c-P*(.042 if top else .03)+f*(.02 if top else .012); x,e=sec('R','xr',lambda:coz(R,al,(f,a,P),to,hedef=hd,tip='top' if top else 'kabza',basla=((0,0,0),(.0,-.01,-.01)) if not top else ((0,0,0),),basparmak=(.45,0,.55,.2,.15) if T['tur']=='tabanca' else (.35,0,.1,.35,.3))); S['xr']=x.tolist(); S['R_olc']=olc(R,al,x); S['R_e']=float(e)
    v=R.poz(x); vr=v.copy(); o=cikti(R,x); S['R']={k:np.asarray(q).round(5).tolist() for k,q in o.items()}
    if hd is not None: xd=isaret_duz(R,al,x); vd=R.poz(xd); S['R']['Xd']=np.asarray(cikti(R,xd)['X'][3:6]).round(5).tolist(); S['duz_ic']=float(round(-1e3*min(al(vd).min(),0),1))
    ms=[(V,F,(120,130,145)),(v,R.F,(226,170,130))]; k=1500 if T['tur'] not in('bicak','bomba') else 2000; I=[dort(ms,c+[0,0,.03],k)]
    if T['l']:
        l=T['l']; gV,gF=V,F
        if l[0]=='alt': lc=v3((l[1],l[2])); Fo=nrm([-.74,.10,.66]); Po=nrm(Y-Y@Fo*Fo); ax=(Fo,np.cross(Po,Fo),Po); to=lc-Po*.022+np.array([.004,0,.02]); tip='kundak'; lo,hi=lc-[.14,.12,.17],lc+[.14,.14,.17]; bs=((0,0,0),(.015,0,0))
        elif l[0]=='dikey': u,b=v3(l[1]),v3(l[2]); a2=nrm(u-b); f2=nrm(Z-Z@a2*a2); P2=np.cross(f2,a2); lc=u*.5+b*.5; ax=(f2,a2,P2); to=lc-P2*.03+f2*.012; tip='kabza'; lo,hi=np.minimum(u,b)-.13,np.maximum(u,b)+.14; bs=((0,0,0),(0,-.012,-.01))
        else: gV,gF=np.vstack([V,vr]),np.vstack([F,R.F+len(V)]); lc=c.copy(); Fo=nrm([-.28,-.34,.90]); Io=nrm(Y-Y@Fo*Fo); ax=(Fo,Io,np.cross(Fo,Io)); to=lc+np.array([.060,-.022,.036]); tip='sarma'; lo,hi=lc-.15,lc+[.16,.15,.17]; bs=((0,0,0),(0,-.012,.008))
        al2=Alan(gV,gF,lo,hi)
        if l[0]=='tabanca':  # el ağı kapalı değil: silah ve sağ elin ayrı alanlarının en küçüğü
            a1=Alan(V,F,lo,hi); a3=Alan(vr,R.F,lo,hi); a1.G=np.minimum(a1.G,a3.G); al2=a1
        x2,e2=sec('L','xl',lambda:coz(L,al2,ax,to,tip=tip,basla=bs,tohum=[json.load(open(f"sonuc/{os.environ['TOH']}_{n}.json"))['xl']] if 'TOH' in os.environ else (),wpos=.03 if l[0]=='tabanca' else .004,wrot=.10 if l[0]=='alt' else .14,basparmak=(.3,0,.6,.15,.1) if l[0]=='tabanca' else (.35,0,0,.35,.3))); S['xl']=x2.tolist(); S['L_olc']=olc(L,al2,x2); S['L_e']=float(e2); vl=L.poz(x2); S['L']={k:np.asarray(q).round(5).tolist() for k,q in cikti(L,x2).items()}
        ms.append((vl,L.F,(200,140,110))); I.append(dort(ms,lc,1500))
    # şarjör tutuşu (sol el)
    if T['tur'] not in('bicak','bomba'):
        if T['tur']=='pompali':  # fişek: silindir, sol el yükleme ağzına götürür
            kz,ky=T['kovan']; an=np.linspace(0,2*np.pi,13)[:-1]; ring=lambda z:np.stack([.0102*np.cos(an),ky/100-.012+.0102*np.sin(an),np.full(12,z/100)],1); Q=np.vstack([ring(kz-1.6),ring(kz+4.4),[[0,ky/100-.012,(kz-1.6)/100],[0,ky/100-.012,(kz+4.4)/100]]]); q0=[]
            for i in range(12): j=(i+1)%12; q0+=[[i,j,12+i],[j,12+j,12+i],[24,j,i],[25,12+i,12+j]]
            I3=np.array(q0); pr=np.ones(len(I3),bool)
        elif T['sar']=='parca': pr=np.zeros(len(ham['I'])//3,bool); [pr.__setitem__(slice(b,c2),True) for ad,b,c2 in G if 'Sarjor' in ad or 'Magaz' in ad]; Q=np.array(ham['P']).reshape(-1,3); I3=np.array(ham['I']).reshape(-1,3)
        else:
            from matplotlib.path import Path; pg=Path(np.array(T['sar'])/100); Q=np.array(ham['P']).reshape(-1,3); I3=np.array(ham['I']).reshape(-1,3); ce=Q[I3].mean(1); pr=pg.contains_points(ce[:,[2,1]])
        mV,mF=temiz(Q,I3[pr]); lo,hi=mV[np.unique(mF)].min(0),mV[np.unique(mF)].max(0); S['sar_kutu']=[lo.round(4).tolist(),hi.round(4).tolist()]; S['sar_ucgen']=int(pr.sum())
        q=mV[np.unique(mF)]; al4=q[q[:,1]<lo[1]+(hi[1]-lo[1])*.45].mean(0); us4=q[q[:,1]>lo[1]+(hi[1]-lo[1])*.6].mean(0)
        if T['tur']=='tabanca': mc=np.array([0,.004,-.09]); Fo=nrm([-.35,.25,.9]); Po=nrm(Y-Y@Fo*Fo); ax=(Fo,np.cross(Po,Fo),Po); to=mc-Po*.02+Z*.02; tip='kundak'
        elif T['tur']=='pompali': mc=np.array([0,T['kovan'][1]/100-.012,T['kovan'][0]/100+.014]); Fo=nrm([-.55,.25,.8]); Po=nrm(Y-Y@Fo*Fo); ax=(Fo,np.cross(Po,Fo),Po); to=mc-Po*.03-Fo*.03; tip='kundak'; V2,F2=np.vstack([V,Q]),np.vstack([F,I3+len(V)])
        elif n in('M60','KSR29'): mc=(lo+hi)/2; mc[1]=lo[1]; Fo=nrm([-.8,0,.6]); Po=Y; ax=(Fo,np.cross(Po,Fo),Po); to=mc-Po*.022+np.array([-.0,0,.0]); tip='kundak'
        else: a5=nrm(us4-al4); mc=al4*.75+us4*.25; Fo=nrm(T.get('sarF',[-.45,0,.90])); Fo=nrm(Fo-Fo@a5*a5); Po=np.cross(Fo,a5); ax=(Fo,a5,Po); to=mc-Po*.04+Fo*.012; tip='sarma'
        al5=Alan(V,F,mc-.15,mc+.16)
        if T['tur']=='pompali': a6=Alan(Q,I3,mc-.15,mc+.16); al5.G=np.minimum(al5.G,a6.G)
        bs=((0,0,0),(0,-.02,0))
        x5,e5=sec('M','xm',lambda:coz(L,al5,ax,to,tip=tip,basla=bs,tohum=[json.load(open(f"sonuc/{os.environ['TOH']}_{n}.json"))['xm']] if 'TOH' in os.environ else ())); S['xm']=x5.tolist(); S['M_olc']=olc(L,al5,x5); S['M_e']=float(e5); vm=L.poz(x5); S['M']={k:np.asarray(q).round(5).tolist() for k,q in cikti(L,x5).items()}
        I.append(dort([ms[0],(vm,L.F,(200,140,110))]+([(Q,I3,(200,60,50))] if T['tur']=='pompali' else []),mc,1500))
    W=Image.new('RGB',(1680,400*len(I))) if False else None
    from PIL import Image as PI; W=PI.new('RGB',(1680,400*len(I))); [W.paste(q,(0,400*i)) for i,q in enumerate(I)]; W.save(f'onizle/{kar}_{n}.png')
    json.dump(S,open(f'sonuc/{kar}_{n}.json','w')); f1=lambda o:f"ic {o['ic_mm']} avuc {o['avuc']} uc "+' '.join(f"{k[:2]}{q}" for k,q in o['temas'].items() if k.endswith('3'))
    print(kar,n,round(time.time()-t0),'sn | R',f1(S['R_olc']),'| L',f1(S['L_olc']) if 'L_olc' in S else '-','| S',f1(S['M_olc']) if 'M_olc' in S else '-',flush=True)
