from paket import *; import paket
a1='accad/Male1_bvh/Male1_'; a2='accad/Male2_bvh/Male2_'; s1='100style/'; sr='sr/'
b=yukle(a2+'A1_Stand.bvh'); g=govde(b).mean(); donusle(b,Yd(np.full(b.n,-g))); paket.BEK={k:v.mean() for k,v in b.D.items()}
W,K=.62,.38
L=dict(
 Yuru_I=(a1+'B3_Walk.bvh',0,9,0,W,(4,0)), Yuru_G=(a1+'B6_WalkBackwards.bvh',1.5,9,180,W,(2,0)),
 Yuru_S=(sr+'Neutral_SR.bvh',31,37,90,W,(3,0),.45), Yuru_L=(sr+'Neutral_SR.bvh',27.7,31,-90,W,(3,0),.45),
 Yuru_IS=(s1+'Rushed_SW.bvh',19.0,25.3,45,W,(4,0),.25), Yuru_IL=(s1+'Rushed_SW.bvh',26,33.6,-45,W,(4,0),.25),
 Yuru_GS=(s1+'Neutral_BR.bvh',52.4,54.7,135,W,(3,0),.75), Yuru_GL=(s1+'Neutral_BR.bvh',63,66.3,-135,W,(3,0),.75),
 Kos_I=(a1+'C03_Run.bvh',0,9,0,K,None), Kos_G=(a1+'C07_RunBack.bvh',0,9,180,K,(6,0)),
 Kos_S=(sr+'Rushed_SR.bvh',24.6,26.9,90,K,(8,0),.5), Kos_L=(sr+'Rushed_SR.bvh',22.5,24.5,-90,K,(8,0),.5),
 Kos_IS=(sr+'Rushed_SR.bvh',14.2,18.1,45,K,(9,0),.45), Kos_IL=(sr+'Rushed_SR.bvh',18.2,22.2,-45,K,(9,0),.45))
L.update(Depar=('accad/sprint_BVH/ericrun.bvh',.9,1.86,0,K,None))
L.update(DeparDonS=(a1+'C14_RunTurnRight90.bvh',.72,1.44,0,K,None),DeparDonL=(a1+'C11_RunTurnLeft90.bvh',.8,1.42,0,K,None))
if __name__=='__main__':
    C={}
    for n,x in L.items():
        try: o=cevrim(n,x[0],x[1],x[2],x[3],x[4],egim=x[5],kol=x[6] if len(x)>6 else 0,donus='Don' in n)
        except SystemExit as e: print(e); continue
        q,h=son(o); C[n]=(q,h,o); print(f'{n:8s} çevrim {o.say} süre {o.T:.2f} hız {o.v:.2f} yön {o.yon:.0f}→{o.aci} kalça indi {o.ek.max()/.473*100:.1f}cm ayak düzeltmesi {o.kay:.1f}cm')
    import pickle; pickle.dump(C,open('cev.pkl','wb'))
    ad=sys.argv[1].split(',') if len(sys.argv)>1 else []
    for j,gr in enumerate([ad[i:i+7] for i in range(0,len(ad),7)]): json.dump([dict(ad=n,q=np.round(C[n][0],4).tolist(),h=np.round(C[n][1],4).tolist(),kemik=BONES) for n in gr if n in C],open(f'g{j+1}.json','w'))
