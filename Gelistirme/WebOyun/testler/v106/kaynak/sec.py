from paket import *; import paket
a1='accad/Male1_bvh/Male1_'; a2='accad/Male2_bvh/Male2_'; s1='100style/'; sr='sr/'
b=yukle(a2+'A1_Stand.bvh'); g=govde(b).mean(); donusle(b,Yd(np.full(b.n,-g))); paket.BEK={k:v.mean() for k,v in b.D.items()}
W,K=.57,.31
e3,e4,e2='emm/locomotion_loops_3.bvh','emm/locomotion_loops_4.bvh','emm/locomotion_loops_2.bvh'; f1='accad/Female1_bvh/Female1_'
ay=lambda L:[(f,a,b,not m) for f,a,b,m in L]
YAN_K=[(f1+'C25_SideStepRight.bvh',0,9,False)]; CAP_K=[(e3,15.4,18.4,True),(e3,26,29.2,True)]; GCAP_K=[(e4,61.6,64.8,False),(e4,84,85.6,False)]
YAN_Y=[('emm/strafe.bvh',7.2,10.4,False)]; CAP_Y=[(e3,.6,5.4,True),(e3,8.2,12.8,False)]; GCAP_Y=[(e4,8,14,False),(e4,23,26.8,False)]
sy=dict(zip=.5,surge=.5,yan=.8,govde=(.8,.8,.6),kalca=(.8,.8,.7))
sa=dict(zip=.75,surge=.5,yan=.8,govde=(.7,.7,.5),kalca=(.8,.9,.7),kol=.6)
L=dict(
 Tempo=dict(f=[(e2,40,42.8,False),(e2,52.7,55.5,False)],aci=0,gorev=.36,egim=(8,0),sim=True,bic=dict(govde=(1,.8,.6),kol=.75)),
 Yuru_I=dict(f=a1+'B3_Walk.bvh',t0=0,t1=9,aci=0,gorev=W,egim=(4,0),sim=True), Yuru_G=dict(f=a1+'B6_WalkBackwards.bvh',t0=1.5,t1=9,aci=180,gorev=W,egim=(2,0),sim=True),
 Yuru_S=dict(f=YAN_Y,aci=90,gorev=W,egim=(3,0),kol=.2,bic=sy), Yuru_L=dict(f=ay(YAN_Y),aci=-90,gorev=W,egim=(3,0),kol=.2,bic=sy),
 Yuru_IS=dict(f=CAP_Y,aci=45,gorev=W,egim=(4,0),kol=.15,bic=sy), Yuru_IL=dict(f=ay(CAP_Y),aci=-45,gorev=W,egim=(4,0),kol=.15,bic=sy),
 Yuru_GS=dict(f=GCAP_Y,aci=135,gorev=W,egim=(3,0),kol=.15,bic=sy), Yuru_GL=dict(f=ay(GCAP_Y),aci=-135,gorev=W,egim=(3,0),kol=.15,bic=sy),
 Kos_I=dict(f=a2+'C3_Run.bvh',t0=0,t1=9,aci=0,gorev=K,egim=(11,0),sim=True,bic=dict(zip=.9,govde=(1,.8,.6),kol=.85)),
 Kos_G=dict(f=a2+'C7_RunBackwards.bvh',t0=0,t1=9,aci=180,gorev=K,egim=(6,0),sim=True,bic=dict(zip=.8,kol=.7)),
 Kos_S=dict(f=YAN_K,aci=90,gorev=K,egim=(8,0),bic=dict(sa,poz=.75,zip=.35)), Kos_L=dict(f=ay(YAN_K),aci=-90,gorev=K,egim=(8,0),bic=dict(sa,poz=.75,zip=.35)),
 Kos_IS=dict(f=CAP_K,aci=45,gorev=K,egim=(9,0),bic=sa), Kos_IL=dict(f=ay(CAP_K),aci=-45,gorev=K,egim=(9,0),bic=sa),
 Kos_GS=dict(f=GCAP_K,aci=135,gorev=K,egim=(6,0),bic=sa), Kos_GL=dict(f=ay(GCAP_K),aci=-135,gorev=K,egim=(6,0),bic=sa),
 Depar=dict(f='accad/sprint_BVH/ericrun.bvh',t0=.9,t1=1.86,aci=0,gorev=K,egim=(17,0),sim=True,bic=dict(govde=(1,.6,.4),kalca=(1,.6,.7),kol=.58)),
 DeparDonS=dict(f=a2+'C15_RunTurnRight45.bvh',t0=.7,t1=1.85,aci=0,gorev=K,egim=(12,None),donus=True,bic=dict(zip=.9,govde=(1,.8,.7),kol=.8)),
 DeparDonL=dict(f=a2+'C12_RunTurnLeft45.bvh',t0=.2,t1=1.25,aci=0,gorev=K,egim=(12,None),donus=True,bic=dict(zip=.9,govde=(1,.8,.7),kol=.8)))
if __name__=='__main__':
    C={}
    for n,x in L.items():
        try: o=cevrim(n,**x)
        except SystemExit as e: print(e); continue
        q,h=son(o); C[n]=(q,h,o); print(f'{n:8s} çevrim {o.say} süre {o.T:.2f} hız {o.v:.2f} yön {o.yon:.0f}→{o.aci} kalça indi {o.ek.max()/.473*100:.1f}cm ayak düzeltmesi {o.kay:.1f}cm')
    import pickle; pickle.dump(C,open('cev.pkl','wb'))
    ad=sys.argv[1].split(',') if len(sys.argv)>1 else []
    for j,gr in enumerate([ad[i:i+6] for i in range(0,len(ad),6)]): json.dump([dict(ad=n,q=np.round(C[n][0],4).tolist(),h=np.round(C[n][1],4).tolist(),kemik=BONES) for n in gr if n in C],open(f'g{j+1}.json','w'))
